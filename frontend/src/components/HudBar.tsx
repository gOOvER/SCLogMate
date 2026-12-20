import React, { useMemo, useState } from 'react';
import {
  Compass,
  CreditCard,
  ExternalLink,
  MapPin,
  Rocket,
  Scroll,
  Shield,
  ShieldAlert,
  Wifi,
  Zap,
  User,
  Server,
  Edit2,
  Check,
  X,
} from 'lucide-react';
import { HudTelemetry, PilotProfile, bridge } from '../services/photinoBridge';
import { NavTabId } from './Sidebar';
import { useI18n } from '../i18n';
import { PilotDossierModal } from './PilotDossierModal';
import { RegionFlag } from './RegionFlag';

interface HudBarProps {
  telemetry: HudTelemetry;
  onNavigate: (tab: NavTabId) => void;
  onOpenWiki?: (query: string) => void;
}

export const HudBar: React.FC<HudBarProps> = ({
  telemetry,
  onNavigate,
  onOpenWiki,
}) => {
  const { t } = useI18n();
  const [isEditingBalance, setIsEditingBalance] = useState(false);
  const [manualBalanceValue, setManualBalanceValue] = useState('');

  const handleSaveManualBalance = async () => {
    const val = parseInt(manualBalanceValue.replace(/[^\d]/g, ''), 10);
    if (!isNaN(val) && val > 0) {
      try {
        await bridge.sendRequest('set_manual_balance', { balance: val });
      } catch (err) {
        console.error('Failed to set manual balance:', err);
      }
    }
    setIsEditingBalance(false);
  };

  const formatAuec = (val: number) => {
    return new Intl.NumberFormat('de-DE').format(val);
  };

  const cleanVersion = useMemo(() => {
    if (!telemetry.serverVersion || telemetry.serverVersion === '—') return 'SC LIVE';
    const m = telemetry.serverVersion.match(/^(?:SC\s*)?(\d+\.\d+(?:\.\d+)?(?:-[A-Za-z]+)?)(?:\.\d+)?$/i);
    if (m && m[1]) {
      return `SC ${m[1]}`;
    }
    return telemetry.serverVersion.startsWith('SC ') ? telemetry.serverVersion : `SC ${telemetry.serverVersion}`;
  }, [telemetry.serverVersion]);

  const displayShard = useMemo(() => {
    if (telemetry.serverShardNumber && telemetry.serverShardNumber !== '—' && telemetry.serverShardNumber !== 'Kein Server') {
      return telemetry.serverShardNumber;
    }
    if (telemetry.serverShard && telemetry.serverShard !== '—') {
      return telemetry.serverShard;
    }
    return 'Kein Server';
  }, [telemetry.serverShardNumber, telemetry.serverShard]);

  const pingColorClass = useMemo(() => {
    if (telemetry.serverPingMs == null) return 'text-slate-500';
    if (telemetry.serverPingMs <= 45) return 'text-emerald-400';
    if (telemetry.serverPingMs <= 120) return 'text-amber-400';
    return 'text-rose-400';
  }, [telemetry.serverPingMs]);

  const [isDossierOpen, setIsDossierOpen] = useState(false);
  const [dossierInitialTab, setDossierInitialTab] = useState<'pilot' | 'shards'>('pilot');
  const [dossierData, setDossierData] = useState<PilotProfile | null>(null);

  const handleOpenDossier = async (initialTab: 'pilot' | 'shards' = 'pilot') => {
    setDossierInitialTab(initialTab);
    const pilotName = telemetry.pilotName && telemetry.pilotName !== '—' && telemetry.pilotName !== 'Unbekannter Pilot' && telemetry.pilotName !== 'Kein Pilot erkannt'
      ? telemetry.pilotName
      : 'Pilot';

    const immediateProfile: PilotProfile = {
      handle: pilotName,
      citizenRecord: telemetry.citizenRecord || '',
      title: telemetry.pilotTitle || '',
      avatarUrl: telemetry.pilotAvatarUrl,
      enlisted: telemetry.pilotEnlisted || '',
      fluency: '',
      orgName: telemetry.pilotOrgName,
      orgSid: telemetry.pilotOrgSid,
      orgRank: telemetry.pilotOrgRank,
      orgLogoUrl: telemetry.pilotOrgLogoUrl,
      profileUrl: telemetry.pilotProfileUrl || `https://robertsspaceindustries.com/citizens/${encodeURIComponent(pilotName)}`,
      isVerified: true,
    };
    setDossierData(immediateProfile);
    setIsDossierOpen(true);

    try {
      if (pilotName !== 'Pilot') {
        const full = await bridge.getPilotDossier(pilotName);
        if (full) {
          setDossierData(full);
        }
      }
    } catch (e) {
      console.error('Error fetching dossier:', e);
    }
  };

  return (
    <div className="px-5 pt-2.5 pb-1 flex flex-col gap-2.5 shrink-0 bg-gradient-to-b from-[#030814]/90 to-[#020610]/95 border-b border-cyan-950/60 transition-all select-none">
      {/* ══ ZEILE 1: 3 KARTEN (Server & Instanz, Standort, Schiff) ══ */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-2.5">
        {/* KARTE 1: PILOT & SERVER */}
        {/* KARTE 1: PILOT & SERVER */}
        <div className="bg-[#051122]/80 border border-cyan-950/80 hover:border-cyan-700/80 rounded-lg p-2.5 flex flex-col justify-between backdrop-blur-sm transition-all shadow-sm group relative">
          {/* Header: Label + Region-Badge mit Flagge & Ping */}
          <div className="flex items-center justify-between gap-2 mb-1">
            <span
              onClick={(e) => {
                e.stopPropagation();
                handleOpenDossier('pilot');
              }}
              className="text-[10px] font-mono font-bold uppercase tracking-wider text-slate-400 flex items-center gap-1.5 hover:text-cyan-300 transition-colors cursor-pointer"
            >
              <Server className="w-3 h-3 text-cyan-400" />
              PILOT &amp; SERVER
            </span>

            {/* Region & Ping Badge -> Öffnet Shard-Tagebuch */}
            <div
              onClick={(e) => {
                e.stopPropagation();
                handleOpenDossier('shards');
              }}
              className="flex items-center gap-1.5 bg-[#030814] hover:bg-cyan-950/50 hover:border-cyan-500/60 px-2 py-0.5 rounded border border-cyan-950 text-[10px] font-mono cursor-pointer transition shadow-xs"
              title="Klicken für Server- &amp; Shard-Tagebuch"
            >
              <RegionFlag regionCode={telemetry.serverRegionCode} />
              <span className="font-bold text-amber-300">
                {telemetry.serverRegionCode && telemetry.serverRegionCode !== '—' && telemetry.serverRegionCode !== 'ALL'
                  ? `${telemetry.serverRegionCode} · LIVE`
                  : 'LIVE'}
              </span>
              <span className="text-slate-600">·</span>
              <div className="flex items-center gap-1">
                <Wifi className={`w-2.5 h-2.5 ${pingColorClass}`} />
                <span className={`font-semibold ${pingColorClass}`}>
                  {telemetry.serverPingMs != null ? `${telemetry.serverPingMs} ms` : '—'}
                </span>
              </div>
            </div>
          </div>

          {/* Hauptbereich: Pilot Avatar + Name + Citizen Record + Title + Org -> Öffnet Citizen Dossier */}
          <div
            onClick={() => handleOpenDossier('pilot')}
            className="flex items-center gap-2 my-0.5 min-w-0 cursor-pointer hover:bg-cyan-950/20 p-1 -mx-1 rounded transition"
            title="Klicken für Citizen Dossier &amp; RSI-Profil"
          >
            {/* Avatar */}
            <div className="w-8 h-8 rounded-full bg-cyan-950/80 border border-cyan-700/60 flex items-center justify-center text-cyan-400 shrink-0 overflow-hidden shadow-xs">
              {telemetry.pilotAvatarUrl ? (
                <img
                  src={telemetry.pilotAvatarUrl}
                  alt={telemetry.pilotName}
                  className="w-full h-full object-cover"
                  onError={(e) => {
                    (e.target as HTMLElement).style.display = 'none';
                  }}
                />
              ) : (
                <User className="w-4 h-4" />
              )}
            </div>

            <div className="min-w-0 flex-1">
              {/* Handle */}
              <div className="flex items-center gap-1.5 truncate">
                <span className="text-sm font-bold font-mono text-white tracking-wide truncate group-hover:text-cyan-300 transition-colors">
                  {telemetry.pilotName && telemetry.pilotName !== '—' ? telemetry.pilotName : 'Unbekannter Pilot'}
                </span>
              </div>

              {/* Title & Primary Org */}
              <div className="flex items-center gap-1.5 text-[10px] font-mono text-slate-400 truncate">
                {telemetry.pilotTitle && (
                  <span className="text-amber-400 font-medium truncate">
                    {telemetry.pilotTitle}
                  </span>
                )}
                {telemetry.pilotTitle && telemetry.pilotOrgName && (
                  <span className="text-slate-600 shrink-0">·</span>
                )}
                {telemetry.pilotOrgName && (
                  <span className="text-cyan-300/90 truncate flex items-center gap-1">
                    {telemetry.pilotOrgLogoUrl && (
                      <img src={telemetry.pilotOrgLogoUrl} alt="" className="w-2.5 h-2.5 object-contain shrink-0" />
                    )}
                    <span className="truncate">
                      {telemetry.pilotOrgSid ? `[${telemetry.pilotOrgSid}] ` : ''}
                      {telemetry.pilotOrgName}
                    </span>
                  </span>
                )}
                {!telemetry.pilotTitle && !telemetry.pilotOrgName && (
                  <span className="text-slate-500 italic text-[10px]">
                    Citizen Dossier
                  </span>
                )}
              </div>
            </div>
          </div>

          {/* Subline: SC Version · Shard Nummer -> Öffnet Server- & Shard-Tagebuch */}
          <div
            onClick={(e) => {
              e.stopPropagation();
              handleOpenDossier('shards');
            }}
            className="text-[11px] font-mono text-slate-400 truncate flex items-center justify-between mt-0.5 pt-1 border-t border-cyan-950/40 cursor-pointer hover:bg-cyan-950/30 px-1.5 py-0.5 -mx-0.5 rounded transition group/shard"
            title="Klicken für Server- &amp; Shard-Tagebuch"
          >
            <div className="flex items-center gap-2 truncate">
              <span className="text-cyan-400 font-semibold shrink-0">{cleanVersion}</span>
              <span className="text-slate-600 shrink-0">·</span>
              <span className="text-slate-300 font-medium truncate group-hover/shard:text-cyan-300">
                {displayShard}
              </span>
              {telemetry.serverFps != null && (
                <span className="px-1.5 py-0.2 rounded bg-cyan-950/60 border border-cyan-800/60 text-[10px] text-cyan-300 shrink-0" title="Server FPS (Telemetry API)">
                  {telemetry.serverFps.toFixed(0)} SFPS
                </span>
              )}
              {telemetry.clientFps != null && (
                <span className="px-1.5 py-0.2 rounded bg-emerald-950/50 border border-emerald-800/50 text-[10px] text-emerald-300 shrink-0" title="Client FPS (Telemetry API)">
                  {telemetry.clientFps.toFixed(0)} FPS
                </span>
              )}
            </div>
            <span className="text-[10px] text-emerald-400 font-mono opacity-80 group-hover/shard:opacity-100 flex items-center gap-0.5 shrink-0 ml-1">
              <Server className="w-2.5 h-2.5" /> Shard-Log &rarr;
            </span>
          </div>
        </div>

        {/* KARTE 2: STANDORT & JURISDIKTION */}
        <div className="bg-[#051122]/80 border border-cyan-950/80 hover:border-cyan-800/60 rounded-lg p-2.5 flex flex-col justify-between backdrop-blur-sm transition-all shadow-sm">
          {/* Header */}
          <div className="flex items-center justify-between gap-2 mb-1">
            <div className="flex items-center gap-1.5">
              <span className="text-[10px] font-mono font-bold uppercase tracking-wider text-slate-400 flex items-center gap-1">
                <MapPin className="w-3 h-3 text-cyan-400" />
                {t('hud.location')}
              </span>

              {/* System Pill */}
              <span
                className={`text-[9px] font-mono font-bold px-1.5 py-0.5 rounded border uppercase ${
                  telemetry.locationSystem === 'Pyro'
                    ? 'bg-amber-950/40 border-amber-600/50 text-amber-300'
                    : 'bg-cyan-950/40 border-cyan-700/50 text-cyan-300'
                }`}
              >
                {telemetry.locationSystem}
              </span>

              {/* Armistice Pill */}
              <div
                className={`flex items-center gap-1 px-1.5 py-0.5 rounded text-[9px] font-mono font-semibold border ${
                  telemetry.isArmistice
                    ? 'bg-emerald-950/50 border-emerald-700/60 text-emerald-300'
                    : 'bg-rose-950/50 border-rose-700/60 text-rose-300'
                }`}
              >
                {telemetry.isArmistice ? (
                  <>
                    <Shield className="w-2.5 h-2.5 text-emerald-400" />
                    <span>{t('hud.armisticeActive')}</span>
                  </>
                ) : (
                  <>
                    <ShieldAlert className="w-2.5 h-2.5 text-rose-400" />
                    <span>{t('hud.weaponsFree')}</span>
                  </>
                )}
              </div>

              {(telemetry.crimeStat ?? 0) > 0 && (
                <span
                  className="px-1.5 py-0.5 rounded text-[9px] font-mono font-bold bg-rose-950/70 border border-rose-500/60 text-rose-300 animate-pulse"
                  title="Aktiver CrimeStat (Telemetry API)"
                >
                  CS {telemetry.crimeStat}
                </span>
              )}
            </div>

            {/* Quick Link Starmap */}
            <button
              onClick={() => onNavigate('starmap')}
              className="flex items-center gap-1 px-1.5 py-0.5 rounded text-[10px] font-mono font-bold text-cyan-300 hover:text-cyan-200 bg-cyan-950/40 hover:bg-cyan-900/60 border border-cyan-800/60 transition cursor-pointer"
              title="Auf der Sternenkarte anzeigen"
            >
              <Compass className="w-3 h-3" />
              <span>{t('nav.starmap')}</span>
            </button>
          </div>

          {/* Location Name & Type */}
          <div className="flex items-center justify-between gap-1">
            <div className="text-sm font-bold font-mono text-slate-100 truncate" title={telemetry.locationName}>
              {telemetry.locationName}
            </div>
            <span className="text-[9px] font-mono font-semibold px-1.5 py-0.5 rounded bg-slate-900 border border-slate-800 text-slate-400 shrink-0">
              {(() => {
                const lt = telemetry.locationType?.toLowerCase();
                if (lt?.includes('landezone') || lt?.includes('landing zone')) return t('hud.landingZone');
                if (lt?.includes('raumstation') || lt?.includes('space station')) return t('hud.spaceStation');
                if (lt?.includes('außenposten') || lt?.includes('outpost')) return t('hud.outpost');
                if (lt?.includes('asteroid')) return t('hud.asteroidField');
                if (lt?.includes('schiff') || lt?.includes('fahrzeug') || lt?.includes('vehicle')) return t('hud.shipVehicle');
                return telemetry.locationType;
              })()}
            </span>
          </div>

          {/* Subline: Jurisdiction & Body */}
          <div className="text-[11px] font-mono text-slate-400 truncate mt-0.5">
            <span>{telemetry.locationBody}</span>
            <span className="text-slate-600 mx-1.5">·</span>
            <span className="text-slate-400">
              {(() => {
                const j = telemetry.jurisdiction;
                if (j?.includes('UEE Protektorat') || j?.includes('UEE Protectorate')) return t('hud.ueeJurisdiction');
                if (j?.includes('Gesetzlos') || j?.includes('Lawless')) return t('hud.outlawJurisdiction');
                if (j?.includes("People's Alliance")) return t('hud.peoplesAlliance');
                return j;
              })()}
            </span>
          </div>
        </div>

        {/* KARTE 3: SCHIFF & FLOTTE */}
        <div className="bg-[#051122]/80 border border-cyan-950/80 hover:border-cyan-800/60 rounded-lg p-2.5 flex flex-col justify-between backdrop-blur-sm transition-all shadow-sm">
          {/* Header */}
          <div className="flex items-center justify-between gap-2 mb-1">
            <span className="text-[10px] font-mono font-bold uppercase tracking-wider text-slate-400 flex items-center gap-1.5">
              <Rocket className="w-3 h-3 text-cyan-400" />
              {t('hud.activeShip')}
            </span>

            {/* Quick Links Fleet & Wiki */}
            <div className="flex items-center gap-1">
              <button
                onClick={() => onNavigate('fleet')}
                className="flex items-center gap-1 px-1.5 py-0.5 rounded text-[10px] font-mono font-bold text-sky-300 hover:text-sky-200 bg-sky-950/40 hover:bg-sky-900/60 border border-sky-800/60 transition cursor-pointer"
                title="Hangar öffnen"
              >
                <span>{t('nav.fleet')}</span>
              </button>
              <button
                onClick={() => {
                  if (onOpenWiki && telemetry.shipName && telemetry.shipName !== '—') {
                    onOpenWiki(telemetry.shipName);
                  } else if (telemetry.shipName && telemetry.shipName !== '—') {
                    window.dispatchEvent(new CustomEvent('open-wiki-dossier', { detail: telemetry.shipName }));
                  }
                }}
                className="flex items-center gap-1 px-1.5 py-0.5 rounded text-[10px] font-mono font-bold text-cyan-300 hover:text-cyan-200 bg-cyan-950/40 hover:bg-cyan-900/60 border border-cyan-800/60 transition cursor-pointer"
                title="Star Citizen Wiki Datenblatt öffnen"
              >
                <span>Wiki</span>
                <ExternalLink className="w-2.5 h-2.5" />
              </button>
            </div>
          </div>

          {/* Ship Name & Live Telemetry Badges */}
          <div className="flex items-center justify-between gap-2">
            <div className="text-sm font-bold font-mono text-slate-100 truncate" title={telemetry.shipName}>
              {telemetry.shipName}
            </div>
            {telemetry.telemetryConnected && (telemetry.shipMasterMode || telemetry.shipHealth != null || telemetry.shipShieldLevel != null) && (
              <div className="flex items-center gap-1 shrink-0 text-[9px] font-mono font-bold">
                {telemetry.shipMasterMode && (
                  <span className="px-1.5 py-0.5 rounded bg-amber-950/60 border border-amber-500/50 text-amber-300">
                    {telemetry.shipMasterMode}
                  </span>
                )}
                {telemetry.shipHealth != null && (
                  <span className="px-1.5 py-0.5 rounded bg-emerald-950/50 border border-emerald-700/50 text-emerald-300" title="Rumpf (Hull)">
                    H {Math.round(telemetry.shipHealth * 100)}%
                  </span>
                )}
                {telemetry.shipShieldLevel != null && (
                  <span className="px-1.5 py-0.5 rounded bg-cyan-950/50 border border-cyan-700/50 text-cyan-300" title="Schilde">
                    S {Math.round(telemetry.shipShieldLevel * 100)}%
                  </span>
                )}
              </div>
            )}
          </div>

          {/* Subline: Flight Telemetry */}
          <div
            className="text-[11px] font-mono text-slate-400 truncate mt-0.5"
            title={telemetry.shipFlightTooltip || undefined}
          >
            {(() => {
              if (!telemetry.shipFlightInfo || telemetry.shipFlightInfo === '—') return '—';
              return telemetry.shipFlightInfo
                .replace(/Flugbereit/gi, t('hud.flightReady'))
                .replace(/Im Quantum-Flug/gi, t('hud.inQuantum') || 'Im Quantum-Flug')
                .replace(/Im Flug/gi, t('hud.inFlight') || 'Im Flug')
                .replace(/Gelandet/gi, t('hud.landed') || 'Gelandet')
                .replace(/Havarie \/ Claim/gi, t('hud.destroyed') || 'Havarie / Claim')
                .replace(/(\d+)\s*(Flüge|Flug)/gi, `$1 ${t('hud.flights')}`)
                .replace(/(\d+)\s*(QT-Sprünge|QT-Sprung)/gi, `$1 ${t('hud.qtJumps')}`);
            })()}
          </div>
        </div>
      </div>

      {/* ══ ZEILE 2: 2 BREITE KARTEN (Kontostand & Saldo, Auftragsmanager) ══ */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-2.5">
        {/* KARTE 4: KONTOSTAND & SALDO */}
        <div className="bg-[#051122]/80 border border-cyan-950/80 hover:border-cyan-800/60 rounded-lg p-2.5 flex flex-col justify-between backdrop-blur-sm transition-all shadow-sm">
          {/* Header */}
          <div className="flex items-center justify-between gap-2 mb-1">
            <span className="text-[10px] font-mono font-bold uppercase tracking-wider text-slate-400 flex items-center gap-1.5">
              <CreditCard className="w-3 h-3 text-cyan-400" />
              {t('hud.wallet')}
            </span>

            {/* Action Button: Official gRPC Telemetry API Live Badge */}
            <div className="flex items-center gap-1.5">
              <button
                onClick={() => onNavigate('telemetry')}
                className={`flex items-center gap-1 px-2 py-0.5 rounded text-[10px] font-mono font-bold border transition cursor-pointer ${
                  telemetry.telemetryConnected
                    ? 'bg-cyan-950/60 border-cyan-500/60 text-cyan-300 shadow-[0_0_8px_rgba(6,182,212,0.2)]'
                    : 'bg-slate-900 border-slate-800 text-slate-400 hover:border-cyan-800/60 hover:text-cyan-300'
                }`}
                title={
                  telemetry.telemetryConnected
                    ? 'Live aUEC direkt über Star Citizen SDK 5.0 gRPC Telemetry API'
                    : 'Star Citizen SDK 5.0 gRPC Telemetry API verbinden für automatischen Live-Kontostand'
                }
              >
                <Zap className={`w-2.5 h-2.5 ${telemetry.telemetryConnected ? 'text-cyan-400' : ''}`} />
                <span>{telemetry.telemetryConnected ? 'gRPC LIVE' : 'API verbinden'}</span>
              </button>
            </div>
          </div>

          {/* Kontostand Live & Pills */}
          <div className="flex flex-wrap items-baseline justify-between gap-2">
            {isEditingBalance ? (
              <div className="flex items-center gap-1.5 my-0.5">
                <input
                  type="text"
                  value={manualBalanceValue}
                  onChange={(e) => setManualBalanceValue(e.target.value)}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter') handleSaveManualBalance();
                    if (e.key === 'Escape') setIsEditingBalance(false);
                  }}
                  placeholder="z.B. 2059843"
                  className="w-36 bg-slate-900 border border-cyan-500/80 rounded px-2 py-0.5 text-xs text-cyan-300 font-mono focus:outline-none shadow-sm"
                  autoFocus
                />
                <button
                  onClick={handleSaveManualBalance}
                  className="px-2 py-0.5 rounded bg-emerald-800 hover:bg-emerald-700 text-white text-[11px] font-bold cursor-pointer transition"
                  title="Kontostand manuell übernehmen"
                >
                  <Check className="w-3 h-3" />
                </button>
                <button
                  onClick={() => setIsEditingBalance(false)}
                  className="px-1.5 py-0.5 rounded bg-slate-800 hover:bg-slate-700 text-slate-400 hover:text-white text-[11px] cursor-pointer transition"
                  title="Abbrechen"
                >
                  <X className="w-3 h-3" />
                </button>
              </div>
            ) : (
              <div
                onClick={() => {
                  setManualBalanceValue(telemetry.balance ? telemetry.balance.toString() : '');
                  setIsEditingBalance(true);
                }}
                className="text-lg font-bold font-mono text-cyan-300 tracking-tight flex items-baseline gap-1.5 cursor-pointer hover:text-cyan-200 group transition-colors"
                title="Klicken zum manuellen Anpassen des Kontostands"
              >
                <span>{formatAuec(telemetry.balance)}</span>
                <span className="text-xs font-semibold text-cyan-500 font-sans">aUEC</span>
                <Edit2 className="w-2.5 h-2.5 text-slate-500 opacity-0 group-hover:opacity-100 transition-opacity ml-1" />
              </div>
            )}

            {/* Session Delta Pills */}
            <div className="flex items-center gap-1.5 font-mono text-[10px]">
              {/* Einnahmen */}
              <div className="flex items-center gap-1 px-2 py-0.5 rounded bg-emerald-950/40 border border-emerald-800/50 text-emerald-400" title="Sitzungseinnahmen">
                <span>▲</span>
                <span>+{formatAuec(telemetry.sessionIncome)}</span>
              </div>

              {/* Ausgaben */}
              <div className="flex items-center gap-1 px-2 py-0.5 rounded bg-rose-950/40 border border-rose-800/50 text-rose-400" title="Sitzungsausgaben">
                <span>▼</span>
                <span>-{formatAuec(telemetry.sessionSpend)}</span>
              </div>

              {/* Netto */}
              <div
                className={`flex items-center gap-1 px-2 py-0.5 rounded border font-semibold ${
                  telemetry.sessionNet >= 0
                    ? 'bg-cyan-950/50 border-cyan-700/60 text-cyan-300'
                    : 'bg-amber-950/50 border-amber-700/60 text-amber-300'
                }`}
                title="Netto-Saldo der Sitzung"
              >
                <span>{t('hud.profit')}:</span>
                <span>{telemetry.sessionNet >= 0 ? '+' : ''}{formatAuec(telemetry.sessionNet)}</span>
              </div>
            </div>
          </div>
        </div>

        {/* KARTE 5: AUFTRAGSMANAGER / AKTIVE MISSION */}
        <div className="bg-[#051122]/80 border border-cyan-950/80 hover:border-cyan-800/60 rounded-lg p-2.5 flex flex-col justify-between backdrop-blur-sm transition-all shadow-sm">
          {/* Header */}
          <div className="flex items-center justify-between gap-2 mb-1">
            <span className="text-[10px] font-mono font-bold uppercase tracking-wider text-slate-400 flex items-center gap-1.5">
              <Scroll className="w-3 h-3 text-cyan-400" />
              {t('hud.mission')}
            </span>

            <button
              onClick={() => onNavigate('missions')}
              className="flex items-center gap-1 px-1.5 py-0.5 rounded text-[10px] font-mono font-bold text-cyan-300 hover:text-cyan-200 bg-cyan-950/40 hover:bg-cyan-900/60 border border-cyan-800/60 transition cursor-pointer"
              title="Alle Aufträge & Verträge anzeigen"
            >
              <span>{t('nav.missions')}</span>
            </button>
          </div>

          {/* Mission Title & Reward */}
          {(() => {
            const hasMission = Boolean(
              telemetry.activeMissionTitle &&
              telemetry.activeMissionTitle !== 'Kein aktiver Auftrag' &&
              telemetry.activeMissionTitle !== '—'
            );
            return (
              <>
                <div className="flex items-center justify-between gap-2">
                  <div
                    className={`text-sm font-mono truncate ${
                      hasMission
                        ? 'font-bold text-slate-100'
                        : 'font-normal italic text-slate-400'
                    }`}
                    title={telemetry.activeMissionTitle}
                  >
                    {hasMission ? telemetry.activeMissionTitle : t('hud.noActiveContract')}
                  </div>
                  {hasMission && telemetry.activeMissionReward > 0 && (
                    <span className="text-xs font-mono font-bold text-emerald-400 shrink-0">
                      +{formatAuec(telemetry.activeMissionReward)} aUEC
                    </span>
                  )}
                </div>

                {/* Subline: Giver / Live Objective & Status */}
                <div className="text-[11px] font-mono text-slate-400 truncate flex items-center justify-between gap-2 mt-0.5">
                  <span className="text-slate-400 truncate" title={telemetry.activeMissionObjective || undefined}>
                    {hasMission && telemetry.activeMissionObjective
                      ? telemetry.activeMissionObjective
                      : hasMission && telemetry.activeMissionGiver && telemetry.activeMissionGiver !== '—'
                      ? telemetry.activeMissionGiver
                      : t('hud.readyForAssignment')}
                  </span>
                  <span
                    className={`text-[10px] font-semibold shrink-0 ml-2 ${
                      hasMission ? 'text-cyan-400' : 'text-slate-500'
                    }`}
                  >
                    ● {hasMission ? (telemetry.activeMissionStatus || t('hud.active')) : t('hud.ready')}
                  </span>
                </div>
              </>
            );
          })()}
        </div>
      </div>

      {/* Pilot Citizen Dossier & Shard Modal */}
      <PilotDossierModal
        isOpen={isDossierOpen}
        profile={dossierData}
        telemetry={telemetry}
        initialTab={dossierInitialTab}
        onClose={() => setIsDossierOpen(false)}
      />
    </div>
  );
};
