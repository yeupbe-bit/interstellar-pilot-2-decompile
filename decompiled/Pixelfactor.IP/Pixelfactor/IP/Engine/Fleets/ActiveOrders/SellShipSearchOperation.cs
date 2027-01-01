// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1870
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class SellShipSearchOperation : UnitSearchOperation
    {
        // ---- Fields ----
        private List<ShipHullType> <ShipHullTypes>k__BackingField; // 0xA8
        private Fleet <LocalFleet>k__BackingField; // 0xB0

        // ---- Methods ----

        // RVA: 0x208FB38 Offset: 0x208FB38
        public List<ShipHullType> get_ShipHullTypes()
        {
            return this.<ShipHullTypes>k__BackingField;
        }

        // RVA: 0x208FB40 Offset: 0x208FB40
        public void set_ShipHullTypes(List<ShipHullType> value)
        {
            this.<ShipHullTypes>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x208FB48 Offset: 0x208FB48
        public Fleet get_LocalFleet()
        {
            return this.<LocalFleet>k__BackingField;
        }

        // RVA: 0x208FB50 Offset: 0x208FB50
        public void set_LocalFleet(Fleet value)
        {
            this.<LocalFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x208FB58 Offset: 0x208FB58
        protected override void QueueUnitsInSector(Sector sector)
        {
            if ((*(0x3B0B83C) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_208FBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            *(0x3B0B83C) = 1;
            L_208FBD4:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (sector == 0) goto L_208FD9C;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x25 = &slot(typeof(UnityEngine.Object));
                x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                goto L_208FCBC;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            L_208FC38:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_208FCB0;
            }
            if (0x3b0b000 == 0) {
                x0 = t3;
                goto L_208FD8C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(0x3b0b000);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                x22 = t4;
                goto L_208FC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0b000;
            x22 = t4;
            L_208FC70:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_208FC38;
            }
            local_18 = x21;
            IL2CPP_WRITE_BARRIER((sp + 0x18), x21);
            if (MEM64(this + 0x28) == 0) {
                x22 = MEM64(this + 0x28);
                goto L_208FD94;
            }
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(MEM64(this + 0x28), x21);
            x22 = MEM64(this + 0x28);
            goto L_208FC38;
            L_208FCB0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_208FCBC:
            t6 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t6 == 0) goto L_208FD70;
            t7 = System.Collections.Generic.HashSet<object>.GetEnumerator(t6);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t7;
            L_208FCEC:
            t8 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_208FD64;
            }
            if (sector == 0) {
                x0 = t8;
                goto L_208FD90;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(sector);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t9;
                goto L_208FD24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t9;
            L_208FD24:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_208FCEC;
            }
            local_18 = sector;
            IL2CPP_WRITE_BARRIER((sp + 0x18), sector);
            if (MEM64(this + 0x28) == 0) goto L_208FD98;
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(MEM64(this + 0x28), sector);
            goto L_208FCEC;
            L_208FD64:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_208FD70:
            return;
            L_208FD8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208FD90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208FD94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208FD98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208FD9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208FDD0;
            L_208FDD0:
            if (x1 != 1) {
                x21 = x0;
                goto L_208FE04;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_208FD70;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x21 = x0;
            L_208FE04:
            x19 = 0;
            goto L_208FE10;
            L_208FE10:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_208FE78;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_208FE5C;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) {
                x22 = MEM64(t13);
                goto L_208FCBC;
            }
            il2cpp_helper_0xAF5570(MEM64(t13));
            x21 = x0;
            L_208FE5C:
            x22 = 0;
            goto L_208FE68;
            L_208FE68:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_208FE80;
            L_208FE78:
            _Unwind_Resume(x21);
            L_208FE80:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208FE8C Offset: 0x208FE8C
        protected override Nullable<float> ScoreUnit(Unit unit, float distance)
        {
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.IsShipTraderValid(unit, this.<LocalFleet>k__BackingField, this.<ShipHullTypes>k__BackingField, MEM64(this + 0x88));
            if ((t1 & 1) == 0) goto L_208FEDC;
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ScoreUnit(this, unit, x2); // tail call
            L_208FEDC:
            return 0;
        }

        // RVA: 0x208FEF0 Offset: 0x208FEF0
        public void .ctor()
        {
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ctor(this); // tail call
            return;
        }
    }
}
