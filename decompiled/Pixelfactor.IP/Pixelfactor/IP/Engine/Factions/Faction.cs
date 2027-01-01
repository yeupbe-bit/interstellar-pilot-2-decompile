// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1920
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class Faction : MonoBehaviour, ICreditsSource
    {
        // ---- Fields ----
        private FactionTradeNetwork tradeNetwork; // 0x18
        public const float NeutralVirtue = 0.5;
        public const float SlightlyHighVirtue = 0.6;
        public const float HighVirtue = 0.7;
        public const float SlightlyLowVirtue = 0.4;
        public const float LowVirtue = 0.3;
        internal bool CouldHaveFleetsWithRestrictedSpend; // 0x20
        public List<AvatarProfile> PersonAvatarProfiles; // 0x28
        public FactionIntelProcessor IntelProcessor; // 0x30
        public FleetFormationStyle PreferredFormationStyle; // 0x38
        internal bool WasSeeded; // 0x40
        private FactionFleetComposition fleetComposition; // 0x48
        public Color TeamColour; // 0x50
        public bool IsIgnoredByAI; // 0x60
        private FactionTypeInfo factionTypeInfo; // 0x68
        private Sector homeSector; // 0x70
        private Nullable<Vector3> homeSectorPosition; // 0x78
        private Person leaderPerson; // 0x88
        public FactionIntelScanner IntelScanner; // 0x90
        private int creditsReserve; // 0x98
        public FactionIntel Intel; // 0xA0
        public FactionHeatmap Heatmap; // 0xA8
        private List<CargoTrader> validTraderTargets; // 0xB0
        private bool validTargetTargetsFoundRefinery; // 0xB8
        internal HashSet<Sector> controlledSectors; // 0xC0
        private Nullable<float> lastValidTraderTargetCacheTime; // 0xC8
        public const float MinOpinionForOtherFactionToDock = -0.4;
        private long highestEverNetWorth; // 0xD0
        private double spawnTime; // 0xD8
        public int AdditionalRpProvision; // 0xE0
        public float MinAIUnitControllerCombatEfficiency; // 0xE4
        public float MaxAIUnitControllerCombatEfficiency; // 0xE8
        public const float WorstOpinion = -1;
        public const float BestOpinion = 1;
        public const float SlightlyFriendlyOpinion = 0.25;
        public const float FriendlyOpinion = 0.5;
        public const float UnfriendlyOpinion = -0.5;
        public const float SlightlyUnfriendlyOpinion = -0.25;
        public const float NeutralOpinion = 0;
        private HashSet<int> autopilotExcludedSectors; // 0xF0
        private float lastCachedNetWorthTime; // 0xF8
        private long cachedNetWorth; // 0x100
        private FactionBountyBoard bountyBoard; // 0x108
        public FactionAISettings AISettings; // 0x110
        private float lastTransactionTime; // 0x118
        private List<FactionTransaction> recentTransactions; // 0x120
        private Faction cachedNearestControlledSectorFaction; // 0x128
        private float lastCachedNearestControlledSectorFaction; // 0x130
        private Faction.UnitLostHandler UnitLost; // 0x138
        public FactionStats Stats; // 0x140
        public float TradeEfficiency; // 0x148
        public float Aggression; // 0x14C
        public float Virtue; // 0x150
        public float Greed; // 0x154
        public float Cooperation; // 0x158
        public bool DynamicFactionAttitudes; // 0x15C
        private int credits; // 0x160
        private Dictionary<int, FactionAttitude> relationMap; // 0x168
        private List<FactionAttitude> relations; // 0x170
        private Dictionary<int, FactionRecentDamage> recentDamageReceived; // 0x178
        public bool CreateMissions; // 0x180
        public string Description; // 0x188
        public bool DestroyWhenNoUnits; // 0x190
        private EngineASX engine; // 0x198
        private FactionAIBase factionAi; // 0x1A0
        private List<Fleet> fleets; // 0x1A8
        public bool IsCivilian; // 0x1B0
        public FactionType FactionType; // 0x1B4
        private List<MissionSpec> missionSpecs; // 0x1B8
        public string Name; // 0x1C0
        private float nextRecentAttacksChkTime; // 0x1C8
        private float nextFactionAIUpdate; // 0x1CC
        public PilotRankingSystem PilotRankingSystem; // 0x1D0
        public float RequisitionPointMultiplier; // 0x1D8
        public List<CargoClass> RestrictedTradeGoods; // 0x1E0
        public string ShortName; // 0x1E8
        public bool ShouldFactionShowMissionSpecs; // 0x1F0
        public bool TradeIllegalGoods; // 0x1F1
        public int UniqueId; // 0x1F4
        private const int defaultUnitCollectionCapacity = 30;
        private HashSet<Unit> units; // 0x1F8
        private Dictionary<UnitType, List<Unit>> unitsByType; // 0x200
        private HashSet<Person> people; // 0x208
        internal FactionSpawnerSpawnType SpawnType; // 0x210
        private int generatedNameId; // 0x218
        private int generatedSuffixId; // 0x21C
        private int hostilityTimeoutCheckIndex; // 0x220
        private static Queue<int> recentDamageProcessQueue; // 0x0

        // ---- Methods ----

        // RVA: 0x20C0424 Offset: 0x20C0424
        internal void OnFactionStartedClaimingSameUnit(Unit unitBeingClaimed, ClaimingFaction ourClaim, Faction otherFaction, Unit otherFactionUnit)
        {
            if ((*(0x3B0BA24) & 1) != 0) {
                x1 = unitBeingClaimed;
                x19 = otherFactionUnit;
                x2 = ourClaim;
                x20 = otherFaction;
                x21 = ourClaim;
                x22 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = otherFaction;
                x4 = otherFactionUnit;
                goto L_20C046C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA24) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C046C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = this.factionAi;
                goto L_20C0480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = this.factionAi;
            L_20C0480:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_20C04BC;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C04D0;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFactionStartedClaimingSameUnit(this.factionAi, x1, ourClaim, otherFaction, otherFactionUnit); // tail call
            return;
            L_20C04BC:
            return;
            L_20C04D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C06B4 Offset: 0x20C06B4
        public HashSet<Sector> get_ControlledSectors()
        {
            return this.controlledSectors;
        }

        // RVA: 0x20C06BC Offset: 0x20C06BC
        public IEnumerable<FactionRecentDamage> GetRecentDamageItems()
        {
            if ((*(0x3B0BA25) & 1) != 0) {
                x19 = this;
                goto L_20C06E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.get_Values()));
            *(0x3B0BA25) = 1;
            L_20C06E8:
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C0708;
            }
            return System.Collections.Generic.Dictionary<int, object>.get_Values(this.recentDamageReceived); // tail call
            L_20C0708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C070C Offset: 0x20C070C
        public FactionRecentDamage GetRecentDamageItem(Faction faction)
        {
            if ((*(0x3B0BA26) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20C0740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.TryGetValue()));
            *(0x3B0BA26) = 1;
            L_20C0740:
            local_8 = 0;
            if (faction == 0) goto L_20C0784;
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C0784;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.recentDamageReceived, MEM32(faction + 0x1F4), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_20C0784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0788 Offset: 0x20C0788
        public FactionRecentDamage GetOrCreateRecentDamageItem(Faction faction)
        {
            if ((*(0x3B0BA27) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20C07C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.TryGetValue()));
            *(0x3B0BA27) = 1;
            L_20C07C8:
            local_8 = 0;
            if (faction == 0) goto L_20C0834;
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C0834;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.recentDamageReceived, MEM32(faction + 0x1F4), (sp + 8));
            if ((t1 & 1) != 0) goto L_20C0820;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.CreateNewRecentDamage(t1, faction);
            local_8 = t2;
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                x2 = t2;
                goto L_20C0834;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.recentDamageReceived, MEM32(faction + 0x1F4), t2);
            L_20C0820:
            return t2;
            L_20C0834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0838 Offset: 0x20C0838
        private FactionRecentDamage CreateNewRecentDamage(Faction faction)
        {
            if ((*(0x3B0BA28) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionRecentDamage));
                goto L_20C086C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionRecentDamage));
            *(0x3B0BA28) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionRecentDamage));
            L_20C086C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20C08A4;
            Pixelfactor.IP.Engine.Factions.FactionRecentDamage.ctor(x0);
            MEM64(x0 + 0x20) = faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), faction);
            return x0;
            L_20C08A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C08A8 Offset: 0x20C08A8
        public void ToggleAllowSectorNavigation(Sector sector)
        {
            if ((*(0x3B0BA29) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C0908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA29) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C0908:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C0918;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C0918:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20C093C;
            }
            return;
            L_20C093C:
            if (sector == 0) goto L_20C09AC;
            if (this.autopilotExcludedSectors == 0) {
                x0 = this.autopilotExcludedSectors;
                goto L_20C09AC;
            }
            t2 = System.Collections.Generic.HashSet<int>.Contains(this.autopilotExcludedSectors, MEM32(sector + 0x70));
            if (this.autopilotExcludedSectors == 0) {
                x0 = t2;
                goto L_20C09AC;
            }
            if ((t2 & 1) == 0) {
                x8 = this.autopilotExcludedSectors;
                goto L_20C098C;
            }
            return System.Collections.Generic.HashSet<int>.Remove(this.autopilotExcludedSectors, MEM32(sector + 0x70)); // tail call
            L_20C098C:
            return System.Collections.Generic.HashSet<int>.Add(x8, MEM32(sector + 0x70)); // tail call
            L_20C09AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C09B0 Offset: 0x20C09B0
        internal void ClearGeneratedName()
        {
            if ((*(0x3B0BA2A) & 1) != 0) {
                x19 = this;
                goto L_20C09DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BA2A) = 1;
            L_20C09DC:
            if (((this.generatedNameId >> 31) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = 0x3b06000;
                goto L_20C0A50;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = 0x3b06000;
                goto L_20C0A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = 0x3b06000;
            L_20C0A00:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20C0A1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20C0A1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C0A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C0A30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C0ACC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398);
                goto L_20C0ACC;
            }
            Pixelfactor.IP.Engine.Factions.FactionNames.FreeName(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398), this.generatedNameId);
            L_20C0A50:
            if (((this.generatedSuffixId >> 31) & 1) != 0) goto L_20C0AB8;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20C0A68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20C0A68:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20C0A84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20C0A84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C0A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C0A98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C0ACC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398);
                goto L_20C0ACC;
            }
            Pixelfactor.IP.Engine.Factions.FactionNames.FreeSuffix(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398), this.generatedSuffixId);
            L_20C0AB8:
            this.generatedNameId = f0;
            return;
            L_20C0ACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0AD0 Offset: 0x20C0AD0
        internal void OnSectorNotControlled(Sector sector)
        {
            if ((*(0x3B0BA2B) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_20C0B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Sector>.Remove()));
            *(0x3B0BA2B) = 1;
            L_20C0B00:
            if (this.controlledSectors == 0) {
                x0 = this.controlledSectors;
                goto L_20C0B24;
            }
            return System.Collections.Generic.HashSet<object>.Remove(this.controlledSectors, sector); // tail call
            L_20C0B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0B28 Offset: 0x20C0B28
        internal void OnSectorControlled(Sector sector)
        {
            if ((*(0x3B0BA2C) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_20C0B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Sector>.Add()));
            *(0x3B0BA2C) = 1;
            L_20C0B58:
            if (this.controlledSectors == 0) {
                x0 = this.controlledSectors;
                goto L_20C0B90;
            }
            System.Collections.Generic.HashSet<object>.Add(this.controlledSectors, sector);
            if (this.Intel == 0) {
                x0 = this.Intel;
                goto L_20C0B90;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(this.Intel, sector); // tail call
            L_20C0B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0B94 Offset: 0x20C0B94
        public bool RequestToJoinInWar(Faction requestor, FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BA2D) & 1) != 0) {
                x1 = requestor;
                x19 = this;
                x2 = warDeclaration;
                x21 = warDeclaration;
                x22 = requestor;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C0C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} was requested to join an aggressive war against {1}. Response: {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} was requested to join a defensive war against {1}. Response: {2}" /* string literal */);
            *(0x3B0BA2D) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C0C0C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.factionAi;
                goto L_20C0C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.factionAi;
            L_20C0C20:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C0C58;
            if (this.factionAi == 0) {
                x0 = t1;
                goto L_20C0D58;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionWarRequestHandler.HandleRequest(requestor, MEM64(this.factionAi + 0xA8), warDeclaration);
            x20 = t2;
            goto L_20C0C5C;
            L_20C0C58:
            x20 = 0;
            L_20C0C5C:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C0C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C0C74:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C0D3C;
            }
            if (warDeclaration == 0) {
                x0 = t3;
                goto L_20C0D58;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = MEM64(warDeclaration + 0x18);
                goto L_20C0C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = MEM64(warDeclaration + 0x18);
            L_20C0C98:
            t4 = UnityEngine.Object.op_Equality(requestor, x23);
            if ((t4 & 1) == 0) {
                x25 = &slot(typeof(bool));
                goto L_20C0CD4;
            }
            local_c = (x20 & 1);
            x0 = typeof(bool);
            x1 = (sp + 12);
            x21 = MEM64(warDeclaration + 0x20);
            x22 = &slot("Faction {0} was requested to join an aggressive war against {1}. Response: {2}" /* string literal */);
            goto L_20C0CF0;
            L_20C0CD4:
            local_8 = (x20 & 1);
            x0 = MEM64(x25);
            x1 = (sp + 8);
            x21 = MEM64(x21 + 0x18);
            x22 = &slot("Faction {0} was requested to join a defensive war against {1}. Response: {2}" /* string literal */);
            L_20C0CF0:
            il2cpp_helper_0xB0EA88(x0);
            t5 = System.String.Format(MEM64(x22), this, x21, x0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t5;
                goto L_20C0D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t5;
            L_20C0D28:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 2);
            L_20C0D3C:
            return (x20 & 1);
            L_20C0D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0D70 Offset: 0x20C0D70
        public HashSet<int> get_AutopilotExcludedSectors()
        {
            return this.autopilotExcludedSectors;
        }

        // RVA: 0x20C0D78 Offset: 0x20C0D78
        public void RemoveRecentDamageFrom(Faction faction)
        {
            if ((*(0x3B0BA2E) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20C0DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.Remove()));
            *(0x3B0BA2E) = 1;
            L_20C0DA8:
            if (faction == 0) goto L_20C0DD0;
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C0DD0;
            }
            return System.Collections.Generic.Dictionary<int, object>.Remove(this.recentDamageReceived, MEM32(faction + 0x1F4)); // tail call
            L_20C0DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0DD4 Offset: 0x20C0DD4
        public void add_UnitLost(Faction.UnitLostHandler value)
        {
            if ((*(0x3B0BA2F) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_20C0E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.UnitLostHandler));
            *(0x3B0BA2F) = 1;
            L_20C0E08:
            x20 = (this + 0x138);
            x21 = this.UnitLost;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.UnitLostHandler));
            L_20C0E18:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_20C0E40;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_20C0E6C;
            }
            x8 = t1;
            L_20C0E40:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_20C0E18;
            }
            return;
            L_20C0E6C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x20C0E74 Offset: 0x20C0E74
        public void remove_UnitLost(Faction.UnitLostHandler value)
        {
            if ((*(0x3B0BA30) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_20C0EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.UnitLostHandler));
            *(0x3B0BA30) = 1;
            L_20C0EA8:
            x20 = (this + 0x138);
            x21 = this.UnitLost;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.UnitLostHandler));
            L_20C0EB8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_20C0EE0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_20C0F0C;
            }
            x8 = t1;
            L_20C0EE0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_20C0EB8;
            }
            return;
            L_20C0F0C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x20C0334 Offset: 0x20C0334
        public bool get_IsCivilianFromFactionType()
        {
            if (this.FactionType <= 0x80) {
                x8 = this.FactionType;
                goto L_20C0368;
            }
            if (this.FactionType <= 0x200) {
                x8 = this.FactionType;
                goto L_20C0390;
            }
            if (this.FactionType == 2) goto L_20C03B0;
            if (this.FactionType != 8) goto L_20C03A8;
            return (this.IsCivilian != 0 ? 1 : 0);
            L_20C0368:
            if (x8 > 4) {
                x0 = 1;
                goto L_20C0384;
            }
            if (((1 << x8) & 0x16) != 0) {
                x0 = 1;
                goto L_20C03A4;
            }
            x0 = 1;
            L_20C0384:
            if (x8 == 0x80) goto L_20C03A4;
            goto L_20C03A8;
            L_20C0390:
            if (x8 == 0x100) {
                x0 = 1;
                goto L_20C03A4;
            }
            if (x8 != 0x200) goto L_20C03A8;
            x0 = 1;
            L_20C03A4:
            return x0;
            L_20C03A8:
            return 0;
            L_20C03B0:
            return 1;
        }

        // RVA: 0x20C0F14 Offset: 0x20C0F14
        public string GetReputationDescription()
        {
            return Pixelfactor.IP.Engine.Factions.FactionPersonalityDescriber.GetDescription(this); // tail call
        }

        // RVA: 0x20C0F1C Offset: 0x20C0F1C
        public float get_NextFactionAIUpdate()
        {
            return this;
        }

        // RVA: 0x20C0F24 Offset: 0x20C0F24
        public void set_NextFactionAIUpdate(float value)
        {
            this.nextFactionAIUpdate = f0;
            return;
        }

        // RVA: 0x20C0F2C Offset: 0x20C0F2C
        internal string GetFactionHomeSectorDescription()
        {
            if ((*(0x3B0BA31) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C0F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0BA31) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C0F6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.homeSector;
                goto L_20C0F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.homeSector;
            L_20C0F80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C0FA4;
            if (this.homeSector == 0) {
                x0 = t1;
                goto L_20C0FBC;
            }
            x8 = (this.homeSector + 0xb0);
            goto L_20C0FAC;
            L_20C0FA4:
            x8 = &slot("-" /* string literal */);
            L_20C0FAC:
            return MEM64(x8);
            L_20C0FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0FC0 Offset: 0x20C0FC0
        public string GetFactionTypeDescription()
        {
            if ((*(0x3B0BA32) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_20C0FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0BA32) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_20C0FF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C1004;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C1004:
        }

        // RVA: 0x20C1014 Offset: 0x20C1014
        public static string GetFactionTypeDescription(Faction faction)
        {
            if ((*(0x3B0BA33) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_20C110C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Empire" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Security" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Scavenger" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Explorer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mercenary" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bar" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Freelancer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bounty hunter" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Megacorp" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trader" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Corporation" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Small outfit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bandit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Passenger transporter" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Miner" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Equipment dealer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Outlaw" /* string literal */);
            *(0x3B0BA33) = 1;
            L_20C110C:
            if (faction == 0) goto L_20C12B0;
            if (MEM32(faction + 0x1B4) <= 0x100) {
                x8 = MEM32(faction + 0x1B4);
                goto L_20C1154;
            }
            if (MEM32(faction + 0x1B4) <= 0x800) {
                x8 = MEM32(faction + 0x1B4);
                goto L_20C1180;
            }
            if (MEM32(faction + 0x1B4) == 1) goto L_20C11FC;
            if (MEM32(faction + 0x1B4) == 2) goto L_20C1208;
            if (MEM32(faction + 0x1B4) != 8) goto L_20C11F0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t1 & 1) == 0) goto L_20C125C;
            x8 = &slot("Freelancer" /* string literal */);
            goto L_20C12A0;
            L_20C1154:
            if (x8 <= 0x20) goto L_20C11A4;
            if (x8 == 0x40) goto L_20C1214;
            if (x8 == 0x80) goto L_20C1220;
            if (x8 != 0x100) goto L_20C11F0;
            x8 = &slot("Explorer" /* string literal */);
            goto L_20C12A0;
            L_20C1180:
            if (x8 == 0x200) goto L_20C122C;
            if (x8 == 0x400) goto L_20C1238;
            if (x8 != 0x800) goto L_20C11F0;
            x8 = &slot("Outlaw" /* string literal */);
            goto L_20C12A0;
            L_20C11A4:
            if ((x8 - 1) > 7) goto L_20C11DC;
            goto (0x20c11d0 + MEM8(0x2b44620[(x8 - 1)])); // indirect jump / switch
            L_20C11DC:
            if (x8 != 0x20) goto L_20C11F0;
            x8 = &slot("Empire" /* string literal */);
            goto L_20C12A0;
            L_20C11F0:
            x8 = &slot("Unknown" /* string literal */);
            goto L_20C12A0;
            L_20C11FC:
            x8 = &slot("Security" /* string literal */);
            goto L_20C12A0;
            L_20C1208:
            x8 = &slot("Bar" /* string literal */);
            goto L_20C12A0;
            L_20C1214:
            x8 = &slot("Bandit" /* string literal */);
            goto L_20C12A0;
            L_20C1220:
            x8 = &slot("Passenger transporter" /* string literal */);
            goto L_20C12A0;
            L_20C122C:
            x8 = &slot("Equipment dealer" /* string literal */);
            goto L_20C12A0;
            L_20C1238:
            x8 = &slot("Mercenary" /* string literal */);
            goto L_20C12A0;
            L_20C125C:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(faction);
            if (t2 < 0x1e) goto L_20C1298;
            x8 = (t2 > 0x131 ? &slot("Megacorp" /* string literal */) : &slot("Corporation" /* string literal */));
            goto L_20C12A0;
            L_20C1298:
            x8 = &slot("Small outfit" /* string literal */);
            L_20C12A0:
            return MEM64(x8);
            L_20C12B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C133C Offset: 0x20C133C
        public HashSet<Unit> get_Units()
        {
            return this.units;
        }

        // RVA: 0x20C1344 Offset: 0x20C1344
        public HashSet<Person> get_People()
        {
            return this.people;
        }

        // RVA: 0x20C134C Offset: 0x20C134C
        public bool get_IsPlayerFaction()
        {
            if ((*(0x3B0BA34) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C138C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA34) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C138C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20C139C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20C139C:
            if (*(0x3B067FB) != 0) goto L_20C13BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C13BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C13D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C13D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C1450;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C1404;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C1404:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20C1440;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C1428;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C1428:
            return UnityEngine.Object.op_Equality(x20, this); // tail call
            L_20C1440:
            return 0;
            L_20C1450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C1454 Offset: 0x20C1454
        public FactionTypeInfo FindFactionTypeInfo()
        {
            if ((*(0x3B0BA35) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C14C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeInfo>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeInfo>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeInfo>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeInfo>.GetEnumerator()));
            *(0x3B0BA35) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C14C0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20C14D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20C14D8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20C14F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20C14F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C150C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C150C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C15A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x228) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x228);
                goto L_20C15A8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x228));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionTypeInfo>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionTypeInfo>.MoveNext()));
            L_20C1544:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C1574;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_20C15A4;
            }
            if (MEM32(x20 + 0x28) != this.FactionType) {
                x0 = t2;
                goto L_20C1544;
            }
            x0 = t2;
            x19 = 4;
            goto L_20C157C;
            L_20C1574:
            x19 = 5;
            x20 = 0;
            L_20C157C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20C1588:
            return (x19 == 4 ? x20 : 0);
            L_20C15A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C15A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C15B0:
            if (x1 != 1) {
                x20 = x0;
                goto L_20C15E4;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) != 0) {
                x19 = MEM64(t3);
                goto L_20C15EC;
            }
            x19 = MEM64(t3);
            x20 = 0;
            goto L_20C1588;
            L_20C15E4:
            x19 = 0;
            goto L_20C15F8;
            L_20C15EC:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_20C15F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20C1610;
            _Unwind_Resume(x20);
            L_20C1610:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C161C Offset: 0x20C161C
        public void CreateAISettingsIfNull()
        {
            if ((*(0x3B0BA36) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C1668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<FactionAISettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<FactionAISettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA36) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C1668:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.AISettings;
                goto L_20C167C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.AISettings;
            L_20C167C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C1718;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.AISettings = t2;
            IL2CPP_WRITE_BARRIER((this + 0x110), t2);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x110);
                x21 = this.AISettings;
                goto L_20C16CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x110);
            x21 = this.AISettings;
            L_20C16CC:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_20C1718;
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20C1724;
            }
            t5 = UnityEngine.GameObject.AddComponent<object>(t4);
            MEM64(x20) = t5;
            IL2CPP_WRITE_BARRIER(x20, t5); // tail call
            return;
            L_20C1718:
            return;
            L_20C1724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C1728 Offset: 0x20C1728
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x20C1730 Offset: 0x20C1730
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0BA37) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C176C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA37) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C176C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_20C1780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.engine;
            L_20C1780:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_20C1848;
            MEM64((this + 0x198)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x198), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x198);
                x22 = MEM64((this + 0x198));
                goto L_20C17BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x198);
            x22 = MEM64((this + 0x198));
            L_20C17BC:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20C17E4;
            if (x22 == 0) {
                x0 = t2;
                goto L_20C1858;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterFaction(x22, this);
            L_20C17E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_20C17F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_20C17F8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20C1848;
            if (((this.UniqueId >> 31) & 1) == 0) goto L_20C1828;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20C1858;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniqueFactionId(MEM64(x20));
            this.UniqueId = t4;
            L_20C1828:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20C1858;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterFaction(MEM64(x20), this); // tail call
            return;
            L_20C1848:
            return;
            L_20C1858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C185C Offset: 0x20C185C
        public FactionStats GetOrCreateStats()
        {
            if ((*(0x3B0BA38) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C1890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA38) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C1890:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Stats;
                goto L_20C18A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Stats;
            L_20C18A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_20C18C0;
            Pixelfactor.IP.Engine.Factions.Faction.CreateStats(this);
            L_20C18C0:
            return this.Stats;
        }

        // RVA: 0x20C1930 Offset: 0x20C1930
        public void CreateStatsIfNull()
        {
            if ((*(0x3B0BA39) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C1964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA39) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C1964:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Stats;
                goto L_20C1978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Stats;
            L_20C1978:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C199C;
            Pixelfactor.IP.Engine.Factions.Faction.CreateStats(this); // tail call
            return;
            L_20C199C:
            return;
        }

        // RVA: 0x20C18D0 Offset: 0x20C18D0
        private void CreateStats()
        {
            if ((*(0x3B0BA3A) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionStats>()));
                goto L_20C1904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionStats>()));
            *(0x3B0BA3A) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionStats>()));
            L_20C1904:
            t1 = UnityEngine.Component.get_transform(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t1);
            this.Stats = t2;
            IL2CPP_WRITE_BARRIER((this + 0x140), t2); // tail call
            return;
        }

        // RVA: 0x20C19A8 Offset: 0x20C19A8
        public FactionAIBase get_FactionAI()
        {
            return this.factionAi;
        }

        // RVA: 0x20C19B0 Offset: 0x20C19B0
        public void set_FactionAI(FactionAIBase value)
        {
            if ((*(0x3B0BA3B) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C19EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA3B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C19EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20C1A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.factionAi;
            L_20C1A00:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_20C1A30;
            MEM64((this + 0x1a0)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x1a0), value); // tail call
            return;
            L_20C1A30:
            return;
        }

        // RVA: 0x20C1A40 Offset: 0x20C1A40
        public List<Fleet> get_Fleets()
        {
            return this.fleets;
        }

        // RVA: 0x20C1A48 Offset: 0x20C1A48
        public List<MissionSpec> get_MissionSpecs()
        {
            return this.missionSpecs;
        }

        // RVA: 0x20C1A50 Offset: 0x20C1A50
        public int get_Credits()
        {
            return this.credits;
        }

        // RVA: 0x20C1A58 Offset: 0x20C1A58
        public void set_Credits(int value)
        {
            this.credits = ((value < 0x7735 ? value : 0x7735) & ~ (value < 0x7735 ? value : 0x7735));
            return;
        }

        // RVA: 0x20C1A74 Offset: 0x20C1A74
        public static bool IsFactionHostileTo(Faction sourceFaction, Faction targetFaction)
        {
            if ((*(0x3B0BA3C) & 1) != 0) {
                x1 = targetFaction;
                x19 = targetFaction;
                x20 = sourceFaction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C1AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA3C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C1AB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C1AC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C1AC0:
            t1 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t1 & 1) == 0) goto L_20C1B14;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C1AE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C1AE4:
            t2 = UnityEngine.Object.op_Inequality(targetFaction, 0);
            if ((t2 & 1) == 0) goto L_20C1B14;
            if (sourceFaction == 0) {
                x0 = t2;
                goto L_20C1B28;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(sourceFaction, targetFaction);
            x0 = (t3 == 1 ? 1 : 0);
            goto L_20C1B18;
            L_20C1B14:
            x0 = 0;
            L_20C1B18:
            return x0;
            L_20C1B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C1B44 Offset: 0x20C1B44
        public static bool IsEitherFactionHostileTo(Faction sourceFaction, Faction targetFaction)
        {
            if ((*(0x3B0BA3D) & 1) != 0) {
                x1 = targetFaction;
                x19 = sourceFaction;
                x20 = targetFaction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C1B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA3D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C1B80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C1B90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C1B90:
            t1 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t1 & 1) == 0) goto L_20C1BFC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C1BB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C1BB4:
            t2 = UnityEngine.Object.op_Inequality(targetFaction, 0);
            if ((t2 & 1) == 0) goto L_20C1BFC;
            if (sourceFaction == 0) {
                x0 = t2;
                goto L_20C1C18;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(sourceFaction, targetFaction);
            if (t3 == 1) goto L_20C1C10;
            if (targetFaction == 0) {
                x0 = t3;
                goto L_20C1C18;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(targetFaction, sourceFaction);
            x0 = (t4 == 1 ? 1 : 0);
            goto L_20C1C00;
            L_20C1BFC:
            x0 = 0;
            L_20C1C00:
            return x0;
            L_20C1C10:
            x0 = 1;
            goto L_20C1C00;
            L_20C1C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C1C1C Offset: 0x20C1C1C
        public static float NormalizeOpinion(float opinion)
        {
            return opinion;
        }

        // RVA: 0x20C1C30 Offset: 0x20C1C30
        public void Init()
        {
            if ((*(0x3B0BA3E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C1CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionFleetComposition));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntelProcessor));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionHeatmap>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionIntelScanner>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionIntel>()));
            IL2CPP_RUNTIME_CLASS_INIT("FactionIntelScanner" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Hello, I'm now starting" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FactionHeatmap" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FactionIntel" /* string literal */);
            *(0x3B0BA3E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C1CFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20C1D0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20C1D0C:
            if (*(0x3B067FB) != 0) goto L_20C1D2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C1D2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C1D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C1D40:
            Pixelfactor.IP.Engine.Factions.Faction.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Random.get_value();
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_20C213C;
            }
            this.nextRecentAttacksChkTime = (t1 + (t2 * MEM32(t3 + 0x34)));
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C1D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C1D98:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C1DF0;
            }
            t5 = System.String.Format("{0}: Hello, I'm now starting" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t5;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C1DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t5;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C1DDC:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3);
            L_20C1DF0:
            t6 = Pixelfactor.IP.Engine.Factions.Faction.FindFactionTypeInfo(this);
            this.factionTypeInfo = t6;
            IL2CPP_WRITE_BARRIER((this + 0x68), t6);
            Pixelfactor.IP.Engine.Factions.Faction.FindBountyBoard(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0xA0);
                x21 = this.Intel;
                goto L_20C1E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0xA0);
            x21 = this.Intel;
            L_20C1E28:
            t7 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t7 & 1) == 0) goto L_20C1E90;
            t8 = UnityEngine.Component.get_transform(this);
            t9 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t8);
            this.Intel = t9;
            IL2CPP_WRITE_BARRIER(x20, t9);
            if (this.Intel == 0) {
                x0 = this.Intel;
                goto L_20C213C;
            }
            t10 = UnityEngine.Component.get_gameObject(this.Intel);
            if (t10 == 0) {
                x0 = t10;
                goto L_20C213C;
            }
            UnityEngine.Object.set_name(t10, "FactionIntel" /* string literal */);
            L_20C1E90:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x90);
                x21 = this.IntelScanner;
                goto L_20C1EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x90);
            x21 = this.IntelScanner;
            L_20C1EA8:
            t11 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t11 & 1) == 0) goto L_20C1F10;
            t12 = UnityEngine.Component.get_transform(this);
            t13 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t12);
            this.IntelScanner = t13;
            IL2CPP_WRITE_BARRIER(x20, t13);
            if (this.IntelScanner == 0) {
                x0 = this.IntelScanner;
                goto L_20C213C;
            }
            t14 = UnityEngine.Component.get_gameObject(this.IntelScanner);
            if (t14 == 0) {
                x0 = t14;
                goto L_20C213C;
            }
            UnityEngine.Object.set_name(t14, "FactionIntelScanner" /* string literal */);
            L_20C1F10:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionIntelProcessor));
            if (x0 == 0) goto L_20C213C;
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.ctor(x0, this);
            this.IntelProcessor = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0xA8);
                x21 = this.Heatmap;
                goto L_20C1F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0xA8);
            x21 = this.Heatmap;
            L_20C1F5C:
            t15 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t15 & 1) == 0) goto L_20C2034;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C1F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C1F88:
            if (*(0x3B07B16) != 0) goto L_20C1FA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C1FA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20C1FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20C1FBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C213C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20C213C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20C213C;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x29) == 0) goto L_20C2034;
            t16 = UnityEngine.Component.get_transform(this);
            t17 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t16);
            this.Heatmap = t17;
            IL2CPP_WRITE_BARRIER(x20, t17);
            if (this.Heatmap == 0) {
                x0 = this.Heatmap;
                goto L_20C213C;
            }
            t18 = UnityEngine.Component.get_gameObject(this.Heatmap);
            if (t18 == 0) {
                x0 = t18;
                goto L_20C213C;
            }
            UnityEngine.Object.set_name(t18, "FactionHeatmap" /* string literal */);
            L_20C2034:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionFleetComposition));
            if (x0 == 0) goto L_20C213C;
            Pixelfactor.IP.Engine.Factions.FactionFleetComposition.ctor(x0);
            this.fleetComposition = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            if (MEM64((this + 0x48)) == 0) {
                x0 = MEM64((this + 0x48));
                goto L_20C213C;
            }
            MEM64(MEM64((this + 0x48)) + 0x18) = this;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x48)) + 0x18), this);
            if (this.Intel == 0) {
                x0 = this.Intel;
                goto L_20C213C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.Init(this.Intel, this);
            if (this.IntelScanner == 0) {
                x0 = this.IntelScanner;
                goto L_20C213C;
            }
            MEM64(this.IntelScanner + 0x18) = this;
            IL2CPP_WRITE_BARRIER((this.IntelScanner + 0x18), this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.Heatmap;
                goto L_20C20B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.Heatmap;
            L_20C20B8:
            t19 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t19 & 1) == 0) goto L_20C20DC;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20C213C;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.Init(MEM64(x20));
            L_20C20DC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.homeSector;
                goto L_20C20F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.homeSector;
            L_20C20F0:
            t20 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t20 & 1) == 0) goto L_20C2128;
            if (this.homeSector == 0) {
                x0 = this.homeSector;
                goto L_20C213C;
            }
            return Pixelfactor.IP.Engine.Sector.AddHeadquarateredFaction(this.homeSector, this); // tail call
            L_20C2128:
            return;
            L_20C213C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2284 Offset: 0x20C2284
        public FactionFleetComposition get_FleetComposition()
        {
            return this.fleetComposition;
        }

        // RVA: 0x20C228C Offset: 0x20C228C
        public virtual void OnNewGameFaction(Faction faction)
        {
            if ((*(0x3B0BA3F) & 1) != 0) {
                x1 = faction;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C22C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA3F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C22C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.factionAi;
                goto L_20C22D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.factionAi;
            L_20C22D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C22F0;
            if (this.factionAi == 0) {
                x0 = t1;
                goto L_20C22FC;
            }
            L_20C22F0:
            return;
            L_20C22FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2304 Offset: 0x20C2304
        public bool IsAlliedTo(Faction faction)
        {
            if ((*(0x3B0BA40) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C2340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA40) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C2340:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C2350;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C2350:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_20C2384;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, faction);
            if (t2 == 0) {
                x0 = t2;
                goto L_20C2388;
            }
            x0 = (MEM32(t2 + 0x18) == 1 ? 1 : 0);
            goto L_20C2388;
            L_20C2384:
            x0 = 0;
            L_20C2388:
            return x0;
        }

        // RVA: 0x20C2414 Offset: 0x20C2414
        public bool IsHostileTo(Person person)
        {
            if ((*(0x3B0BA41) & 1) != 0) {
                x1 = person;
                x19 = this;
                x20 = person;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C2450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA41) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C2450:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C2460;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C2460:
            t1 = UnityEngine.Object.op_Inequality(person, 0);
            if ((t1 & 1) == 0) goto L_20C2490;
            if (person == 0) {
                x0 = t1;
                goto L_20C24A4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this, MEM64(person + 0x88));
            x0 = (t2 == 1 ? 1 : 0);
            goto L_20C2494;
            L_20C2490:
            x0 = 0;
            L_20C2494:
            return x0;
            L_20C24A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C24A8 Offset: 0x20C24A8
        public FactionTypeInfo get_FactionTypeInfo()
        {
            return this.factionTypeInfo;
        }

        // RVA: 0x20C24B0 Offset: 0x20C24B0
        public void set_FactionTypeInfo(FactionTypeInfo value)
        {
            this.factionTypeInfo = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x20C24B8 Offset: 0x20C24B8
        public bool IsAffordableConsideringReserve(int creditsCost)
        {
            if ((*(0x3B0BA42) & 1) != 0) {
                x1 = creditsCost;
                x19 = creditsCost;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C24F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA42) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C24F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20C2508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.factionAi;
            L_20C2508:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20C2570;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.AISettings;
                goto L_20C2530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.AISettings;
            L_20C2530:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20C2570;
            if (this.AISettings == 0) {
                x0 = t2;
                goto L_20C2594;
            }
            if (MEM8(this.AISettings + 0x30) == 0) goto L_20C2570;
            if (this.creditsReserve != 1) {
                x0 = this.creditsReserve;
                goto L_20C2574;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.RecalculateCreditsReserve(this);
            this.creditsReserve = t3;
            x0 = t3;
            goto L_20C2574;
            L_20C2570:
            x0 = 0;
            L_20C2574:
            return ((this.credits - x0) >= creditsCost ? 1 : 0);
            L_20C2594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C25C0 Offset: 0x20C25C0
        public bool IsAffordable(int creditsCost)
        {
            return (this.credits >= creditsCost ? 1 : 0);
        }

        // RVA: 0x20C031C Offset: 0x20C031C
        public bool IsHostileToOrAlwaysHostileTo(Faction faction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(this, faction);
            return (t1 == 1 ? 1 : 0);
        }

        // RVA: 0x20C260C Offset: 0x20C260C
        public bool IsHostileToOrAlwaysHostileTo(Unit unit)
        {
            if ((*(0x3B0BA43) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_20C263C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA43) = 1;
            L_20C263C:
            if (unit == 0) goto L_20C2698;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_20C265C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            L_20C265C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_20C2678;
            x0 = 0;
            goto L_20C268C;
            L_20C2678:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(this, MEM64(unit + 0xA8));
            x0 = (t2 == 1 ? 1 : 0);
            L_20C268C:
            return x0;
            L_20C2698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C1B2C Offset: 0x20C1B2C
        public bool IsHostileTo(Faction faction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this, faction);
            return (t1 == 1 ? 1 : 0);
        }

        // RVA: 0x20C274C Offset: 0x20C274C
        public bool IsAlwaysHostileToFaction(Faction faction)
        {
            if ((*(0x3B0BA44) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C2788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA44) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C2788:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20C279C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.factionAi;
            L_20C279C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20C27D8;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C27EC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.factionAi) + 0x488))(this.factionAi, faction, MEM64(MEM64(this.factionAi) + 0x490), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20C27D8;
            x0 = 1;
            goto L_20C27DC;
            L_20C27D8:
            x0 = 0;
            L_20C27DC:
            return x0;
            L_20C27EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C25D0 Offset: 0x20C25D0
        public Neutrality GetNeutralityWith(Faction faction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, faction);
            if (t1 == 0) {
                x19 = faction;
                x20 = this;
                goto L_20C25F0;
            }
            x0 = MEM32(t1 + 0x18);
            goto L_20C2600;
            L_20C25F0:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsAlwaysHostileToFaction(this, faction);
            x0 = ((t2 >> 0) & 0x1);
            L_20C2600:
            return x0;
        }

        // RVA: 0x20C269C Offset: 0x20C269C
        public Neutrality GetNeutralityWithInternal(Faction faction)
        {
            if ((*(0x3B0BA45) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C26D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA45) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C26D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C26E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C26E8:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_20C2738;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20C270C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C270C:
            t2 = UnityEngine.Object.op_Inequality(faction, this);
            if ((t2 & 1) == 0) goto L_20C2738;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, faction);
            if (t3 == 0) {
                x0 = t3;
                goto L_20C273C;
            }
            x0 = MEM32(t3 + 0x18);
            goto L_20C273C;
            L_20C2738:
            x0 = 0;
            L_20C273C:
            return x0;
        }

        // RVA: 0x20C27F0 Offset: 0x20C27F0
        public bool IsHostileTo(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_20C2810;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this, MEM64(unit + 0xA8));
            return (t1 == 1 ? 1 : 0);
            L_20C2810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2814 Offset: 0x20C2814
        public void SyncNeutralityIfAttitudeExists(Faction faction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(this, faction);
            if ((t1 & 1) == 0) goto L_20C2840;
            Pixelfactor.IP.Engine.Factions.Faction.SyncNeutrality(this, faction); // tail call
            return;
            L_20C2840:
            return;
        }

        // RVA: 0x20C28A8 Offset: 0x20C28A8
        public void SyncNeutrality(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_20C292C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(faction, this);
            if (t1 == 0) {
                x19 = faction;
                x20 = this;
                goto L_20C28D8;
            }
            f8 = MEM32(t1 + 0x1C);
            goto L_20C28DC;
            L_20C28D8:
            f8 = 0;
            L_20C28DC:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(faction, this);
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this, faction);
            if (t2 == t3) goto L_20C2910;
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(this, faction, t2);
            L_20C2910:
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWith(this, faction, x2); // tail call
            return;
            L_20C292C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2930 Offset: 0x20C2930
        public void SetNeutralityWith(Faction faction, Neutrality neutrality)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this, faction);
            if (t1 == neutrality) goto L_20C29B4;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this, faction);
            if (t2 == 0) {
                x0 = t2;
                goto L_20C29C4;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionAttitude.get_IsHostile(t2);
            MEM32(t2 + 0x18) = neutrality;
            if (neutrality == 1) {
                x19 = faction;
                x20 = this;
                x22 = t2;
                x23 = t3;
                goto L_20C29A0;
            }
            if ((t3 & 1) == 0) goto L_20C29B4;
            x22 = t2;
            L_20C2984:
            Pixelfactor.IP.Engine.Factions.Faction.OnMadePeaceWith(this, faction, x22); // tail call
            return;
            L_20C29A0:
            Pixelfactor.IP.Engine.Factions.Faction.OnMadeHostileTo(this, faction, x22);
            if ((x23 & 1) != 0) goto L_20C2984;
            L_20C29B4:
            return;
            L_20C29C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2C80 Offset: 0x20C2C80
        private void OnMadePeaceWith(Faction faction, FactionAttitude factionAttitude)
        {
            if ((*(0x3B0BA46) & 1) != 0) {
                x1 = faction;
                x19 = this;
                x2 = factionAttitude;
                x20 = faction;
                x21 = factionAttitude;
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C2CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Making peace with {1}. Opinion: {2}" /* string literal */);
            *(0x3B0BA46) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C2CDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C2CEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C2CEC:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_20C2D68;
            if (factionAttitude == 0) {
                x0 = t1;
                goto L_20C2D7C;
            }
            local_c = MEM32(factionAttitude + 0x1C);
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0}: Making peace with {1}. Opinion: {2}" /* string literal */, this, faction, x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_20C2D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_20C2D54:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            L_20C2D68:
            return;
            L_20C2D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2A90 Offset: 0x20C2A90
        private void OnMadeHostileTo(Faction faction, FactionAttitude factionAttitude)
        {
            if ((*(0x3B0BA47) & 1) != 0) {
                x1 = faction;
                x19 = this;
                x2 = factionAttitude;
                x20 = faction;
                x21 = factionAttitude;
                x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C2B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(double));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: I'll make peace with ({1}) in {2} seconds." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Now hostile to {1}. Current opinion: {2}" /* string literal */);
            *(0x3B0BA47) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C2B04:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C2B14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C2B14:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20C2B94;
            }
            if (factionAttitude == 0) {
                x0 = t1;
                goto L_20C2C7C;
            }
            local_c = MEM32(factionAttitude + 0x1C);
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0}: Now hostile to {1}. Current opinion: {2}" /* string literal */, this, faction, x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t2;
                goto L_20C2B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t2;
            L_20C2B7C:
            Pixelfactor.IP.LogWrapper.Log(x22, this, 1);
            goto L_20C2B98;
            L_20C2B94:
            if (factionAttitude == 0) goto L_20C2C7C;
            L_20C2B98:
            Pixelfactor.IP.Engine.Factions.Faction.UpdateHostilityCoolDownTime(this, factionAttitude, x2);
            if (MEM32(factionAttitude + 0x1C) <= ?) goto L_20C2BC8;
            Pixelfactor.IP.Engine.Factions.FactionAttitude.set_Opinion(factionAttitude, 0);
            L_20C2BC8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C2BD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C2BD8:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) goto L_20C2C68;
            if (MEM8(factionAttitude + 0x21) != 0) goto L_20C2C68;
            if (this.engine == 0) {
                x0 = t3;
                goto L_20C2C7C;
            }
            local_0 = (MEM64(factionAttitude + 0x10) - MEM64(this.engine + 0x600));
            il2cpp_helper_0xB0EA88(typeof(double));
            t4 = System.String.Format("{0}: I'll make peace with ({1}) in {2} seconds." /* string literal */, this, faction, x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_20C2C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_20C2C54:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_20C2C68:
            return;
            L_20C2C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2DC0 Offset: 0x20C2DC0
        public void MakePeace(Faction otherFaction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this, otherFaction);
            if (t1 != 1) {
                x19 = otherFaction;
                x20 = this;
                goto L_20C2DEC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(this, otherFaction, 0);
            L_20C2DEC:
        }

        // RVA: 0x20C2EAC Offset: 0x20C2EAC
        public bool ShouldBroadcastUnitPosition(Unit unit)
        {
            if ((*(0x3B0BA48) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C2EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA48) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C2EE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20C2EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.factionAi;
            L_20C2EFC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20C2F2C;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C2F40;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldBroadcastUnitPosition(this.factionAi, unit); // tail call
            L_20C2F2C:
            return 1;
            L_20C2F40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2F8C Offset: 0x20C2F8C
        public void CreateTradeNetworkIfRequired()
        {
            if ((*(0x3B0BA49) & 1) != 0) {
                x20 = this;
                goto L_20C2FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork));
            *(0x3B0BA49) = 1;
            L_20C2FB8:
            if (this.tradeNetwork != 0) goto L_20C2FD0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancerOrGang(this);
            if ((t1 & 1) == 0) goto L_20C2FDC;
            L_20C2FD0:
            return;
            L_20C2FDC:
            if (this.FactionType == 1) goto L_20C2FF8;
            if (this.FactionType == 8) goto L_20C2FF8;
            if (this.FactionType != 4) goto L_20C2FD0;
            L_20C2FF8:
            il2cpp_helper_0x20E2B1C(t1); // tail call
            return;
        }

        // RVA: 0x20C2E00 Offset: 0x20C2E00
        private void RemoveRecentDamage(Faction otherFaction)
        {
            if ((*(0x3B0BA4A) & 1) != 0) {
                x1 = otherFaction;
                x19 = otherFaction;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C2E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA4A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C2E48:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C2E58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C2E58:
            t1 = UnityEngine.Object.op_Inequality(otherFaction, 0);
            if ((t1 & 1) == 0) goto L_20C2E98;
            if (otherFaction == 0) {
                x0 = t1;
                goto L_20C2EA8;
            }
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C2EA8;
            }
            return System.Collections.Generic.Dictionary<int, object>.Remove(this.recentDamageReceived, MEM32(otherFaction + 0x1F4)); // tail call
            L_20C2E98:
            return;
            L_20C2EA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C30BC Offset: 0x20C30BC
        public static void MakePeace(Faction faction1, Faction faction2)
        {
            if (faction1 == 0) {
                x0 = faction1;
                x1 = faction2;
                goto L_20C30EC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(faction1, faction2);
            if (faction2 == 0) goto L_20C30EC;
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(faction2, faction1); // tail call
            return;
            L_20C30EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C30F0 Offset: 0x20C30F0
        public void UndockAllShipsOfFaction(Faction faction)
        {
            if ((*(0x3B0BA4B) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_20C3158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA4B) = 1;
            x21 = 0x3b0b000;
            L_20C3158:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C3204;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C3194:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C31E0;
            }
            if (this == 0) {
                x0 = t2;
                goto L_20C3200;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C3194;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C31CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C31CC:
            Pixelfactor.IP.Engine.UnitExtensions.UndockAllShipsOfFaction(this, faction);
            goto L_20C3194;
            L_20C31E0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20C31EC:
            return;
            L_20C3200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C3204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C3214;
            L_20C3214:
            if (x1 != 1) {
                x19 = x0;
                goto L_20C3248;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20C31EC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20C3248:
            x20 = 0;
            goto L_20C3254;
            L_20C3254:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20C326C;
            _Unwind_Resume(x19);
            L_20C326C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C3278 Offset: 0x20C3278
        public void SetAsPeaceTwoWay(Faction faction)
        {
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(this, faction, 0);
            if (faction == 0) goto L_20C32AC;
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(faction, this, 0); // tail call
            return;
            L_20C32AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C32B0 Offset: 0x20C32B0
        public bool SetAsHostileTo(Faction faction, bool permanentWar = False, bool makeAlliesHostile = False)
        {
            L_20C32B0:
            if ((*(0x3B0BA4C) & 1) != 0) {
                x19 = x0;
                x20 = x1;
                x22 = x3;
                x23 = x2;
                goto L_20C3314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.get_Values()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<FactionAttitude>()));
            IL2CPP_RUNTIME_CLASS_INIT("Faction \"{0}\" cannot be an enemy of itself" /* string literal */);
            *(0x3B0BA4C) = 1;
            x19 = x0;
            x20 = x1;
            x22 = x3;
            x23 = x2;
            L_20C3314:
            if (x20 == 0) goto L_20C348C;
            if (MEM32(x20 + 0x1F4) != MEM32(x19 + 0x1F4)) goto L_20C3374;
            t1 = System.String.Format("Faction \"{0}\" cannot be an enemy of itself" /* string literal */, x20);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                goto L_20C3360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            L_20C3360:
            UnityEngine.Debug.LogError(x20, x19);
            goto L_20C3474;
            L_20C3374:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(x19, x20);
            if (t2 == 1) goto L_20C3474;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x19, x20);
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(x19, x20, -1);
            if (t3 == 0) goto L_20C348C;
            MEM8(t3 + 0x21) = (x23 & 1);
            if ((x22 & 1) == 0) goto L_20C3460;
            if (MEM64(x19 + 0x168) == 0) {
                x0 = MEM64(x19 + 0x168);
                goto L_20C348C;
            }
            t4 = System.Collections.Generic.Dictionary<int, object>.get_Values(MEM64(x19 + 0x168));
            t5 = System.Linq.Enumerable.ToArray<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_20C348C;
            }
            if (MEM64(t5 + 0x18) < 1) goto L_20C3460;
            x0 = t5;
            x21 = t3;
            x22 = t5;
            x23 = 0;
            x24 = (t5 + 0x20);
            x8 = (MEM64(t5 + 0x18) & 0xffffffff);
            L_20C3400:
            if (x23 >= x8) goto L_20C3490;
            if (MEM64(x24[x23]) == x21) goto L_20C3450;
            if (MEM64(x24[x23]) == 0) goto L_20C348C;
            if (MEM32(MEM64(x24[x23]) + 0x18) != 1) goto L_20C3450;
            if (MEM64(MEM64(x24[x23]) + 0x28) == 0) {
                x0 = MEM64(MEM64(x24[x23]) + 0x28);
                goto L_20C348C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(MEM64(MEM64(x24[x23]) + 0x28), x20);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_20C3450;
            }
            if (MEM64(MEM64(x24[x23]) + 0x28) == 0) {
                x0 = MEM64(MEM64(x24[x23]) + 0x28);
                goto L_20C348C;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(MEM64(MEM64(x24[x23]) + 0x28), x20, 0, 0);
            x0 = t7;
            L_20C3450:
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x22 + 0x18);
                goto L_20C3400;
            }
            L_20C3460:
            Pixelfactor.IP.Engine.Factions.Faction.UndockAllShipsOfFaction(x19, x20);
            x0 = 1;
            goto L_20C3478;
            L_20C3474:
            x0 = 0;
            L_20C3478:
            return x0;
            L_20C348C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C3490:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20C3494 Offset: 0x20C3494
        public void SetAsNeutralWith(Faction faction)
        {
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(this, faction, 0); // tail call
            return;
        }

        // RVA: 0x20C349C Offset: 0x20C349C
        public void SetAsHostileToTwoWay(Faction faction)
        {
        }

        // RVA: 0x20C34E8 Offset: 0x20C34E8
        public void SetOpinionWithTwoWay(Faction faction, float opinion)
        {
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWith(this, faction, opinion);
            if (faction == 0) goto L_20C3524;
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWith(faction, this, x2); // tail call
            return;
            L_20C3524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C29C8 Offset: 0x20C29C8
        public void SetOpinionWith(Faction faction, float opinion)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this, faction);
            if (t1 == 0) goto L_20C29F8;
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t1, this, 0); // tail call
            return;
            L_20C29F8:
            return;
        }

        // RVA: 0x20C34A4 Offset: 0x20C34A4
        public void SetAsHostileToTwoWay(Faction faction, bool permanentWar)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(this, faction, (permanentWar & 1), 0);
            if (faction == 0) {
                x0 = t1;
                goto L_20C34E4;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(faction, this, (permanentWar & 1), 0); // tail call
            L_20C34E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C3528 Offset: 0x20C3528
        public void RemoveAttitude(Faction targetFaction)
        {
            if ((*(0x3B0BA4D) & 1) != 0) {
                x19 = this;
                x20 = targetFaction;
                goto L_20C3564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.Remove()));
            *(0x3B0BA4D) = 1;
            L_20C3564:
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(this, targetFaction, 0);
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, targetFaction);
            if (t1 == 0) goto L_20C35CC;
            if (targetFaction == 0) {
                x0 = t1;
                goto L_20C35D8;
            }
            if (this.relationMap == 0) {
                x0 = this.relationMap;
                goto L_20C35D8;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.relationMap, MEM32(targetFaction + 0x1F4));
            if (this.relations == 0) {
                x0 = this.relations;
                goto L_20C35D8;
            }
            return System.Collections.Generic.List<object>.Remove(this.relations, t1); // tail call
            L_20C35CC:
            return;
            L_20C35D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C35DC Offset: 0x20C35DC
        public FactionAttitude CreateOrSetAttitude(Faction targetFaction, float opinion, Neutrality neutrality)
        {
            if ((*(0x3B0BA4E) & 1) != 0) {
                f8 = f0;
                x1 = targetFaction;
                x19 = this;
                x2 = opinion;
                x20 = opinion;
                x21 = targetFaction;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = neutrality;
                goto L_20C363C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0}:Cannot create an attitude to oneself" /* string literal */);
            *(0x3B0BA4E) = 1;
            f8 = f0;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C363C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C364C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C364C:
            t1 = UnityEngine.Object.op_Inequality(targetFaction, this);
            if ((t1 & 1) == 0) goto L_20C368C;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this, targetFaction);
            if (t2 == 0) {
                x0 = t2;
                goto L_20C36F0;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t2, this, 0);
            MEM32(t2 + 0x18) = opinion;
            x21 = t2;
            goto L_20C36D8;
            L_20C368C:
            t3 = System.String.Format("Faction {0}:Cannot create an attitude to oneself" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_20C36C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_20C36C4:
            UnityEngine.Debug.LogError(x20, this);
            x21 = 0;
            L_20C36D8:
            return x21;
            L_20C36F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C36F4 Offset: 0x20C36F4
        public void HandleOwnedUnitKilled(Unit lostUnit, UnitClass lostUnitClass, Unit attacker, Faction attackerFaction, DamageDirectType damageDirectType)
        {
            if ((*(0x3B0BA4F) & 1) != 0) {
                x1 = lostUnit;
                x19 = attackerFaction;
                x2 = lostUnitClass;
                x20 = attacker;
                x21 = lostUnit;
                x22 = this;
                x23 = damageDirectType;
                x24 = lostUnitClass;
                x3 = attacker;
                x4 = attackerFaction;
                x5 = damageDirectType;
                goto L_20C3774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: That bastard \"{1}\" has destroyed my unit in the \"{2}\" sector" /* string literal */);
            *(0x3B0BA4F) = 1;
            L_20C3774:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(this);
            if ((t1 & 1) == 0) goto L_20C3A78;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = this.factionAi;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_20C379C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = this.factionAi;
            x27 = &slot(typeof(UnityEngine.Object));
            L_20C379C:
            t2 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t2 & 1) == 0) goto L_20C37C8;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C3A94;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.HandleOwnedUnitKilled(this.factionAi, lostUnit, attacker, attackerFaction);
            L_20C37C8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = this.Heatmap;
                goto L_20C37DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = this.Heatmap;
            L_20C37DC:
            t3 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t3 & 1) == 0) goto L_20C38C8;
            if (lostUnit == 0) {
                x0 = t3;
                goto L_20C3A94;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(lostUnit + 0x20);
                goto L_20C3808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(lostUnit + 0x20);
            L_20C3808:
            t4 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t4 & 1) == 0) goto L_20C38C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C3834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C3834:
            if (*(0x3B07B16) != 0) goto L_20C3854;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C3854:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20C3868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20C3868:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C3A94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20C3A94;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20C3A94;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x29) == 0) goto L_20C38C8;
            t5 = UnityEngine.Component.get_transform(lostUnit);
            if (t5 == 0) {
                x0 = t5;
                goto L_20C3A94;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (this.Heatmap == 0) {
                x0 = t6;
                goto L_20C3A94;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.UpdateHeatmapHeat(this.Heatmap, MEM64(lostUnit + 0x20), 1, 0, x4);
            L_20C38C8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20C38D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20C38D8:
            t7 = UnityEngine.Object.op_Inequality(attackerFaction, 0);
            if ((t7 & 1) == 0) goto L_20C3A00;
            if (attackerFaction == 0) {
                x0 = t7;
                goto L_20C3A94;
            }
            if (MEM32(attackerFaction + 0x1F4) == this.UniqueId) goto L_20C3A00;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x28 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C3918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x28 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C3918:
            t8 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t8 & 1) == 0) goto L_20C39D8;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = "Unknown" /* string literal */;
                goto L_20C3940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = "Unknown" /* string literal */;
            L_20C3940:
            t9 = UnityEngine.Object.op_Inequality(lostUnit, 0);
            if ((t9 & 1) == 0) goto L_20C398C;
            if (lostUnit == 0) {
                x0 = t9;
                goto L_20C3A94;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = MEM64(lostUnit + 0x20);
                goto L_20C396C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = MEM64(lostUnit + 0x20);
            L_20C396C:
            t10 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t10 & 1) == 0) goto L_20C398C;
            if (MEM64(lostUnit + 0x20) == 0) {
                x0 = t10;
                goto L_20C3A94;
            }
            x25 = MEM64(MEM64(lostUnit + 0x20) + 0xB0);
            L_20C398C:
            t11 = System.String.Format("{0}: That bastard \"{1}\" has destroyed my unit in the \"{2}\" sector" /* string literal */, this, MEM64(attackerFaction + 0x1C0), x25);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x25 = t11;
                goto L_20C39C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x25 = t11;
            L_20C39C4:
            Pixelfactor.IP.LogWrapper.Log(x25, this, 2);
            L_20C39D8:
            Pixelfactor.IP.Engine.Factions.FactionRecentDamageController.CalculateDamageFromLostUnit(lostUnit, lostUnitClass, damageDirectType);
            Pixelfactor.IP.Engine.Factions.Faction.HandleDamageFromSource(this, attackerFaction, attacker, damageDirectType, x4);
            L_20C3A00:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = this.Stats;
                goto L_20C3A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = this.Stats;
            L_20C3A14:
            t12 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t12 & 1) == 0) goto L_20C3A3C;
            if (this.Stats == 0) {
                x0 = this.Stats;
                goto L_20C3A94;
            }
            Pixelfactor.IP.Engine.Factions.FactionStats.RecordLostUnit(this.Stats, lostUnit);
            L_20C3A3C:
            if (this.UnitLost == 0) goto L_20C3A78;
            goto MEM64(this.UnitLost + 0x18); // indirect jump / switch
            L_20C3A78:
            return;
            L_20C3A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C3D14 Offset: 0x20C3D14
        public void HandleOwnedPersonKilled(Person person, Unit killerUnit, Faction killerFaction, DamageDirectType damageDirectType)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(this);
            if ((t1 & 1) == 0) goto L_20C3D6C;
            Pixelfactor.IP.Engine.Factions.FactionRecentDamageController.CalculateDamageFromLostPerson(person, damageDirectType);
            Pixelfactor.IP.Engine.Factions.Faction.HandleDamageFromSource(this, killerFaction, killerUnit, damageDirectType, x4); // tail call
            return;
            L_20C3D6C:
            return;
        }

        // RVA: 0x20C3D7C Offset: 0x20C3D7C
        public void HandleKilledAnotherFactionsUnit(Unit killedUnit, Unit killerUnit, Faction killedUnitFaction)
        {
            if ((*(0x3B0BA50) & 1) != 0) {
                x1 = killedUnit;
                x19 = killedUnit;
                x2 = killerUnit;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x3 = killedUnitFaction;
                goto L_20C3DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA50) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C3DB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.Stats;
                goto L_20C3DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.Stats;
            L_20C3DCC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20C3E00;
            if (this.Stats == 0) {
                x0 = this.Stats;
                goto L_20C3E10;
            }
            Pixelfactor.IP.Engine.Factions.FactionStats.RecordKilledUnit(this.Stats, killedUnit); // tail call
            return;
            L_20C3E00:
            return;
            L_20C3E10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C3E14 Offset: 0x20C3E14
        public void CreateOrInitFactionAIIfNeeded()
        {
            if ((*(0x3B0BA51) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C3E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<FactionAIBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA51) = 1;
            x20 = 0x3b0b000;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C3E58:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20C3E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.factionAi;
            L_20C3E6C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x20 = (this + 0x1a0);
                goto L_20C3ED4;
            }
            t2 = UnityEngine.Component.GetComponentInChildren<object>(this, 1);
            this.factionAi = t2;
            IL2CPP_WRITE_BARRIER((this + 0x1a0), t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x1a0);
                x21 = this.factionAi;
                goto L_20C3EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x1a0);
            x21 = this.factionAi;
            L_20C3EC0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20C3EF8;
            L_20C3ED4:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20C3F5C;
            }
            goto MEM64(MEM64(MEM64(x20)) + 0x258); // indirect jump / switch
            L_20C3EF8:
            if ((this.FactionType & 0xffffbfff) == 0) goto L_20C3F4C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.factionTypeInfo;
                goto L_20C3F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.factionTypeInfo;
            L_20C3F18:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) goto L_20C3F60;
            if (this.factionTypeInfo == 0) {
                x0 = t4;
                goto L_20C3F5C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAndInitFactionAIFromType(this, MEM32(this.factionTypeInfo + 0x2C)); // tail call
            return;
            L_20C3F4C:
            return;
            L_20C3F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C3F60:
            local_c = this.FactionType;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Trying to create an AI for faction {0} but the faction type info is null. Faction type: {1}" /* string literal */);
            t5 = System.String.Format(x0, this, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t5);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.Faction.CreateOrInitFactionAIIfNeeded()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20C3FE0 Offset: 0x20C3FE0
        public bool get_IsAIFactionType()
        {
            return ((this.FactionType & 0xffffbfff) != 0 ? 1 : 0);
        }

        // RVA: 0x20C3FF0 Offset: 0x20C3FF0
        public void CreateAndInitFactionAIFromType(FactionAIType aiType)
        {
            if ((*(0x3B0BA52) & 1) != 0) {
                x19 = this;
                x20 = aiType;
                goto L_20C4020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BA52) = 1;
            L_20C4020:
            if (aiType == 0) goto L_20C408C;
            t1 = UnityEngine.Component.get_transform(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                x21 = t1;
                goto L_20C4050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x21 = t1;
            L_20C4050:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFactionAIType(x21, aiType);
            this.factionAi = t2;
            IL2CPP_WRITE_BARRIER((this + 0x1a0), t2);
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C4098;
            }
            goto MEM64(MEM64(this.factionAi) + 0x258); // indirect jump / switch
            L_20C408C:
            return;
            L_20C4098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C3C40 Offset: 0x20C3C40
        public void HandleDamageFromSource(float damage, Faction sourceFaction, Unit sourceUnit, DamageDirectType damageDirectionType)
        {
            if ((*(0x3B0BA53) & 1) != 0) {
                f8 = f0;
                x1 = damage;
                x19 = sourceUnit;
                x2 = sourceFaction;
                x20 = sourceFaction;
                x21 = damage;
                x22 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = sourceUnit;
                x4 = damageDirectionType;
                goto L_20C3C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA53) = 1;
            f8 = f0;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20C3C90:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20C3CA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20C3CA0:
            t1 = UnityEngine.Object.op_Inequality(damage, 0);
            if ((t1 & 1) == 0) goto L_20C3CC8;
            if (damage == 0) {
                x0 = t1;
                goto L_20C3D10;
            }
            if (MEM32(damage + 0x1F4) != this.UniqueId) goto L_20C3CE0;
            L_20C3CC8:
            return;
            L_20C3CE0:
            Pixelfactor.IP.Engine.Factions.FactionRecentDamageController.HandleDamageFromSource(this, damage, sourceFaction, sourceUnit, 0); // tail call
            return;
            L_20C3D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C41B0 Offset: 0x20C41B0
        public void ChangeOpinion(Faction faction, float change)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this, faction);
            if (t1 == 0) goto L_20C41E0;
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(this, t1, x2); // tail call
            return;
            L_20C41E0:
            return;
        }

        // RVA: 0x20C4218 Offset: 0x20C4218
        internal void RemoveValidTraderTarget(Unit dock)
        {
            if ((*(0x3B0BA54) & 1) != 0) {
                x0 = this;
                x1 = dock;
                x19 = this;
                x20 = dock;
                goto L_20C4258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA54) = 1;
            L_20C4258:
            if (dock == 0) goto L_20C42FC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(dock + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C4278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(dock + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C4278:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20C42EC;
            if (MEM64(dock + 0x88) == 0) {
                x0 = t1;
                goto L_20C42FC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(dock + 0x88) + 0x198);
                goto L_20C42A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(dock + 0x88) + 0x198);
            L_20C42A8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20C42EC;
            if (MEM64(dock + 0x88) == 0) {
                x0 = t2;
                goto L_20C42FC;
            }
            if (this.validTraderTargets == 0) {
                x0 = this.validTraderTargets;
                goto L_20C42FC;
            }
            return System.Collections.Generic.List<object>.Remove(this.validTraderTargets, MEM64(MEM64(dock + 0x88) + 0x198)); // tail call
            L_20C42EC:
            return;
            L_20C42FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C41EC Offset: 0x20C41EC
        public void ChangeOpinion(FactionAttitude attitude, float change)
        {
            if (attitude == 0) {
                x0 = this;
                x1 = attitude;
                x2 = change;
                goto L_20C4214;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(attitude, this, 0); // tail call
            return;
            L_20C4214:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C4300 Offset: 0x20C4300
        public float GetOpinionNormalized(Faction faction)
        {
            if ((*(0x3B0BA55) & 1) != 0) {
                x19 = faction;
                x20 = this;
                goto L_20C4334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0BA55) = 1;
            L_20C4334:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, faction);
            if (t1 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_20C4364;
            }
            f8 = ((MEM32(t1 + 0x1C) + ?) * ?);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            goto L_20C4368;
            L_20C4364:
            f8 = ?;
            L_20C4368:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20C4378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20C4378:
            return x0;
        }

        // RVA: 0x20BC988 Offset: 0x20BC988
        public float GetOpinion(Faction faction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, faction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20BC99C;
            }
            x0 = t1;
            goto L_20BC9A0;
            L_20BC99C:
            L_20BC9A0:
            return x0;
        }

        // RVA: 0x20C438C Offset: 0x20C438C
        public Nullable<float> GetEffectiveOpinionOrNull(Faction faction)
        {
            if ((*(0x3B0BA56) & 1) != 0) {
                x19 = faction;
                x20 = this;
                goto L_20C43C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BA56) = 1;
            L_20C43C0:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(this, faction);
            if (t1 == 1) {
                x0 = t1;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20C4400;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, faction);
            if (t2 == 0) goto L_20C440C;
            if (MEM32(t2 + 0x18) == 1) {
                x0 = t2;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20C4414;
            }
            if (MEM32(t2 + 0x18) != 1) {
                x0 = t2;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20C4424;
            }
            x0 = t2;
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_20C4400:
            x1 = MEM64(x21);
            goto L_20C442C;
            L_20C440C:
            local_8 = 0;
            goto L_20C4438;
            L_20C4414:
            local_8 = 0;
            x1 = MEM64(x21);
            goto L_20C4430;
            L_20C4424:
            x1 = MEM64(x21);
            L_20C442C:
            local_8 = 0;
            L_20C4430:
            System.Nullable<float>.ctor((sp + 8), x1);
            L_20C4438:
            return 0;
        }

        // RVA: 0x20C2398 Offset: 0x20C2398
        public FactionAttitude GetAttitude(Faction faction)
        {
            if ((*(0x3B0BA57) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20C23CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.TryGetValue()));
            *(0x3B0BA57) = 1;
            L_20C23CC:
            local_8 = 0;
            if (faction == 0) goto L_20C2410;
            if (this.relationMap == 0) {
                x0 = this.relationMap;
                goto L_20C2410;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.relationMap, MEM32(faction + 0x1F4), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_20C2410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C444C Offset: 0x20C444C
        public long CalculateNetWorth()
        {
            if ((*(0x3B0BA58) & 1) != 0) {
                x20 = this;
                goto L_20C451C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA58) = 1;
            L_20C451C:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this, 2);
            if (t1 == 0) {
                x19 = this.credits;
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
                x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
                x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
                goto L_20C45B8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_60 = local_8;
            local_70 = local_18;
            x0 = t2;
            x19 = this.credits;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            L_20C457C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C45AC;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_20C4820;
            }
            t4 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(local_18, 1, 1);
            x0 = t4;
            x19 = (x19 + t4);
            goto L_20C457C;
            L_20C45AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_20C45B8:
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this, 1);
            if (t5 == 0) goto L_20C4620;
            t6 = System.Collections.Generic.List<object>.GetEnumerator(t5);
            local_60 = local_8;
            local_70 = local_18;
            x0 = t6;
            L_20C45E4:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20C4614;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_20C4824;
            }
            t8 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(local_18, 1, 1);
            x0 = t8;
            x19 = (x19 + t8);
            goto L_20C45E4;
            L_20C4614:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_20C4620:
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this, 4);
            if (t9 == 0) goto L_20C4688;
            t10 = System.Collections.Generic.List<object>.GetEnumerator(t9);
            local_60 = local_8;
            local_70 = local_18;
            x0 = t10;
            L_20C464C:
            t11 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20C467C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_20C4828;
            }
            t12 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(local_18, 1, 1);
            x0 = t12;
            x19 = (x19 + t12);
            goto L_20C464C;
            L_20C467C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_20C4688:
            if (this.CouldHaveFleetsWithRestrictedSpend == 0) goto L_20C47E0;
            if (this.fleets == 0) {
                x0 = this.fleets;
                goto L_20C4844;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(this.fleets);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t13;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_20C46EC:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20C47D4;
            }
            if (x29 == 0) {
                x0 = t14;
                goto L_20C482C;
            }
            if (local_b180 == 0) {
                x0 = local_b180;
                goto L_20C4830;
            }
            t15 = System.Collections.Generic.List<object>.GetEnumerator(local_b180);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t15;
            L_20C4728:
            t16 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_20C474C;
            }
            if (local_18 == 0) {
                x0 = t16;
                goto L_20C47A4;
            }
            x0 = t16;
            x19 = (x19 + MEM64(local_18 + 0x1C));
            goto L_20C4728;
            L_20C474C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_20C4834;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = local_b110;
                x22 = 0;
                goto L_20C4774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = local_b110;
            x22 = 0;
            L_20C4774:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_20C46EC;
            }
            if (local_b110 == 0) {
                x0 = t17;
                goto L_20C483C;
            }
            if (MEM64(local_b110 + 0x40) == 0) {
                x0 = t17;
                goto L_20C4840;
            }
            x0 = t17;
            x19 = (x19 + MEM64(MEM64(local_b110 + 0x40) + 0x1C));
            goto L_20C46EC;
            L_20C47A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C4820;
            L_20C47D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_20C47E0:
            return x19;
            L_20C4820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C4824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C4828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C482C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C4830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C4834:
            il2cpp_helper_0xAF5570(x22);
            L_20C483C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C4840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C4844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C4890;
            L_20C4890:
            if (x1 != 1) {
                x21 = x0;
                goto L_20C48C8;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t18) == 0) goto L_20C47E0;
            il2cpp_helper_0xAF5570(MEM64(t18));
            x21 = x0;
            L_20C48C8:
            x20 = 0;
            goto L_20C48D4;
            L_20C48D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 == 0) goto L_20C49E4;
            il2cpp_helper_0xAF5570(x20);
            if (x1 != 1) {
                x21 = x0;
                goto L_20C491C;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t20) == 0) {
                x22 = MEM64(t20);
                goto L_20C4688;
            }
            x21 = x0;
            x22 = MEM64(t20);
            goto L_20C49C0;
            L_20C491C:
            x22 = 0;
            goto L_20C4928;
            L_20C4928:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x22 == 0) goto L_20C49E4;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_20C4970;
            }
            t22 = __cxa_begin_catch(x0);
            t23 = __cxa_end_catch(t22);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t22) == 0) {
                x22 = MEM64(t22);
                goto L_20C4620;
            }
            x21 = x0;
            x22 = MEM64(t22);
            goto L_20C49C0;
            L_20C4970:
            x22 = 0;
            goto L_20C497C;
            L_20C497C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x22 == 0) goto L_20C49E4;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_20C49C8;
            }
            t24 = __cxa_begin_catch(x0);
            t25 = __cxa_end_catch(t24);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t24) == 0) {
                x22 = MEM64(t24);
                goto L_20C45B8;
            }
            x21 = x0;
            x22 = MEM64(t24);
            L_20C49C0:
            il2cpp_helper_0xAF5570(x22);
            L_20C49C8:
            x22 = 0;
            goto L_20C49D4;
            L_20C49D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x22 != 0) goto L_20C49EC;
            L_20C49E4:
            _Unwind_Resume(x21);
            L_20C49EC:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C4A70 Offset: 0x20C4A70
        public FactionAttitude CreateAttitudeIfNone(Faction faction)
        {
            if ((*(0x3B0BA59) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20C4AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.TryGetValue()));
            *(0x3B0BA59) = 1;
            L_20C4AA4:
            local_8 = 0;
            if (faction == 0) goto L_20C4AF4;
            if (this.relationMap == 0) {
                x0 = this.relationMap;
                goto L_20C4AF4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.relationMap, MEM32(faction + 0x1F4), (sp + 8));
            if ((t1 & 1) == 0) goto L_20C4AD8;
            x0 = 0;
            goto L_20C4AE4;
            L_20C4AD8:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.CreateNewAttitude(this, faction);
            x0 = t2;
            L_20C4AE4:
            return x0;
            L_20C4AF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2A04 Offset: 0x20C2A04
        public FactionAttitude GetOrCreateAttitude(Faction faction)
        {
            if ((*(0x3B0BA5A) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20C2A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.TryGetValue()));
            *(0x3B0BA5A) = 1;
            L_20C2A38:
            local_8 = 0;
            if (faction == 0) goto L_20C2A8C;
            if (this.relationMap == 0) {
                x0 = this.relationMap;
                goto L_20C2A8C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.relationMap, MEM32(faction + 0x1F4), (sp + 8));
            if ((t1 & 1) == 0) goto L_20C2A6C;
            x0 = 0;
            goto L_20C2A7C;
            L_20C2A6C:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.CreateNewAttitude(this, faction);
            local_8 = t2;
            x0 = t2;
            L_20C2A7C:
            return x0;
            L_20C2A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C284C Offset: 0x20C284C
        public bool HasAttitudeToFaction(Faction faction)
        {
            if ((*(0x3B0BA5B) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20C287C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.ContainsKey()));
            *(0x3B0BA5B) = 1;
            L_20C287C:
            if (faction == 0) goto L_20C28A4;
            if (this.relationMap == 0) {
                x0 = this.relationMap;
                goto L_20C28A4;
            }
            return System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.relationMap, MEM32(faction + 0x1F4)); // tail call
            L_20C28A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C4F34 Offset: 0x20C4F34
        public void DestroyAllFactionPeople()
        {
            if ((*(0x3B0BA5C) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.ToArray<Person>()));
                goto L_20C4F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<Person>()));
            *(0x3B0BA5C) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.ToArray<Person>()));
            L_20C4F68:
            t1 = System.Linq.Enumerable.ToArray<object>(this.people);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C4FC8;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_20C4FB8;
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x8 = MEM32(t1 + 0x18);
            L_20C4F8C:
            if (x20 >= x8) goto L_20C4FC4;
            if (MEM64((x19 + x20) + 0x20) == 0) {
                x0 = MEM64((x19 + x20) + 0x20);
                goto L_20C4FC8;
            }
            Pixelfactor.IP.Engine.Person.SafeDestroy(MEM64((x19 + x20) + 0x20));
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_20C4F8C;
            }
            L_20C4FB8:
            return;
            L_20C4FC4:
            il2cpp_helper_0xB0EBC8(x0);
            L_20C4FC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C4FCC Offset: 0x20C4FCC
        public void SafeDestroy()
        {
            if ((*(0x3B0BA5D) & 1) != 0) {
                x19 = this;
                goto L_20C5028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA5D) = 1;
            L_20C5028:
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(this, 0);
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C519C;
            }
            if (MEM32(this.units + 0x20) < 1) goto L_20C50A0;
            t1 = System.Linq.Enumerable.ToArray<object>(this.units);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C519C;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_20C50A0;
            x0 = t1;
            x20 = t1;
            x21 = 0;
            x8 = MEM32(t1 + 0x18);
            L_20C5070:
            if (x21 >= x8) goto L_20C51A0;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_20C519C;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(MEM64((x20 + x21) + 0x20), 0);
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_20C5070;
            }
            L_20C50A0:
            if (this.people == 0) {
                x0 = this.people;
                goto L_20C519C;
            }
            if (MEM32(this.people + 0x20) < 1) goto L_20C510C;
            t2 = System.Linq.Enumerable.ToArray<object>(this.people);
            if (t2 == 0) {
                x0 = t2;
                goto L_20C519C;
            }
            if (MEM32(t2 + 0x18) < 1) goto L_20C510C;
            x0 = t2;
            x20 = t2;
            x21 = 0;
            x8 = MEM32(t2 + 0x18);
            L_20C50DC:
            if (x21 >= x8) goto L_20C51A0;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_20C519C;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64((x20 + x21) + 0x20), 0);
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_20C50DC;
            }
            L_20C510C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.engine;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20C5128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.engine;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20C5128:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20C5158;
            Pixelfactor.IP.Engine.Factions.Faction.ClearGeneratedName(this);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20C519C;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterFaction(this.engine, this);
            L_20C5158:
            Pixelfactor.IP.Engine.Factions.Faction.set_Engine(this, 0);
            t4 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t4;
                goto L_20C5188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t4;
            L_20C5188:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_20C519C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C51A0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20C539C Offset: 0x20C539C
        public int GetValidShipCount()
        {
            if ((*(0x3B0BA5E) & 1) != 0) {
                x19 = this;
                goto L_20C53F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BA5E) = 1;
            L_20C53F0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C5484;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20C5428:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C5460;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_20C5480;
            }
            if (*(0x30) == 0) {
                x0 = t2;
                goto L_20C5428;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(0);
            x0 = t3;
            x19 = (t3 == 1 ? (x19 + 1) : x19);
            goto L_20C5428;
            L_20C5460:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20C546C:
            return x19;
            L_20C5480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C5484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C5490;
            L_20C5490:
            if (x1 != 1) {
                x20 = x0;
                goto L_20C54CC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20C546C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20C54CC:
            x21 = 0;
            goto L_20C54D8;
            L_20C54D8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_20C54F8;
            _Unwind_Resume(x20);
            L_20C54F8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C5504 Offset: 0x20C5504
        public int GetValidStationCount()
        {
            if ((*(0x3B0BA5F) & 1) != 0) {
                x19 = this;
                goto L_20C5558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BA5F) = 1;
            L_20C5558:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C55EC;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20C5590:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C55C8;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_20C55E8;
            }
            if (*(0x30) == 0) {
                x0 = t2;
                goto L_20C5590;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(0);
            x0 = t3;
            x19 = (t3 == 2 ? (x19 + 1) : x19);
            goto L_20C5590;
            L_20C55C8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20C55D4:
            return x19;
            L_20C55E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C55EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C55F8;
            L_20C55F8:
            if (x1 != 1) {
                x20 = x0;
                goto L_20C5634;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20C55D4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20C5634:
            x21 = 0;
            goto L_20C5640;
            L_20C5640:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_20C5660;
            _Unwind_Resume(x20);
            L_20C5660:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C566C Offset: 0x20C566C
        public int GetValidStationPurposeCount(StationPurpose stationPurpose)
        {
            if ((*(0x3B0BA60) & 1) != 0) {
                x1 = stationPurpose;
                x19 = this;
                x20 = stationPurpose;
                goto L_20C56C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BA60) = 1;
            L_20C56C8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C5778;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20C5700:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C574C;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_20C5770;
            }
            if (*(0x3B0B030) == 0) {
                x0 = t2;
                goto L_20C5700;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(0x3b0b000);
            if (t3 != 2) {
                x0 = t3;
                goto L_20C5700;
            }
            if (*(0x3B0B0E0) == 0) {
                x0 = t3;
                goto L_20C5774;
            }
            x0 = t3;
            x19 = (MEM32(*(0x3B0B0E0) + 0x38) == stationPurpose ? (x19 + 1) : x19);
            goto L_20C5700;
            L_20C574C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20C5758:
            return x19;
            L_20C5770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C5774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C5778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C5788;
            L_20C5788:
            if (x1 != 1) {
                x20 = x0;
                goto L_20C57BC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20C5758;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20C57BC:
            x21 = 0;
            goto L_20C57C8;
            L_20C57C8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_20C57E0;
            _Unwind_Resume(x20);
            L_20C57E0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C57EC Offset: 0x20C57EC
        public int GetValidNonMinorStationCount()
        {
            if ((*(0x3B0BA61) & 1) != 0) {
                x19 = this;
                goto L_20C585C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA61) = 1;
            L_20C585C:
            local_8 = 0;
            local_10 = 0;
            local_0 = 0;
            local_18 = 0;
            if (this.unitsByType == 0) {
                x0 = this.unitsByType;
                goto L_20C5940;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, 2, (sp + 0x18));
            if ((t1 & 1) == 0) goto L_20C5910;
            if (0 == 0) {
                x0 = 0;
                goto L_20C5940;
            }
            System.Collections.Generic.List<object>.GetEnumerator(0);
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C58C4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext(sp);
            if ((t2 & 1) == 0) goto L_20C5918;
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_20C593C;
            }
            if (*(0x3B0B030) == 0) goto L_20C58C4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20C58F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20C58F4:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(x20);
            x19 = (x19 + ((-t3) & 1));
            goto L_20C58C4;
            L_20C5910:
            x19 = 0;
            goto L_20C5924;
            L_20C5918:
            System.Collections.Generic.List.Enumerator<object>.Dispose(sp);
            L_20C5924:
            return x19;
            L_20C593C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C5940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C5950;
            L_20C5950:
            if (x1 != 1) {
                x20 = x0;
                goto L_20C598C;
            }
            t4 = __cxa_begin_catch(x0);
            __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose(sp);
            if (MEM64(t4) == 0) goto L_20C5924;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20C598C:
            x21 = 0;
            goto L_20C5998;
            L_20C5998:
            System.Collections.Generic.List.Enumerator<object>.Dispose(sp);
            if (x21 != 0) goto L_20C59B8;
            _Unwind_Resume(x20);
            L_20C59B8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C59C4 Offset: 0x20C59C4
        public int EstimateShipAndStationCount()
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this, 1);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this, 2);
            return (t2 + t1);
        }

        // RVA: 0x20C5A48 Offset: 0x20C5A48
        public int EstimateNonMinorShipAndStationCount()
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.EstimateCountOfNonMinorShip(this);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.EstimateCountOfNonMinorStation(this);
            return (t2 + t1);
        }

        // RVA: 0x20C5A74 Offset: 0x20C5A74
        public int EstimateCountOfNonMinorShip()
        {
            if ((*(0x3B0BA62) & 1) != 0) {
                x19 = this;
                goto L_20C5AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA62) = 1;
            L_20C5AD8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this, 1);
            if (t1 == 0) goto L_20C5B94;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C5B30:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C5B84;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20C5B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20C5B54:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20C5B30;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_20C5BB0;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t4;
                goto L_20C5BB4;
            }
            x0 = t4;
            x19 = (MEM32(MEM64(x20 + 0xE0) + 0xA0) == 0 ? (x19 + 1) : x19);
            goto L_20C5B30;
            L_20C5B84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20C5B98;
            L_20C5B94:
            x19 = 0;
            L_20C5B98:
            return x19;
            L_20C5BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C5BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C5BC8;
            L_20C5BC8:
            if (x1 != 1) {
                x20 = x0;
                goto L_20C5C04;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20C5B98;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_20C5C04:
            x21 = 0;
            goto L_20C5C10;
            L_20C5C10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20C5C30;
            _Unwind_Resume(x20);
            L_20C5C30:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C5C3C Offset: 0x20C5C3C
        public int EstimateCountOfNonMinorStation()
        {
            if ((*(0x3B0BA63) & 1) != 0) {
                x19 = this;
                goto L_20C5CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA63) = 1;
            L_20C5CB0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this, 2);
            if (t1 == 0) goto L_20C5D74;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            x0 = t2;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C5D00:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C5D64;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20C5D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20C5D24:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20C5D00;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20C5D48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20C5D48:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(x20);
            x0 = t5;
            x19 = (x19 + ((-t5) & 1));
            goto L_20C5D00;
            L_20C5D64:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            goto L_20C5D78;
            L_20C5D74:
            x19 = 0;
            L_20C5D78:
            return x19;
        }

        // RVA: 0x20C5E0C Offset: 0x20C5E0C
        public int GetValidShipAndStationCount()
        {
            if ((*(0x3B0BA64) & 1) != 0) {
                x19 = this;
                goto L_20C5E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA64) = 1;
            L_20C5E70:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C5F20;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C5EB0:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C5EF8;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_20C5F1C;
            }
            if (*(0x3B0B030) == 0) {
                x0 = t2;
                goto L_20C5EB0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20C5EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20C5EE0:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x20);
            x0 = t3;
            x19 = (x19 + (t3 & 1));
            goto L_20C5EB0;
            L_20C5EF8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20C5F04:
            return x19;
            L_20C5F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C5F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C5F30;
            L_20C5F30:
            if (x1 != 1) {
                x20 = x0;
                goto L_20C5F6C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20C5F04;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20C5F6C:
            x21 = 0;
            goto L_20C5F78;
            L_20C5F78:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_20C5F98;
            _Unwind_Resume(x20);
            L_20C5F98:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C5FA4 Offset: 0x20C5FA4
        public bool AnyValidShipsAndStations()
        {
            if ((*(0x3B0BA65) & 1) != 0) {
                x19 = this;
                goto L_20C6008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA65) = 1;
            L_20C6008:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C60C8;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C6044:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C6090;
            }
            if (this == 0) {
                x0 = t2;
                goto L_20C60C4;
            }
            if (this.IntelProcessor == 0) {
                x0 = t2;
                goto L_20C6044;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C6074;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C6074:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C6044;
            }
            x0 = t3;
            x19 = 1;
            x21 = 4;
            goto L_20C6098;
            L_20C6090:
            x19 = 0;
            x21 = 5;
            L_20C6098:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20C60A4:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_20C60C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C60C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C60D8;
            L_20C60D8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20C6118;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_20C6120;
            }
            x19 = 0;
            x21 = 0;
            goto L_20C60A4;
            L_20C6118:
            x20 = 0;
            goto L_20C612C;
            L_20C6120:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20C612C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20C614C;
            _Unwind_Resume(x19);
            L_20C614C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C6158 Offset: 0x20C6158
        public void AddUnit(Unit unit)
        {
            if ((*(0x3B0BA66) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_20C61E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA66) = 1;
            L_20C61E0:
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C6464;
            }
            t1 = System.Collections.Generic.HashSet<object>.Contains(this.units, unit);
            if ((t1 & 1) != 0) goto L_20C6454;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C6464;
            }
            t2 = System.Collections.Generic.HashSet<object>.Add(this.units, unit);
            local_8 = 0;
            if (unit == 0) {
                x0 = t2;
                goto L_20C6464;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.unitsByType == 0) {
                x0 = t3;
                goto L_20C6464;
            }
            t4 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, t3, (sp + 8));
            if ((t4 & 1) != 0) goto L_20C62BC;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_20C6464;
            System.Collections.Generic.List<object>.ctor(x0, 0x1e);
            local_8 = x0;
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.unitsByType == 0) {
                x0 = t5;
                goto L_20C6464;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(this.unitsByType, t5, x0);
            L_20C62BC:
            if (x0 == 0) goto L_20C6464;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_20C6464;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Unit>.Add());
                goto L_20C6314;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = unit;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), unit);
            goto L_20C6328;
            L_20C6314:
            System.Collections.Generic.List<object>.AddWithResize(x0, unit);
            L_20C6328:
            if (this.creditsReserve != 1) {
                x0 = this.creditsReserve;
                goto L_20C6340;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.RecalculateCreditsReserve(this);
            this.creditsReserve = t6;
            x0 = t6;
            L_20C6340:
            if (MEM64(unit + 0xE0) == 0) goto L_20C6464;
            Pixelfactor.IP.Engine.Factions.Faction.set_CreditsReserve(this, (MEM32(MEM64(unit + 0xE0) + 0x34) + x0));
            if (this.fleetComposition == 0) {
                x0 = this.fleetComposition;
                goto L_20C6464;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionFleetComposition.ShouldConsiderUnitClass(this.fleetComposition, MEM64(unit + 0xE0));
            if ((t7 & 1) == 0) goto L_20C6384;
            if (this.fleetComposition == 0) {
                x0 = this.fleetComposition;
                goto L_20C6464;
            }
            Pixelfactor.IP.Engine.Factions.FactionFleetComposition.AddUnit(this.fleetComposition, unit);
            L_20C6384:
            Pixelfactor.IP.Engine.Unit.set_Faction(unit, this);
            t8 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t8 & 1) == 0) goto L_20C63BC;
            if (this.Intel == 0) {
                x0 = this.Intel;
                goto L_20C6464;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this.Intel, unit, 1);
            L_20C63BC:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.Stats;
                goto L_20C63D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.Stats;
            L_20C63D8:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_20C6454;
            t10 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t10 == 2) {
                x0 = t10;
                goto L_20C6430;
            }
            if (t10 != 1) goto L_20C6454;
            if (this.Stats == 0) {
                x0 = t10;
                goto L_20C6464;
            }
            t11 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this, 1);
            MEM32(this.Stats + 0x88) = (MEM32(this.Stats + 0x88) > t11 ? MEM32(this.Stats + 0x88) : t11);
            goto L_20C6454;
            L_20C6430:
            if (this.Stats == 0) goto L_20C6464;
            t12 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this, 2);
            MEM32(this.Stats + 0x8C) = (MEM32(this.Stats + 0x8C) > t12 ? MEM32(this.Stats + 0x8C) : t12);
            L_20C6454:
            return;
            L_20C6464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C64E4 Offset: 0x20C64E4
        public void RemoveUnit(Unit unit)
        {
            if ((*(0x3B0BA67) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_20C653C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA67) = 1;
            L_20C653C:
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C668C;
            }
            t1 = System.Collections.Generic.HashSet<object>.Remove(this.units, unit);
            if ((t1 & 1) == 0) goto L_20C667C;
            if (unit == 0) {
                x0 = t1;
                goto L_20C668C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t2 & 1) == 0) goto L_20C658C;
            if (this.Intel == 0) {
                x0 = this.Intel;
                goto L_20C668C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this.Intel, unit, 1);
            L_20C658C:
            local_8 = 0;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.unitsByType == 0) {
                x0 = t3;
                goto L_20C668C;
            }
            t4 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, t3, (sp + 8));
            if ((t4 & 1) == 0) goto L_20C65E0;
            if (0 == 0) {
                x0 = 0;
                goto L_20C668C;
            }
            System.Collections.Generic.List<object>.Remove(0, unit);
            L_20C65E0:
            if (this.creditsReserve != 1) {
                x0 = this.creditsReserve;
                goto L_20C65F8;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.RecalculateCreditsReserve(this);
            this.creditsReserve = t5;
            x0 = t5;
            L_20C65F8:
            if (MEM64(unit + 0xE0) == 0) goto L_20C668C;
            Pixelfactor.IP.Engine.Factions.Faction.set_CreditsReserve(this, (x0 - MEM32(MEM64(unit + 0xE0) + 0x34)));
            if (this.fleetComposition == 0) {
                x0 = this.fleetComposition;
                goto L_20C668C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionFleetComposition.ShouldConsiderUnitClass(this.fleetComposition, MEM64(unit + 0xE0));
            if ((t6 & 1) == 0) goto L_20C663C;
            if (this.fleetComposition == 0) {
                x0 = this.fleetComposition;
                goto L_20C668C;
            }
            Pixelfactor.IP.Engine.Factions.FactionFleetComposition.RemoveUnit(this.fleetComposition, unit);
            L_20C663C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_20C6658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            L_20C6658:
            t7 = UnityEngine.Object.op_Equality(x21, this);
            if ((t7 & 1) == 0) goto L_20C667C;
            Pixelfactor.IP.Engine.Unit.set_Faction(unit, 0);
            L_20C667C:
            return;
            L_20C668C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6690 Offset: 0x20C6690
        public void AddPilot(Person pilot)
        {
            if ((*(0x3B0BA68) & 1) != 0) {
                x1 = pilot;
                x19 = pilot;
                x20 = this;
                goto L_20C66CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.Contains()));
            *(0x3B0BA68) = 1;
            L_20C66CC:
            if (this.people == 0) {
                x0 = this.people;
                goto L_20C6730;
            }
            t1 = System.Collections.Generic.HashSet<object>.Contains(this.people, pilot);
            if ((t1 & 1) == 0) goto L_20C66F8;
            return;
            L_20C66F8:
            if (this.people == 0) {
                x0 = this.people;
                goto L_20C6730;
            }
            t2 = System.Collections.Generic.HashSet<object>.Add(this.people, pilot);
            if (pilot == 0) {
                x0 = t2;
                goto L_20C6730;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(pilot, this); // tail call
            return;
            L_20C6730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6734 Offset: 0x20C6734
        public void RemovePilot(Person pilot)
        {
            if ((*(0x3B0BA69) & 1) != 0) {
                x1 = pilot;
                x19 = pilot;
                x20 = this;
                goto L_20C6770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA69) = 1;
            L_20C6770:
            if (this.people == 0) {
                x0 = this.people;
                goto L_20C67E8;
            }
            t1 = System.Collections.Generic.HashSet<object>.Remove(this.people, pilot);
            if ((t1 & 1) == 0) goto L_20C67DC;
            if (pilot == 0) {
                x0 = t1;
                goto L_20C67E8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(pilot + 0x88);
                goto L_20C67B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(pilot + 0x88);
            L_20C67B0:
            t2 = UnityEngine.Object.op_Equality(x21, this);
            if ((t2 & 1) == 0) goto L_20C67DC;
            Pixelfactor.IP.Engine.Person.set_Faction(pilot, 0); // tail call
            return;
            L_20C67DC:
            return;
            L_20C67E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C67EC Offset: 0x20C67EC
        public void ClaimUnit(Unit unit, Fleet claimingFleet, bool silent = False, bool stats = True)
        {
            if ((*(0x3B0BA6A) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = claimingFleet;
                x20 = claimingFleet;
                x21 = silent;
                x22 = this;
                x23 = stats;
                x3 = silent;
                x4 = stats;
                goto L_20C683C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA6A) = 1;
            L_20C683C:
            if (unit == 0) goto L_20C69CC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = MEM64(unit + 0xA8);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20C685C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = MEM64(unit + 0xA8);
            x25 = &slot(typeof(UnityEngine.Object));
            L_20C685C:
            t1 = UnityEngine.Object.op_Inequality(x24, this);
            if ((t1 & 1) == 0) goto L_20C69B8;
            Pixelfactor.IP.Engine.Unit.set_Faction(unit, this);
            if ((stats & 1) == 0) goto L_20C68C8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = this.Stats;
                goto L_20C6898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = this.Stats;
            L_20C6898:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_20C68C0;
            if (this.Stats == 0) {
                x0 = this.Stats;
                goto L_20C69CC;
            }
            Pixelfactor.IP.Engine.Factions.FactionStats.RecordUnitClaimed(this.Stats, unit);
            L_20C68C0:
            Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            L_20C68C8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C68E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C68E0:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20C6900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20C6900:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20C6914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20C6914:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C69CC;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitClaimed(MEM64(MEM64(x0 + 0xB8) + 0x10), unit, this, claimingFleet, (silent & 1));
            t3 = Pixelfactor.IP.Scenarios.TurretControllerSpawner.ShouldAutomateTurrets(unit);
            if ((t3 & 1) == 0) goto L_20C69B8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C6958;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C6958:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20C6974;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20C6974:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20C6988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20C6988:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C69CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260);
                goto L_20C69CC;
            }
            Pixelfactor.IP.Scenarios.TurretControllerSpawner.AutomateTurrets(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260), unit); // tail call
            return;
            L_20C69B8:
            return;
            L_20C69CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C69D0 Offset: 0x20C69D0
        public float GetHostilityCoolDownTime(float currentOpinion)
        {
            if ((*(0x3B0BA6B) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = currentOpinion;
                x19 = this;
                goto L_20C6A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0BA6B) = 1;
            f8 = f0;
            L_20C6A08:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_FactionSettings(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C6AB4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_FactionSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20C6AB4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.Faction) + 0xE0) != 0) {
                f10 = ?;
                f9 = (MEM32(t1 + 0x80) + ((? - this.Aggression) * MEM32(t2 + 0x84)));
                x0 = t2;
                goto L_20C6A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            f10 = ?;
            f9 = (MEM32(t1 + 0x80) + ((? - this.Aggression) * MEM32(t2 + 0x84)));
            L_20C6A50:
            t3 = powf((((f8 + f10) * ?) + f10), f9);
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_FactionSettings(x0);
            if (t4 == 0) {
                x0 = t4;
                goto L_20C6AB4;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_FactionSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_20C6AB4;
            }
            return t5;
            L_20C6AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6B54 Offset: 0x20C6B54
        public bool RequestDock(Unit dockTarget, Unit requestor)
        {
            if ((*(0x3B0BA6C) & 1) != 0) {
                x1 = dockTarget;
                x19 = dockTarget;
                x2 = requestor;
                x20 = this;
                x21 = requestor;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C6B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA6C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C6B94:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C6BA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C6BA4:
            t1 = UnityEngine.Object.op_Inequality(requestor, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x2 = 0;
                goto L_20C6BC4;
            }
            if (requestor == 0) {
                x0 = t1;
                x2 = 0;
                goto L_20C6BE0;
            }
            x0 = t1;
            x2 = MEM64(requestor + 0xA8);
            L_20C6BC4:
            if (this == 0) goto L_20C6BE0;
            return Pixelfactor.IP.Engine.Factions.Faction.RequestDock(this, dockTarget, x2); // tail call
            L_20C6BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6BE4 Offset: 0x20C6BE4
        public bool RequestDock(Unit dockTarget, Faction requestorFaction)
        {
            if ((*(0x3B0BA6D) & 1) != 0) {
                x1 = dockTarget;
                x19 = requestorFaction;
                x2 = requestorFaction;
                x20 = this;
                x21 = dockTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C6C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA6D) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C6C24:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.factionAi;
                goto L_20C6C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.factionAi;
            L_20C6C38:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20C6C78;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C6CF4;
            }
            goto MEM64(MEM64(this.factionAi) + 0x378); // indirect jump / switch
            L_20C6C78:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C6C88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C6C88:
            t2 = UnityEngine.Object.op_Inequality(requestorFaction, 0);
            if ((t2 & 1) == 0) goto L_20C6CD8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C6CAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C6CAC:
            t3 = UnityEngine.Object.op_Inequality(requestorFaction, this);
            if ((t3 & 1) == 0) goto L_20C6CE0;
            return Pixelfactor.IP.Engine.Factions.Faction.RequestDockByAttitude(this, requestorFaction); // tail call
            L_20C6CD8:
            x0 = 0;
            goto L_20C6CE4;
            L_20C6CE0:
            x0 = 1;
            L_20C6CE4:
            return x0;
            L_20C6CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6CF8 Offset: 0x20C6CF8
        public bool RequestDockByAttitude(Faction requestorFaction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(this, requestorFaction);
            if (t1 == 1) goto L_20C6D5C;
            if (requestorFaction == 0) {
                x0 = t1;
                goto L_20C6D6C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(requestorFaction);
            if ((t2 & 1) != 0) goto L_20C6D54;
            Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, requestorFaction);
            if (t3 == 0) goto L_20C6D54;
            x0 = (MEM32(t3 + 0x1C) >= *(0x2B429A0) ? 1 : 0);
            goto L_20C6D60;
            L_20C6D54:
            x0 = 1;
            goto L_20C6D60;
            L_20C6D5C:
            x0 = 0;
            L_20C6D60:
            return x0;
            L_20C6D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6D70 Offset: 0x20C6D70
        public IEnumerable<Faction> GetEnemies()
        {
        }

        // RVA: 0x20C6E0C Offset: 0x20C6E0C
        public IEnumerable<Faction> GetAllies()
        {
            return Pixelfactor.IP.Engine.Factions.Faction.GetFactionsWithNeutrality(this, 1); // tail call
        }

        // RVA: 0x20C6D78 Offset: 0x20C6D78
        public IEnumerable<Faction> GetFactionsWithNeutrality(Neutrality neutrality)
        {
            if ((*(0x3B0BA6E) & 1) != 0) {
                x1 = neutrality;
                x19 = neutrality;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220));
                goto L_20C6DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220));
            *(0x3B0BA6E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220));
            L_20C6DB4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20C6E08;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            MEM32(x0 + 0x34) = neutrality;
            return x0;
            L_20C6E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6E48 Offset: 0x20C6E48
        public IEnumerable<Faction> GetKnownFactionsWithOpinionLessThan(float opinion)
        {
            if ((*(0x3B0BA6F) & 1) != 0) {
                f8 = f0;
                x1 = opinion;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221));
                goto L_20C6E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221));
            *(0x3B0BA6F) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221));
            L_20C6E84:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20C6ED8;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            MEM32(x0 + 0x34) = f8;
            return x0;
            L_20C6ED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6F10 Offset: 0x20C6F10
        public IEnumerable<Faction> GetKnownFactionsWithOpinionGreaterThan(float opinion)
        {
            if ((*(0x3B0BA70) & 1) != 0) {
                f8 = f0;
                x1 = opinion;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222));
                goto L_20C6F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222));
            *(0x3B0BA70) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222));
            L_20C6F4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20C6FA0;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            MEM32(x0 + 0x34) = f8;
            return x0;
            L_20C6FA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6FD8 Offset: 0x20C6FD8
        public bool WillBuyCargoType(CargoClass cargoClass)
        {
            return 1;
        }

        // RVA: 0x20BE11C Offset: 0x20BE11C
        public bool WillTradeCargoType(CargoClass cargoClass)
        {
            if ((*(0x3B0BA71) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_20BE14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            *(0x3B0BA71) = 1;
            L_20BE14C:
            if (cargoClass == 0) goto L_20BE190;
            if (MEM8(cargoClass + 0x4B) != 0) goto L_20BE160;
            if (this.TradeIllegalGoods == 0) {
                x8 = this.TradeIllegalGoods;
                goto L_20BE180;
            }
            L_20BE160:
            if (this.RestrictedTradeGoods == 0) {
                x0 = this.RestrictedTradeGoods;
                goto L_20BE190;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.RestrictedTradeGoods, cargoClass);
            x0 = t1;
            x8 = (t1 ^ 1);
            L_20BE180:
            return (x8 & 1);
            L_20BE190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C6FE0 Offset: 0x20C6FE0
        public void RegisterNormalTradeWithFaction(Unit tradeStation, Faction otherFaction, float tradeValueToUs, FactionTransactionType transactionType, CargoClass relatedCargoClass, UnitClass relatedUnitClass, Nullable<int> relatedCount, ICreditsSource creditsSource)
        {
            if ((*(0x3B0BA72) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = tradeStation;
                x19 = relatedUnitClass;
                x2 = otherFaction;
                x20 = relatedCargoClass;
                x21 = transactionType;
                x22 = tradeValueToUs;
                x23 = tradeStation;
                x24 = this;
                x25 = otherFaction;
                x26 = relatedCount;
                x3 = tradeValueToUs;
                x4 = transactionType;
                x5 = relatedCargoClass;
                x6 = relatedUnitClass;
                x7 = relatedCount;
                goto L_20C7044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA72) = 1;
            f8 = f0;
            L_20C7044:
            if (this.engine == 0) goto L_20C71F4;
            if (MEM64(this.engine + 0x678) == 0) goto L_20C71F4;
            if (MEM8(MEM64(this.engine + 0x678) + 0xA0) != 0) {
                x26 = ((int)(f8));
                x27 = &slot(typeof(UnityEngine.Object));
                x28 = (relatedCount == 0 ? this : relatedCount);
                goto L_20C707C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            if ((t1 & 1) == 0) {
                x26 = ((int)(f8));
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_20C70B4;
            }
            x26 = ((int)(f8));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = (relatedCount == 0 ? this : relatedCount);
            L_20C707C:
            local_0 = relatedUnitClass;
            local_8 = x28;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(this, (f8 == 0x7f800000 ? -0x80000000 : x26), tradeValueToUs, otherFaction, tradeStation, transactionType, relatedCargoClass, 0);
            L_20C70B4:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20C70C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20C70C4:
            t2 = UnityEngine.Object.op_Inequality(otherFaction, 0);
            if ((t2 & 1) == 0) {
                f9 = abs(f8);
                goto L_20C71B4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f9 = abs(f8);
                goto L_20C70EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f9 = abs(f8);
            L_20C70EC:
            t3 = UnityEngine.Object.op_Inequality(this, otherFaction);
            if ((t3 & 1) == 0) goto L_20C71B4;
            if (this.engine == 0) {
                x0 = t3;
                goto L_20C71F4;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = t3;
                goto L_20C71F4;
            }
            if (MEM8(MEM64(this.engine + 0x678) + 0xA0) != 0) goto L_20C7128;
            if (otherFaction == 0) {
                x0 = t3;
                goto L_20C71F4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(otherFaction);
            if ((t4 & 1) == 0) goto L_20C71A4;
            L_20C7128:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20C7138;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20C7138:
            t5 = UnityEngine.Object.op_Equality(transactionType, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20C718C;
            }
            x0 = t5;
            L_20C714C:
            if (otherFaction == 0) goto L_20C71F4;
            local_0 = relatedUnitClass;
            local_8 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(otherFaction, (f8 == 0x7f800000 ? -0x80000000 : -x26), tradeValueToUs, this, tradeStation, transactionType, relatedCargoClass, 0);
            goto L_20C71A4;
            L_20C718C:
            if (transactionType == 0) goto L_20C71F4;
            if (MEM8(transactionType + 0x49) != 0) goto L_20C71A0;
            if (MEM8(transactionType + 0x48) == 0) goto L_20C714C;
            L_20C71A0:
            if (otherFaction == 0) goto L_20C71F4;
            L_20C71A4:
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTradeValueToAttitudes(otherFaction, this, x2);
            L_20C71B4:
            Pixelfactor.IP.Engine.Factions.Faction.GiveTaxToControllingFaction(this, tradeStation, tradeValueToUs, transactionType, relatedCargoClass, relatedUnitClass, x6); // tail call
            return;
            L_20C71F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C7870 Offset: 0x20C7870
        public void RegisterTaxedTradeWithFaction(Unit tradeStation, Faction otherFaction, float tradeValueToUs, FactionTransactionType transactionType, CargoClass relatedCargoClass, UnitClass relatedUnitClass, Nullable<int> relatedCount)
        {
            if ((*(0x3B0BA73) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = tradeStation;
                x19 = relatedUnitClass;
                x2 = otherFaction;
                x20 = relatedCargoClass;
                x21 = transactionType;
                x22 = tradeValueToUs;
                x23 = tradeStation;
                x24 = this;
                x25 = otherFaction;
                x3 = tradeValueToUs;
                x4 = transactionType;
                x5 = relatedCargoClass;
                x6 = relatedUnitClass;
                x7 = relatedCount;
                goto L_20C78D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA73) = 1;
            f8 = f0;
            L_20C78D8:
            if (this.engine == 0) goto L_20C7A48;
            if (MEM64(this.engine + 0x678) == 0) goto L_20C7A48;
            if (MEM8(MEM64(this.engine + 0x678) + 0xA0) != 0) {
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_20C7904;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            if ((t1 & 1) == 0) {
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_20C7940;
            }
            x26 = &slot(typeof(UnityEngine.Object));
            L_20C7904:
            local_0 = relatedUnitClass;
            local_8 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(this, (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8))), tradeValueToUs, otherFaction, tradeStation, transactionType, relatedCargoClass, 0);
            L_20C7940:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20C7950;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20C7950:
            t2 = UnityEngine.Object.op_Inequality(otherFaction, 0);
            if ((t2 & 1) == 0) goto L_20C7A0C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20C7974;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20C7974:
            t3 = UnityEngine.Object.op_Inequality(this, otherFaction);
            if ((t3 & 1) == 0) goto L_20C7A0C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C79A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C79A0:
            if (*(0x3B07B16) != 0) goto L_20C79C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C79C0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20C79D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20C79D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C7A48;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20C7A48;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20C7A48;
            if (otherFaction == 0) goto L_20C7A48;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTradeValueToAttitudes(otherFaction, this, x2);
            L_20C7A0C:
            Pixelfactor.IP.Engine.Factions.Faction.GiveTaxToControllingFaction(this, tradeStation, tradeValueToUs, transactionType, relatedCargoClass, relatedUnitClass, x6); // tail call
            return;
            L_20C7A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C7620 Offset: 0x20C7620
        private void GiveTaxToControllingFaction(Unit placeOfTrade, float tradeValueToUs, FactionTransactionType transactionType, CargoClass relatedCargoClass, UnitClass relatedUnitClass, Nullable<int> relatedCount)
        {
            if ((*(0x3B0BA74) & 1) != 0) {
                f8 = f0;
                x1 = placeOfTrade;
                x19 = relatedCargoClass;
                x2 = tradeValueToUs;
                x20 = transactionType;
                x21 = placeOfTrade;
                x22 = this;
                x23 = relatedUnitClass;
                x24 = tradeValueToUs;
                x26 = &slot(typeof(UnityEngine.Object));
                x3 = transactionType;
                x4 = relatedCargoClass;
                x5 = relatedUnitClass;
                x6 = relatedCount;
                goto L_20C7698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA74) = 1;
            f8 = f0;
            x26 = &slot(typeof(UnityEngine.Object));
            L_20C7698:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20C76A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20C76A8:
            t1 = UnityEngine.Object.op_Equality(placeOfTrade, 0);
            if ((t1 & 1) != 0) goto L_20C784C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20C76D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C76D4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFactionControllingSector(placeOfTrade);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = t2;
                goto L_20C76F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = t2;
            L_20C76F8:
            t3 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t3 & 1) == 0) goto L_20C7714;
            if (placeOfTrade == 0) {
                x0 = t3;
                goto L_20C786C;
            }
            x25 = MEM64(placeOfTrade + 0xA8);
            L_20C7714:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20C7724;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20C7724:
            t4 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t4 & 1) == 0) goto L_20C784C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20C7748;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20C7748:
            t5 = UnityEngine.Object.op_Inequality(x25, this);
            if ((t5 & 1) == 0) goto L_20C784C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C7774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C7774:
            if (*(0x3B067FB) != 0) goto L_20C7794;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C7794:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20C77A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20C77A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C786C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_20C786C;
            if (tradeValueToUs == 2) {
                f0 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440)[(tradeValueToUs == 2 ? 0x24 : 0x20)]);
                goto L_20C77E8;
            }
            if (tradeValueToUs != 4) {
                f0 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440)[(tradeValueToUs == 2 ? 0x24 : 0x20)]);
                goto L_20C77F4;
            }
            if (x25 != 0) {
                f0 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440)[(tradeValueToUs == 2 ? 0x24 : 0x20)]);
                x7 = 2;
                goto L_20C7804;
            }
            x7 = 2;
            goto L_20C786C;
            L_20C77E8:
            if (x25 != 0) {
                x7 = 1;
                goto L_20C7804;
            }
            x7 = 1;
            goto L_20C786C;
            L_20C77F4:
            if (x25 == 0) {
                x7 = (tradeValueToUs == 10 ? 3 : 0);
                goto L_20C786C;
            }
            x7 = (tradeValueToUs == 10 ? 3 : 0);
            L_20C7804:
            if (((abs(f8) * f0) == 0x7f800000 ? -0x80000000 : ((int)((abs(f8) * f0)))) < 1) goto L_20C784C;
            local_0 = relatedUnitClass;
            local_8 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x25, ((abs(f8) * f0) == 0x7f800000 ? -0x80000000 : ((int)((abs(f8) * f0)))), 5, this, placeOfTrade, transactionType, relatedCargoClass, x7);
            L_20C784C:
            return;
            L_20C786C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C7A4C Offset: 0x20C7A4C
        private FactionTransactionTaxType GetTaxTypeFromTransactionType(FactionTransactionType transactionType)
        {
            if (transactionType == 2) goto L_20C7A64;
            if (transactionType != 4) {
                x1 = transactionType;
                goto L_20C7A6C;
            }
            return 2;
            L_20C7A64:
            return 1;
            L_20C7A6C:
            return (transactionType == 10 ? 3 : 0);
        }

        // RVA: 0x20C7A7C Offset: 0x20C7A7C
        public void ProvideTaxFromTransaction(float transactionValue, float taxRate, Faction otherFaction, Unit tradeLocation, FactionTransactionTaxType taxType, CargoClass relatedCargoClass, UnitClass relatedUnitClass, Nullable<int> relatedCount)
        {
            if (((abs(f0) * f1) == 0x7f800000 ? -0x80000000 : ((int)((abs(f0) * f1)))) < 1) goto L_20C7AD8;
            local_20 = x30;
            local_0 = relatedCargoClass;
            local_8 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(this, ((abs(f0) * f1) == 0x7f800000 ? -0x80000000 : ((int)((abs(f0) * f1)))), 5, transactionValue, taxRate, tradeLocation, taxType, otherFaction);
            L_20C7AD8:
            return;
        }

        // RVA: 0x20C75CC Offset: 0x20C75CC
        private void ApplyTradeValueToAttitudes(Faction otherFaction, float tradeValue)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_FactionSettings(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C761C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(this, otherFaction, x2); // tail call
            return;
            L_20C761C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C7ADC Offset: 0x20C7ADC
        public void PowerUpStations()
        {
            if ((*(0x3B0BA75) & 1) != 0) {
                x19 = this;
                goto L_20C7B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BA75) = 1;
            L_20C7B30:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.units == 0) {
                x0 = this.units;
                goto L_20C7BCC;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20C7B64:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C7BA8;
            }
            if (this == 0) {
                x0 = t2;
                goto L_20C7BC4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(this);
            if (t3 != 2) {
                x0 = t3;
                goto L_20C7B64;
            }
            if (this.leaderPerson == 0) {
                x0 = this.leaderPerson;
                goto L_20C7BC8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetComponentsPowered(this.leaderPerson, 1);
            goto L_20C7B64;
            L_20C7BA8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20C7BB4:
            return;
            L_20C7BC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C7BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C7BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C7BE0;
            L_20C7BE0:
            if (x1 != 1) {
                x19 = x0;
                goto L_20C7C1C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20C7BB4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20C7C1C:
            x20 = 0;
            goto L_20C7C28;
            L_20C7C28:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20C7C48;
            _Unwind_Resume(x19);
            L_20C7C48:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C7C54 Offset: 0x20C7C54
        private void Update()
        {
            if ((*(0x3B0BA76) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C7C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BA76) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C7C98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C7CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C7CAC:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C7DA8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C7CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C7CD0:
            if (*(0x3B07B16) != 0) goto L_20C7CF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C7CF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C7D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C7D04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C7DB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20C7DB8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20C7DB8;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1E) == 0) goto L_20C7DA8;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            if ((t1 & 1) != 0) goto L_20C7D3C;
            if (this.DynamicFactionAttitudes == 0) goto L_20C7D8C;
            L_20C7D3C:
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextRecentAttacksChkTime) goto L_20C7D8C;
            Pixelfactor.IP.Engine.Factions.Faction.UpdateRecentDamageReceived(this);
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            if ((t3 & 1) != 0) goto L_20C7D6C;
            Pixelfactor.IP.Engine.Factions.Faction.UpdateHostilities(this);
            L_20C7D6C:
            t4 = UnityEngine.Time.get_time();
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(x0);
            if (t5 == 0) {
                x0 = t5;
                goto L_20C7DB8;
            }
            this.nextRecentAttacksChkTime = (t4 + MEM32(t5 + 0x34));
            L_20C7D8C:
            if (this.IntelProcessor == 0) {
                x0 = this.IntelProcessor;
                goto L_20C7DB8;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.Update(this.IntelProcessor); // tail call
            return;
            L_20C7DA8:
            return;
            L_20C7DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C8438 Offset: 0x20C8438
        private void UpdateHostilities()
        {
            if ((*(0x3B0BA77) & 1) != 0) {
                x19 = this;
                goto L_20C84B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Made peace with {1} because hostility end time is reached. Current opinion: {2}" /* string literal */);
            *(0x3B0BA77) = 1;
            L_20C84B4:
            if (this.relations == 0) {
                x0 = this.relations;
                goto L_20C86A0;
            }
            if (MEM32(this.relations + 0x18) == 0) goto L_20C868C;
            this.hostilityTimeoutCheckIndex = ((this.hostilityTimeoutCheckIndex + 1) >= MEM32(this.relations + 0x18) ? 0 : (this.hostilityTimeoutCheckIndex + 1));
            t1 = System.Collections.Generic.List<object>.get_Item(this.relations, ((this.hostilityTimeoutCheckIndex + 1) >= MEM32(this.relations + 0x18) ? 0 : (this.hostilityTimeoutCheckIndex + 1)));
            if (t1 == 0) {
                x0 = t1;
                goto L_20C86A0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(t1 + 0x28);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C850C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(t1 + 0x28);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C850C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20C868C;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAttitude.get_IsHostile(x20);
            if ((t3 & 1) == 0) goto L_20C868C;
            if (MEM8(x20 + 0x21) != 0) goto L_20C868C;
            if (this.engine == 0) {
                x0 = t3;
                goto L_20C86A0;
            }
            if (MEM64(this.engine + 0x600) <= MEM64(x20 + 0x10)) goto L_20C868C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20C8564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.factionAi;
            L_20C8564:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_20C868C;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C86A0;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestEnforcePeace(this.factionAi, x20);
            if ((t5 & 1) == 0) goto L_20C868C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C85A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C85A4:
            t6 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t6 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C8628;
            }
            local_c = MEM32(x20 + 0x1C);
            il2cpp_helper_0xB0EA88(typeof(float));
            t7 = System.String.Format("{0}: Made peace with {1} because hostility end time is reached. Current opinion: {2}" /* string literal */, this, MEM64(x20 + 0x28), x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t7;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C8614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t7;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C8614:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            L_20C8628:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C8638;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C8638:
            if (*(0x3B067FB) != 0) goto L_20C8658;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C8658:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20C866C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20C866C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C86A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20C86A0;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1B0) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1B0) + 1);
            L_20C868C:
            return;
            L_20C86A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C7DBC Offset: 0x20C7DBC
        private void UpdateRecentDamageReceived()
        {
            if ((*(0x3B0BA78) & 1) != 0) {
                x19 = this;
                goto L_20C7ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, FactionRecentDamage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, FactionRecentDamage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, FactionRecentDamage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, FactionRecentDamage>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: I've had damage from {1}. My new opinion of him: {2}" /* string literal */);
            *(0x3B0BA78) = 1;
            L_20C7ECC:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            local_28 = 0;
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C8434;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.get_Count(this.recentDamageReceived);
            if (t1 == 0) goto L_20C8410;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.Faction) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.Faction);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_20C7F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.Faction);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_20C7F14:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20C8434;
            }
            System.Collections.Generic.Queue<int>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C8434;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.GetEnumerator(this.recentDamageReceived);
            local_30 = local_0;
            local_38 = local_8;
            local_50 = local_20;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<int, FactionRecentDamage>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.Queue<int>.Dequeue()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>.TryGetValue()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.Queue<int>.Enqueue()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C7F9C:
            t3 = System.Collections.Generic.Dictionary.Enumerator<int, object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C7FE0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x20 = 0x3b0b000;
                goto L_20C7FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x20 = 0x3b0b000;
            L_20C7FC4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20C7FF0;
            }
            System.Collections.Generic.Queue<int>.Enqueue(MEM64(MEM64(x0 + 0xB8)), x20);
            goto L_20C7F9C;
            L_20C7FE0:
            System.Collections.Generic.Dictionary.Enumerator<int, object>.Dispose((sp + 0x30));
            goto L_20C83E4;
            L_20C7FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C8000;
            L_20C8000:
            if (x1 != 1) {
                x26 = x0;
                goto L_20C8034;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.Dictionary.Enumerator<int, object>.Dispose((sp + 0x30));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_20C803C;
            }
            x0 = MEM64(x22);
            goto L_20C806C;
            L_20C8034:
            x20 = 0;
            goto L_20C8048;
            L_20C803C:
            il2cpp_helper_0xAF5570(x20);
            x26 = x0;
            L_20C8048:
            System.Collections.Generic.Dictionary.Enumerator<int, object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_20C8060;
            _Unwind_Resume(x26);
            L_20C8060:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
            L_20C806C:
            if (MEM32(x0 + 0xE0) != 0) goto L_20C807C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_20C807C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20C8434;
            }
            t6 = System.Collections.Generic.Queue<int>.Dequeue(MEM64(MEM64(x0 + 0xB8)));
            if (this.recentDamageReceived == 0) {
                x0 = t6;
                goto L_20C8434;
            }
            t7 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.recentDamageReceived, t6, (sp + 0x28));
            if ((t7 & 1) == 0) goto L_20C83E4;
            if (0 == 0) {
                x0 = t7;
                goto L_20C8434;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t6;
                x21 = *(0x20);
                goto L_20C80D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t6;
            x21 = *(0x20);
            L_20C80D0:
            t8 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t8 & 1) != 0) goto L_20C83E4;
            if (0 == 0) {
                x0 = t8;
                goto L_20C8434;
            }
            if (*(0x20) == 0) {
                x0 = *(0x20);
                goto L_20C8434;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(*(0x20));
            if ((t9 & 1) == 0) goto L_20C83E4;
            if (0 == 0) {
                x0 = t9;
                goto L_20C8434;
            }
            if (*(0x14) <= 0) goto L_20C83E4;
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this, *(0x20));
            if (0 == 0) {
                x0 = t10;
                goto L_20C8434;
            }
            if (*(0x14) <= *(0x10)) goto L_20C81B4;
            t11 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(t10);
            if (t11 == 0) {
                x0 = t11;
                goto L_20C8434;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_20C8434;
            }
            Pixelfactor.IP.Engine.Factions.FactionRecentDamage.set_RecentDamageReceived(0, 0);
            t12 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            if ((t12 & 1) != 0) {
                x0 = t12;
                goto L_20C821C;
            }
            if (0 == 0) {
                x0 = t12;
                goto L_20C8434;
            }
            t13 = Pixelfactor.IP.Engine.Factions.Faction.SetHostileIfRecentAttackThresholdBreach(this, *(0x20), x2);
            if (0 == 0) {
                x0 = t13;
                goto L_20C8434;
            }
            t14 = Pixelfactor.IP.Engine.Factions.Faction.get_FactionSettings(t13);
            if (t14 == 0) {
                x0 = t14;
                goto L_20C8434;
            }
            if (0 == 0) {
                x0 = t14;
                goto L_20C8434;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(this, *(0x20), x2);
            goto L_20C821C;
            L_20C81B4:
            t15 = UnityEngine.Time.get_time();
            if (0 == 0) goto L_20C8434;
            t16 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(x0);
            if (t16 == 0) {
                x0 = t16;
                goto L_20C8434;
            }
            if ((t15 - *(0x18)) <= MEM32(t16 + 0x38)) {
                x0 = t16;
                goto L_20C821C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.DissipateRecentDamageReceived(t16, 0);
            if (0 == 0) goto L_20C8434;
            if (*(0x14) > 0) goto L_20C821C;
            if (this.recentDamageReceived == 0) {
                x0 = this.recentDamageReceived;
                goto L_20C8434;
            }
            t17 = System.Collections.Generic.Dictionary<int, object>.Remove(this.recentDamageReceived, x20);
            x0 = t17;
            L_20C821C:
            if (0 == 0) goto L_20C8434;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f8 = *(0x14);
                goto L_20C8238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f8 = *(0x14);
            L_20C8238:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20C8258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20C8258:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_20C826C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_20C826C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C8434;
            }
            t18 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t18 == 0) {
                x0 = t18;
                goto L_20C8434;
            }
            if (MEM64(t18 + 0x2D0) == 0) {
                x0 = t18;
                goto L_20C8434;
            }
            if (MEM64(MEM64(t18 + 0x2D0) + 0x28) == 0) {
                x0 = t18;
                goto L_20C8434;
            }
            if (f8 <= MEM32(MEM64(MEM64(t18 + 0x2D0) + 0x28) + 0x30)) {
                x0 = t18;
                goto L_20C8320;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20C82B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20C82B4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20C82D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20C82D0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_20C82E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_20C82E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C8434;
            }
            t19 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t19 == 0) {
                x0 = t19;
                goto L_20C8434;
            }
            if (MEM64(t19 + 0x2D0) == 0) {
                x0 = t19;
                goto L_20C8434;
            }
            if (MEM64(MEM64(t19 + 0x2D0) + 0x28) == 0) {
                x0 = t19;
                goto L_20C8434;
            }
            if (x20 == 0) {
                x0 = t19;
                goto L_20C8434;
            }
            Pixelfactor.IP.Engine.Factions.FactionRecentDamage.set_RecentDamageReceived(x20, 0);
            L_20C8320:
            if (0 == 0) goto L_20C8434;
            *(0x10) = *(0x14);
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20C8340;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20C8340:
            t20 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t20 & 1) == 0) goto L_20C83E4;
            if (0 == 0) {
                x0 = t20;
                goto L_20C8434;
            }
            if (*(0x20) == 0) {
                x0 = t20;
                x1 = *(0x20);
                goto L_20C8434;
            }
            t21 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, *(0x20));
            if (t21 == 0) {
                x20 = this.Name;
                x21 = MEM64(*(0x20) + 0x1C0);
                goto L_20C8378;
            }
            f0 = MEM32(t21 + 0x1C);
            x20 = this.Name;
            x21 = MEM64(*(0x20) + 0x1C0);
            goto L_20C837C;
            L_20C8378:
            f0 = 0;
            L_20C837C:
            local_0 = f0;
            il2cpp_helper_0xB0EA88(typeof(float));
            t22 = System.String.Format("{0}: I've had damage from {1}. My new opinion of him: {2}" /* string literal */, x20, x21, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t22;
                goto L_20C83D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t22;
            L_20C83D0:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_20C83E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20C83F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20C83F8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20C8434;
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x20) > 0) goto L_20C806C;
            L_20C8410:
            return;
            L_20C8434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C8B50 Offset: 0x20C8B50
        public void UpdateGeneratedName()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_20C8B74;
            }
            if (MEM64(this.engine + 0x398) == 0) {
                x0 = MEM64(this.engine + 0x398);
                x1 = this;
                goto L_20C8B74;
            }
            Pixelfactor.IP.Engine.Factions.FactionNames.SetNameAndShortNameFromGeneratedValues(MEM64(this.engine + 0x398), this); // tail call
            return;
            L_20C8B74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C8B04 Offset: 0x20C8B04
        private void DissipateRecentDamageReceived(FactionRecentDamage recentDamage)
        {
            if (recentDamage == 0) {
                x0 = this;
                x1 = recentDamage;
                goto L_20C8B4C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C8B4C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20C8B4C;
            }
            Pixelfactor.IP.Engine.Factions.FactionRecentDamage.set_RecentDamageReceived(recentDamage, 0); // tail call
            return;
            L_20C8B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C4AF8 Offset: 0x20C4AF8
        private FactionAttitude CreateNewAttitude(Faction faction)
        {
            if ((*(0x3B0BA79) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = this;
                x20 = faction;
                goto L_20C4BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAttitude));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction \"{0}\" - attempting to create attitude with uninitialised faction: \"{1}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction \"{0}\" - already has attitude with faction {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction \"{0}\" cannot set attitude with itself" /* string literal */);
            *(0x3B0BA79) = 1;
            L_20C4BA8:
            if (faction == 0) goto L_20C4F20;
            if (this.relationMap == 0) {
                x0 = this.relationMap;
                goto L_20C4F20;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.relationMap, MEM32(faction + 0x1F4));
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot(typeof(object[]));
                goto L_20C4C7C;
            }
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_20C4F20;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_20C4F24;
            if (MEM32(x0 + 0x18) == 0) goto L_20C4F30;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            il2cpp_helper_0xB0EA84(faction);
            if (x0 == 0) goto L_20C4F24;
            if (MEM32(x0 + 0x18) <= 1) goto L_20C4F30;
            MEM64(x0 + 0x28) = faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), faction);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = x0;
                x22 = &slot("Faction \"{0}\" - already has attitude with faction {1}" /* string literal */);
                goto L_20C4C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = x0;
            x22 = &slot("Faction \"{0}\" - already has attitude with faction {1}" /* string literal */);
            L_20C4C64:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x22), x21);
            goto L_20C4DAC;
            L_20C4C7C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x198);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C4C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x198);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C4C98:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_20C4D48;
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) goto L_20C4F20;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_20C4F24;
            if (MEM32(x0 + 0x18) == 0) goto L_20C4F30;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            il2cpp_helper_0xB0EA84(faction);
            if (x0 == 0) goto L_20C4F24;
            if (MEM32(x0 + 0x18) <= 1) goto L_20C4F30;
            MEM64(x0 + 0x28) = faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), faction);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = x0;
                x24 = &slot("Faction \"{0}\" - attempting to create attitude with uninitialised faction: \"{1}\"" /* string literal */);
                goto L_20C4D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = x0;
            x24 = &slot("Faction \"{0}\" - attempting to create attitude with uninitialised faction: \"{1}\"" /* string literal */);
            L_20C4D34:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x24), x21);
            L_20C4D48:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C4D58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C4D58:
            t3 = UnityEngine.Object.op_Equality(faction, this);
            if ((t3 & 1) == 0) goto L_20C4DC8;
            t4 = System.String.Format("Faction \"{0}\" cannot set attitude with itself" /* string literal */, this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_20C4D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_20C4D9C:
            UnityEngine.Debug.LogError(x20, this);
            L_20C4DAC:
            x21 = 0;
            L_20C4DB0:
            return x21;
            L_20C4DC8:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionAttitude));
            if (x0 == 0) goto L_20C4F20;
            Pixelfactor.IP.Engine.Factions.FactionAttitude.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C4E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C4E00:
            if (*(0x3B067FB) != 0) goto L_20C4E20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C4E20:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20C4E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20C4E34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C4F20;
            MEM64(x21 + 0x28) = x20;
            MEM64((x21 + 0x28) + 0x8) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x20);
            if (this.relationMap == 0) {
                x0 = this.relationMap;
                goto L_20C4F20;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.relationMap, MEM32(x20 + 0x1F4), x21);
            if (this.relations == 0) {
                x0 = this.relations;
                goto L_20C4F20;
            }
            MEM32(this.relations + 0x1C) = (MEM32(this.relations + 0x1C) + 1);
            if (MEM64(this.relations + 0x10) == 0) {
                x0 = this.relations;
                goto L_20C4F20;
            }
            if (MEM64(this.relations + 0x18) >= MEM32(MEM64(this.relations + 0x10) + 0x18)) {
                x0 = this.relations;
                x9 = methodof(System.Collections.Generic.List<FactionAttitude>.Add());
                goto L_20C4ED0;
            }
            MEM32(this.relations + 0x18) = (MEM64(this.relations + 0x18) + 1);
            MEM64((MEM64(this.relations + 0x10) + MEM64(this.relations + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.relations + 0x10) + MEM64(this.relations + 0x18)) + 0x20), x21);
            goto L_20C4EE4;
            L_20C4ED0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_20C4EE4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.factionAi;
                goto L_20C4EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.factionAi;
            L_20C4EF8:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_20C4DB0;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C4F20;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnNewAttitudeWithFaction(this.factionAi, x20, x2);
            goto L_20C4DB0;
            L_20C4F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C4F24:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_20C4F30:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20C8C64 Offset: 0x20C8C64
        private float GetRecentAttacksThreshold(float opinion)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C8CC0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20C8CC0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_20C8CC0;
            }
            return t3;
            L_20C8CC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C870C Offset: 0x20C870C
        private bool SetHostileIfRecentAttackThresholdBreach(Faction damageInflictorFaction, float damageReceived)
        {
            if ((*(0x3B0BA7A) & 1) != 0) {
                f8 = f0;
                x1 = damageInflictorFaction;
                x19 = this;
                x2 = damageReceived;
                x20 = damageInflictorFaction;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C87B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(double));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Damage threshold reached. Damage: {1} from {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: extending hostilities with ({1}) to {2} seconds." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Inspecting recent attacks.. Damage Received: {1}." /* string literal */);
            *(0x3B0BA7A) = 1;
            f8 = f0;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C87B8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C87C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C87C8:
            t1 = UnityEngine.Object.op_Equality(damageInflictorFaction, this);
            if ((t1 & 1) != 0) goto L_20C8AA8;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C87F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C87F4:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) {
                x24 = &slot(typeof(float));
                goto L_20C8864;
            }
            local_8 = f8;
            il2cpp_helper_0xB0EA88(typeof(float));
            t3 = System.String.Format("{0}: Inspecting recent attacks.. Damage Received: {1}." /* string literal */, this, x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                x24 = &slot(typeof(float));
                goto L_20C8850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            x24 = &slot(typeof(float));
            L_20C8850:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 2);
            L_20C8864:
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, damageInflictorFaction);
            if (t4 == 0) {
                x0 = t4;
                goto L_20C8AA4;
            }
            if (MEM8(t4 + 0x20) == 0) {
                x21 = t4;
                goto L_20C88A0;
            }
            L_20C8880:
            x0 = 0;
            L_20C8884:
            return x0;
            L_20C88A0:
            t5 = Pixelfactor.IP.Engine.Factions.FactionAttitude.get_IsHostile(x21);
            if ((t5 & 1) != 0) goto L_20C89E8;
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetRecentAttacksThreshold(this, x1);
            if (t6 >= 0) goto L_20C89E8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20C88D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.factionAi;
            L_20C88D8:
            t7 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t7 & 1) != 0) goto L_20C88F4;
            if (this.factionAi == 0) {
                x0 = t7;
                goto L_20C8AA4;
            }
            L_20C88F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C8904;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C8904:
            t8 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t8 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController));
                goto L_20C8978;
            }
            local_8 = f8;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t9 = System.String.Format("{0}: Damage threshold reached. Damage: {1} from {2}" /* string literal */, this, x0, damageInflictorFaction);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t9;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController));
                goto L_20C8964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t9;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController));
            L_20C8964:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 1);
            L_20C8978:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20C8AA4;
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ctor(x0);
            t10 = Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.CreateWarDeclaration(x0, this, damageInflictorFaction, 0x64);
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ApplyWarDeclaration(x0, t10);
            if (this.people == 0) goto L_20C8AA4;
            if (MEM32(this.people + 0x20) < 1) goto L_20C89E0;
            Pixelfactor.IP.Engine.Factions.Faction.GenerateNotificationsForWar(this, damageInflictorFaction, t10);
            L_20C89E0:
            x0 = 1;
            goto L_20C8884;
            L_20C89E8:
            t11 = Pixelfactor.IP.Engine.Factions.FactionAttitude.get_IsHostile(x21);
            if ((t11 & 1) == 0) goto L_20C8880;
            Pixelfactor.IP.Engine.Factions.Faction.UpdateHostilityCoolDownTime(this, x21, x2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20C8A18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20C8A18:
            t12 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t12 & 1) == 0) goto L_20C8880;
            if (this.engine == 0) {
                x0 = t12;
                goto L_20C8AA4;
            }
            local_8 = (MEM64(x21 + 0x10) - MEM64(this.engine + 0x600));
            il2cpp_helper_0xB0EA88(typeof(double));
            t13 = System.String.Format("{0}: extending hostilities with ({1}) to {2} seconds." /* string literal */, this, damageInflictorFaction, x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t13;
                goto L_20C8A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t13;
            L_20C8A8C:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            goto L_20C8880;
            L_20C8AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C8AA8:
            il2cpp_helper_0xB0E95C("{0}: Trying to examine attacks from same faction: " /* string literal */);
            t14 = System.String.Format(x0, this);
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.ArgumentException.ctor(x0, t14);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.Faction.SetHostileIfRecentAttackThresholdBreach()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20C8CCC Offset: 0x20C8CCC
        private void GenerateNotificationsForWar(Faction damageInflictorFaction, FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BA7B) & 1) != 0) {
                x0 = this;
                x1 = damageInflictorFaction;
                x19 = warDeclaration;
                x2 = warDeclaration;
                x20 = this;
                x21 = damageInflictorFaction;
                goto L_20C8D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA7B) = 1;
            L_20C8D10:
            if (damageInflictorFaction == 0) goto L_20C8E04;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(damageInflictorFaction);
            if ((t1 & 1) == 0) goto L_20C8D38;
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.GenerateAndSendForWarDeclaredOnPlayer(warDeclaration); // tail call
            return;
            L_20C8D38:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C8D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C8D50:
            if (*(0x3B067FB) != 0) goto L_20C8D70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C8D70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20C8D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20C8D84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C8E04;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                goto L_20C8DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            L_20C8DB8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20C8DF4;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.ShouldShowPlayerNotificationForNpcWar(this, warDeclaration);
            if ((t4 & 1) == 0) goto L_20C8DF4;
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.GenerateAndSendForWarDeclaredBetweenNpcs(warDeclaration); // tail call
            return;
            L_20C8DF4:
            return;
            L_20C8E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C8E08 Offset: 0x20C8E08
        private bool ShouldShowPlayerNotificationForNpcWar(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BA7C) & 1) != 0) {
                x0 = this;
                x1 = warDeclaration;
                x19 = warDeclaration;
                x20 = this;
                goto L_20C8E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting NPC faction (defender) {0} to have AI Settings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Expecting NPC faction (aggressor) {0} to have AI Settings" /* string literal */);
            *(0x3B0BA7C) = 1;
            L_20C8E6C:
            if (warDeclaration == 0) goto L_20C90A8;
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                goto L_20C90A8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(warDeclaration + 0x18));
            if ((t1 & 1) != 0) goto L_20C8F70;
            if (MEM64(warDeclaration + 0x20) == 0) {
                x0 = MEM64(warDeclaration + 0x20);
                goto L_20C90A8;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(warDeclaration + 0x20));
            if ((t2 & 1) != 0) goto L_20C8F70;
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = t2;
                goto L_20C90A8;
            }
            if ((MEM32(MEM64(warDeclaration + 0x18) + 0x1B4) & 0xffffbfff) == 0) goto L_20C8F70;
            if (MEM64(warDeclaration + 0x20) == 0) {
                x0 = t2;
                goto L_20C90A8;
            }
            if ((MEM32(MEM64(warDeclaration + 0x20) + 0x1B4) & 0xffffbfff) == 0) goto L_20C8F70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(warDeclaration + 0x18) + 0x110);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C8ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(warDeclaration + 0x18) + 0x110);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C8ED4:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_20C8F00;
            }
            x1 = MEM64(warDeclaration + 0x18);
            x22 = &slot(typeof(UnityEngine.Debug));
            x8 = &slot("Expecting NPC faction (aggressor) {0} to have AI Settings" /* string literal */);
            goto L_20C8F3C;
            L_20C8F00:
            if (MEM64(warDeclaration + 0x20) == 0) goto L_20C90A8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(warDeclaration + 0x20) + 0x110);
                goto L_20C8F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(warDeclaration + 0x20) + 0x110);
            L_20C8F1C:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20C8F84;
            }
            x1 = MEM64(warDeclaration + 0x20);
            x8 = &slot("Expecting NPC faction (defender) {0} to have AI Settings" /* string literal */);
            L_20C8F3C:
            t5 = System.String.Format(MEM64(x8), x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t5;
                goto L_20C8F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t5;
            L_20C8F60:
            UnityEngine.Debug.LogError(x19, this);
            L_20C8F70:
            return 0;
            L_20C8F84:
            if (MEM64(x19 + 0x18) == 0) goto L_20C90A8;
            if (MEM64(MEM64(x19 + 0x18) + 0x110) == 0) goto L_20C90A8;
            if (MEM8(MEM64(MEM64(x19 + 0x18) + 0x110) + 0x4C) != 0) goto L_20C8F70;
            if (MEM64(x19 + 0x20) == 0) goto L_20C90A8;
            if (MEM64(MEM64(x19 + 0x20) + 0x110) == 0) goto L_20C90A8;
            if (MEM8(MEM64(MEM64(x19 + 0x20) + 0x110) + 0x4C) != 0) goto L_20C8F70;
            if (MEM32(MEM64(x19 + 0x18) + 0x1B4) == 0x40) goto L_20C8F70;
            if (MEM32(MEM64(x19 + 0x20) + 0x1B4) == 0x40) goto L_20C8F70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C8FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C8FE4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20C9004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20C9004:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C9018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C9018:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C90A8;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_20C90A8;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(t6, MEM64(x19 + 0x18));
            if ((t7 & 1) == 0) goto L_20C8F70;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20C904C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20C904C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20C9068;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20C9068:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C907C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C907C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C90A8;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_20C90A8;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(t8, MEM64(x19 + 0x20)); // tail call
            L_20C90A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2D80 Offset: 0x20C2D80
        public void UpdateHostilityCoolDownTime(FactionAttitude attitude, float currentOpinion)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetHostilityCoolDownTime(this, attitude);
            if (this.engine == 0) goto L_20C2DBC;
            if (attitude == 0) goto L_20C2DBC;
            MEM64(attitude + 0x10) = (MEM64(this.engine + 0x600) + ((int)(t1)));
            return;
            L_20C2DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C49F8 Offset: 0x20C49F8
        public List<Unit> GetUnitsByType(UnitType unitType)
        {
            if ((*(0x3B0BA7D) & 1) != 0) {
                x1 = unitType;
                x19 = unitType;
                x20 = this;
                goto L_20C4A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>.TryGetValue()));
            *(0x3B0BA7D) = 1;
            L_20C4A2C:
            local_8 = 0;
            if (this.unitsByType == 0) {
                x0 = this.unitsByType;
                goto L_20C4A6C;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, unitType, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_20C4A6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C59F8 Offset: 0x20C59F8
        public int GetCountOfUnitType(UnitType unitType)
        {
            if ((*(0x3B0BA7E) & 1) != 0) {
                x19 = unitType;
                x20 = this;
                goto L_20C5A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            *(0x3B0BA7E) = 1;
            L_20C5A28:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this, unitType);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C5A3C;
            }
            x0 = MEM32(t1 + 0x18);
            L_20C5A3C:
            return x0;
        }

        // RVA: 0x20C6AB8 Offset: 0x20C6AB8
        public FactionSettings get_FactionSettings()
        {
            if ((*(0x3B0BA7F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C6AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BA7F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C6AE8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20C6AF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20C6AF8:
            if (*(0x3B07B16) != 0) goto L_20C6B18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C6B18:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20C6B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20C6B2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C6B50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20C6B50;
            return MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0);
            L_20C6B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2140 Offset: 0x20C2140
        public FactionRecentDamageSettings get_RecentDamageSettings()
        {
            if ((*(0x3B0BA80) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C2170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BA80) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C2170:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20C2180;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20C2180:
            if (*(0x3B067FB) != 0) goto L_20C21A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C21A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20C21B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20C21B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20C21E4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20C21E4;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_20C21E4;
            }
            return MEM64(MEM64(t1 + 0x2D0) + 0x28);
            L_20C21E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C90AC Offset: 0x20C90AC
        public void HandleCargoStolen(Faction thievingFaction, Unit theivingUnit, int cargoValue)
        {
            if ((*(0x3B0BA81) & 1) != 0) {
                x1 = thievingFaction;
                x19 = this;
                x2 = theivingUnit;
                x20 = theivingUnit;
                x21 = thievingFaction;
                x22 = cargoValue;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = cargoValue;
                goto L_20C9118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cargo stolen by {1} Unit: {2}. Applying damage..." /* string literal */);
            *(0x3B0BA81) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20C9118:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = this.factionAi;
                goto L_20C912C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = this.factionAi;
            L_20C912C:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_20C9158;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C9304;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.HandleCargoStolen(this.factionAi, thievingFaction, theivingUnit, cargoValue);
            L_20C9158:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20C9168;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20C9168:
            t2 = UnityEngine.Object.op_Inequality(thievingFaction, 0);
            if ((t2 & 1) == 0) goto L_20C925C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C9194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C9194:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C91EC;
            }
            t4 = System.String.Format("{0}: Cargo stolen by {1} Unit: {2}. Applying damage..." /* string literal */, this, thievingFaction, theivingUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_20C91D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_20C91D8:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 2);
            L_20C91EC:
            if (theivingUnit == 0) goto L_20C9304;
            if (MEM8(theivingUnit + 0xB1) == 0) goto L_20C925C;
            t5 = UnityEngine.Component.get_transform(theivingUnit);
            if (t5 == 0) {
                x0 = t5;
                goto L_20C9304;
            }
            UnityEngine.Transform.get_position(t5);
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetPilotNearbyToPosition(this, x1, x2);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t6;
                goto L_20C9238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t6;
            L_20C9238:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t7 & 1) == 0) goto L_20C925C;
            t8 = Pixelfactor.IP.Engine.PersonExtensions.IsInCombat(x19);
            if ((t8 & 1) == 0) goto L_20C9270;
            L_20C925C:
            return;
            L_20C9270:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C9288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C9288:
            if (*(0x3B067FB) != 0) goto L_20C92A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C92A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C92BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C92BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C9304;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_20C9304;
            if (x19 == 0) goto L_20C9304;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xB8), 0, 0, 0); // tail call
            return;
            L_20C9304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C9568 Offset: 0x20C9568
        private Person GetPilotNearbyToPosition(Vector3 position, float radius = 500)
        {
            if ((*(0x3B0BA82) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x1 = position;
                x19 = this;
                x2 = radius;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C95E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA82) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C95E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C9600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C9600:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_20C961C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_20C961C:
            if (*(0x3B07B16) != 0) goto L_20C963C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C963C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20C9650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20C9650:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C97D8;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC));
            t2 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t1, 0, x3);
            if (t2 < 1) goto L_20C97A4;
            x20 = t2;
            x24 = 0;
            x25 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_20C96A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20C96BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20C96BC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20C97D8;
            if (x24 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_20C97DC;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x24) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x24) + 0x20);
                goto L_20C97D8;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x24) + 0x20));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t3;
                goto L_20C9700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t3;
            L_20C9700:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_20C9798;
            if (x21 == 0) {
                x0 = t4;
                goto L_20C97D8;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                goto L_20C972C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0xA8);
            L_20C972C:
            t5 = UnityEngine.Object.op_Equality(x22, this);
            if ((t5 & 1) == 0) goto L_20C9798;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_20C97D8;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(MEM64(x21 + 0x88));
            if ((t6 & 1) != 0) goto L_20C9798;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_20C97D8;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsCloaked(MEM64(x21 + 0x88));
            if ((t7 & 1) != 0) goto L_20C9798;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = t7;
                goto L_20C97D8;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21 + 0x88) + 0x140);
                goto L_20C9784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(MEM64(x21 + 0x88) + 0x140);
            L_20C9784:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_20C97C8;
            }
            L_20C9798:
            if (x20 != (x24 + 1)) {
                x24 = (x24 + 1);
                goto L_20C96A8;
            }
            L_20C97A4:
            x0 = 0;
            L_20C97A8:
            return x0;
            L_20C97C8:
            if (MEM64(x21 + 0x88) == 0) goto L_20C97D8;
            x0 = MEM64(MEM64(x21 + 0x88) + 0x140);
            goto L_20C97A8;
            L_20C97D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C97DC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20C3A98 Offset: 0x20C3A98
        public bool get_IsValidInGame()
        {
            if ((*(0x3B0BA83) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C3ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA83) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C3ACC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.engine;
                goto L_20C3AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.engine;
            L_20C3AE0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x20C97E0 Offset: 0x20C97E0
        public void OnUnitScanned(Unit scannedUnit, Unit scanningShip)
        {
            if ((*(0x3B0BA84) & 1) != 0) {
                x1 = scannedUnit;
                x19 = scanningShip;
                x2 = scanningShip;
                x20 = scannedUnit;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20C9820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA84) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20C9820:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.factionAi;
                goto L_20C9834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.factionAi;
            L_20C9834:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20C9868;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20C9878;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnUnitScanned(this.factionAi, scannedUnit, scanningShip); // tail call
            return;
            L_20C9868:
            return;
            L_20C9878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C9A60 Offset: 0x20C9A60
        public void AutoNameGameObject()
        {
            if ((*(0x3B0BA85) & 1) != 0) {
                x19 = this;
                x20 = &slot("Faction_{0}_" /* string literal */);
                x21 = &slot(typeof(int));
                x22 = &slot("Unnamed" /* string literal */);
                x23 = &slot(typevar(Pixelfactor.IP.Common.Factions.FactionType));
                x24 = &slot(typeof(System.Type));
                goto L_20C9B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.Factions.FactionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Faction_{0}_" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("_" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("_Player" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unnamed" /* string literal */);
            *(0x3B0BA85) = 1;
            x20 = &slot("Faction_{0}_" /* string literal */);
            x21 = &slot(typeof(int));
            x22 = &slot("Unnamed" /* string literal */);
            x23 = &slot(typevar(Pixelfactor.IP.Common.Factions.FactionType));
            x24 = &slot(typeof(System.Type));
            L_20C9B30:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(this);
            t3 = System.String.IsNullOrWhiteSpace(t2);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t1;
                x21 = ((t3 & 1) != 0 ? MEM64(x22) : t2);
                x22 = MEM64(x23);
                x25 = &slot(typeof(System.Enum));
                x26 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionType));
                goto L_20C9BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t1;
            x21 = ((t3 & 1) != 0 ? MEM64(x22) : t2);
            x22 = MEM64(x23);
            x25 = &slot(typeof(System.Enum));
            x26 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            L_20C9BA4:
            t4 = System.Type.GetTypeFromHandle(x22);
            local_8 = this.FactionType;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t4;
                x23 = x0;
                x24 = &slot(typeof(UnityEngine.Object));
                x27 = &slot("_" /* string literal */);
                goto L_20C9BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t4;
            x23 = x0;
            x24 = &slot(typeof(UnityEngine.Object));
            x27 = &slot("_" /* string literal */);
            L_20C9BF0:
            t5 = System.Enum.GetName(x22, x23);
            t6 = System.String.Concat(x21, MEM64(x27), t5);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t6;
                x22 = this.engine;
                goto L_20C9C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t6;
            x22 = this.engine;
            L_20C9C30:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_20C9C6C;
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            if ((t8 & 1) == 0) goto L_20C9C6C;
            t9 = System.String.Concat(x21, "_Player" /* string literal */);
            x21 = t9;
            L_20C9C6C:
            t10 = UnityEngine.Component.get_gameObject(this);
            t11 = System.String.Concat(x20, x21);
            if (t10 == 0) {
                x0 = t11;
                goto L_20C9CBC;
            }
            UnityEngine.Object.set_name(t10, t11);
            return;
            L_20C9CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C9D34 Offset: 0x20C9D34
        public void DiscoverAllFactions()
        {
            if ((*(0x3B0BA86) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20C9DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA86) = 1;
            L_20C9DA4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) goto L_20C9E80;
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(this.engine + 0x458));
            if (this.engine == 0) goto L_20C9E80;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_20C9E80;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C9E04:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20C9E5C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20C9E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20C9E28:
            t3 = UnityEngine.Object.op_Inequality(x20, this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20C9E04;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this, x20);
            if (x20 == 0) {
                x0 = t4;
                goto L_20C9E7C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x20, this);
            x0 = t5;
            goto L_20C9E04;
            L_20C9E5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20C9E68:
            return;
            L_20C9E7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20C9E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20C9E98;
            L_20C9E98:
            if (x1 != 1) {
                x19 = x0;
                goto L_20C9ECC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_20C9E68;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20C9ECC:
            x20 = 0;
            goto L_20C9ED8;
            L_20C9ED8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20C9EF0;
            _Unwind_Resume(x19);
            L_20C9EF0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C9EFC Offset: 0x20C9EFC
        public List<FactionTransaction> get_RecentTransactions()
        {
            return this.recentTransactions;
        }

        // RVA: 0x20C9F04 Offset: 0x20C9F04
        public void set_RecentTransactions(List<FactionTransaction> value)
        {
            this.recentTransactions = value;
            IL2CPP_WRITE_BARRIER((this + 0x120), value); // tail call
            return;
        }

        // RVA: 0x20C71F8 Offset: 0x20C71F8
        public void ApplyTransaction(int creditsValue, FactionTransactionType transactionType, Faction otherFaction, Unit location, CargoClass relatedCargoClass, UnitClass relatedUnitClass, FactionTransactionTaxType taxType = 0, Nullable<int> relatedCount, ICreditsSource creditsSource)
        {
            if ((*(0x3B0BA87) & 1) != 0) {
                x0 = this;
                x1 = creditsValue;
                x19 = this;
                x2 = transactionType;
                x20 = location;
                x21 = transactionType;
                x22 = creditsValue;
                x23 = taxType;
                x24 = relatedUnitClass;
                x25 = relatedCargoClass;
                x26 = otherFaction;
                x3 = otherFaction;
                x4 = location;
                x5 = relatedCargoClass;
                x6 = relatedUnitClass;
                x7 = taxType;
                goto L_20C7290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionTransaction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.ICreditsSource));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTransaction>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTransaction>.RemoveRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTransaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA87) = 1;
            L_20C7290:
            if (creditsValue == 0) goto L_20C75AC;
            if ((x27 == 0 ? this : x27) == 0) goto L_20C75C8;
            if (MEM16(MEM64((x27 == 0 ? this : x27)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Core.ICreditsSource);
                x27 = (x27 == 0 ? this : x27);
                x28 = &slot(typeof(Pixelfactor.IP.Engine.Core.ICreditsSource));
                goto L_20C72D8;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Core.ICreditsSource);
            x10 = (MEM64(MEM64((x27 == 0 ? this : x27)) + 0xB0) + 8);
            x27 = (x27 == 0 ? this : x27);
            x28 = &slot(typeof(Pixelfactor.IP.Engine.Core.ICreditsSource));
            x8 = MEM64((x27 == 0 ? this : x27));
            x9 = MEM16(MEM64((x27 == 0 ? this : x27)) + 0x12A);
            L_20C72C0:
            if (MEM64(x10 - 0x8) == x1) goto L_20C72E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20C72C0;
            }
            L_20C72D8:
            il2cpp_helper_0xB00148(x27);
            goto L_20C72F4;
            L_20C72E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20C72F4:
            t1 = INDIRECT_CALL(MEM64(x0))(x27, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x27) + 0x12A) == 0) {
                x1 = MEM64(x28);
                x28 = (t1 + creditsValue);
                goto L_20C7334;
            }
            x0 = t1;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x27) + 0xB0) + 8);
            x28 = (t1 + creditsValue);
            x8 = MEM64(x27);
            x9 = MEM16(MEM64(x27) + 0x12A);
            L_20C731C:
            if (MEM64(x10 - 0x8) == x1) goto L_20C7344;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20C731C;
            }
            L_20C7334:
            il2cpp_helper_0xB00148(x27);
            goto L_20C7354;
            L_20C7344:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_20C7354:
            t2 = INDIRECT_CALL(MEM64(x0))(x27, x28, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this);
            if (this != x27) goto L_20C7480;
            if ((t3 & 1) == 0) goto L_20C7480;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionTransaction));
            if (x0 == 0) goto L_20C75C8;
            Pixelfactor.IP.Engine.Factions.FactionTransaction.ctor(x0);
            MEM32(x0 + 0x18) = transactionType;
            MEM32(x0 + 0x20) = this.credits;
            MEM64(x0 + 0x28) = location;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), location);
            MEM64(x0 + 0x30) = otherFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), otherFaction);
            MEM32(x0 + 0x1C) = creditsValue;
            MEM64(x0 + 0x38) = relatedCargoClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), relatedCargoClass);
            MEM64(x0 + 0x40) = relatedUnitClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), relatedUnitClass);
            MEM32((x0 + 0x40) + 0x8) = taxType;
            MEM64((x0 + 0x40) + 0xC) = x28;
            if (this.recentTransactions == 0) {
                x0 = this.recentTransactions;
                goto L_20C75C8;
            }
            System.Collections.Generic.List<object>.Insert(this.recentTransactions, 0, x0);
            if (this.recentTransactions == 0) goto L_20C75C8;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20C75C8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_20C75C8;
            }
            if ((MEM32(this.recentTransactions + 0x18) - MEM32(t4 + 0x284)) < 1) goto L_20C7480;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20C75C8;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_20C75C8;
            }
            if (this.recentTransactions == 0) {
                x0 = t5;
                goto L_20C75C8;
            }
            System.Collections.Generic.List<object>.RemoveRange(this.recentTransactions, MEM32(t5 + 0x284), (MEM32(this.recentTransactions + 0x18) - MEM32(t4 + 0x284)));
            L_20C7480:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = this.Stats;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20C749C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = this.Stats;
            x25 = &slot(typeof(UnityEngine.Object));
            L_20C749C:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) goto L_20C75A0;
            if (this.Stats == 0) {
                x0 = t6;
                goto L_20C75C8;
            }
            if (creditsValue < 1) {
                x26 = this.Stats;
                goto L_20C74D0;
            }
            MEM64(this.Stats + 0x70) = (MEM64(this.Stats + 0x70) + creditsValue);
            goto L_20C75A0;
            L_20C74D0:
            if (*(0x3B09D98) != 0) {
                x23 = 0x3b09000;
                x27 = MEM64(x26 + 0x78);
                goto L_20C74F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x23 = 0x3b09000;
            x27 = MEM64(x26 + 0x78);
            L_20C74F4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x24 = &slot(typeof(System.Math));
                x8 = MEM32(typeof(System.Math) + 0xE0);
                goto L_20C750C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x24 = &slot(typeof(System.Math));
            L_20C750C:
            MEM64(x26 + 0x78) = (x27 + (creditsValue < 0 ? -creditsValue : creditsValue));
            if (transactionType != 3) goto L_20C75A0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = (creditsValue < 0 ? -creditsValue : creditsValue);
                goto L_20C7534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = (creditsValue < 0 ? -creditsValue : creditsValue);
            L_20C7534:
            t7 = UnityEngine.Object.op_Inequality(location, 0);
            if ((t7 & 1) == 0) goto L_20C75A0;
            if (location == 0) {
                x0 = t7;
                goto L_20C75C8;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_UnitType(location);
            if (t8 != 2) goto L_20C75A0;
            if (this.Stats == 0) {
                x0 = t8;
                goto L_20C75C8;
            }
            if (MEM8(x23 + 0xD98) != 0) {
                x20 = this.Stats;
                x21 = MEM64(this.Stats + 0x80);
                goto L_20C7588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x23 + 0xD98) = 1;
            x20 = this.Stats;
            x21 = MEM64(this.Stats + 0x80);
            L_20C7588:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x8 = MEM32(MEM64(x24) + 0xE0);
                goto L_20C7598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20C7598:
            MEM64(x20 + 0x80) = (x21 + x22);
            L_20C75A0:
            t9 = UnityEngine.Time.get_time();
            this.lastTransactionTime = t9;
            L_20C75AC:
            return;
            L_20C75C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C9F14 Offset: 0x20C9F14
        public float GetRecentDamageFrom(Faction targetFaction)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetRecentDamageItem(this, targetFaction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C9F28;
            }
            x0 = t1;
            goto L_20C9F2C;
            L_20C9F28:
            L_20C9F2C:
            return x0;
        }

        // RVA: 0x20C9F34 Offset: 0x20C9F34
        public float get_LastTransactionTime()
        {
            return this;
        }

        // RVA: 0x20C9F3C Offset: 0x20C9F3C
        public string GetShortFriendlyName()
        {
            if ((*(0x3B0BA88) & 1) != 0) {
                x19 = this;
                goto L_20C9F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            *(0x3B0BA88) = 1;
            L_20C9F68:
            if (this.FactionType != 2) goto L_20C9F9C;
            t1 = System.String.IsNullOrEmpty(this.ShortName);
            if ((t1 & 1) == 0) {
                x20 = &slot("\"" /* string literal */);
                goto L_20C9FAC;
            }
            t2 = System.String.IsNullOrEmpty(this.Name);
            if ((t2 & 1) == 0) {
                x20 = &slot("\"" /* string literal */);
                goto L_20C9FB4;
            }
            L_20C9F9C:
            return Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(this); // tail call
            L_20C9FAC:
            goto L_20C9FB8;
            L_20C9FB4:
            L_20C9FB8:
            return System.String.Concat(MEM64(x20), this.Name, MEM64(x20)); // tail call
        }

        // RVA: 0x20C9FD0 Offset: 0x20C9FD0
        public string GetFriendlyName(bool shortName = False)
        {
            if ((*(0x3B0BA89) & 1) != 0) {
                x19 = this;
                x20 = shortName;
                goto L_20CA000;
            }
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            *(0x3B0BA89) = 1;
            L_20CA000:
            if (this.FactionType != 2) goto L_20CA030;
            if ((shortName & 1) == 0) {
                x21 = &slot("\"" /* string literal */);
                goto L_20CA028;
            }
            t1 = System.String.IsNullOrWhiteSpace(this.ShortName);
            if ((t1 & 1) == 0) {
                x21 = &slot("\"" /* string literal */);
                goto L_20CA050;
            }
            x21 = &slot("\"" /* string literal */);
            L_20CA028:
            goto L_20CA054;
            L_20CA030:
            if ((shortName & 1) == 0) goto L_20CA044;
            return Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(this); // tail call
            L_20CA044:
            return Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(this); // tail call
            L_20CA050:
            L_20CA054:
            return System.String.Concat(MEM64(x21), this.ShortName, MEM64(x21)); // tail call
        }

        // RVA: 0x20C9CC0 Offset: 0x20C9CC0
        public string GetShortNameElseLong()
        {
            if ((*(0x3B0BA8A) & 1) != 0) {
                x19 = this;
                goto L_20C9CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0BA8A) = 1;
            L_20C9CEC:
            t1 = System.String.IsNullOrEmpty(this.ShortName);
            if ((t1 & 1) == 0) goto L_20C9D20;
            t2 = System.String.IsNullOrEmpty(this.Name);
            x8 = ((t2 & 1) != 0 ? &slot("Unknown" /* string literal */) : (this + 0x1c0));
            goto L_20C9D24;
            L_20C9D20:
            x8 = (x19 + 0x1e8);
            L_20C9D24:
            return MEM64(x8);
        }

        // RVA: 0x20CA06C Offset: 0x20CA06C
        public string GetLongNameElseShort()
        {
            if ((*(0x3B0BA8B) & 1) != 0) {
                x19 = this;
                goto L_20CA098;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0BA8B) = 1;
            L_20CA098:
            t1 = System.String.IsNullOrEmpty(this.Name);
            if ((t1 & 1) == 0) goto L_20CA0CC;
            t2 = System.String.IsNullOrEmpty(this.ShortName);
            x8 = ((t2 & 1) != 0 ? &slot("Unknown" /* string literal */) : (this + 0x1e8));
            goto L_20CA0D0;
            L_20CA0CC:
            x8 = (x19 + 0x1c0);
            L_20CA0D0:
            return MEM64(x8);
        }

        // RVA: 0x20CA0E0 Offset: 0x20CA0E0
        public float MarkupPriceMultiplier(TradeType tradeType, float priceMultiplier)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = tradeType;
                x2 = priceMultiplier;
                goto L_20CA138;
            }
            if (MEM64(this.engine + 0x440) == 0) goto L_20CA138;
            if (MEM8(MEM64(this.engine + 0x440) + 0x71) == 0) goto L_20CA130;
            L_20CA130:
            return this;
            L_20CA138:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20CA13C Offset: 0x20CA13C
        public int GetMarkedUpPrice(TradeType tradeType, float price)
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.MarkupPriceMultiplier(this, tradeType, price);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                f9 = t1;
                goto L_20CA178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            f9 = t1;
            L_20CA178:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_20CA194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 * f8);
            L_20CA194:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_20CA1C4;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_20CA1EC;
            }
            f0 = local_8;
            f1 = ?;
            goto L_20CA1D8;
            L_20CA1C4:
            if (f0 != ?) {
                f1 = ?;
                goto L_20CA1F8;
            }
            f0 = local_8;
            f1 = ?;
            L_20CA1D8:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_20CA200;
            L_20CA1EC:
            f0 = ((int)((f8 + f1)));
            goto L_20CA200;
            L_20CA1F8:
            f0 = ((int)((f8 + f1)));
            L_20CA200:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
        }

        // RVA: 0x20CA228 Offset: 0x20CA228
        public int GetMarkedUpPriceAfterOpinionChange(TradeType tradeType, float price, Faction otherTrader, float priceMultiplier = 1)
        {
            if ((*(0x3B0BA8C) & 1) != 0) {
                f8 = f0;
                f9 = f1;
                x1 = tradeType;
                x19 = price;
                x2 = price;
                x20 = tradeType;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = otherTrader;
                x4 = priceMultiplier;
                goto L_20CA278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA8C) = 1;
            f8 = f0;
            f9 = f1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20CA278:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20CA288;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CA288:
            t1 = UnityEngine.Object.op_Inequality(price, this);
            if ((t1 & 1) == 0) goto L_20CA328;
            Pixelfactor.IP.Engine.Factions.Faction.MarkupPriceMultiplier(this, tradeType, x2);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.ApplyFactionOpinionToPriceMultiplier(this, tradeType, price, x3);
            if (*(0x3B06C10) != 0) {
                f9 = t2;
                goto L_20CA2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f9 = t2;
            L_20CA2E0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_20CA2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 * f8);
            L_20CA2FC:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_20CA390;
            }
            if (f0 == ?) goto L_20CA384;
            f0 = (((int)(f9)) + ?);
            goto L_20CA3D0;
            L_20CA328:
            if (*(0x3B06C10) != 0) goto L_20CA348;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            L_20CA348:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_20CA360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_20CA360:
            modf((sp + 8));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                goto L_20CA3A4;
            }
            if (f0 != ?) {
                f1 = ?;
                f9 = ((int)(f8));
                goto L_20CA3CC;
            }
            L_20CA384:
            f0 = local_8;
            f1 = ?;
            goto L_20CA3B8;
            L_20CA390:
            if (f0 == ?) goto L_20CA3B0;
            f0 = (f8 + ?);
            goto L_20CA3DC;
            L_20CA3A4:
            if (f0 != ?) {
                f1 = ?;
                goto L_20CA3D8;
            }
            L_20CA3B0:
            f0 = local_8;
            f1 = ?;
            L_20CA3B8:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_20CA3E0;
            L_20CA3CC:
            f0 = (f9 + f1);
            L_20CA3D0:
            f0 = ((int)(f0));
            goto L_20CA3E0;
            L_20CA3D8:
            f0 = (f9 + f1);
            L_20CA3DC:
            f0 = ((int)(f0));
            L_20CA3E0:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
        }

        // RVA: 0x20CA410 Offset: 0x20CA410
        public float ApplyFactionOpinionToPriceMultiplier(TradeType tradeType, Faction otherTrader, float priceMultiplier)
        {
            if ((*(0x3B0BA8D) & 1) != 0) {
                f8 = f0;
                x1 = tradeType;
                x19 = otherTrader;
                x2 = otherTrader;
                x20 = tradeType;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = priceMultiplier;
                goto L_20CA458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA8D) = 1;
            f8 = f0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CA458:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CA468;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CA468:
            t1 = UnityEngine.Object.op_Inequality(otherTrader, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20CA4D8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CA48C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CA48C:
            t2 = UnityEngine.Object.op_Inequality(otherTrader, this);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20CA4D8;
            }
            if (this.engine == 0) {
                x0 = t2;
                goto L_20CA4F0;
            }
            if (MEM64(this.engine + 0x440) == 0) {
                x0 = t2;
                x3 = MEM64(this.engine + 0x440);
                goto L_20CA4F0;
            }
            if (MEM8(MEM64(this.engine + 0x440) + 0x70) == 0) {
                x0 = t2;
                goto L_20CA4D8;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinionPriceMultiplierChange(this, tradeType, otherTrader, MEM64(this.engine + 0x440));
            goto L_20CA4DC;
            L_20CA4D8:
            L_20CA4DC:
            return x0;
            L_20CA4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CA4F4 Offset: 0x20CA4F4
        public float GetOpinionPriceMultiplierChange(TradeType tradeType, Faction otherTrader, EngineEconomySettings ec)
        {
            if ((*(0x3B0BA8E) & 1) != 0) {
                x19 = tradeType;
                x2 = otherTrader;
                x20 = ec;
                x21 = otherTrader;
                x22 = this;
                x3 = ec;
                goto L_20CA534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0BA8E) = 1;
            L_20CA534:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this, otherTrader);
            if (t1 == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_20CA554;
            }
            f8 = MEM32(t1 + 0x1C);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            goto L_20CA558;
            L_20CA554:
            f8 = 0;
            L_20CA558:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20CA568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CA568:
            if (ec == 0) goto L_20CA5B4;
            t2 = powf(f8, MEM32(ec + 0x9C));
            return x0;
            L_20CA5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CA5B8 Offset: 0x20CA5B8
        public static float GetOpinionPriceMultiplierChange(TradeType tradeType, EngineEconomySettings ec, float opinion)
        {
            if (ec == 0) {
                x0 = tradeType;
                x1 = ec;
                x2 = opinion;
                goto L_20CA614;
            }
            t1 = powf(f0, MEM32(ec + 0x9C));
            return x0;
            L_20CA614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CA618 Offset: 0x20CA618
        public FactionBountyBoard get_BountyBoard()
        {
            return this.bountyBoard;
        }

        // RVA: 0x20CA620 Offset: 0x20CA620
        public void set_BountyBoard(FactionBountyBoard value)
        {
            if ((*(0x3B0BA8F) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                x21 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20CA65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA8F) = 1;
            x20 = 0x3b0b000;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CA65C:
            this.bountyBoard = value;
            IL2CPP_WRITE_BARRIER((this + 0x108), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x108);
                x21 = this.bountyBoard;
                goto L_20CA684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x108);
            x21 = this.bountyBoard;
            L_20CA684:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20CA6B8;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20CA6C8;
            }
            MEM64(MEM64(x20) + 0x20) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x20) + 0x20), this); // tail call
            return;
            L_20CA6B8:
            return;
            L_20CA6C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CA6CC Offset: 0x20CA6CC
        public int get_GeneratedNameId()
        {
            return this.generatedNameId;
        }

        // RVA: 0x20CA6D4 Offset: 0x20CA6D4
        public void set_GeneratedNameId(int value)
        {
            this.generatedNameId = value;
            return;
        }

        // RVA: 0x20CA6DC Offset: 0x20CA6DC
        public int get_GeneratedSuffixId()
        {
            return this.generatedSuffixId;
        }

        // RVA: 0x20CA6E4 Offset: 0x20CA6E4
        public void set_GeneratedSuffixId(int value)
        {
            this.generatedSuffixId = value;
            return;
        }

        // RVA: 0x20CA6EC Offset: 0x20CA6EC
        public bool get_HasGeneratedName()
        {
            return ((-this.generatedNameId) >> 31);
        }

        // RVA: 0x20CA6FC Offset: 0x20CA6FC
        public FactionBountyBoard FindOrCreateBountyBoard()
        {
            if ((*(0x3B0BA90) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20CA73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<FactionBountyBoard>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA90) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20CA73C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.bountyBoard;
                goto L_20CA750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.bountyBoard;
            L_20CA750:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20CA7C0;
            Pixelfactor.IP.Engine.Factions.Faction.FindBountyBoard(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.bountyBoard;
                goto L_20CA780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.bountyBoard;
            L_20CA780:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_20CA7C0;
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20CA7D0;
            }
            t4 = UnityEngine.GameObject.AddComponent<object>(t3);
            Pixelfactor.IP.Engine.Factions.Faction.set_BountyBoard(this, t4);
            L_20CA7C0:
            return this.bountyBoard;
            L_20CA7D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C21E8 Offset: 0x20C21E8
        public void FindBountyBoard()
        {
            if ((*(0x3B0BA91) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C2228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<FactionBountyBoard>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA91) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C2228:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.bountyBoard;
                goto L_20C223C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.bountyBoard;
            L_20C223C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C2278;
            t2 = UnityEngine.Component.GetComponentInChildren<object>(this);
            Pixelfactor.IP.Engine.Factions.Faction.set_BountyBoard(this, t2); // tail call
            return;
            L_20C2278:
            return;
        }

        // RVA: 0x20BBE84 Offset: 0x20BBE84
        public long GetCachedNetWorth()
        {
            if (this.lastCachedNetWorthTime == 0) {
                x19 = this;
                goto L_20BBEB4;
            }
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedNetWorthTime) <= ?) goto L_20BBECC;
            L_20BBEB4:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNetWorth(this);
            this.cachedNetWorth = t2;
            t3 = UnityEngine.Time.get_time();
            this.lastCachedNetWorthTime = t3;
            L_20BBECC:
            return this.cachedNetWorth;
        }

        // RVA: 0x20CA814 Offset: 0x20CA814
        public void UpdateNetWorth()
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNetWorth(this);
            this.cachedNetWorth = t1;
            t2 = UnityEngine.Time.get_time();
            this.lastCachedNetWorthTime = t2;
            return;
        }

        // RVA: 0x20CA7D4 Offset: 0x20CA7D4
        private bool IsNetWorthStale()
        {
            if (this.lastCachedNetWorthTime == 0) goto L_20CA808;
            t1 = UnityEngine.Time.get_time();
            x0 = ((t1 - this.lastCachedNetWorthTime) > ? ? 1 : 0);
            goto L_20CA80C;
            L_20CA808:
            x0 = 1;
            L_20CA80C:
            return x0;
        }

        // RVA: 0x20CA838 Offset: 0x20CA838
        public void OnGroupObjectiveTimeout(Fleet group, ActiveFleetOrder objective)
        {
            if ((*(0x3B0BA92) & 1) != 0) {
                x1 = group;
                x19 = objective;
                x2 = objective;
                x20 = group;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20CA878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA92) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CA878:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.factionAi;
                goto L_20CA88C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.factionAi;
            L_20CA88C:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20CA8C0;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20CA8D0;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnGroupObjectiveTimeout(this.factionAi, group, objective); // tail call
            return;
            L_20CA8C0:
            return;
            L_20CA8D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CAA04 Offset: 0x20CAA04
        public void RecordStartingStats()
        {
            if ((*(0x3B0BA93) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20CAA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA93) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20CAA38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Stats;
                goto L_20CAA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Stats;
            L_20CAA4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20CAABC;
            if (this.Stats == 0) {
                x0 = t1;
                goto L_20CAAC8;
            }
            MEM32(this.Stats + 0x50) = this.credits;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(this);
            MEM64(this.Stats + 0x58) = t2;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this, 1);
            if (this.Stats == 0) {
                x0 = t3;
                goto L_20CAAC8;
            }
            MEM32(this.Stats + 0x44) = t3;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this, 2);
            if (this.Stats == 0) {
                x0 = t4;
                goto L_20CAAC8;
            }
            MEM32(this.Stats + 0x48) = t4;
            if (this.Stats == 0) {
                x0 = t4;
                goto L_20CAAC8;
            }
            MEM32(this.Stats + 0x40) = this.Virtue;
            L_20CAABC:
            return;
            L_20CAAC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2598 Offset: 0x20C2598
        public int get_CreditsReserve()
        {
            if (this.creditsReserve != 1) {
                x0 = this.creditsReserve;
                goto L_20C25B8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.RecalculateCreditsReserve(this);
            this.creditsReserve = t1;
            x0 = t1;
            L_20C25B8:
            return x0;
        }

        // RVA: 0x20C6468 Offset: 0x20C6468
        public void set_CreditsReserve(int value)
        {
            if ((*(0x3B0BA94) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionConstants));
                goto L_20C64A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionConstants));
            *(0x3B0BA94) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionConstants));
            L_20C64A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20C64B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20C64B8:
            this.creditsReserve = (value < 0 ? 0 : (MEM32(MEM64(x0 + 0xB8)) < value ? MEM32(MEM64(x0 + 0xB8)) : value));
            return;
        }

        // RVA: 0x20CAACC Offset: 0x20CAACC
        public int RecalculateCreditsReserve()
        {
            if ((*(0x3B0BA95) & 1) != 0) {
                x20 = this;
                goto L_20CAB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BA95) = 1;
            L_20CAB20:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(this);
            if ((t1 & 1) == 0) goto L_20CAB48;
            if (this.FactionType != 1) goto L_20CAB48;
            x19 = 0x1388;
            goto L_20CAB4C;
            L_20CAB48:
            x19 = 0;
            L_20CAB4C:
            if (this.units == 0) {
                x0 = this.units;
                goto L_20CABCC;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.units);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20CAB78:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20CABA4;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_20CABC4;
            }
            if (*(0xE0) == 0) {
                x0 = t3;
                goto L_20CABC8;
            }
            x0 = t3;
            x19 = (MEM32(*(0xE0) + 0x34) + x19);
            goto L_20CAB78;
            L_20CABA4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20CABB0:
            return x19;
            L_20CABC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CABC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CABCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20CABD8;
            L_20CABD8:
            if (x1 != 1) {
                x20 = x0;
                goto L_20CAC14;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20CABB0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20CAC14:
            x21 = 0;
            goto L_20CAC20;
            L_20CAC20:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_20CAC40;
            _Unwind_Resume(x20);
            L_20CAC40:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20CAC4C Offset: 0x20CAC4C
        private int GetBaseCreditsReserve()
        {
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(this);
            if ((t1 & 1) == 0) goto L_20CAC70;
            if (this.FactionType != 1) goto L_20CAC70;
            x0 = 0x1388;
            goto L_20CAC74;
            L_20CAC70:
            x0 = 0;
            L_20CAC74:
            return x0;
        }

        // RVA: 0x20CAC7C Offset: 0x20CAC7C
        public double get_SpawnTime()
        {
            return this;
        }

        // RVA: 0x20CAC84 Offset: 0x20CAC84
        public void set_SpawnTime(double value)
        {
            this.spawnTime = f0;
            return;
        }

        // RVA: 0x20CAC8C Offset: 0x20CAC8C
        public void SetSpawnTimeToCurrent()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_20CACA8;
            }
            this.spawnTime = MEM64(this.engine + 0x600);
            return;
            L_20CACA8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20CACAC Offset: 0x20CACAC
        public void UpdateHighestEverNetWorth()
        {
            if (this.cachedNetWorth <= this.highestEverNetWorth) goto L_20CACC0;
            this.highestEverNetWorth = this.cachedNetWorth;
            L_20CACC0:
            return;
        }

        // RVA: 0x20CACC4 Offset: 0x20CACC4
        public long get_HighestEverNetWorth()
        {
            return this.highestEverNetWorth;
        }

        // RVA: 0x20CACCC Offset: 0x20CACCC
        public void set_HighestEverNetWorth(long value)
        {
            this.highestEverNetWorth = value;
            return;
        }

        // RVA: 0x20CACD4 Offset: 0x20CACD4
        public bool get_IsMinor()
        {
            if ((*(0x3B0BA96) & 1) != 0) {
                x19 = this;
                goto L_20CAD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BA96) = 1;
            L_20CAD00:
            if (this.cachedNetWorth != 0) {
                x20 = this.cachedNetWorth;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20CAD2C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNetWorth(this);
            this.cachedNetWorth = t1;
            t2 = UnityEngine.Time.get_time();
            this.lastCachedNetWorthTime = t2;
            x20 = this.cachedNetWorth;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20CAD2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20CAD3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20CAD3C:
            if (*(0x3B067FB) != 0) goto L_20CAD5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20CAD5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20CAD70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20CAD70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20CADA0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_20CADA0;
            }
            return (x20 < MEM64(t3 + 0x150) ? 1 : 0);
            L_20CADA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CADA4 Offset: 0x20CADA4
        public Person get_LeaderPerson()
        {
            return this.leaderPerson;
        }

        // RVA: 0x20CADAC Offset: 0x20CADAC
        public void set_LeaderPerson(Person value)
        {
            if ((*(0x3B0BA97) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20CAE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction leader changed from {0} to {1}" /* string literal */);
            *(0x3B0BA97) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20CAE00:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x88);
                x21 = this.leaderPerson;
                goto L_20CAE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x88);
            x21 = this.leaderPerson;
            L_20CAE18:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_20CAEF4;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                x22 = MEM64(x20);
                goto L_20CAE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            x22 = MEM64(x20);
            L_20CAE54:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20CAE7C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20CAF04;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(x20), this);
            L_20CAE7C:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20CAE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20CAE94:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) goto L_20CAEF4;
            t4 = System.String.Format("Faction leader changed from {0} to {1}" /* string literal */, x21, MEM64(x20));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_20CAED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_20CAED4:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2); // tail call
            return;
            L_20CAEF4:
            return;
            L_20CAF04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CAF08 Offset: 0x20CAF08
        public List<FactionAttitude> get_Relations()
        {
            return this.relations;
        }

        // RVA: 0x20C12B4 Offset: 0x20C12B4
        public bool get_IsFreelancer()
        {
            if ((*(0x3B0BA98) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C12E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA98) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C12E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.AISettings;
                goto L_20C12FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.AISettings;
            L_20C12FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C1328;
            if (this.AISettings == 0) {
                x0 = this.AISettings;
                goto L_20C1338;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(this.AISettings); // tail call
            L_20C1328:
            return 0;
            L_20C1338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C03B8 Offset: 0x20C03B8
        public int get_ControlledSectorCount()
        {
            if ((*(0x3B0BA99) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20C03E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Sector>.get_Count()));
            *(0x3B0BA99) = 1;
            L_20C03E4:
            if (this.controlledSectors == 0) goto L_20C03FC;
            return MEM32(this.controlledSectors + 0x20);
            L_20C03FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CAF10 Offset: 0x20CAF10
        public static float ClampOpinion(float value)
        {
            if (*(0x3B06C12) != 0) {
                f8 = f0;
                goto L_20CAF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.BitConverter));
            *(0x3B06C12) = 1;
            f8 = f0;
            L_20CAF3C:
            if (MEM32(typeof(System.BitConverter) + 0xE0) != 0) {
                x0 = typeof(System.BitConverter);
                goto L_20CAF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.BitConverter));
            L_20CAF54:
            if ((f8 & 0x7fffffff) > 0x7f800000) goto L_20CAF80;
            if (f8 < 0) goto L_20CAF80;
            L_20CAF80:
            return x0;
        }

        // RVA: 0x20BDEC4 Offset: 0x20BDEC4
        public List<CargoTrader> GetValidTraderTargets()
        {
            Pixelfactor.IP.Engine.Factions.Faction.RecacheValidTradeTargetIfNeeded(this);
            return this.validTraderTargets;
        }

        // RVA: 0x20CAF8C Offset: 0x20CAF8C
        public void RecacheValidTradeTargetIfNeeded()
        {
            if ((*(0x3B0BA9A) & 1) != 0) {
                x19 = this;
                goto L_20CAFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0BA9A) = 1;
            L_20CAFE8:
            if (this.lastValidTraderTargetCacheTime == 0) goto L_20CB0B0;
            t1 = UnityEngine.Time.get_time();
            if (this.lastValidTraderTargetCacheTime == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20CB034;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_20CB03C;
            L_20CB034:
            f8 = 0;
            x21 = 0;
            L_20CB03C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20CB04C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20CB04C:
            if (*(0x3B07B16) != 0) goto L_20CB06C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20CB06C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20CB080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20CB080:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20CB0D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20CB0D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_20CB0D0;
            if ((x21 & 0xff) == 0) goto L_20CB0B8;
            if (f8 <= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x88)) goto L_20CB0B8;
            L_20CB0B0:
            Pixelfactor.IP.Engine.Factions.Faction.RecacheValidTraderTargets(this);
            L_20CB0B8:
            return;
            L_20CB0D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB194 Offset: 0x20CB194
        public void InvalidateTraderTargets()
        {
            if ((*(0x3B0BA9B) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20CB1CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BA9B) = 1;
            x20 = &slot(methodof(System.Nullable<float>..ctor()));
            L_20CB1CC:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x20));
            this.lastValidTraderTargetCacheTime = 0;
            return;
        }

        // RVA: 0x20CB0D4 Offset: 0x20CB0D4
        public void RecacheValidTraderTargets()
        {
            if ((*(0x3B0BA9C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20CB110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BA9C) = 1;
            L_20CB110:
            this.validTargetTargetsFoundRefinery = 0;
            if (MEM64((this + 0xB8) - 0x8) == 0) {
                x1 = MEM64((this + 0xB8) - 0x8);
                goto L_20CB190;
            }
            MEM32(MEM64((this + 0xB8) - 0x8) + 0x18) = 0;
            MEM32(MEM64((this + 0xB8) - 0x8) + 0x1C) = (MEM32(MEM64((this + 0xB8) - 0x8) + 0x1C) + 1);
            if (MEM32(MEM64((this + 0xB8) - 0x8) + 0x18) < 1) {
                x1 = MEM64((this + 0xB8) - 0x8);
                x20 = (this + 0xB8);
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20CB150;
            }
            System.Array.Clear(MEM64(MEM64((this + 0xB8) - 0x8) + 0x10), 0, MEM32(MEM64((this + 0xB8) - 0x8) + 0x18));
            x1 = this.validTraderTargets;
            x20 = (this + 0xB8);
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_20CB150:
            Pixelfactor.IP.Engine.Factions.FactionValidTradeTargetsController.Get(this, x1, x20);
            UnityEngine.Time.get_time();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x21));
            this.lastValidTraderTargetCacheTime = 0;
            return;
            L_20CB190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB1FC Offset: 0x20CB1FC
        public void CheckValidTraderTarget(Unit unit)
        {
            Pixelfactor.IP.Engine.Factions.FactionValidTradeTargetsController.CheckValidTraderTarget(unit, this, this.validTraderTargets); // tail call
            return;
        }

        // RVA: 0x20CB214 Offset: 0x20CB214
        public void FindAndPickHomeSectorIfNull()
        {
            if ((*(0x3B0BA9D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20CB270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Failed to pick home scene" /* string literal */);
            *(0x3B0BA9D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20CB270:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.homeSector;
                goto L_20CB284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.homeSector;
            L_20CB284:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20CB3E0;
            t2 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.PickFromOwnedUnits(this.engine, this);
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(this, t2);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.homeSector;
                goto L_20CB2C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.homeSector;
            L_20CB2C8:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_20CB330;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.factionTypeInfo;
                goto L_20CB2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.factionTypeInfo;
            L_20CB2F0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20CB330;
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(this);
            t6 = Pixelfactor.IP.Scenarios.FactionSpawner.GetBestHomeSectorForNewFactionType(this.factionTypeInfo, ((-t5) & 1));
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(this, t6);
            L_20CB330:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.homeSector;
                goto L_20CB344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.homeSector;
            L_20CB344:
            t7 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t7 & 1) == 0) goto L_20CB3E0;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_20CB3F0;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_20CB3F4;
            if (MEM32(x0 + 0x18) == 0) goto L_20CB400;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot("{0}: Failed to pick home scene" /* string literal */);
                goto L_20CB3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = x0;
            x21 = &slot("{0}: Failed to pick home scene" /* string literal */);
            L_20CB3C0:
            UnityEngine.Debug.LogWarningFormat(this, MEM64(x21), x20); // tail call
            return;
            L_20CB3E0:
            return;
            L_20CB3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CB3F4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_20CB400:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20CB404 Offset: 0x20CB404
        private Sector PickHomeSectorFromOwnedUnits()
        {
            return Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.PickFromOwnedUnits(this.engine, this); // tail call
        }

        // RVA: 0x20CB414 Offset: 0x20CB414
        public float GetRelativeNetWorthTo(Faction faction)
        {
            if ((*(0x3B0BA9E) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_20CB450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0BA9E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_20CB450:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_20CB470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_20CB470:
        }

        // RVA: 0x20CB488 Offset: 0x20CB488
        public static float GetRelativeNetWorthTo(long ourNetWorth, Faction faction)
        {
            if (faction == 0) {
                x0 = ourNetWorth;
                x1 = faction;
                goto L_20CB4C4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(faction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20CB4B4;
            }
            x0 = t1;
            goto L_20CB4BC;
            L_20CB4B4:
            L_20CB4BC:
            return x0;
            L_20CB4C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB4C8 Offset: 0x20CB4C8
        public Sector CalculateNearestControlledSectorToHomeSector(out int jumpDistance)
        {
            if ((*(0x3B0BA9F) & 1) != 0) {
                x1 = jumpDistance;
                x19 = this;
                x20 = jumpDistance;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20CB51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Home sector is null" /* string literal */);
            *(0x3B0BA9F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CB51C:
            MEM32(jumpDistance) = -1;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.homeSector;
                goto L_20CB538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.homeSector;
            L_20CB538:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20CB584;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Home sector is null" /* string literal */);
                goto L_20CB56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Home sector is null" /* string literal */);
            L_20CB56C:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            x0 = 0;
            goto L_20CB5BC;
            L_20CB584:
            if (this.homeSector == 0) goto L_20CB5F0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.homeSector + 0x110);
                goto L_20CB5A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.homeSector + 0x110);
            L_20CB5A0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20CB5CC;
            MEM32(x20) = 0;
            x0 = this.homeSector;
            L_20CB5BC:
            return x0;
            L_20CB5CC:
            if (this.homeSector == 0) {
                x0 = this.homeSector;
                goto L_20CB5F0;
            }
            return Pixelfactor.IP.Engine.Sector.CalculateNearestControlledSector(this.homeSector, -1, x20); // tail call
            L_20CB5F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB5F4 Offset: 0x20CB5F4
        public Faction CalculateNearestControlledSectorFactionToHomeSector(out int jumpDistance)
        {
            if ((*(0x3B0BAA0) & 1) != 0) {
                x1 = jumpDistance;
                x19 = this;
                x20 = jumpDistance;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20CB648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Home sector is null" /* string literal */);
            *(0x3B0BAA0) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CB648:
            MEM32(jumpDistance) = -1;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.homeSector;
                goto L_20CB664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.homeSector;
            L_20CB664:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_20CB6B0;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Home sector is null" /* string literal */);
                goto L_20CB698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Home sector is null" /* string literal */);
            L_20CB698:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            x0 = 0;
            goto L_20CB6FC;
            L_20CB6B0:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNearestControlledSectorToHomeSector(this, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_20CB6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_20CB6D4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_20CB6FC;
            }
            if (this.homeSector == 0) {
                x0 = 0;
                goto L_20CB70C;
            }
            x0 = MEM64(this.homeSector + 0x110);
            L_20CB6FC:
            return x0;
            L_20CB70C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB710 Offset: 0x20CB710
        public Faction GetNearestControlledSectorFactionToHomeSector()
        {
            if (this.lastCachedNearestControlledSectorFaction == 0) {
                x19 = this;
                goto L_20CB748;
            }
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedNearestControlledSectorFaction) <= 0x42700000) goto L_20CB774;
            L_20CB748:
            local_c = 0;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNearestControlledSectorFactionToHomeSector(this, (sp + 12));
            this.cachedNearestControlledSectorFaction = t2;
            IL2CPP_WRITE_BARRIER((this + 0x128), t2);
            t3 = UnityEngine.Time.get_time();
            this.lastCachedNearestControlledSectorFaction = t3;
            L_20CB774:
            return this.cachedNearestControlledSectorFaction;
        }

        // RVA: 0x20CB7C8 Offset: 0x20CB7C8
        private void CacheNearestControlledSectorFaction()
        {
            local_c = 0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNearestControlledSectorFactionToHomeSector(this, (sp + 12));
            this.cachedNearestControlledSectorFaction = t1;
            IL2CPP_WRITE_BARRIER((this + 0x128), t1);
            return;
        }

        // RVA: 0x20CB784 Offset: 0x20CB784
        private bool IsNearestControlledSectorFactionStale()
        {
            if (this.lastCachedNearestControlledSectorFaction == 0) goto L_20CB7BC;
            t1 = UnityEngine.Time.get_time();
            x0 = ((t1 - this.lastCachedNearestControlledSectorFaction) > 0x42700000 ? 1 : 0);
            goto L_20CB7C0;
            L_20CB7BC:
            x0 = 1;
            L_20CB7C0:
            return x0;
        }

        // RVA: 0x20CB7FC Offset: 0x20CB7FC
        public FactionBountyBoard GetNearestBountyBoardToHomeSector()
        {
            if ((*(0x3B0BAA1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20CB830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAA1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20CB830:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.homeSector;
                goto L_20CB844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.homeSector;
            L_20CB844:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_20CB8A4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNearestControlledSectorFactionToHomeSector(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_20CB880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_20CB880:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) != 0) {
                x0 = 0;
                goto L_20CB8A4;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_20CB8B0;
            }
            x0 = MEM64(x19 + 0x108);
            L_20CB8A4:
            return x0;
            L_20CB8B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB8B4 Offset: 0x20CB8B4
        public bool get_IsGang()
        {
            if ((*(0x3B0BAA2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20CB8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAA2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20CB8E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.AISettings;
                goto L_20CB8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.AISettings;
            L_20CB8FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20CB928;
            if (this.AISettings == 0) {
                x0 = this.AISettings;
                goto L_20CB938;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAISettings.get_IsGang(this.AISettings); // tail call
            L_20CB928:
            return 0;
            L_20CB938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C3034 Offset: 0x20C3034
        public bool get_IsFreelancerOrGang()
        {
            if ((*(0x3B0BAA3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20C3068;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAA3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20C3068:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.AISettings;
                goto L_20C307C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.AISettings;
            L_20C307C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20C30A8;
            if (this.AISettings == 0) {
                x0 = t1;
                goto L_20C30B8;
            }
            x0 = (MEM32(this.AISettings + 0x6C) > 0 ? 1 : 0);
            goto L_20C30AC;
            L_20C30A8:
            x0 = 0;
            L_20C30AC:
            return x0;
            L_20C30B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB93C Offset: 0x20CB93C
        public Sector get_HomeSector()
        {
            return this.homeSector;
        }

        // RVA: 0x20CB944 Offset: 0x20CB944
        public Nullable<Vector3> get_HomeSectorPosition()
        {
            return this.homeSectorPosition;
        }

        // RVA: 0x20CB950 Offset: 0x20CB950
        public void set_HomeSectorPosition(Nullable<Vector3> value)
        {
            this.homeSectorPosition = value;
            MEM64(this + 0x80) = x2;
            return;
        }

        // RVA: 0x20C51A4 Offset: 0x20C51A4
        public void ChangeHomeSector(Sector newSector)
        {
            if ((*(0x3B0BAA4) & 1) != 0) {
                x1 = newSector;
                x19 = this;
                x22 = newSector;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C51F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} changing home sector from {1} to {2}" /* string literal */);
            *(0x3B0BAA4) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C51F8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.homeSector;
                x21 = (this + 0x70);
                goto L_20C5210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.homeSector;
            x21 = (this + 0x70);
            L_20C5210:
            t1 = UnityEngine.Object.op_Inequality(x20, newSector);
            if ((t1 & 1) == 0) goto L_20C5388;
            MEM64(x21) = newSector;
            IL2CPP_WRITE_BARRIER(x21, newSector);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_20C5248;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_20C5248:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20C5270;
            if (x20 == 0) {
                x0 = t2;
                goto L_20C5398;
            }
            Pixelfactor.IP.Engine.Sector.RemoveHeadquarateredFaction(x20, this);
            L_20C5270:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_20C5284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21);
            L_20C5284:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_20C52C0;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_20C5398;
            }
            Pixelfactor.IP.Engine.Sector.AddHeadquarateredFaction(MEM64(x21), this);
            if (this.Intel == 0) {
                x0 = this.Intel;
                goto L_20C5398;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(this.Intel, MEM64(x21));
            L_20C52C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C52D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C52D0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20C5388;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x21);
                goto L_20C52F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x21);
            L_20C52F8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_20C5388;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20C5324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20C5324:
            t6 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t6 & 1) == 0) goto L_20C5388;
            t7 = System.String.Format("Faction {0} changing home sector from {1} to {2}" /* string literal */, this, x20, this.homeSector);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t7;
                goto L_20C5368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t7;
            L_20C5368:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1); // tail call
            return;
            L_20C5388:
            return;
            L_20C5398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CB958 Offset: 0x20CB958
        public void CaptureUnit(Unit unit, bool silent = False)
        {
            if ((*(0x3B0BAA5) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = silent;
                x20 = silent;
                x21 = this;
                goto L_20CBA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType));
            IL2CPP_RUNTIME_CLASS_INIT("Not supported: Capturing unit of type: {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Should not be capturing owned unit" /* string literal */);
            *(0x3B0BAA5) = 1;
            L_20CBA1C:
            if (unit == 0) goto L_20CBFE8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20CBA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0xA8);
            x25 = &slot(typeof(UnityEngine.Object));
            L_20CBA3C:
            t1 = UnityEngine.Object.op_Equality(x22, this);
            if ((t1 & 1) != 0) goto L_20CBFC4;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                goto L_20CBA64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(unit + 0xA8);
            L_20CBA64:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                goto L_20CBEE0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                goto L_20CBA98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(unit + 0xA8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0x3b06000;
            L_20CBA98:
            t3 = UnityEngine.Object.op_Equality(x22, this);
            if ((t3 & 1) == 0) {
                x26 = &slot(typeof(UnityEngine.Debug));
                goto L_20CBAFC;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Should not be capturing owned unit" /* string literal */);
                goto L_20CBACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Should not be capturing owned unit" /* string literal */);
            L_20CBACC:
            UnityEngine.Debug.LogError(MEM64(x19), this); // tail call
            return;
            L_20CBAFC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20CBB14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20CBB14:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x19);
            if ((t4 & 1) == 0) goto L_20CBD8C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x88);
                goto L_20CBB38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x19 + 0x88);
            L_20CBB38:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20CBB54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20CBB54:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20CBB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20CBB68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CBFE8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20CBB90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20CBB90:
            if (*(0x3B07B16) != 0) {
                x28 = 0x3b07000;
                goto L_20CBBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x28 = 0x3b07000;
            L_20CBBB0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_20CBBC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_20CBBC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20CBFE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20CBFE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20CBFE8;
            if (x22 == 0) goto L_20CBFE8;
            MEM64(x22 + 0x60) = (f8 + MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xA8));
            t5 = UnityEngine.Time.get_time();
            if (MEM8(x28 + 0xB16) != 0) {
                f8 = t5;
                x22 = MEM64(x19 + 0x88);
                goto L_20CBC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            f8 = t5;
            x22 = MEM64(x19 + 0x88);
            L_20CBC1C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_20CBC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_20CBC30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20CBFE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20CBFE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20CBFE8;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (x22 == 0) goto L_20CBFE8;
            MEM64(x22 + 0x44) = 0;
            if (MEM64(x19 + 0x88) == 0) goto L_20CBFE8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x19 + 0x88) + 0x110);
                goto L_20CBC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(x19 + 0x88) + 0x110);
            L_20CBC94:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20CBCB8;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_20CBFE8;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockAllDockedUnits(MEM64(x19 + 0x88));
            x0 = t7;
            L_20CBCB8:
            if (MEM64(x19 + 0x88) == 0) goto L_20CBFE8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x19 + 0x88) + 0x140);
                goto L_20CBCD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(x19 + 0x88) + 0x140);
            L_20CBCD4:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20CBCFC;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_20CBFE8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(x19 + 0x88), 0);
            L_20CBCFC:
            if (MEM64(x19 + 0x88) == 0) goto L_20CBFE8;
            if (MEM64(MEM64(x19 + 0x88) + 0xE0) == 0) goto L_20CBFE8;
            if (MEM32(MEM64(MEM64(x19 + 0x88) + 0xE0) + 0x18) < 1) goto L_20CBD8C;
            t9 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(this, x19);
            if ((t9 & 1) == 0) goto L_20CBD8C;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t9;
                goto L_20CBFE8;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0xE0);
                goto L_20CBFE8;
            }
            t10 = System.Collections.Generic.List<object>.ToArray(MEM64(MEM64(x19 + 0x88) + 0xE0));
            if (t10 == 0) {
                x0 = t10;
                goto L_20CBFE8;
            }
            if (MEM32(t10 + 0x18) < 1) goto L_20CBD8C;
            x0 = t10;
            x22 = t10;
            x27 = 0;
            x8 = MEM32(t10 + 0x18);
            L_20CBD60:
            if (x27 >= x8) goto L_20CBFEC;
            if (MEM64((x22 + x27) + 0x20) == 0) {
                x0 = MEM64((x22 + x27) + 0x20);
                goto L_20CBFE8;
            }
            t11 = Pixelfactor.IP.Engine.Person.TryKill(MEM64((x22 + x27) + 0x20));
            if ((x27 + 1) < MEM32(x22 + 0x18)) {
                x0 = t11;
                x27 = (x27 + 1);
                x8 = MEM32(x22 + 0x18);
                goto L_20CBD60;
            }
            L_20CBD8C:
            t12 = Pixelfactor.IP.Engine.Unit.get_UnitType(x19);
            if (t12 == 4) goto L_20CBEE0;
            if (t12 == 2) goto L_20CBE14;
            if (t12 != 1) goto L_20CBE78;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20CBDC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CBDC0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20CBDDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20CBDDC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20CBDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20CBDF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CBFE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20CBFE8;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xB0) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xB0) + 1);
            goto L_20CBEE0;
            L_20CBE14:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20CBE24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CBE24:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20CBE40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20CBE40:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20CBE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20CBE54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CBFE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20CBFE8;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xB4) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xB4) + 1);
            goto L_20CBEE0;
            L_20CBE78:
            t13 = Pixelfactor.IP.Engine.Unit.get_UnitType(x19);
            local_4 = t13;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Engine.UnitType));
            t14 = System.String.Format("Not supported: Capturing unit of type: {0}" /* string literal */, x0);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t14;
                goto L_20CBED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t14;
            L_20CBED4:
            UnityEngine.Debug.LogError(x22);
            L_20CBEE0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x90);
                goto L_20CBEF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x19 + 0x90);
            L_20CBEF4:
            t15 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t15 & 1) == 0) goto L_20CBF50;
            if (MEM64(x19 + 0x90) == 0) {
                x0 = MEM64(x19 + 0x90);
                goto L_20CBFE8;
            }
            t16 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(x19 + 0x90));
            if (t16 >= 0) goto L_20CBF50;
            if (MEM64(x19 + 0x90) == 0) {
                x0 = MEM64(x19 + 0x90);
                goto L_20CBFE8;
            }
            MEM32(MEM64(x19 + 0x90) + 0x38) = (MEM32(MEM64(x19 + 0x90) + 0x38) + (MEM32(MEM64(x19 + 0x90) + 0x3C) * *(0x2B421D8)));
            Pixelfactor.IP.Engine.DestructableUnit.ClampHealth(MEM64(x19 + 0x90));
            L_20CBF50:
            Pixelfactor.IP.Engine.Unit.set_Faction(x19, this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0xA8);
                goto L_20CBF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x19 + 0xA8);
            L_20CBF74:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20CBF90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20CBF90:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20CBFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20CBFA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20CBFE8;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitCaptured(MEM64(MEM64(x0 + 0xB8) + 0x10), x19, x22, (silent & 1));
            L_20CBFC4:
            return;
            L_20CBFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CBFEC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20CBFF0 Offset: 0x20CBFF0
        public bool get_ValidTraderTargetsFoundRefinery()
        {
            return this.validTargetTargetsFoundRefinery;
        }

        // RVA: 0x20CBFF8 Offset: 0x20CBFF8
        public void RemoveAllPlacedBounty()
        {
            Pixelfactor.IP.Engine.BountyHelper.RemoveBountiesPlacedByFaction(this); // tail call
            return;
        }

        // RVA: 0x20CC000 Offset: 0x20CC000
        public bool get_IsKnownToPlayer()
        {
            if ((*(0x3B0BAA6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20CC040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAA6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20CC040:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20CC050;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20CC050:
            if (*(0x3B067FB) != 0) goto L_20CC070;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20CC070:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20CC084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20CC084:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20CC0F4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_20CC0B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_20CC0B8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20CC0E4;
            if (x20 == 0) {
                x0 = t2;
                goto L_20CC0F4;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(x20, this); // tail call
            L_20CC0E4:
            return 0;
            L_20CC0F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CC0F8 Offset: 0x20CC0F8
        public void RemoveRankingSystemCompletely()
        {
            if ((*(0x3B0BAA7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20CC15C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAA7) = 1;
            L_20CC15C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            this.PilotRankingSystem = 0;
            IL2CPP_WRITE_BARRIER((this + 0x1d0), 0);
            if (this.people == 0) {
                x0 = this.people;
                goto L_20CC21C;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.people);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CC1A8:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20CC1F8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CC1CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CC1CC:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20CC1A8;
            }
            if (this == 0) {
                x0 = t3;
                goto L_20CC218;
            }
            Pixelfactor.IP.Engine.Person.ChangeRank(this, 0);
            goto L_20CC1A8;
            L_20CC1F8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20CC204:
            return;
            L_20CC218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CC21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20CC230;
            L_20CC230:
            if (x1 != 1) {
                x19 = x0;
                goto L_20CC26C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20CC204;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20CC26C:
            x20 = 0;
            goto L_20CC278;
            L_20CC278:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20CC298;
            _Unwind_Resume(x19);
            L_20CC298:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20CC2A4 Offset: 0x20CC2A4
        public void OnIntelDatabaseChanged()
        {
            if (this.Intel == 0) {
                x0 = this.Intel;
                goto L_20CC2C8;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedUniversePaths(this.Intel);
            Pixelfactor.IP.Engine.Factions.Faction.InvalidateTraderTargets(this); // tail call
            return;
            L_20CC2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CC2CC Offset: 0x20CC2CC
        public bool RequestCapture(Unit unit)
        {
            if ((*(0x3B0BAA8) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20CC308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAA8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20CC308:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.factionAi;
                goto L_20CC31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.factionAi;
            L_20CC31C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20CC358;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20CC36C;
            }
            goto MEM64(MEM64(this.factionAi) + 0x3C8); // indirect jump / switch
            L_20CC358:
            return 1;
            L_20CC36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CC370 Offset: 0x20CC370
        public void ChangeVirtue(float newVirtue)
        {
            if (*(0x3B06C12) != 0) {
                f8 = f0;
                x1 = newVirtue;
                x19 = this;
                goto L_20CC3A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.BitConverter));
            *(0x3B06C12) = 1;
            f8 = f0;
            L_20CC3A4:
            if (MEM32(typeof(System.BitConverter) + 0xE0) != 0) goto L_20CC3BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.BitConverter));
            L_20CC3BC:
            if ((f8 & 0x7fffffff) > 0x7f800000) goto L_20CC3E8;
            this.Virtue = (f8 >= 0 ? min(f8, ?) : 0);
            L_20CC3E8:
            return;
        }

        // RVA: 0x20CC3F8 Offset: 0x20CC3F8
        public void RequestHelpAgainstAttackingFactionInControlledSector(FactionAIBase factionAIRequestor, Faction attackingFaction, Unit attackedUnit, Sector attackSector)
        {
            if ((*(0x3B0BAA9) & 1) != 0) {
                x1 = factionAIRequestor;
                x19 = attackSector;
                x2 = attackingFaction;
                x20 = attackedUnit;
                x21 = attackingFaction;
                x22 = factionAIRequestor;
                x23 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = attackedUnit;
                x4 = attackSector;
                goto L_20CC444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAA9) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20CC444:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x24 = this.factionAi;
                goto L_20CC458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x24 = this.factionAi;
            L_20CC458:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t1 & 1) == 0) goto L_20CC498;
            if (this.factionAi == 0) {
                x0 = this.factionAi;
                goto L_20CC4AC;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ProcessRequestForHelpInControlledSector(this.factionAi, factionAIRequestor, attackingFaction, attackedUnit, attackSector); // tail call
            return;
            L_20CC498:
            return;
            L_20CC4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CC7B0 Offset: 0x20CC7B0
        public FactionTradeNetwork get_TradeNetwork()
        {
            return this.tradeNetwork;
        }

        // RVA: 0x20CC7B8 Offset: 0x20CC7B8
        public void set_TradeNetwork(FactionTradeNetwork value)
        {
            this.tradeNetwork = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x20CC7C0 Offset: 0x20CC7C0
        public void ProcessBroadcastedMessage(Broadcast broadcast)
        {
            if ((*(0x3B0BAAA) & 1) != 0) {
                x0 = this;
                x1 = broadcast;
                x19 = broadcast;
                x21 = this;
                goto L_20CC800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAAA) = 1;
            L_20CC800:
            if (broadcast == 0) goto L_20CCCF0;
            t1 = Pixelfactor.IP.Engine.Broadcasting.Broadcast.get_IsValid(broadcast);
            if ((t1 & 1) == 0) goto L_20CC844;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(broadcast + 0x28);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20CC830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(broadcast + 0x28);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20CC830:
            t2 = UnityEngine.Object.op_Equality(x20, this);
            if ((t2 & 1) == 0) goto L_20CC854;
            L_20CC844:
            return;
            L_20CC854:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(broadcast + 0x28);
                goto L_20CC868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(broadcast + 0x28);
            L_20CC868:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20CC888;
            Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this, MEM64(broadcast + 0x28));
            L_20CC888:
            if (MEM32(broadcast + 0x14) > 4) goto L_20CC844;
            goto (0x20cc8b4 + MEM8(0x2b44628[MEM32(broadcast + 0x14)])); // indirect jump / switch
            L_20CCCF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CCDB8 Offset: 0x20CCDB8
        public void .ctor()
        {
            if ((*(0x3B0BAAB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AvatarProfile>));
                goto L_20CCF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionAttitude>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FactionAttitude>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTransaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionAttitude>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionTransaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarProfile>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoTrader>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Fleet>));
            *(0x3B0BAAB) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AvatarProfile>));
            L_20CCF34:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.PersonAvatarProfiles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            MEM64((this + 0x28) + 0x28) = ?;
            MEM32((this + 0x28) + 0x70) = -1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CargoTrader>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.validTraderTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<Sector>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.HashSet<object>.ctor(x0);
            this.controlledSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            MEM64((this + 0xC0) + 0x24) = *(0x2B41EF0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.autopilotExcludedSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<FactionTransaction>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.recentTransactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x120), x0);
            MEM64((this + 0x148)) = f0;
            this.Cooperation = 0x3f000000;
            this.credits = 0x2710;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, FactionAttitude>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 10);
            this.relationMap = x0;
            IL2CPP_WRITE_BARRIER((this + 0x168), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<FactionAttitude>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.List<object>.ctor(x0, 0x1e);
            this.relations = x0;
            IL2CPP_WRITE_BARRIER((this + 0x170), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, FactionRecentDamage>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x14);
            this.recentDamageReceived = x0;
            IL2CPP_WRITE_BARRIER((this + 0x178), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Fleet>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.fleets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1a8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<MissionSpec>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.missionSpecs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1b8), x0);
            this.RequisitionPointMultiplier = 0x3f800000;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CargoClass>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.RestrictedTradeGoods = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1e0), x0);
            this.ShouldFactionShowMissionSpecs = 1;
            this.UniqueId = -1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<Unit>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.HashSet<object>.ctor(x0, 0x1e);
            this.units = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1f8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<UnitType, List<Unit>>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.unitsByType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x200), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<Person>));
            if (x0 == 0) goto L_20CD2CC;
            System.Collections.Generic.HashSet<object>.ctor(x0, 0x14);
            this.people = x0;
            IL2CPP_WRITE_BARRIER((this + 0x208), x0);
            this.generatedNameId = f0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20CD2CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CD2D0 Offset: 0x20CD2D0
        private static void .cctor()
        {
            if ((*(0x3B0BAAC) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.Queue<int>));
                goto L_20CD318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<int>));
            *(0x3B0BAAC) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Queue<int>));
            L_20CD318:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20CD368;
            System.Collections.Generic.Queue<int>.ctor(x0, 10);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.Faction) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Factions.Faction) + 0xB8), x0); // tail call
            return;
            L_20CD368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
