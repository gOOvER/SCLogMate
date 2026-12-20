using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SCLogMate.Models;

namespace SCLogMate.Core;

public class AppSettings
{
    public string? LogPath { get; set; }
    public long Balance { get; set; }   // echter Kontostand (manuell eingetragen)

    /// <summary>Zeitpunkt des Kontostand-Eintrags. Nur Bewegungen DANACH werden angerechnet —
    /// der eingetragene Wert ist der Stand von JETZT, nicht der Startwert der ganzen Historie
    /// (die ist ohnehin lückenhaft, weil SC alte Logs löscht).</summary>
    public DateTime? BalanceSetAt { get; set; }

    /// <summary>Aktiviert die automatische Erkennung via mobiGlas-Screenreader (OCR).</summary>
    public bool AutoOcrEnabled { get; set; } = true;

    /// <summary>Vom Nutzer ausgewählter mobiGlas Wallet-Bereich auf dem Bildschirm.</summary>
    public ScanRegion? WalletRegion { get; set; }

    /// <summary>Vom Nutzer ausgewählter mobiGlas Auftragsmanager-Bereich (Contract Manager).</summary>
    public ScanRegion? ContractRegion { get; set; }

    /// <summary>Vom Nutzer ausgewählter Raffinerie-Kiosk Bereich auf dem Bildschirm.</summary>
    public ScanRegion? RefineryRegion { get; set; }

    /// <summary>Globaler Hotkey für Raffinerie-Kiosk Scan aktivieren (Standard: false, um Tastenkonflikte im Spiel zu vermeiden).</summary>
    public bool RefineryHotkeyEnabled { get; set; } = false;

    /// <summary>Taste für den Kiosk-Scan (Standard: F10).</summary>
    public string RefineryHotkeyKey { get; set; } = "F10";

    /// <summary>Optionaler UEX Corp API-Schlüssel für erweiterte Abfragen &amp; Kontoverknüpfung.</summary>
    [JsonIgnore]
    public string? UexApiKey { get; set; }

    [JsonPropertyName("UexApiKey")]
    public string? LegacyUexApiKey
    {
        set => UexApiKey = value;
    }

    /// <summary>In-Game Mini-HUD Overlay aktivieren.</summary>
    public bool OverlayEnabled { get; set; } = false;

    /// <summary>X-Position des frei verschiebbaren Mini-HUD Overlays.</summary>
    public double OverlayPositionX { get; set; } = 50;

    /// <summary>Y-Position des frei verschiebbaren Mini-HUD Overlays.</summary>
    public double OverlayPositionY { get; set; } = 50;

    /// <summary>Deckkraft des Mini-HUD Overlays (0.3 bis 1.0).</summary>
    public double OverlayOpacity { get; set; } = 0.92;

    /// <summary>In-Game Achievement &amp; Reward Toast Banner aktivieren.</summary>
    public bool ToastEnabled { get; set; } = true;

    /// <summary>Toast bei erlernten Bauplänen anzeigen.</summary>
    public bool ToastBlueprintEnabled { get; set; } = true;

    /// <summary>Toast bei abgeschlossenen Missionen anzeigen.</summary>
    public bool ToastMissionEnabled { get; set; } = true;

    /// <summary>Toast bei Fraktions-Beförderungen (Rang-Aufstieg) anzeigen.</summary>
    public bool ToastReputationEnabled { get; set; } = true;

    /// <summary>Toast bei abgeschlossenen Veredelungsaufträgen anzeigen.</summary>
    public bool ToastRefineryEnabled { get; set; } = true;

    /// <summary>Toast bei Fracht- und Schiffsaufzug-Bereitstellung anzeigen.</summary>
    public bool ToastElevatorEnabled { get; set; } = true;

    /// <summary>Toast bei Schiffszerstörung oder Versicherungs-Claims anzeigen.</summary>
    public bool ToastShipDestructionEnabled { get; set; } = true;

