// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 273
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class StoreButton : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x20AF534 Offset: 0x20AF534
        public void OnClick()
        {
            if ((*(0x3B0B994) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_20AF574;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Show store" /* string literal */);
            *(0x3B0B994) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_20AF574:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Show store" /* string literal */);
                goto L_20AF58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Show store" /* string literal */);
            L_20AF58C:
            UnityEngine.Debug.Log(MEM64(x20), this);
            if (*(0x3B067FC) != 0) goto L_20AF5BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20AF5BC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20AF5EC;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowStoreScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_20AF5EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF5F0 Offset: 0x20AF5F0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
