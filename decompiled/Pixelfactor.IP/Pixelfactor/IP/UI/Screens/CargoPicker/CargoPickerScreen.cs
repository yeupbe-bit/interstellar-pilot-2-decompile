// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPicker
// TypeDefIndex: 835
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPicker
{
    public class CargoPickerScreen : EngineScreen
    {
        // ---- Fields ----
        private CargoPickerScreen.CargoPickerFinishedHandler Finished; // 0xB8
        public List<CargoPickerItem> Items; // 0xC0
        public CargoPickerList CargoPickerList; // 0xC8
        public Slider CargoAmountSlider; // 0xD0
        public Button OkButton; // 0xD8
        public Button CancelButton; // 0xE0
        public Text SliderQuantityLabel; // 0xE8
        public Text TitleLabel; // 0xF0
        public bool AutoSetCargoAmountSliderToMax; // 0xF8
        public bool AllowPickQuantity; // 0xF9

        // ---- Methods ----

        // RVA: 0x1EA03CC Offset: 0x1EA03CC
        public void add_Finished(CargoPickerScreen.CargoPickerFinishedHandler value)
        {
            if ((*(0x3B0A6B1) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA0400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            *(0x3B0A6B1) = 1;
            L_1EA0400:
            x20 = (this + 0xB8);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            L_1EA040C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA0434;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA0460;
            }
            x8 = t1;
            L_1EA0434:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA040C;
            }
            return;
            L_1EA0460:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA0468 Offset: 0x1EA0468
        public void remove_Finished(CargoPickerScreen.CargoPickerFinishedHandler value)
        {
            if ((*(0x3B0A6B2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA049C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            *(0x3B0A6B2) = 1;
            L_1EA049C:
            x20 = (this + 0xB8);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            L_1EA04A8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA04D0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA04FC;
            }
            x8 = t1;
            L_1EA04D0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA04A8;
            }
            return;
            L_1EA04FC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA0504 Offset: 0x1EA0504
        protected override void awake()
        {
            if ((*(0x3B0A6B3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPickerItem>));
                goto L_1EA059C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoAmountSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0A6B3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPickerItem>));
            L_1EA059C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA06EC;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerList_SelectedItemChanged()));
            if (this.CargoPickerList == 0) goto L_1EA06EC;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.CargoPickerList, x0);
            if (this.OkButton == 0) goto L_1EA06EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA06EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_1EA06EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_1EA06EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA06EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_1EA06EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0);
            if (this.CargoAmountSlider == 0) goto L_1EA06EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1EA06EC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoAmountSliderValueChanged()));
            if (MEM64(this.CargoAmountSlider + 0x120) == 0) goto L_1EA06EC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.CargoAmountSlider + 0x120), x0); // tail call
            return;
            L_1EA06EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA06F0 Offset: 0x1EA06F0
        private void CargoAmountSliderValueChanged(float arg0)
        {
        }

        // RVA: 0x1EA06F4 Offset: 0x1EA06F4
        private void RefreshCargoQuantityLabel()
        {
            if ((*(0x3B0A6B4) & 1) != 0) {
                x19 = this;
                goto L_1EA0724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A6B4) = 1;
            L_1EA0724:
            if (this.CargoAmountSlider == 0) {
                x0 = this.CargoAmountSlider;
                goto L_1EA07A4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.CargoAmountSlider) + 0x418))(this.CargoAmountSlider, MEM64(MEM64(this.CargoAmountSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f8 = f0;
                x19 = this.SliderQuantityLabel;
                goto L_1EA075C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f8 = f0;
            x19 = this.SliderQuantityLabel;
            L_1EA075C:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount((f8 == 0x7f800000 ? -0x80000000 : ((int)(f8))));
            if (x19 == 0) {
                x0 = t2;
                goto L_1EA07A4;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1EA07A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA07A8 Offset: 0x1EA07A8
        private void CancelButtonClick()
        {
            if (this.Finished == 0) goto L_1EA07C8;
            goto MEM64(this.Finished + 0x18); // indirect jump / switch
            L_1EA07C8:
            return;
        }

        // RVA: 0x1EA07CC Offset: 0x1EA07CC
        private void OkButtonClick()
        {
            if ((*(0x3B0A6B5) & 1) != 0) {
                x19 = this;
                goto L_1EA0804;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerResult));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>.get_FirstSelectedItem()));
            *(0x3B0A6B5) = 1;
            L_1EA0804:
            if (this.Finished == 0) goto L_1EA08C0;
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_1EA08F4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA08CC;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerResult));
            if (x0 == 0) goto L_1EA08F4;
            System.Object.ctor(x0);
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_1EA08F4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA08F4;
            }
            MEM64(x0 + 0x10) = MEM64(t2 + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(t2 + 0x10));
            if (this.CargoAmountSlider == 0) {
                x0 = this.CargoAmountSlider;
                goto L_1EA08F4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.CargoAmountSlider) + 0x418))(this.CargoAmountSlider, MEM64(MEM64(this.CargoAmountSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            if (this.Finished == 0) {
                x0 = t3;
                goto L_1EA08F4;
            }
            goto L_1EA08E8;
            L_1EA08C0:
            return;
            L_1EA08CC:
            if (this.Finished == 0) goto L_1EA08F4;
            L_1EA08E8:
            goto MEM64(this.Finished + 0x18); // indirect jump / switch
            L_1EA08F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA08F8 Offset: 0x1EA08F8
        private void CargoPickerList_SelectedItemChanged(ScrollList<CargoPickerItem> sender, CargoPickerItem oldItem, CargoPickerItem newItem)
        {
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.RefreshAmountSlider(this);
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.SetCargoAmountSliderDefaultValue(this); // tail call
            return;
        }

        // RVA: 0x1EA0A10 Offset: 0x1EA0A10
        private void SetCargoAmountSliderDefaultValue()
        {
            if (this.CargoAmountSlider == 0) {
                x0 = this.CargoAmountSlider;
                goto L_1EA0A40;
            }
            UnityEngine.UI.Slider.set_normalizedValue(this.CargoAmountSlider, 0); // tail call
            return;
            L_1EA0A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA0910 Offset: 0x1EA0910
        private void RefreshAmountSlider()
        {
            if ((*(0x3B0A6B6) & 1) != 0) {
                x19 = this;
                goto L_1EA093C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>.get_FirstSelectedItem()));
            *(0x3B0A6B6) = 1;
            L_1EA093C:
            if (this.AllowPickQuantity == 0) {
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>.get_FirstSelectedItem()));
                goto L_1EA0968;
            }
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_1EA0A0C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            x20 = (t1 != 0 ? 1 : 0);
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>.get_FirstSelectedItem()));
            goto L_1EA096C;
            L_1EA0968:
            x20 = 0;
            L_1EA096C:
            if (this.CargoAmountSlider == 0) {
                x0 = this.CargoAmountSlider;
                goto L_1EA0A0C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.CargoAmountSlider);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA0A0C;
            }
            UnityEngine.GameObject.SetActive(t2, x20);
            if (x20 == 0) goto L_1EA0A00;
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_1EA0A0C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA0A0C;
            }
            if (this.CargoAmountSlider == 0) {
                x0 = t3;
                goto L_1EA0A0C;
            }
            UnityEngine.UI.Slider.set_minValue(this.CargoAmountSlider, 0);
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_1EA0A0C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EA0A0C;
            }
            if (this.CargoAmountSlider == 0) {
                x0 = t4;
                goto L_1EA0A0C;
            }
            UnityEngine.UI.Slider.set_maxValue(this.CargoAmountSlider, 0);
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.RefreshCargoQuantityLabel(this); // tail call
            return;
            L_1EA0A00:
            return;
            L_1EA0A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA0A44 Offset: 0x1EA0A44
        protected override void update()
        {
            if ((*(0x3B0A6B7) & 1) != 0) {
                x19 = this;
                goto L_1EA0A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>.get_FirstSelectedItem()));
            *(0x3B0A6B7) = 1;
            L_1EA0A70:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_1EA0AB8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            if (this.OkButton == 0) {
                x0 = t1;
                goto L_1EA0AB8;
            }
            UnityEngine.UI.Selectable.set_interactable(this.OkButton, (t1 != 0 ? 1 : 0)); // tail call
            return;
            L_1EA0AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA0ABC Offset: 0x1EA0ABC
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_1EA0AF0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.CargoPickerList) + 0x1E8))(this.CargoPickerList, this.Items, MEM64(MEM64(this.CargoPickerList) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.RefreshAmountSlider(this); // tail call
            return;
            L_1EA0AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA0AF4 Offset: 0x1EA0AF4
        public void .ctor()
        {
            if ((*(0x3B0A6B8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CargoPickerItem>));
                goto L_1EA0B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoPickerItem>));
            *(0x3B0A6B8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CargoPickerItem>));
            L_1EA0B34:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA0B80;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Items = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            this.AutoSetCargoAmountSliderToMax = 0x101;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1EA0B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
