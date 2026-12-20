// Type definitions for Photino window.external
declare global {
  interface External {
    sendMessage?: (message: string) => void;
    receiveMessage?: (callback: (message: string) => void) => void;
  }
}

export interface IpcMessage<T = any> {
  id?: string;
  type: string;
  payload?: T;
  error?: string;
}

export interface AppStatus {
  version: string;
  isLiveWatching: boolean;
  logPath: string | null;
  activeSessionName: string | null;
  dbSessionCount: number;
  totalIncome: number;
  totalSpend: number;
  totalNet: number;
  lastEventTime: string | null;
  dbSchemaVersion?: number;
}

export interface HudTelemetry {
  isGameRunning: boolean;
  pilotName: string;
  pilotAvatarUrl?: string;
  pilotTitle?: string;
  pilotOrgName?: string;
  citizenRecord?: string;
  pilotOrgSid?: string;
  pilotOrgRank?: string;
  pilotOrgLogoUrl?: string;
  pilotEnlisted?: string;
  pilotProfileUrl?: string;
  serverRegionCode: 'EU' | 'US' | 'AUS' | 'ASIA' | 'PU' | 'OTHER' | string;
  serverRegionName: string;
  serverRegionFlag?: string;
  serverShard: string;
  serverShardNumber?: string;
  serverVersion: string;
  serverPingMs?: number | null;
  locationName: string;
  locationId?: string;
  locationConfidence?: string;
  locationSystem: string;
  locationBody: string;
  locationType: string;
  isTravelling?: boolean;
  travellingToName?: string;
  travellingToId?: string;
  travellingToSystem?: string;
  isArmistice: boolean;
  jurisdiction: string;
  shipName: string;
  shipFlightInfo: string;
  shipFlightTooltip?: string;
  balance: number;
  sessionIncome: number;
  sessionSpend: number;
  sessionNet: number;
  activeMissionTitle: string;
  activeMissionGiver: string;
  activeMissionReward: number;
  activeMissionStatus: string;
  activeMissionObjective?: string | null;
  activeMissionProgress?: string | null;
  sessionSpanText: string;
  selectedSession: string;
  telemetryConnected?: boolean;
  telemetryState?: string;
  crimeStat?: number;
  serverFps?: number | null;
  clientFps?: number | null;
  qtState?: string | null;
  qtEtaSeconds?: number | null;
  shipHealth?: number | null;
  shipShieldLevel?: number | null;
  shipMasterMode?: string | null;
  shipSpeed?: number | null;
  shipHydrogenFuel?: number | null;
  shipQuantumFuel?: number | null;
  actorHealth?: number | null;
  actorLocomotion?: string | null;
}

export interface TelemetryGaugeDto {
  current: number;
  max: number;
  ratio: number;
}

export interface TelemetryAvailabilityDto {
  enabled: boolean;
  active: boolean;
}

export interface TelemetryLocationNameDto {
  id: string;
  displayName: string;
}

export interface TelemetryVitalsDto {
  health?: TelemetryGaugeDto | null;
  oxygen?: TelemetryGaugeDto | null;
  hunger?: TelemetryGaugeDto | null;
  thirst?: TelemetryGaugeDto | null;
  bodyTemperature?: TelemetryGaugeDto | null;
  heartRate: number;
  gravity: number;
  pressure: number;
  intoxicationLevel: number;
}

export interface TelemetryEnvironmentDto {
  externalTemperature: number;
  ambientRadiationRate: number;
  breathableAtmosphere: boolean;
}

export interface TelemetryContractDto {
  revision: number;
  contractId: string;
  title: string;
  giverName: string;
  currentObjective?: string | null;
  objectivesCompleted: number;
  objectivesTotal: number;
  endsAtUnixMs?: number | null;
}

export interface TelemetryActorDto {
  playerName: string;
  uecBalance: number;
  crimeStat: number;
  locomotion: string;
  crewRole: string;
  seatName: string;
  operatorMode?: string | null;
  locationHierarchy: TelemetryLocationNameDto[];
  jurisdiction?: TelemetryLocationNameDto | null;
  armisticeZone: boolean;
  trackedContract?: TelemetryContractDto | null;
  vitals?: TelemetryVitalsDto | null;
  environment?: TelemetryEnvironmentDto | null;
}

export interface TelemetryQuantumDto {
  state: string;
  spoolRatio: number;
  calibrationRatio: number;
  destinationId?: string | null;
  destinationName?: string | null;
  etaSeconds?: number | null;
  remainingDistanceM?: number | null;
}

export interface TelemetryPowerDto {
  powerplants: boolean;
  engines: boolean;
  weapons: boolean;
  coolers: boolean;
  lifeSupport: boolean;
  gravityGenerators: boolean;
  sensors: boolean;
  shieldGenerators: boolean;
  shieldEmitters: boolean;
}

export interface TelemetryAnnunciatorsDto {
  pwr: string;
  wpn: string;
  thr: string;
  shld: string;
  cool: string;
  qdrv: string;
  radr: string;
  prox: string;
  hit: string;
  misl: string;
}

export interface TelemetryFlightInstrumentsDto {
  speed: number;
  hydrogenFuel: number;
  quantumFuel?: number | null;
  gMeterCurrent?: number | null;
  gMeterMax?: number | null;
  boostEngaged: boolean;
  boostOutput: number;
  boostReserves: number;
  boostCritical: boolean;
  altitude?: number | null;
  radarAltitude: number;
  verticalSpeed: number;
  atmosphericDensity: number;
  heading: number;
}

export interface TelemetryFlightSettingsDto {
  coupled?: TelemetryAvailabilityDto | null;
  esp?: TelemetryAvailabilityDto | null;
  gravityComp?: TelemetryAvailabilityDto | null;
  gSafe?: TelemetryAvailabilityDto | null;
  cruiseMode?: TelemetryAvailabilityDto | null;
  spacebrakeEnablesBoost: boolean;
  speedLimiter?: TelemetryAvailabilityDto | null;
  proximityAssist?: TelemetryAvailabilityDto | null;
  proximityAssistLanding?: TelemetryAvailabilityDto | null;
  stability?: TelemetryAvailabilityDto | null;
  ifcsCore?: TelemetryAvailabilityDto | null;
  advancedHudScm: boolean;
  advancedHudNav: boolean;
  advancedHudLabels: boolean;
  coursePrediction: boolean;
  windComp?: TelemetryAvailabilityDto | null;
  gSafeDisabledByBoost: boolean;
  commandBehaviour?: TelemetryAvailabilityDto | null;
  nightVision: boolean;
}

export interface TelemetryVehicleDto {
  name: string;
  className: string;
  manufacturer: string;
  type: string;
  lightsEnabled: boolean;
  health?: number | null;
  doorOpenState?: string | null;
  doorLockState?: string | null;
  shieldLevel?: number | null;
  shieldFaces: number[];
  masterMode?: string | null;
  masterModeSpooled: boolean;
  isLanded: boolean;
  gear?: string | null;
  vtol?: string | null;
  transformation?: string | null;
  power?: TelemetryPowerDto | null;
  annunciators?: TelemetryAnnunciatorsDto | null;
  quantumTravel?: TelemetryQuantumDto | null;
  instruments?: TelemetryFlightInstrumentsDto | null;
  flightSettings?: TelemetryFlightSettingsDto | null;
}

export interface TelemetryWeaponDto {
  name: string;
  isPowered: boolean;
  readyToFire: boolean;
  containedInPreset: boolean;
}

export interface TelemetryCountermeasureDto {
  type: string;
  amount: number;
}

export interface TelemetryWeaponsDto {
  presetIndex: number;
  presetName: string;
  fallbackConvergenceDistance: boolean;
  magnifiedUi: boolean;
  precisionLines: boolean;
  gimbalsLocked: boolean;
  staggeredFire: boolean;
  useLagPips: boolean;
  useSinglePips: boolean;
  useFadingPips: boolean;
  weapons: TelemetryWeaponDto[];
  countermeasures: TelemetryCountermeasureDto[];
}

export interface TelemetryAxisFeedbackDto {
  resistance: number;
  damping: number;
}

export interface TelemetryFeedbackAxesDto {
  x?: TelemetryAxisFeedbackDto | null;
  y?: TelemetryAxisFeedbackDto | null;
  z?: TelemetryAxisFeedbackDto | null;
}

export interface TelemetryForceFeedbackDto {
  angular?: TelemetryFeedbackAxesDto | null;
  linear?: TelemetryFeedbackAxesDto | null;
  gunfire: number;
  stickShaker: number;
}

export interface TelemetryDebugDto {
  fps: number;
  frameTimeMs: number;
  mainThreadMs: number;
  renderThreadMs: number;
  gpuMs?: number | null;
  vramUsedMb?: number | null;
  vramBudgetMb?: number | null;
  pingMs?: number | null;
  packetLossPercent?: number | null;
  bitsPerSecondIn?: number | null;
  bitsPerSecondOut?: number | null;
  serverFps?: number | null;
  serverMinFrameTimeMs?: number | null;
  serverMaxFrameTimeMs?: number | null;
  serverHitchCount?: number | null;
  universeTimeUnixMs: number;
  shardId?: string | null;
  shardName?: string | null;
}

export interface TelemetrySnapshotDto {
  connectionState: string;
  isConnected: boolean;
  endpoint: string;
  sdkVersion: string;
  lastError?: string | null;
  sequence: number;
  gameTimeUnixMs: number;
  streamHz: number;
  gameState: string;
  menuOpen: boolean;
  gameMode: string;
  debug?: TelemetryDebugDto | null;
  actor?: TelemetryActorDto | null;
  vehicle?: TelemetryVehicleDto | null;
  weapons?: TelemetryWeaponsDto | null;
  turretLightAmplification?: boolean | null;
  forceFeedback?: TelemetryForceFeedbackDto | null;
  recentEvents: string[];
}

export interface TriggerableActionDto {
  actionName: string;
  category: string;
  holdable: boolean;
}

export interface TriggerActionResultDto {
  success: boolean;
  status: string;
  message: string;
}

export interface PilotProfile {
  handle: string;
  citizenRecord: string;
  title: string;
  avatarUrl?: string;
  enlisted: string;
  fluency: string;
  orgName?: string;
  orgSid?: string;
  orgRank?: string;
  orgLogoUrl?: string;
  profileUrl: string;
  website?: string;
  bio?: string;
  isVerified: boolean;
}

export interface SessionSummary {
  id: number;
  name: string;
  startTime: string;
  endTime: string;
  duration: string;
  playTime?: string;
  menuTime?: string;
  playTimeSeconds?: number;
  menuTimeSeconds?: number;
  netPerHour?: number;
  crew?: string[];
  income: number;
  spend: number;
  net: number;
  sales: number;
  trade: number;
  deaths: number;
  missions: number;
  ships: string[];
  lastLocation: string;
}

export interface LogEventItem {
  id: string;
  timestamp: string;
  category: string;
  kind?: string;
  kindText?: string;
  icon?: string;
  title: string;
  description: string;
  amount?: number;
  ship?: string;
  rawText?: string;
}

export interface FinanceChartPointDto {
  time: string;
  balance: number;
  income: number;
  spend: number;
  delta: number;
  label: string;
}

export interface WarehouseItemDto {
  location: string;
  locationCode: string;
  system: string;
  parentBody: string;
  itemClass: string;
  itemName: string;
  category: string;
  quantity: number;
  lastUpdated: string;
  icon: string;
  locationDisplay: string;
}

export interface WarehouseLocationDto {
  locationName: string;
  locationCode: string;
  system: string;
  parentBody: string;
  totalItems: number;
  uniqueItemTypes: number;
  icon: string;
}

export interface FinanceOverviewDto {
  scope?: 'all' | 'current';
  totalIncome: number;
  totalSpend: number;
  totalNet: number;
  liveBalance?: number;
  totalCargoAuec?: number;
  totalCargoScu?: number;
  profitMargin?: number;
  sales: number;
  trade: number;
  missionsReward: number;
  purchases: number;
  transferIn: number;
  transferOut: number;
  ledger: LogEventItem[];
  cargo: LogEventItem[];
  topExpenses: LogEventItem[];
  topIncome?: LogEventItem[];
  timelinePoints?: FinanceChartPointDto[];
}

export interface FleetStatDto {
  shipName: string;
  flights: number;
  quantumJumps: number;
  losses: number;
  lastUsed: string;
}

export interface FleetShipDto {
  name: string;
  rawCode: string;
  manufacturer: string;
  manufacturerBadge: string;
  manufacturerColor: string;
  role: string;
  estimatedValueAuec: number;
  flightCount: number;
  quantumJumps: number;
  lossCount: number;
  lastFlown: string;
  isCurrent: boolean;
  isInHangar: boolean;
  isPledgeBought: boolean;
  pledgeValueUsd: number;
  insuranceType: string;
  acquisitionType: string;
  customNotes: string;
  pipsResult?: PipsEvaluationResult;
  livery?: string | null;
  componentsUpdatedAt?: string | null;
  components?: ScannedShipComponent[];
  imageUrl?: string | null;
  thumbnailUrl?: string | null;
}

export interface CatalogShipDto {
  name: string;
  manufacturer: string;
  role: string;
  valueAuec: number;
  pledgeUsd: number;
  defaultInsurance: string;
  pipsResult?: PipsEvaluationResult;
  components?: ScannedShipComponent[];
  imageUrl?: string | null;
  thumbnailUrl?: string | null;
}

export type ScannedShipComponentDto = ScannedShipComponent;
export type ScreenshotLoadoutResultDto = ScreenshotLoadoutResult;

export interface ServerShardDto {
  shardId: string;
  shardNumber: string;
  region: string;
  regionFlag: string;
  firstSeen?: string;
  lastSeen?: string;
  visitCount: number;
  totalSeconds: number;
  lastEndReason: string;
  rating: 'Good' | 'Avoid' | 'Neutral' | string;
  notes: string;
}

export interface FleetResponseDto {
  ships: FleetShipDto[];
  catalog: CatalogShipDto[];
  totalFleetValueAuec: number;
  totalFleetPledgeUsd: number;
  totalFlights: number;
  totalQuantumJumps: number;
  hangarCount: number;
  flownCount: number;
  asopTotalVehicles?: number | null;
  asopEntitledVehicles?: number | null;
}

export interface MissionItemDto {
  id: string;
  title: string;
  contractor: string;
  faction: string;
  missionType: string;
  baseReward: number;
  reputationGain: number;
  isIllegal: boolean;
  starSystems: string;
  blueprints: string[];
  description: string;
  isActive?: boolean;
  isCompleted?: boolean;
  stepsDone?: number;
  stepsTotal?: number;
  progressText?: string;
  time?: string;
}

export interface CampaignTierDto {
  tierLevel: number;
  minPoints: number;
  badge: string;
  reward: string;
  reached: boolean;
}

export interface CampaignSuggestionDto {
  contract: string;
  title: string;
  issuer: string;
  points: number;
  needed: number;
  done: number;
}

