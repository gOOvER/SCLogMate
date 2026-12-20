import React, { useEffect, useMemo, useState } from 'react';
import {
  AlertTriangle,
  CheckCircle2,
  Cpu,
  Crosshair,
  Download,
  Heart,
  Key,
  Play,
  Radio,
  RefreshCw,
  Rocket,
  Search,
  Settings,
  ShieldAlert,
  Sparkles,
  Thermometer,
  Unplug,
  Wind,
  Zap,
} from 'lucide-react';
import {
  bridge,
  TelemetrySnapshotDto,
  TriggerableActionDto,
  TriggerActionResultDto,
} from '../services/photinoBridge';

interface TelemetryViewProps {
  snapshot: TelemetrySnapshotDto | null;
  onNavigateSettings?: () => void;
}

const GaugeBar: React.FC<{ label: string; value?: number | null; display?: string; color?: string }> = ({
  label,
  value,
  display,
  color = 'bg-cyan-400',
}) => {
  const pct = value != null ? Math.max(0, Math.min(100, Math.round(value * 100))) : 0;
  return (
    <div className="space-y-1">
      <div className="flex items-center justify-between text-[11px] font-mono">
        <span className="text-slate-400">{label}</span>
        <span className="text-slate-200 font-semibold">{display ?? `${pct}%`}</span>
      </div>
      <div className="h-1.5 w-full rounded-full bg-slate-900 overflow-hidden border border-slate-800/80">
        <div className={`h-full transition-all duration-200 ${color}`} style={{ width: `${pct}%` }} />
      </div>
    </div>
  );
};

const annunciatorClass = (state?: string) => {
  switch (state) {
    case 'Nominal':
      return 'bg-emerald-950/50 border-emerald-500/40 text-emerald-300';
    case 'MinorOn':
      return 'bg-amber-950/60 border-amber-500/60 text-amber-300';
    case 'MinorFlash':
      return 'bg-amber-950/70 border-amber-400 text-amber-200 animate-pulse';
    case 'MajorOn':
      return 'bg-rose-950/70 border-rose-500/70 text-rose-300';
    case 'MajorFlash':
      return 'bg-rose-950/90 border-rose-400 text-rose-200 animate-pulse';
    default:
      return 'bg-slate-900/60 border-slate-800 text-slate-500';
  }
};

