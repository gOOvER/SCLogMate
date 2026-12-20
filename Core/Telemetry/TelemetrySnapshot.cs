using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SCLogMate.Core.Telemetry;

public enum TelemetryConnectionState
{
    Disabled,
    Disconnected,
    Connecting,
    Connected,
    AuthError,
    RateLimited,
    Unavailable
}

public sealed class TelemetryGaugeDto
{
    [JsonPropertyName("current")] public float Current { get; set; }
    [JsonPropertyName("max")] public float Max { get; set; }
    [JsonPropertyName("ratio")] public float Ratio => Max > 0.0001f ? Math.Clamp(Current / Max, 0f, 1f) : 0f;
}

public sealed class TelemetryAvailabilityDto
{
    [JsonPropertyName("enabled")] public bool Enabled { get; set; }
    [JsonPropertyName("active")] public bool Active { get; set; }
}

public sealed class TelemetryLocationNameDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("displayName")] public string DisplayName { get; set; } = "";
}

public sealed class TelemetryVitalsDto
{
    [JsonPropertyName("health")] public TelemetryGaugeDto? Health { get; set; }
    [JsonPropertyName("oxygen")] public TelemetryGaugeDto? Oxygen { get; set; }
    [JsonPropertyName("hunger")] public TelemetryGaugeDto? Hunger { get; set; }
    [JsonPropertyName("thirst")] public TelemetryGaugeDto? Thirst { get; set; }
    [JsonPropertyName("bodyTemperature")] public TelemetryGaugeDto? BodyTemperature { get; set; }
    [JsonPropertyName("heartRate")] public float HeartRate { get; set; }
    [JsonPropertyName("gravity")] public float Gravity { get; set; }
    [JsonPropertyName("pressure")] public float Pressure { get; set; }
    [JsonPropertyName("intoxicationLevel")] public int IntoxicationLevel { get; set; }
}

public sealed class TelemetryEnvironmentDto
{
    [JsonPropertyName("externalTemperature")] public float ExternalTemperature { get; set; }
    [JsonPropertyName("ambientRadiationRate")] public float AmbientRadiationRate { get; set; }
    [JsonPropertyName("breathableAtmosphere")] public bool BreathableAtmosphere { get; set; }
}

public sealed class TelemetryContractDto
{
    [JsonPropertyName("revision")] public uint Revision { get; set; }
    [JsonPropertyName("contractId")] public string ContractId { get; set; } = "";
    [JsonPropertyName("title")] public string Title { get; set; } = "";
    [JsonPropertyName("giverName")] public string GiverName { get; set; } = "";
    [JsonPropertyName("currentObjective")] public string? CurrentObjective { get; set; }
    [JsonPropertyName("objectivesCompleted")] public uint ObjectivesCompleted { get; set; }
    [JsonPropertyName("objectivesTotal")] public uint ObjectivesTotal { get; set; }
    [JsonPropertyName("endsAtUnixMs")] public long? EndsAtUnixMs { get; set; }
}

public sealed class TelemetryActorDto
{
    [JsonPropertyName("playerName")] public string PlayerName { get; set; } = "";
    [JsonPropertyName("uecBalance")] public long UecBalance { get; set; }
    [JsonPropertyName("crimeStat")] public uint CrimeStat { get; set; }
    [JsonPropertyName("locomotion")] public string Locomotion { get; set; } = "Unknown";
    [JsonPropertyName("crewRole")] public string CrewRole { get; set; } = "None";
    [JsonPropertyName("seatName")] public string SeatName { get; set; } = "";
    [JsonPropertyName("operatorMode")] public string? OperatorMode { get; set; }
    [JsonPropertyName("locationHierarchy")] public List<TelemetryLocationNameDto> LocationHierarchy { get; set; } = new();
    [JsonPropertyName("jurisdiction")] public TelemetryLocationNameDto? Jurisdiction { get; set; }
    [JsonPropertyName("armisticeZone")] public bool ArmisticeZone { get; set; }
    [JsonPropertyName("trackedContract")] public TelemetryContractDto? TrackedContract { get; set; }
    [JsonPropertyName("vitals")] public TelemetryVitalsDto? Vitals { get; set; }
    [JsonPropertyName("environment")] public TelemetryEnvironmentDto? Environment { get; set; }
}

public sealed class TelemetryQuantumDto
{
    [JsonPropertyName("state")] public string State { get; set; } = "Off";
    [JsonPropertyName("spoolRatio")] public float SpoolRatio { get; set; }
    [JsonPropertyName("calibrationRatio")] public float CalibrationRatio { get; set; }
    [JsonPropertyName("destinationId")] public string? DestinationId { get; set; }
    [JsonPropertyName("destinationName")] public string? DestinationName { get; set; }
    [JsonPropertyName("etaSeconds")] public float? EtaSeconds { get; set; }
    [JsonPropertyName("remainingDistanceM")] public double? RemainingDistanceM { get; set; }
}

