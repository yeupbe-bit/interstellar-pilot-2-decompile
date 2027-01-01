// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 434
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class CreditsOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Vector2 PreferredButtonSize; // 0x18
        public TargetFactionOptions TargetFactionOptions; // 0x20
        public List<int> CreditValues; // 0x28
        public Transform ButtonsTransform; // 0x30
        public Button ButtonPrefab; // 0x38
        public TextMeshProUGUI TargetFactionCreditsLabel; // 0x40
        public Button RemoveAllButton; // 0x48
        public Button SetCreditsButton; // 0x50

        // ---- Methods ----

        // RVA: 0x2195428 Offset: 0x2195428
        private void Awake()
        {
            if ((*(0x3B0C220) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
                goto L_2195490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.RemoveAllButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.SetCreditsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.TargetFactionOptions_OptionChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C220) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            L_2195490:
            Pixelfactor.IP.UI.Screens.Test.CreditsOptions.CreateButtons(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2195574;
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.TargetFactionOptions_OptionChanged()));
            if (this.TargetFactionOptions == 0) goto L_2195574;
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.add_OptionChanged(this.TargetFactionOptions, x0);
            if (this.RemoveAllButton == 0) goto L_2195574;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2195574;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.RemoveAllButtonClick()));
            if (MEM64(this.RemoveAllButton + 0xF8) == 0) goto L_2195574;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveAllButton + 0xF8), x0);
            if (this.SetCreditsButton == 0) goto L_2195574;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2195574;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.SetCreditsButtonClick()));
            if (MEM64(this.SetCreditsButton + 0xF8) == 0) goto L_2195574;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetCreditsButton + 0xF8), x0); // tail call
            return;
            L_2195574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21958DC Offset: 0x21958DC
        private void OnEnable()
        {
        }

        // RVA: 0x2195900 Offset: 0x2195900
        private void SetCreditsButtonClick()
        {
            if ((*(0x3B0C221) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass10_0));
                goto L_21959A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EnterNumberScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c.<SetCreditsButtonClick>b__10_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass10_0.<SetCreditsButtonClick>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass10_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Enter credits" /* string literal */);
            *(0x3B0C221) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass10_0));
            L_21959A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2195B80;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (this.TargetFactionOptions == 0) goto L_2195B80;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(this.TargetFactionOptions, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = x0;
                x20 = (x0 + 0x10);
                x21 = MEM64((x0 + 0x10));
                goto L_2195A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = x0;
            x20 = (x0 + 0x10);
            x21 = MEM64((x0 + 0x10));
            L_2195A14:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2195B68;
            if (*(0x3B067FC) != 0) {
                x0 = t3;
                goto L_2195A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2195A48:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2195B80;
            if (MEM64(x20) == 0) goto L_2195B80;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(MEM64(x20) + 0x160));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            if (x0 == 0) goto L_2195B80;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass10_0.<SetCreditsButtonClick>b__0()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c);
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = x0;
                x22 = &slot("Enter credits" /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c));
                goto L_2195ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c);
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = x0;
            x22 = &slot("Enter credits" /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c));
            L_2195ADC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x19 = MEM64(x22);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2195B4C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(x22);
                x23 = &slot(typeof(System.Action<EnterNumberScreen>));
                goto L_2195B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x19 = MEM64(x22);
            x23 = &slot(typeof(System.Action<EnterNumberScreen>));
            L_2195B08:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2195B80;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c.<SetCreditsButtonClick>b__10_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_2195B4C:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(x20, x22, x21, x19, x23);
            L_2195B68:
            return;
            L_2195B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2195BA8 Offset: 0x2195BA8
        private void RemoveAllButtonClick()
        {
        }

        // RVA: 0x2195CC4 Offset: 0x2195CC4
        private void TargetFactionOptions_OptionChanged(TargetFactionOptions sender)
        {
        }

        // RVA: 0x21958E0 Offset: 0x21958E0
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.Test.CreditsOptions.RefreshCreditsLabel(this);
            if (this.TargetFactionOptions == 0) {
                x0 = this.TargetFactionOptions;
                goto L_21958FC;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.Refresh(this.TargetFactionOptions); // tail call
            return;
            L_21958FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2195CC8 Offset: 0x2195CC8
        private void RefreshCreditsLabel()
        {
            if ((*(0x3B0C222) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2195D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C222) = 1;
            L_2195D0C:
            if (this.TargetFactionOptions == 0) goto L_2195DC8;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(this.TargetFactionOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.TargetFactionCreditsLabel;
                x20 = t2;
                goto L_2195D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.TargetFactionCreditsLabel;
            x20 = t2;
            L_2195D4C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2195D9C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_2195DC8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = MEM32(x20 + 0x160);
                goto L_2195D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = MEM32(x20 + 0x160);
            L_2195D80:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 != 0) goto L_2195DAC;
            x0 = t4;
            x1 = t4;
            goto L_2195DC8;
            L_2195D9C:
            if (x19 == 0) {
                x1 = "-" /* string literal */;
                goto L_2195DC8;
            }
            L_2195DAC:
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_2195DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2195578 Offset: 0x2195578
        private void CreateButtons()
        {
            if ((*(0x3B0C223) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TestCreditsOperation[]));
                goto L_21955E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TestCreditsOperation[]));
            *(0x3B0C223) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TestCreditsOperation[]));
            L_21955E8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            if (x0 == 0) goto L_2195700;
            if (MEM64(x0 + 0x18) <= 1) goto L_21956FC;
            MEM32(x0 + 0x24) = 1;
            if (MEM64(x0 + 0x18) < 1) goto L_21956E4;
            x20 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            x8 = (MEM64(x0 + 0x18) & 0xffffffff);
            L_219563C:
            if (x23 >= x8) goto L_21956FC;
            if (this.CreditValues == 0) {
                x0 = this.CreditValues;
                goto L_2195700;
            }
            t1 = System.Collections.Generic.List<int>.GetEnumerator(this.CreditValues);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = MEM32((x20 + x23) + 0x20);
            L_2195670:
            t2 = System.Collections.Generic.List.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2195694;
            }
            Pixelfactor.IP.UI.Screens.Test.CreditsOptions.CreateButton(this, x21, local_18);
            goto L_2195670;
            L_2195694:
            System.Collections.Generic.List.Enumerator<int>.Dispose((sp + 0x20));
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_219563C;
            }
            goto L_21956E4;
            L_21956E4:
            return;
            L_21956FC:
            il2cpp_helper_0xB0EBC8(x0);
            L_2195700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            x21 = 0;
            goto L_2195714;
            L_2195714:
            System.Collections.Generic.List.Enumerator<int>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_219572C;
            _Unwind_Resume(x19);
            L_219572C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2195F9C Offset: 0x2195F9C
        private void CreateButton(TestCreditsOperation operation, int creditsValue)
        {
            if ((*(0x3B0C224) & 1) != 0) {
                x1 = operation;
                x19 = this;
                x2 = creditsValue;
                x21 = creditsValue;
                x22 = operation;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass16_0));
                goto L_2196000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<LayoutElement>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass16_0.<CreateButton>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass16_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C224) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass16_0));
            L_2196000:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2196150;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM32((x0 + 0x10) + 0x8) = operation;
            MEM32((x0 + 0x10) + 0xC) = creditsValue;
            t1 = Pixelfactor.IP.UI.Screens.Test.CreditsOptions.CreateButtonForCreditsOperation(this, operation, creditsValue);
            if (t1 == 0) {
                x0 = t1;
                goto L_2196150;
            }
            t2 = UnityEngine.Component.GetComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2196150;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x378))(t2, MEM64(MEM64(t2) + 0x380), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x328))(t2, MEM64(MEM64(t2) + 0x330), x2, x3, x4, x5, x6, x7);
            if (f0 <= this.PreferredButtonSize) {
                x20 = x0;
                x21 = t1;
                x22 = t2;
                goto L_21960AC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x338))(t2, MEM64(MEM64(t2) + 0x340), x2, x3, x4, x5, x6, x7);
            x20 = x0;
            x21 = t1;
            x22 = t2;
            L_21960AC:
            t6 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x398))(x22, MEM64(MEM64(x22) + 0x3A0), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x348))(x22, MEM64(MEM64(x22) + 0x350), x2, x3, x4, x5, x6, x7);
            if (f0 <= MEM32(this + 0x1C)) {
                x23 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_2196104;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x358))(x22, MEM64(MEM64(x22) + 0x360), x2, x3, x4, x5, x6, x7);
            x23 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_2196104:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2196150;
            UnityEngine.Events.UnityAction.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c__DisplayClass16_0.<CreateButton>b__0()));
            if (MEM64(x21 + 0xF8) == 0) goto L_2196150;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(x21 + 0xF8), x0); // tail call
            return;
            L_2196150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2195BB4 Offset: 0x2195BB4
        private void Apply(TestCreditsOperation operation, int creditsValue)
        {
            if ((*(0x3B0C225) & 1) != 0) {
                x0 = this;
                x1 = operation;
                x19 = creditsValue;
                x2 = creditsValue;
                x20 = operation;
                x21 = this;
                goto L_2195BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unable to apply credits change" /* string literal */);
            *(0x3B0C225) = 1;
            L_2195BF8:
            if (this.TargetFactionOptions == 0) goto L_2195CC0;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(this.TargetFactionOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t2;
                goto L_2195C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t2;
            L_2195C34:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2195C68;
            Pixelfactor.IP.UI.Screens.Test.CreditsOptions.ApplyToFaction(this, operation, creditsValue, x22); // tail call
            return;
            L_2195C68:
            if (*(0x3B067FC) != 0) goto L_2195C88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2195C88:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2195CC0;
            }
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Unable to apply credits change" /* string literal */); // tail call
            return;
            L_2195CC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2196310 Offset: 0x2196310
        private void ApplyToFaction(TestCreditsOperation operation, int creditsValue, Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = operation;
                x2 = creditsValue;
                x3 = faction;
                goto L_2196384;
            }
            if (operation == 0) {
                x19 = this;
                x8 = creditsValue;
                goto L_2196348;
            }
            if (operation == 2) goto L_2196340;
            if (operation != 1) goto L_2196374;
            x8 = (-creditsValue);
            goto L_2196348;
            L_2196340:
            x8 = (x8 - MEM32(faction + 0x160));
            L_2196348:
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(faction, x8, 6, 0, 0, 0, 0, 0);
            L_2196374:
            Pixelfactor.IP.UI.Screens.Test.CreditsOptions.RefreshCreditsLabel(this); // tail call
            return;
            L_2196384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219615C Offset: 0x219615C
        private Button CreateButtonForCreditsOperation(TestCreditsOperation creditsOperation, int value)
        {
            if ((*(0x3B0C226) & 1) != 0) {
                x1 = creditsOperation;
                x19 = value;
                x2 = value;
                x20 = creditsOperation;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = this;
                goto L_21961E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} {1:N0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Plus" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Minus" /* string literal */);
            *(0x3B0C226) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21961E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.ButtonPrefab;
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<Button>()));
                goto L_21961FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.ButtonPrefab;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<Button>()));
            L_21961FC:
            t1 = UnityEngine.Object.Instantiate<object>(x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_219630C;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_219630C;
            }
            UnityEngine.Transform.SetParent(t2, this.ButtonsTransform);
            t3 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B07B17) != 0) {
                x0 = t3;
                x21 = t1;
                x22 = t3;
                goto L_2196258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x21 = t1;
            x22 = t3;
            L_2196258:
            if (x22 == 0) goto L_219630C;
            UnityEngine.Transform.set_localScale(x22, 0);
            t4 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite(MEM64((creditsOperation == 0 ? &slot("Plus" /* string literal */) : &slot("Minus" /* string literal */))));
            local_c = value;
            il2cpp_helper_0xB0EA88(typeof(int));
            t5 = System.String.Format("{0} {1:N0}" /* string literal */, t4, x0);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x21, t5);
            return x21;
            L_219630C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2196388 Offset: 0x2196388
        public void .ctor()
        {
            if ((*(0x3B0C227) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<int>));
                goto L_21963C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<int>));
            *(0x3B0C227) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<int>));
            L_21963C8:
            this.PreferredButtonSize = *(0x2B453E8);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2196418;
            System.Collections.Generic.List<int>.ctor(x0);
            this.CreditValues = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2196418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
