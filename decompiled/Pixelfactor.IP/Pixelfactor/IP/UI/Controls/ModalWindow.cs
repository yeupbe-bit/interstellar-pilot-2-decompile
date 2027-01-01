// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 920
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ModalWindow : MonoBehaviour
    {
        // ---- Fields ----
        public bool CloseOnChildClick; // 0x18
        public Button DeselectionButton; // 0x20
        private ModalWindow.ModalWindowOpeningHandler Opening; // 0x28
        private bool hasInit; // 0x30

        // ---- Methods ----

        // RVA: 0x1EBA964 Offset: 0x1EBA964
        public void add_Opening(ModalWindow.ModalWindowOpeningHandler value)
        {
            if ((*(0x3B0A7D1) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBA998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ModalWindow.ModalWindowOpeningHandler));
            *(0x3B0A7D1) = 1;
            L_1EBA998:
            x20 = (this + 0x28);
            x21 = this.Opening;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ModalWindow.ModalWindowOpeningHandler));
            L_1EBA9A4:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBA9CC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBA9F8;
            }
            x8 = t1;
            L_1EBA9CC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBA9A4;
            }
            return;
            L_1EBA9F8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBAA00 Offset: 0x1EBAA00
        public void remove_Opening(ModalWindow.ModalWindowOpeningHandler value)
        {
            if ((*(0x3B0A7D2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBAA34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ModalWindow.ModalWindowOpeningHandler));
            *(0x3B0A7D2) = 1;
            L_1EBAA34:
            x20 = (this + 0x28);
            x21 = this.Opening;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ModalWindow.ModalWindowOpeningHandler));
            L_1EBAA40:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBAA68;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBAA94;
            }
            x8 = t1;
            L_1EBAA68:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBAA40;
            }
            return;
            L_1EBAA94:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBAA9C Offset: 0x1EBAA9C
        private void Awake()
        {
        }

        // RVA: 0x1EBAAA0 Offset: 0x1EBAAA0
        private void Init()
        {
            if ((*(0x3B0A7D3) & 1) != 0) {
                x19 = this;
                goto L_1EBAAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ModalWindow.DeselectionButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A7D3) = 1;
            L_1EBAAE4:
            if (this.hasInit != 0) goto L_1EBAB98;
            this.hasInit = 1;
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EBABA4;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.DeselectionButton;
                goto L_1EBAB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.DeselectionButton;
            L_1EBAB2C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EBAB98;
            if (this.DeselectionButton == 0) {
                x0 = t2;
                goto L_1EBABA4;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBABA4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ModalWindow.DeselectionButtonClick()));
            if (MEM64(this.DeselectionButton + 0xF8) == 0) goto L_1EBABA4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeselectionButton + 0xF8), x0); // tail call
            return;
            L_1EBAB98:
            return;
            L_1EBABA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBABA8 Offset: 0x1EBABA8
        private void OnDisable()
        {
        }

        // RVA: 0x1EBAC1C Offset: 0x1EBAC1C
        private void DeselectionButtonClick()
        {
            Pixelfactor.IP.UI.Controls.ModalWindow.ToggleActive(this, 0); // tail call
            return;
        }

        // RVA: 0x1EB2C7C Offset: 0x1EB2C7C
        public void ToggleActive()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB2CAC;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            Pixelfactor.IP.UI.Controls.ModalWindow.ToggleActive(this, ((-t2) & 1)); // tail call
            return;
            L_1EB2CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBABB0 Offset: 0x1EBABB0
        public void ToggleActive(bool active)
        {
            Pixelfactor.IP.UI.Controls.ModalWindow.Init(this);
            if ((active & 1) == 0) {
                x19 = active;
                x20 = this;
                goto L_1EBABE8;
            }
            if (this.Opening == 0) goto L_1EBABE8;
            t1 = INDIRECT_CALL(MEM64(this.Opening + 0x18))(MEM64(this.Opening + 0x40), this, MEM64(this.Opening + 0x28), x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1EBAC0C;
            L_1EBABE8:
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EBAC18;
            }
            UnityEngine.GameObject.SetActive(t2, (active & 1)); // tail call
            return;
            L_1EBAC0C:
            return;
            L_1EBAC18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBAC24 Offset: 0x1EBAC24
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
