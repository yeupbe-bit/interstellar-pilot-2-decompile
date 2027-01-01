// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Hypersleep
// TypeDefIndex: 891
// ============================================================================
namespace Pixelfactor.IP.UI.Hypersleep
{
    public class HypersleepButton : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1EB4A24 Offset: 0x1EB4A24
        private void Awake()
        {
            if ((*(0x3B0A792) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1EB4A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Hypersleep.HypersleepButton.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A792) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1EB4A70:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB4AD0;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB4AD0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Hypersleep.HypersleepButton.ButtonClick()));
            if (MEM64(t1 + 0xF8) == 0) goto L_1EB4AD0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(t1 + 0xF8), x0); // tail call
            return;
            L_1EB4AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4AD4 Offset: 0x1EB4AD4
        private void ButtonClick()
        {
            Pixelfactor.IP.Engine.Hypersleep.HypersleepHelper.TryEnterHypersleep(); // tail call
            return;
        }

        // RVA: 0x1EB4ADC Offset: 0x1EB4ADC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
