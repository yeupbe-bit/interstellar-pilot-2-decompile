// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1373
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class WorldFactionSpawnSettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<FactionTypeSpawnSetting> FactionTypeSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FD11E4 Offset: 0x1FD11E4
        public bool IsFactionTypeEnabled(FactionType factionType, FactionFreelancerType freelancerType)
        {
            if ((*(0x3B0B2AA) & 1) != 0) {
                x1 = factionType;
                x19 = freelancerType;
                x2 = freelancerType;
                x20 = factionType;
                x21 = this;
                x22 = 0x3b0b000;
                goto L_1FD1244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>.GetEnumerator()));
            *(0x3B0B2AA) = 1;
            x22 = 0x3b0b000;
            L_1FD1244:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.FactionTypeSettings == 0) {
                x0 = this.FactionTypeSettings;
                goto L_1FD12E4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.FactionTypeSettings);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.Dispose()));
            x22 = 1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.MoveNext()));
            L_1FD127C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD12BC;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1FD12E0;
            }
            if ((*(0x10) & factionType) == 0) {
                x0 = t2;
                goto L_1FD127C;
            }
            if ((*(0x14) & freelancerType) == 0) {
                x0 = t2;
                goto L_1FD127C;
            }
            x0 = t2;
            x22 = (*(0x18) != 0 ? 1 : 0);
            goto L_1FD127C;
            L_1FD12BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FD12C8:
            return (x22 & 1);
            L_1FD12E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD12E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD12EC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FD1320;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FD12C8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1FD1320:
            x19 = 0;
            goto L_1FD132C;
            L_1FD132C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1FD1344;
            _Unwind_Resume(x20);
            L_1FD1344:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD1350 Offset: 0x1FD1350
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
