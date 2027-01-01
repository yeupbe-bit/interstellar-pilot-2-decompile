// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 909
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class FixInputFieldCaretRaycast : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1EB7960 Offset: 0x1EB7960
        private void Start()
        {
            if ((*(0x3B0A7AD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<TMP_SelectionCaret>()));
                goto L_1EB79AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TMP_SelectionCaret>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7AD) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<TMP_SelectionCaret>()));
            L_1EB79AC:
            t1 = UnityEngine.Component.GetComponentInChildren<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EB79D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1EB79D0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EB7A0C;
            if (x19 == 0) {
                x0 = t2;
                goto L_1EB7A1C;
            }
            goto MEM64(MEM64(x19) + 0x2C8); // indirect jump / switch
            L_1EB7A0C:
            return;
            L_1EB7A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB7A20 Offset: 0x1EB7A20
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
