// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 282
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ToggleActiveButtonUI : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject Target; // 0x18

        // ---- Methods ----

        // RVA: 0x20B0D08 Offset: 0x20B0D08
        private void OnClick()
        {
            if ((*(0x3B0B99F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20B0D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B99F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20B0D3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_20B0D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Target;
            L_20B0D50:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B0D94;
            if (this.Target == 0) {
                x0 = t1;
                goto L_20B0DA0;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(this.Target);
            UnityEngine.GameObject.SetActive(this.Target, ((-t2) & 1)); // tail call
            return;
            L_20B0D94:
            return;
            L_20B0DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0DA4 Offset: 0x20B0DA4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
