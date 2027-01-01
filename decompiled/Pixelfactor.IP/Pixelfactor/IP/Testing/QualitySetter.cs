// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 948
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public class QualitySetter : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1EC0DF8 Offset: 0x1EC0DF8
        private void OnGUI()
        {
            if ((*(0x3B0A825) & 1) != 0) goto L_1EC0E2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            *(0x3B0A825) = 1;
            L_1EC0E2C:
            t1 = UnityEngine.QualitySettings.get_names();
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC0EEC;
            }
            f8 = ?;
            x0 = t1;
            x19 = 0;
            x21 = 0;
            x22 = &slot(typeof(UnityEngine.GUI));
            x23 = 0x42c80000;
            L_1EC0E50:
            if (x19 >= MEM64(x0 + 0x18)) goto L_1EC0EF0;
            local_0 = 0;
            local_8 = 0;
            UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
            t2 = UnityEngine.QualitySettings.get_names();
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC0EEC;
            }
            if (x19 >= MEM32(t2 + 0x18)) {
                x0 = t2;
                goto L_1EC0F08;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((t2 + x19) + 0x20);
                goto L_1EC0EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((t2 + x19) + 0x20);
            L_1EC0EB0:
            t3 = UnityEngine.GUI.Button(x20, 0);
            if ((t3 & 1) == 0) goto L_1EC0ED8;
            UnityEngine.QualitySettings.SetQualityLevel(x19, 1);
            L_1EC0ED8:
            t4 = UnityEngine.QualitySettings.get_names();
            if (t4 != 0) {
                x0 = t4;
                x19 = (x19 + 1);
                x21 = (x21 + 0x1e);
                goto L_1EC0E50;
            }
            x0 = t4;
            L_1EC0EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0EF0:
            return;
            L_1EC0F08:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1EC0F0C Offset: 0x1EC0F0C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