public sealed class TelemetryPowerDto
{
    [JsonPropertyName("powerplants")] public bool Powerplants { get; set; }
    [JsonPropertyName("engines")] public bool Engines { get; set; }
    [JsonPropertyName("weapons")] public bool Weapons { get; set; }
    [JsonPropertyName("coolers")] public bool Coolers { get; set; }
    [JsonPropertyName("lifeSupport")] public bool LifeSupport { get; set; }
    [JsonPropertyName("gravityGenerators")] public bool GravityGenerators { get; set; }
    [JsonPropertyName("sensors")] public bool Sensors { get; set; }
    [JsonPropertyName("shieldGenerators")] public bool ShieldGenerators { get; set; }
    [JsonPropertyName("shieldEmitters")] public bool ShieldEmitters { get; set; }
}

public sealed class TelemetryAnnunciatorsDto
{
    [JsonPropertyName("pwr")] public string Pwr { get; set; } = "Nominal";
    [JsonPropertyName("wpn")] public string Wpn { get; set; } = "Nominal";
    [JsonPropertyName("thr")] public string Thr { get; set; } = "Nominal";
    [JsonPropertyName("shld")] public string Shld { get; set; } = "Nominal";
    [JsonPropertyName("cool")] public string Cool { get; set; } = "Nominal";
    [JsonPropertyName("qdrv")] public string Qdrv { get; set; } = "Nominal";
    [JsonPropertyName("radr")] public string Radr { get; set; } = "Nominal";
    [JsonPropertyName("prox")] public string Prox { get; set; } = "Nominal";
    [JsonPropertyName("hit")] public string Hit { get; set; } = "Nominal";
    [JsonPropertyName("misl")] public string Misl { get; set; } = "Nominal";
}

public sealed class TelemetryFlightInstrumentsDto
{
    [JsonPropertyName("speed")] public float Speed { get; set; }
    [JsonPropertyName("hydrogenFuel")] public float HydrogenFuel { get; set; }
    [JsonPropertyName("quantumFuel")] public float? QuantumFuel { get; set; }
    [JsonPropertyName("gMeterCurrent")] public float? GMeterCurrent { get; set; }
    [JsonPropertyName("gMeterMax")] public float? GMeterMax { get; set; }
    [JsonPropertyName("boostEngaged")] public bool BoostEngaged { get; set; }
    [JsonPropertyName("boostOutput")] public float BoostOutput { get; set; }
    [JsonPropertyName("boostReserves")] public float BoostReserves { get; set; }
    [JsonPropertyName("boostCritical")] public bool BoostCritical { get; set; }
    [JsonPropertyName("altitude")] public float? Altitude { get; set; }
    [JsonPropertyName("radarAltitude")] public float RadarAltitude { get; set; }
    [JsonPropertyName("verticalSpeed")] public float VerticalSpeed { get; set; }
    [JsonPropertyName("atmosphericDensity")] public float AtmosphericDensity { get; set; }
    [JsonPropertyName("heading")] public float Heading { get; set; }
}

public sealed class TelemetryFlightSettingsDto
{
    [JsonPropertyName("coupled")] public TelemetryAvailabilityDto? Coupled { get; set; }
    [JsonPropertyName("esp")] public TelemetryAvailabilityDto? Esp { get; set; }
    [JsonPropertyName("gravityComp")] public TelemetryAvailabilityDto? GravityComp { get; set; }
    [JsonPropertyName("gSafe")] public TelemetryAvailabilityDto? GSafe { get; set; }
    [JsonPropertyName("cruiseMode")] public TelemetryAvailabilityDto? CruiseMode { get; set; }
    [JsonPropertyName("spacebrakeEnablesBoost")] public bool SpacebrakeEnablesBoost { get; set; }
    [JsonPropertyName("speedLimiter")] public TelemetryAvailabilityDto? SpeedLimiter { get; set; }
    [JsonPropertyName("proximityAssist")] public TelemetryAvailabilityDto? ProximityAssist { get; set; }
    [JsonPropertyName("proximityAssistLanding")] public TelemetryAvailabilityDto? ProximityAssistLanding { get; set; }
    [JsonPropertyName("stability")] public TelemetryAvailabilityDto? Stability { get; set; }
    [JsonPropertyName("ifcsCore")] public TelemetryAvailabilityDto? IfcsCore { get; set; }
    [JsonPropertyName("advancedHudScm")] public bool AdvancedHudScm { get; set; }
    [JsonPropertyName("advancedHudNav")] public bool AdvancedHudNav { get; set; }
    [JsonPropertyName("advancedHudLabels")] public bool AdvancedHudLabels { get; set; }
    [JsonPropertyName("coursePrediction")] public bool CoursePrediction { get; set; }
    [JsonPropertyName("windComp")] public TelemetryAvailabilityDto? WindComp { get; set; }
    [JsonPropertyName("gSafeDisabledByBoost")] public bool GSafeDisabledByBoost { get; set; }
    [JsonPropertyName("commandBehaviour")] public TelemetryAvailabilityDto? CommandBehaviour { get; set; }
    [JsonPropertyName("nightVision")] public bool NightVision { get; set; }
}

