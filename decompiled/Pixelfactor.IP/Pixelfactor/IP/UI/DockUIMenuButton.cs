// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 118
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DockUIMenuButton : MonoBehaviour
    {
        // ---- Fields ----
        private Button hudButton; // 0x18
        public string TargetScene; // 0x20

        // ---- Methods ----

        // RVA: 0x1E6C4BC Offset: 0x1E6C4BC
        private void Awake()
        {
            if ((*(0x3B0A44C) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1E6C508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIMenuButton.hudButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A44C) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1E6C508:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.hudButton = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1E6C580;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6C580;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIMenuButton.hudButton_Activated()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_1E6C580;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_1E6C580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C584 Offset: 0x1E6C584
        private void hudButton_Activated()
        {
            return;
        }

        // RVA: 0x1E6C588 Offset: 0x1E6C588
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
