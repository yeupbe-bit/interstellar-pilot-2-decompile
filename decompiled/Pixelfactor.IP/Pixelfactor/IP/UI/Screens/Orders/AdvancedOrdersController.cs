// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders
// TypeDefIndex: 560
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders
{
    public class AdvancedOrdersController : MonoBehaviour
    {
        // ---- Fields ----
        public Button ClearHomeBaseButton; // 0x18
        public Button FormationStyleButton; // 0x20
        public Image FormationStyleImage; // 0x28
        public TextMeshProUGUI FleetFormationStyleText; // 0x30
        public Slider FormationTightnessSlider; // 0x38
        public Toggle PreferToDockDontCareToggle; // 0x40
        public Toggle PreferToDockAlwaysDockToggle; // 0x48
        public Toggle PreferToDockAlwaysUndockToggle; // 0x50
        public Toggle CollectCargo_AmmoToggle; // 0x58
        public Toggle CollectCargo_TradableToggle; // 0x60
        public Toggle CollectCargo_IncompatibleAmmoToggle; // 0x68
        public Toggle PreferToCloakToggle; // 0x70
        public Toggle NotifyWhenOrderCompleteToggle; // 0x78
        public Toggle NotifyHostileTargetScannedToggle; // 0x80
        public Toggle NotifyAbandonedUnitScannedToggle; // 0x88
        public Toggle NotifyWhenAbandonedCargoFoundToggle; // 0x90
        public TextMeshProUGUI NotifyWhenOrderCompleteLabel; // 0x98
        public TextMeshProUGUI NotifyHostileTargetScannedLabel; // 0xA0
        public TextMeshProUGUI NotifyAbandonedUnitScannedLabel; // 0xA8
        public TextMeshProUGUI NotifyWhenAbandonedCargoFoundLabel; // 0xB0
        public Button ChooseHomeBaseButton; // 0xB8
        private IEnumerable<Fleet> fleets; // 0xC0
        public Slider MaxJumpsSlider; // 0xC8
        public Text MaxJumpsText; // 0xD0
        public Text HomeBaseText; // 0xD8
        public GameObject MaxJumpsRoot; // 0xE0
        private float lastTimeAdjustFormationTightness; // 0xE8
        private bool adjustFormationTightness; // 0xEC
        public TextMeshProUGUI PreferToCloakLabel; // 0xF0
        public TextMeshProUGUI FormationTightnessLabel; // 0xF8
        private bool hasAddedListeners; // 0x100
        private SettingValueChangedHandler SettingValueChanged; // 0x108

        // ---- Methods ----

        // RVA: 0x21C8C38 Offset: 0x21C8C38
        public void add_SettingValueChanged(SettingValueChangedHandler value)
        {
            if ((*(0x3B0C41C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21C8C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            *(0x3B0C41C) = 1;
            L_21C8C6C:
            x20 = (this + 0x108);
            x21 = this.SettingValueChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            L_21C8C7C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21C8CA4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21C8CD0;
            }
            x8 = t1;
            L_21C8CA4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21C8C7C;
            }
            return;
            L_21C8CD0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21C8CD8 Offset: 0x21C8CD8
        public void remove_SettingValueChanged(SettingValueChangedHandler value)
        {
            if ((*(0x3B0C41D) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21C8D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            *(0x3B0C41D) = 1;
            L_21C8D0C:
            x20 = (this + 0x108);
            x21 = this.SettingValueChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            L_21C8D1C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21C8D44;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21C8D70;
            }
            x8 = t1;
            L_21C8D44:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21C8D1C;
            }
            return;
            L_21C8D70:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21C8D78 Offset: 0x21C8D78
        public void Init(IEnumerable<Fleet> fleets)
        {
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RemoveListeners(this);
            this.fleets = fleets;
            IL2CPP_WRITE_BARRIER((this + 0xC0), fleets);
            if (MEM64((this + 0xC0) + 0x8) == 0) {
                x0 = MEM64((this + 0xC0) + 0x8);
                goto L_21C8DFC;
            }
            UnityEngine.UI.Slider.set_wholeNumbers(MEM64((this + 0xC0) + 0x8), 1);
            if (this.MaxJumpsSlider == 0) {
                x0 = this.MaxJumpsSlider;
                goto L_21C8DFC;
            }
            UnityEngine.UI.Slider.set_minValue(this.MaxJumpsSlider, 0);
            if (this.MaxJumpsSlider == 0) {
                x0 = this.MaxJumpsSlider;
                goto L_21C8DFC;
            }
            UnityEngine.UI.Slider.set_maxValue(this.MaxJumpsSlider, 0);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshControls(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.AddListeners(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this); // tail call
            return;
            L_21C8DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C993C Offset: 0x21C993C
        private void RaiseValueChanged()
        {
            if (this.SettingValueChanged == 0) goto L_21C9954;
            goto MEM64(this.SettingValueChanged + 0x18); // indirect jump / switch
            L_21C9954:
            return;
        }

        // RVA: 0x21C8E00 Offset: 0x21C8E00
        private void RemoveListeners()
        {
            if (this.MaxJumpsSlider == 0) {
                x0 = this;
                goto L_21C8F5C;
            }
            if (MEM64(this.MaxJumpsSlider + 0x120) == 0) {
                x0 = MEM64(this.MaxJumpsSlider + 0x120);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.MaxJumpsSlider + 0x120));
            if (this.PreferToDockDontCareToggle == 0) goto L_21C8F5C;
            if (MEM64(this.PreferToDockDontCareToggle + 0x110) == 0) {
                x0 = MEM64(this.PreferToDockDontCareToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.PreferToDockDontCareToggle + 0x110));
            if (this.PreferToDockAlwaysDockToggle == 0) goto L_21C8F5C;
            if (MEM64(this.PreferToDockAlwaysDockToggle + 0x110) == 0) {
                x0 = MEM64(this.PreferToDockAlwaysDockToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.PreferToDockAlwaysDockToggle + 0x110));
            if (this.PreferToDockAlwaysUndockToggle == 0) goto L_21C8F5C;
            if (MEM64(this.PreferToDockAlwaysUndockToggle + 0x110) == 0) {
                x0 = MEM64(this.PreferToDockAlwaysUndockToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.PreferToDockAlwaysUndockToggle + 0x110));
            if (this.CollectCargo_AmmoToggle == 0) goto L_21C8F5C;
            if (MEM64(this.CollectCargo_AmmoToggle + 0x110) == 0) {
                x0 = MEM64(this.CollectCargo_AmmoToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.CollectCargo_AmmoToggle + 0x110));
            if (this.CollectCargo_TradableToggle == 0) goto L_21C8F5C;
            if (MEM64(this.CollectCargo_TradableToggle + 0x110) == 0) {
                x0 = MEM64(this.CollectCargo_TradableToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.CollectCargo_TradableToggle + 0x110));
            if (this.CollectCargo_IncompatibleAmmoToggle == 0) goto L_21C8F5C;
            if (MEM64(this.CollectCargo_IncompatibleAmmoToggle + 0x110) == 0) {
                x0 = MEM64(this.CollectCargo_IncompatibleAmmoToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.CollectCargo_IncompatibleAmmoToggle + 0x110));
            if (this.PreferToCloakToggle == 0) goto L_21C8F5C;
            if (MEM64(this.PreferToCloakToggle + 0x110) == 0) {
                x0 = MEM64(this.PreferToCloakToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.PreferToCloakToggle + 0x110));
            if (this.NotifyWhenOrderCompleteToggle == 0) goto L_21C8F5C;
            if (MEM64(this.NotifyWhenOrderCompleteToggle + 0x110) == 0) {
                x0 = MEM64(this.NotifyWhenOrderCompleteToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.NotifyWhenOrderCompleteToggle + 0x110));
            if (this.NotifyHostileTargetScannedToggle == 0) goto L_21C8F5C;
            if (MEM64(this.NotifyHostileTargetScannedToggle + 0x110) == 0) {
                x0 = MEM64(this.NotifyHostileTargetScannedToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.NotifyHostileTargetScannedToggle + 0x110));
            if (this.NotifyAbandonedUnitScannedToggle == 0) goto L_21C8F5C;
            if (MEM64(this.NotifyAbandonedUnitScannedToggle + 0x110) == 0) {
                x0 = MEM64(this.NotifyAbandonedUnitScannedToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.NotifyAbandonedUnitScannedToggle + 0x110));
            if (this.NotifyWhenAbandonedCargoFoundToggle == 0) goto L_21C8F5C;
            if (MEM64(this.NotifyWhenAbandonedCargoFoundToggle + 0x110) == 0) {
                x0 = MEM64(this.NotifyWhenAbandonedCargoFoundToggle + 0x110);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.NotifyWhenAbandonedCargoFoundToggle + 0x110));
            if (this.FormationTightnessSlider == 0) goto L_21C8F5C;
            if (MEM64(this.FormationTightnessSlider + 0x120) == 0) {
                x0 = MEM64(this.FormationTightnessSlider + 0x120);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.FormationTightnessSlider + 0x120));
            if (this.FormationStyleButton == 0) goto L_21C8F5C;
            if (MEM64(this.FormationStyleButton + 0xF8) == 0) {
                x0 = MEM64(this.FormationStyleButton + 0xF8);
                goto L_21C8F5C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.FormationStyleButton + 0xF8)); // tail call
            return;
            L_21C8F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C928C Offset: 0x21C928C
        private void AddListeners()
        {
            if ((*(0x3B0C41E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C93A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.ClearHomeBaseButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.FormationStyleButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.FormationTightnessSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.MaxJumpsSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyAbandonedUnitScannedToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyHostileTargetScannedToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyWhenAbandonedCargoFoundToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyWhenOrderCompleteToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.PreferToCloakToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_5()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C41E) = 1;
            L_21C93A8:
            if (this.ClearHomeBaseButton == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.ClearHomeBaseButtonClick()));
            if (MEM64(this.ClearHomeBaseButton + 0xF8) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearHomeBaseButton + 0xF8), x0);
            if (this.MaxJumpsSlider == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.MaxJumpsSliderValueChanged()));
            if (MEM64(this.MaxJumpsSlider + 0x120) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MaxJumpsSlider + 0x120), x0);
            if (this.PreferToDockDontCareToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_0()));
            if (MEM64(this.PreferToDockDontCareToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PreferToDockDontCareToggle + 0x110), x0);
            if (this.PreferToDockAlwaysDockToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_1()));
            if (MEM64(this.PreferToDockAlwaysDockToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PreferToDockAlwaysDockToggle + 0x110), x0);
            if (this.PreferToDockAlwaysUndockToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_2()));
            if (MEM64(this.PreferToDockAlwaysUndockToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PreferToDockAlwaysUndockToggle + 0x110), x0);
            if (this.CollectCargo_AmmoToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_3()));
            if (MEM64(this.CollectCargo_AmmoToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CollectCargo_AmmoToggle + 0x110), x0);
            if (this.CollectCargo_TradableToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_4()));
            if (MEM64(this.CollectCargo_TradableToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CollectCargo_TradableToggle + 0x110), x0);
            if (this.CollectCargo_IncompatibleAmmoToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<AddListeners>b__37_5()));
            if (MEM64(this.CollectCargo_IncompatibleAmmoToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CollectCargo_IncompatibleAmmoToggle + 0x110), x0);
            if (this.PreferToCloakToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.PreferToCloakToggleValueChanged()));
            if (MEM64(this.PreferToCloakToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PreferToCloakToggle + 0x110), x0);
            if (this.NotifyWhenOrderCompleteToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyWhenOrderCompleteToggleValueChanged()));
            if (MEM64(this.NotifyWhenOrderCompleteToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.NotifyWhenOrderCompleteToggle + 0x110), x0);
            if (this.NotifyHostileTargetScannedToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyHostileTargetScannedToggleValueChanged()));
            if (MEM64(this.NotifyHostileTargetScannedToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.NotifyHostileTargetScannedToggle + 0x110), x0);
            if (this.NotifyAbandonedUnitScannedToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyAbandonedUnitScannedToggleValueChanged()));
            if (MEM64(this.NotifyAbandonedUnitScannedToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.NotifyAbandonedUnitScannedToggle + 0x110), x0);
            if (this.NotifyWhenAbandonedCargoFoundToggle == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.NotifyWhenAbandonedCargoFoundToggleValueChanged()));
            if (MEM64(this.NotifyWhenAbandonedCargoFoundToggle + 0x110) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.NotifyWhenAbandonedCargoFoundToggle + 0x110), x0);
            if (this.FormationTightnessSlider == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.FormationTightnessSliderValueChanged()));
            if (MEM64(this.FormationTightnessSlider + 0x120) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.FormationTightnessSlider + 0x120), x0);
            if (this.FormationStyleButton == 0) goto L_21C981C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C981C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.FormationStyleButtonClick()));
            if (MEM64(this.FormationStyleButton + 0xF8) == 0) goto L_21C981C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FormationStyleButton + 0xF8), x0); // tail call
            return;
            L_21C981C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C9958 Offset: 0x21C9958
        private void NotifyWhenOrderCompleteToggleValueChanged(bool value)
        {
            if ((*(0x3B0C41F) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_21C99B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C41F) = 1;
            L_21C99B4:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21C9BA4;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21C99F4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21C99DC:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9A04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C99DC;
            }
            L_21C99F4:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9A10;
            L_21C9A04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9A10:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21C9BA8;
            }
            x0 = t1;
            x20 = t1;
            x21 = (value & 1);
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21C9A40:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21C9A70;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9A58:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9A80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9A58;
            }
            L_21C9A70:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9A8C;
            L_21C9A80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9A8C:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C9B08;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21C9ACC;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9AB4:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9ADC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9AB4;
            }
            L_21C9ACC:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9AE8;
            L_21C9ADC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9AE8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21C9B9C;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_21C9BA0;
            }
            MEM8(MEM64(t3 + 0xC8) + 0x18) = x21;
            x0 = t3;
            goto L_21C9A40;
            L_21C9B08:
            x21 = 0;
            L_21C9B0C:
            if (x20 == 0) goto L_21C9B68;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21C9B40;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9B28:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9B50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9B28;
            }
            L_21C9B40:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9B5C;
            L_21C9B50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9B5C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C9B68:
            if (x21 != 0) goto L_21C9BAC;
            if (this.SettingValueChanged == 0) goto L_21C9B84;
            t5 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21C9B84:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this); // tail call
            return;
            L_21C9B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9BA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9BA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9BAC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21C9BC4;
            L_21C9BC4:
            if (x1 != 1) {
                x22 = x0;
                goto L_21C9BE4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_21C9B0C;
            L_21C9BE4:
            if (x20 == 0) {
                x21 = 0;
                goto L_21C9C44;
            }
            x21 = 0;
            L_21C9BEC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21C9C1C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9C04:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9C2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9C04;
            }
            L_21C9C1C:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9C38;
            L_21C9C2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9C38:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C9C44:
            if (x21 != 0) goto L_21C9C50;
            _Unwind_Resume(x22);
            L_21C9C50:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21C9BEC;
            }
            x22 = x0;
            goto L_21C9C44;
        }

        // RVA: 0x21C9C68 Offset: 0x21C9C68
        private void NotifyHostileTargetScannedToggleValueChanged(bool value)
        {
            if ((*(0x3B0C420) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_21C9CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C420) = 1;
            L_21C9CC4:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21C9EB4;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21C9D04;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21C9CEC:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9D14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9CEC;
            }
            L_21C9D04:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9D20;
            L_21C9D14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9D20:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21C9EB8;
            }
            x0 = t1;
            x20 = t1;
            x21 = (value & 1);
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21C9D50:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21C9D80;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9D68:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9D90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9D68;
            }
            L_21C9D80:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9D9C;
            L_21C9D90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9D9C:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C9E18;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21C9DDC;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9DC4:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9DEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9DC4;
            }
            L_21C9DDC:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9DF8;
            L_21C9DEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9DF8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21C9EAC;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_21C9EB0;
            }
            MEM8(MEM64(t3 + 0xC8) + 0x19) = x21;
            x0 = t3;
            goto L_21C9D50;
            L_21C9E18:
            x21 = 0;
            L_21C9E1C:
            if (x20 == 0) goto L_21C9E78;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21C9E50;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9E38:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9E60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9E38;
            }
            L_21C9E50:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9E6C;
            L_21C9E60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9E6C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C9E78:
            if (x21 != 0) goto L_21C9EBC;
            if (this.SettingValueChanged == 0) goto L_21C9E94;
            t5 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21C9E94:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this); // tail call
            return;
            L_21C9EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9EB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C9EBC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21C9ED4;
            L_21C9ED4:
            if (x1 != 1) {
                x22 = x0;
                goto L_21C9EF4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_21C9E1C;
            L_21C9EF4:
            if (x20 == 0) {
                x21 = 0;
                goto L_21C9F54;
            }
            x21 = 0;
            L_21C9EFC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21C9F2C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C9F14:
            if (MEM64(x10 - 0x8) == x1) goto L_21C9F3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9F14;
            }
            L_21C9F2C:
            il2cpp_helper_0xB00148(x20);
            goto L_21C9F48;
            L_21C9F3C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C9F48:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C9F54:
            if (x21 != 0) goto L_21C9F60;
            _Unwind_Resume(x22);
            L_21C9F60:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21C9EFC;
            }
            x22 = x0;
            goto L_21C9F54;
        }

        // RVA: 0x21C9F78 Offset: 0x21C9F78
        private void NotifyAbandonedUnitScannedToggleValueChanged(bool value)
        {
            if ((*(0x3B0C421) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_21C9FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C421) = 1;
            L_21C9FD4:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21CA1C4;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21CA014;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21C9FFC:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA024;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C9FFC;
            }
            L_21CA014:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA030;
            L_21CA024:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA030:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21CA1C8;
            }
            x0 = t1;
            x20 = t1;
            x21 = (value & 1);
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CA060:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CA090;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA078:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA0A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA078;
            }
            L_21CA090:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA0AC;
            L_21CA0A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA0AC:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CA128;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CA0EC;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA0D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA0FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA0D4;
            }
            L_21CA0EC:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA108;
            L_21CA0FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA108:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21CA1BC;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_21CA1C0;
            }
            MEM8(MEM64(t3 + 0xC8) + 0x1A) = x21;
            x0 = t3;
            goto L_21CA060;
            L_21CA128:
            x21 = 0;
            L_21CA12C:
            if (x20 == 0) goto L_21CA188;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CA160;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA148:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA170;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA148;
            }
            L_21CA160:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA17C;
            L_21CA170:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA17C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CA188:
            if (x21 != 0) goto L_21CA1CC;
            if (this.SettingValueChanged == 0) goto L_21CA1A4;
            t5 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21CA1A4:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this); // tail call
            return;
            L_21CA1BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA1C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA1C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA1C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA1CC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CA1E4;
            L_21CA1E4:
            if (x1 != 1) {
                x22 = x0;
                goto L_21CA204;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_21CA12C;
            L_21CA204:
            if (x20 == 0) {
                x21 = 0;
                goto L_21CA264;
            }
            x21 = 0;
            L_21CA20C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CA23C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA224:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA24C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA224;
            }
            L_21CA23C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA258;
            L_21CA24C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA258:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CA264:
            if (x21 != 0) goto L_21CA270;
            _Unwind_Resume(x22);
            L_21CA270:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21CA20C;
            }
            x22 = x0;
            goto L_21CA264;
        }

        // RVA: 0x21CA288 Offset: 0x21CA288
        private void NotifyWhenAbandonedCargoFoundToggleValueChanged(bool value)
        {
            if ((*(0x3B0C422) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_21CA2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C422) = 1;
            L_21CA2E4:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21CA4D4;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21CA324;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CA30C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA334;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA30C;
            }
            L_21CA324:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA340;
            L_21CA334:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA340:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21CA4D8;
            }
            x0 = t1;
            x20 = t1;
            x21 = (value & 1);
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CA370:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CA3A0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA388:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA3B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA388;
            }
            L_21CA3A0:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA3BC;
            L_21CA3B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA3BC:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CA438;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CA3FC;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA3E4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA40C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA3E4;
            }
            L_21CA3FC:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA418;
            L_21CA40C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA418:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21CA4CC;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_21CA4D0;
            }
            MEM8(MEM64(t3 + 0xC8) + 0x1B) = x21;
            x0 = t3;
            goto L_21CA370;
            L_21CA438:
            x21 = 0;
            L_21CA43C:
            if (x20 == 0) goto L_21CA498;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CA470;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA458:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA480;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA458;
            }
            L_21CA470:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA48C;
            L_21CA480:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA48C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CA498:
            if (x21 != 0) goto L_21CA4DC;
            if (this.SettingValueChanged == 0) goto L_21CA4B4;
            t5 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21CA4B4:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this); // tail call
            return;
            L_21CA4CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA4D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA4D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA4D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA4DC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CA4F4;
            L_21CA4F4:
            if (x1 != 1) {
                x22 = x0;
                goto L_21CA514;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_21CA43C;
            L_21CA514:
            if (x20 == 0) {
                x21 = 0;
                goto L_21CA574;
            }
            x21 = 0;
            L_21CA51C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CA54C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA534:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA55C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA534;
            }
            L_21CA54C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA568;
            L_21CA55C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA568:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CA574:
            if (x21 != 0) goto L_21CA580;
            _Unwind_Resume(x22);
            L_21CA580:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21CA51C;
            }
            x22 = x0;
            goto L_21CA574;
        }

        // RVA: 0x21CA598 Offset: 0x21CA598
        private void PreferToCloakToggleValueChanged(bool value)
        {
            if ((*(0x3B0C423) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_21CA5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C423) = 1;
            L_21CA5F4:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21CA7E4;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21CA634;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CA61C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA644;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA61C;
            }
            L_21CA634:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA650;
            L_21CA644:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA650:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21CA7E8;
            }
            x0 = t1;
            x20 = t1;
            x21 = (value & 1);
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CA680:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CA6B0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA698:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA6C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA698;
            }
            L_21CA6B0:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA6CC;
            L_21CA6C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA6CC:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CA748;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CA70C;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA6F4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA71C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA6F4;
            }
            L_21CA70C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA728;
            L_21CA71C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA728:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21CA7DC;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_21CA7E0;
            }
            MEM8(MEM64(t3 + 0xC8) + 0x2C) = x21;
            x0 = t3;
            goto L_21CA680;
            L_21CA748:
            x21 = 0;
            L_21CA74C:
            if (x20 == 0) goto L_21CA7A8;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CA780;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA768:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA790;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA768;
            }
            L_21CA780:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA79C;
            L_21CA790:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA79C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CA7A8:
            if (x21 != 0) goto L_21CA7EC;
            if (this.SettingValueChanged == 0) goto L_21CA7C4;
            t5 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21CA7C4:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this); // tail call
            return;
            L_21CA7DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA7E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA7E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CA7EC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CA804;
            L_21CA804:
            if (x1 != 1) {
                x22 = x0;
                goto L_21CA824;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_21CA74C;
            L_21CA824:
            if (x20 == 0) {
                x21 = 0;
                goto L_21CA884;
            }
            x21 = 0;
            L_21CA82C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CA85C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA844:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA86C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA844;
            }
            L_21CA85C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA878;
            L_21CA86C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA878:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CA884:
            if (x21 != 0) goto L_21CA890;
            _Unwind_Resume(x22);
            L_21CA890:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21CA82C;
            }
            x22 = x0;
            goto L_21CA884;
        }

        // RVA: 0x21CA8A8 Offset: 0x21CA8A8
        private void OnPreferToDockToggleChanged(bool value, DockedPreference dockedPreference)
        {
            if ((*(0x3B0C424) & 1) != 0) {
                x0 = this;
                x19 = this;
                x2 = dockedPreference;
                x21 = dockedPreference;
                x22 = value;
                goto L_21CA918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C424) = 1;
            L_21CA918:
            if (this.fleets == 0) goto L_21CAB58;
            if ((value & 1) == 0) goto L_21CAB58;
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21CA95C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CA944:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA96C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA944;
            }
            L_21CA95C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA978;
            L_21CA96C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA978:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x24 = &slot(typeof(System.IDisposable));
                goto L_21CABA8;
            }
            x0 = t1;
            x20 = t1;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x27 = &slot(typeof(UnityEngine.Object));
            L_21CA9AC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21CA9DC;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CA9C4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CA9EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CA9C4;
            }
            L_21CA9DC:
            il2cpp_helper_0xB00148(x20);
            goto L_21CA9F8;
            L_21CA9EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CA9F8:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CAAD4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21CAA38;
            }
            x0 = t2;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CAA20:
            if (MEM64(x10 - 0x8) == x1) goto L_21CAA48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CAA20;
            }
            L_21CAA38:
            il2cpp_helper_0xB00148(x20);
            goto L_21CAA54;
            L_21CAA48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CAA54:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t3;
                goto L_21CAA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t3;
            L_21CAA74:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CA9AC;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_21CAB9C;
            }
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = t4;
                goto L_21CABA0;
            }
            MEM32(MEM64(x22 + 0xC8) + 0x30) = dockedPreference;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x110);
                goto L_21CAAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(x22 + 0x110);
            L_21CAAAC:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21CA9AC;
            }
            if (MEM64(x22 + 0x110) == 0) {
                x0 = MEM64(x22 + 0x110);
                goto L_21CABA4;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(MEM64(x22 + 0x110));
            goto L_21CA9AC;
            L_21CAAD4:
            if (x20 == 0) {
                x21 = 0;
                x22 = 5;
                goto L_21CAB38;
            }
            x21 = 0;
            x22 = 5;
            L_21CAAE0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CAB10;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CAAF8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CAB20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CAAF8;
            }
            L_21CAB10:
            il2cpp_helper_0xB00148(x20);
            goto L_21CAB2C;
            L_21CAB20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CAB2C:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CAB38:
            if (x21 != 0) goto L_21CABAC;
            if (x22 == 5) goto L_21CAB48;
            if (x22 != 0) goto L_21CAB84;
            L_21CAB48:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshPreferToDockToggles(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this);
            L_21CAB58:
            if (this.SettingValueChanged == 0) goto L_21CAB84;
            goto MEM64(this.SettingValueChanged + 0x18); // indirect jump / switch
            L_21CAB84:
            return;
            L_21CAB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CABA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CABA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CABA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CABAC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CABDC;
            L_21CABDC:
            if (x1 != 1) {
                x22 = x0;
                goto L_21CAC04;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            if (x20 != 0) {
                x0 = t8;
                x21 = MEM64(t7);
                x22 = 0;
                goto L_21CAAE0;
            }
            x21 = MEM64(t7);
            x22 = 0;
            goto L_21CAB38;
            L_21CAC04:
            if (x20 == 0) {
                x21 = 0;
                goto L_21CAC64;
            }
            x21 = 0;
            L_21CAC0C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CAC3C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CAC24:
            if (MEM64(x10 - 0x8) == x1) goto L_21CAC4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CAC24;
            }
            L_21CAC3C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CAC58;
            L_21CAC4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CAC58:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CAC64:
            if (x21 != 0) goto L_21CAC70;
            _Unwind_Resume(x22);
            L_21CAC70:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21CAC0C;
            }
            x22 = x0;
            goto L_21CAC64;
        }

        // RVA: 0x21CAE78 Offset: 0x21CAE78
        private void OnCollectCargoToggleChanged(bool value, FleetCargoCollectionPreference fleetCargoCollectionPreference)
        {
            if ((*(0x3B0C425) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x2 = fleetCargoCollectionPreference;
                x20 = 0x3b0c000;
                goto L_21CAEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C425) = 1;
            x20 = 0x3b0c000;
            L_21CAEE0:
            if (this.CollectCargo_AmmoToggle == 0) goto L_21CB15C;
            if (this.CollectCargo_IncompatibleAmmoToggle == 0) goto L_21CB15C;
            if (this.CollectCargo_TradableToggle == 0) goto L_21CB15C;
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21CB15C;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                x23 = (MEM8(this.CollectCargo_TradableToggle + 0x118) == 0 ? (MEM8(this.CollectCargo_IncompatibleAmmoToggle + 0x118) == 0 ? MEM8(this.CollectCargo_AmmoToggle + 0x118) : (MEM8(this.CollectCargo_AmmoToggle + 0x118) | 2)) : ((MEM8(this.CollectCargo_IncompatibleAmmoToggle + 0x118) == 0 ? MEM8(this.CollectCargo_AmmoToggle + 0x118) : (MEM8(this.CollectCargo_AmmoToggle + 0x118) | 2)) | 4));
                goto L_21CAF5C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x23 = (MEM8(this.CollectCargo_TradableToggle + 0x118) == 0 ? (MEM8(this.CollectCargo_IncompatibleAmmoToggle + 0x118) == 0 ? MEM8(this.CollectCargo_AmmoToggle + 0x118) : (MEM8(this.CollectCargo_AmmoToggle + 0x118) | 2)) : ((MEM8(this.CollectCargo_IncompatibleAmmoToggle + 0x118) == 0 ? MEM8(this.CollectCargo_AmmoToggle + 0x118) : (MEM8(this.CollectCargo_AmmoToggle + 0x118) | 2)) | 4));
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CAF44:
            if (MEM64(x10 - 0x8) == x1) goto L_21CAF6C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CAF44;
            }
            L_21CAF5C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CAF78;
            L_21CAF6C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CAF78:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CB160;
            }
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(UnityEngine.Object));
            L_21CAFAC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CAFDC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CAFC4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CAFEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CAFC4;
            }
            L_21CAFDC:
            il2cpp_helper_0xB00148(x20);
            goto L_21CAFF8;
            L_21CAFEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CAFF8:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CB09C;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21CB038;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB020:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB048;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB020;
            }
            L_21CB038:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB054;
            L_21CB048:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB054:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t3;
                goto L_21CB074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t3;
            L_21CB074:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CAFAC;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21CB154;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21CB158;
            }
            MEM32(MEM64(x21 + 0xC8) + 0x40) = x23;
            x0 = t4;
            goto L_21CAFAC;
            L_21CB09C:
            if (x20 == 0) {
                x21 = 0;
                x23 = 7;
                goto L_21CB100;
            }
            x21 = 0;
            x23 = 7;
            L_21CB0A8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CB0D8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB0C0:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB0E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB0C0;
            }
            L_21CB0D8:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB0F4;
            L_21CB0E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB0F4:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CB100:
            if (x21 != 0) goto L_21CB164;
            if (x23 == 7) goto L_21CB110;
            if (x23 != 0) goto L_21CB13C;
            L_21CB110:
            if (this.SettingValueChanged == 0) goto L_21CB13C;
            goto MEM64(this.SettingValueChanged + 0x18); // indirect jump / switch
            L_21CB13C:
            return;
            L_21CB154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB15C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB164:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CB184;
            L_21CB184:
            if (x1 != 1) goto L_21CB1A4;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x20 != 0) {
                x0 = t7;
                x21 = MEM64(t6);
                x23 = 0;
                goto L_21CB0A8;
            }
            x21 = MEM64(t6);
            x23 = 0;
            goto L_21CB100;
            L_21CB1A4:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21CB208;
            }
            x19 = x0;
            x21 = 0;
            L_21CB1B0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CB1E0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB1C8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB1F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB1C8;
            }
            L_21CB1E0:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB1FC;
            L_21CB1F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB1FC:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CB208:
            if (x21 != 0) goto L_21CB214;
            _Unwind_Resume(x19);
            L_21CB214:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21CB1B0;
            }
            x19 = x0;
            goto L_21CB208;
        }

        // RVA: 0x21CB22C Offset: 0x21CB22C
        private void FormationStyleButtonClick()
        {
            if ((*(0x3B0C426) & 1) != 0) {
                x19 = this;
                goto L_21CB274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<FleetFormationStylePickerScreen, FleetFormationStyle>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<FormationStyleButtonClick>b__45_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C426) = 1;
            L_21CB274:
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x21 = t1;
                goto L_21CB2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = t1;
            L_21CB2A0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21CB354;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21CB2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_21CB2D4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x22 = 0;
                goto L_21CB304;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_21CB354;
            }
            if (MEM64(x21 + 0x30) == 0) goto L_21CB300;
            x22 = MEM64(MEM64(x21 + 0x30) + 0x10);
            goto L_21CB304;
            L_21CB300:
            x22 = 0;
            L_21CB304:
            il2cpp_helper_0xB0EBB0(typeof(System.Action<FleetFormationStylePickerScreen, FleetFormationStyle>));
            if (x0 == 0) goto L_21CB354;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<FormationStyleButtonClick>b__45_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetFormationStylePickerScreen(x20, x22, x0); // tail call
            return;
            L_21CB354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CB3D8 Offset: 0x21CB3D8
        private void FormationTightnessSliderValueChanged(float value)
        {
            if ((*(0x3B0C427) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = value;
                x19 = this;
                goto L_21CB448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C427) = 1;
            f8 = f0;
            L_21CB448:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21CB68C;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21CB488;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CB470:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB498;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB470;
            }
            L_21CB488:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB4A4;
            L_21CB498:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB4A4:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CB690;
            }
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 1;
            L_21CB4DC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CB50C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB4F4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB51C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB4F4;
            }
            L_21CB50C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB528;
            L_21CB51C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB528:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CB5E8;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CB568;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB550:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB578;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB550;
            }
            L_21CB568:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB584;
            L_21CB578:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB584:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21CB5A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21CB5A4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CB4DC;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21CB684;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21CB688;
            }
            MEM32(MEM64(x21 + 0xC8) + 0x3C) = f8;
            Pixelfactor.IP.Engine.Fleet.SetFormationPositions(x21);
            t5 = UnityEngine.Time.get_time();
            this.lastTimeAdjustFormationTightness = t5;
            this.adjustFormationTightness = x26;
            goto L_21CB4DC;
            L_21CB5E8:
            x21 = 0;
            L_21CB5EC:
            if (x20 == 0) goto L_21CB648;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CB620;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB608:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB630;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB608;
            }
            L_21CB620:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB63C;
            L_21CB630:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB63C:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CB648:
            if (x21 != 0) goto L_21CB694;
            if (this.SettingValueChanged == 0) goto L_21CB664;
            t7 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21CB664:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshFormationTightnessLabel(this); // tail call
            return;
            L_21CB684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB68C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB694:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CB6BC;
            L_21CB6BC:
            if (x1 != 1) goto L_21CB6D4;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x21 = MEM64(t8);
            goto L_21CB5EC;
            L_21CB6D4:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21CB738;
            }
            x19 = x0;
            x21 = 0;
            L_21CB6E0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CB710;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB6F8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB720;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB6F8;
            }
            L_21CB710:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB72C;
            L_21CB720:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB72C:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CB738:
            if (x21 != 0) goto L_21CB744;
            _Unwind_Resume(x19);
            L_21CB744:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21CB6E0;
            }
            x19 = x0;
            goto L_21CB738;
        }

        // RVA: 0x21CB78C Offset: 0x21CB78C
        private void ClearHomeBaseButtonClick()
        {
            if ((*(0x3B0C428) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21CB7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C428) = 1;
            L_21CB7E0:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21CB9DC;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21CB820;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CB808:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB830;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB808;
            }
            L_21CB820:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB83C;
            L_21CB830:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB83C:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CB9E0;
            }
            x0 = t1;
            x20 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CB868:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21CB898;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB880:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB8A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB880;
            }
            L_21CB898:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB8B4;
            L_21CB8A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB8B4:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CB938;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CB8F4;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB8DC:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB904;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB8DC;
            }
            L_21CB8F4:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB910;
            L_21CB904:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB910:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21CB9D8;
            }
            MEM64(t3 + 0x158) = 0;
            IL2CPP_WRITE_BARRIER((t3 + 0x158), 0);
            goto L_21CB868;
            L_21CB938:
            x21 = 0;
            L_21CB93C:
            if (x20 == 0) goto L_21CB998;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CB970;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CB958:
            if (MEM64(x10 - 0x8) == x1) goto L_21CB980;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CB958;
            }
            L_21CB970:
            il2cpp_helper_0xB00148(x20);
            goto L_21CB98C;
            L_21CB980:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CB98C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CB998:
            if (x21 != 0) goto L_21CB9E4;
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshVisibility(this);
            if (this.SettingValueChanged == 0) goto L_21CB9C8;
            goto MEM64(this.SettingValueChanged + 0x18); // indirect jump / switch
            L_21CB9C8:
            return;
            L_21CB9D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB9DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB9E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CB9E4:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CB9F8;
            L_21CB9F8:
            if (x1 != 1) goto L_21CBA10;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x21 = MEM64(t5);
            goto L_21CB93C;
            L_21CBA10:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21CBA74;
            }
            x19 = x0;
            x21 = 0;
            L_21CBA1C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CBA4C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CBA34:
            if (MEM64(x10 - 0x8) == x1) goto L_21CBA5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CBA34;
            }
            L_21CBA4C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CBA68;
            L_21CBA5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CBA68:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CBA74:
            if (x21 != 0) goto L_21CBA80;
            _Unwind_Resume(x19);
            L_21CBA80:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21CBA1C;
            }
            x19 = x0;
            goto L_21CBA74;
        }

        // RVA: 0x21CBBE8 Offset: 0x21CBBE8
        public void Update()
        {
            if ((*(0x3B0C429) & 1) != 0) {
                x20 = this;
                goto L_21CBC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C429) = 1;
            L_21CBC4C:
            if (this.fleets == 0) goto L_21CBE78;
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshVisibility(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshHomeUnitText(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshMaxJumpsText(this);
            if (this.adjustFormationTightness == 0) goto L_21CBE78;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimeAdjustFormationTightness + ?)) goto L_21CBE78;
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21CBE90;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21CBCD0;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CBCB8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CBCE0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CBCB8;
            }
            L_21CBCD0:
            il2cpp_helper_0xB00148(x19);
            goto L_21CBCEC;
            L_21CBCE0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CBCEC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CBE94;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(UnityEngine.Object));
            L_21CBD20:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CBD50;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CBD38:
            if (MEM64(x10 - 0x8) == x1) goto L_21CBD60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CBD38;
            }
            L_21CBD50:
            il2cpp_helper_0xB00148(x19);
            goto L_21CBD6C;
            L_21CBD60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CBD6C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21CBE14;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CBDAC;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CBD94:
            if (MEM64(x10 - 0x8) == x1) goto L_21CBDBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CBD94;
            }
            L_21CBDAC:
            il2cpp_helper_0xB00148(x19);
            goto L_21CBDC8;
            L_21CBDBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CBDC8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_21CBDE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_21CBDE8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21CBD20;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_21CBE8C;
            }
            Pixelfactor.IP.Engine.Fleet.SetFormationPositions(x21);
            this.adjustFormationTightness = 0;
            goto L_21CBD20;
            L_21CBE14:
            x20 = 0;
            L_21CBE18:
            if (x19 == 0) goto L_21CBE74;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CBE4C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CBE34:
            if (MEM64(x10 - 0x8) == x1) goto L_21CBE5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CBE34;
            }
            L_21CBE4C:
            il2cpp_helper_0xB00148(x19);
            goto L_21CBE68;
            L_21CBE5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CBE68:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CBE74:
            if (x20 != 0) goto L_21CBE98;
            L_21CBE78:
            return;
            L_21CBE8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CBE90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CBE94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CBE98:
            il2cpp_helper_0xAF5570(x20);
            goto L_21CBEB8;
            L_21CBEB8:
            if (x1 != 1) {
                x21 = x0;
                goto L_21CBED8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_21CBE18;
            L_21CBED8:
            if (x19 == 0) {
                x20 = 0;
                goto L_21CBF38;
            }
            x20 = 0;
            L_21CBEE0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CBF10;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CBEF8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CBF20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CBEF8;
            }
            L_21CBF10:
            il2cpp_helper_0xB00148(x19);
            goto L_21CBF2C;
            L_21CBF20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CBF2C:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CBF38:
            if (x20 != 0) goto L_21CBF44;
            _Unwind_Resume(x21);
            L_21CBF44:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21CBEE0;
            }
            x21 = x0;
            goto L_21CBF38;
        }

        // RVA: 0x21CBA98 Offset: 0x21CBA98
        private void RefreshVisibility()
        {
            if ((*(0x3B0C42A) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21CBAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C42A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21CBAD0:
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.MaxJumpsRoot;
                x21 = t1;
                goto L_21CBAF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.MaxJumpsRoot;
            x21 = t1;
            L_21CBAF4:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_21CBB14;
            if (x20 != 0) {
                x0 = 1;
                goto L_21CBB2C;
            }
            x0 = 1;
            goto L_21CBBE4;
            L_21CBB14:
            t3 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21CBBE4;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(t3);
            if (x20 == 0) {
                x0 = t4;
                goto L_21CBBE4;
            }
            x0 = t4;
            L_21CBB2C:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (this.MaxJumpsSlider == 0) {
                x0 = this.MaxJumpsSlider;
                goto L_21CBBE4;
            }
            t5 = UnityEngine.Component.get_gameObject(this.MaxJumpsSlider);
            t6 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                x21 = t6;
                goto L_21CBB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            x21 = t6;
            L_21CBB70:
            t7 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t7 & 1) == 0) goto L_21CBB90;
            if (x20 != 0) {
                x0 = 1;
                goto L_21CBBA8;
            }
            x0 = 1;
            goto L_21CBBE4;
            L_21CBB90:
            t8 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_21CBBE4;
            }
            t9 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(t8);
            if (x20 == 0) {
                x0 = t9;
                goto L_21CBBE4;
            }
            x0 = t9;
            L_21CBBA8:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            t10 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.CanClearHomeBase(this);
            if (this.ClearHomeBaseButton == 0) {
                x0 = t10;
                goto L_21CBBE4;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ClearHomeBaseButton, (t10 & 1)); // tail call
            return;
            L_21CBBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CBFBC Offset: 0x21CBFBC
        private bool CanClearHomeBase()
        {
            if ((*(0x3B0C42B) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21CC010;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C42B) = 1;
            x20 = 0x3b0c000;
            L_21CC010:
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21CC1FC;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21CC050;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CC038:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC060;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC038;
            }
            L_21CC050:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC06C;
            L_21CC060:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC06C:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CC200;
            }
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x22 = &slot(typeof(System.IDisposable));
            L_21CC098:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_21CC0C8;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CC0B0:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC0D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC0B0;
            }
            L_21CC0C8:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC0E4;
            L_21CC0D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC0E4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CC170;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21CC124;
            }
            x0 = t2;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CC10C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC134;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC10C;
            }
            L_21CC124:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC140;
            L_21CC134:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC140:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21CC1F8;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CC098;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_21CC180;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_21CC1D8;
            L_21CC170:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_21CC1D8;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_21CC180:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CC1B0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CC198:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC1C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC198;
            }
            L_21CC1B0:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC1CC;
            L_21CC1C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC1CC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_21CC1D8:
            if (x20 != 0) goto L_21CC204;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_21CC1F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CC1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CC200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CC204:
            il2cpp_helper_0xAF5570(x20);
            goto L_21CC21C;
            L_21CC21C:
            if (x1 != 1) {
                x21 = x0;
                goto L_21CC248;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_21CC180;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_21CC1D8;
            L_21CC248:
            if (x19 == 0) {
                x20 = 0;
                goto L_21CC2A8;
            }
            x20 = 0;
            L_21CC250:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CC280;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CC268:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC290;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC268;
            }
            L_21CC280:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC29C;
            L_21CC290:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC29C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CC2A8:
            if (x20 != 0) goto L_21CC2B4;
            _Unwind_Resume(x21);
            L_21CC2B4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21CC250;
            }
            x21 = x0;
            goto L_21CC2A8;
        }

        // RVA: 0x21CC2CC Offset: 0x21CC2CC
        private void MaxJumpsSliderValueChanged(float value)
        {
            if ((*(0x3B0C42C) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = value;
                x19 = this;
                goto L_21CC33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C42C) = 1;
            f8 = f0;
            L_21CC33C:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21CC58C;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21CC37C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CC364:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC38C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC364;
            }
            L_21CC37C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CC398;
            L_21CC38C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC398:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CC590;
            }
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
            L_21CC3E4:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CC414;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CC3FC:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC424;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC3FC;
            }
            L_21CC414:
            il2cpp_helper_0xB00148(x20);
            goto L_21CC430;
            L_21CC424:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC430:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CC4D4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CC470;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CC458:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC480;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC458;
            }
            L_21CC470:
            il2cpp_helper_0xB00148(x20);
            goto L_21CC48C;
            L_21CC480:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC48C:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21CC4AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21CC4AC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CC3E4;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21CC584;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21CC588;
            }
            MEM32(MEM64(x21 + 0xC8) + 0x34) = x26;
            x0 = t4;
            goto L_21CC3E4;
            L_21CC4D4:
            x21 = 0;
            L_21CC4D8:
            if (x20 == 0) goto L_21CC534;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CC50C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CC4F4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC51C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC4F4;
            }
            L_21CC50C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CC528;
            L_21CC51C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC528:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CC534:
            if (x21 != 0) goto L_21CC594;
            if (this.SettingValueChanged == 0) goto L_21CC568;
            goto MEM64(this.SettingValueChanged + 0x18); // indirect jump / switch
            L_21CC568:
            return;
            L_21CC584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CC588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CC58C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CC590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CC594:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CC5B4;
            L_21CC5B4:
            if (x1 != 1) goto L_21CC5CC;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_21CC4D8;
            L_21CC5CC:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21CC630;
            }
            x19 = x0;
            x21 = 0;
            L_21CC5D8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CC608;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CC5F0:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC618;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC5F0;
            }
            L_21CC608:
            il2cpp_helper_0xB00148(x20);
            goto L_21CC624;
            L_21CC618:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC624:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CC630:
            if (x21 != 0) goto L_21CC63C;
            _Unwind_Resume(x19);
            L_21CC63C:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21CC5D8;
            }
            x19 = x0;
            goto L_21CC630;
        }

        // RVA: 0x21CBF8C Offset: 0x21CBF8C
        private void RefreshMaxJumpsText()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetMaxJumpsText(this);
            if (this.MaxJumpsText == 0) {
                x0 = t1;
                goto L_21CBFB8;
            }
            goto MEM64(MEM64(this.MaxJumpsText) + 0x5E8); // indirect jump / switch
            L_21CBFB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CC7F8 Offset: 0x21CC7F8
        private SectorTarget GetSingleHomeBase()
        {
            if ((*(0x3B0C42D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21CC85C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C42D) = 1;
            L_21CC85C:
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21CCA9C;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21CC89C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CC884:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC8AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC884;
            }
            L_21CC89C:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC8B8;
            L_21CC8AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC8B8:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CCAA0;
            }
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(UnityEngine.Object));
            L_21CC8F0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CC920;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CC908:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC930;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC908;
            }
            L_21CC920:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC93C;
            L_21CC930:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC93C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CCA04;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CC97C;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CC964:
            if (MEM64(x10 - 0x8) == x1) goto L_21CC98C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CC964;
            }
            L_21CC97C:
            il2cpp_helper_0xB00148(x19);
            goto L_21CC998;
            L_21CC98C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CC998:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21CC9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21CC9B8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CC8F0;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21CCA98;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21CC8F0;
            }
            if (x20 == 0) {
                x0 = t5;
                x1 = MEM64(x21 + 0x158);
                goto L_21CC9FC;
            }
            t6 = Pixelfactor.IP.Engine.SectorTarget.IsSameTargetAs(x20, MEM64(x21 + 0x158));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_21CC8F0;
            }
            x0 = t6;
            goto L_21CCA88;
            L_21CC9FC:
            x20 = x1;
            goto L_21CC8F0;
            L_21CCA04:
            if (x19 == 0) {
                x21 = 0;
                x23 = 6;
                goto L_21CCA68;
            }
            x21 = 0;
            x23 = 6;
            L_21CCA10:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CCA40;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CCA28:
            if (MEM64(x10 - 0x8) == x1) goto L_21CCA50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CCA28;
            }
            L_21CCA40:
            il2cpp_helper_0xB00148(x19);
            goto L_21CCA5C;
            L_21CCA50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CCA5C:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CCA68:
            if (x21 != 0) goto L_21CCAA4;
            return (x23 == 5 ? 0 : x20);
            L_21CCA88:
            if (x19 != 0) {
                x21 = 0;
                x23 = 5;
                goto L_21CCA10;
            }
            x21 = 0;
            x23 = 5;
            goto L_21CCA68;
            L_21CCA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCA9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCAA4:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            goto L_21CCACC;
            L_21CCACC:
            if (x1 != 1) goto L_21CCAEC;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            if (x19 != 0) {
                x0 = t9;
                x21 = MEM64(t8);
                x23 = 0;
                goto L_21CCA10;
            }
            x21 = MEM64(t8);
            x23 = 0;
            goto L_21CCA68;
            L_21CCAEC:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_21CCB50;
            }
            x20 = x0;
            x21 = 0;
            L_21CCAF8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CCB28;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CCB10:
            if (MEM64(x10 - 0x8) == x1) goto L_21CCB38;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CCB10;
            }
            L_21CCB28:
            il2cpp_helper_0xB00148(x19);
            goto L_21CCB44;
            L_21CCB38:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CCB44:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CCB50:
            if (x21 != 0) goto L_21CCB5C;
            _Unwind_Resume(x20);
            L_21CCB5C:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_21CCAF8;
            }
            x20 = x0;
            goto L_21CCB50;
        }

        // RVA: 0x21CCB74 Offset: 0x21CCB74
        private Nullable<int> GetSingleMaxJumpDistanceValue()
        {
            if ((*(0x3B0C42E) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21CCC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C42E) = 1;
            x20 = 0x3b0c000;
            L_21CCC08:
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21CCED4;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21CCC48;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CCC30:
            if (MEM64(x10 - 0x8) == x1) goto L_21CCC58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CCC30;
            }
            L_21CCC48:
            il2cpp_helper_0xB00148(x19);
            goto L_21CCC64;
            L_21CCC58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CCC64:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t1;
            x19 = t1;
            x22 = 0;
            x23 = 0;
            x24 = &slot(methodof(System.Nullable<int>..ctor()));
            x25 = 0;
            x26 = 0;
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CCCA4:
            x20 = x25;
            L_21CCCA8:
            if (x19 == 0) goto L_21CCEC0;
            L_21CCCAC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_21CCCDC;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CCCC4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CCCEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CCCC4;
            }
            L_21CCCDC:
            il2cpp_helper_0xB00148(x19);
            goto L_21CCCF8;
            L_21CCCEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CCCF8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CCE00;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_21CCD38;
            }
            x0 = t2;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CCD20:
            if (MEM64(x10 - 0x8) == x1) goto L_21CCD48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CCD20;
            }
            L_21CCD38:
            il2cpp_helper_0xB00148(x19);
            goto L_21CCD54;
            L_21CCD48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CCD54:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = t3;
                goto L_21CCD74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = t3;
            L_21CCD74:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CCCA8;
            }
            if ((x20 & 0xff) != 0) {
                x0 = t4;
                goto L_21CCDC0;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21CCEC4;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21CCEC8;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(MEM64(x21 + 0xC8) + 0x34));
            if (x19 != 0) {
                x22 = (x20 >> 8);
                goto L_21CCCAC;
            }
            x22 = (x20 >> 8);
            goto L_21CCEC0;
            L_21CCDC0:
            if (x21 == 0) {
                x23 = (x22 >> 24);
                goto L_21CCECC;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x23 = (x22 >> 24);
                goto L_21CCED0;
            }
            if (MEM32(MEM64(x21 + 0xC8) + 0x34) == (x22 >> 24)) {
                x23 = (x22 >> 24);
                x25 = x20;
                x26 = x22;
                goto L_21CCCA4;
            }
            if (x19 != 0) {
                x21 = 0;
                x23 = 0;
                x24 = 5;
                x26 = 0;
                goto L_21CCE0C;
            }
            x21 = 0;
            x23 = 0;
            x24 = 5;
            x26 = 0;
            x8 = MEM32(MEM64(x21 + 0xC8) + 0x34);
            goto L_21CCE6C;
            L_21CCE00:
            if (x19 == 0) {
                x21 = 0;
                x24 = 6;
                goto L_21CCE6C;
            }
            x21 = 0;
            x24 = 6;
            L_21CCE0C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21CCE44;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CCE2C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CCE54;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CCE2C;
            }
            L_21CCE44:
            il2cpp_helper_0xB00148(x19);
            goto L_21CCE60;
            L_21CCE54:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CCE60:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CCE6C:
            if (x21 != 0) goto L_21CCED8;
            if (x24 == 6) goto L_21CCE84;
            if (x24 == 5) goto L_21CCE8C;
            if (x24 != 0) goto L_21CCE9C;
            L_21CCE84:
            goto L_21CCE9C;
            L_21CCE8C:
            x20 = 0;
            L_21CCE9C:
            return x20;
            L_21CCEC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCEC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCEC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CCED8:
            il2cpp_helper_0xAF5570(x21);
            L_21CCEE4:
            x26 = x22;
            goto L_21CCF24;
            L_21CCF24:
            if (x1 != 1) goto L_21CCF44;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x21 = MEM64(t6);
                x24 = 0;
                goto L_21CCE0C;
            }
            x21 = MEM64(t6);
            x24 = 0;
            goto L_21CCE6C;
            L_21CCF44:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_21CCFB0;
            }
            x20 = x0;
            x21 = 0;
            L_21CCF50:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21CCF88;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CCF70:
            if (MEM64(x10 - 0x8) == x1) goto L_21CCF98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CCF70;
            }
            L_21CCF88:
            il2cpp_helper_0xB00148(x19);
            goto L_21CCFA4;
            L_21CCF98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CCFA4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CCFB0:
            if (x21 != 0) goto L_21CCFBC;
            _Unwind_Resume(x20);
            L_21CCFBC:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_21CCF50;
            }
            x20 = x0;
            goto L_21CCFB0;
        }

        // RVA: 0x21CCFD4 Offset: 0x21CCFD4
        private FleetFormationStyle GetSingleFleetFormationStyle()
        {
            if ((*(0x3B0C42F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21CD038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C42F) = 1;
            L_21CD038:
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21CD2B8;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21CD078;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CD060:
            if (MEM64(x10 - 0x8) == x1) goto L_21CD088;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CD060;
            }
            L_21CD078:
            il2cpp_helper_0xB00148(x19);
            goto L_21CD094;
            L_21CD088:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CD094:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CD2BC;
            }
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(UnityEngine.Object));
            L_21CD0CC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CD0FC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CD0E4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CD10C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CD0E4;
            }
            L_21CD0FC:
            il2cpp_helper_0xB00148(x19);
            goto L_21CD118;
            L_21CD10C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CD118:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CD218;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CD158;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CD140:
            if (MEM64(x10 - 0x8) == x1) goto L_21CD168;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CD140;
            }
            L_21CD158:
            il2cpp_helper_0xB00148(x19);
            goto L_21CD174;
            L_21CD168:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CD174:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21CD194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21CD194:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CD0CC;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21CD2AC;
            }
            if (MEM64(x21 + 0x30) == 0) {
                x0 = t4;
                goto L_21CD0CC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_21CD1C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_21CD1C4:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                x8 = MEM64(x21 + 0x30);
                goto L_21CD20C;
            }
            if (MEM64(x21 + 0x30) == 0) {
                x0 = t5;
                goto L_21CD2B0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x21 + 0x30) + 0x10);
                goto L_21CD1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(x21 + 0x30) + 0x10);
            L_21CD1F4:
            t6 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21CD0CC;
            }
            x0 = t6;
            goto L_21CD29C;
            L_21CD20C:
            if (x8 == 0) goto L_21CD2B4;
            x20 = MEM64(x8 + 0x10);
            goto L_21CD0CC;
            L_21CD218:
            if (x19 == 0) {
                x21 = 0;
                x23 = 6;
                goto L_21CD27C;
            }
            x21 = 0;
            x23 = 6;
            L_21CD224:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CD254;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CD23C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CD264;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CD23C;
            }
            L_21CD254:
            il2cpp_helper_0xB00148(x19);
            goto L_21CD270;
            L_21CD264:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CD270:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CD27C:
            if (x21 != 0) goto L_21CD2C0;
            return (x23 == 5 ? 0 : x20);
            L_21CD29C:
            if (x19 != 0) {
                x21 = 0;
                x23 = 5;
                goto L_21CD224;
            }
            x21 = 0;
            x23 = 5;
            goto L_21CD27C;
            L_21CD2AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CD2B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CD2B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CD2B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CD2BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CD2C0:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            goto L_21CD2F8;
            L_21CD2F8:
            if (x1 != 1) goto L_21CD318;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            if (x19 != 0) {
                x0 = t9;
                x21 = MEM64(t8);
                x23 = 0;
                goto L_21CD224;
            }
            x21 = MEM64(t8);
            x23 = 0;
            goto L_21CD27C;
            L_21CD318:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_21CD37C;
            }
            x20 = x0;
            x21 = 0;
            L_21CD324:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CD354;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CD33C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CD364;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CD33C;
            }
            L_21CD354:
            il2cpp_helper_0xB00148(x19);
            goto L_21CD370;
            L_21CD364:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CD370:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CD37C:
            if (x21 != 0) goto L_21CD388;
            _Unwind_Resume(x20);
            L_21CD388:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_21CD324;
            }
            x20 = x0;
            goto L_21CD37C;
        }

        // RVA: 0x21CC654 Offset: 0x21CC654
        private string GetMaxJumpsText()
        {
            if ((*(0x3B0C430) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass56_0));
                goto L_21CC6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass56_0.<GetMaxJumpsText>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass56_0));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C430) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass56_0));
            L_21CC6D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CC7F4;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = t1;
                goto L_21CC714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = t1;
            L_21CC714:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21CC738;
            if (x21 == 0) {
                x0 = t2;
                goto L_21CC7F4;
            }
            if (MEM64(x21 + 0xC8) != 0) {
                x0 = t2;
                x8 = MEM64(x21 + 0xC8);
                goto L_21CC7C0;
            }
            x0 = t2;
            goto L_21CC7F4;
            L_21CC738:
            t3 = System.Linq.Enumerable.First<object>(this.fleets);
            MEM64(x20 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t3);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_21CC7F4;
            System.Func<object, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass56_0.<GetMaxJumpsText>b__0()));
            t4 = System.Linq.Enumerable.All<object>(this.fleets, x0);
            if ((t4 & 1) == 0) goto L_21CC7D8;
            if (MEM64((x20 + 0x10)) == 0) {
                x0 = t4;
                goto L_21CC7F4;
            }
            if (MEM64(MEM64((x20 + 0x10)) + 0xC8) == 0) {
                x0 = t4;
                goto L_21CC7F4;
            }
            x0 = t4;
            x8 = MEM64(MEM64((x20 + 0x10)) + 0xC8);
            L_21CC7C0:
            return System.Int32.ToString((x8 + 0x34)); // tail call
            L_21CC7D8:
            return "[Multiple]" /* string literal */;
            L_21CC7F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C9820 Offset: 0x21C9820
        public void Refresh()
        {
            if ((*(0x3B0C431) & 1) != 0) {
                x19 = this;
                goto L_21C9858;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            *(0x3B0C431) = 1;
            L_21C9858:
            if (this.fleets == 0) goto L_21C992C;
            t1 = System.Linq.Enumerable.Any<object>(this.fleets);
            if ((t1 & 1) == 0) goto L_21C992C;
            t2 = System.Linq.Enumerable.First<object>(this.fleets);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshMaxJumpsText(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshHomeUnitText(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshVisibility(this);
            if (t2 == 0) goto L_21C9938;
            if (MEM64(t2 + 0x30) == 0) goto L_21C98CC;
            if (MEM64(MEM64(t2 + 0x30) + 0x10) == 0) goto L_21C9938;
            if (this.FormationStyleImage == 0) {
                x0 = this.FormationStyleImage;
                goto L_21C9938;
            }
            UnityEngine.UI.Image.set_sprite(this.FormationStyleImage, MEM64(MEM64(MEM64(t2 + 0x30) + 0x10) + 0x30));
            L_21C98CC:
            t3 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetFleetFormationStyleText(this);
            if (this.FleetFormationStyleText == 0) {
                x0 = t3;
                goto L_21C9938;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.FleetFormationStyleText) + 0x558))(this.FleetFormationStyleText, t3, MEM64(MEM64(this.FleetFormationStyleText) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshPreferToCloakLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshFormationTightnessLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshNotifyWhenOrderCompleteLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshNotifyHostileTargetScannedLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshNotifyAbandonedUnitScannedLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.RefreshNotifyWhenAbandonedCargoFoundLabel(this); // tail call
            return;
            L_21C992C:
            return;
            L_21C9938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CAC88 Offset: 0x21CAC88
        private void RefreshPreferToDockToggles()
        {
            if ((*(0x3B0C432) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass58_0));
                goto L_21CAD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass58_0.<RefreshPreferToDockToggles>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass58_0));
            *(0x3B0C432) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass58_0));
            L_21CAD00:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CAE74;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            t2 = System.Linq.Enumerable.First<object>(this.fleets);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (x0 + 0x10);
                x21 = x0;
                x22 = t1;
                goto L_21CAD68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (x0 + 0x10);
            x21 = x0;
            x22 = t1;
            L_21CAD68:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_21CADCC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_21CAE74;
            System.Func<object, bool>.ctor(x0, x21, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass58_0.<RefreshPreferToDockToggles>b__0()));
            t4 = System.Linq.Enumerable.All<object>(this.fleets, x0);
            if ((t4 & 1) == 0) goto L_21CAE60;
            x0 = t4;
            L_21CADCC:
            if (MEM64(x20) == 0) goto L_21CAE74;
            if (MEM64(MEM64(x20) + 0xC8) == 0) goto L_21CAE74;
            if (this.PreferToDockDontCareToggle == 0) {
                x0 = this.PreferToDockDontCareToggle;
                goto L_21CAE74;
            }
            UnityEngine.UI.Toggle.set_isOn(this.PreferToDockDontCareToggle, (MEM32(MEM64(MEM64(x20) + 0xC8) + 0x30) == 0 ? 1 : 0));
            if (MEM64(x20) == 0) goto L_21CAE74;
            if (MEM64(MEM64(x20) + 0xC8) == 0) goto L_21CAE74;
            if (this.PreferToDockAlwaysDockToggle == 0) {
                x0 = this.PreferToDockAlwaysDockToggle;
                goto L_21CAE74;
            }
            UnityEngine.UI.Toggle.set_isOn(this.PreferToDockAlwaysDockToggle, (MEM32(MEM64(MEM64(x20) + 0xC8) + 0x30) == 2 ? 1 : 0));
            if (MEM64(x20) == 0) goto L_21CAE74;
            if (MEM64(MEM64(x20) + 0xC8) == 0) goto L_21CAE74;
            if (this.PreferToDockAlwaysUndockToggle == 0) {
                x0 = this.PreferToDockAlwaysUndockToggle;
                goto L_21CAE74;
            }
            UnityEngine.UI.Toggle.set_isOn(this.PreferToDockAlwaysUndockToggle, (MEM32(MEM64(MEM64(x20) + 0xC8) + 0x30) == 1 ? 1 : 0)); // tail call
            return;
            L_21CAE60:
            return;
            L_21CAE74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C8F60 Offset: 0x21C8F60
        private void RefreshControls()
        {
            if ((*(0x3B0C433) & 1) != 0) {
                x19 = this;
                goto L_21C8FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass59_0.<RefreshControls>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass59_0));
            *(0x3B0C433) = 1;
            L_21C8FDC:
            if (this.fleets == 0) goto L_21C9274;
            t1 = System.Linq.Enumerable.Any<object>(this.fleets);
            if ((t1 & 1) == 0) goto L_21C9274;
            il2cpp_helper_0x21E3220(t1); // tail call
            return;
            L_21C9274:
            return;
        }

        // RVA: 0x21CB75C Offset: 0x21CB75C
        private void RefreshFormationTightnessLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetFormationTightnessLabel(this);
            if (this.FormationTightnessLabel == 0) {
                x0 = t1;
                goto L_21CB788;
            }
            goto MEM64(MEM64(this.FormationTightnessLabel) + 0x558); // indirect jump / switch
            L_21CB788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CD624 Offset: 0x21CD624
        private string GetFormationTightnessLabel()
        {
            if ((*(0x3B0C434) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass61_0));
                goto L_21CD6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c.<GetFormationTightnessLabel>b__61_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass61_0.<GetFormationTightnessLabel>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass61_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C434) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass61_0));
            L_21CD6CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CD82C;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21CD82C;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21CD82C;
            }
            MEM32(x0 + 0x10) = MEM32(MEM64(t1 + 0xC8) + 0x3C);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c);
                x19 = x0;
                x20 = this.fleets;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
                goto L_21CD72C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c);
            x19 = x0;
            x20 = this.fleets;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
            L_21CD72C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21CD794;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21CD750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(System.Func<Fleet, bool>));
            L_21CD750:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21CD82C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c.<GetFormationTightnessLabel>b__61_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21CD794:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21CD82C;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass61_0.<GetFormationTightnessLabel>b__1()));
            t3 = System.Linq.Enumerable.All<object>(t2, x0);
            if ((t3 & 1) == 0) goto L_21CD80C;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21CD814;
            L_21CD80C:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21CD814:
            return MEM64(x8);
            L_21CD82C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CD524 Offset: 0x21CD524
        private void RefreshPreferToCloakLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetPreferToCloakLabel(this);
            if (this.PreferToCloakLabel == 0) {
                x0 = t1;
                goto L_21CD550;
            }
            goto MEM64(MEM64(this.PreferToCloakLabel) + 0x558); // indirect jump / switch
            L_21CD550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CD838 Offset: 0x21CD838
        private string GetPreferToCloakLabel()
        {
            if ((*(0x3B0C435) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass63_0));
                goto L_21CD8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c.<GetPreferToCloakLabel>b__63_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass63_0.<GetPreferToCloakLabel>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass63_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C435) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass63_0));
            L_21CD8E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CDA40;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21CDA40;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21CDA40;
            }
            MEM8(x0 + 0x10) = MEM8(MEM64(t1 + 0xC8) + 0x2C);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c);
                x19 = x0;
                x20 = this.fleets;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
                goto L_21CD940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c);
            x19 = x0;
            x20 = this.fleets;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
            L_21CD940:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21CD9A8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21CD964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(System.Func<Fleet, bool>));
            L_21CD964:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21CDA40;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c.<GetPreferToCloakLabel>b__63_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21CD9A8:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21CDA40;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass63_0.<GetPreferToCloakLabel>b__1()));
            t3 = System.Linq.Enumerable.All<object>(t2, x0);
            if ((t3 & 1) == 0) goto L_21CDA20;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21CDA28;
            L_21CDA20:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21CDA28:
            return MEM64(x8);
            L_21CDA40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CDA4C Offset: 0x21CDA4C
        private bool AnyFleetHasFormationStyle()
        {
            if ((*(0x3B0C436) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21CDAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C436) = 1;
            x20 = 0x3b0c000;
            L_21CDAB0:
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21CDCCC;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21CDAF0;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CDAD8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CDB00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CDAD8;
            }
            L_21CDAF0:
            il2cpp_helper_0xB00148(x19);
            goto L_21CDB0C;
            L_21CDB00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CDB0C:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CDCD0;
            }
            x0 = t1;
            x19 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(typeof(UnityEngine.Object));
            L_21CDB40:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21CDB70;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CDB58:
            if (MEM64(x10 - 0x8) == x1) goto L_21CDB80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CDB58;
            }
            L_21CDB70:
            il2cpp_helper_0xB00148(x19);
            goto L_21CDB8C;
            L_21CDB80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CDB8C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CDC3C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CDBCC;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CDBB4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CDBDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CDBB4;
            }
            L_21CDBCC:
            il2cpp_helper_0xB00148(x19);
            goto L_21CDBE8;
            L_21CDBDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CDBE8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_21CDC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_21CDC08:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CDB40;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_21CDCC8;
            }
            if (MEM64(x20 + 0x30) == 0) {
                x0 = t4;
                goto L_21CDB40;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_21CDC4C;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_21CDCA4;
            L_21CDC3C:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_21CDCA4;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_21CDC4C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CDC7C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CDC64:
            if (MEM64(x10 - 0x8) == x1) goto L_21CDC8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CDC64;
            }
            L_21CDC7C:
            il2cpp_helper_0xB00148(x19);
            goto L_21CDC98;
            L_21CDC8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CDC98:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_21CDCA4:
            if (x20 != 0) goto L_21CDCD4;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_21CDCC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CDCCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CDCD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CDCD4:
            il2cpp_helper_0xAF5570(x20);
            goto L_21CDCF0;
            L_21CDCF0:
            if (x1 != 1) {
                x21 = x0;
                goto L_21CDD1C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_21CDC4C;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_21CDCA4;
            L_21CDD1C:
            if (x19 == 0) {
                x20 = 0;
                goto L_21CDD7C;
            }
            x20 = 0;
            L_21CDD24:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CDD54;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CDD3C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CDD64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CDD3C;
            }
            L_21CDD54:
            il2cpp_helper_0xB00148(x19);
            goto L_21CDD70;
            L_21CDD64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CDD70:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CDD7C:
            if (x20 != 0) goto L_21CDD88;
            _Unwind_Resume(x21);
            L_21CDD88:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21CDD24;
            }
            x21 = x0;
            goto L_21CDD7C;
        }

        // RVA: 0x21CD3A8 Offset: 0x21CD3A8
        private string GetFleetFormationStyleText()
        {
            if ((*(0x3B0C437) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
                goto L_21CD40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0C437) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
            L_21CD40C:
            t1 = System.Linq.Enumerable.Count<object>(this.fleets);
            if (t1 >= 2) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21CD4B0;
            }
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(this.fleets);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21CD454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21CD454:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_21CD514;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21CD480;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21CD480:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_21CD4FC;
            if (x19 == 0) {
                x0 = t4;
                goto L_21CD520;
            }
            if (MEM64(x19 + 0x30) == 0) goto L_21CD4FC;
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = t4;
                goto L_21CD520;
            }
            x8 = (MEM64(MEM64(x19 + 0x30) + 0x10) + 0x20);
            goto L_21CD510;
            L_21CD4B0:
            t5 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.AnyFleetHasFormationStyle(x19);
            if ((t5 & 1) == 0) goto L_21CD4FC;
            t6 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetSingleFleetFormationStyle(x19);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t6;
                goto L_21CD4DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t6;
            L_21CD4DC:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t7 & 1) == 0) goto L_21CD508;
            if (x19 == 0) {
                x0 = t7;
                goto L_21CD520;
            }
            x8 = (x19 + 0x20);
            goto L_21CD510;
            L_21CD4FC:
            x8 = &slot("[None]" /* string literal */);
            goto L_21CD510;
            L_21CD508:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21CD510:
            x0 = MEM64(x8);
            L_21CD514:
            return x0;
            L_21CD520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CBF5C Offset: 0x21CBF5C
        private void RefreshHomeUnitText()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetHomeBaseText(this);
            if (this.HomeBaseText == 0) {
                x0 = t1;
                goto L_21CBF88;
            }
            goto MEM64(MEM64(this.HomeBaseText) + 0x5E8); // indirect jump / switch
            L_21CBF88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CDDA0 Offset: 0x21CDDA0
        private string GetHomeBaseText()
        {
            if ((*(0x3B0C438) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21CDDEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0C438) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21CDDEC:
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.get_SingleFleet(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_21CDE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_21CDE0C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21CDE3C;
            if (x20 == 0) {
                x0 = t2;
                goto L_21CDE90;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(x20);
            if ((t3 & 1) == 0) goto L_21CDE3C;
            goto L_21CDE60;
            L_21CDE3C:
            if (this.fleets == 0) goto L_21CDE6C;
            t4 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.AnyFleetHasHomeBase(this);
            if ((t4 & 1) == 0) goto L_21CDE6C;
            t5 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetSingleHomeBase(this);
            if (t5 == 0) goto L_21CDE84;
            L_21CDE60:
            return Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetHomeBaseText(t5, t5); // tail call
            L_21CDE6C:
            x8 = &slot("[None]" /* string literal */);
            L_21CDE74:
            return MEM64(x8);
            L_21CDE84:
            x8 = &slot("[Multiple]" /* string literal */);
            goto L_21CDE74;
            L_21CDE90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CD554 Offset: 0x21CD554
        private void RefreshNotifyWhenOrderCompleteLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetNotifyWhenOrderCompleteLabel(this);
            if (this.NotifyWhenOrderCompleteLabel == 0) {
                x0 = t1;
                goto L_21CD580;
            }
            goto MEM64(MEM64(this.NotifyWhenOrderCompleteLabel) + 0x558); // indirect jump / switch
            L_21CD580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CE350 Offset: 0x21CE350
        private string GetNotifyWhenOrderCompleteLabel()
        {
            if ((*(0x3B0C439) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass69_0));
                goto L_21CE3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass69_0.<GetNotifyWhenOrderCompleteLabel>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass69_0));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C439) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass69_0));
            L_21CE3D0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CE490;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21CE490;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21CE490;
            }
            MEM8(x0 + 0x10) = MEM8(MEM64(t1 + 0xC8) + 0x18);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_21CE490;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass69_0.<GetNotifyWhenOrderCompleteLabel>b__0()));
            t2 = System.Linq.Enumerable.All<object>(this.fleets, x0);
            if ((t2 & 1) == 0) goto L_21CE474;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21CE47C;
            L_21CE474:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21CE47C:
            return MEM64(x8);
            L_21CE490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CD584 Offset: 0x21CD584
        private void RefreshNotifyHostileTargetScannedLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetNotifyHostileTargetScannedLabel(this);
            if (this.NotifyHostileTargetScannedLabel == 0) {
                x0 = t1;
                goto L_21CD5B0;
            }
            goto MEM64(MEM64(this.NotifyHostileTargetScannedLabel) + 0x558); // indirect jump / switch
            L_21CD5B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CE49C Offset: 0x21CE49C
        private string GetNotifyHostileTargetScannedLabel()
        {
            if ((*(0x3B0C43A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass71_0));
                goto L_21CE51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass71_0.<GetNotifyHostileTargetScannedLabel>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass71_0));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C43A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass71_0));
            L_21CE51C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CE5DC;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21CE5DC;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21CE5DC;
            }
            MEM8(x0 + 0x10) = MEM8(MEM64(t1 + 0xC8) + 0x19);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_21CE5DC;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass71_0.<GetNotifyHostileTargetScannedLabel>b__0()));
            t2 = System.Linq.Enumerable.All<object>(this.fleets, x0);
            if ((t2 & 1) == 0) goto L_21CE5C0;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21CE5C8;
            L_21CE5C0:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21CE5C8:
            return MEM64(x8);
            L_21CE5DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CD5B4 Offset: 0x21CD5B4
        private void RefreshNotifyAbandonedUnitScannedLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetNotifyAbandonedUnitScannedLabel(this);
            if (this.NotifyAbandonedUnitScannedLabel == 0) {
                x0 = t1;
                goto L_21CD5E0;
            }
            goto MEM64(MEM64(this.NotifyAbandonedUnitScannedLabel) + 0x558); // indirect jump / switch
            L_21CD5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CE5E8 Offset: 0x21CE5E8
        private string GetNotifyAbandonedUnitScannedLabel()
        {
            if ((*(0x3B0C43B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass73_0));
                goto L_21CE668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass73_0.<GetNotifyAbandonedUnitScannedLabel>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass73_0));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C43B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass73_0));
            L_21CE668:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CE728;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21CE728;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21CE728;
            }
            MEM8(x0 + 0x10) = MEM8(MEM64(t1 + 0xC8) + 0x1A);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_21CE728;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass73_0.<GetNotifyAbandonedUnitScannedLabel>b__0()));
            t2 = System.Linq.Enumerable.All<object>(this.fleets, x0);
            if ((t2 & 1) == 0) goto L_21CE70C;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21CE714;
            L_21CE70C:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21CE714:
            return MEM64(x8);
            L_21CE728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CD5E4 Offset: 0x21CD5E4
        private void RefreshNotifyWhenAbandonedCargoFoundLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.GetNotifyWhenAbandonedCargoFoundLabel(this);
            if (this.NotifyWhenAbandonedCargoFoundLabel == 0) {
                x0 = t1;
                goto L_21CD610;
            }
            goto MEM64(MEM64(this.NotifyWhenAbandonedCargoFoundLabel) + 0x558); // indirect jump / switch
            L_21CD610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CE734 Offset: 0x21CE734
        private string GetNotifyWhenAbandonedCargoFoundLabel()
        {
            if ((*(0x3B0C43C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass75_0));
                goto L_21CE7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass75_0.<GetNotifyWhenAbandonedCargoFoundLabel>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass75_0));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C43C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass75_0));
            L_21CE7B4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CE874;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21CE874;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21CE874;
            }
            MEM8(x0 + 0x10) = MEM8(MEM64(t1 + 0xC8) + 0x1B);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_21CE874;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c__DisplayClass75_0.<GetNotifyWhenAbandonedCargoFoundLabel>b__0()));
            t2 = System.Linq.Enumerable.All<object>(this.fleets, x0);
            if ((t2 & 1) == 0) goto L_21CE858;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21CE860;
            L_21CE858:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21CE860:
            return MEM64(x8);
            L_21CE874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CDFF0 Offset: 0x21CDFF0
        private bool AnyFleetHasHomeBase()
        {
            if ((*(0x3B0C43D) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21CE054;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C43D) = 1;
            x20 = 0x3b0c000;
            L_21CE054:
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21CE278;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21CE094;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CE07C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CE0A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CE07C;
            }
            L_21CE094:
            il2cpp_helper_0xB00148(x19);
            goto L_21CE0B0;
            L_21CE0A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CE0B0:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21CE27C;
            }
            x0 = t1;
            x19 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(typeof(UnityEngine.Object));
            L_21CE0E4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21CE114;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CE0FC:
            if (MEM64(x10 - 0x8) == x1) goto L_21CE124;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CE0FC;
            }
            L_21CE114:
            il2cpp_helper_0xB00148(x19);
            goto L_21CE130;
            L_21CE124:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CE130:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CE1E8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21CE170;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CE158:
            if (MEM64(x10 - 0x8) == x1) goto L_21CE180;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CE158;
            }
            L_21CE170:
            il2cpp_helper_0xB00148(x19);
            goto L_21CE18C;
            L_21CE180:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CE18C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_21CE1AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_21CE1AC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CE0E4;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_21CE274;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(x20);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21CE0E4;
            }
            if (x19 != 0) {
                x0 = t5;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_21CE1F8;
            }
            x0 = t5;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_21CE250;
            L_21CE1E8:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_21CE250;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_21CE1F8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CE228;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CE210:
            if (MEM64(x10 - 0x8) == x1) goto L_21CE238;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CE210;
            }
            L_21CE228:
            il2cpp_helper_0xB00148(x19);
            goto L_21CE244;
            L_21CE238:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CE244:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t6;
            L_21CE250:
            if (x20 != 0) goto L_21CE280;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_21CE274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CE278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CE27C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CE280:
            il2cpp_helper_0xAF5570(x20);
            goto L_21CE2A0;
            L_21CE2A0:
            if (x1 != 1) {
                x21 = x0;
                goto L_21CE2CC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            if (x19 != 0) {
                x0 = t8;
                x20 = MEM64(t7);
                x21 = 0;
                x23 = 0;
                goto L_21CE1F8;
            }
            x0 = t8;
            x20 = MEM64(t7);
            x21 = 0;
            x23 = 0;
            goto L_21CE250;
            L_21CE2CC:
            if (x19 == 0) {
                x20 = 0;
                goto L_21CE32C;
            }
            x20 = 0;
            L_21CE2D4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CE304;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21CE2EC:
            if (MEM64(x10 - 0x8) == x1) goto L_21CE314;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CE2EC;
            }
            L_21CE304:
            il2cpp_helper_0xB00148(x19);
            goto L_21CE320;
            L_21CE314:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CE320:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CE32C:
            if (x20 != 0) goto L_21CE338;
            _Unwind_Resume(x21);
            L_21CE338:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21CE2D4;
            }
            x21 = x0;
            goto L_21CE32C;
        }

        // RVA: 0x21CDE94 Offset: 0x21CDE94
        private string GetHomeBaseText(SectorTarget sectorTarget)
        {
            if ((*(0x3B0C43E) & 1) != 0) {
                x0 = this;
                x1 = sectorTarget;
                x19 = sectorTarget;
                goto L_21CDEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0}, {1}" /* string literal */);
            *(0x3B0C43E) = 1;
            L_21CDEEC:
            if (sectorTarget == 0) goto L_21CDFEC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(sectorTarget + 0x40);
                goto L_21CDF0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(sectorTarget + 0x40);
            L_21CDF0C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21CDF84;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(sectorTarget + 0x40);
                goto L_21CDF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(sectorTarget + 0x40);
            L_21CDF3C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameAndFactionShortName(x20);
            if (MEM64(sectorTarget + 0x40) == 0) {
                x0 = t2;
                goto L_21CDFEC;
            }
            if (MEM64(MEM64(sectorTarget + 0x40) + 0x20) == 0) {
                x0 = t2;
                goto L_21CDFEC;
            }
            return System.String.Format("{0}, {1}" /* string literal */, t2, MEM64(MEM64(MEM64(sectorTarget + 0x40) + 0x20) + 0xB0)); // tail call
            L_21CDF84:
            t3 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(sectorTarget);
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(sectorTarget);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = t3;
                goto L_21CDFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = t3;
            L_21CDFC4:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorAndPosition(x20, 0); // tail call
            L_21CDFEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CB358 Offset: 0x21CB358
        public Fleet get_SingleFleet()
        {
            if ((*(0x3B0C43F) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
                goto L_21CB398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            *(0x3B0C43F) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
            L_21CB398:
            t1 = System.Linq.Enumerable.Count<object>(this.fleets);
            if (t1 != 1) goto L_21CB3C8;
            return System.Linq.Enumerable.First<object>(this.fleets); // tail call
            L_21CB3C8:
            return 0;
        }

        // RVA: 0x21CE880 Offset: 0x21CE880
        public IEnumerable<Fleet> get_Fleets()
        {
            return this.fleets;
        }

        // RVA: 0x21CE888 Offset: 0x21CE888
        public void set_Fleets(IEnumerable<Fleet> value)
        {
            this.fleets = value;
            IL2CPP_WRITE_BARRIER((this + 0xC0), value); // tail call
            return;
        }

        // RVA: 0x21CE890 Offset: 0x21CE890
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21CE898 Offset: 0x21CE898
        private void <AddListeners>b__37_0(bool value)
        {
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.OnPreferToDockToggleChanged(this, (value & 1), 0); // tail call
            return;
        }

        // RVA: 0x21CE8A4 Offset: 0x21CE8A4
        private void <AddListeners>b__37_1(bool value)
        {
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.OnPreferToDockToggleChanged(this, (value & 1), 2); // tail call
            return;
        }

        // RVA: 0x21CE8B0 Offset: 0x21CE8B0
        private void <AddListeners>b__37_2(bool value)
        {
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.OnPreferToDockToggleChanged(this, (value & 1), 1); // tail call
            return;
        }

        // RVA: 0x21CE8BC Offset: 0x21CE8BC
        private void <AddListeners>b__37_3(bool value)
        {
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.OnCollectCargoToggleChanged(this, 0, x2); // tail call
            return;
        }

        // RVA: 0x21CE8C4 Offset: 0x21CE8C4
        private void <AddListeners>b__37_4(bool value)
        {
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.OnCollectCargoToggleChanged(this, 0, x2); // tail call
            return;
        }

        // RVA: 0x21CE8CC Offset: 0x21CE8CC
        private void <AddListeners>b__37_5(bool value)
        {
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.OnCollectCargoToggleChanged(this, 0, x2); // tail call
            return;
        }

        // RVA: 0x21CE8D4 Offset: 0x21CE8D4
        private void <FormationStyleButtonClick>b__45_0(FleetFormationStylePickerScreen sender, FleetFormationStyle formationStyle)
        {
            if ((*(0x3B0C440) & 1) != 0) {
                x1 = sender;
                x19 = sender;
                x2 = formationStyle;
                x20 = this;
                x21 = formationStyle;
                x22 = 0x3b0c000;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21CE958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C440) = 1;
            x22 = 0x3b0c000;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21CE958:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21CE968;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21CE968:
            t1 = UnityEngine.Object.op_Inequality(formationStyle, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21CEBF0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21CE994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21CE994:
            if (*(0x3B067FB) != 0) goto L_21CE9B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21CE9B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21CE9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21CE9C8:
            if (formationStyle == 0) goto L_21CEC30;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21CEC30;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(formationStyle + 0x18));
            if (this.fleets == 0) {
                x0 = t2;
                x21 = this.fleets;
                goto L_21CEC30;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x21 = this.fleets;
                x22 = t2;
                goto L_21CEA28;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x21 = this.fleets;
            x22 = t2;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21CEA10:
            if (MEM64(x10 - 0x8) == x1) goto L_21CEA38;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CEA10;
            }
            L_21CEA28:
            il2cpp_helper_0xB00148(x21);
            goto L_21CEA44;
            L_21CEA38:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CEA44:
            t3 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x21 = t3;
                x24 = &slot(typeof(System.IDisposable));
                goto L_21CEC34;
            }
            x0 = t3;
            x21 = t3;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CEA70:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21CEAA0;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21CEA88:
            if (MEM64(x10 - 0x8) == x1) goto L_21CEAB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CEA88;
            }
            L_21CEAA0:
            il2cpp_helper_0xB00148(x21);
            goto L_21CEABC;
            L_21CEAB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CEABC:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21CEB5C;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21CEAFC;
            }
            x0 = t4;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21CEAE4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CEB0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CEAE4;
            }
            L_21CEAFC:
            il2cpp_helper_0xB00148(x21);
            goto L_21CEB18;
            L_21CEB0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CEB18:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_21CEC2C;
            }
            if (x22 == MEM64(t5 + 0x30)) {
                x0 = t5;
                goto L_21CEA70;
            }
            MEM64((t5 + 0x30)) = x22;
            IL2CPP_WRITE_BARRIER((t5 + 0x30), x22);
            Pixelfactor.IP.Engine.Fleet.SetFormationPositions(t5);
            goto L_21CEA70;
            L_21CEB5C:
            if (x21 == 0) {
                x22 = 0;
                x23 = 5;
                goto L_21CEBC0;
            }
            x22 = 0;
            x23 = 5;
            L_21CEB68:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CEB98;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21CEB80:
            if (MEM64(x10 - 0x8) == x1) goto L_21CEBA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CEB80;
            }
            L_21CEB98:
            il2cpp_helper_0xB00148(x21);
            goto L_21CEBB4;
            L_21CEBA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CEBB4:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CEBC0:
            if (x22 != 0) goto L_21CEC38;
            if (x23 == 5) goto L_21CEBD0;
            if (x23 != 0) goto L_21CEC14;
            L_21CEBD0:
            if (this.SettingValueChanged == 0) goto L_21CEBE8;
            t7 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21CEBE8:
            Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.Refresh(this);
            L_21CEBF0:
            if (sender == 0) goto L_21CEC30;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(sender); // tail call
            return;
            L_21CEC14:
            return;
            L_21CEC2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CEC30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CEC34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CEC38:
            il2cpp_helper_0xAF5570(x22);
            goto L_21CEC54;
            L_21CEC54:
            if (x1 != 1) {
                x23 = x0;
                goto L_21CEC7C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            if (x21 != 0) {
                x0 = t9;
                x22 = MEM64(t8);
                x23 = 0;
                goto L_21CEB68;
            }
            x22 = MEM64(t8);
            x23 = 0;
            goto L_21CEBC0;
            L_21CEC7C:
            if (x21 == 0) {
                x22 = 0;
                goto L_21CECDC;
            }
            x22 = 0;
            L_21CEC84:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CECB4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21CEC9C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CECC4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CEC9C;
            }
            L_21CECB4:
            il2cpp_helper_0xB00148(x21);
            goto L_21CECD0;
            L_21CECC4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CECD0:
            t10 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CECDC:
            if (x22 != 0) goto L_21CECE8;
            _Unwind_Resume(x23);
            L_21CECE8:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_21CEC84;
            }
            x23 = x0;
            goto L_21CECDC;
        }
    }
}
