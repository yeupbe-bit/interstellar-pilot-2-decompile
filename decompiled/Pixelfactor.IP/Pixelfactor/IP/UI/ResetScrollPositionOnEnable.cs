// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 205
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ResetScrollPositionOnEnable : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1F99F44 Offset: 0x1F99F44
        private void OnEnable()
        {
            if ((*(0x3B0B09C) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ScrollRect>()));
                goto L_1F99F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ScrollRect>()));
            *(0x3B0B09C) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ScrollRect>()));
            L_1F99F78:
            UnityEngine.Component.GetComponent<object>(this);
            Pixelfactor.IP.UI.Extensions.ScrollRectExtensions.ResetScrollPosition(x0); // tail call
            return;
        }

        // RVA: 0x1F99F94 Offset: 0x1F99F94
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
