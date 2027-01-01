// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 189
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class NavigateToScreenTypeButton : MonoBehaviour
    {
        // ---- Fields ----
        private Button hudButton; // 0x18
        public GameObject ScreenContext; // 0x20
        public UIScreenType ScreenType; // 0x28

        // ---- Methods ----

        // RVA: 0x1F90384 Offset: 0x1F90384
        private void Awake()
        {
            if ((*(0x3B0B03A) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1F903D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.NavigateToScreenTypeButton.hudButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B03A) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1F903D0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.hudButton = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1F90448;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F90448;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.NavigateToScreenTypeButton.hudButton_Activated()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_1F90448;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_1F90448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9044C Offset: 0x1F9044C
        private void hudButton_Activated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F90478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F90478:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F904A8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScreenType(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.ScreenType, this.ScreenContext); // tail call
            return;
            L_1F904A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F90658 Offset: 0x1F90658
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