export interface CampaignTrackDto {
  id: string;
  name: string;
  overall: boolean;
  color: string;
  points: number;
  currentTier: number;
  nextTierPoints?: number;
  pointsToNext?: number;
  progressPercent: number;
  tiers: CampaignTierDto[];
  fastestSuggestions: CampaignSuggestionDto[];
}

export interface CampaignContractStatusDto {
  contractId: string;
  title: string;
  issuer: string;
  points: number;
  trackId: string;
  trackName: string;
  completedCount: number;
  openCount: number;
  lastCompleted?: string;
}

export interface CampaignStatusDto {
  id: string;
  title: string;
  description: string;
  tagline: string;
  icon: string;
  isActive: boolean;
  totalCompleted: number;
  totalPoints: number;
  tracks: CampaignTrackDto[];
  contracts: CampaignContractStatusDto[];
}

export interface MissionsResponseDto {
  active: MissionItemDto[];
  history: MissionItemDto[];
  catalog: MissionItemDto[];
  campaigns?: CampaignStatusDto[];
  totalCompleted?: number;
}

export interface FactionReputationDto {
  id: string;
  name: string;
  shortName: string;
  category: string;
  icon: string;
  system: string;
  description: string;
  currentXp: number;
  completedMissions: number;
  currentLevel: number;
  maxLevel: number;
  levelTitle: string;
  progressPercent: number;
  progressText: string;
  hasPrestige?: boolean;
  prestigeReward?: string;
  thresholds?: number[];
  standing?: string;
  customTitles?: string[];
}

export interface BlueprintDto {
  id: string;
  name: string;
  category: string;
  subCategory: string;
  rarity: string;
  requiredMaterials: string;
  unlockInfo: string;
  isLearned: boolean;
  learnedDate?: string;
  source?: string;
}

export interface CategoryCoverage {
  name: string;
  icon: string;
  total: number;
  learned: number;
  percent: number;
}

export interface RarityCoverage {
  rarity: string;
  color: string;
  total: number;
  learned: number;
  percent: number;
}

export interface BlueprintGapItem {
  id: string;
  name: string;
  category: string;
  subCategory: string;
  rarity: string;
  rarityColor: string;
  unlockInfo: string;
  requiredMaterials: string;
}

export interface SpecializationProgress {
  title: string;
  role: string;
  icon: string;
  total: number;
  learned: number;
  percent: number;
  focus: string;
}

export interface BlueprintCoverageReport {
  total: number;
  learned: number;
  missing: number;
  percent: number;
  categories: CategoryCoverage[];
  rarities: RarityCoverage[];
  topGaps: BlueprintGapItem[];
  specializations: SpecializationProgress[];
}

export interface ScmdbImportResult {
  success: boolean;
  error?: string;
  toImport: string[];
  toImportCount: number;
  alreadyOwnedCount: number;
  unrecognized: string[];
  unrecognizedCount: number;
  skippedNotCompleted: number;
  malformed: number;
  missionCount: number;
  version: number;
  exportedAt?: string;
  newerVersion: boolean;
  applied: boolean;
  newlyImportedCount: number;
}

export interface ScmdbExportResult {
  success: boolean;
  json: string;
  learnedCount: number;
  totalCount: number;
}

export interface LoadoutSlotDto {
  slotKey: string;
  slotName: string;
  icon: string;
  itemName: string;
  rawClass?: string;
  armorClass: string;
  damageReduction: number;
  tempRange: string;
  badgeColor: string;
  isEquipped: boolean;
  lastEquipped?: string;
}

export interface StarmapObjectDto {
  id: string;
  name: string;
  system: string;
  parentId?: string;
  type: string;
  orbitRadius: number;
  orbitAngleDeg: number;
  colorHex: string;
  size: number;
  hasArmistice: boolean;
  jurisdiction: string;
  securityLevel: string;
  specialization: string;
  resources: string;
  description: string;
  targetSystem?: string;
  relX: number;
  relY: number;
}

export interface CommunityStatusDto {
  isEnabled: boolean;
  commoditiesCount: number;
  shipsCount: number;
  itemsCount: number;
  blueprintsCount: number;
  partsCount: number;
  dump?: string | null;
  dumpBuild?: string | null;
  fetchedAt?: string | null;
  isStale?: boolean;
  gameBuild?: string | null;
}

export interface QuantumDriveDto {
  name: string;
  sizeClass: string;
  topSpeedKmS: number;
  displayText: string;
}

export interface QuantumRouteResultDto {
  fromId: string;
  fromName: string;
  toId: string;
  toName: string;
  driveName: string;
  distKm: number;
  distGm: number;
  flightTimeSeconds: number;
  flightTimeFormatted: string;
}

export interface StarmapResponseDto {
  currentSystem: string;
  objects: StarmapObjectDto[];
  drives: QuantumDriveDto[];
}

export interface PlaceItemDto {
  id: string;
  name: string;
  system: string;
  parentBody: string;
  type: string;
  icon: string;
  securityLevel: string;
  hasArmistice: boolean;
  specialization: string;
  description: string;
}

export interface FlightTimelineItemDto {
  id: string;
  time: string;
  relativeTime: string;
  kind: string;
  title: string;
  subtitle: string;
  ship?: string;
  location?: string;
  isMajor: boolean;
}

export interface FlightShipStatDto {
  ship: string;
  sorties: number;
  flightMinutes: number;
  flightTimeText: string;
}

export interface FlightRecorderDto {
  totalDistanceGm: number;
  totalDistanceKm: number;
  totalDistanceText: string;
  flightDurationText: string;
  seatFlightDurationText?: string;
  inGameDurationText?: string;
  menuDurationText?: string;
  quantumJumps: number;
  sortieCount: number;
  shipLosses: number;
  visitedBodies: string[];
  usedShips: string[];
  shipStats?: FlightShipStatDto[];
  crew?: string[];
  timeline: FlightTimelineItemDto[];
}

export interface PoiDistanceInfo {
  id: number;
  name: string;
  category: string;
  body: string;
  distanceMeters: number;
  formattedDistance: string;
}

export interface CopiedLocationReading {
  x: number;
  y: number;
  z: number;
  timestamp: string;
  rawText: string;
  detectedSystem: string;
  nearestPois: PoiDistanceInfo[];
  savedPoiId?: number | null;
  savedPoiName?: string | null;
}

export interface UserPoiDto {
  id: number;
  system: string;
  body: string;
  name: string;
  notes: string;
  category: string;
  color: string;
  createdAt: string;
  posX?: number | null;
  posY?: number | null;
  posZ?: number | null;
  hasCoordinates: boolean;
  coordinatesFormatted: string;
  distanceFormatted?: string | null;
}

export interface MiningHaulDto {
  id: number;
  sessionId?: string | null;
  materialName: string;
  scuQuantity: number;
  refineryLocation: string;
  method: string;
  yieldPercent: number;
  costAuec: number;
  submittedAt: string;
  readyAt: string;
  durationSeconds: number;
  remainingSeconds: number;
  isTimerCompleted: boolean;
  status: string; // Refining, Ready, Collected, Sold
  yieldScu: number;
  soldAuec: number;
}

export interface TradeRouteDto {
  id: string;
  commodity: string;
  origin: string;
  destination: string;
  system: string;
  buyPricePerScu: number;
  sellPricePerScu: number;
  profitPerScu: number;
  roiPercent: number;
  maxScu: number;
  investmentAuec: number;
  totalProfitAuec: number;
  riskLevel: string;
  distanceGm: number;
  profitPerGm: number;
  boxCount: number;
  autoLoadFee: number;
  autoLoadSeconds: number;
  boxBreakdown: string;
  originHasDock?: boolean;
  destinationHasDock?: boolean;
  dockWarning?: string | null;
  priceBadge?: string | null;
  priceBadgeTooltip?: string | null;
  priceState?: string;
  sctBuyPrice?: number | null;
  sctSellPrice?: number | null;
}

export interface LoadingDockDto {
  starmapId: string;
  code: string;
  displayName: string;
  system: string;
  body: string;
  hasExternalCollar: boolean;
  supportsAutoLoad: boolean;
}

export interface CargoShipDefDto {
  id: string;
  name: string;
  manufacturer: string;
  totalScu: number;
  maxContainerScu: number;
  padSize: string;
  requiresDockingCollar: boolean;
  canLandPlanetside: boolean;
  cargoAccessType: string;
  notes: string;
}

export interface ShipConstraintEvaluationDto {
  isCompatible: boolean;
  originHasDock: boolean;
  destinationHasDock: boolean;
  shipFound: boolean;
  ship?: CargoShipDefDto;
  warnings: string[];
  notices: string[];
}

export interface SctMarketStatusDto {
  totalListings: number;
  droppedOutliers: number;
  lastFetchedUtc: string;
}

export interface SalvagePriceSummaryDto {
  materialName: string;
  category: string;
  bestSellLocation: string;
  bestSellPricePerScu: number;
  avgSellPricePerScu: number;
  system: string;
  priceBadge?: string | null;
  priceState?: string;
}

export interface CombatCategoryStatDto {
  label: string;
  count: number;
  percent: number;
  color: string;
}

export interface DangerZoneDto {
  location: string;
  system: string;
  incidentCount: number;
  deaths: number;
  shipLosses: number;
  threatLevel: string;
}

export interface CasualtyIncidentDto {
  id: string;
  timestamp: string;
  session: string;
  type: string;
  title: string;
  detail: string;
  ship?: string;
  location: string;
  estimatedCostAuec: number;
}

export interface CombatAnalyticsDto {
  totalKills: number;
  totalDeaths: number;
  kdRatio: number;
  shipLosses: number;
  medRespawns: number;
  estimatedKitLossAuec: number;
  estimatedShipClaimLossAuec: number;
  estimatedTotalLossAuec: number;
  deathCauses: CombatCategoryStatDto[];
  dangerZones: DangerZoneDto[];
  recentCasualties: CasualtyIncidentDto[];
}

export interface MarketCommodityDto {
  name: string;
  category: string;
  tier: string;
  avgBuyPrice: number;
  avgSellPrice: number;
  margin: number;
  bestBuyLocation: string;
  bestSellLocation: string;
}

export interface KeybindBackupItemDto {
  name: string;
  folderPath: string;
  createdAt: string;
  fileCount: number;
  locationType: string;
  sizeFormatted: string;
}

export interface ConfigBackupItemDto {
  name: string;
  filePath: string;
  createdAt: string;
  locationType: string;
  sizeFormatted: string;
}

export interface ToolsStatusDto {
  shaderCacheMb: number;
  crashDumpsMb: number;
  userCfgPath: string;
  userCfgExists: boolean;
  userCfgContent: string;
  totalRamGb: number;
  ramStatus: string;
  driveName: string;
  driveType?: string;
  freeDiskGb: number;
  pagefileStatus: string;
  keybindBackups: string[];
  cloudStoragePath?: string;
  cloudAutoDetected?: boolean;
  autoCloudSyncEnabled?: boolean;
  cloudLogCount?: number;
  cloudLastBackupTime?: string;
  keybindItems?: KeybindBackupItemDto[];
  configBackups?: ConfigBackupItemDto[];
  keybindsDir?: string;
  configDir?: string;
  cpuModel?: string;
  cpuLogicalCores?: number;
  gpuModel?: string;
  gpuVramMb?: string;
  gpuDriverVersion?: string;
  displayResolution?: string;
  windowsVersion?: string;
  cpuBenchmark?: string;
  gpuBenchmark?: string;
  performanceIndexCpu?: string;
  performanceIndexGpu?: string;
  psoCacheGenTime?: string;
  dataCoreLoadTime?: string;
  screenshotCount?: number;
  screenshotSizeMb?: number;
  screenshotFolder?: string | null;
}

export interface ScreenshotItemDto {
  fileName: string;
  filePath: string;
  fileSizeBytes: number;
  sizeFormatted: string;
  lastModified: string;
  lastModifiedFormatted: string;
  category: 'loadout' | 'reputation' | 'contract' | 'blank' | 'other' | 'unscanned';
  categoryLabel: string;
  details: string;
}

export interface ScreenshotCleanupStatusDto {
  folderPath: string;
  folderExists: boolean;
  totalCount: number;
  totalSizeMb: number;
  totalSizeFormatted: string;
  loadoutCount: number;
  loadoutSizeMb: number;
  reputationCount: number;
  reputationSizeMb: number;
  contractCount: number;
  contractSizeMb: number;
  blankCount: number;
  blankSizeMb: number;
  otherCount: number;
  otherSizeMb: number;
  items: ScreenshotItemDto[];
}

export interface ScreenshotDeleteResultDto {
  success: boolean;
  deletedCount: number;
  freedBytes: number;
  freedSizeFormatted: string;
  message: string;
  status: ScreenshotCleanupStatusDto;
}

export interface ScanRegionDto {
  x: number;
  y: number;
  width: number;
  height: number;
}

export interface OcrRegionsConfig {
  walletRegion: ScanRegionDto | null;
  contractRegion: ScanRegionDto | null;
  rsScanRegion: ScanRegionDto | null;
  refineryRegion?: ScanRegionDto | null;
  defaultWalletRegion: ScanRegionDto;
  defaultContractRegion: ScanRegionDto;
  defaultRsRegion: ScanRegionDto;
  defaultRefineryRegion?: ScanRegionDto;
  screenWidth: number;
  screenHeight: number;
  isWalletScanBoxVisible: boolean;
  isContractScanBoxVisible: boolean;
}

export interface OcrTestResult {
  success: boolean;
  target: string;
  recognizedText: string;
  extractedValue?: number | null;
  durationMs: number;
  region?: ScanRegionDto;
  error?: string;
  details?: any;
}

export interface RefineryStationDto {
  id: string;
  name: string;
  system: string;
  locationType: string;
  description: string;
  materialYieldBonuses: Record<string, number>;
  preferredMethods: string[];
  hasArmistice: boolean;
}

export interface RefineryMethodDto {
  name: string;
  displayName: string;
  baseYield: number;
  timeMultiplier: number;
  costMultiplier: number;
  speedRating: string;
  costRating: string;
  description: string;
}

export interface RefineryCatalogDto {
  stations: RefineryStationDto[];
  methods: RefineryMethodDto[];
  stationNames: string[];
  materials: string[];
  methodNames: string[];
}

export interface RefineryScanResultDto {
  success: boolean;
  error?: string;
  recognizedText?: string;
  ordersFound: number;
  ordersSaved: number;
  orders: Array<{
    materialName: string;
    scuQuantity: number;
    refineryLocation: string;
    method: string;
    yieldPercent: number;
    costAuec: number;
    remainingSeconds: number;
    status: string;
    rawMatchedText: string;
  }>;
}

