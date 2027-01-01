// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo
// TypeDefIndex: 494
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo
{
    public class ChangeUnitCargoScreen : ScreenBase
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
        private Unit unit; // 0xF8
        public Button AddCargoButton; // 0x100
        public Button AddCargoQuantityButton; // 0x108
        public Button DeductCargoQuantityButton; // 0x110

        // ---- Methods ----

        // RVA: 0x21AFAA0 Offset: 0x21AFAA0
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x21AFAA8 Offset: 0x21AFAA8
        public void set_Unit(Unit value)
        {
            this.unit = value;
            IL2CPP_WRITE_BARRIER((this + 0xF8), value); // tail call
            return;
        }

        // RVA: 0x21AFAB0 Offset: 0x21AFAB0
        public int GetSelectedCargoQuantity()
        {
            if ((*(0x3B0C304) & 1) != 0) {
                x19 = this;
                goto L_21AFAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C304) = 1;
            L_21AFAE0:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21AFC2C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_21AFC1C;
            }
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21AFC2C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            t3 = Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.GetMaxCountOfCargoItem(this, t2);
            if (this.SelectedCargoQuantitySlider == 0) {
                x0 = t3;
                goto L_21AFC2C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.SelectedCargoQuantitySlider) + 0x418))(this.SelectedCargoQuantitySlider, MEM64(MEM64(this.SelectedCargoQuantitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06C10) != 0) {
                f8 = ?;
                f9 = (((float)(t3) + ?) * (f0 >= 0 ? min(f0, ?) : 0));
                goto L_21AFB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = ?;
            f9 = (((float)(t3) + ?) * (f0 >= 0 ? min(f0, ?) : 0));
            L_21AFB7C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 + f8);
                x0 = typeof(System.Math);
                goto L_21AFB98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 + f8);
            L_21AFB98:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_21AFBC8;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_21AFBF0;
            }
            f0 = local_18;
            f1 = ?;
            goto L_21AFBDC;
            L_21AFBC8:
            if (f0 != ?) {
                f1 = ?;
                goto L_21AFBFC;
            }
            f0 = local_18;
            f1 = ?;
            L_21AFBDC:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_21AFC04;
            L_21AFBF0:
            f0 = ((int)((f8 + f1)));
            goto L_21AFC04;
            L_21AFBFC:
            f0 = ((int)((f8 + f1)));
            L_21AFC04:
            x0 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_21AFC1C:
            return x0;
            L_21AFC2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AFC30 Offset: 0x21AFC30
        private int GetMaxCountOfCargoItem(CargoBayItem item)
        {
            if ((*(0x3B0C305) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                goto L_21AFC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C305) = 1;
            L_21AFC6C:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21AFD80;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_21AFD80;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(t1);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21AFD80;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_21AFD80;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCargoItems(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_21AFD80;
            }
            if (MEM32(t4 + 0x18) < 1) {
                f8 = t2;
                x0 = t4;
                goto L_21AFD2C;
            }
            f8 = t2;
            x0 = t4;
            x20 = t4;
            x24 = 0;
            x25 = &slot(typeof(UnityEngine.Object));
            x8 = MEM32(t4 + 0x18);
            L_21AFCC8:
            if (x24 >= x8) goto L_21AFD84;
            if (MEM64((x20 + x24) + 0x20) == 0) goto L_21AFD80;
            if (item == 0) goto L_21AFD80;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64((x20 + x24) + 0x20);
                x22 = MEM64(MEM64((x20 + x24) + 0x20) + 0x10);
                x23 = MEM64(item + 0x10);
                goto L_21AFCF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64((x20 + x24) + 0x20);
            x22 = MEM64(MEM64((x20 + x24) + 0x20) + 0x10);
            x23 = MEM64(item + 0x10);
            L_21AFCF8:
            t5 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21AFD1C;
            }
            t6 = Pixelfactor.IP.Engine.CargoBayItem.get_Load(x21);
            f8 = (f8 - t6);
            L_21AFD1C:
            if ((x24 + 1) < MEM32(x20 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21AFCC8;
            }
            L_21AFD2C:
            if (item == 0) goto L_21AFD80;
            if (MEM64(item + 0x10) == 0) goto L_21AFD80;
            if (MEM32(MEM64(item + 0x10) + 0x64) <= 0) goto L_21AFD64;
            x0 = ((f8 / MEM32(MEM64(item + 0x10) + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(MEM64(item + 0x10) + 0x64)))));
            goto L_21AFD68;
            L_21AFD64:
            x0 = 0x3e8;
            L_21AFD68:
            return x0;
            L_21AFD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AFD84:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21AFD88 Offset: 0x21AFD88
        protected override void awake()
        {
            if ((*(0x3B0C306) & 1) != 0) {
                x19 = this;
                goto L_21AFE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.AddCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RemoveCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.SelectedCargoQuantitySlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.ShowCargoInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<awake>b__19_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<awake>b__19_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0C306) = 1;
            L_21AFE3C:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.SelectedCargoQuantitySlider == 0) goto L_21B006C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21B006C;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.SelectedCargoQuantitySlider_ValueChanged()));
            if (MEM64(this.SelectedCargoQuantitySlider + 0x120) == 0) goto L_21B006C;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.SelectedCargoQuantitySlider + 0x120), x0);
            if (this.RemoveCargoButton == 0) goto L_21B006C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B006C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RemoveCargoButtonClick()));
            if (MEM64(this.RemoveCargoButton + 0xF8) == 0) goto L_21B006C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveCargoButton + 0xF8), x0);
            if (this.CargoInfoButton == 0) goto L_21B006C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B006C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.ShowCargoInfo()));
            if (MEM64(this.CargoInfoButton + 0xF8) == 0) goto L_21B006C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoInfoButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            if (x0 == 0) goto L_21B006C;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.ItemList_SelectedItemChanged()));
            if (this.CargoItemList == 0) goto L_21B006C;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.CargoItemList, x0);
            if (this.AddCargoButton == 0) goto L_21B006C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B006C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.AddCargoButtonClick()));
            if (MEM64(this.AddCargoButton + 0xF8) == 0) goto L_21B006C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AddCargoButton + 0xF8), x0);
            if (this.AddCargoQuantityButton == 0) goto L_21B006C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B006C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<awake>b__19_0()));
            if (MEM64(this.AddCargoQuantityButton + 0xF8) == 0) goto L_21B006C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AddCargoQuantityButton + 0xF8), x0);
            if (this.DeductCargoQuantityButton == 0) goto L_21B006C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B006C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<awake>b__19_1()));
            if (MEM64(this.DeductCargoQuantityButton + 0xF8) == 0) goto L_21B006C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeductCargoQuantityButton + 0xF8), x0); // tail call
            return;
            L_21B006C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B0070 Offset: 0x21B0070
        private void ChangeCargoQuantity(int value)
        {
            if ((*(0x3B0C307) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_21B00B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.RefreshVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C307) = 1;
            L_21B00B0:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B01FC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) goto L_21B0130;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B01FC;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B01FC;
            }
            if (value < 1) {
                x21 = MEM32(t2 + 0x18);
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_21B0140;
            }
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B01FC;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            t4 = Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.GetMaxCountOfCargoItem(this, t3);
            if (MEM32(t2 + 0x18) >= t4) {
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_21B0168;
            }
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B01FC;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t5 == 0) {
                x0 = t5;
                goto L_21B01FC;
            }
            x0 = t5;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            x8 = (MEM32(t5 + 0x18) + 1);
            goto L_21B0164;
            L_21B0130:
            return;
            L_21B0140:
            if (x21 <= 1) goto L_21B0168;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B01FC;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_21B01FC;
            }
            x0 = t6;
            x8 = (MEM32(t6 + 0x18) - 1);
            L_21B0164:
            MEM32(x0 + 0x18) = x8;
            L_21B0168:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21B01FC;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (this.CargoItemList == 0) {
                x0 = t7;
                goto L_21B01FC;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t8 == 0) {
                x0 = t8;
                goto L_21B01FC;
            }
            if (this.CargoItemList == 0) {
                x0 = t8;
                goto L_21B01FC;
            }
            t9 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t9 == 0) {
                x0 = t9;
                goto L_21B01FC;
            }
            if (t7 == 0) {
                x0 = t9;
                goto L_21B01FC;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.SetCount(t7, MEM64(t8 + 0x10), MEM32(t9 + 0x18));
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshCargoUsageSlider(this);
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshSelectedItemInfo(this);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B01FC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.CargoItemList); // tail call
            return;
            L_21B01FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B0470 Offset: 0x21B0470
        private void AddCargoButtonClick()
        {
            if ((*(0x3B0C308) & 1) != 0) {
                x22 = this;
                goto L_21B04F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<CargoPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.CargoPickerItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c.<AddCargoButtonClick>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("No more compatible cargo types can fit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Select Cargo..." /* string literal */);
            *(0x3B0C308) = 1;
            L_21B04F8:
            t1 = Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.GetAddableCargoItems(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21B0678;
            }
            if (*(0x3B067FC) != 0) {
                x19 = t1;
                x20 = MEM32(t1 + 0x18);
                goto L_21B052C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t1;
            x20 = MEM32(t1 + 0x18);
            L_21B052C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21B0678;
            }
            if (x20 < 1) goto L_21B0640;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            if (x0 == 0) goto L_21B0678;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.CargoPickerItemPicked()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c);
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = x0;
                x24 = &slot("Select Cargo..." /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
                goto L_21B05A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c);
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = x0;
            x24 = &slot("Select Cargo..." /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            L_21B05A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(x24);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21B0610;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = MEM64(x24);
                x23 = &slot(typeof(System.Action<CargoPickerScreen>));
                goto L_21B05CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x22 = MEM64(x24);
            x23 = &slot(typeof(System.Action<CargoPickerScreen>));
            L_21B05CC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21B0678;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c.<AddCargoButtonClick>b__21_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_21B0610:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPickerScreen(x20, x19, x21, x22, 0, x23); // tail call
            return;
            L_21B0640:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, "No more compatible cargo types can fit" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_21B0678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B0C10 Offset: 0x21B0C10
        private void CargoPickerItemPicked(CargoPickerScreen sender, CargoPickerResult result)
        {
            if ((*(0x3B0C309) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                x21 = sender;
                goto L_21B0C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.set_FirstSelectedItem()));
            *(0x3B0C309) = 1;
            L_21B0C6C:
            if (sender == 0) goto L_21B0D8C;
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(sender);
            if ((t1 & 1) == 0) goto L_21B0C8C;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(sender);
            L_21B0C8C:
            if (result == 0) goto L_21B0D7C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(result + 0x10);
                goto L_21B0CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(result + 0x10);
            L_21B0CAC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21B0D7C;
            if (MEM32(result + 0x18) < 1) goto L_21B0D7C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_21B0D8C;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(result + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(result + 0x10));
            MEM32((x0 + 0x10) + 0x8) = MEM32(result + 0x18);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21B0D8C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_21B0D8C;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t3, MEM64(x0 + 0x10), MEM32(x0 + 0x18), 1);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B0D8C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(this.CargoItemList, x0);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B0D8C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.CargoItemList, x0);
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshCargoUsageSlider(this); // tail call
            return;
            L_21B0D7C:
            return;
            L_21B0D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B067C Offset: 0x21B067C
        private List<CargoPickerItem> GetAddableCargoItems()
        {
            if ((*(0x3B0C30A) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoPickerItem>));
                x21 = this;
                goto L_21B07A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToHashSet<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c.<GetAddableCargoItems>b__23_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("max" /* string literal */);
            *(0x3B0C30A) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoPickerItem>));
            L_21B07A0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_21B0B6C;
            System.Collections.Generic.List<object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) {
                x19 = x0;
                goto L_21B0B6C;
            }
            System.Collections.Generic.HashSet<int>.ctor(x0);
            if (this.unit == 0) {
                x0 = this.unit;
                x19 = x0;
                goto L_21B0B6C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_21B0B6C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t1);
            if (this.unit == 0) {
                x0 = this.unit;
                x19 = x0;
                goto L_21B0B6C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (t3 == 0) {
                x0 = t3;
                x19 = x0;
                goto L_21B0B6C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCargoItems(t3);
            if (t4 == 0) {
                x0 = t4;
                x19 = x0;
                goto L_21B0B6C;
            }
            if (MEM32(t4 + 0x18) < 1) {
                f8 = t2;
                x0 = t4;
                x19 = x0;
                x20 = x0;
                x24 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                goto L_21B08AC;
            }
            f8 = t2;
            x0 = t4;
            x19 = x0;
            x20 = x0;
            x22 = t4;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x8 = MEM32(t4 + 0x18);
            L_21B0854:
            if (x23 >= x8) goto L_21B0B74;
            if (MEM64((x22 + x23) + 0x20) == 0) goto L_21B0B6C;
            if (MEM64(MEM64((x22 + x23) + 0x20) + 0x10) == 0) goto L_21B0B6C;
            t5 = System.Collections.Generic.HashSet<int>.Contains(x20, MEM32(MEM64(MEM64((x22 + x23) + 0x20) + 0x10) + 0x60));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_21B089C;
            }
            if (MEM64(MEM64((x22 + x23) + 0x20) + 0x10) == 0) {
                x0 = t5;
                goto L_21B0B6C;
            }
            t6 = System.Collections.Generic.HashSet<int>.Add(x20, MEM32(MEM64(MEM64((x22 + x23) + 0x20) + 0x10) + 0x60));
            x0 = t6;
            L_21B089C:
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x22 + 0x18);
                goto L_21B0854;
            }
            L_21B08AC:
            if (this.unit == 0) goto L_21B0B6C;
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_21B0B6C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.YieldAllCompatibleAmmoCargoClasses(MEM64(this.unit + 0x88));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c) + 0xE0) != 0) {
                x21 = t7;
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c);
                goto L_21B08E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            x21 = t7;
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c);
            L_21B08E8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21B0954;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<CargoClass, int>));
                goto L_21B0910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<CargoClass, int>));
            x8 = MEM64(x25);
            L_21B0910:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B0B6C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c.<GetAddableCargoItems>b__23_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_21B0954:
            t8 = System.Linq.Enumerable.Select<object, int>(x21, x22);
            System.Linq.Enumerable.ToHashSet<int>(t8);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21B0994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21B0994:
            if (*(0x3B067FB) != 0) goto L_21B09B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21B09B4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21B09C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21B09C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21B0B6C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                goto L_21B0B6C;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            x23 = 1;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            x27 = &slot("max" /* string literal */);
            x28 = &slot(methodof(System.Collections.Generic.List<CargoPickerItem>.Add()));
            L_21B0A24:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_21B0B30;
            }
            if (0x3b06000 == 0) {
                x0 = t10;
                goto L_21B0B70;
            }
            if (*(0x3B06025) != 0) {
                x0 = t10;
                goto L_21B0A24;
            }
            t11 = System.Collections.Generic.HashSet<int>.Contains(x20, *(0x3B06060));
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_21B0A24;
            }
            if (*(0x3B06064) <= 0) {
                x21 = 0x3b06000;
                goto L_21B0A8C;
            }
            if (x29 < 1) {
                x0 = t11;
                goto L_21B0A24;
            }
            x21 = 0x3b06000;
            goto L_21B0A90;
            L_21B0A8C:
            L_21B0A90:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_21B0B78;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem.ctor(x0);
            MEM64(x0 + 0x10) = x21;
            MEM32((x0 + 0x10) + 0x8) = x23;
            MEM32((x0 + 0x10) + 0xC) = x29;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x21);
            MEM64(x0 + 0x20) = MEM64(x27);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(x27));
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_21B0B7C;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x22 = x0;
                x9 = MEM64(x28);
                goto L_21B0B14;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_21B0A24;
            L_21B0B14:
            System.Collections.Generic.List<object>.AddWithResize(x19, x22);
            goto L_21B0A24;
            L_21B0B30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21B0B44:
            return x19;
            L_21B0B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B0B70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B0B74:
            il2cpp_helper_0xB0EBC8(x0);
            L_21B0B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B0B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21B0B9C;
            L_21B0B9C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21B0BD8;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_21B0B44;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x20 = x0;
            L_21B0BD8:
            x21 = 0;
            goto L_21B0BE4;
            L_21B0BE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21B0C04;
            _Unwind_Resume(x20);
            L_21B0C04:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21B0D90 Offset: 0x21B0D90
        protected override void refresh()
        {
            if ((*(0x3B0C30B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21B0E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoBayItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c.<refresh>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Customize " /* string literal */);
            *(0x3B0C30B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21B0E20:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_21B0E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_21B0E40:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B0FC8;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21B0FDC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B0FDC;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCargoItems(t2);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c) + 0xE0) != 0) {
                x20 = this.CargoItemList;
                x21 = t3;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c);
                goto L_21B0E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            x20 = this.CargoItemList;
            x21 = t3;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c);
            L_21B0E98:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_21B0F04;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<CargoBayItem, float>));
                goto L_21B0EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<CargoBayItem, float>));
            x8 = MEM64(x24);
            L_21B0EC0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B0FDC;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c.<refresh>b__24_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_21B0F04:
            t4 = System.Linq.Enumerable.OrderByDescending<object, float>(x21, x22);
            if (x20 == 0) {
                x0 = t4;
                goto L_21B0FDC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1E8))(x20, t4, MEM64(MEM64(x20) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshCargoUsageSlider(this);
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshSelectedItemInfo(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.unit;
                x20 = this.TitleLabel;
                x21 = &slot(" cargo" /* string literal */);
                x22 = &slot("Customize " /* string literal */);
                goto L_21B0F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.unit;
            x20 = this.TitleLabel;
            x21 = &slot(" cargo" /* string literal */);
            x22 = &slot("Customize " /* string literal */);
            L_21B0F74:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x19, 0);
            t7 = System.String.Concat(MEM64(x22), t6, MEM64(x21));
            if (x20 == 0) {
                x0 = t7;
                goto L_21B0FDC;
            }
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_21B0FC8:
            return;
            L_21B0FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B0200 Offset: 0x21B0200
        private void RefreshCargoUsageSlider()
        {
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21B0234;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (this.CargoUsageSlider == 0) {
                x0 = t1;
                goto L_21B0234;
            }
            Pixelfactor.IP.UI.CargoUsageSlider.RefreshFromCargoBayComponent(this.CargoUsageSlider, t1); // tail call
            return;
            L_21B0234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B0FE0 Offset: 0x21B0FE0
        private void RemoveCargoButtonClick()
        {
            if ((*(0x3B0C30C) & 1) != 0) {
                x19 = this;
                goto L_21B100C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C30C) = 1;
            L_21B100C:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B1088;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) goto L_21B107C;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21B1088;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit);
            if (this.CargoItemList == 0) {
                x0 = t2;
                goto L_21B1088;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_21B1088;
            }
            if (t2 == 0) {
                x0 = t3;
                goto L_21B1088;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.RemoveCargoType(t2, MEM64(t3 + 0x10));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21B107C:
            return;
            L_21B1088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B108C Offset: 0x21B108C
        private void ItemList_SelectedItemChanged(ScrollList<CargoBayItem> sender, CargoBayItem oldItem, CargoBayItem newItem)
        {
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshSelectedItemInfo(this); // tail call
            return;
        }

        // RVA: 0x21B0238 Offset: 0x21B0238
        private void RefreshSelectedItemInfo()
        {
            if ((*(0x3B0C30D) & 1) != 0) {
                x19 = this;
                goto L_21B0274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C30D) = 1;
            L_21B0274:
            if (this.InfoRoot == 0) {
                x0 = this.InfoRoot;
                goto L_21B046C;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.InfoRoot);
            if (this.CargoItemList == 0) {
                x0 = t1;
                goto L_21B046C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) {
                x0 = t2;
                goto L_21B046C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 != 0 ? 1 : 0));
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B046C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t3 == 0) goto L_21B03E8;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B046C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_21B046C;
            }
            if (MEM64(t4 + 0x10) == 0) {
                x0 = t4;
                goto L_21B046C;
            }
            if (this.SelectedLabel == 0) {
                x0 = t4;
                goto L_21B046C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.SelectedLabel) + 0x5E8))(this.SelectedLabel, MEM64(MEM64(t4 + 0x10) + 0x30), MEM64(MEM64(this.SelectedLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.SelectedCargoIconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_21B0328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.SelectedCargoIconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            L_21B0328:
            if (*(0x3B067FB) != 0) goto L_21B0348;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21B0348:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21B035C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21B035C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21B046C;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B046C;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_21B046C;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = t6;
                goto L_21B046C;
            }
            t7 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(t6 + 0x10));
            if (x20 == 0) {
                x0 = t7;
                goto L_21B046C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t7);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B046C;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            t9 = Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.GetMaxCountOfCargoItem(this, t8);
            if (t2 < 0) goto L_21B03F8;
            if (t2 != 0) {
                x20 = this.SelectedCargoQuantitySlider;
                x21 = (t9 - 1);
                goto L_21B0418;
            }
            if (this.SelectedCargoQuantitySlider == 0) {
                x0 = t9;
                goto L_21B046C;
            }
            x0 = this.SelectedCargoQuantitySlider;
            x8 = MEM64(this.SelectedCargoQuantitySlider);
            goto L_21B0408;
            L_21B03E8:
            return;
            L_21B03F8:
            if (this.SelectedCargoQuantitySlider == 0) {
                x0 = this.SelectedCargoQuantitySlider;
                goto L_21B046C;
            }
            x0 = this.SelectedCargoQuantitySlider;
            x8 = MEM64(this.SelectedCargoQuantitySlider);
            L_21B0408:
            t10 = INDIRECT_CALL(MEM64(x8 + 0x428))(x0, MEM64(x8 + 0x430), x2, x3, x4, x5, x6, x7);
            goto L_21B0458;
            L_21B0418:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B046C;
            }
            t11 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t11 == 0) {
                x0 = t11;
                goto L_21B046C;
            }
            if (x20 == 0) {
                x0 = t11;
                goto L_21B046C;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            L_21B0458:
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshSelectCargoQuantityText(this); // tail call
            return;
            L_21B046C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B115C Offset: 0x21B115C
        private void ShowCargoInfo()
        {
            if ((*(0x3B0C30E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B1188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C30E) = 1;
            L_21B1188:
            if (*(0x3B067FC) != 0) goto L_21B11A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21B11A8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21B11F8;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B11F8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_21B11F8;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x10)); // tail call
            return;
            L_21B11F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B11FC Offset: 0x21B11FC
        private void SelectedCargoQuantitySlider_ValueChanged(float delta)
        {
            if ((*(0x3B0C30F) & 1) != 0) {
                x1 = delta;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21B1248;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.RefreshVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C30F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21B1248:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_21B125C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_21B125C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B12E4;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B12F0;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t2 == 0) goto L_21B12E4;
            t3 = Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.GetSelectedCargoQuantity(this);
            if (this.CargoItemList == 0) {
                x0 = t3;
                goto L_21B12F0;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_21B12F0;
            }
            MEM32(t4 + 0x18) = t3;
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshSelectCargoQuantityText(this);
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.RefreshCargoUsageSlider(this);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B12F0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.CargoItemList); // tail call
            return;
            L_21B12E4:
            return;
            L_21B12F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B1090 Offset: 0x21B1090
        private void RefreshSelectCargoQuantityText()
        {
            if ((*(0x3B0C310) & 1) != 0) {
                x19 = this;
                goto L_21B10C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C310) = 1;
            L_21B10C8:
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B1158;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t1 == 0) goto L_21B114C;
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B1158;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B1158;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.SelectedCargoQuantityText;
                x20 = MEM32(t2 + 0x18);
                goto L_21B111C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.SelectedCargoQuantityText;
            x20 = MEM32(t2 + 0x18);
            L_21B111C:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            if (x19 == 0) {
                x0 = t3;
                goto L_21B1158;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_21B114C:
            return;
            L_21B1158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B12F4 Offset: 0x21B12F4
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x21B12FC Offset: 0x21B12FC
        private void <awake>b__19_0()
        {
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.ChangeCargoQuantity(this, 1); // tail call
            return;
        }

        // RVA: 0x21B1304 Offset: 0x21B1304
        private void <awake>b__19_1()
        {
            Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.ChangeCargoQuantity(this, -1); // tail call
            return;
        }
    }
}
