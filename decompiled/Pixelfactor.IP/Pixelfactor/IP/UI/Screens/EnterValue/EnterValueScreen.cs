// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.EnterValue
// TypeDefIndex: 774
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.EnterValue
{
    public class EnterValueScreen : ScreenBase
    {
        // ---- Fields ----
        public TMP_InputField InputField; // 0xA8
        public Button OkButton; // 0xB0
        public Button CancelButton; // 0xB8
        private EnterValueScreen.EnterValueConfirmedHandler EnterValueConfirmed; // 0xC0
        public TextMeshProUGUI PromptText; // 0xC8
        public TextMeshProUGUI ValidationText; // 0xD0
        public Func<string, string> Validator; // 0xD8

        // ---- Methods ----

        // RVA: 0x1E89870 Offset: 0x1E89870
        public void add_EnterValueConfirmed(EnterValueScreen.EnterValueConfirmedHandler value)
        {
            if ((*(0x3B0A59C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E898A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            *(0x3B0A59C) = 1;
            L_1E898A4:
            x20 = (this + 0xC0);
            x21 = this.EnterValueConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            L_1E898B0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E898D8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E89904;
            }
            x8 = t1;
            L_1E898D8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E898B0;
            }
            return;
            L_1E89904:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E8990C Offset: 0x1E8990C
        public void remove_EnterValueConfirmed(EnterValueScreen.EnterValueConfirmedHandler value)
        {
            if ((*(0x3B0A59D) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E89940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            *(0x3B0A59D) = 1;
            L_1E89940:
            x20 = (this + 0xC0);
            x21 = this.EnterValueConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            L_1E8994C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E89974;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E899A0;
            }
            x8 = t1;
            L_1E89974:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E8994C;
            }
            return;
            L_1E899A0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E899A8 Offset: 0x1E899A8
        protected override void awake()
        {
            if ((*(0x3B0A59E) & 1) != 0) {
                x19 = this;
                goto L_1E899F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A59E) = 1;
            L_1E899F0:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.OkButton == 0) goto L_1E89AA0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E89AA0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_1E89AA0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_1E89AA0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E89AA0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_1E89AA0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_1E89AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E89AA4 Offset: 0x1E89AA4
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this); // tail call
            return;
        }

        // RVA: 0x1E89AAC Offset: 0x1E89AAC
        protected override void update()
        {
            local_8 = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.ValidateInput(this, (sp + 8));
            if (this.OkButton == 0) {
                x0 = t1;
                goto L_1E89B38;
            }
            if ((t1 & 1) == 0) {
                x19 = this;
                x8 = this.OkButton;
                goto L_1E89B00;
            }
            UnityEngine.UI.Selectable.set_interactable(this.OkButton, 1);
            if (this.ValidationText == 0) {
                x0 = this.ValidationText;
                goto L_1E89B38;
            }
            x0 = this.ValidationText;
            x1 = 0;
            x8 = MEM64(this.ValidationText);
            goto L_1E89B20;
            L_1E89B00:
            UnityEngine.UI.Selectable.set_interactable(x8, 0);
            if (this.ValidationText == 0) {
                x0 = this.ValidationText;
                goto L_1E89B38;
            }
            x0 = this.ValidationText;
            x1 = 0;
            x8 = MEM64(this.ValidationText);
            L_1E89B20:
            t2 = INDIRECT_CALL(MEM64(x8 + 0x558))(x0, x1, MEM64(x8 + 0x560), x3, x4, x5, x6, x7);
            return;
            L_1E89B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E89B3C Offset: 0x1E89B3C
        private bool ValidateInput(out string errorMessage)
        {
            if ((*(0x3B0A59F) & 1) != 0) {
                x19 = errorMessage;
                x20 = this;
                goto L_1E89B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0A59F) = 1;
            L_1E89B6C:
            MEM64(errorMessage) = 0;
            IL2CPP_WRITE_BARRIER(errorMessage, 0);
            if (this.InputField == 0) goto L_1E89C10;
            t1 = System.String.IsNullOrWhiteSpace(MEM64(this.InputField + 0x218));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E89BBC;
            }
            MEM64(errorMessage) = MEM64(MEM64(typeof(string) + 0xB8));
            IL2CPP_WRITE_BARRIER(errorMessage, MEM64(MEM64(typeof(string) + 0xB8)));
            x0 = 0;
            goto L_1E89C04;
            L_1E89BBC:
            if (this.Validator == 0) goto L_1E89C00;
            if (this.InputField == 0) goto L_1E89C10;
            t2 = INDIRECT_CALL(MEM64(this.Validator + 0x18))(MEM64(this.Validator + 0x40), MEM64(this.InputField + 0x218), MEM64(this.Validator + 0x28), x3, x4, x5, x6, x7);
            MEM64(errorMessage) = t2;
            IL2CPP_WRITE_BARRIER(errorMessage, t2);
            x0 = (MEM64(errorMessage) == 0 ? 1 : 0);
            goto L_1E89C04;
            L_1E89C00:
            x0 = 1;
            L_1E89C04:
            return x0;
            L_1E89C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E89C14 Offset: 0x1E89C14
        private void OkButtonClick()
        {
            if (this.EnterValueConfirmed == 0) {
                x19 = this;
                goto L_1E89C48;
            }
            if (this.InputField == 0) {
                x0 = this;
                goto L_1E89C58;
            }
            t1 = INDIRECT_CALL(MEM64(this.EnterValueConfirmed + 0x18))(MEM64(this.EnterValueConfirmed + 0x40), this, 1, MEM64(this.InputField + 0x218), MEM64(this.EnterValueConfirmed + 0x28), x5, x6, x7);
            L_1E89C48:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_1E89C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E89C5C Offset: 0x1E89C5C
        private void CancelButtonClick()
        {
            if (this.EnterValueConfirmed == 0) {
                x19 = this;
                goto L_1E89C88;
            }
            t1 = INDIRECT_CALL(MEM64(this.EnterValueConfirmed + 0x18))(MEM64(this.EnterValueConfirmed + 0x40), this, 0, 0, MEM64(this.EnterValueConfirmed + 0x28), x5, x6, x7);
            L_1E89C88:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1E89C98 Offset: 0x1E89C98
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1)); // tail call
            return;
        }

        // RVA: 0x1E89CA4 Offset: 0x1E89CA4
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
