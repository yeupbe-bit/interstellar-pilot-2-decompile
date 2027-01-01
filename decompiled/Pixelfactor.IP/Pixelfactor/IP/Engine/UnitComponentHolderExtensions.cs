// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1207
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class UnitComponentHolderExtensions
    {
        // ---- Methods ----

        // RVA: 0x1F5ACC0 Offset: 0x1F5ACC0
        public static string GetClassAndName(UnitComponentHolder unitComponentHolder, bool shortName = False)
        {
            if ((*(0x3B0ADFC) & 1) != 0) {
                x0 = unitComponentHolder;
                x1 = shortName;
                x19 = unitComponentHolder;
                x20 = shortName;
                goto L_1F5AD08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("class " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} {1}\"{2}\"" /* string literal */);
            *(0x3B0ADFC) = 1;
            L_1F5AD08:
            if (unitComponentHolder == 0) goto L_1F5ADB0;
            if (MEM64(unitComponentHolder + 0x188) == 0) {
                x0 = MEM64(unitComponentHolder + 0x188);
                goto L_1F5ADB0;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(unitComponentHolder + 0x188));
            if (t1 != 1) goto L_1F5AD34;
            t2 = System.String.IsNullOrEmpty(MEM64(unitComponentHolder + 0x168));
            if ((t2 & 1) == 0) goto L_1F5AD50;
            L_1F5AD34:
            if (MEM64(unitComponentHolder + 0x188) == 0) {
                x0 = MEM64(unitComponentHolder + 0x188);
                goto L_1F5ADB0;
            }
            return Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(MEM64(unitComponentHolder + 0x188), 0); // tail call
            L_1F5AD50:
            if (MEM64(unitComponentHolder + 0x188) == 0) {
                x0 = MEM64(unitComponentHolder + 0x188);
                goto L_1F5ADB0;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(MEM64(unitComponentHolder + 0x188), 0);
            if ((shortName & 1) == 0) {
                x8 = "{0} {1}\"{2}\"" /* string literal */;
                goto L_1F5AD8C;
            }
            x8 = "{0} {1}\"{2}\"" /* string literal */;
            x9 = MEM64(typeof(string) + 0xB8);
            goto L_1F5AD94;
            L_1F5AD8C:
            x9 = &slot("class " /* string literal */);
            L_1F5AD94:
            return System.String.Format(x8, t3, MEM64(x9), MEM64(unitComponentHolder + 0x168)); // tail call
            L_1F5ADB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5ADB4 Offset: 0x1F5ADB4
        public static bool AnyComponentDamaged(UnitComponentHolder unitComponentHolder)
        {
            if ((*(0x3B0ADFD) & 1) != 0) {
                x0 = unitComponentHolder;
                x19 = unitComponentHolder;
                goto L_1F5AE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADFD) = 1;
            L_1F5AE08:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unitComponentHolder == 0) goto L_1F5AEA4;
            if (MEM64(unitComponentHolder + 0x190) == 0) {
                x0 = MEM64(unitComponentHolder + 0x190);
                goto L_1F5AEA4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(unitComponentHolder + 0x190));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F5AE40:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5AE70;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F5AEA0;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsDamaged(0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F5AE40;
            }
            x0 = t3;
            x20 = 1;
            x21 = 4;
            goto L_1F5AE78;
            L_1F5AE70:
            x20 = 0;
            x21 = 5;
            L_1F5AE78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F5AE84:
            return ((x21 == 4 ? 1 : 0) & x20);
            L_1F5AEA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5AEA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5AEB0;
            L_1F5AEB0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5AEEC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F5AEF4;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1F5AE84;
            L_1F5AEEC:
            x20 = 0;
            goto L_1F5AF00;
            L_1F5AEF4:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5AF00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F5AF20;
            _Unwind_Resume(x19);
            L_1F5AF20:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5AF2C Offset: 0x1F5AF2C
        public static bool AnyComponentDamaged(UnitComponentHolder unitComponentHolder, float damageNormalizedThreshold)
        {
            if ((*(0x3B0ADFE) & 1) != 0) {
                f8 = f0;
                x0 = unitComponentHolder;
                x1 = damageNormalizedThreshold;
                x19 = unitComponentHolder;
                goto L_1F5AF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADFE) = 1;
            f8 = f0;
            L_1F5AF88:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unitComponentHolder == 0) goto L_1F5B02C;
            if (MEM64(unitComponentHolder + 0x190) == 0) {
                x0 = MEM64(unitComponentHolder + 0x190);
                goto L_1F5B02C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(unitComponentHolder + 0x190));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F5AFC0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5AFF4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F5B028;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(0);
            if (t3 <= f8) goto L_1F5AFC0;
            x20 = 1;
            x21 = 4;
            goto L_1F5AFFC;
            L_1F5AFF4:
            x20 = 0;
            x21 = 5;
            L_1F5AFFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F5B008:
            return ((x21 == 4 ? 1 : 0) & x20);
            L_1F5B028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5B02C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5B038;
            L_1F5B038:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5B074;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F5B07C;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1F5B008;
            L_1F5B074:
            x20 = 0;
            goto L_1F5B088;
            L_1F5B07C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5B088:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F5B0A8;
            _Unwind_Resume(x19);
            L_1F5B0A8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5B0B4 Offset: 0x1F5B0B4
        public static float GetShieldHealthNormalized(UnitComponentHolder unitComponentHolder)
        {
            if ((*(0x3B0ADFF) & 1) != 0) {
                x0 = unitComponentHolder;
                x19 = unitComponentHolder;
                goto L_1F5B0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADFF) = 1;
            L_1F5B0E0:
            if (unitComponentHolder == 0) goto L_1F5B13C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(unitComponentHolder + 0x158);
                goto L_1F5B100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(unitComponentHolder + 0x158);
            L_1F5B100:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F5B12C;
            }
            if (x19 == 0) {
                x0 = t1;
                goto L_1F5B13C;
            }
            return Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetNormalizedShieldCharge(x19); // tail call
            L_1F5B12C:
            return x0;
            L_1F5B13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
