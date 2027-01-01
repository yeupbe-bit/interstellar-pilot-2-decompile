// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 359
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class ShipBuyScreen : EngineScreen
    {
        // ---- Fields ----
        public Toggle CreateFleetToggle; // 0xB8
        public Slider QuantitySlider; // 0xC0
        public TextMeshProUGUI TotalCostText; // 0xC8
        public Image ShipImage; // 0xD0
        public Toggle DockShipsToggle; // 0xD8
        public Text DockShipsLabel; // 0xE0
        public Button BuyButton; // 0xE8
        public Button BuyAndEnterShipButton; // 0xF0
        private ShipTraderItemWrapper currentItem; // 0xF8
        public Text ShipDealerText; // 0x100
        public Button ShowInfoButton; // 0x108
        private Nullable<bool> wasAffordable; // 0x110
        private Unit <ShipTraderUnit>k__BackingField; // 0x118
        private ShipBuyScreen.OnShipBoughtHandler OnShipBought; // 0x120
        public Button CustomizeButton; // 0x128

        // ---- Methods ----

        // RVA: 0x2172E2C Offset: 0x2172E2C
        public Unit get_ShipTraderUnit()
        {
            return this.<ShipTraderUnit>k__BackingField;
        }

        // RVA: 0x2172E34 Offset: 0x2172E34
        public void set_ShipTraderUnit(Unit value)
        {
            this.<ShipTraderUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x118), value); // tail call
            return;
        }

        // RVA: 0x2172E44 Offset: 0x2172E44
        public void add_OnShipBought(ShipBuyScreen.OnShipBoughtHandler value)
        {
            if ((*(0x3B0C0D0) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2172E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnShipBoughtHandler));
            *(0x3B0C0D0) = 1;
            L_2172E78:
            x20 = (this + 0x120);
            x21 = this.OnShipBought;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnShipBoughtHandler));
            L_2172E88:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2172EB0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2172EDC;
            }
            x8 = t1;
            L_2172EB0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2172E88;
            }
            return;
            L_2172EDC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2172EE4 Offset: 0x2172EE4
        public void remove_OnShipBought(ShipBuyScreen.OnShipBoughtHandler value)
        {
            if ((*(0x3B0C0D1) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2172F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnShipBoughtHandler));
            *(0x3B0C0D1) = 1;
            L_2172F18:
            x20 = (this + 0x120);
            x21 = this.OnShipBought;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnShipBoughtHandler));
            L_2172F28:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2172F50;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2172F7C;
            }
            x8 = t1;
            L_2172F50:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2172F28;
            }
            return;
            L_2172F7C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2172F84 Offset: 0x2172F84
        public UnitShipTrader get_ShipTrader()
        {
            if ((*(0x3B0C0D2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2172FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0D2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2172FB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<ShipTraderUnit>k__BackingField;
                goto L_2172FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<ShipTraderUnit>k__BackingField;
            L_2172FCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2172FF8;
            if (this.<ShipTraderUnit>k__BackingField == 0) {
                x0 = this.<ShipTraderUnit>k__BackingField;
                goto L_2173008;
            }
            return Pixelfactor.IP.Engine.Unit.get_ShipTrader(this.<ShipTraderUnit>k__BackingField); // tail call
            L_2172FF8:
            return 0;
            L_2173008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217300C Offset: 0x217300C
        public ShipTraderItemWrapper get_CurrentItem()
        {
            return this.currentItem;
        }

        // RVA: 0x2173014 Offset: 0x2173014
        public void set_CurrentItem(ShipTraderItemWrapper value)
        {
            this.currentItem = value;
            IL2CPP_WRITE_BARRIER((this + 0xF8), value); // tail call
            return;
        }

        // RVA: 0x217301C Offset: 0x217301C
        public static int GetItemSaleCostPerUnit(EngineASX engine, Unit unitForSale, Faction sellerFaction, Faction buyerFaction)
        {
            if (unitForSale == 0) {
                x0 = engine;
                x1 = unitForSale;
                x2 = sellerFaction;
                x3 = buyerFaction;
                goto L_2173038;
            }
            if (MEM64(unitForSale + 0xE0) == 0) goto L_2173038;
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(engine, MEM32(MEM64(unitForSale + 0xE0) + 0xC0), sellerFaction, buyerFaction); // tail call
            L_2173038:
            IL2CPP_THROW_NULL_REFERENCE(engine);
        }

        // RVA: 0x217303C Offset: 0x217303C
        public static int GetItemSaleCostPerUnit(EngineASX engine, int saleCost, Faction sellerFaction, Faction buyerFaction)
        {
            if ((*(0x3B0C0D3) & 1) != 0) {
                x1 = saleCost;
                x19 = engine;
                x2 = sellerFaction;
                x20 = saleCost;
                x21 = buyerFaction;
                x22 = sellerFaction;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = buyerFaction;
                goto L_2173084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0D3) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2173084:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2173094;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2173094:
            t1 = UnityEngine.Object.op_Inequality(sellerFaction, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21730F0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21730B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21730B8:
            t2 = UnityEngine.Object.op_Inequality(buyerFaction, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21730F0;
            }
            if (sellerFaction == 0) {
                x0 = t2;
                goto L_217311C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(sellerFaction, -1, buyerFaction, 0, x4);
            x0 = t3;
            x20 = t3;
            L_21730F0:
            if (engine == 0) goto L_217311C;
            if (MEM64(engine + 0x440) == 0) goto L_217311C;
            return Pixelfactor.Maths.RoundUpToInt(MEM32(MEM64(engine + 0x440) + 0x28), 0); // tail call
            L_217311C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173120 Offset: 0x2173120
        public static string GetUnitClassification(Unit unit)
        {
            if ((*(0x3B0C0D4) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_21731B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Wormhole" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Asteroid" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Freighter" /* string literal */);
            *(0x3B0C0D4) = 1;
            L_21731B8:
            if (unit == 0) goto L_21732EC;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 4) goto L_21731F8;
            if (t1 == 0x10) goto L_21731EC;
            if (t1 != 8) goto L_2173204;
            x8 = &slot("Wormhole" /* string literal */);
            goto L_2173250;
            L_21731EC:
            x8 = &slot("Asteroid" /* string literal */);
            goto L_2173250;
            L_21731F8:
            x8 = &slot("Cargo" /* string literal */);
            goto L_2173250;
            L_2173204:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_217321C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_217321C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t2 & 1) == 0) goto L_2173248;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t2;
                goto L_21732EC;
            }
            if (MEM8(MEM64(unit + 0xE0) + 0xA6) == 0) goto L_2173260;
            x8 = &slot("Freighter" /* string literal */);
            goto L_2173250;
            L_2173248:
            x8 = &slot("-" /* string literal */);
            L_2173250:
            x0 = MEM64(x8);
            L_2173254:
            return x0;
            L_2173260:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = typevar(Pixelfactor.IP.ShipHullType);
                goto L_2173284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = typevar(Pixelfactor.IP.ShipHullType);
            L_2173284:
            t3 = System.Type.GetTypeFromHandle(x20);
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t3;
                goto L_21732EC;
            }
            local_c = MEM32(MEM64(unit + 0xE0) + 0x9C);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.ShipHullType));
            if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
                x19 = t3;
                x20 = x0;
                goto L_21732D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
            x19 = t3;
            x20 = x0;
            L_21732D8:
            t4 = System.Enum.GetName(x19, x20);
            x0 = t4;
            goto L_2173254;
            L_21732EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21732F0 Offset: 0x21732F0
        public void ShowShipInfo()
        {
            if (this.currentItem == 0) goto L_2173364;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_2173324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2173324:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2173370;
            if (this.currentItem == 0) goto L_2173370;
            if (MEM64(this.currentItem + 0x28) == 0) goto L_2173370;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(MEM64(this.currentItem + 0x28) + 0xC8)); // tail call
            return;
            L_2173364:
            return;
            L_2173370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173374 Offset: 0x2173374
        protected override void awake()
        {
            if ((*(0x3B0C0D5) & 1) != 0) {
                x19 = this;
                goto L_21733F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.CustomizeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.ShowShipInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuyAndEnter()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuyWithoutEnter()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<awake>b__30_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0C0D5) = 1;
            L_21733F8:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.BuyButton == 0) goto L_21735EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21735EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuyWithoutEnter()));
            if (MEM64(this.BuyButton + 0xF8) == 0) goto L_21735EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyButton + 0xF8), x0);
            if (this.BuyAndEnterShipButton == 0) goto L_21735EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21735EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuyAndEnter()));
            if (MEM64(this.BuyAndEnterShipButton + 0xF8) == 0) goto L_21735EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyAndEnterShipButton + 0xF8), x0);
            if (this.ShowInfoButton == 0) goto L_21735EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21735EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.ShowShipInfo()));
            if (MEM64(this.ShowInfoButton + 0xF8) == 0) goto L_21735EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShowInfoButton + 0xF8), x0);
            if (this.DockShipsToggle == 0) {
                x0 = this.DockShipsToggle;
                goto L_21735EC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.DockShipsToggle);
            if (t1 == 0) {
                x0 = t1;
                goto L_21735EC;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            if (this.DockShipsToggle == 0) {
                x0 = this.DockShipsToggle;
                goto L_21735EC;
            }
            UnityEngine.UI.Toggle.set_isOn(this.DockShipsToggle, 1);
            if (this.BuyButton == 0) {
                x0 = this.BuyButton;
                goto L_21735EC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.BuyButton, 0);
            if (this.BuyAndEnterShipButton == 0) {
                x0 = this.BuyAndEnterShipButton;
                goto L_21735EC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.BuyAndEnterShipButton, 0);
            if (this.QuantitySlider == 0) goto L_21735EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21735EC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<awake>b__30_0()));
            if (MEM64(this.QuantitySlider + 0x120) == 0) goto L_21735EC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.QuantitySlider + 0x120), x0);
            if (this.CustomizeButton == 0) goto L_21735EC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21735EC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.CustomizeButtonClick()));
            if (MEM64(this.CustomizeButton + 0xF8) == 0) goto L_21735EC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CustomizeButton + 0xF8), x0); // tail call
            return;
            L_21735EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21735F0 Offset: 0x21735F0
        protected override void update()
        {
            if ((*(0x3B0C0D6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_217363C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C0D6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_217363C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<ShipTraderUnit>k__BackingField;
                goto L_2173650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<ShipTraderUnit>k__BackingField;
            L_2173650:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_21738E0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BuyButton;
                goto L_2173678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BuyButton;
            L_2173678:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21736C0;
            if (this.currentItem == 0) {
                x0 = t2;
                x20 = this.BuyButton;
                goto L_21736AC;
            }
            t3 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.CanAffordPurchase(this);
            if (this.BuyButton != 0) {
                x1 = (t3 & 1);
                x20 = this.BuyButton;
                goto L_21736B4;
            }
            x0 = t3;
            x1 = (t3 & 1);
            goto L_2173918;
            L_21736AC:
            if (x20 == 0) {
                x1 = 0;
                goto L_2173918;
            }
            x1 = 0;
            L_21736B4:
            UnityEngine.UI.Selectable.set_interactable(x20, x1);
            L_21736C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BuyAndEnterShipButton;
                goto L_21736D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BuyAndEnterShipButton;
            L_21736D4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2173798;
            if (this.currentItem == 0) {
                x20 = this.BuyAndEnterShipButton;
                goto L_2173780;
            }
            t5 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            if (t5 != 1) {
                x20 = this.BuyAndEnterShipButton;
                goto L_2173780;
            }
            if (this.currentItem == 0) {
                x0 = t5;
                goto L_2173918;
            }
            if (MEM64(this.currentItem + 0x28) == 0) {
                x0 = t5;
                goto L_2173918;
            }
            if (MEM8(MEM64(this.currentItem + 0x28) + 0xA7) == 0) {
                x20 = this.BuyAndEnterShipButton;
                goto L_2173780;
            }
            t6 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.CanAffordPurchase(this);
            if ((t6 & 1) == 0) {
                x20 = this.BuyAndEnterShipButton;
                goto L_2173780;
            }
            if (this.<ShipTraderUnit>k__BackingField == 0) {
                x0 = this.<ShipTraderUnit>k__BackingField;
                goto L_2173918;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.<ShipTraderUnit>k__BackingField) + 0x1B8))(this.<ShipTraderUnit>k__BackingField, MEM64(MEM64(this.<ShipTraderUnit>k__BackingField) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = this.BuyAndEnterShipButton;
                x21 = MEM64(this.<ShipTraderUnit>k__BackingField + 0x20);
                goto L_2173760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.BuyAndEnterShipButton;
            x21 = MEM64(this.<ShipTraderUnit>k__BackingField + 0x20);
            L_2173760:
            t8 = Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitAtPosition(x21, 0);
            if (x20 != 0) {
                x0 = t8;
                goto L_2173788;
            }
            x0 = t8;
            goto L_2173918;
            L_2173780:
            if (x20 == 0) {
                x0 = 0;
                goto L_2173918;
            }
            x0 = 0;
            L_2173788:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1));
            L_2173798:
            if (this.currentItem == 0) goto L_21738E0;
            t9 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.CanAffordPurchase(this);
            t10 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t10 == 0) {
                x0 = t10;
                goto L_2173918;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t10);
            if (t11 == 0) {
                x0 = t11;
                goto L_2173918;
            }
            if ((t9 & 1) == 0) {
                x0 = t11;
                x20 = this.TotalCostText;
                goto L_21737E8;
            }
            if (this.TotalCostText != 0) {
                x10 = (t11 + 0x324);
                x11 = (t11 + 0x328);
                x20 = this.TotalCostText;
                x8 = (t11 + 0x31c);
                x9 = (t11 + 0x320);
                goto L_21737FC;
            }
            x0 = t11;
            goto L_2173918;
            L_21737E8:
            if (x20 == 0) goto L_2173918;
            x10 = (x0 + 0x540);
            x11 = (x0 + 0x544);
            x8 = (x0 + 0x538);
            x9 = (x0 + 0x53c);
            L_21737FC:
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.currentItem == 0) {
                x0 = t12;
                goto L_2173918;
            }
            t13 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.UnitAbleToDockUnit(this, this.<ShipTraderUnit>k__BackingField, x2);
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.RefreshTextWhenaffordableChanges(this);
            if ((t13 & 1) == 0) {
                x20 = this.DockShipsToggle;
                goto L_2173878;
            }
            if (this.currentItem == 0) goto L_2173918;
            t14 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            t15 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.CurrentUnitCanDockUnit(t14, this.<ShipTraderUnit>k__BackingField, MEM64(this.currentItem + 0x28), t14);
            if (this.DockShipsToggle != 0) {
                x0 = t15;
                x20 = this.DockShipsToggle;
                goto L_2173880;
            }
            x0 = t15;
            goto L_2173918;
            L_2173878:
            if (x20 == 0) {
                x0 = 0;
                goto L_2173918;
            }
            x0 = 0;
            L_2173880:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1));
            if (this.DockShipsToggle == 0) {
                x0 = this.DockShipsToggle;
                goto L_2173918;
            }
            if (MEM8(this.DockShipsToggle + 0xD0) != 0) goto L_21738AC;
            UnityEngine.UI.Toggle.set_isOn(this.DockShipsToggle, 0);
            L_21738AC:
            t16 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            if (this.CreateFleetToggle == 0) {
                x0 = t16;
                goto L_2173918;
            }
            UnityEngine.UI.Selectable.set_interactable(this.CreateFleetToggle, (t16 > 1 ? 1 : 0));
            if (this.CreateFleetToggle == 0) {
                x0 = this.CreateFleetToggle;
                goto L_2173918;
            }
            if (MEM8(this.CreateFleetToggle + 0xD0) == 0) goto L_21738F8;
            L_21738E0:
            return;
            L_21738F8:
            UnityEngine.UI.Toggle.set_isOn(this.CreateFleetToggle, 0); // tail call
            return;
            L_2173918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173978 Offset: 0x2173978
        public int get_BuyQuantity()
        {
            if (this.QuantitySlider == 0) {
                x0 = this.QuantitySlider;
                goto L_21739B4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.QuantitySlider) + 0x418))(this.QuantitySlider, MEM64(MEM64(this.QuantitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            return (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            L_21739B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173A88 Offset: 0x2173A88
        private void RefreshTextWhenaffordableChanges()
        {
            if ((*(0x3B0C0D7) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                goto L_2173AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            *(0x3B0C0D7) = 1;
            x20 = 0x3b0c000;
            L_2173AD0:
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.CanAffordSinglePurchase(this);
            if (this.wasAffordable == 0) {
                x20 = (this + 0x110);
                x21 = t1;
                x22 = &slot(methodof(System.Nullable<bool>..ctor()));
                goto L_2173B0C;
            }
            t2 = System.Nullable<bool>.get_Value((this + 0x110));
            if (((t1 ^ t2) & 1) == 0) {
                x0 = t2;
                x20 = (this + 0x110);
                x21 = t1;
                x22 = &slot(methodof(System.Nullable<bool>..ctor()));
                goto L_2173B14;
            }
            x20 = (this + 0x110);
            x21 = t1;
            x22 = &slot(methodof(System.Nullable<bool>..ctor()));
            L_2173B0C:
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.RefreshShipDealerText(this);
            L_2173B14:
            local_c = 0;
            System.Nullable<bool>.ctor((sp + 12), (x21 & 1));
            MEM16(x20) = 0;
            return;
        }

        // RVA: 0x21739B8 Offset: 0x21739B8
        private bool UnitAbleToDockUnit(Unit currentUnit, UnitClass buyUnitClass)
        {
            if ((*(0x3B0C0D8) & 1) != 0) {
                x1 = currentUnit;
                x19 = currentUnit;
                x2 = buyUnitClass;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2173A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C0D8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2173A00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2173A10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2173A10:
            t1 = UnityEngine.Object.op_Inequality(currentUnit, 0);
            if ((t1 & 1) == 0) goto L_2173A70;
            if (currentUnit == 0) {
                x0 = t1;
                goto L_2173A84;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(currentUnit);
            if ((t2 & 1) == 0) goto L_2173A70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.<ShipTraderUnit>k__BackingField;
                goto L_2173A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.<ShipTraderUnit>k__BackingField;
            L_2173A54:
            return Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAs(currentUnit, x20); // tail call
            L_2173A70:
            return 0;
            L_2173A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173B40 Offset: 0x2173B40
        private bool CurrentUnitCanDockUnit(Unit currentUnit, UnitClass buyUnitClass, int quantity)
        {
            if ((*(0x3B0C0D9) & 1) != 0) {
                x1 = currentUnit;
                x19 = quantity;
                x2 = buyUnitClass;
                x20 = buyUnitClass;
                x21 = currentUnit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = quantity;
                goto L_2173B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C0D9) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2173B98:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2173BA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2173BA8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(currentUnit);
            if (buyUnitClass == 0) {
                x0 = t1;
                goto L_2173C30;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2173C30;
            }
            t2 = Pixelfactor.IP.Engine.UnitHangar.GetBestUnoccupiedBay(t1, MEM32(buyUnitClass + 0x9C));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = t1;
                goto L_2173BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = t1;
            L_2173BF0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2173C1C;
            if (MEM64(x21 + 0x28) == 0) {
                x0 = t3;
                goto L_2173C30;
            }
            x0 = (MEM32(MEM64(x21 + 0x28) + 0x18) >= quantity ? 1 : 0);
            goto L_2173C20;
            L_2173C1C:
            x0 = 0;
            L_2173C20:
            return x0;
            L_2173C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173CB0 Offset: 0x2173CB0
        protected override void refresh()
        {
        }

        // RVA: 0x2173D78 Offset: 0x2173D78
        private bool AbleToDockNewShip()
        {
            if (this.currentItem == 0) {
                x0 = this;
                goto L_2173DAC;
            }
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.CurrentUnitCanDockUnit(t1, this.<ShipTraderUnit>k__BackingField, MEM64(this.currentItem + 0x28), t1); // tail call
            L_2173DAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173DB0 Offset: 0x2173DB0
        private bool TryBuy(bool enterShip)
        {
            if (this.DockShipsToggle == 0) {
                x0 = this;
                x1 = enterShip;
                goto L_2173E40;
            }
            if (MEM8(this.DockShipsToggle + 0x118) == 0) {
                x19 = this;
                x20 = enterShip;
                goto L_2173E00;
            }
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.AbleToDockNewShip(this);
            if ((t1 & 1) == 0) goto L_2173E24;
            if (this.DockShipsToggle == 0) {
                x0 = t1;
                goto L_2173E40;
            }
            if (this.CreateFleetToggle == 0) {
                x0 = t1;
                goto L_2173E40;
            }
            goto L_2173E18;
            L_2173E00:
            if (this.CreateFleetToggle == 0) goto L_2173E40;
            L_2173E18:
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuyInternal(this, (enterShip & 1), 0, MEM8(this.CreateFleetToggle + 0x118)); // tail call
            L_2173E24:
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.ShowNoFreeHangarsMessagePrompt(this, (enterShip & 1));
            return 0;
            L_2173E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173F7C Offset: 0x2173F7C
        private void TryBuyWithoutEnter()
        {
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuy(this, 0); // tail call
        }

        // RVA: 0x2173F84 Offset: 0x2173F84
        private void TryBuyAndEnter()
        {
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuy(this, 1); // tail call
        }

        // RVA: 0x2173EDC Offset: 0x2173EDC
        private void ShowNoFreeHangarsMessagePrompt(bool enter)
        {
            if ((*(0x3B0C0DA) & 1) != 0) {
                x1 = enter;
                x19 = this;
                x20 = enter;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_2173F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnConfirmUndockNewShipWithEnter()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnConfirmUndockNewShip()));
            *(0x3B0C0DA) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_2173F30:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2173F78;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, MEM64(((enter & 1) != 0 ? &slot(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnConfirmUndockNewShipWithEnter())) : &slot(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.OnConfirmUndockNewShip())))));
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.ShowNoFreeHangarsMessagePrompt(x0, x0); // tail call
            return;
            L_2173F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173F8C Offset: 0x2173F8C
        private void ShowNoFreeHangarsMessagePrompt(MessageBoxScreen.MessageBoxDismissedHandler callback)
        {
            if ((*(0x3B0C0DB) & 1) != 0) {
                x1 = callback;
                x19 = callback;
                goto L_2173FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("There are no free hangar bays for the new ship. Undock the ship?" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Hangar Bays Occupied" /* string literal */);
            *(0x3B0C0DB) = 1;
            L_2173FC4:
            if (*(0x3B067FC) != 0) goto L_2173FE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2173FE4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2174034;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "There are no free hangar bays for the new ship. Undock the ship?" /* string literal */, 2, callback, 1, "Hangar Bays Occupied" /* string literal */, 0x202); // tail call
            return;
            L_2174034:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174038 Offset: 0x2174038
        private void OnConfirmUndockNewShip(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_2174060;
            if (this.CreateFleetToggle == 0) {
                x0 = this;
                x1 = sender;
                x2 = result;
                goto L_2174068;
            }
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuyInternal(this, 0, 0, MEM8(this.CreateFleetToggle + 0x118)); // tail call
            L_2174060:
            return;
            L_2174068:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x217406C Offset: 0x217406C
        private void OnConfirmUndockNewShipWithEnter(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_2174094;
            if (this.CreateFleetToggle == 0) {
                x0 = this;
                x1 = sender;
                x2 = result;
                goto L_217409C;
            }
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryBuyInternal(this, 1, 0, MEM8(this.CreateFleetToggle + 0x118)); // tail call
            L_2174094:
            return;
            L_217409C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2173E44 Offset: 0x2173E44
        private bool TryBuyInternal(bool enterShip, bool dockShips, bool createFleet)
        {
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.CanAffordPurchase(this);
            if ((t1 & 1) == 0) goto L_2173E84;
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.Buy(this, (enterShip & 1), (dockShips & 1), (createFleet & 1));
            x0 = 1;
            goto L_2173EC8;
            L_2173E84:
            if (*(0x3B067FC) != 0) goto L_2173EA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2173EA4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2173ED8;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)));
            x0 = 0;
            L_2173EC8:
            return x0;
            L_2173ED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21740A0 Offset: 0x21740A0
        public void Buy(bool enterShip, bool docksShips, bool createFleet)
        {
            if ((*(0x3B0C0DC) & 1) != 0) {
                x1 = enterShip;
                x19 = this;
                x2 = docksShips;
                x20 = enterShip;
                x22 = createFleet;
                x23 = docksShips;
                x24 = &slot(typeof(UnityEngine.Debug));
                x25 = &slot("Player buying ship for a price of {0}" /* string literal */);
                x26 = &slot(typeof(int));
                x3 = createFleet;
                goto L_2174164;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Player buying ship for a price of {0}" /* string literal */);
            *(0x3B0C0DC) = 1;
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = &slot("Player buying ship for a price of {0}" /* string literal */);
            x26 = &slot(typeof(int));
            L_2174164:
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetCurrentItemCostPerUnit(this);
            t2 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            local_c = (t2 * t1);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t3 = System.String.Format(MEM64(x25), x0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (t2 * t1);
                x24 = t3;
                x27 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_21741C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (t2 * t1);
            x24 = t3;
            x27 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_21741C4:
            UnityEngine.Debug.Log(x24);
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.RegisterTransaction(this, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_217441C;
            System.Collections.Generic.List<object>.ctor(x0);
            t4 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            if (t4 < 1) {
                x0 = t4;
                x21 = x0;
                goto L_21742F4;
            }
            x21 = x0;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_2174218:
            t5 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.SpawnUnit(this);
            if (this.<ShipTraderUnit>k__BackingField == 0) {
                x0 = t5;
                goto L_217441C;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_217441C;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t5, MEM64(this.<ShipTraderUnit>k__BackingField + 0x20));
            if ((docksShips & 1) == 0) {
                x24 = t5;
                goto L_2174254;
            }
            t6 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryDockBoughtShipLogIfError(x0, t5, this.<ShipTraderUnit>k__BackingField);
            if ((t6 & 1) != 0) {
                x0 = t6;
                x24 = t5;
                goto L_2174264;
            }
            x24 = t5;
            L_2174254:
            Pixelfactor.IP.Engine.Unit.TransformForUndockFrom(x24, this.<ShipTraderUnit>k__BackingField);
            L_2174264:
            if (MEM64(x24 + 0xE0) == 0) goto L_217441C;
            if (MEM8(MEM64(x24 + 0xE0) + 0xA7) != 0) goto L_2174284;
            if (MEM64(x24 + 0x88) == 0) {
                x0 = MEM64(x24 + 0x88);
                goto L_217441C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(MEM64(x24 + 0x88));
            x0 = t7;
            L_2174284:
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) goto L_217441C;
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x9 = MEM64(x26);
                goto L_21742C8;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), x24);
            goto L_21742E0;
            L_21742C8:
            System.Collections.Generic.List<object>.AddWithResize(x21, x24);
            L_21742E0:
            t8 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            if ((x25 + 1) < t8) {
                x25 = (x25 + 1);
                goto L_2174218;
            }
            x0 = t8;
            L_21742F4:
            if ((createFleet & 1) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
                goto L_2174368;
            }
            if (this.<ShipTraderUnit>k__BackingField == 0) goto L_217441C;
            t9 = System.Collections.Generic.List<object>.get_Item(x21, 0);
            if (t9 == 0) {
                x0 = t9;
                goto L_217441C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(t9) + 0x1B8))(t9, MEM64(MEM64(t9) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x22 = MEM64(this.<ShipTraderUnit>k__BackingField + 0x20);
                x23 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
                goto L_2174350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x22 = MEM64(this.<ShipTraderUnit>k__BackingField + 0x20);
            x23 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            L_2174350:
            Pixelfactor.IP.UI.Screens.OrdersHelper.CreateFleetForUnits(x22, x21, x2);
            L_2174368:
            if ((enterShip & 1) == 0) goto L_21743B8;
            if (MEM32(x21 + 0x18) < 1) goto L_21743B8;
            t11 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_217441C;
            }
            if (MEM64(t11 + 0x4B0) == 0) {
                x0 = t11;
                goto L_217441C;
            }
            t12 = System.Collections.Generic.List<object>.get_Item(x21, 0);
            if (MEM64(MEM64(t11 + 0x4B0) + 0x48) == 0) {
                x0 = t12;
                goto L_217441C;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(MEM64(t11 + 0x4B0) + 0x48), t12);
            L_21743B8:
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.AddMessages(x21);
            if (this.OnShipBought == 0) goto L_21743E0;
            t13 = INDIRECT_CALL(MEM64(this.OnShipBought + 0x18))(MEM64(this.OnShipBought + 0x40), this, x21, MEM64(this.OnShipBought + 0x28), x4, x5, x6, x7);
            L_21743E0:
            t14 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_217441C;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(t14, 0);
            return;
            L_217441C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174664 Offset: 0x2174664
        private bool AttemptToDockNewUnit(Unit newUnit)
        {
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.TryDockBoughtShipLogIfError(this, newUnit, this.<ShipTraderUnit>k__BackingField); // tail call
        }

        // RVA: 0x2174870 Offset: 0x2174870
        private bool TryDockBoughtShipLogIfError(Unit newUnit, Unit dock)
        {
            if (newUnit == 0) {
                x0 = this;
                x1 = newUnit;
                x2 = dock;
                goto L_21748B0;
            }
            if (MEM64(newUnit + 0x88) == 0) {
                x0 = MEM64(newUnit + 0x88);
                goto L_21748B0;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(newUnit + 0x88), dock);
            if ((t1 & 1) == 0) {
                x19 = newUnit;
                goto L_217489C;
            }
            x0 = 1;
            goto L_21748A8;
            L_217489C:
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.LogFailedDockAttempt(newUnit);
            x0 = 0;
            L_21748A8:
            return x0;
            L_21748B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21748B4 Offset: 0x21748B4
        private static void LogFailedDockAttempt(Unit newUnit)
        {
            if ((*(0x3B0C0DD) & 1) != 0) {
                x19 = newUnit;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_21748F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to dock bought ship" /* string literal */);
            *(0x3B0C0DD) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_21748F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Failed to dock bought ship" /* string literal */);
                goto L_217490C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Failed to dock bought ship" /* string literal */);
            L_217490C:
            UnityEngine.Debug.LogError(MEM64(x20), newUnit); // tail call
            return;
        }

        // RVA: 0x217466C Offset: 0x217466C
        private static void AddMessages(List<Unit> newUnits)
        {
            if ((*(0x3B0C0DE) & 1) != 0) {
                x0 = newUnits;
                x19 = newUnits;
                goto L_21746CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Your \"{0}\" is outside the station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"{0}\" in Docking Bay of \"{1}\"" /* string literal */);
            *(0x3B0C0DE) = 1;
            L_21746CC:
            if (newUnits == 0) goto L_217486C;
            if (MEM32(newUnits + 0x18) != 1) goto L_21747C8;
            t1 = System.Collections.Generic.List<object>.get_Item(newUnits, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_217486C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(t1);
            t3 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(t1);
            if ((t2 & 1) == 0) {
                x0 = t3;
                x19 = t1;
                goto L_21747C4;
            }
            if ((t3 & 1) != 0) goto L_21747C8;
            if (*(0x3B067FC) != 0) {
                x0 = t3;
                x19 = t1;
                goto L_217473C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t1;
            L_217473C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_217486C;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_217486C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(x19 + 0x88));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                x20 = MEM64(MEM64(x19 + 0x88) + 0x168);
                x21 = t4;
                x22 = &slot("\"{0}\" in Docking Bay of \"{1}\"" /* string literal */);
                goto L_2174794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
            x20 = MEM64(MEM64(x19 + 0x88) + 0x168);
            x21 = t4;
            x22 = &slot("\"{0}\" in Docking Bay of \"{1}\"" /* string literal */);
            L_2174794:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            t6 = System.String.Format(MEM64(x22), x20, t5);
            if (x19 != 0) {
                x0 = t6;
                goto L_2174848;
            }
            x0 = t6;
            goto L_217486C;
            L_21747C4:
            if ((x0 & 1) == 0) goto L_21747D8;
            L_21747C8:
            return;
            L_21747D8:
            if (*(0x3B067FC) != 0) goto L_21747F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21747F8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_217486C;
            if (MEM64(x19 + 0xE0) == 0) {
                x0 = MEM64(x19 + 0xE0);
                goto L_217486C;
            }
            t7 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(x19 + 0xE0), 0);
            t8 = System.String.Format("Your \"{0}\" is outside the station" /* string literal */, t7);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = t8;
                goto L_217486C;
            }
            x0 = t8;
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
            L_2174848:
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(x19, x0, 0, 0); // tail call
            return;
            L_217486C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217450C Offset: 0x217450C
        private Unit SpawnUnit()
        {
            if ((*(0x3B0C0DF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2174550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0DF) = 1;
            L_2174550:
            if (this.currentItem == 0) goto L_2174660;
            if (MEM64(this.currentItem + 0x28) == 0) goto L_2174660;
            if (MEM64(MEM64(this.currentItem + 0x28) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.currentItem + 0x28) + 0xC8);
                goto L_2174660;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(MEM64(this.currentItem + 0x28) + 0xC8));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_2174598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_2174598:
            t2 = UnityEngine.Object.Instantiate<object>(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_2174660;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2174660;
            }
            Pixelfactor.IP.Engine.Unit.Init(t3, 1);
            if (MEM64(t3 + 0x88) == 0) {
                x0 = MEM64(t3 + 0x88);
                goto L_2174660;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AutoAssignShipName(MEM64(t3 + 0x88));
            if (this.currentItem == 0) goto L_2174660;
            if (MEM64(this.currentItem + 0x10) == 0) {
                x20 = t3;
                goto L_21745FC;
            }
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.InstallComponentsAddCargoAndRename(MEM64(this.currentItem + 0x10), t3);
            x20 = t3;
            goto L_2174620;
            L_21745FC:
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_2174660;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(x20 + 0x88), 0);
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_2174660;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x20 + 0x88));
            L_2174620:
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_2174660;
            }
            if (MEM64(t4 + 0x4B0) == 0) {
                x0 = MEM64(t4 + 0x4B0);
                goto L_2174660;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t4 + 0x4B0));
            Pixelfactor.IP.Engine.Unit.set_Faction(x20, t5);
            return x20;
            L_2174660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217444C Offset: 0x217444C
        private void RegisterTransaction(int cost)
        {
            if ((*(0x3B0C0E0) & 1) != 0) {
                x19 = cost;
                x23 = this;
                goto L_2174484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0C0E0) = 1;
            L_2174484:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (this.currentItem == 0) {
                x0 = t1;
                goto L_2174508;
            }
            t2 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t2);
            if (t1 == 0) goto L_2174508;
            Pixelfactor.IP.Engine.EngineASX.RegisterTaxedPlayerTrade(t1, this.<ShipTraderUnit>k__BackingField, 2, 0, MEM64(this.currentItem + 0x28), 0, 0);
            return;
            L_2174508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174924 Offset: 0x2174924
        private Sprite GetShipSprite()
        {
            if ((*(0x3B0C0E1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_217495C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C0E1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217495C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentItem;
                goto L_2174970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentItem;
            L_2174970:
            if (*(0x3B067FB) != 0) goto L_2174990;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2174990:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21749A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21749A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21749F4;
            if (x20 == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21749DC;
            }
            if (this.currentItem == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21749F4;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21749F4;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this.currentItem + 0x28)); // tail call
            L_21749DC:
            if (x0 == 0) goto L_21749F4;
            return MEM64(x0 + 0x68);
            L_21749F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21749F8 Offset: 0x21749F8
        private string GetShipDealerText()
        {
            if ((*(0x3B0C0E2) & 1) != 0) {
                x19 = this;
                goto L_2174A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("\n\nYou cannot afford this ship" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\n\nWould you like to buy it?" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The ship dealer is offering the {0} for {1} credits each." /* string literal */);
            *(0x3B0C0E2) = 1;
            L_2174A50:
            if (this.currentItem == 0) goto L_2174B00;
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemName(this, this.currentItem);
            t2 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetCurrentItemCostPerUnit(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x22 = &slot("\n\nWould you like to buy it?" /* string literal */);
                x23 = &slot("\n\nYou cannot afford this ship" /* string literal */);
                x24 = &slot("The ship dealer is offering the {0} for {1} credits each." /* string literal */);
                goto L_2174AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = t1;
            x21 = t2;
            x22 = &slot("\n\nWould you like to buy it?" /* string literal */);
            x23 = &slot("\n\nYou cannot afford this ship" /* string literal */);
            x24 = &slot("The ship dealer is offering the {0} for {1} credits each." /* string literal */);
            L_2174AA4:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 0);
            t4 = System.String.Format(MEM64(x24), x20, t3);
            t5 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.CanAffordSinglePurchase(this);
            return System.String.Concat(t4, MEM64(((t5 & 1) != 0 ? x22 : x23))); // tail call
            L_2174B00:
            return 0;
        }

        // RVA: 0x2174B18 Offset: 0x2174B18
        private string GetItemName(ShipTraderItemWrapper item)
        {
            if ((*(0x3B0C0E3) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = this;
                x20 = item;
                goto L_2174B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT("{0} class {1}" /* string literal */);
            *(0x3B0C0E3) = 1;
            L_2174B48:
            if (item == 0) goto L_2174BCC;
            if (MEM64(item + 0x28) == 0) goto L_2174BCC;
            if (this.currentItem == 0) {
                x0 = this.currentItem;
                goto L_2174BCC;
            }
            if (MEM32(MEM64(item + 0x28) + 0xA0) == 0) {
                x0 = this.currentItem;
                goto L_2174B80;
            }
            if (MEM64(this.currentItem + 0x28) == 0) {
                x0 = MEM64(this.currentItem + 0x28);
                goto L_2174BCC;
            }
            return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(this.currentItem + 0x28), 0); // tail call
            L_2174B80:
            t1 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.GetClassAndSeriesName(x0);
            if (this.currentItem == 0) {
                x0 = t1;
                goto L_2174BCC;
            }
            if (MEM64(this.currentItem + 0x28) == 0) {
                x0 = t1;
                goto L_2174BCC;
            }
            t2 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetUnitClassification(MEM64(MEM64(this.currentItem + 0x28) + 0xC8));
            return System.String.Format("{0} class {1}" /* string literal */, t1, t2); // tail call
            L_2174BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174BD0 Offset: 0x2174BD0
        private int GetCurrentItemCostPerUnit()
        {
            if (this.<ShipTraderUnit>k__BackingField == 0) {
                x0 = this;
                goto L_2174C1C;
            }
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2174C1C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            if (this.currentItem == 0) {
                x0 = t2;
                goto L_2174C1C;
            }
            return Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.GetCost(this.currentItem, MEM64(this.<ShipTraderUnit>k__BackingField + 0xA8), t2); // tail call
            L_2174C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174420 Offset: 0x2174420
        private int GetTotalCost()
        {
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetCurrentItemCostPerUnit(this);
            t2 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            return (t2 * t1);
        }

        // RVA: 0x2173CB4 Offset: 0x2173CB4
        private void RefreshCurentItemData()
        {
            if ((*(0x3B0C0E4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2173CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Dock bought ship(s) with {0}" /* string literal */);
            *(0x3B0C0E4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2173CF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DockShipsLabel;
                x21 = this.<ShipTraderUnit>k__BackingField;
                x22 = &slot("Dock bought ship(s) with {0}" /* string literal */);
                goto L_2173D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DockShipsLabel;
            x21 = this.<ShipTraderUnit>k__BackingField;
            x22 = &slot("Dock bought ship(s) with {0}" /* string literal */);
            L_2173D18:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            t2 = System.String.Format(MEM64(x22), t1);
            if (x20 == 0) {
                x0 = t2;
                goto L_2173D74;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t2, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.RefreshText(this);
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.RefreshSprite(this); // tail call
            return;
            L_2173D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174C64 Offset: 0x2174C64
        private void RefreshSprite()
        {
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetShipSprite(this);
            if (this.ShipImage == 0) {
                x0 = t1;
                goto L_2174C88;
            }
            UnityEngine.UI.Image.set_sprite(this.ShipImage, t1); // tail call
            return;
            L_2174C88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174C20 Offset: 0x2174C20
        private void RefreshText()
        {
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.RefreshShipDealerText(this);
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetTotalCostText(this);
            if (this.TotalCostText == 0) {
                x0 = t1;
                goto L_2174C60;
            }
            goto MEM64(MEM64(this.TotalCostText) + 0x558); // indirect jump / switch
            L_2174C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2173C80 Offset: 0x2173C80
        private void RefreshShipDealerText()
        {
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetShipDealerText(this);
            if (this.ShipDealerText == 0) {
                x0 = t1;
                goto L_2173CAC;
            }
            goto MEM64(MEM64(this.ShipDealerText) + 0x5E8); // indirect jump / switch
            L_2173CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174C8C Offset: 0x2174C8C
        private string GetTotalCostText()
        {
            if ((*(0x3B0C0E5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_2174CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C0E5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_2174CC0:
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetCurrentItemCostPerUnit(this);
            t2 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (t2 * t1);
                goto L_2174CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (t2 * t1);
            L_2174CEC:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x19, 1); // tail call
        }

        // RVA: 0x2173C34 Offset: 0x2173C34
        private bool CanAffordSinglePurchase()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2173C7C;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_2173C7C;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t1 + 0x4B0));
            t3 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetCurrentItemCostPerUnit(this);
            return (t2 >= t3 ? 1 : 0);
            L_2173C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217391C Offset: 0x217391C
        private bool CanAffordPurchase()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2173974;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_2173974;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t1 + 0x4B0));
            t3 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetCurrentItemCostPerUnit(this);
            t4 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.get_BuyQuantity(this);
            return (t2 >= (t4 * t3) ? 1 : 0);
            L_2173974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174D04 Offset: 0x2174D04
        private void CustomizeButtonClick()
        {
            if ((*(0x3B0C0E6) & 1) != 0) {
                x19 = this;
                goto L_2174D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<CreateUnitVariantScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c.<CustomizeButtonClick>b__66_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c));
            *(0x3B0C0E6) = 1;
            L_2174D4C:
            if (this.currentItem == 0) goto L_2174E9C;
            if (MEM64(this.currentItem + 0x10) != 0) {
                x20 = this.currentItem;
                goto L_2174D84;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CreateFromUnitClass(MEM64(this.currentItem + 0x28));
            MEM64(this.currentItem + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((this.currentItem + 0x10), t1);
            if (this.currentItem == 0) goto L_2174EAC;
            x20 = this.currentItem;
            L_2174D84:
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_2174EAC;
            }
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.Clone(MEM64(x20 + 0x10));
            MEM64((x20 + 0x10)) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t2);
            if (*(0x3B067FC) != 0) goto L_2174DC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2174DC4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2174EAC;
            if (this.currentItem == 0) goto L_2174EAC;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = MEM64(this.currentItem + 0x10);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c));
                goto L_2174E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = MEM64(this.currentItem + 0x10);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c));
            L_2174E08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2174E70;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<CreateUnitVariantScreen>));
                goto L_2174E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action<CreateUnitVariantScreen>));
            L_2174E2C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2174EAC;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c.<CustomizeButtonClick>b__66_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2174E70:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateCustomVariantScreen(x19, x20, 1, 0, 0, x21); // tail call
            return;
            L_2174E9C:
            return;
            L_2174EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2174EB0 Offset: 0x2174EB0
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            if ((navigatedForward & 1) == 0) {
                x0 = this;
                goto L_2174EB8;
            }
            return;
            L_2174EB8:
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
        }

        // RVA: 0x2174EC8 Offset: 0x2174EC8
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x2174ED0 Offset: 0x2174ED0
        private void <awake>b__30_0(float value)
        {
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.RefreshCurentItemData(this); // tail call
            return;
        }
    }
}
