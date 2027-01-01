// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 951
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public class UnitMassiveCargoLoadout : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1EC42E4 Offset: 0x1EC42E4
        public void Apply()
        {
            if ((*(0x3B0A845) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                goto L_1EC4364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            *(0x3B0A845) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1EC4364:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EC4390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1EC4390:
            if (*(0x3B067FB) != 0) goto L_1EC43B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC43B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC43C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC43C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC4464;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                goto L_1EC4464;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            L_1EC43FC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EC4438;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_1EC445C;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t3;
                goto L_1EC4460;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0xC8);
                goto L_1EC4458;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(MEM64(MEM64(x19 + 0x88) + 0xC8), 0, 0x3e7, 1);
            x0 = t4;
            goto L_1EC43FC;
            L_1EC4438:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EC4444:
            return;
            L_1EC4458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC445C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC4478;
            L_1EC4478:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EC44B4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1EC4444;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1EC44B4:
            x20 = 0;
            goto L_1EC44C0;
            L_1EC44C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EC44E0;
            _Unwind_Resume(x19);
            L_1EC44E0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC44EC Offset: 0x1EC44EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