    /// <summary>Toast bei Verbrechen feindlicher Spieler gegen den eigenen Charakter anzeigen.</summary>
    public bool ToastCrimeEnabled { get; set; } = true;

    /// <summary>Subtiler Soundeffekt bei Benachrichtigungen abspielen.</summary>
    public bool ToastSoundEnabled { get; set; } = false;

    /// <summary>HUD-Position sperren (verhindert Verschieben im Spiel).</summary>
    public bool OverlayLocked { get; set; } = false;

    /// <summary>Klicks durch das Mini-HUD hindurch an das Spiel durchreichen (Click-Through).</summary>
    public bool OverlayClickThrough { get; set; } = false;

    /// <summary>Globaler Tastatur-Hotkey zum Ein-/Ausblenden des Mini-HUDs (z. B. Alt+H).</summary>
    public bool GlobalHotkeyEnabled { get; set; } = true;

    /// <summary>X-Position des Achievement Toast Banners (-1 = zentriert).</summary>
    public double ToastPositionX { get; set; } = -1;

    /// <summary>Y-Position des Achievement Toast Banners.</summary>
    public double ToastPositionY { get; set; } = 60;

    /// <summary>Anzeigedauer des Banners in Sekunden.</summary>
    public double ToastDurationSeconds { get; set; } = 5.5;

    /// <summary>Beim Klick auf das Schließen-Kreuz (X) ins Tray minimieren (sonst App direkt beenden).</summary>
    public bool MinimizeToTrayOnClose { get; set; } = true;

    /// <summary>Mit Windows automatisch starten (minimiert ins System-Tray).</summary>
    public bool AutostartEnabled { get; set; } = false;

    /// <summary>Vom Nutzer gewählter Cloud-Sync-Pfad (z. B. OneDrive, Dropbox, Nextcloud).</summary>
    public string? CloudStoragePath { get; set; }

    /// <summary>Gespeicherte Fensterbreite beim Start (Standard 1680 für optimale Darstellung).</summary>
    public int WindowWidth { get; set; } = 1680;

    /// <summary>Gespeicherte Fensterhöhe beim Start (Standard 980).</summary>
    public int WindowHeight { get; set; } = 980;

    /// <summary>Ob das Hauptfenster maximiert gestartet werden soll.</summary>
    public bool WindowMaximized { get; set; } = false;

    /// <summary>Automatische Synchronisation neuer Logs, user.cfg-Snapshots und Keybinds in die Cloud.</summary>
    public bool AutoCloudSyncEnabled { get; set; } = true;

    /// <summary>Vom Nutzer gewählte UI-Schriftart.</summary>
    public string SelectedFontFamily { get; set; } = "Inter";

    /// <summary>Vom Nutzer gewählte Sprache: "Auto", "de", "en".</summary>
    public string AppLanguage { get; set; } = "Auto";

    /// <summary>Optionaler manueller Kalibrierungs-Anker für den Pyro Executive Hangar Zyklus (UTC).</summary>
    public DateTime? ExecHangarAnchorOverrideUtc { get; set; }

    /// <summary>Wipe-Filter aktivieren (ignoriert Events vor dem Stichtag bei Statistiken/Summen).</summary>
    public bool WipeFilterEnabled { get; set; } = false;

    /// <summary>Stichtag des letzten Wipes (Format: YYYY-MM-DD, z.B. 2026-05-15 für Alpha 4.8).</summary>
    public string WipeDateString { get; set; } = "2026-05-15";

    /// <summary>aUEC-Finanzsaldo ab Wipe-Datum filtern.</summary>
    public bool WipeFilterMoney { get; set; } = true;

    /// <summary>Auftrags- &amp; Missionsstatistiken ab Wipe-Datum filtern.</summary>
    public bool WipeFilterContracts { get; set; } = true;

    /// <summary>Flotte &amp; Schiffsaktivitäten ab Wipe-Datum filtern.</summary>
    public bool WipeFilterFleet { get; set; } = false;

    /// <summary>Erlernte Baupläne ab Wipe-Datum filtern.</summary>
    public bool WipeFilterBlueprints { get; set; } = false;

