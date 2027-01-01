// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetCargo
// TypeDefIndex: 763
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetCargo
{
    public class FleetCargoScreen : EngineScreen
    {
        // ---- Fields ----
        public TextMeshProUGUI ShipCargoText; // 0xB8
        public Image CargoIconImage; // 0xC0
        public Text UnitNameText; // 0xC8
        public CargoUsageSlider CargoUsageSlider; // 0xD0
        public Button EjectButton; // 0xD8
        public Text EjectCargoQuantityLabel; // 0xE0
        public GameObject EjectCargoRoot; // 0xE8
        public Slider EjectCargoSlider; // 0xF0
        public Button InfoButton; // 0xF8
        public GameObject InfoRoot; // 0x100
        public ShipCargoItemList ItemList; // 0x108
        public Button PricesButton; // 0x110
        public TextMeshProUGUI SelectedLabel; // 0x118
        private Fleet sourceFleet; // 0x120
        public bool NavigateBackWhenSourceInvaild; // 0x128
        private float lastCargoBayChangeTime; // 0x12C

        // ---- Methods ----

        // RVA: 0x1E85808 Offset: 0x1E85808
        public Fleet get_SourceFleet()
        {
            return this.sourceFleet;
        }

        // RVA: 0x1E85810 Offset: 0x1E85810
        public void set_SourceFleet(Fleet value)
        {
            this.sourceFleet = value;
            IL2CPP_WRITE_BARRIER((this + 0x120), value); // tail call
            return;
        }

        // RVA: 0x1E85820 Offset: 0x1E85820
        public int GetEjectCargoQuantity()
        {
            if ((*(0x3B0A571) & 1) != 0) {
                x19 = this;
                goto L_1E85854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A571) = 1;
            L_1E85854:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E859A4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E85990;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E859A4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E859A4;
            }
            t3 = Pixelfactor.IP.Engine.Core.FleetExtensions.GetCargoCountOf(this.sourceFleet, MEM64(t2 + 0x10));
            if (this.EjectCargoSlider == 0) {
                x0 = t3;
                goto L_1E859A4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.EjectCargoSlider) + 0x418))(this.EjectCargoSlider, MEM64(MEM64(this.EjectCargoSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                f9 = (float)((t3 - (t3 < 1 ? t3 : (0 + 1))));
                x20 = (t3 < 1 ? t3 : (0 + 1));
                goto L_1E858EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            f9 = (float)((t3 - (t3 < 1 ? t3 : (0 + 1))));
            x20 = (t3 < 1 ? t3 : (0 + 1));
            L_1E858EC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_1E85908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_1E85908:
            t5 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t5;
                goto L_1E85938;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t5;
                goto L_1E85960;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t5;
            goto L_1E8594C;
            L_1E85938:
            if (f0 != ?) {
                f1 = ?;
                goto L_1E8596C;
            }
            f0 = local_8;
            f1 = ?;
            L_1E8594C:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1E85974;
            L_1E85960:
            f0 = ((int)((f8 + f1)));
            goto L_1E85974;
            L_1E8596C:
            f0 = ((int)((f8 + f1)));
            L_1E85974:
            x0 = ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) + x20);
            L_1E85990:
            return x0;
            L_1E859A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E859A8 Offset: 0x1E859A8
        public void EjectSelectedQuantity()
        {
            if ((*(0x3B0A572) & 1) != 0) {
                x19 = this;
                goto L_1E85A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A572) = 1;
            L_1E85A04:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E85B54;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) goto L_1E85B58;
            t2 = Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.GetEjectCargoQuantity(this);
            if (t2 < 1) goto L_1E85B58;
            if (this.sourceFleet == 0) {
                x0 = t2;
                goto L_1E85B54;
            }
            x20 = t2;
            x21 = 0;
            x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            x25 = &slot(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            x26 = &slot(typeof(UnityEngine.Object));
            x8 = this.sourceFleet;
            L_1E85A50:
            if (MEM64(x8 + 0x128) == 0) {
                x0 = MEM64(x8 + 0x128);
                goto L_1E85B54;
            }
            if (x20 < 1) goto L_1E85B70;
            if (x21 >= MEM32(MEM64(x8 + 0x128) + 0x18)) goto L_1E85B70;
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x128), x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t3;
                goto L_1E85A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t3;
            L_1E85A90:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E85B48;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_1E85B54;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xC8);
                goto L_1E85ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0xC8);
            L_1E85ABC:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E85B48;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E85B54;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E85B54;
            }
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = t6;
                goto L_1E85B54;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(x22 + 0xC8), MEM64(t6 + 0x10));
            if (t7 < 1) {
                x0 = t7;
                goto L_1E85B48;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E85B54;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E85B54;
            }
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = t8;
                goto L_1E85B54;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.EjectCargo(MEM64(x22 + 0xC8), MEM64(t8 + 0x10), (t7 < x20 ? t7 : x20), 1);
            x20 = (x20 - (t7 < x20 ? t7 : x20));
            L_1E85B48:
            if (this.sourceFleet != 0) {
                x21 = (x21 + 1);
                x8 = this.sourceFleet;
                goto L_1E85A50;
            }
            L_1E85B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E85B58:
            return;
            L_1E85B70:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E85B90 Offset: 0x1E85B90
        protected override void awake()
        {
            if ((*(0x3B0A573) & 1) != 0) {
                x19 = this;
                goto L_1E85C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.EjectCargoSlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.EjectSelectedQuantity()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.ShowCargoInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.ShowPrices()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0A573) = 1;
            L_1E85C2C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.EjectCargoSlider == 0) goto L_1E85DCC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.EjectCargoSlider_ValueChanged()));
            if (MEM64(this.EjectCargoSlider + 0x120) == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.EjectCargoSlider + 0x120), x0);
            if (this.EjectButton == 0) goto L_1E85DCC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.EjectSelectedQuantity()));
            if (MEM64(this.EjectButton + 0xF8) == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EjectButton + 0xF8), x0);
            if (this.InfoButton == 0) goto L_1E85DCC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.ShowCargoInfo()));
            if (MEM64(this.InfoButton + 0xF8) == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InfoButton + 0xF8), x0);
            if (this.PricesButton == 0) goto L_1E85DCC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.ShowPrices()));
            if (MEM64(this.PricesButton + 0xF8) == 0) goto L_1E85DCC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PricesButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            if (x0 == 0) goto L_1E85DCC;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_1E85DCC;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0); // tail call
            return;
            L_1E85DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E85DD0 Offset: 0x1E85DD0
        protected override void onEnable()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            if (this.EjectCargoSlider == 0) {
                x0 = this.EjectCargoSlider;
                goto L_1E85E00;
            }
            goto MEM64(MEM64(this.EjectCargoSlider) + 0x428); // indirect jump / switch
            L_1E85E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E85E04 Offset: 0x1E85E04
        protected override void refresh()
        {
            if ((*(0x3B0A574) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E85E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet cargo - " /* string literal */);
            *(0x3B0A574) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E85E54:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E85E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1E85E84:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E85FF0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.sourceFleet;
                goto L_1E85EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.sourceFleet;
            L_1E85EAC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E85FF0;
            t4 = Pixelfactor.IP.UI.Screens.UIHelper.GetCargoItems(this.sourceFleet);
            if (this.ItemList == 0) {
                x0 = t4;
                goto L_1E86008;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.ItemList) + 0x1E8))(this.ItemList, t4, MEM64(MEM64(this.ItemList) + 0x1F0), x3, x4, x5, x6, x7);
            if (this.sourceFleet == 0) {
                x0 = this.sourceFleet;
                goto L_1E86008;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.CalculateCargoUsage(this.sourceFleet);
            if (this.sourceFleet == 0) {
                x0 = this.sourceFleet;
                goto L_1E86008;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.CalculateTotalCargoCapacity(this.sourceFleet);
            if (this.CargoUsageSlider == 0) goto L_1E86008;
            Pixelfactor.IP.UI.CargoUsageSlider.Refresh(this.CargoUsageSlider, 0, x2);
            Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.RefreshSelectedItemInfo(this);
            if (this.sourceFleet == 0) {
                x0 = this.sourceFleet;
                goto L_1E86008;
            }
            t8 = Pixelfactor.IP.Engine.Fleet.GetFriendlyNameNoPrefix(this.sourceFleet, 0);
            t9 = System.String.Concat("Fleet cargo - " /* string literal */, t8);
            if (this.UnitNameText == 0) {
                x0 = t9;
                goto L_1E86008;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.UnitNameText) + 0x5E8))(this.UnitNameText, t9, MEM64(MEM64(this.UnitNameText) + 0x5F0), x3, x4, x5, x6, x7);
            t11 = Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.GetLastCargoBayChangeTime(this);
            this.lastCargoBayChangeTime = t11;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E86008;
            }
            t12 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t12 == 0) {
                x0 = t12;
                x20 = this.PricesButton;
                goto L_1E86000;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E86008;
            }
            t13 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E86008;
            }
            if (MEM64(t13 + 0x10) == 0) {
                x0 = t13;
                goto L_1E86008;
            }
            if (this.PricesButton == 0) {
                x0 = t13;
                x1 = (MEM8(MEM64(t13 + 0x10) + 0x25) == 0 ? 1 : 0);
                goto L_1E86008;
            }
            x20 = this.PricesButton;
            L_1E85FD8:
            UnityEngine.UI.Selectable.set_interactable(x20, (MEM8(MEM64(t13 + 0x10) + 0x25) == 0 ? 1 : 0)); // tail call
            return;
            L_1E85FF0:
            return;
            L_1E86000:
            if (x20 != 0) goto L_1E85FD8;
            x1 = 0;
            L_1E86008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E86370 Offset: 0x1E86370
        private void RefreshShipCargoText()
        {
            t1 = Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.GetShipCargoText(this);
            if (this.ShipCargoText == 0) {
                x0 = t1;
                goto L_1E8639C;
            }
            goto MEM64(MEM64(this.ShipCargoText) + 0x558); // indirect jump / switch
            L_1E8639C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E863A0 Offset: 0x1E863A0
        private string GetShipCargoText()
        {
            if ((*(0x3B0A575) & 1) != 0) {
                x19 = 0x3b0a000;
                x21 = this;
                goto L_1E864C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<ValueTuple<Unit, int>, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ValueTuple<Unit, int>, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<ValueTuple<Unit, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ValueTuple<Unit, int>, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ValueTuple<Unit, int>, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<Unit, int>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<Unit, int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<Unit, int>>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ValueTuple<Unit, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c.<GetShipCargoText>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c.<GetShipCargoText>b__25_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<Unit, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("<br>" /* string literal */);
            *(0x3B0A575) = 1;
            x19 = 0x3b0a000;
            L_1E864C4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E867DC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x22 = &slot("-" /* string literal */);
                goto L_1E867B0;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ValueTuple<Unit, int>>));
            if (x0 == 0) {
                x22 = &slot("-" /* string literal */);
                goto L_1E867DC;
            }
            System.Collections.Generic.List<ValueTuple<object, int>>.ctor(x0);
            if (this.sourceFleet == 0) {
                x19 = x0;
                x22 = &slot("-" /* string literal */);
                goto L_1E867DC;
            }
            if (MEM64(this.sourceFleet + 0x128) == 0) {
                x0 = MEM64(this.sourceFleet + 0x128);
                x19 = x0;
                x22 = &slot("-" /* string literal */);
                goto L_1E867DC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.sourceFleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = x0;
            x20 = t1;
            x22 = &slot("-" /* string literal */);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c));
            x25 = &slot("<br>" /* string literal */);
            x26 = &slot(methodof(System.Linq.Enumerable.Take<ValueTuple<Unit, int>>()));
            x27 = &slot(methodof(System.Collections.Generic.List<ValueTuple<Unit, int>>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_1E86588:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E86634;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1E867D4;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.GetCargoCountOf(this, MEM64(x20 + 0x10));
            if (t4 < 1) {
                x0 = t4;
                x2 = t4;
                goto L_1E86588;
            }
            local_8 = 0;
            local_10 = 0;
            System.ValueTuple<object, int>.ctor((sp + 8), MEM64(this + 0x188), t4);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_1E867D8;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x9 = MEM64(x27);
                goto L_1E8661C;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), 0);
            goto L_1E86588;
            L_1E8661C:
            System.Collections.Generic.List<ValueTuple<object, int>>.AddWithResize(x19, x1);
            goto L_1E86588;
            L_1E86634:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E86640:
            if (MEM32(x19 + 0x18) == 0) goto L_1E867B0;
            t5 = System.Linq.Enumerable.Take<ValueTuple<object, int>>(x19, 8);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t5;
                x8 = MEM64(x24);
                goto L_1E86674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t5;
            x8 = MEM64(x24);
            L_1E86674:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x19 = MEM64(x25);
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E866E4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x19 = MEM64(x25);
                goto L_1E86698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x19 = MEM64(x25);
            x8 = MEM64(x24);
            L_1E86698:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ValueTuple<Unit, int>, int>));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_1E867DC;
            }
            System.Func<ValueTuple<object, int>, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c.<GetShipCargoText>b__25_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1E866E4:
            t6 = System.Linq.Enumerable.OrderByDescending<ValueTuple<object, int>, int>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t6;
                x8 = MEM64(x24);
                goto L_1E86718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t6;
            x8 = MEM64(x24);
            L_1E86718:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E86784;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E86738;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_1E86738:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ValueTuple<Unit, int>, string>));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_1E867DC;
            }
            System.Func<ValueTuple<object, int>, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c.<GetShipCargoText>b__25_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1E86784:
            t7 = System.Linq.Enumerable.Select<ValueTuple<object, int>, object>(x20, x21);
            t8 = System.String.Join(x19, t7);
            x0 = t8;
            goto L_1E867B4;
            L_1E867B0:
            x0 = MEM64(x22);
            L_1E867B4:
            return x0;
            L_1E867D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E867D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E867DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E867F0;
            L_1E867F0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1E86828;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1E86640;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1E86828:
            x21 = 0;
            goto L_1E86834;
            L_1E86834:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1E8684C;
            _Unwind_Resume(x20);
            L_1E8684C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E861A0 Offset: 0x1E861A0
        private float GetLastCargoBayChangeTime()
        {
            if ((*(0x3B0A576) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E86208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A576) = 1;
            L_1E86208:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.sourceFleet == 0) goto L_1E862E4;
            if (MEM64(this.sourceFleet + 0x128) == 0) {
                x0 = MEM64(this.sourceFleet + 0x128);
                goto L_1E862E4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.sourceFleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E86260:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E862B8;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1E862E0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0xC8);
                goto L_1E8628C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0xC8);
            L_1E8628C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E86260;
            }
            if (MEM64(x23 + 0xC8) == 0) {
                x0 = t3;
                goto L_1E862E8;
            }
            f8 = (f8 > MEM32(MEM64(x23 + 0xC8) + 0x18) ? f8 : MEM32(MEM64(x23 + 0xC8) + 0x18));
            x0 = t3;
            goto L_1E86260;
            L_1E862B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E862C4:
            return x0;
            L_1E862E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E862E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E862E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E862FC;
            L_1E862FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1E86338;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1E862C4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1E86338:
            x20 = 0;
            goto L_1E86344;
            L_1E86344:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1E86364;
            _Unwind_Resume(x19);
            L_1E86364:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E86858 Offset: 0x1E86858
        protected override void update()
        {
            if ((*(0x3B0A577) & 1) != 0) {
                x19 = this;
                goto L_1E86890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Lost contact with target" /* string literal */);
            *(0x3B0A577) = 1;
            L_1E86890:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.NavigateBackWhenSourceInvaild == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E869CC;
            }
            t1 = Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.SourceInvalid(this);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E869CC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E868E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E868E0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E869CC;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E86A28;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1E86924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1E86924:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1E869B8;
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E86A28;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E86A28;
            }
            if (MEM8(t8 + 0x30) == 0) goto L_1E869B8;
            if (*(0x3B067FC) != 0) {
                x0 = t8;
                goto L_1E8697C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8697C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E86A28;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E86A28;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Lost contact with target" /* string literal */, 0, 0);
            L_1E869B8:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_1E869CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.sourceFleet;
                goto L_1E869E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.sourceFleet;
            L_1E869E0:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1E86A1C;
            t10 = Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.GetLastCargoBayChangeTime(this);
            if (t10 <= this.lastCargoBayChangeTime) goto L_1E86A1C;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E86A1C:
            return;
            L_1E86A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E86A2C Offset: 0x1E86A2C
        private bool SourceInvalid()
        {
            if ((*(0x3B0A578) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E86A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A578) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E86A60:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.sourceFleet;
                goto L_1E86A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.sourceFleet;
            L_1E86A74:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E86A90;
            x0 = t1;
            x8 = 1;
            goto L_1E86AA8;
            L_1E86A90:
            if (this.sourceFleet == 0) {
                x0 = this.sourceFleet;
                goto L_1E86AB8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.sourceFleet) + 0x1C8))(this.sourceFleet, MEM64(MEM64(this.sourceFleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x8 = (t2 ^ 1);
            L_1E86AA8:
            return (x8 & 1);
            L_1E86AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E86ABC Offset: 0x1E86ABC
        private void ItemList_SelectedItemChanged(ScrollList<CargoBayItem> sender, CargoBayItem oldItem, CargoBayItem newItem)
        {
            Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.RefreshSelectedItemInfo(this); // tail call
            return;
        }

        // RVA: 0x1E8600C Offset: 0x1E8600C
        private void RefreshSelectedItemInfo()
        {
            if ((*(0x3B0A579) & 1) != 0) {
                x19 = this;
                goto L_1E8603C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A579) = 1;
            L_1E8603C:
            if (this.InfoRoot == 0) {
                x0 = this.InfoRoot;
                goto L_1E8619C;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.InfoRoot);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_1E8619C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t2;
                goto L_1E8619C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 != 0 ? 1 : 0));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8619C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_1E8612C;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8619C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E8619C;
            }
            if (MEM64(t4 + 0x10) == 0) {
                x0 = t4;
                goto L_1E8619C;
            }
            if (this.SelectedLabel == 0) {
                x0 = t4;
                goto L_1E8619C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.SelectedLabel) + 0x558))(this.SelectedLabel, MEM64(MEM64(t4 + 0x10) + 0x30), MEM64(MEM64(this.SelectedLabel) + 0x560), x3, x4, x5, x6, x7);
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E8619C;
            }
            if (this.ItemList == 0) {
                x0 = t6;
                goto L_1E8619C;
            }
            t7 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E8619C;
            }
            if (MEM64(t6 + 0x210) == 0) {
                x0 = t7;
                goto L_1E8619C;
            }
            t8 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(t6 + 0x210), MEM64(t7 + 0x10));
            if (this.CargoIconImage == 0) {
                x0 = t8;
                goto L_1E8619C;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoIconImage, t8);
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            L_1E8612C:
            if (this.EjectCargoRoot == 0) {
                x0 = this.EjectCargoRoot;
                goto L_1E8619C;
            }
            t9 = UnityEngine.GameObject.get_gameObject(this.EjectCargoRoot);
            if (this.ItemList == 0) {
                x0 = t9;
                goto L_1E8619C;
            }
            t10 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t9 == 0) {
                x0 = t10;
                goto L_1E8619C;
            }
            UnityEngine.GameObject.SetActive(t9, (t10 != 0 ? 1 : 0));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8619C;
            }
            t11 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t11 == 0) goto L_1E86188;
            Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.RefreshEjectQuantity(this);
            L_1E86188:
            Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.RefreshShipCargoText(this); // tail call
            return;
            L_1E8619C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E86B54 Offset: 0x1E86B54
        private void ShowPrices()
        {
            if ((*(0x3B0A57A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E86B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A57A) = 1;
            L_1E86B80:
            if (*(0x3B067FC) != 0) goto L_1E86BA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E86BA0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E86BF0;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E86BF0;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E86BF0;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPricesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x10)); // tail call
            return;
            L_1E86BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E86BF4 Offset: 0x1E86BF4
        private void ShowCargoInfo()
        {
            if ((*(0x3B0A57B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E86C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0A57B) = 1;
            L_1E86C20:
            if (*(0x3B067FC) != 0) goto L_1E86C40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E86C40:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E86C90;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E86C90;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E86C90;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x10)); // tail call
            return;
            L_1E86C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E86C94 Offset: 0x1E86C94
        private void EjectCargoSlider_ValueChanged(float delta)
        {
            if ((*(0x3B0A57C) & 1) != 0) {
                x1 = delta;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E86CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A57C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E86CC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.sourceFleet;
                goto L_1E86CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.sourceFleet;
            L_1E86CDC:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) goto L_1E86CFC;
            Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.RefreshEjectQuantity(this); // tail call
            return;
            L_1E86CFC:
            return;
        }

        // RVA: 0x1E86AC0 Offset: 0x1E86AC0
        private bool CanEjectCargo()
        {
            return 1;
        }

        // RVA: 0x1E86AC8 Offset: 0x1E86AC8
        private void RefreshEjectQuantity()
        {
            if ((*(0x3B0A57D) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1E86AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A57D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1E86AFC:
            t1 = Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.GetEjectCargoQuantity(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.EjectCargoQuantityLabel;
                x20 = t1;
                goto L_1E86B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.EjectCargoQuantityLabel;
            x20 = t1;
            L_1E86B20:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_1E86B50;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E86B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E86D08 Offset: 0x1E86D08
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
