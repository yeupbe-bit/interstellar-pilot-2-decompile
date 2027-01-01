// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 136
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class FlowLayoutBrokenLayoutFix : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1E70840 Offset: 0x1E70840
        private void Start()
        {
            if ((*(0x3B0A480) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.UI.LayoutRebuilder));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
                goto L_1E7088C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.UI.LayoutRebuilder));
            *(0x3B0A480) = 1;
            x20 = &slot(typeof(UnityEngine.UI.LayoutRebuilder));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
            L_1E7088C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E708B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E708B0:
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(x19); // tail call
            return;
        }

        // RVA: 0x1E708C8 Offset: 0x1E708C8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