export interface SettingsDto {
  logPath?: string;
  uexApiKey?: string;
  overlayEnabled: boolean;
  overlayOpacity: number;
  toastEnabled: boolean;
  toastBlueprintEnabled: boolean;
  toastMissionEnabled: boolean;
  toastReputationEnabled: boolean;
  toastRefineryEnabled: boolean;
  toastElevatorEnabled: boolean;
  toastShipDestructionEnabled: boolean;
  auroraInstalled?: boolean;
  auroraPath?: string;
  auroraCustomPath?: string;
  auroraIntegrationEnabled: boolean;
  auroraVolume: number;
  auroraShipGreetings?: boolean;
  auroraBlueprints?: boolean;
  auroraSafetyZones?: boolean;
  auroraRestrictedZones?: boolean;
  auroraMonitoredSpace?: boolean;
  auroraJurisdictions?: boolean;
  auroraQuantumArrival?: boolean;
  auroraPlayerDeath?: boolean;
  auroraServerErrors?: boolean;
  auroraAtcAndLanding?: boolean;
  auroraMaintenance?: boolean;
  auroraDestinations?: boolean;
  auroraShipSystems?: boolean;
  walletRegion?: ScanRegionDto | null;
  contractRegion?: ScanRegionDto | null;

  // Wipe-Filter Settings
  wipeFilterEnabled?: boolean;
  wipeDateString?: string;
  wipeFilterMoney?: boolean;
  wipeFilterContracts?: boolean;
  wipeFilterFleet?: boolean;
  wipeFilterBlueprints?: boolean;

  // General & System
  selectedFontFamily?: string;
  appLanguage?: string;
  minimizeToTrayOnClose?: boolean;
  autostartEnabled?: boolean;
  debugMode?: boolean;
  hotasProfilerEnabled?: boolean;

  // Star Citizen SDK 5.0.0 Telemetry gRPC API Settings
  telemetryEnabled?: boolean;
  telemetryHost?: string;
  telemetryPort?: number;
  telemetryPassphraseConfigured?: boolean;
  telemetryPassphrase?: string;
  telemetryStreamIntervalMs?: number;
  telemetryDebugInfoEnabled?: boolean;
  telemetryActionsEnabled?: boolean;
}

export interface HotasCurveDto {
  option: string;
  optionLabel: string;
  exponent?: number | null;
  inverted: boolean;
}

export interface HotasDeviceDto {
  instance: number;
  deviceKey: string;
  product?: string;
  guid?: string;
  vendorName?: string;
  usbVid?: string;
  usbPid?: string;
  deadzones: Record<string, number>;
  curves: HotasCurveDto[];
  bindingCount: number;
  isConnected: boolean;
  connectedIndex?: number | null;
  connectedProduct?: string;
  isSwappedWith?: number | null;
}

export interface HotasBindingDto {
  actionMap: string;
  actionMapLabel: string;
  category: string;
  action: string;
  actionLabel: string;
  rawInput: string;
  deviceKey: string;
  deviceType: string;
  instance: number;
  control: string;
  controlLabel: string;
  activationMode?: string;
  multiTap?: number;
}

export interface HotasConnectedLogDeviceDto {
  logIndex: number;
  expectedInstance: number;
  product: string;
  guid: string;
  timestamp: string;
}

export interface HotasStatusDto {
  enabled: boolean;
  actionMapsFound: boolean;
  actionMapsPath?: string;
  profileName: string;
  devices: HotasDeviceDto[];
  logDevices: HotasConnectedLogDeviceDto[];
  hasMismatch: boolean;
  mismatchDescription?: string;
  suggestedConsoleCommand?: string;
  totalBindingsCount: number;
  joystickBindingsCount: number;
  lastBackupFolder?: string;
  bindings: HotasBindingDto[];
}

export interface HotasSwapResultDto {
  success: boolean;
  message: string;
  backupFolder?: string;
  status?: HotasStatusDto;
}

export interface DetectedPath {
  path: string;
  channel: string;
  lastModified: string;
  sizeBytes: number;
  isCurrent: boolean;
}

export interface LogStatus {
  currentLogPath: string | null;
  channel: string;
  exists: boolean;
  sizeBytes: number;
  formattedSize: string;
  lastModified: string | null;
  isLiveWatching: boolean;
  activeSession: string;
  detectedPaths: DetectedPath[];
  backupsCount: number;
  archiveCount: number;
  parserVersion: number;
  schemaVersion: number;
}

export interface ScanProgress {
  current: number;
  total: number;
  percent: number;
  currentFileName: string;
  isCompleted: boolean;
  indexedSessions?: number;
  totalEvents?: number;
  isDbUpdate?: boolean;
  updateReason?: string;
}

export interface UpdateInfoDto {
  updateAvailable: boolean;
  currentVersion: string;
  newVersion: string;
  releaseNotes?: string;
  htmlUrl?: string;
}

export interface DbDiagnostics {
  databasePath: string;
  databaseSizeBytes: number;
  formattedSize: string;
  sqliteVersion: string;
  journalMode: string;
  installedSchemaVersion: number;
  currentSchemaVersion: number;
  installedParserVersion: number;
  currentParserVersion: number;
  sessionCount: number;
  eventCount: number;
  contractCount: number;
  fleetShipCount: number;
  poiCount: number;
  reputationCount: number;
  warehouseItemCount: number;
  integrityCheckOk: boolean;
  integrityMessage: string;
  checkedAt: string;
  isSynchronous: boolean;
}

export interface UnknownEventsData {
  path: string;
  lines: string[];
}

export interface WikiStoreLocation {
  storeName: string;
  location: string;
  priceAuec: number;
  rentPrice1dAuec?: number | null;
}

export interface WikiInfo {
  name: string;
  category: string;
  manufacturer: string;
  role: string;
  type: string;
  focus: string;
  size: string;
  crewMin?: number | null;
  crewMax?: number | null;
  cargoScu?: number | null;
  quantumFuel?: number | null;
  length?: number | null;
  beam?: number | null;
  height?: number | null;
  mass?: number | null;
  descriptionDe: string;
  descriptionEn: string;
  bestDescription: string;
  descriptionHeader: string;
  imageUrl: string;
  thumbnailUrl: string;
  localImageBase64?: string;
  webUrl: string;
  pledgeUrl: string;
  msrp?: number | null;
  productionStatus: string;
  specs: Record<string, string>;
  storeLocations: WikiStoreLocation[];
}

export interface GunVelocityInfo {
  gunName: string;
  speedMps: number;
  ammoType: string;
  category: string;
}

export interface PipsEvaluationResult {
  pipCount: number;
  isSynchronized: boolean;
  speedsMps: number[];
  speedSpreadMps: number;
  rating: 'Perfect' | 'Compatible' | 'SplitPips' | 'NoGuns';
  summaryBadge: string;
  advice: string;
  guns: GunVelocityInfo[];
}

export interface ScannedShipComponent {
  slotType: string;
  slotLabel: string;
  componentName: string;
}

export interface ScreenshotLoadoutResult {
  success: boolean;
  shipName?: string;
  livery?: string;
  components: ScannedShipComponent[];
  sourceFile?: string;
  message?: string;
}

export interface ShipComparisonSideDto {
  name: string;
  manufacturer: string;
  manufacturerBadge: string;
  manufacturerColor: string;
  role: string;
  pledgeValueUsd: number;
  estimatedValueAuec: number;
  defaultInsurance: string;
  isInHangar: boolean;
  acquisitionType: string;
  padSize: string;
  totalScu: number;
  maxContainerScu: number;
  cargoAccessType: string;
  canLandPlanetside: boolean;
  requiresDockingCollar: boolean;
  length?: number | null;
  beam?: number | null;
  height?: number | null;
  mass?: number | null;
  crewMin?: number | null;
  crewMax?: number | null;
  quantumFuel?: number | null;
  imageUrl?: string | null;
  flightCount: number;
  quantumJumps: number;
  lossCount: number;
  lastFlown: string;
  pipsResult?: PipsEvaluationResult | null;
  storeLocations: WikiStoreLocation[];
}

export interface ShipComparisonDataDto {
  shipA?: ShipComparisonSideDto | null;
  shipB?: ShipComparisonSideDto | null;
}

// -------------------------------------------------------------
// Mining & Rock-Cracking DTOs
// -------------------------------------------------------------
export interface MiningModifiersDto {
  instability: number;
  windowSize: number;
  resistance: number;
  shatterDamage: number;
  clusterFactor: number;
  windowRate: number;
  catastrophicRate: number;
}

export interface MiningLaserDto {
  id: string;
  name: string;
  size: number;
  power: number;
  extractionPower: number;
  filterModifier: number;
  throttleMinimum: number;
  slots: number;
  manufacturer: string;
  modifiers: MiningModifiersDto;
  description: string;
}

export interface MiningModuleDto {
  id: string;
  name: string;
  type: string;
  powerMultiplier: number;
  extractionMultiplier: number;
  charges: number;
  lifetimeSeconds: number;
  modifiers: MiningModifiersDto;
  description: string;
}

export interface MiningGadgetDto {
  id: string;
  name: string;
  modifiers: MiningModifiersDto;
  description: string;
}

export interface RockPresetDto {
  name: string;
  mineral: string;
  massKg: number;
  resistance: number;
  instability: number;
}

export interface MiningEquipmentResponseDto {
  lasers: MiningLaserDto[];
  modules: MiningModuleDto[];
  gadgets: MiningGadgetDto[];
  presets: RockPresetDto[];
}

export interface LaserAlternativeDto {
  laserId: string;
  name: string;
  power: number;
  powerDelivered: number;
  ratio: number;
  verdict: 'solo' | 'gadget' | 'crew' | 'none';
  maxCrackableMassKg: number;
  effectiveResistancePercent: number;
}

export interface CrackVerdictResultDto {
  powerDelivered: number;
  powerRequired: number;
  ratio: number;
  verdict: 'solo' | 'gadget' | 'crew' | 'none';
  verdictTitle: string;
  verdictBadge: string;
  verdictColor: string;
  effectiveResistancePercent: number;
  effectiveInstabilityPercent: number;
  windowPercent: number;
  maxCrackableMassKg: number;
  energyCapacity: number;
  energyDecayPerSecond: number;
  notes: string[];
  alternatives: LaserAlternativeDto[];
}

export interface LaserHeadSelectionDto {
  laserId: string;
  moduleIds?: string[];
}

export interface RockCrackRequestDto {
  massKg: number;
  resistancePercent: number;
  instabilityPercent: number;
  mineralName?: string;
  heads: LaserHeadSelectionDto[];
  gadgetId?: string;
}

// -------------------------------------------------------------
// Cargo-Fit & Grid Packer DTOs
// -------------------------------------------------------------
export interface PlacedCrateDto {
  scu: number;
  x: number;
  y: number;
  z: number;
  dimX: number;
  dimY: number;
  dimZ: number;
}

export interface GridPackingResultDto {
  gridName: string;
  gridWidthCells: number;
  gridLengthCells: number;
  gridHeightCells: number;
  capacityScu: number;
  usedScu: number;
  freeScu: number;
  placedCrates: PlacedCrateDto[];
}

export interface FleetFitMatchDto {
  shipName: string;
  fits: boolean;
  totalCapacityScu: number;
  placedScu: number;
  freeScu: number;
  statusBadge: string;
  statusColor: string;
  notes?: string | null;
}

export interface CargoFitResultDto {
  fits: boolean;
  shipName: string;
  requestedTotalScu: number;
  totalCapacityScu: number;
  totalPlacedScu: number;
  remainingFreeScu: number;
  leftoverCrates: Record<string, number>;
  rejectionReasons: string[];
  grids: GridPackingResultDto[];
  compatibleFleetShips: FleetFitMatchDto[];
}

export interface HaulingJobItemDto {
  id: string;
  title: string;
  pickupLocation: string;
  deliveryLocation: string;
  scu: number;
  commodity: string;
  rewardAuec: number;
  contractor: string;
  isEnabled: boolean;
}

export interface HaulingWaypointCargoDetailDto {
  jobId: string;
  jobTitle: string;
  commodity: string;
  scuDelta: number;
  actionType: string;
}

export interface HaulingWaypointDto {
  stepIndex: number;
  location: string;
  celestialBody: string;
  system: string;
  action: 'Pickup' | 'Delivery' | 'Combined' | string;
  deltaScu: number;
  currentLoadScu: number;
  capacityScu: number;
  fillPercentage: number;
  isOverloaded: boolean;
  overloadAmountScu: number;
  cargoDetails: HaulingWaypointCargoDetailDto[];
  distanceToNextGm: number;
  estimatedQtMinutes: number;
}

export interface HaulingChainedRouteResultDto {
  shipName: string;
  shipCapacityScu: number;
  totalJobs: number;
  totalWaypoints: number;
  totalRewardAuec: number;
  totalScuMoved: number;
  peakLoadScu: number;
  peakFillPercentage: number;
  isFeasible: boolean;
  totalDistanceGm: number;
  estimatedTotalQtMinutes: number;
  waypoints: HaulingWaypointDto[];
  warnings: string[];
  peakBoxBreakdown: Record<number, number>;
}

export interface PluginSidebarDto {
  label: string;
  icon?: string;
  group?: string;
  order?: number;
}

export interface PluginDto {
  id: string;
  name: string;
  version: string;
  author: string;
  description?: string;
  homepage?: string;
  entry: string;
  backendDll?: string;
  permissions?: string[];
  sidebar?: PluginSidebarDto;
  enabled: boolean;
  hasBackend: boolean;
  pluginDirectory: string;
}

export interface GetPluginsResultDto {
  plugins: PluginDto[];
  serverPort: number;
  pluginsDirectory: string;
}

type EventListener = (payload: any) => void;

class PhotinoBridge {
  private isAvailable: boolean = false;
  private eventListeners: Map<string, Set<EventListener>> = new Map();
  private pendingRequests: Map<string, { resolve: (val: any) => void; reject: (err: any) => void; timeout: any }> = new Map();

  constructor() {
    this.init();
  }

  private init() {
    if (typeof window !== 'undefined' && window.external && typeof window.external.sendMessage === 'function') {
      this.isAvailable = true;

      // Register receiver
      if (typeof window.external.receiveMessage === 'function') {
        window.external.receiveMessage((rawMessage: string) => {
          this.handleIncomingMessage(rawMessage);
        });
      }

      // Send client_ready handshake signal to C# backend
      try {
        window.external.sendMessage(JSON.stringify({ type: 'client_ready' }));
      } catch (err) {
        console.error('Failed to send client_ready signal:', err);
      }
    } else {
      console.warn('[PhotinoBridge] Not running inside Photino WebView. Operating in standalone/mock mode.');
    }
  }

  private handleIncomingMessage(raw: string) {
    try {
      const msg: IpcMessage = JSON.parse(raw);

      // Handle response to a pending request
      if (msg.id && this.pendingRequests.has(msg.id)) {
        const req = this.pendingRequests.get(msg.id)!;
        clearTimeout(req.timeout);
        this.pendingRequests.delete(msg.id);

        if (msg.error) {
          req.reject(new Error(msg.error));
        } else {
          req.resolve(msg.payload);
        }
        return;
      }

      // Handle event broadcast
      const listeners = this.eventListeners.get(msg.type);
      if (listeners) {
        listeners.forEach((fn) => fn(msg.payload));
      }
    } catch (e) {
      console.error('[PhotinoBridge] Failed to parse incoming message:', e, raw);
    }
  }

  public get isConnected(): boolean {
    return this.isAvailable;
  }

