// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1905
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveTransportPassengersOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public AutonomousTransportPassengersOrder AutonomousTransportPassengersObjective; // 0x50
        private const float searchScoreRandomness = 1;
        private const float searchJumpDistanceScore = 10;
        private const float searchDistanceScore = 7;
        private const float searchPerPassengerScore = 5;
        private ActiveTransportPassengerOrderState currentState; // 0x58
        private double endBuySellTime; // 0x60
        private double lastStateChangeTime; // 0x68
        private float nextSearchTradeRoutes; // 0x70
        private float timeBeforeSearchTradeRoutes; // 0x74
        public ActiveTransportPassengersOrder TransportObjective; // 0x78
        private PassengerGroup passengerGroup; // 0x80

        // ---- Methods ----

        // RVA: 0x20A003C Offset: 0x20A003C
        public override bool get_IsValid()
        {
            return 1;
        }

        // RVA: 0x20A0044 Offset: 0x20A0044
        public ActiveTransportPassengerOrderState get_CurrentState()
        {
            return this.currentState;
        }

        // RVA: 0x20A004C Offset: 0x20A004C
        public void set_CurrentState(ActiveTransportPassengerOrderState value)
        {
            if (this.currentState != value) {
                x0 = this;
                x1 = value;
                goto L_20A0064;
            }
            return;
            L_20A0064:
            if (MEM64(this + 0x30) == 0) goto L_20A0080;
            this.currentState = value;
            this.lastStateChangeTime = MEM64(MEM64(this + 0x30) + 0x600);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.OnStateChanged(this); // tail call
            return;
            L_20A0080:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20A0258 Offset: 0x20A0258
        public PassengerGroup get_PassengerGroup()
        {
            return this.passengerGroup;
        }

        // RVA: 0x20A0260 Offset: 0x20A0260
        public void set_PassengerGroup(PassengerGroup value)
        {
            if (this.passengerGroup == value) goto L_20A0290;
            MEM64((this + 0x80)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x80), value);
            if (MEM64((this + 0x80)) == 0) {
                x19 = this;
                goto L_20A029C;
            }
            L_20A0290:
            return;
            L_20A029C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_CurrentState(this, 0); // tail call
            return;
        }

        // RVA: 0x20A02B0 Offset: 0x20A02B0
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8F4) & 1) != 0) {
                x20 = this;
                goto L_20A0358;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Disembarking" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Picking up {0} {1} from {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("passenger" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Embarking" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Dropping off {0} {1} at {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Finding passengers" /* string literal */);
            *(0x3B0B8F4) = 1;
            L_20A0358:
            if (this.currentState > 6) goto L_20A0540;
            goto (0x20a03a4 + MEM8(0x2b44390[this.currentState])); // indirect jump / switch
            L_20A0540:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(this, x1); // tail call
        }

        // RVA: 0x20A059C Offset: 0x20A059C
        public bool DisembarkPassengersIfAble()
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = this;
                goto L_20A05F8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x168) == 0) goto L_20A05F8;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) == 0) goto L_20A05F8;
            if (MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88);
                goto L_20A05F8;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_20A05F8;
            }
            if (this.passengerGroup == 0) {
                x0 = t1;
                x2 = this.passengerGroup;
                goto L_20A05F8;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.DisembarkPassengers(MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.passengerGroup + 0x18), this.passengerGroup, t1);
            return 1;
            L_20A05F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A0604 Offset: 0x20A0604
        private void DisembarkPassengersOnUnit(Faction ourFaction, Unit localUnit, PassengerGroup passengerGroup, Unit dockUnit)
        {
        }

        // RVA: 0x20A0618 Offset: 0x20A0618
        public static void DisembarkPassengers(Faction ourFaction, Unit localUnit, PassengerGroup passengerGroup, Unit dockUnit)
        {
            if ((*(0x3B0B8F5) & 1) != 0) {
                x1 = localUnit;
                x19 = passengerGroup;
                x2 = passengerGroup;
                x20 = dockUnit;
                x21 = ourFaction;
                x22 = localUnit;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = dockUnit;
                goto L_20A06A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("No dockUnit" /* string literal */);
            *(0x3B0B8F5) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20A06A0:
            local_18 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20A06B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20A06B4:
            t1 = UnityEngine.Object.op_Inequality(dockUnit, 0);
            if ((t1 & 1) == 0) goto L_20A075C;
            if (passengerGroup == 0) {
                x0 = t1;
                goto L_20A07A4;
            }
            t2 = Pixelfactor.IP.Engine.PassengerGroup.GetCachedRevenueOrCalculate(passengerGroup);
            local_18 = t2;
            if ((t2 & 0xff) == 0) goto L_20A074C;
            if (dockUnit == 0) {
                x0 = t2;
                goto L_20A07A4;
            }
            t3 = System.Nullable<int>.get_Value((sp + 0x18));
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(passengerGroup + 0x3C));
            if (ourFaction == 0) goto L_20A07A4;
            Pixelfactor.IP.Engine.Factions.Faction.RegisterTaxedTradeWithFaction(ourFaction, dockUnit, MEM64(dockUnit + 0xA8), 10, 0, 0, 0, 0);
            L_20A074C:
            Pixelfactor.IP.Engine.PassengerGroup.SafeDestroy(passengerGroup);
            goto L_20A078C;
            L_20A075C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("No dockUnit" /* string literal */);
                goto L_20A077C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("No dockUnit" /* string literal */);
            L_20A077C:
            UnityEngine.Debug.LogError(MEM64(x19), x22);
            L_20A078C:
            return;
            L_20A07A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A05FC Offset: 0x20A05FC
        public static bool CanDisembarkPassengers(Faction ourFaction, PassengerGroup passengerGroup, Unit dockUnit)
        {
            return 1;
        }

        // RVA: 0x20A07A8 Offset: 0x20A07A8
        public void ValidateAndClearIfInvalid()
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.Validate(this);
            if ((t1 & 1) != 0) goto L_20A07D8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_CurrentState(this, 0);
            t2 = UnityEngine.Time.get_time();
            this.nextSearchTradeRoutes = (t2 + ?);
            L_20A07D8:
            return;
        }

        // RVA: 0x20A07E0 Offset: 0x20A07E0
        public bool Validate()
        {
            if ((this.currentState - 1) > 3) {
                x19 = this;
                goto L_20A080C;
            }
            if (this.passengerGroup == 0) goto L_20A0818;
            t1 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(this.passengerGroup);
            if ((t1 & 1) == 0) goto L_20A0818;
            L_20A080C:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.ValidatePassengerGroup(this); // tail call
            L_20A0818:
            return 0;
        }

        // RVA: 0x20A0824 Offset: 0x20A0824
        private bool ValidatePassengerGroup()
        {
            if (this.passengerGroup == 0) goto L_20A0874;
            if ((this.currentState - 1) < 2) {
                x19 = this;
                goto L_20A0854;
            }
            if ((this.currentState - 3) <= 1) goto L_20A0860;
            goto L_20A0874;
            L_20A0854:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.PickupLocationIsInvalid(this);
            if ((t1 & 1) != 0) goto L_20A086C;
            L_20A0860:
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.DropoffLocationIsInvalid(this);
            if ((t2 & 1) == 0) goto L_20A0874;
            L_20A086C:
            x0 = 0;
            goto L_20A0878;
            L_20A0874:
            x0 = 1;
            L_20A0878:
            return x0;
        }

        // RVA: 0x20A0880 Offset: 0x20A0880
        private bool PickupLocationIsInvalid()
        {
            if (this.passengerGroup == 0) {
                x0 = this;
                goto L_20A08CC;
            }
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.LocationIsInvalid(this, MEM64(this.passengerGroup + 0x18));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x19 = this;
                goto L_20A08A4;
            }
            x0 = 1;
            goto L_20A08C4;
            L_20A08A4:
            if (this.passengerGroup == 0) goto L_20A08CC;
            if (MEM64(this.passengerGroup + 0x18) == 0) {
                x0 = MEM64(this.passengerGroup + 0x18);
                goto L_20A08CC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(this.passengerGroup + 0x18));
            x0 = (t2 == 1 ? 1 : 0);
            L_20A08C4:
            return x0;
            L_20A08CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A08D0 Offset: 0x20A08D0
        private bool DropoffLocationIsInvalid()
        {
            if (this.passengerGroup == 0) {
                x0 = this;
                goto L_20A08E8;
            }
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.LocationIsInvalid(this, MEM64(this.passengerGroup + 0x20)); // tail call
            L_20A08E8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20A08EC Offset: 0x20A08EC
        private bool LocationIsInvalid(Unit unit)
        {
            if ((*(0x3B0B8F6) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20A0928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8F6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20A0928:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20A0938;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20A0938:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_20A0988;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_20A09C8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(unit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A0988;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_20A0974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(unit + 0xA8);
            L_20A0974:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A09A0;
            }
            x0 = t3;
            L_20A0988:
            x8 = 1;
            L_20A098C:
            return (x8 & 1);
            L_20A09A0:
            if (MEM64(this + 0x38) == 0) goto L_20A09C8;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_20A09C8;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(unit + 0xA8), unit, MEM64(MEM64(this + 0x38) + 0x148));
            x0 = t4;
            x8 = (t4 ^ 1);
            goto L_20A098C;
            L_20A09C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A09CC Offset: 0x20A09CC
        protected override void onInit()
        {
        }

        // RVA: 0x20A0B54 Offset: 0x20A0B54
        private double GetTradeCompletionDelay()
        {
        }

        // RVA: 0x20A0BBC Offset: 0x20A0BBC
        private double GetTradeCompletionTime()
        {
        }

        // RVA: 0x20A0B5C Offset: 0x20A0B5C
        public static double GetTradeCompletionDelay(Fleet group, EngineASX engine)
        {
            if (group == 0) {
                x0 = group;
                x1 = engine;
                goto L_20A0BB8;
            }
            if (MEM64(group + 0x148) == 0) {
                x0 = MEM64(group + 0x148);
                goto L_20A0BB8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(group + 0x148));
            if (engine == 0) {
                x0 = t1;
                goto L_20A0BB8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_20A0BB8;
            }
            return t2;
            L_20A0BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A0BC4 Offset: 0x20A0BC4
        public static double GetTradeCompletionTime(Fleet group, EngineASX engine)
        {
            if (engine == 0) {
                x0 = group;
                x1 = engine;
                goto L_20A0BE8;
            }
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.GetTradeCompletionDelay(group, engine);
            return x0;
            L_20A0BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A0BEC Offset: 0x20A0BEC
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8F7) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                goto L_20A0C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8F7) = 1;
            L_20A0C18:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.ValidateAndClearIfInvalid(this);
            if (this.currentState > 6) goto L_20A0DD0;
            goto (0x20a0c44 + MEM8(0x2b44397[this.currentState])); // indirect jump / switch
            L_20A0DD0:
            return;
        }

        // RVA: 0x20A0DF8 Offset: 0x20A0DF8
        private void SearchTradeRoutePeriodically()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextSearchTradeRoutes) goto L_20A0E34;
            t2 = UnityEngine.Time.get_time();
            this.nextSearchTradeRoutes = (t2 + this.timeBeforeSearchTradeRoutes);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.FindPassengerGroup(this); // tail call
            return;
            L_20A0E34:
            return;
        }

        // RVA: 0x20A12D0 Offset: 0x20A12D0
        protected override void onFinalizeObjective()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_CurrentState(this, 0);
            this.passengerGroup = 0;
            IL2CPP_WRITE_BARRIER((this + 0x80), 0); // tail call
            return;
        }

        // RVA: 0x20A12F4 Offset: 0x20A12F4
        protected override void onFleetReachedTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.ValidateAndClearIfInvalid(this); // tail call
            return;
        }

        // RVA: 0x20A12F8 Offset: 0x20A12F8
        protected override void resetTargetPosition()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.ValidateAndClearIfInvalid(this);
            if ((this.currentState - 1) > 3) goto L_20A1344;
            goto (0x20a132c + MEM8(0x2b4439e[(this.currentState - 1)])); // indirect jump / switch
            L_20A1344:
            return;
        }

        // RVA: 0x20A09D0 Offset: 0x20A09D0
        private void FindPassengerGroup()
        {
            if ((*(0x3B0B8F8) & 1) != 0) {
                x19 = this;
                goto L_20A0A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1}) Failed to find a passenger group" /* string literal */);
            *(0x3B0B8F8) = 1;
            L_20A0A14:
            local_c = 0;
            if (this.passengerGroup != 0) goto L_20A0AB4;
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.GetExistingValidPassengerGroups(this);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_PassengerGroup(this, t1);
            if (this.passengerGroup == 0) goto L_20A0A44;
            x1 = 3;
            goto L_20A0AAC;
            L_20A0A44:
            local_c = 0;
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.GetUnitWithMostPassengerSpace(MEM64(this + 0x38), (sp + 12));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_20A0A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_20A0A74:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20A0AA0;
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.SearchForBestPassengerGroup(this, 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_PassengerGroup(this, t4);
            L_20A0AA0:
            if (this.passengerGroup == 0) goto L_20A0AC0;
            x1 = 1;
            L_20A0AAC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_CurrentState(this, x1);
            L_20A0AB4:
            return;
            L_20A0AC0:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20A0AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20A0AD8:
            t5 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t5 & 1) == 0) goto L_20A0AB4;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A0B50;
            }
            t6 = UnityEngine.Object.get_name(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = t6;
                goto L_20A0B50;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t6;
                goto L_20A0B50;
            }
            t7 = System.String.Format("{0} ({1}) Failed to find a passenger group" /* string literal */, t6, MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1E8));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t7;
                goto L_20A0B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t7;
            L_20A0B38:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            goto L_20A0AB4;
            L_20A0B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A1538 Offset: 0x20A1538
        private UnitComponentHolder GetUnitWithMostPassengerSpace(out int freeSpace)
        {
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.GetUnitWithMostPassengerSpace(MEM64(this + 0x38), freeSpace); // tail call
        }

        // RVA: 0x20A19F4 Offset: 0x20A19F4
        public static UnitComponentHolder GetUnitWithMostPassengerSpace(Fleet group, out int freeSpace)
        {
            if ((*(0x3B0B8F9) & 1) != 0) {
                x0 = group;
                x1 = freeSpace;
                x19 = group;
                x20 = freeSpace;
                goto L_20A1A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8F9) = 1;
            L_20A1A60:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM32(freeSpace) = 0;
            if (group == 0) goto L_20A1B5C;
            if (MEM64(group + 0x120) == 0) {
                x0 = MEM64(group + 0x120);
                goto L_20A1B5C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(group + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_20A1AB8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A1B2C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_20A1B54;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(local_18 + 0x20);
                goto L_20A1AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(local_18 + 0x20);
            L_20A1AE4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A1AB8;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_20A1B58;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_FreePassengerSpace(x21);
            if (t4 <= MEM32(freeSpace)) {
                x0 = t4;
                goto L_20A1AB8;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_FreePassengerSpace(x21);
            MEM32(freeSpace) = t5;
            x0 = t5;
            x19 = x21;
            goto L_20A1AB8;
            L_20A1B2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20A1B38:
            return x19;
            L_20A1B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A1B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A1B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A1B78;
            L_20A1B78:
            if (x1 != 1) {
                x20 = x0;
                goto L_20A1BAC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20A1B38;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_20A1BAC:
            x21 = 0;
            goto L_20A1BB8;
            L_20A1BB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20A1BD0;
            _Unwind_Resume(x20);
            L_20A1BD0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A13A4 Offset: 0x20A13A4
        private PassengerGroup GetExistingValidPassengerGroups()
        {
            if ((*(0x3B0B8FA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20A13F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            *(0x3B0B8FA) = 1;
            L_20A13F8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM64(this + 0x38) == 0) goto L_20A14AC;
            if (MEM64(MEM64(this + 0x38) + 0x168) == 0) goto L_20A14AC;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) == 0) goto L_20A14AC;
            if (MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88) == 0) goto L_20A14AC;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88) + 0x130) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88) + 0x130);
                goto L_20A14AC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88) + 0x130));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            L_20A144C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A147C;
            }
            if (this == 0) {
                x0 = t2;
                goto L_20A14A8;
            }
            t3 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A144C;
            }
            x0 = t3;
            x21 = 4;
            goto L_20A1484;
            L_20A147C:
            x19 = 0;
            x21 = 5;
            L_20A1484:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20A1490:
            return (x21 == 4 ? x19 : 0);
            L_20A14A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A14AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A14B8;
            L_20A14B8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A14F8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_20A1500;
            }
            x19 = 0;
            x21 = 0;
            goto L_20A1490;
            L_20A14F8:
            x20 = 0;
            goto L_20A150C;
            L_20A1500:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20A150C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20A152C;
            _Unwind_Resume(x19);
            L_20A152C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A1540 Offset: 0x20A1540
        private PassengerGroup SearchForBestPassengerGroup(int freespace)
        {
            if ((*(0x3B0B8FB) & 1) != 0) {
                x0 = this;
                x1 = freespace;
                x19 = freespace;
                x20 = this;
                goto L_20A15E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0B8FB) = 1;
            L_20A15E0:
            local_58 = 0;
            local_54 = 0;
            local_30 = f0;
            local_38 = f0;
            if (freespace < 1) goto L_20A1918;
            local_58 = 0;
            if (MEM64(this + 0x38) == 0) goto L_20A1958;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20A1620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x25 = &slot(typeof(UnityEngine.Object));
            L_20A1620:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20A192C;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_20A1958;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t1;
                goto L_20A1958;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0);
                goto L_20A1658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0);
            L_20A1658:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20A192C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A1958;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A1958;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = t4;
                goto L_20A16B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = t4;
            L_20A16B8:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x22 = x21;
                goto L_20A1708;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A1958;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (t6 == 0) {
                x0 = t6;
                goto L_20A1958;
            }
            if (MEM8(t6 + 0x30) == 0) {
                x22 = x21;
                goto L_20A1708;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A1958;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (t7 == 0) {
                x0 = t7;
                goto L_20A1958;
            }
            x22 = MEM64(t7 + 0x20);
            L_20A1708:
            local_54 = 0;
            t8 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            if (MEM64(this + 0x38) == 0) {
                x0 = t8;
                goto L_20A1958;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t8;
                goto L_20A1958;
            }
            if (x21 == 0) {
                x0 = t8;
                goto L_20A1958;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0);
                goto L_20A1958;
            }
            t9 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0), MEM32(x21 + 0x70));
            if ((t9 & 1) != 0) {
                x0 = t9;
                x23 = t8;
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                goto L_20A17A0;
            }
            if (x22 == 0) {
                x0 = t9;
                goto L_20A1958;
            }
            t10 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(x22, x21);
            if (t10 > t8) {
                x0 = t10;
                x23 = t8;
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                goto L_20A17A0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.FindBestPassengerGroupInSector(this, freespace, x21, (sp + 0x58), (sp + 0x54), 0, x22, t8);
            if (0 != 0) goto L_20A192C;
            x23 = t8;
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_20A17A0:
            if (MEM64(this + 0x38) == 0) goto L_20A1958;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_20A1958;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0);
                goto L_20A17C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0);
            L_20A17C4:
            t11 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t11 & 1) == 0) goto L_20A192C;
            local_28 = 0;
            System.Nullable<int>.ctor((sp + 0x28), x23);
            if (MEM64(this + 0x38) == 0) goto L_20A1958;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x24 = MEM64(MEM64(this + 0x38) + 0x148);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_20A1818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x24 = MEM64(MEM64(this + 0x38) + 0x148);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_20A1818:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x22, 0, x24, 0);
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
                goto L_20A1958;
            }
            t12 = System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator(MEM64(MEM64(MEM64(x26) + 0xB8)));
            local_30 = local_8;
            local_38 = local_18;
            x0 = t12;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            L_20A1870:
            t13 = System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext((sp + 0x30));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_20A1920;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20A1894;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20A1894:
            t14 = UnityEngine.Object.op_Inequality(x24, x21);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20A1870;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t14;
                goto L_20A1960;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t14;
                goto L_20A1964;
            }
            if (x24 == 0) {
                x0 = t14;
                goto L_20A195C;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0);
                goto L_20A1968;
            }
            t15 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0), MEM32(x24 + 0x70));
            if ((t15 & 1) != 0) {
                x0 = t15;
                goto L_20A1870;
            }
            t16 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(x21, x24);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.FindBestPassengerGroupInSector(this, freespace, x24, (sp + 0x58), (sp + 0x54), t16, x22, x23);
            goto L_20A1870;
            L_20A1918:
            x0 = 0;
            goto L_20A1930;
            L_20A1920:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            L_20A192C:
            x0 = 0;
            L_20A1930:
            return x0;
            L_20A1958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A195C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A1960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A1964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A1968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A1990;
            L_20A1990:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A19C4;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (MEM64(t17) == 0) goto L_20A192C;
            il2cpp_helper_0xAF5570(MEM64(t17));
            x19 = x0;
            L_20A19C4:
            x20 = 0;
            goto L_20A19D0;
            L_20A19D0:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_20A19E8;
            _Unwind_Resume(x19);
            L_20A19E8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A2488 Offset: 0x20A2488
        private bool IsPassengerGroupTargettedByOtherGroups(PassengerGroup passengerGroup)
        {
            if ((*(0x3B0B8FC) & 1) != 0) {
                x0 = this;
                x1 = passengerGroup;
                x19 = passengerGroup;
                x20 = this;
                goto L_20A2504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8FC) = 1;
            L_20A2504:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM64(this + 0x38) == 0) goto L_20A2624;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_20A2624;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A8);
                goto L_20A2624;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A8));
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder));
            L_20A2558:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A25E4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                x22 = MEM64(this + 0x38);
                goto L_20A2580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0b000;
            x22 = MEM64(this + 0x38);
            L_20A2580:
            t3 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A2558;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_20A2620;
            }
            if (MEM64(x21 + 0x110) == 0) {
                x0 = t3;
                goto L_20A2558;
            }
            if (MEM8(MEM64(MEM64(x21 + 0x110)) + 0x12C) < MEM8(MEM64(x26) + 0x12C)) {
                x0 = t3;
                goto L_20A2558;
            }
            if (MEM64((MEM64(MEM64(MEM64(x21 + 0x110)) + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) != MEM64(x26)) {
                x0 = t3;
                goto L_20A2558;
            }
            if (MEM64(MEM64(x21 + 0x110) + 0x80) != passengerGroup) {
                x0 = t3;
                goto L_20A2558;
            }
            x0 = t3;
            x19 = 1;
            x20 = 4;
            goto L_20A25EC;
            L_20A25E4:
            x19 = 0;
            x20 = 5;
            L_20A25EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20A25F8:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_20A2620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2634;
            L_20A2634:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A2668;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_20A2670;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_20A25F8;
            L_20A2668:
            x20 = 0;
            goto L_20A267C;
            L_20A2670:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20A267C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20A2694;
            _Unwind_Resume(x19);
            L_20A2694:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A1BDC Offset: 0x20A1BDC
        private void FindBestPassengerGroupInSector(int passengerCapacity, Sector sector, Vector3 currentSectorPosition, ref PassengerGroup bestTarget, ref float bestScore, int jumpDistToThisSector, Sector homeSector, int maxJumpDistanceFromHomeSector)
        {
            if ((*(0x3B0B8FD) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = passengerCapacity;
                x2 = sector;
                x20 = jumpDistToThisSector;
                x21 = bestScore;
                x22 = homeSector;
                x23 = currentSectorPosition;
                x24 = sector;
                x25 = passengerCapacity;
                x26 = this;
                x27 = bestTarget;
                x3 = currentSectorPosition;
                x4 = bestTarget;
                x5 = bestScore;
                x6 = jumpDistToThisSector;
                x7 = homeSector;
                goto L_20A1CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B8FD) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_20A1CD8:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            if (sector == 0) goto L_20A2368;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) goto L_20A22B8;
            local_18 = bestTarget;
            local_24 = homeSector;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_60 = local_28;
            local_70 = local_38;
            f13 = ?;
            f14 = ?;
            f15 = (((float)(bestScore) * ?) + 0);
            x0 = t2;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20A1D5C:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A22A4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20A1D80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20A1D80:
            t4 = UnityEngine.Object.op_Equality(x28, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_20A1D5C;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20A1DA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20A1DA4:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(x28);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20A1D5C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_20A2310;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t5;
                goto L_20A2314;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20A1DD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20A1DD8:
            t6 = UnityEngine.Object.op_Inequality(x29, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20A1D5C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t6;
                goto L_20A2318;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t6;
                goto L_20A231C;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0);
                goto L_20A2320;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0), x28, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20A1D5C;
            }
            if (x28 == 0) {
                x0 = t7;
                goto L_20A2324;
            }
            if (MEM64(x28 + 0x88) == 0) {
                x0 = t7;
                goto L_20A2338;
            }
            if (MEM64(MEM64(x28 + 0x88) + 0x130) == 0) {
                x0 = t7;
                goto L_20A2328;
            }
            if (MEM32(MEM64(MEM64(x28 + 0x88) + 0x130) + 0x18) < 1) {
                x0 = t7;
                goto L_20A1D5C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t7;
                goto L_20A233C;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t7;
                goto L_20A2340;
            }
            if (MEM8(MEM64(MEM64(this + 0x38) + 0x148) + 0x1F1) != 0) goto L_20A1E60;
            if (MEM64(x28 + 0xE0) == 0) {
                x0 = t7;
                goto L_20A2344;
            }
            if (MEM8(MEM64(x28 + 0xE0) + 0x30) == 0) {
                x0 = t7;
                goto L_20A1D5C;
            }
            L_20A1E60:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20A1E74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20A1E74:
            t8 = UnityEngine.Object.op_Inequality(x29, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20A1D5C;
            }
            t9 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.LocationIsInvalid(this, x28);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_20A1D5C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t9;
                goto L_20A2348;
            }
            if (MEM64(x28 + 0xA8) == 0) {
                x0 = MEM64(x28 + 0xA8);
                goto L_20A234C;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(x28 + 0xA8), MEM64(MEM64(this + 0x38) + 0x148));
            if (MEM64(this + 0x30) == 0) {
                x0 = MEM64(this + 0x30);
                goto L_20A2350;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x30));
            if (t11 == 0) {
                x0 = t11;
                goto L_20A2354;
            }
            if (t10 <= MEM32(t11 + 0x374)) {
                x0 = t11;
                goto L_20A1D5C;
            }
            if (bestScore != 0) {
                f12 = f15;
                goto L_20A1F80;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x28) + 0x1B8))(x28, MEM64(MEM64(x28) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_20A1F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_20A1F20:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_20A1F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_20A1F38:
            if (MEM64(this + 0x30) == 0) goto L_20A232C;
            if (MEM64(MEM64(this + 0x30) + 0x678) == 0) goto L_20A2330;
            f12 = (f15 + ((sqrt((((f13 - f8) * (f13 - f8)) + (((f11 - f10) * (f11 - f10)) + ((f12 - f9) * (f12 - f9))))) / MEM32(MEM64(MEM64(this + 0x30) + 0x678) + 0xE8)) * f14));
            f13 = ?;
            L_20A1F80:
            t13 = UnityEngine.Random.get_value();
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A2358;
            }
            t14 = Pixelfactor.IP.Engine.Fleet.CanDockAllAtUnitIgnoreOccupancy(MEM64(this + 0x38), x28);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20A1D5C;
            }
            if (MEM64(x28 + 0x88) == 0) {
                x0 = t14;
                goto L_20A2334;
            }
            if (MEM64(MEM64(x28 + 0x88) + 0x130) == 0) {
                x0 = MEM64(MEM64(x28 + 0x88) + 0x130);
                goto L_20A235C;
            }
            t15 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x28 + 0x88) + 0x130));
            local_40 = local_28;
            local_50 = local_38;
            f11 = (f12 + t13);
            x0 = t15;
            L_20A1FDC:
            t16 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_20A2170;
            }
            if (x28 == 0) {
                x0 = t16;
                goto L_20A21A0;
            }
            t17 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(x28);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_20A1FDC;
            }
            t18 = Pixelfactor.IP.Engine.PassengerGroup.get_IsWaitingForPickup(x28);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_20A1FDC;
            }
            t19 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.LocationIsInvalid(this, MEM64(x28 + 0x20));
            if ((t19 & 1) != 0) {
                x0 = t19;
                goto L_20A1FDC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t19;
                goto L_20A21A8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t19;
                goto L_20A21B0;
            }
            if (MEM8(MEM64(MEM64(this + 0x38) + 0x148) + 0x1F1) != 0) {
                x0 = t19;
                goto L_20A205C;
            }
            if (MEM64(x28 + 0x20) == 0) {
                x0 = t19;
                goto L_20A21B8;
            }
            if (MEM64(MEM64(x28 + 0x20) + 0xE0) == 0) {
                x0 = t19;
                goto L_20A21C0;
            }
            if (MEM8(MEM64(MEM64(x28 + 0x20) + 0xE0) + 0x30) == 0) {
                x0 = t19;
                goto L_20A1FDC;
            }
            x0 = t19;
            L_20A205C:
            if (MEM32(x28 + 0x3C) > passengerCapacity) goto L_20A1FDC;
            t20 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.IsPassengerGroupTargettedByOtherGroups(this, x28);
            if ((t20 & 1) != 0) {
                x0 = t20;
                goto L_20A1FDC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A21C8;
            }
            t21 = Pixelfactor.IP.Engine.Fleet.CanDockAllAtUnitIgnoreOccupancy(MEM64(this + 0x38), MEM64(x28 + 0x20));
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_20A1FDC;
            }
            if (MEM64(x28 + 0x20) == 0) {
                x0 = t21;
                goto L_20A21D0;
            }
            if (jumpDistToThisSector == 0) {
                x0 = t21;
                goto L_20A21D8;
            }
            t22 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(jumpDistToThisSector, MEM64(MEM64(x28 + 0x20) + 0x20));
            if (((t22 >> 31) & 1) != 0) {
                x0 = t22;
                goto L_20A1FDC;
            }
            if (t22 > homeSector) {
                x0 = t22;
                goto L_20A1FDC;
            }
            if (MEM64(x28 + 0x20) == 0) {
                x0 = t22;
                goto L_20A21E0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20A20D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20A20D8:
            t23 = UnityEngine.Object.op_Inequality(x29, sector);
            if ((t23 & 1) == 0) {
                x0 = t23;
                goto L_20A212C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t23;
                goto L_20A21E8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t23;
                goto L_20A21F0;
            }
            if (MEM64(x28 + 0x20) == 0) {
                x0 = t23;
                goto L_20A21F8;
            }
            if (MEM64(MEM64(x28 + 0x20) + 0x20) == 0) {
                x0 = t23;
                goto L_20A2200;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0);
                goto L_20A2208;
            }
            t24 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0), MEM32(MEM64(MEM64(x28 + 0x20) + 0x20) + 0x70));
            if ((t24 & 1) != 0) {
                x0 = t24;
                goto L_20A1FDC;
            }
            x0 = t24;
            L_20A212C:
            if (MEM64(currentSectorPosition) == 0) {
                f12 = (f11 + ((float)(MEM32(x28 + 0x3C)) * f13));
                goto L_20A2154;
            }
            if ((f11 + ((float)(MEM32(x28 + 0x3C)) * f13)) <= MEM32(bestTarget)) goto L_20A1FDC;
            f12 = (f11 + ((float)(MEM32(x28 + 0x3C)) * f13));
            L_20A2154:
            MEM64(currentSectorPosition) = x28;
            IL2CPP_WRITE_BARRIER(currentSectorPosition, x28);
            MEM32(bestTarget) = f12;
            goto L_20A1FDC;
            L_20A2170:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (0 != 0) {
                x28 = 0;
                goto L_20A2360;
            }
            if (x29 == 3) goto L_20A1D5C;
            if (x29 == 0) goto L_20A1D5C;
            goto L_20A22A4;
            L_20A21A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2368;
            L_20A21A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A21F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A2200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A2208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2324;
            L_20A22A4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            L_20A22B8:
            return;
            L_20A2310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A231C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A232C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2330:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A233C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A234C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2358:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A235C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2360:
            il2cpp_helper_0xAF5570(x28);
            L_20A2368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2414;
            L_20A2414:
            if (x1 != 1) {
                x28 = x0;
                goto L_20A2450;
            }
            t25 = __cxa_begin_catch(x0);
            t26 = __cxa_end_catch(t25);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t25) == 0) goto L_20A22B8;
            il2cpp_helper_0xAF5570(MEM64(t25));
            x28 = x0;
            L_20A2450:
            x19 = 0;
            goto L_20A245C;
            L_20A245C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 != 0) goto L_20A247C;
            _Unwind_Resume(x28);
            L_20A247C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A0EE8 Offset: 0x20A0EE8
        private bool CanTrade()
        {
            if ((*(0x3B0B8FE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20A0F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8FE) = 1;
            L_20A0F14:
            if (this.currentState == 4) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_20A0F78;
            }
            if (this.currentState != 2) goto L_20A0FCC;
            if (MEM64(this + 0x38) == 0) goto L_20A0FDC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x168);
                goto L_20A0F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x38) + 0x168);
            L_20A0F4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A0FCC;
            if (this.passengerGroup == 0) {
                x0 = t1;
                goto L_20A0FDC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A0FDC;
            }
            goto L_20A0FBC;
            L_20A0F78:
            if (MEM64(this + 0x38) == 0) goto L_20A0FDC;
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x168);
                goto L_20A0F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x20 = MEM64(MEM64(this + 0x38) + 0x168);
            L_20A0F94:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20A0FCC;
            if (this.passengerGroup == 0) {
                x0 = t2;
                goto L_20A0FDC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20A0FDC;
            }
            L_20A0FBC:
            return Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), MEM64(this.passengerGroup + 0x20)); // tail call
            L_20A0FCC:
            return 0;
            L_20A0FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A0FE0 Offset: 0x20A0FE0
        private UnitComponentHolder CanPickup(Unit dockUnit)
        {
            if ((*(0x3B0B8FF) & 1) != 0) {
                x0 = this;
                x1 = dockUnit;
                x19 = dockUnit;
                x20 = this;
                goto L_20A104C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8FF) = 1;
            L_20A104C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0x38) == 0) goto L_20A1180;
            if (MEM64(MEM64(this + 0x38) + 0x120) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x120);
                goto L_20A1180;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x38) + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_20A10A0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A1140;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_20A1174;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(local_18 + 0x20);
                goto L_20A10CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(local_18 + 0x20);
            L_20A10CC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A10A0;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_20A1178;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t4;
                goto L_20A1104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t4;
            L_20A1104:
            t5 = UnityEngine.Object.op_Equality(x22, dockUnit);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20A10A0;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_FreePassengerSpace(x21);
            if (this.passengerGroup == 0) {
                x0 = t6;
                goto L_20A117C;
            }
            if (t6 < MEM32(this.passengerGroup + 0x3C)) {
                x0 = t6;
                goto L_20A10A0;
            }
            x0 = t6;
            x19 = 4;
            goto L_20A1148;
            L_20A1140:
            x19 = 5;
            x21 = 0;
            L_20A1148:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20A1154:
            return (x19 == 4 ? x21 : 0);
            L_20A1174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A1178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A117C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A1180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A11A8;
            L_20A11A8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A11E0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_20A11E8;
            }
            x19 = 0;
            x21 = 0;
            goto L_20A1154;
            L_20A11E0:
            x20 = 0;
            goto L_20A11F4;
            L_20A11E8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20A11F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20A120C;
            _Unwind_Resume(x19);
            L_20A120C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A1218 Offset: 0x20A1218
        private void PickupPassengers(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0B900) & 1) != 0) {
                x1 = unitComponents;
                x19 = unitComponents;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A1254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B900) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A1254:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20A1264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20A1264:
            if (*(0x3B067FB) != 0) goto L_20A1284;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A1284:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20A1298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20A1298:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A12CC;
            if (unitComponents == 0) goto L_20A12CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x198) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x198);
                goto L_20A12CC;
            }
            Pixelfactor.IP.Engine.PassengerManager.PickupPassengers(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x198), this.passengerGroup, MEM64(unitComponents + 0x188)); // tail call
            return;
            L_20A12CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A0E3C Offset: 0x20A0E3C
        private bool LocationHasPassengerGroup(Unit unit, PassengerGroup passengerGroup)
        {
            if ((*(0x3B0B901) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x2 = passengerGroup;
                x20 = passengerGroup;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20A0E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B901) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20A0E78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20A0E88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20A0E88:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_20A0ED0;
            if (passengerGroup == 0) {
                x0 = t1;
                goto L_20A0EE4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(passengerGroup + 0x18);
                goto L_20A0EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(passengerGroup + 0x18);
            L_20A0EB4:
            return UnityEngine.Object.op_Equality(x20, unit); // tail call
            L_20A0ED0:
            return 0;
            L_20A0EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A1378 Offset: 0x20A1378
        private void SetTargetToDropoffLocation()
        {
            if (this.passengerGroup == 0) {
                x0 = this;
                goto L_20A13A0;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                x1 = this;
                goto L_20A13A0;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, MEM64(this.passengerGroup + 0x20)); // tail call
            return;
            L_20A13A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A134C Offset: 0x20A134C
        private void SetTargetToPickupLocation()
        {
            if (this.passengerGroup == 0) {
                x0 = this;
                goto L_20A1374;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                x1 = this;
                goto L_20A1374;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, MEM64(this.passengerGroup + 0x40)); // tail call
            return;
            L_20A1374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A0084 Offset: 0x20A0084
        private void OnStateChanged()
        {
            if ((*(0x3B0B902) & 1) != 0) {
                x19 = this;
                goto L_20A00E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expected objective to have PassengerGroup" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("AI is attempting to sell but doesn't have a Destination" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("AI is attempting to buy but doesn't have a Current Unit" /* string literal */);
            *(0x3B0B902) = 1;
            L_20A00E0:
            if (this.currentState > 6) goto L_20A023C;
            goto (0x20a011c + MEM8(0x2b44389[this.currentState])); // indirect jump / switch
            L_20A023C:
            if (MEM8(this + 0x28) == 0) goto L_20A0248;
            MEM8(this + 0x28) = 0;
            L_20A0248:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
        }

        // RVA: 0x20A26A0 Offset: 0x20A26A0
        private void DestroyAllGroupPassengerGroups()
        {
            if ((*(0x3B0B903) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_20A2754;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<PassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B903) = 1;
            x20 = 0x3b0b000;
            L_20A2754:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0x38) == 0) goto L_20A2914;
            if (MEM64(MEM64(this + 0x38) + 0x128) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x128);
                goto L_20A2914;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x38) + 0x128));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Linq.Enumerable.ToList<PassengerGroup>()));
            x25 = &slot(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            L_20A27D0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A28B0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20A27F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20A27F4:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A27D0;
            }
            if (this == 0) {
                x0 = t3;
                goto L_20A2900;
            }
            if (MEM64(this + 0x130) == 0) {
                x0 = t3;
                goto L_20A2904;
            }
            if (MEM32(MEM64(this + 0x130) + 0x18) < 1) {
                x0 = t3;
                goto L_20A27D0;
            }
            t4 = System.Linq.Enumerable.ToList<object>(MEM64(this + 0x130));
            if (t4 == 0) {
                x0 = t4;
                goto L_20A2908;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_20A284C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20A2870;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_20A2888;
            }
            Pixelfactor.IP.Engine.PassengerGroup.SafeDestroy(local_18);
            goto L_20A284C;
            L_20A2870:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_20A27D0;
            x19 = 0;
            goto L_20A290C;
            L_20A2888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2900;
            L_20A28B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_20A28BC:
            return;
            L_20A2900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A2908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A290C:
            il2cpp_helper_0xAF5570(x19);
            L_20A2914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A2948;
            L_20A2948:
            local_68 = x0;
            if (x1 != 1) goto L_20A297C;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t7) == 0) goto L_20A28BC;
            il2cpp_helper_0xAF5570(MEM64(t7));
            L_20A297C:
            x19 = 0;
            goto L_20A2988;
            L_20A2988:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_20A29A0;
            _Unwind_Resume(x0);
            L_20A29A0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A29AC Offset: 0x20A29AC
        public double get_LastStateChangeTime()
        {
            return this;
        }

        // RVA: 0x20A29B4 Offset: 0x20A29B4
        public void set_LastStateChangeTime(double value)
        {
            this.lastStateChangeTime = f0;
            return;
        }

        // RVA: 0x20A29BC Offset: 0x20A29BC
        public double get_EndBuySellTime()
        {
            return this;
        }

        // RVA: 0x20A29C4 Offset: 0x20A29C4
        public void set_EndBuySellTime(double value)
        {
            this.endBuySellTime = f0;
            return;
        }

        // RVA: 0x20A29CC Offset: 0x20A29CC
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot controller, Unit unit, UnableToDockReason unableToDockReason)
        {
            if ((*(0x3B0B904) & 1) != 0) {
                x1 = controller;
                x19 = this;
                x2 = unit;
                x20 = unableToDockReason;
                x3 = unableToDockReason;
                goto L_20A2A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} refused permission to dock. Invalidating state of ${1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} unable to dock as bays full. Invalidating state of ${1}" /* string literal */);
            *(0x3B0B904) = 1;
            L_20A2A14:
            if (this.passengerGroup == 0) goto L_20A2A5C;
            if (unableToDockReason == 2) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20A2A8C;
            }
            if (unableToDockReason != 1) goto L_20A2A5C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20A2A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20A2A44:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_20A2AF0;
            x8 = &slot("Fleet {0} refused permission to dock. Invalidating state of ${1}" /* string literal */);
            goto L_20A2AB0;
            L_20A2A5C:
            if (MEM8(this + 0x28) != 1) goto L_20A2A74;
            return;
            L_20A2A74:
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
            L_20A2A8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20A2A9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20A2A9C:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_20A2AF0;
            x8 = &slot("Fleet {0} unable to dock as bays full. Invalidating state of ${1}" /* string literal */);
            L_20A2AB0:
            t3 = System.String.Format(MEM64(x8), MEM64(this + 0x38), this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_20A2ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_20A2ADC:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            L_20A2AF0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_CurrentState(this, 0); // tail call
            return;
        }

        // RVA: 0x20A2B04 Offset: 0x20A2B04
        public override DockedPreference GetPreferToDockWhenIdle()
        {
            return 2;
        }

        // RVA: 0x20A2B0C Offset: 0x20A2B0C
        public override void OnFleetFailedToFindPathToTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.set_PassengerGroup(this, 0); // tail call
            return;
        }

        // RVA: 0x20A2B14 Offset: 0x20A2B14
        public override bool RequestUndock(NpcPilot npcPilot)
        {
            if (this.currentState != 2) {
                x8 = this.currentState;
                goto L_20A2B28;
            }
            return 0;
            L_20A2B28:
            return ((x8 - 4) > 2 ? 1 : 0);
        }

        // RVA: 0x20A2B38 Offset: 0x20A2B38
        public void .ctor()
        {
            this.timeBeforeSearchTradeRoutes = 0x41200000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
