// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPrices
// TypeDefIndex: 824
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPrices
{
    public class CargoPricesScreen : EngineScreen
    {
        // ---- Fields ----
        public OrderShipDockAtButtonController OrderShipDockAtButtonController; // 0xB8
        public UnitContextButton SelectedDockContextButton; // 0xC0
        public GameObject SelectedCargoClassRoot; // 0xC8
        private Unit selectedLocation; // 0xD0
        public Button CargoInfoButton; // 0xD8
        public Image CargoIconImage; // 0xE0
        public CargoPriceTypeList CargoTypeList; // 0xE8
        public CargoPriceItemList BuyersGrid; // 0xF0
        public CargoClass CargoClass; // 0xF8
        public Text CargoClassLabel; // 0x100
        public TextMeshProUGUI CargoClassInfoLabel; // 0x108
        private float nextRefreshPriceListsTime; // 0x110
        public float RefreshPriceListInterval; // 0x114
        public CargoPriceItemList SellersGrid; // 0x118
        public bool IncludeEquipment; // 0x120

        // ---- Methods ----

        // RVA: 0x1E9E7F0 Offset: 0x1E9E7F0
        protected override void awake()
        {
            if ((*(0x3B0A695) & 1) != 0) {
                x19 = this;
                goto L_1E9E880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.BuyersGrid_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.CargoInfoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.CargoTypeList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.SellersGrid_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPriceTypeData>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPriceData>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A695) = 1;
            L_1E9E880:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.CargoInfoButton == 0) goto L_1E9E9D0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9E9D0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.CargoInfoButtonClick()));
            if (MEM64(this.CargoInfoButton + 0xF8) == 0) goto L_1E9E9D0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoInfoButton + 0xF8), x0);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshSelectableCargoTypes(this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPriceTypeData>));
            if (x0 == 0) goto L_1E9E9D0;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.CargoTypeList_SelectedItemChanged()));
            if (this.CargoTypeList == 0) goto L_1E9E9D0;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.CargoTypeList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPriceData>));
            if (x0 == 0) goto L_1E9E9D0;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.BuyersGrid_SelectedItemChanged()));
            if (this.BuyersGrid == 0) goto L_1E9E9D0;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.BuyersGrid, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoPriceData>));
            if (x0 == 0) goto L_1E9E9D0;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.SellersGrid_SelectedItemChanged()));
            if (this.SellersGrid == 0) goto L_1E9E9D0;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.SellersGrid, x0); // tail call
            return;
            L_1E9E9D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9EA48 Offset: 0x1E9EA48
        private void CargoInfoButtonClick()
        {
            if ((*(0x3B0A696) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9EA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A696) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9EA7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CargoClass;
                goto L_1E9EA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CargoClass;
            L_1E9EA90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9EAF4;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E9EAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E9EAC4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E9EB00;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.CargoClass); // tail call
            return;
            L_1E9EAF4:
            return;
            L_1E9EB00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9EB04 Offset: 0x1E9EB04
        public void SetSelectedLocation(Unit unit)
        {
            this.selectedLocation = unit;
            IL2CPP_WRITE_BARRIER((this + 0xD0), unit);
            if (MEM64((this + 0xD0) - 0x10) == 0) {
                x0 = MEM64((this + 0xD0) - 0x10);
                goto L_1E9EB3C;
            }
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(MEM64((this + 0xD0) - 0x10), unit); // tail call
            return;
            L_1E9EB3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9EB44 Offset: 0x1E9EB44
        private void SellersGrid_SelectedItemChanged(ScrollList<CargoPriceData> sender, CargoPriceData oldItem, CargoPriceData newItem)
        {
            if ((*(0x3B0A697) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = oldItem;
                x20 = newItem;
                x3 = newItem;
                goto L_1E9EB74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>.set_FirstSelectedItem()));
            *(0x3B0A697) = 1;
            L_1E9EB74:
            if (newItem == 0) goto L_1E9EBB8;
            if (this.BuyersGrid == 0) {
                x0 = this.BuyersGrid;
                goto L_1E9EBC4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.BuyersGrid, 0);
            if (MEM64(newItem + 0x28) == 0) {
                x0 = MEM64(newItem + 0x28);
                goto L_1E9EBC4;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(newItem + 0x28));
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.SetSelectedLocation(this, t1); // tail call
            return;
            L_1E9EBB8:
            return;
            L_1E9EBC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9EBC8 Offset: 0x1E9EBC8
        private void BuyersGrid_SelectedItemChanged(ScrollList<CargoPriceData> sender, CargoPriceData oldItem, CargoPriceData newItem)
        {
            if ((*(0x3B0A698) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = oldItem;
                x20 = newItem;
                x3 = newItem;
                goto L_1E9EBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>.set_FirstSelectedItem()));
            *(0x3B0A698) = 1;
            L_1E9EBF8:
            if (newItem == 0) goto L_1E9EC3C;
            if (this.SellersGrid == 0) {
                x0 = this.SellersGrid;
                goto L_1E9EC48;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.SellersGrid, 0);
            if (MEM64(newItem + 0x28) == 0) {
                x0 = MEM64(newItem + 0x28);
                goto L_1E9EC48;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(newItem + 0x28));
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.SetSelectedLocation(this, t1); // tail call
            return;
            L_1E9EC3C:
            return;
            L_1E9EC48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9EB40 Offset: 0x1E9EB40
        private void RefreshPriceLocationDisplay()
        {
            return;
        }

        // RVA: 0x1E9E9D4 Offset: 0x1E9E9D4
        private void RefreshSelectableCargoTypes()
        {
            if ((*(0x3B0A699) & 1) != 0) {
                x19 = this;
                goto L_1E9EA00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>.Awake()));
            *(0x3B0A699) = 1;
            L_1E9EA00:
            if (this.CargoTypeList == 0) {
                x0 = this.CargoTypeList;
                goto L_1E9EA44;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Awake(this.CargoTypeList);
            t1 = Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.GetCargoPriceTypeDataItems(this);
            if (this.CargoTypeList == 0) {
                x0 = t1;
                goto L_1E9EA44;
            }
            goto MEM64(MEM64(this.CargoTypeList) + 0x1E8); // indirect jump / switch
            L_1E9EA44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9EC4C Offset: 0x1E9EC4C
        private List<CargoPriceTypeData> GetCargoPriceTypeDataItems()
        {
            if ((*(0x3B0A69A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E9ED3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<GetCargoPriceTypeDataItems>b__22_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoClass, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoClass, CargoPriceTypeData>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<CargoClass, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<CargoClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CargoPriceTypeData>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, CargoPriceTypeData>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_4()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c));
            *(0x3B0A69A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E9ED3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E9ED4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E9ED4C:
            if (*(0x3B067FB) != 0) goto L_1E9ED6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9ED6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E9ED80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E9ED80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E9F070;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoClass, bool>));
            if (x0 == 0) goto L_1E9F070;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<GetCargoPriceTypeDataItems>b__22_0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360), x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c));
                x23 = &slot(typeof(System.Func<CargoClass, bool>));
                x8 = typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c);
                goto L_1E9EDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c));
            x23 = &slot(typeof(System.Func<CargoClass, bool>));
            x8 = typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c);
            L_1E9EDFC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E9EE60;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E9EE1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x22);
            L_1E9EE1C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E9F070;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E9EE60:
            t2 = System.Linq.Enumerable.OrderBy<object, bool>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x22);
                goto L_1E9EE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            x8 = MEM64(x22);
            L_1E9EE94:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E9EEF8;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E9EEB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x22);
            L_1E9EEB4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E9F070;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_2()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1E9EEF8:
            t3 = System.Linq.Enumerable.ThenBy<object, bool>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                x8 = MEM64(x22);
                goto L_1E9EF2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            x8 = MEM64(x22);
            L_1E9EF2C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1E9EF98;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<CargoClass, string>));
                goto L_1E9EF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<CargoClass, string>));
            x8 = MEM64(x22);
            L_1E9EF54:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E9F070;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_3()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_1E9EF98:
            t4 = System.Linq.Enumerable.ThenBy<object, object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                x8 = MEM64(x22);
                goto L_1E9EFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            x8 = MEM64(x22);
            L_1E9EFCC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_1E9F038;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<CargoClass, CargoPriceTypeData>));
                goto L_1E9EFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<CargoClass, CargoPriceTypeData>));
            x8 = MEM64(x22);
            L_1E9EFF4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E9F070;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c.<GetCargoPriceTypeDataItems>b__22_4()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_1E9F038:
            System.Linq.Enumerable.Select<object, object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_1E9F070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F074 Offset: 0x1E9F074
        private void CargoTypeList_SelectedItemChanged(ScrollList<CargoPriceTypeData> sender, CargoPriceTypeData oldItem, CargoPriceTypeData newItem)
        {
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.SetSelectedLocation(this, 0);
            if (newItem == 0) {
                x19 = this;
                goto L_1E9F0A0;
            }
            this.CargoClass = MEM64(newItem + 0x10);
            x0 = (this + 0xF8);
            x1 = MEM64(newItem + 0x10);
            goto L_1E9F0AC;
            L_1E9F0A0:
            this.CargoClass = 0;
            x0 = (this + 0xF8);
            x1 = 0;
            L_1E9F0AC:
            IL2CPP_WRITE_BARRIER(x0, x1);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshCurrentCargoClassDisplay(this);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.ResetScrollPositions(this); // tail call
            return;
        }

        // RVA: 0x1E9F1BC Offset: 0x1E9F1BC
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.OrderShipDockAtButtonController == 0) {
                x0 = this.OrderShipDockAtButtonController;
                goto L_1E9F1EC;
            }
            MEM64(this.OrderShipDockAtButtonController + 0x18) = this.selectedLocation;
            IL2CPP_WRITE_BARRIER((this.OrderShipDockAtButtonController + 0x18), this.selectedLocation);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshPriceListsPeriodically(this); // tail call
            return;
            L_1E9F1EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F1F0 Offset: 0x1E9F1F0
        private void RefreshPriceListsPeriodically()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextRefreshPriceListsTime) goto L_1E9F22C;
            t2 = UnityEngine.Time.get_time();
            this.nextRefreshPriceListsTime = (t2 + this.RefreshPriceListInterval);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshPriceListsActiveItems(this); // tail call
            return;
            L_1E9F22C:
            return;
        }

        // RVA: 0x1E9F2DC Offset: 0x1E9F2DC
        protected override void refresh()
        {
            if ((*(0x3B0A69B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9F310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A69B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9F310:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.SelectCargoClassIfNull(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CargoClass;
                goto L_1E9F338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CargoClass;
            L_1E9F338:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9F354;
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.SyncTypeListSelectedItem(this);
            L_1E9F354:
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshCurrentCargoClassDisplay(this); // tail call
            return;
        }

        // RVA: 0x1E9F44C Offset: 0x1E9F44C
        private void SyncTypeListSelectedItem()
        {
            if ((*(0x3B0A69C) & 1) != 0) {
                x19 = this;
                goto L_1E9F4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<SyncTypeListSelectedItem>b__27_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CargoPriceTypeData>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoPriceTypeData, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>.ScrollToSelected()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>.set_FirstSelectedItem()));
            *(0x3B0A69C) = 1;
            L_1E9F4D4:
            if (this.CargoTypeList == 0) {
                x0 = this.CargoTypeList;
                goto L_1E9F5E4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoTypeList);
            if (t1 == 0) goto L_1E9F5D0;
            if (this.CargoTypeList == 0) {
                x0 = this.CargoTypeList;
                goto L_1E9F5E4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoTypeList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E9F5E4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t2 + 0x10);
                x21 = this.CargoClass;
                goto L_1E9F528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t2 + 0x10);
            x21 = this.CargoClass;
            L_1E9F528:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1E9F5D0;
            if (this.CargoTypeList == 0) {
                x0 = t3;
                goto L_1E9F5E4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceTypeData, bool>));
            if (x0 == 0) goto L_1E9F5E4;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<SyncTypeListSelectedItem>b__27_0()));
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(this.CargoTypeList + 0x40), x0);
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.CargoTypeList, t4);
            if (this.CargoTypeList == 0) {
                x0 = this.CargoTypeList;
                goto L_1E9F5E4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ScrollToSelected(this.CargoTypeList); // tail call
            return;
            L_1E9F5D0:
            return;
            L_1E9F5E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F0C8 Offset: 0x1E9F0C8
        private void RefreshCurrentCargoClassDisplay()
        {
            if ((*(0x3B0A69D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9F0FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A69D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9F0FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SelectedCargoClassRoot;
                x21 = this.CargoClass;
                goto L_1E9F114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SelectedCargoClassRoot;
            x21 = this.CargoClass;
            L_1E9F114:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E9F178;
            }
            UnityEngine.GameObject.SetActive(x20, (t1 & 1));
            t2 = UnityEngine.Object.op_Inequality(this.CargoClass, 0);
            if ((t2 & 1) == 0) goto L_1E9F16C;
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshCurrentCargoIcon(this);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshCurrentCargoLabel(this);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.RefreshPriceLists(this); // tail call
            return;
            L_1E9F16C:
            return;
            L_1E9F178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F364 Offset: 0x1E9F364
        private void SelectCargoClassIfNull()
        {
            if ((*(0x3B0A69E) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E9F3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CargoPriceTypeData>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPriceTypeData>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>.get_ActiveItems()));
            *(0x3B0A69E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E9F3C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xF8);
                x21 = this.CargoClass;
                goto L_1E9F3D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xF8);
            x21 = this.CargoClass;
            L_1E9F3D8:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E9F438;
            if (this.CargoTypeList == 0) {
                x0 = t1;
                goto L_1E9F448;
            }
            if (MEM64(this.CargoTypeList + 0x40) == 0) {
                x0 = MEM64(this.CargoTypeList + 0x40);
                goto L_1E9F448;
            }
            if (MEM32(MEM64(this.CargoTypeList + 0x40) + 0x18) < 1) goto L_1E9F438;
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(this.CargoTypeList + 0x40));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E9F448;
            }
            MEM64(x20) = MEM64(t2 + 0x10);
            IL2CPP_WRITE_BARRIER(x20, MEM64(t2 + 0x10)); // tail call
            return;
            L_1E9F438:
            return;
            L_1E9F448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F638 Offset: 0x1E9F638
        private void RefreshCurrentCargoLabel()
        {
            if ((*(0x3B0A69F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E9F664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" Info" /* string literal */);
            *(0x3B0A69F) = 1;
            L_1E9F664:
            if (this.CargoClass == 0) goto L_1E9F6D4;
            if (this.CargoClassLabel == 0) {
                x0 = this.CargoClassLabel;
                goto L_1E9F6D4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.CargoClassLabel) + 0x5E8))(this.CargoClassLabel, MEM64(this.CargoClass + 0x30), MEM64(MEM64(this.CargoClassLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.CargoClass == 0) {
                x0 = this.CargoClass;
                goto L_1E9F6D4;
            }
            t2 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(this.CargoClass);
            t3 = System.String.Concat(t2, " Info" /* string literal */);
            if (this.CargoClassInfoLabel == 0) {
                x0 = t3;
                goto L_1E9F6D4;
            }
            goto MEM64(MEM64(this.CargoClassInfoLabel) + 0x558); // indirect jump / switch
            L_1E9F6D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F5E8 Offset: 0x1E9F5E8
        private void RefreshCurrentCargoIcon()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9F634;
            }
            if (MEM64(t1 + 0x210) == 0) {
                x0 = MEM64(t1 + 0x210);
                goto L_1E9F634;
            }
            t2 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(t1 + 0x210), this.CargoClass);
            if (this.CargoIconImage == 0) {
                x0 = t2;
                goto L_1E9F634;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoIconImage, t2); // tail call
            return;
            L_1E9F634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F6D8 Offset: 0x1E9F6D8
        private void RefreshPriceLists()
        {
            if ((*(0x3B0A6A0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9F718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>.Refresh()));
            *(0x3B0A6A0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9F718:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CargoClass;
                goto L_1E9F72C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CargoClass;
            L_1E9F72C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9F770;
            if (this.BuyersGrid == 0) {
                x0 = this.BuyersGrid;
                goto L_1E9F77C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.BuyersGrid);
            if (this.SellersGrid == 0) {
                x0 = this.SellersGrid;
                goto L_1E9F77C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.SellersGrid); // tail call
            return;
            L_1E9F770:
            return;
            L_1E9F77C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F234 Offset: 0x1E9F234
        private void RefreshPriceListsActiveItems()
        {
            if ((*(0x3B0A6A1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9F274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>.RefreshVisibleItems()));
            *(0x3B0A6A1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9F274:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CargoClass;
                goto L_1E9F288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CargoClass;
            L_1E9F288:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9F2CC;
            if (this.BuyersGrid == 0) {
                x0 = this.BuyersGrid;
                goto L_1E9F2D8;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.BuyersGrid);
            if (this.SellersGrid == 0) {
                x0 = this.SellersGrid;
                goto L_1E9F2D8;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.SellersGrid); // tail call
            return;
            L_1E9F2CC:
            return;
            L_1E9F2D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F17C Offset: 0x1E9F17C
        private void ResetScrollPositions()
        {
            if (this.BuyersGrid == 0) {
                x0 = this.BuyersGrid;
                goto L_1E9F1B8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.BuyersGrid) + 0x208))(this.BuyersGrid, MEM64(MEM64(this.BuyersGrid) + 0x210), x2, x3, x4, x5, x6, x7);
            if (this.SellersGrid == 0) {
                x0 = this.SellersGrid;
                goto L_1E9F1B8;
            }
            goto MEM64(MEM64(this.SellersGrid) + 0x208); // indirect jump / switch
            L_1E9F1B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F780 Offset: 0x1E9F780
        public void .ctor()
        {
            this.RefreshPriceListInterval = 0x40400000;
            this.IncludeEquipment = 1;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E9F798 Offset: 0x1E9F798
        private bool <GetCargoPriceTypeDataItems>b__22_0(CargoClass e)
        {
            if (e == 0) {
                x0 = this;
                x1 = e;
                goto L_1E9F7D4;
            }
            if (MEM8(e + 0x25) == 0) goto L_1E9F7B0;
            x0 = 0;
            goto L_1E9F7CC;
            L_1E9F7B0:
            if (MEM8(e + 0x4A) == 0) goto L_1E9F7C0;
            x0 = 1;
            goto L_1E9F7CC;
            L_1E9F7C0:
            x0 = (MEM8(x0 + 0x120) != 0 ? 1 : 0);
            L_1E9F7CC:
            return x0;
            L_1E9F7D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9F7D8 Offset: 0x1E9F7D8
        private bool <SyncTypeListSelectedItem>b__27_0(CargoPriceTypeData e)
        {
            if ((*(0x3B0A6A2) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_1E9F808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6A2) = 1;
            L_1E9F808:
            if (e == 0) goto L_1E9F844;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(e + 0x10);
                x20 = this.CargoClass;
                goto L_1E9F82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(e + 0x10);
            x20 = this.CargoClass;
            L_1E9F82C:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1E9F844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
