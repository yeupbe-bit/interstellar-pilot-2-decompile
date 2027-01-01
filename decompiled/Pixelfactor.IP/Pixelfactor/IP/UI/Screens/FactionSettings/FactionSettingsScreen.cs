// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FactionSettings
// TypeDefIndex: 769
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FactionSettings
{
    public class FactionSettingsScreen : EngineScreen
    {
        // ---- Fields ----
        public Toggle TradeIllegalCargoToggle; // 0xB8
        public Button PreferredFormationButton; // 0xC0
        public Button RandomizePilotTitleButton; // 0xC8
        public TextMeshProUGUI PreferredFormationLabel; // 0xD0
        public Image PreferredFormationImage; // 0xD8
        public Button RenamePilotButton; // 0xE0
        public Button RenamePilotTitleButton; // 0xE8
        public Button AutopilotExcludeSectorsButton; // 0xF0
        private Faction faction; // 0xF8
        public Button RenameFactionButton; // 0x100
        public Button RenameFactionShortNameButton; // 0x108
        public Text PilotTitleText; // 0x110
        public Text PilotNameText; // 0x118
        public Text FactionNameText; // 0x120
        public Text FactionShortNameText; // 0x128

        // ---- Methods ----

        // RVA: 0x1E87F08 Offset: 0x1E87F08
        protected override void awake()
        {
            if ((*(0x3B0A58B) & 1) != 0) {
                x19 = this;
                goto L_1E87FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.AutopilotExcludeSectorsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.PreferredFormationButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RandomizePilotTitleButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenameFactionButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenameFactionShortNameButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenamePilotButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenamePilotTitleButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.TradeIllegalCargoToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A58B) = 1;
            L_1E87FB0:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.RenamePilotButton == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenamePilotButtonClick()));
            if (MEM64(this.RenamePilotButton + 0xF8) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenamePilotButton + 0xF8), x0);
            if (this.RenamePilotTitleButton == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenamePilotTitleButtonClick()));
            if (MEM64(this.RenamePilotTitleButton + 0xF8) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenamePilotTitleButton + 0xF8), x0);
            if (this.RenameFactionButton == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenameFactionButtonClick()));
            if (MEM64(this.RenameFactionButton + 0xF8) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameFactionButton + 0xF8), x0);
            if (this.RenameFactionShortNameButton == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RenameFactionShortNameButtonClick()));
            if (MEM64(this.RenameFactionShortNameButton + 0xF8) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameFactionShortNameButton + 0xF8), x0);
            if (this.AutopilotExcludeSectorsButton == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.AutopilotExcludeSectorsButtonClick()));
            if (MEM64(this.AutopilotExcludeSectorsButton + 0xF8) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AutopilotExcludeSectorsButton + 0xF8), x0);
            if (this.PreferredFormationButton == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.PreferredFormationButtonClick()));
            if (MEM64(this.PreferredFormationButton + 0xF8) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PreferredFormationButton + 0xF8), x0);
            if (this.RandomizePilotTitleButton == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.RandomizePilotTitleButtonClick()));
            if (MEM64(this.RandomizePilotTitleButton + 0xF8) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RandomizePilotTitleButton + 0xF8), x0);
            if (this.TradeIllegalCargoToggle == 0) goto L_1E88220;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E88220;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.TradeIllegalCargoToggle_ValueChanged()));
            if (MEM64(this.TradeIllegalCargoToggle + 0x110) == 0) goto L_1E88220;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.TradeIllegalCargoToggle + 0x110), x0); // tail call
            return;
            L_1E88220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88224 Offset: 0x1E88224
        private void TradeIllegalCargoToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0A58C) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E88260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A58C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E88260:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1E88274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.faction;
            L_1E88274:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E88298;
            if (this.faction == 0) {
                x0 = t1;
                goto L_1E882A8;
            }
            MEM8(this.faction + 0x1F1) = (value & 1);
            L_1E88298:
            return;
            L_1E882A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E882AC Offset: 0x1E882AC
        protected override void refresh()
        {
            if ((*(0x3B0A58D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E8831C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.TradeIllegalCargoToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0A58D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E8831C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1E8833C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            L_1E8833C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E88440;
            if (this.faction == 0) {
                x0 = t1;
                goto L_1E885DC;
            }
            if (this.FactionNameText == 0) {
                x0 = this.FactionNameText;
                goto L_1E885DC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.FactionNameText) + 0x5E8))(this.FactionNameText, MEM64(this.faction + 0x1C0), MEM64(MEM64(this.FactionNameText) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.faction == 0) {
                x0 = t2;
                goto L_1E885DC;
            }
            if (this.FactionShortNameText == 0) {
                x0 = this.FactionShortNameText;
                goto L_1E885DC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.FactionShortNameText) + 0x5E8))(this.FactionShortNameText, MEM64(this.faction + 0x1E8), MEM64(MEM64(this.FactionShortNameText) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.faction == 0) {
                x0 = t3;
                goto L_1E885DC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x38);
                goto L_1E883B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.faction + 0x38);
            L_1E883B4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E8841C;
            if (this.faction == 0) {
                x0 = t4;
                goto L_1E885DC;
            }
            if (MEM64(this.faction + 0x38) == 0) {
                x0 = t4;
                goto L_1E885DC;
            }
            if (this.PreferredFormationImage == 0) {
                x0 = this.PreferredFormationImage;
                goto L_1E885DC;
            }
            UnityEngine.UI.Image.set_sprite(this.PreferredFormationImage, MEM64(MEM64(this.faction + 0x38) + 0x30));
            if (this.faction == 0) goto L_1E885DC;
            if (MEM64(this.faction + 0x38) == 0) goto L_1E885DC;
            if (this.PreferredFormationLabel == 0) {
                x0 = this.PreferredFormationLabel;
                goto L_1E885DC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.PreferredFormationLabel) + 0x558))(this.PreferredFormationLabel, MEM64(MEM64(this.faction + 0x38) + 0x20), MEM64(MEM64(this.PreferredFormationLabel) + 0x560), x3, x4, x5, x6, x7);
            goto L_1E88440;
            L_1E8841C:
            if (this.PreferredFormationLabel == 0) {
                x0 = this.PreferredFormationLabel;
                goto L_1E885DC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.PreferredFormationLabel) + 0x558))(this.PreferredFormationLabel, "[None]" /* string literal */, MEM64(MEM64(this.PreferredFormationLabel) + 0x560), x3, x4, x5, x6, x7);
            L_1E88440:
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E885DC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t7 + 0x4B0);
                goto L_1E88468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t7 + 0x4B0);
            L_1E88468:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1E884FC;
            }
            t9 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E885DC;
            }
            if (MEM64(t9 + 0x4B0) == 0) {
                x0 = t9;
                goto L_1E885DC;
            }
            if (MEM64(MEM64(t9 + 0x4B0) + 0x48) == 0) {
                x0 = t9;
                goto L_1E885DC;
            }
            if (this.PilotNameText == 0) {
                x0 = t9;
                goto L_1E885DC;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.PilotNameText) + 0x5E8))(this.PilotNameText, MEM64(MEM64(MEM64(t9 + 0x4B0) + 0x48) + 0xA0), MEM64(MEM64(this.PilotNameText) + 0x5F0), x3, x4, x5, x6, x7);
            t11 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E885DC;
            }
            if (MEM64(t11 + 0x4B0) == 0) {
                x0 = t11;
                goto L_1E885DC;
            }
            if (MEM64(MEM64(t11 + 0x4B0) + 0x48) == 0) {
                x0 = t11;
                goto L_1E885DC;
            }
            if (this.PilotTitleText == 0) {
                x0 = t11;
                goto L_1E885DC;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.PilotTitleText) + 0x5E8))(this.PilotTitleText, MEM64(MEM64(MEM64(t11 + 0x4B0) + 0x48) + 0x18), MEM64(MEM64(this.PilotTitleText) + 0x5F0), x3, x4, x5, x6, x7);
            x0 = t12;
            L_1E884FC:
            if (this.TradeIllegalCargoToggle == 0) goto L_1E885DC;
            if (MEM64(this.TradeIllegalCargoToggle + 0x110) == 0) {
                x0 = MEM64(this.TradeIllegalCargoToggle + 0x110);
                goto L_1E885DC;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.TradeIllegalCargoToggle + 0x110));
            if (this.faction == 0) goto L_1E885DC;
            if (this.TradeIllegalCargoToggle == 0) {
                x0 = this.TradeIllegalCargoToggle;
                goto L_1E885DC;
            }
            UnityEngine.UI.Toggle.set_isOn(this.TradeIllegalCargoToggle, MEM8(this.faction + 0x1F1));
            if (this.TradeIllegalCargoToggle == 0) goto L_1E885DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E885DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.TradeIllegalCargoToggle_ValueChanged()));
            if (MEM64(this.TradeIllegalCargoToggle + 0x110) == 0) goto L_1E885DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.TradeIllegalCargoToggle + 0x110), x0);
            t13 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E885DC;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t13);
            if (t14 == 0) {
                x0 = t14;
                goto L_1E885DC;
            }
            if (MEM64(t14 + 0xA0) == 0) {
                x0 = t14;
                goto L_1E885DC;
            }
            if (MEM64(MEM64(t14 + 0xA0) + 0x38) == 0) {
                x0 = t14;
                goto L_1E885DC;
            }
            if (this.AutopilotExcludeSectorsButton == 0) {
                x0 = t14;
                goto L_1E885DC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.AutopilotExcludeSectorsButton, (MEM32(MEM64(MEM64(t14 + 0xA0) + 0x38) + 0x20) > 1 ? 1 : 0)); // tail call
            return;
            L_1E885DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E885E0 Offset: 0x1E885E0
        private void AutopilotExcludeSectorsButtonClick()
        {
            if ((*(0x3B0A58E) & 1) != 0) {
                x0 = this;
                goto L_1E88624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c.<AutopilotExcludeSectorsButtonClick>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            *(0x3B0A58E) = 1;
            L_1E88624:
            if (*(0x3B067FC) != 0) goto L_1E88644;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E88644:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E88704;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
                goto L_1E8867C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            L_1E8867C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E886E4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Action<UniverseMapScreen>));
                goto L_1E886A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Action<UniverseMapScreen>));
            L_1E886A0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E88704;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c.<AutopilotExcludeSectorsButtonClick>b__18_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1E886E4:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(x19, x20, 0); // tail call
            return;
            L_1E88704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88708 Offset: 0x1E88708
        private void PreferredFormationButtonClick()
        {
            if ((*(0x3B0A58F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E88750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<FleetFormationStylePickerScreen, FleetFormationStyle>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<PreferredFormationButtonClick>b__19_0()));
            *(0x3B0A58F) = 1;
            L_1E88750:
            if (*(0x3B067FC) != 0) goto L_1E88770;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E88770:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E88844;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E887A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E887A4:
            if (*(0x3B067FB) != 0) goto L_1E887C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E887C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E887D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E887D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E88844;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E88844;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Action<FleetFormationStylePickerScreen, FleetFormationStyle>));
            if (x0 == 0) goto L_1E88844;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<PreferredFormationButtonClick>b__19_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetFormationStylePickerScreen(x20, MEM64(t1 + 0x38), x0); // tail call
            return;
            L_1E88844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88848 Offset: 0x1E88848
        private void RandomizePilotTitleButtonClick()
        {
            if ((*(0x3B0A590) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E888CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c.<RandomizePilotTitleButtonClick>b__20_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            *(0x3B0A590) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E888CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E888DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E888DC:
            if (*(0x3B067FB) != 0) goto L_1E888FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E888FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E88910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E88910:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E88A68;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1E88A68;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E88940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E88940:
            if (*(0x3B07B16) != 0) goto L_1E88960;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E88960:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E88974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E88974:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E88A68;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E88A68;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c);
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x5A8);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
                goto L_1E889A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c);
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x5A8);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            L_1E889A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1E88A10;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<string, bool>));
                goto L_1E889CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<string, bool>));
            L_1E889CC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E88A68;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c.<RandomizePilotTitleButtonClick>b__20_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_1E88A10:
            t1 = System.Linq.Enumerable.Where<object>(x21, x22);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (x20 == 0) {
                x0 = t2;
                goto L_1E88A68;
            }
            MEM64(x20 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), t2);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E88A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88A6C Offset: 0x1E88A6C
        private void OnRenamePilotConfirmed(RenameUnitScreen sender, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_1E88AE4;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E88AF0;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E88AF0;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(t1 + 0x4B0) + 0x48);
                goto L_1E88AF0;
            }
            MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0xA0) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0xA0), newName);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E88AF0;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = t2;
                goto L_1E88AF0;
            }
            if (MEM64(MEM64(t2 + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(t2 + 0x4B0) + 0x48);
                goto L_1E88AF0;
            }
            Pixelfactor.IP.Engine.Person.RefreshName(MEM64(MEM64(t2 + 0x4B0) + 0x48));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E88AE4:
            return;
            L_1E88AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88AF4 Offset: 0x1E88AF4
        private void OnRenamePilotTitleConfirmed(RenameUnitScreen sender, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_1E88B44;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E88B50;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E88B50;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(t1 + 0x4B0) + 0x48);
                goto L_1E88B50;
            }
            MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0x18) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0x18), newName);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E88B44:
            return;
            L_1E88B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88B54 Offset: 0x1E88B54
        private void OnRenameFactionConfirmed(RenameUnitScreen sender, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_1E88B98;
            if (this.faction == 0) {
                x0 = this;
                x1 = sender;
                x2 = rename;
                x3 = newName;
                goto L_1E88BA0;
            }
            MEM64(this.faction + 0x1C0) = newName;
            IL2CPP_WRITE_BARRIER((this.faction + 0x1c0), newName);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1E88BA0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ClearGeneratedName(this.faction);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E88B98:
            return;
            L_1E88BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88BA4 Offset: 0x1E88BA4
        private void OnRenameFactionShortNameConfirmed(RenameUnitScreen sender, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_1E88BE8;
            if (this.faction == 0) {
                x0 = this;
                x1 = sender;
                x2 = rename;
                x3 = newName;
                goto L_1E88BF0;
            }
            MEM64(this.faction + 0x1E8) = newName;
            IL2CPP_WRITE_BARRIER((this.faction + 0x1e8), newName);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1E88BF0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ClearGeneratedName(this.faction);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E88BE8:
            return;
            L_1E88BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88BF4 Offset: 0x1E88BF4
        private void RenamePilotButtonClick()
        {
            if ((*(0x3B0A591) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E88C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenamePilotConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A591) = 1;
            L_1E88C34:
            if (*(0x3B067FC) != 0) goto L_1E88C54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E88C54:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E88D38;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E88D38;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E88D38;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = t1;
                goto L_1E88D38;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E88D38;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E88D38;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E88D38;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E88D38;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E88D38;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenamePilotConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0xA0), MEM32(t3 + 0x570), MEM32(t5 + 0x574), x0, 0, 0); // tail call
            return;
            L_1E88D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88D3C Offset: 0x1E88D3C
        private void RenamePilotTitleButtonClick()
        {
            if ((*(0x3B0A592) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E88D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenamePilotTitleConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A592) = 1;
            L_1E88D7C:
            if (*(0x3B067FC) != 0) goto L_1E88D9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E88D9C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E88E80;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E88E80;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E88E80;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = t1;
                goto L_1E88E80;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E88E80;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E88E80;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E88E80;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E88E80;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E88E80;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenamePilotTitleConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0x18), MEM32(t3 + 0x578), MEM32(t5 + 0x57C), x0, 0, 0); // tail call
            return;
            L_1E88E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88E84 Offset: 0x1E88E84
        private void RenameFactionButtonClick()
        {
            if ((*(0x3B0A593) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E88EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenameFactionConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A593) = 1;
            L_1E88EC4:
            if (*(0x3B067FC) != 0) goto L_1E88EE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E88EE4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E88FB0;
            if (this.faction == 0) goto L_1E88FB0;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E88FB0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E88FB0;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E88FB0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E88FB0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E88FB0;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenameFactionConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.faction + 0x1C0), MEM32(t2 + 0x240), MEM32(t4 + 0x23C), x0, 0, 0); // tail call
            return;
            L_1E88FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E88FB4 Offset: 0x1E88FB4
        private void RenameFactionShortNameButtonClick()
        {
            if ((*(0x3B0A594) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E88FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenameFactionShortNameConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A594) = 1;
            L_1E88FF4:
            if (*(0x3B067FC) != 0) goto L_1E89014;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E89014:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E890E0;
            if (this.faction == 0) goto L_1E890E0;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E890E0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E890E0;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E890E0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E890E0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E890E0;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.OnRenameFactionShortNameConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.faction + 0x1E8), MEM32(t2 + 0x234), MEM32(t4 + 0x238), x0, 0, 0); // tail call
            return;
            L_1E890E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E890E4 Offset: 0x1E890E4
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x1E890EC Offset: 0x1E890EC
        public void set_Faction(Faction value)
        {
            this.faction = value;
            IL2CPP_WRITE_BARRIER((this + 0xF8), value); // tail call
            return;
        }

        // RVA: 0x1E890F4 Offset: 0x1E890F4
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E890FC Offset: 0x1E890FC
        private void <PreferredFormationButtonClick>b__19_0(FleetFormationStylePickerScreen picker, FleetFormationStyle newStyle)
        {
            if ((*(0x3B0A595) & 1) != 0) {
                x1 = picker;
                x19 = this;
                x2 = newStyle;
                x20 = picker;
                x21 = newStyle;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E8913C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A595) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E8913C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E8914C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E8914C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1E8916C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1E8916C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E89180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E89180:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E89284;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E89284;
            }
            MEM64(t1 + 0x38) = newStyle;
            IL2CPP_WRITE_BARRIER((t1 + 0x38), newStyle);
            if (MEM8(x23 + 0x7FB) != 0) goto L_1E891C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1E891C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E891D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E891D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E89284;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50);
                goto L_1E89284;
            }
            t2 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.get_HasDefaultFleetSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E8925C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E89204;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E89204:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1E89220;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1E89220:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E89234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E89234:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E89284;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_1E89284;
            if (newStyle == 0) goto L_1E89284;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) == 0) goto L_1E89284;
            MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) + 0x20) = MEM32(newStyle + 0x18);
            L_1E8925C:
            if (picker == 0) goto L_1E89284;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(picker);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E89284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
