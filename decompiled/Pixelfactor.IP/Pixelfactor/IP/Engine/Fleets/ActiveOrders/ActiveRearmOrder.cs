// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1857
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveRearmOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        protected bool rearmHasInsufficientCredits; // 0x4C
        private Unit currentRearmLocation; // 0x50
        public RearmOrder RearmOrder; // 0x58
        private ActiveRearmFleetOrderState state; // 0x60
        private const float attemptRearmInterval = 3;
        private float nextAttemptRearmTime; // 0x64
        private int totalSpendOnRearming; // 0x68

        // ---- Methods ----

        // RVA: 0x2088CC0 Offset: 0x2088CC0
        protected override void onInit()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onInit(this); // tail call
            return;
        }

        // RVA: 0x2089820 Offset: 0x2089820
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B812) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                goto L_208984C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B812) = 1;
            L_208984C:
            if (this.state == 2) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_2089944;
            }
            if (this.state == 1) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_20898CC;
            }
            if (this.state != 0) goto L_20899AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.currentRearmLocation;
                goto L_2089880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.currentRearmLocation;
            L_2089880:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20899B8;
            t2 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.IsRearmLocationValid(this, this.currentRearmLocation);
            if ((t2 & 1) == 0) goto L_20899B8;
            if (this.state == 1) goto L_20899AC;
            this.state = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(this, 0);
            goto L_208993C;
            L_20898CC:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x20 = this.currentRearmLocation;
                goto L_20898E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x20 = this.currentRearmLocation;
            L_20898E0:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_20899B8;
            t4 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.IsRearmLocationValid(this, this.currentRearmLocation);
            if ((t4 & 1) == 0) goto L_20899B8;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20899D4;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), this.currentRearmLocation);
            if ((t5 & 1) == 0) goto L_20899AC;
            if (this.state == 2) goto L_20899AC;
            this.state = 2;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            L_208993C:
            this.rearmHasInsufficientCredits = 0;
            goto L_20899AC;
            L_2089944:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x20 = this.currentRearmLocation;
                goto L_2089958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x20 = this.currentRearmLocation;
            L_2089958:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20899B8;
            t7 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.IsRearmLocationValid(this, this.currentRearmLocation);
            if ((t7 & 1) == 0) goto L_20899B8;
            t8 = UnityEngine.Time.get_time();
            if (t8 <= this.nextAttemptRearmTime) goto L_20899AC;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.AttemptRearm(this);
            t9 = UnityEngine.Time.get_time();
            this.nextAttemptRearmTime = (t9 + ?);
            L_20899AC:
            return;
            L_20899B8:
            goto MEM64(MEM64(this) + 0x388); // indirect jump / switch
            L_20899D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089DA0 Offset: 0x2089DA0
        private void AttemptRearm()
        {
            if ((*(0x3B0B813) & 1) != 0) {
                x19 = this;
                goto L_2089E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<RearmItem, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper));
            *(0x3B0B813) = 1;
            L_2089E48:
            local_28 = 0;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208A0E0;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), this.currentRearmLocation);
            if ((t1 & 1) == 0) goto L_208A100;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_208A0E0;
            }
            f10 = ?;
            x20 = 0;
            x24 = 0;
            x25 = &slot(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.Dequeue()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper));
            x27 = &slot(methodof(System.Nullable<int>.get_Value()));
            x28 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            x8 = MEM64(this + 0x38);
            L_2089EA0:
            if (MEM64(x8 + 0x120) == 0) {
                x0 = MEM64(x8 + 0x120);
                goto L_208A0E0;
            }
            if (x20 >= MEM32(MEM64(x8 + 0x120) + 0x18)) goto L_208A0E4;
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x120), x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_208A0E0;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = MEM64(t2 + 0x18);
                x22 = t2;
                goto L_2089EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = MEM64(t2 + 0x18);
            x22 = t2;
            L_2089EDC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_208A0D4;
            }
            if (this.RearmOrder == 0) {
                x0 = t3;
                goto L_208A0E0;
            }
            if (MEM32(this.RearmOrder + 0x58) <= 0) {
                x0 = t3;
                goto L_208A0D4;
            }
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                goto L_208A0E0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x22 + 0x18));
            if (t4 == 0) {
                x0 = t4;
                goto L_208A0E0;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t4);
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(t4);
            if (x21 == 0) goto L_208A0E0;
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x21);
            if (t7 == 0) {
                x0 = t7;
                goto L_208A0E0;
            }
            if ((t5 < 0 ? t5 : ((MEM32(this.RearmOrder + 0x58) * t6) - MEM32(t7 + 0x34))) <= f10) {
                x0 = t7;
                goto L_208A0D4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f8 = (t5 < 0 ? t5 : ((MEM32(this.RearmOrder + 0x58) * t6) - MEM32(t7 + 0x34)));
                goto L_2089F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f8 = (t5 < 0 ? t5 : ((MEM32(this.RearmOrder + 0x58) * t6) - MEM32(t7 + 0x34)));
            L_2089F78:
            Pixelfactor.IP.Engine.Fleets.RearmHelper.PopulateRearmItems(x21, x1);
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
                goto L_208A0E0;
            }
            if (MEM32(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
                goto L_208A0D4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
                x8 = MEM64(x26);
                goto L_2089FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
                goto L_208A0E0;
            }
            x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
            x8 = MEM64(MEM64(x26) + 0xB8);
            L_2089FBC:
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.Dequeue(x0);
            t8 = Pixelfactor.IP.Engine.Fleets.RearmHelper.GetCostToRearmUnit(x21, this.currentRearmLocation, x23);
            local_28 = t8;
            if ((t8 & 0xff) == 0) {
                x0 = t8;
                goto L_208A0D4;
            }
            t9 = System.Nullable<int>.get_Value((sp + 0x28));
            t10 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.IsAffordableConsideringReserve(this, t9);
            if ((t10 & 1) == 0) {
                x0 = t10;
                x24 = (x24 + 1);
                goto L_208A0B8;
            }
            local_c = (x24 + 1);
            t11 = System.Nullable<int>.get_Value((sp + 0x28));
            t12 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_CreditsSource(this);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                x24 = this.currentRearmLocation;
                x25 = t11;
                x26 = t12;
                x27 = x26;
                goto L_208A050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            x24 = this.currentRearmLocation;
            x25 = t11;
            x26 = t12;
            x27 = x26;
            L_208A050:
            Pixelfactor.IP.Engine.Fleets.RearmHelper.PerformRearmAndApplyTransaction(x21, x24, x23, x22, x25);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208A0E0;
            }
            Pixelfactor.IP.Engine.Fleet.InvalidateCargoUsageStats(MEM64(this + 0x38));
            t13 = System.Nullable<int>.get_Value((sp + 0x28));
            this.totalSpendOnRearming = (t13 + this.totalSpendOnRearming);
            x0 = t13;
            x25 = &slot(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.Dequeue()));
            x26 = x27;
            x27 = &slot(methodof(System.Nullable<int>.get_Value()));
            goto L_208A0D4;
            L_208A0B8:
            this.rearmHasInsufficientCredits = 1;
            if (this.RearmOrder == 0) goto L_208A0E0;
            if (MEM32(this.RearmOrder + 0x54) == 1) goto L_208A128;
            L_208A0D4:
            if (MEM64(this + 0x38) != 0) {
                x20 = (x20 + 1);
                x8 = MEM64(this + 0x38);
                goto L_2089EA0;
            }
            L_208A0E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208A0E4:
            if (x24 != 0) goto L_208A100;
            t14 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            L_208A100:
            return;
            L_208A128:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, 0);
            goto L_208A100;
        }

        // RVA: 0x208A13C Offset: 0x208A13C
        private float GetDesiredEquipmentUsage01(Unit unit)
        {
            if (this.RearmOrder == 0) {
                x0 = this;
                x1 = unit;
                goto L_208A154;
            }
            return this;
            L_208A154:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x208A158 Offset: 0x208A158
        public static float GetDesiredEquipmentUsage01(float usage)
        {
            return usage;
        }

        // RVA: 0x2088DF0 Offset: 0x2088DF0
        protected virtual void OnRearmLocationNullOrInvalid()
        {
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.set_CurrentRearmLocation(this, 0);
            if (this.state == 0) goto L_2088E1C;
            this.state = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            this.rearmHasInsufficientCredits = 0;
            L_2088E1C:
            return;
        }

        // RVA: 0x208A15C Offset: 0x208A15C
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B814) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_208A190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B814) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_208A190:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.resetTargetPosition(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentRearmLocation;
                goto L_208A1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentRearmLocation;
            L_208A1B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_208A1F4;
            t2 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.IsRearmLocationValid(this, this.currentRearmLocation);
            if ((t2 & 1) == 0) goto L_208A1F4;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208A200;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, this.currentRearmLocation); // tail call
            return;
            L_208A1F4:
            return;
            L_208A200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089D78 Offset: 0x2089D78
        public bool IsRearmLocationValid(Unit locationUnit)
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = this;
                x1 = locationUnit;
                goto L_2089D9C;
            }
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.IsRearmLocationValid(locationUnit, MEM64(this + 0x38), MEM64(MEM64(this + 0x38) + 0xB0), MEM64(MEM64(this + 0x38) + 0x148)); // tail call
            L_2089D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208A204 Offset: 0x208A204
        public static bool IsRearmLocationValid(Unit unit, Fleet localFleet, List<ShipHullType> localFleetHullTypes, Faction localFaction)
        {
            if ((*(0x3B0B815) & 1) != 0) {
                x1 = localFleet;
                x19 = localFleetHullTypes;
                x2 = localFleetHullTypes;
                x20 = unit;
                x21 = localFaction;
                x22 = localFleet;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = localFaction;
                goto L_208A258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B815) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_208A258:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_208A268;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_208A268:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_208A39C;
            if (unit == 0) {
                x0 = t1;
                goto L_208A3BC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockableAndNotDocked(unit);
            if ((t2 & 1) == 0) goto L_208A39C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_208A2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_208A2A8:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsEquipmentTrader(unit);
            if ((t3 & 1) == 0) goto L_208A39C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_208A2C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_208A2C8:
            t4 = UnityEngine.Object.op_Inequality(localFleet, 0);
            if ((t4 & 1) == 0) goto L_208A348;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_208A2EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_208A2EC:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t5;
                goto L_208A310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t5;
            L_208A310:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) goto L_208A348;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_208A334;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_208A334:
            t7 = UnityEngine.Object.op_Equality(x23, localFleet);
            if ((t7 & 1) != 0) goto L_208A39C;
            L_208A348:
            t8 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchHelper.HasGoodRelationsWithUnitToDock(unit, localFaction);
            if ((t8 & 1) == 0) goto L_208A39C;
            if (localFleetHullTypes == 0) goto L_208A3B4;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_208A370;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_208A370:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(unit);
            if (t9 == 0) {
                x0 = t9;
                goto L_208A3BC;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangarIgnoreOccupancy(t9, localFleetHullTypes); // tail call
            L_208A39C:
            x0 = 0;
            L_208A3A0:
            return x0;
            L_208A3B4:
            x0 = 1;
            goto L_208A3A0;
            L_208A3BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208A3C0 Offset: 0x208A3C0
        private bool HasGoodRelationsWithRearmLocation(Unit unit)
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = this;
                x1 = unit;
                goto L_208A3E0;
            }
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchHelper.HasGoodRelationsWithUnitToDock(unit, MEM64(MEM64(this + 0x38) + 0x148)); // tail call
            L_208A3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208A3E4 Offset: 0x208A3E4
        public Unit get_CurrentRearmLocation()
        {
            return this.currentRearmLocation;
        }

        // RVA: 0x2088CC8 Offset: 0x2088CC8
        public void set_CurrentRearmLocation(Unit value)
        {
            if ((*(0x3B0B816) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2088D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B816) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2088D04:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x50);
                x22 = this.currentRearmLocation;
                goto L_2088D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x50);
            x22 = this.currentRearmLocation;
            L_2088D1C:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2088D8C;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_2088D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_2088D54:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2088D74;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            L_2088D74:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_2088D8C:
            return;
        }

        // RVA: 0x208A3EC Offset: 0x208A3EC
        public ActiveRearmFleetOrderState get_State()
        {
            return this.state;
        }

        // RVA: 0x2089B44 Offset: 0x2089B44
        public void set_State(ActiveRearmFleetOrderState value)
        {
            if (this.state == value) goto L_2089B94;
            this.state = value;
            if (value == 0) {
                x19 = this;
                goto L_2089B84;
            }
            if (value == 2) goto L_2089B84;
            if (value != 1) goto L_2089B90;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(this, 0);
            goto L_2089B90;
            L_2089B84:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            L_2089B90:
            this.rearmHasInsufficientCredits = 0;
            L_2089B94:
            return;
        }

        // RVA: 0x208A3F4 Offset: 0x208A3F4
        public override DockedPreference GetPreferToDockWhenIdle()
        {
            if (this.state != 2) goto L_208A408;
            return 2;
            L_208A408:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetPreferToDockWhenIdle(2); // tail call
        }

        // RVA: 0x208A410 Offset: 0x208A410
        public override bool RequestUndock(NpcPilot npcPilot)
        {
            return (this.state != 2 ? 1 : 0);
        }

        // RVA: 0x2088F64 Offset: 0x2088F64
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