public sealed class TelemetryVehicleDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("className")] public string ClassName { get; set; } = "";
    [JsonPropertyName("manufacturer")] public string Manufacturer { get; set; } = "";
    [JsonPropertyName("type")] public string Type { get; set; } = "Spaceship";
    [JsonPropertyName("lightsEnabled")] public bool LightsEnabled { get; set; }
    [JsonPropertyName("health")] public float? Health { get; set; }
    [JsonPropertyName("doorOpenState")] public string? DoorOpenState { get; set; }
    [JsonPropertyName("doorLockState")] public string? DoorLockState { get; set; }
    [JsonPropertyName("shieldLevel")] public float? ShieldLevel { get; set; }
    [JsonPropertyName("shieldFaces")] public List<float> ShieldFaces { get; set; } = new();
    [JsonPropertyName("masterMode")] public string? MasterMode { get; set; }
    [JsonPropertyName("masterModeSpooled")] public bool MasterModeSpooled { get; set; }
    [JsonPropertyName("isLanded")] public bool IsLanded { get; set; }
    [JsonPropertyName("gear")] public string? Gear { get; set; }
    [JsonPropertyName("vtol")] public string? Vtol { get; set; }
    [JsonPropertyName("transformation")] public string? Transformation { get; set; }
    [JsonPropertyName("power")] public TelemetryPowerDto? Power { get; set; }
    [JsonPropertyName("annunciators")] public TelemetryAnnunciatorsDto? Annunciators { get; set; }
    [JsonPropertyName("quantumTravel")] public TelemetryQuantumDto? QuantumTravel { get; set; }
    [JsonPropertyName("instruments")] public TelemetryFlightInstrumentsDto? Instruments { get; set; }
    [JsonPropertyName("flightSettings")] public TelemetryFlightSettingsDto? FlightSettings { get; set; }
}

public sealed class TelemetryWeaponDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("isPowered")] public bool IsPowered { get; set; }
    [JsonPropertyName("readyToFire")] public bool ReadyToFire { get; set; }
    [JsonPropertyName("containedInPreset")] public bool ContainedInPreset { get; set; }
}

public sealed class TelemetryCountermeasureDto
{
    [JsonPropertyName("type")] public string Type { get; set; } = "";
    [JsonPropertyName("amount")] public uint Amount { get; set; }
}

public sealed class TelemetryWeaponsDto
{
    [JsonPropertyName("presetIndex")] public uint PresetIndex { get; set; }
    [JsonPropertyName("presetName")] public string PresetName { get; set; } = "";
    [JsonPropertyName("fallbackConvergenceDistance")] public bool FallbackConvergenceDistance { get; set; }
    [JsonPropertyName("magnifiedUi")] public bool MagnifiedUi { get; set; }
    [JsonPropertyName("precisionLines")] public bool PrecisionLines { get; set; }
    [JsonPropertyName("gimbalsLocked")] public bool GimbalsLocked { get; set; }
    [JsonPropertyName("staggeredFire")] public bool StaggeredFire { get; set; }
    [JsonPropertyName("useLagPips")] public bool UseLagPips { get; set; }
    [JsonPropertyName("useSinglePips")] public bool UseSinglePips { get; set; }
    [JsonPropertyName("useFadingPips")] public bool UseFadingPips { get; set; }
    [JsonPropertyName("weapons")] public List<TelemetryWeaponDto> Weapons { get; set; } = new();
    [JsonPropertyName("countermeasures")] public List<TelemetryCountermeasureDto> Countermeasures { get; set; } = new();
}

public sealed class TelemetryAxisFeedbackDto
{
    [JsonPropertyName("resistance")] public float Resistance { get; set; }
    [JsonPropertyName("damping")] public float Damping { get; set; }
}

