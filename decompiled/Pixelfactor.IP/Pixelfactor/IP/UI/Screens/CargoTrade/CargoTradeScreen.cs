// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTrade
// TypeDefIndex: 816
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTrade
{
    public class CargoTradeScreen : EngineScreen
    {
        // ---- Fields ----
        public Button CargoTradeWarningButton; // 0xB8
        public bool InvalidateWhenUnitsNull; // 0xC0
        public Text TradingShipLabel; // 0xC8
        public Text TitleLabel; // 0xD0
        public Toggle ShowCompatibleAmmoOnlyToggle; // 0xD8
        public AdvancedCargoUsageSlider PlayerCargoUsageSlider; // 0xE0
        public AdvancedCargoUsageSlider DockCargoUsageSlider; // 0xE8
        public CargoTradeScreen.TraderFilterCargoType CargoTypeFilter; // 0xF0
        private Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader> columnHeaders; // 0xF8
        private Unit dockedUnit; // 0x100
        private Unit dockUnit; // 0x108
        public Button FilterModeButton; // 0x110
        public Text FilterModeLabel; // 0x118
        private bool isStale; // 0x120
        public TradeItemListUI ItemList; // 0x128
        public bool ShowAllCargos; // 0x130
        public int SortDirection; // 0x134
        public CargoTradeScreen.SortPriceMode SortMode; // 0x138
        private CargoTrader unitTrader; // 0x140

        // ---- Methods ----

        // RVA: 0x1E9AD74 Offset: 0x1E9AD74
        public Unit get_DockedUnit()
        {
            return this.dockedUnit;
        }

        // RVA: 0x1E9AD7C Offset: 0x1E9AD7C
        public void set_DockedUnit(Unit value)
        {
            if ((*(0x3B0A66B) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E9ADD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A66B) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E9ADD4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.dockedUnit;
                goto L_1E9ADE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.dockedUnit;
            L_1E9ADE8:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_1E9AF18;
            MEM64((this + 0x100)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x100), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x100);
                x22 = MEM64((this + 0x100));
                goto L_1E9AE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x100);
            x22 = MEM64((this + 0x100));
            L_1E9AE24:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
                goto L_1E9AE94;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_1E9AF2C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x22);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            if (x0 == 0) goto L_1E9AF2C;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
            if (t3 == 0) goto L_1E9AF2C;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.remove_CargoAddRemove(t3, x0);
            x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            L_1E9AE94:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1E9AEA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1E9AEA8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E9AF18;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E9AF2C;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x20));
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E9AF2C;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler.ctor(x0, this, MEM64(x24));
            if (t5 == 0) goto L_1E9AF2C;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.add_CargoAddRemove(t5, x0); // tail call
            return;
            L_1E9AF18:
            return;
            L_1E9AF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9AF30 Offset: 0x1E9AF30
        public Unit get_DockUnit()
        {
            return this.dockUnit;
        }

        // RVA: 0x1E9AF38 Offset: 0x1E9AF38
        public void set_DockUnit(Unit value)
        {
            if ((*(0x3B0A66C) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E9AF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A66C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E9AF90:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.dockUnit;
                goto L_1E9AFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.dockUnit;
            L_1E9AFA4:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_1E9B0D4;
            MEM64((this + 0x108)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x108), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x108);
                x22 = MEM64((this + 0x108));
                goto L_1E9AFE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x108);
            x22 = MEM64((this + 0x108));
            L_1E9AFE0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
                goto L_1E9B050;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_1E9B0E8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x22);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            if (x0 == 0) goto L_1E9B0E8;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
            if (t3 == 0) goto L_1E9B0E8;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.remove_CargoAddRemove(t3, x0);
            x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoBayComponent_CargoAddRemove()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            L_1E9B050:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1E9B064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1E9B064:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E9B0D4;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E9B0E8;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x20));
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E9B0E8;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler.ctor(x0, this, MEM64(x24));
            if (t5 == 0) goto L_1E9B0E8;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.add_CargoAddRemove(t5, x0); // tail call
            return;
            L_1E9B0D4:
            return;
            L_1E9B0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9B0EC Offset: 0x1E9B0EC
        public CargoTrader get_UnitTrader()
        {
            return this.unitTrader;
        }

        // RVA: 0x1E9B0F4 Offset: 0x1E9B0F4
        public bool get_IsStale()
        {
            return this.isStale;
        }

        // RVA: 0x1E9B0FC Offset: 0x1E9B0FC
        public void set_IsStale(bool value)
        {
            this.isStale = (value & 1);
            return;
        }

        // RVA: 0x1E9B108 Offset: 0x1E9B108
        public void RegisterColumnHeader(CargoTradeScreen.SortPriceMode sortMode, TradeMenuColumnHeader t)
        {
            if ((*(0x3B0A66D) & 1) != 0) {
                x1 = sortMode;
                x19 = t;
                x2 = t;
                x20 = sortMode;
                x21 = this;
                goto L_1E9B140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader>.set_Item()));
            *(0x3B0A66D) = 1;
            L_1E9B140:
            if (this.columnHeaders == 0) {
                x0 = this.columnHeaders;
                goto L_1E9B16C;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(this.columnHeaders, sortMode, t); // tail call
            return;
            L_1E9B16C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9B170 Offset: 0x1E9B170
        public int GetBuyPrice(CargoClass cargoClass)
        {
            local_c = -1;
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetBuyPrice(this, cargoClass, 1, (sp + 12));
            return ((t1 & 1) != 0 ? -1 : ~0);
        }

        // RVA: 0x1E9B1F4 Offset: 0x1E9B1F4
        public bool GetBuyPrice(CargoClass cargoClass, out int price)
        {
            return Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetBuyPrice(this, cargoClass, 1, price); // tail call
        }

        // RVA: 0x1E9B19C Offset: 0x1E9B19C
        public bool GetBuyPrice(CargoClass cargoClass, int quantity, out int price)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9B1F0;
            }
            Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            return Pixelfactor.IP.UI.CargoTradeHelper.GetBuyPrice(x0, this.dockUnit, cargoClass, quantity, price); // tail call
            L_1E9B1F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9B200 Offset: 0x1E9B200
        public int GetSellPrice(CargoClass cargoClass)
        {
            local_c = -1;
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetSellPrice(this, cargoClass, 1, (sp + 12));
            return ((t1 & 1) != 0 ? -1 : ~0);
        }

        // RVA: 0x1E9B284 Offset: 0x1E9B284
        public bool GetSellPrice(CargoClass cargoClass, out int price)
        {
            return Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetSellPrice(this, cargoClass, 1, price); // tail call
        }

        // RVA: 0x1E9B22C Offset: 0x1E9B22C
        public bool GetSellPrice(CargoClass cargoClass, int quantity, out int price)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9B280;
            }
            Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            return Pixelfactor.IP.UI.CargoTradeHelper.GetSellPrice(x0, this.dockUnit, cargoClass, quantity, price); // tail call
            L_1E9B280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9B290 Offset: 0x1E9B290
        public bool IsCargoClassCompatible(CargoClass cargoClass)
        {
            if ((*(0x3B0A66E) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E9B2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A66E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E9B2CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E9B2DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E9B2DC:
            t1 = UnityEngine.Object.op_Equality(cargoClass, 0);
            if ((t1 & 1) != 0) goto L_1E9B33C;
            if (cargoClass == 0) {
                x0 = t1;
                goto L_1E9B338;
            }
            if (MEM8(cargoClass + 0x48) == 0) goto L_1E9B324;
            if (this.dockedUnit == 0) {
                x0 = t1;
                goto L_1E9B338;
            }
            if (MEM64(this.dockedUnit + 0x88) == 0) {
                x0 = MEM64(this.dockedUnit + 0x88);
                goto L_1E9B338;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.IsCargoClassCompatibleWithAnyComponent(MEM64(this.dockedUnit + 0x88), cargoClass); // tail call
            L_1E9B324:
            return 1;
            L_1E9B338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9B33C:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("cargoClass" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.IsCargoClassCompatible()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E9B388 Offset: 0x1E9B388
        public void SortItems(CargoTradeScreen.SortPriceMode sortMode)
        {
            if (this.SortMode != sortMode) {
                x0 = this;
                x1 = sortMode;
                goto L_1E9B3A4;
            }
            this.SortDirection = (-this.SortDirection);
            goto L_1E9B3A8;
            L_1E9B3A4:
            this.SortMode = sortMode;
            L_1E9B3A8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E9B3B0 Offset: 0x1E9B3B0
        public CargoClass SwitchCargo(CargoClass curCargoClass, int movement)
        {
            if ((*(0x3B0A66F) & 1) != 0) {
                x0 = this;
                x1 = curCargoClass;
                x19 = this;
                x2 = movement;
                x20 = movement;
                x21 = curCargoClass;
                goto L_1E9B40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>.get_ActiveItems()));
            *(0x3B0A66F) = 1;
            L_1E9B40C:
            if (this.ItemList == 0) goto L_1E9B4A8;
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                goto L_1E9B4A8;
            }
            t1 = System.Collections.Generic.List<object>.IndexOf(MEM64(this.ItemList + 0x40), curCargoClass);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_1E9B4A8;
            }
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = t1;
                goto L_1E9B4A8;
            }
            t2 = Pixelfactor.Maths.WrapValue((t1 + movement), 0, MEM32(MEM64(this.ItemList + 0x40) + 0x18));
            if (((t2 >> 31) & 1) != 0) goto L_1E9B494;
            if (this.ItemList == 0) {
                x0 = t2;
                goto L_1E9B4A8;
            }
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                x1 = t2;
                goto L_1E9B4A8;
            }
            if (t2 >= MEM32(MEM64(this.ItemList + 0x40) + 0x18)) goto L_1E9B494;
            return System.Collections.Generic.List<object>.get_Item(MEM64(this.ItemList + 0x40), t2); // tail call
            L_1E9B494:
            return 0;
            L_1E9B4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9B4AC Offset: 0x1E9B4AC
        protected override void awake()
        {
            if ((*(0x3B0A670) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9B52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoTradeWarningButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.ChangeFilterMode()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.ShowCompatibleAmmoOnlyToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A670) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9B52C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.FilterModeButton;
                goto L_1E9B540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.FilterModeButton;
            L_1E9B540:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_1E9B5A4;
            }
            if (this.FilterModeButton == 0) {
                x0 = t1;
                goto L_1E9B664;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9B664;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.ChangeFilterMode()));
            if (MEM64(this.FilterModeButton + 0xF8) == 0) goto L_1E9B664;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FilterModeButton + 0xF8), x0);
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_1E9B5A4:
            if (this.ShowCompatibleAmmoOnlyToggle == 0) goto L_1E9B664;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E9B664;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.ShowCompatibleAmmoOnlyToggleValueChanged()));
            if (MEM64(this.ShowCompatibleAmmoOnlyToggle + 0x110) == 0) goto L_1E9B664;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowCompatibleAmmoOnlyToggle + 0x110), x0);
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.RefreshFilterModeLabel(this);
            if (this.CargoTradeWarningButton == 0) goto L_1E9B664;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E9B664;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.CargoTradeWarningButtonClick()));
            if (MEM64(this.CargoTradeWarningButton + 0xF8) == 0) goto L_1E9B664;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoTradeWarningButton + 0xF8), x0);
            Pixelfactor.IP.UI.EngineScreen.awake(this); // tail call
            return;
            L_1E9B664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9B704 Offset: 0x1E9B704
        protected override void start()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
        }

        // RVA: 0x1E9B854 Offset: 0x1E9B854
        protected override void update()
        {
            if ((*(0x3B0A671) & 1) != 0) {
                x19 = this;
                goto L_1E9B898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>.Tick()));
            IL2CPP_RUNTIME_CLASS_INIT("Lost contact with target" /* string literal */);
            *(0x3B0A671) = 1;
            L_1E9B898:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.IsInvalid(this);
            if ((t1 & 1) == 0) goto L_1E9B938;
            if (this.InvalidateWhenUnitsNull == 0) goto L_1E9B9F0;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E9B8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E9B8D8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E9B9FC;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E9B9FC;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Lost contact with target" /* string literal */, 0, 0);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E9B9FC;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(t2, 0); // tail call
            return;
            L_1E9B938:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E9B9FC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Tick(this.ItemList);
            if (this.isStale == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9B970;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            this.isStale = 0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9B970:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.dockUnit;
                goto L_1E9B984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.dockUnit;
            L_1E9B984:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E9B9F0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.dockedUnit;
                goto L_1E9B9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.dockedUnit;
            L_1E9B9AC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E9B9F0;
            if (this.DockCargoUsageSlider == 0) {
                x0 = this.DockCargoUsageSlider;
                goto L_1E9B9FC;
            }
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnitAndRefresh(this.DockCargoUsageSlider, this.dockUnit);
            if (this.PlayerCargoUsageSlider == 0) {
                x0 = this.PlayerCargoUsageSlider;
                goto L_1E9B9FC;
            }
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnitAndRefresh(this.PlayerCargoUsageSlider, this.dockedUnit); // tail call
            return;
            L_1E9B9F0:
            return;
            L_1E9B9FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9BA00 Offset: 0x1E9BA00
        private bool IsInvalid()
        {
            if ((*(0x3B0A672) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9BA40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A672) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9BA40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.dockUnit;
                goto L_1E9BA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.dockUnit;
            L_1E9BA54:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1E9BA90;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.dockedUnit;
                goto L_1E9BA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.dockedUnit;
            L_1E9BA7C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9BAA0;
            L_1E9BA90:
            return 1;
            L_1E9BAA0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.dockedUnit;
                goto L_1E9BABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.dockedUnit;
            L_1E9BABC:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.dockUnit;
                x20 = t3;
                goto L_1E9BAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.dockUnit;
            x20 = t3;
            L_1E9BAE4:
            return UnityEngine.Object.op_Inequality(x20, x19); // tail call
        }

        // RVA: 0x1E9BAFC Offset: 0x1E9BAFC
        protected override void refresh()
        {
            if ((*(0x3B0A673) & 1) != 0) {
                x19 = this;
                goto L_1E9BB40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>.Refresh()));
            *(0x3B0A673) = 1;
            L_1E9BB40:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.RefreshTitleLabel(this);
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.RefreshTradingShipLabel(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) goto L_1E9BC2C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.dockUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9BB88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.dockUnit;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9BB88:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9BC2C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.dockedUnit;
                goto L_1E9BBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.dockedUnit;
            L_1E9BBB0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E9BC2C;
            if (this.dockUnit == 0) {
                x0 = this.dockUnit;
                goto L_1E9BC64;
            }
            t4 = UnityEngine.Component.GetComponent<object>(this.dockUnit);
            this.unitTrader = t4;
            IL2CPP_WRITE_BARRIER((this + 0x140), t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unitTrader;
                goto L_1E9BC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unitTrader;
            L_1E9BC00:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1E9BC2C;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E9BC64;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList);
            L_1E9BC2C:
            if (this.CargoTradeWarningButton == 0) {
                x0 = this.CargoTradeWarningButton;
                goto L_1E9BC64;
            }
            t6 = UnityEngine.Component.get_gameObject(this.CargoTradeWarningButton);
            t7 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.ShouldShowLowCreditsWarning(this);
            if (t6 == 0) {
                x0 = t7;
                goto L_1E9BC64;
            }
            UnityEngine.GameObject.SetActive(t6, (t7 & 1)); // tail call
            return;
            L_1E9BC64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9BC98 Offset: 0x1E9BC98
        private void RefreshTradingShipLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetTradingShipLabelText(this);
            if (this.TradingShipLabel == 0) {
                x0 = t1;
                goto L_1E9BCC4;
            }
            goto MEM64(MEM64(this.TradingShipLabel) + 0x5E8); // indirect jump / switch
            L_1E9BCC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9BDFC Offset: 0x1E9BDFC
        private string GetTradingShipLabelText()
        {
            if ((*(0x3B0A674) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9BE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Ship Cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"{0}\" Cargo" /* string literal */);
            *(0x3B0A674) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9BE48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.dockedUnit;
                goto L_1E9BE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.dockedUnit;
            L_1E9BE5C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9BEA0;
            if (this.dockedUnit == 0) {
                x0 = t1;
                goto L_1E9BEB8;
            }
            if (MEM64(this.dockedUnit + 0x88) == 0) {
                x0 = t1;
                goto L_1E9BEB8;
            }
            return System.String.Format("\"{0}\" Cargo" /* string literal */, MEM64(MEM64(this.dockedUnit + 0x88) + 0x168)); // tail call
            L_1E9BEA0:
            return "Ship Cargo" /* string literal */;
            L_1E9BEB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9BC68 Offset: 0x1E9BC68
        private void RefreshTitleLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetTitleLabelText(this);
            if (this.TitleLabel == 0) {
                x0 = t1;
                goto L_1E9BC94;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x5E8); // indirect jump / switch
            L_1E9BC94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9BEBC Offset: 0x1E9BEBC
        private string GetTitleLabelText()
        {
            if ((*(0x3B0A675) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9BF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Cargo Trade with {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo Trade" /* string literal */);
            *(0x3B0A675) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9BF14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.dockUnit;
                goto L_1E9BF28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.dockUnit;
            L_1E9BF28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9BF88;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x19 = this.dockUnit;
                x20 = &slot("Cargo Trade with {0}" /* string literal */);
                goto L_1E9BF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x19 = this.dockUnit;
            x20 = &slot("Cargo Trade with {0}" /* string literal */);
            L_1E9BF60:
            t2 = Pixelfactor.IP.UnitNamer.GetNameAndFactionLongNameInParenthesisForPlayer(x19);
            return System.String.Format(MEM64(x20), t2); // tail call
            L_1E9BF88:
            return "Cargo Trade" /* string literal */;
        }

        // RVA: 0x1E9BFA0 Offset: 0x1E9BFA0
        protected override void onDestroy()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDestroy(this);
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.set_DockedUnit(this, 0);
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.set_DockUnit(this, 0); // tail call
            return;
        }

        // RVA: 0x1E9B668 Offset: 0x1E9B668
        private void RefreshFilterModeLabel()
        {
            if ((*(0x3B0A676) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9B69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A676) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9B69C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.FilterModeLabel;
                goto L_1E9B6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.FilterModeLabel;
            L_1E9B6B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9B6F4;
            t2 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetFilterModeLabel(this);
            if (this.FilterModeLabel == 0) {
                x0 = t2;
                goto L_1E9B700;
            }
            goto MEM64(MEM64(this.FilterModeLabel) + 0x5E8); // indirect jump / switch
            L_1E9B6F4:
            return;
            L_1E9B700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9BFCC Offset: 0x1E9BFCC
        private string GetFilterModeLabel()
        {
            if ((*(0x3B0A677) & 1) != 0) {
                x19 = this;
                x20 = &slot(typevar(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.TraderFilterCargoType));
                x21 = &slot(typeof(System.Type));
                goto L_1E9C040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.TraderFilterCargoType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.TraderFilterCargoType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Showing " /* string literal */);
            *(0x3B0A677) = 1;
            x20 = &slot(typevar(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.TraderFilterCargoType));
            x21 = &slot(typeof(System.Type));
            L_1E9C040:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x20);
                x22 = &slot(typeof(System.Enum));
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.TraderFilterCargoType));
                goto L_1E9C064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x20);
            x22 = &slot(typeof(System.Enum));
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.TraderFilterCargoType));
            L_1E9C064:
            t1 = System.Type.GetTypeFromHandle(x20);
            local_c = this.CargoTypeFilter;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = x0;
                x20 = t1;
                x21 = &slot("Showing " /* string literal */);
                goto L_1E9C0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = x0;
            x20 = t1;
            x21 = &slot("Showing " /* string literal */);
            L_1E9C0A8:
            t2 = System.Enum.GetName(x20, x19);
            t3 = System.String.Concat(MEM64(x21), t2);
            return t3;
        }

        // RVA: 0x1E9B720 Offset: 0x1E9B720
        private void PositionFilterGraphic()
        {
            if ((*(0x3B0A678) & 1) != 0) {
                x19 = this;
                goto L_1E9B780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.SortPriceMode));
            IL2CPP_RUNTIME_CLASS_INIT("Could not find column header: " /* string literal */);
            *(0x3B0A678) = 1;
            L_1E9B780:
            if (this.columnHeaders == 0) {
                x0 = this.columnHeaders;
                goto L_1E9B850;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.ContainsKey(this.columnHeaders, this.SortMode);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E9B7D0;
            }
            if (this.columnHeaders == 0) {
                x0 = this.columnHeaders;
                goto L_1E9B850;
            }
            t2 = System.Collections.Generic.Dictionary<Int32Enum, object>.get_Item(this.columnHeaders, this.SortMode);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E9B850;
            }
            Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuColumnHeader.PositionFilterGraphic(t2); // tail call
            return;
            L_1E9B7D0:
            local_8 = typeof(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.SortPriceMode);
            local_10 = -1;
            local_18 = this.SortMode;
            t3 = System.Enum.ToString((sp + 8));
            t4 = System.String.Concat("Could not find column header: " /* string literal */, t3);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t4;
                goto L_1E9B834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t4;
            L_1E9B834:
            UnityEngine.Debug.LogWarning(x19);
            return;
            L_1E9B850:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C31C Offset: 0x1E9C31C
        private void ChangeFilterMode()
        {
            t1 = Pixelfactor.Maths.WrapValue((this.CargoTypeFilter + 1), 0, 3);
            this.CargoTypeFilter = t1;
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.RefreshFilterModeLabel(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E9C370;
            }
            goto MEM64(MEM64(this.ItemList) + 0x208); // indirect jump / switch
            L_1E9C370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C374 Offset: 0x1E9C374
        private void ShowCompatibleAmmoOnlyToggleValueChanged(bool value)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E9C3A0;
            }
            goto MEM64(MEM64(this.ItemList) + 0x208); // indirect jump / switch
            L_1E9C3A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C3A4 Offset: 0x1E9C3A4
        private void CargoBayComponent_CargoAddRemove(CargoBayComponent cargoBay, CargoClass cargoClass, int quantityChange)
        {
            this.isStale = 1;
            return;
        }

        // RVA: 0x1E9BCC8 Offset: 0x1E9BCC8
        private bool ShouldShowLowCreditsWarning()
        {
            if ((*(0x3B0A679) & 1) != 0) {
                x19 = this;
                goto L_1E9BD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A679) = 1;
            L_1E9BD04:
            if (this.unitTrader == 0) {
                x0 = this.unitTrader;
                goto L_1E9BDF8;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(this.unitTrader);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9BDF8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0xA8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E9BD38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(t1 + 0xA8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E9BD38:
            if (*(0x3B067FB) != 0) goto L_1E9BD58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9BD58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E9BD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E9BD6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E9BDF8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                goto L_1E9BDA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            L_1E9BDA0:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1E9BDE4;
            if (this.unitTrader == 0) {
                x0 = this.unitTrader;
                goto L_1E9BDF8;
            }
            t4 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(this.unitTrader);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E9BDF8;
            }
            if (MEM64(t4 + 0xA8) == 0) {
                x0 = t4;
                goto L_1E9BDF8;
            }
            x0 = (MEM32(MEM64(t4 + 0xA8) + 0x160) < 0x1388 ? 1 : 0);
            goto L_1E9BDE8;
            L_1E9BDE4:
            x0 = 0;
            L_1E9BDE8:
            return x0;
            L_1E9BDF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C3B0 Offset: 0x1E9C3B0
        private void CargoTradeWarningButtonClick()
        {
            if ((*(0x3B0A67A) & 1) != 0) goto L_1E9C3E0;
            IL2CPP_RUNTIME_CLASS_INIT("The trader is currently low on credits - it may not be possible to sell to the trader at this time" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Low trader credits" /* string literal */);
            *(0x3B0A67A) = 1;
            L_1E9C3E0:
            if (*(0x3B067FC) != 0) goto L_1E9C400;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E9C400:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1E9C44C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "The trader is currently low on credits - it may not be possible to sell to the trader at this time" /* string literal */, 1, 0, 1, "Low trader credits" /* string literal */, 0x202); // tail call
            return;
            L_1E9C44C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C450 Offset: 0x1E9C450
        public void .ctor()
        {
            if ((*(0x3B0A67B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader>));
                goto L_1E9C490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader>));
            *(0x3B0A67B) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<CargoTradeScreen.SortPriceMode, TradeMenuColumnHeader>));
            L_1E9C490:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E9C4F0;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.columnHeaders = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF8), x0);
            this.isStale = 1;
            this.ShowAllCargos = 1;
            MEM64((this + 0x134)) = *(0x2B421C0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1E9C4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