export const TelemetryView: React.FC<TelemetryViewProps> = ({ snapshot, onNavigateSettings }) => {
  const [live, setLive] = useState<TelemetrySnapshotDto | null>(snapshot);
  const [passphraseInput, setPassphraseInput] = useState('');
  const [hostInput, setHostInput] = useState('127.0.0.1');
  const [portInput, setPortInput] = useState(2942);
  const [statusMsg, setStatusMsg] = useState<{ text: string; ok: boolean } | null>(null);
  const [busy, setBusy] = useState(false);

  // Triggerable Game Actions
  const [actions, setActions] = useState<TriggerableActionDto[]>([]);
  const [actionsLoading, setActionsLoading] = useState(false);
  const [actionsError, setActionsError] = useState<string | null>(null);
  const [actionSearch, setActionSearch] = useState('');
  const [selectedCategory, setSelectedCategory] = useState<string>('ALL');
  const [holdMs, setHoldMs] = useState<number>(0);
  const [lastActionResult, setLastActionResult] = useState<string | null>(null);

  // Official CIG SDK version check
  const [sdkStatus, setSdkStatus] = useState<{
    currentTag: string;
    latestTag?: string | null;
    updateAvailable: boolean;
    releaseUrl: string;
    docsUrl: string;
  } | null>(null);
  const [sdkChecking, setSdkChecking] = useState(false);

  const checkSdkVersion = async (force = false) => {
    setSdkChecking(true);
    try {
      const res = await bridge.sendRequest<any>('telemetry_check_sdk_version', { force });
      if (res) setSdkStatus(res);
    } catch {
      // ignore offline
    } finally {
      setSdkChecking(false);
    }
  };

  useEffect(() => {
    if (snapshot) setLive(snapshot);
  }, [snapshot]);

  useEffect(() => {
    bridge.sendRequest<TelemetrySnapshotDto>('get_telemetry_snapshot').then((res) => {
      if (res) setLive(res);
    }).catch(() => {});

    bridge.sendRequest<any>('get_settings').then((s) => {
      if (s?.telemetryHost) setHostInput(s.telemetryHost);
      if (s?.telemetryPort) setPortInput(s.telemetryPort);
    }).catch(() => {});

    checkSdkVersion(false);
  }, []);

  const loadActions = async () => {
    setActionsLoading(true);
    setActionsError(null);
    try {
      const res = await bridge.sendRequest<{ success: boolean; actions: TriggerableActionDto[]; error?: string }>(
        'telemetry_list_actions'
      );
      if (res?.success) {
        setActions(res.actions || []);
      } else {
        setActionsError(res?.error || 'Aktionen konnten nicht geladen werden.');
      }
    } catch (e: any) {
      setActionsError(e?.message || 'Fehler beim Abrufen der Aktionen.');
    } finally {
      setActionsLoading(false);
    }
  };

  useEffect(() => {
    if (live?.isConnected && actions.length === 0 && !actionsLoading) {
      loadActions();
    }
  }, [live?.isConnected]);

  const handleConnect = async () => {
    setBusy(true);
    setStatusMsg(null);
    try {
      const res = await bridge.sendRequest<TelemetrySnapshotDto>('telemetry_connect', {
        host: hostInput,
        port: Number(portInput) || 2942,
        passphrase: passphraseInput.trim() || undefined,
        enabled: true,
      });
      if (res) setLive(res);
      setPassphraseInput('');
      setStatusMsg({ text: 'Verbindung zur Star Citizen Telemetry API gestartet.', ok: true });
    } catch (e: any) {
      setStatusMsg({ text: e?.message || 'Verbindung fehlgeschlagen.', ok: false });
    } finally {
      setBusy(false);
    }
  };

  const handleDisconnect = async () => {
    setBusy(true);
    try {
      const res = await bridge.sendRequest<TelemetrySnapshotDto>('telemetry_disconnect');
      if (res) setLive(res);
      setStatusMsg({ text: 'Telemetry-Verbindung getrennt.', ok: true });
    } finally {
      setBusy(false);
    }
  };

  const handleImportUserCfg = async () => {
    setBusy(true);
    try {
      const res = await bridge.sendRequest<{ success: boolean; message: string }>('telemetry_import_user_cfg');
      setStatusMsg({ text: res?.message || 'Import abgeschlossen.', ok: !!res?.success });
    } finally {
      setBusy(false);
    }
  };

  const handleApplyUserCfg = async () => {
    setBusy(true);
    try {
      const res = await bridge.sendRequest<{ success: boolean; message: string }>('telemetry_apply_user_cfg', {
        passphrase: passphraseInput.trim() || undefined,
        streamIntervalMs: 50,
        debugInfoEnabled: true,
        actionsEnabled: true,
      });
      setStatusMsg({ text: res?.message || 'user.cfg aktualisiert.', ok: !!res?.success });
    } finally {
      setBusy(false);
    }
  };

  const handleTriggerAction = async (act: TriggerableActionDto) => {
    setLastActionResult(`Sende ${act.actionName}...`);
    try {
      const res = await bridge.sendRequest<TriggerActionResultDto>('telemetry_trigger_action', {
        actionName: act.actionName,
        holdMs: act.holdable && holdMs > 0 ? holdMs : undefined,
      });
      setLastActionResult(`${act.actionName}: ${res?.message || res?.status}`);
    } catch (e: any) {
      setLastActionResult(`${act.actionName}: Fehler (${e?.message || 'unbekannt'})`);
    }
  };

  const categories = useMemo(() => {
    const set = new Set<string>();
    actions.forEach((a) => set.add(a.category || 'Allgemein'));
    return ['ALL', ...Array.from(set).sort()];
  }, [actions]);

  const filteredActions = useMemo(() => {
    const q = actionSearch.trim().toLowerCase();
    return actions.filter((a) => {
      if (selectedCategory !== 'ALL' && (a.category || 'Allgemein') !== selectedCategory) return false;
      if (q && !a.actionName.toLowerCase().includes(q) && !(a.category || '').toLowerCase().includes(q)) return false;
      return true;
    });
  }, [actions, selectedCategory, actionSearch]);

  const isConnected = !!live?.isConnected;
  const actor = live?.actor;
  const vehicle = live?.vehicle;
  const weapons = live?.weapons;
  const debug = live?.debug;

  return (
    <div className="h-full overflow-y-auto p-5 space-y-5 bg-[#020712]">
      {/* Header / Connection Banner */}
      <div className="flex flex-wrap items-center justify-between gap-4 bg-[#051122]/90 border border-cyan-950/80 rounded-xl p-4 shadow-lg">
        <div className="flex items-center gap-3">
          <div
            className={`w-10 h-10 rounded-lg flex items-center justify-center border ${
              isConnected
                ? 'bg-emerald-950/50 border-emerald-500/50 text-emerald-400 shadow-[0_0_15px_rgba(16,185,129,0.25)]'
                : live?.connectionState === 'AuthError'
                ? 'bg-amber-950/50 border-amber-500/50 text-amber-400'
                : 'bg-slate-900/80 border-slate-800 text-slate-400'
            }`}
          >
            <Radio className={`w-5 h-5 ${isConnected ? 'animate-pulse' : ''}`} />
          </div>
          <div>
            <div className="flex items-center gap-2">
              <h2 className="text-base font-bold text-slate-100 tracking-wide">
                Star Citizen Telemetry API <span className="text-cyan-400 font-mono text-xs">SDK {live?.sdkVersion || '5.0.4'} · gRPC</span>
              </h2>
              {sdkStatus?.updateAvailable ? (
                <button
                  onClick={() => bridge.openExternalUrl(sdkStatus.releaseUrl)}
                  className="px-2 py-0.5 rounded text-[10px] font-mono font-bold border bg-amber-950/70 border-amber-500/60 text-amber-300 hover:bg-amber-900/70 transition cursor-pointer animate-pulse"
                  title={`Neue CIG SDK Version verfügbar: ${sdkStatus.latestTag} (aktuell: ${sdkStatus.currentTag})`}
                >
                  ⬆ Neues CIG SDK: {sdkStatus.latestTag}
                </button>
              ) : (
                <button
                  onClick={() => checkSdkVersion(true)}
                  disabled={sdkChecking}
                  className="px-2 py-0.5 rounded text-[10px] font-mono border bg-slate-900/80 border-slate-700/80 text-slate-400 hover:text-cyan-300 hover:border-cyan-700/60 transition cursor-pointer"
                  title="Auf neue offizielle Star Citizen SDK Releases (cig-oss/starcitizen-sdk) prüfen"
                >
                  {sdkChecking ? 'SDK prüfen...' : sdkStatus?.latestTag ? `SDK aktuell (${sdkStatus.latestTag})` : 'SDK prüfen'}
                </button>
              )}
              <span
                className={`px-2 py-0.5 rounded text-[10px] font-mono font-bold border ${
                  isConnected
                    ? 'bg-emerald-950/60 border-emerald-500/50 text-emerald-300'
                    : live?.connectionState === 'AuthError'
                    ? 'bg-amber-950/60 border-amber-500/50 text-amber-300'
                    : 'bg-slate-900 border-slate-700 text-slate-400'
                }`}
              >
                {isConnected ? `LIVE · ${(live?.streamHz ?? 0).toFixed(1)} Hz` : live?.connectionState || 'Offline'}
              </span>
            </div>
            <div className="text-xs font-mono text-slate-400 mt-0.5 flex flex-wrap items-center gap-3">
              <span>Endpoint: <strong className="text-slate-200">{live?.endpoint || `${hostInput}:${portInput}`}</strong></span>
              {isConnected && (
                <>
                  <span>Status: <strong className="text-cyan-300">{live?.gameState}</strong></span>
                  {live?.gameMode && <span>Modus: <strong className="text-slate-200">{live.gameMode}</strong></span>}
                  <span>Frame #{live?.sequence ?? 0}</span>
                </>
              )}
            </div>
          </div>
        </div>

        <div className="flex items-center gap-2">
          {isConnected ? (
            <button
              onClick={handleDisconnect}
              disabled={busy}
              className="flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-rose-950/50 hover:bg-rose-900/60 border border-rose-500/40 text-rose-300 text-xs font-semibold transition cursor-pointer"
            >
              <Unplug className="w-3.5 h-3.5" /> Trennen
            </button>
          ) : (
            <button
              onClick={handleConnect}
              disabled={busy}
              className="flex items-center gap-1.5 px-3.5 py-1.5 rounded-lg bg-cyan-600 hover:bg-cyan-500 text-slate-950 text-xs font-bold transition cursor-pointer"
            >
              <Play className="w-3.5 h-3.5" /> Verbinden
            </button>
          )}
          {onNavigateSettings && (
            <button
              onClick={onNavigateSettings}
              className="flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-slate-900 hover:bg-slate-800 border border-slate-700 text-slate-300 text-xs font-semibold transition cursor-pointer"
            >
              <Settings className="w-3.5 h-3.5" /> API-Einstellungen
            </button>
          )}
        </div>
      </div>

      {live?.lastError && !isConnected && (
        <div className="flex items-center gap-2.5 px-4 py-3 rounded-lg bg-amber-950/40 border border-amber-500/40 text-amber-200 text-xs font-mono">
          <AlertTriangle className="w-4 h-4 text-amber-400 shrink-0" />
          <span>{live.lastError}</span>
        </div>
      )}

      {statusMsg && (
        <div
          className={`flex items-center gap-2 px-4 py-2.5 rounded-lg border text-xs font-mono ${
            statusMsg.ok
              ? 'bg-emerald-950/40 border-emerald-500/40 text-emerald-300'
              : 'bg-rose-950/40 border-rose-500/40 text-rose-300'
          }`}
        >
          {statusMsg.ok ? <CheckCircle2 className="w-4 h-4" /> : <AlertTriangle className="w-4 h-4" />}
          <span>{statusMsg.text}</span>
        </div>
      )}

      {/* Quick Connect / Setup Card when not connected */}
      {!isConnected && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
          <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-5 space-y-4">
            <h3 className="text-sm font-bold text-cyan-300 flex items-center gap-2">
              <Key className="w-4 h-4" /> Schnellverbindung (gRPC Passphrase)
            </h3>
            <p className="text-xs text-slate-400 leading-relaxed">
              Aktiviere in Star Citizen unter <strong className="text-slate-200">Optionen → Comms, FOIP, VR &amp; Head Tracking → Game Telemetry = Yes</strong> und kopiere die dort angezeigte Passphrase hier hinein. Die Passphrase wird lokal mit Windows DPAPI verschlüsselt gespeichert.
            </p>
            <div className="grid grid-cols-3 gap-2.5">
              <div className="col-span-2">
                <label className="block text-[10px] font-mono uppercase text-slate-400 mb-1">Host</label>
                <input
                  type="text"
                  value={hostInput}
                  onChange={(e) => setHostInput(e.target.value)}
                  className="w-full px-3 py-1.5 rounded bg-[#030814] border border-cyan-950 text-xs font-mono text-slate-100 focus:border-cyan-500 outline-none"
                />
              </div>
              <div>
                <label className="block text-[10px] font-mono uppercase text-slate-400 mb-1">Port</label>
                <input
                  type="number"
                  value={portInput}
                  onChange={(e) => setPortInput(Number(e.target.value))}
                  className="w-full px-3 py-1.5 rounded bg-[#030814] border border-cyan-950 text-xs font-mono text-slate-100 focus:border-cyan-500 outline-none"
                />
              </div>
            </div>
            <div>
              <label className="block text-[10px] font-mono uppercase text-slate-400 mb-1">Game Telemetry Passphrase</label>
              <input
                type="password"
                autoComplete="new-password"
                placeholder="Passphrase aus Star Citizen einfügen..."
                value={passphraseInput}
                onChange={(e) => setPassphraseInput(e.target.value)}
                className="w-full px-3 py-2 rounded bg-[#030814] border border-cyan-950 text-xs font-mono text-slate-100 focus:border-cyan-500 outline-none"
              />
            </div>
            <div className="flex flex-wrap gap-2">
              <button
                onClick={handleConnect}
                disabled={busy}
                className="flex items-center gap-1.5 px-4 py-2 rounded-lg bg-cyan-500 hover:bg-cyan-400 text-slate-950 text-xs font-bold transition cursor-pointer"
              >
                <Play className="w-3.5 h-3.5" /> Speichern &amp; Verbinden
              </button>
              <button
                onClick={handleImportUserCfg}
                disabled={busy}
                className="flex items-center gap-1.5 px-3 py-2 rounded-lg bg-slate-900 hover:bg-slate-800 border border-cyan-900/60 text-cyan-300 text-xs font-semibold transition cursor-pointer"
              >
                <Download className="w-3.5 h-3.5" /> Aus user.cfg importieren
              </button>
            </div>
          </div>

          <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-5 space-y-4">
            <h3 className="text-sm font-bold text-amber-300 flex items-center gap-2">
              <Sparkles className="w-4 h-4" /> 1-Klick user.cfg Einrichtung
            </h3>
            <p className="text-xs text-slate-400 leading-relaxed">
              SCLogMate kann alle offiziellen CIG Telemetry-Variablen automatisch in deine <code className="text-cyan-300">StarCitizen\LIVE\user.cfg</code> schreiben (inkl. 20 Hz Stream, Debug-Statistiken für Server-FPS/Ping/Shard &amp; Game Actions).
            </p>
            <pre className="p-3 rounded-lg bg-[#020610] border border-slate-800 text-[11px] font-mono text-cyan-200/90 overflow-x-auto">
{`server.game.telemetry.enabled = 1
server.game.telemetry.stream.interval.ms = 50
server.game.telemetry.debug.displayinfo = 1
server.game.telemetry.trigger.actions.enabled = 1`}
            </pre>
            <button
              onClick={handleApplyUserCfg}
              disabled={busy}
              className="flex items-center gap-1.5 px-4 py-2 rounded-lg bg-amber-500/20 hover:bg-amber-500/30 border border-amber-500/50 text-amber-200 text-xs font-bold transition cursor-pointer"
            >
              <Zap className="w-3.5 h-3.5" /> Automatisch in user.cfg eintragen
            </button>
          </div>
        </div>
      )}

      {/* LIVE TELEMETRY GRID */}
      {isConnected && (
        <div className="grid grid-cols-1 xl:grid-cols-3 gap-4">
          {/* 1. ACTOR VITALS & ENVIRONMENT */}
          <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-4 space-y-4">
            <div className="flex items-center justify-between">
              <h3 className="text-xs font-mono font-bold uppercase tracking-wider text-cyan-300 flex items-center gap-2">
                <Heart className="w-4 h-4 text-rose-400" /> Pilot &amp; Vitalwerte
              </h3>
              {actor && (
                <span className="px-2 py-0.5 rounded bg-cyan-950/60 border border-cyan-800/60 text-[10px] font-mono text-cyan-200">
                  {actor.locomotion} {actor.operatorMode ? `· ${actor.operatorMode}` : ''}
                </span>
              )}
            </div>

            {actor ? (
              <>
                <div className="grid grid-cols-2 gap-2 text-xs font-mono">
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">PILOT</div>
                    <div className="text-slate-100 font-bold truncate">{actor.playerName || '—'}</div>
                  </div>
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">LIVE KONTOSTAND</div>
                    <div className="text-amber-300 font-bold">
                      {new Intl.NumberFormat('de-DE').format(actor.uecBalance)} aUEC
                    </div>
                  </div>
                </div>

                {actor.locationHierarchy.length > 0 && (
                  <div className="text-[11px] font-mono text-cyan-200/90 bg-[#030814] px-2.5 py-1.5 rounded border border-slate-800/80 truncate" title={actor.locationHierarchy.map(l => `${l.displayName} (${l.id})`).join(' › ')}>
                    {actor.locationHierarchy.map((l) => l.displayName).join(' › ')}
                    {actor.jurisdiction?.displayName ? ` · ${actor.jurisdiction.displayName}` : ''}
                    {actor.armisticeZone ? ' · 🛡 Armistice' : ' · ⚔ Waffen frei'}
                  </div>
                )}

                {(actor.seatName || (actor.crewRole && actor.crewRole !== '—')) && (
                  <div className="flex flex-wrap gap-1.5 text-[10px] font-mono">
                    {actor.crewRole && actor.crewRole !== '—' && (
                      <span className="px-2 py-0.5 rounded bg-slate-900 border border-slate-700 text-slate-200">
                        Rolle: {actor.crewRole}
                      </span>
                    )}
                    {actor.seatName && (
                      <span className="px-2 py-0.5 rounded bg-slate-900 border border-slate-700 text-cyan-300 truncate max-w-full">
                        Sitz: {actor.seatName}
                      </span>
                    )}
                  </div>
                )}

                {actor.vitals && (
                  <div className="space-y-2.5">
                    <GaugeBar label="Gesundheit" value={actor.vitals.health?.ratio} color="bg-emerald-400" />
                    <GaugeBar label="Sauerstoff (O₂)" value={actor.vitals.oxygen?.ratio} color="bg-cyan-400" />
                    <GaugeBar label="Ernährung" value={actor.vitals.hunger?.ratio} color="bg-amber-400" />
                    <GaugeBar label="Hydration" value={actor.vitals.thirst?.ratio} color="bg-sky-400" />
                    <div className="grid grid-cols-4 gap-1.5 pt-1 text-[10px] font-mono">
                      <div className="bg-[#030814] p-1.5 rounded border border-slate-800/70 text-center">
                        <div className="text-slate-500 text-[9px]">PULS</div>
                        <div className="text-rose-300 font-bold">{Math.round(actor.vitals.heartRate)}</div>
                      </div>
                      <div className="bg-[#030814] p-1.5 rounded border border-slate-800/70 text-center">
                        <div className="text-slate-500 text-[9px]">TEMP</div>
                        <div className="text-cyan-200 font-bold">
                          {(actor.vitals.bodyTemperature?.current ?? 37).toFixed(1)}°
                        </div>
                      </div>
                      <div className="bg-[#030814] p-1.5 rounded border border-slate-800/70 text-center">
                        <div className="text-slate-500 text-[9px]">GRAV</div>
                        <div className="text-slate-200 font-bold">{actor.vitals.gravity.toFixed(2)}G</div>
                      </div>
                      <div className="bg-[#030814] p-1.5 rounded border border-slate-800/70 text-center">
                        <div className="text-slate-500 text-[9px]">DRUCK</div>
                        <div className="text-slate-200 font-bold">{actor.vitals.pressure.toFixed(2)}atm</div>
                      </div>
                    </div>
                  </div>
                )}

                {actor.environment && (
                  <div className="flex flex-wrap items-center gap-1.5 pt-1 text-[10px] font-mono">
                    <span className="flex items-center gap-1 px-2 py-1 rounded bg-[#030814] border border-slate-800 text-slate-300">
                      <Thermometer className="w-3 h-3 text-amber-400" />
                      {actor.environment.externalTemperature.toFixed(1)} °C
                    </span>
                    <span className="flex items-center gap-1 px-2 py-1 rounded bg-[#030814] border border-slate-800 text-slate-300">
                      <Wind className="w-3 h-3 text-cyan-400" />
                      {actor.environment.breathableAtmosphere ? 'Atembar' : 'Anzug nötig'}
                    </span>
                    <span className="px-2 py-1 rounded bg-[#030814] border border-slate-800 text-slate-300">
                      ☢ {actor.environment.ambientRadiationRate.toFixed(2)}
                    </span>
                    {(actor.vitals?.intoxicationLevel ?? 0) > 0 && (
                      <span className="px-2 py-1 rounded bg-purple-950/60 border border-purple-500/50 text-purple-300 font-bold">
                        BDL {actor.vitals?.intoxicationLevel}
                      </span>
                    )}
                    <span
                      className={`flex items-center gap-1 px-2 py-1 rounded border ${
                        actor.crimeStat > 0
                          ? 'bg-rose-950/60 border-rose-500/50 text-rose-300 font-bold'
                          : 'bg-emerald-950/40 border-emerald-700/40 text-emerald-300'
                      }`}
                    >
                      <ShieldAlert className="w-3 h-3" /> CS {actor.crimeStat}
                    </span>
                  </div>
                )}

                {actor.trackedContract && (
                  <div className="p-3 rounded-lg bg-amber-950/20 border border-amber-500/30 space-y-1">
                    <div className="flex items-center justify-between text-[10px] font-mono text-amber-400 uppercase">
                      <span>Verfolgter Auftrag</span>
                      <span>
                        {actor.trackedContract.objectivesCompleted}/{actor.trackedContract.objectivesTotal}
                      </span>
                    </div>
                    <div className="text-xs font-bold text-slate-100">{actor.trackedContract.title}</div>
                    {actor.trackedContract.currentObjective && (
                      <div className="text-[11px] text-amber-200/90">{actor.trackedContract.currentObjective}</div>
                    )}
                  </div>
                )}
              </>
            ) : (
              <div className="text-xs font-mono text-slate-500 py-8 text-center">
                Kein aktiver Charakter (Hauptmenü / Ladebildschirm)
              </div>
            )}
          </div>

          {/* 2. VEHICLE, INSTRUMENTS & ANNUNCIATORS */}
          <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-4 space-y-4">
            <div className="flex items-center justify-between">
              <h3 className="text-xs font-mono font-bold uppercase tracking-wider text-cyan-300 flex items-center gap-2">
                <Rocket className="w-4 h-4 text-cyan-400" /> Schiff &amp; Fluginstrumente
              </h3>
              {vehicle?.masterMode && (
                <span className="px-2 py-0.5 rounded bg-amber-950/60 border border-amber-500/50 text-[10px] font-mono font-bold text-amber-300">
                  {vehicle.masterMode} {vehicle.masterModeSpooled ? '✓' : '…'}
                </span>
              )}
            </div>

            {vehicle ? (
              <>
                <div>
                  <div className="text-sm font-bold text-slate-100">{vehicle.name}</div>
                  <div className="text-[11px] font-mono text-slate-400">
                    {vehicle.manufacturer || vehicle.type} · {vehicle.isLanded ? 'Gelandet' : 'Im Flug'} · Fahrwerk: {vehicle.gear || '—'} · VTOL: {vehicle.vtol || '—'}
                  </div>
                </div>

                <div className="space-y-2">
                  <GaugeBar label="Rumpf (Hull)" value={vehicle.health} color="bg-emerald-400" />
                  <GaugeBar label="Schilde" value={vehicle.shieldLevel} color="bg-cyan-400" />
                  <GaugeBar
                    label="Hydrogen-Treibstoff"
                    value={vehicle.instruments?.hydrogenFuel}
                    color="bg-sky-400"
                  />
                  {vehicle.instruments?.quantumFuel != null && (
                    <GaugeBar
                      label="Quantum-Treibstoff"
                      value={vehicle.instruments.quantumFuel}
                      color="bg-violet-400"
                    />
                  )}
                  <GaugeBar
                    label="Boost-Reserve"
                    value={vehicle.instruments?.boostReserves}
                    color={vehicle.instruments?.boostCritical ? 'bg-rose-500' : 'bg-amber-400'}
                  />
                </div>

                {vehicle.instruments && (
                  <div className="grid grid-cols-3 gap-1.5 text-[10px] font-mono">
                    <div className="bg-[#030814] p-1.5 rounded border border-slate-800/80 text-center">
                      <div className="text-[9px] text-slate-500">SPEED</div>
                      <div className="text-cyan-300 font-bold">{Math.round(vehicle.instruments.speed)} m/s</div>
                    </div>
                    <div className="bg-[#030814] p-1.5 rounded border border-slate-800/80 text-center">
                      <div className="text-[9px] text-slate-500">KURS</div>
                      <div className="text-slate-100 font-bold">{Math.round(vehicle.instruments.heading)}°</div>
                    </div>
                    <div className="bg-[#030814] p-1.5 rounded border border-slate-800/80 text-center">
                      <div className="text-[9px] text-slate-500">G / PEAK</div>
                      <div className="text-amber-300 font-bold">
                        {(vehicle.instruments.gMeterCurrent ?? 0).toFixed(1)} / {(vehicle.instruments.gMeterMax ?? 0).toFixed(1)}G
                      </div>
                    </div>
                    <div className="bg-[#030814] p-1.5 rounded border border-slate-800/80 text-center">
                      <div className="text-[9px] text-slate-500">HÖHE / RADAR</div>
                      <div className="text-slate-200 font-bold">
                        {vehicle.instruments.altitude != null ? `${Math.round(vehicle.instruments.altitude)}m` : '—'} / {Math.round(vehicle.instruments.radarAltitude)}m
                      </div>
                    </div>
                    <div className="bg-[#030814] p-1.5 rounded border border-slate-800/80 text-center">
                      <div className="text-[9px] text-slate-500">VSI</div>
                      <div className="text-slate-200 font-bold">{vehicle.instruments.verticalSpeed.toFixed(1)} m/s</div>
                    </div>
                    <div className="bg-[#030814] p-1.5 rounded border border-slate-800/80 text-center">
                      <div className="text-[9px] text-slate-500">ATMO</div>
                      <div className="text-slate-200 font-bold">{vehicle.instruments.atmosphericDensity.toFixed(2)} kg/m³</div>
                    </div>
                  </div>
                )}

                {vehicle.shieldFaces.length > 0 && (
                  <div className="grid grid-cols-4 gap-1.5 text-[10px] font-mono text-center">
                    {vehicle.shieldFaces.map((f, idx) => {
                      const faceNames = vehicle.shieldFaces.length === 1 ? ['BUBBLE'] : vehicle.shieldFaces.length === 2 ? ['FRONT', 'HECK'] : ['FRONT', 'HECK', 'LINKS', 'RECHTS'];
                      return (
                        <div key={idx} className="bg-[#030814] py-1 px-1.5 rounded border border-cyan-900/60">
                          <div className="text-[8px] text-slate-500">{faceNames[idx] || `F${idx + 1}`}</div>
                          <div className="text-cyan-300 font-bold">{Math.round(f * 100)}%</div>
                        </div>
                      );
                    })}
                  </div>
                )}

                <div className="flex flex-wrap gap-1.5 text-[10px] font-mono">
                  <span className={`px-2 py-0.5 rounded border ${vehicle.lightsEnabled ? 'bg-amber-950/50 border-amber-500/50 text-amber-300' : 'bg-slate-900 border-slate-800 text-slate-500'}`}>
                    Licht: {vehicle.lightsEnabled ? 'AN' : 'AUS'}
                  </span>
                  {vehicle.doorOpenState && (
                    <span className="px-2 py-0.5 rounded bg-slate-900 border border-slate-800 text-slate-300">
                      Türen: {vehicle.doorOpenState} ({vehicle.doorLockState || '—'})
                    </span>
                  )}
                  {vehicle.transformation && (
                    <span className="px-2 py-0.5 rounded bg-slate-900 border border-slate-800 text-cyan-300">
                      Config: {vehicle.transformation}
                    </span>
                  )}
                </div>

                {vehicle.power && (
                  <div>
                    <div className="text-[10px] font-mono uppercase text-slate-400 mb-1">Energie-Systeme (Power)</div>
                    <div className="grid grid-cols-3 gap-1 text-[9px] font-mono text-center">
                      {(
                        [
                          ['Reaktor', vehicle.power.powerplants],
                          ['Antrieb', vehicle.power.engines],
                          ['Waffen', vehicle.power.weapons],
                          ['Kühler', vehicle.power.coolers],
                          ['Lebenserh.', vehicle.power.lifeSupport],
                          ['Gravitation', vehicle.power.gravityGenerators],
                          ['Sensoren', vehicle.power.sensors],
                          ['Schild-Gen', vehicle.power.shieldGenerators],
                          ['Schild-Em.', vehicle.power.shieldEmitters],
                        ] as const
                      ).map(([lbl, on]) => (
                        <div
                          key={lbl}
                          className={`py-0.5 px-1 rounded border ${
                            on
                              ? 'bg-emerald-950/40 border-emerald-600/40 text-emerald-300'
                              : 'bg-slate-900/70 border-slate-800 text-slate-500'
                          }`}
                        >
                          {lbl}
                        </div>
                      ))}
                    </div>
                  </div>
                )}

                {vehicle.flightSettings && (
                  <div>
                    <div className="text-[10px] font-mono uppercase text-slate-400 mb-1">IFCS &amp; Flugsysteme</div>
                    <div className="flex flex-wrap gap-1 text-[9px] font-mono">
                      {(
                        [
                          ['Coupled', vehicle.flightSettings.coupled?.active],
                          ['ESP', vehicle.flightSettings.esp?.active],
                          ['G-Safe', vehicle.flightSettings.gSafe?.active],
                          ['Cruise', vehicle.flightSettings.cruiseMode?.active],
                          ['SpeedLim', vehicle.flightSettings.speedLimiter?.active],
                          ['GravComp', vehicle.flightSettings.gravityComp?.active],
                          ['WindComp', vehicle.flightSettings.windComp?.active],
                          ['ProxAssist', vehicle.flightSettings.proximityAssist?.active],
                          ['Stab', vehicle.flightSettings.stability?.active],
                          ['IFCS Core', vehicle.flightSettings.ifcsCore?.active],
                          ['Nachtsicht', vehicle.flightSettings.nightVision],
                        ] as const
                      ).map(([lbl, active]) => (
                        <span
                          key={lbl}
                          className={`px-1.5 py-0.5 rounded border ${
                            active
                              ? 'bg-cyan-950/60 border-cyan-500/50 text-cyan-300'
                              : 'bg-slate-900/60 border-slate-800 text-slate-500'
                          }`}
                        >
                          {lbl}
                        </span>
                      ))}
                    </div>
                  </div>
                )}

                {vehicle.quantumTravel && vehicle.quantumTravel.state !== 'Aus' && (
                  <div className="p-2.5 rounded-lg bg-violet-950/30 border border-violet-500/40 text-xs font-mono space-y-1">
                    <div className="flex justify-between text-violet-300 font-bold">
                      <span>Quantum: {vehicle.quantumTravel.state}</span>
                      <span>Spool {Math.round(vehicle.quantumTravel.spoolRatio * 100)}%</span>
                    </div>
                    {vehicle.quantumTravel.destinationName && (
                      <div className="text-slate-200">Ziel: {vehicle.quantumTravel.destinationName}</div>
                    )}
                    {vehicle.quantumTravel.etaSeconds != null && (
                      <div className="text-slate-400">
                        ETA: {Math.round(vehicle.quantumTravel.etaSeconds)}s ·{' '}
                        {vehicle.quantumTravel.remainingDistanceM != null
                          ? `${(vehicle.quantumTravel.remainingDistanceM / 1000).toFixed(0)} km`
                          : ''}
                      </div>
                    )}
                  </div>
                )}

                {vehicle.annunciators && (
                  <div>
                    <div className="text-[10px] font-mono uppercase text-slate-400 mb-1.5">Warnpanel (Annunciators)</div>
                    <div className="grid grid-cols-5 gap-1.5 text-[10px] font-mono font-bold text-center">
                      {(
                        [
                          ['PWR', vehicle.annunciators.pwr],
                          ['WPN', vehicle.annunciators.wpn],
                          ['THR', vehicle.annunciators.thr],
                          ['SHLD', vehicle.annunciators.shld],
                          ['COOL', vehicle.annunciators.cool],
                          ['QDRV', vehicle.annunciators.qdrv],
                          ['RADR', vehicle.annunciators.radr],
                          ['PROX', vehicle.annunciators.prox],
                          ['HIT', vehicle.annunciators.hit],
                          ['MISL', vehicle.annunciators.misl],
                        ] as const
                      ).map(([lbl, st]) => (
                        <div key={lbl} className={`py-1 rounded border ${annunciatorClass(st)}`}>
                          {lbl}
                        </div>
                      ))}
                    </div>
                  </div>
                )}
              </>
            ) : (
              <div className="text-xs font-mono text-slate-500 py-8 text-center">
                Kein Fahrzeug aktiv (nicht im Piloten-/Fahrersitz)
              </div>
            )}
          </div>

          {/* 3. PERFORMANCE DEBUG & WEAPONS */}
          <div className="space-y-4">
            <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-4 space-y-3">
              <h3 className="text-xs font-mono font-bold uppercase tracking-wider text-cyan-300 flex items-center gap-2">
                <Cpu className="w-4 h-4 text-emerald-400" /> Performance &amp; Server-Debug
              </h3>
              {debug ? (
                <div className="grid grid-cols-2 gap-2 text-xs font-mono">
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">CLIENT FPS</div>
                    <div className="text-emerald-400 font-bold text-sm">{debug.fps.toFixed(1)} FPS</div>
                    <div className="text-[10px] text-slate-400">{debug.frameTimeMs.toFixed(1)} ms</div>
                  </div>
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">SERVER FPS</div>
                    <div className="text-cyan-300 font-bold text-sm">
                      {debug.serverFps != null ? `${debug.serverFps.toFixed(1)} FPS` : '—'}
                    </div>
                    <div className="text-[10px] text-slate-400">
                      Hitches: {debug.serverHitchCount ?? 0}
                    </div>
                  </div>
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">PING / LOSS</div>
                    <div className="text-amber-300 font-bold">
                      {debug.pingMs != null ? `${Math.round(debug.pingMs)} ms` : '—'} ·{' '}
                      {debug.packetLossPercent != null ? `${debug.packetLossPercent.toFixed(1)}%` : '0%'}
                    </div>
                  </div>
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">VRAM</div>
                    <div className="text-slate-200 font-bold">
                      {debug.vramUsedMb != null ? `${(debug.vramUsedMb / 1024).toFixed(1)} GB` : '—'} /{' '}
                      {debug.vramBudgetMb != null ? `${(debug.vramBudgetMb / 1024).toFixed(1)} GB` : '—'}
                    </div>
                  </div>
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">THREADS (M/R/GPU)</div>
                    <div className="text-slate-200 font-bold text-[11px]">
                      {debug.mainThreadMs.toFixed(1)} / {debug.renderThreadMs.toFixed(1)} / {debug.gpuMs != null ? debug.gpuMs.toFixed(1) : '—'} ms
                    </div>
                  </div>
                  <div className="bg-[#030814] p-2 rounded border border-slate-800/80">
                    <div className="text-[10px] text-slate-500">NETZWERK (IN/OUT)</div>
                    <div className="text-slate-200 font-bold text-[11px]">
                      {debug.bitsPerSecondIn != null ? `${Math.round(debug.bitsPerSecondIn / 1000)}k` : '—'} /{' '}
                      {debug.bitsPerSecondOut != null ? `${Math.round(debug.bitsPerSecondOut / 1000)}k` : '—'} bps
                    </div>
                  </div>
                  {debug.shardName && (
                    <div className="col-span-2 bg-[#030814] p-2 rounded border border-slate-800/80 truncate">
                      <span className="text-[10px] text-slate-500 mr-2">SHARD:</span>
                      <span className="text-cyan-200">{debug.shardName}</span>
                    </div>
                  )}
                </div>
              ) : (
                <div className="text-xs font-mono text-slate-500 py-4 text-center">
                  Debug-Info deaktiviert. Aktiviere <code className="text-cyan-400">Game Telemetry Debug Info</code> im Spiel oder in der user.cfg.
                </div>
              )}
            </div>

            {weapons && (
              <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-4 space-y-2.5">
                <div className="flex items-center justify-between">
                  <h3 className="text-xs font-mono font-bold uppercase tracking-wider text-cyan-300 flex items-center gap-2">
                    <Crosshair className="w-4 h-4 text-amber-400" /> Waffen &amp; Gegenmaßnahmen
                  </h3>
                  <span className="text-[10px] font-mono text-slate-400">{weapons.presetName || `Gruppe ${weapons.presetIndex + 1}`}</span>
                </div>
                <div className="flex flex-wrap gap-1 text-[9px] font-mono">
                  {weapons.gimbalsLocked && <span className="px-1.5 py-0.5 rounded bg-slate-900 border border-slate-700 text-slate-300">Gimbal Lock</span>}
                  {weapons.staggeredFire && <span className="px-1.5 py-0.5 rounded bg-slate-900 border border-slate-700 text-slate-300">Staggered</span>}
                  {weapons.useLagPips && <span className="px-1.5 py-0.5 rounded bg-slate-900 border border-slate-700 text-slate-300">Lag Pips</span>}
                  {weapons.useSinglePips && <span className="px-1.5 py-0.5 rounded bg-slate-900 border border-slate-700 text-slate-300">Single Pip</span>}
                  {weapons.precisionLines && <span className="px-1.5 py-0.5 rounded bg-slate-900 border border-slate-700 text-slate-300">Precision</span>}
                  {live?.turretLightAmplification && <span className="px-1.5 py-0.5 rounded bg-emerald-950/60 border border-emerald-500/50 text-emerald-300">Turm-Nachtsicht</span>}
                </div>
                <div className="flex flex-wrap gap-2">
                  {weapons.countermeasures.map((cm, idx) => (
                    <span
                      key={idx}
                      className="px-2 py-0.5 rounded bg-amber-950/40 border border-amber-500/40 text-amber-300 text-[11px] font-mono font-bold"
                    >
                      {cm.type}: {cm.amount}
                    </span>
                  ))}
                </div>
                <div className="space-y-1 max-h-36 overflow-y-auto">
                  {weapons.weapons.map((w, i) => (
                    <div
                      key={i}
                      className="flex items-center justify-between text-[11px] font-mono bg-[#030814] px-2.5 py-1 rounded border border-slate-800/70"
                    >
                      <span className="truncate text-slate-200">{w.name}</span>
                      <span className={w.readyToFire ? 'text-emerald-400 font-bold' : 'text-slate-500'}>
                        {w.readyToFire ? 'BEREIT' : w.isPowered ? 'AN' : 'AUS'}
                      </span>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {live?.recentEvents && live.recentEvents.length > 0 && (
              <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-4 space-y-2">
                <h3 className="text-xs font-mono font-bold uppercase tracking-wider text-cyan-300">
                  Diskrete API-Ereignisse (EventsFrame)
                </h3>
                <div className="space-y-1 max-h-28 overflow-y-auto text-[11px] font-mono text-slate-300">
                  {live.recentEvents.map((ev, idx) => (
                    <div key={idx} className="bg-[#030814] px-2 py-1 rounded border border-slate-800/70">
                      {ev}
                    </div>
                  ))}
                </div>
              </div>
            )}
          </div>
        </div>
      )}

      {/* GAME ACTIONS PANEL */}
      {isConnected && (
        <div className="bg-[#051122]/85 border border-cyan-950/80 rounded-xl p-4 space-y-3">
          <div className="flex flex-wrap items-center justify-between gap-3">
            <div>
              <h3 className="text-xs font-mono font-bold uppercase tracking-wider text-cyan-300 flex items-center gap-2">
                <Zap className="w-4 h-4 text-amber-400" /> Interaktive Spiel-Aktionen (TriggerGameAction)
              </h3>
              <p className="text-[11px] text-slate-400 mt-0.5">
                Löst offizielle Nicht-Kampf-Aktionen direkt im Spiel aus (erfordert <code className="text-cyan-300">Game Telemetry Actions = Yes</code>).
              </p>
            </div>
            <div className="flex items-center gap-2">
              <div className="relative">
                <Search className="w-3.5 h-3.5 text-slate-500 absolute left-2.5 top-1/2 -translate-y-1/2" />
                <input
                  type="text"
                  placeholder="Aktion filtern..."
                  value={actionSearch}
                  onChange={(e) => setActionSearch(e.target.value)}
                  className="pl-8 pr-3 py-1 rounded bg-[#030814] border border-cyan-950 text-xs font-mono text-slate-200 outline-none focus:border-cyan-500 w-44"
                />
              </div>
              <select
                value={holdMs}
                onChange={(e) => setHoldMs(Number(e.target.value))}
                className="px-2 py-1 rounded bg-[#030814] border border-cyan-950 text-xs font-mono text-slate-200 outline-none"
                title="Haltedauer für holdable Aktionen (z. B. geladener Ping)"
              >
                <option value={0}>Tap (Standard)</option>
                <option value={500}>Halten: 500 ms</option>
                <option value={1500}>Halten: 1.5 s</option>
                <option value={3000}>Halten: 3.0 s</option>
              </select>
              <button
                onClick={loadActions}
                disabled={actionsLoading}
                className="p-1.5 rounded bg-slate-900 hover:bg-slate-800 border border-slate-700 text-slate-300 cursor-pointer"
                title="Aktionsliste neu laden"
              >
                <RefreshCw className={`w-3.5 h-3.5 ${actionsLoading ? 'animate-spin' : ''}`} />
              </button>
            </div>
          </div>

          {lastActionResult && (
            <div className="px-3 py-1.5 rounded bg-cyan-950/40 border border-cyan-800/50 text-xs font-mono text-cyan-200">
              {lastActionResult}
            </div>
          )}

          {actionsError && (
            <div className="text-xs font-mono text-amber-300">{actionsError}</div>
          )}

          {categories.length > 1 && (
            <div className="flex flex-wrap gap-1.5">
              {categories.map((cat) => (
                <button
                  key={cat}
                  onClick={() => setSelectedCategory(cat)}
                  className={`px-2.5 py-1 rounded text-[11px] font-mono transition cursor-pointer ${
                    selectedCategory === cat
                      ? 'bg-cyan-500/20 border border-cyan-400/60 text-cyan-200 font-bold'
                      : 'bg-[#030814] border border-slate-800 text-slate-400 hover:text-slate-200'
                  }`}
                >
                  {cat}
                </button>
              ))}
            </div>
          )}

          <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 gap-2 max-h-60 overflow-y-auto pr-1">
            {filteredActions.map((act) => (
              <button
                key={act.actionName}
                onClick={() => handleTriggerAction(act)}
                className="text-left px-2.5 py-2 rounded-lg bg-[#030814] hover:bg-cyan-950/40 border border-slate-800 hover:border-cyan-500/50 transition cursor-pointer group"
              >
                <div className="text-[11px] font-mono text-slate-200 group-hover:text-cyan-300 truncate">
                  {act.actionName}
                </div>
                <div className="flex items-center justify-between text-[9px] font-mono text-slate-500 mt-0.5">
                  <span className="truncate">{act.category}</span>
                  {act.holdable && <span className="text-amber-400">HOLD</span>}
                </div>
              </button>
            ))}
          </div>
        </div>
      )}
    </div>
  );
};
