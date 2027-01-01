// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI
// TypeDefIndex: 1877
// ============================================================================
namespace Pixelfactor.IP.Engine.AI
{
    public static class AIGroupMinMoveSpeedCalculator
    {
        // ---- Methods ----

        // RVA: 0x2090ED0 Offset: 0x2090ED0
        public static float Calculate(Fleet fleet)
        {
            if ((*(0x3B0B84A) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                x20 = 0x3b0b000;
                goto L_2090F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B84A) = 1;
            x20 = 0x3b0b000;
            L_2090F54:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_20910C8;
            if (MEM64(fleet + 0x120) == 0) {
                x0 = MEM64(fleet + 0x120);
                goto L_20910C8;
            }
            if (MEM32(MEM64(fleet + 0x120) + 0x18) < 1) {
                x0 = MEM64(fleet + 0x120);
                goto L_209109C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            f9 = 0;
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(typeof(System.Math));
            L_2090FC0:
            f8 = f9;
            x24 = x19;
            L_2090FC8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_209108C;
            }
            if (x25 == 0) {
                x0 = t2;
                goto L_20910C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x25 + 0x20);
                goto L_2090FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x25 + 0x20);
            L_2090FF4:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2090FC8;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_20910D4;
            }
            if (MEM8(x19 + 0x12C) == 0) {
                f9 = 0;
                x0 = t3;
                goto L_2091058;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f9 = 0;
                x19 = MEM64(x19 + 0x100);
                goto L_209102C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f9 = 0;
            x19 = MEM64(x19 + 0x100);
            L_209102C:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2091058;
            }
            if (x19 == 0) {
                x0 = t4;
                goto L_20910CC;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.GetCurrentMaxSpeedConsideringDamage(x19, MEM64(x25 + 0x18));
            f9 = t5;
            L_2091058:
            if ((x24 & 1) == 0) {
                x19 = 1;
                goto L_2090FC0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2091070;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2091070:
            t6 = System.Math.Min(0, x1);
            f9 = t6;
            x19 = 1;
            goto L_2090FC0;
            L_209108C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20910A0;
            L_209109C:
            f8 = 0;
            L_20910A0:
            return x0;
            L_20910C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20910C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20910CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20910D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            goto L_2091108;
            L_2091108:
            if (x1 != 1) {
                x19 = x0;
                goto L_209113C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20910A0;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_209113C:
            x20 = 0;
            goto L_2091148;
            L_2091148:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2091160;
            _Unwind_Resume(x19);
            L_2091160:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