    /// <summary>RS Signal Scanner In-Game Overlay aktivieren.</summary>
    public bool RsOverlayEnabled { get; set; } = false;

    /// <summary>X-Position des RS Scanner Overlays.</summary>
    public double RsOverlayPositionX { get; set; } = 400;

    /// <summary>Y-Position des RS Scanner Overlays.</summary>
    public double RsOverlayPositionY { get; set; } = 50;

    /// <summary>Automatischer RS Scanner OCR-Scan aktiv.</summary>
    public bool RsAutoScanEnabled { get; set; } = true;

    /// <summary>Vom Nutzer ausgewählter RS Scan-Bereich auf dem Bildschirm.</summary>
    public ScanRegion? RsScanRegion { get; set; }

    /// <summary>Zielsuchliste &amp; Alarm für gesuchte Erze/Salvage aktivieren.</summary>
    public bool RsTargetAlertEnabled { get; set; } = true;

    /// <summary>Akustischen Sonar-Ping bei Zieltreffer abspielen.</summary>
    public bool RsTargetSoundEnabled { get; set; } = true;

    /// <summary>Windows Text-to-Speech (TTS) Sprachansage bei Zieltreffer aktivieren.</summary>
    public bool RsTargetTtsEnabled { get; set; } = false;

    /// <summary>Vom Nutzer aktivierte Material-Namen in der Zielsuchliste.</summary>
    public System.Collections.Generic.List<string> RsTargetList { get; set; } = new()
    {
        "Quantanium",
        "Bexalite",
        "Taranite",
        "Gold",
        "Salvage Panel"
    };

    /// <summary>Automatische Erfassung ungeloggter Ausgaben (z.B. Wartung, Tanken, Reparatur) über mobiGlas OCR Kontostands-Differenzen.</summary>
    public bool AutoRecordWalletDelta { get; set; } = true;

    /// <summary>VoiceAttack &amp; Aurora Log-Wächter Integration aktivieren.</summary>
    public bool AuroraIntegrationEnabled { get; set; } = true;

    /// <summary>Benutzerdefinierter Pfad zu Aurora Log-Wächter (optional, sonst Auto-Erkennung).</summary>
    public string? AuroraCustomPath { get; set; }

    /// <summary>Aurora Audio-Lautstärke (0 bis 100).</summary>
    public int AuroraVolume { get; set; } = 40;

    /// <summary>Aurora: Schiffsbegrüßungen abspielen.</summary>
    public bool AuroraShipGreetings { get; set; } = true;

    /// <summary>Aurora: Bauplan-Meldungen abspielen.</summary>
    public bool AuroraBlueprints { get; set; } = true;

    /// <summary>Aurora: Sicherheitszonen-Meldungen (Armistice) abspielen.</summary>
    public bool AuroraSafetyZones { get; set; } = true;

    /// <summary>Aurora: Sperrzonen-Meldungen abspielen.</summary>
    public bool AuroraRestrictedZones { get; set; } = true;

    /// <summary>Aurora: Meldungen für überwachten Raum abspielen.</summary>
    public bool AuroraMonitoredSpace { get; set; } = true;

    /// <summary>Aurora: Hoheitsgebiete-Meldungen abspielen.</summary>
    public bool AuroraJurisdictions { get; set; } = true;

    /// <summary>Aurora: Quantenreise-Ankunftsmeldungen abspielen.</summary>
    public bool AuroraQuantumArrival { get; set; } = true;

    /// <summary>Aurora: Spielertod-Meldungen abspielen.</summary>
    public bool AuroraPlayerDeath { get; set; } = true;

    /// <summary>Aurora: Serverfehler-Meldungen abspielen.</summary>
    public bool AuroraServerErrors { get; set; } = true;

    /// <summary>Aurora: ATC, Landefreigabe, Startfreigabe &amp; Andocken abspielen.</summary>
    public bool AuroraAtcAndLanding { get; set; } = true;

