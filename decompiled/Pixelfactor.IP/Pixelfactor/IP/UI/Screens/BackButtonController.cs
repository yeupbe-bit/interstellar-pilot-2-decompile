// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 318
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class BackButtonController : MonoBehaviour
    {
        // ---- Fields ----
        public Button Button; // 0x18

        // ---- Methods ----

        // RVA: 0x21577C8 Offset: 0x21577C8
        private void Awake()
        {
            if ((*(0x3B0BFC9) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_215783C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BackButtonController.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting back button" /* string literal */);
            *(0x3B0BFC9) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_215783C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.Button;
                goto L_2157854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.Button;
            L_2157854:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_21578E0;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.Button = t2;
            IL2CPP_WRITE_BARRIER(x20, t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.Button;
                goto L_21578A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.Button;
            L_21578A0:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_21578E0;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Expecting back button" /* string literal */);
                goto L_21578D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Expecting back button" /* string literal */);
            L_21578D4:
            UnityEngine.Debug.LogError(MEM64(x21));
            L_21578E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_21578F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20);
            L_21578F4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2157964;
            if (MEM64(x20) == 0) {
                x0 = t4;
                goto L_2157974;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2157974;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BackButtonController.ButtonClick()));
            if (MEM64(MEM64(x20) + 0xF8) == 0) goto L_2157974;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(x20) + 0xF8), x0); // tail call
            return;
            L_2157964:
            return;
            L_2157974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157978 Offset: 0x2157978
        private void ButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_215799C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_215799C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21579C4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21579C4;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.TryNavigateBack(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_21579C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157A98 Offset: 0x2157A98
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
