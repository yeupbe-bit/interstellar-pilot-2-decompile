// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1380
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class GameSettings : MonoBehaviour
    {
        // ---- Fields ----
        public TraderHeatmapSettings TraderHeatmapSettings; // 0x18
        public VirtueChangeSettings VirtueChangeSettings; // 0x20
        public AsteroidRespawnSettings AsteroidRespawnSettings; // 0x28
        public DitchUnitSettings DitchUnitSettings; // 0x30
        public EngineEconomySettings EconomySettings; // 0x38
        public BackgroundObjectsSettings BackgroundObjectsSettings; // 0x40
        public SpaceConstructorSettings SpaceConstructorSettings; // 0x48
        public LootSettings LootSettings; // 0x50
        public RearmSettings RearmSettings; // 0x58
        public HypersleepSettings HypersleepSettings; // 0x60
        public NpcMiningSettings NpcMiningSettings; // 0x68
        public AutoTurretTargetSearchSettings AutoTurretTargetSearchSettings; // 0x70
        public NpcPiilotArrivalSettings NpcPiilotArrivalSettings; // 0x78
        public AutoRepairSettings AutoRepairSettings; // 0x80
        public GeneralFleetSettings GeneralFleetSettings; // 0x88
        public PirateRaidSettings PirateRaidSettings; // 0x90
        public TeamColourSettings TeamColourSettings; // 0x98
        public GameplaySettings GameplaySettings; // 0xA0
        public VideoSettings VideoSettings; // 0xA8
        public GasCloudSettings GasCloudSettings; // 0xB0
        public PassengerGroupSettings PassengerGroupSettings; // 0xB8
        public UIButtonColorSettings UIButtonColors; // 0xC0
        public ComponentDamageEffectSettings ComponentDamageEffectSettings; // 0xC8
        public ComponentDamageSettings ComponentDamageSettings; // 0xD0
        public DamageFlashSettings DamageFlashSettings; // 0xD8
        public SectorSecuritySettings SectorSecuritySettings; // 0xE0
        public ColorSettings ColorSettings; // 0xE8
        public NpcTargetSearchSettings NpcTargetSearchSettings; // 0xF0
        public HeatmapSettings HeatmapSettings; // 0xF8
        public HudSettings HudSettings; // 0x100
        public bool ShowQuickTractorButtonForHostileCargo; // 0x108
        public SkirmishSettings SkirmishSettings; // 0x110
        public CargoLeakageSettings CargoLeakageSettings; // 0x118
        public IntelSettings IntelSettings; // 0x120
        public ActiveSectorPathfindingSettings ActiveSectorPathfindingSettings; // 0x128
        public FormationSettings FormationSettings; // 0x130
        public DistanceSettings DistanceSettings; // 0x138
        public HudCameraSettings HudCameraSettings; // 0x140
        public TractorBeamSettings TractorBeamSettings; // 0x148
        public int MinorFactionNetWorthThreshold; // 0x150
        public UnstableWormholeSettings UnstableWormholeSettings; // 0x158
        public SectorIntelSettings SectorIntelSettings; // 0x160
        public SandboxPlayerSettings SandboxPlayerSettings; // 0x168
        public AutoSaveSettings AutoSaveSettings; // 0x170
        public PassengerFareSettings PassengerFareSettings; // 0x178
        public ModdedUnitSeederSettings ModdedUnitSettings; // 0x180
        public MercenarySettings MercenarySettings; // 0x188
        public DialogEventSettings DialogEventSettings; // 0x190
        public float MoonTimePerRevolution; // 0x198
        public SectorMapSettings SectorMapSettings; // 0x1A0
        public SaveGameSettings SaveGameSettings; // 0x1A8
        public float TurretBuildDistanceRadiusMultiplier; // 0x1B0
        public DynamicCommsSettings DynamicCommsSettings; // 0x1B8
        public float AIMineAvoidanceCheckDistance; // 0x1C0
        public MissionSettings MissionSettings; // 0x1C8
        public MissionSpecSettings MissionSpecSettings; // 0x1D0
        public float EquipmentDealerNodeWaitTime; // 0x1D8
        public AsteroidFieldPlacementSettings DefaultAsteroidPlacementSettings; // 0x1E0
        public UniverseBoundsSettings UniverseBoundsSettings; // 0x1E8
        public float MinDistanceBetweenStations; // 0x1F0
        public float MinDistanceBetweenMinorStations; // 0x1F4
        public DebugSettings DebugSettings; // 0x1F8
        public PerformanceSettings PerformanceSettings; // 0x200
        public GameAudioSettings AudioSettings; // 0x208
        public SandboxSettings SandboxSettings; // 0x210
        public WorldSeedSettings DefaultWorldSeedSettings; // 0x218
        public int AIShipCapPerScene; // 0x220
        public int NumAutosaves; // 0x224
        public bool SaveOnlyWhenDocked; // 0x228
        public float PlayerAmbientSoundVolumeMultiplier; // 0x22C
        public int PlayerMessagesMaxUnimportant; // 0x230
        public int FactionMinShortNameChars; // 0x234
        public int FactionMaxShortNameChars; // 0x238
        public int FactionMaxLongNameChars; // 0x23C
        public int FactionMinNameChars; // 0x240
        public float MiningProbabilityDamageRef; // 0x244
        public Color TargetSpeakingActiveColor; // 0x248
        public Color TargetSpeakingInactiveColor; // 0x258
        public int BountyMinCreditsPlaced; // 0x268
        public float BountyProbabilityForEachPilot; // 0x26C
        public float BountyGroupMinRewardMultiplier; // 0x270
        public float BountyGroupMaxRewardMultiplier; // 0x274
        public float CostToRepairShieldPoint; // 0x278
        public float OwnedStationShipRepairMultiplier; // 0x27C
        public bool RecordFactionTransactionForAI; // 0x280
        public int NumberOfFactionTransactionsHistory; // 0x284
        public float UIUnderConstructionDrawDistance; // 0x288
        public float ConstructionTimePerHp; // 0x28C
        public float DismantlingTimePerHp; // 0x290
        public float ConstructionInitialHealth; // 0x294
        public bool CanEntershipFromAnyDistance; // 0x298
        public bool CanTransferCargoFromAnyDistance; // 0x299
        public float ClaimShipDistance; // 0x29C
        public float EnterShipDistance; // 0x2A0
        public float TransferCargoDistance; // 0x2A4
        public float MaxTransferCargoDistance; // 0x2A8
        public float CargoDeployMinDistanceFromWormhole; // 0x2AC
        public float CargoDeployMinDistanceFromDockableStations; // 0x2B0
        public NpcPilotBehaviourSettings AiUnitControllerSettings; // 0x2B8
        public NpcPilotBehaviourMineDropSettings NpcPilotBehaviourMineDropSettings; // 0x2C0
        public float AIPreferredThrottleWhenAvoiding; // 0x2C8
        public bool TurretInaccuracyEnabled; // 0x2CC
        public FactionSettings FactionSettings; // 0x2D0
        public DateTime DefaultScenarioStartDate; // 0x2D8
        public float ComponentRepairCostMultiplier; // 0x2E0
        public float GameTimeToRealTimeConversion; // 0x2E4
        public WorldPlayerPermissions DefaultWorldPermissions; // 0x2E8
        public WealthLevels WealthLevels; // 0x2F0
        public WealthLevels PowerLevels; // 0x2F8
        public Sector LoadGameScenePrefab; // 0x300
        public float AbortMissionPenaltyMultiplier; // 0x308
        public float ActiveUnitMaxRollAngle; // 0x30C
        public float ActiveUnitMaxRollTurnValue; // 0x310
        public float ActiveUnitRollLerp; // 0x314
        public float ActiveUnitTurnArrivalAggression; // 0x318
        public Color AffordableColor; // 0x31C
        public bool AIActivePilotAvoidProximitityToLargerCombatTarget; // 0x32C
        public float AISelectBestCombatTargetMinFrequency; // 0x330
        public float AISelectBestCombatTargetMaxFrequency; // 0x334
        public float AIActivePilotTurnChangeRate; // 0x338
        public bool AICloakingUpdateEnabled; // 0x33C
        public bool AICollisionDamageEnabled; // 0x33D
        public float AIDockMinCoolDownTime; // 0x340
        public float AIDockPlayerOwnedMinCoolDownTime; // 0x344
        public float AIDockPlayerOwnedPreferredCoolDownTime; // 0x348
        public float AIDockPreferredCoolDownTime; // 0x34C
        public bool AIFiringUpdateEnabled; // 0x350
        public float AIGroupCombatCooldownTime; // 0x354
        public float AIGroupSpawnMinPlayerDistance; // 0x358
        public float AIGroupStaleTargetRemoveTime; // 0x35C
        public float AILostCloakedTargetCoolDownTime; // 0x360
        public float AILostCombatCombatCoolDownTime; // 0x364
        public float AIMaxMineAvoidDist; // 0x368
        public float AIMineSafeDistanceMinMultiplier; // 0x36C
        public float AIMineSafeDistanceMultiplier; // 0x370
        public float AIMinTradeOpinion; // 0x374
        public float AIPilotRegroupDist; // 0x378
        public float AIPointDefenseDeploymentProbability; // 0x37C
        public float AIPointDefenseMaxDeploymentRange; // 0x380
        public float AIPointDefenseMinMissileLifetime; // 0x384
        public float AIPointDefenseUpdateInterval; // 0x388
        public float AITimeBetweenPathfinding; // 0x38C
        public float AITurretExistingTargetScore; // 0x390
        public float AITurretPreferredTargetScore; // 0x394
        public bool AllowAiGroupSpawners; // 0x398
        public bool AllowPlayerDock; // 0x399
        public float AsteroidSpawnMaxForce; // 0x39C
        public float AsteroidSpawnMinForce; // 0x3A0
        public List<UnitAttributeLevels> AttributeLevels; // 0x3A8
        public int AttributePointsPerLevel; // 0x3B0
        public float AudioCombatMusicTimeout; // 0x3B4
        public bool CanEjectCargoWhileDocked; // 0x3B8
        public float CloakedPlayerUnitAlphaRange; // 0x3BC
        public float CloakedUnitAlphaRange; // 0x3C0
        public bool CollisionDamageEnabled; // 0x3C4
        public ShieldDamageType CollisionShieldDamageType; // 0x3C8
        public float TurretInaccuracyDmgWeight; // 0x3CC
        public float TurretInaccuracyNormalWeight; // 0x3D0
        public float TurretMaxInaccuracyDegrees; // 0x3D4
        public int DamageParticlesMaxCount; // 0x3D8
        public float DamageParticlesMaxHealth; // 0x3DC
        public float DamageParticlesMinHealth; // 0x3E0
        public float DamageParticlesThreshold; // 0x3E4
        public float DamageShakeDuration; // 0x3E8
        public float DamageToShakeMagnitudeMultiplier; // 0x3EC
        public float DebrisLifetime; // 0x3F0
        public float DestroyedUnitCargoDropPower; // 0x3F4
        public float DestroyedUnitMaxDroppedCargo; // 0x3F8
        public float DestroyedUnitMinDroppedCargo; // 0x3FC
        public bool DestroyedUnitsCreateDebris; // 0x400
        public float DockableDistance; // 0x404
        public float EjectCargoForce; // 0x408
        public float EnginePowerToEnergyUsage; // 0x40C
        public bool EquipmentDealerInfiniteCargo; // 0x410
        public float ExpireCargoInActiveSceneDistanceFromCamera; // 0x414
        public float ExplosionDamageToForceRatio; // 0x418
        public float ExplosionTorqueMultiplier; // 0x41C
        public float HyperdriveAcceleration; // 0x420
        public float HyperdriveMovespeed; // 0x424
        public float InactiveFireMultiplier; // 0x428
        public float InactiveGroupMoveSpdMultiplier; // 0x42C
        public float JumpGateExitDistance; // 0x430
        public CargoClass[] LootableCargoClasses; // 0x438
        public float LootableCargoMaxMultiplier; // 0x440
        public int[] LootableCargoMaxValues; // 0x448
        public int[] LootableCargoMinValues; // 0x450
        public float[] LootableCargoShipValueDivisors; // 0x458
        public float LootContainerMaxAngularVelocity; // 0x460
        public float LootContainerMinAngularVelocity; // 0x464
        public float LootSpawnMaxForce; // 0x468
        public float LootSpawnMinForce; // 0x46C
        public int MaxAttributePoints; // 0x470
        public float MaxDamageParticlesTime; // 0x474
        public int MaxDynamicMissions; // 0x478
        public float MaxShieldRestoreDelay; // 0x47C
        public float MaxShieldRestoreDelayValue; // 0x480
        public float MinDamageParticlesTime; // 0x484
        public float MinShieldRestoreDelay; // 0x488
        public float MissionsDeliverShipPercentage; // 0x48C
        public int MissionsDeliverShipBaseIncome; // 0x490
        public float PassengersGroupExpireTime; // 0x494
        public int PassengersPreferredGroupCount; // 0x498
        public float PlayerAutoTargetArmedScore; // 0x49C
        public float PlayerAutoTargetBearingScore; // 0x4A0
        public float PlayerAutoTargetDistanceScore; // 0x4A4
        public float PlayerAutoTargetHostileScore; // 0x4A8
        public float PlayerAutoTargetLockedMissileScore; // 0x4AC
        public float PlayerAutoTargetMaxDistance; // 0x4B0
        public float PlayerDamageMultiplier; // 0x4B4
        public bool PlayerXpEnabled; // 0x4B8
        public bool QuickMsgLinksEnabled; // 0x4B9
        public bool ReduceLaserDamageWithRange; // 0x4BA
        public float RegroupSpdChangeThreshold; // 0x4BC
        public float RegroupSpdChangeThresholdUpper; // 0x4C0
        public bool RetainLootOwnership; // 0x4C4
        public float ShieldRelativeRegenRate; // 0x4C8
        public float ShieldRestoreNormalizedValue; // 0x4CC
        public GameObject ShieldRingPrefab; // 0x4D0
        public float ShowCapacitorLowerThreshold; // 0x4D8
        public float ShowCapacitorUpperThreshold; // 0x4DC
        public bool ShowMissionMsgs; // 0x4E0
        public bool ShowObjectiveMsgs; // 0x4E1
        public float SpawnAsteroidMaxAngularVelocity; // 0x4E4
        public float SpawnAsteroidMaxRandomAngle; // 0x4E8
        public float SpawnAsteroidMinAngularVelocity; // 0x4EC
        public float SpeechModelMinTimeBeforeRepeat; // 0x4F0
        public Color TextCargoColor; // 0x4F4
        public Color TextHeadingColor; // 0x504
        public Color TextUnitClassColor; // 0x514
        public UnitType TractorableUnitTypes; // 0x524
        public float TractorBeamRetractSpeed; // 0x528
        public float TractorBreakDistance; // 0x52C
        public float TractorMaxForceApplyDist; // 0x530
        public float TractorMinForceApplyDist; // 0x534
        public Color UnaffordableColor; // 0x538
        public float UndockDistance; // 0x548
        public float UnitCollisionDamageFactor; // 0x54C
        public float UnitCollisionDamageForceThreshold; // 0x550
        public float UnitCollisionEngineCooldownThreshold; // 0x554
        public float UnitCollisionImmobilizationFactor; // 0x558
        public float UnitCollisionMaxImmobileTime; // 0x55C
        public float UnitDefaultAngularDrag; // 0x560
        public float UnitDesctructionMinTorqueMultiplier; // 0x564
        public float UnitDesctructionTorqueMultiplier; // 0x568
        public bool UnitRollEnabled; // 0x56C
        public int PilotNameMinChars; // 0x570
        public int PilotNameMaxChars; // 0x574
        public int PilotTitleMinChars; // 0x578
        public int PilotTitleMaxChars; // 0x57C
        public float NewStationPlayerNotificationProbability; // 0x580
        public float NewStationPlayerNotificationMaxJumpDistance; // 0x584
        public float NewStationPlayerNotificationMinTimeBeforeShow; // 0x588
        public bool AllowFleetToSetHomeBaseToUnownedUnalliedCapitalShip; // 0x58C
        public int MaxPlayerFleetStackedOrders; // 0x590
        public float MaxExploreRangeGateDistanceMultiplier; // 0x594
        public float ProjectileVelocityInheritanceFactor; // 0x598
        public float ExplosionDamageFalloutPower; // 0x59C
        public float AIMinSpeedToDeployMine; // 0x5A0
        public bool BanditsAlwaysAtWarWithBandits; // 0x5A4
        public string[] RandomTitles; // 0x5A8
        public PilotRankingSystem DefaultRankingSystem; // 0x5B0
        public float ScanRange; // 0x5B8
        public float UIAutoMultiSelectTime; // 0x5BC

        // ---- Methods ----

        // RVA: 0x1FD64EC Offset: 0x1FD64EC
        public void .ctor()
        {
            if ((*(0x3B0B2D2) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UnitAttributeLevels>));
                x21 = (this + 0x244);
                goto L_1FD653C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitAttributeLevels>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitAttributeLevels>));
            *(0x3B0B2D2) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitAttributeLevels>));
            x21 = (this + 0x244);
            L_1FD653C:
            this.MoonTimePerRevolution = 0x42f00000;
            this.EquipmentDealerNodeWaitTime = 0x43b40000;
            this.AIShipCapPerScene = *(0x2B430D8);
            this.MinorFactionNetWorthThreshold = 0x26;
            this.PlayerMessagesMaxUnimportant = *(0x2B431A0);
            this.AIMineAvoidanceCheckDistance = 0x43af0000;
            this.MinDistanceBetweenStations = *(0x2B430D0);
            this.PlayerAmbientSoundVolumeMultiplier = 0x3e99;
            this.ShowQuickTractorButtonForHostileCargo = 1;
            this.TurretBuildDistanceRadiusMultiplier = 0x3fc00000;
            this.FactionMinNameChars = 3;
            MEM64(x21) = *(0x2B431B0);
            MEM64(x21 + 0x8) = ?;
            MEM64((this + 0x264)) = 0x3f801388;
            MEM64(x21 + 0x28) = *(0x2B431C0);
            this.NumberOfFactionTransactionsHistory = 0x1e;
            this.OwnedStationShipRepairMultiplier = 0x3f400000;
            this.RecordFactionTransactionForAI = 1;
            MEM64(x21 + 0x44) = *(0x2B431D0);
            MEM64(x21 + 0x58) = *(0x2B431E0);
            MEM64((this + 0x2ac)) = 0x4348;
            this.AIPreferredThrottleWhenAvoiding = 0x3f19;
            this.TurretInaccuracyEnabled = 1;
            local_8 = 0;
            System.DateTime.ctor((sp + 8), 0x8bb, 11, 0x10);
            this.DefaultScenarioStartDate = 0;
            this.ComponentRepairCostMultiplier = *(0x2B430E0);
            MEM64(x21 + 0xC4) = *(0x2B431F0);
            MEM64(x21 + 0xD4) = *(0x2B43200);
            this.AISelectBestCombatTargetMinFrequency = *(0x2B430E8);
            this.AIDockMinCoolDownTime = ?;
            this.AIDockPlayerOwnedPreferredCoolDownTime = *(0x2B430F0);
            MEM32(this + 0x328) = 0x3f800000;
            this.AIActivePilotTurnChangeRate = 0x3f000000;
            this.AIActivePilotAvoidProximitityToLargerCombatTarget = 1;
            this.AICloakingUpdateEnabled = 1;
            this.AIFiringUpdateEnabled = 1;
            MEM64(x21 + 0x110) = *(0x2B43210);
            MEM64(x21 + 0x118) = *(0x2B43220);
            MEM64(x21 + 0x130) = *(0x2B43230);
            this.AIPointDefenseMinMissileLifetime = 0x3fc00000;
            MEM64((x21 + 0x144)) = *(0x2B43240);
            this.AllowAiGroupSpawners = 1;
            MEM64(x21 + 0x158) = *(0x2B430F8);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FD6950;
            System.Collections.Generic.List<object>.ctor(x0);
            this.AttributeLevels = x0;
            IL2CPP_WRITE_BARRIER((this + 0x3a8), x0);
            this.AttributePointsPerLevel = 0x41c8;
            this.CanEjectCargoWhileDocked = 1;
            MEM64(x21 + 0x178) = *(0x2B43100);
            this.CollisionShieldDamageType = 2;
            MEM64(x21 + 0x188) = *(0x2B43108);
            MEM64((this + 0x3d4)) = 0x41200004;
            MEM64((x21 + 0x198)) = *(0x2B43250);
            this.DebrisLifetime = *(0x2B43260);
            this.DamageToShakeMagnitudeMultiplier = 0x3ca3;
            MEM64(x21 + 0x1C0) = *(0x2B43110);
            this.EnginePowerToEnergyUsage = 0x40800000;
            this.EquipmentDealerInfiniteCargo = 1;
            MEM64(x21 + 0x1D0) = *(0x2B43270);
            MEM64(x21 + 0x1D8) = *(0x2B43280);
            this.LootableCargoMaxMultiplier = 0x40000000;
            this.MaxAttributePoints = 0x4100;
            this.MaxDynamicMissions = 3;
            this.LootContainerMaxAngularVelocity = *(0x2B43290);
            MEM64((x21 + 0x238)) = *(0x2B432A0);
            MEM64((this + 0x48c)) = 0x2ee;
            MEM64((this + 0x494)) = 0x43fa000a;
            MEM64((x21 + 0x258)) = *(0x2B432B0);
            MEM64((this + 0x4ac)) = 0x4120447a;
            this.PlayerDamageMultiplier = 0x3f400000;
            this.PlayerXpEnabled = 1;
            MEM64(x21 + 0x278) = *(0x2B43118);
            this.ShieldRelativeRegenRate = *(0x2B43120);
            this.ShowCapacitorLowerThreshold = *(0x2B43128);
            this.SpawnAsteroidMaxAngularVelocity = 0x42700000;
            this.RetainLootOwnership = 1;
            MEM64((x21 + 0x2a4)) = *(0x2B432C0);
            MEM64((x21 + 0x2b4)) = *(0x2B432D0);
            MEM64((x21 + 0x2c4)) = *(0x2B432D0);
            MEM64(this + 0x518) = 0x3f800000;
            MEM64(this + 0x520) = 0x3f800005;
            MEM64((x21 + 0x2e4)) = *(0x2B432E0);
            MEM64((x21 + 0x2f4)) = *(0x2B42460);
            this.UndockDistance = 0x42483f80;
            this.UnitCollisionDamageForceThreshold = 0x40a00000;
            MEM64((x21 + 0x314)) = *(0x2B432F0);
            this.PilotNameMinChars = *(0x2B43300);
            this.NewStationPlayerNotificationProbability = *(0x2B43130);
            this.UnitDesctructionTorqueMultiplier = 0x41200000;
            this.UnitRollEnabled = 1;
            this.NewStationPlayerNotificationMinTimeBeforeShow = 0x44160000;
            this.MaxPlayerFleetStackedOrders = 8;
            MEM64(x21 + 0x350) = *(0x2B43310);
            this.ScanRange = *(0x2B43138);
            UnityEngine.MonoBehaviour.ctor(this);
            return;
            L_1FD6950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
