// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1939
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIOutlaw : FactionAIBase
    {
        // ---- Fields ----
        private float nextLookForRaidTargetsTime; // 0x114
        private OutlawTraderHeatmapSearch traderHeatmapSearch; // 0x118
        private Dictionary<int, float> alreadyScannedUnits; // 0x120
        private OutlawRaidTargetsSearch raidTargetsSearch; // 0x128
        public const float RaidTargetsTimeInterval = 4;

        // ---- Methods ----

        // RVA: 0x20E8F98 Offset: 0x20E8F98
        protected override void AssignOrdersToIdleFleet(Fleet fleet, Unit groupLeaderUnit)
        {
            if ((*(0x3B0BB92) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = groupLeaderUnit;
                x20 = groupLeaderUnit;
                x21 = this;
                goto L_20E8FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB92) = 1;
            L_20E8FD0:
            if (fleet == 0) goto L_20E908C;
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_20E9000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_20E9000:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20E906C;
            t3 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(fleet);
            if (t3 == 0) {
                x0 = t3;
                goto L_20E908C;
            }
            if (MEM64(t3 + 0xE0) == 0) {
                x0 = t3;
                goto L_20E908C;
            }
            if (MEM32(MEM64(t3 + 0xE0) + 0x38) != 0x200) goto L_20E906C;
            t4 = UnityEngine.Random.get_value();
            if (t4 >= 0) goto L_20E906C;
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetReturnToBase(this, fleet); // tail call
            L_20E906C:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignOrdersToIdleFleet(this, fleet, groupLeaderUnit); // tail call
            return;
            L_20E908C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E9090 Offset: 0x20E9090
        public override bool WillSellIntelTo(Faction otherFaction)
        {
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                x1 = otherFaction;
                goto L_20E9100;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(this + 0xA8), otherFaction);
            if (MEM64(this + 0xA8) == 0) goto L_20E9100;
            if (t1 >= 0) {
                x19 = this;
                x20 = otherFaction;
                goto L_20E90E8;
            }
            return 0;
            L_20E90E8:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.WillSellIntelTo(this, otherFaction); // tail call
            L_20E9100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E9104 Offset: 0x20E9104
        public override float GetStationTypeBuildPriority(UnitClass unitClass)
        {
            if ((*(0x3B0BB93) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                goto L_20E9138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BB93) = 1;
            L_20E9138:
            if (unitClass == 0) goto L_20E91F0;
            if (MEM32(unitClass + 0x38) != 4) goto L_20E91D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = MEM32(unitClass + 0xC4);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20E9164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = MEM32(unitClass + 0xC4);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20E9164:
            if (*(0x3B07B16) != 0) goto L_20E9184;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E9184:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E9198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E9198:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E91F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20E91F0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x48) == 0) goto L_20E91F0;
            if (x21 != MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x48) + 0xC4)) goto L_20E91D4;
            return x0;
            L_20E91D4:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetStationTypeBuildPriority(this, unitClass); // tail call
            L_20E91F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E91F4 Offset: 0x20E91F4
        public override int GetPreferredCountOfUnitClass(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_20E9228;
            }
            if (MEM32(unitClass + 0x38) != 4) goto L_20E921C;
            if (MEM8(unitClass + 0x30) == 0) goto L_20E921C;
            return 0;
            L_20E921C:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPreferredCountOfUnitClass(0, unitClass); // tail call
            L_20E9228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E922C Offset: 0x20E922C
        public override FactionAIType get_AIType()
        {
            return 15;
        }

        // RVA: 0x20E9234 Offset: 0x20E9234
        protected override void onWorldInit()
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.onWorldInit(this);
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Random.get_value();
            this.nextLookForRaidTargetsTime = (t1 + (t2 * ?));
            return;
        }

        // RVA: 0x20E9278 Offset: 0x20E9278
        protected override void UpdateLight()
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateLight(this);
            if (this.traderHeatmapSearch == 0) {
                x19 = this;
                goto L_20E9298;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.UpdateTraderHeatmapSearch(this);
            L_20E9298:
            if (this.raidTargetsSearch == 0) goto L_20E92AC;
            Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.UpdateRaidTargetsSearch(this); // tail call
            return;
            L_20E92AC:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextLookForRaidTargetsTime) goto L_20E92DC;
            Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.TryStartRaidTargetsSearch(this);
            t2 = UnityEngine.Time.get_time();
            this.nextLookForRaidTargetsTime = (t2 + ?);
            L_20E92DC:
            return;
        }

        // RVA: 0x20E9924 Offset: 0x20E9924
        private void TryStartRaidTargetsSearch()
        {
            if ((*(0x3B0BB94) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E9974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB94) = 1;
            L_20E9974:
            if (MEM64(this + 0xA8) == 0) goto L_20E9A60;
            if (MEM64(MEM64(this + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(this + 0xA8) + 0x1A8);
                goto L_20E9A60;
            }
            if (MEM32(MEM64(MEM64(this + 0xA8) + 0x1A8) + 0x18) < 1) goto L_20E9A2C;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(this + 0xA8) + 0x1A8));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_20E99C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_20E99C0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20E9A2C;
            if (x20 == 0) {
                x0 = t2;
                goto L_20E9A60;
            }
            if (MEM32(x20 + 0x40) != 1) goto L_20E9A2C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20E99FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E99FC:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x20);
            if ((t3 & 1) == 0) goto L_20E9A2C;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(this, x20, 0);
            if ((t4 & 1) == 0) goto L_20E9A2C;
            if (MEM8(x20 + 0x160) == 0) goto L_20E9A38;
            L_20E9A2C:
            return;
            L_20E9A38:
            t5 = Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.Initialize(this, x20);
            this.raidTargetsSearch = t5;
            IL2CPP_WRITE_BARRIER((this + 0x128), t5); // tail call
            return;
            L_20E9A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E9A64 Offset: 0x20E9A64
        private void StartRaidTargetsSearch(Fleet randomFleet)
        {
            t1 = Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.Initialize(this, randomFleet);
            this.raidTargetsSearch = t1;
            IL2CPP_WRITE_BARRIER((this + 0x128), t1); // tail call
            return;
        }

        // RVA: 0x20E960C Offset: 0x20E960C
        private void UpdateRaidTargetsSearch()
        {
            if ((*(0x3B0BB95) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_20E9680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<OutlawRaidTargetsSearchItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<OutlawRaidTargetsSearchItem>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB95) = 1;
            x20 = 0x3b0b000;
            L_20E9680:
            local_0 = 0;
            local_8 = 0;
            if (this.raidTargetsSearch == 0) {
                x0 = this.raidTargetsSearch;
                goto L_20E9920;
            }
            t1 = Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.get_IsSearching(this.raidTargetsSearch);
            if (MEM64((this + 0x128)) == 0) {
                x0 = t1;
                goto L_20E9920;
            }
            if ((t1 & 1) == 0) {
                x20 = (this + 0x128);
                x8 = MEM64((this + 0x128));
                goto L_20E96B4;
            }
            Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.ProcessSearch(MEM64((this + 0x128)));
            goto L_20E9908;
            L_20E96B4:
            local_0 = MEM64(x8 + 0x28);
            if ((MEM64(x8 + 0x28) & 0xff) == 0) goto L_20E98E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(x8 + 0x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20E96E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(x8 + 0x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20E96E4:
            if (*(0x3B07B16) != 0) goto L_20E9704;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E9704:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E9718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E9718:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E9920;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20E9920;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90) == 0) goto L_20E9920;
            if (f8 <= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90) + 0x18)) goto L_20E98E4;
            if (MEM64(x20) == 0) goto L_20E9920;
            local_0 = MEM64(MEM64(x20) + 0x28);
            t2 = System.Nullable<OutlawRaidTargetsSearchItem>.get_Value(sp);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20E9784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20E9784:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20E98E4;
            if (x21 == 0) {
                x0 = t3;
                goto L_20E9920;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                x23 = MEM64(this + 0xA8);
                goto L_20E97B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(x21 + 0xA8);
            x23 = MEM64(this + 0xA8);
            L_20E97B4:
            t4 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t4 & 1) == 0) goto L_20E98E4;
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E9920;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(this + 0xA8), MEM64(x21 + 0xA8));
            if (t5 >= 0) goto L_20E98E4;
            if (MEM64(x20) == 0) goto L_20E9920;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x20) + 0x10);
                goto L_20E980C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x22 = MEM64(MEM64(x20) + 0x10);
            L_20E980C:
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x22);
            if ((t6 & 1) == 0) goto L_20E98E4;
            if (MEM64(x20) == 0) {
                x0 = t6;
                goto L_20E9920;
            }
            if (MEM64(MEM64(x20) + 0x10) == 0) {
                x0 = t6;
                x1 = MEM64(MEM64(x20) + 0x10);
                goto L_20E9920;
            }
            if (MEM8(MEM64(MEM64(x20) + 0x10) + 0x160) != 0) {
                x1 = MEM64(MEM64(x20) + 0x10);
                goto L_20E98E4;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(this, MEM64(MEM64(x20) + 0x10), 0);
            if ((t7 & 1) == 0) goto L_20E98E4;
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestPermissionToDeclareWarOn(this, MEM64(x21 + 0xA8), 0);
            if ((t8 & 1) == 0) goto L_20E98E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E9878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E9878:
            if (*(0x3B067FB) != 0) goto L_20E9898;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E9898:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E98AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E98AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E9920;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20E9920;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x40) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x40) + 1);
            if (MEM64(x20) == 0) goto L_20E9920;
            Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.OnPickedRandomUnitToKill(this, x21, MEM64(MEM64(x20) + 0x10));
            L_20E98E4:
            t9 = UnityEngine.Time.get_time();
            this.nextLookForRaidTargetsTime = (t9 + ?);
            this.raidTargetsSearch = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_20E9908:
            return;
            L_20E9920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E92E4 Offset: 0x20E92E4
        private void UpdateTraderHeatmapSearch()
        {
            if ((*(0x3B0BB96) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E9360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<TraderHeatmapTarget>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<TraderHeatmapTarget>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            *(0x3B0BB96) = 1;
            L_20E9360:
            local_40 = 0;
            local_20 = f0;
            local_28 = f0;
            if (this.traderHeatmapSearch == 0) goto L_20E9608;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.traderHeatmapSearch + 0x18);
                goto L_20E9390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.traderHeatmapSearch + 0x18);
            L_20E9390:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_20E95E8;
            if (MEM64((this + 0x118)) == 0) {
                x0 = MEM64((this + 0x118));
                goto L_20E9608;
            }
            Pixelfactor.IP.Engine.Factions.OutlawTraderHeatmapSearch.ProcessSearch(MEM64((this + 0x118)));
            if (MEM64((this + 0x118)) == 0) {
                x0 = MEM64((this + 0x118));
                goto L_20E9608;
            }
            t2 = Pixelfactor.IP.Engine.Factions.OutlawTraderHeatmapSearch.get_IsSearching(MEM64((this + 0x118)));
            if ((t2 & 1) != 0) goto L_20E95E8;
            if (MEM64((this + 0x118)) == 0) {
                x0 = t2;
                goto L_20E9608;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                x20 = (this + 0x118);
                x21 = MEM64(MEM64((this + 0x118)) + 0x18);
                goto L_20E93F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x20 = (this + 0x118);
            x21 = MEM64(MEM64((this + 0x118)) + 0x18);
            L_20E93F0:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x21);
            if ((t3 & 1) == 0) goto L_20E95D8;
            if (MEM64(x20) == 0) {
                x0 = t3;
                goto L_20E9608;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(this, MEM64(MEM64(x20) + 0x18), 0);
            if ((t4 & 1) == 0) goto L_20E95D8;
            if (MEM64(x20) == 0) {
                x0 = t4;
                goto L_20E9608;
            }
            local_20 = MEM64(MEM64(x20) + 0x28);
            local_28 = MEM64(MEM64(x20) + 0x38);
            local_40 = MEM64(MEM64(x20) + 0x48);
            if (MEM64(MEM64(x20) + 0x28) == 0) {
                x8 = MEM64(x20);
                goto L_20E95CC;
            }
            local_40 = MEM64((MEM64(x20) + 0x28) + 0x20);
            local_20 = MEM64((MEM64(x20) + 0x28));
            local_28 = MEM64((MEM64(x20) + 0x28) + 0x8);
            System.Nullable<TraderHeatmapTarget>.get_Value((sp + 0x20));
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t5 == 0) {
                x0 = t5;
                goto L_20E9608;
            }
            MEM32(t5 + 0x38) = 1;
            MEM32(t5 + 0x2C) = 0x42f00000;
            MEM32(t5 + 0x24) = 0x3f0c;
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t6 = UnityEngine.Random.Range(0, x1);
            t7 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(x22, 0);
            MEM64(t5 + 0x70) = t7;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), t7);
            t8 = INDIRECT_CALL(MEM64(MEM64(this) + 0x3F8))(this, t5, MEM64(MEM64(this) + 0x400), x3, x4, x5, x6, x7);
            if (this.traderHeatmapSearch == 0) {
                x0 = t8;
                goto L_20E9608;
            }
            if (MEM64(this.traderHeatmapSearch + 0x18) == 0) {
                x0 = MEM64(this.traderHeatmapSearch + 0x18);
                goto L_20E9608;
            }
            Pixelfactor.IP.Engine.Fleet.SetOrder(MEM64(this.traderHeatmapSearch + 0x18), t5);
            if (MEM64(x20) == 0) goto L_20E9608;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(this, MEM64(MEM64(x20) + 0x18));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E9574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E9574:
            if (*(0x3B067FB) != 0) goto L_20E9594;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E9594:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E95A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E95A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E9608;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20E9608;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x48) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x48) + 1);
            goto L_20E95D8;
            L_20E95CC:
            Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.OrderPatrolInternal(x19, MEM64(x8 + 0x18));
            L_20E95D8:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_20E95E8:
            return;
            L_20E9608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E9D28 Offset: 0x20E9D28
        protected override Nullable<Vector3> GetBestHomeSectorPosition(Sector homeSector)
        {
            if ((*(0x3B0BB97) & 1) != 0) {
                x19 = homeSector;
                x20 = this;
                goto L_20E9D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB97) = 1;
            L_20E9D8C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestHomeSectorPositionFromOwnedStations(this, homeSector);
            if ((t1 & 0xff) == 0) {
                x0 = t1;
                goto L_20E9DAC;
            }
            local_0 = t1;
            local_8 = x1;
            goto L_20E9E3C;
            L_20E9DAC:
            if (homeSector == 0) goto L_20E9E50;
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(homeSector, 0x400);
            if (t2 == 0) {
                x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_20E9E20;
            }
            if (MEM32(t2 + 0x20) < 1) {
                x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_20E9E20;
            }
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t3;
                x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_20E9E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t3;
            x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            L_20E9E08:
            Pixelfactor.IP.Engine.UnitExtensions.GetRandomSectorPositionWithinRadius(x19, 0);
            goto L_20E9E2C;
            L_20E9E20:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomFringeSectorPosition(x19);
            L_20E9E2C:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x20));
            L_20E9E3C:
            return 0;
            L_20E9E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E9E54 Offset: 0x20E9E54
        public bool TryConsiderUnitForAttack(Unit detector, Unit detected)
        {
            if ((*(0x3B0BB98) & 1) != 0) {
                x0 = this;
                x1 = detector;
                x19 = detected;
                x2 = detected;
                x20 = this;
                goto L_20E9ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB98) = 1;
            L_20E9ED0:
            local_c = 0;
            if (detected == 0) goto L_20EA160;
            if (this.alreadyScannedUnits == 0) {
                x0 = this.alreadyScannedUnits;
                goto L_20EA160;
            }
            t1 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.alreadyScannedUnits, MEM32(detected + 0xD8), (sp + 12));
            if ((t1 & 1) == 0) goto L_20E9F10;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= 0) goto L_20EA138;
            L_20E9F10:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(detected + 0x88);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20E9F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(detected + 0x88);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20E9F2C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_20EA014;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = MEM64(detected + 0xA8);
                x24 = 0x3b07000;
                goto L_20E9F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = MEM64(detected + 0xA8);
            x24 = 0x3b07000;
            L_20E9F60:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_20EA014;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(detected + 0xA8);
                x23 = MEM64(this + 0xA8);
                goto L_20E9F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(detected + 0xA8);
            x23 = MEM64(this + 0xA8);
            L_20E9F8C:
            t5 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t5 & 1) == 0) goto L_20EA014;
            t6 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t6;
                goto L_20E9FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t6;
            L_20E9FBC:
            if (MEM8(x24 + 0xB16) != 0) goto L_20E9FD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_20E9FD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E9FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E9FEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EA160;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EA160;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90) == 0) goto L_20EA160;
            if (f8 < 0) goto L_20EA158;
            L_20EA014:
            if (this.alreadyScannedUnits == 0) {
                x0 = this.alreadyScannedUnits;
                goto L_20EA160;
            }
            t7 = System.Collections.Generic.Dictionary<int, float>.get_Count(this.alreadyScannedUnits);
            if (t7 < 0x33) goto L_20EA04C;
            if (this.alreadyScannedUnits == 0) {
                x0 = this.alreadyScannedUnits;
                goto L_20EA160;
            }
            System.Collections.Generic.Dictionary<int, float>.Clear(this.alreadyScannedUnits);
            L_20EA04C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EA05C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EA05C:
            if (MEM8(x24 + 0xB16) != 0) goto L_20EA078;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_20EA078:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20EA08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20EA08C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EA160;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EA160;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90) == 0) goto L_20EA160;
            if (MEM8(x24 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90) + 0x24);
                goto L_20EA0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90) + 0x24);
            x0 = MEM64(x21);
            L_20EA0C8:
            if (MEM32(x0 + 0xE0) != 0) goto L_20EA0D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_20EA0D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EA160;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EA160;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90) == 0) goto L_20EA160;
            t8 = UnityEngine.Random.Range(0, x1);
            t9 = UnityEngine.Time.get_time();
            if (this.alreadyScannedUnits == 0) goto L_20EA160;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.alreadyScannedUnits, MEM32(detected + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            L_20EA138:
            x0 = 0;
            L_20EA13C:
            return x0;
            L_20EA158:
            x0 = 1;
            goto L_20EA13C;
            L_20EA160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EA164 Offset: 0x20EA164
        private bool CanOrderOurFleetToAttack(Fleet ourFleet)
        {
            if ((*(0x3B0BB99) & 1) != 0) {
                x1 = ourFleet;
                x19 = ourFleet;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20EA1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB99) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EA1A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20EA1B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20EA1B0:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(ourFleet);
            if ((t1 & 1) == 0) goto L_20EA1E4;
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(this, ourFleet, 0); // tail call
            L_20EA1E4:
            return 0;
        }

        // RVA: 0x20E9A88 Offset: 0x20E9A88
        private void OnPickedRandomUnitToKill(Unit target, Fleet detectorFleet)
        {
            if ((*(0x3B0BB9A) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = target;
                x2 = detectorFleet;
                x20 = detectorFleet;
                x21 = this;
                goto L_20E9ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
            *(0x3B0BB9A) = 1;
            L_20E9ADC:
            if (detectorFleet == 0) goto L_20E9C60;
            if (MEM8(detectorFleet + 0x18) == 0) goto L_20E9BA8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(detectorFleet + 0x168);
                goto L_20E9B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(detectorFleet + 0x168);
            L_20E9B04:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20E9BA8;
            if (MEM64(detectorFleet + 0x168) == 0) {
                x0 = t1;
                goto L_20E9C60;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = MEM64(MEM64(detectorFleet + 0x168) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E9B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = MEM64(MEM64(detectorFleet + 0x168) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E9B3C:
            if (*(0x3B067FB) != 0) goto L_20E9B5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E9B5C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20E9B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20E9B70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E9C60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_20E9C60;
            if (x22 == 0) goto L_20E9C60;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x22, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xD0), 0, 0, 0);
            L_20E9BA8:
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t2 == 0) {
                x0 = t2;
                goto L_20E9C60;
            }
            MEM32(t2 + 0x38) = 1;
            MEM32(t2 + 0x2C) = 0x42f00000;
            MEM32(t2 + 0x24) = 0x3f19;
            if (target == 0) {
                x0 = t2;
                goto L_20E9C60;
            }
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E9C60;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(this + 0xA8), MEM64(target + 0xA8));
            MEM8(t2 + 0x58) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x3F8))(this, t2, MEM64(MEM64(this) + 0x400), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Fleet.SetOrder(detectorFleet, t2);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(this, detectorFleet);
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E9C60;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(MEM64(this + 0xA8), MEM64(target + 0xA8), 0, 0); // tail call
            L_20E9C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EA1F8 Offset: 0x20EA1F8
        protected override void OrderPatrol(Fleet fleet)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.TryOrderFleetToTraderHeatmapTarget(this, fleet);
            if ((t1 & 1) == 0) {
                x19 = fleet;
                x20 = this;
                goto L_20EA21C;
            }
            return;
            L_20EA21C:
            Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.OrderPatrolInternal(this, fleet); // tail call
            return;
        }

        // RVA: 0x20E9C64 Offset: 0x20E9C64
        private void OrderPatrolInternal(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20E9D24;
            }
            if (MEM64(fleet + 0x148) == 0) goto L_20E9D24;
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(fleet + 0x148) + 0x1A0);
                goto L_20E9D24;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPatrolSettingsOrDefault(MEM64(MEM64(fleet + 0x148) + 0x1A0));
            if (t1 == 0) {
                x0 = t1;
                goto L_20E9D24;
            }
            if (MEM64(this + 0xE0) == 0) {
                x0 = t1;
                goto L_20E9D24;
            }
            local_0 = 0;
            local_8 = 0;
            t2 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.CreatePatrolObjective(MEM64(fleet + 0x148), MEM64(fleet + 0x20), MEM32(t1 + 0x1C), MEM32(t1 + 0x18), 2, 4, MEM32(MEM64(this + 0xE0) + 0x64), 0);
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x3F8))(this, t2, MEM64(MEM64(this) + 0x400), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                goto L_20E9D24;
            }
            MEM32(t2 + 0x24) = 0x3e4c;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t2, 1);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(this, fleet); // tail call
            return;
            L_20E9D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EA230 Offset: 0x20EA230
        private bool TryOrderFleetToTraderHeatmapTarget(Fleet fleet)
        {
            if ((*(0x3B0BB9B) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_20EA26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB9B) = 1;
            L_20EA26C:
            if (this.traderHeatmapSearch == 0) {
                x20 = (this + 0x118);
                goto L_20EA2B4;
            }
            x20 = (this + 0x118);
            x8 = this.traderHeatmapSearch;
            L_20EA278:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(x8 + 0x18);
                goto L_20EA294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(x8 + 0x18);
            L_20EA294:
            t1 = UnityEngine.Object.op_Equality(x21, fleet);
            if ((t1 & 1) == 0) goto L_20EA2CC;
            if (MEM64(x20) != 0) goto L_20EA364;
            goto L_20EA2DC;
            L_20EA2B4:
            t2 = UnityEngine.Random.get_value();
            if (t2 >= 0) goto L_20EA2D4;
            L_20EA2CC:
            x0 = 0;
            goto L_20EA368;
            L_20EA2D4:
            if (MEM64(x20) != 0) {
                x8 = MEM64(x20);
                goto L_20EA278;
            }
            L_20EA2DC:
            t3 = Pixelfactor.IP.Engine.Factions.OutlawTraderHeatmapSearch.Init(fleet);
            MEM64(x20) = t3;
            IL2CPP_WRITE_BARRIER(x20, t3);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20EA310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20EA310:
            if (*(0x3B067FB) != 0) goto L_20EA330;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20EA330:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20EA344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20EA344:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20EA374;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20EA374;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x44) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x44) + 1);
            L_20EA364:
            x0 = 1;
            L_20EA368:
            return x0;
            L_20EA374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EA378 Offset: 0x20EA378
        public override float GetDamageMultiplierForIndirectFireFromNpcFaction(Faction sourceFaction)
        {
            if (sourceFaction == 0) {
                x0 = this;
                x1 = sourceFaction;
                goto L_20EA3A0;
            }
            return this;
            L_20EA3A0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20EA3A4 Offset: 0x20EA3A4
        public override Nullable<float> GetStationScoreAsFleetHomeBase(Unit unit, Fleet fleet, float maxRandomness = 1)
        {
            if ((*(0x3B0BB9C) & 1) != 0) {
                f8 = f0;
                x19 = unit;
                x20 = fleet;
                x21 = this;
                goto L_20EA400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0BB9C) = 1;
            f8 = f0;
            L_20EA400:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetStationScoreAsFleetHomeBase(this, unit, fleet, 0);
            if (unit == 0) {
                x0 = t1;
                goto L_20EA488;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_20EA488;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0x38) != 0x200) {
                x0 = t1;
                goto L_20EA470;
            }
            if ((t1 & 0xff) == 0) goto L_20EA46C;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_20EA470;
            L_20EA46C:
            x0 = 0;
            L_20EA470:
            return x0;
            L_20EA488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EA48C Offset: 0x20EA48C
        protected override bool CanMergeFleetsWithDifferentCloakCapabilities()
        {
            return 1;
        }

        // RVA: 0x20EA494 Offset: 0x20EA494
        public void .ctor()
        {
            if ((*(0x3B0BB9D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, float>));
                goto L_20EA4E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB9D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, float>));
            L_20EA4E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20EA540;
            System.Collections.Generic.Dictionary<int, float>.ctor(x0, 0x64);
            this.alreadyScannedUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x120), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20EA52C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EA52C:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
            L_20EA540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