    /// <summary>Aurora: Wartung, Tanken &amp; Reparatur abspielen.</summary>
    public bool AuroraMaintenance { get; set; } = true;

    /// <summary>Aurora: Ankunft bei Monden &amp; Raffineriestationen abspielen.</summary>
    public bool AuroraDestinations { get; set; } = true;

    /// <summary>Aurora: Bordsysteme (Sitz, Türen, Triebwerke, Scan) abspielen.</summary>
    public bool AuroraShipSystems { get; set; } = true;

    /// <summary>List of plugin IDs that have been explicitly disabled by the user.</summary>
    public List<string> DisabledPluginIds { get; set; } = new();

    /// <summary>HOTAS &amp; Joystick Profiler &amp; Gerätezuordnung aktivieren.</summary>
    public bool HotasProfilerEnabled { get; set; } = true;

    // ── Star Citizen SDK 5.0.0 Official Telemetry gRPC API ──
    /// <summary>Aktiviert den offiziellen Star Citizen gRPC Telemetry API Client (localhost:2942).</summary>
    public bool TelemetryEnabled { get; set; } = true;

    /// <summary>Host-Adresse des Star Citizen gRPC Telemetry Servers (Standard: 127.0.0.1).</summary>
    public string TelemetryHost { get; set; } = "127.0.0.1";

    /// <summary>Port des Star Citizen gRPC Telemetry Servers (Standard: 2942).</summary>
    public int TelemetryPort { get; set; } = 2942;

    /// <summary>DPAPI-geschützte Telemetry-Passphrase (wird nicht im Klartext in settings.json gespeichert).</summary>
    [JsonIgnore]
    public string? TelemetryPassphrase { get; set; }

    /// <summary>Stream-Intervall für user.cfg Auto-Konfiguration in ms (Standard: 50 ms = 20 Hz).</summary>
    public int TelemetryStreamIntervalMs { get; set; } = 50;

    /// <summary>Debug-Statistiken (FPS, VRAM, Ping, Server-FPS, Shard) in user.cfg aktivieren.</summary>
    public bool TelemetryDebugInfoEnabled { get; set; } = true;

    /// <summary>Game Actions (TriggerGameAction) in user.cfg aktivieren.</summary>
    public bool TelemetryActionsEnabled { get; set; } = false;

    /// <summary>
    /// Aktiviert den Entwickler- &amp; Debug-Modus.
    /// In lokalen Debug-Builds standardmäßig true, in Release-Builds standardmäßig false.
    /// Kann im Release-Build ausschließlich manuell per "DebugMode": true in settings.json aktiviert werden.
    /// </summary>
    public bool DebugMode { get; set; } =
#if DEBUG
        true;
#else
        false;
#endif
}


/// <summary>Merkt sich Einstellungen (Log-Pfad, Kontostand, OCR-Region) über Starts hinweg.</summary>
public static class Settings
{
    private static readonly byte[] UexApiKeyEntropy = Encoding.UTF8.GetBytes("SCLogMate/UEX API key/v1");
    private static readonly byte[] TelemetryPassphraseEntropy = Encoding.UTF8.GetBytes("SCLogMate/SC Telemetry Passphrase/v1");
    private static readonly string NewDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SCLogMate");
    private static readonly string LegacyDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SCLogReader");

    public static string Dir
    {
        get
        {
            if (!Directory.Exists(NewDir))
            {
                Directory.CreateDirectory(NewDir);
                try
                {
                    if (Directory.Exists(LegacyDir))
                    {
                        foreach (var file in Directory.GetFiles(LegacyDir))
                        {
                            var dest = Path.Combine(NewDir, Path.GetFileName(file));
                            if (!File.Exists(dest)) File.Copy(file, dest);
                        }
                    }
                }
                catch { /* ignore */ }
            }
            return NewDir;
        }
    }

