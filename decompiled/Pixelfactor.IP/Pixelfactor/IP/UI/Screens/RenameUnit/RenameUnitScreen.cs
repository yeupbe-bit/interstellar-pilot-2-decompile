// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.RenameUnit
// TypeDefIndex: 542
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.RenameUnit
{
    public class RenameUnitScreen : ScreenBase
    {
        // ---- Fields ----
        public TextMeshProUGUI TitleLabel; // 0xA8
        private string <RegexPatternValidation>k__BackingField; // 0xB0
        private string <RegexPatternValidationMessage>k__BackingField; // 0xB8
        public InputField InputField; // 0xC0
        public Button OkButton; // 0xC8
        public Button CancelButton; // 0xD0
        public Text CurrentNameText; // 0xD8
        private RenameUnitScreen.RenameConfirmedHandler RenameConfirmed; // 0xE0
        private string newName; // 0xE8
        public Text MaxCharactersText; // 0xF0
        public int MinCharacters; // 0xF8
        public bool RenameOnConfirm; // 0xFC

        // ---- Methods ----

        // RVA: 0x21C483C Offset: 0x21C483C
        public string get_RegexPatternValidation()
        {
            return this.<RegexPatternValidation>k__BackingField;
        }

        // RVA: 0x21C4844 Offset: 0x21C4844
        public void set_RegexPatternValidation(string value)
        {
            this.<RegexPatternValidation>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x21C484C Offset: 0x21C484C
        public string get_RegexPatternValidationMessage()
        {
            return this.<RegexPatternValidationMessage>k__BackingField;
        }

        // RVA: 0x21C4854 Offset: 0x21C4854
        public void set_RegexPatternValidationMessage(string value)
        {
            this.<RegexPatternValidationMessage>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB8), value); // tail call
            return;
        }

        // RVA: 0x21C485C Offset: 0x21C485C
        public void add_RenameConfirmed(RenameUnitScreen.RenameConfirmedHandler value)
        {
            if ((*(0x3B0C3E9) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21C4890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0C3E9) = 1;
            L_21C4890:
            x20 = (this + 0xE0);
            x21 = this.RenameConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            L_21C489C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21C48C4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21C48F0;
            }
            x8 = t1;
            L_21C48C4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21C489C;
            }
            return;
            L_21C48F0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21C48F8 Offset: 0x21C48F8
        public void remove_RenameConfirmed(RenameUnitScreen.RenameConfirmedHandler value)
        {
            if ((*(0x3B0C3EA) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21C492C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0C3EA) = 1;
            L_21C492C:
            x20 = (this + 0xE0);
            x21 = this.RenameConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            L_21C4938:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21C4960;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21C498C;
            }
            x8 = t1;
            L_21C4960:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21C4938;
            }
            return;
            L_21C498C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21C4994 Offset: 0x21C4994
        public string get_TitleText()
        {
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_21C49B4;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x548); // indirect jump / switch
            L_21C49B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C49B8 Offset: 0x21C49B8
        public void set_TitleText(string value)
        {
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                x1 = value;
                goto L_21C49D8;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x558); // indirect jump / switch
            L_21C49D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C49DC Offset: 0x21C49DC
        public int get_MaxCharacters()
        {
            if (this.InputField == 0) {
                x0 = this;
                goto L_21C49F4;
            }
            return MEM32(this.InputField + 0x12C);
            L_21C49F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C49F8 Offset: 0x21C49F8
        public void set_MaxCharacters(int value)
        {
            if (this.InputField == 0) {
                x0 = this.InputField;
                x1 = value;
                goto L_21C4A10;
            }
            UnityEngine.UI.InputField.set_characterLimit(this.InputField, value); // tail call
            return;
            L_21C4A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4A14 Offset: 0x21C4A14
        public string get_NewName()
        {
            return this.newName;
        }

        // RVA: 0x21C4A1C Offset: 0x21C4A1C
        public void set_NewName(string value)
        {
            this.newName = value;
            IL2CPP_WRITE_BARRIER((this + 0xE8), value); // tail call
            return;
        }

        // RVA: 0x21C4A24 Offset: 0x21C4A24
        public string get_CurrentName()
        {
            if (this.CurrentNameText == 0) {
                x0 = this.CurrentNameText;
                goto L_21C4A44;
            }
            goto MEM64(MEM64(this.CurrentNameText) + 0x5D8); // indirect jump / switch
            L_21C4A44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4A48 Offset: 0x21C4A48
        public void set_CurrentName(string value)
        {
            if (this.CurrentNameText == 0) {
                x0 = this.CurrentNameText;
                x1 = value;
                goto L_21C4A68;
            }
            goto MEM64(MEM64(this.CurrentNameText) + 0x5E8); // indirect jump / switch
            L_21C4A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4A6C Offset: 0x21C4A6C
        protected override void awake()
        {
            if ((*(0x3B0C3EB) & 1) != 0) {
                x19 = this;
                goto L_21C4AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3EB) = 1;
            L_21C4AB4:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.OkButton == 0) goto L_21C4B64;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C4B64;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_21C4B64;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_21C4B64;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C4B64;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_21C4B64;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_21C4B64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4B68 Offset: 0x21C4B68
        protected override void refresh()
        {
            if ((*(0x3B0C3EC) & 1) != 0) {
                x19 = this;
                goto L_21C4BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("({0}-{1} chars)" /* string literal */);
            *(0x3B0C3EC) = 1;
            L_21C4BA4:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.InputField == 0) {
                x0 = this.InputField;
                goto L_21C4C50;
            }
            UnityEngine.UI.InputField.set_text(this.InputField, this.newName);
            local_c = this.MinCharacters;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.InputField == 0) goto L_21C4C50;
            local_8 = MEM32(this.InputField + 0x12C);
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("({0}-{1} chars)" /* string literal */, x0, x0);
            if (this.MaxCharactersText == 0) {
                x0 = t1;
                goto L_21C4C50;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.MaxCharactersText) + 0x5E8))(this.MaxCharactersText, t1, MEM64(MEM64(this.MaxCharactersText) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_21C4C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4C54 Offset: 0x21C4C54
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1)); // tail call
            return;
        }

        // RVA: 0x21C4C60 Offset: 0x21C4C60
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.InputField == 0) goto L_21C4CA4;
            if (MEM64(this.InputField + 0x178) == 0) goto L_21C4CA4;
            if (this.OkButton == 0) {
                x0 = this.OkButton;
                goto L_21C4CA4;
            }
            UnityEngine.UI.Selectable.set_interactable(this.OkButton, (MEM32(MEM64(this.InputField + 0x178) + 0x10) >= this.MinCharacters ? 1 : 0)); // tail call
            return;
            L_21C4CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4CA8 Offset: 0x21C4CA8
        private void OkButtonClick()
        {
            if ((*(0x3B0C3ED) & 1) != 0) {
                x19 = this;
                goto L_21C4CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.RegularExpressions.Regex));
            IL2CPP_RUNTIME_CLASS_INIT("The input text is invalid" /* string literal */);
            *(0x3B0C3ED) = 1;
            L_21C4CE0:
            t1 = System.String.IsNullOrWhiteSpace(this.<RegexPatternValidation>k__BackingField);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_21C4D2C;
            }
            if (this.InputField == 0) {
                x0 = t1;
                goto L_21C4DEC;
            }
            if (MEM32(typeof(System.Text.RegularExpressions.Regex) + 0xE0) != 0) {
                x20 = MEM64(this.InputField + 0x178);
                x21 = this.<RegexPatternValidation>k__BackingField;
                goto L_21C4D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Text.RegularExpressions.Regex));
            x20 = MEM64(this.InputField + 0x178);
            x21 = this.<RegexPatternValidation>k__BackingField;
            L_21C4D18:
            t2 = System.Text.RegularExpressions.Regex.IsMatch(x20, x21);
            if ((t2 & 1) == 0) goto L_21C4D6C;
            x0 = t2;
            L_21C4D2C:
            if (this.RenameConfirmed == 0) goto L_21C4D58;
            if (this.InputField == 0) goto L_21C4DEC;
            t3 = INDIRECT_CALL(MEM64(this.RenameConfirmed + 0x18))(MEM64(this.RenameConfirmed + 0x40), this, 1, MEM64(this.InputField + 0x178), MEM64(this.RenameConfirmed + 0x28), x5, x6, x7);
            L_21C4D58:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_21C4D6C:
            t4 = System.String.IsNullOrWhiteSpace(this.<RegexPatternValidationMessage>k__BackingField);
            if (*(0x3B067FC) != 0) {
                x19 = MEM64(((t4 & 1) != 0 ? &slot("The input text is invalid" /* string literal */) : (this + 0xB8)));
                goto L_21C4DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = MEM64(((t4 & 1) != 0 ? &slot("The input text is invalid" /* string literal */) : (this + 0xB8)));
            L_21C4DAC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21C4DEC;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_21C4DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4DF0 Offset: 0x21C4DF0
        private void CancelButtonClick()
        {
            if (this.RenameConfirmed == 0) {
                x19 = this;
                goto L_21C4E24;
            }
            if (this.InputField == 0) {
                x0 = this;
                goto L_21C4E34;
            }
            t1 = INDIRECT_CALL(MEM64(this.RenameConfirmed + 0x18))(MEM64(this.RenameConfirmed + 0x40), this, 0, MEM64(this.InputField + 0x178), MEM64(this.RenameConfirmed + 0x28), x5, x6, x7);
            L_21C4E24:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_21C4E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4E38 Offset: 0x21C4E38
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
