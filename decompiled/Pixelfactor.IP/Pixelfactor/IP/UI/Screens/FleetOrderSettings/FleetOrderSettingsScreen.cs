// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetOrderSettings
// TypeDefIndex: 754
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetOrderSettings
{
    public class FleetOrderSettingsScreen : EngineScreen
    {
        // ---- Fields ----
        public Transform AvailableCreditsRoot; // 0xB8
        public Button EditAvailableCreditsButton; // 0xC0
        public TextMeshProUGUI AvailableCreditsLabel; // 0xC8
        public Toggle UnlimitedCreditsToggle; // 0xD0
        public Toggle RestrictedCreditsToggle; // 0xD8
        public Toggle HasMaxDurationToggle; // 0xE0
        public Toggle RequeueWhenCompletedToggle; // 0xE8
        public Slider MaxDurationSlider; // 0xF0
        public FleetOrder FleetOrder; // 0xF8
        public Fleet Fleet; // 0x100
        public TextMeshProUGUI DurationTimeLabel; // 0x108
        public TextMeshProUGUI TitleLabel; // 0x110
        public double MinOrderDurationRealSeconds; // 0x118
        public double MaxOrderDurationRealSeconds; // 0x120
        public Button OkButton; // 0x128
        public float MaxDurationPower; // 0x130

        // ---- Methods ----

        // RVA: 0x1E832B4 Offset: 0x1E832B4
        public static double LerpDouble(double a, double b, double t)
        {
            return a;
        }

        // RVA: 0x1E832D8 Offset: 0x1E832D8
        public static double Clamp01(double a)
        {
            if (f0 >= 0) {
                x0 = a;
                goto L_1E832E8;
            }
            return a;
            L_1E832E8:
            return a;
        }

        // RVA: 0x1E832F4 Offset: 0x1E832F4
        protected override void awake()
        {
            if ((*(0x3B0A555) & 1) != 0) {
                x19 = this;
                goto L_1E83390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.EditAvailableCreditsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<awake>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<awake>b__18_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<awake>b__18_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A555) = 1;
            L_1E83390:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.MaxDurationSlider == 0) goto L_1E83558;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1E83558;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<awake>b__18_0()));
            if (MEM64(this.MaxDurationSlider + 0x120) == 0) goto L_1E83558;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MaxDurationSlider + 0x120), x0);
            if (this.HasMaxDurationToggle == 0) goto L_1E83558;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E83558;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<awake>b__18_1()));
            if (MEM64(this.HasMaxDurationToggle + 0x110) == 0) goto L_1E83558;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.HasMaxDurationToggle + 0x110), x0);
            if (this.RequeueWhenCompletedToggle == 0) goto L_1E83558;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E83558;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<awake>b__18_2()));
            if (MEM64(this.RequeueWhenCompletedToggle + 0x110) == 0) goto L_1E83558;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.RequeueWhenCompletedToggle + 0x110), x0);
            if (this.OkButton == 0) goto L_1E83558;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E83558;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_1E83558;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.EditAvailableCreditsButton == 0) {
                x0 = this.EditAvailableCreditsButton;
                goto L_1E83558;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EditAvailableCreditsButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E83558;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.EditAvailableCreditsButton == 0) goto L_1E83558;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E83558;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.EditAvailableCreditsButtonClick()));
            if (MEM64(this.EditAvailableCreditsButton + 0xF8) == 0) goto L_1E83558;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditAvailableCreditsButton + 0xF8), x0); // tail call
            return;
            L_1E83558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8355C Offset: 0x1E8355C
        private void OkButtonClick()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1E83564 Offset: 0x1E83564
        protected override void refresh()
        {
            if ((*(0x3B0A556) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E835CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RestrictedCreditsToggleOnValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A556) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E835CC:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.FleetOrder;
                goto L_1E835EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.FleetOrder;
            L_1E835EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E83894;
            if (this.FleetOrder == 0) {
                x0 = t1;
                goto L_1E838A4;
            }
            if (this.HasMaxDurationToggle == 0) {
                x0 = this.HasMaxDurationToggle;
                goto L_1E838A4;
            }
            UnityEngine.UI.Toggle.set_isOn(this.HasMaxDurationToggle, (MEM32(this.FleetOrder + 0x30) > 0 ? 1 : 0));
            if (this.MaxDurationSlider == 0) {
                x0 = this.MaxDurationSlider;
                goto L_1E838A4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.MaxDurationSlider);
            if (this.FleetOrder == 0) {
                x0 = t2;
                goto L_1E838A4;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_1E838A4;
            }
            UnityEngine.GameObject.SetActive(t2, (MEM32(this.FleetOrder + 0x30) > 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.GetMaxDurationRealSecondsSliderValueFromFleet(this);
            if (this.MaxDurationSlider == 0) goto L_1E838A4;
            t3 = INDIRECT_CALL(MEM64(MEM64(this.MaxDurationSlider) + 0x428))(this.MaxDurationSlider, MEM64(MEM64(this.MaxDurationSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshMaxDurationSliderText(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.TitleLabel;
                x21 = this.FleetOrder;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E836A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.TitleLabel;
            x21 = this.FleetOrder;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E836A0:
            if (*(0x3B067FB) != 0) goto L_1E836C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E836C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E836D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E836D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E838A4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t4;
                goto L_1E838A4;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, t4, 0, MEM64(MEM64(x21) + 0x1C0), x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t5;
                goto L_1E838A4;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t5, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            if (this.FleetOrder == 0) {
                x0 = t6;
                goto L_1E838A4;
            }
            if (this.RequeueWhenCompletedToggle == 0) {
                x0 = this.RequeueWhenCompletedToggle;
                goto L_1E838A4;
            }
            UnityEngine.UI.Toggle.set_isOn(this.RequeueWhenCompletedToggle, (MEM32(this.FleetOrder + 0x38) == 2 ? 1 : 0));
            if (this.RequeueWhenCompletedToggle == 0) {
                x0 = this.RequeueWhenCompletedToggle;
                goto L_1E838A4;
            }
            t7 = UnityEngine.Component.get_gameObject(this.RequeueWhenCompletedToggle);
            if (this.FleetOrder == 0) {
                x0 = t7;
                goto L_1E838A4;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.FleetOrder) + 0x1F8))(this.FleetOrder, MEM64(MEM64(this.FleetOrder) + 0x200), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t8;
                goto L_1E838A4;
            }
            UnityEngine.GameObject.SetActive(t7, (t8 & 1));
            if (this.FleetOrder == 0) goto L_1E838A4;
            if (this.RestrictedCreditsToggle == 0) {
                x0 = this.RestrictedCreditsToggle;
                goto L_1E838A4;
            }
            UnityEngine.UI.Toggle.set_isOn(this.RestrictedCreditsToggle, (MEM8(this.FleetOrder + 0x20) == 0 ? 1 : 0));
            if (this.FleetOrder == 0) goto L_1E838A4;
            if (this.UnlimitedCreditsToggle == 0) {
                x0 = this.UnlimitedCreditsToggle;
                goto L_1E838A4;
            }
            UnityEngine.UI.Toggle.set_isOn(this.UnlimitedCreditsToggle, MEM8(this.FleetOrder + 0x20));
            if (this.RestrictedCreditsToggle == 0) goto L_1E838A4;
            if (MEM64(this.RestrictedCreditsToggle + 0x110) == 0) {
                x0 = MEM64(this.RestrictedCreditsToggle + 0x110);
                goto L_1E838A4;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.RestrictedCreditsToggle + 0x110));
            if (this.RestrictedCreditsToggle == 0) goto L_1E838A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E838A4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RestrictedCreditsToggleOnValueChanged()));
            if (MEM64(this.RestrictedCreditsToggle + 0x110) == 0) goto L_1E838A4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.RestrictedCreditsToggle + 0x110), x0);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshAvailableSpendLabel(this);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshEditAvailableSpendButton(this);
            if (this.AvailableCreditsRoot == 0) {
                x0 = this.AvailableCreditsRoot;
                goto L_1E838A4;
            }
            t9 = UnityEngine.Component.get_gameObject(this.AvailableCreditsRoot);
            if (this.FleetOrder == 0) {
                x0 = t9;
                goto L_1E838A4;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.FleetOrder) + 0x208))(this.FleetOrder, MEM64(MEM64(this.FleetOrder) + 0x210), x2, x3, x4, x5, x6, x7);
            if (t9 == 0) {
                x0 = t10;
                goto L_1E838A4;
            }
            UnityEngine.GameObject.SetActive(t9, (t10 & 1)); // tail call
            return;
            L_1E83894:
            return;
            L_1E838A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83A34 Offset: 0x1E83A34
        private void RestrictedCreditsToggleOnValueChanged(bool value)
        {
            if ((value & 1) == 0) {
                x0 = this.FleetOrder;
                x1 = value;
                x19 = this;
                goto L_1E83A74;
            }
            if (this.FleetOrder == 0) {
                x0 = this.FleetOrder;
                goto L_1E83AA0;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SetAsRestrictedCreditsSpend(this.FleetOrder, this.Fleet);
            if (this.FleetOrder == 0) {
                x0 = this.FleetOrder;
                goto L_1E83AA0;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.set_Credits(this.FleetOrder, 0);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.ShowEditAvailableCredits(this); // tail call
            return;
            L_1E83A74:
            if (x0 == 0) goto L_1E83AA0;
            MEM8(x0 + 0x20) = 1;
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.ApplyChangeFleetOrderAvailableCredits(this, 0);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshAvailableSpendLabel(this);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshEditAvailableSpendButton(this); // tail call
            return;
            L_1E83AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83AA4 Offset: 0x1E83AA4
        private void ShowEditAvailableCredits()
        {
            if ((*(0x3B0A557) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E83AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EnterNumberScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<ShowEditAvailableCredits>b__22_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Enter credits" /* string literal */);
            *(0x3B0A557) = 1;
            L_1E83AF8:
            if (*(0x3B067FC) != 0) goto L_1E83B18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E83B18:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E83BBC;
            if (this.FleetOrder == 0) goto L_1E83BBC;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(this.FleetOrder + 0x1C));
            il2cpp_helper_0xB0EBB0(typeof(System.Action<EnterNumberScreen>));
            if (x0 == 0) goto L_1E83BBC;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.<ShowEditAvailableCredits>b__22_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0, 0, "Enter credits" /* string literal */, x0);
            return;
            L_1E83BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83CD0 Offset: 0x1E83CD0
        private int TotalAvailableCredits()
        {
            if ((*(0x3B0A558) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E83CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A558) = 1;
            L_1E83CFC:
            if (this.FleetOrder == 0) goto L_1E83D80;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM32(this.FleetOrder + 0x1C);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E83D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM32(this.FleetOrder + 0x1C);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E83D20:
            if (*(0x3B067FB) != 0) goto L_1E83D40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E83D40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E83D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E83D54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E83D80;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E83D80;
            }
            return (MEM32(t1 + 0x160) + x19);
            L_1E83D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83D84 Offset: 0x1E83D84
        private void EditAvailableCreditsButtonClick()
        {
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.ShowEditAvailableCredits(this); // tail call
            return;
        }

        // RVA: 0x1E83D88 Offset: 0x1E83D88
        private void Screen_EnterNumberConfirmed(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue)
        {
            local_8 = newValue;
            if ((*(0x3B0A559) & 1) != 0) {
                x0 = this;
                x1 = handler;
                x19 = this;
                x2 = enteredValue;
                x20 = enteredValue;
                x3 = newValue;
                goto L_1E83DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0A559) = 1;
            L_1E83DC0:
            if ((enteredValue & 1) == 0) goto L_1E83E20;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (t1 < 1) goto L_1E83E50;
            if (this.FleetOrder == 0) {
                x0 = this.FleetOrder;
                goto L_1E83E60;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SetAsRestrictedCreditsSpend(this.FleetOrder, this.Fleet);
            t2 = System.Nullable<int>.get_Value((sp + 8));
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.ApplyChangeFleetOrderAvailableCredits(this, t2);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshAvailableSpendLabel(this);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshEditAvailableSpendButton(this);
            goto L_1E83E50;
            L_1E83E20:
            if (this.FleetOrder == 0) goto L_1E83E60;
            if (MEM8(this.FleetOrder + 0x20) == 0) goto L_1E83E50;
            if (this.UnlimitedCreditsToggle == 0) {
                x0 = this.UnlimitedCreditsToggle;
                goto L_1E83E60;
            }
            UnityEngine.UI.Toggle.set_isOn(this.UnlimitedCreditsToggle, 1); // tail call
            return;
            L_1E83E50:
            return;
            L_1E83E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83BC0 Offset: 0x1E83BC0
        private void ApplyChangeFleetOrderAvailableCredits(int newCredits)
        {
            if ((*(0x3B0A55A) & 1) != 0) {
                x1 = newCredits;
                x19 = newCredits;
                x20 = this;
                goto L_1E83BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A55A) = 1;
            L_1E83BF8:
            if (this.FleetOrder == 0) {
                x0 = this.FleetOrder;
                goto L_1E83CCC;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.set_Credits(this.FleetOrder, newCredits);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM32(this.FleetOrder + 0x1C);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E83C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM32(this.FleetOrder + 0x1C);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E83C28:
            if (*(0x3B067FB) != 0) goto L_1E83C48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E83C48:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E83C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E83C5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E83CCC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.Fleet == 0) {
                x0 = t1;
                goto L_1E83CCC;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.Fleet);
            if (t1 == 0) {
                x0 = t2;
                goto L_1E83CCC;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(t1, (x21 - newCredits), 0x11, 0, t2, 0, 0, 0);
            return;
            L_1E83CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E839F4 Offset: 0x1E839F4
        private void RefreshEditAvailableSpendButton()
        {
            if (this.EditAvailableCreditsButton == 0) {
                x0 = this.EditAvailableCreditsButton;
                goto L_1E83A30;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EditAvailableCreditsButton);
            if (this.FleetOrder == 0) {
                x0 = t1;
                goto L_1E83A30;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1E83A30;
            }
            UnityEngine.GameObject.SetActive(t1, (MEM8(this.FleetOrder + 0x20) == 0 ? 1 : 0)); // tail call
            return;
            L_1E83A30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8392C Offset: 0x1E8392C
        private void RefreshAvailableSpendLabel()
        {
            if ((*(0x3B0A55B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E83964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A55B) = 1;
            L_1E83964:
            if (this.FleetOrder == 0) goto L_1E839F0;
            if (MEM8(this.FleetOrder + 0x20) == 0) {
                x19 = this.AvailableCreditsLabel;
                x8 = this.FleetOrder;
                goto L_1E839A0;
            }
            if (this.AvailableCreditsLabel == 0) goto L_1E839F0;
            x19 = this.AvailableCreditsLabel;
            goto L_1E839E0;
            L_1E839A0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = MEM32(x8 + 0x1C);
                goto L_1E839BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = MEM32(x8 + 0x1C);
            L_1E839BC:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t1;
                goto L_1E839F0;
            }
            L_1E839E0:
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1E839F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E838FC Offset: 0x1E838FC
        private void RefreshMaxDurationSliderText()
        {
            t1 = Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.GetMaxDurationSliderText(this);
            if (this.DurationTimeLabel == 0) {
                x0 = t1;
                goto L_1E83928;
            }
            goto MEM64(MEM64(this.DurationTimeLabel) + 0x558); // indirect jump / switch
            L_1E83928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83E64 Offset: 0x1E83E64
        private string GetMaxDurationSliderText()
        {
            if ((*(0x3B0A55C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E83E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A55C) = 1;
            L_1E83E9C:
            if (this.FleetOrder == 0) goto L_1E83F48;
            if (MEM32(this.FleetOrder + 0x30) <= 0) goto L_1E83F30;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E83EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E83EC8:
            if (*(0x3B067FB) != 0) goto L_1E83EE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E83EE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E83EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E83EFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E83F48;
            if (this.FleetOrder == 0) goto L_1E83F48;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1E83F48;
            }
            return Pixelfactor.IP.Engine.DateAndTimeUtils.GetShortTimespanDescriptionFromRealSeconds(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), 0); // tail call
            L_1E83F30:
            return "-" /* string literal */;
            L_1E83F48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83F4C Offset: 0x1E83F4C
        private float GetMaxDurationRealSecondsFromSlider(float value)
        {
            t1 = powf(f0, this.MaxDurationPower);
            return x0;
        }

        // RVA: 0x1E838A8 Offset: 0x1E838A8
        private float GetMaxDurationRealSecondsSliderValueFromFleet()
        {
            if (this.FleetOrder == 0) {
                x0 = this;
                goto L_1E838F8;
            }
            return powf(((((int)((((int)(MEM32(this.FleetOrder + 0x30))) - this.MinOrderDurationRealSeconds))) / ((int)((this.MaxOrderDurationRealSeconds - this.MinOrderDurationRealSeconds)))) >= 0 ? min((((int)((((int)(MEM32(this.FleetOrder + 0x30))) - this.MinOrderDurationRealSeconds))) / ((int)((this.MaxOrderDurationRealSeconds - this.MinOrderDurationRealSeconds)))), ?) : 0), (? / this.MaxDurationPower)); // tail call
            L_1E838F8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1E83F94 Offset: 0x1E83F94
        public void .ctor()
        {
            MEM64((this + 0x118)) = *(0x2B42180);
            this.MaxDurationPower = 0x40800000;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E83FB4 Offset: 0x1E83FB4
        private void <awake>b__18_0(float value)
        {
            if ((*(0x3B0A55D) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E83FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A55D) = 1;
            f8 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E83FF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.FleetOrder;
                goto L_1E84004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.FleetOrder;
            L_1E84004:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E84084;
            if (this.HasMaxDurationToggle == 0) {
                x0 = t1;
                goto L_1E84094;
            }
            if (MEM8(this.HasMaxDurationToggle + 0x118) == 0) goto L_1E84084;
            t2 = powf(f8, this.MaxDurationPower);
            if (this.FleetOrder == 0) goto L_1E84094;
            MEM32(this.FleetOrder + 0x30) = ((int)((this.MinOrderDurationRealSeconds + ((t2 < 0 ? 0 : min(((int)(t2)), ?)) * (this.MaxOrderDurationRealSeconds - this.MinOrderDurationRealSeconds)))));
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshMaxDurationSliderText(this); // tail call
            return;
            L_1E84084:
            return;
            L_1E84094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E84098 Offset: 0x1E84098
        private void <awake>b__18_1(bool value)
        {
            if ((*(0x3B0A55E) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E840D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A55E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E840D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.FleetOrder;
                goto L_1E840EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.FleetOrder;
            L_1E840EC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E84170;
            if (this.FleetOrder == 0) {
                x0 = t1;
                goto L_1E841C0;
            }
            if ((value & 1) == 0) {
                x21 = this.FleetOrder;
                goto L_1E84184;
            }
            if (MEM32(this.FleetOrder + 0x30) > 0) goto L_1E84154;
            t2 = powf(0, this.MaxDurationPower);
            MEM32(this.FleetOrder + 0x30) = ((int)((this.MinOrderDurationRealSeconds + ((this.MaxOrderDurationRealSeconds - this.MinOrderDurationRealSeconds) * (t2 < 0 ? 0 : min(((int)(t2)), ?))))));
            L_1E84154:
            if (this.MaxDurationSlider == 0) {
                x0 = this.MaxDurationSlider;
                goto L_1E841C0;
            }
            t3 = UnityEngine.Component.get_gameObject(this.MaxDurationSlider);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E841C0;
            }
            x0 = t3;
            x1 = 1;
            goto L_1E841A0;
            L_1E84170:
            return;
            L_1E84184:
            MEM32(x21 + 0x30) = 0;
            if (this.MaxDurationSlider == 0) {
                x0 = this.MaxDurationSlider;
                goto L_1E841C0;
            }
            t4 = UnityEngine.Component.get_gameObject(this.MaxDurationSlider);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E841C0;
            }
            x0 = t4;
            x1 = 0;
            L_1E841A0:
            UnityEngine.GameObject.SetActive(x0, x1);
            Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.RefreshMaxDurationSliderText(this); // tail call
            return;
            L_1E841C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E841C4 Offset: 0x1E841C4
        private void <awake>b__18_2(bool value)
        {
            if ((*(0x3B0A55F) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E84200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A55F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E84200:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.FleetOrder;
                goto L_1E84214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.FleetOrder;
            L_1E84214:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E84240;
            if (this.FleetOrder == 0) {
                x0 = t1;
                goto L_1E84250;
            }
            MEM32(this.FleetOrder + 0x38) = ((value & 1) != 0 ? (1 + 1) : 1);
            L_1E84240:
            return;
            L_1E84250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E84254 Offset: 0x1E84254
        private void <ShowEditAvailableCredits>b__22_0(EnterNumberScreen screen)
        {
            if ((*(0x3B0A560) & 1) != 0) {
                x0 = this;
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_1E84290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.Screen_EnterNumberConfirmed()));
            *(0x3B0A560) = 1;
            L_1E84290:
            if (screen == 0) goto L_1E842E8;
            MEM32(screen + 0xC8) = 0x64;
            t1 = Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.TotalAvailableCredits(this);
            MEM32(screen + 0xCC) = t1;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            if (x0 == 0) goto L_1E842E8;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen.Screen_EnterNumberConfirmed()));
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.add_EnterNumberConfirmed(screen, x0); // tail call
            return;
            L_1E842E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
