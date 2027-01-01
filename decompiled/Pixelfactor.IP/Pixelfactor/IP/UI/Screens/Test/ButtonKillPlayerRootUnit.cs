// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 420
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class ButtonKillPlayerRootUnit : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18

        // ---- Methods ----

        // RVA: 0x2191F7C Offset: 0x2191F7C
        private void Awake()
        {
            if ((*(0x3B0C1FE) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_2191FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ButtonKillPlayerRootUnit.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C1FE) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_2191FC8:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_2192040;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2192040;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ButtonKillPlayerRootUnit.OnClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_2192040;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_2192040:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2192044 Offset: 0x2192044
        public void OnClick()
        {
            Pixelfactor.IP.Testing.TestHelper.KillPlayerRootUnit(); // tail call
            return;
        }

        // RVA: 0x219204C Offset: 0x219204C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
