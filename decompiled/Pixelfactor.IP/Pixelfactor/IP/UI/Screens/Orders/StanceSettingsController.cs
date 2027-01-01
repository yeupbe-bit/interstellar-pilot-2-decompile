// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders
// TypeDefIndex: 571
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders
{
    public class StanceSettingsController : MonoBehaviour
    {
        // ---- Fields ----
        public float MinInterceptionDistance; // 0x18
        public float MaxInterceptionDistance; // 0x1C
        private IEnumerable<Fleet> fleets; // 0x20
        public Slider AggressionSlider; // 0x28
        public Slider MaxInterceptionDistanceSlider; // 0x30
        public Toggle CanAttackToggle; // 0x38
        public Toggle CanInterceptToggle; // 0x40
        public TextMeshProUGUI InterceptionDistanceLabel; // 0x48
        public TextMeshProUGUI CanAttackToggleLabel; // 0x50
        public TextMeshProUGUI CanInterceptToggleLabel; // 0x58
        public TextMeshProUGUI AggressionLabel; // 0x60
        private SettingValueChangedHandler SettingValueChanged; // 0x68

        // ---- Methods ----

        // RVA: 0x21D01DC Offset: 0x21D01DC
        public void add_SettingValueChanged(SettingValueChangedHandler value)
        {
            if ((*(0x3B0C44F) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21D0210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            *(0x3B0C44F) = 1;
            L_21D0210:
            x20 = (this + 0x68);
            x21 = this.SettingValueChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            L_21D021C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21D0244;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21D0270;
            }
            x8 = t1;
            L_21D0244:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21D021C;
            }
            return;
            L_21D0270:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21D0278 Offset: 0x21D0278
        public void remove_SettingValueChanged(SettingValueChangedHandler value)
        {
            if ((*(0x3B0C450) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21D02AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            *(0x3B0C450) = 1;
            L_21D02AC:
            x20 = (this + 0x68);
            x21 = this.SettingValueChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.SettingValueChangedHandler));
            L_21D02B8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21D02E0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21D030C;
            }
            x8 = t1;
            L_21D02E0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21D02B8;
            }
            return;
            L_21D030C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21D0314 Offset: 0x21D0314
        private void RaiseValueChanged()
        {
            if (this.SettingValueChanged == 0) goto L_21D032C;
            goto MEM64(this.SettingValueChanged + 0x18); // indirect jump / switch
            L_21D032C:
            return;
        }

        // RVA: 0x21D0330 Offset: 0x21D0330
        public void Init(IEnumerable<Fleet> fleets)
        {
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RemoveListeners(this);
            this.fleets = fleets;
            IL2CPP_WRITE_BARRIER((this + 0x20), fleets);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.PopulateControls(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.AddListeners(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21D0374 Offset: 0x21D0374
        private void RemoveListeners()
        {
            if (this.AggressionSlider == 0) {
                x0 = this;
                goto L_21D03E0;
            }
            if (MEM64(this.AggressionSlider + 0x120) == 0) {
                x0 = MEM64(this.AggressionSlider + 0x120);
                goto L_21D03E0;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.AggressionSlider + 0x120));
            if (this.MaxInterceptionDistanceSlider == 0) goto L_21D03E0;
            if (MEM64(this.MaxInterceptionDistanceSlider + 0x120) == 0) {
                x0 = MEM64(this.MaxInterceptionDistanceSlider + 0x120);
                goto L_21D03E0;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.MaxInterceptionDistanceSlider + 0x120));
            if (this.CanInterceptToggle == 0) goto L_21D03E0;
            if (MEM64(this.CanInterceptToggle + 0x110) == 0) {
                x0 = MEM64(this.CanInterceptToggle + 0x110);
                goto L_21D03E0;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.CanInterceptToggle + 0x110));
            if (this.CanAttackToggle == 0) goto L_21D03E0;
            if (MEM64(this.CanAttackToggle + 0x110) == 0) {
                x0 = MEM64(this.CanAttackToggle + 0x110);
                goto L_21D03E0;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.CanAttackToggle + 0x110)); // tail call
            return;
            L_21D03E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D0548 Offset: 0x21D0548
        private void AddListeners()
        {
            if ((*(0x3B0C451) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D05CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.AggressionSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.CanAttackToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.CanInterceptToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.MaxInterceptionDistanceSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C451) = 1;
            L_21D05CC:
            if (this.AggressionSlider == 0) goto L_21D0718;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21D0718;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.AggressionSliderValueChanged()));
            if (MEM64(this.AggressionSlider + 0x120) == 0) goto L_21D0718;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.AggressionSlider + 0x120), x0);
            if (this.MaxInterceptionDistanceSlider == 0) goto L_21D0718;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21D0718;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.MaxInterceptionDistanceSliderValueChanged()));
            if (MEM64(this.MaxInterceptionDistanceSlider + 0x120) == 0) goto L_21D0718;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MaxInterceptionDistanceSlider + 0x120), x0);
            if (this.CanInterceptToggle == 0) goto L_21D0718;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21D0718;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.CanInterceptToggleValueChanged()));
            if (MEM64(this.CanInterceptToggle + 0x110) == 0) goto L_21D0718;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CanInterceptToggle + 0x110), x0);
            if (this.CanAttackToggle == 0) goto L_21D0718;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21D0718;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.CanAttackToggleValueChanged()));
            if (MEM64(this.CanAttackToggle + 0x110) == 0) goto L_21D0718;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CanAttackToggle + 0x110), x0); // tail call
            return;
            L_21D0718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D075C Offset: 0x21D075C
        public IEnumerable<Fleet> get_Fleets()
        {
            return this.fleets;
        }

        // RVA: 0x21D0764 Offset: 0x21D0764
        public void set_Fleets(IEnumerable<Fleet> value)
        {
            this.fleets = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x21D076C Offset: 0x21D076C
        private void CanInterceptToggleValueChanged(bool value)
        {
            if ((*(0x3B0C452) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_21D07D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C452) = 1;
            L_21D07D8:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21D0A04;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21D0818;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21D0800:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0828;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0800;
            }
            L_21D0818:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0834;
            L_21D0828:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0834:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21D0A08;
            }
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = (value & 1);
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(UnityEngine.Object));
            L_21D086C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21D089C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D0884:
            if (MEM64(x10 - 0x8) == x1) goto L_21D08AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0884;
            }
            L_21D089C:
            il2cpp_helper_0xB00148(x20);
            goto L_21D08B8;
            L_21D08AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D08B8:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21D095C;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21D08F8;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D08E0:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0908;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D08E0;
            }
            L_21D08F8:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0914;
            L_21D0908:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0914:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t3;
                goto L_21D0934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t3;
            L_21D0934:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D086C;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21D09FC;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21D0A00;
            }
            MEM8(MEM64(x21 + 0xC8) + 0x1C) = x23;
            x0 = t4;
            goto L_21D086C;
            L_21D095C:
            x21 = 0;
            L_21D0960:
            if (x20 == 0) goto L_21D09BC;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D0994;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D097C:
            if (MEM64(x10 - 0x8) == x1) goto L_21D09A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D097C;
            }
            L_21D0994:
            il2cpp_helper_0xB00148(x20);
            goto L_21D09B0;
            L_21D09A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D09B0:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D09BC:
            if (x21 != 0) goto L_21D0A0C;
            if (this.SettingValueChanged == 0) goto L_21D09D8;
            t6 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21D09D8:
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshCanInterceptLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshMaxInterceptionDistanceSliderVisible(this); // tail call
            return;
            L_21D09FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0A08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0A0C:
            il2cpp_helper_0xAF5570(x21);
            goto L_21D0A2C;
            L_21D0A2C:
            if (x1 != 1) goto L_21D0A44;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_21D0960;
            L_21D0A44:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21D0AA8;
            }
            x19 = x0;
            x21 = 0;
            L_21D0A50:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D0A80;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D0A68:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0A90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0A68;
            }
            L_21D0A80:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0A9C;
            L_21D0A90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0A9C:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D0AA8:
            if (x21 != 0) goto L_21D0AB4;
            _Unwind_Resume(x19);
            L_21D0AB4:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21D0A50;
            }
            x19 = x0;
            goto L_21D0AA8;
        }

        // RVA: 0x21D0B54 Offset: 0x21D0B54
        private void CanAttackToggleValueChanged(bool value)
        {
            if ((*(0x3B0C453) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_21D0BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C453) = 1;
            L_21D0BC0:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21D0DFC;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21D0C00;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21D0BE8:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0C10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0BE8;
            }
            L_21D0C00:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0C1C;
            L_21D0C10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0C1C:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21D0E00;
            }
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = (value & 1);
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(UnityEngine.Object));
            L_21D0C54:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21D0C84;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D0C6C:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0C94;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0C6C;
            }
            L_21D0C84:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0CA0;
            L_21D0C94:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0CA0:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21D0D44;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21D0CE0;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D0CC8:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0CF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0CC8;
            }
            L_21D0CE0:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0CFC;
            L_21D0CF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0CFC:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t3;
                goto L_21D0D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t3;
            L_21D0D1C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D0C54;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21D0DF4;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21D0DF8;
            }
            MEM8(MEM64(x21 + 0xC8) + 0x1D) = x23;
            x0 = t4;
            goto L_21D0C54;
            L_21D0D44:
            x21 = 0;
            L_21D0D48:
            if (x20 == 0) goto L_21D0DA4;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D0D7C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D0D64:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0D8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0D64;
            }
            L_21D0D7C:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0D98;
            L_21D0D8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0D98:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D0DA4:
            if (x21 != 0) goto L_21D0E04;
            if (this.SettingValueChanged == 0) goto L_21D0DC0;
            t6 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21D0DC0:
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshCanAttackLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshMaxInterceptionDistanceSliderVisible(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshInterceptionToggleVisible(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshAggressionSliderVisible(this); // tail call
            return;
            L_21D0DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D0E04:
            il2cpp_helper_0xAF5570(x21);
            goto L_21D0E24;
            L_21D0E24:
            if (x1 != 1) goto L_21D0E3C;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_21D0D48;
            L_21D0E3C:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21D0EA0;
            }
            x19 = x0;
            x21 = 0;
            L_21D0E48:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D0E78;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D0E60:
            if (MEM64(x10 - 0x8) == x1) goto L_21D0E88;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0E60;
            }
            L_21D0E78:
            il2cpp_helper_0xB00148(x20);
            goto L_21D0E94;
            L_21D0E88:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D0E94:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D0EA0:
            if (x21 != 0) goto L_21D0EAC;
            _Unwind_Resume(x19);
            L_21D0EAC:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21D0E48;
            }
            x19 = x0;
            goto L_21D0EA0;
        }

        // RVA: 0x21D0F64 Offset: 0x21D0F64
        private void AggressionSliderValueChanged(float value)
        {
            if ((*(0x3B0C454) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = value;
                x19 = this;
                goto L_21D0FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C454) = 1;
            f8 = f0;
            L_21D0FD0:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21D11F0;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21D1010;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21D0FF8:
            if (MEM64(x10 - 0x8) == x1) goto L_21D1020;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D0FF8;
            }
            L_21D1010:
            il2cpp_helper_0xB00148(x20);
            goto L_21D102C;
            L_21D1020:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D102C:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21D11F4;
            }
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(UnityEngine.Object));
            L_21D1060:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21D1090;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D1078:
            if (MEM64(x10 - 0x8) == x1) goto L_21D10A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1078;
            }
            L_21D1090:
            il2cpp_helper_0xB00148(x20);
            goto L_21D10AC;
            L_21D10A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D10AC:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21D1150;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21D10EC;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D10D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21D10FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D10D4;
            }
            L_21D10EC:
            il2cpp_helper_0xB00148(x20);
            goto L_21D1108;
            L_21D10FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D1108:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21D1128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21D1128:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D1060;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21D11E8;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21D11EC;
            }
            MEM32(MEM64(x21 + 0xC8) + 0x20) = f8;
            x0 = t4;
            goto L_21D1060;
            L_21D1150:
            x21 = 0;
            L_21D1154:
            if (x20 == 0) goto L_21D11B0;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D1188;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D1170:
            if (MEM64(x10 - 0x8) == x1) goto L_21D1198;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1170;
            }
            L_21D1188:
            il2cpp_helper_0xB00148(x20);
            goto L_21D11A4;
            L_21D1198:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D11A4:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D11B0:
            if (x21 != 0) goto L_21D11F8;
            if (this.SettingValueChanged == 0) goto L_21D11CC;
            t6 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21D11CC:
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshAggressionLabel(this); // tail call
            return;
            L_21D11E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D11EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D11F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D11F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D11F8:
            il2cpp_helper_0xAF5570(x21);
            goto L_21D1218;
            L_21D1218:
            if (x1 != 1) goto L_21D1230;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_21D1154;
            L_21D1230:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21D1294;
            }
            x19 = x0;
            x21 = 0;
            L_21D123C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D126C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D1254:
            if (MEM64(x10 - 0x8) == x1) goto L_21D127C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1254;
            }
            L_21D126C:
            il2cpp_helper_0xB00148(x20);
            goto L_21D1288;
            L_21D127C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D1288:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D1294:
            if (x21 != 0) goto L_21D12A0;
            _Unwind_Resume(x19);
            L_21D12A0:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21D123C;
            }
            x19 = x0;
            goto L_21D1294;
        }

        // RVA: 0x21D12E8 Offset: 0x21D12E8
        private void MaxInterceptionDistanceSliderValueChanged(float value)
        {
            if ((*(0x3B0C455) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = value;
                x19 = this;
                goto L_21D1354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C455) = 1;
            f8 = f0;
            L_21D1354:
            if (this.fleets == 0) {
                x20 = this.fleets;
                goto L_21D15A4;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = this.fleets;
                goto L_21D1394;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x20 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21D137C:
            if (MEM64(x10 - 0x8) == x1) goto L_21D13A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D137C;
            }
            L_21D1394:
            il2cpp_helper_0xB00148(x20);
            goto L_21D13B0;
            L_21D13A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D13B0:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21D15A8;
            }
            f8 = (f8 >= 0 ? min(f8, ?) : 0);
            f9 = *(0x2B42328);
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(UnityEngine.Object));
            L_21D1400:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21D1430;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D1418:
            if (MEM64(x10 - 0x8) == x1) goto L_21D1440;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1418;
            }
            L_21D1430:
            il2cpp_helper_0xB00148(x20);
            goto L_21D144C;
            L_21D1440:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D144C:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21D1504;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21D148C;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D1474:
            if (MEM64(x10 - 0x8) == x1) goto L_21D149C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1474;
            }
            L_21D148C:
            il2cpp_helper_0xB00148(x20);
            goto L_21D14A8;
            L_21D149C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D14A8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21D14C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21D14C8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D1400;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21D159C;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21D15A0;
            }
            MEM64(MEM64(x21 + 0xC8) + 0x24) = (this.MinInterceptionDistance + (f8 * (this.MaxInterceptionDistance - this.MinInterceptionDistance)));
            MEM64(MEM64(x21 + 0xC8) + 0x2C) = ((this.MinInterceptionDistance + (f8 * (this.MaxInterceptionDistance - this.MinInterceptionDistance))) * f9);
            x0 = t4;
            goto L_21D1400;
            L_21D1504:
            x21 = 0;
            L_21D1508:
            if (x20 == 0) goto L_21D1564;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D153C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D1524:
            if (MEM64(x10 - 0x8) == x1) goto L_21D154C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1524;
            }
            L_21D153C:
            il2cpp_helper_0xB00148(x20);
            goto L_21D1558;
            L_21D154C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D1558:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D1564:
            if (x21 != 0) goto L_21D15AC;
            if (this.SettingValueChanged == 0) goto L_21D1580;
            t6 = INDIRECT_CALL(MEM64(this.SettingValueChanged + 0x18))(MEM64(this.SettingValueChanged + 0x40), MEM64(this.SettingValueChanged + 0x28), x2, x3, x4, x5, x6, x7);
            L_21D1580:
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshInterceptionDistanceLabel(this); // tail call
            return;
            L_21D159C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D15A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D15A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D15A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D15AC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21D15CC;
            L_21D15CC:
            if (x1 != 1) goto L_21D15E4;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_21D1508;
            L_21D15E4:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21D1648;
            }
            x19 = x0;
            x21 = 0;
            L_21D15F0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D1620;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D1608:
            if (MEM64(x10 - 0x8) == x1) goto L_21D1630;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1608;
            }
            L_21D1620:
            il2cpp_helper_0xB00148(x20);
            goto L_21D163C;
            L_21D1630:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D163C:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D1648:
            if (x21 != 0) goto L_21D1654;
            _Unwind_Resume(x19);
            L_21D1654:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21D15F0;
            }
            x19 = x0;
            goto L_21D1648;
        }

        // RVA: 0x21D071C Offset: 0x21D071C
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshInterceptionDistanceLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshAggressionLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshCanAttackLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshCanInterceptLabel(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshMaxInterceptionDistanceSliderVisible(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshInterceptionToggleVisible(this);
            Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.RefreshAggressionSliderVisible(this); // tail call
            return;
        }

        // RVA: 0x21D0AFC Offset: 0x21D0AFC
        private void RefreshMaxInterceptionDistanceSliderVisible()
        {
            if (this.MaxInterceptionDistanceSlider == 0) {
                x0 = this.MaxInterceptionDistanceSlider;
                goto L_21D0B50;
            }
            t1 = UnityEngine.Component.get_gameObject(this.MaxInterceptionDistanceSlider);
            if (this.CanAttackToggle == 0) {
                x0 = t1;
                goto L_21D0B50;
            }
            if (MEM8(this.CanAttackToggle + 0x118) == 0) {
                x0 = t1;
                goto L_21D0B48;
            }
            if (this.CanInterceptToggle == 0) {
                x0 = t1;
                goto L_21D0B50;
            }
            if (t1 == 0) {
                x0 = t1;
                x1 = (MEM8(this.CanInterceptToggle + 0x118) != 0 ? 1 : 0);
                goto L_21D0B50;
            }
            L_21D0B3C:
            UnityEngine.GameObject.SetActive(t1, (MEM8(this.CanInterceptToggle + 0x118) != 0 ? 1 : 0)); // tail call
            return;
            L_21D0B48:
            if (x0 != 0) goto L_21D0B3C;
            x1 = 0;
            L_21D0B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D0EF4 Offset: 0x21D0EF4
        private void RefreshInterceptionToggleVisible()
        {
            if (this.CanInterceptToggle == 0) {
                x0 = this.CanInterceptToggle;
                goto L_21D0F28;
            }
            t1 = UnityEngine.Component.get_gameObject(this.CanInterceptToggle);
            if (this.CanAttackToggle == 0) {
                x0 = t1;
                goto L_21D0F28;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_21D0F28;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(this.CanAttackToggle + 0x118)); // tail call
            return;
            L_21D0F28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D0F2C Offset: 0x21D0F2C
        private void RefreshAggressionSliderVisible()
        {
            if (this.AggressionSlider == 0) {
                x0 = this.AggressionSlider;
                goto L_21D0F60;
            }
            t1 = UnityEngine.Component.get_gameObject(this.AggressionSlider);
            if (this.CanAttackToggle == 0) {
                x0 = t1;
                goto L_21D0F60;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_21D0F60;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(this.CanAttackToggle + 0x118)); // tail call
            return;
            L_21D0F60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D0ACC Offset: 0x21D0ACC
        private void RefreshCanInterceptLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.GetCanInterceptLabel(this);
            if (this.CanInterceptToggleLabel == 0) {
                x0 = t1;
                goto L_21D0AF8;
            }
            goto MEM64(MEM64(this.CanInterceptToggleLabel) + 0x558); // indirect jump / switch
            L_21D0AF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D169C Offset: 0x21D169C
        private string GetCanInterceptLabel()
        {
            if ((*(0x3B0C456) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass30_0));
                goto L_21D1744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c.<GetCanInterceptLabel>b__30_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass30_0.<GetCanInterceptLabel>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass30_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C456) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass30_0));
            L_21D1744:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D18A4;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21D18A4;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21D18A4;
            }
            MEM8(x0 + 0x10) = MEM8(MEM64(t1 + 0xC8) + 0x1C);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c);
                x19 = x0;
                x20 = this.fleets;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
                goto L_21D17A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c);
            x19 = x0;
            x20 = this.fleets;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            L_21D17A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21D180C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21D17C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(System.Func<Fleet, bool>));
            L_21D17C8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D18A4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c.<GetCanInterceptLabel>b__30_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21D180C:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D18A4;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass30_0.<GetCanInterceptLabel>b__1()));
            t3 = System.Linq.Enumerable.All<object>(t2, x0);
            if ((t3 & 1) == 0) goto L_21D1884;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21D188C;
            L_21D1884:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21D188C:
            return MEM64(x8);
            L_21D18A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D12B8 Offset: 0x21D12B8
        private void RefreshAggressionLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.GetAggressionLabel(this);
            if (this.AggressionLabel == 0) {
                x0 = t1;
                goto L_21D12E4;
            }
            goto MEM64(MEM64(this.AggressionLabel) + 0x558); // indirect jump / switch
            L_21D12E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D18B0 Offset: 0x21D18B0
        private string GetAggressionLabel()
        {
            if ((*(0x3B0C457) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass32_0));
                goto L_21D1958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c.<GetAggressionLabel>b__32_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass32_0.<GetAggressionLabel>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass32_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C457) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass32_0));
            L_21D1958:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D1AB8;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21D1AB8;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21D1AB8;
            }
            MEM32(x0 + 0x10) = MEM32(MEM64(t1 + 0xC8) + 0x20);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c);
                x19 = x0;
                x20 = this.fleets;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
                goto L_21D19B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c);
            x19 = x0;
            x20 = this.fleets;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            L_21D19B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21D1A20;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21D19DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(System.Func<Fleet, bool>));
            L_21D19DC:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D1AB8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c.<GetAggressionLabel>b__32_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21D1A20:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D1AB8;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass32_0.<GetAggressionLabel>b__1()));
            t3 = System.Linq.Enumerable.All<object>(t2, x0);
            if ((t3 & 1) == 0) goto L_21D1A98;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21D1AA0;
            L_21D1A98:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21D1AA0:
            return MEM64(x8);
            L_21D1AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D0EC4 Offset: 0x21D0EC4
        private void RefreshCanAttackLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.GetAttackLabelText(this);
            if (this.CanAttackToggleLabel == 0) {
                x0 = t1;
                goto L_21D0EF0;
            }
            goto MEM64(MEM64(this.CanAttackToggleLabel) + 0x558); // indirect jump / switch
            L_21D0EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D1AC4 Offset: 0x21D1AC4
        private string GetAttackLabelText()
        {
            if ((*(0x3B0C458) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass34_0));
                goto L_21D1B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c.<GetAttackLabelText>b__34_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass34_0.<GetAttackLabelText>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass34_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C458) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass34_0));
            L_21D1B6C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D1CCC;
            System.Object.ctor(x0);
            t1 = System.Linq.Enumerable.First<object>(this.fleets);
            if (t1 == 0) {
                x0 = t1;
                goto L_21D1CCC;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_21D1CCC;
            }
            MEM8(x0 + 0x10) = MEM8(MEM64(t1 + 0xC8) + 0x1D);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c);
                x19 = x0;
                x20 = this.fleets;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
                goto L_21D1BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c);
            x19 = x0;
            x20 = this.fleets;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            L_21D1BCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21D1C34;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21D1BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(System.Func<Fleet, bool>));
            L_21D1BF0:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D1CCC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c.<GetAttackLabelText>b__34_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_21D1C34:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D1CCC;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c__DisplayClass34_0.<GetAttackLabelText>b__1()));
            t3 = System.Linq.Enumerable.All<object>(t2, x0);
            if ((t3 & 1) == 0) goto L_21D1CAC;
            x8 = MEM64(typeof(string) + 0xB8);
            goto L_21D1CB4;
            L_21D1CAC:
            x8 = &slot("[Multiple]" /* string literal */);
            L_21D1CB4:
            return MEM64(x8);
            L_21D1CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D166C Offset: 0x21D166C
        private void RefreshInterceptionDistanceLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.GetInterceptionDistanceText(this);
            if (this.InterceptionDistanceLabel == 0) {
                x0 = t1;
                goto L_21D1698;
            }
            goto MEM64(MEM64(this.InterceptionDistanceLabel) + 0x558); // indirect jump / switch
            L_21D1698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D1DD4 Offset: 0x21D1DD4
        private Nullable<float> GetSingleInterceptionDistance()
        {
            if ((*(0x3B0C459) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D1E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C459) = 1;
            L_21D1E68:
            if (this.fleets == 0) {
                x19 = this.fleets;
                goto L_21D2140;
            }
            if (MEM16(MEM64(this.fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = this.fleets;
                goto L_21D1EA8;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(this.fleets) + 0xB0) + 8);
            x19 = this.fleets;
            x8 = MEM64(this.fleets);
            x9 = MEM16(MEM64(this.fleets) + 0x12A);
            L_21D1E90:
            if (MEM64(x10 - 0x8) == x1) goto L_21D1EB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1E90;
            }
            L_21D1EA8:
            il2cpp_helper_0xB00148(x19);
            goto L_21D1EC4;
            L_21D1EB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D1EC4:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t1;
            x19 = t1;
            x22 = 0;
            x23 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = 0;
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_21D1EF8:
            f8 = x22;
            x20 = 0;
            x26 = 0;
            x27 = 0;
            L_21D1F08:
            if (x19 == 0) goto L_21D2134;
            L_21D1F0C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_21D1F3C;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D1F24:
            if (MEM64(x10 - 0x8) == x1) goto L_21D1F4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1F24;
            }
            L_21D1F3C:
            il2cpp_helper_0xB00148(x19);
            goto L_21D1F58;
            L_21D1F4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D1F58:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21D204C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_21D1F98;
            }
            x0 = t2;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D1F80:
            if (MEM64(x10 - 0x8) == x1) goto L_21D1FA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D1F80;
            }
            L_21D1F98:
            il2cpp_helper_0xB00148(x19);
            goto L_21D1FB4;
            L_21D1FA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D1FB4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                goto L_21D1FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            L_21D1FD4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D1F0C;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_21D2130;
            }
            if (MEM64(x21 + 0x30) == 0) {
                x0 = t4;
                goto L_21D1F0C;
            }
            if ((x25 & 0xff) == 0) {
                x0 = t4;
                x8 = MEM64(x21 + 0xC8);
                goto L_21D2020;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t4;
                goto L_21D2138;
            }
            if (MEM32(MEM64(x21 + 0xC8) + 0x24) == f8) {
                x0 = t4;
                x20 = x25;
                x26 = x23;
                x27 = x22;
                goto L_21D1F08;
            }
            x0 = t4;
            x8 = MEM64(x21 + 0xC8);
            goto L_21D2114;
            L_21D2020:
            if (x8 == 0) goto L_21D213C;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x23 = (x25 >> 8);
            goto L_21D1EF8;
            L_21D204C:
            if (x19 == 0) {
                x21 = 0;
                x24 = 6;
                goto L_21D20B8;
            }
            x21 = 0;
            x24 = 6;
            L_21D2058:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21D2090;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D2078:
            if (MEM64(x10 - 0x8) == x1) goto L_21D20A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D2078;
            }
            L_21D2090:
            il2cpp_helper_0xB00148(x19);
            goto L_21D20AC;
            L_21D20A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D20AC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D20B8:
            if (x21 != 0) goto L_21D2144;
            if (x24 == 6) goto L_21D20D0;
            if (x24 == 5) goto L_21D20E4;
            if (x24 != 0) goto L_21D20F0;
            L_21D20D0:
            x20 = (x25 & 0xff);
            goto L_21D20F0;
            L_21D20E4:
            x20 = (x25 & 0xff);
            L_21D20F0:
            return x20;
            L_21D2114:
            if (x19 != 0) {
                x20 = 0;
                x21 = 0;
                x24 = 5;
                x26 = 0;
                x27 = 0;
                goto L_21D2058;
            }
            x20 = 0;
            x21 = 0;
            x24 = 5;
            x26 = 0;
            x27 = 0;
            goto L_21D20B8;
            L_21D2130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D2134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D2138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D213C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D2140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D2144:
            il2cpp_helper_0xAF5570(x21);
            goto L_21D2170;
            L_21D2170:
            x20 = 0;
            x25 = 0;
            x26 = 0;
            x27 = 0;
            goto L_21D2190;
            L_21D2190:
            if (x1 != 1) goto L_21D21B0;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x21 = MEM64(t6);
                x24 = 0;
                goto L_21D2058;
            }
            x21 = MEM64(t6);
            x24 = 0;
            goto L_21D20B8;
            L_21D21B0:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_21D221C;
            }
            x20 = x0;
            x21 = 0;
            L_21D21BC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21D21F4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D21DC:
            if (MEM64(x10 - 0x8) == x1) goto L_21D2204;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D21DC;
            }
            L_21D21F4:
            il2cpp_helper_0xB00148(x19);
            goto L_21D2210;
            L_21D2204:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D2210:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D221C:
            if (x21 != 0) goto L_21D2228;
            _Unwind_Resume(x20);
            L_21D2228:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_21D21BC;
            }
            x20 = x0;
            goto L_21D221C;
        }

        // RVA: 0x21D1CD8 Offset: 0x21D1CD8
        private string GetInterceptionDistanceText()
        {
            if ((*(0x3B0C45A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21D1D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple]" /* string literal */);
            *(0x3B0C45A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21D1D34:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.get_SingleFleet(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_21D1D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_21D1D58:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21D1D80;
            if (x20 == 0) {
                x0 = t2;
                goto L_21D1DD0;
            }
            if (MEM64(x20 + 0xC8) == 0) {
                x0 = t2;
                goto L_21D1DD0;
            }
            goto L_21D1DA8;
            L_21D1D80:
            t3 = Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.GetSingleInterceptionDistance(this);
            local_8 = t3;
            if ((t3 & 0xff) == 0) goto L_21D1DC0;
            System.Nullable<float>.get_Value((sp + 8));
            L_21D1DA8:
            t4 = Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.FormatInterceptionDistance(this, x1);
            x0 = t4;
            L_21D1DB0:
            return x0;
            L_21D1DC0:
            x0 = "[Multiple]" /* string literal */;
            goto L_21D1DB0;
            L_21D1DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D22C0 Offset: 0x21D22C0
        private string FormatInterceptionDistance(float lowerDistance)
        {
            if ((*(0x3B0C45B) & 1) != 0) {
                f8 = f0;
                x1 = lowerDistance;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_21D22FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C45B) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_21D22FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = (f8 >= 0 ? (this.MaxInterceptionDistance < 0 ? this.MaxInterceptionDistance : f8) : 0);
                goto L_21D2324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = (f8 >= 0 ? (this.MaxInterceptionDistance < 0 ? this.MaxInterceptionDistance : f8) : 0);
            L_21D2324:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatDistance(0); // tail call
        }

        // RVA: 0x21D2240 Offset: 0x21D2240
        private Fleet get_SingleFleet()
        {
            if ((*(0x3B0C45C) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
                goto L_21D2280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            *(0x3B0C45C) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.Count<Fleet>()));
            L_21D2280:
            t1 = System.Linq.Enumerable.Count<object>(this.fleets);
            if (t1 != 1) goto L_21D22B0;
            return System.Linq.Enumerable.First<object>(this.fleets); // tail call
            L_21D22B0:
            return 0;
        }

        // RVA: 0x21D03E4 Offset: 0x21D03E4
        private void PopulateControls()
        {
            if ((*(0x3B0C45D) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.Any<Fleet>()));
                goto L_21D0430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C45D) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.Any<Fleet>()));
            L_21D0430:
            t1 = System.Linq.Enumerable.Any<object>(this.fleets);
            if ((t1 & 1) == 0) goto L_21D0538;
            t2 = System.Linq.Enumerable.First<object>(this.fleets);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21D0474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21D0474:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21D0538;
            if (x20 == 0) {
                x0 = t3;
                goto L_21D0544;
            }
            if (MEM64(x20 + 0xC8) == 0) {
                x0 = t3;
                goto L_21D0544;
            }
            if (this.CanAttackToggle == 0) {
                x0 = this.CanAttackToggle;
                goto L_21D0544;
            }
            UnityEngine.UI.Toggle.set_isOn(this.CanAttackToggle, MEM8(MEM64(x20 + 0xC8) + 0x1D));
            if (MEM64(x20 + 0xC8) == 0) goto L_21D0544;
            if (this.CanInterceptToggle == 0) {
                x0 = this.CanInterceptToggle;
                goto L_21D0544;
            }
            UnityEngine.UI.Toggle.set_isOn(this.CanInterceptToggle, MEM8(MEM64(x20 + 0xC8) + 0x1C));
            if (MEM64(x20 + 0xC8) == 0) goto L_21D0544;
            if (this.AggressionSlider == 0) {
                x0 = this.AggressionSlider;
                goto L_21D0544;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.AggressionSlider) + 0x428))(this.AggressionSlider, MEM64(MEM64(this.AggressionSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0xC8) == 0) {
                x0 = t4;
                goto L_21D0544;
            }
            if (this.MaxInterceptionDistanceSlider == 0) {
                x0 = this.MaxInterceptionDistanceSlider;
                goto L_21D0544;
            }
            goto MEM64(MEM64(this.MaxInterceptionDistanceSlider) + 0x428); // indirect jump / switch
            L_21D0538:
            return;
            L_21D0544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D233C Offset: 0x21D233C
        public void .ctor()
        {
            this.MinInterceptionDistance = *(0x2B455A0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
