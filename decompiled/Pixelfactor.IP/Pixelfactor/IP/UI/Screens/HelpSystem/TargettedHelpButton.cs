// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.HelpSystem
// TypeDefIndex: 728
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.HelpSystem
{
    public class TargettedHelpButton : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        public Transform TargetTransform; // 0x20
        public bool IncludeScreenPrimaryHelp; // 0x28

        // ---- Methods ----

        // RVA: 0x1E7C534 Offset: 0x1E7C534
        private void Awake()
        {
            if ((*(0x3B0A4FC) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1E7C580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.HelpSystem.TargettedHelpButton.<Awake>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A4FC) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1E7C580:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1E7C5F8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E7C5F8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.HelpSystem.TargettedHelpButton.<Awake>b__3_0()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_1E7C5F8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_1E7C5F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C5FC Offset: 0x1E7C5FC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E7C604 Offset: 0x1E7C604
        private void <Awake>b__3_0()
        {
            if ((*(0x3B0A4FD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E7C634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4FD) = 1;
            L_1E7C634:
            if (*(0x3B067FC) != 0) {
                x21 = 0x3b06000;
                goto L_1E7C654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = 0x3b06000;
            L_1E7C654:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C71C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E7C71C;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1E7C69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1E7C69C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E7C70C;
            if (MEM8(x21 + 0x7FC) != 0) {
                x0 = t2;
                goto L_1E7C6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x21 + 0x7FC) = 1;
            L_1E7C6CC:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1E7C71C;
            if (MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58);
                goto L_1E7C71C;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E7C71C;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.ShowHelp(t3, this.TargetTransform, this.IncludeScreenPrimaryHelp); // tail call
            return;
            L_1E7C70C:
            return;
            L_1E7C71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
