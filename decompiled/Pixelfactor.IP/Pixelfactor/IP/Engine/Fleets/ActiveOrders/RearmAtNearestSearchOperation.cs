// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1868
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class RearmAtNearestSearchOperation : UnitSearchOperation
    {
        // ---- Fields ----
        private List<ShipHullType> <ShipHullTypes>k__BackingField; // 0xA8
        private Fleet <LocalFleet>k__BackingField; // 0xB0

        // ---- Methods ----

        // RVA: 0x208EE90 Offset: 0x208EE90
        public List<ShipHullType> get_ShipHullTypes()
        {
            return this.<ShipHullTypes>k__BackingField;
        }

        // RVA: 0x208EE98 Offset: 0x208EE98
        public void set_ShipHullTypes(List<ShipHullType> value)
        {
            this.<ShipHullTypes>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x208EEA0 Offset: 0x208EEA0
        public Fleet get_LocalFleet()
        {
            return this.<LocalFleet>k__BackingField;
        }

        // RVA: 0x208EEA8 Offset: 0x208EEA8
        public void set_LocalFleet(Fleet value)
        {
            this.<LocalFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x208EEB0 Offset: 0x208EEB0
        protected override void QueueUnitsInSector(Sector sector)
        {
            if ((*(0x3B0B839) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_208EF2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B839) = 1;
            L_208EF2C:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (sector == 0) goto L_208F0BC;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                goto L_208EFFC;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            L_208EF90:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_208EFF0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_208EFB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0b000;
            L_208EFB4:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsEquipmentTrader(x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208EF90;
            }
            local_18 = x21;
            IL2CPP_WRITE_BARRIER((sp + 0x18), x21);
            if (MEM64(this + 0x28) == 0) {
                x22 = MEM64(this + 0x28);
                goto L_208F0B4;
            }
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(MEM64(this + 0x28), x21);
            x22 = MEM64(this + 0x28);
            goto L_208EF90;
            L_208EFF0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_208EFFC:
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t5 == 0) goto L_208F098;
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t6;
            L_208F02C:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_208F08C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_208F050;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_208F050:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.IsEquipmentTrader(sector);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_208F02C;
            }
            local_18 = sector;
            IL2CPP_WRITE_BARRIER((sp + 0x18), sector);
            if (MEM64(this + 0x28) == 0) goto L_208F0B8;
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(MEM64(this + 0x28), sector);
            goto L_208F02C;
            L_208F08C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_208F098:
            return;
            L_208F0B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208F0B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208F0BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208F0E8;
            L_208F0E8:
            if (x1 != 1) {
                x21 = x0;
                goto L_208F11C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_208F098;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x21 = x0;
            L_208F11C:
            x19 = 0;
            goto L_208F128;
            L_208F128:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_208F190;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_208F174;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) {
                x22 = MEM64(t11);
                goto L_208EFFC;
            }
            il2cpp_helper_0xAF5570(MEM64(t11));
            x21 = x0;
            L_208F174:
            x22 = 0;
            goto L_208F180;
            L_208F180:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_208F198;
            L_208F190:
            _Unwind_Resume(x21);
            L_208F198:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208F1A4 Offset: 0x208F1A4
        protected override Nullable<float> ScoreUnit(Unit unit, float distance)
        {
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.IsRearmLocationValid(unit, this.<LocalFleet>k__BackingField, this.<ShipHullTypes>k__BackingField, MEM64(this + 0x88));
            if ((t1 & 1) == 0) goto L_208F1F4;
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ScoreUnit(this, unit, x2); // tail call
            L_208F1F4:
            return 0;
        }

        // RVA: 0x208F298 Offset: 0x208F298
        public void .ctor()
        {
        }
    }
}
