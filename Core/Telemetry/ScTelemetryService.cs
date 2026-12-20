using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Grpc.Net.Client;
using Sc.Game.Telemetry.V1;

namespace SCLogMate.Core.Telemetry;

/// <summary>
/// Official Star Citizen SDK 5.0.0/5.0.4 local gRPC Telemetry API client (sc.game.telemetry.v1.GameTelemetryService).
/// Streams real-time game, actor, vehicle, weapons, turret, and discrete game events over localhost:2942
/// and supports triggering non-combat game actions.
/// </summary>
public sealed class ScTelemetryService : IDisposable
{
    private readonly object _lock = new();
    private CancellationTokenSource? _loopCts;
    private Task? _loopTask;
    private GrpcChannel? _channel;
    private GameTelemetryService.GameTelemetryServiceClient? _client;

    private string _host = "127.0.0.1";
    private int _port = 2942;
    private string _passphrase = "";
    private bool _enabled = true;
    private bool _disposed;

    // Cached tracked contract details (CIG sends details only once per revision!)
    private uint? _cachedContractRevision;
    private TelemetryContractDto? _cachedContractDetails;

    // Rate & freeze tracking
    private ulong _lastSequence;
    private DateTime _lastFrameUtc = DateTime.MinValue;
    private int _framesInSecond;
    private DateTime _hzWindowStartUtc = DateTime.UtcNow;
    private double _currentHz;

    // Previous values for change detection
    private long? _lastUecBalance;
    private string? _lastLocationDisplay;
    private string? _lastShipName;
    private string? _lastContractTitle;
    private bool? _lastArmistice;
    private uint _lastCrimeStat;
    private QuantumTravelState _lastQtState = QuantumTravelState.Unspecified;
    private string? _lastQtDestination;
    private readonly LinkedList<string> _recentEvents = new();

    private TelemetryConnectionState _state = TelemetryConnectionState.Disconnected;
    private string? _lastError;
    private TelemetrySnapshotDto _latestSnapshot = new();

    // Events for PhotinoBridge, Aurora & Overlays
    public event Action<TelemetrySnapshotDto>? SnapshotUpdated;
    public event Action<TelemetrySnapshotDto>? HudRelevantChanged;
    public event Action<long, long>? UecBalanceChanged; // (newBalance, delta)
    public event Action<string>? DiscreteGameEvent; // ActorSpawn, ActorDead, ActorEnterSeat, ActorLeaveSeat, ActorRespawn, ActorDowned
    public event Action<bool>? ArmisticeZoneChanged; // true = entered armistice, false = left armistice
    public event Action<string?>? QuantumArrived; // destination name when QT transitions Traveling -> Cooldown/Idle

    public TelemetryConnectionState State
    {
        get { lock (_lock) return _state; }
    }

    public bool IsConnected
    {
        get { lock (_lock) return _state == TelemetryConnectionState.Connected; }
    }

    public TelemetrySnapshotDto GetLatestSnapshot()
    {
        lock (_lock)
        {
            return _latestSnapshot;
        }
    }

    public void Configure(bool enabled, string? host, int port, string? passphrase, bool reconnectNow = true)
    {
        bool changed;
        lock (_lock)
        {
            var cleanHost = string.IsNullOrWhiteSpace(host) ? "127.0.0.1" : host.Trim();
            var cleanPort = port is > 0 and <= 65535 ? port : 2942;
            var cleanPass = passphrase?.Trim() ?? "";

            changed = _enabled != enabled || _host != cleanHost || _port != cleanPort || _passphrase != cleanPass;
            _enabled = enabled;
            _host = cleanHost;
            _port = cleanPort;
            _passphrase = cleanPass;

            if (!enabled)
            {
                _state = TelemetryConnectionState.Disabled;
                _lastError = null;
                UpdateEmptySnapshotLocked();
            }
        }

        if (!enabled)
        {
            Stop();
            NotifySnapshot();
            return;
        }

        if (changed || reconnectNow)
        {
            Start();
        }
    }

    public void Start()
    {
        if (_disposed) return;

        StopInternal();

        lock (_lock)
        {
            if (!_enabled)
            {
                _state = TelemetryConnectionState.Disabled;
                UpdateEmptySnapshotLocked();
                return;
            }

            _loopCts = new CancellationTokenSource();
            var ct = _loopCts.Token;
            _loopTask = Task.Run(() => RunLoopAsync(ct), ct);
        }
    }

    public void Stop()
    {
        StopInternal();
        lock (_lock)
        {
            _state = _enabled ? TelemetryConnectionState.Disconnected : TelemetryConnectionState.Disabled;
            UpdateEmptySnapshotLocked();
        }
        NotifySnapshot();
    }

    private void StopInternal()
    {
        CancellationTokenSource? cts;
        GrpcChannel? ch;
        lock (_lock)
        {
            cts = _loopCts;
            _loopCts = null;
            ch = _channel;
            _channel = null;
            _client = null;
            _cachedContractRevision = null;
            _cachedContractDetails = null;
        }

        try { cts?.Cancel(); } catch { }
        try { cts?.Dispose(); } catch { }
        try { ch?.Dispose(); } catch { }
    }

