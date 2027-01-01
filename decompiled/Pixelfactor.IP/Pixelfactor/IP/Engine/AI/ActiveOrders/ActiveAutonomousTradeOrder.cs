// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1880
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveAutonomousTradeOrder : ActiveTradeOrder
    {
        // ---- Fields ----
        public AutonomousTradeOrder AutonomousTradeObjective; // 0x70
        private CompositeTradeSearchOperation searchOperation; // 0x78
        private bool isSearching; // 0x80
        private float nextSearchTradeRoutes; // 0x84
        public const float MinTradeRouteSearchInterval = 4;
        public const float MaxTradeRouteSearchInterval = 12;

        // ---- Methods ----

        // RVA: 0x2092510 Offset: 0x2092510
        public float get_NextSearchTradeRoutes()
        {
            return this;
        }

        // RVA: 0x2092518 Offset: 0x2092518
        public void set_NextSearchTradeRoutes(float value)
        {
            this.nextSearchTradeRoutes = f0;
            return;
        }

        // RVA: 0x2092520 Offset: 0x2092520
        public void FindImmediateTradeRoute()
        {
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_20925B8;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.Initialise(this.searchOperation, this);
            if (MEM64(this + 0x38) == 0) goto L_20925B8;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_20925B8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(MEM64(this + 0x38) + 0x148));
            if (this.searchOperation == 0) {
                x0 = t1;
                goto L_20925B8;
            }
            MEM8(this.searchOperation + 0x51) = ((-t1) & 1);
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_20925B8;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.ProcessUntilCompletion(this.searchOperation);
            if (this.searchOperation == 0) goto L_20925B8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute(this, MEM64(this.searchOperation + 0x18));
            this.isSearching = 0;
            if (MEM64(this + 0x68) == 0) {
                x19 = this;
                goto L_20925A8;
            }
            return;
            L_20925A8:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder.OnFailedToFindTradeRoute(this); // tail call
            return;
            L_20925B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20926B4 Offset: 0x20926B4
        private void OnFailedToFindTradeRoute()
        {
            if ((*(0x3B0B85D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20926F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1}) Failed to find a trade route" /* string literal */);
            *(0x3B0B85D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20926F4:
            this.isSearching = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2092708;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2092708:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_2092784;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2092790;
            }
            t2 = UnityEngine.Object.get_name(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2092790;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t2;
                goto L_2092790;
            }
            t3 = System.String.Format("{0} ({1}) Failed to find a trade route" /* string literal */, t2, MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1E8));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t3;
                goto L_2092768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t3;
            L_2092768:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1); // tail call
            return;
            L_2092784:
            return;
            L_2092790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092794 Offset: 0x2092794
        protected override void OnNoTradeRoute()
        {
            if (this.isSearching == 0) {
                x19 = this;
                goto L_209280C;
            }
            if (this.searchOperation == 0) {
                x0 = this;
                goto L_2092860;
            }
            if (MEM8(this.searchOperation + 0x20) == 0) goto L_2092854;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute(this, MEM64(this.searchOperation + 0x18));
            if (MEM64(this + 0x68) != 0) goto L_20927D4;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder.OnFailedToFindTradeRoute(this);
            L_20927D4:
            if (this.searchOperation == 0) goto L_2092860;
            if (MEM8(this.searchOperation + 0x50) == 0) goto L_2092804;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2092860;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsOwnedByPlayer(MEM64(this + 0x38));
            if ((t1 & 1) != 0) goto L_2092804;
            Pixelfactor.IP.Engine.Core.FleetExtensions.DumpAllTradeableCargo(MEM64(this + 0x38));
            L_2092804:
            this.isSearching = 0;
            goto L_2092854;
            L_209280C:
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextSearchTradeRoutes) goto L_2092854;
            t3 = UnityEngine.Time.get_time();
            t4 = UnityEngine.Random.Range(0, x1);
            this.nextSearchTradeRoutes = (t3 + t4);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder.StartSearchForBestTradeRoute(this); // tail call
            return;
            L_2092854:
            return;
            L_2092860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092898 Offset: 0x2092898
        private void Update()
        {
            if ((*(0x3B0B85E) & 1) != 0) {
                x19 = this;
                goto L_20928C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B85E) = 1;
            L_20928C4:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2092944;
            if (this.isSearching == 0) goto L_2092944;
            if (this.searchOperation == 0) {
                x0 = t1;
                goto L_2092950;
            }
            if (MEM8(this.searchOperation + 0x20) != 0) goto L_2092944;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_209290C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x38);
            L_209290C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2092944;
            UnityEngine.Time.get_deltaTime();
            if (this.searchOperation == 0) goto L_2092950;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.Process(this.searchOperation, 0); // tail call
            return;
            L_2092944:
            return;
            L_2092950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092954 Offset: 0x2092954
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B85F) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                goto L_2092994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Finding trade route - {0:P0}" /* string literal */);
            *(0x3B0B85F) = 1;
            L_2092994:
            if (this.isSearching == 0) goto L_20929E8;
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder.GetSearchPercentageComplete(this);
            local_c = t1;
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("Finding trade route - {0:P0}" /* string literal */, x0);
            return t2;
            L_20929E8:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetStatusTextInternal(this, x19); // tail call
        }

        // RVA: 0x2092A00 Offset: 0x2092A00
        public float GetSearchPercentageComplete()
        {
            if (this.isSearching == 0) {
                x0 = this;
                goto L_2092A20;
            }
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2092A2C;
            }
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.GetSearchPercentageComplete(this.searchOperation); // tail call
            L_2092A20:
            return x0;
            L_2092A2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092D94 Offset: 0x2092D94
        public CompositeTradeSearchOperation get_SearchOperation()
        {
            return this.searchOperation;
        }

        // RVA: 0x2092868 Offset: 0x2092868
        public void StartSearchForBestTradeRoute()
        {
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2092894;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.Initialise(this.searchOperation, this);
            this.isSearching = 1;
            return;
            L_2092894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092D9C Offset: 0x2092D9C
        public void ProcessTradeSearchUntilCompletion()
        {
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2092DC0;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.ProcessUntilCompletion(this.searchOperation);
            this.isSearching = 0;
            return;
            L_2092DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092DC4 Offset: 0x2092DC4
        private AITradeRoute SearchForBestTradeRouteImmediate()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder.StartSearchForBestTradeRoute(this);
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2092DF8;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.ProcessUntilCompletion(this.searchOperation);
            if (this.searchOperation == 0) goto L_2092DF8;
            this.isSearching = 0;
            return MEM64(this.searchOperation + 0x18);
            L_2092DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092DFC Offset: 0x2092DFC
        protected override void onFinalizeObjective()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 0);
            MEM64(this + 0x68) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute(this, 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 0); // tail call
            return;
        }

        // RVA: 0x2092F14 Offset: 0x2092F14
        public override float ScoreCargoToCollect(NpcPilot aIUnitController, Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            if ((*(0x3B0B860) & 1) != 0) {
                x0 = this;
                x1 = aIUnitController;
                x19 = cargoClass;
                x2 = cargoUnit;
                x20 = this;
                x3 = cargoClass;
                x4 = availableQuantity;
                x5 = cargoOwnership;
                goto L_2092F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            *(0x3B0B860) = 1;
            L_2092F44:
            if (this.AutonomousTradeObjective == 0) goto L_2092F9C;
            if (MEM8(this.AutonomousTradeObjective + 0x5C) == 0) goto L_2092F8C;
            if (MEM64(this.AutonomousTradeObjective + 0x60) == 0) {
                x0 = MEM64(this.AutonomousTradeObjective + 0x60);
                goto L_2092F9C;
            }
            t1 = System.Collections.Generic.List<object>.Contains(MEM64(this.AutonomousTradeObjective + 0x60), cargoClass);
            x0 = t1;
            goto L_2092F90;
            L_2092F8C:
            L_2092F90:
            return x0;
            L_2092F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092FA0 Offset: 0x2092FA0
        public override void OnFleetFailedToFindPathToTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute(this, 0); // tail call
            return;
        }

        // RVA: 0x2092FA8 Offset: 0x2092FA8
        public void .ctor()
        {
            if ((*(0x3B0B861) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation));
                goto L_2092FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation));
            *(0x3B0B861) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation));
            L_2092FDC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2093018;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.ctor(x0);
            this.searchOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2093018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
