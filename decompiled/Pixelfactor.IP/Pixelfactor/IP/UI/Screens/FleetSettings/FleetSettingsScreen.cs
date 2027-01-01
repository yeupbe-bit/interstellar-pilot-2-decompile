// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetSettings
// TypeDefIndex: 732
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetSettings
{
    public class FleetSettingsScreen : EngineScreen
    {
        // ---- Fields ----
        public Button UseDefaultsButton; // 0xB8
        public Button SetAsDefaultsButton; // 0xC0
        public Button ApplyToAllFleetsButton; // 0xC8
        public AdvancedOrdersController AdvancedOrdersController; // 0xD0
        public StanceSettingsController StanceSettingsController; // 0xD8
        public IEnumerable<Fleet> Fleets; // 0xE0
        public TextMeshProUGUI TitleLabel; // 0xE8

        // ---- Methods ----

        // RVA: 0x1E7CAA0 Offset: 0x1E7CAA0
        protected override void awake()
        {
            if ((*(0x3B0A502) & 1) != 0) {
                x19 = this;
                goto L_1E7CB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.ApplyToAllFleetsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.ChooseHomeUnitButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.OnSettingValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.SetAsDefaultsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.UseDefaultsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A502) = 1;
            L_1E7CB1C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.AdvancedOrdersController == 0) goto L_1E7CCE0;
            if (MEM64(this.AdvancedOrdersController + 0xB8) == 0) goto L_1E7CCE0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.ChooseHomeUnitButtonClick()));
            if (MEM64(MEM64(this.AdvancedOrdersController + 0xB8) + 0xF8) == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(this.AdvancedOrdersController + 0xB8) + 0xF8), x0);
            if (this.SetAsDefaultsButton == 0) goto L_1E7CCE0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.SetAsDefaultsButtonClick()));
            if (MEM64(this.SetAsDefaultsButton + 0xF8) == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetAsDefaultsButton + 0xF8), x0);
            if (this.UseDefaultsButton == 0) goto L_1E7CCE0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.UseDefaultsButtonClick()));
            if (MEM64(this.UseDefaultsButton + 0xF8) == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UseDefaultsButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            if (x0 == 0) goto L_1E7CCE0;
            Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.OnSettingValueChanged()));
            if (this.AdvancedOrdersController == 0) goto L_1E7CCE0;
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.add_SettingValueChanged(this.AdvancedOrdersController, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            if (x0 == 0) goto L_1E7CCE0;
            Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.OnSettingValueChanged()));
            if (this.StanceSettingsController == 0) goto L_1E7CCE0;
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.add_SettingValueChanged(this.StanceSettingsController, x0);
            if (this.ApplyToAllFleetsButton == 0) goto L_1E7CCE0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.ApplyToAllFleetsButtonClick()));
            if (MEM64(this.ApplyToAllFleetsButton + 0xF8) == 0) goto L_1E7CCE0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ApplyToAllFleetsButton + 0xF8), x0); // tail call
            return;
            L_1E7CCE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7CCE4 Offset: 0x1E7CCE4
        private void OnSettingValueChanged()
        {
            Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.RefreshUseDefaultsEnabled(this);
            Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.RefreshSetAsDefaultsButtonEnabled(this); // tail call
            return;
        }

        // RVA: 0x1E7CEF8 Offset: 0x1E7CEF8
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.AdvancedOrdersController == 0) {
                x0 = this.AdvancedOrdersController;
                goto L_1E7CF74;
            }
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Init(this.AdvancedOrdersController, this.Fleets);
            if (this.StanceSettingsController == 0) {
                x0 = this.StanceSettingsController;
                goto L_1E7CF74;
            }
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.Init(this.StanceSettingsController, this.Fleets);
            t1 = Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.GetFleetNameText(this);
            if (this.TitleLabel == 0) {
                x0 = t1;
                goto L_1E7CF74;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TitleLabel) + 0x558))(this.TitleLabel, t1, MEM64(MEM64(this.TitleLabel) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.RefreshUseDefaultsEnabled(this);
            Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.RefreshSetAsDefaultsButtonEnabled(this); // tail call
            return;
            L_1E7CF74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7D148 Offset: 0x1E7D148
        protected override void update()
        {
            if ((*(0x3B0A503) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E7D194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A503) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E7D194:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.get_SingleFleet(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.ApplyToAllFleetsButton;
                x20 = t1;
                goto L_1E7D1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.ApplyToAllFleetsButton;
            x20 = t1;
            L_1E7D1C4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E7D258;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7D1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7D1F0:
            if (*(0x3B067FB) != 0) goto L_1E7D210;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7D210:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7D224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7D224:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7D274;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E7D274;
            }
            if (MEM64(t3 + 0x1A8) == 0) {
                x0 = t3;
                goto L_1E7D274;
            }
            if (x19 != 0) goto L_1E7D260;
            x0 = t3;
            x1 = (MEM32(MEM64(t3 + 0x1A8) + 0x18) > 1 ? 1 : 0);
            goto L_1E7D274;
            L_1E7D258:
            if (x19 == 0) {
                x1 = 0;
                goto L_1E7D274;
            }
            L_1E7D260:
            UnityEngine.UI.Selectable.set_interactable(x19, 0); // tail call
            return;
            L_1E7D274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7CDD4 Offset: 0x1E7CDD4
        public void RefreshSetAsDefaultsButtonEnabled()
        {
            if ((*(0x3B0A504) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E7CE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A504) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E7CE18:
            t1 = Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.get_SingleFleet(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.SetAsDefaultsButton;
                x21 = t1;
                goto L_1E7CE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.SetAsDefaultsButton;
            x21 = t1;
            L_1E7CE3C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E7CEC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7CE68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7CE68:
            if (*(0x3B067FB) != 0) goto L_1E7CE88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7CE88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7CE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7CE9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7CEF4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_1E7CEF4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) == 0) goto L_1E7CEEC;
            t3 = Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.AnyFleetHasDifferentSettingsToDefaults(this);
            if (x19 != 0) {
                x0 = t3;
                goto L_1E7CED0;
            }
            x0 = t3;
            goto L_1E7CEF4;
            L_1E7CEC8:
            if (x19 == 0) {
                x0 = 0;
                goto L_1E7CEF4;
            }
            x0 = 0;
            L_1E7CED0:
            UnityEngine.UI.Selectable.set_interactable(x19, (x0 & 1)); // tail call
            return;
            L_1E7CEEC:
            if (x19 != 0) {
                x0 = 1;
                goto L_1E7CED0;
            }
            x0 = 1;
            L_1E7CEF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7CCFC Offset: 0x1E7CCFC
        public void RefreshUseDefaultsEnabled()
        {
            if ((*(0x3B0A505) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7CD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A505) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7CD34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.UseDefaultsButton;
                goto L_1E7CD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.UseDefaultsButton;
            L_1E7CD48:
            if (*(0x3B067FB) != 0) goto L_1E7CD68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7CD68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7CD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7CD7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7CDD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50);
                goto L_1E7CDD0;
            }
            t1 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.get_HasDefaultFleetSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50));
            if ((t1 & 1) == 0) goto L_1E7CDAC;
            t2 = Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.AnyFleetHasDifferentSettingsToDefaults(this);
            if (x19 != 0) {
                x0 = t2;
                goto L_1E7CDB4;
            }
            x0 = t2;
            goto L_1E7CDD0;
            L_1E7CDAC:
            if (x19 == 0) {
                x0 = 0;
                goto L_1E7CDD0;
            }
            x0 = 0;
            L_1E7CDB4:
            UnityEngine.UI.Selectable.set_interactable(x19, (x0 & 1)); // tail call
            return;
            L_1E7CDD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7D2FC Offset: 0x1E7D2FC
        private bool AnyFleetHasDifferentSettingsToDefaults()
        {
            if ((*(0x3B0A506) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1E7D364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0A506) = 1;
            x20 = 0x3b0a000;
            L_1E7D364:
            if (this.Fleets == 0) goto L_1E7D3B4;
            if (MEM16(MEM64(this.Fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.Fleets;
                goto L_1E7D3A4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.Fleets) + 0xB0) + 8);
            x19 = this.Fleets;
            x8 = MEM64(this.Fleets);
            x9 = MEM16(MEM64(this.Fleets) + 0x12A);
            L_1E7D38C:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7D3BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7D38C;
            }
            L_1E7D3A4:
            il2cpp_helper_0xB00148(x19);
            goto L_1E7D3C8;
            L_1E7D3B4:
            x0 = 1;
            goto L_1E7D5B4;
            L_1E7D3BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7D3C8:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1E7D5D8;
            }
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = 0x3b06000;
            x26 = 1;
            L_1E7D404:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1E7D434;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E7D41C:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7D444;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7D41C;
            }
            L_1E7D434:
            il2cpp_helper_0xB00148(x19);
            goto L_1E7D450;
            L_1E7D444:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7D450:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E7D53C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E7D490;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E7D478:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7D4A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7D478;
            }
            L_1E7D490:
            il2cpp_helper_0xB00148(x19);
            goto L_1E7D4AC;
            L_1E7D4A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7D4AC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.CreateFromFleet(t3);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = t4;
                goto L_1E7D4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = t4;
            L_1E7D4D4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1E7D4E8;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x7FB) = x26;
            L_1E7D4E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7D4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7D4FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7D5CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_1E7D5D0;
            if (x21 == 0) goto L_1E7D5D4;
            t5 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem.IsSameAs(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1E7D404;
            }
            if (x19 != 0) {
                x0 = t5;
                x20 = 0;
                x21 = 1;
                x23 = 5;
                goto L_1E7D54C;
            }
            x0 = t5;
            x20 = 0;
            x21 = 1;
            x23 = 5;
            goto L_1E7D5A4;
            L_1E7D53C:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 6;
                goto L_1E7D5A4;
            }
            x20 = 0;
            x21 = 0;
            x23 = 6;
            L_1E7D54C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E7D57C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E7D564:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7D58C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7D564;
            }
            L_1E7D57C:
            il2cpp_helper_0xB00148(x19);
            goto L_1E7D598;
            L_1E7D58C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7D598:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t6;
            L_1E7D5A4:
            if (x20 != 0) goto L_1E7D5DC;
            x0 = ((x23 == 5 ? 1 : 0) & x21);
            L_1E7D5B4:
            return x0;
            L_1E7D5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7D5D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7D5D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7D5D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7D5DC:
            il2cpp_helper_0xAF5570(x20);
            goto L_1E7D604;
            L_1E7D604:
            if (x1 != 1) {
                x21 = x0;
                goto L_1E7D630;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            if (x19 != 0) {
                x0 = t8;
                x20 = MEM64(t7);
                x21 = 0;
                x23 = 0;
                goto L_1E7D54C;
            }
            x0 = t8;
            x20 = MEM64(t7);
            x21 = 0;
            x23 = 0;
            goto L_1E7D5A4;
            L_1E7D630:
            if (x19 == 0) {
                x20 = 0;
                goto L_1E7D690;
            }
            x20 = 0;
            L_1E7D638:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E7D668;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E7D650:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7D678;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7D650;
            }
            L_1E7D668:
            il2cpp_helper_0xB00148(x19);
            goto L_1E7D684;
            L_1E7D678:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7D684:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E7D690:
            if (x20 != 0) goto L_1E7D69C;
            _Unwind_Resume(x21);
            L_1E7D69C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1E7D638;
            }
            x21 = x0;
            goto L_1E7D690;
        }

        // RVA: 0x1E7D6B4 Offset: 0x1E7D6B4
        private void ApplyToAllFleetsButtonClick()
        {
            if ((*(0x3B0A507) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.HashSet<Fleet>));
                goto L_1E7D758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Fleet>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT("All fleets have been updated" /* string literal */);
            *(0x3B0A507) = 1;
            x20 = &slot(typeof(System.Collections.Generic.HashSet<Fleet>));
            L_1E7D758:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E7D918;
            System.Collections.Generic.HashSet<object>.ctor(x0, this.Fleets);
            t1 = Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.get_SingleFleet(this);
            t2 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.CreateFromFleet(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7D7B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7D7B8:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1E7D7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1E7D7D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E7D7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E7D7EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7D918;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E7D918;
            }
            if (MEM64(t3 + 0x1A8) == 0) {
                x0 = MEM64(t3 + 0x1A8);
                goto L_1E7D918;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t3 + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x23 = &slot("All fleets have been updated" /* string literal */);
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<Fleet>.Contains()));
            L_1E7D850:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E7D89C;
            }
            t6 = System.Collections.Generic.HashSet<object>.Contains(x20, x22);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1E7D850;
            }
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.ApplyToFleet(x21, x22);
            if (x22 == 0) goto L_1E7D914;
            Pixelfactor.IP.Engine.Fleet.SetFormationPositions(x22);
            goto L_1E7D850;
            L_1E7D89C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E7D8A8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (*(0x3B067FC) != 0) {
                x19 = 0x3b06000;
                goto L_1E7D8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = 0x3b06000;
            L_1E7D8D4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1E7D918;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), MEM64(x23));
            return;
            L_1E7D914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7D918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E7D92C;
            L_1E7D92C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1E7D960;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1E7D8A8;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1E7D960:
            x21 = 0;
            goto L_1E7D96C;
            L_1E7D96C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1E7D984;
            _Unwind_Resume(x20);
            L_1E7D984:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E7D990 Offset: 0x1E7D990
        private void SetAsDefaultsButtonClick()
        {
            if ((*(0x3B0A508) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7D9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A508) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7D9C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E7D9D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E7D9D4:
            if (*(0x3B067FB) != 0) goto L_1E7D9F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7D9F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7DA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7DA08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7DA4C;
            t1 = Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.get_SingleFleet(this);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = t1;
                goto L_1E7DA4C;
            }
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.SetDefaultFleetSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50), t1);
            Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.RefreshUseDefaultsEnabled(this);
            Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.RefreshSetAsDefaultsButtonEnabled(this); // tail call
            return;
            L_1E7DA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7DA50 Offset: 0x1E7DA50
        private void UseDefaultsButtonClick()
        {
            if ((*(0x3B0A509) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E7DAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0A509) = 1;
            L_1E7DAB8:
            if (this.Fleets == 0) {
                x20 = this.Fleets;
                goto L_1E7DD04;
            }
            if (MEM16(MEM64(this.Fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.Fleets;
                goto L_1E7DAF8;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.Fleets) + 0xB0) + 8);
            x20 = this.Fleets;
            x8 = MEM64(this.Fleets);
            x9 = MEM16(MEM64(this.Fleets) + 0x12A);
            L_1E7DAE0:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7DB08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7DAE0;
            }
            L_1E7DAF8:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7DB14;
            L_1E7DB08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7DB14:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1E7DD08;
            }
            x0 = t1;
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = 0x3b06000;
            x27 = 1;
            L_1E7DB50:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E7DB80;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7DB68:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7DB90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7DB68;
            }
            L_1E7DB80:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7DB9C;
            L_1E7DB90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7DB9C:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E7DC74;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1E7DBDC;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7DBC4:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7DBEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7DBC4;
            }
            L_1E7DBDC:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7DBF8;
            L_1E7DBEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7DBF8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = t3;
                goto L_1E7DC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = t3;
            L_1E7DC18:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1E7DC2C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x7FB) = x27;
            L_1E7DC2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7DC40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7DC40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7DCF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50);
                goto L_1E7DCFC;
            }
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.RestoreFleetSettingsToDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50), x22);
            if (x22 == 0) goto L_1E7DD00;
            Pixelfactor.IP.Engine.Fleet.SetFormationPositions(x22);
            goto L_1E7DB50;
            L_1E7DC74:
            x21 = 0;
            L_1E7DC78:
            if (x20 == 0) goto L_1E7DCD4;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1E7DCAC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7DC94:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7DCBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7DC94;
            }
            L_1E7DCAC:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7DCC8;
            L_1E7DCBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7DCC8:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E7DCD4:
            if (x21 != 0) goto L_1E7DD0C;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E7DCF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7DCFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7DD00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7DD04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7DD08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7DD0C:
            il2cpp_helper_0xAF5570(x21);
            goto L_1E7DD34;
            L_1E7DD34:
            if (x1 != 1) goto L_1E7DD4C;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x21 = MEM64(t5);
            goto L_1E7DC78;
            L_1E7DD4C:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_1E7DDB0;
            }
            x19 = x0;
            x21 = 0;
            L_1E7DD58:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1E7DD88;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7DD70:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7DD98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7DD70;
            }
            L_1E7DD88:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7DDA4;
            L_1E7DD98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7DDA4:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E7DDB0:
            if (x21 != 0) goto L_1E7DDBC;
            _Unwind_Resume(x19);
            L_1E7DDBC:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_1E7DD58;
            }
            x19 = x0;
            goto L_1E7DDB0;
        }

        // RVA: 0x1E7D278 Offset: 0x1E7D278
        public Fleet get_SingleFleet()
        {
            if ((*(0x3B0A50A) & 1) != 0) {
                x19 = this;
                goto L_1E7D2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            *(0x3B0A50A) = 1;
            L_1E7D2B0:
            if (this.Fleets == 0) goto L_1E7D2EC;
            t1 = System.Linq.Enumerable.Count<object>(this.Fleets);
            if (t1 != 1) goto L_1E7D2EC;
            return System.Linq.Enumerable.First<object>(this.Fleets); // tail call
            L_1E7D2EC:
            return 0;
        }

        // RVA: 0x1E7CF78 Offset: 0x1E7CF78
        private string GetFleetNameText()
        {
            if ((*(0x3B0A50B) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
                goto L_1E7D004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Fleet, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c.<GetFleetNameText>b__19_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple fleets]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            *(0x3B0A50B) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
            L_1E7D004:
            t1 = System.Linq.Enumerable.Count<object>(this.Fleets);
            if (t1 != 1) {
                x8 = this.Fleets;
                goto L_1E7D04C;
            }
            t2 = System.Linq.Enumerable.First<object>(this.Fleets);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E7D144;
            }
            return Pixelfactor.IP.Engine.Fleet.GetFriendlyName(t2, 1); // tail call
            L_1E7D04C:
            t3 = System.Linq.Enumerable.Count<object>(x8);
            if (t3 <= 3) goto L_1E7D07C;
            return "[Multiple fleets]" /* string literal */;
            L_1E7D07C:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c);
                x19 = this.Fleets;
                x20 = &slot(", " /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c));
                goto L_1E7D0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c);
            x19 = this.Fleets;
            x20 = &slot(", " /* string literal */);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c));
            L_1E7D0A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(x20);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E7D110;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x20);
                x21 = &slot(typeof(System.Func<Fleet, string>));
                goto L_1E7D0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = MEM64(x20);
            x21 = &slot(typeof(System.Func<Fleet, string>));
            L_1E7D0CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7D144;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c.<GetFleetNameText>b__19_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1E7D110:
            t4 = System.Linq.Enumerable.Select<object, object>(x19, x21);
            return System.String.Join(x20, t4); // tail call
            L_1E7D144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7DDD4 Offset: 0x1E7DDD4
        private void ChooseHomeUnitButtonClick()
        {
            if ((*(0x3B0A50C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Action));
                goto L_1E7DE14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<ChooseHomeUnitButtonClick>b__20_0()));
            *(0x3B0A50C) = 1;
            x21 = &slot(typeof(System.Action));
            L_1E7DE14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7DE58;
            System.Action.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<ChooseHomeUnitButtonClick>b__20_0()));
            Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.Change(this.Fleets, x0); // tail call
            return;
            L_1E7DE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7DE5C Offset: 0x1E7DE5C
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E7DE64 Offset: 0x1E7DE64
        private void <ChooseHomeUnitButtonClick>b__20_0()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E7DE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7DE90:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7DED0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E7DED0;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E7DED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
