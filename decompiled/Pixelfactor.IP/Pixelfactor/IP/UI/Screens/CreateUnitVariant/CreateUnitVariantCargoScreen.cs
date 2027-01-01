// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 782
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class CreateUnitVariantCargoScreen : ScreenBase
    {
        // ---- Fields ----
        public Image SelectedCargoIconImage; // 0xA8
        public Text TitleLabel; // 0xB0
        public CargoUsageSlider CargoUsageSlider; // 0xB8
        public Button RemoveCargoButton; // 0xC0
        public Text SelectedCargoQuantityText; // 0xC8
        public Slider SelectedCargoQuantitySlider; // 0xD0
        public Button CargoInfoButton; // 0xD8
        public GameObject InfoRoot; // 0xE0
        public GenericCargoList CargoItemList; // 0xE8
        public Text SelectedLabel; // 0xF0
        private CustomUnitVariant customUnitVariant; // 0xF8
        public Button AddCargoButton; // 0x100
        public Button AddCargoQuantityButton; // 0x108
        public Button DeductCargoQuantityButton; // 0x110
        public Button AutoAddCargoButton; // 0x118

        // ---- Methods ----

        // RVA: 0x1E8BC68 Offset: 0x1E8BC68
        public CustomUnitVariant get_CustomUnitVariant()
        {
            return this.customUnitVariant;
        }

        // RVA: 0x1E8BC70 Offset: 0x1E8BC70
        public void set_CustomUnitVariant(CustomUnitVariant value)
        {
            this.customUnitVariant = value;
            IL2CPP_WRITE_BARRIER((this + 0xF8), value); // tail call
            return;
        }

        // RVA: 0x1E8BC78 Offset: 0x1E8BC78
        public int GetSelectedCargoQuantity()
        {
            if ((*(0x3B0A5BD) & 1) != 0) {
                x19 = this;
                goto L_1E8BCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A5BD) = 1;
            L_1E8BCA8:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8BDF4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8BDE4;
            }
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8BDF4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            t3 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.GetMaxCountOfCargoItem(this, t2);
            if (this.SelectedCargoQuantitySlider == 0) {
                x0 = t3;
                goto L_1E8BDF4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.SelectedCargoQuantitySlider) + 0x418))(this.SelectedCargoQuantitySlider, MEM64(MEM64(this.SelectedCargoQuantitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06C10) != 0) {
                f8 = ?;
                f9 = (((float)(t3) + ?) * (f0 >= 0 ? min(f0, ?) : 0));
                goto L_1E8BD44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = ?;
            f9 = (((float)(t3) + ?) * (f0 >= 0 ? min(f0, ?) : 0));
            L_1E8BD44:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 + f8);
                x0 = typeof(System.Math);
                goto L_1E8BD60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 + f8);
            L_1E8BD60:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_1E8BD90;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_1E8BDB8;
            }
            f0 = local_18;
            f1 = ?;
            goto L_1E8BDA4;
            L_1E8BD90:
            if (f0 != ?) {
                f1 = ?;
                goto L_1E8BDC4;
            }
            f0 = local_18;
            f1 = ?;
            L_1E8BDA4:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1E8BDCC;
            L_1E8BDB8:
            f0 = ((int)((f8 + f1)));
            goto L_1E8BDCC;
            L_1E8BDC4:
            f0 = ((int)((f8 + f1)));
            L_1E8BDCC:
            x0 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1E8BDE4:
            return x0;
            L_1E8BDF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8BDF8 Offset: 0x1E8BDF8
        private int GetMaxCountOfCargoItem(CargoBayItem item)
        {
            if ((*(0x3B0A5BE) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                goto L_1E8BE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            *(0x3B0A5BE) = 1;
            L_1E8BE54:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.customUnitVariant == 0) {
                x0 = this.customUnitVariant;
                goto L_1E8BF30;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.GetCargoCapacity(this.customUnitVariant);
            if (this.customUnitVariant == 0) goto L_1E8BF30;
            if (MEM64(this.customUnitVariant + 0x30) == 0) {
                x0 = MEM64(this.customUnitVariant + 0x30);
                goto L_1E8BF30;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.customUnitVariant + 0x30));
            f8 = t1;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            L_1E8BEA4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E8BED4;
            }
            if (0 == item) {
                x0 = 0;
                goto L_1E8BEA4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1E8BF34;
            }
            t4 = Pixelfactor.IP.Engine.CargoBayItem.get_Load(0);
            f8 = (f8 - t4);
            goto L_1E8BEA4;
            L_1E8BED4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1E8BEE0:
            if (item == 0) goto L_1E8BF30;
            if (MEM64(item + 0x10) == 0) goto L_1E8BF30;
            if (MEM32(MEM64(item + 0x10) + 0x64) <= 0) goto L_1E8BF18;
            x0 = ((f8 / MEM32(MEM64(item + 0x10) + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(MEM64(item + 0x10) + 0x64)))));
            goto L_1E8BF1C;
            L_1E8BF18:
            x0 = 0x3e8;
            L_1E8BF1C:
            return x0;
            L_1E8BF30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8BF34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E8BF40;
            L_1E8BF40:
            if (x1 != 1) {
                x20 = x0;
                goto L_1E8BF7C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1E8BEE0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1E8BF7C:
            x21 = 0;
            goto L_1E8BF88;
            L_1E8BF88:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1E8BFA8;
            _Unwind_Resume(x20);
            L_1E8BFA8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E8BFB4 Offset: 0x1E8BFB4
        protected override void awake()
        {
            if ((*(0x3B0A5BF) & 1) != 0) {
                x19 = this;
                goto L_1E8C074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.AddCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.AutoAddCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RemoveCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.SelectedCargoQuantitySlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.ShowCargoInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<awake>b__20_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<awake>b__20_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0A5BF) = 1;
            L_1E8C074:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.SelectedCargoQuantitySlider == 0) goto L_1E8C2EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.SelectedCargoQuantitySlider_ValueChanged()));
            if (MEM64(this.SelectedCargoQuantitySlider + 0x120) == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.SelectedCargoQuantitySlider + 0x120), x0);
            if (this.RemoveCargoButton == 0) goto L_1E8C2EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RemoveCargoButtonClick()));
            if (MEM64(this.RemoveCargoButton + 0xF8) == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveCargoButton + 0xF8), x0);
            if (this.CargoInfoButton == 0) goto L_1E8C2EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.ShowCargoInfo()));
            if (MEM64(this.CargoInfoButton + 0xF8) == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoInfoButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            if (x0 == 0) goto L_1E8C2EC;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.ItemList_SelectedItemChanged()));
            if (this.CargoItemList == 0) goto L_1E8C2EC;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.CargoItemList, x0);
            if (this.AddCargoButton == 0) goto L_1E8C2EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.AddCargoButtonClick()));
            if (MEM64(this.AddCargoButton + 0xF8) == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AddCargoButton + 0xF8), x0);
            if (this.AddCargoQuantityButton == 0) goto L_1E8C2EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<awake>b__20_0()));
            if (MEM64(this.AddCargoQuantityButton + 0xF8) == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AddCargoQuantityButton + 0xF8), x0);
            if (this.DeductCargoQuantityButton == 0) goto L_1E8C2EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<awake>b__20_1()));
            if (MEM64(this.DeductCargoQuantityButton + 0xF8) == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeductCargoQuantityButton + 0xF8), x0);
            if (this.AutoAddCargoButton == 0) goto L_1E8C2EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.AutoAddCargoButtonClick()));
            if (MEM64(this.AutoAddCargoButton + 0xF8) == 0) goto L_1E8C2EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AutoAddCargoButton + 0xF8), x0); // tail call
            return;
            L_1E8C2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8C2F0 Offset: 0x1E8C2F0
        private void AutoAddCargoButtonClick()
        {
            if ((*(0x3B0A5C0) & 1) != 0) {
                x19 = this;
                goto L_1E8C328;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Clear()));
            *(0x3B0A5C0) = 1;
            L_1E8C328:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetDefaultCompatibleCargoItems(this.customUnitVariant);
            if (this.customUnitVariant == 0) {
                x0 = t1;
                goto L_1E8C3A4;
            }
            if (MEM64(this.customUnitVariant + 0x30) == 0) {
                x0 = t1;
                goto L_1E8C3A4;
            }
            MEM32(MEM64(this.customUnitVariant + 0x30) + 0x18) = 0;
            MEM32(MEM64(this.customUnitVariant + 0x30) + 0x1C) = (MEM32(MEM64(this.customUnitVariant + 0x30) + 0x1C) + 1);
            if (MEM32(MEM64(this.customUnitVariant + 0x30) + 0x18) < 1) {
                x2 = MEM32(MEM64(this.customUnitVariant + 0x30) + 0x18);
                x20 = t1;
                x8 = this.customUnitVariant;
                goto L_1E8C374;
            }
            System.Array.Clear(MEM64(MEM64(this.customUnitVariant + 0x30) + 0x10), 0, MEM32(MEM64(this.customUnitVariant + 0x30) + 0x18));
            if (this.customUnitVariant == 0) goto L_1E8C3A4;
            x20 = t1;
            x8 = this.customUnitVariant;
            L_1E8C374:
            if (MEM64(x8 + 0x30) == 0) {
                x0 = MEM64(x8 + 0x30);
                goto L_1E8C3A4;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x8 + 0x30), x20);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E8C3A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8C3A8 Offset: 0x1E8C3A8
        private void ChangeCargoQuantity(int value)
        {
            if ((*(0x3B0A5C1) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_1E8C3E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.RefreshVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A5C1) = 1;
            L_1E8C3E8:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C4D4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) goto L_1E8C468;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C4D4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E8C4D4;
            }
            if (value < 1) {
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                x22 = MEM32(t2 + 0x18);
                goto L_1E8C478;
            }
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C4D4;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            t4 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.GetMaxCountOfCargoItem(this, t3);
            if (MEM32(t2 + 0x18) >= t4) goto L_1E8C4A0;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C4D4;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E8C4D4;
            }
            x0 = t5;
            x8 = (MEM32(t5 + 0x18) + 1);
            goto L_1E8C49C;
            L_1E8C468:
            return;
            L_1E8C478:
            if (x22 <= 1) goto L_1E8C4A0;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C4D4;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E8C4D4;
            }
            x0 = t6;
            x8 = (MEM32(t6 + 0x18) - 1);
            L_1E8C49C:
            MEM32(x0 + 0x18) = x8;
            L_1E8C4A0:
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshCargoUsageSlider(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshSelectedItemInfo(this);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C4D4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.CargoItemList); // tail call
            return;
            L_1E8C4D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8C770 Offset: 0x1E8C770
        private void AddCargoButtonClick()
        {
            if ((*(0x3B0A5C2) & 1) != 0) {
                x22 = this;
                goto L_1E8C7F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<CargoPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.CargoPickerItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c.<AddCargoButtonClick>b__23_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("No more compatible cargo types can fit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Select Cargo..." /* string literal */);
            *(0x3B0A5C2) = 1;
            L_1E8C7F8:
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.GetAddableCargoItems(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8C978;
            }
            if (*(0x3B067FC) != 0) {
                x19 = t1;
                x20 = MEM32(t1 + 0x18);
                goto L_1E8C82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t1;
            x20 = MEM32(t1 + 0x18);
            L_1E8C82C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1E8C978;
            }
            if (x20 < 1) goto L_1E8C940;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            if (x0 == 0) goto L_1E8C978;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.CargoPickerItemPicked()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c);
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = x0;
                x24 = &slot("Select Cargo..." /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
                goto L_1E8C8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c);
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = x0;
            x24 = &slot("Select Cargo..." /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            L_1E8C8A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(x24);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E8C910;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = MEM64(x24);
                x23 = &slot(typeof(System.Action<CargoPickerScreen>));
                goto L_1E8C8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x22 = MEM64(x24);
            x23 = &slot(typeof(System.Action<CargoPickerScreen>));
            L_1E8C8CC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E8C978;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c.<AddCargoButtonClick>b__23_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_1E8C910:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPickerScreen(x20, x19, x21, x22, 0, x23); // tail call
            return;
            L_1E8C940:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, "No more compatible cargo types can fit" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_1E8C978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8CFEC Offset: 0x1E8CFEC
        private void CargoPickerItemPicked(CargoPickerScreen sender, CargoPickerResult result)
        {
            if ((*(0x3B0A5C3) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                x21 = sender;
                goto L_1E8D054;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.set_FirstSelectedItem()));
            *(0x3B0A5C3) = 1;
            L_1E8D054:
            if (sender == 0) goto L_1E8D1C0;
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(sender);
            if ((t1 & 1) == 0) goto L_1E8D074;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(sender);
            L_1E8D074:
            if (result == 0) goto L_1E8D150;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(result + 0x10);
                goto L_1E8D094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(result + 0x10);
            L_1E8D094:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E8D150;
            if (MEM32(result + 0x18) < 1) goto L_1E8D150;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_1E8D1C0;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(result + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(result + 0x10));
            MEM32((x0 + 0x10) + 0x8) = MEM32(result + 0x18);
            if (this.customUnitVariant == 0) goto L_1E8D1C0;
            if (MEM64(this.customUnitVariant + 0x30) == 0) {
                x0 = MEM64(this.customUnitVariant + 0x30);
                goto L_1E8D1C0;
            }
            MEM32(MEM64(this.customUnitVariant + 0x30) + 0x1C) = (MEM32(MEM64(this.customUnitVariant + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(this.customUnitVariant + 0x30) + 0x10) == 0) {
                x0 = MEM64(this.customUnitVariant + 0x30);
                goto L_1E8D1C0;
            }
            if (MEM64(MEM64(this.customUnitVariant + 0x30) + 0x18) >= MEM32(MEM64(MEM64(this.customUnitVariant + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(this.customUnitVariant + 0x30);
                x21 = x0;
                x9 = methodof(System.Collections.Generic.List<CargoBayItem>.Add());
                goto L_1E8D160;
            }
            MEM32(MEM64(this.customUnitVariant + 0x30) + 0x18) = (MEM64(MEM64(this.customUnitVariant + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.customUnitVariant + 0x30) + 0x10) + MEM64(MEM64(this.customUnitVariant + 0x30) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.customUnitVariant + 0x30) + 0x10) + MEM64(MEM64(this.customUnitVariant + 0x30) + 0x18)) + 0x20), x0);
            x21 = x0;
            goto L_1E8D174;
            L_1E8D150:
            return;
            L_1E8D160:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E8D174:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D1C0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(this.CargoItemList, x21);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D1C0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.CargoItemList, x21);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshCargoUsageSlider(this); // tail call
            return;
            L_1E8D1C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8C97C Offset: 0x1E8C97C
        private List<CargoPickerItem> GetAddableCargoItems()
        {
            if ((*(0x3B0A5C4) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoPickerItem>));
                x21 = this;
                goto L_1E8CAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToHashSet<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c.<GetAddableCargoItems>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("max" /* string literal */);
            *(0x3B0A5C4) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoPickerItem>));
            L_1E8CAD0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1E8CED8;
            System.Collections.Generic.List<object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) {
                x19 = x0;
                goto L_1E8CED8;
            }
            System.Collections.Generic.HashSet<int>.ctor(x0);
            if (this.customUnitVariant == 0) {
                x0 = this.customUnitVariant;
                x19 = x0;
                goto L_1E8CED8;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.GetAvailableCargoCapacity(this.customUnitVariant);
            if (this.customUnitVariant == 0) {
                x19 = x0;
                goto L_1E8CED8;
            }
            if (MEM64(this.customUnitVariant + 0x30) == 0) {
                x0 = MEM64(this.customUnitVariant + 0x30);
                x19 = x0;
                goto L_1E8CED8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.customUnitVariant + 0x30));
            local_40 = local_8;
            local_50 = local_18;
            f8 = t1;
            x0 = t2;
            x19 = x0;
            x20 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_1E8CBA8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E8CBF8;
            }
            if (x29 == 0) {
                x0 = t3;
                goto L_1E8CECC;
            }
            if (local_b10 == 0) {
                x0 = t3;
                goto L_1E8CED0;
            }
            t4 = System.Collections.Generic.HashSet<int>.Contains(x20, MEM32(local_b10 + 0x60));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1E8CBA8;
            }
            if (local_b10 == 0) {
                x0 = t4;
                goto L_1E8CED4;
            }
            t5 = System.Collections.Generic.HashSet<int>.Add(x20, MEM32(local_b10 + 0x60));
            x0 = t5;
            goto L_1E8CBA8;
            L_1E8CBF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            t6 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetCompatibleCargoClasses(this.customUnitVariant);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t6;
                x8 = MEM64(x24);
                goto L_1E8CC2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t6;
            x8 = MEM64(x24);
            L_1E8CC2C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E8CC98;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E8CC4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_1E8CC4C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoClass, int>));
            if (x0 == 0) goto L_1E8CED8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c.<GetAddableCargoItems>b__25_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_1E8CC98:
            t7 = System.Linq.Enumerable.Select<object, int>(x21, x22);
            t8 = System.Linq.Enumerable.ToHashSet<int>(t7);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t8;
                goto L_1E8CCD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t8;
            L_1E8CCD8:
            if (*(0x3B067FB) != 0) goto L_1E8CCF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E8CCF8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_1E8CD0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_1E8CD0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E8CED8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                goto L_1E8CED8;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            x24 = 0x7f800000;
            x27 = -0x80000000;
            x28 = 1;
            L_1E8CD50:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1E8CE8C;
            }
            if (0x3b06000 == 0) {
                x0 = t10;
                goto L_1E8CEC8;
            }
            if (*(0x3B06048) == 0) {
                x0 = t10;
                goto L_1E8CD50;
            }
            if (*(0x3B06025) != 0) {
                x0 = t10;
                goto L_1E8CD50;
            }
            t11 = System.Collections.Generic.HashSet<int>.Contains(x20, *(0x3B06060));
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_1E8CD50;
            }
            if (x21 == 0) {
                x0 = t11;
                goto L_1E8CEDC;
            }
            t12 = System.Collections.Generic.HashSet<int>.Contains(x21, *(0x3B06060));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1E8CD50;
            }
            if (*(0x3B06064) <= 0) {
                x22 = 0x3b06000;
                goto L_1E8CDD0;
            }
            if (x29 < 1) {
                x0 = t12;
                goto L_1E8CD50;
            }
            x22 = 0x3b06000;
            goto L_1E8CDD4;
            L_1E8CDD0:
            L_1E8CDD4:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            if (x0 == 0) goto L_1E8CEE0;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem.ctor(x0);
            MEM64(x0 + 0x10) = x22;
            MEM32((x0 + 0x10) + 0x8) = x28;
            MEM32((x0 + 0x10) + 0xC) = x29;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x22);
            MEM64(x0 + 0x20) = "max" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "max" /* string literal */);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_1E8CEE4;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x23 = x0;
                x9 = methodof(System.Collections.Generic.List<CargoPickerItem>.Add());
                goto L_1E8CE70;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_1E8CD50;
            L_1E8CE70:
            System.Collections.Generic.List<object>.AddWithResize(x19, x23);
            goto L_1E8CD50;
            L_1E8CE8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E8CEA0:
            return x19;
            L_1E8CEC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8CECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8CED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8CED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8CED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8CEDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8CEE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8CEE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E8CF78;
            L_1E8CF78:
            if (x1 != 1) {
                x28 = x0;
                goto L_1E8CFB4;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_1E8CEA0;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x28 = x0;
            L_1E8CFB4:
            x20 = 0;
            goto L_1E8CFC0;
            L_1E8CFC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1E8CFE0;
            _Unwind_Resume(x28);
            L_1E8CFE0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E8D1C4 Offset: 0x1E8D1C4
        protected override void refresh()
        {
            if ((*(0x3B0A5C5) & 1) != 0) {
                x19 = this;
                goto L_1E8D234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoBayItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c.<refresh>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(" cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Customize " /* string literal */);
            *(0x3B0A5C5) = 1;
            L_1E8D234:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.customUnitVariant == 0) goto L_1E8D37C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c);
                x20 = this.CargoItemList;
                x21 = MEM64(this.customUnitVariant + 0x30);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
                goto L_1E8D26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c);
            x20 = this.CargoItemList;
            x21 = MEM64(this.customUnitVariant + 0x30);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            L_1E8D26C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1E8D2D4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<CargoBayItem, float>));
                goto L_1E8D290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<CargoBayItem, float>));
            L_1E8D290:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E8D390;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c.<refresh>b__26_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_1E8D2D4:
            t1 = System.Linq.Enumerable.OrderByDescending<object, float>(x21, x22);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E8D390;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1E8))(x20, t1, MEM64(MEM64(x20) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshCargoUsageSlider(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshSelectedItemInfo(this);
            if (this.customUnitVariant == 0) {
                x0 = this.customUnitVariant;
                goto L_1E8D390;
            }
            t3 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(this.customUnitVariant);
            t4 = System.String.Concat("Customize " /* string literal */, t3, " cargo" /* string literal */);
            if (this.TitleLabel == 0) {
                x0 = t4;
                goto L_1E8D390;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x5E8); // indirect jump / switch
            L_1E8D37C:
            return;
            L_1E8D390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8C4D8 Offset: 0x1E8C4D8
        private void RefreshCargoUsageSlider()
        {
            if (this.customUnitVariant == 0) {
                x0 = this.customUnitVariant;
                goto L_1E8C534;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.GetCargoUsage(this.customUnitVariant);
            if (this.customUnitVariant == 0) {
                x0 = this.customUnitVariant;
                goto L_1E8C534;
            }
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.GetCargoCapacity(this.customUnitVariant);
            if (this.CargoUsageSlider == 0) goto L_1E8C534;
            Pixelfactor.IP.UI.CargoUsageSlider.Refresh(this.CargoUsageSlider, 0, x2); // tail call
            return;
            L_1E8C534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D394 Offset: 0x1E8D394
        private void RemoveCargoButtonClick()
        {
            if ((*(0x3B0A5C6) & 1) != 0) {
                x19 = this;
                goto L_1E8D3CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A5C6) = 1;
            L_1E8D3CC:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D440;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) goto L_1E8D434;
            if (this.customUnitVariant == 0) {
                x0 = t1;
                goto L_1E8D440;
            }
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D440;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (MEM64(this.customUnitVariant + 0x30) == 0) {
                x0 = t2;
                goto L_1E8D440;
            }
            System.Collections.Generic.List<object>.Remove(MEM64(this.customUnitVariant + 0x30), t2);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E8D434:
            return;
            L_1E8D440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D444 Offset: 0x1E8D444
        private void ItemList_SelectedItemChanged(ScrollList<CargoBayItem> sender, CargoBayItem oldItem, CargoBayItem newItem)
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshSelectedItemInfo(this); // tail call
            return;
        }

        // RVA: 0x1E8C538 Offset: 0x1E8C538
        private void RefreshSelectedItemInfo()
        {
            if ((*(0x3B0A5C7) & 1) != 0) {
                x19 = this;
                goto L_1E8C574;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A5C7) = 1;
            L_1E8C574:
            if (this.InfoRoot == 0) {
                x0 = this.InfoRoot;
                goto L_1E8C76C;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.InfoRoot);
            if (this.CargoItemList == 0) {
                x0 = t1;
                goto L_1E8C76C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) {
                x0 = t2;
                goto L_1E8C76C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 != 0 ? 1 : 0));
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C76C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t3 == 0) goto L_1E8C6E8;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C76C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E8C76C;
            }
            if (MEM64(t4 + 0x10) == 0) {
                x0 = t4;
                goto L_1E8C76C;
            }
            if (this.SelectedLabel == 0) {
                x0 = t4;
                goto L_1E8C76C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.SelectedLabel) + 0x5E8))(this.SelectedLabel, MEM64(MEM64(t4 + 0x10) + 0x30), MEM64(MEM64(this.SelectedLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.SelectedCargoIconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_1E8C628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.SelectedCargoIconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            L_1E8C628:
            if (*(0x3B067FB) != 0) goto L_1E8C648;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E8C648:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E8C65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E8C65C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E8C76C;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C76C;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E8C76C;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = t6;
                goto L_1E8C76C;
            }
            t7 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(t6 + 0x10));
            if (x20 == 0) {
                x0 = t7;
                goto L_1E8C76C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t7);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C76C;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            t9 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.GetMaxCountOfCargoItem(this, t8);
            if (t2 < 0) goto L_1E8C6F8;
            if (t2 != 0) {
                x20 = this.SelectedCargoQuantitySlider;
                x21 = (t9 - 1);
                goto L_1E8C718;
            }
            if (this.SelectedCargoQuantitySlider == 0) {
                x0 = t9;
                goto L_1E8C76C;
            }
            x0 = this.SelectedCargoQuantitySlider;
            x8 = MEM64(this.SelectedCargoQuantitySlider);
            goto L_1E8C708;
            L_1E8C6E8:
            return;
            L_1E8C6F8:
            if (this.SelectedCargoQuantitySlider == 0) {
                x0 = this.SelectedCargoQuantitySlider;
                goto L_1E8C76C;
            }
            x0 = this.SelectedCargoQuantitySlider;
            x8 = MEM64(this.SelectedCargoQuantitySlider);
            L_1E8C708:
            t10 = INDIRECT_CALL(MEM64(x8 + 0x428))(x0, MEM64(x8 + 0x430), x2, x3, x4, x5, x6, x7);
            goto L_1E8C758;
            L_1E8C718:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8C76C;
            }
            t11 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E8C76C;
            }
            if (x20 == 0) {
                x0 = t11;
                goto L_1E8C76C;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            L_1E8C758:
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshSelectCargoQuantityText(this); // tail call
            return;
            L_1E8C76C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D514 Offset: 0x1E8D514
        private void ShowCargoInfo()
        {
            if ((*(0x3B0A5C8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E8D540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A5C8) = 1;
            L_1E8D540:
            if (*(0x3B067FC) != 0) goto L_1E8D560;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8D560:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E8D5B0;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D5B0;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8D5B0;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x10)); // tail call
            return;
            L_1E8D5B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D5B4 Offset: 0x1E8D5B4
        private void SelectedCargoQuantitySlider_ValueChanged(float delta)
        {
            if ((*(0x3B0A5C9) & 1) != 0) {
                x1 = delta;
                x19 = this;
                goto L_1E8D5EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.RefreshVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A5C9) = 1;
            L_1E8D5EC:
            if (this.customUnitVariant == 0) goto L_1E8D668;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D674;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) goto L_1E8D668;
            t2 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.GetSelectedCargoQuantity(this);
            if (this.CargoItemList == 0) {
                x0 = t2;
                goto L_1E8D674;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8D674;
            }
            MEM32(t3 + 0x18) = t2;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshSelectCargoQuantityText(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.RefreshCargoUsageSlider(this);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D674;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.CargoItemList); // tail call
            return;
            L_1E8D668:
            return;
            L_1E8D674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D448 Offset: 0x1E8D448
        private void RefreshSelectCargoQuantityText()
        {
            if ((*(0x3B0A5CA) & 1) != 0) {
                x19 = this;
                goto L_1E8D480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A5CA) = 1;
            L_1E8D480:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D510;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) goto L_1E8D504;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_1E8D510;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E8D510;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.SelectedCargoQuantityText;
                x20 = MEM32(t2 + 0x18);
                goto L_1E8D4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.SelectedCargoQuantityText;
            x20 = MEM32(t2 + 0x18);
            L_1E8D4D4:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            if (x19 == 0) {
                x0 = t3;
                goto L_1E8D510;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E8D504:
            return;
            L_1E8D510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D678 Offset: 0x1E8D678
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E8D680 Offset: 0x1E8D680
        private void <awake>b__20_0()
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.ChangeCargoQuantity(this, 1); // tail call
            return;
        }

        // RVA: 0x1E8D688 Offset: 0x1E8D688
        private void <awake>b__20_1()
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.ChangeCargoQuantity(this, -1); // tail call
            return;
        }
    }
}