public sealed class TelemetryFeedbackAxesDto
{
    [JsonPropertyName("x")] public TelemetryAxisFeedbackDto? X { get; set; }
    [JsonPropertyName("y")] public TelemetryAxisFeedbackDto? Y { get; set; }
    [JsonPropertyName("z")] public TelemetryAxisFeedbackDto? Z { get; set; }
}

public sealed class TelemetryForceFeedbackDto
{
    [JsonPropertyName("angular")] public TelemetryFeedbackAxesDto? Angular { get; set; }
    [JsonPropertyName("linear")] public TelemetryFeedbackAxesDto? Linear { get; set; }
    [JsonPropertyName("gunfire")] public float Gunfire { get; set; }
    [JsonPropertyName("stickShaker")] public float StickShaker { get; set; }
}

public sealed class TelemetryDebugDto
{
    [JsonPropertyName("fps")] public float Fps { get; set; }
    [JsonPropertyName("frameTimeMs")] public float FrameTimeMs { get; set; }
    [JsonPropertyName("mainThreadMs")] public float MainThreadMs { get; set; }
    [JsonPropertyName("renderThreadMs")] public float RenderThreadMs { get; set; }
    [JsonPropertyName("gpuMs")] public float? GpuMs { get; set; }
    [JsonPropertyName("vramUsedMb")] public uint? VramUsedMb { get; set; }
    [JsonPropertyName("vramBudgetMb")] public uint? VramBudgetMb { get; set; }
    [JsonPropertyName("pingMs")] public float? PingMs { get; set; }
    [JsonPropertyName("packetLossPercent")] public float? PacketLossPercent { get; set; }
    [JsonPropertyName("bitsPerSecondIn")] public uint? BitsPerSecondIn { get; set; }
    [JsonPropertyName("bitsPerSecondOut")] public uint? BitsPerSecondOut { get; set; }
    [JsonPropertyName("serverFps")] public float? ServerFps { get; set; }
    [JsonPropertyName("serverMinFrameTimeMs")] public float? ServerMinFrameTimeMs { get; set; }
    [JsonPropertyName("serverMaxFrameTimeMs")] public float? ServerMaxFrameTimeMs { get; set; }
    [JsonPropertyName("serverHitchCount")] public uint? ServerHitchCount { get; set; }
    [JsonPropertyName("universeTimeUnixMs")] public long UniverseTimeUnixMs { get; set; }
    [JsonPropertyName("shardId")] public string? ShardId { get; set; }
    [JsonPropertyName("shardName")] public string? ShardName { get; set; }
}

public sealed class TelemetrySnapshotDto
{
    [JsonPropertyName("connectionState")] public string ConnectionState { get; set; } = "Disconnected";
    [JsonPropertyName("isConnected")] public bool IsConnected { get; set; }
    [JsonPropertyName("endpoint")] public string Endpoint { get; set; } = "127.0.0.1:2942";
    [JsonPropertyName("sdkVersion")] public string SdkVersion { get; set; } = "5.0.4";
    [JsonPropertyName("lastError")] public string? LastError { get; set; }
    [JsonPropertyName("sequence")] public ulong Sequence { get; set; }
    [JsonPropertyName("gameTimeUnixMs")] public long GameTimeUnixMs { get; set; }
    [JsonPropertyName("streamHz")] public double StreamHz { get; set; }
    [JsonPropertyName("gameState")] public string GameState { get; set; } = "Unknown";
    [JsonPropertyName("menuOpen")] public bool MenuOpen { get; set; }
    [JsonPropertyName("gameMode")] public string GameMode { get; set; } = "";
    [JsonPropertyName("debug")] public TelemetryDebugDto? Debug { get; set; }
    [JsonPropertyName("actor")] public TelemetryActorDto? Actor { get; set; }
    [JsonPropertyName("vehicle")] public TelemetryVehicleDto? Vehicle { get; set; }
    [JsonPropertyName("weapons")] public TelemetryWeaponsDto? Weapons { get; set; }
    [JsonPropertyName("turretLightAmplification")] public bool? TurretLightAmplification { get; set; }
    [JsonPropertyName("forceFeedback")] public TelemetryForceFeedbackDto? ForceFeedback { get; set; }
    [JsonPropertyName("recentEvents")] public List<string> RecentEvents { get; set; } = new();
}

public sealed class TriggerableActionDto
{
    [JsonPropertyName("actionName")] public string ActionName { get; set; } = "";
    [JsonPropertyName("category")] public string Category { get; set; } = "";
    [JsonPropertyName("holdable")] public bool Holdable { get; set; }
}

public sealed class TriggerActionResultDto
{
    [JsonPropertyName("success")] public bool Success { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = "";
    [JsonPropertyName("message")] public string Message { get; set; } = "";
}
