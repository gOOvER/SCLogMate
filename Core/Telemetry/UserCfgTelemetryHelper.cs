using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SCLogMate.Core.Telemetry;

/// <summary>
/// Reads and updates Star Citizen's user.cfg with official SDK 5.0.0 Telemetry API directives.
/// </summary>
public static class UserCfgTelemetryHelper
{
    public static string? ResolveUserCfgPath(string? currentLogPath)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(currentLogPath))
            {
                var dir = Path.GetDirectoryName(currentLogPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    // If pointing inside logbackups/, step up to LIVE/PTU folder
                    if (Path.GetFileName(dir).Equals("logbackups", StringComparison.OrdinalIgnoreCase))
                        dir = Directory.GetParent(dir)?.FullName;

                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        return Path.Combine(dir, "user.cfg");
                }
            }

            foreach (var drive in new[] { "C", "D", "E", "F", "G", "J" })
            {
                var candidate = $@"{drive}:\Program Files\Roberts Space Industries\StarCitizen\LIVE\user.cfg";
                if (Directory.Exists(Path.GetDirectoryName(candidate))) return candidate;
                var candidate2 = $@"{drive}:\StarCitizen\LIVE\user.cfg";
                if (Directory.Exists(Path.GetDirectoryName(candidate2))) return candidate2;
            }
        }
        catch { }
        return null;
    }

    public static string? ReadPassphraseFromUserCfg(string? currentLogPath)
    {
        var path = ResolveUserCfgPath(currentLogPath);
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;

        try
        {
            foreach (var rawLine in File.ReadAllLines(path))
            {
                var line = rawLine.Trim();
                if (line.StartsWith('#') || line.StartsWith("--") || line.StartsWith(';')) continue;
                if (line.StartsWith("server.game.telemetry.passphrase", StringComparison.OrdinalIgnoreCase))
                {
                    var eqIdx = line.IndexOf('=');
                    if (eqIdx > 0)
                    {
                        var val = line[(eqIdx + 1)..].Trim().Trim('"');
                        if (!string.IsNullOrWhiteSpace(val)) return val;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("UserCfgTelemetryHelper.ReadPassphrase", ex);
        }
        return null;
    }

    public static (bool success, string message, string? path) ApplyTelemetrySettingsToUserCfg(
        string? currentLogPath,
        bool enabled,
        string? passphrase,
        int streamIntervalMs,
        bool debugDisplayInfo,
        bool triggerActionsEnabled)
    {
        var path = ResolveUserCfgPath(currentLogPath);
        if (string.IsNullOrEmpty(path))
            return (false, "Star Citizen Installationsordner (user.cfg) konnte nicht gefunden werden. Bitte Log-Pfad in den Einstellungen setzen.", null);

        try
        {
            var updates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["server.game.telemetry.enabled"] = enabled ? "1" : "0",
                ["server.game.telemetry.stream.interval.ms"] = Math.Clamp(streamIntervalMs, 20, 1000).ToString(),
                ["server.game.telemetry.debug.displayinfo"] = debugDisplayInfo ? "1" : "0",
                ["server.game.telemetry.trigger.actions.enabled"] = triggerActionsEnabled ? "1" : "0"
            };

            if (!string.IsNullOrWhiteSpace(passphrase))
            {
                // Sanitize printable ASCII only (max 128 chars per CIG spec)
                var clean = new string(passphrase.Trim().Where(c => c >= 0x20 && c <= 0x7E).Take(128).ToArray());
                if (!string.IsNullOrEmpty(clean))
                    updates["server.game.telemetry.passphrase"] = clean;
            }

            var lines = File.Exists(path)
                ? File.ReadAllLines(path, Encoding.UTF8).ToList()
                : new List<string>();

            var handled = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < lines.Count; i++)
            {
                var trimmed = lines[i].Trim();
                if (trimmed.StartsWith('#') || trimmed.StartsWith(';')) continue;
                var eqIdx = trimmed.IndexOf('=');
                if (eqIdx <= 0) continue;
                var key = trimmed[..eqIdx].Trim();
                if (updates.TryGetValue(key, out var newVal))
                {
                    lines[i] = $"{key} = {newVal}";
                    handled.Add(key);
                }
            }

            var missing = updates.Where(kv => !handled.Contains(kv.Key)).ToList();
            if (missing.Count > 0)
            {
                if (lines.Count > 0 && !string.IsNullOrWhiteSpace(lines[^1]))
                    lines.Add("");
                if (!lines.Any(l => l.Contains("Star Citizen SDK 5.0 Telemetry", StringComparison.OrdinalIgnoreCase)))
                    lines.Add("; Star Citizen SDK 5.0 Telemetry API (configured by SCLogMate)");
                foreach (var kv in missing)
                {
                    lines.Add($"{kv.Key} = {kv.Value}");
                }
            }

            var temp = path + ".tmp";
            File.WriteAllLines(temp, lines, new UTF8Encoding(false));
            File.Move(temp, path, overwrite: true);

            return (true, $"user.cfg erfolgreich aktualisiert ({path}). Änderungen gelten ab dem nächsten Spielstart oder per Konsole.", path);
        }
        catch (Exception ex)
        {
            Logger.Error("UserCfgTelemetryHelper.Apply", ex);
            return (false, $"Fehler beim Schreiben der user.cfg: {ex.Message}", path);
        }
    }
}