  /** Send a command to C# and await a response */
  public sendRequest<TResponse = any, TPayload = any>(type: string, payload?: TPayload, timeoutMs = 12000): Promise<TResponse> {
    return new Promise((resolve, reject) => {
      const id = `${Date.now()}_${Math.random().toString(36).substring(2, 9)}`;

      if (!this.isAvailable) {
        // Fallback / mock data when opened directly in browser without C# backend
        return this.handleMockRequest(type, payload).then(resolve).catch(reject);
      }

      const timeout = setTimeout(() => {
        if (this.pendingRequests.has(id)) {
          this.pendingRequests.delete(id);
          reject(new Error(`Photino IPC timeout after ${timeoutMs}ms for ${type}`));
        }
      }, timeoutMs);

      this.pendingRequests.set(id, { resolve, reject, timeout });

      const msg: IpcMessage<TPayload> = { id, type, payload };
      window.external.sendMessage!(JSON.stringify(msg));
    });
  }

  /** Shorthand for sendRequest */
  public send<TResult = any, TPayload = any>(type: string, payload?: TPayload): Promise<TResult> {
    return this.sendRequest<TResult, TPayload>(type, payload);
  }

  /** Fire-and-forget notification to C# */
  public postMessage<TPayload = any>(type: string, payload?: TPayload) {
    if (!this.isAvailable) {
      console.log(`[Photino Mock Send] ${type}:`, payload);
      return;
    }
    const msg: IpcMessage<TPayload> = { type, payload };
    window.external.sendMessage!(JSON.stringify(msg));
  }

  /** Subscribe to events broadcast from C# */
  public on<T = any>(type: string, listener: (payload: T) => void): () => void {
    if (!this.eventListeners.has(type)) {
      this.eventListeners.set(type, new Set());
    }
    this.eventListeners.get(type)!.add(listener);

    // Return unbind function
    return () => {
      this.eventListeners.get(type)?.delete(listener);
    };
  }

  public checkUpdate(): Promise<UpdateInfoDto> {
    return this.sendRequest<UpdateInfoDto>('check_update');
  }

  public applyUpdate(): Promise<{ success: boolean; message?: string }> {
    return this.sendRequest<{ success: boolean; message?: string }>('apply_update');
  }

  public openExternalUrl(url: string): void {
    this.send('open_external_url', { url });
  }

  public getPilotDossier(handle?: string): Promise<PilotProfile> {
    return this.sendRequest<PilotProfile>('get_pilot_dossier', { handle });
  }

  public lookupWiki(query: string): Promise<WikiInfo | null> {
    return this.sendRequest<WikiInfo | null>('lookup_wiki', { query });
  }

  public searchWiki(query: string, category?: string, limit = 25): Promise<WikiInfo[]> {
    return this.sendRequest<WikiInfo[]>('search_wiki', { query, category, limit });
  }

  public getWikiSpecs(name: string): Promise<WikiInfo | null> {
    return this.sendRequest<WikiInfo | null>('get_wiki_specs', { name });
  }

  public syncWikiCache(): Promise<{ success: boolean; count: number; message: string }> {
    return this.sendRequest<{ success: boolean; count: number; message: string }>('sync_wiki_cache');
  }

  public getWikiCacheStatus(): Promise<{ vehicleCount: number }> {
    return this.sendRequest<{ vehicleCount: number }>('get_wiki_cache_status');
  }

  public evaluateShipPips(shipName?: string, guns?: string[]): Promise<PipsEvaluationResult> {
    return this.sendRequest<PipsEvaluationResult>('evaluate_ship_pips', { shipName, guns });
  }

  public getShipComparisonData(shipA: string, shipB: string): Promise<ShipComparisonDataDto> {
    return this.sendRequest<ShipComparisonDataDto>('get_ship_comparison_data', { shipA, shipB });
  }

  public scanScreenshotLoadout(filePath?: string, targetShipName?: string, timeoutMs = 90000): Promise<ScreenshotLoadoutResult> {
    return this.sendRequest<ScreenshotLoadoutResult>('scan_screenshot_loadout', { filePath, targetShipName }, timeoutMs);
  }

  public scanClipboardLoadout(targetShipName?: string, timeoutMs = 90000): Promise<ScreenshotLoadoutResult> {
    return this.sendRequest<ScreenshotLoadoutResult>('scan_clipboard_loadout', { targetShipName }, timeoutMs);
  }

  public clearShipComponents(shipName: string): Promise<FleetResponseDto> {
    return this.sendRequest<FleetResponseDto>('clear_ship_components', { shipName });
  }

  public toggleScreenshotWatcher(enabled: boolean, folder?: string): Promise<{ isWatching: boolean; folder?: string }> {
    return this.sendRequest<{ isWatching: boolean; folder?: string }>('toggle_screenshot_watcher', { enabled, folder });
  }

  public getScreenshotCleanupStatus(folder?: string, autoScan = true): Promise<ScreenshotCleanupStatusDto> {
    return this.sendRequest<ScreenshotCleanupStatusDto>('get_screenshot_cleanup_status', { folder, autoScan });
  }

  public cleanupScreenshots(
    mode: 'all' | 'reputation' | 'loadout' | 'contract' | 'blank' | 'other' | 'selected',
    filePaths?: string[],
    folder?: string
  ): Promise<ScreenshotDeleteResultDto> {
    return this.sendRequest<ScreenshotDeleteResultDto>('cleanup_screenshots', { mode, filePaths, folder });
  }

  public openScreenshotFolder(folder?: string): Promise<{ success: boolean }> {
    return this.sendRequest<{ success: boolean }>('open_screenshot_folder', { folder });
  }

  public getSanitizedDiagnosticSummary(): Promise<{ summary: string }> {
    return this.sendRequest<{ summary: string }>('get_sanitized_diagnostic_summary');
  }

  public getSanitizedBugReport(): Promise<{ report: string }> {
    return this.sendRequest<{ report: string }>('get_sanitized_bug_report');
  }

  public getServerShards(): Promise<ServerShardDto[]> {
    return this.sendRequest<ServerShardDto[]>('get_server_shards');
  }

  public updateShardRatingAndNotes(shardId: string, rating: string, notes: string): Promise<ServerShardDto[]> {
    return this.sendRequest<ServerShardDto[]>('update_shard_rating_and_notes', { shardId, rating, notes });
  }

  public getCommunityStatus(): Promise<CommunityStatusDto> {
    return this.sendRequest<CommunityStatusDto>('get_community_status');
  }

  public syncCommunityData(): Promise<{ success: boolean; message: string; count: number; dump?: string; dumpBuild?: string; fetchedAt?: string }> {
    return this.sendRequest('sync_community_data');
  }

  public clearCommunityData(): Promise<{ success: boolean; error?: string }> {
    return this.sendRequest('clear_community_data');
  }

  public getMiningEquipment(): Promise<MiningEquipmentResponseDto> {
    return this.sendRequest<MiningEquipmentResponseDto>('get_mining_equipment');
  }

  public calculateRockCrack(req: RockCrackRequestDto): Promise<CrackVerdictResultDto> {
    return this.sendRequest<CrackVerdictResultDto>('calculate_rock_crack', req);
  }

  public calculateCargoFit(shipName: string, crates: Record<number, number>): Promise<CargoFitResultDto> {
    return this.sendRequest<CargoFitResultDto>('calculate_cargo_fit', { shipName, crates });
  }

  public calculateHaulingChain(shipName: string, jobs: HaulingJobItemDto[], optimizeOrder: boolean = true): Promise<HaulingChainedRouteResultDto> {
    return this.sendRequest<HaulingChainedRouteResultDto>('calculate_hauling_chain', { shipName, jobs, optimizeOrder });
  }

  public getHaulingPresets(presetKey: string = 'hurston_express'): Promise<HaulingJobItemDto[]> {
    return this.sendRequest<HaulingJobItemDto[]>('get_hauling_presets', { presetKey });
  }

  public getActiveHaulingJobs(): Promise<HaulingJobItemDto[]> {
    return this.sendRequest<HaulingJobItemDto[]>('get_active_hauling_jobs');
  }

  public getPlugins(): Promise<GetPluginsResultDto> {
    return this.sendRequest<GetPluginsResultDto>('get_plugins');
  }

  public togglePlugin(pluginId: string, enabled: boolean): Promise<{ success: boolean }> {
    return this.sendRequest<{ success: boolean }>('toggle_plugin', { pluginId, enabled });
  }

  public reloadPlugins(): Promise<GetPluginsResultDto> {
    return this.sendRequest<GetPluginsResultDto>('reload_plugins');
  }

  public openPluginsFolder(): Promise<{ success: boolean }> {
    return this.sendRequest<{ success: boolean }>('open_plugins_folder');
  }

  public pluginRpc<T = any>(pluginId: string, action: string, payload?: any): Promise<{ success: boolean; result?: T; error?: string }> {
    return this.sendRequest<{ success: boolean; result?: T; error?: string }>('plugin_rpc', { pluginId, action, payload });
  }

