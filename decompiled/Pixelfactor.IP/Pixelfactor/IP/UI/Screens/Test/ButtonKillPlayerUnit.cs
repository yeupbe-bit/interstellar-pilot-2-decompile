// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 421
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class ButtonKillPlayerUnit : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18

        // ---- Methods ----

        // RVA: 0x2192054 Offset: 0x2192054
        private void Awake()
        {
            if ((*(0x3B0C1FF) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_21920A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ButtonKillPlayerUnit.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C1FF) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_21920A0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_2192118;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2192118;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ButtonKillPlayerUnit.OnClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_2192118;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_2192118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219211C Offset: 0x219211C
        public void OnClick()
        {
            Pixelfactor.IP.Testing.TestHelper.KillPlayerUnit(); // tail call
            return;
        }

        // RVA: 0x2192124 Offset: 0x2192124
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
