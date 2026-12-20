# AGENTS.md — Standing rules for SCLogMate

This file is the standing agreement for anyone working here — human or AI.
Read it before writing code.

## Project identity

| Key | Value |
|---|---|
| **Name** | SCLogMate |
| **Repo** | `gOOvER/SCLogMate` |
| **Framework** | .NET 10 / Photino.NET + React 19 (WinExe) |
| **Workspace** | `x:\Github Workspace\SCLogReader` |
| **Version** | `<Version>` in `SCLogMate.csproj` |
| **Language** | German UI, German/English log parsing |

NexusApp (`x:\Github Workspace\NexusApp`) and QuantumWake
(`x:\Github Workspace\QuantumWake`) are **read-only reference** projects in
this workspace. Use them for patterns and comparisons — never write to them.

logbackups (`j:\StarCitizen\LIVE\logbackups`) contains **original Star Citizen
log files**. Use them to test the parser against real data — **absolutely
read-only, never modify or delete any file in this directory**.

---

## After every change

### 1. Update CHANGELOG.md

Every code change **must** update `CHANGELOG.md` under the `[Unreleased]`
section in the same commit. Use the Keep a Changelog categories:
`Added`, `Changed`, `Fixed`, `Removed`, `Security`.

**CRITICAL RULE**: `CHANGELOG.md` **MUST ALWAYS BE WRITTEN IN ENGLISH**! Never write changelog entries in German or any other language.

### 2. Build in Publish

After making changes, always perform a publish build into `publish/` to verify and produce the ready-to-use release binary. **Before building**, check whether SCLogMate is already running — the build will fail if the exe is locked:

**CRITICAL CPU THROTTLING RULE**: Never build with full unconstrained CPU! Always limit MSBuild to 4 cores (`-m:4`) and lower the process priority to `BelowNormal` so Torsten's system never stutters or lags:

```powershell
# Kill running instance if needed (locked exe blocks the build)
Stop-Process -Name SCLogMate -Force -ErrorAction SilentlyContinue

# Set process priority to BelowNormal so system/games/apps stay completely responsive
[System.Diagnostics.Process]::GetCurrentProcess().PriorityClass = 'BelowNormal'

# Publish build with throttled CPU (-m:4)
dotnet publish -c Release -r win-x64 --self-contained true -m:4 `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=none -p:DebugSymbols=false `
  -o publish
```

Do **not** start the app after building — Torsten runs it himself.

### 3. Git Commits & Pushes

- Änderungen können nach erfolgreichem Publish-Build **immer direkt committet und gepusht werden** (ständige Freigabe durch Torsten erteilt).
- Immer sauber, minimal und aussagekräftig committen.
- **Wichtig**: Bei jedem Commit muss zuvor immer der Publish-Build nach `publish/` ausgeführt worden sein!

---

## Database & Migration Versioning

Any change to the SQLite schema, tables, columns, indexes, data cleanups, or parser models stored in the database **must bump the version** in `Core/Database.cs`:

- **`CurrentSchemaVersion`**: Bump whenever modifying tables, adding columns, adding indexes, or adding one-time data cleanup migrations.
  - Add the corresponding `if (dbSchemaVersion < N)` migration block in `ApplySchemaMigrations()`.
  - Always execute `PRAGMA user_version = N;` within the migration block.
  - **Critical**: Without bumping `CurrentSchemaVersion`, existing installations skip the migration and remain on the outdated schema/data state.
- **`CurrentParserVersion`**: Bump whenever `LogParser` extracts new event kinds, new fields, or changes parsed event semantics that require rebuilding/re-indexing all historical sessions from the archive.

---

## Official Star Citizen SDK & Telemetry API Reference

- **RSI Developers Portal:** `https://developers.robertsspaceindustries.com/`
- **Telemetry API Docs:** `https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/telemetry/`
- **Official SDK Releases (GitHub):** `https://github.com/cig-oss/starcitizen-sdk/releases` (`https://api.github.com/repos/cig-oss/starcitizen-sdk/releases/latest`)
- **Currently Integrated SDK Release:** `sc-5.0.4` (`Protos/sc/game/telemetry/v1/api.proto` & `types.proto`, tracked in `Core/Telemetry/SdkUpdateChecker.cs`)
- **Scope Rule:** Always **ignore `sc-stardeck-plugin` / StarDeck** (Elgato Stream Deck plugin).
- **Mandatory SDK Update Check:** Whenever working on SCLogMate updates, releases, or telemetry features, **always check `cig-oss/starcitizen-sdk` for a newer SDK release** (`gh release list --repo cig-oss/starcitizen-sdk --limit 5` or GitHub API). If a newer release exists, download its `.proto` files, diff `api.proto` and `types.proto`, update `Protos/sc/game/telemetry/v1/`, `Core/Telemetry/SdkUpdateChecker.cs`, `ScTelemetryService.cs`, `TelemetrySnapshot.cs`, and the React UI accordingly.

---

## OCR subsystem

The `Core/Ocr/` directory handles non-telemetry OCR (RS Radar signatures, Refinery Kiosk, ASOP/VLM Ship Loadouts). Wallet OCR was removed and replaced by the official CIG SDK 5.0 gRPC Telemetry API (`actor.state.uec_balance`). Key invariants:

- **OcrEngineService** serializes all OCR calls through `_ocrLock`. Every
  method must acquire and release it, including `Dispose()`.
- **RsOcrScanner** uses `AutoReset=false` timers with
  `ObjectDisposedException` guards on re-arm. `_busy` fields use `Interlocked`.
- **ScreenCapture** uses Win32 GDI. The cleanup order is:
  `SelectObject(old) → DeleteObject → DeleteDC → ReleaseDC`.

NexusApp's `Services/OcrService.cs` and `Services/WalletOcrService.cs` are the
reference implementations for preprocessing (scale, invert, contrast, padding).

## Build

- **CPU Throttling**: Never run builds with unconstrained CPU! Always limit MSBuild with `-m:4` and set PowerShell process priority to `BelowNormal` so the system remains responsive.
- **Debug**: `dotnet build -m:4` — fast iteration
- **Release/Publish**: `dotnet publish -c Release -r win-x64 --self-contained true -m:4 -o publish`
- **Full release**: `.\release.ps1` (builds, signs, tags, creates GitHub release)

The publish output is `publish\SCLogMate.exe` (single-file, self-contained).

## Debug Logging & Diagnostics

When debugging startup errors, crashes, or unhandled exceptions:
- Check the debug log immediately at:
  `%APPDATA%\SCLogMate\SCLogMate.debug.log` (PowerShell: `Get-Content "$env:APPDATA\SCLogMate\SCLogMate.debug.log" -Tail 50`)
- Fatal exceptions and startup errors are captured there automatically via `Core.Logger`.
- Always inspect this log directly without asking for confirmation.

## Node.js & Frontend Tooling

- Always strictly use the **NVM-managed Node.js versions** (`C:\Users\goove\AppData\Local\Author Software\nvm\.nodejs`).
- Prepend NVM to `$env:PATH` before executing node / npm / npx commands:
  `$env:PATH = "C:\Users\goove\AppData\Local\Author Software\nvm\.nodejs;C:\Users\goove\AppData\Local\Author Software\nvm;$env:PATH"`
- Never fall back to unmanaged global system Node.js paths.

## Style & Workflow

- Comments in German or English, both are fine.
- UI strings are German.
- Log parser supports both English and German game client strings.
- Work autonomously and directly — avoid unnecessary confirmations or asking for redundant approval. Just execute the plan and report the result.

