// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.EnterSlider
// TypeDefIndex: 777
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.EnterSlider
{
    public class EnterSliderIngameScreen : EngineScreen
    {
        // ---- Fields ----
        public Slider Slider; // 0xB8
        public Button OkButton; // 0xC0
        public Button CancelButton; // 0xC8
        private EnterSliderIngameScreen.EnterSliderConfirmedHandler EnterSliderConfirmed; // 0xD0
        public TextMeshProUGUI PromptText; // 0xD8
        public TextMeshProUGUI CurrentValueText; // 0xE0
        private Func<float, string> <GetSliderValueText>k__BackingField; // 0xE8
        public bool NavigateBackOnOk; // 0xF0

        // ---- Methods ----

        // RVA: 0x1E89E78 Offset: 0x1E89E78
        public void add_EnterSliderConfirmed(EnterSliderIngameScreen.EnterSliderConfirmedHandler value)
        {
            if ((*(0x3B0A5A1) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E89EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            *(0x3B0A5A1) = 1;
            L_1E89EAC:
            x20 = (this + 0xD0);
            x21 = this.EnterSliderConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            L_1E89EB8:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E89EE0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E89F0C;
            }
            x8 = t1;
            L_1E89EE0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E89EB8;
            }
            return;
            L_1E89F0C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E89F14 Offset: 0x1E89F14
        public void remove_EnterSliderConfirmed(EnterSliderIngameScreen.EnterSliderConfirmedHandler value)
        {
            if ((*(0x3B0A5A2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E89F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            *(0x3B0A5A2) = 1;
            L_1E89F48:
            x20 = (this + 0xD0);
            x21 = this.EnterSliderConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            L_1E89F54:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E89F7C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E89FA8;
            }
            x8 = t1;
            L_1E89F7C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E89F54;
            }
            return;
            L_1E89FA8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E89FB0 Offset: 0x1E89FB0
        public Func<float, string> get_GetSliderValueText()
        {
            return this.<GetSliderValueText>k__BackingField;
        }

        // RVA: 0x1E89FB8 Offset: 0x1E89FB8
        public void set_GetSliderValueText(Func<float, string> value)
        {
            this.<GetSliderValueText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xE8), value); // tail call
            return;
        }

        // RVA: 0x1E89FC0 Offset: 0x1E89FC0
        protected override void awake()
        {
            if ((*(0x3B0A5A3) & 1) != 0) {
                x19 = this;
                goto L_1E8A008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A5A3) = 1;
            L_1E8A008:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.OkButton == 0) goto L_1E8A0B8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8A0B8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_1E8A0B8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_1E8A0B8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8A0B8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_1E8A0B8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_1E8A0B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A0BC Offset: 0x1E8A0BC
        protected override void refresh()
        {
            if ((*(0x3B0A5A4) & 1) != 0) {
                x19 = this;
                goto L_1E8A100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<refresh>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0A5A4) = 1;
            L_1E8A100:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.Slider == 0) goto L_1E8A18C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1E8A18C;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<refresh>b__15_0()));
            if (MEM64(this.Slider + 0x120) == 0) goto L_1E8A18C;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.Slider + 0x120), x0);
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1E8A18C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x418))(this.Slider, MEM64(MEM64(this.Slider) + 0x420), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.RefreshCurrentValueText(this, x1); // tail call
            return;
            L_1E8A18C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A190 Offset: 0x1E8A190
        private void RefreshCurrentValueText(float value)
        {
            if (this.<GetSliderValueText>k__BackingField == 0) {
                x0 = this;
                x1 = value;
                goto L_1E8A1D0;
            }
            t1 = INDIRECT_CALL(MEM64(this.<GetSliderValueText>k__BackingField + 0x18))(MEM64(this.<GetSliderValueText>k__BackingField + 0x40), MEM64(this.<GetSliderValueText>k__BackingField + 0x28), x2, x3, x4, x5, x6, x7);
            if (this.CurrentValueText == 0) {
                x0 = t1;
                goto L_1E8A1D0;
            }
            goto MEM64(MEM64(this.CurrentValueText) + 0x558); // indirect jump / switch
            L_1E8A1D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A1D4 Offset: 0x1E8A1D4
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.OkButton == 0) {
                x0 = this.OkButton;
                goto L_1E8A1FC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.OkButton, 1); // tail call
            return;
            L_1E8A1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A200 Offset: 0x1E8A200
        private bool ValidateInput()
        {
            return 1;
        }

        // RVA: 0x1E8A208 Offset: 0x1E8A208
        private void OkButtonClick()
        {
            if (this.EnterSliderConfirmed == 0) {
                x19 = this;
                goto L_1E8A24C;
            }
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1E8A274;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x418))(this.Slider, MEM64(MEM64(this.Slider) + 0x420), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(this.EnterSliderConfirmed + 0x18))(MEM64(this.EnterSliderConfirmed + 0x40), this, 1, MEM64(this.EnterSliderConfirmed + 0x28), x4, x5, x6, x7);
            L_1E8A24C:
            if (this.NavigateBackOnOk == 0) goto L_1E8A268;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_1E8A268:
            return;
            L_1E8A274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A278 Offset: 0x1E8A278
        private void CancelButtonClick()
        {
            if (this.EnterSliderConfirmed == 0) {
                x19 = this;
                goto L_1E8A2A4;
            }
            t1 = INDIRECT_CALL(MEM64(this.EnterSliderConfirmed + 0x18))(MEM64(this.EnterSliderConfirmed + 0x40), this, 0, MEM64(this.EnterSliderConfirmed + 0x28), x4, x5, x6, x7);
            L_1E8A2A4:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1E8A2B4 Offset: 0x1E8A2B4
        public void .ctor()
        {
            if ((*(0x3B0A5A5) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c));
                goto L_1E8A304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<float, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c.<.ctor>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c));
            *(0x3B0A5A5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c));
            L_1E8A304:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E8A318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E8A318:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E8A380;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<float, string>));
                goto L_1E8A33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<float, string>));
            L_1E8A33C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E8A3B4;
            System.Func<float, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c.<.ctor>b__21_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E8A380:
            if (this == 0) goto L_1E8A3B4;
            this.<GetSliderValueText>k__BackingField = x20;
            IL2CPP_WRITE_BARRIER((this + 0xE8), x20);
            this.NavigateBackOnOk = 1;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1E8A3B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8A3B8 Offset: 0x1E8A3B8
        private void <refresh>b__15_0(float value)
        {
            Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.RefreshCurrentValueText(this, value); // tail call
            return;
        }
    }
}
