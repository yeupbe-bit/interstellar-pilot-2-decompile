// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Validation
// TypeDefIndex: 1598
// ============================================================================
namespace Pixelfactor.IP.Engine.Validation
{
    public static class DockedShipConsistencyValidator
    {
        // ---- Methods ----

        // RVA: 0x201F460 Offset: 0x201F460
        public static void Validate()
        {
            if ((*(0x3B0B4DA) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_201F4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B4DA) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_201F4C4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_201F4DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_201F4DC:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_201F4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_201F4FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_201F510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_201F510:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_201F5B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_201F5B4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_201F548:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_201F594;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_201F5B0;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 2);
            if (t3 == 0) goto L_201F578;
            Pixelfactor.IP.Engine.Validation.DockedShipConsistencyValidator.ValidateUnits(t3);
            L_201F578:
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 1);
            if (t4 == 0) {
                x0 = t4;
                goto L_201F548;
            }
            Pixelfactor.IP.Engine.Validation.DockedShipConsistencyValidator.ValidateUnits(t4);
            goto L_201F548;
            L_201F594:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_201F5A0:
            return;
            L_201F5B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201F5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201F5CC;
            L_201F5CC:
            if (x1 != 1) goto L_201F5FC;
            t5 = __cxa_begin_catch(x0);
            local_0 = MEM64(t5);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_201F5A0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            L_201F5FC:
            local_0 = 0;
            x19 = x0;
            goto L_201F60C;
            L_201F60C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (0 != 0) goto L_201F628;
            _Unwind_Resume(x19);
            L_201F628:
            il2cpp_helper_0xAF5570(0);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x201F634 Offset: 0x201F634
        private static void ValidateUnits(IEnumerable<Unit> units)
        {
            if ((*(0x3B0B4DB) & 1) != 0) {
                x0 = units;
                x19 = units;
                x20 = 0x3b0b000;
                goto L_201F758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Mismatch between number of unoccupied hangar bays {0} and hangar unoccupied count {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mismatch between number of units actually in hangar bays {0} and hangar docked count {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Docked unit {0} has a different dock unit ({1}) from the hangar" /* string literal */);
            *(0x3B0B4DB) = 1;
            x20 = 0x3b0b000;
            L_201F758:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (units == 0) goto L_201FD68;
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                goto L_201F7A4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_201F78C:
            if (MEM64(x10 - 0x8) == x1) goto L_201F7B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201F78C;
            }
            L_201F7A4:
            il2cpp_helper_0xB00148(units);
            goto L_201F7C0;
            L_201F7B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201F7C0:
            t1 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                goto L_201FD6C;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot("Docked unit {0} has a different dock unit ({1}) from the hangar" /* string literal */);
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x28 = &slot(typeof(UnityEngine.Debug));
            L_201F80C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_201F83C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201F824:
            if (MEM64(x10 - 0x8) == x1) goto L_201F84C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201F824;
            }
            L_201F83C:
            il2cpp_helper_0xB00148(x19);
            goto L_201F858;
            L_201F84C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201F858:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_201FC60;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_201F898;
            }
            x0 = t2;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201F880:
            if (MEM64(x10 - 0x8) == x1) goto L_201F8A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201F880;
            }
            L_201F898:
            il2cpp_helper_0xB00148(x19);
            goto L_201F8B4;
            L_201F8A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201F8B4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t3;
                goto L_201F8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t3;
            L_201F8DC:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_201F8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_201F8FC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_201F80C;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_201FD44;
            }
            if (MEM64(x20 + 0x30) == 0) {
                x0 = MEM64(x20 + 0x30);
                goto L_201FD48;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x30));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t6;
            L_201F940:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_201F9D0;
            }
            if (x22 == 0) {
                x0 = t7;
                goto L_201FBE4;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t8;
                goto L_201F978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t8;
            L_201F978:
            t9 = UnityEngine.Object.op_Inequality(x23, x21);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_201F940;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(x22);
            t11 = System.String.Format(MEM64(x25), x22, t10);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t11;
                goto L_201F9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t11;
            L_201F9C0:
            UnityEngine.Debug.LogError(x22);
            goto L_201F940;
            L_201F9D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (0 != 0) {
                x22 = 0;
                goto L_201FD50;
            }
            if (6 == 6) {
                x22 = 0;
                goto L_201F9FC;
            }
            if (6 != 0) goto L_201FC60;
            x22 = 0;
            L_201F9FC:
            if (MEM64(x20 + 0x20) == 0) {
                x0 = MEM64(x20 + 0x20);
                goto L_201FD4C;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t12;
            x23 = 0;
            x27 = 0;
            L_201FA30:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_201FA80;
            }
            if (local_18 == 0) {
                x0 = t13;
                goto L_201FBEC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(local_18 + 0x20);
                goto L_201FA5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(local_18 + 0x20);
            L_201FA5C:
            t14 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_201FA78;
            }
            x0 = t14;
            x27 = (x27 + 1);
            goto L_201FA30;
            L_201FA78:
            x23 = (x23 + 1);
            goto L_201FA30;
            L_201FA80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_201FD58;
            }
            if (10 == 10) goto L_201FAAC;
            if (10 != 0) goto L_201FC60;
            L_201FAAC:
            t15 = Pixelfactor.IP.Engine.UnitHangar.get_DockedUnitCount(x20);
            if (t15 == x27) {
                x0 = t15;
                goto L_201FB40;
            }
            local_8 = x27;
            il2cpp_helper_0xB0EA88(typeof(int));
            t16 = Pixelfactor.IP.Engine.UnitHangar.get_DockedUnitCount(x20);
            local_4 = t16;
            il2cpp_helper_0xB0EA88(typeof(int));
            t17 = System.String.Format("Mismatch between number of units actually in hangar bays {0} and hangar docked count {1}" /* string literal */, x0, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t17;
                goto L_201FB34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t17;
            L_201FB34:
            UnityEngine.Debug.LogError(x21);
            L_201FB40:
            if (MEM64(x20 + 0x28) == 0) goto L_201FD60;
            if (x23 == MEM32(MEM64(x20 + 0x28) + 0x18)) {
                x22 = &slot(typeof(System.Collections.IEnumerator));
                x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
                goto L_201F80C;
            }
            local_8 = x23;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (MEM64(x20 + 0x28) == 0) goto L_201FD64;
            local_4 = MEM32(MEM64(x20 + 0x28) + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            t18 = System.String.Format("Mismatch between number of unoccupied hangar bays {0} and hangar unoccupied count {1}" /* string literal */, x0, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t18;
                x22 = &slot(typeof(System.Collections.IEnumerator));
                x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
                goto L_201FBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t18;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            L_201FBD4:
            UnityEngine.Debug.LogError(x20);
            goto L_201F80C;
            L_201FBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201FD44;
            L_201FBEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201FD44;
            L_201FC60:
            x20 = 0;
            L_201FC64:
            if (x19 == 0) goto L_201FCC8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_201FCA0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201FC88:
            if (MEM64(x10 - 0x8) == x1) goto L_201FCB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201FC88;
            }
            L_201FCA0:
            il2cpp_helper_0xB00148(x19);
            goto L_201FCBC;
            L_201FCB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201FCBC:
            t19 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_201FCC8:
            if (x20 != 0) goto L_201FD70;
            return;
            L_201FD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201FD48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201FD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201FD50:
            il2cpp_helper_0xAF5570(x22);
            L_201FD58:
            il2cpp_helper_0xAF5570(x22);
            L_201FD60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201FD64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201FD68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201FD6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201FD70:
            il2cpp_helper_0xAF5570(x20);
            goto L_201FDF4;
            L_201FDF4:
            if (x1 != 1) {
                x21 = x0;
                goto L_201FE14;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            x0 = t21;
            x20 = MEM64(t20);
            goto L_201FC64;
            L_201FE14:
            if (x19 == 0) {
                x20 = 0;
                goto L_201FE7C;
            }
            x20 = 0;
            L_201FE1C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_201FE54;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201FE3C:
            if (MEM64(x10 - 0x8) == x1) goto L_201FE64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201FE3C;
            }
            L_201FE54:
            il2cpp_helper_0xB00148(x19);
            goto L_201FE70;
            L_201FE64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201FE70:
            t22 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_201FE7C:
            if (x20 != 0) goto L_201FE88;
            _Unwind_Resume(x21);
            L_201FE88:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_201FE1C;
            }
            x21 = x0;
            goto L_201FE7C;
        }
    }
}
