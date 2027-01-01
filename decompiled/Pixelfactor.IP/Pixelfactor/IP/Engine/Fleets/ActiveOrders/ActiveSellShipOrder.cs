// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1859
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public abstract class ActiveSellShipOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private Unit shipTrader; // 0x50
        private float nextAttemptSellShips; // 0x58

        // ---- Methods ----

        // RVA: 0x208A884 Offset: 0x208A884
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B81B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_208A8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B81B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_208A8B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.shipTrader;
                goto L_208A8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.shipTrader;
            L_208A8CC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_208A900;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208A90C;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, this.shipTrader); // tail call
            return;
            L_208A900:
            return;
            L_208A90C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089280 Offset: 0x2089280
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B81C) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_2089314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B81C) = 1;
            f8 = f0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_2089314:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.tick(this, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = (this + 0x50);
                x21 = this.shipTrader;
                goto L_2089344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = (this + 0x50);
            x21 = this.shipTrader;
            L_2089344:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_208951C;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(this, 0);
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextAttemptSellShips) goto L_208951C;
            if (MEM64(this + 0x38) == 0) {
                x1 = MEM64(this + 0x38);
                goto L_2089554;
            }
            t3 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.IsShipTraderValid(MEM64(x20), MEM64(this + 0x38), MEM64(MEM64(this + 0x38) + 0xB0), MEM64(MEM64(this + 0x38) + 0x148));
            if ((t3 & 1) == 0) goto L_208950C;
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_2089554;
            }
            if (MEM64(MEM64(this + 0x38) + 0x128) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x128);
                goto L_2089554;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x38) + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20893E4:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20894E8;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_208954C;
            }
            if (MEM64(x21 + 0x188) == 0) {
                x0 = MEM64(x21 + 0x188);
                goto L_2089550;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDocked(MEM64(x21 + 0x188));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20893E4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x188);
                goto L_2089424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x21 + 0x188);
            L_2089424:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x22);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t7;
                x23 = MEM64(x20);
                goto L_2089448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t7;
            x23 = MEM64(x20);
            L_2089448:
            t8 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20893E4;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t8;
                goto L_2089558;
            }
            if (MEM64(MEM64(this + 0x38) + 0x128) == 0) {
                x0 = t8;
                goto L_208955C;
            }
            if (MEM32(MEM64(MEM64(this + 0x38) + 0x128) + 0x18) != 1) {
                x20 = MEM64(x20);
                x22 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2089498;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            x20 = MEM64(x20);
            x22 = MEM64(MEM64(this + 0x38) + 0x148);
            L_2089498:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.SellShip(x21, x20, x22);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_20894BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(this + 0x38);
            L_20894BC:
            t10 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t10 & 1) != 0) {
                x0 = t10;
                goto L_208953C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t10;
                goto L_2089560;
            }
            if (MEM64(MEM64(this + 0x38) + 0x128) == 0) {
                x0 = t10;
                goto L_2089564;
            }
            if (MEM32(MEM64(MEM64(this + 0x38) + 0x128) + 0x18) == 0) {
                x0 = t10;
                goto L_208953C;
            }
            x0 = t10;
            L_20894E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20894F4:
            t11 = UnityEngine.Time.get_time();
            this.nextAttemptSellShips = (t11 + ?);
            goto L_208951C;
            L_208950C:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_208951C:
            return;
            L_208953C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_208951C;
            L_208954C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2089550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2089554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2089558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208955C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2089560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2089564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20895A4;
            L_20895A4:
            if (x1 != 1) {
                x20 = x0;
                goto L_20895D8;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_20894F4;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x20 = x0;
            L_20895D8:
            x21 = 0;
            goto L_20895E4;
            L_20895E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20895FC;
            _Unwind_Resume(x20);
            L_20895FC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208A910 Offset: 0x208A910
        private static void SellShip(UnitComponentHolder ship, Unit dock, Faction ourFaction)
        {
            if ((*(0x3B0B81D) & 1) != 0) {
                x1 = dock;
                x19 = ship;
                x2 = ourFaction;
                x20 = dock;
                x21 = ourFaction;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_208A968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B81D) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_208A968:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_208A978;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_208A978:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_208A998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_208A998:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_208A9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_208A9AC:
            if (ship == 0) goto L_208AB28;
            if (dock == 0) goto L_208AB28;
            t1 = Pixelfactor.IP.Engine.ShipTrade.ShipTradeHelper.GetTradeInCost(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(ship + 0x188), ourFaction, MEM64(dock + 0xA8));
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(ship);
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), 1);
            if (ourFaction == 0) goto L_208AB28;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.RegisterNormalTradeWithFaction(ourFaction, dock, MEM64(dock + 0xA8), 2, 0, t2, 0, 0);
            if (MEM64(ship + 0x188) == 0) {
                x0 = MEM64(ship + 0x188);
                goto L_208AB28;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(ship + 0x188));
            if ((t3 & 1) == 0) goto L_208AAFC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_208AA58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_208AA58:
            if (MEM8(x26 + 0x7FB) != 0) goto L_208AA74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_208AA74:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_208AA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_208AA88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_208AB28;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_208AB28;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_208AB28;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48), dock);
            if (MEM8(x26 + 0x7FB) != 0) goto L_208AACC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_208AACC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_208AAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_208AAE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_208AB28;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) == 0) goto L_208AB28;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) + 0x18) = 1;
            L_208AAFC:
            if (MEM64(ship + 0x188) == 0) {
                x0 = MEM64(ship + 0x188);
                goto L_208AB28;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(MEM64(ship + 0x188));
            return;
            L_208AB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089098 Offset: 0x2089098
        public static bool IsShipTraderValid(Unit unit, Fleet localFleet, List<ShipHullType> localFleetHullTypes, Faction localFaction)
        {
            if ((*(0x3B0B81E) & 1) != 0) {
                x1 = localFleet;
                x19 = localFleetHullTypes;
                x2 = localFleetHullTypes;
                x20 = unit;
                x21 = localFaction;
                x22 = localFleet;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = localFaction;
                goto L_20890EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B81E) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20890EC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20890FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20890FC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_208925C;
            if (unit == 0) {
                x0 = t1;
                goto L_208927C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(unit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t2;
                goto L_2089138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t2;
            L_2089138:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_208925C;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDockableAndNotDocked(unit);
            if ((t4 & 1) == 0) goto L_208925C;
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t5 != 1) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2089208;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2089188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2089188:
            t6 = UnityEngine.Object.op_Inequality(localFleet, 0);
            if ((t6 & 1) == 0) goto L_2089208;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20891AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20891AC:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t7;
                goto L_20891D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t7;
            L_20891D0:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) goto L_2089208;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20891F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20891F4:
            t9 = UnityEngine.Object.op_Equality(x23, localFleet);
            if ((t9 & 1) != 0) goto L_208925C;
            L_2089208:
            t10 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchHelper.HasGoodRelationsWithUnitToDock(unit, localFaction);
            if ((t10 & 1) == 0) goto L_208925C;
            if (localFleetHullTypes == 0) goto L_2089274;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2089230;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2089230:
            t11 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(unit);
            if (t11 == 0) {
                x0 = t11;
                goto L_208927C;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangarIgnoreOccupancy(t11, localFleetHullTypes); // tail call
            L_208925C:
            x0 = 0;
            L_2089260:
            return x0;
            L_2089274:
            x0 = 1;
            goto L_2089260;
            L_208927C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208AB2C Offset: 0x208AB2C
        public Unit get_ShipTrader()
        {
            return this.shipTrader;
        }

        // RVA: 0x208AB34 Offset: 0x208AB34
        public void set_ShipTrader(Unit value)
        {
            this.shipTrader = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x2089618 Offset: 0x2089618
        protected void .ctor()
        {
            this.nextAttemptSellShips = 0x3f800000;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
