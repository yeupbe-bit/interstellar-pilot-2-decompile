// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.EnterNumber
// TypeDefIndex: 779
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.EnterNumber
{
    public class EnterNumberScreen : ScreenBase
    {
        // ---- Fields ----
        public InputField InputField; // 0xA8
        public Button OkButton; // 0xB0
        public Button CancelButton; // 0xB8
        private EnterNumberScreen.EnterNumberConfirmedHandler EnterNumberConfirmed; // 0xC0
        public int Min; // 0xC8
        public int Max; // 0xCC
        public Text PromptText; // 0xD0

        // ---- Methods ----

        // RVA: 0x1E843F8 Offset: 0x1E843F8
        public void add_EnterNumberConfirmed(EnterNumberScreen.EnterNumberConfirmedHandler value)
        {
            if ((*(0x3B0A5A9) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E8442C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            *(0x3B0A5A9) = 1;
            L_1E8442C:
            x20 = (this + 0xC0);
            x21 = this.EnterNumberConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            L_1E84438:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E84460;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E8448C;
            }
            x8 = t1;
            L_1E84460:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E84438;
            }
            return;
            L_1E8448C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E8A6A8 Offset: 0x1E8A6A8
        public void remove_EnterNumberConfirmed(EnterNumberScreen.EnterNumberConfirmedHandler value)
        {
            if ((*(0x3B0A5AA) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E8A6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            *(0x3B0A5AA) = 1;
            L_1E8A6DC:
            x20 = (this + 0xC0);
            x21 = this.EnterNumberConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            L_1E8A6E8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E8A710;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E8A73C;
            }
            x8 = t1;
            L_1E8A710:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E8A6E8;
            }
            return;
            L_1E8A73C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E8A744 Offset: 0x1E8A744
        protected override void awake()
        {
            if ((*(0x3B0A5AB) & 1) != 0) {
                x19 = this;
                goto L_1E8A78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A5AB) = 1;
            L_1E8A78C:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.OkButton == 0) goto L_1E8A83C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8A83C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_1E8A83C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_1E8A83C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8A83C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_1E8A83C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_1E8A83C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A840 Offset: 0x1E8A840
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this); // tail call
            return;
        }

        // RVA: 0x1E8A848 Offset: 0x1E8A848
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.ValidateInput(this);
            if (this.OkButton == 0) {
                x0 = t1;
                goto L_1E8A884;
            }
            UnityEngine.UI.Selectable.set_interactable(this.OkButton, (t1 & 1)); // tail call
            return;
            L_1E8A884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A888 Offset: 0x1E8A888
        private bool ValidateInput()
        {
            local_c = 0;
            if (this.InputField == 0) {
                x0 = this;
                goto L_1E8A8E4;
            }
            t1 = System.Int32.TryParse(MEM64(this.InputField + 0x178), (sp + 12));
            if ((t1 & 1) == 0) goto L_1E8A8C4;
            if (0 >= this.Min) {
                x19 = this;
                x8 = 0;
                goto L_1E8A8CC;
            }
            L_1E8A8C4:
            x0 = 0;
            goto L_1E8A8D8;
            L_1E8A8CC:
            x0 = (x8 <= this.Max ? 1 : 0);
            L_1E8A8D8:
            return x0;
            L_1E8A8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A8E8 Offset: 0x1E8A8E8
        private void OkButtonClick()
        {
            if ((*(0x3B0A5AC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E8A918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A5AC) = 1;
            L_1E8A918:
            if (this.EnterNumberConfirmed == 0) goto L_1E8A96C;
            if (this.InputField == 0) goto L_1E8A988;
            t1 = System.Int32.Parse(MEM64(this.InputField + 0x178));
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t1);
            t2 = INDIRECT_CALL(MEM64(this.EnterNumberConfirmed + 0x18))(MEM64(this.EnterNumberConfirmed + 0x40), this, 1, 0, MEM64(this.EnterNumberConfirmed + 0x28), x5, x6, x7);
            L_1E8A96C:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this);
            return;
            L_1E8A988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A98C Offset: 0x1E8A98C
        private void CancelButtonClick()
        {
            if (this.EnterNumberConfirmed == 0) {
                x19 = this;
                goto L_1E8A9B8;
            }
            t1 = INDIRECT_CALL(MEM64(this.EnterNumberConfirmed + 0x18))(MEM64(this.EnterNumberConfirmed + 0x40), this, 0, 0, MEM64(this.EnterNumberConfirmed + 0x28), x5, x6, x7);
            L_1E8A9B8:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1E8A9C8 Offset: 0x1E8A9C8
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1)); // tail call
            return;
        }

        // RVA: 0x1E8A9D4 Offset: 0x1E8A9D4
        public void .ctor()
        {
            this.Min = *(0x2B421A8);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
