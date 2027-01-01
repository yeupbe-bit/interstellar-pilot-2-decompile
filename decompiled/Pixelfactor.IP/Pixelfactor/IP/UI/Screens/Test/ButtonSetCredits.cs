// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 423
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class ButtonSetCredits : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        public int Credits; // 0x20

        // ---- Methods ----

        // RVA: 0x21922E8 Offset: 0x21922E8
        private void Awake()
        {
            if ((*(0x3B0C202) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_2192334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ButtonSetCredits.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C202) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_2192334:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_21923AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21923AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ButtonSetCredits.OnClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_21923AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_21923AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21923B0 Offset: 0x21923B0
        public void OnClick()
        {
            Pixelfactor.IP.Testing.TestHelper.SetCredits(this.Credits); // tail call
            return;
        }

        // RVA: 0x21923BC Offset: 0x21923BC
        public void .ctor()
        {
            this.Credits = 0xf;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