    public static string FilePath => Path.Combine(Dir, "settings.json");
    private static string UexApiKeyPath => Path.Combine(Dir, "uex-api-key.dat");
    private static string TelemetryPassphrasePath => Path.Combine(Dir, "telemetry-passphrase.dat");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
                var protectedKey = LoadUexApiKey();
                if (!string.IsNullOrWhiteSpace(protectedKey))
                {
                    settings.UexApiKey = protectedKey;
                }
                else if (!string.IsNullOrWhiteSpace(settings.UexApiKey))
                {
                    SaveUexApiKey(settings.UexApiKey);
                    Save(settings);
                }
                settings.TelemetryPassphrase = LoadTelemetryPassphrase();
                return settings;
            }
        }
        catch { /* defekte Datei ignorieren */ }
        var fresh = new AppSettings { TelemetryPassphrase = LoadTelemetryPassphrase() };
        return fresh;
    }

    private static readonly System.Threading.Lock _saveLock = new();
    private static string? _lastLoggedRegionState;

    public static void Save(AppSettings s)
    {
        lock (_saveLock)
        {
            try
            {
                Directory.CreateDirectory(Dir);
                var json = JsonSerializer.Serialize(s, new JsonSerializerOptions { WriteIndented = true });
                var tempFile = FilePath + ".tmp";
                File.WriteAllText(tempFile, json);
                File.Move(tempFile, FilePath, overwrite: true);

                var regionState = $"WalletRegion={(s.WalletRegion != null ? $"{s.WalletRegion.Width}x{s.WalletRegion.Height}@({s.WalletRegion.X},{s.WalletRegion.Y})" : "null")}, ContractRegion={(s.ContractRegion != null ? $"{s.ContractRegion.Width}x{s.ContractRegion.Height}@({s.ContractRegion.X},{s.ContractRegion.Y})" : "null")}";
                if (regionState != _lastLoggedRegionState)
                {
                    _lastLoggedRegionState = regionState;
                    Logger.Log($"[SETTINGS] Gespeichert: {regionState}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("[SETTINGS] Fehler beim Speichern", ex);
            }
        }
    }

    public static void SaveUexApiKey(string? key)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                if (File.Exists(UexApiKeyPath)) File.Delete(UexApiKeyPath);
                return;
            }

            var protectedKey = ProtectedData.Protect(Encoding.UTF8.GetBytes(key.Trim()), UexApiKeyEntropy, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(UexApiKeyPath, protectedKey);
        }
        catch (Exception ex)
        {
            Logger.Error("UEX API-Key speichern", ex);
        }
    }

    private static string? LoadUexApiKey()
    {
        try
        {
            if (!File.Exists(UexApiKeyPath)) return null;
            var protectedKey = File.ReadAllBytes(UexApiKeyPath);
            return Encoding.UTF8.GetString(ProtectedData.Unprotect(protectedKey, UexApiKeyEntropy, DataProtectionScope.CurrentUser));
        }
        catch (Exception ex)
        {
            Logger.Error("UEX API-Key laden", ex);
            return null;
        }
    }

    public static void SaveTelemetryPassphrase(string? passphrase)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(passphrase))
            {
                if (File.Exists(TelemetryPassphrasePath)) File.Delete(TelemetryPassphrasePath);
                return;
            }

            Directory.CreateDirectory(Dir);
            var protectedBytes = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(passphrase.Trim()),
                TelemetryPassphraseEntropy,
                DataProtectionScope.CurrentUser);
            File.WriteAllBytes(TelemetryPassphrasePath, protectedBytes);
        }
        catch (Exception ex)
        {
            Logger.Error("Telemetry Passphrase speichern", ex);
        }
    }

    public static string? LoadTelemetryPassphrase()
    {
        try
        {
            if (!File.Exists(TelemetryPassphrasePath)) return null;
            var protectedBytes = File.ReadAllBytes(TelemetryPassphrasePath);
            return Encoding.UTF8.GetString(ProtectedData.Unprotect(protectedBytes, TelemetryPassphraseEntropy, DataProtectionScope.CurrentUser));
        }
        catch (Exception ex)
        {
            Logger.Error("Telemetry Passphrase laden", ex);
            return null;
        }
    }
}
