// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.UI
// TypeDefIndex: 969
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.UI
{
    public class ScratchcardBuyButton : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        private Text buttonLabel; // 0x20
        public ScratchcardScreen Screen; // 0x28

        // ---- Methods ----

        // RVA: 0x1ED0A10 Offset: 0x1ED0A10
        private void Start()
        {
            if ((*(0x3B0A897) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1ED0A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scratchcard.UI.ScratchcardBuyButton.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("Buy ({0:N0} Cr)" /* string literal */);
            *(0x3B0A897) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1ED0A84:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1ED0B90;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1ED0B90;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.Scratchcard.UI.ScratchcardBuyButton.ButtonClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_1ED0B90;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0);
            t2 = UnityEngine.Component.GetComponentInChildren<object>(this);
            this.buttonLabel = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2);
            if (MEM64((this + 0x20) + 0x8) == 0) goto L_1ED0B90;
            if (MEM64(MEM64((this + 0x20) + 0x8) + 0xE0) == 0) goto L_1ED0B90;
            local_c = MEM32(MEM64(MEM64((this + 0x20) + 0x8) + 0xE0) + 0x20);
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("Buy ({0:N0} Cr)" /* string literal */, x0);
            if (MEM64((this + 0x20)) == 0) {
                x0 = t3;
                goto L_1ED0B90;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64((this + 0x20))) + 0x5E8))(MEM64((this + 0x20)), t3, MEM64(MEM64(MEM64((this + 0x20))) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_1ED0B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED0B94 Offset: 0x1ED0B94
        private void Update()
        {
            if ((*(0x3B0A898) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_1ED0BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A898) = 1;
            L_1ED0BC0:
            if (this.Screen == 0) goto L_1ED0C48;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.button;
                x21 = MEM64(this.Screen + 0xC8);
                goto L_1ED0BE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.button;
            x21 = MEM64(this.Screen + 0xC8);
            L_1ED0BE8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1ED0C2C;
            }
            if (this.Screen == 0) {
                x0 = t1;
                goto L_1ED0C48;
            }
            if (MEM64(this.Screen + 0xC8) == 0) {
                x0 = t1;
                goto L_1ED0C48;
            }
            if (MEM64(this.Screen + 0xE0) == 0) {
                x0 = t1;
                goto L_1ED0C48;
            }
            if (x19 != 0) goto L_1ED0C34;
            x0 = t1;
            x1 = (MEM32(MEM64(this.Screen + 0xC8) + 0x160) >= MEM32(MEM64(this.Screen + 0xE0) + 0x20) ? 1 : 0);
            goto L_1ED0C48;
            L_1ED0C2C:
            if (x19 == 0) {
                x1 = 0;
                goto L_1ED0C48;
            }
            L_1ED0C34:
            UnityEngine.UI.Selectable.set_interactable(x19, 0); // tail call
            return;
            L_1ED0C48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED0C4C Offset: 0x1ED0C4C
        private void ButtonClick()
        {
            if (this.Screen == 0) {
                x0 = this.Screen;
                goto L_1ED0C60;
            }
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.Play(this.Screen); // tail call
            return;
            L_1ED0C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED0D0C Offset: 0x1ED0D0C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
