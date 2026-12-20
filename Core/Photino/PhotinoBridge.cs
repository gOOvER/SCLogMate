using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Diagnostics;
using Microsoft.Data.Sqlite;
using Photino.NET;
using SCLogMate.Core.Ocr;
using SCLogMate.Core.Overlays;
using SCLogMate.Core.Plugins;
using SCLogMate.Core.Telemetry;
using SCLogMate.Models;
using SCLogMate.Services;

namespace SCLogMate.Core.Photino;

public class IpcMessage
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    [JsonPropertyName("payload")]
    public JsonElement? Payload { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

public class AppStatusDto
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = $"v{Updater.CurrentVersion}";

    [JsonPropertyName("isLiveWatching")]
    public bool IsLiveWatching { get; set; }

    [JsonPropertyName("logPath")]
    public string? LogPath { get; set; }

    [JsonPropertyName("activeSessionName")]
    public string? ActiveSessionName { get; set; }

    [JsonPropertyName("dbSessionCount")]
    public int DbSessionCount { get; set; }

    [JsonPropertyName("totalIncome")]
    public long TotalIncome { get; set; }

    [JsonPropertyName("totalSpend")]
    public long TotalSpend { get; set; }

    [JsonPropertyName("totalNet")]
    public long TotalNet { get; set; }

    [JsonPropertyName("lastEventTime")]
    public string? LastEventTime { get; set; }

    [JsonPropertyName("dbSchemaVersion")]
    public int DbSchemaVersion { get; set; } = Database.CurrentSchemaVersion;
}

public class SessionSummaryDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = "";

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = "";

    [JsonPropertyName("duration")]
    public string Duration { get; set; } = "";

    [JsonPropertyName("income")]
    public long Income { get; set; }

    [JsonPropertyName("spend")]
    public long Spend { get; set; }

    [JsonPropertyName("net")]
    public long Net { get; set; }

    [JsonPropertyName("sales")]
    public long Sales { get; set; }

    [JsonPropertyName("trade")]
    public long Trade { get; set; }

    [JsonPropertyName("deaths")]
    public int Deaths { get; set; }

    [JsonPropertyName("missions")]
    public int Missions { get; set; }

    [JsonPropertyName("ships")]
    public List<string> Ships { get; set; } = new();

    [JsonPropertyName("lastLocation")]
    public string LastLocation { get; set; } = "";

    [JsonPropertyName("playTime")]
    public string PlayTime { get; set; } = "";

    [JsonPropertyName("menuTime")]
    public string MenuTime { get; set; } = "";

    [JsonPropertyName("playTimeSeconds")]
    public long PlayTimeSeconds { get; set; }

    [JsonPropertyName("menuTimeSeconds")]
    public long MenuTimeSeconds { get; set; }

    [JsonPropertyName("netPerHour")]
    public long NetPerHour { get; set; }

    [JsonPropertyName("crew")]
    public List<string> Crew { get; set; } = new();
}

public class LogEventDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = DateTime.Now.ToString("HH:mm:ss");

    [JsonPropertyName("category")]
    public string Category { get; set; } = "system";

    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("amount")]
    public long? Amount { get; set; }

    [JsonPropertyName("ship")]
    public string? Ship { get; set; }

    [JsonPropertyName("rawText")]
    public string? RawText { get; set; }

    [JsonPropertyName("kind")]
    public string Kind { get; set; } = "System";

    [JsonPropertyName("kindText")]
    public string KindText { get; set; } = "";

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = "❖";
}

public class HudTelemetryDto
{
    [JsonPropertyName("isGameRunning")] public bool IsGameRunning { get; set; }
    [JsonPropertyName("pilotName")] public string PilotName { get; set; } = "—";
    [JsonPropertyName("pilotAvatarUrl")] public string? PilotAvatarUrl { get; set; }
    [JsonPropertyName("pilotTitle")] public string? PilotTitle { get; set; }
    [JsonPropertyName("pilotOrgName")] public string? PilotOrgName { get; set; }
    [JsonPropertyName("citizenRecord")] public string? CitizenRecord { get; set; }
    [JsonPropertyName("pilotOrgSid")] public string? PilotOrgSid { get; set; }
    [JsonPropertyName("pilotOrgRank")] public string? PilotOrgRank { get; set; }
    [JsonPropertyName("pilotOrgLogoUrl")] public string? PilotOrgLogoUrl { get; set; }
    [JsonPropertyName("pilotEnlisted")] public string? PilotEnlisted { get; set; }
    [JsonPropertyName("pilotProfileUrl")] public string? PilotProfileUrl { get; set; }
    [JsonPropertyName("serverRegionCode")] public string ServerRegionCode { get; set; } = "—";
    [JsonPropertyName("serverRegionName")] public string ServerRegionName { get; set; } = "Unbekannt";
    [JsonPropertyName("serverRegionFlag")] public string ServerRegionFlag { get; set; } = "🌐";
    [JsonPropertyName("serverShard")] public string ServerShard { get; set; } = "—";
    [JsonPropertyName("serverShardNumber")] public string ServerShardNumber { get; set; } = "—";
    [JsonPropertyName("serverVersion")] public string ServerVersion { get; set; } = "—";
    [JsonPropertyName("serverPingMs")] public int? ServerPingMs { get; set; }
    [JsonPropertyName("locationName")] public string LocationName { get; set; } = "—";
    [JsonPropertyName("locationId")] public string LocationId { get; set; } = "";
    [JsonPropertyName("locationConfidence")] public string LocationConfidence { get; set; } = "None";
    [JsonPropertyName("locationSystem")] public string LocationSystem { get; set; } = "Stanton";
    [JsonPropertyName("locationBody")] public string LocationBody { get; set; } = "—";
    [JsonPropertyName("locationType")] public string LocationType { get; set; } = "Standort";
    [JsonPropertyName("isTravelling")] public bool IsTravelling { get; set; }
    [JsonPropertyName("travellingToName")] public string? TravellingToName { get; set; }
    [JsonPropertyName("travellingToId")] public string? TravellingToId { get; set; }
    [JsonPropertyName("travellingToSystem")] public string? TravellingToSystem { get; set; }
    [JsonPropertyName("isArmistice")] public bool IsArmistice { get; set; } = true;
    [JsonPropertyName("jurisdiction")] public string Jurisdiction { get; set; } = "UEE";
    [JsonPropertyName("shipName")] public string ShipName { get; set; } = "—";
    [JsonPropertyName("shipFlightInfo")] public string ShipFlightInfo { get; set; } = "—";
    [JsonPropertyName("shipFlightTooltip")] public string? ShipFlightTooltip { get; set; }
    [JsonPropertyName("balance")] public long Balance { get; set; }
    [JsonPropertyName("sessionIncome")] public long SessionIncome { get; set; }
    [JsonPropertyName("sessionSpend")] public long SessionSpend { get; set; }
    [JsonPropertyName("sessionNet")] public long SessionNet { get; set; }
    [JsonPropertyName("autoOcrEnabled")] public bool AutoOcrEnabled { get; set; } = true;
    [JsonPropertyName("activeMissionTitle")] public string ActiveMissionTitle { get; set; } = "Kein aktiver Auftrag";
    [JsonPropertyName("activeMissionGiver")] public string ActiveMissionGiver { get; set; } = "—";
    [JsonPropertyName("activeMissionReward")] public long ActiveMissionReward { get; set; }
    [JsonPropertyName("activeMissionStatus")] public string ActiveMissionStatus { get; set; } = "Bereit";
    [JsonPropertyName("activeMissionObjective")] public string? ActiveMissionObjective { get; set; }
    [JsonPropertyName("activeMissionProgress")] public string? ActiveMissionProgress { get; set; }
    [JsonPropertyName("sessionSpanText")] public string SessionSpanText { get; set; } = "—";
    [JsonPropertyName("selectedSession")] public string SelectedSession { get; set; } = "__live__";
    // Official Star Citizen SDK 5.0.0 gRPC Telemetry live fields
    [JsonPropertyName("telemetryConnected")] public bool TelemetryConnected { get; set; }
    [JsonPropertyName("telemetryState")] public string TelemetryState { get; set; } = "Disconnected";
    [JsonPropertyName("crimeStat")] public uint CrimeStat { get; set; }
    [JsonPropertyName("serverFps")] public float? ServerFps { get; set; }
    [JsonPropertyName("clientFps")] public float? ClientFps { get; set; }
    [JsonPropertyName("qtState")] public string? QtState { get; set; }
    [JsonPropertyName("qtEtaSeconds")] public float? QtEtaSeconds { get; set; }
    [JsonPropertyName("shipHealth")] public float? ShipHealth { get; set; }
    [JsonPropertyName("shipShieldLevel")] public float? ShipShieldLevel { get; set; }
    [JsonPropertyName("shipMasterMode")] public string? ShipMasterMode { get; set; }
    [JsonPropertyName("shipSpeed")] public float? ShipSpeed { get; set; }
    [JsonPropertyName("shipHydrogenFuel")] public float? ShipHydrogenFuel { get; set; }
    [JsonPropertyName("shipQuantumFuel")] public float? ShipQuantumFuel { get; set; }
    [JsonPropertyName("actorHealth")] public float? ActorHealth { get; set; }
    [JsonPropertyName("actorLocomotion")] public string? ActorLocomotion { get; set; }
}

public class WarehouseItemDto
{
    [JsonPropertyName("location")]
    public string Location { get; set; } = "";

    [JsonPropertyName("locationCode")]
    public string LocationCode { get; set; } = "";

    [JsonPropertyName("system")]
    public string System { get; set; } = "Stanton";

    [JsonPropertyName("parentBody")]
    public string ParentBody { get; set; } = "";

    [JsonPropertyName("itemClass")]
    public string ItemClass { get; set; } = "";

    [JsonPropertyName("itemName")]
    public string ItemName { get; set; } = "";

    [JsonPropertyName("category")]
    public string Category { get; set; } = "Sonstiges";

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("lastUpdated")]
    public string LastUpdated { get; set; } = "";

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = "📦";

    [JsonPropertyName("locationDisplay")]
    public string LocationDisplay { get; set; } = "";
}

public class WarehouseLocationDto
{
    [JsonPropertyName("locationName")]
    public string LocationName { get; set; } = "";

    [JsonPropertyName("locationCode")]
    public string LocationCode { get; set; } = "";

    [JsonPropertyName("system")]
    public string System { get; set; } = "Stanton";

    [JsonPropertyName("parentBody")]
    public string ParentBody { get; set; } = "";

    [JsonPropertyName("totalItems")]
    public int TotalItems { get; set; }

    [JsonPropertyName("uniqueItemTypes")]
    public int UniqueItemTypes { get; set; }

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = "🪐";
}

public class FinanceChartPointDto
{
    [JsonPropertyName("time")] public string Time { get; set; } = "";
    [JsonPropertyName("balance")] public long Balance { get; set; }
    [JsonPropertyName("income")] public long Income { get; set; }
    [JsonPropertyName("spend")] public long Spend { get; set; }
    [JsonPropertyName("delta")] public long Delta { get; set; }
    [JsonPropertyName("label")] public string Label { get; set; } = "";
}

public class FinanceOverviewDto
{
    [JsonPropertyName("scope")]
    public string Scope { get; set; } = "all";

    [JsonPropertyName("totalIncome")]
    public long TotalIncome { get; set; }

    [JsonPropertyName("totalSpend")]
    public long TotalSpend { get; set; }

    [JsonPropertyName("totalNet")]
    public long TotalNet { get; set; }

    [JsonPropertyName("liveBalance")]
    public long LiveBalance { get; set; }

    [JsonPropertyName("totalCargoAuec")]
    public long TotalCargoAuec { get; set; }

    [JsonPropertyName("totalCargoScu")]
    public long TotalCargoScu { get; set; }

    [JsonPropertyName("profitMargin")]
    public double ProfitMargin { get; set; }

    [JsonPropertyName("sales")]
    public long Sales { get; set; }

    [JsonPropertyName("trade")]
    public long Trade { get; set; }

    [JsonPropertyName("missionsReward")]
    public long MissionsReward { get; set; }

    [JsonPropertyName("purchases")]
    public long Purchases { get; set; }

    [JsonPropertyName("transferIn")]
    public long TransferIn { get; set; }

    [JsonPropertyName("transferOut")]
    public long TransferOut { get; set; }

    [JsonPropertyName("ledger")]
    public List<LogEventDto> Ledger { get; set; } = new();

    [JsonPropertyName("cargo")]
    public List<LogEventDto> Cargo { get; set; } = new();

    [JsonPropertyName("topExpenses")]
    public List<LogEventDto> TopExpenses { get; set; } = new();

    [JsonPropertyName("topIncome")]
    public List<LogEventDto> TopIncome { get; set; } = new();

    [JsonPropertyName("timelinePoints")]
    public List<FinanceChartPointDto> TimelinePoints { get; set; } = new();
}

public class FleetStatDto
{
    [JsonPropertyName("shipName")]
    public string ShipName { get; set; } = "";

    [JsonPropertyName("flights")]
    public int Flights { get; set; }

    [JsonPropertyName("quantumJumps")]
    public int QuantumJumps { get; set; }

    [JsonPropertyName("losses")]
    public int Losses { get; set; }

    [JsonPropertyName("lastUsed")]
    public string LastUsed { get; set; } = "";
}

public class FleetShipDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("rawCode")] public string RawCode { get; set; } = "";
    [JsonPropertyName("manufacturer")] public string Manufacturer { get; set; } = "";
    [JsonPropertyName("manufacturerBadge")] public string ManufacturerBadge { get; set; } = "";
    [JsonPropertyName("manufacturerColor")] public string ManufacturerColor { get; set; } = "";
    [JsonPropertyName("role")] public string Role { get; set; } = "";
    [JsonPropertyName("estimatedValueAuec")] public long EstimatedValueAuec { get; set; }
    [JsonPropertyName("flightCount")] public int FlightCount { get; set; }
    [JsonPropertyName("quantumJumps")] public int QuantumJumps { get; set; }
    [JsonPropertyName("lossCount")] public int LossCount { get; set; }
    [JsonPropertyName("lastFlown")] public string LastFlown { get; set; } = "—";
    [JsonPropertyName("isCurrent")] public bool IsCurrent { get; set; }
    [JsonPropertyName("isInHangar")] public bool IsInHangar { get; set; }
    [JsonPropertyName("isPledgeBought")] public bool IsPledgeBought { get; set; }
    [JsonPropertyName("pledgeValueUsd")] public int PledgeValueUsd { get; set; }
    [JsonPropertyName("insuranceType")] public string InsuranceType { get; set; } = "";
    [JsonPropertyName("acquisitionType")] public string AcquisitionType { get; set; } = "";
    [JsonPropertyName("customNotes")] public string CustomNotes { get; set; } = "";
    [JsonPropertyName("pipsResult")] public PipsEvaluationResult? PipsResult { get; set; }
    [JsonPropertyName("livery")] public string? Livery { get; set; }
    [JsonPropertyName("componentsUpdatedAt")] public string? ComponentsUpdatedAt { get; set; }
    [JsonPropertyName("components")] public List<ScannedShipComponent> Components { get; set; } = new();
    [JsonPropertyName("imageUrl")] public string? ImageUrl { get; set; }
    [JsonPropertyName("thumbnailUrl")] public string? ThumbnailUrl { get; set; }
}

public class CatalogShipDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("manufacturer")] public string Manufacturer { get; set; } = "";
    [JsonPropertyName("role")] public string Role { get; set; } = "";
    [JsonPropertyName("valueAuec")] public long ValueAuec { get; set; }
    [JsonPropertyName("pledgeUsd")] public int PledgeUsd { get; set; }
    [JsonPropertyName("defaultInsurance")] public string DefaultInsurance { get; set; } = "";
    [JsonPropertyName("pipsResult")] public PipsEvaluationResult? PipsResult { get; set; }
    [JsonPropertyName("components")] public List<ScannedShipComponent> Components { get; set; } = new();
    [JsonPropertyName("imageUrl")] public string? ImageUrl { get; set; }
    [JsonPropertyName("thumbnailUrl")] public string? ThumbnailUrl { get; set; }
}

public class ShipComparisonSideDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("manufacturer")] public string Manufacturer { get; set; } = "";
    [JsonPropertyName("manufacturerBadge")] public string ManufacturerBadge { get; set; } = "";
    [JsonPropertyName("manufacturerColor")] public string ManufacturerColor { get; set; } = "";
    [JsonPropertyName("role")] public string Role { get; set; } = "";
    [JsonPropertyName("pledgeValueUsd")] public int PledgeValueUsd { get; set; }
    [JsonPropertyName("estimatedValueAuec")] public long EstimatedValueAuec { get; set; }
    [JsonPropertyName("defaultInsurance")] public string DefaultInsurance { get; set; } = "";
    [JsonPropertyName("isInHangar")] public bool IsInHangar { get; set; }
    [JsonPropertyName("acquisitionType")] public string AcquisitionType { get; set; } = "";

    // Cargo & Pad constraints
    [JsonPropertyName("padSize")] public string PadSize { get; set; } = "—";
    [JsonPropertyName("totalScu")] public int TotalScu { get; set; }
    [JsonPropertyName("maxContainerScu")] public int MaxContainerScu { get; set; }
    [JsonPropertyName("cargoAccessType")] public string CargoAccessType { get; set; } = "—";
    [JsonPropertyName("canLandPlanetside")] public bool CanLandPlanetside { get; set; } = true;
    [JsonPropertyName("requiresDockingCollar")] public bool RequiresDockingCollar { get; set; }

    // Dimensions & Crew (from Wiki)
    [JsonPropertyName("length")] public double? Length { get; set; }
    [JsonPropertyName("beam")] public double? Beam { get; set; }
    [JsonPropertyName("height")] public double? Height { get; set; }
    [JsonPropertyName("mass")] public double? Mass { get; set; }
    [JsonPropertyName("crewMin")] public int? CrewMin { get; set; }
    [JsonPropertyName("crewMax")] public int? CrewMax { get; set; }
    [JsonPropertyName("quantumFuel")] public double? QuantumFuel { get; set; }
    [JsonPropertyName("imageUrl")] public string? ImageUrl { get; set; }

    // Flight stats from DB
    [JsonPropertyName("flightCount")] public int FlightCount { get; set; }
    [JsonPropertyName("quantumJumps")] public int QuantumJumps { get; set; }
    [JsonPropertyName("lossCount")] public int LossCount { get; set; }
    [JsonPropertyName("lastFlown")] public string LastFlown { get; set; } = "—";

    // Pips & Combat
    [JsonPropertyName("pipsResult")] public PipsEvaluationResult? PipsResult { get; set; }

    // Stores / Shopping
    [JsonPropertyName("storeLocations")] public List<WikiStoreLocationDto> StoreLocations { get; set; } = new();
}

public class ShipComparisonDataDto
{
    [JsonPropertyName("shipA")] public ShipComparisonSideDto? ShipA { get; set; }
    [JsonPropertyName("shipB")] public ShipComparisonSideDto? ShipB { get; set; }
}

public class FleetResponseDto
{
    [JsonPropertyName("ships")] public List<FleetShipDto> Ships { get; set; } = new();
    [JsonPropertyName("catalog")] public List<CatalogShipDto> Catalog { get; set; } = new();
    [JsonPropertyName("totalFleetValueAuec")] public long TotalFleetValueAuec { get; set; }
    [JsonPropertyName("totalFleetPledgeUsd")] public int TotalFleetPledgeUsd { get; set; }
    [JsonPropertyName("totalFlights")] public int TotalFlights { get; set; }
    [JsonPropertyName("totalQuantumJumps")] public int TotalQuantumJumps { get; set; }
    [JsonPropertyName("hangarCount")] public int HangarCount { get; set; }
    [JsonPropertyName("flownCount")] public int FlownCount { get; set; }
    [JsonPropertyName("asopTotalVehicles")] public int? AsopTotalVehicles { get; set; }
    [JsonPropertyName("asopEntitledVehicles")] public int? AsopEntitledVehicles { get; set; }
}

public class MissionItemDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("contractor")]
    public string Contractor { get; set; } = "";

    [JsonPropertyName("faction")]
    public string Faction { get; set; } = "";

    [JsonPropertyName("missionType")]
    public string MissionType { get; set; } = "";

    [JsonPropertyName("baseReward")]
    public int BaseReward { get; set; }

    [JsonPropertyName("reputationGain")]
    public int ReputationGain { get; set; }

    [JsonPropertyName("isIllegal")]
    public bool IsIllegal { get; set; }

    [JsonPropertyName("starSystems")]
    public string StarSystems { get; set; } = "Stanton";

    [JsonPropertyName("blueprints")]
    public string[] Blueprints { get; set; } = Array.Empty<string>();

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }

    [JsonPropertyName("isCompleted")]
    public bool IsCompleted { get; set; }

    [JsonPropertyName("stepsDone")]
    public int StepsDone { get; set; }

    [JsonPropertyName("stepsTotal")]
    public int StepsTotal { get; set; }

    [JsonPropertyName("progressText")]
    public string? ProgressText { get; set; }

    [JsonPropertyName("time")]
    public string? Time { get; set; }
}

public class FactionReputationDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("shortName")]
    public string ShortName { get; set; } = "";

    [JsonPropertyName("category")]
    public string Category { get; set; } = "Sicherheit";

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = "🛡";

    [JsonPropertyName("system")]
    public string System { get; set; } = "Stanton";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("currentXp")]
    public int CurrentXp { get; set; }

    [JsonPropertyName("completedMissions")]
    public int CompletedMissions { get; set; }

    [JsonPropertyName("currentLevel")]
    public int CurrentLevel { get; set; }

    [JsonPropertyName("maxLevel")]
    public int MaxLevel { get; set; } = 6;

    [JsonPropertyName("levelTitle")]
    public string LevelTitle { get; set; } = "";

    [JsonPropertyName("progressPercent")]
    public double ProgressPercent { get; set; }

    [JsonPropertyName("progressText")]
    public string ProgressText { get; set; } = "";

    [JsonPropertyName("hasPrestige")]
    public bool HasPrestige { get; set; }

    [JsonPropertyName("prestigeReward")]
    public string? PrestigeReward { get; set; }

    [JsonPropertyName("thresholds")]
    public int[] Thresholds { get; set; } = Array.Empty<int>();

    [JsonPropertyName("standing")]
    public string Standing { get; set; } = "Neutral";

    [JsonPropertyName("customTitles")]
    public List<string> CustomTitles { get; set; } = new();
}

public class BlueprintDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("category")]
    public string Category { get; set; } = "";

    [JsonPropertyName("subCategory")]
    public string SubCategory { get; set; } = "";

    [JsonPropertyName("rarity")]
    public string Rarity { get; set; } = "";

    [JsonPropertyName("requiredMaterials")]
    public string RequiredMaterials { get; set; } = "";

    [JsonPropertyName("unlockInfo")]
    public string UnlockInfo { get; set; } = "";

    [JsonPropertyName("isLearned")]
    public bool IsLearned { get; set; }

    [JsonPropertyName("learnedDate")]
    public string? LearnedDate { get; set; }

    [JsonPropertyName("source")]
    public string? Source { get; set; }
}

public class LoadoutSlotDto
{
    [JsonPropertyName("slotKey")]
    public string SlotKey { get; set; } = "";

    [JsonPropertyName("slotName")]
    public string SlotName { get; set; } = "";

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = "📦";

    [JsonPropertyName("itemName")]
    public string ItemName { get; set; } = "—";

    [JsonPropertyName("rawClass")]
    public string RawClass { get; set; } = "";

    [JsonPropertyName("armorClass")]
    public string ArmorClass { get; set; } = "";

    [JsonPropertyName("damageReduction")]
    public int DamageReduction { get; set; }

    [JsonPropertyName("tempRange")]
    public string TempRange { get; set; } = "";

    [JsonPropertyName("badgeColor")]
    public string BadgeColor { get; set; } = "#38BDF8";

    [JsonPropertyName("isEquipped")]
    public bool IsEquipped { get; set; }

    [JsonPropertyName("lastEquipped")]
    public string? LastEquipped { get; set; }
}

public class StarmapObjectDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("system")] public string System { get; set; } = "";
    [JsonPropertyName("parentId")] public string? ParentId { get; set; }
    [JsonPropertyName("type")] public string Type { get; set; } = "";
    [JsonPropertyName("orbitRadius")] public double OrbitRadius { get; set; }
    [JsonPropertyName("orbitAngleDeg")] public double OrbitAngleDeg { get; set; }
    [JsonPropertyName("colorHex")] public string ColorHex { get; set; } = "#58A6FF";
    [JsonPropertyName("size")] public double Size { get; set; } = 8;
    [JsonPropertyName("hasArmistice")] public bool HasArmistice { get; set; } = true;
    [JsonPropertyName("jurisdiction")] public string Jurisdiction { get; set; } = "UEE";
    [JsonPropertyName("securityLevel")] public string SecurityLevel { get; set; } = "High";
    [JsonPropertyName("specialization")] public string Specialization { get; set; } = "";
    [JsonPropertyName("resources")] public string Resources { get; set; } = "";
    [JsonPropertyName("description")] public string Description { get; set; } = "";
    [JsonPropertyName("targetSystem")] public string? TargetSystem { get; set; }
    [JsonPropertyName("relX")] public double RelX { get; set; }
    [JsonPropertyName("relY")] public double RelY { get; set; }
}

public class QuantumDriveDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("sizeClass")] public string SizeClass { get; set; } = "S1";
    [JsonPropertyName("topSpeedKmS")] public double TopSpeedKmS { get; set; } = 150000;
    [JsonPropertyName("displayText")] public string DisplayText { get; set; } = "";
}

public class QuantumRouteResultDto
{
    [JsonPropertyName("fromId")] public string FromId { get; set; } = "";
    [JsonPropertyName("fromName")] public string FromName { get; set; } = "";
    [JsonPropertyName("toId")] public string ToId { get; set; } = "";
    [JsonPropertyName("toName")] public string ToName { get; set; } = "";
    [JsonPropertyName("driveName")] public string DriveName { get; set; } = "";
    [JsonPropertyName("distKm")] public double DistKm { get; set; }
    [JsonPropertyName("distGm")] public double DistGm { get; set; }
    [JsonPropertyName("flightTimeSeconds")] public double FlightTimeSeconds { get; set; }
    [JsonPropertyName("flightTimeFormatted")] public string FlightTimeFormatted { get; set; } = "";
}

public class StarmapResponseDto
{
    [JsonPropertyName("currentSystem")] public string CurrentSystem { get; set; } = "Stanton";
    [JsonPropertyName("objects")] public List<StarmapObjectDto> Objects { get; set; } = new();
    [JsonPropertyName("drives")] public List<QuantumDriveDto> Drives { get; set; } = new();
}

public class PlaceItemDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("system")] public string System { get; set; } = "Stanton";
    [JsonPropertyName("parentBody")] public string ParentBody { get; set; } = "";
    [JsonPropertyName("type")] public string Type { get; set; } = "";
    [JsonPropertyName("icon")] public string Icon { get; set; } = "📍";
    [JsonPropertyName("securityLevel")] public string SecurityLevel { get; set; } = "High";
    [JsonPropertyName("hasArmistice")] public bool HasArmistice { get; set; } = true;
    [JsonPropertyName("specialization")] public string Specialization { get; set; } = "";
    [JsonPropertyName("description")] public string Description { get; set; } = "";
}

public class FlightTimelineItemDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = Guid.NewGuid().ToString("N");
    [JsonPropertyName("time")] public string Time { get; set; } = "";
    [JsonPropertyName("relativeTime")] public string RelativeTime { get; set; } = "";
    [JsonPropertyName("kind")] public string Kind { get; set; } = "";
    [JsonPropertyName("title")] public string Title { get; set; } = "";
    [JsonPropertyName("subtitle")] public string Subtitle { get; set; } = "";
    [JsonPropertyName("ship")] public string? Ship { get; set; }
    [JsonPropertyName("location")] public string? Location { get; set; }
    [JsonPropertyName("isMajor")] public bool IsMajor { get; set; }
}

public class FlightShipStatDto
{
    [JsonPropertyName("ship")] public string Ship { get; set; } = "";
    [JsonPropertyName("sorties")] public int Sorties { get; set; }
    [JsonPropertyName("flightMinutes")] public int FlightMinutes { get; set; }
    [JsonPropertyName("flightTimeText")] public string FlightTimeText { get; set; } = "";
}

public class FlightRecorderDto
{
    [JsonPropertyName("totalDistanceGm")] public double TotalDistanceGm { get; set; }
    [JsonPropertyName("totalDistanceKm")] public double TotalDistanceKm { get; set; }
    [JsonPropertyName("totalDistanceText")] public string TotalDistanceText { get; set; } = "";
    [JsonPropertyName("flightDurationText")] public string FlightDurationText { get; set; } = "";
    [JsonPropertyName("seatFlightDurationText")] public string SeatFlightDurationText { get; set; } = "";
    [JsonPropertyName("inGameDurationText")] public string InGameDurationText { get; set; } = "";
    [JsonPropertyName("menuDurationText")] public string MenuDurationText { get; set; } = "";
    [JsonPropertyName("quantumJumps")] public int QuantumJumps { get; set; }
    [JsonPropertyName("sortieCount")] public int SortieCount { get; set; }
    [JsonPropertyName("shipLosses")] public int ShipLosses { get; set; }
    [JsonPropertyName("visitedBodies")] public List<string> VisitedBodies { get; set; } = new();
    [JsonPropertyName("usedShips")] public List<string> UsedShips { get; set; } = new();
    [JsonPropertyName("shipStats")] public List<FlightShipStatDto> ShipStats { get; set; } = new();
    [JsonPropertyName("crew")] public List<string> Crew { get; set; } = new();
    [JsonPropertyName("timeline")] public List<FlightTimelineItemDto> Timeline { get; set; } = new();
}

public class UserPoiDto
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("system")] public string System { get; set; } = "Stanton";
    [JsonPropertyName("body")] public string Body { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("notes")] public string Notes { get; set; } = "";
    [JsonPropertyName("category")] public string Category { get; set; } = "Mining";
    [JsonPropertyName("color")] public string Color { get; set; } = "#F59E0B";
    [JsonPropertyName("createdAt")] public string CreatedAt { get; set; } = "";
    [JsonPropertyName("posX")] public double? PosX { get; set; }
    [JsonPropertyName("posY")] public double? PosY { get; set; }
    [JsonPropertyName("posZ")] public double? PosZ { get; set; }
    [JsonPropertyName("hasCoordinates")] public bool HasCoordinates { get; set; }
    [JsonPropertyName("coordinatesFormatted")] public string CoordinatesFormatted { get; set; } = "—";
    [JsonPropertyName("distanceFormatted")] public string? DistanceFormatted { get; set; }
}

public class MiningHaulDto
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("sessionId")] public string? SessionId { get; set; }
    [JsonPropertyName("materialName")] public string MaterialName { get; set; } = "";
    [JsonPropertyName("scuQuantity")] public double ScuQuantity { get; set; }
    [JsonPropertyName("refineryLocation")] public string RefineryLocation { get; set; } = "";
    [JsonPropertyName("method")] public string Method { get; set; } = "";
    [JsonPropertyName("yieldPercent")] public double YieldPercent { get; set; }
    [JsonPropertyName("costAuec")] public int CostAuec { get; set; }
    [JsonPropertyName("submittedAt")] public string SubmittedAt { get; set; } = "";
    [JsonPropertyName("readyAt")] public string ReadyAt { get; set; } = "";
    [JsonPropertyName("durationSeconds")] public int DurationSeconds { get; set; }
    [JsonPropertyName("remainingSeconds")] public int RemainingSeconds { get; set; }
    [JsonPropertyName("isTimerCompleted")] public bool IsTimerCompleted { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = "Refining";
    [JsonPropertyName("yieldScu")] public double YieldScu { get; set; }
    [JsonPropertyName("soldAuec")] public int SoldAuec { get; set; }
}

public class RsResourceDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("baseRs")] public int BaseRs { get; set; }
    [JsonPropertyName("tier")] public string Tier { get; set; } = "C";
    [JsonPropertyName("rarity")] public string Rarity { get; set; } = "common";
    [JsonPropertyName("method")] public string Method { get; set; } = "ship";
    [JsonPropertyName("estimatedPricePerScu")] public double EstimatedPricePerScu { get; set; }
    [JsonPropertyName("locations")] public List<string> Locations { get; set; } = new();
}

public class RsMatchDto
{
    [JsonPropertyName("resourceName")] public string ResourceName { get; set; } = "";
    [JsonPropertyName("baseRs")] public int BaseRs { get; set; }
    [JsonPropertyName("tier")] public string Tier { get; set; } = "C";
    [JsonPropertyName("rarity")] public string Rarity { get; set; } = "common";
    [JsonPropertyName("method")] public string Method { get; set; } = "ship";
    [JsonPropertyName("estimatedPricePerScu")] public double EstimatedPricePerScu { get; set; }
    [JsonPropertyName("nodes")] public int Nodes { get; set; }
    [JsonPropertyName("isExact")] public bool IsExact { get; set; }
    [JsonPropertyName("errorPct")] public double ErrorPct { get; set; }
    [JsonPropertyName("scannedRs")] public int ScannedRs { get; set; }
    [JsonPropertyName("estimatedClusterValue")] public long EstimatedClusterValue { get; set; }
    [JsonPropertyName("estimatedValueText")] public string EstimatedValueText { get; set; } = "";
}

public class MarketCommodityDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("category")] public string Category { get; set; } = "Metals";
    [JsonPropertyName("tier")] public string Tier { get; set; } = "A";
    [JsonPropertyName("avgBuyPrice")] public double AvgBuyPrice { get; set; }
    [JsonPropertyName("avgSellPrice")] public double AvgSellPrice { get; set; }
    [JsonPropertyName("margin")] public double Margin { get; set; }
    [JsonPropertyName("bestBuyLocation")] public string BestBuyLocation { get; set; } = "";
    [JsonPropertyName("bestSellLocation")] public string BestSellLocation { get; set; } = "";
}

public class KeybindBackupItemDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("folderPath")] public string FolderPath { get; set; } = "";
    [JsonPropertyName("createdAt")] public string CreatedAt { get; set; } = "";
    [JsonPropertyName("fileCount")] public int FileCount { get; set; }
    [JsonPropertyName("locationType")] public string LocationType { get; set; } = "Lokal";
    [JsonPropertyName("sizeFormatted")] public string SizeFormatted { get; set; } = "";
}

public class ConfigBackupItemDto
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("filePath")] public string FilePath { get; set; } = "";
    [JsonPropertyName("createdAt")] public string CreatedAt { get; set; } = "";
    [JsonPropertyName("locationType")] public string LocationType { get; set; } = "Lokal";
    [JsonPropertyName("sizeFormatted")] public string SizeFormatted { get; set; } = "";
}

public class ToolsStatusDto
{
    [JsonPropertyName("shaderCacheMb")] public double ShaderCacheMb { get; set; }
    [JsonPropertyName("crashDumpsMb")] public double CrashDumpsMb { get; set; }
    [JsonPropertyName("userCfgPath")] public string UserCfgPath { get; set; } = "";
    [JsonPropertyName("userCfgExists")] public bool UserCfgExists { get; set; }
    [JsonPropertyName("userCfgContent")] public string UserCfgContent { get; set; } = "";
    [JsonPropertyName("totalRamGb")] public double TotalRamGb { get; set; }
    [JsonPropertyName("ramStatus")] public string RamStatus { get; set; } = "32 GB (Optimal)";
    [JsonPropertyName("driveName")] public string DriveName { get; set; } = "C:";
    [JsonPropertyName("driveType")] public string DriveType { get; set; } = "Interne SSD / NVMe";
    [JsonPropertyName("freeDiskGb")] public double FreeDiskGb { get; set; }
    [JsonPropertyName("pagefileStatus")] public string PagefileStatus { get; set; } = "Aktiv";
    [JsonPropertyName("keybindBackups")] public List<string> KeybindBackups { get; set; } = new();
    [JsonPropertyName("cloudStoragePath")] public string? CloudStoragePath { get; set; }
    [JsonPropertyName("cloudAutoDetected")] public bool CloudAutoDetected { get; set; }
    [JsonPropertyName("autoCloudSyncEnabled")] public bool AutoCloudSyncEnabled { get; set; } = true;
    [JsonPropertyName("cloudLogCount")] public int CloudLogCount { get; set; }
    [JsonPropertyName("cloudLastBackupTime")] public string? CloudLastBackupTime { get; set; }
    [JsonPropertyName("keybindItems")] public List<KeybindBackupItemDto> KeybindItems { get; set; } = new();
    [JsonPropertyName("configBackups")] public List<ConfigBackupItemDto> ConfigBackups { get; set; } = new();
    [JsonPropertyName("keybindsDir")] public string KeybindsDir { get; set; } = MaintenanceService.LocalKeybindsBackupDir;
    [JsonPropertyName("configDir")] public string ConfigDir { get; set; } = MaintenanceService.LocalConfigBackupDir;

    // Hardware & Benchmark Details
    [JsonPropertyName("cpuModel")] public string CpuModel { get; set; } = "Unbekannt";
    [JsonPropertyName("cpuLogicalCores")] public int CpuLogicalCores { get; set; }
    [JsonPropertyName("gpuModel")] public string GpuModel { get; set; } = "Unbekannt";
    [JsonPropertyName("gpuVramMb")] public string GpuVramMb { get; set; } = "";
    [JsonPropertyName("gpuDriverVersion")] public string GpuDriverVersion { get; set; } = "";
    [JsonPropertyName("displayResolution")] public string DisplayResolution { get; set; } = "";
    [JsonPropertyName("windowsVersion")] public string WindowsVersion { get; set; } = "";
    [JsonPropertyName("cpuBenchmark")] public string CpuBenchmark { get; set; } = "";
    [JsonPropertyName("gpuBenchmark")] public string GpuBenchmark { get; set; } = "";
    [JsonPropertyName("performanceIndexCpu")] public string PerformanceIndexCpu { get; set; } = "";
    [JsonPropertyName("performanceIndexGpu")] public string PerformanceIndexGpu { get; set; } = "";
    [JsonPropertyName("psoCacheGenTime")] public string PsoCacheGenTime { get; set; } = "";
    [JsonPropertyName("dataCoreLoadTime")] public string DataCoreLoadTime { get; set; } = "";
    [JsonPropertyName("screenshotCount")] public int ScreenshotCount { get; set; }
    [JsonPropertyName("screenshotSizeMb")] public double ScreenshotSizeMb { get; set; }
    [JsonPropertyName("screenshotFolder")] public string? ScreenshotFolder { get; set; }
}

public class SettingsDto
{
    [JsonPropertyName("logPath")] public string? LogPath { get; set; }
    [JsonPropertyName("autoOcrEnabled")] public bool AutoOcrEnabled { get; set; } = true;
    [JsonPropertyName("uexApiKey")] public string? UexApiKey { get; set; }
    [JsonPropertyName("overlayEnabled")] public bool OverlayEnabled { get; set; } = false;
    [JsonPropertyName("overlayOpacity")] public double OverlayOpacity { get; set; } = 0.92;
    [JsonPropertyName("globalHotkeyEnabled")] public bool GlobalHotkeyEnabled { get; set; } = true;
    [JsonPropertyName("toastEnabled")] public bool ToastEnabled { get; set; } = true;
    [JsonPropertyName("toastBlueprintEnabled")] public bool ToastBlueprintEnabled { get; set; } = true;
    [JsonPropertyName("toastMissionEnabled")] public bool ToastMissionEnabled { get; set; } = true;
    [JsonPropertyName("toastReputationEnabled")] public bool ToastReputationEnabled { get; set; } = true;
    [JsonPropertyName("toastRefineryEnabled")] public bool ToastRefineryEnabled { get; set; } = true;
    [JsonPropertyName("toastElevatorEnabled")] public bool ToastElevatorEnabled { get; set; } = true;
    [JsonPropertyName("toastShipDestructionEnabled")] public bool ToastShipDestructionEnabled { get; set; } = true;
    [JsonPropertyName("toastCrimeEnabled")] public bool ToastCrimeEnabled { get; set; } = true;
    [JsonPropertyName("auroraInstalled")] public bool AuroraInstalled { get; set; }
    [JsonPropertyName("auroraPath")] public string? AuroraPath { get; set; }
    [JsonPropertyName("auroraCustomPath")] public string? AuroraCustomPath { get; set; }
    [JsonPropertyName("auroraIntegrationEnabled")] public bool AuroraIntegrationEnabled { get; set; } = true;
    [JsonPropertyName("auroraVolume")] public int AuroraVolume { get; set; } = 40;
    [JsonPropertyName("auroraShipGreetings")] public bool AuroraShipGreetings { get; set; } = true;
    [JsonPropertyName("auroraBlueprints")] public bool AuroraBlueprints { get; set; } = true;
    [JsonPropertyName("auroraSafetyZones")] public bool AuroraSafetyZones { get; set; } = true;
    [JsonPropertyName("auroraRestrictedZones")] public bool AuroraRestrictedZones { get; set; } = true;
    [JsonPropertyName("auroraMonitoredSpace")] public bool AuroraMonitoredSpace { get; set; } = true;
    [JsonPropertyName("auroraJurisdictions")] public bool AuroraJurisdictions { get; set; } = true;
    [JsonPropertyName("auroraQuantumArrival")] public bool AuroraQuantumArrival { get; set; } = true;
    [JsonPropertyName("auroraPlayerDeath")] public bool AuroraPlayerDeath { get; set; } = true;
    [JsonPropertyName("auroraServerErrors")] public bool AuroraServerErrors { get; set; } = true;
    [JsonPropertyName("auroraAtcAndLanding")] public bool AuroraAtcAndLanding { get; set; } = true;
    [JsonPropertyName("auroraMaintenance")] public bool AuroraMaintenance { get; set; } = true;
    [JsonPropertyName("auroraDestinations")] public bool AuroraDestinations { get; set; } = true;
    [JsonPropertyName("auroraShipSystems")] public bool AuroraShipSystems { get; set; } = true;
    [JsonPropertyName("walletRegion")] public ScanRegion? WalletRegion { get; set; }
    [JsonPropertyName("contractRegion")] public ScanRegion? ContractRegion { get; set; }

    // RC2 Wipe Filter Settings
    [JsonPropertyName("wipeFilterEnabled")] public bool WipeFilterEnabled { get; set; }
    [JsonPropertyName("wipeDateString")] public string WipeDateString { get; set; } = "2026-05-15";
    [JsonPropertyName("wipeFilterMoney")] public bool WipeFilterMoney { get; set; } = true;
    [JsonPropertyName("wipeFilterContracts")] public bool WipeFilterContracts { get; set; } = true;
    [JsonPropertyName("wipeFilterFleet")] public bool WipeFilterFleet { get; set; }
    [JsonPropertyName("wipeFilterBlueprints")] public bool WipeFilterBlueprints { get; set; }

    // General & System Settings
    [JsonPropertyName("selectedFontFamily")] public string SelectedFontFamily { get; set; } = "Inter";
    [JsonPropertyName("appLanguage")] public string AppLanguage { get; set; } = "Auto";
    [JsonPropertyName("minimizeToTrayOnClose")] public bool MinimizeToTrayOnClose { get; set; } = true;
    [JsonPropertyName("autostartEnabled")] public bool AutostartEnabled { get; set; }
    [JsonPropertyName("debugMode")] public bool DebugMode { get; set; }
    [JsonPropertyName("hotasProfilerEnabled")] public bool HotasProfilerEnabled { get; set; } = true;

    // Star Citizen SDK 5.0.0 Telemetry gRPC API Settings
    [JsonPropertyName("telemetryEnabled")] public bool TelemetryEnabled { get; set; } = true;
    [JsonPropertyName("telemetryHost")] public string TelemetryHost { get; set; } = "127.0.0.1";
    [JsonPropertyName("telemetryPort")] public int TelemetryPort { get; set; } = 2942;
    [JsonPropertyName("telemetryPassphraseConfigured")] public bool TelemetryPassphraseConfigured { get; set; }
    [JsonPropertyName("telemetryPassphrase")] public string? TelemetryPassphrase { get; set; }
    [JsonPropertyName("telemetryStreamIntervalMs")] public int TelemetryStreamIntervalMs { get; set; } = 50;
    [JsonPropertyName("telemetryDebugInfoEnabled")] public bool TelemetryDebugInfoEnabled { get; set; } = true;
    [JsonPropertyName("telemetryActionsEnabled")] public bool TelemetryActionsEnabled { get; set; } = false;
}

public class OcrRegionsConfigDto
{
    [JsonPropertyName("walletRegion")] public ScanRegion? WalletRegion { get; set; }
    [JsonPropertyName("contractRegion")] public ScanRegion? ContractRegion { get; set; }
    [JsonPropertyName("refineryRegion")] public ScanRegion? RefineryRegion { get; set; }
    [JsonPropertyName("defaultWalletRegion")] public ScanRegion DefaultWalletRegion { get; set; } = new();
    [JsonPropertyName("defaultContractRegion")] public ScanRegion DefaultContractRegion { get; set; } = new();
    [JsonPropertyName("defaultRefineryRegion")] public ScanRegion DefaultRefineryRegion { get; set; } = new();
    [JsonPropertyName("screenWidth")] public int ScreenWidth { get; set; } = 1920;
    [JsonPropertyName("screenHeight")] public int ScreenHeight { get; set; } = 1080;
    [JsonPropertyName("isWalletScanBoxVisible")] public bool IsWalletScanBoxVisible { get; set; }
    [JsonPropertyName("isContractScanBoxVisible")] public bool IsContractScanBoxVisible { get; set; }
}

public class OcrTestResultDto
{
    [JsonPropertyName("success")] public bool Success { get; set; }
    [JsonPropertyName("target")] public string Target { get; set; } = "";
    [JsonPropertyName("recognizedText")] public string RecognizedText { get; set; } = "";
    [JsonPropertyName("extractedValue")] public long? ExtractedValue { get; set; }
    [JsonPropertyName("durationMs")] public int DurationMs { get; set; }
    [JsonPropertyName("error")] public string? Error { get; set; }
    [JsonPropertyName("region")] public ScanRegion? Region { get; set; }
    [JsonPropertyName("details")] public object? Details { get; set; }
}

public class DetectedPathDto
{
    [JsonPropertyName("path")] public string Path { get; set; } = "";
    [JsonPropertyName("channel")] public string Channel { get; set; } = "CUSTOM";
    [JsonPropertyName("lastModified")] public string LastModified { get; set; } = "";
    [JsonPropertyName("sizeBytes")] public long SizeBytes { get; set; }
    [JsonPropertyName("isCurrent")] public bool IsCurrent { get; set; }
}

public class LogStatusDto
{
    [JsonPropertyName("currentLogPath")] public string? CurrentLogPath { get; set; }
    [JsonPropertyName("channel")] public string Channel { get; set; } = "CUSTOM";
    [JsonPropertyName("exists")] public bool Exists { get; set; }
    [JsonPropertyName("sizeBytes")] public long SizeBytes { get; set; }
    [JsonPropertyName("formattedSize")] public string FormattedSize { get; set; } = "—";
    [JsonPropertyName("lastModified")] public string? LastModified { get; set; }
    [JsonPropertyName("isLiveWatching")] public bool IsLiveWatching { get; set; }
    [JsonPropertyName("activeSession")] public string ActiveSession { get; set; } = "Live Session";
    [JsonPropertyName("detectedPaths")] public List<DetectedPathDto> DetectedPaths { get; set; } = new();
    [JsonPropertyName("backupsCount")] public int BackupsCount { get; set; }
    [JsonPropertyName("archiveCount")] public int ArchiveCount { get; set; }
    [JsonPropertyName("parserVersion")] public int ParserVersion { get; set; }
    [JsonPropertyName("schemaVersion")] public int SchemaVersion { get; set; }
}

public class AutoLoadEntryDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("startUtc")] public string StartUtc { get; set; } = "";
    [JsonPropertyName("kind")] public string Kind { get; set; } = "";
    [JsonPropertyName("shopName")] public string ShopName { get; set; } = "";
    [JsonPropertyName("commodityName")] public string CommodityName { get; set; } = "";
    [JsonPropertyName("totalScu")] public int TotalScu { get; set; }
    [JsonPropertyName("boxCount")] public int BoxCount { get; set; }
    [JsonPropertyName("predictedSeconds")] public int? PredictedSeconds { get; set; }
    [JsonPropertyName("elapsedSeconds")] public double ElapsedSeconds { get; set; }
    [JsonPropertyName("remainingSeconds")] public double RemainingSeconds { get; set; }
    [JsonPropertyName("progressPercent")] public double ProgressPercent { get; set; }
}

public class ContainerPickDto
{
    [JsonPropertyName("scu")] public int Scu { get; set; }
    [JsonPropertyName("count")] public int Count { get; set; }
    [JsonPropertyName("unitFee")] public long UnitFee { get; set; }
    [JsonPropertyName("totalFee")] public long TotalFee { get; set; }
    [JsonPropertyName("unitTimeSeconds")] public double UnitTimeSeconds { get; set; }
    [JsonPropertyName("totalTimeSeconds")] public double TotalTimeSeconds { get; set; }
}

public class ContainerPlanDto
{
    [JsonPropertyName("targetScu")] public int TargetScu { get; set; }
    [JsonPropertyName("totalScu")] public int TotalScu { get; set; }
    [JsonPropertyName("shortfallScu")] public int ShortfallScu { get; set; }
    [JsonPropertyName("picks")] public List<ContainerPickDto> Picks { get; set; } = new();
    [JsonPropertyName("minContainerScu")] public int MinContainerScu { get; set; }
    [JsonPropertyName("maxContainerScu")] public int MaxContainerScu { get; set; }
    [JsonPropertyName("totalBoxCount")] public int TotalBoxCount { get; set; }
    [JsonPropertyName("totalAutoLoadFee")] public long TotalAutoLoadFee { get; set; }
    [JsonPropertyName("totalEstimatedSeconds")] public int TotalEstimatedSeconds { get; set; }
    [JsonPropertyName("hitsTarget")] public bool HitsTarget { get; set; }
    [JsonPropertyName("isEmpty")] public bool IsEmpty { get; set; }
}

public class ExecHangarSnapshotDto
{
    [JsonPropertyName("isOpen")] public bool IsOpen { get; set; }
    [JsonPropertyName("greensLit")] public int GreensLit { get; set; }
    [JsonPropertyName("isFinalActiveTail")] public bool IsFinalActiveTail { get; set; }
    [JsonPropertyName("timeToTransitionSeconds")] public double TimeToTransitionSeconds { get; set; }
    [JsonPropertyName("formattedCountdown")] public string FormattedCountdown { get; set; } = "";
    [JsonPropertyName("nextOpenUtc")] public string NextOpenUtc { get; set; } = "";
    [JsonPropertyName("nextCloseUtc")] public string NextCloseUtc { get; set; } = "";
    [JsonPropertyName("upcomingOpensUtc")] public List<string> UpcomingOpensUtc { get; set; } = new();
    [JsonPropertyName("calibrationLabel")] public string CalibrationLabel { get; set; } = "";
    [JsonPropertyName("isCustomAnchor")] public bool IsCustomAnchor { get; set; }
}

public class ScanProgressDto
{
    [JsonPropertyName("current")] public int Current { get; set; }
    [JsonPropertyName("total")] public int Total { get; set; }
    [JsonPropertyName("percent")] public double Percent { get; set; }
    [JsonPropertyName("currentFileName")] public string CurrentFileName { get; set; } = "";
    [JsonPropertyName("isCompleted")] public bool IsCompleted { get; set; }
    [JsonPropertyName("indexedSessions")] public int IndexedSessions { get; set; }
    [JsonPropertyName("totalEvents")] public int TotalEvents { get; set; }
    [JsonPropertyName("isDbUpdate")] public bool IsDbUpdate { get; set; }
    [JsonPropertyName("updateReason")] public string? UpdateReason { get; set; }
}

public class DbDiagnosticsDto
{
    [JsonPropertyName("databasePath")] public string DatabasePath { get; set; } = "";
    [JsonPropertyName("databaseSizeBytes")] public long DatabaseSizeBytes { get; set; }
    [JsonPropertyName("formattedSize")] public string FormattedSize { get; set; } = "0 B";
    [JsonPropertyName("sqliteVersion")] public string SqliteVersion { get; set; } = "3.45";
    [JsonPropertyName("journalMode")] public string JournalMode { get; set; } = "WAL";
    [JsonPropertyName("installedSchemaVersion")] public int InstalledSchemaVersion { get; set; }
    [JsonPropertyName("currentSchemaVersion")] public int CurrentSchemaVersion { get; set; }
    [JsonPropertyName("installedParserVersion")] public int InstalledParserVersion { get; set; }
    [JsonPropertyName("currentParserVersion")] public int CurrentParserVersion { get; set; }
    [JsonPropertyName("sessionCount")] public int SessionCount { get; set; }
    [JsonPropertyName("eventCount")] public int EventCount { get; set; }
    [JsonPropertyName("contractCount")] public int ContractCount { get; set; }
    [JsonPropertyName("fleetShipCount")] public int FleetShipCount { get; set; }
    [JsonPropertyName("poiCount")] public int PoiCount { get; set; }
    [JsonPropertyName("reputationCount")] public int ReputationCount { get; set; }
    [JsonPropertyName("warehouseItemCount")] public int WarehouseItemCount { get; set; }
    [JsonPropertyName("integrityCheckOk")] public bool IntegrityCheckOk { get; set; }
    [JsonPropertyName("integrityMessage")] public string IntegrityMessage { get; set; } = "OK";
    [JsonPropertyName("checkedAt")] public string CheckedAt { get; set; } = "";
    [JsonPropertyName("isSynchronous")] public bool IsSynchronous { get; set; } = true;
}

public class PhotinoBridge
{
    public static PhotinoBridge? Current { get; private set; }

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private PhotinoWindow? _window;
    private LogTailer? _tailer;
    private readonly LogParser _parser = new();
    private string? _currentLogPath;
    private string? _activeSessionName;
    private string _selectedSession = "__live__";
    private string? _currentShip;
    private DateTime? _lastEventTime;
    private readonly List<LogEventDto> _liveEvents = new();
    private readonly object _liveEventsLock = new();
    private readonly object _sendLock = new();
    private volatile bool _isWebviewReady = false;
    private bool _hasSyncedLogs = false;
    private string? _lastEndReason;

    private record SessionMetadataCache(
        string? Pilot,
        string? Shard,
        string? Version,
        string? ShardNumber,
        string RegionCode,
        string RegionName,
        string RegionFlag
    );

    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, SessionMetadataCache> _sessionMetaCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> _knownSessionFiles = new(StringComparer.OrdinalIgnoreCase);

    private readonly OcrEngineService _ocrEngine = new();
    private readonly WalletCapture _walletCapture;
    private readonly ScTelemetryService _telemetryService = new();
    private readonly AuroraVoiceService _auroraService = new();
    private readonly NativeScanIndicator _walletScanIndicator = new("mobiGlas aUEC Scan", 0x22D3EE);
    private readonly NativeScanIndicator _contractScanIndicator = new("Auftrag Scan", 0x38BDF8);
    private readonly NativeMiniHudOverlay _miniHudOverlay = new();
    private readonly NativeToastOverlay _toastOverlay = new();
    private readonly ScreenshotLoadoutWatcher _screenshotWatcher;
    private readonly ScreenshotCleanupService _screenshotCleanup;

    private Updater.Info? _latestUpdateInfo;
    private System.Threading.Timer? _updateCheckTimer;
    private System.Threading.Timer? _refineryCheckTimer;
    private System.Threading.Timer? _serverPingTimer;
    private System.Threading.Timer? _gameProcessTimer;
    private bool _lastIsGameRunning = false;
    private int? _currentPingMs;
    private string? _lastPingTarget;
    private DateTime _lastPingTime = DateTime.MinValue;
    private bool _isMeasuringPing;

    public PhotinoBridge()
    {
        var s = Settings.Load();
        _auroraService.IsEnabled = s.AuroraIntegrationEnabled;
        _auroraService.Volume = s.AuroraVolume;
        _auroraService.ShipGreetingsEnabled = s.AuroraShipGreetings;
        _auroraService.BlueprintsEnabled = s.AuroraBlueprints;
        _auroraService.SafetyZonesEnabled = s.AuroraSafetyZones;
        _auroraService.RestrictedZonesEnabled = s.AuroraRestrictedZones;
        _auroraService.MonitoredSpaceEnabled = s.AuroraMonitoredSpace;
        _auroraService.JurisdictionsEnabled = s.AuroraJurisdictions;
        _auroraService.QuantumArrivalEnabled = s.AuroraQuantumArrival;
        _auroraService.PlayerDeathEnabled = s.AuroraPlayerDeath;
        _auroraService.ServerErrorsEnabled = s.AuroraServerErrors;
        _auroraService.AtcAndLandingEnabled = s.AuroraAtcAndLanding;
        _auroraService.MaintenanceEnabled = s.AuroraMaintenance;
        _auroraService.DestinationsEnabled = s.AuroraDestinations;
        _auroraService.ShipSystemsEnabled = s.AuroraShipSystems;
        UexApiClient.SetApiKey(s.UexApiKey);
        I18n.Instance.SetLanguage(s.AppLanguage ?? "Auto");
        _currentLogPath = s.LogPath ?? PathFinder.FindBest();
        Localization.Hint(_currentLogPath);

        _walletCapture = new WalletCapture(
            _ocrEngine,
            () => Settings.Load().WalletRegion ?? ScreenCapture.GetDefaultWalletRegion(),
            () => Settings.Load().AutoOcrEnabled && !_telemetryService.IsConnected,
            () => Settings.Load().Balance);
        _walletCapture.BalanceCaptured += OnBalanceCaptured;

        // Wire official Star Citizen SDK 5.0.0 gRPC Telemetry API
        _telemetryService.SnapshotUpdated += snap => Broadcast("TELEMETRY_UPDATE", snap);
        _telemetryService.HudRelevantChanged += _ => Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
        _telemetryService.UecBalanceChanged += OnTelemetryBalanceChanged;
        _telemetryService.DiscreteGameEvent += OnTelemetryDiscreteEvent;

        var telemetryPass = s.TelemetryPassphrase;
        if (string.IsNullOrWhiteSpace(telemetryPass))
        {
            var cfgPass = UserCfgTelemetryHelper.ReadPassphraseFromUserCfg(_currentLogPath);
            if (!string.IsNullOrWhiteSpace(cfgPass))
            {
                telemetryPass = cfgPass;
                Settings.SaveTelemetryPassphrase(cfgPass);
                Logger.Log("[TELEMETRY] Passphrase automatisch aus user.cfg importiert.");
            }
        }
        _telemetryService.Configure(s.TelemetryEnabled, s.TelemetryHost, s.TelemetryPort, telemetryPass, reconnectNow: s.TelemetryEnabled && !string.IsNullOrWhiteSpace(telemetryPass));

        _screenshotWatcher = new ScreenshotLoadoutWatcher(_ocrEngine)
        {
            CurrentShipProvider = () => (!string.IsNullOrWhiteSpace(_currentShip) && _currentShip != "—") ? _currentShip : null
        };
        _screenshotCleanup = new ScreenshotCleanupService(_ocrEngine);
        _screenshotWatcher.OnLoadoutDetected += res =>
        {
            try
            {
                var targetShip = res.ShipName;
                if (string.IsNullOrWhiteSpace(targetShip) && !string.IsNullOrWhiteSpace(_currentShip) && _currentShip != "—" && FleetCatalog.IsKnownCatalogShip(_currentShip))
                {
                    targetShip = _currentShip;
                }

                if (res.Success && !string.IsNullOrWhiteSpace(targetShip) && ((res.Components != null && res.Components.Count > 0) || !string.IsNullOrWhiteSpace(res.Livery)))
                {
                    var compsJson = res.Components != null && res.Components.Count > 0
                        ? JsonSerializer.Serialize(res.Components, JsonOpts)
                        : "[]";
                    Database.SaveFleetShipComponents(targetShip, res.Livery, compsJson, res.IsFullSnapshot);
                    Broadcast("FLEET_UPDATED", GetFleetResponse());

                    var compCount = res.Components?.Count ?? 0;
                    var subtitle = !string.IsNullOrWhiteSpace(res.Livery)
                        ? $"{compCount} Komponenten · Lackierung: {res.Livery}"
                        : $"{compCount} Komponenten erfasst";
                    _toastOverlay.ShowToast("🛸", "SCHIFFS-AUSRÜSTUNG ERFASST", targetShip, subtitle, 0x00EED322u);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("ScreenshotWatcher.OnLoadoutDetected Save", ex);
            }
            Broadcast("SCREENSHOT_LOADOUT_DETECTED", res);
        };
        _screenshotWatcher.OnContractDetected += contract =>
        {
            try
            {
                if (contract != null && contract.Reward > 0 && !string.IsNullOrWhiteSpace(contract.Title))
                {
                    Database.SaveContract(contract);
                    Broadcast("MISSIONS_UPDATED", GetMissionsData());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));

                    var rewardStr = contract.Reward > 0 ? $"{contract.Reward:N0} aUEC" : "—";
                    var orgStr = !string.IsNullOrWhiteSpace(contract.ContractedBy) ? $" · {contract.ContractedBy}" : "";
                    _toastOverlay.ShowToast("📋", "AUFTRAG ERFASST", contract.Title, $"{rewardStr}{orgStr}", 0x0038BDF8u);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("ScreenshotWatcher.OnContractDetected Save", ex);
            }
            Broadcast("SCREENSHOT_CONTRACT_DETECTED", contract);
        };
        try
        {
            _screenshotWatcher.StartWatching();
        }
        catch (Exception ex)
        {
            Logger.Log($"ScreenshotWatcher Start: {ex.Message}");
        }

        _refineryCheckTimer = new System.Threading.Timer(_ => CheckRefineryCompletions(), null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10));
        _serverPingTimer = new System.Threading.Timer(_ => TriggerServerPing(), null, TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(20));
        _gameProcessTimer = new System.Threading.Timer(_ => CheckGameProcess(), null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3));

        // Globaler Hotkey (Alt+H) für Mini-HUD
        GlobalHotkey.HotkeyPressed += () =>
        {
            _miniHudOverlay.Toggle();
            var curS = Settings.Load();
            curS.OverlayEnabled = _miniHudOverlay.IsVisible;
            Settings.Save(curS);
            Broadcast("OVERLAY_STATE", new { isOverlayActive = _miniHudOverlay.IsVisible });
        };
        if (s.GlobalHotkeyEnabled)
        {
            GlobalHotkey.Start();
        }
        if (s.OverlayEnabled)
        {
            _miniHudOverlay.SetVisible(true);
        }
        _miniHudOverlay.VisibilityChanged += visible =>
        {
            Broadcast("OVERLAY_STATE", new { isOverlayActive = visible });
        };

        CitizenService.ProfileResolved += profile =>
        {
            try
            {
                Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
            }
            catch (Exception ex)
            {
                Logger.Error("CitizenService.ProfileResolved", ex);
            }
        };

        AutoLoadTracker.Instance.EntriesChanged += () =>
        {
            try
            {
                if (_isWebviewReady)
                {
                    Broadcast("AUTOLOAD_UPDATED", GetAutoLoadEntries());
                }
            }
            catch (Exception ex)
            {
                Logger.Error("AutoLoadTracker.EntriesChanged", ex);
            }
        };

        AutoLoadTracker.Instance.AutoLoadCompleted += entry =>
        {
            try
            {
                var s = Settings.Load();
                if (s.ToastEnabled)
                {
                    _toastOverlay.ShowToast("📦", "FRACHTAUFZUG BEREIT", $"{entry.TotalScu} SCU {entry.CommodityName}", $"{entry.ShopName} fertig verladen!", 0x0000D0FFu);
                }

                if (_isWebviewReady)
                {
                    Broadcast("AUTOLOAD_COMPLETED", new
                    {
                        id = entry.Id,
                        title = "Frachtaufzug bereit",
                        message = $"{entry.TotalScu} SCU {entry.CommodityName} ({entry.Kind}) fertig geladen ({entry.ShopName})",
                        shop = entry.ShopName,
                        scu = entry.TotalScu,
                        commodity = entry.CommodityName
                    });
                }
            }
            catch (Exception ex)
            {
                Logger.Error("AutoLoadTracker.AutoLoadCompleted", ex);
            }
        };
    }

    private void OnBalanceCaptured(long newBalance)
    {
        if (newBalance <= 0 || newBalance > 1_000_000_000_000L) return;

        var s = Settings.Load();
        long oldBalance = s.Balance;

        // Plausibilitäts-Schutz: Verhindert, dass während des mobiGlas Fade-Ins nur abgeschnittene Endziffern erfasst werden (z. B. "385" statt "11.812.385")
        if (oldBalance > 50_000 && newBalance < oldBalance)
        {
            int newDigits = newBalance.ToString().Length;
            long modulus = (long)Math.Pow(10, newDigits);
            if (oldBalance % modulus == newBalance)
            {
                Logger.Log($"[WalletOCR] Abgewiesen: {newBalance:N0} aUEC ist ein unvollständiger Fade-In Teilausschnitt des bisherigen Kontostands ({oldBalance:N0} aUEC).");
                return;
            }

            if (newBalance < oldBalance * 0.15 && newDigits < oldBalance.ToString().Length)
            {
                Logger.Log($"[WalletOCR] Plausibilitätswarnung: Extremer Abfall von {oldBalance:N0} auf {newBalance:N0} aUEC ohne Ausgabenbeleg abgewiesen.");
                return;
            }
        }

        s.Balance = newBalance;
        s.BalanceSetAt = DateTime.UtcNow;
        Settings.Save(s);

        Logger.Log($"OnBalanceCaptured: mobiGlas Kontostand aktualisiert: {newBalance:N0} aUEC (Vorher: {oldBalance:N0} aUEC).");

        long diff = oldBalance - newBalance;
        if (oldBalance > 0 && diff > 0)
        {
            // 1. Prüfen, ob kürzlich ein Betankungs- oder Wartungs-Event ohne Betrag erfasst wurde
            bool updated = false;
            lock (_liveEventsLock)
            {
                var targetEvent = _liveEvents.FirstOrDefault(x =>
                    x.Kind == "Maintenance" &&
                    (x.Description.Contains("Betankung", StringComparison.OrdinalIgnoreCase) ||
                     x.Description.Contains("Wartung", StringComparison.OrdinalIgnoreCase) ||
                     x.Description.Contains("Refuel", StringComparison.OrdinalIgnoreCase)) &&
                    (x.Amount == null || x.Amount == 0));

                if (targetEvent != null)
                {
                    targetEvent.Amount = -diff;
                    targetEvent.Description = $"{targetEvent.Description} (-{diff:N0} aUEC)";
                    Database.UpdateRecentEventAmount(_activeSessionName ?? "Game.log", "Maintenance", "Betankung", -diff, targetEvent.Description);
                    updated = true;
                    Logger.Log($"[WalletOCR] Betankungskosten von -{diff:N0} aUEC erfolgreich auf Log-Event gebucht.");
                    _toastOverlay.ShowToast("⛽", "BETANKUNG BERECHNET", $"-{diff:N0} aUEC", _currentShip ?? "Schiff", 0x0038BDF8u);
                }
            }

            if (updated)
            {
                Broadcast("LIVE_EVENTS_LOADED", _liveEvents.ToList());
            }
            else if (diff >= 100 && diff <= 50_000_000)
            {
                // Allgemeines ungeloggtes Wartungs- / Service-Delta verbuchen
                var nowTs = DateTime.UtcNow;
                var ship = _currentShip != "—" ? _currentShip : null;
                var detail = $"⛽ Schiffswartung & Service (-{diff:N0} aUEC)";
                Database.InsertCustomEvent(_activeSessionName ?? "Game.log", nowTs, EventKind.Maintenance, -diff, detail, ship);

                var dto = new LogEventDto
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Timestamp = nowTs.ToLocalTime().ToString("HH:mm:ss"),
                    Category = "wallet",
                    Kind = EventKind.Maintenance.ToString(),
                    KindText = "Finanzen",
                    Icon = "⛽",
                    Title = "Finanzen",
                    Description = detail,
                    Amount = -diff,
                    Ship = ship,
                    RawText = $"Wallet OCR Delta: -{diff:N0} aUEC"
                };

                lock (_liveEventsLock)
                {
                    _liveEvents.Insert(0, dto);
                }

                Broadcast("LOG_EVENT", dto);
                _toastOverlay.ShowToast("⛽", "WARTUNG BERECHNET", $"-{diff:N0} aUEC", ship ?? "Schiff", 0x0038BDF8u);
            }
        }

        _walletScanIndicator.FlashGreen();
        Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
        Broadcast("STATUS_UPDATE", GetAppStatus());
        Broadcast("finance_response", GetFinanceOverview());
    }

    private void OnTelemetryBalanceChanged(long newBalance, long delta)
    {
        if (newBalance < 0 || newBalance > 1_000_000_000_000L) return;

        var s = Settings.Load();
        long oldBalance = s.Balance;
        if (oldBalance == newBalance) return;

        s.Balance = newBalance;
        s.BalanceSetAt = DateTime.UtcNow;
        Settings.Save(s);

        Logger.Log($"[TELEMETRY] Live aUEC Kontostand aktualisiert: {newBalance:N0} aUEC (Delta: {(delta >= 0 ? "+" : "")}{delta:N0} aUEC).");

        if (s.AutoRecordWalletDelta && oldBalance > 0 && delta != 0 && Math.Abs(delta) >= 50 && Math.Abs(delta) <= 500_000_000)
        {
            var nowTs = DateTime.UtcNow;
            var ship = !string.IsNullOrWhiteSpace(_currentShip) && _currentShip != "—" ? _currentShip : null;
            var isSpend = delta < 0;
            var kind = isSpend ? EventKind.TransferOut : EventKind.TransferIn;
            var detail = isSpend
                ? $"💳 Live-Telemetry Ausgabe ({delta:N0} aUEC)"
                : $"💰 Live-Telemetry Einnahme (+{delta:N0} aUEC)";

            // Only insert if no recent identical financial log event was recorded in the last 8 seconds
            bool duplicateFound;
            lock (_liveEventsLock)
            {
                duplicateFound = _liveEvents.Take(10).Any(e => e.Amount == delta);
            }

            if (!duplicateFound)
            {
                Database.InsertCustomEvent(_activeSessionName ?? "Game.log", nowTs, kind, delta, detail, ship);
                var dto = new LogEventDto
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Timestamp = nowTs.ToLocalTime().ToString("HH:mm:ss"),
                    Category = "wallet",
                    Kind = kind.ToString(),
                    KindText = "Finanzen (API)",
                    Icon = isSpend ? "💳" : "💰",
                    Title = "Finanzen (Telemetry API)",
                    Description = detail,
                    Amount = delta,
                    Ship = ship,
                    RawText = $"SC Telemetry gRPC uec_balance: {oldBalance:N0} → {newBalance:N0}"
                };
                lock (_liveEventsLock)
                {
                    _liveEvents.Insert(0, dto);
                }
                Broadcast("LOG_EVENT", dto);
            }
        }

        Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
        Broadcast("STATUS_UPDATE", GetAppStatus());
        Broadcast("finance_response", GetFinanceOverview());
    }

    private void OnTelemetryDiscreteEvent(string eventType)
    {
        Logger.Log($"[TELEMETRY] Diskretes Spielereignis: {eventType}");
        var s = Settings.Load();
        if (eventType == "ActorDead" && s.ToastEnabled)
        {
            _toastOverlay.ShowToast("💀", "PILOT GESTORBEN", "Telemetry API Ereignis", "Wiederbelebung ausstehend", 0x004444EFu);
        }
        else if (eventType == "ActorDowned" && s.ToastEnabled)
        {
            _toastOverlay.ShowToast("🩸", "PILOT KAMPFUNFÄHIG", "Telemetry API Ereignis", "Medizinische Hilfe erforderlich", 0x000BB5F5u);
        }
    }

    public void Initialize(PhotinoWindow window)
    {
        Current = this;
        _window = window;
        _currentLogPath = Settings.Load().LogPath ?? PathFinder.FindBest();
        Localization.Hint(_currentLogPath);

        // Sofortige Initialisierung und Backlog-Catchup des LogTailers für die aktive Game.log
        if (!string.IsNullOrEmpty(_currentLogPath) && File.Exists(_currentLogPath))
        {
            StartLogTailer(_currentLogPath);
        }

        // Initialize plugin manager subsystem (discovers plugins, starts HTTP server)
        PluginManager.Instance.Initialize();

        // Register Web Message Handler (Receives client_ready from frontend React app)
        _window.RegisterWebMessageReceivedHandler((sender, rawMessage) =>
        {
            Task.Run(() => HandleIncomingMessage(rawMessage));
        });

        // Regelmäßige Update-Prüfung alle 6 Stunden
        _updateCheckTimer = new System.Threading.Timer(async _ =>
        {
            await CheckForAppUpdatesAsync(broadcastIfAvailable: true);
        }, null, TimeSpan.FromMinutes(1), TimeSpan.FromHours(6));

        // Online-Missionskatalog aus SCVerse synchronisieren (automatischer Hintergrund-Sync)
        MissionOnlineSyncService.MissionsSynchronized += () =>
        {
            Broadcast("MISSIONS_UPDATED", GetMissionsData());
        };
        MissionOnlineSyncService.StartAutoSync();

        // Auto-Clipboard-POI-Watcher initialisieren & Events an Frontend streamen
        PoiClipboardWatcher.OnLocationDetected += reading =>
        {
            Broadcast("LOCATION_COPIED", reading);
            Broadcast("USER_POIS_UPDATED", GetUserPoisData(null));
            try
            {
                var subtitle = !string.IsNullOrEmpty(reading.SavedPoiName)
                    ? $"{reading.DetectedSystem} · {reading.SavedPoiName}"
                    : $"{reading.DetectedSystem} (X:{reading.X:N0} Y:{reading.Y:N0})";

                _toastOverlay.ShowToast(
                    "📍",
                    "GPS-WEGPUNKT HINZUGEFÜGT",
                    reading.SavedPoiName ?? "GPS-Wegpunkt",
                    subtitle,
                    0x000BB5F5u
                );
            }
            catch (Exception ex)
            {
                Logger.Error("PoiClipboardWatcher OnLocationDetected Toast", ex);
            }
        };
        PoiClipboardWatcher.Start();
    }

    public void SendResponse<T>(string? requestId, string type, T payload)
    {
        if (_window == null) return;
        var msg = new
        {
            id = requestId,
            type,
            payload,
        };
        SendRaw(JsonSerializer.Serialize(msg, JsonOpts));
    }

    public void SendError(string? requestId, string errorMessage)
    {
        if (_window == null) return;
        var msg = new
        {
            id = requestId,
            type = "error",
            error = errorMessage,
        };
        SendRaw(JsonSerializer.Serialize(msg, JsonOpts));
    }

    public void Broadcast<T>(string type, T payload)
    {
        if (type == "HUD_UPDATE" && payload is HudTelemetryDto hudDto)
        {
            _miniHudOverlay.UpdateTelemetry(hudDto);
        }
        if (_window == null) return;
        var msg = new
        {
            type,
            payload,
        };
        SendRaw(JsonSerializer.Serialize(msg, JsonOpts));
    }

    private void SendRaw(string json)
    {
        if (!_isWebviewReady || _window == null) return;
        lock (_sendLock)
        {
            try
            {
                _window.Invoke(() =>
                {
                    try
                    {
                        _window.SendWebMessage(json);
                    }
                    catch (ApplicationException)
                    {
                        // Ignored if window closed or shutting down
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("PhotinoBridge.SendWebMessage", ex);
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Error("PhotinoBridge.SendRaw", ex);
            }
        }
    }

    private async Task HandleIncomingMessage(string raw)
    {
        try
        {
            var req = JsonSerializer.Deserialize<IpcMessage>(raw, JsonOpts);
            if (req == null) return;

            if (!_isWebviewReady)
            {
                _isWebviewReady = true;
            }

            if (req.Type == "client_ready")
            {
                SendResponse(req.Id, "client_ready_ack", new { ok = true });

                _ = Task.Run(async () =>
                {
                    try
                    {
                        if (_tailer == null && !string.IsNullOrEmpty(_currentLogPath) && File.Exists(_currentLogPath))
                        {
                            StartLogTailer(_currentLogPath);
                        }
                        else
                        {
                            List<LogEventDto> snapshot;
                            lock (_liveEventsLock)
                            {
                                snapshot = _liveEvents.Take(100).ToList();
                            }
                            Broadcast("LIVE_EVENTS_LOADED", snapshot);
                            Broadcast("HUD_UPDATE", GetHudTelemetry("__live__"));
                            Broadcast("MISSIONS_UPDATED", GetMissionsData());
                            Broadcast("STATUS_UPDATE", GetAppStatus());
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("PhotinoBridge.StartLogTailerOnReady", ex);
                    }

                    if (!_hasSyncedLogs)
                    {
                        _hasSyncedLogs = true;
                        SyncAllLogs(forceRescan: false);
                    }

                    // Automatische Cloud-Synchronisation im Hintergrund prüfen
                    try
                    {
                        var startSettings = Settings.Load();
                        if (startSettings.AutoCloudSyncEnabled && !string.IsNullOrWhiteSpace(startSettings.CloudStoragePath))
                        {
                            _ = Task.Run(() =>
                            {
                                try
                                {
                                    MaintenanceService.SyncLogsToCloud(startSettings.CloudStoragePath, _currentLogPath);
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("AutoCloudSyncOnReady", ex);
                                }
                            });
                        }
                    }
                    catch { }

                    // Auto-Check auf App-Updates nach Start
                    try
                    {
                        await Task.Delay(2500);
                        await CheckForAppUpdatesAsync(broadcastIfAvailable: true);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("PhotinoBridge.AutoCheckUpdateOnReady", ex);
                    }
                });
                return;
            }

            switch (req.Type)
            {
                case "check_update":
                    var updResult = await CheckForAppUpdatesAsync(broadcastIfAvailable: true);
                    SendResponse(req.Id, "check_update_response", updResult);
                    break;

                case "apply_update":
                    var applyRes = await ApplyAppUpdateAsync();
                    SendResponse(req.Id, "apply_update_response", applyRes);
                    break;

                case "open_external_url":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("url", out var urlProp))
                    {
                        var uStr = urlProp.GetString();
                        if (!string.IsNullOrEmpty(uStr))
                        {
                            try
                            {
                                Process.Start(new ProcessStartInfo { FileName = uStr, UseShellExecute = true });
                            }
                            catch (Exception ex)
                            {
                                Logger.Error("OpenExternalUrl", ex);
                            }
                        }
                    }
                    SendResponse(req.Id, "open_external_url_response", new { ok = true });
                    break;

                case "play_aurora_test_sound":
                    _auroraService.PlayTestSound();
                    SendResponse(req.Id, "play_aurora_test_sound_response", new { ok = true });
                    break;

                case "test_uex_api_key":
                    string? testKey = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("apiKey", out var keyEl))
                    {
                        testKey = keyEl.GetString();
                    }
                    if (string.IsNullOrWhiteSpace(testKey)) testKey = null;
                    else testKey = testKey.Trim();

                    var curSettings = Settings.Load();
                    curSettings.UexApiKey = testKey;
                    Settings.Save(curSettings);
                    UexApiClient.SetApiKey(testKey);

                    var testRes = await UexApiClient.TestConnectionAsync(testKey);
                    SendResponse(req.Id, "test_uex_api_key_response", new { success = testRes.Success, message = testRes.Message });
                    break;

                case "get_status":
                    SendResponse(req.Id, "status_response", GetAppStatus());
                    break;

                case "get_sessions":
                    SendResponse(req.Id, "sessions_response", GetSessions());
                    break;

                case "get_events":
                    string? category = null;
                    string? search = null;
                    string? session = null;
                    int limit = 100;
                    int offset = 0;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("session", out var sessProp)) session = sessProp.GetString();
                        if (req.Payload.Value.TryGetProperty("category", out var catProp)) category = catProp.GetString();
                        if (req.Payload.Value.TryGetProperty("search", out var sProp)) search = sProp.GetString();
                        if (req.Payload.Value.TryGetProperty("limit", out var limProp)) limit = limProp.GetInt32();
                        if (req.Payload.Value.TryGetProperty("offset", out var offProp)) offset = offProp.GetInt32();
                    }
                    SendResponse(req.Id, "events_response", GetEvents(session, category, search, limit, offset));
                    break;

                case "get_autoload_entries":
                    SendResponse(req.Id, "autoload_entries_response", GetAutoLoadEntries());
                    break;

                case "discard_autoload_entry":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("id", out var aidProp))
                    {
                        var aid = aidProp.GetString();
                        if (!string.IsNullOrEmpty(aid))
                        {
                            AutoLoadTracker.Instance.DiscardEntry(aid);
                        }
                    }
                    SendResponse(req.Id, "discard_autoload_entry_response", GetAutoLoadEntries());
                    break;

                case "plan_containers":
                    int planTargetScu = 0;
                    int planShipMaxScu = 32;
                    string? planSizes = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("targetScu", out var tProp) && tProp.TryGetInt32(out var tVal))
                            planTargetScu = tVal;
                        if (req.Payload.Value.TryGetProperty("shipMaxContainerScu", out var mProp) && mProp.TryGetInt32(out var mVal))
                            planShipMaxScu = mVal;
                        if (req.Payload.Value.TryGetProperty("containerSizes", out var sProp))
                            planSizes = sProp.GetString();
                    }
                    SendResponse(req.Id, "plan_containers_response", PlanContainers(planTargetScu, planShipMaxScu, planSizes));
                    break;

                case "get_exec_hangar_status":
                    SendResponse(req.Id, "exec_hangar_status_response", GetExecHangarSnapshot());
                    break;

                case "reanchor_exec_hangar":
                    var reanchorSettings = Settings.Load();
                    reanchorSettings.ExecHangarAnchorOverrideUtc = DateTime.UtcNow;
                    Settings.Save(reanchorSettings);
                    var reanchoredSnap = GetExecHangarSnapshot();
                    SendResponse(req.Id, "reanchor_exec_hangar_response", reanchoredSnap);
                    Broadcast("EXEC_HANGAR_UPDATED", reanchoredSnap);
                    break;

                case "reset_exec_hangar_anchor":
                    var resetSettings = Settings.Load();
                    resetSettings.ExecHangarAnchorOverrideUtc = null;
                    Settings.Save(resetSettings);
                    var resetSnap = GetExecHangarSnapshot();
                    SendResponse(req.Id, "reset_exec_hangar_anchor_response", resetSnap);
                    Broadcast("EXEC_HANGAR_UPDATED", resetSnap);
                    break;

                case "get_finance":
                    string? finScope = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("scope", out var scpProp))
                    {
                        finScope = scpProp.GetString();
                    }
                    SendResponse(req.Id, "finance_response", GetFinanceOverview(finScope));
                    break;

                case "get_warehouse":
                    string? locFilter = null;
                    string? catFilter = null;
                    string? whSearch = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("location", out var lfProp)) locFilter = lfProp.GetString();
                        if (req.Payload.Value.TryGetProperty("category", out var cfProp)) catFilter = cfProp.GetString();
                        if (req.Payload.Value.TryGetProperty("search", out var wsProp)) whSearch = wsProp.GetString();
                    }
                    SendResponse(req.Id, "warehouse_response", GetWarehouseData(locFilter, catFilter, whSearch));
                    break;

                case "adjust_warehouse_qty":
                    if (req.Payload.HasValue)
                    {
                        string loc = req.Payload.Value.GetProperty("location").GetString() ?? "";
                        string itemClass = req.Payload.Value.GetProperty("itemClass").GetString() ?? "";
                        int delta = req.Payload.Value.GetProperty("delta").GetInt32();
                        Database.AdjustWarehouseItemQuantity(loc, itemClass, delta);
                        SendResponse(req.Id, "adjust_warehouse_qty_response", GetWarehouseData(loc, null, null));
                        Broadcast("WAREHOUSE_UPDATED", GetWarehouseData(null, null, null));
                    }
                    break;

                case "delete_warehouse_item":
                    if (req.Payload.HasValue)
                    {
                        string loc = req.Payload.Value.GetProperty("location").GetString() ?? "";
                        string itemClass = req.Payload.Value.GetProperty("itemClass").GetString() ?? "";
                        Database.DeleteWarehouseItem(loc, itemClass);
                        SendResponse(req.Id, "delete_warehouse_item_response", GetWarehouseData(loc, null, null));
                        Broadcast("WAREHOUSE_UPDATED", GetWarehouseData(null, null, null));
                    }
                    break;

                case "clear_warehouse_location":
                    if (req.Payload.HasValue)
                    {
                        string loc = req.Payload.Value.GetProperty("location").GetString() ?? "";
                        Database.ClearWarehouseLocation(loc);
                        SendResponse(req.Id, "clear_warehouse_location_response", GetWarehouseData(null, null, null));
                        Broadcast("WAREHOUSE_UPDATED", GetWarehouseData(null, null, null));
                    }
                    break;

                case "get_fleet":
                    SendResponse(req.Id, "fleet_response", GetFleetResponse());
                    break;

                case "toggle_ship_hangar":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var tshProp))
                    {
                        var sName = tshProp.GetString() ?? "";
                        var custom = Database.GetAllFleetCustomData();
                        custom.TryGetValue(sName, out var exCd);
                        bool newHangar = !(exCd?.InHangar ?? false);
                        string newAcq = newHangar ? "Pledge Store" : "Geliehen / Free Fly";
                        bool newPledge = newHangar;
                        int newUsd = exCd?.PledgeUsd ?? FleetCatalog.Lookup(sName).PledgeValueUsd;
                        string newIns = exCd?.Insurance ?? FleetCatalog.Lookup(sName).DefaultInsurance;
                        string newNotes = exCd?.Notes ?? "";
                        Database.SaveFleetShipCustomData(sName, newHangar, newPledge, newUsd, newIns, newAcq, newNotes);
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "toggle_ship_hangar_response", fleetRes);
                    }
                    break;

                case "add_catalog_ship_to_hangar":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var ashProp))
                    {
                        var sName = ashProp.GetString() ?? "";
                        var cat = FleetCatalog.Lookup(sName);
                        Database.SaveFleetShipCustomData(sName, true, true, cat.PledgeValueUsd, cat.DefaultInsurance, "Pledge Store", "");
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "add_catalog_ship_to_hangar_response", fleetRes);
                    }
                    break;

                case "remove_ship_from_hangar":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var rshProp))
                    {
                        var sName = rshProp.GetString() ?? "";
                        var custom = Database.GetAllFleetCustomData();
                        custom.TryGetValue(sName, out var exCd);
                        Database.SaveFleetShipCustomData(sName, false, false, exCd?.PledgeUsd ?? 0, exCd?.Insurance ?? "", "Geliehen / Free Fly", exCd?.Notes ?? "");
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "remove_ship_from_hangar_response", fleetRes);
                    }
                    break;

                case "cycle_ship_acquisition":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var csaProp))
                    {
                        var sName = csaProp.GetString() ?? "";
                        var custom = Database.GetAllFleetCustomData();
                        custom.TryGetValue(sName, out var exCd);
                        var curAcq = exCd?.Acquisition ?? "Geliehen / Free Fly";
                        var nextAcq = curAcq switch
                        {
                            "Pledge Store" => "In-Game (aUEC)",
                            "In-Game (aUEC)" => "Miete (Rental)",
                            "Miete (Rental)" => "Geliehen / Free Fly",
                            _ => "Pledge Store"
                        };
                        // Herkunftsschutz: Ein Schiff im persönlichen Hangar (mit Stern) darf niemals durch das Ändern der Herkunft aus dem Hangar fliegen!
                        bool inHangar = (exCd?.InHangar ?? false) || nextAcq is "Pledge Store" or "In-Game (aUEC)";
                        bool isPledge = nextAcq == "Pledge Store";
                        int pledgeUsd = exCd?.PledgeUsd ?? FleetCatalog.Lookup(sName).PledgeValueUsd;
                        string ins;
                        if (nextAcq == "In-Game (aUEC)")
                        {
                            ins = "Standard In-Game";
                        }
                        else if (nextAcq == "Miete (Rental)")
                        {
                            ins = "Miet-Versicherung";
                        }
                        else if (nextAcq == "Geliehen / Free Fly")
                        {
                            ins = "—";
                        }
                        else
                        {
                            ins = (!string.IsNullOrWhiteSpace(exCd?.Insurance) && !exCd.Insurance.Contains("Standard") && !exCd.Insurance.Contains("Miet") && exCd.Insurance != "—")
                                ? exCd.Insurance
                                : FleetCatalog.Lookup(sName).DefaultInsurance;
                        }
                        string notes = exCd?.Notes ?? "";
                        Database.SaveFleetShipCustomData(sName, inHangar, isPledge, pledgeUsd, ins, nextAcq, notes);
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "cycle_ship_acquisition_response", fleetRes);
                    }
                    break;

                case "set_ship_acquisition":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var ssaNameProp) &&
                        req.Payload.Value.TryGetProperty("acquisition", out var ssaAcqProp))
                    {
                        var sName = ssaNameProp.GetString() ?? "";
                        var targetAcq = ssaAcqProp.GetString() ?? "Pledge Store";
                        var custom = Database.GetAllFleetCustomData();
                        custom.TryGetValue(sName, out var exCd);

                        // Herkunftsschutz: Ein Schiff im persönlichen Hangar (mit Stern) behält in_hangar = true
                        bool inHangar = (exCd?.InHangar ?? false) || targetAcq is "Pledge Store" or "In-Game (aUEC)";
                        bool isPledge = targetAcq == "Pledge Store";
                        int pledgeUsd = exCd?.PledgeUsd ?? FleetCatalog.Lookup(sName).PledgeValueUsd;
                        string ins;
                        if (targetAcq == "In-Game (aUEC)")
                        {
                            ins = "Standard In-Game";
                        }
                        else if (targetAcq == "Miete (Rental)")
                        {
                            ins = "Miet-Versicherung";
                        }
                        else if (targetAcq == "Geliehen / Free Fly")
                        {
                            ins = "—";
                        }
                        else
                        {
                            ins = (!string.IsNullOrWhiteSpace(exCd?.Insurance) && !exCd.Insurance.Contains("Standard") && !exCd.Insurance.Contains("Miet") && exCd.Insurance != "—")
                                ? exCd.Insurance
                                : FleetCatalog.Lookup(sName).DefaultInsurance;
                        }
                        string notes = exCd?.Notes ?? "";
                        Database.SaveFleetShipCustomData(sName, inHangar, isPledge, pledgeUsd, ins, targetAcq, notes);
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "set_ship_acquisition_response", fleetRes);
                    }
                    break;

                case "cycle_ship_insurance":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var csiProp))
                    {
                        var sName = csiProp.GetString() ?? "";
                        var custom = Database.GetAllFleetCustomData();
                        custom.TryGetValue(sName, out var exCd);
                        string acq = exCd?.Acquisition ?? "Pledge Store";
                        if (acq != "Pledge Store")
                        {
                            // In-Game gekaufte, gemietete oder geliehene Schiffe besitzen keine durchschaltbare Pledge-Versicherung
                            SendResponse(req.Id, "cycle_ship_insurance_response", GetFleetResponse());
                            break;
                        }
                        var curIns = exCd?.Insurance ?? "LTI (Lifetime)";
                        var nextIns = curIns switch
                        {
                            "LTI (Lifetime)" or "LTI" => "120 Monate (IAE)",
                            "120 Monate (IAE)" or "120M" => "24 Monate",
                            "24 Monate" or "24M" => "12 Monate",
                            "12 Monate" or "12M" => "6 Monate",
                            _ => "LTI (Lifetime)"
                        };
                        bool inHangar = exCd?.InHangar ?? true;
                        bool isPledge = true;
                        int pledgeUsd = exCd?.PledgeUsd ?? FleetCatalog.Lookup(sName).PledgeValueUsd;
                        string notes = exCd?.Notes ?? "";
                        Database.SaveFleetShipCustomData(sName, inHangar, isPledge, pledgeUsd, nextIns, acq, notes);
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "cycle_ship_insurance_response", fleetRes);
                    }
                    break;

                case "update_ship_pledge":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var uspProp) && req.Payload.Value.TryGetProperty("pledgeUsd", out var pUsdProp))
                    {
                        var sName = uspProp.GetString() ?? "";
                        int pUsd = pUsdProp.GetInt32();
                        var custom = Database.GetAllFleetCustomData();
                        custom.TryGetValue(sName, out var exCd);
                        Database.SaveFleetShipCustomData(sName, exCd?.InHangar ?? true, exCd?.IsPledge ?? true, pUsd, exCd?.Insurance ?? "LTI (Lifetime)", exCd?.Acquisition ?? "Pledge Store", exCd?.Notes ?? "");
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "update_ship_pledge_response", fleetRes);
                    }
                    break;

                case "update_ship_notes":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var usnProp) && req.Payload.Value.TryGetProperty("notes", out var notesProp))
                    {
                        var sName = usnProp.GetString() ?? "";
                        string notes = notesProp.GetString() ?? "";
                        var custom = Database.GetAllFleetCustomData();
                        custom.TryGetValue(sName, out var exCd);
                        Database.SaveFleetShipCustomData(sName, exCd?.InHangar ?? false, exCd?.IsPledge ?? false, exCd?.PledgeUsd ?? 0, exCd?.Insurance ?? "", exCd?.Acquisition ?? "Geliehen / Free Fly", notes);
                        var fleetRes = GetFleetResponse();
                        Broadcast("FLEET_UPDATED", fleetRes);
                        SendResponse(req.Id, "update_ship_notes_response", fleetRes);
                    }
                    break;

                case "set_current_ship":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var scsProp))
                    {
                        _currentShip = scsProp.GetString();
                        Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                        Broadcast("FLEET_UPDATED", GetFleetResponse());
                        SendResponse(req.Id, "set_current_ship_response", new { success = true, currentShip = _currentShip });
                    }
                    break;

                case "evaluate_ship_pips":
                    {
                        string? shipName = null;
                        List<string>? guns = null;
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("shipName", out var snProp)) shipName = snProp.GetString();
                            if (req.Payload.Value.TryGetProperty("guns", out var gnProp) && gnProp.ValueKind == JsonValueKind.Array)
                            {
                                guns = new List<string>();
                                foreach (var item in gnProp.EnumerateArray())
                                {
                                    var g = item.GetString();
                                    if (!string.IsNullOrWhiteSpace(g)) guns.Add(g);
                                }
                            }
                        }

                        PipsEvaluationResult pRes;
                        if (guns != null && guns.Count > 0)
                        {
                            pRes = PipsAnalyzer.EvaluateGuns(guns);
                        }
                        else
                        {
                            pRes = PipsAnalyzer.EvaluateShip(shipName);
                        }
                        SendResponse(req.Id, "evaluate_ship_pips_response", pRes);
                        break;
                    }

                case "get_ship_comparison_data":
                    {
                        string shipA = "";
                        string shipB = "";
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("shipA", out var aProp)) shipA = aProp.GetString() ?? "";
                            if (req.Payload.Value.TryGetProperty("shipB", out var bProp)) shipB = bProp.GetString() ?? "";
                        }
                        var compData = await GetShipComparisonDataAsync(shipA, shipB);
                        SendResponse(req.Id, "get_ship_comparison_data_response", compData);
                        break;
                    }

                case "scan_screenshot_loadout":
                    {
                        string? filePath = null;
                        string? targetShipName = null;
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("filePath", out var fpEl)) filePath = fpEl.GetString();
                            if (req.Payload.Value.TryGetProperty("targetShipName", out var tsEl)) targetShipName = tsEl.GetString();
                            else if (req.Payload.Value.TryGetProperty("shipName", out var snEl)) targetShipName = snEl.GetString();
                        }
                        if (string.IsNullOrWhiteSpace(targetShipName) && !string.IsNullOrWhiteSpace(_currentShip) && _currentShip != "—" && FleetCatalog.IsKnownCatalogShip(_currentShip))
                        {
                            targetShipName = _currentShip;
                        }

                        if (string.IsNullOrWhiteSpace(filePath))
                        {
                            // 1. Zuerst prüfen, ob ein Bild in der Windows-Zwischenablage liegt (z.B. Win+Shift+S / Snipping Tool / PrtScn)
                            try
                            {
                                var clipFile = await ScreenshotLoadoutWatcher.SaveClipboardImageToFileAsync();
                                if (!string.IsNullOrWhiteSpace(clipFile) && File.Exists(clipFile))
                                {
                                    var clipRes = await _screenshotWatcher.AnalyzeScreenshotAsync(clipFile, targetShipName);
                                    var effectiveShip = !string.IsNullOrWhiteSpace(clipRes.ShipName) ? clipRes.ShipName : targetShipName;
                                    if (clipRes.Success && !string.IsNullOrWhiteSpace(effectiveShip) &&
                                        ((clipRes.Components != null && clipRes.Components.Count > 0) || !string.IsNullOrWhiteSpace(clipRes.Livery)))
                                    {
                                        var compsJson = clipRes.Components != null && clipRes.Components.Count > 0
                                            ? JsonSerializer.Serialize(clipRes.Components, JsonOpts)
                                            : "[]";
                                        Database.SaveFleetShipComponents(effectiveShip, clipRes.Livery, compsJson, clipRes.IsFullSnapshot);
                                        Broadcast("FLEET_UPDATED", GetFleetResponse());
                                        SendResponse(req.Id, "scan_screenshot_loadout_response", clipRes with {
                                            ShipName = effectiveShip,
                                            Message = $"[Zwischenablage] {effectiveShip}: {clipRes.Components?.Count ?? 0} Komponenten erfolgreich erfasst."
                                        });
                                        break;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.Log($"Clipboard loadout scan check: {ex.Message}");
                            }

                            var scFolder = _screenshotWatcher.WatchedFolder ?? ScreenshotLoadoutWatcher.DetectStarCitizenScreenshotFolder();
                            if (!string.IsNullOrEmpty(scFolder) && Directory.Exists(scFolder))
                            {
                                var allFiles = Directory.GetFiles(scFolder, "*.jpg")
                                    .Concat(Directory.GetFiles(scFolder, "*.png"))
                                    .OrderByDescending(f => File.GetLastWriteTimeUtc(f))
                                    .ToList();

                                if (allFiles.Count > 0)
                                {
                                    var cutoff = DateTime.UtcNow.AddHours(-3);
                                    var recentFiles = allFiles.Where(f => File.GetLastWriteTimeUtc(f) >= cutoff).ToList();
                                    if (recentFiles.Count < 5)
                                    {
                                        recentFiles = allFiles.Take(15).ToList();
                                    }
                                    else if (recentFiles.Count > 20)
                                    {
                                        recentFiles = recentFiles.Take(20).ToList();
                                    }

                                    var processedShips = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                    int totalComponents = 0;

                                    // Chronologisch von alt nach neu auswerten, damit die neusten Modifikationen zuletzt gemergt werden
                                    foreach (var file in recentFiles.OrderBy(f => File.GetLastWriteTimeUtc(f)))
                                    {
                                        try
                                        {
                                            var res = await _screenshotWatcher.AnalyzeScreenshotAsync(file, targetShipName);
                                            var effectiveShip = !string.IsNullOrWhiteSpace(res.ShipName) ? res.ShipName : targetShipName;
                                            if (res.Success && !string.IsNullOrWhiteSpace(effectiveShip))
                                            {
                                                if (res.Components != null && res.Components.Count > 0)
                                                {
                                                    var compsJson = JsonSerializer.Serialize(res.Components, JsonOpts);
                                                    Database.SaveFleetShipComponents(effectiveShip, res.Livery, compsJson, res.IsFullSnapshot);
                                                    totalComponents += res.Components.Count;
                                                }
                                                else if (!string.IsNullOrWhiteSpace(res.Livery))
                                                {
                                                    Database.SaveFleetShipComponents(effectiveShip, res.Livery, "[]", res.IsFullSnapshot);
                                                }
                                                processedShips.Add(effectiveShip);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Logger.Log($"Batch screenshot analyze error for {file}: {ex.Message}");
                                        }
                                    }

                                    if (processedShips.Count > 0)
                                    {
                                        Broadcast("FLEET_UPDATED", GetFleetResponse());
                                        var shipNames = string.Join(", ", processedShips.Select(s => s.Split('·')[0].Trim()));
                                        _toastOverlay.ShowToast("🛸", "SCHIFFS-AUSRÜSTUNG ERFASST", shipNames, $"{totalComponents} Komponenten synchronisiert", 0x00EED322u);
                                        SendResponse(req.Id, "scan_screenshot_loadout_response", new ScreenshotLoadoutResult(
                                            Success: true,
                                            ShipName: shipNames,
                                            Livery: null,
                                            Components: Array.Empty<ScannedShipComponent>(),
                                            SourceFile: scFolder,
                                            Message: $"{processedShips.Count} Schiff{(processedShips.Count > 1 ? "e" : "")} ({shipNames}) mit {totalComponents} Komponenten aus {recentFiles.Count} Screenshots erfasst."
                                        ));
                                        break;
                                    }

                                    filePath = allFiles.FirstOrDefault();
                                }
                            }
                        }

                        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                        {
                            SendResponse(req.Id, "scan_screenshot_loadout_response", new ScreenshotLoadoutResult(false, null, null, Array.Empty<ScannedShipComponent>(), null, "Keine Screenshot-Datei gefunden oder ausgewählt."));
                        }
                        else
                        {
                            var scrLoadoutRes = await _screenshotWatcher.AnalyzeScreenshotAsync(filePath, targetShipName);
                            var effectiveShip = !string.IsNullOrWhiteSpace(scrLoadoutRes.ShipName) ? scrLoadoutRes.ShipName : targetShipName;
                            if (scrLoadoutRes.Success && !string.IsNullOrWhiteSpace(effectiveShip) && ((scrLoadoutRes.Components != null && scrLoadoutRes.Components.Count > 0) || !string.IsNullOrWhiteSpace(scrLoadoutRes.Livery)))
                            {
                                try
                                {
                                    var compsJson = scrLoadoutRes.Components != null && scrLoadoutRes.Components.Count > 0
                                        ? JsonSerializer.Serialize(scrLoadoutRes.Components, JsonOpts)
                                        : "[]";
                                    Database.SaveFleetShipComponents(effectiveShip, scrLoadoutRes.Livery, compsJson, scrLoadoutRes.IsFullSnapshot);
                                    Broadcast("FLEET_UPDATED", GetFleetResponse());

                                    var compCount = scrLoadoutRes.Components?.Count ?? 0;
                                    var subtitle = !string.IsNullOrWhiteSpace(scrLoadoutRes.Livery)
                                        ? $"{compCount} Komponenten · Lackierung: {scrLoadoutRes.Livery}"
                                        : $"{compCount} Komponenten erfasst";
                                    _toastOverlay.ShowToast("🛸", "SCHIFFS-AUSRÜSTUNG ERFASST", effectiveShip, subtitle, 0x00EED322u);
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("scan_screenshot_loadout Save", ex);
                                }
                                SendResponse(req.Id, "scan_screenshot_loadout_response", scrLoadoutRes with { ShipName = effectiveShip });
                            }
                            else
                            {
                                SendResponse(req.Id, "scan_screenshot_loadout_response", scrLoadoutRes);
                            }
                        }
                        break;
                    }

                case "scan_clipboard_loadout":
                    {
                        string? targetShipName = null;
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("targetShipName", out var tsEl)) targetShipName = tsEl.GetString();
                            else if (req.Payload.Value.TryGetProperty("shipName", out var snEl)) targetShipName = snEl.GetString();
                        }
                        if (string.IsNullOrWhiteSpace(targetShipName) && !string.IsNullOrWhiteSpace(_currentShip) && _currentShip != "—" && FleetCatalog.IsKnownCatalogShip(_currentShip))
                        {
                            targetShipName = _currentShip;
                        }

                        try
                        {
                            var clipFile = await ScreenshotLoadoutWatcher.SaveClipboardImageToFileAsync();
                            if (string.IsNullOrWhiteSpace(clipFile) || !File.Exists(clipFile))
                            {
                                SendResponse(req.Id, "scan_clipboard_loadout_response", new ScreenshotLoadoutResult(false, null, null, Array.Empty<ScannedShipComponent>(), null, "Kein Bild in der Windows-Zwischenablage gefunden. Kopiere einen Screenshot mit Win+Shift+S oder Drucken."));
                                break;
                            }

                            var clipRes = await _screenshotWatcher.AnalyzeScreenshotAsync(clipFile, targetShipName);
                            var effectiveShip = !string.IsNullOrWhiteSpace(clipRes.ShipName) ? clipRes.ShipName : targetShipName;
                            if (clipRes.Success && !string.IsNullOrWhiteSpace(effectiveShip) &&
                                ((clipRes.Components != null && clipRes.Components.Count > 0) || !string.IsNullOrWhiteSpace(clipRes.Livery)))
                            {
                                var compsJson = clipRes.Components != null && clipRes.Components.Count > 0
                                    ? JsonSerializer.Serialize(clipRes.Components, JsonOpts)
                                    : "[]";
                                Database.SaveFleetShipComponents(effectiveShip, clipRes.Livery, compsJson, clipRes.IsFullSnapshot);
                                Broadcast("FLEET_UPDATED", GetFleetResponse());

                                var compCount = clipRes.Components?.Count ?? 0;
                                var subtitle = !string.IsNullOrWhiteSpace(clipRes.Livery)
                                    ? $"{compCount} Komponenten · Lackierung: {clipRes.Livery}"
                                    : $"{compCount} Komponenten erfasst";
                                _toastOverlay.ShowToast("🛸", "SCHIFFS-AUSRÜSTUNG ERFASST", effectiveShip, subtitle, 0x00EED322u);

                                SendResponse(req.Id, "scan_clipboard_loadout_response", clipRes with {
                                    ShipName = effectiveShip,
                                    Message = $"[Zwischenablage] {effectiveShip}: {clipRes.Components?.Count ?? 0} Komponenten erfolgreich erfasst."
                                });
                            }
                            else
                            {
                                SendResponse(req.Id, "scan_clipboard_loadout_response", clipRes with {
                                    Message = clipRes.Message ?? "Kein Schiffs-Ausrüstungsbildschirm in der Zwischenablage erkannt."
                                });
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("scan_clipboard_loadout", ex);
                            SendResponse(req.Id, "scan_clipboard_loadout_response", new ScreenshotLoadoutResult(false, null, null, Array.Empty<ScannedShipComponent>(), null, $"Fehler beim Lesen der Zwischenablage: {ex.Message}"));
                        }
                        break;
                    }

                case "sync_wiki_cache":
                    {
                        try
                        {
                            var count = await WikiApiClient.SyncAllVehiclesAsync();
                            Broadcast("FLEET_UPDATED", GetFleetResponse());
                            SendResponse(req.Id, "sync_wiki_cache_response", new { success = true, count, message = $"{count} Schiffe erfolgreich im lokalen Wiki-Cache synchronisiert." });
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("sync_wiki_cache", ex);
                            SendResponse(req.Id, "sync_wiki_cache_response", new { success = false, count = 0, message = $"Fehler beim Synchronisieren: {ex.Message}" });
                        }
                        break;
                    }

                case "get_wiki_cache_status":
                    {
                        var count = Database.GetCachedWikiVehicleCount();
                        SendResponse(req.Id, "get_wiki_cache_status_response", new { vehicleCount = count });
                        break;
                    }

                case "clear_ship_components":
                    {
                        if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("shipName", out var cscProp))
                        {
                            var sName = cscProp.GetString();
                            if (!string.IsNullOrWhiteSpace(sName))
                            {
                                Database.ClearFleetShipComponents(sName);
                                var fleetRes = GetFleetResponse();
                                Broadcast("FLEET_UPDATED", fleetRes);
                                SendResponse(req.Id, "clear_ship_components_response", fleetRes);
                                break;
                            }
                        }
                        SendResponse(req.Id, "clear_ship_components_response", GetFleetResponse());
                        break;
                    }

                case "get_mining_equipment":
                    {
                        var miningEquip = new
                        {
                            lasers = RockCracking.Lasers,
                            modules = RockCracking.Modules,
                            gadgets = RockCracking.Gadgets,
                            presets = new object[]
                            {
                                new { name = "Quantanium Asteroid (Extrem)", mineral = "Quantanium", massKg = 5200.0, resistance = 72.0, instability = 78.0 },
                                new { name = "Beryll Brocken (Mittel)", mineral = "Beryl", massKg = 8500.0, resistance = 45.0, instability = 40.0 },
                                new { name = "Gold Ader (Standard)", mineral = "Gold", massKg = 6000.0, resistance = 55.0, instability = 50.0 },
                                new { name = "Laranite Monolith (Schwer)", mineral = "Laranite", massKg = 7200.0, resistance = 60.0, instability = 55.0 },
                                new { name = "Eisen / Titan (Leicht / Groß)", mineral = "Iron", massKg = 14000.0, resistance = 22.0, instability = 25.0 }
                            }
                        };
                        SendResponse(req.Id, "get_mining_equipment_response", miningEquip);
                        break;
                    }

                case "calculate_rock_crack":
                    {
                        double mass = 5000;
                        double res = 50;
                        double inst = 40;
                        string? mineral = null;
                        string? gadget = null;
                        var heads = new List<LaserHeadSelection>();

                        if (req.Payload.HasValue)
                        {
                            var p = req.Payload.Value;
                            if (p.TryGetProperty("massKg", out var mProp)) mass = mProp.GetDouble();
                            if (p.TryGetProperty("resistancePercent", out var rProp)) res = rProp.GetDouble();
                            if (p.TryGetProperty("instabilityPercent", out var iProp)) inst = iProp.GetDouble();
                            if (p.TryGetProperty("mineralName", out var mnProp)) mineral = mnProp.GetString();
                            if (p.TryGetProperty("gadgetId", out var gProp)) gadget = gProp.GetString();

                            if (p.TryGetProperty("heads", out var hProp) && hProp.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var hElem in hProp.EnumerateArray())
                                {
                                    string lId = "helix_s1";
                                    if (hElem.TryGetProperty("laserId", out var lidProp)) lId = lidProp.GetString() ?? "helix_s1";
                                    var modIds = new List<string>();
                                    if (hElem.TryGetProperty("moduleIds", out var modsProp) && modsProp.ValueKind == JsonValueKind.Array)
                                    {
                                        foreach (var mElem in modsProp.EnumerateArray())
                                        {
                                            var mid = mElem.GetString();
                                            if (!string.IsNullOrEmpty(mid)) modIds.Add(mid);
                                        }
                                    }
                                    heads.Add(new LaserHeadSelection(lId, modIds));
                                }
                            }
                        }

                        if (heads.Count == 0)
                        {
                            heads.Add(new LaserHeadSelection("helix_s1", ["mod_focus3"]));
                        }

                        var rock = new RockScanInput(mass, res, inst, mineral);
                        var crackResult = RockCracking.Assess(rock, heads, gadget);
                        SendResponse(req.Id, "calculate_rock_crack_response", crackResult);
                        break;
                    }

                case "calculate_cargo_fit":
                    {
                        string ship = "Crusader C2 Hercules";
                        var crates = new Dictionary<int, int>();

                        if (req.Payload.HasValue)
                        {
                            var p = req.Payload.Value;
                            if (p.TryGetProperty("shipName", out var sProp)) ship = sProp.GetString() ?? "Crusader C2 Hercules";
                            if (p.TryGetProperty("crates", out var cProp) && cProp.ValueKind == JsonValueKind.Object)
                            {
                                foreach (var prop in cProp.EnumerateObject())
                                {
                                    if (int.TryParse(prop.Name, out int scuSize) && prop.Value.TryGetInt32(out int count))
                                    {
                                        if (count > 0) crates[scuSize] = count;
                                    }
                                }
                            }
                        }

                        if (crates.Count == 0)
                        {
                            // Standard default load: 2x 32 SCU + 2x 16 SCU
                            crates[32] = 2;
                            crates[16] = 2;
                        }

                        List<string>? ownedShips = null;
                        try
                        {
                            var fromFlight = Database.GetFleetStats().Select(s => s.Ship);
                            var fromHangar = Database.GetAllFleetCustomData().Where(kv => kv.Value.InHangar).Select(kv => kv.Key);
                            ownedShips = fromFlight.Concat(fromHangar).Distinct().ToList();
                        }
                        catch { }

                        var fitResult = CargoFit.Pack(ship, crates, ownedShips);
                        SendResponse(req.Id, "calculate_cargo_fit_response", fitResult);
                        break;
                    }

                case "calculate_hauling_chain":
                    {
                        var reqObj = new HaulingChainRequest();
                        if (req.Payload.HasValue)
                        {
                            try
                            {
                                reqObj = JsonSerializer.Deserialize<HaulingChainRequest>(req.Payload.Value.GetRawText(), JsonOpts) ?? reqObj;
                            }
                            catch (Exception ex)
                            {
                                Logger.Error("calculate_hauling_chain deserialization", ex);
                            }
                        }

                        var chainResult = HaulingChainer.CalculateHaulingChain(reqObj);
                        SendResponse(req.Id, "calculate_hauling_chain_response", chainResult);
                        break;
                    }

                case "get_hauling_presets":
                    {
                        string presetKey = "hurston_express";
                        if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("presetKey", out var pKey))
                        {
                            presetKey = pKey.GetString() ?? presetKey;
                        }
                        var presets = HaulingChainer.GetPresetJobs(presetKey);
                        SendResponse(req.Id, "get_hauling_presets_response", presets);
                        break;
                    }

                case "get_active_hauling_jobs":
                    {
                        var jobs = GetActiveHaulingJobsFromContracts();
                        SendResponse(req.Id, "get_active_hauling_jobs_response", jobs);
                        break;
                    }

                case "toggle_screenshot_watcher":
                    {
                        bool scrEnable = true;
                        string? folder = null;
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("enabled", out var enEl)) scrEnable = enEl.GetBoolean();
                            if (req.Payload.Value.TryGetProperty("folder", out var foEl)) folder = foEl.GetString();
                        }
                        if (scrEnable)
                        {
                            _screenshotWatcher.StartWatching(folder);
                        }
                        else
                        {
                            _screenshotWatcher.StopWatching();
                        }
                        SendResponse(req.Id, "toggle_screenshot_watcher_response", new { isWatching = _screenshotWatcher.IsWatching, folder = _screenshotWatcher.WatchedFolder });
                        break;
                    }

                case "get_sanitized_diagnostic_summary":
                    {
                        var appVer = Updater.CurrentVersion;
                        var dbSchemaVer = Database.CurrentSchemaVersion.ToString();
                        var parserVer = Database.CurrentParserVersion.ToString();
                        var sessCount = Database.GetSessionCount();
                        var evtCount = Database.GetTotalEventCount();

                        string? actGameVer = null;
                        string? actShard = null;
                        if (!string.IsNullOrEmpty(_activeSessionName) && _sessionMetaCache.TryGetValue(_activeSessionName, out var m))
                        {
                            actGameVer = m.Version;
                            actShard = m.Shard;
                        }

                        var summary = DiagnosticsRedactor.BuildSanitizedDiagnosticSummary(
                            appVer,
                            dbSchemaVer,
                            parserVer,
                            sessCount,
                            evtCount,
                            actGameVer,
                            actShard
                        );

                        SendResponse(req.Id, "get_sanitized_diagnostic_summary_response", new { summary });
                        break;
                    }

                case "get_sanitized_bug_report":
                    {
                        var appVer = Updater.CurrentVersion;
                        var dbSchemaVer = Database.CurrentSchemaVersion.ToString();
                        var parserVer = Database.CurrentParserVersion.ToString();
                        var sessCount = Database.GetSessionCount();
                        var evtCount = Database.GetTotalEventCount();

                        string? actGameVer = null;
                        string? actShard = null;
                        if (!string.IsNullOrEmpty(_activeSessionName) && _sessionMetaCache.TryGetValue(_activeSessionName, out var m))
                        {
                            actGameVer = m.Version;
                            actShard = m.Shard;
                        }
                        if (string.IsNullOrEmpty(actShard) && _parser.Meta.TryGetValue("shard", out var ps))
                        {
                            actShard = ps;
                        }

                        var bugReportText = DiagnosticsRedactor.BuildSanitizedBugReport(
                            appVer,
                            dbSchemaVer,
                            parserVer,
                            sessCount,
                            evtCount,
                            actGameVer,
                            actShard,
                            _lastEndReason,
                            GetRecentSanitizedErrorLines()
                        );

                        SendResponse(req.Id, "get_sanitized_bug_report_response", new { report = bugReportText });
                        break;
                    }

                case "get_server_shards":
                    {
                        var shards = Database.GetAllServerShards();
                        SendResponse(req.Id, "get_server_shards_response", shards);
                        break;
                    }

                case "update_shard_rating_and_notes":
                    {
                        if (req.Payload.HasValue)
                        {
                            var shId = req.Payload.Value.TryGetProperty("shardId", out var sidP) ? sidP.GetString() : null;
                            var rating = req.Payload.Value.TryGetProperty("rating", out var ratP) ? ratP.GetString() : "Neutral";
                            var notes = req.Payload.Value.TryGetProperty("notes", out var notP) ? notP.GetString() : "";
                            if (!string.IsNullOrEmpty(shId))
                            {
                                Database.UpdateShardRatingAndNotes(shId, rating ?? "Neutral", notes ?? "");
                            }
                        }
                        var updatedShards = Database.GetAllServerShards();
                        SendResponse(req.Id, "update_shard_rating_and_notes_response", updatedShards);
                        Broadcast("SERVER_SHARDS_UPDATED", updatedShards);
                        break;
                    }

                case "get_community_status":
                    {
                        var comm = SCLogMate.Core.Community.CommunityData.Instance;
                        string? activeBuild = null;
                        if (!string.IsNullOrEmpty(_activeSessionName) && _sessionMetaCache.TryGetValue(_activeSessionName, out var sm))
                        {
                            activeBuild = SCLogMate.Core.Community.CommunityData.BuildIn(sm.Version);
                        }

                        bool isStale = false;
                        if (comm.IsEnabled && activeBuild != null && comm.DumpBuild != null)
                        {
                            isStale = string.Compare(comm.DumpBuild, activeBuild, StringComparison.OrdinalIgnoreCase) < 0;
                        }

                        SendResponse(req.Id, "get_community_status_response", new
                        {
                            isEnabled = comm.IsEnabled,
                            commoditiesCount = comm.CommoditiesCount,
                            shipsCount = comm.ShipsCount,
                            itemsCount = comm.ItemsCount,
                            blueprintsCount = comm.BlueprintsCount,
                            partsCount = comm.PartsCount,
                            dump = comm.Dump,
                            dumpBuild = comm.DumpBuild,
                            fetchedAt = comm.FetchedAt?.ToString("yyyy-MM-dd HH:mm:ss"),
                            isStale = isStale,
                            gameBuild = activeBuild
                        });
                        break;
                    }

                case "sync_community_data":
                    {
                        try
                        {
                            var comm = SCLogMate.Core.Community.CommunityData.Instance;
                            var count = await comm.EnableAsync();
                            SendResponse(req.Id, "sync_community_data_response", new
                            {
                                success = true,
                                message = $"scunpacked-data erfolgreich synchronisiert ({count} Waren, {comm.ShipsCount} Schiffe, {comm.PartsCount} Komponenten).",
                                count = count,
                                dump = comm.Dump,
                                dumpBuild = comm.DumpBuild,
                                fetchedAt = comm.FetchedAt?.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("SyncCommunityData", ex);
                            SendResponse(req.Id, "sync_community_data_response", new
                            {
                                success = false,
                                message = $"Fehler beim Herunterladen von scunpacked-data: {ex.Message}"
                            });
                        }
                        break;
                    }

                case "clear_community_data":
                    {
                        try
                        {
                            var comm = SCLogMate.Core.Community.CommunityData.Instance;
                            comm.Disable();
                            SendResponse(req.Id, "clear_community_data_response", new { success = true });
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("ClearCommunityData", ex);
                            SendResponse(req.Id, "clear_community_data_response", new { success = false, error = ex.Message });
                        }
                        break;
                    }

                case "get_missions":
                    SendResponse(req.Id, "missions_response", GetMissionsData());
                    break;

                case "get_campaign_progress":
                    SendResponse(req.Id, "campaign_progress_response", CampaignCatalog.GetCampaignProgress(_parser.ContractsList));
                    break;

                case "sync_missions_online":
                    {
                        try
                        {
                            var syncRes = await MissionOnlineSyncService.TwoWaySyncAsync(force: true);
                            Broadcast("MISSIONS_UPDATED", GetMissionsData());
                            SendResponse(req.Id, "sync_missions_online_response", new
                            {
                                success = syncRes.Success,
                                pushed = syncRes.Pushed,
                                pulled = syncRes.Pulled,
                                count = syncRes.Pushed + syncRes.Pulled,
                                message = syncRes.Message
                            });
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("sync_missions_online", ex);
                            SendResponse(req.Id, "sync_missions_online_response", new { success = false, pushed = 0, pulled = 0, count = 0, message = ex.Message });
                        }
                        break;
                    }

                case "report_mission_reward":
                    {
                        if (req.Payload.HasValue)
                        {
                            var p = req.Payload.Value;
                            var title = p.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "" : "";
                            var reward = p.TryGetProperty("reward", out var rProp) ? rProp.GetInt32() : 0;
                            var contractor = p.TryGetProperty("contractor", out var cProp) ? cProp.GetString() : null;
                            var faction = p.TryGetProperty("faction", out var fProp) ? fProp.GetString() : null;
                            var mType = p.TryGetProperty("missionType", out var mtProp) ? mtProp.GetString() : null;

                            if (!string.IsNullOrWhiteSpace(title) && reward > 0)
                            {
                                var ok = await MissionOnlineSyncService.ReportMissionRewardAsync(title, reward, contractor, faction, mType);
                                Broadcast("MISSIONS_UPDATED", GetMissionsData());
                                SendResponse(req.Id, "report_mission_reward_response", new { success = ok, message = ok ? "Missionsbelohnung erfolgreich übermittelt und lokal hinterlegt." : "Fehler beim Übermitteln." });
                                break;
                            }
                        }
                        SendResponse(req.Id, "report_mission_reward_response", new { success = false, message = "Ungültige Missionsdaten." });
                        break;
                    }

                case "clear_contracts":
                    Database.ClearActiveContracts();
                    _parser.ClearActiveContracts();
                    SendResponse(req.Id, "clear_contracts_response", new { success = true });
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    Broadcast("MISSIONS_UPDATED", GetMissionsData());
                    break;

                case "get_reputation":
                    SendResponse(req.Id, "reputation_response", GetReputationData());
                    break;

                case "set_reputation":
                    if (req.Payload.HasValue)
                    {
                        var p = req.Payload.Value;
                        string fId = p.TryGetProperty("factionId", out var fProp) ? fProp.GetString() ?? "" : "";
                        int xp = p.TryGetProperty("xp", out var xpP) ? xpP.GetInt32() : 0;
                        int missions = p.TryGetProperty("missions", out var mP) ? mP.GetInt32() : 0;
                        if (p.TryGetProperty("level", out var lvlP))
                        {
                            int lvl = lvlP.GetInt32();
                            var targetFac = ReputationCatalog.GetAllFactions().FirstOrDefault(f => f.Id.Equals(fId, StringComparison.OrdinalIgnoreCase));
                            var th = targetFac?.Thresholds ?? new[] { 0, 1000, 3000, 7500, 15000, 30000 };
                            lvl = Math.Clamp(lvl, 1, th.Length);
                            xp = th[lvl - 1];
                        }
                        Database.SetFactionReputation(fId, xp, missions, DateTime.UtcNow);
                        SendResponse(req.Id, "set_reputation_response", new { success = true });
                        Broadcast("reputation_response", GetReputationData());
                    }
                    break;

                case "adjust_reputation_xp":
                    if (req.Payload.HasValue)
                    {
                        var p = req.Payload.Value;
                        string fId = p.TryGetProperty("factionId", out var fProp) ? fProp.GetString() ?? "" : "";
                        int delta = p.TryGetProperty("deltaXp", out var dP) ? dP.GetInt32() : 0;
                        if (delta != 0 && !string.IsNullOrWhiteSpace(fId))
                        {
                            var existing = Database.LoadFactionReputations();
                            int curXp = existing.TryGetValue(fId, out var cur) ? cur.Xp : 0;
                            int curMissions = existing.TryGetValue(fId, out cur) ? cur.Missions : 0;
                            int newXp = Math.Max(0, curXp + delta);
                            Database.SetFactionReputation(fId, newXp, curMissions, DateTime.UtcNow);
                        }
                        SendResponse(req.Id, "adjust_reputation_xp_response", new { success = true });
                        Broadcast("reputation_response", GetReputationData());
                    }
                    break;

                case "reset_reputation":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("factionId", out var rFidProp))
                    {
                        string rFid = rFidProp.GetString() ?? "";
                        Database.SetFactionReputation(rFid, 0, 0, DateTime.UtcNow);
                    }
                    else
                    {
                        Database.ResetFactionReputations();
                    }
                    SendResponse(req.Id, "reset_reputation_response", new { success = true });
                    Broadcast("reputation_response", GetReputationData());
                    break;

                case "get_blueprints":
                    SendResponse(req.Id, "blueprints_response", GetBlueprintsData());
                    break;

                case "get_blueprint_coverage":
                    var covCatalog = GetPopulatedBlueprintCatalog();
                    var report = ScmdbService.AnalyzeCoverage(covCatalog);
                    SendResponse(req.Id, "blueprint_coverage_response", report);
                    break;

                case "import_scmdb_json":
                    string scmdbJson = "";
                    bool applyImport = true;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("json", out var jsonProp)) scmdbJson = jsonProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("apply", out var applyProp)) applyImport = applyProp.GetBoolean();
                    }

                    var parseResult = ScmdbExportParser.Parse(scmdbJson);
                    if (!parseResult.Success)
                    {
                        SendResponse(req.Id, "import_scmdb_response", new
                        {
                            success = false,
                            error = parseResult.Error
                        });
                        break;
                    }

                    var allOwned = Database.DistinctBlueprints();
                    var importPlan = ScmdbImportPlan.Build(parseResult.CompletedNames, allOwned, ScmdbService.ResolveBlueprintName);

                    int newlyImported = 0;
                    if (applyImport && importPlan.ToImport.Count > 0)
                    {
                        newlyImported = Database.AddLearnedBlueprints(importPlan.ToImport, "SCMDB");
                        Broadcast("blueprints_response", GetBlueprintsData());
                    }

                    SendResponse(req.Id, "import_scmdb_response", new
                    {
                        success = true,
                        toImport = importPlan.ToImport,
                        toImportCount = importPlan.ToImport.Count,
                        alreadyOwnedCount = importPlan.AlreadyOwned.Count,
                        unrecognized = importPlan.Unrecognized,
                        unrecognizedCount = importPlan.Unrecognized.Count,
                        skippedNotCompleted = parseResult.SkippedNotCompleted,
                        malformed = parseResult.MalformedEntries,
                        missionCount = parseResult.MissionCount,
                        version = parseResult.Version,
                        exportedAt = parseResult.ExportedAt,
                        newerVersion = parseResult.NewerVersion,
                        applied = applyImport,
                        newlyImportedCount = newlyImported
                    });
                    break;

                case "export_scmdb_json":
                    var expCatalog = GetPopulatedBlueprintCatalog();
                    var exportedJson = ScmdbService.GenerateScmdbExport(expCatalog);
                    SendResponse(req.Id, "export_scmdb_response", new
                    {
                        success = true,
                        json = exportedJson,
                        learnedCount = expCatalog.Count(x => x.IsLearned),
                        totalCount = expCatalog.Count
                    });
                    break;

                case "toggle_blueprint_learned":
                    string bpNameToToggle = "";
                    bool bpLearnedTarget = false;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("name", out var bpNameProp)) bpNameToToggle = bpNameProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("isLearned", out var bpLearnedProp)) bpLearnedTarget = bpLearnedProp.GetBoolean();
                    }

                    if (!string.IsNullOrEmpty(bpNameToToggle))
                    {
                        Database.SetLearnedBlueprint(bpNameToToggle, bpLearnedTarget, "Manuell");
                        Broadcast("blueprints_response", GetBlueprintsData());
                    }
                    SendResponse(req.Id, "toggle_blueprint_response", new { success = true, name = bpNameToToggle, isLearned = bpLearnedTarget });
                    break;

                case "get_loadout":
                    SendResponse(req.Id, "loadout_response", GetLoadoutData());
                    break;

                case "get_starmap":
                    string sys = "Stanton";
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("system", out var sysProp))
                    {
                        sys = sysProp.GetString() ?? "Stanton";
                    }
                    SendResponse(req.Id, "starmap_response", GetStarmapData(sys));
                    break;

                case "calculate_route":
                    string fromId = "";
                    string toId = "";
                    string? drive = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("fromId", out var fProp)) fromId = fProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("toId", out var tProp)) toId = tProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("driveName", out var dProp)) drive = dProp.GetString();
                    }
                    SendResponse(req.Id, "calculate_route_response", CalculateQuantumRoute(fromId, toId, drive));
                    break;

                case "get_places":
                    string? placeSys = null;
                    string? placeType = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("system", out var placesSysProp)) placeSys = placesSysProp.GetString();
                        if (req.Payload.Value.TryGetProperty("type", out var ptProp)) placeType = ptProp.GetString();
                    }
                    SendResponse(req.Id, "places_response", GetPlacesData(placeSys, placeType));
                    break;

                case "get_blackbox":
                    string? bbSession = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("session", out var bbProp))
                    {
                        bbSession = bbProp.GetString();
                    }
                    SendResponse(req.Id, "blackbox_response", GetBlackboxData(bbSession));
                    break;

                case "get_market":
                    SendResponse(req.Id, "market_response", GetMarketData());
                    break;

                case "get_smart_trade_routes":
                    int holdScu = 696;
                    long maxCap = 20000000;
                    string? tradeSys = null;
                    string? originLocation = null;
                    string? rankMode = "Profit";
                    string? demandFilter = "Any";
                    int shipMaxBoxScu = 32;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("cargoHoldScu", out var hsProp)) holdScu = hsProp.GetInt32();
                        if (req.Payload.Value.TryGetProperty("maxCapitalAuec", out var capProp)) maxCap = capProp.GetInt64();
                        if (req.Payload.Value.TryGetProperty("system", out var tradeSysProp)) tradeSys = tradeSysProp.GetString();
                        if (req.Payload.Value.TryGetProperty("originLocation", out var oProp)) originLocation = oProp.GetString();
                        if (req.Payload.Value.TryGetProperty("rankMode", out var rkProp)) rankMode = rkProp.GetString();
                        if (req.Payload.Value.TryGetProperty("demandFilter", out var dfProp)) demandFilter = dfProp.GetString();
                        if (req.Payload.Value.TryGetProperty("shipMaxBoxScu", out var routeMbProp)) shipMaxBoxScu = routeMbProp.GetInt32();
                    }
                    var routes = await TradeRouteOptimizer.CalculateBestRoutesAsync(holdScu, maxCap, tradeSys, originLocation, rankMode, demandFilter, shipMaxBoxScu);
                    SendResponse(req.Id, "smart_trade_routes_response", routes);
                    break;

                case "get_salvage_prices":
                    var salvagePrices = await TradeRouteOptimizer.GetSalvagePricesAsync();
                    SendResponse(req.Id, "salvage_prices_response", salvagePrices);
                    break;

                case "get_cargo_ships":
                    SendResponse(req.Id, "cargo_ships_response", CargoConstraints.Ships);
                    break;

                case "get_loading_docks":
                    SendResponse(req.Id, "loading_docks_response", CargoConstraints.LoadingDocks);
                    break;

                case "evaluate_cargo_constraints":
                    string? evalShip = null;
                    string evalOrigin = "";
                    string evalDest = "";
                    int evalReqScu = 0;
                    int evalBoxScu = 0;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("shipId", out var esProp)) evalShip = esProp.GetString();
                        if (req.Payload.Value.TryGetProperty("origin", out var eoProp)) evalOrigin = eoProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("destination", out var edProp)) evalDest = edProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("requiredScu", out var erProp)) evalReqScu = erProp.GetInt32();
                        if (req.Payload.Value.TryGetProperty("containerScu", out var ecProp)) evalBoxScu = ecProp.GetInt32();
                    }
                    var evalResult = CargoConstraints.EvaluateRoute(evalShip, evalOrigin, evalDest, evalReqScu, evalBoxScu);
                    SendResponse(req.Id, "evaluate_cargo_constraints_response", evalResult);
                    break;

                case "get_sct_market_status":
                    await SctMarketService.FetchSctPricesAsync();
                    SendResponse(req.Id, "sct_market_status_response", new
                    {
                        totalListings = SctMarketService.TotalListingsCount,
                        droppedOutliers = SctMarketService.DroppedOutliersCount,
                        lastFetchedUtc = SctMarketService.LastFetchedUtc
                    });
                    break;

                case "get_combat_analytics":
                    string? combatSession = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("session", out var csProp))
                    {
                        combatSession = csProp.GetString();
                    }
                    SendResponse(req.Id, "combat_analytics_response", CombatAnalyticsService.GetAnalytics(combatSession));
                    break;

                case "get_last_copied_location":
                    SendResponse(req.Id, "last_copied_location_response", PoiClipboardWatcher.LastReading);
                    break;

                case "check_clipboard_location":
                    SendResponse(req.Id, "check_clipboard_location_response", PoiClipboardWatcher.CheckNow());
                    break;

                case "toggle_clipboard_watcher":
                    bool enableWatcher = true;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("enabled", out var ewProp))
                    {
                        enableWatcher = ewProp.GetBoolean();
                    }
                    PoiClipboardWatcher.IsEnabled = enableWatcher;
                    SendResponse(req.Id, "toggle_clipboard_watcher_response", new { enabled = PoiClipboardWatcher.IsEnabled });
                    break;

                case "get_user_pois":
                    string? poiSys = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("system", out var poiSysProp))
                    {
                        poiSys = poiSysProp.GetString();
                    }
                    SendResponse(req.Id, "user_pois_response", GetUserPoisData(poiSys));
                    break;

                case "save_user_poi":
                    if (req.Payload.HasValue)
                    {
                        var poiDto = JsonSerializer.Deserialize<UserPoiDto>(req.Payload.Value.GetRawText(), JsonOpts);
                        if (poiDto != null)
                        {
                            var savedId = SaveUserPoiData(poiDto);
                            SendResponse(req.Id, "save_user_poi_response", new { success = true, id = savedId });
                            break;
                        }
                    }
                    SendError(req.Id, "Ungültiges POI Datenpaket");
                    break;

                case "delete_user_poi":
                    int delPoiId = 0;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("id", out var dpoiProp))
                    {
                        delPoiId = dpoiProp.GetInt32();
                    }
                    Database.DeleteUserPoi(delPoiId);
                    SendResponse(req.Id, "delete_user_poi_response", new { success = true });
                    break;

                case "get_mining_hauls":
                    SendResponse(req.Id, "mining_hauls_response", GetMiningHaulsData());
                    break;

                case "save_mining_haul":
                    if (req.Payload.HasValue)
                    {
                        var haulDto = JsonSerializer.Deserialize<MiningHaulDto>(req.Payload.Value.GetRawText(), JsonOpts);
                        if (haulDto != null)
                        {
                            var savedHaulId = SaveMiningHaulData(haulDto);
                            SendResponse(req.Id, "save_mining_haul_response", new { success = true, id = savedHaulId });
                            break;
                        }
                    }
                    SendError(req.Id, "Ungültiges Haul Datenpaket");
                    break;

                case "delete_mining_haul":
                    int delHaulId = 0;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("id", out var dhaulProp))
                    {
                        delHaulId = dhaulProp.GetInt32();
                    }
                    Database.DeleteMiningHaul(delHaulId);
                    SendResponse(req.Id, "delete_mining_haul_response", new { success = true });
                    break;

                case "update_mining_haul_status":
                    int updHaulId = 0;
                    string updStatus = "Ready";
                    int updSold = 0;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("id", out var uidProp)) updHaulId = uidProp.GetInt32();
                        if (req.Payload.Value.TryGetProperty("status", out var ustProp)) updStatus = ustProp.GetString() ?? "Ready";
                        if (req.Payload.Value.TryGetProperty("soldAuec", out var soProp)) updSold = soProp.GetInt32();
                    }
                    Database.UpdateMiningHaulStatus(updHaulId, updStatus, updSold);
                    SendResponse(req.Id, "update_mining_haul_status_response", new { success = true });
                    break;

                case "get_tools_status":
                    SendResponse(req.Id, "tools_status_response", GetToolsStatus());
                    break;

                case "clear_shader_cache":
                    SendResponse(req.Id, "clear_shader_cache_response", ClearShaderCache());
                    break;

                case "clear_crash_dumps":
                    SendResponse(req.Id, "clear_crash_dumps_response", ClearCrashDumps());
                    break;

                case "get_screenshot_cleanup_status":
                {
                    string? folderParam = null;
                    bool autoScan = true;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("folder", out var fProp))
                            folderParam = fProp.GetString();
                        if (req.Payload.Value.TryGetProperty("autoScan", out var aProp))
                            autoScan = aProp.GetBoolean();
                    }
                    var scStatus = await _screenshotCleanup.GetStatusAsync(folderParam, autoScan);
                    SendResponse(req.Id, "get_screenshot_cleanup_status_response", scStatus);
                    break;
                }

                case "cleanup_screenshots":
                {
                    string cleanMode = "all";
                    List<string>? cleanPaths = null;
                    string? targetFolder = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("mode", out var mProp))
                            cleanMode = mProp.GetString() ?? "all";
                        if (req.Payload.Value.TryGetProperty("folder", out var fProp))
                            targetFolder = fProp.GetString();
                        if (req.Payload.Value.TryGetProperty("filePaths", out var pathsProp) && pathsProp.ValueKind == JsonValueKind.Array)
                        {
                            cleanPaths = new List<string>();
                            foreach (var el in pathsProp.EnumerateArray())
                            {
                                var p = el.GetString();
                                if (!string.IsNullOrWhiteSpace(p)) cleanPaths.Add(p);
                            }
                        }
                    }
                    var cleanRes = await _screenshotCleanup.DeleteScreenshotsAsync(cleanMode, cleanPaths, targetFolder);
                    Broadcast("TOOLS_UPDATED", GetToolsStatus());
                    if (cleanRes.DeletedCount > 0)
                    {
                        _toastOverlay.ShowToast("📷", "SCREENSHOTS BEREINIGT", $"{cleanRes.DeletedCount} Screenshots gelöscht", cleanRes.Message, 0x0038BDF8u);
                    }
                    SendResponse(req.Id, "cleanup_screenshots_response", cleanRes);
                    break;
                }

                case "open_screenshot_folder":
                {
                    string? openFolder = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("folder", out var fProp2))
                        openFolder = fProp2.GetString();
                    bool opened = _screenshotCleanup.OpenFolderInExplorer(openFolder);
                    SendResponse(req.Id, "open_screenshot_folder_response", new { success = opened });
                    break;
                }

                case "save_user_cfg":
                    string cfgContent = "";
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("content", out var cProp))
                        {
                            cfgContent = cProp.GetString() ?? "";
                        }
                        else if (req.Payload.Value.TryGetProperty("cfgContent", out var cProp2))
                        {
                            cfgContent = cProp2.GetString() ?? "";
                        }
                    }
                    SendResponse(req.Id, "save_user_cfg_response", SaveUserCfg(cfgContent));
                    break;

                case "merge_user_cfg":
                    var updates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("updates", out var uProp) && uProp.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in uProp.EnumerateObject())
                        {
                            updates[prop.Name] = prop.Value.ToString();
                        }
                    }
                    var mSettings = Settings.Load();
                    var mRes = MaintenanceService.ApplyTuningUpdates(_currentLogPath, updates, mSettings.CloudStoragePath);
                    SendResponse(req.Id, "merge_user_cfg_response", new { success = mRes.success, message = mRes.message, tools = GetToolsStatus() });
                    break;

                case "backup_keybinds":
                    string? note = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("note", out var nProp))
                    {
                        note = nProp.GetString();
                    }
                    SendResponse(req.Id, "backup_keybinds_response", BackupKeybinds(note));
                    break;

                case "restore_keybinds":
                    if (req.Payload.HasValue)
                    {
                        string bName = req.Payload.Value.TryGetProperty("name", out var bnProp) ? bnProp.GetString() ?? "" : "";
                        string bPath = req.Payload.Value.TryGetProperty("folderPath", out var bpProp) ? bpProp.GetString() ?? "" : "";
                        var s = Settings.Load();
                        var allKeybinds = MaintenanceService.ListKeybindBackups(s.CloudStoragePath);
                        var targetBackup = allKeybinds.FirstOrDefault(k => (!string.IsNullOrEmpty(bPath) && k.FolderPath.Equals(bPath, StringComparison.OrdinalIgnoreCase)) || k.Name.Equals(bName, StringComparison.OrdinalIgnoreCase));
                        if (targetBackup != null)
                        {
                            var res = MaintenanceService.RestoreKeybinds(targetBackup, _currentLogPath);
                            SendResponse(req.Id, "restore_keybinds_response", new { success = res.success, message = res.message, tools = GetToolsStatus() });
                        }
                        else
                        {
                            SendResponse(req.Id, "restore_keybinds_response", new { success = false, message = "Steuerungs-Backup nicht gefunden.", tools = GetToolsStatus() });
                        }
                    }
                    break;

                case "backup_user_cfg":
                    string? cfgNote = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("note", out var cnProp))
                    {
                        cfgNote = cnProp.GetString();
                    }
                    var setts = Settings.Load();
                    var bRes = MaintenanceService.BackupUserCfg(_currentLogPath, setts.CloudStoragePath, cfgNote ?? "Manuell");
                    SendResponse(req.Id, "backup_user_cfg_response", new { success = bRes.success, message = bRes.message, tools = GetToolsStatus() });
                    break;

                case "restore_user_cfg":
                    if (req.Payload.HasValue)
                    {
                        string cName = req.Payload.Value.TryGetProperty("name", out var cNameProp) ? cNameProp.GetString() ?? "" : "";
                        string cPath = req.Payload.Value.TryGetProperty("filePath", out var cPathProp) ? cPathProp.GetString() ?? "" : "";
                        var st = Settings.Load();
                        var allCfgs = MaintenanceService.ListConfigBackups(st.CloudStoragePath);
                        var targetCfg = allCfgs.FirstOrDefault(c => (!string.IsNullOrEmpty(cPath) && c.FilePath.Equals(cPath, StringComparison.OrdinalIgnoreCase)) || c.Name.Equals(cName, StringComparison.OrdinalIgnoreCase));
                        if (targetCfg != null)
                        {
                            var rRes = MaintenanceService.RestoreConfigBackup(targetCfg, _currentLogPath, st.CloudStoragePath);
                            SendResponse(req.Id, "restore_user_cfg_response", new { success = rRes.success, message = rRes.message, tools = GetToolsStatus() });
                        }
                        else
                        {
                            SendResponse(req.Id, "restore_user_cfg_response", new { success = false, message = "user.cfg Backup nicht gefunden.", tools = GetToolsStatus() });
                        }
                    }
                    break;

                case "save_cloud_storage_path":
                    if (req.Payload.HasValue)
                    {
                        string cPath = req.Payload.Value.TryGetProperty("path", out var cpProp) ? cpProp.GetString() ?? "" : "";
                        var s = Settings.Load();
                        s.CloudStoragePath = string.IsNullOrWhiteSpace(cPath) ? null : cPath.Trim();
                        Settings.Save(s);

                        // Wenn ein Pfad hinterlegt wurde und Auto-Sync aktiv ist, direkt im Hintergrund synchronisieren
                        if (!string.IsNullOrWhiteSpace(s.CloudStoragePath) && s.AutoCloudSyncEnabled)
                        {
                            _ = Task.Run(() =>
                            {
                                try
                                {
                                    MaintenanceService.SyncLogsToCloud(s.CloudStoragePath, _currentLogPath);
                                    Broadcast("TOOLS_UPDATED", GetToolsStatus());
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("save_cloud_storage_path.AutoSync", ex);
                                }
                            });
                        }

                        SendResponse(req.Id, "save_cloud_storage_path_response", new { success = true, tools = GetToolsStatus() });
                    }
                    break;

                case "toggle_auto_cloud_sync":
                    if (req.Payload.HasValue)
                    {
                        bool isEnabled = true;
                        if (req.Payload.Value.TryGetProperty("enabled", out var enProp))
                        {
                            isEnabled = enProp.GetBoolean();
                        }
                        var sAuto = Settings.Load();
                        sAuto.AutoCloudSyncEnabled = isEnabled;
                        Settings.Save(sAuto);

                        if (isEnabled && !string.IsNullOrWhiteSpace(sAuto.CloudStoragePath))
                        {
                            _ = Task.Run(() =>
                            {
                                try
                                {
                                    MaintenanceService.SyncLogsToCloud(sAuto.CloudStoragePath, _currentLogPath);
                                    Broadcast("TOOLS_UPDATED", GetToolsStatus());
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("toggle_auto_cloud_sync.AutoSync", ex);
                                }
                            });
                        }

                        SendResponse(req.Id, "toggle_auto_cloud_sync_response", new { success = true, autoCloudSyncEnabled = isEnabled, tools = GetToolsStatus() });
                    }
                    break;

                case "export_logs_zip":
                    var sCloud = Settings.Load();
                    string destZipFolder = !string.IsNullOrWhiteSpace(sCloud.CloudStoragePath) && Directory.Exists(sCloud.CloudStoragePath)
                        ? Path.Combine(sCloud.CloudStoragePath, "SCLogMate", "Logs")
                        : Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    var zRes = MaintenanceService.ExportLogsToZip(destZipFolder, _currentLogPath);
                    SendResponse(req.Id, "export_logs_zip_response", new { success = zRes.success, message = zRes.message, zipPath = zRes.zipPath });
                    break;

                case "sync_logs_cloud":
                    var sc = Settings.Load();
                    if (string.IsNullOrWhiteSpace(sc.CloudStoragePath))
                    {
                        SendResponse(req.Id, "sync_logs_cloud_response", new { success = false, message = "Bitte hinterlege zuerst einen gültigen Cloud-Speicherpfad." });
                    }
                    else
                    {
                        var syncRes = MaintenanceService.SyncLogsToCloud(sc.CloudStoragePath, _currentLogPath);
                        SendResponse(req.Id, "sync_logs_cloud_response", new { success = syncRes.success, message = syncRes.message });
                    }
                    break;

                case "get_hotas_status":
                    var hotasStatus = SCLogMate.Core.Hotas.HotasService.GetHotasStatus(_currentLogPath);
                    SendResponse(req.Id, "get_hotas_status_response", hotasStatus);
                    break;

                case "swap_hotas_devices":
                    int instA = 1;
                    int instB = 2;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("instanceA", out var aProp) && aProp.TryGetInt32(out var aVal)) instA = aVal;
                        if (req.Payload.Value.TryGetProperty("instanceB", out var bProp) && bProp.TryGetInt32(out var bVal)) instB = bVal;
                    }
                    var swapRes = SCLogMate.Core.Hotas.HotasService.SwapDevices(_currentLogPath, instA, instB);
                    SendResponse(req.Id, "swap_hotas_devices_response", swapRes);
                    break;

                case "export_hotas_layout":
                    string layoutName = "Custom_Hotas";
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("layoutName", out var lnProp))
                    {
                        layoutName = lnProp.GetString() ?? "Custom_Hotas";
                    }
                    var exportRes = SCLogMate.Core.Hotas.HotasService.ExportLayout(_currentLogPath, layoutName);
                    SendResponse(req.Id, "export_hotas_layout_response", new { success = exportRes.Success, message = exportRes.Message, targetFile = exportRes.TargetFile });
                    break;

                case "get_settings":
                    SendResponse(req.Id, "settings_response", GetSettingsData());
                    break;

                case "save_settings":
                    if (req.Payload.HasValue)
                    {
                        var targetEl = req.Payload.Value;
                        if (targetEl.ValueKind == JsonValueKind.Object && targetEl.TryGetProperty("settings", out var sProp))
                        {
                            targetEl = sProp;
                        }
                        var settingsDto = JsonSerializer.Deserialize<SettingsDto>(targetEl.GetRawText(), JsonOpts);
                        if (settingsDto != null)
                        {
                            SaveSettingsData(settingsDto);
                        }
                    }
                    SendResponse(req.Id, "save_settings_response", GetSettingsData());
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    break;

                case "get_telemetry_snapshot":
                    SendResponse(req.Id, "telemetry_snapshot_response", _telemetryService.GetLatestSnapshot());
                    break;

                case "telemetry_connect":
                {
                    var ts = Settings.Load();
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("host", out var hProp) && !string.IsNullOrWhiteSpace(hProp.GetString()))
                            ts.TelemetryHost = hProp.GetString()!.Trim();
                        if (req.Payload.Value.TryGetProperty("port", out var pProp) && pProp.TryGetInt32(out var pVal) && pVal is > 0 and <= 65535)
                            ts.TelemetryPort = pVal;
                        if (req.Payload.Value.TryGetProperty("passphrase", out var passProp))
                        {
                            var passVal = passProp.GetString();
                            if (!string.IsNullOrWhiteSpace(passVal))
                            {
                                ts.TelemetryPassphrase = passVal.Trim();
                                Settings.SaveTelemetryPassphrase(ts.TelemetryPassphrase);
                            }
                        }
                        if (req.Payload.Value.TryGetProperty("enabled", out var enProp))
                            ts.TelemetryEnabled = enProp.GetBoolean();
                        else
                            ts.TelemetryEnabled = true;
                    }
                    else
                    {
                        ts.TelemetryEnabled = true;
                    }
                    Settings.Save(ts);
                    _telemetryService.Configure(ts.TelemetryEnabled, ts.TelemetryHost, ts.TelemetryPort, ts.TelemetryPassphrase, reconnectNow: true);
                    SendResponse(req.Id, "telemetry_connect_response", _telemetryService.GetLatestSnapshot());
                    break;
                }

                case "telemetry_disconnect":
                {
                    _telemetryService.Stop();
                    SendResponse(req.Id, "telemetry_disconnect_response", _telemetryService.GetLatestSnapshot());
                    break;
                }

                case "telemetry_list_actions":
                {
                    _ = Task.Run(async () =>
                    {
                        var (ok, actions, err) = await _telemetryService.ListTriggerableActionsAsync();
                        SendResponse(req.Id, "telemetry_list_actions_response", new { success = ok, actions, error = err });
                    });
                    break;
                }

                case "telemetry_trigger_action":
                {
                    string actName = "";
                    uint? holdMs = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("actionName", out var aProp))
                            actName = aProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("holdMs", out var hmProp) && hmProp.ValueKind == JsonValueKind.Number && hmProp.TryGetUInt32(out var hmVal) && hmVal > 0)
                            holdMs = hmVal;
                    }
                    _ = Task.Run(async () =>
                    {
                        var res = await _telemetryService.TriggerGameActionAsync(actName, holdMs);
                        SendResponse(req.Id, "telemetry_trigger_action_response", res);
                    });
                    break;
                }

                case "telemetry_import_user_cfg":
                {
                    var imported = UserCfgTelemetryHelper.ReadPassphraseFromUserCfg(_currentLogPath);
                    if (!string.IsNullOrWhiteSpace(imported))
                    {
                        var ts = Settings.Load();
                        ts.TelemetryPassphrase = imported;
                        Settings.SaveTelemetryPassphrase(imported);
                        Settings.Save(ts);
                        if (ts.TelemetryEnabled)
                            _telemetryService.Configure(true, ts.TelemetryHost, ts.TelemetryPort, imported, reconnectNow: true);
                        SendResponse(req.Id, "telemetry_import_user_cfg_response", new { success = true, message = "Passphrase erfolgreich aus user.cfg importiert und verschlüsselt gespeichert." });
                    }
                    else
                    {
                        SendResponse(req.Id, "telemetry_import_user_cfg_response", new { success = false, message = "Keine server.game.telemetry.passphrase in der user.cfg gefunden." });
                    }
                    break;
                }

                case "telemetry_apply_user_cfg":
                {
                    var ts = Settings.Load();
                    string? customPass = ts.TelemetryPassphrase;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("passphrase", out var pp) && !string.IsNullOrWhiteSpace(pp.GetString()))
                        {
                            customPass = pp.GetString()!.Trim();
                            ts.TelemetryPassphrase = customPass;
                            Settings.SaveTelemetryPassphrase(customPass);
                        }
                        if (req.Payload.Value.TryGetProperty("streamIntervalMs", out var si) && si.TryGetInt32(out var siVal))
                            ts.TelemetryStreamIntervalMs = Math.Clamp(siVal, 20, 1000);
                        if (req.Payload.Value.TryGetProperty("debugInfoEnabled", out var dbg))
                            ts.TelemetryDebugInfoEnabled = dbg.GetBoolean();
                        if (req.Payload.Value.TryGetProperty("actionsEnabled", out var act))
                            ts.TelemetryActionsEnabled = act.GetBoolean();
                        Settings.Save(ts);
                    }
                    var cfgRes = UserCfgTelemetryHelper.ApplyTelemetrySettingsToUserCfg(
                        _currentLogPath,
                        enabled: true,
                        passphrase: customPass,
                        streamIntervalMs: ts.TelemetryStreamIntervalMs,
                        debugDisplayInfo: ts.TelemetryDebugInfoEnabled,
                        triggerActionsEnabled: ts.TelemetryActionsEnabled);
                    SendResponse(req.Id, "telemetry_apply_user_cfg_response", new { success = cfgRes.success, message = cfgRes.message, path = cfgRes.path });
                    break;
                }

                case "set_language":
                    if (req.Payload.HasValue)
                    {
                        string? lang = null;
                        if (req.Payload.Value.TryGetProperty("language", out var lProp)) lang = lProp.GetString();
                        if (!string.IsNullOrEmpty(lang))
                        {
                            var s = Settings.Load();
                            s.AppLanguage = lang;
                            Settings.Save(s);
                            I18n.Instance.SetLanguage(lang);
                        }
                    }
                    break;

                case "simulate_event":
                    if (req.Payload.HasValue)
                    {
                        string evtType = "";
                        string simParam = "";
                        if (req.Payload.Value.TryGetProperty("eventType", out var etProp)) evtType = etProp.GetString() ?? "";
                        if (req.Payload.Value.TryGetProperty("param", out var pProp)) simParam = pProp.GetString() ?? "";

                        switch (evtType.ToLowerInvariant())
                        {
                            case "armistice_enter":
                                _auroraService.ProcessLiveLine(@"<2026-09-02T12:00:00.000Z> [Notice] <SHUDEvent_OnNotification> Added notification ""Schutzzone - Kampfhandlung untersagt!: "" [9001]");
                                break;
                            case "armistice_leave":
                                _auroraService.ProcessLiveLine(@"<2026-09-02T12:00:00.000Z> [Notice] <SHUDEvent_OnNotification> Added notification ""Schutzzone verlassen: "" [9002]");
                                break;
                            case "ship_join":
                                string sName = string.IsNullOrWhiteSpace(simParam) ? "Drake Cutlass Black" : simParam;
                                _auroraService.ProcessLiveLine($@"<2026-09-02T12:00:00.000Z> [Notice] <SHUDEvent_OnNotification> Added notification ""Du bist Kanal [ {sName} ] beigetreten""");
                                break;
                            case "blueprint_found":
                                _auroraService.OnBlueprintLearned("Pyro RYT Multi-Tool");
                                _toastOverlay.ShowToast("📜", "BAUPLAN ERLERNT", "Pyro RYT Multi-Tool", "Bauplan im mobiGlas verfügbar", 0x000BB5F5u);
                                break;
                            case "quantum_arrival":
                                _auroraService.OnQuantumArrival();
                                break;
                            case "server_error":
                                _auroraService.OnServerError();
                                break;
                            case "player_death":
                                _auroraService.OnPlayerDeath();
                                break;
                        }
                    }
                    SendResponse(req.Id, "simulate_event_response", new { success = true });
                    break;

                case "dump_debug_state":
                    {
                        var curS = Settings.Load();
                        Logger.Log("══════════════════════════════════════════════════════════");
                        Logger.Log($"[DEBUG DUMP] Zeitstempel: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        Logger.Log($"[DEBUG DUMP] Debug-Modus: {curS.DebugMode}");
                        Logger.Log($"[DEBUG DUMP] Sprache: {curS.AppLanguage}");
                        Logger.Log($"[DEBUG DUMP] LogPath: {_currentLogPath} (Existiert: {File.Exists(_currentLogPath)})");
                        Logger.Log($"[DEBUG DUMP] Aurora Voice: Installiert={_auroraService.IsInstalled}, Aktiv={_auroraService.IsEnabled}, Vol={_auroraService.Volume}%");
                        Logger.Log($"[DEBUG DUMP] Windows OCR: AutoSync={curS.AutoOcrEnabled}");
                        Logger.Log($"[DEBUG DUMP] Wipe-Filter: Aktiv={curS.WipeFilterEnabled}, Datum={curS.WipeDateString}");
                        Logger.Log("══════════════════════════════════════════════════════════");
                        string dbgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SCLogMate", "SCLogMate.debug.log");
                        SendResponse(req.Id, "dump_debug_state_response", new { success = true, logPath = dbgPath });
                    }
                    break;

                case "clear_debug_log":
                    {
                        try
                        {
                            var dpath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SCLogMate", "SCLogMate.debug.log");
                            if (File.Exists(dpath))
                            {
                                File.WriteAllText(dpath, $"[{DateTime.Now:HH:mm:ss}] [DEBUG] Logdatei zurückgesetzt.\n");
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("ClearDebugLog", ex);
                        }
                        SendResponse(req.Id, "clear_debug_log_response", new { success = true });
                    }
                    break;

                case "get_ocr_regions":
                    SendResponse(req.Id, "ocr_regions_response", GetOcrRegionsConfig());
                    break;

                case "save_ocr_region":
                    if (req.Payload.HasValue)
                    {
                        string target = "wallet";
                        ScanRegion? region = null;
                        if (req.Payload.Value.TryGetProperty("target", out var tProp)) target = tProp.GetString() ?? "wallet";
                        if (req.Payload.Value.TryGetProperty("region", out var rProp) && rProp.ValueKind != JsonValueKind.Null)
                        {
                            region = JsonSerializer.Deserialize<ScanRegion>(rProp.GetRawText(), JsonOpts);
                        }
                        var s = Settings.Load();
                        if (target == "wallet")
                        {
                            s.WalletRegion = region;
                            _walletScanIndicator.SetRegion(region ?? ScreenCapture.GetDefaultWalletRegion());
                        }
                        else if (target == "contract")
                        {
                            s.ContractRegion = region;
                            _contractScanIndicator.SetRegion(region ?? ScreenCapture.GetDefaultContractRegion());
                        }
                        else if (target == "rs")
                        {
                            s.RsScanRegion = region;
                        }
                        else if (target == "refinery")
                        {
                            s.RefineryRegion = region;
                        }
                        Settings.Save(s);
                    }
                    SendResponse(req.Id, "save_ocr_region_response", GetOcrRegionsConfig());
                    break;

                case "select_ocr_region":
                    string selTarget = "wallet";
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("target", out var stProp))
                    {
                        selTarget = stProp.GetString() ?? "wallet";
                    }
                    string selTitle = selTarget switch
                    {
                        "contract" => "Auftragsmanager (Contracts)",
                        "rs" => "RS Signal Radar",
                        "refinery" => "Raffinerie-Kiosk Terminal",
                        _ => "mobiGlas aUEC"
                    };
                    var selected = await NativeRegionSelector.SelectRegionAsync(selTitle);
                    if (selected != null)
                    {
                        var s = Settings.Load();
                        if (selTarget == "wallet")
                        {
                            s.WalletRegion = selected;
                            _walletScanIndicator.SetRegion(selected);
                        }
                        else if (selTarget == "contract")
                        {
                            s.ContractRegion = selected;
                            _contractScanIndicator.SetRegion(selected);
                        }
                        else if (selTarget == "rs")
                        {
                            s.RsScanRegion = selected;
                        }
                        else if (selTarget == "refinery")
                        {
                            s.RefineryRegion = selected;
                        }
                        Settings.Save(s);
                        SendResponse(req.Id, "select_ocr_region_response", new { success = true, cancelled = false, region = selected, config = GetOcrRegionsConfig() });
                    }
                    else
                    {
                        SendResponse(req.Id, "select_ocr_region_response", new { success = false, cancelled = true, config = GetOcrRegionsConfig() });
                    }
                    break;

                case "test_ocr_scan":
                    string testTarget = "wallet";
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("target", out var ttProp))
                    {
                        testTarget = ttProp.GetString() ?? "wallet";
                    }
                    var testResult = await ExecuteOcrTestAsync(testTarget);
                    SendResponse(req.Id, "test_ocr_scan_response", testResult);
                    break;

                case "scan_refinery_kiosk":
                    var scanRes = await ScanRefineryKioskAsync();
                    SendResponse(req.Id, "scan_refinery_kiosk_response", scanRes);
                    Broadcast("mining_hauls_response", GetMiningHaulsData());
                    break;

                case "get_refinery_catalog":
                    SendResponse(req.Id, "refinery_catalog_response", new {
                        stations = RefineryCatalog.AllStations,
                        methods = RefineryCatalog.AllMethods,
                        stationNames = RefineryCatalog.Stations,
                        materials = RefineryCatalog.Materials,
                        methodNames = RefineryCatalog.Methods
                    });
                    break;

                case "toggle_scan_indicator":
                    string indTarget = "wallet";
                    bool? showOverride = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("target", out var itProp)) indTarget = itProp.GetString() ?? "wallet";
                        if (req.Payload.Value.TryGetProperty("show", out var shProp)) showOverride = shProp.GetBoolean();
                    }
                    var sObj = Settings.Load();
                    if (indTarget == "contract")
                    {
                        bool show = showOverride ?? !_contractScanIndicator.IsVisible;
                        if (show)
                        {
                            _contractScanIndicator.SetRegion(sObj.ContractRegion ?? ScreenCapture.GetDefaultContractRegion());
                            _contractScanIndicator.Show();
                        }
                        else
                        {
                            _contractScanIndicator.Hide();
                        }
                    }
                    else
                    {
                        bool show = showOverride ?? !_walletScanIndicator.IsVisible;
                        if (show)
                        {
                            _walletScanIndicator.SetRegion(sObj.WalletRegion ?? ScreenCapture.GetDefaultWalletRegion());
                            _walletScanIndicator.Show();
                        }
                        else
                        {
                            _walletScanIndicator.Hide();
                        }
                    }
                    SendResponse(req.Id, "toggle_scan_indicator_response", GetOcrRegionsConfig());
                    break;

                case "toggle_watcher":
                    bool enable = true;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("enable", out var enableProp))
                    {
                        enable = enableProp.GetBoolean();
                    }
                    else
                    {
                        enable = _tailer == null || !_tailer.IsLiveStreaming;
                    }

                    if (enable)
                    {
                        if (!string.IsNullOrEmpty(_currentLogPath) && File.Exists(_currentLogPath))
                        {
                            StartLogTailer(_currentLogPath);
                        }
                    }
                    else
                    {
                        _tailer?.Stop();
                        _tailer = null;
                    }

                    SendResponse(req.Id, "toggle_watcher_response", new { isLiveWatching = _tailer != null });
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    break;

                case "scan_logs":
                    int scanned = TriggerScan();
                    SendResponse(req.Id, "scan_logs_response", new { scannedCount = scanned });
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("log_status_response", GetLogStatus());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "get_log_status":
                    SendResponse(req.Id, "log_status_response", GetLogStatus());
                    break;

                case "detect_log_path":
                    var detectedStatus = DetectLogPath();
                    SendResponse(req.Id, "detect_log_path_response", detectedStatus);
                    Broadcast("log_status_response", detectedStatus);
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "set_log_path":
                    string newPath = "";
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("path", out var pathProp))
                    {
                        newPath = pathProp.GetString() ?? "";
                    }
                    var updatedLogStatus = SetLogPath(newPath);
                    SendResponse(req.Id, "set_log_path_response", updatedLogStatus);
                    Broadcast("log_status_response", updatedLogStatus);
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "browse_log_file":
                    var browsedStatus = BrowseLogFile();
                    SendResponse(req.Id, "browse_log_file_response", browsedStatus);
                    Broadcast("log_status_response", browsedStatus);
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "reparse_all_logs":
                    var reparseResult = ReparseAllLogs();
                    SendResponse(req.Id, "reparse_all_logs_response", new { indexedSessions = reparseResult.indexedSessions, totalEvents = reparseResult.totalEvents });
                    break;

                case "reparse_session":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("session", out var repSessProp))
                    {
                        string sName = repSessProp.GetString() ?? "";
                        ReparseSession(sName);
                    }
                    SendResponse(req.Id, "reparse_session_response", GetSessions());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "delete_session":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("session", out var delSessProp))
                    {
                        string sName = delSessProp.GetString() ?? "";
                        DeleteSession(sName);
                    }
                    SendResponse(req.Id, "delete_session_response", GetSessions());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "get_db_diagnostics":
                    SendResponse(req.Id, "db_diagnostics_response", GetDbDiagnostics());
                    break;

                case "repair_db_structure":
                    var repairRes = RepairDbStructure();
                    SendResponse(req.Id, "repair_db_structure_response", repairRes);
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    break;

                case "cleanup_database":
                    var cleanupRes = CleanupDatabase();
                    SendResponse(req.Id, "cleanup_database_response", cleanupRes);
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    break;

                case "reset_database":
                    Database.ClearAll();
                    SendResponse(req.Id, "reset_database_response", new { success = true });
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "get_unknown_events":
                    SendResponse(req.Id, "unknown_events_response", GetUnknownEventsData());
                    break;

                case "export_events":
                    string expFmt = "csv";
                    string? expSess = null;
                    if (req.Payload.HasValue)
                    {
                        if (req.Payload.Value.TryGetProperty("format", out var fProp)) expFmt = fProp.GetString() ?? "csv";
                        if (req.Payload.Value.TryGetProperty("session", out var sProp)) expSess = sProp.GetString();
                    }
                    SendResponse(req.Id, "export_events_response", ExportEvents(expFmt, expSess));
                    break;

                case "open_folder":
                    {
                        if (req.Payload.HasValue)
                        {
                            string target = "";
                            if (req.Payload.Value.TryGetProperty("folderType", out var ofFtProp))
                                target = ofFtProp.GetString() ?? "";
                            else if (req.Payload.Value.TryGetProperty("target", out var ofTargetProp))
                                target = ofTargetProp.GetString() ?? "";
                            else if (req.Payload.Value.TryGetProperty("path", out var ofPathProp))
                                target = ofPathProp.GetString() ?? "";

                            OpenFolder(target);
                        }
                        SendResponse(req.Id, "open_folder_response", new { success = true });
                        break;
                    }

                case "get_hud":
                    string? reqSess = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("session", out var hudSessProp)) reqSess = hudSessProp.GetString();
                    SendResponse(req.Id, "hud_response", GetHudTelemetry(reqSess));
                    break;

                case "get_pilot_dossier":
                    string? dHandle = null;
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("handle", out var dhProp))
                    {
                        dHandle = dhProp.GetString();
                    }
                    if (string.IsNullOrWhiteSpace(dHandle) || dHandle == "—" || dHandle == "Unbekannter Pilot")
                    {
                        var curHud = GetHudTelemetry(_selectedSession);
                        dHandle = curHud.PilotName;
                    }
                    var pProfile = await CitizenService.FetchProfileAsync(dHandle ?? "");
                    SendResponse(req.Id, "get_pilot_dossier_response", pProfile);
                    break;

                case "select_session":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("session", out var selProp))
                    {
                        _selectedSession = selProp.GetString() ?? "__live__";
                    }
                    var hudData = GetHudTelemetry(_selectedSession);
                    SendResponse(req.Id, "select_session_response", hudData);
                    Broadcast("HUD_UPDATE", hudData);
                    break;

                case "trigger_ocr":
                    {
                        try
                        {
                            var val = await _walletCapture.ScanDirectAsync();
                            if (val.HasValue && val.Value > 0)
                            {
                                SendResponse(req.Id, "trigger_ocr_response", new { balance = val.Value, success = true });
                            }
                            else
                            {
                                _walletCapture.Trigger();
                                var curBal = Settings.Load().Balance;
                                SendResponse(req.Id, "trigger_ocr_response", new { balance = curBal, success = false, message = "mobiGlas Kontostand konnte nicht direkt gelesen werden. Burst-Scan gestartet." });
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("trigger_ocr", ex);
                            SendResponse(req.Id, "trigger_ocr_response", new { balance = Settings.Load().Balance, success = false, message = ex.Message });
                        }
                        break;
                    }

                case "set_manual_balance":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("balance", out var mbProp))
                    {
                        long manualBal = mbProp.GetInt64();
                        if (manualBal > 0)
                        {
                            OnBalanceCaptured(manualBal);
                            SendResponse(req.Id, "set_manual_balance_response", new { balance = manualBal, success = true });
                        }
                        else
                        {
                            SendResponse(req.Id, "set_manual_balance_response", new { balance = Settings.Load().Balance, success = false, message = "Ungültiger Betrag" });
                        }
                    }
                    break;

                case "toggle_auto_ocr":
                    var ocrSet = Settings.Load();
                    ocrSet.AutoOcrEnabled = !ocrSet.AutoOcrEnabled;
                    Settings.Save(ocrSet);
                    SendResponse(req.Id, "toggle_auto_ocr_response", new { autoOcrEnabled = ocrSet.AutoOcrEnabled });
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    break;

                case "open_overlay":
                    _miniHudOverlay.Toggle();
                    {
                        var curS = Settings.Load();
                        curS.OverlayEnabled = _miniHudOverlay.IsVisible;
                        Settings.Save(curS);
                    }
                    SendResponse(req.Id, "open_overlay_response", new { success = true, isOverlayActive = _miniHudOverlay.IsVisible });
                    Broadcast("OVERLAY_STATE", new { isOverlayActive = _miniHudOverlay.IsVisible });
                    break;

                case "test_toast":
                    {
                        string icon = "🏆";
                        string header = "TEST-BENACHRICHTIGUNG";
                        string title = "Covalex Cargo Express";
                        string subtitle = "+45.000 aUEC Belohnung erhalten";
                        uint color = 0x0080DE4Au;

                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("icon", out var pIcon) && !string.IsNullOrEmpty(pIcon.GetString()))
                                icon = pIcon.GetString()!;
                            if (req.Payload.Value.TryGetProperty("header", out var pHeader) && !string.IsNullOrEmpty(pHeader.GetString()))
                                header = pHeader.GetString()!;
                            if (req.Payload.Value.TryGetProperty("title", out var pTitle) && !string.IsNullOrEmpty(pTitle.GetString()))
                                title = pTitle.GetString()!;
                            if (req.Payload.Value.TryGetProperty("subtitle", out var pSub) && !string.IsNullOrEmpty(pSub.GetString()))
                                subtitle = pSub.GetString()!;
                            if (req.Payload.Value.TryGetProperty("color", out var pColor) && pColor.TryGetUInt32(out var cVal))
                                color = cVal;
                        }

                        _toastOverlay.ShowToast(icon, header, title, subtitle, color);
                        SendResponse(req.Id, "test_toast_response", new { success = true });
                    }
                    break;

                case "record_expense":
                    {
                        if (req.Payload.HasValue)
                        {
                            string cat = req.Payload.Value.GetProperty("category").GetString() ?? "Wartung & Reparatur";
                            string expenseNote = req.Payload.Value.TryGetProperty("note", out var expNoteProp) ? expNoteProp.GetString() ?? cat : cat;
                            long amount = req.Payload.Value.GetProperty("amount").GetInt64();
                            string loc = req.Payload.Value.TryGetProperty("location", out var lProp) ? lProp.GetString() ?? "—" : "—";
                            string? ship = req.Payload.Value.TryGetProperty("ship", out var sProp) ? sProp.GetString() : null;

                            long signedAmount = -Math.Abs(amount);
                            Database.InsertCustomEvent(_activeSessionName ?? "Game.log", DateTime.UtcNow, Models.EventKind.Purchase, signedAmount, $"{cat}: {expenseNote} @ {loc}", ship);

                            var curS = Settings.Load();
                            if (curS.Balance > 0)
                            {
                                curS.Balance = Math.Max(0, curS.Balance + signedAmount);
                                curS.BalanceSetAt = DateTime.UtcNow;
                                Settings.Save(curS);
                            }

                            SendResponse(req.Id, "record_expense_response", new { success = true });
                            Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                            Broadcast("finance_response", GetFinanceOverview());
                        }
                        break;
                    }

                case "lookup_wiki":
                    {
                        string q = "";
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("query", out var wqProp)) q = wqProp.GetString() ?? "";
                            else if (req.Payload.Value.TryGetProperty("className", out var wcnProp)) q = wcnProp.GetString() ?? "";
                            else if (req.Payload.Value.TryGetProperty("name", out var wnProp)) q = wnProp.GetString() ?? "";
                        }
                        var wInfo = await WikiApiClient.LookupAsync(q, enrichBase64Image: true);
                        SendResponse(req.Id, "lookup_wiki_response", wInfo);
                        break;
                    }

                case "search_wiki":
                    {
                        string sq = "";
                        string? scat = null;
                        int slim = 25;
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("query", out var sqProp)) sq = sqProp.GetString() ?? "";
                            if (req.Payload.Value.TryGetProperty("category", out var scProp)) scat = scProp.GetString();
                            if (req.Payload.Value.TryGetProperty("limit", out var slProp)) slim = slProp.GetInt32();
                        }
                        var searchHits = await WikiApiClient.SearchWikiAsync(sq, scat, slim);
                        SendResponse(req.Id, "search_wiki_response", searchHits);
                        break;
                    }

                case "get_wiki_specs":
                    {
                        string target = "";
                        if (req.Payload.HasValue)
                        {
                            if (req.Payload.Value.TryGetProperty("name", out var snProp)) target = snProp.GetString() ?? "";
                            else if (req.Payload.Value.TryGetProperty("query", out var sqProp2)) target = sqProp2.GetString() ?? "";
                        }
                        var specs = await WikiApiClient.LookupAsync(target, enrichBase64Image: true);
                        SendResponse(req.Id, "get_wiki_specs_response", specs);
                        break;
                    }

                case "get_plugins":
                    SendResponse(req.Id, "get_plugins_response", new
                    {
                        plugins = PluginManager.Instance.GetPlugins(),
                        serverPort = PluginManager.Instance.ServerPort,
                        pluginsDirectory = PluginManager.Instance.PluginsDirectory
                    });
                    break;

                case "toggle_plugin":
                    if (req.Payload.HasValue && req.Payload.Value.TryGetProperty("pluginId", out var pidProp))
                    {
                        var pid = pidProp.GetString() ?? "";
                        var enabled = req.Payload.Value.TryGetProperty("enabled", out var enProp) && enProp.GetBoolean();
                        PluginManager.Instance.TogglePlugin(pid, enabled);
                        SendResponse(req.Id, "toggle_plugin_response", new { success = true });
                        Broadcast("PLUGINS_CHANGED", new { plugins = PluginManager.Instance.GetPlugins() });
                    }
                    else
                    {
                        SendError(req.Id, "Missing pluginId parameter");
                    }
                    break;

                case "reload_plugins":
                    PluginManager.Instance.ReloadPlugins();
                    SendResponse(req.Id, "reload_plugins_response", new
                    {
                        plugins = PluginManager.Instance.GetPlugins(),
                        serverPort = PluginManager.Instance.ServerPort,
                        pluginsDirectory = PluginManager.Instance.PluginsDirectory
                    });
                    Broadcast("PLUGINS_CHANGED", new { plugins = PluginManager.Instance.GetPlugins() });
                    break;

                case "open_plugins_folder":
                    PluginManager.Instance.OpenPluginsFolder();
                    SendResponse(req.Id, "open_plugins_folder_response", new { success = true });
                    break;

                case "plugin_rpc":
                    if (req.Payload.HasValue)
                    {
                        var pId = req.Payload.Value.TryGetProperty("pluginId", out var pidVal) ? pidVal.GetString() : null;
                        var pAct = req.Payload.Value.TryGetProperty("action", out var actVal) ? actVal.GetString() : null;
                        var pData = req.Payload.Value.TryGetProperty("payload", out var plVal) ? plVal : default;

                        if (string.IsNullOrEmpty(pAct))
                        {
                            SendError(req.Id, "Action missing in plugin_rpc");
                            break;
                        }

                        try
                        {
                            object? rpcResult = null;
                            switch (pAct.ToLowerInvariant())
                            {
                                case "get_telemetry":
                                    rpcResult = GetHudTelemetry();
                                    break;
                                case "get_sessions":
                                    rpcResult = GetSessions();
                                    break;
                                case "get_hangar":
                                case "get_fleet":
                                    rpcResult = GetExecHangarSnapshot();
                                    break;
                                case "get_status":
                                    rpcResult = GetAppStatus();
                                    break;
                                case "show_notification":
                                    if (pData.ValueKind == JsonValueKind.Object && pData.TryGetProperty("message", out var msgProp))
                                    {
                                        var nMsg = msgProp.GetString() ?? "";
                                        var nTitle = pData.TryGetProperty("title", out var titleProp) ? titleProp.GetString() ?? "SCLogMate Plugin" : "SCLogMate Plugin";
                                        _toastOverlay.ShowToast("🧩", nTitle, nMsg);
                                        rpcResult = new { success = true };
                                    }
                                    break;
                                default:
                                    // Dispatch to custom registered RPC handlers (e.g. from native C# plugin backend)
                                    rpcResult = PluginManager.Instance.HandleRpcAction(pAct, pData);
                                    break;
                            }
                            SendResponse(req.Id, "plugin_rpc_response", new { success = true, result = rpcResult });
                        }
                        catch (Exception ex)
                        {
                            Logger.Error($"[PhotinoBridge] Error handling plugin RPC '{pAct}' for plugin '{pId}'", ex);
                            SendResponse(req.Id, "plugin_rpc_response", new { success = false, error = ex.Message });
                        }
                    }
                    break;

                default:
                    SendResponse(req.Id, $"{req.Type}_ack", new { success = true });
                    break;
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.HandleIncomingMessage", ex);
        }
    }

    private void CheckGameProcess()
    {
        try
        {
            bool isGameRunning = Process.GetProcessesByName("StarCitizen").Length > 0;
            if (isGameRunning != _lastIsGameRunning)
            {
                _lastIsGameRunning = isGameRunning;
                if (!isGameRunning)
                {
                    _currentPingMs = null;
                    _lastPingTarget = null;
                }
                if (_isWebviewReady)
                {
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                }
            }
        }
        catch { }
    }

    private void TriggerServerPing(string? hintShard = null, string? hintRegion = null)
    {
        if (_isMeasuringPing) return;

        bool isGameRunning = false;
        try
        {
            isGameRunning = Process.GetProcessesByName("StarCitizen").Length > 0;
            if (isGameRunning != _lastIsGameRunning)
            {
                _lastIsGameRunning = isGameRunning;
                if (_isWebviewReady)
                {
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    Broadcast("STATUS_UPDATE", GetAppStatus());
                }
            }
        }
        catch { }

        if (!isGameRunning)
        {
            if (_currentPingMs != null)
            {
                _currentPingMs = null;
                _lastPingTarget = null;
                if (_isWebviewReady)
                {
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                }
            }
            return;
        }

        string shard = hintShard ?? "";
        string region = hintRegion ?? "";

        if (string.IsNullOrWhiteSpace(shard) && _parser.Meta.TryGetValue("shard", out var s) && !string.IsNullOrWhiteSpace(s))
        {
            shard = s;
        }

        var targetKey = $"{shard}|{region}";
        if (_currentPingMs.HasValue && targetKey == _lastPingTarget && (DateTime.UtcNow - _lastPingTime).TotalSeconds < 12)
        {
            return;
        }

        _isMeasuringPing = true;
        _ = Task.Run(async () =>
        {
            try
            {
                var latency = await ServerPingService.MeasureLatencyAsync(shard, region);
                if (latency.HasValue)
                {
                    int ping = (int)latency.Value;
                    bool changed = _currentPingMs != ping;
                    _currentPingMs = ping;
                    _lastPingTime = DateTime.UtcNow;
                    _lastPingTarget = targetKey;

                    if (changed && _isWebviewReady)
                    {
                        Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[ServerPing] Ping measurement error: {ex.Message}");
            }
            finally
            {
                _isMeasuringPing = false;
            }
        });
    }

    private HudTelemetryDto GetHudTelemetry(string? sessionName = null)
    {
        Database.EnsureInitialized();
        string targetSession = !string.IsNullOrWhiteSpace(sessionName) ? sessionName : _selectedSession;

        bool isGameRunning = false;
        try
        {
            isGameRunning = System.Diagnostics.Process.GetProcessesByName("StarCitizen").Length > 0;
        }
        catch { }

        string? pilot = null;
        string? shard = null;
        string? scVersion = null;

        if (targetSession == "__live__")
        {
            if ((!_parser.Meta.ContainsKey("character") || !_parser.Meta.ContainsKey("shard"))
                && !string.IsNullOrEmpty(_currentLogPath) && File.Exists(_currentLogPath))
            {
                ScanLogHeaderAndMeta(_currentLogPath, _parser);
                ScanLogTailForShard(_currentLogPath, _parser);
            }

            if (_parser.Meta.TryGetValue("character", out var c) && !string.IsNullOrWhiteSpace(c))
                pilot = c;
            else
                pilot = Database.GetLatestPilotName();

            if (_parser.Meta.TryGetValue("shard", out var s) && !string.IsNullOrWhiteSpace(s))
                shard = s;

            if (_parser.Meta.TryGetValue("version", out var v) && !string.IsNullOrWhiteSpace(v))
                scVersion = v;
        }
        else if (targetSession == "__all__")
        {
            if (_parser.Meta.TryGetValue("character", out var c) && !string.IsNullOrWhiteSpace(c))
                pilot = c;
            else
                pilot = Database.GetLatestPilotName();

            shard = "Alle Sessions";
            if (_parser.Meta.TryGetValue("version", out var v) && !string.IsNullOrWhiteSpace(v))
                scVersion = v;
        }
        else
        {
            // Historical session by name
            if (_sessionMetaCache.TryGetValue(targetSession, out var cachedMeta))
            {
                pilot = cachedMeta.Pilot;
                shard = cachedMeta.Shard;
                scVersion = cachedMeta.Version;
            }
            else
            {
                var dbMeta = Database.GetSessionMeta(targetSession);
                pilot = dbMeta.pilot;
                shard = dbMeta.shard;
                scVersion = dbMeta.version;

                if (string.IsNullOrWhiteSpace(pilot) || string.IsNullOrWhiteSpace(shard) || string.IsNullOrWhiteSpace(scVersion))
                {
                    var filePath = ResolveSessionFilePath(targetSession);
                    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        var tempParser = new LogParser();
                        ScanLogHeaderAndMeta(filePath, tempParser);
                        ScanLogTailForShard(filePath, tempParser);

                        tempParser.Meta.TryGetValue("character", out var cp);
                        tempParser.Meta.TryGetValue("shard", out var sp);
                        tempParser.Meta.TryGetValue("version", out var vp);

                        if (!string.IsNullOrWhiteSpace(cp)) pilot = cp;
                        if (!string.IsNullOrWhiteSpace(sp)) shard = sp;
                        if (!string.IsNullOrWhiteSpace(vp)) scVersion = vp;

                        Database.UpdateSessionMeta(targetSession, pilot, shard, scVersion);
                    }
                }

                if (string.IsNullOrWhiteSpace(pilot) || pilot == "—")
                {
                    pilot = Database.GetLatestPilotName();
                }
            }
        }

        // Format clean SC Version text (aligned with RC2 ScVersionText)
        if (string.IsNullOrWhiteSpace(scVersion) || scVersion == "—" || scVersion.StartsWith("1.0.", StringComparison.Ordinal) || scVersion.StartsWith("v1.0.", StringComparison.Ordinal))
        {
            if (_parser.Meta.TryGetValue("base_version", out var bv) && !string.IsNullOrWhiteSpace(bv))
            {
                _parser.Meta.TryGetValue("env", out var en);
                var env = string.IsNullOrWhiteSpace(en) || en.Trim().Equals("PUB", StringComparison.OrdinalIgnoreCase) ? "LIVE" : en.Trim().ToUpperInvariant();
                scVersion = $"SC {bv}-{env}";
            }
            else
            {
                scVersion = "SC 3.24.3-LIVE";
            }
        }
        else if (!scVersion.StartsWith("SC ", StringComparison.OrdinalIgnoreCase))
        {
            scVersion = $"SC {scVersion}";
        }

        // Shard Number extraction (e.g. pub_euw1b_12545750_170 -> Shard #170)
        string shardNumber = "—";
        if (!string.IsNullOrWhiteSpace(shard) && shard != "—" && shard != "Alle Sessions")
        {
            var match = Regex.Match(shard, @"(?:_|\b)(\d+)$");
            shardNumber = match.Success ? $"Shard #{match.Groups[1].Value}" : shard;
        }
        else if (shard == "Alle Sessions")
        {
            shardNumber = "Archiv";
        }

        // Region code, flag, name (aligned with RC2 ServerRegionInfo)
        string regionCode = "—";
        string regionName = "Unbekannt";
        string regionFlag = "🌐";

        if (!string.IsNullOrWhiteSpace(shard) && shard != "—" && shard != "Alle Sessions")
        {
            var sLower = shard.ToLowerInvariant();
            if (sLower.Contains("euw") || sLower.Contains("euc") || sLower.Contains("eun") || sLower.Contains("eu") || sLower.Contains("fra") || sLower.Contains("lon"))
            {
                regionFlag = "🇪🇺";
                regionCode = "EU";
                regionName = "Europa";
            }
            else if (sLower.Contains("use") || sLower.Contains("usw") || sLower.Contains("us") || sLower.Contains("na") || sLower.Contains("va"))
            {
                regionFlag = "🇺🇸";
                regionCode = "US";
                regionName = "USA / Nordamerika";
            }
            else if (sLower.Contains("apse") || sLower.Contains("aus") || sLower.Contains("oce") || sLower.Contains("syd"))
            {
                regionFlag = "🇦🇺";
                regionCode = "AUS";
                regionName = "Australien / APAC";
            }
            else if (sLower.Contains("ape") || sLower.Contains("apne") || sLower.Contains("aps") || sLower.Contains("asia") || sLower.Contains("jp") || sLower.Contains("sg") || sLower.Contains("tyo") || sLower.Contains("hkg"))
            {
                regionFlag = "🌏";
                regionCode = "ASIA";
                regionName = "Asien";
            }
            else
            {
                regionFlag = "🌐";
                regionCode = "PU";
                regionName = "Persistent Universe";
            }
        }
        else if (shard == "Alle Sessions")
        {
            regionFlag = "🌐";
            regionCode = "ALL";
            regionName = "Alle Sessions";
        }

        if (targetSession != "__live__" && targetSession != "__all__")
        {
            _sessionMetaCache[targetSession] = new SessionMetadataCache(
                pilot, shard, scVersion, shardNumber, regionCode, regionName, regionFlag
            );
        }

        int? ping = null;
        if (isGameRunning && targetSession == "__live__")
        {
            if (!_currentPingMs.HasValue && !_isMeasuringPing)
            {
                TriggerServerPing(shard, regionCode);
            }
            else if (_currentPingMs.HasValue && (DateTime.UtcNow - _lastPingTime).TotalSeconds > 25 && !_isMeasuringPing)
            {
                TriggerServerPing(shard, regionCode);
            }
            ping = _currentPingMs;
        }

        // Location from LocationStateMachine & DB Fallback
        var locState = _parser.LocationMachine.State;
        ResolvedLocation resolvedLoc;
        string locConfidence = locState.Confidence.ToString();
        bool isTravelling = locState.IsTravelling;
        string? travellingToName = locState.TravellingTo?.DisplayName;
        string? travellingToId = locState.TravellingTo?.StarmapId;
        string? travellingToSys = locState.TravellingTo?.SystemName;

        if (locState.Current != null && locState.Current.DisplayName != "—")
        {
            resolvedLoc = locState.Current;
        }
        else
        {
            string locRaw = "—";
            if (_parser.LocationVisits.Count > 0)
            {
                locRaw = _parser.LocationVisits.Last().RawId;
            }

            if (locRaw == "—" || string.IsNullOrWhiteSpace(locRaw))
            {
                try
                {
                    using var db = new SqliteConnection($"Data Source={Database.DatabaseFilePath};Default Timeout=60;");
                    db.Open();
                    using var cmd = db.CreateCommand();
                    cmd.CommandText = targetSession == "__all__"
                        ? "SELECT detail FROM events WHERE kind = 'Location' ORDER BY time DESC LIMIT 1;"
                        : "SELECT detail FROM events WHERE (session = @sess OR @sess = '') AND kind = 'Location' ORDER BY time DESC LIMIT 1;";
                    cmd.Parameters.AddWithValue("@sess", targetSession == "__live__" ? (_activeSessionName ?? "") : targetSession);
                    var res = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrWhiteSpace(res)) locRaw = res;
                }
                catch { }
            }

            if (locRaw != "—" && !string.IsNullOrWhiteSpace(locRaw))
            {
                resolvedLoc = Locations.ResolveLocation(locRaw);
                locConfidence = "Medium";
            }
            else
            {
                resolvedLoc = new ResolvedLocation
                {
                    DisplayName = "Unbekannt",
                    SystemName = _parser.LocationMachine.State.Current?.SystemName ?? "Stanton",
                    ParentBody = "—",
                    Type = StarmapObjectType.Outpost,
                    IsArmistice = false,
                    StarmapId = ""
                };
            }
        }

        string locName = resolvedLoc.DisplayName;
        string locId = resolvedLoc.StarmapId;
        string locSys = !string.IsNullOrEmpty(resolvedLoc.SystemName) ? resolvedLoc.SystemName : "Stanton";
        string locBody = !string.IsNullOrEmpty(resolvedLoc.ParentBody) ? resolvedLoc.ParentBody : "—";
        string locType = resolvedLoc.Type switch
        {
            StarmapObjectType.LandingZone => "Landezone",
            StarmapObjectType.SpaceStation => "Raumstation",
            StarmapObjectType.LagrangeStation => "Lagrange-Station",
            StarmapObjectType.Moon => "Mond",
            StarmapObjectType.Planet => "Planet",
            StarmapObjectType.JumpPoint => "Sprungtor",
            _ => "Außenposten"
        };
        bool isArmistice = resolvedLoc.IsArmistice;
        string jurisdiction = locSys == "Pyro" ? "Gesetzlos (Outlaw)" : (locSys == "Nyx" ? "People's Alliance" : "UEE Protektorat");

        // Ship & Flight Telemetry
        string shipName = "—";
        string sessName = targetSession == "__live__" ? (_activeSessionName ?? "Game.log") : targetSession;
        string flightInfo = "Flugbereit · 0 Flüge · 0 QT-Sprünge";
        string? flightTooltip = null;

        if (targetSession == "__live__")
        {
            lock (_liveEventsLock)
            {
                var liveShipEvent = _liveEvents.FirstOrDefault(e => !string.IsNullOrWhiteSpace(e.Ship) && e.Ship != "—" && e.Ship != "--");
                if (liveShipEvent != null && !string.IsNullOrWhiteSpace(liveShipEvent.Ship)) shipName = liveShipEvent.Ship;
            }
        }

        if ((shipName == "—" || string.IsNullOrWhiteSpace(shipName)) && !string.IsNullOrWhiteSpace(_currentShip) && _currentShip != "—")
        {
            shipName = _currentShip;
        }

        try
        {
            using var db = new SqliteConnection($"Data Source={Database.DatabaseFilePath};Default Timeout=60;");
            db.Open();

            if (shipName == "—" || string.IsNullOrWhiteSpace(shipName))
            {
                using var cmd = db.CreateCommand();
                cmd.CommandText = targetSession == "__all__"
                    ? "SELECT ship FROM events WHERE ship IS NOT NULL AND trim(ship) != '' AND ship != '—' AND kind IN ('Vehicle', 'Quantum', 'ShipLoss', 'Crash') ORDER BY time DESC LIMIT 1;"
                    : "SELECT ship FROM events WHERE session = @sess AND ship IS NOT NULL AND trim(ship) != '' AND ship != '—' AND kind IN ('Vehicle', 'Quantum', 'ShipLoss', 'Crash') ORDER BY time DESC LIMIT 1;";
                cmd.Parameters.AddWithValue("@sess", sessName);
                var res = cmd.ExecuteScalar()?.ToString();
                if (!string.IsNullOrWhiteSpace(res))
                {
                    shipName = res;
                }
                else
                {
                    cmd.CommandText = targetSession == "__all__"
                        ? "SELECT detail FROM events WHERE kind = 'Vehicle' AND detail IS NOT NULL AND trim(detail) != '' ORDER BY time DESC LIMIT 1;"
                        : "SELECT detail FROM events WHERE session = @sess AND kind = 'Vehicle' AND detail IS NOT NULL AND trim(detail) != '' ORDER BY time DESC LIMIT 1;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@sess", sessName);
                    var vRes = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrWhiteSpace(vRes)) shipName = vRes;
                }

                // If still not found for a session, fallback to most recently flown ship across all sessions
                if ((shipName == "—" || string.IsNullOrWhiteSpace(shipName)) && targetSession != "__all__")
                {
                    cmd.CommandText = "SELECT ship FROM events WHERE ship IS NOT NULL AND trim(ship) != '' AND ship != '—' AND kind IN ('Vehicle', 'Quantum', 'ShipLoss', 'Crash') ORDER BY time DESC LIMIT 1;";
                    cmd.Parameters.Clear();
                    var fallbackShip = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrWhiteSpace(fallbackShip)) shipName = fallbackShip;
                }
            }

            if (shipName != "—" && !string.IsNullOrWhiteSpace(shipName))
            {
                var catLookup = FleetCatalog.Lookup(shipName);
                if (catLookup.NormalizedName != "Unbekannt")
                {
                    shipName = catLookup.NormalizedName;
                }
                if (targetSession == "__live__")
                {
                    _currentShip = shipName;
                }
            }

            // Flight Status
            string status = "Flugbereit";
            if (locState.IsTravelling)
            {
                status = "Im Quantum-Flug";
            }

            int sessionQts = 0;
            int sessionSorties = 0;
            int lifeFlights = 0;
            int lifeQts = 0;

            if (targetSession == "__all__")
            {
                if (shipName != "—" && !string.IsNullOrWhiteSpace(shipName))
                {
                    try
                    {
                        var fleetStats = Database.GetFleetStats();
                        var match = fleetStats
                            .Where(s => FleetCatalog.IsValidShipName(s.Ship))
                            .GroupBy(s =>
                            {
                                var cat = FleetCatalog.Lookup(s.Ship);
                                return cat.NormalizedName != "Unbekannt" ? cat.NormalizedName : s.Ship;
                            })
                            .FirstOrDefault(g =>
                                g.Key.Equals(shipName, StringComparison.OrdinalIgnoreCase) ||
                                g.Key.Contains(shipName, StringComparison.OrdinalIgnoreCase) ||
                                shipName.Contains(g.Key, StringComparison.OrdinalIgnoreCase));

                        if (match != null)
                        {
                            lifeFlights = match.Sum(x => x.FlightCount);
                            lifeQts = match.Sum(x => x.QtCount);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("PhotinoBridge.GetHudTelemetry.FleetStatsAll", ex);
                    }
                }

                if (lifeFlights == 0 && lifeQts == 0)
                {
                    using var cmdAll = db.CreateCommand();
                    cmdAll.CommandText = @"
                        SELECT 
                            COUNT(DISTINCT session) as flights,
                            COUNT(CASE WHEN kind = 'Quantum' THEN 1 END) as qts
                        FROM events 
                        WHERE (@ship = '—' OR ship = @ship OR ship LIKE @shipPattern OR detail LIKE @shipPattern);";
                    cmdAll.Parameters.AddWithValue("@ship", shipName);
                    cmdAll.Parameters.AddWithValue("@shipPattern", $"%{shipName}%");
                    using var rAll = cmdAll.ExecuteReader();
                    if (rAll.Read())
                    {
                        lifeFlights = rAll.IsDBNull(0) ? 0 : rAll.GetInt32(0);
                        lifeQts = rAll.IsDBNull(1) ? 0 : rAll.GetInt32(1);
                    }
                }
                sessionSorties = lifeFlights;
                sessionQts = lifeQts;
            }
            else
            {
                // Query session stats
                using var cmdSess = db.CreateCommand();
                cmdSess.CommandText = @"
                    SELECT 
                        COUNT(CASE WHEN kind = 'Quantum' THEN 1 END) as qts,
                        COUNT(CASE WHEN kind = 'Vehicle' AND detail LIKE '%verlassen%' THEN 1 END) as exits,
                        COUNT(CASE WHEN kind = 'Vehicle' AND (detail IS NULL OR (detail NOT LIKE '%verlassen%' AND detail NOT LIKE '%Clear%')) THEN 1 END) as entries,
                        COUNT(CASE WHEN kind IN ('ShipLoss', 'Crash') THEN 1 END) as losses
                    FROM events 
                    WHERE session = @sess;";
                cmdSess.Parameters.AddWithValue("@sess", sessName);
                using var rSess = cmdSess.ExecuteReader();
                int dbQts = 0, exits = 0, entries = 0, losses = 0;
                if (rSess.Read())
                {
                    dbQts = rSess.IsDBNull(0) ? 0 : rSess.GetInt32(0);
                    exits = rSess.IsDBNull(1) ? 0 : rSess.GetInt32(1);
                    entries = rSess.IsDBNull(2) ? 0 : rSess.GetInt32(2);
                    losses = rSess.IsDBNull(3) ? 0 : rSess.GetInt32(3);
                }
                int dbSorties = (entries > 0 || dbQts > 0 || exits > 0) ? Math.Max(1, losses + 1) : 0;
                if (losses > 0 && entries <= exits && !locState.IsTravelling) status = "Havarie / Claim";

                int liveQts = 0;
                int liveSorties = 0;
                if (targetSession == "__live__")
                {
                    lock (_liveEventsLock)
                    {
                        liveQts = _liveEvents.Count(e => e.Kind == "Quantum" || (e.Category == "ship" && (e.Title.Contains("Quantum") || e.Description.Contains("QT-"))));
                        int lExits = _liveEvents.Count(e => e.Kind == "Vehicle" && e.Description.Contains("verlassen"));
                        int lEntries = _liveEvents.Count(e => e.Kind == "Vehicle" && !e.Description.Contains("verlassen"));
                        liveSorties = (lEntries > 0 || liveQts > 0 || lExits > 0) ? 1 : 0;
                    }
                }

                sessionQts = Math.Max(liveQts, dbQts);
                sessionSorties = Math.Max(liveSorties, dbSorties);

                // Query lifetime stats for ship matching Fleet tab
                if (shipName != "—" && !string.IsNullOrWhiteSpace(shipName))
                {
                    try
                    {
                        var fleetStats = Database.GetFleetStats();
                        var match = fleetStats
                            .Where(s => FleetCatalog.IsValidShipName(s.Ship))
                            .GroupBy(s =>
                            {
                                var cat = FleetCatalog.Lookup(s.Ship);
                                return cat.NormalizedName != "Unbekannt" ? cat.NormalizedName : s.Ship;
                            })
                            .FirstOrDefault(g =>
                                g.Key.Equals(shipName, StringComparison.OrdinalIgnoreCase) ||
                                g.Key.Contains(shipName, StringComparison.OrdinalIgnoreCase) ||
                                shipName.Contains(g.Key, StringComparison.OrdinalIgnoreCase));

                        if (match != null)
                        {
                            lifeFlights = match.Sum(x => x.FlightCount);
                            lifeQts = match.Sum(x => x.QtCount);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("PhotinoBridge.GetHudTelemetry.FleetStats", ex);
                    }

                    if (lifeFlights == 0)
                    {
                        using var cmdLife = db.CreateCommand();
                        cmdLife.CommandText = @"
                            SELECT 
                                COUNT(DISTINCT session) as flights,
                                COUNT(CASE WHEN kind = 'Quantum' THEN 1 END) as qts
                            FROM events 
                            WHERE (ship = @ship OR ship LIKE @shipPattern OR detail LIKE @shipPattern);";
                        cmdLife.Parameters.AddWithValue("@ship", shipName);
                        cmdLife.Parameters.AddWithValue("@shipPattern", $"%{shipName}%");
                        using var rLife = cmdLife.ExecuteReader();
                        if (rLife.Read())
                        {
                            lifeFlights = rLife.IsDBNull(0) ? 0 : rLife.GetInt32(0);
                            lifeQts = rLife.IsDBNull(1) ? 0 : rLife.GetInt32(1);
                        }
                    }
                }

                if (targetSession == "__live__")
                {
                    int liveQtsDiff = Math.Max(0, liveQts - dbQts);
                    lifeQts += liveQtsDiff;
                }

                if (lifeFlights == 0 && sessionSorties > 0)
                {
                    lifeFlights = sessionSorties;
                }
            }

            int dispFlights = lifeFlights > 0 ? lifeFlights : sessionSorties;
            int dispQts = lifeQts > 0 ? lifeQts : sessionQts;
            string fText = dispFlights == 1 ? "1 Flug" : $"{dispFlights} Flüge";
            string qText = dispQts == 1 ? "1 QT-Sprung" : $"{dispQts} QT-Sprünge";
            flightInfo = $"{status} · {fText} · {qText}";

            string sessFText = sessionSorties == 1 ? "1 Flug" : $"{sessionSorties} Flüge";
            string sessQText = sessionQts == 1 ? "1 QT-Sprung" : $"{sessionQts} QT-Sprünge";
            string lifeFText = lifeFlights == 1 ? "1 Flug" : $"{lifeFlights} Flüge";
            string lifeQText = lifeQts == 1 ? "1 QT-Sprung" : $"{lifeQts} QT-Sprünge";

            flightTooltip = targetSession == "__all__"
                ? $"Gesamtstatistik ({shipName}): {lifeFText} · {lifeQText}"
                : $"Sitzung: {sessFText} · {sessQText} | Gesamt ({shipName}): {lifeFText} · {lifeQText}";
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.GetHudTelemetry.ShipCalc", ex);
        }

        // Wallet & Finances
        var settings = Settings.Load();
        long balance = settings.Balance;
        long income = 0;
        long spend = 0;

        try
        {
            using var db = new SqliteConnection($"Data Source={Database.DatabaseFilePath};Default Timeout=60;");
            db.Open();
            using var cmd = db.CreateCommand();
            if (targetSession == "__all__")
            {
                cmd.CommandText = @"
                    SELECT 
                        COALESCE(SUM(CASE WHEN kind IN ('TransferIn', 'MissionReward', 'Sale', 'Trade') THEN amount ELSE 0 END), 0),
                        COALESCE(SUM(CASE WHEN kind IN ('TransferOut', 'Purchase', 'Fine', 'Maintenance') THEN -amount ELSE 0 END), 0)
                    FROM events;";
            }
            else
            {
                cmd.CommandText = @"
                    SELECT 
                        COALESCE(SUM(CASE WHEN kind IN ('TransferIn', 'MissionReward', 'Sale', 'Trade') THEN amount ELSE 0 END), 0),
                        COALESCE(SUM(CASE WHEN kind IN ('TransferOut', 'Purchase', 'Fine', 'Maintenance') THEN -amount ELSE 0 END), 0)
                    FROM events
                    WHERE session = @sess;";
                cmd.Parameters.AddWithValue("@sess", sessName);
            }
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                income = r.GetInt64(0);
                spend = r.GetInt64(1);
            }
        }
        catch { }

        long net = income - spend;

        // Active Mission
        var dbActiveContracts = Database.GetActiveContracts();
        var activeContract = _parser.ContractsList.FirstOrDefault(c => c.Outcome == ContractOutcome.InProgress);

        string missionTitle = "Kein aktiver Auftrag";
        string missionGiver = "—";
        long missionReward = 0;
        string missionStatus = "Bereit";

        if (activeContract != null && !string.IsNullOrWhiteSpace(activeContract.Title))
        {
            missionTitle = activeContract.Title;
            missionGiver = !string.IsNullOrWhiteSpace(activeContract.Issuer) ? activeContract.Issuer : "Auftraggeber";
            missionReward = activeContract.Reward;
            missionStatus = !string.IsNullOrWhiteSpace(activeContract.OutcomeText) ? activeContract.OutcomeText : "In Durchführung";
        }
        else if (dbActiveContracts.Count > 0)
        {
            var first = dbActiveContracts[0];
            missionTitle = !string.IsNullOrWhiteSpace(first.Title) ? first.Title : "Aktiver Auftrag";
            missionGiver = !string.IsNullOrWhiteSpace(first.ContractedBy) ? first.ContractedBy : "Auftraggeber";
            missionReward = first.Reward;
            missionStatus = "Aktiv";
        }

        // Session Span Text
        string spanText = "—";
        try
        {
            using var db = new SqliteConnection($"Data Source={Database.DatabaseFilePath};Default Timeout=60;");
            db.Open();
            using var cmd = db.CreateCommand();
            if (targetSession == "__all__")
            {
                cmd.CommandText = "SELECT MIN(start), MAX(end), COUNT(*) FROM sessions;";
                using var r = cmd.ExecuteReader();
                if (r.Read() && !r.IsDBNull(0) && !r.IsDBNull(1))
                {
                    DateTime.TryParse(r.GetString(0), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var st);
                    DateTime.TryParse(r.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var en);
                    int count = r.GetInt32(2);
                    spanText = $"{st.ToLocalTime():dd.MM.yy} → {en.ToLocalTime():dd.MM.yy} ({count} Sessions)";
                }
                else
                {
                    spanText = "Alle Sessions";
                }
            }
            else
            {
                cmd.CommandText = "SELECT start, end FROM sessions WHERE name = @sess LIMIT 1;";
                cmd.Parameters.AddWithValue("@sess", sessName);
                using var r = cmd.ExecuteReader();
                if (r.Read() && !r.IsDBNull(0))
                {
                    DateTime.TryParse(r.GetString(0), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var st);
                    DateTime en = DateTime.UtcNow;
                    if (!r.IsDBNull(1))
                        DateTime.TryParse(r.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out en);

                    var dur = en > st ? (en - st) : TimeSpan.Zero;
                    string durStr = dur.TotalHours >= 1 ? $"{(int)dur.TotalHours}h {dur.Minutes}m" : $"{dur.Minutes}m";
                    spanText = targetSession == "__live__"
                        ? $"{st.ToLocalTime():dd.MM. HH:mm} → Live ({durStr})"
                        : $"{st.ToLocalTime():dd.MM. HH:mm} → {en.ToLocalTime():HH:mm} ({durStr})";
                }
                else
                {
                    spanText = $"{DateTime.Now:dd.MM. HH:mm} → Live";
                }
            }
        }
        catch { }

        if (targetSession == "__live__")
        {
            lock (_liveEventsLock)
            {
                if (_liveEvents.Count > 0)
                {
                    var evIncome = _liveEvents
                        .Where(e => IsFinancialIncomeKind(e.Kind) && e.Amount > 0)
                        .Sum(e => e.Amount ?? 0);

                    var evSpend = _liveEvents
                        .Where(e => IsFinancialSpendKind(e.Kind) && e.Amount < 0)
                        .Sum(e => Math.Abs(e.Amount ?? 0));

                    income = evIncome;
                    spend = evSpend;
                    net = income - spend;

                    var latest = _liveEvents[0].Timestamp;
                    var earliest = _liveEvents[^1].Timestamp;
                    spanText = $"{earliest} → {latest} ({_liveEvents.Count} Events)";
                }
            }
        }

        // Pilot Profile Integration (CitizenID & RSI Dossier)
        string? citizenRecord = null;
        string? pilotAvatarUrl = null;
        string? pilotTitle = null;
        string? pilotOrgName = null;
        string? pilotOrgSid = null;
        string? pilotOrgRank = null;
        string? pilotOrgLogoUrl = null;
        string? pilotEnlisted = null;
        string? pilotProfileUrl = null;

        if (!string.IsNullOrWhiteSpace(pilot) && pilot != "—" && pilot != "Unbekannter Pilot" && pilot != "Kein Pilot erkannt")
        {
            var profile = CitizenService.GetCachedProfile(pilot);
            if (profile != null)
            {
                citizenRecord = profile.CitizenRecord;
                pilotAvatarUrl = profile.AvatarUrl;
                pilotTitle = profile.Title;
                pilotOrgName = profile.OrgName;
                pilotOrgSid = profile.OrgSid;
                pilotOrgRank = profile.OrgRank;
                pilotOrgLogoUrl = profile.OrgLogoUrl;
                pilotEnlisted = profile.Enlisted;
                pilotProfileUrl = profile.ProfileUrl;
            }
        }

        // ── Live Star Citizen SDK 5.0.0 gRPC Telemetry API Override (for __live__ session) ──
        var telSnap = _telemetryService.GetLatestSnapshot();
        bool telemetryConnected = telSnap.IsConnected;
        string telemetryState = telSnap.ConnectionState;
        uint crimeStat = 0;
        float? serverFps = null;
        float? clientFps = null;
        string? qtState = null;
        float? qtEtaSeconds = null;
        float? shipHealth = null;
        float? shipShieldLevel = null;
        string? shipMasterMode = null;
        float? shipSpeed = null;
        float? shipHydrogenFuel = null;
        float? shipQuantumFuel = null;
        float? actorHealth = null;
        string? actorLocomotion = null;
        string? activeMissionObjective = null;
        string? activeMissionProgress = null;

        if (targetSession == "__live__" && telemetryConnected)
        {
            isGameRunning = true;

            if (telSnap.Debug != null)
            {
                clientFps = telSnap.Debug.Fps;
                serverFps = telSnap.Debug.ServerFps;
                if (telSnap.Debug.PingMs.HasValue)
                    ping = (int)Math.Round(telSnap.Debug.PingMs.Value);
                if (!string.IsNullOrWhiteSpace(telSnap.Debug.ShardName))
                {
                    shard = telSnap.Debug.ShardName;
                    var m = Regex.Match(shard, @"(?:_|\b)(\d+)$");
                    shardNumber = m.Success ? $"Shard #{m.Groups[1].Value}" : shard;
                }
                else if (!string.IsNullOrWhiteSpace(telSnap.Debug.ShardId))
                {
                    shard = telSnap.Debug.ShardId;
                }
            }

            if (telSnap.Actor != null)
            {
                if (!string.IsNullOrWhiteSpace(telSnap.Actor.PlayerName))
                    pilot = telSnap.Actor.PlayerName;
                if (telSnap.Actor.UecBalance > 0)
                    balance = telSnap.Actor.UecBalance;

                crimeStat = telSnap.Actor.CrimeStat;
                actorLocomotion = telSnap.Actor.Locomotion;
                if (telSnap.Actor.Vitals?.Health != null)
                    actorHealth = telSnap.Actor.Vitals.Health.Ratio;

                if (telSnap.Actor.LocationHierarchy.Count > 0)
                {
                    locSys = telSnap.Actor.LocationHierarchy[0].DisplayName;
                    locName = telSnap.Actor.LocationHierarchy[^1].DisplayName;
                    locId = telSnap.Actor.LocationHierarchy[^1].Id;
                    locBody = telSnap.Actor.LocationHierarchy.Count >= 2
                        ? telSnap.Actor.LocationHierarchy[^2].DisplayName
                        : locSys;
                    locConfidence = "TelemetryAPI";
                }
                isArmistice = telSnap.Actor.ArmisticeZone;
                if (telSnap.Actor.Jurisdiction != null && !string.IsNullOrWhiteSpace(telSnap.Actor.Jurisdiction.DisplayName))
                    jurisdiction = telSnap.Actor.Jurisdiction.DisplayName;

                if (telSnap.Actor.TrackedContract != null && !string.IsNullOrWhiteSpace(telSnap.Actor.TrackedContract.Title))
                {
                    missionTitle = telSnap.Actor.TrackedContract.Title;
                    missionGiver = !string.IsNullOrWhiteSpace(telSnap.Actor.TrackedContract.GiverName)
                        ? telSnap.Actor.TrackedContract.GiverName
                        : missionGiver;
                    activeMissionObjective = telSnap.Actor.TrackedContract.CurrentObjective;
                    if (telSnap.Actor.TrackedContract.ObjectivesTotal > 0)
                    {
                        activeMissionProgress = $"{telSnap.Actor.TrackedContract.ObjectivesCompleted}/{telSnap.Actor.TrackedContract.ObjectivesTotal}";
                        missionStatus = $"Aktiv ({activeMissionProgress})";
                    }
                    else
                    {
                        missionStatus = "Verfolgt (API)";
                    }
                }
            }

            if (telSnap.Vehicle != null)
            {
                if (!string.IsNullOrWhiteSpace(telSnap.Vehicle.Name))
                {
                    shipName = telSnap.Vehicle.Name;
                    _currentShip = shipName;
                }
                shipHealth = telSnap.Vehicle.Health;
                shipShieldLevel = telSnap.Vehicle.ShieldLevel;
                shipMasterMode = telSnap.Vehicle.MasterMode;
                shipSpeed = telSnap.Vehicle.Instruments?.Speed;
                shipHydrogenFuel = telSnap.Vehicle.Instruments?.HydrogenFuel;
                shipQuantumFuel = telSnap.Vehicle.Instruments?.QuantumFuel;

                if (telSnap.Vehicle.QuantumTravel != null)
                {
                    qtState = telSnap.Vehicle.QuantumTravel.State;
                    qtEtaSeconds = telSnap.Vehicle.QuantumTravel.EtaSeconds;
                    if (qtState == "Im Sprung" || qtState == "Kalibrierung")
                    {
                        isTravelling = true;
                        travellingToName = telSnap.Vehicle.QuantumTravel.DestinationName;
                        travellingToId = telSnap.Vehicle.QuantumTravel.DestinationId;
                    }
                    else
                    {
                        isTravelling = false;
                    }
                }

                var modeTag = !string.IsNullOrWhiteSpace(shipMasterMode) ? shipMasterMode : "LIVE";
                var spdTag = shipSpeed.HasValue ? $"{Math.Round(shipSpeed.Value)} m/s" : "0 m/s";
                var stateTag = telSnap.Vehicle.IsLanded ? "Gelandet" : (isTravelling ? "Quantum" : "Im Flug");
                flightInfo = $"{stateTag} · {modeTag} · {spdTag}";
            }
        }

        return new HudTelemetryDto
        {
            IsGameRunning = isGameRunning,
            PilotName = !string.IsNullOrWhiteSpace(pilot) ? pilot : "Kein Pilot erkannt",
            PilotAvatarUrl = pilotAvatarUrl,
            PilotTitle = pilotTitle,
            PilotOrgName = pilotOrgName,
            CitizenRecord = citizenRecord,
            PilotOrgSid = pilotOrgSid,
            PilotOrgRank = pilotOrgRank,
            PilotOrgLogoUrl = pilotOrgLogoUrl,
            PilotEnlisted = pilotEnlisted,
            PilotProfileUrl = pilotProfileUrl,
            ServerRegionCode = regionCode,
            ServerRegionName = regionName,
            ServerRegionFlag = regionFlag,
            ServerShard = !string.IsNullOrWhiteSpace(shard) ? shard : "—",
            ServerShardNumber = !string.IsNullOrWhiteSpace(shardNumber) ? shardNumber : (!string.IsNullOrWhiteSpace(shard) ? shard : "Kein Server"),
            ServerVersion = scVersion,
            ServerPingMs = ping,
            LocationName = locName,
            LocationId = locId,
            LocationConfidence = locConfidence,
            LocationSystem = locSys,
            LocationBody = locBody,
            LocationType = locType,
            IsTravelling = isTravelling,
            TravellingToName = travellingToName,
            TravellingToId = travellingToId,
            TravellingToSystem = travellingToSys,
            IsArmistice = isArmistice,
            Jurisdiction = jurisdiction,
            ShipName = shipName ?? "—",
            ShipFlightInfo = flightInfo,
            ShipFlightTooltip = flightTooltip,
            Balance = balance,
            SessionIncome = income,
            SessionSpend = spend,
            SessionNet = net,
            AutoOcrEnabled = settings.AutoOcrEnabled,
            ActiveMissionTitle = missionTitle,
            ActiveMissionGiver = missionGiver,
            ActiveMissionReward = missionReward,
            ActiveMissionStatus = missionStatus,
            ActiveMissionObjective = activeMissionObjective,
            ActiveMissionProgress = activeMissionProgress,
            SessionSpanText = spanText,
            SelectedSession = targetSession,
            TelemetryConnected = telemetryConnected,
            TelemetryState = telemetryState,
            CrimeStat = crimeStat,
            ServerFps = serverFps,
            ClientFps = clientFps,
            QtState = qtState,
            QtEtaSeconds = qtEtaSeconds,
            ShipHealth = shipHealth,
            ShipShieldLevel = shipShieldLevel,
            ShipMasterMode = shipMasterMode,
            ShipSpeed = shipSpeed,
            ShipHydrogenFuel = shipHydrogenFuel,
            ShipQuantumFuel = shipQuantumFuel,
            ActorHealth = actorHealth,
            ActorLocomotion = actorLocomotion
        };
    }

    private AppStatusDto GetAppStatus()
    {
        Database.EnsureInitialized();
        var agg = Database.Aggregate(since: null, filterMoney: true, filterContracts: true, filterFleet: false);

        long income = agg.In + agg.Reward + agg.Sales + agg.Trade;
        long spend = agg.Out + agg.Purchases;

        return new AppStatusDto
        {
            Version = $"v{Updater.CurrentVersion}",
            IsLiveWatching = _tailer != null,
            LogPath = _currentLogPath,
            ActiveSessionName = _activeSessionName ?? "Live Session",
            DbSessionCount = Database.GetSessionCount(),
            TotalIncome = income,
            TotalSpend = spend,
            TotalNet = income - spend,
            LastEventTime = _lastEventTime?.ToString("HH:mm:ss"),
            DbSchemaVersion = Database.CurrentSchemaVersion,
        };
    }

    private List<SessionSummaryDto> GetSessions()
    {
        Database.EnsureInitialized();
        var list = new List<SessionSummaryDto>();

        try
        {
            using var db = new SqliteConnection($"Data Source={Database.DatabaseFilePath};Default Timeout=60;");
            db.Open();

            const string sql = @"
                SELECT s.name, s.start, s.end,
                       COALESCE(SUM(CASE WHEN e.kind IN ('TransferIn', 'MissionReward', 'Sale', 'Trade') THEN e.amount ELSE 0 END), 0) AS income,
                       COALESCE(SUM(CASE WHEN e.kind IN ('TransferOut', 'Purchase', 'Fine', 'Maintenance') THEN -e.amount ELSE 0 END), 0) AS spend,
                       COALESCE(SUM(CASE WHEN e.kind = 'Sale' THEN e.amount ELSE 0 END), 0) AS sales,
                       COALESCE(SUM(CASE WHEN e.kind = 'Trade' THEN e.amount ELSE 0 END), 0) AS trade,
                       COUNT(CASE WHEN e.kind = 'MedBed' THEN 1 END) AS deaths,
                       COUNT(CASE WHEN e.kind IN ('Mission', 'MissionDone') THEN 1 END) AS missions,
                       (SELECT e2.detail FROM events e2 WHERE e2.session = s.name AND e2.kind = 'Location' ORDER BY e2.time DESC LIMIT 1) AS last_loc,
                       GROUP_CONCAT(DISTINCT e.ship) AS ships,
                       COALESCE(s.play_time_seconds, 0) AS play_time_seconds,
                       COALESCE(s.menu_time_seconds, 0) AS menu_time_seconds,
                       s.crew
                FROM sessions s
                LEFT JOIN events e ON e.session = s.name
                GROUP BY s.name, s.start, s.end, s.play_time_seconds, s.menu_time_seconds, s.crew
                ORDER BY s.start DESC
                LIMIT 50;";

            using var cmd = db.CreateCommand();
            cmd.CommandText = sql;
            using var reader = cmd.ExecuteReader();

            int idx = 1;
            while (reader.Read())
            {
                string name = reader.GetString(0);
                string? startStr = reader.IsDBNull(1) ? null : reader.GetString(1);
                string? endStr = reader.IsDBNull(2) ? null : reader.GetString(2);
                long inc = reader.GetInt64(3);
                long spd = reader.GetInt64(4);
                long sal = reader.GetInt64(5);
                long trd = reader.GetInt64(6);
                int deaths = reader.GetInt32(7);
                int missions = reader.GetInt32(8);
                string lastLoc = reader.IsDBNull(9) ? "—" : reader.GetString(9);
                string? shipsRaw = reader.IsDBNull(10) ? null : reader.GetString(10);
                long playSec = reader.IsDBNull(11) ? 0 : reader.GetInt64(11);
                long menuSec = reader.IsDBNull(12) ? 0 : reader.GetInt64(12);
                string? crewRaw = reader.IsDBNull(13) ? null : reader.GetString(13);

                DateTime.TryParse(startStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var st);
                DateTime.TryParse(endStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var en);

                var dur = en > st ? (en - st) : TimeSpan.Zero;
                string durStr = dur.TotalHours >= 1
                    ? $"{(int)dur.TotalHours}h {dur.Minutes}m"
                    : $"{dur.Minutes}m";

                var playSpan = TimeSpan.FromSeconds(playSec);
                var menuSpan = TimeSpan.FromSeconds(menuSec);

                string playStr = playSpan.TotalHours >= 1
                    ? $"{(int)playSpan.TotalHours}h {playSpan.Minutes:D2}m"
                    : $"{playSpan.Minutes}m";

                string menuStr = menuSpan.TotalHours >= 1
                    ? $"{(int)menuSpan.TotalHours}h {menuSpan.Minutes:D2}m"
                    : $"{menuSpan.Minutes}m";

                var shipsList = !string.IsNullOrEmpty(shipsRaw)
                    ? shipsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
                    : new List<string>();

                var crewList = !string.IsNullOrEmpty(crewRaw)
                    ? crewRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
                    : new List<string>();

                long netVal = inc - spd;
                double effectiveHours = playSpan.TotalHours > 0.05 ? playSpan.TotalHours : dur.TotalHours;
                long netPerHour = effectiveHours > 0.05 ? (long)(netVal / effectiveHours) : 0;

                list.Add(new SessionSummaryDto
                {
                    Id = idx++,
                    Name = name,
                    StartTime = st != DateTime.MinValue ? st.ToLocalTime().ToString("dd.MM. HH:mm") : "—",
                    EndTime = en != DateTime.MinValue ? en.ToLocalTime().ToString("HH:mm") : "—",
                    Duration = durStr,
                    PlayTime = playStr,
                    MenuTime = menuStr,
                    PlayTimeSeconds = playSec,
                    MenuTimeSeconds = menuSec,
                    NetPerHour = netPerHour,
                    Income = inc,
                    Spend = spd,
                    Net = netVal,
                    Sales = sal,
                    Trade = trd,
                    Deaths = deaths,
                    Missions = missions,
                    Ships = shipsList,
                    Crew = crewList,
                    LastLocation = lastLoc,
                });
            }

            if (list.Count == 0 && !string.IsNullOrEmpty(_currentLogPath))
            {
                var scanned = SessionScanner.Scan(_currentLogPath);
                foreach (var s in scanned.Take(25))
                {
                    list.Add(new SessionSummaryDto
                    {
                        Id = idx++,
                        Name = Path.GetFileName(s.Path),
                        StartTime = s.Start.ToLocalTime().ToString("dd.MM. HH:mm"),
                        EndTime = "—",
                        Duration = "—",
                        Income = 0,
                        Spend = 0,
                        Net = 0,
                        Sales = 0,
                        Trade = 0,
                        Deaths = 0,
                        Missions = 0,
                        Ships = new List<string>(),
                        LastLocation = "—",
                    });
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.GetSessions", ex);
        }

        return list;
    }

    private static readonly Dictionary<string, HashSet<EventKind>?> Rc2FilterMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Alle"] = null,
        ["Geld"] = new() { EventKind.TransferIn, EventKind.TransferOut, EventKind.MissionReward,
                           EventKind.Purchase, EventKind.Sale, EventKind.Trade, EventKind.Offer, EventKind.Fine, EventKind.Maintenance },
        ["Aufträge"] = new() { EventKind.Mission, EventKind.MissionDone, EventKind.MissionTaken },
        ["Baupläne"] = new() { EventKind.Blueprint },
        ["Schiffe"] = new() { EventKind.Vehicle, EventKind.Quantum, EventKind.ShipLoss },
        ["Orte"] = new() { EventKind.Location, EventKind.Jurisdiction, EventKind.Hangar },
        ["Crew"] = new() { EventKind.Party, EventKind.Friend },
        ["Loot"] = new() { EventKind.Loot },
        ["Server"] = new() { EventKind.SessionChange },
        ["Sonst"] = new() { EventKind.MedBed, EventKind.Death, EventKind.Impound,
                            EventKind.Loadout, EventKind.Entitlement, EventKind.Inventory, EventKind.Gear, EventKind.Kill,
                            EventKind.Crime, EventKind.Refinery, EventKind.Injury, EventKind.Crash, EventKind.SessionChange },
    };

    private List<LogEventDto> GetEvents(string? sessionFilter, string? categoryFilter, string? searchQuery, int limit, int offset)
    {
        HashSet<EventKind>? allowedKinds = null;
        if (!string.IsNullOrWhiteSpace(categoryFilter) && !categoryFilter.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            if (Rc2FilterMap.TryGetValue(categoryFilter, out var k)) allowedKinds = k;
        }

        if (sessionFilter == "__live__" || (string.IsNullOrEmpty(sessionFilter) && _selectedSession == "__live__"))
        {
            lock (_liveEventsLock)
            {
                if (_liveEvents.Count == 0 && !string.IsNullOrEmpty(_currentLogPath) && File.Exists(_currentLogPath))
                {
                    CatchUpLiveEvents(_currentLogPath);
                }

                if (_liveEvents.Count == 0)
                {
                    try
                    {
                        Database.EnsureInitialized();
                        string target = _activeSessionName ?? "Game.log";
                        var dbEvents = Database.LoadRecentEvents(1000, target);
                        if (dbEvents.Count == 0 && target != "Game.log")
                        {
                            dbEvents = Database.LoadRecentEvents(1000, "Game.log");
                        }

                        foreach (var e in dbEvents.OrderBy(x => x.Time))
                        {
                            var dto = new LogEventDto
                            {
                                Id = Guid.NewGuid().ToString("N"),
                                Timestamp = e.Time.ToLocalTime().ToString("HH:mm:ss"),
                                Category = MapCategory(e.Kind),
                                Kind = e.Kind.ToString(),
                                KindText = e.KindText,
                                Icon = e.Icon,
                                Title = e.KindText,
                                Description = CleanEventDetail(e.Detail, e.Kind),
                                Amount = e.Amount != 0 ? e.Amount : null,
                                Ship = CleanEventShip(e.Ship, e.Kind),
                                RawText = e.Detail ?? "",
                            };

                            bool exists = _liveEvents.Any(x =>
                                x.Timestamp == dto.Timestamp &&
                                x.Kind == dto.Kind &&
                                x.Description == dto.Description &&
                                x.Amount == dto.Amount);

                            if (!exists)
                            {
                                _liveEvents.Insert(0, dto);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("PhotinoBridge.GetEvents.LiveFallback", ex);
                    }
                }

                var liveQuery = _liveEvents.AsEnumerable();
                if (allowedKinds != null)
                {
                    liveQuery = liveQuery.Where(e => Enum.TryParse<EventKind>(e.Kind, out var ek) && allowedKinds.Contains(ek));
                }
                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    liveQuery = liveQuery.Where(e =>
                        (e.Description != null && e.Description.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)) ||
                        (e.Ship != null && e.Ship.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)) ||
                        e.Title.Contains(searchQuery, StringComparison.OrdinalIgnoreCase));
                }
                return liveQuery.Skip(offset).Take(limit).ToList();
            }
        }

        Database.EnsureInitialized();
        var rawEvents = Database.LoadRecentEvents(2500, sessionFilter == "__all__" ? null : sessionFilter);
        var query = rawEvents.AsEnumerable();

        if (allowedKinds != null)
        {
            query = query.Where(e => allowedKinds.Contains(e.Kind));
        }

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            query = query.Where(e =>
                (e.Detail != null && e.Detail.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)) ||
                (e.Ship != null && e.Ship.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)) ||
                e.KindText.Contains(searchQuery, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .Reverse()
            .Skip(offset)
            .Take(limit)
            .Select(e => new LogEventDto
            {
                Id = Guid.NewGuid().ToString("N"),
                Timestamp = e.Time.ToLocalTime().ToString("HH:mm:ss"),
                Category = MapCategory(e.Kind),
                Kind = e.Kind.ToString(),
                KindText = e.KindText,
                Icon = e.Icon,
                Title = e.KindText,
                Description = CleanEventDetail(e.Detail, e.Kind),
                Amount = e.Amount != 0 ? e.Amount : null,
                Ship = CleanEventShip(e.Ship, e.Kind),
                RawText = e.Detail,
            })
            .ToList();
    }

    private FinanceOverviewDto GetFinanceOverview(string? scope = "all")
    {
        Database.EnsureInitialized();
        bool isCurrentScope = string.Equals(scope, "current", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(scope, "session", StringComparison.OrdinalIgnoreCase);

        List<LogEntry> financeEntries = new();
        Database.Agg agg;
        long totalTradeAuec = 0;

        if (isCurrentScope)
        {
            agg = new Database.Agg();
            string targetSession = _selectedSession;

            if (targetSession == "__live__")
            {
                if (!string.IsNullOrEmpty(_activeSessionName))
                {
                    var sessDb = Database.LoadRecentEvents(5000, _activeSessionName);
                    financeEntries.AddRange(sessDb.Where(e => e.Kind is EventKind.TransferIn or EventKind.TransferOut or
                                                               EventKind.MissionReward or EventKind.Purchase or
                                                               EventKind.Sale or EventKind.Trade or EventKind.Fine or EventKind.Maintenance));
                }

                lock (_liveEventsLock)
                {
                    foreach (var le in _liveEvents)
                    {
                        if (Enum.TryParse<EventKind>(le.Kind, out var ek) &&
                            (ek is EventKind.TransferIn or EventKind.TransferOut or EventKind.MissionReward or
                                   EventKind.Purchase or EventKind.Sale or EventKind.Trade or EventKind.Fine or EventKind.Maintenance))
                        {
                            DateTime dt = DateTime.Now;
                            if (DateTime.TryParse(le.Timestamp, out var parsedDt)) dt = parsedDt;

                            financeEntries.Add(new LogEntry
                            {
                                Time = dt,
                                Kind = ek,
                                Amount = le.Amount ?? 0,
                                Detail = le.Description ?? le.Title ?? "",
                                Ship = le.Ship
                            });
                        }
                    }
                }
            }
            else
            {
                var sessionRaw = Database.LoadRecentEvents(5000, targetSession);
                financeEntries = sessionRaw
                    .Where(e => e.Kind is EventKind.TransferIn or EventKind.TransferOut or EventKind.MissionReward or
                                         EventKind.Purchase or EventKind.Sale or EventKind.Trade or EventKind.Fine or EventKind.Maintenance)
                    .ToList();
            }

            foreach (var e in financeEntries)
            {
                switch (e.Kind)
                {
                    case EventKind.TransferIn: agg.In += e.Amount; break;
                    case EventKind.TransferOut: agg.Out += Math.Abs(e.Amount); break;
                    case EventKind.MissionReward: agg.Reward += e.Amount; break;
                    case EventKind.Purchase: agg.Purchases += Math.Abs(e.Amount); break;
                    case EventKind.Sale: agg.Sales += e.Amount; break;
                    case EventKind.Trade: agg.Trade += Math.Abs(e.Amount); break;
                }
            }
        }
        else
        {
            agg = Database.Aggregate(since: null, filterMoney: true, filterContracts: true, filterFleet: false);
            financeEntries = Database.AllFinanceEvents();
        }

        var sorted = financeEntries.OrderBy(x => x.Time).ToList();

        long runningInc = 0;
        long runningSpd = 0;
        long runningNet = 0;
        var timelinePts = new List<FinanceChartPointDto>();

        if (sorted.Count > 0)
        {
            timelinePts.Add(new FinanceChartPointDto
            {
                Time = sorted[0].Time.ToLocalTime().ToString("dd.MM. HH:mm"),
                Balance = 0,
                Income = 0,
                Spend = 0,
                Delta = 0,
                Label = "Start"
            });
        }

        foreach (var e in sorted)
        {
            if (e.Amount >= 0) runningInc += e.Amount;
            else runningSpd += Math.Abs(e.Amount);
            runningNet = runningInc - runningSpd;

            if (e.Kind == EventKind.Trade)
            {
                totalTradeAuec += Math.Abs(e.Amount);
            }

            timelinePts.Add(new FinanceChartPointDto
            {
                Time = e.Time.ToLocalTime().ToString("dd.MM. HH:mm"),
                Balance = runningNet,
                Income = runningInc,
                Spend = runningSpd,
                Delta = e.Amount,
                Label = $"{e.KindText}: {e.Detail}"
            });
        }

        var financeEvents = sorted.Take(150).Select(e => new LogEventDto
        {
            Id = Guid.NewGuid().ToString("N"),
            Timestamp = e.Time.ToLocalTime().ToString("dd.MM. HH:mm"),
            Category = MapCategory(e.Kind),
            Kind = e.Kind.ToString(),
            KindText = e.KindText,
            Icon = e.Icon,
            Title = e.KindText,
            Description = e.Detail ?? e.KindText,
            Amount = e.Amount,
            Ship = e.Ship,
        }).ToList();

        var cargoEvents = sorted.Where(e => e.Kind == EventKind.Trade).Take(100).Select(e => new LogEventDto
        {
            Id = Guid.NewGuid().ToString("N"),
            Timestamp = e.Time.ToLocalTime().ToString("dd.MM. HH:mm"),
            Category = "wallet",
            Kind = e.Kind.ToString(),
            KindText = e.KindText,
            Icon = e.Icon,
            Title = e.KindText,
            Description = e.Detail ?? e.KindText,
            Amount = e.Amount,
            Ship = e.Ship,
        }).ToList();

        var topMoney = sorted.Where(e => e.Amount < 0).OrderBy(e => e.Amount).Take(15).Select(e => new LogEventDto
        {
            Id = Guid.NewGuid().ToString("N"),
            Timestamp = e.Time.ToLocalTime().ToString("dd.MM. HH:mm"),
            Category = "wallet",
            Kind = e.Kind.ToString(),
            KindText = e.KindText,
            Icon = e.Icon,
            Title = e.KindText,
            Description = e.Detail ?? e.KindText,
            Amount = e.Amount,
            Ship = e.Ship,
        }).ToList();

        var topIncome = sorted.Where(e => e.Amount > 0).OrderByDescending(e => e.Amount).Take(15).Select(e => new LogEventDto
        {
            Id = Guid.NewGuid().ToString("N"),
            Timestamp = e.Time.ToLocalTime().ToString("dd.MM. HH:mm"),
            Category = "wallet",
            Kind = e.Kind.ToString(),
            KindText = e.KindText,
            Icon = e.Icon,
            Title = e.KindText,
            Description = e.Detail ?? e.KindText,
            Amount = e.Amount,
            Ship = e.Ship,
        }).ToList();

        long totInc = agg.In + agg.Reward + agg.Sales + agg.Trade;
        long totSpd = agg.Out + agg.Purchases;
        long totNet = totInc - totSpd;
        double profitMargin = totInc > 0 ? (double)totNet / totInc * 100.0 : 0.0;

        return new FinanceOverviewDto
        {
            Scope = isCurrentScope ? "current" : "all",
            TotalIncome = totInc,
            TotalSpend = totSpd,
            TotalNet = totNet,
            LiveBalance = Settings.Load().Balance > 0 ? Settings.Load().Balance : totNet,
            TotalCargoAuec = totalTradeAuec,
            TotalCargoScu = 0,
            ProfitMargin = Math.Round(profitMargin, 1),
            Sales = agg.Sales,
            Trade = agg.Trade,
            MissionsReward = agg.Reward,
            Purchases = agg.Purchases,
            TransferIn = agg.In,
            TransferOut = agg.Out,
            Ledger = financeEvents,
            Cargo = cargoEvents,
            TopExpenses = topMoney,
            TopIncome = topIncome,
            TimelinePoints = timelinePts,
        };
    }

    private object GetWarehouseData(string? locationFilter, string? categoryFilter, string? search)
    {
        Database.EnsureInitialized();
        var locationsRaw = Database.GetWarehouseLocationsSummary();
        var itemsRaw = Database.GetWarehouseItems(locationFilter, categoryFilter, search);

        var locations = locationsRaw.Select(l => new WarehouseLocationDto
        {
            LocationName = l.LocationName,
            LocationCode = l.LocationCode,
            System = l.System,
            ParentBody = l.ParentBody,
            TotalItems = l.TotalItems,
            UniqueItemTypes = l.UniqueItemTypes,
            Icon = l.Icon,
        }).ToList();

        var items = itemsRaw.Select(i => new WarehouseItemDto
        {
            Location = i.Location,
            LocationCode = i.LocationCode,
            System = i.System,
            ParentBody = i.ParentBody,
            ItemClass = i.ItemClass,
            ItemName = i.ItemName,
            Category = i.Category,
            Quantity = i.Quantity,
            LastUpdated = i.FormattedDate,
            Icon = i.Icon,
            LocationDisplay = i.LocationDisplay,
        }).ToList();

        return new
        {
            locations,
            items,
        };
    }

    private FleetResponseDto GetFleetResponse()
    {
        Database.EnsureInitialized();
        var stats = Database.GetFleetStats();
        var customData = Database.GetAllFleetCustomData();

        // 1. Grouping by canonical ship name from catalog (nur echte Schiffe)
        var groupedStats = stats
            .Where(s => FleetCatalog.IsValidShipName(s.Ship))
            .GroupBy(s =>
            {
                var cat = FleetCatalog.Lookup(s.Ship);
                return cat.NormalizedName != "Unbekannt" ? cat.NormalizedName : s.Ship;
            })
            .Where(g => FleetCatalog.IsValidShipName(g.Key))
            .Select(g => new Database.DbShipStat(
                Ship: g.Key,
                FlightCount: g.Sum(x => x.FlightCount),
                QtCount: g.Sum(x => x.QtCount),
                LossCount: g.Sum(x => x.LossCount),
                LastTime: g.Max(x => x.LastTime)
            )).ToList();

        var ships = new List<FleetShipDto>();

        foreach (var stat in groupedStats)
        {
            var cat = FleetCatalog.Lookup(stat.Ship);
            var canonicalName = cat.NormalizedName != "Unbekannt" ? cat.NormalizedName : stat.Ship;

            bool isCurrent = !string.IsNullOrEmpty(_currentShip) &&
                (_currentShip.Equals(canonicalName, StringComparison.OrdinalIgnoreCase) ||
                 _currentShip.Equals(stat.Ship, StringComparison.OrdinalIgnoreCase) ||
                 _currentShip.Contains(canonicalName, StringComparison.OrdinalIgnoreCase) ||
                 canonicalName.Contains(_currentShip, StringComparison.OrdinalIgnoreCase));

            customData.TryGetValue(canonicalName, out var cd);
            if (cd == null) customData.TryGetValue(stat.Ship, out cd);

            var (comps, liv, compsTs) = ResolveShipComponents(canonicalName, cd);
            var ocrGuns = comps
                .Where(c => c != null && !string.IsNullOrWhiteSpace(c.ComponentName) && string.Equals(c.SlotType, "Weapon", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.ComponentName)
                .ToList();

            var shortName = canonicalName.Split('·')[0].Trim();
            var wikiVeh = Database.GetCachedWikiVehicle(canonicalName) 
                       ?? Database.GetCachedWikiVehicle(shortName)
                       ?? Database.GetCachedWikiVehicle(stat.Ship);
            var imgUrl = WikiImageCache.ResolveBestImage(wikiVeh?.ImageUrl, wikiVeh?.ThumbnailUrl);
            if (wikiVeh == null)
            {
                WikiApiClient.PrefetchVehicle(shortName);
            }

            var shipDto = new FleetShipDto
            {
                Name = canonicalName,
                RawCode = stat.Ship,
                Manufacturer = cat.Manufacturer,
                ManufacturerBadge = cat.ManufacturerBadge,
                ManufacturerColor = cat.ManufacturerColor,
                Role = cat.Role,
                EstimatedValueAuec = cat.EstimatedValueAuec,
                FlightCount = stat.FlightCount,
                QuantumJumps = stat.QtCount,
                LossCount = stat.LossCount,
                LastFlown = stat.LastTime.HasValue ? stat.LastTime.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm") : "—",
                IsCurrent = isCurrent,
                PipsResult = ocrGuns.Count > 0 ? PipsAnalyzer.EvaluateGuns(ocrGuns) : PipsAnalyzer.EvaluateShip(canonicalName),
                Livery = liv,
                ComponentsUpdatedAt = compsTs,
                Components = comps,
                ImageUrl = imgUrl,
                ThumbnailUrl = wikiVeh?.ThumbnailUrl,
            };

            if (cd != null)
            {
                shipDto.IsInHangar = cd.InHangar || cd.IsPledge || cd.Acquisition == "Pledge Store" || cd.Acquisition == "In-Game (aUEC)";
                shipDto.IsPledgeBought = cd.IsPledge || cd.Acquisition == "Pledge Store";
                shipDto.PledgeValueUsd = cd.PledgeUsd > 0 ? cd.PledgeUsd : cat.PledgeValueUsd;
                shipDto.AcquisitionType = !string.IsNullOrWhiteSpace(cd.Acquisition) ? cd.Acquisition : (shipDto.IsInHangar ? "Pledge Store" : "Geliehen / Free Fly");
                if (shipDto.AcquisitionType == "In-Game (aUEC)")
                {
                    shipDto.InsuranceType = "Standard In-Game";
                }
                else if (shipDto.AcquisitionType == "Miete (Rental)")
                {
                    shipDto.InsuranceType = "Miet-Versicherung";
                }
                else if (shipDto.AcquisitionType == "Geliehen / Free Fly")
                {
                    shipDto.InsuranceType = "—";
                }
                else
                {
                    shipDto.InsuranceType = (!string.IsNullOrWhiteSpace(cd.Insurance) && !cd.Insurance.Contains("Standard") && !cd.Insurance.Contains("Miet") && cd.Insurance != "—")
                        ? cd.Insurance
                        : cat.DefaultInsurance;
                }
                shipDto.CustomNotes = cd.Notes ?? "";
            }
            else
            {
                shipDto.IsInHangar = false;
                shipDto.IsPledgeBought = false;
                shipDto.PledgeValueUsd = cat.PledgeValueUsd;
                shipDto.InsuranceType = "—";
                shipDto.AcquisitionType = "Geliehen / Free Fly";
                shipDto.CustomNotes = "";
            }

            ships.Add(shipDto);
        }

        // Add manually added ships in customData that haven't been flown yet
        foreach (var (shipName, cd) in customData)
        {
            if (!FleetCatalog.IsValidShipName(shipName)) continue;
            var cat = FleetCatalog.Lookup(shipName);
            var canonicalName = cat.NormalizedName != "Unbekannt" ? cat.NormalizedName : shipName;

            bool shouldBeInHangar = cd.InHangar || cd.IsPledge || cd.Acquisition == "Pledge Store" || cd.Acquisition == "In-Game (aUEC)";
            if (shouldBeInHangar && !ships.Any(f => f.Name.Equals(canonicalName, StringComparison.OrdinalIgnoreCase)))
            {
                bool isCurrent = !string.IsNullOrEmpty(_currentShip) &&
                    (_currentShip.Equals(canonicalName, StringComparison.OrdinalIgnoreCase) ||
                     _currentShip.Equals(shipName, StringComparison.OrdinalIgnoreCase));

                var (comps, liv, compsTs) = ResolveShipComponents(canonicalName, cd);
                var ocrGuns = comps
                    .Where(c => c != null && !string.IsNullOrWhiteSpace(c.ComponentName) && string.Equals(c.SlotType, "Weapon", StringComparison.OrdinalIgnoreCase))
                    .Select(c => c.ComponentName)
                    .ToList();

                var shortName = canonicalName.Split('·')[0].Trim();
                var wikiVeh = Database.GetCachedWikiVehicle(canonicalName) 
                           ?? Database.GetCachedWikiVehicle(shortName)
                           ?? Database.GetCachedWikiVehicle(shipName);
                var imgUrl = WikiImageCache.ResolveBestImage(wikiVeh?.ImageUrl, wikiVeh?.ThumbnailUrl);
                if (wikiVeh == null)
                {
                    WikiApiClient.PrefetchVehicle(shortName);
                }

                var acqType = !string.IsNullOrWhiteSpace(cd.Acquisition) ? cd.Acquisition : "Pledge Store";
                string insType;
                if (acqType == "In-Game (aUEC)")
                {
                    insType = "Standard In-Game";
                }
                else if (acqType == "Miete (Rental)")
                {
                    insType = "Miet-Versicherung";
                }
                else if (acqType == "Geliehen / Free Fly")
                {
                    insType = "—";
                }
                else
                {
                    insType = (!string.IsNullOrWhiteSpace(cd.Insurance) && !cd.Insurance.Contains("Standard") && !cd.Insurance.Contains("Miet") && cd.Insurance != "—")
                        ? cd.Insurance
                        : cat.DefaultInsurance;
                }

                ships.Add(new FleetShipDto
                {
                    Name = canonicalName,
                    RawCode = canonicalName,
                    Manufacturer = cat.Manufacturer,
                    ManufacturerBadge = cat.ManufacturerBadge,
                    ManufacturerColor = cat.ManufacturerColor,
                    Role = cat.Role,
                    EstimatedValueAuec = cat.EstimatedValueAuec,
                    FlightCount = 0,
                    QuantumJumps = 0,
                    LossCount = 0,
                    LastFlown = "—",
                    IsCurrent = isCurrent,
                    IsInHangar = true,
                    IsPledgeBought = cd.IsPledge || acqType == "Pledge Store",
                    PledgeValueUsd = cd.PledgeUsd > 0 ? cd.PledgeUsd : cat.PledgeValueUsd,
                    InsuranceType = insType,
                    AcquisitionType = acqType,
                    CustomNotes = cd.Notes ?? "",
                    PipsResult = ocrGuns.Count > 0 ? PipsAnalyzer.EvaluateGuns(ocrGuns) : PipsAnalyzer.EvaluateShip(canonicalName),
                    Livery = liv,
                    ComponentsUpdatedAt = compsTs,
                    Components = comps,
                    ImageUrl = imgUrl,
                    ThumbnailUrl = wikiVeh?.ThumbnailUrl,
                });
            }
        }

        // Full catalog for "+ Schiff hinzufügen"
        var catalog = FleetCatalog.AllShips
            .OrderBy(s => s.NormalizedName)
            .Select(s =>
            {
                var (catComps, _, _) = ResolveShipComponents(s.NormalizedName, null);
                var shortCatName = s.NormalizedName.Split('·')[0].Trim();
                var catWiki = Database.GetCachedWikiVehicle(s.NormalizedName) ?? Database.GetCachedWikiVehicle(shortCatName);
                var catImg = !string.IsNullOrEmpty(catWiki?.ThumbnailUrl) ? catWiki.ThumbnailUrl : catWiki?.ImageUrl;
                return new CatalogShipDto
                {
                    Name = s.NormalizedName,
                    Manufacturer = s.Manufacturer,
                    Role = s.Role,
                    ValueAuec = s.EstimatedValueAuec,
                    PledgeUsd = s.PledgeValueUsd,
                    DefaultInsurance = s.DefaultInsurance,
                    PipsResult = PipsAnalyzer.EvaluateShip(s.NormalizedName),
                    Components = catComps,
                    ImageUrl = catImg,
                    ThumbnailUrl = catWiki?.ThumbnailUrl,
                };
            }).ToList();

        var hangarShips = ships.Where(s => s.IsInHangar).ToList();

        return new FleetResponseDto
        {
            Ships = ships.OrderByDescending(s => s.IsCurrent).ThenByDescending(s => s.IsInHangar).ThenByDescending(s => s.FlightCount).ToList(),
            Catalog = catalog,
            TotalFleetValueAuec = hangarShips.Sum(s => s.EstimatedValueAuec),
            TotalFleetPledgeUsd = hangarShips.Where(s => s.IsPledgeBought).Sum(s => s.PledgeValueUsd),
            TotalFlights = ships.Sum(s => s.FlightCount),
            TotalQuantumJumps = ships.Sum(s => s.QuantumJumps),
            HangarCount = hangarShips.Count,
            FlownCount = ships.Count,
            AsopTotalVehicles = _parser.AsopFleetTotal,
            AsopEntitledVehicles = _parser.AsopFleetEntitled,
        };
    }

    private static (List<ScannedShipComponent> components, string? livery, string? updatedAt) ResolveShipComponents(string shipName, Database.DbFleetCustomData? cd)
    {
        string? livery = cd?.Livery;
        string? updatedAt = cd?.ComponentsUpdatedAt;

        // 1. Priorität: OCR-gescannte Komponenten aus dem VLM Screenshot
        if (!string.IsNullOrWhiteSpace(cd?.ComponentsJson))
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<List<ScannedShipComponent>>(cd.ComponentsJson, JsonOpts);
                if (parsed != null && parsed.Count > 0)
                {
                    var valid = parsed.Where(c => c != null && (!string.IsNullOrWhiteSpace(c.SlotType) || !string.IsNullOrWhiteSpace(c.ComponentName))).ToList();
                    if (valid.Count > 0)
                    {
                        return (valid, livery, updatedAt);
                    }
                }
            }
            catch { }
        }

        // 2. Standardkomponenten aus PipsAnalyzer StockShipWeapons und PadSize
        var fallbackList = new List<ScannedShipComponent>();
        var clean = Ships.NormalizeModelName(shipName);
        var weapons = PipsAnalyzer.GetStockWeaponsForShip(clean);
        if (weapons != null && weapons.Count > 0)
        {
            for (int i = 0; i < weapons.Count; i++)
            {
                fallbackList.Add(new ScannedShipComponent("Weapon", $"Pilotengeschütz {i + 1}", weapons[i]));
            }
        }

        var pad = CargoConstraints.FindShip(clean)?.PadSize ?? "S1";
        string defaultQd = pad switch
        {
            "XS" or "S1" or "Small" => "Atlas",
            "M" or "S2" or "Medium" => "Crossfield",
            "L" or "S3" or "Large" or "Capital" => "TS-2",
            _ => "Atlas"
        };
        fallbackList.Add(new ScannedShipComponent("QuantumDrive", "Quantum Drive", defaultQd));

        return (fallbackList, livery, updatedAt);
    }

    private async Task<ShipComparisonDataDto> GetShipComparisonDataAsync(string? shipAName, string? shipBName)
    {
        var result = new ShipComparisonDataDto();
        if (!string.IsNullOrWhiteSpace(shipAName))
        {
            result.ShipA = await BuildShipComparisonSideAsync(shipAName);
        }
        if (!string.IsNullOrWhiteSpace(shipBName))
        {
            result.ShipB = await BuildShipComparisonSideAsync(shipBName);
        }
        return result;
    }

    private async Task<ShipComparisonSideDto> BuildShipComparisonSideAsync(string rawShipName)
    {
        var cat = FleetCatalog.Lookup(rawShipName);
        var canonicalName = cat.NormalizedName != "Unbekannt" ? cat.NormalizedName : rawShipName;
        var cargo = CargoConstraints.FindShip(canonicalName) ?? CargoConstraints.FindShip(rawShipName);
        var wiki = await WikiApiClient.LookupAsync(canonicalName, enrichBase64Image: false)
                ?? await WikiApiClient.LookupAsync(rawShipName, enrichBase64Image: false);

        var stats = Database.GetFleetStats();
        var stat = stats.FirstOrDefault(s => s.Ship.Equals(canonicalName, StringComparison.OrdinalIgnoreCase) || s.Ship.Equals(rawShipName, StringComparison.OrdinalIgnoreCase));

        var customData = Database.GetAllFleetCustomData();
        customData.TryGetValue(canonicalName, out var cd);
        if (cd == null && !string.Equals(canonicalName, rawShipName, StringComparison.OrdinalIgnoreCase))
        {
            customData.TryGetValue(rawShipName, out cd);
        }

        var pips = PipsAnalyzer.EvaluateShip(canonicalName);

        var side = new ShipComparisonSideDto
        {
            Name = canonicalName,
            Manufacturer = !string.IsNullOrEmpty(cat.Manufacturer) ? cat.Manufacturer : (wiki?.Manufacturer ?? "Unbekannt"),
            ManufacturerBadge = cat.ManufacturerBadge,
            ManufacturerColor = cat.ManufacturerColor,
            Role = !string.IsNullOrEmpty(cat.Role) ? cat.Role : (wiki?.Role ?? "Multi-Role"),
            PledgeValueUsd = cd?.PledgeUsd > 0 ? cd.PledgeUsd : (cat.PledgeValueUsd > 0 ? cat.PledgeValueUsd : 0),
            EstimatedValueAuec = cat.EstimatedValueAuec,
            DefaultInsurance = !string.IsNullOrEmpty(cd?.Insurance) ? cd.Insurance : cat.DefaultInsurance,
            IsInHangar = cd?.InHangar ?? false,
            AcquisitionType = cd?.Acquisition ?? "Geliehen / Free Fly",

            PadSize = cargo?.PadSize ?? (wiki?.Size ?? "—"),
            TotalScu = cargo?.TotalScu ?? (int)Math.Round(wiki?.CargoScu ?? 0),
            MaxContainerScu = cargo?.MaxContainerScu ?? 0,
            CargoAccessType = cargo?.CargoAccessType ?? "—",
            CanLandPlanetside = cargo?.CanLandPlanetside ?? true,
            RequiresDockingCollar = cargo?.RequiresDockingCollar ?? false,

            Length = wiki?.Length,
            Beam = wiki?.Beam,
            Height = wiki?.Height,
            Mass = wiki?.Mass,
            CrewMin = wiki?.CrewMin,
            CrewMax = wiki?.CrewMax,
            QuantumFuel = wiki?.QuantumFuel,
            ImageUrl = !string.IsNullOrEmpty(wiki?.ThumbnailUrl) ? wiki.ThumbnailUrl : wiki?.ImageUrl,

            FlightCount = stat?.FlightCount ?? 0,
            QuantumJumps = stat?.QtCount ?? 0,
            LossCount = stat?.LossCount ?? 0,
            LastFlown = stat?.LastTime.HasValue == true ? stat.LastTime.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm") : "—",

            PipsResult = pips,
            StoreLocations = wiki?.StoreLocations ?? new List<WikiStoreLocationDto>()
        };

        return side;
    }

    private List<FleetStatDto> GetFleetData()
    {
        Database.EnsureInitialized();
        var stats = Database.GetFleetStats();
        return stats.Select(s => new FleetStatDto
        {
            ShipName = s.Ship,
            Flights = s.FlightCount,
            QuantumJumps = s.QtCount,
            Losses = s.LossCount,
            LastUsed = s.LastTime.HasValue ? s.LastTime.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm") : "—",
        }).ToList();
    }

    private object GetMissionsData()
    {
        Database.EnsureInitialized();
        var catalog = MissionCatalog.AllMissions.Take(1500).Select(m => new MissionItemDto
        {
            Id = m.Id,
            Title = m.Title,
            Contractor = m.Contractor,
            Faction = m.Faction,
            MissionType = m.MissionType,
            BaseReward = m.BaseReward,
            ReputationGain = m.ReputationGain,
            IsIllegal = m.IsIllegal,
            StarSystems = m.StarSystems,
            Blueprints = m.Blueprints,
            Description = m.Description,
        }).ToList();

        var activeContracts = new List<MissionItemDto>();

        // 1. Live-Verträge aus dem LogParser (Game.log) mit Status InProgress
        foreach (var c in _parser.ContractsList.Where(c => c.Outcome == ContractOutcome.InProgress))
        {
            var rawTitle = !string.IsNullOrWhiteSpace(c.Title) ? c.Title : "Aktiver Auftrag";
            var displayTitle = Regex.Replace(rawTitle, @"^\b(?:Ich brauche|Need|Bringe|Bring)\s+\d+\s*/\s*\d+\s*(?:of\s+)?(?:SCU\s+)?", "", RegexOptions.IgnoreCase).Trim(' ', ':');
            displayTitle = Regex.Replace(displayTitle, @"\b\d+\s*/\s*\d+\s*(?:of\s+)?(?:SCU\s+)?", "", RegexOptions.IgnoreCase).Trim(' ', ':');
            if (string.IsNullOrWhiteSpace(displayTitle)) displayTitle = rawTitle;

            var cat = MissionCatalog.Lookup(displayTitle) ?? MissionCatalog.FuzzyLookup(displayTitle) ??
                      MissionCatalog.Lookup(c.Title) ?? MissionCatalog.FuzzyLookup(c.Title);

            var rawIssuer = !string.IsNullOrWhiteSpace(c.Issuer) ? c.Issuer : "";
            if (rawIssuer.Equals("TheCollector", StringComparison.OrdinalIgnoreCase) ||
                rawIssuer.Equals("Civilian.Collector", StringComparison.OrdinalIgnoreCase) ||
                rawIssuer.Equals("Collector", StringComparison.OrdinalIgnoreCase) ||
                displayTitle.Contains("Wikelo", StringComparison.OrdinalIgnoreCase) ||
                displayTitle.Contains("Sehr hungrig", StringComparison.OrdinalIgnoreCase) ||
                rawTitle.Contains("Wikelo", StringComparison.OrdinalIgnoreCase) ||
                rawTitle.Contains("Sehr hungrig", StringComparison.OrdinalIgnoreCase) ||
                rawTitle.Contains("TheCollector", StringComparison.OrdinalIgnoreCase))
            {
                rawIssuer = "Wikelo";
            }

            var issuer = !string.IsNullOrWhiteSpace(rawIssuer) && rawIssuer != "Unbekannt" && rawIssuer != "Civilian" && rawIssuer != "Star Citizen Auftragsmanager"
                ? rawIssuer
                : (cat?.Contractor ?? "Star Citizen Auftragsmanager");
            if (issuer.Equals("TheCollector", StringComparison.OrdinalIgnoreCase) || issuer.Equals("Collector", StringComparison.OrdinalIgnoreCase))
                issuer = "Wikelo";

            var faction = !string.IsNullOrWhiteSpace(cat?.Faction) && cat.Faction != "Civilian"
                ? cat.Faction
                : (issuer == "Wikelo" ? "Wikelo Emporium" : issuer);

            var mType = !string.IsNullOrWhiteSpace(c.Type) && c.Type != "Auftrag" && c.Type != "Person/Bergung"
                ? c.Type
                : (cat?.MissionType ?? (issuer == "Wikelo" ? "Beschaffung" : "Auftrag"));
            if (issuer == "Wikelo" && (mType == "Person/Bergung" || mType == "Auftrag"))
                mType = "Beschaffung";

            var sys = !string.IsNullOrWhiteSpace(c.System) && c.System != "k.A." && c.System != "Stanton"
                ? c.System
                : (cat?.StarSystems ?? (!string.IsNullOrWhiteSpace(c.System) ? c.System : "Stanton"));
            var reward = (int)c.Reward > 0 ? (int)c.Reward : (cat?.BaseReward ?? 0);

            activeContracts.Add(new MissionItemDto
            {
                Id = !string.IsNullOrWhiteSpace(c.MissionId) ? c.MissionId : Guid.NewGuid().ToString("N"),
                Title = cat?.Title ?? displayTitle,
                Contractor = issuer,
                Faction = faction,
                MissionType = mType,
                BaseReward = reward,
                IsActive = true,
                Description = $"{mType} • {c.Difficulty} • System: {sys}",
                StarSystems = sys,
                Blueprints = cat?.Blueprints ?? Array.Empty<string>(),
                Time = c.AcceptedAt.ToLocalTime().ToString("dd.MM. HH:mm"),
                StepsDone = c.StepsDone,
                StepsTotal = Math.Max(1, c.StepsTotal),
                ProgressText = c.StepsText
            });
        }

        // 2. OCR-gescannte Verträge aus SQLite
        foreach (var c in Database.GetActiveContracts())
        {
            var rawTitle = !string.IsNullOrWhiteSpace(c.Title) ? c.Title : "Aktiver Auftrag";
            // Reine Ziel-/Fortschritts-Fragmente überspringen
            if (Regex.IsMatch(rawTitle, @"^\b(?:Ich brauche|Need|Bringe|Bring)\s+\d+\s*/\s*\d+", RegexOptions.IgnoreCase))
                continue;

            var displayTitle = Regex.Replace(rawTitle, @"\b\d+\s*/\s*\d+\s*(?:of\s+)?(?:SCU\s+)?", "", RegexOptions.IgnoreCase).Trim(' ', ':');
            if (string.IsNullOrWhiteSpace(displayTitle)) displayTitle = rawTitle;

            if (!activeContracts.Any(a => string.Equals(a.Title, displayTitle, StringComparison.OrdinalIgnoreCase) || string.Equals(a.Title, c.Title, StringComparison.OrdinalIgnoreCase)))
            {
                var cat = MissionCatalog.Lookup(displayTitle) ?? MissionCatalog.FuzzyLookup(displayTitle) ??
                          MissionCatalog.Lookup(c.Title) ?? MissionCatalog.FuzzyLookup(c.Title);

                var rawIssuer = !string.IsNullOrWhiteSpace(c.ContractedBy) ? c.ContractedBy : "";
                if (rawIssuer.Equals("TheCollector", StringComparison.OrdinalIgnoreCase) ||
                    rawIssuer.Equals("Civilian.Collector", StringComparison.OrdinalIgnoreCase) ||
                    rawIssuer.Equals("Collector", StringComparison.OrdinalIgnoreCase) ||
                    displayTitle.Contains("Wikelo", StringComparison.OrdinalIgnoreCase) ||
                    displayTitle.Contains("Sehr hungrig", StringComparison.OrdinalIgnoreCase))
                {
                    rawIssuer = "Wikelo";
                }

                var issuer = !string.IsNullOrWhiteSpace(rawIssuer) && rawIssuer != "Civilian"
                    ? rawIssuer
                    : (cat?.Contractor ?? "Star Citizen Auftragsmanager");
                if (issuer.Equals("TheCollector", StringComparison.OrdinalIgnoreCase))
                    issuer = "Wikelo";

                var faction = !string.IsNullOrWhiteSpace(cat?.Faction) && cat.Faction != "Civilian"
                    ? cat.Faction
                    : (issuer == "Wikelo" ? "Wikelo Emporium" : issuer);

                var mType = cat?.MissionType ?? (issuer == "Wikelo" ? "Beschaffung" : "Auftrag");
                if (issuer == "Wikelo" && (mType == "Person/Bergung" || mType == "Auftrag"))
                    mType = "Beschaffung";

                var reward = c.Reward > 0 ? c.Reward : (cat?.BaseReward ?? 0);

                activeContracts.Add(new MissionItemDto
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Title = cat?.Title ?? displayTitle,
                    Contractor = issuer,
                    Faction = faction,
                    MissionType = mType,
                    BaseReward = reward,
                    IsActive = true,
                    Description = !string.IsNullOrWhiteSpace(c.DisplayText) ? c.DisplayText : (cat?.Description ?? $"{mType} • System: {cat?.StarSystems ?? "Stanton"}"),
                    StarSystems = cat?.StarSystems ?? "Stanton",
                    Blueprints = cat?.Blueprints ?? Array.Empty<string>(),
                    Time = c.ScannedAt.ToLocalTime().ToString("dd.MM. HH:mm"),
                });
            }
        }

        int totalCompleted = Database.GetCompletedMissionsCount();
        var rawHistory = Database.AllMissionHistoryEvents(limit: 1000);

        var history = rawHistory.Select(e =>
        {
            var rawDetail = e.Detail ?? e.KindText;
            var cleanTitle = rawDetail;
            string contractor = "Star Citizen Auftragsmanager";
            string missionType = "Auftrag";

            // Präfixe wie "Contract Complete: ", "Auftrag abgeschlossen: " bereinigen
            if (cleanTitle.StartsWith("Contract Complete: ", StringComparison.OrdinalIgnoreCase))
                cleanTitle = cleanTitle.Substring("Contract Complete: ".Length).Trim();
            else if (cleanTitle.StartsWith("Auftrag abgeschlossen: ", StringComparison.OrdinalIgnoreCase))
                cleanTitle = cleanTitle.Substring("Auftrag abgeschlossen: ".Length).Trim();

            if (cleanTitle.Contains(':'))
            {
                var parts = cleanTitle.Split(':', 2);
                if (!string.IsNullOrWhiteSpace(parts[0]))
                {
                    contractor = parts[0].Trim();
                    cleanTitle = parts[1].Trim();
                }
            }
            else if (cleanTitle.Contains(" · "))
            {
                var parts = cleanTitle.Split(" · ");
                if (parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[0]))
                {
                    contractor = parts[0].Trim();
                }
            }

            // Typ ableiten
            var low = cleanTitle.ToLowerInvariant();
            if (low.Contains("salvage") || low.Contains("bergung") || low.Contains("claim")) missionType = "Bergung & Salvage";
            else if (low.Contains("deliver") || low.Contains("lieferung") || low.Contains("supply") || low.Contains("materials") || low.Contains("cargo")) missionType = "Fracht & Transport";
            else if (low.Contains("bounty") || low.Contains("eliminate") || low.Contains("kopfgeld") || low.Contains("neutralis")) missionType = "Kopfgeldjagd";
            else if (low.Contains("retrieval") || low.Contains("recover")) missionType = "Bergung";
            else if (low.Contains("refuel") || low.Contains("betankung")) missionType = "Service & Wartung";

            var cat = MissionCatalog.Lookup(cleanTitle) ?? MissionCatalog.FuzzyLookup(cleanTitle);
            string faction = contractor;
            if (cat != null)
            {
                if (contractor == "Star Citizen Auftragsmanager" && !string.IsNullOrWhiteSpace(cat.Contractor))
                    contractor = cat.Contractor;
                faction = !string.IsNullOrWhiteSpace(cat.Faction) ? cat.Faction : contractor;
                if (missionType == "Auftrag" && !string.IsNullOrWhiteSpace(cat.MissionType))
                    missionType = cat.MissionType;
            }

            var rewardAmt = (int)e.Amount > 0 ? (int)e.Amount : (cat?.BaseReward ?? 0);
            var sys = cat?.StarSystems ?? "Stanton";

            return new MissionItemDto
            {
                Id = Guid.NewGuid().ToString("N"),
                Title = cat?.Title ?? cleanTitle,
                Contractor = contractor,
                Faction = faction,
                MissionType = missionType,
                BaseReward = rewardAmt,
                IsCompleted = true,
                StarSystems = sys,
                Blueprints = cat?.Blueprints ?? Array.Empty<string>(),
                Description = e.Amount > 0 ? $"Erfolgreich abgeschlossen • Belohnung: +{e.Amount:N0} aUEC" : (cat?.Description ?? "Auftrag erfolgreich abgeschlossen"),
                Time = e.Time.ToLocalTime().ToString("dd.MM. HH:mm"),
            };
        }).ToList();

        var campaigns = CampaignCatalog.GetCampaignProgress(_parser.ContractsList);

        return new
        {
            active = activeContracts,
            history,
            catalog,
            campaigns,
            totalCompleted = Math.Max(totalCompleted, history.Count)
        };
    }

    private List<HaulingJobItem> GetActiveHaulingJobsFromContracts()
    {
        var list = new List<HaulingJobItem>();
        try
        {
            var activeContracts = _parser.ContractsList.Where(c => c.Outcome == ContractOutcome.InProgress).ToList();

            foreach (var c in activeContracts)
            {
                bool isHauling = c.Type.Contains("Fracht", StringComparison.OrdinalIgnoreCase) ||
                                 c.Type.Contains("Transport", StringComparison.OrdinalIgnoreCase) ||
                                 c.Type.Contains("Lieferung", StringComparison.OrdinalIgnoreCase) ||
                                 c.Title.Contains("Haul", StringComparison.OrdinalIgnoreCase) ||
                                 c.Title.Contains("Cargo", StringComparison.OrdinalIgnoreCase) ||
                                 c.Title.Contains("Delivery", StringComparison.OrdinalIgnoreCase) ||
                                 c.Title.Contains("Fracht", StringComparison.OrdinalIgnoreCase) ||
                                 c.Title.Contains("Covalex", StringComparison.OrdinalIgnoreCase) ||
                                 c.Title.Contains("Red Wind", StringComparison.OrdinalIgnoreCase);

                if (isHauling || activeContracts.Count <= 5)
                {
                    int scu = 16;
                    var matchScu = Regex.Match(c.Title, @"(\d+)\s*SCU", RegexOptions.IgnoreCase);
                    if (matchScu.Success && int.TryParse(matchScu.Groups[1].Value, out int parsedScu))
                    {
                        scu = Math.Max(1, parsedScu);
                    }

                    string pickup = "Everus Harbor (Hurston)";
                    string delivery = "Lorville Teasa (Hurston)";

                    if (c.System.Contains("Crusader", StringComparison.OrdinalIgnoreCase))
                    {
                        pickup = "Seraphim Station (Crusader)";
                        delivery = "Orison Cloudview (Crusader)";
                    }
                    else if (c.System.Contains("ArcCorp", StringComparison.OrdinalIgnoreCase))
                    {
                        pickup = "Baijini Point (ArcCorp)";
                        delivery = "Area18 (ArcCorp)";
                    }
                    else if (c.System.Contains("microTech", StringComparison.OrdinalIgnoreCase))
                    {
                        pickup = "Port Tressler (microTech)";
                        delivery = "New Babbage (microTech)";
                    }

                    list.Add(new HaulingJobItem
                    {
                        Id = !string.IsNullOrWhiteSpace(c.MissionId) ? c.MissionId : Guid.NewGuid().ToString("N"),
                        Title = c.Title,
                        PickupLocation = pickup,
                        DeliveryLocation = delivery,
                        Scu = scu,
                        Commodity = "Allgemeine Fracht",
                        RewardAuec = c.Reward > 0 ? c.Reward : 35000,
                        Contractor = !string.IsNullOrWhiteSpace(c.Issuer) && c.Issuer != "Unbekannt" ? c.Issuer : "Covalex / Red Wind",
                        IsEnabled = true
                    });
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("GetActiveHaulingJobsFromContracts", ex);
        }

        if (list.Count == 0)
        {
            return HaulingChainer.GetPresetJobs("hurston_express");
        }

        return list;
    }

    private List<FactionReputationDto> GetReputationData()
    {
        Database.EnsureInitialized();
        var list = ReputationCatalog.CreateFreshFactionList();

        try
        {
            var savedRep = Database.LoadFactionReputations();
            bool hasSavedData = savedRep.Count > 0;

            foreach (var f in list)
            {
                if (savedRep.TryGetValue(f.Id, out var saved))
                {
                    f.CurrentXp = saved.Xp;
                    f.CompletedMissions = saved.Missions;
                }
            }

            // Falls in SQLite noch gar keine Daten vorhanden sind (z. B. Neuinstallation),
            // einmalig historische Missions-Events als Initialwert einlesen und fest in SQLite speichern.
            if (!hasSavedData)
            {
                Database.ReconcileFactionReputations();
                savedRep = Database.LoadFactionReputations();

                foreach (var f in list)
                {
                    if (savedRep.TryGetValue(f.Id, out var saved))
                    {
                        f.CurrentXp = saved.Xp;
                        f.CompletedMissions = saved.Missions;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.GetReputationData", ex);
        }

        return list.Select(f => new FactionReputationDto
        {
            Id = f.Id,
            Name = f.Name,
            ShortName = f.ShortName,
            Category = f.Category,
            Icon = f.Icon,
            System = f.System,
            Description = f.Description,
            CurrentXp = f.CurrentXp,
            CompletedMissions = f.CompletedMissions,
            CurrentLevel = f.CurrentLevel,
            MaxLevel = f.MaxLevel,
            LevelTitle = f.LevelTitle,
            ProgressPercent = f.LevelProgressPercent,
            ProgressText = f.ProgressText,
            HasPrestige = f.HasPrestige,
            PrestigeReward = f.PrestigeReward,
            Thresholds = f.Thresholds,
            Standing = f.Standing,
            CustomTitles = f.CustomTitles ?? new(),
        }).ToList();
    }

    private List<BlueprintItem> GetPopulatedBlueprintCatalog()
    {
        Database.EnsureInitialized();
        var catalog = BlueprintCatalog.CreateFreshCatalog();
        var learnedDistinct = new HashSet<string>(Database.DistinctBlueprints(), StringComparer.OrdinalIgnoreCase);

        var events = Database.AllBlueprintEvents();
        var learnedInfo = new Dictionary<string, (DateTime Time, string Source)>(StringComparer.OrdinalIgnoreCase);
        foreach (var ev in events)
        {
            if (!string.IsNullOrEmpty(ev.Detail) && !learnedInfo.ContainsKey(ev.Detail))
            {
                learnedInfo[ev.Detail] = (ev.Time, "Game.log");
            }
        }

        var customLearned = Database.GetLearnedBlueprintsDetails();
        foreach (var kvp in customLearned)
        {
            if (!learnedInfo.ContainsKey(kvp.Key))
            {
                learnedInfo[kvp.Key] = (kvp.Value.LearnedAt, kvp.Value.Source);
            }
        }

        foreach (var b in catalog)
        {
            var norm = BlueprintCatalog.NormalizeBlueprintName(b.Name);
            bool isLearned = learnedDistinct.Contains(b.Name) || 
                             learnedDistinct.Contains(norm) ||
                             learnedInfo.ContainsKey(b.Name) || 
                             learnedInfo.ContainsKey(norm);

            b.IsLearned = isLearned;
            if (learnedInfo.TryGetValue(b.Name, out var info) || (norm != null && learnedInfo.TryGetValue(norm, out info)))
            {
                b.LearnedAt = info.Time;
            }
        }

        return catalog;
    }

    private List<BlueprintDto> GetBlueprintsData()
    {
        var catalog = GetPopulatedBlueprintCatalog();
        var customLearned = Database.GetLearnedBlueprintsDetails();

        var result = new List<BlueprintDto>();
        foreach (var b in catalog)
        {
            string? dateStr = b.LearnedAt.HasValue
                ? b.LearnedAt.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm")
                : null;

            string source = "Game.log";
            if (customLearned.TryGetValue(b.Name, out var cInfo))
            {
                source = cInfo.Source;
            }

            result.Add(new BlueprintDto
            {
                Id = b.Id,
                Name = b.Name,
                Category = b.Category,
                SubCategory = b.SubCategory,
                Rarity = b.Rarity,
                RequiredMaterials = b.RequiredMaterials,
                UnlockInfo = b.UnlockInfo,
                IsLearned = b.IsLearned,
                LearnedDate = dateStr,
                Source = b.IsLearned ? source : null
            });
        }

        return result;
    }

    private List<LoadoutSlotDto> GetLoadoutData()
    {
        Database.EnsureInitialized();
        var slots = new List<LoadoutSlotDto>
        {
            new() { SlotKey = "Helmet", SlotName = "Helm", Icon = "🪖" },
            new() { SlotKey = "Torso", SlotName = "Torso / Core", Icon = "🥋" },
            new() { SlotKey = "Arms", SlotName = "Arme", Icon = "🦾" },
            new() { SlotKey = "Legs", SlotName = "Beine", Icon = "🦿" },
            new() { SlotKey = "Undersuit", SlotName = "Undersuit", Icon = "🩱" },
            new() { SlotKey = "Backpack", SlotName = "Rucksack", Icon = "🎒" },
            new() { SlotKey = "Primary1", SlotName = "Primärwaffe 1", Icon = "🎯" },
            new() { SlotKey = "Primary2", SlotName = "Primärwaffe 2", Icon = "🎯" },
            new() { SlotKey = "Sidearm", SlotName = "Seitenwaffe", Icon = "🔫" },
            new() { SlotKey = "MultiTool", SlotName = "Multi-Tool", Icon = "🔧" },
            new() { SlotKey = "MedItem", SlotName = "Med-Kit / Pen", Icon = "💉" },
        };

        try
        {
            var loadoutEvents = Database.LoadRecentEvents(2500)
                .Where(e => e.Kind == EventKind.Loadout && !string.IsNullOrWhiteSpace(e.Detail))
                .ToList();

            foreach (var ev in loadoutEvents)
            {
                var (slotType, slotName, _) = LogParser.ClassifyLoadoutSlot(ev.Detail);
                string slotKey = slotType.ToString();
                var slot = slots.FirstOrDefault(s => s.SlotKey.Equals(slotKey, StringComparison.OrdinalIgnoreCase));
                if (slot != null)
                {
                    string clean = ItemNames.CleanFallback(ev.Detail);
                    var (armorClass, dmgRed, tempRange, badgeColor, _, _) = LoadoutCatalog.GetItemMeta(slotType, ev.Detail, clean);
                    slot.ItemName = clean;
                    slot.RawClass = ev.Detail;
                    slot.ArmorClass = armorClass;
                    slot.DamageReduction = dmgRed;
                    slot.TempRange = tempRange;
                    slot.BadgeColor = badgeColor;
                    slot.IsEquipped = true;
                    slot.LastEquipped = ev.Time.ToLocalTime().ToString("dd.MM. HH:mm");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.GetLoadoutData", ex);
        }

        return slots;
    }

    private int TriggerScan()
    {
        try
        {
            var res = SyncAllLogs(forceRescan: false);
            return res.indexedSessions;
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.TriggerScan", ex);
            return 0;
        }
    }

    private void ScanLogHeaderAndMeta(string? filePath, LogParser? targetParser = null)
    {
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;
        try
        {
            var p = targetParser ?? _parser;
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(fs, System.Text.Encoding.UTF8);

            int lineCount = 0;
            string? line;
            while ((line = reader.ReadLine()) != null && lineCount < 3000)
            {
                lineCount++;
                p.FeedMetaOnly(line);
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"PhotinoBridge.ScanLogHeaderAndMeta({filePath})", ex);
        }
    }

    private void ScanLogTailForShard(string? filePath, LogParser? targetParser = null)
    {
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;
        try
        {
            var p = targetParser ?? _parser;
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            long offset = Math.Max(0, fs.Length - 5_000_000);
            if (offset > 0) fs.Seek(offset, SeekOrigin.Begin);

            using var reader = new StreamReader(fs, System.Text.Encoding.UTF8);
            if (offset > 0) reader.ReadLine(); // discard potential partial line

            string? line;
            string? latestShard = null;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains("<Join PU>", StringComparison.OrdinalIgnoreCase) && line.Contains("shard[", StringComparison.OrdinalIgnoreCase))
                {
                    var m = System.Text.RegularExpressions.Regex.Match(line, @"shard\[(?<s>[^\]]+)\]");
                    if (m.Success)
                    {
                        latestShard = m.Groups["s"].Value;
                    }
                }
                else if (line.Contains("<Update Shard Id>", StringComparison.OrdinalIgnoreCase) && line.Contains("New Shard Id:", StringComparison.OrdinalIgnoreCase))
                {
                    var m = System.Text.RegularExpressions.Regex.Match(line, @"New Shard Id:\s*(?<s>[^\s\.]+)");
                    if (m.Success)
                    {
                        latestShard = m.Groups["s"].Value;
                    }
                }
            }
            if (!string.IsNullOrEmpty(latestShard))
            {
                p.Meta["shard"] = latestShard;
                if (targetParser == null || targetParser == _parser)
                {
                    TriggerServerPing(latestShard);
                }
            }
        }
        catch { }
    }

    private void CatchUpLiveEvents(string filePath)
    {
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;
        try
        {
            ScanLogHeaderAndMeta(filePath, _parser);
            ScanLogTailForShard(filePath, _parser);

            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, bufferSize: 65536);
            using var sr = new StreamReader(fs, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 65536);
            var lines = new List<string>();
            string? line;
            while ((line = sr.ReadLine()) != null)
            {
                lines.Add(line);
            }

            var entries = LogEntryReader.ReadEntries(lines);
            foreach (var entry in entries)
            {
                OnLogLineReceived(entry, isLive: false);
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"PhotinoBridge.CatchUpLiveEvents({filePath})", ex);
        }
    }

    private string? ResolveSessionFilePath(string sessionName)
    {
        if (string.IsNullOrWhiteSpace(sessionName)) return null;

        if (_knownSessionFiles.TryGetValue(sessionName, out var kp) && File.Exists(kp))
            return kp;

        if (!string.IsNullOrEmpty(_currentLogPath) && string.Equals(Path.GetFileName(_currentLogPath), sessionName, StringComparison.OrdinalIgnoreCase) && File.Exists(_currentLogPath))
            return _currentLogPath;

        if (Directory.Exists(LogArchive.Dir))
        {
            var arc = Path.Combine(LogArchive.Dir, sessionName);
            if (File.Exists(arc)) return arc;
        }

        if (!string.IsNullOrEmpty(_currentLogPath))
        {
            var parent = Path.GetDirectoryName(_currentLogPath);
            if (!string.IsNullOrEmpty(parent))
            {
                var p1 = Path.Combine(parent, "logbackups", sessionName);
                if (File.Exists(p1)) return p1;

                var grandParent = Directory.GetParent(parent)?.FullName;
                if (!string.IsNullOrEmpty(grandParent))
                {
                    var p2 = Path.Combine(grandParent, "logbackups", sessionName);
                    if (File.Exists(p2)) return p2;
                }
            }
        }

        try
        {
            var s = Settings.Load();
            if (!string.IsNullOrEmpty(s.CloudStoragePath))
            {
                var cp = Path.Combine(s.CloudStoragePath, "logbackups", sessionName);
                if (File.Exists(cp)) return cp;
                var cp2 = Path.Combine(s.CloudStoragePath, sessionName);
                if (File.Exists(cp2)) return cp2;
            }
        }
        catch { }

        return null;
    }

    private void StartLogTailer(string path)
    {
        try
        {
            lock (_liveEventsLock)
            {
                _liveEvents.Clear();
            }

            _parser.Reset();
            _currentShip = null;

            // Bestehende Events des Logs synchron erfassen (Backlog-Catchup)
            CatchUpLiveEvents(path);

            _tailer?.Stop();
            _tailer = new LogTailer(path);
            _tailer.LineEx += (line, isLive) => OnLogLineReceived(line, isLive);
            _tailer.Rotated += backupPath =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(backupPath) && File.Exists(backupPath))
                    {
                        Logger.Log($"PhotinoBridge: Log-Rotation erkannt. Indexiere rotierte Sitzung '{backupPath}' in SQLite-Datenbank...");
                        Task.Run(() =>
                        {
                            try
                            {
                                Database.IndexNew(new[] { backupPath });
                                Broadcast<object?>("SESSIONS_UPDATED", null);
                            }
                            catch (Exception ex)
                            {
                                Logger.Error("PhotinoBridge.IndexRotatedBackup", ex);
                            }
                        });
                    }

                    if (!string.IsNullOrEmpty(_currentLogPath) && File.Exists(_currentLogPath))
                    {
                        StartLogTailer(_currentLogPath);
                    }
                    else
                    {
                        lock (_liveEventsLock)
                        {
                            _liveEvents.Clear();
                        }
                        _parser.Reset();
                        _currentShip = null;
                        Broadcast("LIVE_EVENTS_LOADED", new List<LogEventDto>());
                        Broadcast("HUD_UPDATE", GetHudTelemetry("__live__"));
                        Broadcast("MISSIONS_UPDATED", GetMissionsData());
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("PhotinoBridge.TailerRotated", ex);
                }
            };
            _tailer.Status += statusMsg =>
            {
                try
                {
                    if (string.IsNullOrEmpty(statusMsg)) return;

                    if (statusMsg.Contains("rotiert", StringComparison.OrdinalIgnoreCase))
                    {
                        lock (_liveEventsLock)
                        {
                            _liveEvents.Clear();
                        }
                        _parser.Reset();
                        _currentShip = null;
                    }
                    else if (statusMsg.StartsWith("live", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!_isWebviewReady) return;

                        List<LogEventDto> snapshot;
                        lock (_liveEventsLock)
                        {
                            snapshot = _liveEvents.Take(100).ToList();
                        }
                        Broadcast("LIVE_EVENTS_LOADED", snapshot);
                        Broadcast("HUD_UPDATE", GetHudTelemetry("__live__"));
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("PhotinoBridge.TailerStatus", ex);
                }
            };

            _tailer.Start(fromStart: false);
            _activeSessionName = Path.GetFileName(path);
            Logger.Log($"PhotinoBridge: LogTailer gestartet für {path} ({_liveEvents.Count} Events initial erfasst)");

            if (_isWebviewReady)
            {
                List<LogEventDto> snapshot;
                lock (_liveEventsLock)
                {
                    snapshot = _liveEvents.Take(100).ToList();
                }
                Broadcast("LIVE_EVENTS_LOADED", snapshot);
                Broadcast("HUD_UPDATE", GetHudTelemetry("__live__"));
                Broadcast("MISSIONS_UPDATED", GetMissionsData());
                Broadcast("STATUS_UPDATE", GetAppStatus());
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.StartLogTailer", ex);
        }
    }

    private StarmapResponseDto GetStarmapData(string system)
    {
        var objs = StarmapData.GetSystemObjects(system ?? "Stanton");
        var objDtos = objs.Select(o => new StarmapObjectDto
        {
            Id = o.Id,
            Name = o.Name,
            System = o.System,
            ParentId = o.ParentId,
            Type = o.Type.ToString(),
            OrbitRadius = o.OrbitRadius,
            OrbitAngleDeg = o.OrbitAngleDeg,
            ColorHex = o.ColorHex,
            Size = o.Size,
            HasArmistice = o.HasArmistice,
            Jurisdiction = o.Jurisdiction,
            SecurityLevel = o.SecurityLevel,
            Specialization = o.Specialization,
            Resources = o.Resources,
            Description = o.Description,
            TargetSystem = o.TargetSystem,
            RelX = o.RelX,
            RelY = o.RelY
        }).ToList();

        var drives = StarmapData.AvailableDrives.Select(d => new QuantumDriveDto
        {
            Name = d.Name,
            SizeClass = d.SizeClass,
            TopSpeedKmS = d.TopSpeedKmS,
            DisplayText = d.DisplayText
        }).ToList();

        return new StarmapResponseDto
        {
            CurrentSystem = system ?? "Stanton",
            Objects = objDtos,
            Drives = drives
        };
    }

    private QuantumRouteResultDto CalculateQuantumRoute(string fromId, string toId, string? driveName)
    {
        var fromObj = StarmapData.FindObject(fromId);
        var toObj = StarmapData.FindObject(toId);
        var drive = StarmapData.AvailableDrives.FirstOrDefault(d => d.Name.Equals(driveName, StringComparison.OrdinalIgnoreCase)) 
                    ?? StarmapData.AvailableDrives[0];

        if (fromObj == null || toObj == null)
        {
            return new QuantumRouteResultDto
            {
                FromId = fromId,
                ToId = toId,
                DriveName = drive.Name,
                DistKm = 0,
                DistGm = 0,
                FlightTimeSeconds = 0,
                FlightTimeFormatted = "0s"
            };
        }

        var (distKm, distGm, flightTime) = StarmapData.CalculateRoute(fromObj, toObj, drive);
        string formattedTime = flightTime.TotalMinutes >= 1
            ? $"{(int)flightTime.TotalMinutes}m {flightTime.Seconds:D2}s"
            : $"{flightTime.Seconds}s";

        return new QuantumRouteResultDto
        {
            FromId = fromObj.Id,
            FromName = fromObj.Name,
            ToId = toObj.Id,
            ToName = toObj.Name,
            DriveName = drive.Name,
            DistKm = Math.Round(distKm, 0),
            DistGm = Math.Round(distGm, 2),
            FlightTimeSeconds = Math.Round(flightTime.TotalSeconds, 1),
            FlightTimeFormatted = formattedTime
        };
    }

    private List<PlaceItemDto> GetPlacesData(string? systemFilter, string? typeFilter)
    {
        var allObjs = new List<StarmapObject>();
        allObjs.AddRange(StarmapData.GetSystemObjects("Stanton"));
        allObjs.AddRange(StarmapData.GetSystemObjects("Pyro"));
        allObjs.AddRange(StarmapData.GetSystemObjects("Nyx"));

        var result = new List<PlaceItemDto>();
        foreach (var o in allObjs)
        {
            if (o.Type == StarmapObjectType.Star) continue;

            if (!string.IsNullOrWhiteSpace(systemFilter) && !o.System.Equals(systemFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            string typeStr = o.Type.ToString();
            if (!string.IsNullOrWhiteSpace(typeFilter) && !typeStr.Equals(typeFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            string icon = o.Type switch
            {
                StarmapObjectType.Planet => "🪐",
                StarmapObjectType.Moon => "🌑",
                StarmapObjectType.LandingZone => "🏙️",
                StarmapObjectType.SpaceStation => "🛰️",
                StarmapObjectType.LagrangeStation => "⛽",
                StarmapObjectType.Outpost => "🏭",
                StarmapObjectType.JumpPoint => "🌀",
                _ => "📍"
            };

            string parentName = "";
            if (!string.IsNullOrEmpty(o.ParentId))
            {
                var p = StarmapData.FindObject(o.ParentId);
                parentName = p?.Name ?? o.ParentId;
            }

            result.Add(new PlaceItemDto
            {
                Id = o.Id,
                Name = o.Name,
                System = o.System,
                ParentBody = parentName,
                Type = typeStr,
                Icon = icon,
                SecurityLevel = o.SecurityLevel,
                HasArmistice = o.HasArmistice,
                Specialization = o.Specialization,
                Description = o.Description
            });
        }

        return result;
    }

    private FlightRecorderDto GetBlackboxData(string? session = null)
    {
        Database.EnsureInitialized();
        string target = !string.IsNullOrEmpty(session) ? session : _selectedSession;
        List<LogEntry> flightEvents;

        if (target == "__all__")
        {
            flightEvents = Database.AllTimelineEvents();
        }
        else if (target != "__live__")
        {
            flightEvents = Database.GetTimelineEventsForSession(target);
        }
        else
        {
            flightEvents = Database.GetTimelineEventsForSession(_activeSessionName ?? "Game.log");
            if (flightEvents.Count == 0)
            {
                lock (_liveEventsLock)
                {
                    flightEvents = _liveEvents
                        .Where(e => e.Category == "ship" || e.Category == "combat" || e.Category == "location")
                        .Select(e => new LogEntry
                        {
                            Time = DateTime.TryParse(e.Timestamp, out var dt) ? dt : DateTime.UtcNow,
                            Kind = e.Category == "combat" ? EventKind.ShipLoss : (e.Category == "location" ? EventKind.Location : EventKind.Quantum),
                            Detail = e.Description,
                            Ship = e.Ship
                        })
                        .OrderBy(e => e.Time)
                        .ToList();
                }
            }
        }

        int quantumJumps = flightEvents.Count(e => e.Kind == EventKind.Quantum);
        int losses = flightEvents.Count(e => e.Kind is EventKind.ShipLoss or EventKind.Crash);
        var ships = flightEvents.Where(e => !string.IsNullOrEmpty(e.Ship)).Select(e => e.Ship!).Distinct().ToList();
        var bodies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var timeline = new List<FlightTimelineItemDto>();
        DateTime? startTime = flightEvents.FirstOrDefault()?.Time;

        foreach (var ev in flightEvents)
        {
            var relSpan = startTime.HasValue ? ev.Time - startTime.Value : TimeSpan.Zero;
            string relText = relSpan.TotalDays >= 1
                ? ev.Time.ToLocalTime().ToString("dd.MM. HH:mm")
                : $"+{(int)relSpan.TotalHours:D2}:{relSpan.Minutes:D2}:{relSpan.Seconds:D2}";

            string title = ev.KindText;
            string subtitle = ev.Detail ?? "";
            bool isMajor = false;

            if (ev.Kind == EventKind.Quantum)
            {
                title = "Quantum-Sprung";
                isMajor = true;
                if (!string.IsNullOrEmpty(ev.Detail))
                {
                    var resolved = Locations.ResolveLocation(ev.Detail);
                    if (!string.IsNullOrEmpty(resolved.ParentBody) && resolved.ParentBody != "—") bodies.Add(resolved.ParentBody);
                }
            }
            else if (ev.Kind == EventKind.Vehicle)
            {
                title = "Schiff ausgelagert / gespawnt";
                isMajor = true;
            }
            else if (ev.Kind is EventKind.ShipLoss or EventKind.Crash)
            {
                title = "Schiffsverlust / Havarie";
                isMajor = true;
            }
            else if (ev.Kind == EventKind.Location)
            {
                title = "Standortwechsel";
                if (!string.IsNullOrEmpty(ev.Detail))
                {
                    var resolved = Locations.ResolveLocation(ev.Detail);
                    if (!string.IsNullOrEmpty(resolved.ParentBody) && resolved.ParentBody != "—") bodies.Add(resolved.ParentBody);
                }
            }

            timeline.Add(new FlightTimelineItemDto
            {
                Id = Guid.NewGuid().ToString("N"),
                Time = ev.Time.ToLocalTime().ToString("dd.MM. HH:mm:ss"),
                RelativeTime = relText,
                Kind = ev.Kind.ToString().ToLowerInvariant(),
                Title = title,
                Subtitle = subtitle,
                Ship = ev.Ship,
                Location = ev.Location,
                IsMajor = isMajor
            });
        }

        double totalDistGm = quantumJumps * 18.5; // Heuristische Schätzung pro Sprung
        double totalDistKm = totalDistGm * 1_000_000.0;
        var duration = flightEvents.Count > 1 ? flightEvents[^1].Time - flightEvents[0].Time : TimeSpan.Zero;
        string durText = $"{(int)duration.TotalHours}h {duration.Minutes}m";

        // Sortie & Seat Flight Time Calculation
        var shipSortiesMap = new Dictionary<string, (int Sorties, TimeSpan FlightTime)>(StringComparer.OrdinalIgnoreCase);
        DateTime? activeSeatStart = null;
        string? activeSeatShip = null;

        foreach (var ev in flightEvents.OrderBy(e => e.Time))
        {
            if (ev.Kind == EventKind.Vehicle)
            {
                var shipName = !string.IsNullOrEmpty(ev.Ship) ? ev.Ship : (!string.IsNullOrEmpty(ev.Detail) ? ev.Detail : "Unbekanntes Schiff");
                if (ev.Detail?.Contains("verlassen", StringComparison.OrdinalIgnoreCase) == true || ev.Detail?.Contains("Clear", StringComparison.OrdinalIgnoreCase) == true)
                {
                    // Sortie beendet
                    var flightTime = activeSeatStart.HasValue ? (ev.Time - activeSeatStart.Value) : TimeSpan.FromMinutes(18);
                    if (flightTime > TimeSpan.FromHours(2)) flightTime = TimeSpan.FromHours(2);
                    if (flightTime < TimeSpan.FromMinutes(1)) flightTime = TimeSpan.FromMinutes(5);

                    var current = shipSortiesMap.GetValueOrDefault(shipName);
                    shipSortiesMap[shipName] = (current.Sorties + 1, current.FlightTime + flightTime);
                    activeSeatStart = null;
                    activeSeatShip = null;
                }
                else
                {
                    // Pilotensitz eingenommen oder Spawn
                    activeSeatStart = ev.Time;
                    activeSeatShip = shipName;
                    var current = shipSortiesMap.GetValueOrDefault(shipName);
                    if (current.Sorties == 0) shipSortiesMap[shipName] = (1, current.FlightTime);
                }
            }
        }

        if (activeSeatStart.HasValue && !string.IsNullOrEmpty(activeSeatShip) && flightEvents.Count > 0)
        {
            var openSpan = flightEvents[^1].Time - activeSeatStart.Value;
            if (openSpan > TimeSpan.FromHours(2)) openSpan = TimeSpan.FromHours(2);
            if (openSpan < TimeSpan.FromMinutes(2)) openSpan = TimeSpan.FromMinutes(5);
            var current = shipSortiesMap.GetValueOrDefault(activeSeatShip);
            shipSortiesMap[activeSeatShip] = (Math.Max(1, current.Sorties), current.FlightTime + openSpan);
        }

        if (shipSortiesMap.Count == 0 && ships.Count > 0)
        {
            var estTimePerShip = TimeSpan.FromMinutes(Math.Max(10, duration.TotalMinutes * 0.45 / ships.Count));
            foreach (var sh in ships)
            {
                shipSortiesMap[sh] = (1, estTimePerShip);
            }
        }

        var totalSeatMinutes = (int)shipSortiesMap.Values.Sum(s => s.FlightTime.TotalMinutes);
        var totalSeatSpan = TimeSpan.FromMinutes(totalSeatMinutes);
        string seatDurText = $"{(int)totalSeatSpan.TotalHours}h {totalSeatSpan.Minutes:D2}m";

        long measuredPlaySeconds = 0;
        long measuredMenuSeconds = 0;
        var crewList = new List<string>();

        try
        {
            using var db = new SqliteConnection($"Data Source={Database.DatabaseFilePath};Default Timeout=60;");
            db.Open();
            using var cmd = db.CreateCommand();
            cmd.CommandText = "SELECT play_time_seconds, menu_time_seconds, crew FROM sessions WHERE name = $n LIMIT 1;";
            cmd.Parameters.AddWithValue("$n", target != "__live__" && target != "__all__" ? target : (_activeSessionName ?? "Game.log"));
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                measuredPlaySeconds = r.IsDBNull(0) ? 0 : r.GetInt64(0);
                measuredMenuSeconds = r.IsDBNull(1) ? 0 : r.GetInt64(1);
                string? crewRaw = r.IsDBNull(2) ? null : r.GetString(2);
                if (!string.IsNullOrWhiteSpace(crewRaw))
                {
                    crewList.AddRange(crewRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
                }
            }
        }
        catch { }

        // Falls aus Events weitere Besatzungsmitglieder hervorgehen
        foreach (var ev in flightEvents.Where(e => e.Kind == EventKind.Party && e.Detail?.StartsWith("Besatzung:") == true))
        {
            var parts = ev.Detail!.Split(' ');
            if (parts.Length > 1 && !string.IsNullOrWhiteSpace(parts[1]) && !crewList.Contains(parts[1], StringComparer.OrdinalIgnoreCase))
            {
                crewList.Add(parts[1]);
            }
        }

        TimeSpan inGameSpan;
        TimeSpan totalMenuSpan;

        if (measuredPlaySeconds > 0 || measuredMenuSeconds > 0)
        {
            inGameSpan = TimeSpan.FromSeconds(measuredPlaySeconds);
            totalMenuSpan = TimeSpan.FromSeconds(measuredMenuSeconds);
        }
        else
        {
            totalMenuSpan = TimeSpan.FromMinutes(Math.Min(duration.TotalMinutes * 0.15, 45));
            inGameSpan = duration > totalMenuSpan ? duration - totalMenuSpan : duration;
        }

        string inGameDurText = $"{(int)inGameSpan.TotalHours}h {inGameSpan.Minutes:D2}m";
        string menuDurText = $"{(int)totalMenuSpan.TotalHours}h {totalMenuSpan.Minutes:D2}m";

        var shipStatsList = shipSortiesMap.Select(kv => new FlightShipStatDto
        {
            Ship = kv.Key,
            Sorties = kv.Value.Sorties,
            FlightMinutes = (int)kv.Value.FlightTime.TotalMinutes,
            FlightTimeText = $"{(int)kv.Value.FlightTime.TotalHours}h {kv.Value.FlightTime.Minutes:D2}m"
        }).OrderByDescending(s => s.FlightMinutes).ToList();

        return new FlightRecorderDto
        {
            TotalDistanceGm = Math.Round(totalDistGm, 1),
            TotalDistanceKm = Math.Round(totalDistKm, 0),
            TotalDistanceText = totalDistGm > 0 ? $"{totalDistGm:F1} GM ({totalDistKm:N0} km)" : "0 km",
            FlightDurationText = durText,
            SeatFlightDurationText = seatDurText,
            InGameDurationText = inGameDurText,
            MenuDurationText = menuDurText,
            QuantumJumps = quantumJumps,
            SortieCount = Math.Max(shipStatsList.Sum(s => s.Sorties), Math.Max(1, flightEvents.Count(e => e.Kind == EventKind.Vehicle))),
            ShipLosses = losses,
            VisitedBodies = bodies.ToList(),
            UsedShips = ships,
            ShipStats = shipStatsList,
            Crew = crewList.Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            Timeline = timeline.OrderByDescending(t => t.Time).Take(150).ToList()
        };
    }

    private List<UserPoiDto> GetUserPoisData(string? system)
    {
        var pois = Database.GetUserPois(system);
        var curLoc = PoiClipboardWatcher.LastReading;

        return pois.Select(p =>
        {
            string? distText = null;
            if (curLoc != null && p.PosX.HasValue && p.PosY.HasValue && p.PosZ.HasValue)
            {
                var dx = curLoc.X - p.PosX.Value;
                var dy = curLoc.Y - p.PosY.Value;
                var dz = curLoc.Z - p.PosZ.Value;
                var distM = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
                distText = PoiClipboardWatcher.FormatDistance(distM);
            }

            return new UserPoiDto
            {
                Id = p.Id,
                System = p.System,
                Body = p.Body,
                Name = p.Name,
                Notes = p.Notes,
                Category = p.Category,
                Color = p.Color,
                CreatedAt = p.CreatedAtFormatted,
                PosX = p.PosX,
                PosY = p.PosY,
                PosZ = p.PosZ,
                HasCoordinates = p.HasCoordinates,
                CoordinatesFormatted = p.CoordinatesFormatted,
                DistanceFormatted = distText
            };
        }).ToList();
    }

    private int SaveUserPoiData(UserPoiDto dto)
    {
        var poi = new UserPoi
        {
            Id = dto.Id,
            System = !string.IsNullOrWhiteSpace(dto.System) ? dto.System : "Stanton",
            Body = dto.Body ?? "",
            Name = dto.Name ?? "Neuer POI",
            Notes = dto.Notes ?? "",
            Category = !string.IsNullOrWhiteSpace(dto.Category) ? dto.Category : "Mining",
            Color = !string.IsNullOrWhiteSpace(dto.Color) ? dto.Color : "#F59E0B",
            PosX = dto.PosX,
            PosY = dto.PosY,
            PosZ = dto.PosZ,
            CreatedAt = DateTime.UtcNow
        };
        return Database.SaveUserPoi(poi);
    }

    private List<MiningHaulDto> GetMiningHaulsData()
    {
        var hauls = Database.GetMiningHauls();
        return hauls.Select(h => new MiningHaulDto
        {
            Id = h.Id,
            SessionId = h.SessionId,
            MaterialName = h.MaterialName,
            ScuQuantity = h.ScuQuantity,
            RefineryLocation = h.RefineryLocation,
            Method = h.Method,
            YieldPercent = h.YieldPercent,
            CostAuec = h.CostAuec,
            SubmittedAt = h.SubmittedAtFormatted,
            ReadyAt = h.ReadyAtFormatted,
            DurationSeconds = h.DurationSeconds,
            RemainingSeconds = h.RemainingSeconds,
            IsTimerCompleted = h.IsTimerCompleted,
            Status = h.Status,
            YieldScu = h.YieldScu,
            SoldAuec = h.SoldAuec
        }).ToList();
    }

    private int SaveMiningHaulData(MiningHaulDto dto)
    {
        var haul = new MiningHaul
        {
            Id = dto.Id,
            SessionId = dto.SessionId,
            MaterialName = dto.MaterialName ?? "Quantainium",
            ScuQuantity = dto.ScuQuantity > 0 ? dto.ScuQuantity : 32.0,
            RefineryLocation = dto.RefineryLocation ?? "CRU-L1",
            Method = dto.Method ?? "Dinyx Dodecathetic",
            YieldPercent = dto.YieldPercent > 0 ? dto.YieldPercent : 93.0,
            CostAuec = dto.CostAuec,
            SubmittedAt = DateTime.UtcNow,
            DurationSeconds = dto.DurationSeconds > 0 ? dto.DurationSeconds : 7200,
            Status = !string.IsNullOrWhiteSpace(dto.Status) ? dto.Status : "Refining",
            SoldAuec = dto.SoldAuec
        };
        return Database.SaveMiningHaul(haul);
    }

    private List<MarketCommodityDto> GetMarketData()
    {
        return new List<MarketCommodityDto>
        {
            new() { Name = "Laranite", Category = "Minerals", Tier = "S", AvgBuyPrice = 28.50, AvgSellPrice = 33.20, Margin = 4.70, BestBuyLocation = "Mining Area 045 (Wala)", BestSellLocation = "Lorville CBD (Hurston)" },
            new() { Name = "Recycled Material Composite (RMC)", Category = "Salvage", Tier = "S", AvgBuyPrice = 11.80, AvgSellPrice = 14.50, Margin = 2.70, BestBuyLocation = "Pickers Field (Hurston)", BestSellLocation = "Area 18 TDD (ArcCorp)" },
            new() { Name = "Beryl", Category = "Minerals", Tier = "A", AvgBuyPrice = 3.90, AvgSellPrice = 4.85, Margin = 0.95, BestBuyLocation = "HDMS-Ryder (Ita)", BestSellLocation = "Orison Cloudview (Crusader)" },
            new() { Name = "Titanium", Category = "Metals", Tier = "A", AvgBuyPrice = 7.80, AvgSellPrice = 9.20, Margin = 1.40, BestBuyLocation = "HDMS-Bezdek (Arial)", BestSellLocation = "New Babbage (microTech)" },
            new() { Name = "Gold", Category = "Precious", Tier = "S", AvgBuyPrice = 6.80, AvgSellPrice = 8.10, Margin = 1.30, BestBuyLocation = "Tram & Myers (Cellin)", BestSellLocation = "Lorville CBD (Hurston)" },
            new() { Name = "Medical Supplies", Category = "Medical", Tier = "A", AvgBuyPrice = 17.50, AvgSellPrice = 20.20, Margin = 2.70, BestBuyLocation = "Deakins Research (Yela)", BestSellLocation = "CRU-L1 Ambitious Dream" },
            new() { Name = "Agricium", Category = "Minerals", Tier = "A", AvgBuyPrice = 24.20, AvgSellPrice = 27.60, Margin = 3.40, BestBuyLocation = "Shubin SAL-2 (Lyria)", BestSellLocation = "Area 18 TDD (ArcCorp)" },
            new() { Name = "Tungsten", Category = "Metals", Tier = "B", AvgBuyPrice = 3.60, AvgSellPrice = 4.25, Margin = 0.65, BestBuyLocation = "HDMS-Perlman (Magda)", BestSellLocation = "Everus Harbor (Hurston)" },
            new() { Name = "Quantanium (Raw)", Category = "Volatile", Tier = "S", AvgBuyPrice = 44.00, AvgSellPrice = 88.00, Margin = 44.00, BestBuyLocation = "Lyria Asteroids", BestSellLocation = "ARC-L1 Refinery" },
            new() { Name = "Diamond", Category = "Gems", Tier = "B", AvgBuyPrice = 6.20, AvgSellPrice = 7.15, Margin = 0.95, BestBuyLocation = "HDMS-Lathan (Arial)", BestSellLocation = "Baijini Point (ArcCorp)" },
        };
    }

    private ToolsStatusDto GetToolsStatus()
    {
        var settings = Settings.Load();
        var effectiveCloud = MaintenanceService.GetEffectiveCloudPath(settings.CloudStoragePath);
        double shaderMb = MaintenanceService.GetShaderCacheSizeMb();
        double crashMb = MaintenanceService.GetCrashDumpsSizeMb();
        string cfgPath = MaintenanceService.GetUserCfgPath(_currentLogPath);
        var (cfgExists, cfgContent) = MaintenanceService.ReadUserCfg(_currentLogPath);
        var diag = MaintenanceService.GetSystemDiagnostics(_currentLogPath);
        var keybindList = MaintenanceService.ListKeybindBackups(settings.CloudStoragePath);
        var configList = MaintenanceService.ListConfigBackups(settings.CloudStoragePath);

        int cloudLogCount = 0;
        string? cloudLastBackupTime = null;
        var chosenCloud = !string.IsNullOrWhiteSpace(settings.CloudStoragePath) ? settings.CloudStoragePath : effectiveCloud;
        if (!string.IsNullOrWhiteSpace(chosenCloud))
        {
            try
            {
                var searchDirs = new List<string>();
                var cloudBase = Path.Combine(chosenCloud, "SCLogMate");
                if (Directory.Exists(cloudBase)) searchDirs.Add(cloudBase);
                if (Directory.Exists(chosenCloud) && !searchDirs.Contains(chosenCloud)) searchDirs.Add(chosenCloud);

                foreach (var dir in searchDirs)
                {
                    var cloudLogsDir = Path.Combine(dir, "Logs");
                    if (Directory.Exists(cloudLogsDir))
                    {
                        var cnt = Directory.GetFiles(cloudLogsDir, "*.log").Length;
                        if (cnt > cloudLogCount) cloudLogCount = cnt;
                    }
                    else
                    {
                        var directLogs = Directory.GetFiles(dir, "*.log").Length;
                        if (directLogs > cloudLogCount) cloudLogCount = directLogs;
                    }
                }

                DateTime maxTime = DateTime.MinValue;
                foreach (var dir in searchDirs)
                {
                    try
                    {
                        var dirInfo = new DirectoryInfo(dir);
                        var allFiles = dirInfo.GetFiles("*.*", SearchOption.AllDirectories);
                        foreach (var fi in allFiles)
                        {
                            if (fi.LastWriteTime > maxTime) maxTime = fi.LastWriteTime;
                            if (fi.CreationTime > maxTime) maxTime = fi.CreationTime;
                        }
                    }
                    catch { }
                }

                if (maxTime == DateTime.MinValue)
                {
                    if (keybindList.Count > 0)
                    {
                        var latestKeybind = keybindList.Max(k => k.CreatedAt);
                        if (latestKeybind > maxTime) maxTime = latestKeybind;
                    }
                    if (configList.Count > 0)
                    {
                        var latestConfig = configList.Max(c => c.CreatedAt);
                        if (latestConfig > maxTime) maxTime = latestConfig;
                    }
                }

                if (maxTime > DateTime.MinValue)
                {
                    cloudLastBackupTime = maxTime.ToString("dd.MM.yyyy HH:mm");
                }
            }
            catch { }
        }
        else
        {
            DateTime maxTime = DateTime.MinValue;
            if (keybindList.Count > 0)
            {
                var latestKeybind = keybindList.Max(k => k.CreatedAt);
                if (latestKeybind > maxTime) maxTime = latestKeybind;
            }
            if (configList.Count > 0)
            {
                var latestConfig = configList.Max(c => c.CreatedAt);
                if (latestConfig > maxTime) maxTime = latestConfig;
            }
            if (maxTime > DateTime.MinValue)
            {
                cloudLastBackupTime = maxTime.ToString("dd.MM.yyyy HH:mm");
            }
        }

        var scFolderResolved = _screenshotCleanup.ResolveScreenshotFolder();
        int scCount = 0;
        double scSizeMb = 0;
        if (!string.IsNullOrEmpty(scFolderResolved) && Directory.Exists(scFolderResolved))
        {
            try
            {
                var di = new DirectoryInfo(scFolderResolved);
                var scFiles = di.EnumerateFiles("*.*", SearchOption.TopDirectoryOnly)
                    .Where(f => f.Extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                f.Extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
                                f.Extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                scCount = scFiles.Count;
                scSizeMb = Math.Round((double)scFiles.Sum(f => f.Length) / (1024 * 1024), 1);
            }
            catch { }
        }

        return new ToolsStatusDto
        {
            ShaderCacheMb = shaderMb,
            CrashDumpsMb = crashMb,
            ScreenshotCount = scCount,
            ScreenshotSizeMb = scSizeMb,
            ScreenshotFolder = scFolderResolved,
            UserCfgPath = cfgPath,
            UserCfgExists = cfgExists,
            UserCfgContent = cfgContent,
            TotalRamGb = diag.TotalRamGb,
            RamStatus = diag.RamStatus,
            DriveName = diag.DriveName,
            DriveType = diag.DriveType,
            FreeDiskGb = diag.FreeDiskGb,
            PagefileStatus = diag.PagefileStatus,
            CloudStoragePath = chosenCloud,
            CloudAutoDetected = string.IsNullOrWhiteSpace(settings.CloudStoragePath) && !string.IsNullOrWhiteSpace(effectiveCloud),
            AutoCloudSyncEnabled = settings.AutoCloudSyncEnabled,
            CloudLogCount = cloudLogCount,
            CloudLastBackupTime = cloudLastBackupTime,
            KeybindBackups = keybindList.Select(k => $"{k.Name} ({k.FileCount} Dateien, {k.SizeFormatted})").ToList(),
            KeybindItems = keybindList.Select(k => new KeybindBackupItemDto
            {
                Name = k.Name,
                FolderPath = k.FolderPath,
                CreatedAt = k.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                FileCount = k.FileCount,
                LocationType = k.LocationType,
                SizeFormatted = k.SizeFormatted
            }).ToList(),
            ConfigBackups = configList.Select(c => new ConfigBackupItemDto
            {
                Name = c.Name,
                FilePath = c.FilePath,
                CreatedAt = c.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                LocationType = c.LocationType,
                SizeFormatted = c.SizeFormatted
            }).ToList(),
            KeybindsDir = MaintenanceService.LocalKeybindsBackupDir,
            ConfigDir = MaintenanceService.LocalConfigBackupDir,
            CpuModel = diag.CpuModel,
            CpuLogicalCores = diag.CpuLogicalCores,
            GpuModel = diag.GpuModel,
            GpuVramMb = diag.GpuVramMb,
            GpuDriverVersion = diag.GpuDriverVersion,
            DisplayResolution = diag.DisplayResolution,
            WindowsVersion = diag.WindowsVersion,
            CpuBenchmark = diag.CpuBenchmark,
            GpuBenchmark = diag.GpuBenchmark,
            PerformanceIndexCpu = diag.PerformanceIndexCpu,
            PerformanceIndexGpu = diag.PerformanceIndexGpu,
            PsoCacheGenTime = diag.PsoCacheGenTime,
            DataCoreLoadTime = diag.DataCoreLoadTime
        };
    }

    private object ClearShaderCache()
    {
        var (ok, freedMb, msg) = MaintenanceService.CleanShaderCache();
        var tools = GetToolsStatus();
        Broadcast("TOOLS_UPDATED", tools);

        if (ok)
        {
            _toastOverlay.ShowToast("🧹", "SHADER-CACHE GELEERT", $"{freedMb:F1} MB freigegeben", msg, 0x0080DE4Au);
        }
        else
        {
            _toastOverlay.ShowToast("⚠️", "SHADER-CACHE", "Bereinigung nicht möglich", msg, 0x002288EEu);
        }

        return new
        {
            success = ok,
            freedMb,
            message = msg,
            tools,
            shaderCacheMb = tools.ShaderCacheMb,
            crashDumpsMb = tools.CrashDumpsMb,
            userCfgContent = tools.UserCfgContent
        };
    }

    private object ClearCrashDumps()
    {
        var (ok, freedMb, msg) = MaintenanceService.CleanCrashDumps();
        var tools = GetToolsStatus();
        Broadcast("TOOLS_UPDATED", tools);

        if (ok)
        {
            _toastOverlay.ShowToast("🗑️", "CRASH-DUMPS GELÖSCHT", $"{freedMb:F1} MB freigegeben", msg, 0x0080DE4Au);
        }
        else
        {
            _toastOverlay.ShowToast("⚠️", "CRASH-DUMPS", "Löschen fehlgeschlagen", msg, 0x002288EEu);
        }

        return new
        {
            success = ok,
            freedMb,
            message = msg,
            tools,
            shaderCacheMb = tools.ShaderCacheMb,
            crashDumpsMb = tools.CrashDumpsMb,
            userCfgContent = tools.UserCfgContent
        };
    }

    private ToolsStatusDto SaveUserCfg(string content)
    {
        var s = Settings.Load();
        MaintenanceService.SaveUserCfg(_currentLogPath, content, s.CloudStoragePath);
        return GetToolsStatus();
    }

    private ToolsStatusDto BackupKeybinds(string? note)
    {
        var s = Settings.Load();
        MaintenanceService.BackupKeybinds(_currentLogPath, s.CloudStoragePath, note);
        return GetToolsStatus();
    }

    private SettingsDto GetSettingsData()
    {
        var s = Settings.Load();
        return new SettingsDto
        {
            LogPath = s.LogPath ?? _currentLogPath,
            AutoOcrEnabled = s.AutoOcrEnabled,
            UexApiKey = s.UexApiKey,
            OverlayEnabled = s.OverlayEnabled,
            OverlayOpacity = s.OverlayOpacity,
            GlobalHotkeyEnabled = s.GlobalHotkeyEnabled,
            ToastEnabled = s.ToastEnabled,
            ToastBlueprintEnabled = s.ToastBlueprintEnabled,
            ToastMissionEnabled = s.ToastMissionEnabled,
            ToastReputationEnabled = s.ToastReputationEnabled,
            ToastRefineryEnabled = s.ToastRefineryEnabled,
            ToastElevatorEnabled = s.ToastElevatorEnabled,
            ToastShipDestructionEnabled = s.ToastShipDestructionEnabled,
            ToastCrimeEnabled = s.ToastCrimeEnabled,
            AuroraInstalled = _auroraService.IsInstalled,
            AuroraPath = _auroraService.AuroraDirectory ?? "Nicht installiert",
            AuroraCustomPath = s.AuroraCustomPath,
            AuroraIntegrationEnabled = s.AuroraIntegrationEnabled,
            AuroraVolume = s.AuroraVolume,
            AuroraShipGreetings = s.AuroraShipGreetings,
            AuroraBlueprints = s.AuroraBlueprints,
            AuroraSafetyZones = s.AuroraSafetyZones,
            AuroraRestrictedZones = s.AuroraRestrictedZones,
            AuroraMonitoredSpace = s.AuroraMonitoredSpace,
            AuroraJurisdictions = s.AuroraJurisdictions,
            AuroraQuantumArrival = s.AuroraQuantumArrival,
            AuroraPlayerDeath = s.AuroraPlayerDeath,
            AuroraServerErrors = s.AuroraServerErrors,
            AuroraAtcAndLanding = s.AuroraAtcAndLanding,
            AuroraMaintenance = s.AuroraMaintenance,
            AuroraDestinations = s.AuroraDestinations,
            AuroraShipSystems = s.AuroraShipSystems,
            WalletRegion = s.WalletRegion,
            ContractRegion = s.ContractRegion,

            WipeFilterEnabled = s.WipeFilterEnabled,
            WipeDateString = s.WipeDateString,
            WipeFilterMoney = s.WipeFilterMoney,
            WipeFilterContracts = s.WipeFilterContracts,
            WipeFilterFleet = s.WipeFilterFleet,
            WipeFilterBlueprints = s.WipeFilterBlueprints,

            SelectedFontFamily = s.SelectedFontFamily,
            AppLanguage = s.AppLanguage,
            MinimizeToTrayOnClose = s.MinimizeToTrayOnClose,
            AutostartEnabled = s.AutostartEnabled,
            DebugMode = s.DebugMode,
            HotasProfilerEnabled = s.HotasProfilerEnabled,
            TelemetryEnabled = s.TelemetryEnabled,
            TelemetryHost = s.TelemetryHost,
            TelemetryPort = s.TelemetryPort,
            TelemetryPassphraseConfigured = !string.IsNullOrWhiteSpace(s.TelemetryPassphrase),
            TelemetryStreamIntervalMs = s.TelemetryStreamIntervalMs,
            TelemetryDebugInfoEnabled = s.TelemetryDebugInfoEnabled,
            TelemetryActionsEnabled = s.TelemetryActionsEnabled,
        };
    }

    private void SaveSettingsData(SettingsDto dto)
    {
        var s = Settings.Load();
        bool pathChanged = !string.Equals(s.LogPath, dto.LogPath, StringComparison.OrdinalIgnoreCase);

        s.LogPath = dto.LogPath;
        s.AutoOcrEnabled = dto.AutoOcrEnabled;
        s.HotasProfilerEnabled = dto.HotasProfilerEnabled;
        s.UexApiKey = dto.UexApiKey;
        UexApiClient.SetApiKey(dto.UexApiKey);
        s.OverlayEnabled = dto.OverlayEnabled;
        s.OverlayOpacity = dto.OverlayOpacity;
        s.GlobalHotkeyEnabled = dto.GlobalHotkeyEnabled;
        if (dto.GlobalHotkeyEnabled) GlobalHotkey.Start();
        else GlobalHotkey.Stop();
        _miniHudOverlay.SetVisible(dto.OverlayEnabled);
        _miniHudOverlay.ApplyWindowStyles();

        s.ToastEnabled = dto.ToastEnabled;
        s.ToastBlueprintEnabled = dto.ToastBlueprintEnabled;
        s.ToastMissionEnabled = dto.ToastMissionEnabled;
        s.ToastReputationEnabled = dto.ToastReputationEnabled;
        s.ToastRefineryEnabled = dto.ToastRefineryEnabled;
        s.ToastElevatorEnabled = dto.ToastElevatorEnabled;
        s.ToastShipDestructionEnabled = dto.ToastShipDestructionEnabled;
        s.ToastCrimeEnabled = dto.ToastCrimeEnabled;
        s.AuroraIntegrationEnabled = dto.AuroraIntegrationEnabled;
        s.AuroraVolume = dto.AuroraVolume;
        s.AuroraCustomPath = dto.AuroraCustomPath;
        s.AuroraShipGreetings = dto.AuroraShipGreetings;
        s.AuroraBlueprints = dto.AuroraBlueprints;
        s.AuroraSafetyZones = dto.AuroraSafetyZones;
        s.AuroraRestrictedZones = dto.AuroraRestrictedZones;
        s.AuroraMonitoredSpace = dto.AuroraMonitoredSpace;
        s.AuroraJurisdictions = dto.AuroraJurisdictions;
        s.AuroraQuantumArrival = dto.AuroraQuantumArrival;
        s.AuroraPlayerDeath = dto.AuroraPlayerDeath;
        s.AuroraServerErrors = dto.AuroraServerErrors;
        s.AuroraAtcAndLanding = dto.AuroraAtcAndLanding;
        s.AuroraMaintenance = dto.AuroraMaintenance;
        s.AuroraDestinations = dto.AuroraDestinations;
        s.AuroraShipSystems = dto.AuroraShipSystems;

        _auroraService.IsEnabled = dto.AuroraIntegrationEnabled;
        _auroraService.Volume = dto.AuroraVolume;
        _auroraService.ShipGreetingsEnabled = dto.AuroraShipGreetings;
        _auroraService.BlueprintsEnabled = dto.AuroraBlueprints;
        _auroraService.SafetyZonesEnabled = dto.AuroraSafetyZones;
        _auroraService.RestrictedZonesEnabled = dto.AuroraRestrictedZones;
        _auroraService.MonitoredSpaceEnabled = dto.AuroraMonitoredSpace;
        _auroraService.JurisdictionsEnabled = dto.AuroraJurisdictions;
        _auroraService.QuantumArrivalEnabled = dto.AuroraQuantumArrival;
        _auroraService.PlayerDeathEnabled = dto.AuroraPlayerDeath;
        _auroraService.ServerErrorsEnabled = dto.AuroraServerErrors;
        _auroraService.AtcAndLandingEnabled = dto.AuroraAtcAndLanding;
        _auroraService.MaintenanceEnabled = dto.AuroraMaintenance;
        _auroraService.DestinationsEnabled = dto.AuroraDestinations;
        _auroraService.ShipSystemsEnabled = dto.AuroraShipSystems;
        s.WalletRegion = dto.WalletRegion;
        s.ContractRegion = dto.ContractRegion;

        s.WipeFilterEnabled = dto.WipeFilterEnabled;
        s.WipeDateString = dto.WipeDateString;
        s.WipeFilterMoney = dto.WipeFilterMoney;
        s.WipeFilterContracts = dto.WipeFilterContracts;
        s.WipeFilterFleet = dto.WipeFilterFleet;
        s.WipeFilterBlueprints = dto.WipeFilterBlueprints;

        s.SelectedFontFamily = dto.SelectedFontFamily;
        s.AppLanguage = dto.AppLanguage;
        s.MinimizeToTrayOnClose = dto.MinimizeToTrayOnClose;
        s.AutostartEnabled = dto.AutostartEnabled;
        s.DebugMode = dto.DebugMode;

        s.TelemetryEnabled = dto.TelemetryEnabled;
        s.TelemetryHost = string.IsNullOrWhiteSpace(dto.TelemetryHost) ? "127.0.0.1" : dto.TelemetryHost.Trim();
        s.TelemetryPort = dto.TelemetryPort is > 0 and <= 65535 ? dto.TelemetryPort : 2942;
        s.TelemetryStreamIntervalMs = Math.Clamp(dto.TelemetryStreamIntervalMs, 20, 1000);
        s.TelemetryDebugInfoEnabled = dto.TelemetryDebugInfoEnabled;
        s.TelemetryActionsEnabled = dto.TelemetryActionsEnabled;
        if (!string.IsNullOrWhiteSpace(dto.TelemetryPassphrase))
        {
            s.TelemetryPassphrase = dto.TelemetryPassphrase.Trim();
            Settings.SaveTelemetryPassphrase(s.TelemetryPassphrase);
        }

        Settings.Save(s);
        _telemetryService.Configure(s.TelemetryEnabled, s.TelemetryHost, s.TelemetryPort, s.TelemetryPassphrase, reconnectNow: false);

        if (!string.IsNullOrEmpty(dto.AppLanguage))
        {
            I18n.Instance.SetLanguage(dto.AppLanguage);
        }

        if (pathChanged && !string.IsNullOrEmpty(s.LogPath))
        {
            Localization.Hint(s.LogPath);
            if (File.Exists(s.LogPath))
            {
                _currentLogPath = s.LogPath;
                StartLogTailer(_currentLogPath);
            }
        }
    }

    private OcrRegionsConfigDto GetOcrRegionsConfig()
    {
        var (sw, sh) = ScreenCapture.GetPrimaryScreenSize();
        var s = Settings.Load();
        return new OcrRegionsConfigDto
        {
            WalletRegion = s.WalletRegion,
            ContractRegion = s.ContractRegion,
            RefineryRegion = s.RefineryRegion,
            DefaultWalletRegion = ScreenCapture.GetDefaultWalletRegion(),
            DefaultContractRegion = ScreenCapture.GetDefaultContractRegion(),
            DefaultRefineryRegion = ScreenCapture.GetDefaultRefineryRegion(),
            ScreenWidth = sw,
            ScreenHeight = sh,
            IsWalletScanBoxVisible = _walletScanIndicator.IsVisible,
            IsContractScanBoxVisible = _contractScanIndicator.IsVisible
        };
    }

    private async Task<OcrTestResultDto> ExecuteOcrTestAsync(string target)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var s = Settings.Load();

        if (!_ocrEngine.IsAvailable)
        {
            return new OcrTestResultDto
            {
                Success = false,
                Target = target,
                Error = "Windows OCR Engine (Windows.Media.Ocr) ist auf diesem System nicht verfügbar."
            };
        }

        if (target == "contract")
        {
            var region = s.ContractRegion ?? ScreenCapture.GetDefaultContractRegion();
            var raw = ScreenCapture.Capture(region.X, region.Y, region.Width, region.Height);
            if (raw == null)
            {
                return new OcrTestResultDto { Success = false, Target = target, Error = "Bildschirmbereich konnte nicht erfasst werden.", Region = region };
            }
            var text = await _ocrEngine.RecognizeSinglePassAsync(raw, region.Width, region.Height, scale: 1, padding: 12);
            sw.Stop();
            return new OcrTestResultDto
            {
                Success = !string.IsNullOrWhiteSpace(text),
                Target = target,
                RecognizedText = text?.Trim() ?? "(Kein Text erkannt)",
                DurationMs = (int)sw.ElapsedMilliseconds,
                Region = region
            };
        }
        else if (target == "refinery")
        {
            var region = s.RefineryRegion ?? ScreenCapture.GetDefaultRefineryRegion();
            var raw = ScreenCapture.Capture(region.X, region.Y, region.Width, region.Height);
            if (raw == null)
            {
                return new OcrTestResultDto { Success = false, Target = target, Error = "Bildschirmbereich konnte nicht erfasst werden.", Region = region };
            }
            var text = await _ocrEngine.RecognizeSinglePassAsync(raw, region.Width, region.Height, scale: 1, padding: 12);
            sw.Stop();
            var locName = GetHudTelemetry(_selectedSession).LocationName;
            var parsed = RefineryParser.ParseKioskText(text ?? "", locName);
            Logger.Log($"[Refinery-OCR-Test] Region={region.Width}x{region.Height}@({region.X},{region.Y}) in {sw.ElapsedMilliseconds}ms: {parsed.Count} Aufträge geparst. Rohtext:\n{text?.Trim()}");
            return new OcrTestResultDto
            {
                Success = !string.IsNullOrWhiteSpace(text),
                Target = target,
                RecognizedText = text?.Trim() ?? "(Kein Text erkannt)",
                DurationMs = (int)sw.ElapsedMilliseconds,
                Region = region,
                Details = parsed
            };
        }
        else
        {
            var region = s.WalletRegion ?? ScreenCapture.GetDefaultWalletRegion();
            var raw = ScreenCapture.Capture(region.X, region.Y, region.Width, region.Height);
            if (raw == null)
            {
                return new OcrTestResultDto { Success = false, Target = target, Error = "Bildschirmbereich konnte nicht erfasst werden.", Region = region };
            }

            try
            {
                string debugPath = @"C:\Users\goove\.gemini\antigravity-ide\brain\9c5f6247-edfd-4be1-aced-4cc3d934e8be\captured_crop.bmp";
                using var fs = new System.IO.FileStream(debugPath, System.IO.FileMode.Create, System.IO.FileAccess.Write);
                using var bw = new System.IO.BinaryWriter(fs);
                bw.Write((byte)'B'); bw.Write((byte)'M');
                bw.Write(54 + raw.Length);
                bw.Write((int)0);
                bw.Write(54);
                bw.Write(40);
                bw.Write(region.Width);
                bw.Write(-region.Height);
                bw.Write((short)1);
                bw.Write((short)32);
                bw.Write(0);
                bw.Write(raw.Length);
                bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0);
                bw.Write(raw);
            }
            catch (Exception ex)
            {
                Logger.Error("SaveDebugBmp", ex);
            }

            int optScale = region.Height <= 65 ? 5 : (region.Height <= 110 ? 3 : (region.Height <= 180 ? 2 : 1));
            var (invText, plainText) = await _ocrEngine.RecognizeDualPassAsync(raw, region.Width, region.Height, scale: optScale, padding: 24, boostContrast: false);
            var bestText = WalletOcrTrigger.BestRead(invText, plainText);
            var val = WalletOcrTrigger.ExtractBalance(bestText ?? invText ?? plainText);
            sw.Stop();

            Logger.Log($"[OCR-Test] Region={region.Width}x{region.Height}@({region.X},{region.Y}), Scale={optScale}: Inv='{invText?.Trim()}', Plain='{plainText?.Trim()}' -> {val?.ToString() ?? "null"}");

            if (val.HasValue)
            {
                _walletScanIndicator.FlashGreen();
                OnBalanceCaptured(val.Value);
            }

            return new OcrTestResultDto
            {
                Success = val.HasValue,
                Target = target,
                RecognizedText = bestText?.Trim() ?? (!string.IsNullOrEmpty(invText) ? invText.Trim() : (!string.IsNullOrEmpty(plainText) ? plainText.Trim() : "(Kein Text erkannt)")),
                ExtractedValue = val,
                DurationMs = (int)sw.ElapsedMilliseconds,
                Region = region
            };
        }
    }

    private async Task<object> ScanRefineryKioskAsync()
    {
        var s = Settings.Load();
        if (!_ocrEngine.IsAvailable)
        {
            return new { success = false, error = "OCR Engine nicht verfügbar" };
        }

        var region = s.RefineryRegion ?? ScreenCapture.GetDefaultRefineryRegion();
        var raw = ScreenCapture.Capture(region.X, region.Y, region.Width, region.Height);
        if (raw == null)
        {
            return new { success = false, error = "Bildschirm konnte nicht erfasst werden" };
        }

        Logger.Log($"[Refinery-OCR] Kiosk-Scan gestartet für Region {region.Width}x{region.Height} @ ({region.X},{region.Y})...");
        var text = await _ocrEngine.RecognizeSinglePassAsync(raw, region.Width, region.Height, scale: 1, padding: 12);
        var locName = GetHudTelemetry(_selectedSession).LocationName;
        var parsed = RefineryParser.ParseKioskText(text ?? "", locName);
        Logger.Log($"[Refinery-OCR] Text erkannt ({text?.Length ?? 0} Zeichen). {parsed.Count} Aufträge geparst:\n{text?.Trim()}");

        int savedCount = 0;
        var existing = Database.GetMiningHauls();
        foreach (var p in parsed)
        {
            bool alreadyExists = existing.Any(e => e.MaterialName.Equals(p.MaterialName, StringComparison.OrdinalIgnoreCase) &&
                                                   Math.Abs(e.ScuQuantity - p.ScuQuantity) < 0.1 &&
                                                   e.Status == p.Status);
            if (!alreadyExists)
            {
                var haul = new MiningHaul
                {
                    SessionId = _selectedSession,
                    MaterialName = p.MaterialName,
                    ScuQuantity = p.ScuQuantity,
                    RefineryLocation = p.RefineryLocation,
                    Method = p.Method,
                    YieldPercent = p.YieldPercent,
                    CostAuec = p.CostAuec,
                    SubmittedAt = DateTime.UtcNow,
                    DurationSeconds = p.RemainingSeconds > 0 ? p.RemainingSeconds : 7200,
                    Status = p.Status,
                    SoldAuec = 0
                };
                Database.SaveMiningHaul(haul);
                savedCount++;
            }
        }

        _walletScanIndicator.FlashGreen();

        return new
        {
            success = true,
            recognizedText = text?.Trim() ?? "",
            ordersFound = parsed.Count,
            ordersSaved = savedCount,
            orders = parsed
        };
    }

    private void CheckRefineryCompletions()
    {
        try
        {
            var hauls = Database.GetMiningHauls();
            var s = Settings.Load();
            bool changed = false;
            foreach (var h in hauls)
            {
                if (h.Status.Equals("Refining", StringComparison.OrdinalIgnoreCase) && h.IsTimerCompleted)
                {
                    Database.UpdateMiningHaulStatus(h.Id, "Ready");
                    changed = true;
                    if (s.ToastEnabled && s.ToastRefineryEnabled)
                    {
                        _toastOverlay.ShowToast("🏭", "VEREDELUNG ABGESCHLOSSEN", $"{h.YieldScu:F1} SCU {h.MaterialName}", $"Auf {h.RefineryLocation} abholbereit!", 0x0080DE4Au);
                    }
                }
            }
            if (changed)
            {
                Broadcast("mining_hauls_response", GetMiningHaulsData());
            }

            AutoLoadTracker.Instance.CheckCompletion();
        }
        catch (Exception ex)
        {
            Logger.Error("CheckRefineryCompletions", ex);
        }
    }

    private List<AutoLoadEntryDto> GetAutoLoadEntries()
    {
        try
        {
            var now = DateTime.UtcNow;
            AutoLoadTracker.Instance.CheckCompletion();
            var entries = AutoLoadTracker.Instance.GetActiveEntries();
            return entries.Select(e =>
            {
                double elapsed = e.ElapsedSeconds(now);
                double remaining = e.RemainingSeconds(now);
                double pred = e.PredictedSeconds ?? 1;
                double progress = Math.Clamp((elapsed / pred) * 100.0, 0, 100);

                return new AutoLoadEntryDto
                {
                    Id = e.Id,
                    StartUtc = e.StartUtc.ToString("o"),
                    Kind = e.Kind,
                    ShopName = e.ShopName,
                    CommodityName = e.CommodityName,
                    TotalScu = e.TotalScu,
                    BoxCount = e.Boxes.Sum(b => b.UnitAmount),
                    PredictedSeconds = e.PredictedSeconds,
                    ElapsedSeconds = Math.Round(elapsed, 1),
                    RemainingSeconds = Math.Round(remaining, 1),
                    ProgressPercent = Math.Round(progress, 1)
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.GetAutoLoadEntries", ex);
            return new List<AutoLoadEntryDto>();
        }
    }

    private ContainerPlanDto PlanContainers(int targetScu, int shipMaxContainerScu, string? containerSizes)
    {
        try
        {
            var plan = ContainerPlanner.Plan(containerSizes, shipMaxContainerScu, targetScu);
            if (plan == null)
            {
                return new ContainerPlanDto
                {
                    TargetScu = targetScu,
                    TotalScu = 0,
                    ShortfallScu = targetScu,
                    HitsTarget = false,
                    IsEmpty = true
                };
            }

            return new ContainerPlanDto
            {
                TargetScu = plan.TargetScu,
                TotalScu = plan.TotalScu,
                ShortfallScu = plan.ShortfallScu,
                MinContainerScu = plan.MinContainerScu,
                MaxContainerScu = plan.MaxContainerScu,
                TotalBoxCount = plan.TotalBoxCount,
                TotalAutoLoadFee = plan.TotalAutoLoadFee,
                TotalEstimatedSeconds = plan.TotalEstimatedSeconds,
                HitsTarget = plan.HitsTarget,
                IsEmpty = plan.IsEmpty,
                Picks = plan.Picks.Select(p => new ContainerPickDto
                {
                    Scu = p.Scu,
                    Count = p.Count,
                    UnitFee = p.UnitFee,
                    TotalFee = p.TotalFee,
                    UnitTimeSeconds = p.UnitTimeSeconds,
                    TotalTimeSeconds = p.TotalTimeSeconds
                }).ToList()
            };
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.PlanContainers", ex);
            return new ContainerPlanDto { TargetScu = targetScu, TotalScu = 0, ShortfallScu = targetScu, IsEmpty = true };
        }
    }

    private ExecHangarSnapshotDto GetExecHangarSnapshot()
    {
        try
        {
            var settings = Settings.Load();
            var snapshot = ExecHangarCycle.At(DateTime.UtcNow, settings.ExecHangarAnchorOverrideUtc);
            return new ExecHangarSnapshotDto
            {
                IsOpen = snapshot.IsOpen,
                GreensLit = snapshot.GreensLit,
                IsFinalActiveTail = snapshot.IsFinalActiveTail,
                TimeToTransitionSeconds = Math.Max(0, snapshot.TimeToTransition.TotalSeconds),
                FormattedCountdown = ExecHangarCycle.FormatCountdown(snapshot.TimeToTransition),
                NextOpenUtc = snapshot.NextOpenUtc.ToString("o"),
                NextCloseUtc = snapshot.NextCloseUtc.ToString("o"),
                UpcomingOpensUtc = snapshot.UpcomingOpensUtc.Select(u => u.ToString("o")).ToList(),
                CalibrationLabel = snapshot.CalibrationLabel,
                IsCustomAnchor = snapshot.IsCustomAnchor
            };
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.GetExecHangarSnapshot", ex);
            return new ExecHangarSnapshotDto();
        }
    }

    private void OnLogLineReceived(string rawLine, bool isLive = true)
    {
        try
        {
            if (isLive)
            {
                _walletCapture.ProcessLine(rawLine);
                _auroraService.ProcessLiveLine(rawLine);
                if (_isWebviewReady && (
                    (rawLine.Contains("<Join PU>", StringComparison.OrdinalIgnoreCase) && rawLine.Contains("shard[", StringComparison.OrdinalIgnoreCase)) ||
                    (rawLine.Contains("<Update Shard Id>", StringComparison.OrdinalIgnoreCase) && rawLine.Contains("New Shard Id:", StringComparison.OrdinalIgnoreCase))
                ))
                {
                    Broadcast("HUD_UPDATE", GetHudTelemetry("__live__"));
                }
            }
            var entry = _parser.Feed(rawLine);
            if (entry == null) return;

            if (isLive)
            {
                _auroraService.ProcessLiveEvent(entry);
                PluginManager.Instance.BroadcastLogEvent(entry);
            }

            _lastEventTime = entry.Time;

            var dto = new LogEventDto
            {
                Id = Guid.NewGuid().ToString("N"),
                Timestamp = entry.Time.ToLocalTime().ToString("HH:mm:ss"),
                Category = MapCategory(entry.Kind),
                Kind = entry.Kind.ToString(),
                KindText = entry.KindText,
                Icon = entry.Icon,
                Title = entry.KindText,
                Description = CleanEventDetail(entry.Detail, entry.Kind),
                Amount = entry.Amount != 0 ? entry.Amount : null,
                Ship = CleanEventShip(entry.Ship, entry.Kind),
                RawText = rawLine.Length > 120 ? rawLine[..120] + "…" : rawLine,
            };

            lock (_liveEventsLock)
            {
                bool exists = _liveEvents.Any(x =>
                    x.Timestamp == dto.Timestamp &&
                    x.Kind == dto.Kind &&
                    x.Description == dto.Description &&
                    x.Amount == dto.Amount);

                if (!exists)
                {
                    _liveEvents.Insert(0, dto);
                    if (_liveEvents.Count > 1000)
                    {
                        _liveEvents.RemoveAt(_liveEvents.Count - 1);
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(entry.Ship) && entry.Ship != "—" && entry.Kind is EventKind.Vehicle or EventKind.Quantum or EventKind.Maintenance)
            {
                var cat = FleetCatalog.Lookup(entry.Ship);
                _currentShip = cat.NormalizedName != "Unbekannt" ? cat.NormalizedName : entry.Ship;
            }

            if (entry.Kind == EventKind.Crash)
            {
                _lastEndReason = entry.Detail;
            }
            else if (entry.Detail != null && (
                entry.Detail.Contains("EndSession", StringComparison.OrdinalIgnoreCase) ||
                entry.Detail.Contains("Logoff", StringComparison.OrdinalIgnoreCase) ||
                entry.Detail.Contains("Spiel beendet", StringComparison.OrdinalIgnoreCase) ||
                entry.Detail.Contains("Hauptmenü", StringComparison.OrdinalIgnoreCase) ||
                entry.Detail.Contains("Player requested disconnect", StringComparison.OrdinalIgnoreCase) ||
                entry.Detail.Contains("ExitToMenu", StringComparison.OrdinalIgnoreCase) ||
                entry.Detail.Contains("getrennt", StringComparison.OrdinalIgnoreCase)))
            {
                _lastEndReason = entry.Detail;
            }

            if (isLive)
            {
                CheckAndTriggerToast(entry, dto);
                Database.InsertCustomEvent(_activeSessionName ?? "Game.log", entry.Time, entry.Kind, entry.Amount, entry.Detail ?? "", entry.Ship);

                if (entry.Kind == EventKind.Maintenance && (entry.Detail?.Contains("Betankung") == true || entry.Detail?.Contains("Refuel") == true || entry.Detail?.Contains("Wartung") == true))
                {
                    _walletCapture.Trigger();
                }

                bool isFinancial = entry.Amount != 0 && MapCategory(entry.Kind) == "wallet";
                if (isFinancial)
                {
                    var curS = Settings.Load();
                    if (curS.Balance > 0 || entry.Amount > 0)
                    {
                        curS.Balance = Math.Max(0, curS.Balance + entry.Amount);
                        curS.BalanceSetAt = entry.Time;
                        Settings.Save(curS);
                    }
                }

                if (entry.Kind is EventKind.MissionDone or EventKind.MissionReward)
                {
                    var fac = ReputationCatalog.MatchFaction(entry.Detail) ?? ReputationCatalog.MatchFaction(entry.Ship);
                    if (fac != null)
                    {
                        int xpGained = ReputationCatalog.CalculateMissionXp(entry.Detail ?? "", entry.Amount, entry.Ship, null);
                        Database.AddFactionReputationXp(fac.Id, xpGained, entry.Time);
                        Broadcast("reputation_response", GetReputationData());
                    }
                }

                Broadcast("LOG_EVENT", dto);
                Broadcast("HUD_UPDATE", GetHudTelemetry("__live__"));
                if (isFinancial)
                {
                    Broadcast("finance_response", GetFinanceOverview());
                }
                if (entry.Kind is EventKind.Mission or EventKind.MissionDone or EventKind.MissionTaken or EventKind.MissionReward)
                {
                    Broadcast("MISSIONS_UPDATED", GetMissionsData());
                }
                if (entry.Kind == EventKind.SessionChange)
                {
                    bool isDisconnect = entry.Detail != null && (
                        entry.Detail.Contains("Logoff", StringComparison.OrdinalIgnoreCase) ||
                        entry.Detail.Contains("Spiel beendet", StringComparison.OrdinalIgnoreCase) ||
                        entry.Detail.Contains("Hauptmenü", StringComparison.OrdinalIgnoreCase) ||
                        entry.Detail.Contains("getrennt", StringComparison.OrdinalIgnoreCase) ||
                        entry.Detail.Contains("EndSession", StringComparison.OrdinalIgnoreCase));

                    if (_parser.Meta.TryGetValue("shard", out var curShard) && !string.IsNullOrEmpty(curShard))
                    {
                        if (isDisconnect)
                        {
                            Database.UpsertShardVisit(curShard, entry.Time, 0, entry.Detail ?? "Normal Quit", false);
                        }
                        else
                        {
                            TriggerServerPing(curShard);
                            Database.UpsertShardVisit(curShard, entry.Time, 0, null, true);
                        }
                        Broadcast("SERVER_SHARDS_UPDATED", Database.GetAllServerShards());
                    }
                }
                else if (entry.Kind == EventKind.Crash)
                {
                    if (_parser.Meta.TryGetValue("shard", out var crashShard) && !string.IsNullOrEmpty(crashShard))
                    {
                        Database.UpsertShardVisit(crashShard, entry.Time, 0, entry.Detail, false);
                        Broadcast("SERVER_SHARDS_UPDATED", Database.GetAllServerShards());
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.OnLogLineReceived", ex);
        }
    }

    private static List<string> GetRecentSanitizedErrorLines()
    {
        var lines = new List<string>();
        try
        {
            var debugLog = Path.Combine(Settings.Dir, "SCLogMate.debug.log");
            if (File.Exists(debugLog))
            {
                var allLines = File.ReadAllLines(debugLog);
                lines.AddRange(allLines.TakeLast(30));
            }
        }
        catch { }
        return lines;
    }

    private void CheckAndTriggerToast(LogEntry entry, LogEventDto dto)
    {
        try
        {
            var s = Settings.Load();
            if (!s.ToastEnabled) return;

            if (s.ToastMissionEnabled && (entry.Kind == EventKind.MissionDone || entry.Kind == EventKind.MissionReward))
            {
                string reward = entry.Amount > 0 ? $"+{entry.Amount:N0} aUEC" : "Erfolgreich abgeschlossen";
                _toastOverlay.ShowToast("🏆", "AUFTRAG ERFOLGREICH", dto.Title, reward, 0x0080DE4Au);
            }
            else if (s.ToastShipDestructionEnabled && (entry.Kind == EventKind.ShipLoss || entry.Kind == EventKind.Death))
            {
                string shipName = !string.IsNullOrWhiteSpace(entry.Ship) ? entry.Ship : (!string.IsNullOrWhiteSpace(_currentShip) && _currentShip != "—" ? _currentShip : "Schiff verloren");
                _toastOverlay.ShowToast("💥", "SCHIFF ZERSTÖRT", shipName, "Versicherungsfall registriert", 0x007171F8u);
            }
            else if (s.ToastElevatorEnabled && ((dto.RawText != null && dto.RawText.Contains("elevator", StringComparison.OrdinalIgnoreCase)) || (dto.Title != null && dto.Title.Contains("Aufzug", StringComparison.OrdinalIgnoreCase))))
            {
                _toastOverlay.ShowToast("🚪", "AUFZUG", dto.Title ?? "Aufzug", dto.Description ?? "", 0x00EED322u);
            }
            else if (s.ToastBlueprintEnabled && ((dto.Title != null && dto.Title.Contains("Bauplan", StringComparison.OrdinalIgnoreCase)) || (dto.Description != null && dto.Description.Contains("Bauplan", StringComparison.OrdinalIgnoreCase))))
            {
                _toastOverlay.ShowToast("📜", "BAUPLAN ERLERNT", dto.Title ?? "Bauplan", dto.Description ?? "", 0x000BB5F5u);
            }
            else if (entry.Kind == EventKind.Vehicle && entry.Detail?.Contains("Schiff freigeschaltet", StringComparison.OrdinalIgnoreCase) == true)
            {
                _toastOverlay.ShowToast("🚀", "SCHIFF FREIGESCHALTET", entry.Ship ?? "Neues Schiff", "Abholbar am Ship Kiosk", 0x0022C55Eu);
            }
            else if (s.ToastReputationEnabled && dto.Title != null && dto.Title.Contains("Ruf", StringComparison.OrdinalIgnoreCase))
            {
                _toastOverlay.ShowToast("🎖️", "RUF GESTIEGEN", dto.Title, dto.Description ?? "", 0x00EED322u);
            }
            else if (s.ToastCrimeEnabled && entry.Kind == EventKind.Crime && (entry.Detail?.Contains("Verbrechen gegen dich", StringComparison.OrdinalIgnoreCase) == true))
            {
                var toast = AchievementToastData.ForCrimeAgainstPlayer(entry.Detail);
                _toastOverlay.ShowToast("⚔", toast.HeaderText, toast.Title, toast.Subtitle, 0x004444EFu);
            }
        }
        catch (Exception ex)
        {
            Logger.Error("CheckAndTriggerToast", ex);
        }
    }

    private static string MapCategory(EventKind kind) => kind switch
    {
        EventKind.TransferIn or EventKind.TransferOut or EventKind.Purchase or
        EventKind.Sale or EventKind.Trade or EventKind.MissionReward or EventKind.Fine or EventKind.Maintenance => "wallet",
        EventKind.Death or EventKind.ShipLoss or EventKind.Kill or EventKind.Injury => "combat",
        EventKind.Mission or EventKind.MissionDone or EventKind.MissionTaken => "mission",
        EventKind.Vehicle or EventKind.Quantum or EventKind.Hangar => "ship",
        EventKind.Location or EventKind.Jurisdiction => "location",
        EventKind.SessionChange => "server",
        EventKind.Blueprint => "blueprint",
        EventKind.Loot => "inventory",
        EventKind.Party or EventKind.Friend => "crew",
        _ => "system"
    };

    private static bool IsFinancialIncomeKind(string? kind) => kind switch
    {
        nameof(EventKind.MissionReward) or
        nameof(EventKind.Sale) or
        nameof(EventKind.Trade) or
        nameof(EventKind.TransferIn) => true,
        _ => false
    };

    private static bool IsFinancialSpendKind(string? kind) => kind switch
    {
        nameof(EventKind.Purchase) or
        nameof(EventKind.TransferOut) or
        nameof(EventKind.Maintenance) or
        nameof(EventKind.Fine) => true,
        _ => false
    };

    private static string? CleanEventShip(string? ship, EventKind kind)
    {
        if (string.IsNullOrWhiteSpace(ship)) return null;
        if (kind == EventKind.Hangar || kind == EventKind.Inventory || kind == EventKind.Refinery) return null;
        var s = ship.Trim();
        if (!FleetCatalog.IsValidShipName(s))
            return null;
        return Ships.Prettify(s);
    }

    private static string CleanEventDetail(string? detail, EventKind kind)
    {
        if (string.IsNullOrWhiteSpace(detail)) return "";
        var d = detail.Trim();

        // Ausrüstung & Loot: Rohcodes mit Localization / WarehouseCatalog abgleichen
        if (kind == EventKind.Loadout || kind == EventKind.Loot)
        {
            var locName = Localization.ItemName(d);
            if (!string.IsNullOrWhiteSpace(locName)) return locName;

            var (catName, _) = WarehouseCatalog.Resolve(d);
            if (!string.IsNullOrWhiteSpace(catName) && catName != "Sonstiges" && catName != "Unbekannter Gegenstand" && catName != d)
            {
                return catName;
            }
        }

        // Missionen: Häufige englische Statusmeldungen in die eingestellte Sprache übersetzen (wenn Deutsch aktiv)
        if (I18n.Instance.IsGerman && (kind == EventKind.Mission || kind == EventKind.MissionReward || kind == EventKind.MissionTaken))
        {
            if (d.Equals("Objective Complete", StringComparison.OrdinalIgnoreCase))
                return "Missionsziel abgeschlossen";
            if (d.StartsWith("New Objective:", StringComparison.OrdinalIgnoreCase))
            {
                var rest = d["New Objective:".Length..].Trim();
                if (rest.StartsWith("Deliver Flight Recorder To", StringComparison.OrdinalIgnoreCase))
                    return "Neues Missionsziel: Flugschreiber abliefern bei " + rest["Deliver Flight Recorder To".Length..].Trim();
                if (rest.StartsWith("Collect Flight Recorder From a wreck site in the", StringComparison.OrdinalIgnoreCase))
                    return "Neues Missionsziel: Flugschreiber aus Wrack bergen in " + rest["Collect Flight Recorder From a wreck site in the".Length..].Trim();
                return "Neues Missionsziel: " + rest;
            }
            if (d.Equals("Contract Complete", StringComparison.OrdinalIgnoreCase) || d.Equals("Contract Completed", StringComparison.OrdinalIgnoreCase))
                return "Auftrag erfolgreich abgeschlossen";
            if (d.Equals("Contract Failed", StringComparison.OrdinalIgnoreCase))
                return "Auftrag fehlgeschlagen";
            if (d.Equals("Contract Abandoned", StringComparison.OrdinalIgnoreCase))
                return "Auftrag abgebrochen";
            if (d.Equals("Contract Cancelled", StringComparison.OrdinalIgnoreCase))
                return "Auftrag storniert";
            if (d.Equals("Contract Withdrawn", StringComparison.OrdinalIgnoreCase))
                return "Auftrag zurückgezogen";
        }
        else if (!I18n.Instance.IsGerman)
        {
            if (d.Contains("Schutzzone aktiv (Waffen blockiert)"))
                return d.Replace("Schutzzone aktiv (Waffen blockiert)", "Armistice zone active (weapons locked)");
            if (d.Contains("Schutzzone verlassen (Waffen scharf)"))
                return d.Replace("Schutzzone verlassen (Waffen scharf)", "Left armistice zone (weapons armed)");
            if (d.Contains("Server-Verbindung getrennt / Sitzung beendet (EndSession)"))
                return "Server disconnected / session ended (EndSession)";
            if (d.Contains("Server verbunden / Shard erkannt"))
                return "Server connected / shard identified";
            if (d.Contains("Hangar-Anforderung bereit / Tor geöffnet"))
                return "Hangar request ready / doors open";
            if (d.Contains("Hangar-Zuweisung erhalten"))
                return "Hangar assignment received";
            if (d.Contains("In Hangar-Warteschlange eingereiht"))
                return "Queued for hangar assignment";
            if (d.Contains("Im Spiel gespawnt (Station / Hangar)"))
                return "Spawned in game (Station / Hangar)";
            if (d.Contains("(Sortie beendet / Pilotensitz verlassen)"))
                return d.Replace("(Sortie beendet / Pilotensitz verlassen)", "(Sortie ended / exited pilot seat)");
            if (d.Contains("(Pilotensitz eingenommen)"))
                return d.Replace("(Pilotensitz eingenommen)", "(Entered pilot seat)");
            if (d.StartsWith("Rechtsgebiet:") || d.StartsWith("🏛 Rechtsgebiet:"))
                return d.Replace("Rechtsgebiet:", "Jurisdiction:");
            if (d.Contains("🏴 Ungesetzlicher Sektor"))
                return d.Replace("🏴 Ungesetzlicher Sektor", "🏴 Unlawful sector");
            if (d.StartsWith("Teilziel:"))
                return "Objective:" + d["Teilziel:".Length..].Replace("Fracht geliefert", "Cargo delivered");
            if (d.Equals("Missionsziel abgeschlossen", StringComparison.OrdinalIgnoreCase))
                return "Mission objective completed";
        }

        return d;
    }

    public static string GetChannelName(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "CUSTOM";
        var p = path.Replace('\\', '/');
        if (p.Contains("/LIVE/", StringComparison.OrdinalIgnoreCase)) return "LIVE";
        if (p.Contains("/PTU/", StringComparison.OrdinalIgnoreCase)) return "PTU";
        if (p.Contains("/EPTU/", StringComparison.OrdinalIgnoreCase)) return "EPTU";
        if (p.Contains("/TECH-PREVIEW/", StringComparison.OrdinalIgnoreCase)) return "TECH-PREVIEW";
        if (p.Contains("/HOTFIX/", StringComparison.OrdinalIgnoreCase)) return "HOTFIX";
        return "CUSTOM";
    }

    private LogStatusDto GetLogStatus()
    {
        string? path = _currentLogPath;
        bool exists = !string.IsNullOrEmpty(path) && File.Exists(path);
        long size = 0;
        DateTime? lastMod = null;

        if (exists)
        {
            try
            {
                var fi = new FileInfo(path!);
                size = fi.Length;
                lastMod = fi.LastWriteTimeUtc;
            }
            catch { }
        }

        int backupsCount = 0;
        try
        {
            if (!string.IsNullOrEmpty(path))
            {
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir))
                {
                    var backupDir = Path.Combine(dir, "logbackups");
                    if (Directory.Exists(backupDir))
                    {
                        backupsCount = Directory.GetFiles(backupDir, "*.log").Length;
                    }
                }
            }
        }
        catch { }

        int archiveCount = 0;
        try
        {
            if (Directory.Exists(LogArchive.Dir))
            {
                archiveCount = Directory.GetFiles(LogArchive.Dir, "*.log").Length;
            }
        }
        catch { }

        var detectedPaths = new List<DetectedPathDto>();
        try
        {
            foreach (var p in PathFinder.FindAll())
            {
                try
                {
                    var fi = new FileInfo(p);
                    detectedPaths.Add(new DetectedPathDto
                    {
                        Path = p,
                        Channel = GetChannelName(p),
                        LastModified = fi.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                        SizeBytes = fi.Length,
                        IsCurrent = string.Equals(p, path, StringComparison.OrdinalIgnoreCase)
                    });
                }
                catch { }
            }
        }
        catch { }

        return new LogStatusDto
        {
            CurrentLogPath = path,
            Channel = GetChannelName(path),
            Exists = exists,
            SizeBytes = size,
            FormattedSize = Database.FormatBytes(size),
            LastModified = lastMod?.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss"),
            IsLiveWatching = _tailer != null,
            ActiveSession = _activeSessionName ?? "Live Session",
            DetectedPaths = detectedPaths,
            BackupsCount = backupsCount,
            ArchiveCount = archiveCount,
            ParserVersion = Database.CurrentParserVersion,
            SchemaVersion = Database.CurrentSchemaVersion
        };
    }

    private LogStatusDto DetectLogPath()
    {
        var best = PathFinder.FindBest();
        if (!string.IsNullOrEmpty(best) && File.Exists(best))
        {
            _currentLogPath = best;
            var s = Settings.Load();
            s.LogPath = best;
            Settings.Save(s);

            if (_tailer != null)
            {
                StartLogTailer(best);
            }
        }
        return GetLogStatus();
    }

    private LogStatusDto SetLogPath(string path)
    {
        if (!string.IsNullOrEmpty(path) && File.Exists(path))
        {
            _currentLogPath = path;
            var s = Settings.Load();
            s.LogPath = path;
            Settings.Save(s);

            if (_tailer != null)
            {
                StartLogTailer(path);
            }

            if (_screenshotWatcher != null)
            {
                try
                {
                    var dir = Path.GetDirectoryName(path);
                    if (!string.IsNullOrWhiteSpace(dir))
                    {
                        var scDir = Path.Combine(dir, "ScreenShots");
                        if (Directory.Exists(scDir) && _screenshotWatcher.WatchedFolder != scDir)
                        {
                            _screenshotWatcher.StartWatching(scDir);
                        }
                    }
                }
                catch { }
            }
        }
        return GetLogStatus();
    }

    private LogStatusDto BrowseLogFile()
    {
        string? initial = !string.IsNullOrEmpty(_currentLogPath) ? Path.GetDirectoryName(_currentLogPath) : null;
        var chosen = NativeDialogs.ShowOpenFileDialog("Game.log auswählen", initial);
        if (!string.IsNullOrEmpty(chosen) && File.Exists(chosen))
        {
            return SetLogPath(chosen);
        }
        return GetLogStatus();
    }

    public List<string> DiscoverAllLogFiles()
    {
        var filesByFileName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        void AddLogFile(string? p)
        {
            if (string.IsNullOrEmpty(p)) return;
            try
            {
                if (File.Exists(p))
                {
                    var fn = Path.GetFileName(p);
                    filesByFileName.TryAdd(fn, p);
                    _knownSessionFiles[fn] = p;
                }
            }
            catch { }
        }

        void ScanDir(string? dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            try
            {
                foreach (var f in Directory.GetFiles(dir, "*.log"))
                    AddLogFile(f);
                var subBackups = Path.Combine(dir, "logbackups");
                if (Directory.Exists(subBackups))
                {
                    foreach (var f in Directory.GetFiles(subBackups, "*.log"))
                        AddLogFile(f);
                }
            }
            catch { }
        }

        // 0. SCLogMate eigenes Archiv (%APPDATA%\SCLogMate\archive)
        if (Directory.Exists(LogArchive.Dir))
        {
            ScanDir(LogArchive.Dir);
        }

        // 1. Aktuelle Game.log und zugehörige Verzeichnisse
        if (!string.IsNullOrEmpty(_currentLogPath))
        {
            AddLogFile(_currentLogPath);
            var dir = Path.GetDirectoryName(_currentLogPath);
            ScanDir(dir);
            if (!string.IsNullOrEmpty(dir))
            {
                var buDir = Path.Combine(dir, "logbackups");
                ScanDir(buDir);
                var parent = Directory.GetParent(dir)?.FullName;
                if (!string.IsNullOrEmpty(parent))
                {
                    ScanDir(parent);
                    ScanDir(Path.Combine(parent, "logbackups"));
                }

                // Star Citizen Backups im LogArchive sichern
                try
                {
                    var backups = new List<string>();
                    if (Directory.Exists(buDir))
                        backups.AddRange(Directory.GetFiles(buDir, "*.log"));
                    if (!string.IsNullOrEmpty(parent) && Directory.Exists(Path.Combine(parent, "logbackups")))
                        backups.AddRange(Directory.GetFiles(Path.Combine(parent, "logbackups"), "*.log"));
                    if (backups.Count > 0)
                        LogArchive.Sync(backups);
                }
                catch { }
            }
        }

        // 2. Gespeicherter Settings Pfad und CloudStoragePath
        try
        {
            var savedSettings = Settings.Load();
            if (!string.IsNullOrEmpty(savedSettings.LogPath) && savedSettings.LogPath != _currentLogPath)
            {
                AddLogFile(savedSettings.LogPath);
                ScanDir(Path.GetDirectoryName(savedSettings.LogPath));
            }
            if (!string.IsNullOrEmpty(savedSettings.CloudStoragePath))
            {
                ScanDir(savedSettings.CloudStoragePath);
                ScanDir(Path.Combine(savedSettings.CloudStoragePath, "logbackups"));
            }
        }
        catch { }

        // 3. Alle Laufwerke nach Star Citizen Installationen und Kanälen durchsuchen
        var driveRoots = new List<string>();
        try
        {
            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady &&
                         d.DriveType is DriveType.Fixed or DriveType.Removable or DriveType.Network))
            {
                var r = drive.RootDirectory.FullName;
                driveRoots.Add(Path.Combine(r, "Program Files", "Roberts Space Industries", "StarCitizen"));
                driveRoots.Add(Path.Combine(r, "Roberts Space Industries", "StarCitizen"));
                driveRoots.Add(Path.Combine(r, "Games", "Roberts Space Industries", "StarCitizen"));
                driveRoots.Add(Path.Combine(r, "StarCitizen"));
            }
        }
        catch { }

        string[] channels = { "LIVE", "PTU", "EPTU", "HOTFIX", "TECH-PREVIEW" };
        foreach (var scRoot in driveRoots.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Directory.Exists(scRoot)) continue;
            ScanDir(Path.Combine(scRoot, "logbackups"));

            foreach (var ch in channels)
            {
                var chDir = Path.Combine(scRoot, ch);
                if (Directory.Exists(chDir))
                {
                    AddLogFile(Path.Combine(chDir, "Game.log"));
                    ScanDir(chDir);
                    ScanDir(Path.Combine(chDir, "logbackups"));
                }
            }
        }

        return filesByFileName.Values.ToList();
    }

    public (int indexedSessions, int totalEvents) SyncAllLogs(bool forceRescan = false)
    {
        try
        {
            var allFiles = DiscoverAllLogFiles();
            int currentSessionCount = Database.GetSessionCount();
            bool needsFullRescan = Database.WasMigrationApplied 
                                   || Database.WasParserResetRequired 
                                   || (currentSessionCount == 0 && allFiles.Count > 0);
            bool isDbUpdate = forceRescan || needsFullRescan;
            string? reason = Database.LastMigrationReason;
            if (string.IsNullOrEmpty(reason))
            {
                if (Database.WasParserResetRequired)
                    reason = $"Parser-Update auf v{Database.CurrentParserVersion} (Vollständige Neu-Indexierung aller Logs)";
                else if (Database.WasMigrationApplied)
                    reason = $"Datenbank-Schema Upgrade auf v{Database.CurrentSchemaVersion}";
                else if (currentSessionCount == 0 && allFiles.Count > 0)
                    reason = "Initialisierung & Indexierung aller Star Citizen Logs";
                else if (forceRescan)
                    reason = "Manueller Re-Scan aller Star Citizen Logs";
                else
                    reason = "Datenbank- oder Parser-Aktualisierung";
            }

            if (isDbUpdate)
            {
                int totalCount = allFiles.Count;
                Broadcast("SCAN_PROGRESS", new ScanProgressDto
                {
                    Current = 0,
                    Total = totalCount,
                    Percent = 0,
                    CurrentFileName = "Starte vollständige Neu-Indexierung...",
                    IsCompleted = false,
                    IsDbUpdate = true,
                    UpdateReason = reason ?? "Datenbank- oder Parser-Aktualisierung"
                });

                var result = Database.RescanAll(allFiles, (curr, total, name) =>
                {
                    double pct = total > 0 ? Math.Round((double)curr / total * 100.0, 1) : 0;
                    Broadcast("SCAN_PROGRESS", new ScanProgressDto
                    {
                        Current = curr,
                        Total = total,
                        Percent = pct,
                        CurrentFileName = name,
                        IsCompleted = false,
                        IsDbUpdate = true,
                        UpdateReason = reason ?? "Datenbank- oder Parser-Aktualisierung"
                    });
                });

                Database.WasMigrationApplied = false;
                Database.WasParserResetRequired = false;
                Database.LastMigrationReason = null;

                Broadcast("SCAN_PROGRESS", new ScanProgressDto
                {
                    Current = totalCount,
                    Total = totalCount,
                    Percent = 100,
                    CurrentFileName = "Datenbank erfolgreich aktualisiert",
                    IsCompleted = true,
                    IndexedSessions = result.indexedSessions,
                    TotalEvents = result.totalEvents,
                    IsDbUpdate = true,
                    UpdateReason = reason
                });

                if (!string.IsNullOrEmpty(_currentLogPath) && File.Exists(_currentLogPath))
                {
                    StartLogTailer(_currentLogPath);
                }

                Broadcast("STATUS_UPDATE", GetAppStatus());
                Broadcast("sessions_response", GetSessions());
                Broadcast("log_status_response", GetLogStatus());
                Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));

                return result;
            }
            else
            {
                int unindexed = Database.GetUnindexedCount(allFiles);
                if (unindexed > 0)
                {
                    Broadcast("SCAN_PROGRESS", new ScanProgressDto
                    {
                        Current = 0,
                        Total = unindexed,
                        Percent = 0,
                        CurrentFileName = $"Synchronisiere {unindexed} neue Logs...",
                        IsCompleted = false,
                        IsDbUpdate = false,
                        UpdateReason = $"Indexiere {unindexed} neue Star Citizen Session(s)..."
                    });

                    int added = Database.IndexNew(allFiles, (curr, total, name) =>
                    {
                        double pct = total > 0 ? Math.Round((double)curr / total * 100.0, 1) : 0;
                        Broadcast("SCAN_PROGRESS", new ScanProgressDto
                        {
                            Current = curr,
                            Total = total,
                            Percent = pct,
                            CurrentFileName = name,
                            IsCompleted = false,
                            IsDbUpdate = false,
                            UpdateReason = $"Indexiere {unindexed} neue Star Citizen Session(s)..."
                        });
                    });

                    Broadcast("SCAN_PROGRESS", new ScanProgressDto
                    {
                        Current = unindexed,
                        Total = unindexed,
                        Percent = 100,
                        CurrentFileName = $"{added} Sessions erfolgreich synchronisiert",
                        IsCompleted = true,
                        IndexedSessions = added,
                        TotalEvents = 0,
                        IsDbUpdate = false,
                        UpdateReason = "Indexierung abgeschlossen"
                    });

                    Broadcast("STATUS_UPDATE", GetAppStatus());
                    Broadcast("sessions_response", GetSessions());
                    Broadcast("log_status_response", GetLogStatus());
                    Broadcast("HUD_UPDATE", GetHudTelemetry(_selectedSession));

                    return (added, 0);
                }
                else
                {
                    return (0, 0);
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.SyncAllLogs", ex);
            return (0, 0);
        }
    }

    public async Task<object?> CheckForAppUpdatesAsync(bool broadcastIfAvailable = true)
    {
        try
        {
            var info = await Updater.CheckAsync();
            if (info != null)
            {
                _latestUpdateInfo = info;
                var dto = new
                {
                    updateAvailable = true,
                    currentVersion = $"v{Updater.CurrentVersion}",
                    newVersion = $"v{info.Version}",
                    releaseNotes = info.ReleaseNotes ?? "Ein neues SCLogMate Update ist auf GitHub verfügbar.",
                    htmlUrl = info.HtmlUrl ?? "https://github.com/gOOvER/SCLogMate/releases"
                };

                if (broadcastIfAvailable)
                {
                    Broadcast("UPDATE_AVAILABLE", dto);
                }
                return dto;
            }
            else
            {
                var dto = new
                {
                    updateAvailable = false,
                    currentVersion = $"v{Updater.CurrentVersion}",
                    newVersion = $"v{Updater.CurrentVersion}",
                    releaseNotes = "",
                    htmlUrl = "https://github.com/gOOvER/SCLogMate/releases"
                };
                return dto;
            }
        }
        catch (Exception ex)
        {
            Logger.Error("CheckForAppUpdatesAsync", ex);
            return new
            {
                updateAvailable = false,
                currentVersion = $"v{Updater.CurrentVersion}",
                newVersion = $"v{Updater.CurrentVersion}",
                releaseNotes = "",
                htmlUrl = "https://github.com/gOOvER/SCLogMate/releases"
            };
        }
    }

    public async Task<object> ApplyAppUpdateAsync()
    {
        if (_latestUpdateInfo == null)
        {
            var info = await Updater.CheckAsync();
            if (info != null) _latestUpdateInfo = info;
            else return new { success = false, message = "Kein Update verfügbar." };
        }

        try
        {
            Broadcast("UPDATE_INSTALLING", new { status = $"Lade Update {_latestUpdateInfo.Version} herunter..." });
            await Updater.ApplyAsync(_latestUpdateInfo);
            Broadcast("UPDATE_INSTALLING", new { status = "Update wird installiert – SCLogMate startet neu..." });

            _ = Task.Run(async () =>
            {
                await Task.Delay(1500);
                Environment.Exit(0);
            });

            return new { success = true, message = "Update gestartet." };
        }
        catch (Exception ex)
        {
            Logger.Error("ApplyAppUpdateAsync", ex);
            return new { success = false, message = ex.Message };
        }
    }

    private (int indexedSessions, int totalEvents) ReparseAllLogs()
    {
        return SyncAllLogs(forceRescan: true);
    }

    private void ReparseSession(string sessionName)
    {
        try
        {
            string? targetFile = null;
            if (string.Equals(sessionName, Path.GetFileName(_currentLogPath), StringComparison.OrdinalIgnoreCase))
            {
                targetFile = _currentLogPath;
            }
            else if (!string.IsNullOrEmpty(_currentLogPath))
            {
                var dir = Path.GetDirectoryName(_currentLogPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    var backupPath = Path.Combine(dir, "logbackups", sessionName);
                    if (File.Exists(backupPath)) targetFile = backupPath;
                }
            }

            if (targetFile == null && Directory.Exists(LogArchive.Dir))
            {
                var arcPath = Path.Combine(LogArchive.Dir, sessionName);
                if (File.Exists(arcPath)) targetFile = arcPath;
            }

            if (!string.IsNullOrEmpty(targetFile) && File.Exists(targetFile))
            {
                Database.IndexNew(new[] { targetFile });
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.ReparseSession", ex);
        }
    }

    private void DeleteSession(string sessionName)
    {
        try
        {
            using var db = new SqliteConnection($"Data Source={Database.DatabaseFilePath};Default Timeout=60;");
            db.Open();
            using var cmd = db.CreateCommand();
            cmd.CommandText = "DELETE FROM events WHERE session = @s; DELETE FROM sessions WHERE name = @s;";
            cmd.Parameters.AddWithValue("@s", sessionName);
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.DeleteSession", ex);
        }
    }

    private DbDiagnosticsDto GetDbDiagnostics()
    {
        var d = Database.GetDiagnostics(runDeepCheck: true);
        return new DbDiagnosticsDto
        {
            DatabasePath = d.DatabasePath,
            DatabaseSizeBytes = d.DatabaseSizeBytes,
            FormattedSize = d.FormattedSize,
            SqliteVersion = d.SqliteVersion,
            JournalMode = d.JournalMode,
            InstalledSchemaVersion = d.InstalledSchemaVersion,
            CurrentSchemaVersion = d.CurrentSchemaVersion,
            InstalledParserVersion = d.InstalledParserVersion,
            CurrentParserVersion = d.CurrentParserVersion,
            SessionCount = d.SessionCount,
            EventCount = d.EventCount,
            ContractCount = d.ContractCount,
            FleetShipCount = d.FleetShipCount,
            PoiCount = d.PoiCount,
            ReputationCount = d.ReputationCount,
            WarehouseItemCount = d.WarehouseItemCount,
            IntegrityCheckOk = d.IntegrityCheckOk,
            IntegrityMessage = d.IntegrityMessage,
            CheckedAt = d.CheckedAt.ToString("HH:mm:ss"),
            IsSynchronous = d.InstalledParserVersion == d.CurrentParserVersion && d.InstalledSchemaVersion == d.CurrentSchemaVersion
        };
    }

    private object RepairDbStructure()
    {
        var res = Database.RepairOrUpdateStructure();
        var diag = GetDbDiagnostics();
        return new { success = res.success, message = res.message, diagnostics = diag };
    }

    private object CleanupDatabase()
    {
        var res = Database.Cleanup();
        return new
        {
            cleanedEvents = res.cleanedEvents,
            cleanedSessions = res.cleanedSessions,
            sizeBefore = Database.FormatBytes(res.sizeBefore),
            sizeAfter = Database.FormatBytes(res.sizeAfter)
        };
    }

    private object GetUnknownEventsData()
    {
        string p = UnknownEventsLogger.Path;
        var lines = new List<string>();
        if (File.Exists(p))
        {
            try
            {
                lines = File.ReadLines(p).TakeLast(300).ToList();
            }
            catch { }
        }
        return new { path = p, lines };
    }

    private object ExportEvents(string format, string? session)
    {
        try
        {
            string exportDir = Path.Combine(Settings.Dir, "exports");
            Directory.CreateDirectory(exportDir);
            string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"sclogmate_export_{timeStamp}.{format.ToLowerInvariant()}";
            string targetPath = Path.Combine(exportDir, fileName);

            var recent = Database.LoadRecentEvents(25000);
            if (!string.IsNullOrWhiteSpace(session) && session != "__all__")
            {
                recent = recent.Where(e => e.Detail != null).ToList();
            }

            if (format.Equals("json", StringComparison.OrdinalIgnoreCase))
            {
                var json = JsonSerializer.Serialize(recent, JsonOpts);
                File.WriteAllText(targetPath, json);
            }
            else
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("Zeit;Typ;Betrag;Detail;Schiff");
                foreach (var ev in recent)
                {
                    sb.Append(ev.Time.ToString("yyyy-MM-dd HH:mm:ss")).Append(';')
                      .Append(ev.KindText).Append(';')
                      .Append(ev.Amount).Append(';')
                      .Append(ev.Detail?.Replace(';', ',') ?? "").Append(';')
                      .Append(ev.Ship?.Replace(';', ',') ?? "").Append('\n');
                }
                File.WriteAllText(targetPath, sb.ToString(), System.Text.Encoding.UTF8);
            }

            return new { success = true, path = targetPath };
        }
        catch (Exception ex)
        {
            return new { success = false, error = ex.Message };
        }
    }

    private void OpenFolder(string target)
    {
        try
        {
            switch (target.ToLowerInvariant())
            {
                case "db":
                    if (File.Exists(Database.DatabaseFilePath))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = "explorer.exe", Arguments = $"/select,\"{Database.DatabaseFilePath}\"", UseShellExecute = true });
                    break;
                case "appdata":
                    if (Directory.Exists(Settings.Dir))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = Settings.Dir, UseShellExecute = true });
                    break;
                case "debug_log":
                    string dLog = Path.Combine(Settings.Dir, "SCLogMate.debug.log");
                    if (File.Exists(dLog))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = dLog, UseShellExecute = true });
                    break;
                case "unknown_log":
                    if (File.Exists(UnknownEventsLogger.Path))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = UnknownEventsLogger.Path, UseShellExecute = true });
                    break;
                case "log_folder":
                    if (!string.IsNullOrEmpty(_currentLogPath))
                    {
                        var dir = Path.GetDirectoryName(_currentLogPath);
                        if (Directory.Exists(dir))
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = dir, UseShellExecute = true });
                    }
                    break;
                case "keybinds":
                    if (Directory.Exists(MaintenanceService.LocalKeybindsBackupDir))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = MaintenanceService.LocalKeybindsBackupDir, UseShellExecute = true });
                    break;
                case "config":
                    if (Directory.Exists(MaintenanceService.LocalConfigBackupDir))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = MaintenanceService.LocalConfigBackupDir, UseShellExecute = true });
                    break;
                case "cloud":
                    var sCloud = Settings.Load();
                    if (!string.IsNullOrWhiteSpace(sCloud.CloudStoragePath) && Directory.Exists(sCloud.CloudStoragePath))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = sCloud.CloudStoragePath, UseShellExecute = true });
                    break;
                case "logbackups":
                    if (!string.IsNullOrEmpty(_currentLogPath))
                    {
                        var liveDir = Path.GetDirectoryName(_currentLogPath);
                        if (!string.IsNullOrEmpty(liveDir))
                        {
                            var backups = Path.Combine(liveDir, "logbackups");
                            if (Directory.Exists(backups))
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = backups, UseShellExecute = true });
                        }
                    }
                    break;
                default:
                    if (Directory.Exists(target) || File.Exists(target))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = target, UseShellExecute = true });
                    break;
            }
        }
        catch (Exception ex)
        {
            Logger.Error("PhotinoBridge.OpenFolder", ex);
        }
    }
}
