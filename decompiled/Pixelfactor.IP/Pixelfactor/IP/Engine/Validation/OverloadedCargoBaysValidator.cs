// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Validation
// TypeDefIndex: 1603
// ============================================================================
namespace Pixelfactor.IP.Engine.Validation
{
    public static class OverloadedCargoBaysValidator
    {
        // ---- Methods ----

        // RVA: 0x2021638 Offset: 0x2021638
        public static void Validate()
        {
            if ((*(0x3B0B4DE) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20216D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B4DE) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20216D4:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20216F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20216F4:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_2021714;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_2021714:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2021728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2021728:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202192C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_202192C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_2021788:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_202189C;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_2021918;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 1);
            if (t3 == 0) goto L_2021800;
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_20217D0:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20217EC;
            }
            Pixelfactor.IP.Engine.Validation.OverloadedCargoBaysValidator.ValidateUnit(local_18);
            goto L_20217D0;
            L_20217EC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_202191C;
            }
            x20 = 0;
            L_2021800:
            t6 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 2);
            if (t6 == 0) {
                x0 = t6;
                goto L_2021788;
            }
            t7 = System.Collections.Generic.HashSet<object>.GetEnumerator(t6);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            L_2021830:
            t8 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_202184C;
            }
            Pixelfactor.IP.Engine.Validation.OverloadedCargoBaysValidator.ValidateUnit(local_18);
            goto L_2021830;
            L_202184C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_2021788;
            x19 = 0;
            goto L_2021924;
            L_202189C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_20218A8:
            return;
            L_2021918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202191C:
            il2cpp_helper_0xAF5570(x20);
            L_2021924:
            il2cpp_helper_0xAF5570(x19);
            L_202192C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202196C;
            L_202196C:
            if (x1 != 1) goto L_2021998;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_20218A8;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_2021998:
            x19 = 0;
            x20 = x0;
            goto L_20219A8;
            L_20219A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_20219C0;
            _Unwind_Resume(x20);
            L_20219C0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20219CC Offset: 0x20219CC
        private static void ValidateUnit(Unit unit)
        {
            if ((*(0x3B0B4DF) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_2021A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Unit {0} Cargo bay is more than 5% overloaded. Load: {1} Capacity: {2}" /* string literal */);
            *(0x3B0B4DF) = 1;
            L_2021A2C:
            if (unit == 0) goto L_2021B44;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_2021A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_2021A5C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2021B28;
            if (x20 == 0) {
                x0 = t2;
                goto L_2021B44;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(x20);
            if (MEM32(x20 + 0x30) <= (t3 * *(0x2B43AB0))) goto L_2021B28;
            local_c = MEM32(x20 + 0x30);
            il2cpp_helper_0xB0EA88(typeof(float));
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(x20);
            local_8 = t4;
            il2cpp_helper_0xB0EA88(typeof(float));
            t5 = System.String.Format("Unit {0} Cargo bay is more than 5% overloaded. Load: {1} Capacity: {2}" /* string literal */, unit, x0, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t5;
                goto L_2021B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t5;
            L_2021B18:
            UnityEngine.Debug.LogError(x20, unit);
            L_2021B28:
            return;
            L_2021B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