  // Mock implementation for browser-only development
  private async handleMockRequest(type: string, payload?: any): Promise<any> {
    switch (type) {
      case 'get_plugins':
      case 'reload_plugins':
        return {
          serverPort: 48123,
          pluginsDirectory: 'C:\\Users\\Mock\\AppData\\Roaming\\SCLogMate\\Plugins',
          plugins: [
            {
              id: 'sample-telemetry-widget',
              name: 'Sample Telemetry Widget',
              version: '1.0.0',
              author: 'SCLogMate Team',
              description: 'Demonstrates real-time telemetry streaming and HUD interaction for plugins.',
              entry: 'index.html',
              enabled: true,
              hasBackend: false,
              pluginDirectory: 'C:\\Users\\Mock\\AppData\\Roaming\\SCLogMate\\Plugins\\sample-telemetry-widget',
              sidebar: {
                label: 'Telemetry Widget',
                icon: 'Activity',
                group: 'Erweiterungen',
                order: 10
              }
            }
          ]
        } as GetPluginsResultDto;

      case 'toggle_plugin':
        return { success: true };

      case 'open_plugins_folder':
        return { success: true };

      case 'plugin_rpc':
        return { success: true, result: { message: 'Mock RPC handled' } };

      case 'get_community_status':
        return {
          isEnabled: true,
          commoditiesCount: 754,
          shipsCount: 184,
          itemsCount: 5210,
          blueprintsCount: 240,
          partsCount: 1640,
          dump: '4.10.0-LIVE.12519617',
          dumpBuild: '12519617',
          fetchedAt: '17.09.2026 20:00:00',
          isStale: false,
          gameBuild: '12519617'
        } as CommunityStatusDto;

      case 'sync_community_data':
        return {
          success: true,
          message: 'scunpacked-data erfolgreich synchronisiert (754 Waren, 184 Schiffe, 1640 Komponenten).',
          count: 754,
          dump: '4.10.0-LIVE.12519617',
          dumpBuild: '12519617',
          fetchedAt: '17.09.2026 20:00:00'
        };

      case 'clear_community_data':
        return { success: true };

      case 'evaluate_ship_pips':
        return {
          pipCount: 1,
          isSynchronized: true,
          speedsMps: [1480],
          speedSpreadMps: 0,
          rating: 'Perfect',
          summaryBadge: '1 Pip (1480 m/s)',
          advice: 'Ausgezeichnet! Alle Bordwaffen teilen sich denselben Vorhaltepunkt.',
          guns: [
            { gunName: 'CF-337 Panther Repeater', speedMps: 1480, ammoType: 'Laser Repeater', category: 'Energy' },
            { gunName: 'CF-337 Panther Repeater', speedMps: 1480, ammoType: 'Laser Repeater', category: 'Energy' }
          ]
        } as PipsEvaluationResult;

      case 'get_ship_comparison_data':
        return {
          shipA: {
            name: payload?.shipA || 'Cutlass Black',
            manufacturer: 'Drake Interplanetary',
            manufacturerBadge: 'DRAK',
            manufacturerColor: '#4ade80',
            role: 'Medium Fighter / Medium Freight',
            pledgeValueUsd: 110,
            estimatedValueAuec: 2110000,
            defaultInsurance: 'LTI (Lifetime)',
            isInHangar: true,
            acquisitionType: 'Pledge Store',
            padSize: 'Medium',
            totalScu: 46,
            maxContainerScu: 32,
            cargoAccessType: 'Heckrampe',
            canLandPlanetside: true,
            requiresDockingCollar: false,
            length: 29,
            beam: 26,
            height: 10,
            mass: 226000,
            crewMin: 1,
            crewMax: 2,
            quantumFuel: 2500,
            imageUrl: null,
            flightCount: 14,
            quantumJumps: 38,
            lossCount: 2,
            lastFlown: '16.09.2026 21:30',
            pipsResult: {
              pipCount: 1,
              isSynchronized: true,
              speedsMps: [1480],
              speedSpreadMps: 0,
              rating: 'Perfect',
              summaryBadge: '1 Pip (1480 m/s)',
              advice: 'Synchronisierte Laser-Repeater.',
              guns: []
            },
            storeLocations: [
              { storeName: 'New Deal', location: 'Lorville · Hurston', priceAuec: 2110000, rentPrice1dAuec: 42000 }
            ]
          } as ShipComparisonSideDto,
          shipB: {
            name: payload?.shipB || 'Freelancer',
            manufacturer: 'MISC',
            manufacturerBadge: 'MISC',
            manufacturerColor: '#38bdf8',
            role: 'Freighter',
            pledgeValueUsd: 110,
            estimatedValueAuec: 2350000,
            defaultInsurance: '120M',
            isInHangar: false,
            acquisitionType: 'Geliehen / Free Fly',
            padSize: 'Medium',
            totalScu: 66,
            maxContainerScu: 32,
            cargoAccessType: 'Heckrampe',
            canLandPlanetside: true,
            requiresDockingCollar: true,
            length: 38,
            beam: 23.5,
            height: 9.5,
            mass: 220000,
            crewMin: 1,
            crewMax: 4,
            quantumFuel: 3000,
            imageUrl: null,
            flightCount: 4,
            quantumJumps: 11,
            lossCount: 0,
            lastFlown: '12.09.2026 19:15',
            pipsResult: {
              pipCount: 1,
              isSynchronized: true,
              speedsMps: [1400],
              speedSpreadMps: 0,
              rating: 'Perfect',
              summaryBadge: '1 Pip (1400 m/s)',
              advice: 'Synchronisierte Ballistik-Kanonen.',
              guns: []
            },
            storeLocations: [
              { storeName: 'Astro Armada', location: 'Area18 · ArcCorp', priceAuec: 2350000, rentPrice1dAuec: 47000 }
            ]
          } as ShipComparisonSideDto
        } as ShipComparisonDataDto;

      case 'scan_screenshot_loadout':
      case 'scan_clipboard_loadout':
        return {
          success: true,
          shipName: 'Cutlass Black',
          livery: 'Coalition Paint',
          components: [
            { slotType: 'Weapon', slotLabel: 'Pilot Hardpoint 1', componentName: 'CF-337 Panther' },
            { slotType: 'Weapon', slotLabel: 'Pilot Hardpoint 2', componentName: 'CF-337 Panther' },
            { slotType: 'Shield', slotLabel: 'Shield 1', componentName: 'FR-66' },
            { slotType: 'QuantumDrive', slotLabel: 'Quantum Drive', componentName: 'Atlas' },
            { slotType: 'Avionics', slotLabel: 'Radar', componentName: 'Cassandra' }
          ],
          message: 'Loadout erfolgreich erkannt!'
        } as ScreenshotLoadoutResult;

      case 'get_sanitized_diagnostic_summary':
        return {
          summary: `=== SCLogMate System- & Diagnose-Zusammenfassung ===\nSCLogMate Version: v1.4.2\nBetriebssystem: Windows 10/11\nStatus: Operational ✓`
        };

      case 'check_update':
        return {
          updateAvailable: false,
          currentVersion: 'v1.4.2',
          newVersion: 'v1.4.2',
          releaseNotes: '',
          htmlUrl: 'https://github.com/gOOvER/SCLogMate/releases',
        } as UpdateInfoDto;

      case 'apply_update':
        return { success: true, message: 'Update gestartet' };

      case 'open_external_url':
        if (payload?.url) window.open(payload.url, '_blank');
        return { ok: true };

      case 'get_pilot_dossier':
        return {
          handle: payload?.handle || 'gOOvER',
          citizenRecord: '#593923',
          title: 'High Admiral',
          avatarUrl: 'https://robertsspaceindustries.com/media/000zndy8xaqxjr/heap_infobox/OldNoob.jpg',
          enlisted: 'Sep 13, 2014',
          fluency: 'English, German',
          orgName: 'Stellanebula Project',
          orgSid: 'SNPX',
          orgRank: 'Recruit',
          orgLogoUrl: 'https://robertsspaceindustries.com/media/5txttytjzckkzr/heap_infobox/SNPX-Logo.png',
          profileUrl: 'https://robertsspaceindustries.com/citizens/gOOvER',
          bio: 'Star Citizen Enthusiast & Space Commander',
          isVerified: true,
        } as PilotProfile;

      case 'get_hud':
      case 'select_session':
      case 'trigger_ocr':
      case 'toggle_auto_ocr':
        return {
          isGameRunning: true,
          pilotName: 'Commander gOOvER',
          pilotAvatarUrl: 'https://robertsspaceindustries.com/media/000zndy8xaqxjr/heap_infobox/OldNoob.jpg',
          pilotTitle: 'High Admiral',
          pilotOrgName: 'Stellanebula Project',
          serverRegionCode: 'EU',
          serverRegionName: 'Europa',
          serverShard: '#1042-EU',
          serverVersion: 'SC 3.24.3-LIVE',
          serverPingMs: 28,
          locationName: 'Port Tressler · microTech',
          locationSystem: 'Stanton',
          locationBody: 'microTech',
          locationType: 'Raumstation',
          isArmistice: true,
          jurisdiction: 'UEE Protektorat',
          shipName: 'Anvil Carrack',
          shipFlightInfo: 'Flugbereit · 14 Flüge · 8 QT-Sprünge',
          balance: type === 'trigger_ocr' ? 2525000 : 2500000,
          sessionIncome: 145000,
          sessionSpend: 32500,
          sessionNet: 112500,
          autoOcrEnabled: type === 'toggle_auto_ocr' ? false : true,
          activeMissionTitle: 'Kein aktiver Auftrag',
          activeMissionGiver: '—',
          activeMissionReward: 0,
          activeMissionStatus: 'Bereit',
          sessionSpanText: '11.09. 14:20 → 16:45 (2h 25m)',
          selectedSession: payload?.session || '__live__',
        } as HudTelemetry;

      case 'get_status':
        return {
          version: 'v1.4.2',
          isLiveWatching: true,
          logPath: 'C:\\Games\\Roberts Space Industries\\StarCitizen\\LIVE\\Game.log',
          activeSessionName: 'Game.log (Aktuell)',
          dbSessionCount: 24,
          totalIncome: 4250000,
          totalSpend: 980000,
          totalNet: 3270000,
          lastEventTime: new Date().toLocaleTimeString(),
          dbSchemaVersion: 44,
        } as AppStatus;

      case 'get_sessions':
        return [
          {
            id: 1,
            name: 'Pyro Mining & Salvage Run',
            startTime: '10.09. 17:15',
            endTime: '10.09. 18:45',
            duration: '1h 30m',
            income: 850000,
            spend: 120000,
            net: 730000,
            sales: 850000,
            trade: 0,
            deaths: 0,
            missions: 3,
            ships: ['Drake Vulture', 'Cutlass Black'],
            lastLocation: 'Checkmate Station (Pyro)',
          },
          {
            id: 2,
            name: 'Stanton Cargo Hauling',
            startTime: '09.09. 20:00',
            endTime: '09.09. 22:15',
            duration: '2h 15m',
            income: 1400000,
            spend: 400000,
            net: 1000000,
            sales: 0,
            trade: 1400000,
            deaths: 0,
            missions: 6,
            ships: ['Crusader C2 Hercules'],
            lastLocation: 'Lorville (Hurston)',
          },
        ] as SessionSummary[];

      case 'get_events':
        return [
          {
            id: 'e1',
            timestamp: '10.09. 18:42:15',
            category: 'wallet',
            title: 'Verkauf',
            description: 'RMC (Recycled Material Composite) ×24 SCU',
            amount: 345600,
            ship: 'Drake Vulture',
          },
          {
            id: 'e2',
            timestamp: '10.09. 18:25:00',
            category: 'ship',
            title: 'Quantum-Sprung',
            description: 'Sprung nach OM-1 (Aberdeen)',
            ship: 'Drake Vulture',
          },
          {
            id: 'e3',
            timestamp: '10.09. 18:10:20',
            category: 'mission',
            title: 'Auftrag abgeschlossen',
            description: 'Unverified Salvage Claim',
            amount: 65000,
          },
        ] as LogEventItem[];

      case 'get_finance':
        return {
          totalIncome: 4250000,
          totalSpend: 980000,
          totalNet: 3270000,
          sales: 1850000,
          trade: 1600000,
          missionsReward: 800000,
          purchases: 750000,
          transferIn: 0,
          transferOut: 230000,
          ledger: [],
          cargo: [],
          topExpenses: [],
        } as FinanceOverviewDto;

      case 'get_warehouse':
        return {
          locations: [
            {
              locationName: 'Everus Harbor',
              locationCode: 'EH_HUR',
              system: 'Stanton',
              parentBody: 'Hurston',
              totalItems: 42,
              uniqueItemTypes: 8,
              icon: '🛰️',
            },
            {
              locationName: 'Lorville',
              locationCode: 'LOR_HUR',
              system: 'Stanton',
              parentBody: 'Hurston',
              totalItems: 115,
              uniqueItemTypes: 24,
              icon: '🪐',
            },
          ] as WarehouseLocationDto[],
          items: [
            {
              location: 'Everus Harbor',
              locationCode: 'EH_HUR',
              system: 'Stanton',
              parentBody: 'Hurston',
              itemClass: 'scitem_multitool',
              itemName: 'Pyro RYT Multi-Tool',
              category: 'Werkzeuge',
              quantity: 4,
              lastUpdated: '10.09.2026 17:30',
              icon: '🔧',
              locationDisplay: 'Everus Harbor · Hurston (Stanton)',
            },
            {
              location: 'Everus Harbor',
              locationCode: 'EH_HUR',
              system: 'Stanton',
              parentBody: 'Hurston',
              itemClass: 'scitem_medpen',
              itemName: 'Hemozal MedPen',
              category: 'Verbrauchsgüter',
              quantity: 24,
              lastUpdated: '10.09.2026 17:35',
              icon: '💊',
              locationDisplay: 'Everus Harbor · Hurston (Stanton)',
            },
          ] as WarehouseItemDto[],
        };

      case 'adjust_warehouse_qty':
      case 'delete_warehouse_item':
      case 'clear_warehouse_location':
        return this.handleMockRequest('get_warehouse', payload);

      case 'get_fleet':
      case 'toggle_ship_hangar':
      case 'add_catalog_ship_to_hangar':
      case 'remove_ship_from_hangar':
      case 'cycle_ship_acquisition':
      case 'set_ship_acquisition':
      case 'cycle_ship_insurance':
      case 'update_ship_pledge':
      case 'update_ship_notes':
      case 'clear_ship_components':
        return {
          ships: [
            {
              name: 'Drake Vulture',
              rawCode: 'DRAK_Vulture',
              manufacturer: 'Drake Interplanetary',
              manufacturerBadge: 'DRAKE',
              manufacturerColor: '#4ADE80',
              role: 'Bergung & Salvage',
              estimatedValueAuec: 2450000,
              flightCount: 18,
              quantumJumps: 42,
              lossCount: 0,
              lastFlown: '11.09.2026 16:30',
              isCurrent: true,
              isInHangar: true,
              isPledgeBought: true,
              pledgeValueUsd: 175,
              insuranceType: 'LTI (Lifetime)',
              acquisitionType: 'Pledge Store',
              customNotes: 'Main Solo Salvage Ship mit Dual-Scraper',
            },
            {
              name: 'Aegis Vanguard Warden',
              rawCode: 'AEGS_Vanguard',
              manufacturer: 'Aegis Dynamics',
              manufacturerBadge: 'AEGIS',
              manufacturerColor: '#38BDF8',
              role: 'Schwerer Langstrecken-Jäger',
              estimatedValueAuec: 3800000,
              flightCount: 26,
              quantumJumps: 68,
              lossCount: 2,
              lastFlown: '10.09.2026 21:15',
              isCurrent: false,
              isInHangar: true,
              isPledgeBought: true,
              pledgeValueUsd: 260,
              insuranceType: '120 Monate (IAE)',
              acquisitionType: 'Pledge Store',
              customNotes: 'Bounty Hunter Setup (ERT/VHRT)',
            },
            {
              name: 'Crusader C1 Spirit',
              rawCode: 'CRUS_Spirit_C1',
              manufacturer: 'Crusader Industries',
              manufacturerBadge: 'CRUSADER',
              manufacturerColor: '#F59E0B',
              role: 'Mittlerer Frachter / Allrounder',
              estimatedValueAuec: 3100000,
              flightCount: 9,
              quantumJumps: 22,
              lossCount: 1,
              lastFlown: '08.09.2026 14:05',
              isCurrent: false,
              isInHangar: true,
              isPledgeBought: false,
              pledgeValueUsd: 0,
              insuranceType: 'Standard In-Game',
              acquisitionType: 'In-Game (aUEC)',
              customNotes: 'Gekauft in New Babbage Astro Armada',
            },
            {
              name: 'Anvil Arrow',
              rawCode: 'ANVL_Arrow',
              manufacturer: 'Anvil Aerospace',
              manufacturerBadge: 'ANVIL',
              manufacturerColor: '#EF4444',
              role: 'Leichter Abfangjäger',
              estimatedValueAuec: 975000,
              flightCount: 12,
              quantumJumps: 18,
              lossCount: 3,
              lastFlown: '05.09.2026 19:40',
              isCurrent: false,
              isInHangar: false,
              isPledgeBought: false,
              pledgeValueUsd: 0,
              insuranceType: 'Miet-Versicherung',
              acquisitionType: 'Miete (Rental)',
              customNotes: 'Gemietet für PvP Training',
            },
          ],
          catalog: [
            { name: 'Aegis Avenger Titan', manufacturer: 'Aegis Dynamics', role: 'Leichter Frachter / Starter', valueAuec: 785600, pledgeUsd: 60, defaultInsurance: '6 Monate' },
            { name: 'Aegis Gladius', manufacturer: 'Aegis Dynamics', role: 'Leichter Jäger', valueAuec: 1169900, pledgeUsd: 90, defaultInsurance: '6 Monate' },
            { name: 'Aegis Reclaimer', manufacturer: 'Aegis Dynamics', role: 'Schweres Bergungsschiff', valueAuec: 15120000, pledgeUsd: 400, defaultInsurance: 'LTI (Lifetime)' },
            { name: 'Aegis Sabre', manufacturer: 'Aegis Dynamics', role: 'Tarnkappenjäger', valueAuec: 2194000, pledgeUsd: 170, defaultInsurance: '6 Monate' },
            { name: 'Aegis Vanguard Warden', manufacturer: 'Aegis Dynamics', role: 'Schwerer Jäger', valueAuec: 3800000, pledgeUsd: 260, defaultInsurance: 'LTI (Lifetime)' },
            { name: 'Anvil Arrow', manufacturer: 'Anvil Aerospace', role: 'Leichter Jäger', valueAuec: 975000, pledgeUsd: 75, defaultInsurance: '6 Monate' },
            { name: 'Anvil Carrack', manufacturer: 'Anvil Aerospace', role: 'Schwere Erkundung', valueAuec: 26700000, pledgeUsd: 600, defaultInsurance: 'LTI (Lifetime)' },
            { name: 'Anvil F7C Hornet Mk II', manufacturer: 'Anvil Aerospace', role: 'Mittlerer Raumüberlegenheitsjäger', valueAuec: 2450000, pledgeUsd: 175, defaultInsurance: '120 Monate (IAE)' },
            { name: 'Crusader C1 Spirit', manufacturer: 'Crusader Industries', role: 'Mittlerer Frachter', valueAuec: 3100000, pledgeUsd: 125, defaultInsurance: '120 Monate (IAE)' },
            { name: 'Crusader Mercury Star Runner', manufacturer: 'Crusader Industries', role: 'Daten- & Frachttransport', valueAuec: 5600000, pledgeUsd: 260, defaultInsurance: 'LTI (Lifetime)' },
            { name: 'Drake Corsair', manufacturer: 'Drake Interplanetary', role: 'Schwere Erkundung & Gunship', valueAuec: 6500000, pledgeUsd: 250, defaultInsurance: '120 Monate (IAE)' },
            { name: 'Drake Cutlass Black', manufacturer: 'Drake Interplanetary', role: 'Mittlerer Multirole-Frachter', valueAuec: 2100000, pledgeUsd: 110, defaultInsurance: '6 Monate' },
            { name: 'Drake Vulture', manufacturer: 'Drake Interplanetary', role: 'Bergung & Salvage', valueAuec: 2450000, pledgeUsd: 175, defaultInsurance: 'LTI (Lifetime)' },
            { name: 'MISC Prospector', manufacturer: 'Musashi Industrial & Starflight Concern', role: 'Solo-Erzabbau (Mining)', valueAuec: 2850000, pledgeUsd: 155, defaultInsurance: '6 Monate' },
            { name: 'Origin 400i', manufacturer: 'Origin Jumpworks', role: 'Luxus-Erkundung', valueAuec: 6800000, pledgeUsd: 250, defaultInsurance: '120 Monate (IAE)' },
            { name: 'RSI Constellation Andromeda', manufacturer: 'Roberts Space Industries', role: 'Kanonenboot / Frachter', valueAuec: 7200000, pledgeUsd: 240, defaultInsurance: '6 Monate' },
            { name: 'RSI Zeus Mk II CL', manufacturer: 'Roberts Space Industries', role: 'Mittlerer Frachter', valueAuec: 3600000, pledgeUsd: 150, defaultInsurance: '120 Monate (IAE)' },
          ],
          totalFleetValueAuec: 9350000,
          totalFleetPledgeUsd: 435,
          totalFlights: 65,
          totalQuantumJumps: 150,
          hangarCount: 3,
          flownCount: 4,
        } as FleetResponseDto;

      case 'clear_contracts':
        return { success: true };

      case 'get_missions':
        return {
          active: [],
          history: [
            {
              id: 'm1',
              title: 'Covalex Delivery - Stanton Route',
              contractor: 'Covalex Shipping',
              faction: 'Covalex',
              missionType: 'Delivery',
              baseReward: 25000,
              reputationGain: 150,
              isIllegal: false,
              starSystems: 'Stanton',
              blueprints: [],
              description: 'Lieferung von 3 Frachtkisten nach MicroTech',
              isCompleted: true,
              time: '10.09. 16:30',
            },
          ],
          catalog: [],
          campaigns: [
            {
              id: 'Iasi_ScenarioProgress',
              title: 'RSI Discovery Month',
              description: 'Willkommen zum jährlichen RSI Discovery Event! Schließe Event-Aufträge rund um Stanton ab.',
              tagline: 'RSI Entdeckungs-Monat · Alpha 4.10+',
              icon: '🚀',
              isActive: true,
              totalCompleted: 6,
              totalPoints: 2450,
              tracks: [
                {
                  id: 'overall',
                  name: 'Gesamtfortschritt (Your Total)',
                  overall: true,
                  color: '#F59E0B',
                  points: 2450,
                  currentTier: 0,
                  nextTierPoints: 4500,
                  pointsToNext: 2050,
                  progressPercent: 54.4,
                  tiers: [
                    { tierLevel: 1, minPoints: 4500, badge: 'R_PU_IASI_OP_1', reward: 'BriskAir IC-10 Kühler & Delphi RS-10 Radar', reached: false },
                    { tierLevel: 2, minPoints: 9900, badge: 'R_PU_IASI_OP_2', reward: 'Ursa Rover Starwalker-Livery & Helios IP-10 Kraftwerk', reached: false },
                    { tierLevel: 3, minPoints: 24000, badge: 'R_PU_IASI_OP_3', reward: 'Zeus Mk II PHB Flight Blades & Helios IP-20', reached: false },
                    { tierLevel: 4, minPoints: 30000, badge: 'R_PU_IASI_OP_4', reward: 'Helios IP-30 & Constellation Starwalker-Livery', reached: false }
                  ],
                  fastestSuggestions: [
                    { contract: 'Iasi_ResourceGathering_Mining_Quantanium', title: 'Procure Refined Quantainium', issuer: 'Shubin Interstellar', points: 1142, needed: 2, done: 0 },
                    { contract: 'Iasi_HaulCargo_AtoB_Supply_SecuritySupplies', title: 'Important Supply Haul', issuer: 'Covalex Shipping', points: 625, needed: 4, done: 2 },
                    { contract: 'Iasi_Patrol_Hard', title: 'Orange Lvl. - Neutralize Threats', issuer: 'Foxwell Enforcement', points: 417, needed: 5, done: 3 }
                  ]
                },
                {
                  id: 'defense',
                  name: 'Verteidigung & Flottenschutz',
                  overall: false,
                  color: '#EF4444',
                  points: 1251,
                  currentTier: 0,
                  nextTierPoints: 2000,
                  pointsToNext: 749,
                  progressPercent: 62.5,
                  tiers: [
                    { tierLevel: 1, minPoints: 2000, badge: 'R_PU_IASI_DEFENSE_1', reward: 'Scorpius Echo-Livery & Sovereign IP-20 Kraftwerk', reached: false },
                    { tierLevel: 2, minPoints: 4000, badge: 'R_PU_IASI_DEFENSE_2', reward: 'Meteor PHB & TSB Flight Blades', reached: false }
                  ],
                  fastestSuggestions: [
                    { contract: 'Iasi_Patrol_Hard', title: 'Orange Lvl. - Neutralize Threats', issuer: 'Foxwell Enforcement', points: 417, needed: 2, done: 3 }
                  ]
                }
              ],
              contracts: [
                { contractId: 'Iasi_Patrol_Hard', title: 'Orange Lvl. - Neutralize Threats', issuer: 'Foxwell Enforcement', points: 417, trackId: 'defense', trackName: 'Verteidigung', completedCount: 3, openCount: 0, lastCompleted: '14.10. 15:40' },
                { contractId: 'Iasi_HaulCargo_AtoB_Supply_SecuritySupplies', title: 'Important Supply Haul', issuer: 'Covalex Shipping', points: 625, trackId: 'transport', trackName: 'Transport & Logistik', completedCount: 2, openCount: 1, lastCompleted: '14.10. 14:10' }
              ]
            }
          ]
        } as MissionsResponseDto;

      case 'get_campaign_progress':
        return ((this.handleMockRequest('get_missions', payload) as unknown) as MissionsResponseDto).campaigns || [];

      case 'get_reputation':
      case 'set_reputation':
      case 'adjust_reputation_xp':
      case 'reset_reputation':
        return [
          {
            id: 'rep_hurston',
            name: 'Hurston Dynamics Security',
            shortName: 'Hurston Sec',
            category: 'Sicherheit',
            icon: '🛡️',
            system: 'Stanton (Hurston)',
            description: 'Sicherheits- und Kopfgeldverträge rund um Hurston.',
            currentXp: 4800,
            completedMissions: 18,
            currentLevel: 3,
            levelTitle: 'Senior Deputy',
            progressPercent: 65,
            progressText: '4.800 / 7.000 XP',
          },
          {
            id: 'rep_covalex',
            name: 'Covalex Shipping',
            shortName: 'Covalex',
            category: 'Fracht',
            icon: '📦',
            system: 'Stanton',
            description: 'Offizielle Transport- und Kurieraufträge.',
            currentXp: 8200,
            completedMissions: 32,
            currentLevel: 4,
            levelTitle: 'Fleet Courier',
            progressPercent: 82,
            progressText: '8.200 / 10.000 XP',
          },
        ] as FactionReputationDto[];

      case 'get_blueprints':
        return [
          {
            id: 'bp_1',
            name: 'P8-SC SMG Silencer',
            category: 'Waffen',
            subCategory: 'Aufsatz',
            rarity: 'Rare',
            requiredMaterials: '2x RMC, 1x Titanium',
            unlockInfo: 'Pyro Cargo Wreck Salvage',
            isLearned: true,
            learnedDate: '10.09.2026',
          },
          {
            id: 'bp_2',
            name: 'Defiance Core Heavy Armor',
            category: 'Rüstung',
            subCategory: 'Torso',
            rarity: 'Epic',
            requiredMaterials: '6x RMC, 4x Tungsten',
            unlockInfo: 'Bunker Security Mission T4',
            isLearned: false,
          },
        ] as BlueprintDto[];

      case 'get_blueprint_coverage':
        return {
          total: 420,
          learned: 185,
          missing: 235,
          percent: 44.0,
          categories: [
            { name: 'Waffen', icon: '⚔', total: 120, learned: 65, percent: 54.2 },
            { name: 'Rüstung', icon: '🛡', total: 150, learned: 70, percent: 46.7 },
            { name: 'Komponenten', icon: '⚙', total: 80, learned: 28, percent: 35.0 },
            { name: 'Munition', icon: '🔋', total: 40, learned: 15, percent: 37.5 },
            { name: 'Werkzeuge', icon: '🔧', total: 30, learned: 7, percent: 23.3 },
          ],
          rarities: [
            { rarity: 'Legendär', color: '#F59E0B', total: 18, learned: 4, percent: 22.2 },
            { rarity: 'Episch', color: '#A855F7', total: 64, learned: 28, percent: 43.8 },
            { rarity: 'Selten', color: '#38BDF8', total: 140, learned: 72, percent: 51.4 },
            { rarity: 'Gewöhnlich', color: '#94A3B8', total: 198, learned: 81, percent: 40.9 },
          ],
          topGaps: [
            {
              id: 'bp_atlas',
              name: 'Atlas Quantum Drive',
              category: 'Komponenten',
              subCategory: 'Quantum-Antrieb',
              rarity: 'Selten',
              rarityColor: '#38BDF8',
              unlockInfo: 'HUR-L1 & CRU-L1 Platinum Bay Wreck Salvage',
              requiredMaterials: '0.04 SCU Quantanium · 0.08 SCU Superconductors',
            },
            {
              id: 'bp_novikov',
              name: 'Novikov Exploration Core',
              category: 'Rüstung',
              subCategory: 'Torso',
              rarity: 'Legendär',
              rarityColor: '#F59E0B',
              unlockInfo: 'Pyro Contested Zone Executive Loot Crate',
              requiredMaterials: '0.06 SCU Laranite · 0.04 SCU Hadanite',
            },
            {
              id: 'bp_fr76',
              name: 'FR-76 Shield Generator',
              category: 'Komponenten',
              subCategory: 'Schildgenerator',
              rarity: 'Episch',
              rarityColor: '#A855F7',
              unlockInfo: 'VHRT Bounty Hunter Loot Drop',
              requiredMaterials: '0.08 SCU Copper · 0.05 SCU Gold',
            },
          ],
          specializations: [
            { title: 'Waffenschmied', role: 'Gunsmith', icon: '⚔️', total: 120, learned: 65, percent: 54.2, focus: 'Handfeuerwaffen & Bordwaffen' },
            { title: 'Rüstungsmeister', role: 'Armorsmith', icon: '🛡️', total: 150, learned: 70, percent: 46.7, focus: 'Schwere Kampfpanzerungen & Helme' },
            { title: 'Schiffs-Ingenieur', role: 'Engineer', icon: '⚙️', total: 80, learned: 28, percent: 35.0, focus: 'Quantum Drives & Schilde' },
            { title: 'Überlebens-Experte', role: 'Survival', icon: '🌋', total: 24, learned: 8, percent: 33.3, focus: 'Novikov & Pembroke Spezialrüstungen' },
          ],
        } as BlueprintCoverageReport;

      case 'import_scmdb_json':
        return {
          success: true,
          toImport: ['Yubarev Pistol', 'Scalpel Sniper Rifle'],
          toImportCount: 2,
          alreadyOwnedCount: 5,
          unrecognized: [],
          unrecognizedCount: 0,
          skippedNotCompleted: 2,
          malformed: 0,
          missionCount: 1,
          version: 3,
          exportedAt: '2026-09-17T12:00:00Z',
          newerVersion: false,
          applied: true,
          newlyImportedCount: 2,
        } as ScmdbImportResult;

      case 'export_scmdb_json':
        return {
          success: true,
          json: JSON.stringify({ version: 3, blueprints: [] }, null, 2),
          learnedCount: 185,
          totalCount: 420,
        } as ScmdbExportResult;

      case 'toggle_blueprint_learned':
        return { success: true, name: (payload as any)?.name, isLearned: (payload as any)?.isLearned };

      case 'get_loadout':
        return [
          {
            slotKey: 'Helmet',
            slotName: 'Helm',
            icon: '🪖',
            itemName: 'Defiance Helmet Firestarter',
            armorClass: 'Heavy',
            damageReduction: 40,
            tempRange: '-100°C bis +140°C',
            badgeColor: '#F59E0B',
            isEquipped: true,
            lastEquipped: '10.09. 18:30',
          },
          {
            slotKey: 'Torso',
            slotName: 'Torso / Core',
            icon: '🥋',
            itemName: 'Defiance Core Firestarter',
            armorClass: 'Heavy',
            damageReduction: 40,
            tempRange: '-100°C bis +140°C',
            badgeColor: '#F59E0B',
            isEquipped: true,
            lastEquipped: '10.09. 18:30',
          },
          {
            slotKey: 'Primary1',
            slotName: 'Primärwaffe 1',
            icon: '🎯',
            itemName: 'FS-9 LMG',
            armorClass: '',
            damageReduction: 0,
            tempRange: '',
            badgeColor: '#38BDF8',
            isEquipped: true,
            lastEquipped: '10.09. 18:25',
          },
        ] as LoadoutSlotDto[];

      case 'get_starmap':
        return {
          currentSystem: payload?.system || 'Stanton',
          objects: [
            {
              id: 'stanton_star',
              name: 'Stanton (Stern)',
              system: 'Stanton',
              type: 'Star',
              orbitRadius: 0,
              orbitAngleDeg: 0,
              colorHex: '#FBBF24',
              size: 28,
              hasArmistice: true,
              jurisdiction: 'UEE',
              securityLevel: 'High',
              specialization: 'Sonnensystem-Zentrum',
              resources: 'Solarenergie',
              description: 'G-Typ Hauptreihenstern mit 4 bewohnten Planeten im UEE-Besitz.',
              relX: 0,
              relY: 0,
            },
            {
              id: 'hurston',
              name: 'Hurston',
              system: 'Stanton',
              parentId: 'stanton_star',
              type: 'Planet',
              orbitRadius: 90,
              orbitAngleDeg: 45,
              colorHex: '#D97706',
              size: 17,
              hasArmistice: true,
              jurisdiction: 'Hurston Dynamics',
              securityLevel: 'High',
              specialization: 'Industrie & Waffenbau',
              resources: 'Beryll, Titan, Wolfram',
              description: 'Industrieplanet im Besitz von Hurston Dynamics. Hauptstadt: Lorville.',
              relX: 63.6,
              relY: 63.6,
            },
            {
              id: 'crusader',
              name: 'Crusader',
              system: 'Stanton',
              parentId: 'stanton_star',
              type: 'Planet',
              orbitRadius: 170,
              orbitAngleDeg: 140,
              colorHex: '#EC4899',
              size: 21,
              hasArmistice: true,
              jurisdiction: 'Crusader Industries',
              securityLevel: 'High',
              specialization: 'Schiffbau & Luxus',
              resources: 'Gase, Wasserstoff',
              description: 'Gasriese mit atembarer oberer Atmosphäre. Wolkenstadt Orison.',
              relX: -130.2,
              relY: 109.3,
            },
            {
              id: 'arccorp',
              name: 'ArcCorp',
              system: 'Stanton',
              parentId: 'stanton_star',
              type: 'Planet',
              orbitRadius: 250,
              orbitAngleDeg: 235,
              colorHex: '#F97316',
              size: 17,
              hasArmistice: true,
              jurisdiction: 'ArcCorp',
              securityLevel: 'High',
              specialization: 'Megacity & Fusion Engines',
              resources: 'Komponenten, Technologie',
              description: 'Vollständig urbanisierter Stadtplanet. Heimat von Area 18.',
              relX: -143.4,
              relY: -204.8,
            },
            {
              id: 'microtech',
              name: 'microTech',
              system: 'Stanton',
              parentId: 'stanton_star',
              type: 'Planet',
              orbitRadius: 330,
              orbitAngleDeg: 310,
              colorHex: '#38BDF8',
              size: 18,
              hasArmistice: true,
              jurisdiction: 'microTech',
              securityLevel: 'High',
              specialization: 'High-Tech, mobiGlas & Software',
              resources: 'Cryo-Mineralien, Titan',
              description: 'Eisiger Planet mit hochentwickelten Forschungs- & Tech-Kuppeln. Hauptstadt: New Babbage.',
              relX: 212.1,
              relY: -252.8,
            },
            {
              id: 'everus',
              name: 'Everus Harbor',
              system: 'Stanton',
              parentId: 'hurston',
              type: 'SpaceStation',
              orbitRadius: 90,
              orbitAngleDeg: 41,
              colorHex: '#38BDF8',
              size: 8,
              hasArmistice: true,
              jurisdiction: 'Hurston Dynamics',
              securityLevel: 'High',
              specialization: 'Raffinerie & Hangars',
              resources: '',
              description: 'Orbitale Hauptstation über Hurston mit Raffinerie & Frachtdecks.',
              relX: 67.9,
              relY: 59.0,
            },
            {
              id: 'seraphim',
              name: 'Seraphim Station',
              system: 'Stanton',
              parentId: 'crusader',
              type: 'SpaceStation',
              orbitRadius: 170,
              orbitAngleDeg: 136,
              colorHex: '#38BDF8',
              size: 8,
              hasArmistice: true,
              jurisdiction: 'Crusader Industries',
              securityLevel: 'High',
              specialization: 'Frachtdecks & Hangars',
              resources: '',
              description: 'Orbitale Raumstation über Crusader mit Fracht- und Hangardecks.',
              relX: -122.3,
              relY: 118.1,
            },
          ],
          drives: [
            { name: 'VK-00', sizeClass: 'S1', topSpeedKmS: 283000, displayText: 'S1 VK-00 (283.000 km/s)' },
            { name: 'Atlas', sizeClass: 'S1', topSpeedKmS: 152000, displayText: 'S1 Atlas (152.000 km/s)' },
            { name: 'Crossfield', sizeClass: 'S2', topSpeedKmS: 261000, displayText: 'S2 Crossfield (261.000 km/s)' },
            { name: 'TS-2', sizeClass: 'S3', topSpeedKmS: 260000, displayText: 'S3 TS-2 (260.000 km/s)' },
          ],
        } as StarmapResponseDto;

      case 'calculate_route':
        return {
          fromId: payload?.fromId || 'hurston',
          fromName: 'Hurston',
          toId: payload?.toId || 'crusader',
          toName: 'Crusader',
          driveName: payload?.driveName || 'Atlas',
          distKm: 29850000,
          distGm: 29.85,
          flightTimeSeconds: 208.3,
          flightTimeFormatted: '3m 28s',
        } as QuantumRouteResultDto;

      case 'get_places':
        return [
          {
            id: 'hurston',
            name: 'Hurston',
            system: 'Stanton',
            parentBody: 'Stanton (Stern)',
            type: 'Planet',
            icon: '🪐',
            securityLevel: 'High',
            hasArmistice: true,
            specialization: 'Industrie & Waffen',
            description: 'Industrieplanet von Hurston Dynamics mit Metropole Lorville.',
          },
          {
            id: 'lorville',
            name: 'Lorville',
            system: 'Stanton',
            parentBody: 'Hurston',
            type: 'LandingZone',
            icon: '🏙️',
            securityLevel: 'High',
            hasArmistice: true,
            specialization: 'Großhandelszentrum & CBD',
            description: 'Hauptstadt von Hurston mit Teasa Spaceport und New Deal Shipyard.',
          },
          {
            id: 'everus',
            name: 'Everus Harbor',
            system: 'Stanton',
            parentBody: 'Hurston',
            type: 'SpaceStation',
            icon: '🛰️',
            securityLevel: 'High',
            hasArmistice: true,
            specialization: 'Raffinerie & Frachtdecks',
            description: 'Orbitale Raumstation über Hurston mit Hangars und Raffineriedeck.',
          },
          {
            id: 'area18',
            name: 'Area 18',
            system: 'Stanton',
            parentBody: 'ArcCorp',
            type: 'LandingZone',
            icon: '🏙️',
            securityLevel: 'High',
            hasArmistice: true,
            specialization: 'Astro Armada & TDD',
            description: 'Zentrale Landezone auf ArcCorp mit Riker Spaceport.',
          },
          {
            id: 'grimhex',
            name: 'Grim HEX',
            system: 'Stanton',
            parentBody: 'Yela (Crusader)',
            type: 'SpaceStation',
            icon: '☠️',
            securityLevel: 'Lawless',
            hasArmistice: false,
            specialization: 'Schwarzmarkt & Schmuggel',
            description: 'Ehemalige Green-HEX-Bergbaubasis im Asteroidenring von Yela.',
          },
        ] as PlaceItemDto[];

      case 'get_blackbox':
        return {
          totalDistanceGm: 129.5,
          totalDistanceKm: 129500000,
          totalDistanceText: '129.5 GM (129.500.000 km)',
          flightDurationText: '4h 18m',
          quantumJumps: 14,
          sortieCount: 3,
          shipLosses: 0,
          visitedBodies: ['Hurston', 'Crusader', 'Daymar', 'Arial'],
          usedShips: ['Drake Vulture', 'Aegis Vanguard Warden'],
          timeline: [
            {
              id: 'bb1',
              time: '10.09. 18:45:10',
              relativeTime: '+03:45:10',
              kind: 'quantum',
              title: 'Quantum-Sprung',
              subtitle: 'Sprungziel: Everus Harbor (Hurston)',
              ship: 'Drake Vulture',
              location: 'Everus Harbor',
              isMajor: true,
            },
            {
              id: 'bb2',
              time: '10.09. 18:15:30',
              relativeTime: '+03:15:30',
              kind: 'vehicle',
              title: 'Schiff ausgelagert',
              subtitle: 'Drake Vulture auf Hangar 04 bereitgestellt',
              ship: 'Drake Vulture',
              location: 'Lorville',
              isMajor: true,
            },
          ],
        } as FlightRecorderDto;

      case 'get_market':
        return [
          {
            name: 'Laranite',
            category: 'Minerals',
            tier: 'S',
            avgBuyPrice: 28.5,
            avgSellPrice: 33.2,
            margin: 4.7,
            bestBuyLocation: 'Mining Area 045 (Wala)',
            bestSellLocation: 'Lorville CBD (Hurston)',
          },
          {
            name: 'Recycled Material Composite (RMC)',
            category: 'Salvage',
            tier: 'S',
            avgBuyPrice: 11.8,
            avgSellPrice: 14.5,
            margin: 2.7,
            bestBuyLocation: 'Pickers Field (Hurston)',
            bestSellLocation: 'Area 18 TDD (ArcCorp)',
          },
          {
            name: 'Beryl',
            category: 'Minerals',
            tier: 'A',
            avgBuyPrice: 3.9,
            avgSellPrice: 4.85,
            margin: 0.95,
            bestBuyLocation: 'HDMS-Ryder (Ita)',
            bestSellLocation: 'Orison Cloudview (Crusader)',
          },
          {
            name: 'Titanium',
            category: 'Metals',
            tier: 'A',
            avgBuyPrice: 7.8,
            avgSellPrice: 9.2,
            margin: 1.4,
            bestBuyLocation: 'HDMS-Bezdek (Arial)',
            bestSellLocation: 'New Babbage (microTech)',
          },
        ] as MarketCommodityDto[];

      case 'get_tools_status':
      case 'clear_shader_cache':
      case 'clear_crash_dumps':
        return {
          shaderCacheMb: type === 'clear_shader_cache' ? 0 : 342.5,
          crashDumpsMb: type === 'clear_crash_dumps' ? 0 : 85.2,
          screenshotCount: 47,
          screenshotSizeMb: 18.4,
          screenshotFolder: 'J:\\StarCitizen\\LIVE\\ScreenShots',
          userCfgPath: 'J:\\StarCitizen\\LIVE\\user.cfg',
          userCfgExists: true,
          userCfgContent: payload?.cfgContent || 'r_VSync = 0\nr_MotionBlur = 0\nsys_maxfps = 120\nr_TexturesStreamPoolSize = 6144\nr_DisplayInfo = 1\ng_language = english',
          totalRamGb: 64,
          ramStatus: '64 GB (Optimal)',
          driveName: 'J:',
          freeDiskGb: 485.6,
          pagefileStatus: 'Aktiv (NVMe SSD)',
          cloudStoragePath: 'C:\\Users\\Pilot\\OneDrive\\StarCitizen',
          cloudLogCount: 14,
          cloudLastBackupTime: '07.10.2026 15:59',
          keybindBackups: [
            'backup_2026-03-01_dualstick (5 Dateien, 1.2 MB)',
            'backup_2026-02-15_flight (4 Dateien, 980 KB)',
          ],
          keybindItems: [],
          configBackups: [],
          keybindsDir: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\keybind_backups',
          configDir: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\config_backups',
        };

      case 'get_screenshot_cleanup_status':
        return {
          folderPath: 'J:\\StarCitizen\\LIVE\\ScreenShots',
          folderExists: true,
          totalCount: 47,
          totalSizeMb: 18.4,
          totalSizeFormatted: '18.4 MB',
          loadoutCount: 24,
          loadoutSizeMb: 11.2,
          reputationCount: 0,
          reputationSizeMb: 0,
          contractCount: 0,
          contractSizeMb: 0,
          blankCount: 12,
          blankSizeMb: 1.2,
          otherCount: 11,
          otherSizeMb: 6.0,
          items: [
            {
              fileName: 'ScreenShot-2026-09-20_06-38-22-CE2.jpg',
              filePath: 'J:\\StarCitizen\\LIVE\\ScreenShots\\ScreenShot-2026-09-20_06-38-22-CE2.jpg',
              fileSizeBytes: 474065,
              sizeFormatted: '463 KB',
              lastModified: '2026-09-20T06:38:22Z',
              lastModifiedFormatted: '20.09.2026 06:38:22',
              category: 'loadout',
              categoryLabel: 'Schiffsausrüstung',
              details: 'ARGO MOTH (Rockwell Livery)',
            },
            {
              fileName: 'ScreenShot-2026-10-06_15-13-22-BD4.jpg',
              filePath: 'J:\\StarCitizen\\LIVE\\ScreenShots\\ScreenShot-2026-10-06_15-13-22-BD4.jpg',
              fileSizeBytes: 101411,
              sizeFormatted: '99 KB',
              lastModified: '2026-10-06T15:13:22Z',
              lastModifiedFormatted: '06.10.2026 15:13:22',
              category: 'blank',
              categoryLabel: 'Leerer Frame (HDR-Bug)',
              details: 'Schwarzer 2560x1440 Frame',
            },
          ],
        } as ScreenshotCleanupStatusDto;

      case 'cleanup_screenshots':
        return {
          success: true,
          deletedCount: (payload?.filePaths?.length as number) || 24,
          freedBytes: 11744051,
          freedSizeFormatted: '11.2 MB',
          message: 'Screenshots erfolgreich bereinigt.',
          status: {
            folderPath: 'J:\\StarCitizen\\LIVE\\ScreenShots',
            folderExists: true,
            totalCount: 23,
            totalSizeMb: 7.2,
            totalSizeFormatted: '7.2 MB',
            loadoutCount: 0,
            loadoutSizeMb: 0,
            reputationCount: 0,
            reputationSizeMb: 0,
            contractCount: 0,
            contractSizeMb: 0,
            blankCount: 12,
            blankSizeMb: 1.2,
            otherCount: 11,
            otherSizeMb: 6.0,
            items: [],
          },
        } as ScreenshotDeleteResultDto;

      case 'open_screenshot_folder':
        return { success: true };
      case 'restore_keybinds':
      case 'backup_user_cfg':
      case 'restore_user_cfg':
      case 'save_cloud_storage_path':
      case 'export_logs_zip':
      case 'sync_logs_cloud':
      case 'open_folder':
        return {
          shaderCacheMb: 342.5,
          crashDumpsMb: 85.2,
          screenshotCount: 47,
          screenshotSizeMb: 18.4,
          screenshotFolder: 'J:\\StarCitizen\\LIVE\\ScreenShots',
          userCfgPath: 'J:\\StarCitizen\\LIVE\\user.cfg',
          userCfgExists: true,
          userCfgContent: payload?.cfgContent || 'r_VSync = 0\nr_MotionBlur = 0\nsys_maxfps = 120\nr_TexturesStreamPoolSize = 6144\nr_DisplayInfo = 1\ng_language = english',
          totalRamGb: 64,
          ramStatus: '64 GB (Optimal)',
          driveName: 'J:',
          freeDiskGb: 485.6,
          pagefileStatus: 'Aktiv (NVMe SSD)',
          cloudStoragePath: 'C:\\Users\\Pilot\\OneDrive\\StarCitizen',
          keybindBackups: [
            'backup_2026-03-01_dualstick (5 Dateien, 1.2 MB)',
            'backup_2026-02-15_flight (4 Dateien, 980 KB)',
          ],
          keybindItems: [
            {
              name: 'backup_2026-03-01_dualstick',
              folderPath: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\keybind_backups\\backup_2026-03-01_dualstick',
              createdAt: '01.03.2026 18:30',
              fileCount: 5,
              locationType: 'Lokal + Cloud',
              sizeFormatted: '1.2 MB',
            },
            {
              name: 'backup_2026-02-15_flight',
              folderPath: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\keybind_backups\\backup_2026-02-15_flight',
              createdAt: '15.02.2026 14:15',
              fileCount: 4,
              locationType: 'Lokal',
              sizeFormatted: '980 KB',
            },
          ],
          configBackups: [
            {
              name: 'user_2026-03-01_18-30-00.cfg',
              filePath: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\config_backups\\user_2026-03-01_18-30-00.cfg',
              createdAt: '01.03.2026 18:30',
              locationType: 'Lokal + Cloud',
              sizeFormatted: '1.4 KB',
            },
            {
              name: 'user_2026-02-15_14-15-00.cfg',
              filePath: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\config_backups\\user_2026-02-15_14-15-00.cfg',
              createdAt: '15.02.2026 14:15',
              locationType: 'Lokal',
              sizeFormatted: '1.2 KB',
            },
          ],
          keybindsDir: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\keybind_backups',
          configDir: 'C:\\Users\\Pilot\\AppData\\Roaming\\SCLogMate\\config_backups',
        } as ToolsStatusDto;

      case 'get_settings':
      case 'save_settings':
        return {
          logPath: payload?.settings?.logPath || 'J:\\StarCitizen\\LIVE\\logbackups\\game.log',
          balance: payload?.settings?.balance ?? 15420800,
          autoOcrEnabled: payload?.settings?.autoOcrEnabled ?? true,
          uexApiKey: payload?.settings?.uexApiKey || '',
          overlayEnabled: payload?.settings?.overlayEnabled ?? true,
          overlayOpacity: payload?.settings?.overlayOpacity ?? 0.92,
          toastEnabled: payload?.settings?.toastEnabled ?? true,
          toastBlueprintEnabled: payload?.settings?.toastBlueprintEnabled ?? true,
          toastMissionEnabled: payload?.settings?.toastMissionEnabled ?? true,
          toastReputationEnabled: payload?.settings?.toastReputationEnabled ?? true,
          toastRefineryEnabled: payload?.settings?.toastRefineryEnabled ?? true,
          toastElevatorEnabled: payload?.settings?.toastElevatorEnabled ?? true,
          toastShipDestructionEnabled: payload?.settings?.toastShipDestructionEnabled ?? true,
          auroraIntegrationEnabled: payload?.settings?.auroraIntegrationEnabled ?? true,
          auroraVolume: payload?.settings?.auroraVolume ?? 40,
        } as SettingsDto;

      case 'lookup_wiki':
      case 'get_wiki_specs':
        return {
          name: payload?.query || payload?.name || 'Cutlass Black',
          category: 'Schiff & Fahrzeug',
          manufacturer: 'Drake Interplanetary',
          role: 'Mittlerer Frachter / Gunship',
          type: 'Medium Freight / Combat',
          focus: 'Allrounder, Fracht & Kampf',
          size: '3',
          crewMin: 1,
          crewMax: 2,
          cargoScu: 46,
          quantumFuel: 2500,
          length: 29.0,
          beam: 26.5,
          height: 10.0,
          mass: 226000,
          descriptionDe: 'Die Drake Cutlass Black ist das bekannteste und vielseitigste Schiff im Verse. Mit großem Frachtraum, Side-Doors, Traktorstrahl-Aufhängung und starker Bewaffnung ist sie die erste Wahl für Händler, Söldner und Entdecker.',
          descriptionEn: 'The Drake Cutlass Black is a low-cost, easy-to-maintain medium fighter and freighter. Boasting a larger-than-average cargo hold and tractor beam mount.',
          bestDescription: 'Die Drake Cutlass Black ist das bekannteste und vielseitigste Schiff im Verse. Mit großem Frachtraum, Side-Doors, Traktorstrahl-Aufhängung und starker Bewaffnung ist sie die erste Wahl für Händler, Söldner und Entdecker.',
          descriptionHeader: '📖  BESCHREIBUNG (DEUTSCH)',
          imageUrl: 'https://media.starcitizen.tools/images/thumb/7/7b/Cutlass_Black_in_flight.png/1200px-Cutlass_Black_in_flight.png',
          thumbnailUrl: 'https://media.starcitizen.tools/images/thumb/7/7b/Cutlass_Black_in_flight.png/320px-Cutlass_Black_in_flight.png',
          webUrl: 'https://star-citizen.wiki/Cutlass_Black',
          pledgeUrl: 'https://robertsspaceindustries.com/pledge/ships/drake-cutlass/Cutlass-Black',
          msrp: 110,
          productionStatus: 'Flight-Ready',
          specs: {
            'Frachtkapazität': '46 SCU',
            'Besatzung': '1 - 2 Personen',
            'Quantum Treibstoff': '2.500 l',
            'Abmessungen (L×B×H)': '29.0 m × 26.5 m × 10.0 m',
            'Masse': '226.000 kg',
            'Fahrzeuggröße': 'Größe 3 (Medium)',
            'Waffen': '4× Size 3 Hardpoints (Gimbal S2/Fixed S3)',
            'Türme': '1× Bemanntes Dach-Geschütz (2× S3)',
            'Schilde': '1× S2 Schildgenerator',
          },
          storeLocations: [
            {
              storeName: 'New Deal',
              location: 'Teasa Spaceport, Lorville (Hurston)',
              priceAuec: 2100000,
              rentPrice1dAuec: 42000,
            }
          ]
        } as WikiInfo;

      case 'search_wiki':
        return [
          {
            name: 'Cutlass Black',
            category: 'Schiff & Fahrzeug',
            manufacturer: 'Drake Interplanetary',
            role: 'Mittlerer Frachter',
            type: 'Medium Freight',
            cargoScu: 46,
            crewMin: 1,
            crewMax: 2,
            productionStatus: 'Flight-Ready',
            thumbnailUrl: 'https://media.starcitizen.tools/images/thumb/7/7b/Cutlass_Black_in_flight.png/320px-Cutlass_Black_in_flight.png',
            webUrl: 'https://star-citizen.wiki/Cutlass_Black',
            msrp: 110,
          },
          {
            name: 'Gladius',
            category: 'Schiff & Fahrzeug',
            manufacturer: 'Aegis Dynamics',
            role: 'Leichter Jäger',
            type: 'Light Fighter',
            cargoScu: 0,
            crewMin: 1,
            crewMax: 1,
            productionStatus: 'Flight-Ready',
            thumbnailUrl: 'https://media.starcitizen.tools/images/thumb/8/87/Gladius_flying_in_space.jpg/320px-Gladius_flying_in_space.jpg',
            webUrl: 'https://star-citizen.wiki/Gladius',
            msrp: 90,
          },
          {
            name: 'Carrack',
            category: 'Schiff & Fahrzeug',
            manufacturer: 'Anvil Aerospace',
            role: 'Expedition / Deep Space',
            type: 'Large Explorer',
            cargoScu: 456,
            crewMin: 4,
            crewMax: 6,
            productionStatus: 'Flight-Ready',
            thumbnailUrl: 'https://media.starcitizen.tools/images/thumb/e/e6/Carrack_in_space.jpg/320px-Carrack_in_space.jpg',
            webUrl: 'https://star-citizen.wiki/Carrack',
            msrp: 600,
          }
        ] as WikiInfo[];

      case 'get_mining_equipment':
        return {
          lasers: [
            { id: 'helix_s1', name: 'Helix I', size: 1, power: 3900, extractionPower: 480, filterModifier: 0, throttleMinimum: 0.15, slots: 2, manufacturer: 'Thermyte', modifiers: { instability: -25, windowSize: -20, resistance: -30, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'High-power laser capable of cracking high-mass solo deposits.' },
            { id: 'arbor_mh1', name: 'Arbor MH1', size: 1, power: 2340, extractionPower: 390, filterModifier: 0, throttleMinimum: 0.1, slots: 1, manufacturer: 'Shubin Interstellar', modifiers: { instability: 0, windowSize: 0, resistance: 0, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Standard balanced Prospector factory mining head.' },
            { id: 'klein_s1', name: 'Klein-S1', size: 1, power: 3120, extractionPower: 440, filterModifier: 0, throttleMinimum: 0.1, slots: 2, manufacturer: 'Shubin Interstellar', modifiers: { instability: 10, windowSize: 20, resistance: 10, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Higher wattage with an enlarged optimal charge window.' },
            { id: 'lancet_mh1', name: 'Lancet MH1', size: 1, power: 1800, extractionPower: 320, filterModifier: 0, throttleMinimum: 0.05, slots: 3, manufacturer: 'Greycat Industrial', modifiers: { instability: -75, windowSize: 40, resistance: -20, shatterDamage: -50, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Precision laser with maximum stability for volatile Quantanium.' }
          ],
          modules: [
            { id: 'mod_focus3', name: 'Focus III', type: 'passive', powerMultiplier: 1.0, extractionMultiplier: 1.0, charges: 0, lifetimeSeconds: 0, modifiers: { instability: -25, windowSize: 20, resistance: 0, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Significantly widens optimal charge window.' },
            { id: 'mod_surge', name: 'Surge', type: 'active', powerMultiplier: 1.5, extractionMultiplier: 1.0, charges: 5, lifetimeSeconds: 7.0, modifiers: { instability: 20, windowSize: 0, resistance: -10, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Active power burst: +50% fracture power for 7 seconds.' },
            { id: 'mod_brand', name: 'Brand', type: 'passive', powerMultiplier: 1.15, extractionMultiplier: 1.0, charges: 0, lifetimeSeconds: 0, modifiers: { instability: 10, windowSize: 0, resistance: 0, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Increases continuous fracture beam power by 15%.' }
          ],
          gadgets: [
            { id: 'gadget_boremax', name: 'BoreMax', modifiers: { instability: 10, windowSize: 15, resistance: -25, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Attaches to rock to reduce resistance by -25%.' },
            { id: 'gadget_optimax', name: 'OptiMax', modifiers: { instability: -20, windowSize: 35, resistance: -10, shatterDamage: 0, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Widens the optimal charge zone and calms instability.' },
            { id: 'gadget_waveshift', name: 'WaveShift', modifiers: { instability: 0, windowSize: 0, resistance: -35, shatterDamage: -20, clusterFactor: 0, windowRate: 0, catastrophicRate: 0 }, description: 'Massive resistance reduction (-35%) for ultra-dense rocks.' }
          ],
          presets: [
            { name: 'Quantanium Asteroid (Extrem)', mineral: 'Quantanium', massKg: 5200, resistance: 72, instability: 78 },
            { name: 'Beryll Brocken (Mittel)', mineral: 'Beryl', massKg: 8500, resistance: 45, instability: 40 },
            { name: 'Gold Ader (Standard)', mineral: 'Gold', massKg: 6000, resistance: 55, instability: 50 }
          ]
        } as MiningEquipmentResponseDto;

      case 'calculate_rock_crack':
        const mass = payload?.massKg || 5000;
        const res = payload?.resistancePercent || 50;
        const reqP = Math.round(0.36 * mass);
        const delP = Math.round(3900 * (1 - res / 100));
        const rRatio = reqP > 0 ? delP / reqP : 1.0;
        return {
          powerDelivered: delP,
          powerRequired: reqP,
          ratio: Math.round(rRatio * 1000) / 1000,
          verdict: rRatio >= 1.15 ? 'solo' : rRatio >= 0.70 ? 'gadget' : 'crew',
          verdictTitle: rRatio >= 1.15 ? 'Solo machbar' : rRatio >= 0.70 ? 'Gadget / Modul nötig' : 'Multi-Crew erforderlich',
          verdictBadge: rRatio >= 1.15 ? 'SOLO BRECHBAR ✓' : rRatio >= 0.70 ? 'GADGET EMPFOHLEN ⚡' : 'ZU SCHWER FÜR SOLO ✖',
          verdictColor: rRatio >= 1.15 ? '#10B981' : rRatio >= 0.70 ? '#F59E0B' : '#EF4444',
          effectiveResistancePercent: res,
          effectiveInstabilityPercent: payload?.instabilityPercent || 40,
          windowPercent: 12.0,
          maxCrackableMassKg: Math.round(delP / (0.36 * 1.15)),
          energyCapacity: mass * 10,
          energyDecayPerSecond: mass * 0.2,
          notes: ['Laser leistet ausreichend Watt für diesen Gesteinsbrocken.'],
          alternatives: []
        } as CrackVerdictResultDto;

      case 'calculate_cargo_fit':
        const cMap = payload?.crates || { 32: 2, 16: 2 };
        const reqScu = Object.entries(cMap).reduce((s, [k, v]) => s + Number(k) * Number(v), 0);
        return {
          fits: true,
          shipName: payload?.shipName || 'Crusader C2 Hercules',
          requestedTotalScu: reqScu,
          totalCapacityScu: 696,
          totalPlacedScu: reqScu,
          remainingFreeScu: Math.max(0, 696 - reqScu),
          leftoverCrates: {},
          rejectionReasons: [],
          grids: [
            {
              gridName: 'Main Deck Front',
              gridWidthCells: 6,
              gridLengthCells: 24,
              gridHeightCells: 4,
              capacityScu: 480,
              usedScu: reqScu,
              freeScu: 480 - reqScu,
              placedCrates: []
            }
          ],
          compatibleFleetShips: [
            { shipName: 'Crusader C2 Hercules', fits: true, totalCapacityScu: 696, placedScu: reqScu, freeScu: 696 - reqScu, statusBadge: 'PASST PERFEKT ✓', statusColor: '#10B981' }
          ]
        } as CargoFitResultDto;
    }
  }

  getSettings(): Promise<SettingsDto> {
    return this.send<SettingsDto>('get_settings');
  }

  getHotasStatus(): Promise<HotasStatusDto> {
    return this.sendRequest<HotasStatusDto>('get_hotas_status');
  }

  swapHotasDevices(instanceA: number = 1, instanceB: number = 2): Promise<HotasSwapResultDto> {
    return this.sendRequest<HotasSwapResultDto>('swap_hotas_devices', { instanceA, instanceB });
  }

  exportHotasLayout(layoutName: string): Promise<{ success: boolean; message: string; targetFile?: string }> {
    return this.sendRequest<{ success: boolean; message: string; targetFile?: string }>('export_hotas_layout', { layoutName });
  }
}

export interface AutoLoadEntryDto {
  id: string;
  startUtc: string;
  kind: string;
  shopName: string;
  commodityName: string;
  totalScu: number;
  boxCount: number;
  predictedSeconds?: number | null;
  elapsedSeconds: number;
  remainingSeconds: number;
  progressPercent: number;
}

export interface ContainerPickDto {
  scu: number;
  count: number;
  unitFee: number;
  totalFee: number;
  unitTimeSeconds: number;
  totalTimeSeconds: number;
}

export interface ContainerPlanDto {
  targetScu: number;
  totalScu: number;
  shortfallScu: number;
  picks: ContainerPickDto[];
  minContainerScu: number;
  maxContainerScu: number;
  totalBoxCount: number;
  totalAutoLoadFee: number;
  totalEstimatedSeconds: number;
  hitsTarget: boolean;
  isEmpty: boolean;
}

export interface ExecHangarSnapshotDto {
  isOpen: boolean;
  greensLit: number;
  isFinalActiveTail: boolean;
  timeToTransitionSeconds: number;
  formattedCountdown: string;
  nextOpenUtc: string;
  nextCloseUtc: string;
  upcomingOpensUtc: string[];
  calibrationLabel: string;
  isCustomAnchor: boolean;
}

export const bridge = new PhotinoBridge();

export const FONT_FAMILY_MAP: Record<string, string> = {
  'Inter': "'Inter', system-ui, -apple-system, sans-serif",
  'Orbitron': "'Orbitron', 'Rajdhani', sans-serif",
  'Rajdhani': "'Rajdhani', 'Orbitron', sans-serif",
  'Roboto': "'Roboto', 'Helvetica Neue', Arial, sans-serif",
  'JetBrains Mono': "'JetBrains Mono', 'Consolas', monospace",
  'Segoe UI': "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
  'Consolas': "'Consolas', 'Courier New', Courier, monospace",
};

export function applyFontFamily(fontName: string) {
  const cssFont = FONT_FAMILY_MAP[fontName] || fontName || "'Inter', system-ui, sans-serif";
  if (typeof document !== 'undefined') {
    document.documentElement.style.setProperty('--font-family-primary', cssFont);
    document.body.style.fontFamily = cssFont;
  }
  if (typeof localStorage !== 'undefined' && fontName) {
    try {
      localStorage.setItem('sc_font_family', fontName);
    } catch {}
  }
}

// Immediately apply saved font if available in local storage
if (typeof localStorage !== 'undefined') {
  try {
    const saved = localStorage.getItem('sc_font_family');
    if (saved) {
      applyFontFamily(saved);
    }
  } catch {}
}