    private Metadata BuildAuthHeaders()
    {
        string pass;
        lock (_lock) pass = _passphrase;
        var headers = new Metadata();
        if (!string.IsNullOrEmpty(pass))
        {
            // "Bearer " is strictly case-sensitive per CIG SDK 5.0.0 spec
            headers.Add("authorization", $"Bearer {pass}");
        }
        return headers;
    }

    private GrpcChannel CreateChannel(string host, int port)
    {
        var handler = new SocketsHttpHandler
        {
            PooledConnectionIdleTimeout = Timeout.InfiniteTimeSpan,
            KeepAlivePingDelay = TimeSpan.FromSeconds(20),
            KeepAlivePingTimeout = TimeSpan.FromSeconds(10),
            EnableMultipleHttp2Connections = true,
            ConnectTimeout = TimeSpan.FromSeconds(4)
        };

        return GrpcChannel.ForAddress($"http://{host}:{port}", new GrpcChannelOptions
        {
            HttpHandler = handler,
            DisposeHttpClient = true
        });
    }

    private async Task RunLoopAsync(CancellationToken ct)
    {
        int backoffMs = 2000;
        DateTime lastBroadcastUtc = DateTime.MinValue;

        while (!ct.IsCancellationRequested)
        {
            string host;
            int port;
            string pass;
            lock (_lock)
            {
                host = _host;
                port = _port;
                pass = _passphrase;
            }

            if (string.IsNullOrWhiteSpace(pass))
            {
                SetState(TelemetryConnectionState.AuthError, "Keine Passphrase hinterlegt. Bitte in Star Citizen unter Optionen → Comms, FOIP, VR & Head Tracking kopieren.");
                return; // Stop retrying until user sets passphrase
            }

            SetState(TelemetryConnectionState.Connecting, null);

            GrpcChannel? channel = null;
            try
            {
                channel = CreateChannel(host, port);
                var client = new GameTelemetryService.GameTelemetryServiceClient(channel);

                lock (_lock)
                {
                    _channel = channel;
                    _client = client;
                    _cachedContractRevision = null;
                    _cachedContractDetails = null;
                    _framesInSecond = 0;
                    _hzWindowStartUtc = DateTime.UtcNow;
                }

                var callOptions = new CallOptions(headers: BuildAuthHeaders(), cancellationToken: ct);
                using var stream = client.TelemetryStream(new TelemetryStreamRequest(), callOptions);

                bool firstFrame = true;
                while (await stream.ResponseStream.MoveNext(ct).ConfigureAwait(false))
                {
                    var frame = stream.ResponseStream.Current;
                    if (firstFrame)
                    {
                        firstFrame = false;
                        backoffMs = 2000;
                        Logger.Log($"[TELEMETRY] Verbunden mit Star Citizen gRPC Telemetry API ({host}:{port})");
                    }

                    var (snapshot, hudChanged, balanceDelta, newBalance, discreteEvents, armisticeTransition, qtArrivedDest) = ProcessFrame(frame);

                    foreach (var evtName in discreteEvents)
                    {
                        try { DiscreteGameEvent?.Invoke(evtName); } catch { }
                    }

                    if (armisticeTransition.HasValue)
                    {
                        try { ArmisticeZoneChanged?.Invoke(armisticeTransition.Value); } catch { }
                    }

                    if (qtArrivedDest != null)
                    {
                        try { QuantumArrived?.Invoke(qtArrivedDest.Length > 0 ? qtArrivedDest : null); } catch { }
                    }

                    if (balanceDelta.HasValue && newBalance.HasValue)
                    {
                        try { UecBalanceChanged?.Invoke(newBalance.Value, balanceDelta.Value); } catch { }
                    }

                    var now = DateTime.UtcNow;
                    if (hudChanged)
                    {
                        try { HudRelevantChanged?.Invoke(snapshot); } catch { }
                    }

                    // Throttle full telemetry cockpit broadcasts to ~5 Hz (200 ms) so Photino WebView stays silky smooth
                    if (hudChanged || (now - lastBroadcastUtc).TotalMilliseconds >= 200)
                    {
                        lastBroadcastUtc = now;
                        try { SnapshotUpdated?.Invoke(snapshot); } catch { }
                    }
                }

                // Stream ended cleanly
                SetState(TelemetryConnectionState.Disconnected, "Telemetry-Stream vom Spiel beendet.");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (RpcException rpcEx)
            {
                if (rpcEx.StatusCode == StatusCode.Unauthenticated)
                {
                    Logger.Log($"[TELEMETRY] Authentifizierung fehlgeschlagen (UNAUTHENTICATED): {rpcEx.Status.Detail}");
                    SetState(TelemetryConnectionState.AuthError, "Passphrase ungültig oder im Spiel neu generiert. Bitte neue Passphrase eintragen.");
                    // Per CIG spec: NEVER retry with the same wrong passphrase!
                    return;
                }
                else if (rpcEx.StatusCode == StatusCode.ResourceExhausted)
                {
                    Logger.Log("[TELEMETRY] Rate-Limit erreicht (RESOURCE_EXHAUSTED).");
                    SetState(TelemetryConnectionState.RateLimited, "Zu viele fehlgeschlagene Passphrase-Versuche (Rate-Limit). Bitte Passphrase prüfen.");
                    return;
                }
                else if (rpcEx.StatusCode == StatusCode.Unavailable)
                {
                    SetState(TelemetryConnectionState.Unavailable, "Star Citizen Telemetry API nicht erreichbar (Spiel nicht aktiv oder Telemetry in Optionen deaktiviert).");
                }
                else
                {
                    Logger.Log($"[TELEMETRY] gRPC Fehler ({rpcEx.StatusCode}): {rpcEx.Status.Detail}");
                    SetState(TelemetryConnectionState.Unavailable, $"gRPC-Fehler ({rpcEx.StatusCode}): {rpcEx.Status.Detail}");
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[TELEMETRY] Verbindungsfehler: {ex.Message}");
                SetState(TelemetryConnectionState.Unavailable, $"Verbindung fehlgeschlagen: {ex.Message}");
            }
            finally
            {
                lock (_lock)
                {
                    if (_channel == channel)
                    {
                        _channel = null;
                        _client = null;
                    }
                }
                try { channel?.Dispose(); } catch { }
            }

            try
            {
                await Task.Delay(backoffMs, ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            backoffMs = Math.Min(backoffMs * 2, 10000);
        }
    }

    private (TelemetrySnapshotDto snapshot, bool hudChanged, long? balanceDelta, long? newBalance, List<string> discreteEvents, bool? armisticeTransition, string? qtArrivedDest) ProcessFrame(TelemetryStreamResponse frame)
    {
        bool hudChanged = false;
        long? balanceDelta = null;
        long? newBalance = null;
        bool? armisticeTransition = null;
        string? qtArrivedDest = null;
        var discreteEvents = new List<string>();

        lock (_lock)
        {
            _state = TelemetryConnectionState.Connected;
            _lastError = null;

            // Hz calculation
            var now = DateTime.UtcNow;
            _framesInSecond++;
            var elapsed = (now - _hzWindowStartUtc).TotalSeconds;
            if (elapsed >= 1.0)
            {
                _currentHz = Math.Round(_framesInSecond / elapsed, 1);
                _framesInSecond = 0;
                _hzWindowStartUtc = now;
            }

            var seq = frame.Header?.Sequence ?? 0;
            if (seq != _lastSequence)
            {
                _lastSequence = seq;
                _lastFrameUtc = now;
            }

            var snap = new TelemetrySnapshotDto
            {
                ConnectionState = _state.ToString(),
                IsConnected = true,
                Endpoint = $"{_host}:{_port}",
                SdkVersion = "5.0.4",
                LastError = null,
                Sequence = seq,
                GameTimeUnixMs = frame.Header?.GameTimeUnixMs ?? 0,
                StreamHz = _currentHz,
                GameState = FormatGameState(frame.Game?.State ?? GameState.Unspecified),
                MenuOpen = frame.Game?.MenuOpen ?? false,
                GameMode = frame.Game?.GameMode ?? ""
            };

            if (frame.Game?.Debug is { } dbg)
            {
                snap.Debug = new TelemetryDebugDto
                {
                    Fps = dbg.Fps,
                    FrameTimeMs = dbg.FrameTimeMs,
                    MainThreadMs = dbg.MainThreadMs,
                    RenderThreadMs = dbg.RenderThreadMs,
                    GpuMs = dbg.HasGpuMs ? dbg.GpuMs : null,
                    VramUsedMb = dbg.Vram?.UsedMb,
                    VramBudgetMb = dbg.Vram?.BudgetMb,
                    PingMs = dbg.Network?.PingMs,
                    PacketLossPercent = dbg.Network?.PacketLossPercent,
                    BitsPerSecondIn = dbg.Network?.BitsPerSecondIn,
                    BitsPerSecondOut = dbg.Network?.BitsPerSecondOut,
                    ServerFps = dbg.Server?.Fps,
                    ServerMinFrameTimeMs = dbg.Server?.MinFrameTimeMs,
                    ServerMaxFrameTimeMs = dbg.Server?.MaxFrameTimeMs,
                    ServerHitchCount = dbg.Server?.HitchCount,
                    UniverseTimeUnixMs = dbg.UniverseTimeUnixMs,
                    ShardId = dbg.HasShardId ? dbg.ShardId : null,
                    ShardName = dbg.HasShardName ? dbg.ShardName : null
                };
            }

            if (frame.Actor is { } actor)
            {
                var actorDto = new TelemetryActorDto();
                if (actor.State is { } st)
                {
                    actorDto.PlayerName = st.PlayerName ?? "";
                    actorDto.UecBalance = st.UecBalance;
                    actorDto.CrimeStat = st.CrimeStat;
                    actorDto.Locomotion = FormatLocomotion(st.Locomotion);
                    actorDto.CrewRole = FormatCrewRole(st.CrewRole);
                    actorDto.SeatName = st.SeatName ?? "";
                    actorDto.OperatorMode = st.HasOperatorMode ? FormatOperatorMode(st.OperatorMode) : null;

                    if (st.Location is { } loc)
                    {
                        actorDto.ArmisticeZone = loc.ArmisticeZone;
                        if (loc.Jurisdiction != null)
                        {
                            actorDto.Jurisdiction = new TelemetryLocationNameDto
                            {
                                Id = loc.Jurisdiction.Id,
                                DisplayName = loc.Jurisdiction.DisplayName
                            };
                        }
                        foreach (var item in loc.Hierarchy)
                        {
                            actorDto.LocationHierarchy.Add(new TelemetryLocationNameDto
                            {
                                Id = item.Id,
                                DisplayName = item.DisplayName
                            });
                        }
                    }

                    // Tracked contract revision cache (per CIG SDK 5.0.0 spec)
                    if (st.TrackedContract is { } tc)
                    {
                        if (tc.Details != null)
                        {
                            _cachedContractRevision = tc.Revision;
                            _cachedContractDetails = new TelemetryContractDto
                            {
                                Revision = tc.Revision,
                                ContractId = tc.Details.ContractId ?? "",
                                Title = tc.Details.Title ?? "",
                                GiverName = tc.Details.GiverName ?? "",
                                CurrentObjective = tc.Details.CurrentObjective?.Text,
                                ObjectivesCompleted = tc.Details.ObjectivesCompleted,
                                ObjectivesTotal = tc.Details.ObjectivesTotal,
                                EndsAtUnixMs = tc.Details.HasEndsAtUnixMs ? tc.Details.EndsAtUnixMs : null
                            };
                        }
                        else if (_cachedContractRevision == tc.Revision && _cachedContractDetails != null)
                        {
                            // Keep cached details for this revision
                        }
                        actorDto.TrackedContract = _cachedContractDetails;
                    }
                    else
                    {
                        _cachedContractRevision = null;
                        _cachedContractDetails = null;
                    }

                    // Change detection for HUD & Balance
                    if (st.UecBalance > 0)
                    {
                        if (_lastUecBalance.HasValue && _lastUecBalance.Value != st.UecBalance)
                        {
                            balanceDelta = st.UecBalance - _lastUecBalance.Value;
                            newBalance = st.UecBalance;
                            hudChanged = true;
                        }
                        else if (!_lastUecBalance.HasValue)
                        {
                            newBalance = st.UecBalance;
                            balanceDelta = 0;
                            hudChanged = true;
                        }
                        _lastUecBalance = st.UecBalance;
                    }

                    var locDisp = actorDto.LocationHierarchy.LastOrDefault()?.DisplayName;
                    if (locDisp != _lastLocationDisplay)
                    {
                        _lastLocationDisplay = locDisp;
                        hudChanged = true;
                    }

                    if (_lastArmistice != actorDto.ArmisticeZone)
                    {
                        if (_lastArmistice.HasValue)
                        {
                            armisticeTransition = actorDto.ArmisticeZone;
                        }
                        _lastArmistice = actorDto.ArmisticeZone;
                        hudChanged = true;
                    }

                    if (_lastCrimeStat != actorDto.CrimeStat)
                    {
                        _lastCrimeStat = actorDto.CrimeStat;
                        hudChanged = true;
                    }

                    var contractTitle = actorDto.TrackedContract?.Title;
                    if (contractTitle != _lastContractTitle)
                    {
                        _lastContractTitle = contractTitle;
                        hudChanged = true;
                    }
                }

                if (actor.Vitals is { } vit)
                {
                    actorDto.Vitals = new TelemetryVitalsDto
                    {
                        Health = ToGauge(vit.Health),
                        Oxygen = ToGauge(vit.Oxygen),
                        Hunger = ToGauge(vit.Hunger),
                        Thirst = ToGauge(vit.Thirst),
                        BodyTemperature = ToGauge(vit.BodyTemperature),
                        HeartRate = vit.HeartRate,
                        Gravity = vit.Gravity,
                        Pressure = vit.Pressure,
                        IntoxicationLevel = vit.IntoxicationLevel
                    };
                }

                if (actor.Environment is { } env)
                {
                    actorDto.Environment = new TelemetryEnvironmentDto
                    {
                        ExternalTemperature = env.ExternalTemperature,
                        AmbientRadiationRate = env.AmbientRadiationRate,
                        BreathableAtmosphere = env.BreathableAtmosphere
                    };
                }

                snap.Actor = actorDto;
            }

            if (frame.Vehicle?.State is { } veh)
            {
                var vDto = new TelemetryVehicleDto
                {
                    Name = veh.Name ?? "",
                    ClassName = veh.ClassName ?? "",
                    Manufacturer = veh.Manufacturer ?? "",
                    Type = FormatVehicleType(veh.Type),
                    LightsEnabled = veh.LightsEnabled,
                    Health = veh.HasHealth ? veh.Health : null,
                    DoorOpenState = veh.Doors != null ? FormatDoorOpen(veh.Doors.OpenState) : null,
                    DoorLockState = veh.Doors != null ? FormatDoorLock(veh.Doors.LockState) : null,
                    ShieldLevel = veh.Shields?.Level,
                    ShieldFaces = veh.Shields?.Faces.ToList() ?? new List<float>(),
                    MasterMode = veh.MasterMode != null ? FormatMasterMode(veh.MasterMode.Mode) : null,
                    MasterModeSpooled = veh.MasterMode?.Spooled ?? false
                };

                if (veh.Power is { } pwr)
                {
                    vDto.Power = new TelemetryPowerDto
                    {
                        Powerplants = pwr.Powerplants,
                        Engines = pwr.Engines,
                        Weapons = pwr.Weapons,
                        Coolers = pwr.Coolers,
                        LifeSupport = pwr.LifeSupport,
                        GravityGenerators = pwr.GravityGenerators,
                        Sensors = pwr.Sensors,
                        ShieldGenerators = pwr.ShieldGenerators,
                        ShieldEmitters = pwr.ShieldEmitters
                    };
                }

                if (veh.Annunciators is { } ann)
                {
                    vDto.Annunciators = new TelemetryAnnunciatorsDto
                    {
                        Pwr = FormatAnnunciator(ann.Pwr),
                        Wpn = FormatAnnunciator(ann.Wpn),
                        Thr = FormatAnnunciator(ann.Thr),
                        Shld = FormatAnnunciator(ann.Shld),
                        Cool = FormatAnnunciator(ann.Cool),
                        Qdrv = FormatAnnunciator(ann.Qdrv),
                        Radr = FormatAnnunciator(ann.Radr),
                        Prox = FormatAnnunciator(ann.Prox),
                        Hit = FormatAnnunciator(ann.Hit),
                        Misl = FormatAnnunciator(ann.Misl)
                    };
                }

                if (veh.QuantumTravel is { } qt)
                {
                    if (!string.IsNullOrWhiteSpace(qt.Destination?.DisplayName))
                    {
                        _lastQtDestination = qt.Destination.DisplayName;
                    }
                    if (_lastQtState == QuantumTravelState.Traveling &&
                        (qt.State == QuantumTravelState.Cooldown || qt.State == QuantumTravelState.Idle))
                    {
                        qtArrivedDest = _lastQtDestination ?? "";
                        hudChanged = true;
                    }
                    if (_lastQtState != qt.State)
                    {
                        _lastQtState = qt.State;
                        hudChanged = true;
                    }

                    vDto.QuantumTravel = new TelemetryQuantumDto
                    {
                        State = FormatQuantumState(qt.State),
                        SpoolRatio = qt.SpoolRatio,
                        CalibrationRatio = qt.CalibrationRatio,
                        DestinationId = qt.Destination?.Id,
                        DestinationName = qt.Destination?.DisplayName,
                        EtaSeconds = qt.HasEtaSeconds ? qt.EtaSeconds : null,
                        RemainingDistanceM = qt.HasRemainingDistanceM ? qt.RemainingDistanceM : null
                    };
                }

                if (veh.Flight is { } fl)
                {
                    if (fl.State != null)
                    {
                        vDto.IsLanded = fl.State.IsLanded;
                        vDto.Gear = fl.State.HasGear ? FormatDeployment(fl.State.Gear) : null;
                        vDto.Vtol = fl.State.HasVtol ? FormatDeployment(fl.State.Vtol) : null;
                        vDto.Transformation = fl.State.HasTransformation ? FormatDeployment(fl.State.Transformation) : null;
                    }
                    if (fl.Instruments is { } inst)
                    {
                        vDto.Instruments = new TelemetryFlightInstrumentsDto
                        {
                            Speed = inst.Speed,
                            HydrogenFuel = inst.HydrogenFuel,
                            QuantumFuel = inst.HasQuantumFuel ? inst.QuantumFuel : null,
                            GMeterCurrent = inst.GMeter?.Current,
                            GMeterMax = inst.GMeter?.Max,
                            BoostEngaged = inst.Boost?.Engaged ?? false,
                            BoostOutput = inst.Boost?.Output ?? 0,
                            BoostReserves = inst.Boost?.Reserves ?? 0,
                            BoostCritical = inst.Boost?.Critical ?? false,
                            Altitude = inst.HasAltitude ? inst.Altitude : null,
                            RadarAltitude = inst.RadarAltitude,
                            VerticalSpeed = inst.VerticalSpeedIndicator,
                            AtmosphericDensity = inst.AtmosphericDensity,
                            Heading = inst.Heading
                        };
                    }
                    if (fl.Settings is { } fs)
                    {
                        vDto.FlightSettings = new TelemetryFlightSettingsDto
                        {
                            Coupled = ToAvail(fs.IfcsCoupled),
                            Esp = ToAvail(fs.IfcsEsp),
                            GravityComp = ToAvail(fs.IfcsGravityCompensation),
                            GSafe = ToAvail(fs.IfcsGSafe),
                            CruiseMode = ToAvail(fs.IfcsCruiseMode),
                            SpacebrakeEnablesBoost = fs.IfcsSpacebreakEnablesBoost,
                            SpeedLimiter = ToAvail(fs.IfcsSpeedLimiter),
                            ProximityAssist = ToAvail(fs.IfcsProximityAssist),
                            ProximityAssistLanding = ToAvail(fs.IfcsProximityAssistLanding),
                            Stability = ToAvail(fs.IfcsStability),
                            IfcsCore = ToAvail(fs.IfcsCore),
                            AdvancedHudScm = fs.AdvancedHudEnabledScm,
                            AdvancedHudNav = fs.AdvancedHudEnabledNav,
                            AdvancedHudLabels = fs.AdvancedHudLabels,
                            CoursePrediction = fs.CoursePrediction,
                            WindComp = ToAvail(fs.IfcsWindCompensation),
                            GSafeDisabledByBoost = fs.IfcsGSafeDisabledByBoost,
                            CommandBehaviour = ToAvail(fs.IfcsCommandBehaviour),
                            NightVision = fs.FlightLightAmplification
                        };
                    }
                }

                if (!string.IsNullOrWhiteSpace(vDto.Name) && vDto.Name != _lastShipName)
                {
                    _lastShipName = vDto.Name;
                    hudChanged = true;
                }

                snap.Vehicle = vDto;
            }

            if (frame.Weapons is { } wpn)
            {
                var wDto = new TelemetryWeaponsDto
                {
                    PresetIndex = wpn.PresetIndex,
                    PresetName = wpn.PresetName ?? "",
                    FallbackConvergenceDistance = wpn.Settings?.FallbackConvergenceDistance ?? false,
                    MagnifiedUi = wpn.Settings?.MagnifiedUi ?? false,
                    PrecisionLines = wpn.Settings?.PrecisionLines ?? false,
                    GimbalsLocked = wpn.Settings?.GimbalsLocked ?? false,
                    StaggeredFire = wpn.Settings?.StaggeredFire ?? false,
                    UseLagPips = wpn.Settings?.UseLagPips ?? false,
                    UseSinglePips = wpn.Settings?.UseSinglePips ?? false,
                    UseFadingPips = wpn.Settings?.UseFadingPips ?? false
                };
                foreach (var w in wpn.Weapons)
                {
                    wDto.Weapons.Add(new TelemetryWeaponDto
                    {
                        Name = w.Name ?? "",
                        IsPowered = w.IsPowered,
                        ReadyToFire = w.ReadyToFire,
                        ContainedInPreset = w.ContainedInPreset
                    });
                }
                foreach (var cm in wpn.Countermeasures)
                {
                    wDto.Countermeasures.Add(new TelemetryCountermeasureDto
                    {
                        Type = cm.Type == Countermeasures.Types.CountermeasureType.Decoy ? "Decoy"
                            : cm.Type == Countermeasures.Types.CountermeasureType.Noise ? "Noise"
                            : "Unknown",
                        Amount = cm.Amount
                    });
                }
                snap.Weapons = wDto;
            }

            if (frame.Turret != null)
            {
                snap.TurretLightAmplification = frame.Turret.LightAmplification;
            }

            if (frame.ForceFeedback is { } ffb)
            {
                snap.ForceFeedback = new TelemetryForceFeedbackDto
                {
                    Angular = ToAxes(ffb.Angular),
                    Linear = ToAxes(ffb.Linear),
                    Gunfire = ffb.Gunfire,
                    StickShaker = ffb.StickShaker
                };
            }

            if (frame.Events?.Events.Count > 0)
            {
                foreach (var ev in frame.Events.Events)
                {
                    var name = FormatGameEvent(ev.Type);
                    discreteEvents.Add(name);
                    var stamped = $"{DateTime.Now:HH:mm:ss} · {name}";
                    _recentEvents.AddFirst(stamped);
                    while (_recentEvents.Count > 25) _recentEvents.RemoveLast();
                    hudChanged = true;
                }
            }

            snap.RecentEvents = _recentEvents.ToList();
            _latestSnapshot = snap;
            return (snap, hudChanged, balanceDelta, newBalance, discreteEvents, armisticeTransition, qtArrivedDest);
        }
    }

    public async Task<(bool success, List<TriggerableActionDto> actions, string? error)> ListTriggerableActionsAsync(CancellationToken ct = default)
    {
        GameTelemetryService.GameTelemetryServiceClient? client;
        lock (_lock) client = _client;
        if (client == null)
            return (false, new List<TriggerableActionDto>(), "Nicht mit der Star Citizen Telemetry API verbunden.");

        try
        {
            var resp = await client.ListTriggerableActionsAsync(
                new ListTriggerableActionsRequest(),
                headers: BuildAuthHeaders(),
                deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: ct).ResponseAsync.ConfigureAwait(false);

            var list = resp.Actions.Select(a => new TriggerableActionDto
            {
                ActionName = a.ActionName,
                Category = a.Category,
                Holdable = a.Holdable
            }).OrderBy(a => a.Category).ThenBy(a => a.ActionName).ToList();

            return (true, list, null);
        }
        catch (RpcException ex)
        {
            return (false, new List<TriggerableActionDto>(), $"gRPC {ex.StatusCode}: {ex.Status.Detail}");
        }
        catch (Exception ex)
        {
            return (false, new List<TriggerableActionDto>(), ex.Message);
        }
    }

    public async Task<TriggerActionResultDto> TriggerGameActionAsync(string actionName, uint? holdMs = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(actionName))
            return new TriggerActionResultDto { Success = false, Status = "Invalid", Message = "Kein Aktionsname angegeben." };

        GameTelemetryService.GameTelemetryServiceClient? client;
        lock (_lock) client = _client;
        if (client == null)
            return new TriggerActionResultDto { Success = false, Status = "Disconnected", Message = "Nicht mit der Star Citizen Telemetry API verbunden." };

        try
        {
            var req = new TriggerGameActionRequest { ActionName = actionName.Trim() };
            if (holdMs.HasValue && holdMs.Value > 0)
            {
                req.HoldMs = Math.Min(holdMs.Value, 10000u);
            }

            var resp = await client.TriggerGameActionAsync(
                req,
                headers: BuildAuthHeaders(),
                deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: ct).ResponseAsync.ConfigureAwait(false);

            bool ok = resp.Status == TriggerGameActionStatus.Ok;
            return new TriggerActionResultDto
            {
                Success = ok,
                Status = resp.Status.ToString(),
                Message = !string.IsNullOrWhiteSpace(resp.Message) ? resp.Message : FormatActionStatus(resp.Status)
            };
        }
        catch (RpcException ex)
        {
            return new TriggerActionResultDto
            {
                Success = false,
                Status = ex.StatusCode.ToString(),
                Message = $"gRPC {ex.StatusCode}: {ex.Status.Detail}"
            };
        }
        catch (Exception ex)
        {
            return new TriggerActionResultDto { Success = false, Status = "Error", Message = ex.Message };
        }
    }

    private void SetState(TelemetryConnectionState state, string? error)
    {
        lock (_lock)
        {
            _state = state;
            _lastError = error;
            UpdateEmptySnapshotLocked();
        }
        NotifySnapshot();
    }

    private void UpdateEmptySnapshotLocked()
    {
        _latestSnapshot = new TelemetrySnapshotDto
        {
            ConnectionState = _state.ToString(),
            IsConnected = _state == TelemetryConnectionState.Connected,
            Endpoint = $"{_host}:{_port}",
            SdkVersion = "5.0.4",
            LastError = _lastError,
            RecentEvents = _recentEvents.ToList()
        };
    }

    private void NotifySnapshot()
    {
        var snap = GetLatestSnapshot();
        try { SnapshotUpdated?.Invoke(snap); } catch { }
        try { HudRelevantChanged?.Invoke(snap); } catch { }
    }

    private static TelemetryGaugeDto? ToGauge(Gauge? g) => g == null ? null : new TelemetryGaugeDto { Current = g.Current, Max = g.Max };
    private static TelemetryAvailabilityDto? ToAvail(Availability? a) => a == null ? null : new TelemetryAvailabilityDto { Enabled = a.Enabled, Active = a.Active };
    private static TelemetryAxisFeedbackDto? ToAxis(AxisFeedback? a) => a == null ? null : new TelemetryAxisFeedbackDto { Resistance = a.Resistance, Damping = a.Damping };
    private static TelemetryFeedbackAxesDto? ToAxes(FeedbackAxes? a) => a == null ? null : new TelemetryFeedbackAxesDto { X = ToAxis(a.X), Y = ToAxis(a.Y), Z = ToAxis(a.Z) };

    private static string FormatGameState(GameState s) => s switch
    {
        GameState.FrontEnd => "Hauptmenü",
        GameState.Loading => "Ladebildschirm",
        GameState.InGame => "Im Spiel",
        _ => "Unbekannt"
    };

    private static string FormatLocomotion(ActorLocomotionState l) => l switch
    {
        ActorLocomotionState.OnFoot => "Zu Fuß",
        ActorLocomotionState.Eva => "EVA (Schwerelos)",
        ActorLocomotionState.Seated => "Im Sitz",
        _ => "Unbekannt"
    };

    private static string FormatCrewRole(ActorCrewRole r) => r switch
    {
        ActorCrewRole.Pilot => "Pilot",
        ActorCrewRole.Gunner => "Geschützturm",
        ActorCrewRole.Crew => "Crew",
        _ => "—"
    };

    private static string FormatOperatorMode(ActorOperatorMode m) => m switch
    {
        ActorOperatorMode.Inactive => "Inaktiv",
        ActorOperatorMode.Flight => "Flug",
        ActorOperatorMode.Combat => "Kampf",
        ActorOperatorMode.Turret => "Turm",
        ActorOperatorMode.Missile => "Raketen",
        ActorOperatorMode.Scanning => "Scan",
        ActorOperatorMode.Mining => "Mining",
        ActorOperatorMode.QuantumNavigation => "Quantum-Nav",
        ActorOperatorMode.Refuel => "Betankung",
        ActorOperatorMode.Salvage => "Salvage",
        _ => "—"
    };

    private static string FormatVehicleType(VehicleType t) => t switch
    {
        VehicleType.Spaceship => "Raumschiff",
        VehicleType.Ground => "Bodenfahrzeug",
        VehicleType.Gravlev => "GravLev",
        VehicleType.Boat => "Boot",
        _ => "Fahrzeug"
    };

    private static string FormatMasterMode(VehicleMasterMode m) => m switch
    {
        VehicleMasterMode.Navigation => "NAV",
        VehicleMasterMode.Scm => "SCM",
        VehicleMasterMode.Stealth => "STEALTH",
        _ => "—"
    };

    private static string FormatQuantumState(QuantumTravelState s) => s switch
    {
        QuantumTravelState.Off => "Aus",
        QuantumTravelState.Idle => "Bereit",
        QuantumTravelState.Aligning => "Kalibrierung",
        QuantumTravelState.Traveling => "Im Sprung",
        QuantumTravelState.Cooldown => "Abkühlung",
        _ => "Aus"
    };

    private static string FormatDeployment(VehicleComponentDeploymentState d) => d switch
    {
        VehicleComponentDeploymentState.Retracted => "Eingefahren",
        VehicleComponentDeploymentState.Deploying => "Fährt aus",
        VehicleComponentDeploymentState.Deployed => "Ausgefahren",
        VehicleComponentDeploymentState.Retracting => "Fährt ein",
        _ => "—"
    };

    private static string FormatDoorOpen(VehicleDoorState.Types.DoorOpenState d) => d switch
    {
        VehicleDoorState.Types.DoorOpenState.Opened => "Offen",
        VehicleDoorState.Types.DoorOpenState.Closed => "Geschlossen",
        _ => "—"
    };

    private static string FormatDoorLock(VehicleDoorState.Types.DoorLockState d) => d switch
    {
        VehicleDoorState.Types.DoorLockState.Unlocked => "Entsperrt",
        VehicleDoorState.Types.DoorLockState.Locked => "Verriegelt",
        _ => "—"
    };

    private static string FormatAnnunciator(VehicleAnnunciator.Types.AnnunciatorState a) => a switch
    {
        VehicleAnnunciator.Types.AnnunciatorState.Nominal => "Nominal",
        VehicleAnnunciator.Types.AnnunciatorState.Off => "Off",
        VehicleAnnunciator.Types.AnnunciatorState.MinorFlashing => "MinorFlash",
        VehicleAnnunciator.Types.AnnunciatorState.MinorOn => "MinorOn",
        VehicleAnnunciator.Types.AnnunciatorState.MajorFlashing => "MajorFlash",
        VehicleAnnunciator.Types.AnnunciatorState.MajorOn => "MajorOn",
        _ => "Off"
    };

    private static string FormatGameEvent(GameEvent.Types.GameEventType e) => e switch
    {
        GameEvent.Types.GameEventType.ActorSpawn => "ActorSpawn",
        GameEvent.Types.GameEventType.ActorDead => "ActorDead",
        GameEvent.Types.GameEventType.ActorEnterSeat => "ActorEnterSeat",
        GameEvent.Types.GameEventType.ActorLeaveSeat => "ActorLeaveSeat",
        GameEvent.Types.GameEventType.ActorRespawn => "ActorRespawn",
        GameEvent.Types.GameEventType.ActorDowned => "ActorDowned",
        _ => "Unknown"
    };

    private static string FormatActionStatus(TriggerGameActionStatus s) => s switch
    {
        TriggerGameActionStatus.Ok => "Aktion erfolgreich ausgeführt.",
        TriggerGameActionStatus.UnknownAction => "Unbekannte Aktion.",
        TriggerGameActionStatus.MapInactive => "Aktion in der aktuellen Situation nicht verfügbar (z. B. Schiffsaktion zu Fuß).",
        TriggerGameActionStatus.RateLimited => "Rate-Limit aktiv — bitte kurz warten.",
        TriggerGameActionStatus.HoldNotAllowed => "Diese Aktion unterstützt kein Gedrückthalten (hold_ms).",
        TriggerGameActionStatus.Filtered => "Aktion aktuell vom Spiel blockiert (z. B. Menü/Cutscene).",
        _ => "Aktion fehlgeschlagen (ist Game Telemetry Actions im Spiel aktiviert?)."
    };

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        StopInternal();
    }
}
