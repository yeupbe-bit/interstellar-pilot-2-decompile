// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 89
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CargoTradeItemScreen : EngineScreen
    {
        // ---- Fields ----
        public Image CargoIconImage; // 0xB8
        public Text VolumeText; // 0xC0
        public Text UnableToTradeText; // 0xC8
        public static CargoClass ShowItem; // 0x0
        public Button AddCargoButton; // 0xD0
        public Text AvailableLabel; // 0xD8
        public Text BuyAllPriceLabel; // 0xE0
        public Button BuyMaxButton; // 0xE8
        public Button BuySellButton; // 0xF0
        public Text BuySellLabel; // 0xF8
        public CargoClass cargoClass; // 0x100
        public AdvancedCargoUsageSlider PlayerCargoUsageSlider; // 0x108
        public AdvancedCargoUsageSlider DockCargoUsageSlider; // 0x110
        public Text CostLabel; // 0x118
        public Text CurrentCargoTypeLabel; // 0x120
        private Unit dockUnit; // 0x128
        public Button InfoButton; // 0x130
        private bool isSettingSliderManually; // 0x138
        private int newPlayerQuantity; // 0x13C
        public Button NextCargoButton; // 0x140
        private Unit playerUnit; // 0x148
        public Button PreviousCargoButton; // 0x150
        public Text PriceLabel; // 0x158
        public Text QuantityChangeLabel; // 0x160
        public Text QuantityLabel; // 0x168
        public Slider QuantitySlider; // 0x170
        public float QuantitySliderPower; // 0x178
        public Button RemoveCargoButton; // 0x180
        public Button SellMaxButton; // 0x188
        public Text SellAllPriceLabel; // 0x190
        public Button ShowPricesButton; // 0x198
        private CargoTradeScreen tradeMenu; // 0x1A0

        // ---- Methods ----

        // RVA: 0x1D7AE7C Offset: 0x1D7AE7C
        public CargoClass get_CargoClass()
        {
            return this.cargoClass;
        }

        // RVA: 0x1D795C8 Offset: 0x1D795C8
        public void set_CargoClass(CargoClass value)
        {
            if ((*(0x3B09D7E) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D79604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D7E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D79604:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.cargoClass;
                goto L_1D79618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.cargoClass;
            L_1D79618:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1D79660;
            this.cargoClass = value;
            IL2CPP_WRITE_BARRIER((this + 0x100), value);
            Pixelfactor.IP.UI.CargoTradeItemScreen.ResetPlayerQuantity(this);
            Pixelfactor.IP.UI.CargoTradeItemScreen.ResetSliderPosition(this);
            Pixelfactor.IP.UI.CargoTradeItemScreen.RefreshVolumeLabel(this); // tail call
            return;
            L_1D79660:
            return;
        }

        // RVA: 0x1D7B08C Offset: 0x1D7B08C
        public bool get_IsBuying()
        {
            if ((*(0x3B09D7F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7B0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D7F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7B0C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7B0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1D7B0D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D7B104;
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            x0 = (this.newPlayerQuantity >= t2 ? 1 : 0);
            goto L_1D7B108;
            L_1D7B104:
            x0 = 0;
            L_1D7B108:
            return x0;
        }

        // RVA: 0x1D7B11C Offset: 0x1D7B11C
        public int GetMaxPlayerQuantity()
        {
            return Pixelfactor.IP.UI.CargoTradeHelper.GetMaxPlayerQuantityIgnoreCredits(this.playerUnit, this.dockUnit, this.cargoClass); // tail call
        }

        // RVA: 0x1D7B130 Offset: 0x1D7B130
        public Unit get_DockedUnit()
        {
            return this.playerUnit;
        }

        // RVA: 0x1D7B138 Offset: 0x1D7B138
        public void set_DockedUnit(Unit value)
        {
            if ((*(0x3B09D80) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7B174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D80) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7B174:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.playerUnit;
                goto L_1D7B188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.playerUnit;
            L_1D7B188:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1D7B1B8;
            MEM64((this + 0x148)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x148), value); // tail call
            return;
            L_1D7B1B8:
            return;
        }

        // RVA: 0x1D7B1C8 Offset: 0x1D7B1C8
        public Unit get_DockUnit()
        {
            return this.dockUnit;
        }

        // RVA: 0x1D7B1D0 Offset: 0x1D7B1D0
        public void set_DockUnit(Unit value)
        {
            if ((*(0x3B09D81) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7B20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D81) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7B20C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.dockUnit;
                goto L_1D7B220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.dockUnit;
            L_1D7B220:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1D7B250;
            MEM64((this + 0x128)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x128), value); // tail call
            return;
            L_1D7B250:
            return;
        }

        // RVA: 0x1D7B260 Offset: 0x1D7B260
        public int get_NewPlayerQuantity()
        {
            return this.newPlayerQuantity;
        }

        // RVA: 0x1D7B268 Offset: 0x1D7B268
        public void set_NewPlayerQuantity(int value)
        {
            if (this.newPlayerQuantity == value) goto L_1D7B27C;
            this.newPlayerQuantity = (value & ~ value);
            L_1D7B27C:
            return;
        }

        // RVA: 0x1D7B280 Offset: 0x1D7B280
        public void SwitchCargo(int change)
        {
            if ((*(0x3B09D82) & 1) != 0) {
                x1 = change;
                x19 = this;
                x20 = change;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7B2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D82) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7B2BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.tradeMenu;
                goto L_1D7B2D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.tradeMenu;
            L_1D7B2D0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1D7B320;
            if (this.tradeMenu == 0) {
                x0 = this.tradeMenu;
                goto L_1D7B330;
            }
            t2 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.SwitchCargo(this.tradeMenu, this.cargoClass, change);
            Pixelfactor.IP.UI.CargoTradeItemScreen.set_CargoClass(this, t2);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1D7B320:
            return;
            L_1D7B330:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7B334 Offset: 0x1D7B334
        public void RefreshBuySellButtonState()
        {
            if ((*(0x3B09D83) & 1) != 0) {
                x19 = this;
                x21 = &slot("" /* string literal */);
                goto L_1D7B36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B09D83) = 1;
            x21 = &slot("" /* string literal */);
            L_1D7B36C:
            local_8 = MEM64(x21);
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (this.newPlayerQuantity != t1) goto L_1D7B394;
            x20 = 0;
            goto L_1D7B3A4;
            L_1D7B394:
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.CanBuySell(this, (sp + 8));
            x20 = t2;
            L_1D7B3A4:
            t3 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (this.BuySellButton == 0) {
                x0 = t3;
                goto L_1D7B474;
            }
            UnityEngine.UI.Selectable.set_interactable(this.BuySellButton, (x20 & (this.newPlayerQuantity != t3 ? 1 : 0)));
            t4 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (this.newPlayerQuantity != t4) goto L_1D7B410;
            if (this.UnableToTradeText == 0) {
                x0 = this.UnableToTradeText;
                goto L_1D7B474;
            }
            t5 = UnityEngine.Component.get_gameObject(this.UnableToTradeText);
            if (t5 == 0) {
                x0 = t5;
                goto L_1D7B474;
            }
            UnityEngine.GameObject.SetActive(t5, 0);
            goto L_1D7B464;
            L_1D7B410:
            if (this.UnableToTradeText == 0) {
                x0 = this.UnableToTradeText;
                goto L_1D7B474;
            }
            t6 = UnityEngine.Component.get_gameObject(this.UnableToTradeText);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D7B474;
            }
            UnityEngine.GameObject.SetActive(t6, ((MEM64(x21) != 0 ? 1 : 0) & (x20 ^ 1)));
            if (((MEM64(x21) != 0 ? 1 : 0) & (x20 ^ 1)) == 0) goto L_1D7B464;
            if (this.UnableToTradeText == 0) {
                x0 = this.UnableToTradeText;
                goto L_1D7B474;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.UnableToTradeText) + 0x5E8))(this.UnableToTradeText, MEM64(x21), MEM64(MEM64(this.UnableToTradeText) + 0x5F0), x3, x4, x5, x6, x7);
            L_1D7B464:
            return;
            L_1D7B474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7B770 Offset: 0x1D7B770
        public int GetPlayerQuantityChange()
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            return (this.newPlayerQuantity - t1);
        }

        // RVA: 0x1D7B78C Offset: 0x1D7B78C
        public void RefreshQuantityAndCost()
        {
            if ((*(0x3B09D84) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7B810;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Trade" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Buy" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sell" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("N/a" /* string literal */);
            *(0x3B09D84) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7B810:
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7B82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1D7B82C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot("-" /* string literal */);
                goto L_1D7B904;
            }
            local_18 = this.newPlayerQuantity;
            t2 = System.Int32.ToString((sp + 0x18));
            if (this.QuantityLabel == 0) {
                x0 = t2;
                goto L_1D7BBA0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.QuantityLabel) + 0x5E8))(this.QuantityLabel, t2, MEM64(MEM64(this.QuantityLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            Pixelfactor.IP.UI.CargoTradeItemScreen.RefreshQuantityChangeLabel(this, (this.QuantityLabel - t4));
            if (this.dockUnit == 0) goto L_1D7BBA0;
            if (MEM64(this.dockUnit + 0x88) == 0) goto L_1D7BBA0;
            if (MEM64(MEM64(this.dockUnit + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(this.dockUnit + 0x88) + 0x198);
                goto L_1D7BBA0;
            }
            t5 = Pixelfactor.IP.Engine.CargoTrader.GetCargoCountStr(MEM64(MEM64(this.dockUnit + 0x88) + 0x198), this.cargoClass);
            if (this.AvailableLabel == 0) {
                x0 = t5;
                goto L_1D7BBA0;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.AvailableLabel) + 0x5E8))(this.AvailableLabel, t5, MEM64(MEM64(this.AvailableLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.UI.CargoTradeItemScreen.get_IsBuying(this);
            if (this.BuySellLabel == 0) {
                x0 = t7;
                goto L_1D7BBA0;
            }
            if ((t7 & 1) == 0) {
                x20 = (this.QuantityLabel - t4);
                x22 = &slot("-" /* string literal */);
                x8 = this.BuySellLabel;
                goto L_1D7B958;
            }
            x10 = &slot("Buy" /* string literal */);
            x20 = (this.QuantityLabel - t4);
            x22 = &slot("-" /* string literal */);
            x8 = this.BuySellLabel;
            x9 = MEM64(this.BuySellLabel);
            goto L_1D7B964;
            L_1D7B904:
            if (this.PriceLabel == 0) {
                x0 = this.PriceLabel;
                goto L_1D7BBA0;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.PriceLabel) + 0x5E8))(this.PriceLabel, MEM64(x22), MEM64(MEM64(this.PriceLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.QuantityChangeLabel == 0) {
                x0 = this.QuantityChangeLabel;
                goto L_1D7BBA0;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.QuantityChangeLabel) + 0x5E8))(this.QuantityChangeLabel, 0, MEM64(MEM64(this.QuantityChangeLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.BuySellLabel == 0) {
                x0 = this.BuySellLabel;
                goto L_1D7BBA0;
            }
            x0 = this.BuySellLabel;
            x1 = "Trade" /* string literal */;
            x8 = MEM64(this.BuySellLabel);
            goto L_1D7BB44;
            L_1D7B958:
            x10 = &slot("Sell" /* string literal */);
            x9 = MEM64(x8);
            L_1D7B964:
            t10 = INDIRECT_CALL(MEM64(x9 + 0x5E8))(x8, MEM64(x10), MEM64(x9 + 0x5F0), x3, x4, x5, x6, x7);
            if (x20 == 0) goto L_1D7BAE8;
            local_1c = 0;
            t11 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentCostToPlayer(this, (sp + 0x1c));
            if ((t11 & 1) == 0) goto L_1D7BAE8;
            local_c = 0;
            Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentPrice(this, (sp + 12));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.PriceLabel;
                x21 = this.AvailableLabel;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1D7B9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.PriceLabel;
            x21 = this.AvailableLabel;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1D7B9C0:
            t12 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 == 0) {
                x0 = t12;
                goto L_1D7BBA0;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t12, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t14 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t15 = Pixelfactor.IP.UI.CargoTradeItemScreen.get_IsBuying(this);
            if (t14 == 0) {
                x0 = t15;
                goto L_1D7BBA0;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.GetPriceColor(t14, ((t15 & 1) == 0 ? -1 : 1), this.cargoClass, 0);
            if (this.PriceLabel == 0) {
                x0 = t16;
                goto L_1D7BBA0;
            }
            t17 = INDIRECT_CALL(MEM64(MEM64(this.PriceLabel) + 0x2A8))(this.PriceLabel, MEM64(MEM64(this.PriceLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            local_8 = 0;
            Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentCostToPlayer(this, (sp + 8));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.CostLabel;
                x21 = t14;
                goto L_1D7BA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.CostLabel;
            x21 = t14;
            L_1D7BA70:
            t18 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 == 0) {
                x0 = t18;
                goto L_1D7BBA0;
            }
            t19 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t18, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t20 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerCredits(this);
            t21 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t21 == 0) {
                x0 = t21;
                goto L_1D7BBA0;
            }
            t22 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t21);
            if (t22 == 0) {
                x0 = t22;
                goto L_1D7BBA0;
            }
            if (t20 >= x21) {
                x0 = t22;
                x20 = this.CostLabel;
                goto L_1D7BB64;
            }
            if (this.CostLabel != 0) {
                x10 = (t22 + 0x540);
                x11 = (t22 + 0x544);
                x20 = this.CostLabel;
                x8 = (t22 + 0x538);
                x9 = (t22 + 0x53c);
                goto L_1D7BB78;
            }
            x0 = t22;
            goto L_1D7BBA0;
            L_1D7BAE8:
            if (this.CostLabel == 0) {
                x0 = this.CostLabel;
                goto L_1D7BBA0;
            }
            t23 = INDIRECT_CALL(MEM64(MEM64(this.CostLabel) + 0x5E8))(this.CostLabel, "N/a" /* string literal */, MEM64(MEM64(this.CostLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.CostLabel == 0) {
                x0 = this.CostLabel;
                goto L_1D7BBA0;
            }
            t24 = INDIRECT_CALL(MEM64(MEM64(this.CostLabel) + 0x2A8))(this.CostLabel, MEM64(MEM64(this.CostLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.PriceLabel == 0) {
                x0 = this.PriceLabel;
                goto L_1D7BBA0;
            }
            x0 = this.PriceLabel;
            x1 = MEM64(x22);
            x8 = MEM64(this.PriceLabel);
            L_1D7BB44:
            t25 = INDIRECT_CALL(MEM64(x8 + 0x5E8))(x0, x1, MEM64(x8 + 0x5F0), x3, x4, x5, x6, x7);
            L_1D7BB50:
            return;
            L_1D7BB64:
            if (x20 == 0) goto L_1D7BBA0;
            x10 = (x0 + 0x324);
            x11 = (x0 + 0x328);
            x8 = (x0 + 0x31c);
            x9 = (x0 + 0x320);
            L_1D7BB78:
            t26 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            goto L_1D7BB50;
            L_1D7BBA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7BEBC Offset: 0x1D7BEBC
        public void RefreshCargoUsageSlider()
        {
            if ((*(0x3B09D85) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7BEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D85) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7BEF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.playerUnit;
                goto L_1D7BF0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.playerUnit;
            L_1D7BF0C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D7BF88;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.dockUnit;
                goto L_1D7BF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.dockUnit;
            L_1D7BF34:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D7BF88;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7BF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.cargoClass;
            L_1D7BF5C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D7BF88;
            }
            t4 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (this.newPlayerQuantity != t4) goto L_1D7BFD0;
            x0 = t4;
            L_1D7BF88:
            if (this.PlayerCargoUsageSlider == 0) goto L_1D7C080;
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnit(this.PlayerCargoUsageSlider, this.playerUnit);
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.Refresh(this.PlayerCargoUsageSlider);
            if (this.DockCargoUsageSlider == 0) goto L_1D7C080;
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnit(this.DockCargoUsageSlider, this.dockUnit);
            x20 = this.DockCargoUsageSlider;
            L_1D7BFB8:
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.Refresh(x20); // tail call
            return;
            L_1D7BFD0:
            t5 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (this.cargoClass == 0) {
                x0 = t5;
                goto L_1D7C080;
            }
            if (this.PlayerCargoUsageSlider == 0) {
                x0 = this.PlayerCargoUsageSlider;
                goto L_1D7C080;
            }
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnit(this.PlayerCargoUsageSlider, this.playerUnit);
            if (this.playerUnit == 0) {
                x0 = this.playerUnit;
                goto L_1D7C080;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.playerUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D7C080;
            }
            if (this.PlayerCargoUsageSlider == 0) {
                x0 = t6;
                goto L_1D7C080;
            }
            MEM32(this.PlayerCargoUsageSlider + 0x38) = ((MEM32(this.cargoClass + 0x64) * (float)((this.newPlayerQuantity - t5))) + MEM32(t6 + 0x30));
            if (this.PlayerCargoUsageSlider == 0) {
                x0 = this.PlayerCargoUsageSlider;
                goto L_1D7C080;
            }
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.Refresh(this.PlayerCargoUsageSlider);
            if (this.DockCargoUsageSlider == 0) {
                x0 = this.DockCargoUsageSlider;
                goto L_1D7C080;
            }
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnit(this.DockCargoUsageSlider, this.dockUnit);
            if (this.dockUnit == 0) {
                x0 = this.dockUnit;
                goto L_1D7C080;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.dockUnit);
            if (t7 == 0) {
                x0 = t7;
                goto L_1D7C080;
            }
            if (this.DockCargoUsageSlider == 0) {
                x0 = t7;
                goto L_1D7C080;
            }
            MEM32(this.DockCargoUsageSlider + 0x38) = (MEM32(t7 + 0x30) - (MEM32(this.cargoClass + 0x64) * (float)((this.newPlayerQuantity - t5))));
            if (this.DockCargoUsageSlider != 0) {
                x20 = this.DockCargoUsageSlider;
                goto L_1D7BFB8;
            }
            x0 = t7;
            L_1D7C080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C084 Offset: 0x1D7C084
        public int GetMaxBuyable()
        {
            return Pixelfactor.IP.UI.CargoTradeHelper.GetMaxBuyable(this.playerUnit, this.dockUnit, this.cargoClass); // tail call
        }

        // RVA: 0x1D7C098 Offset: 0x1D7C098
        public int GetSliderCurrentQuantity()
        {
            if (this.QuantitySlider == 0) {
                x0 = this.QuantitySlider;
                goto L_1D7C30C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.QuantitySlider) + 0x418))(this.QuantitySlider, MEM64(MEM64(this.QuantitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            t2 = powf(abs(((f0 + ?) + (f0 + ?))), this.QuantitySliderPower);
            if (this.QuantitySlider == 0) {
                x0 = this.QuantitySlider;
                goto L_1D7C30C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.QuantitySlider) + 0x418))(this.QuantitySlider, MEM64(MEM64(this.QuantitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (f0 >= ?) {
                f8 = t2;
                x19 = this;
                goto L_1D7C184;
            }
            t4 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (*(0x3B06C10) != 0) {
                f8 = t2;
                f9 = (float)(t4);
                x19 = t4;
                goto L_1D7C138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = t2;
            f9 = (float)(t4);
            x19 = t4;
            L_1D7C138:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_1D7C154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_1D7C154:
            t5 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t5;
                goto L_1D7C23C;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t5;
                goto L_1D7C28C;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t5;
            goto L_1D7C250;
            L_1D7C184:
            t6 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetDockQuantity(x19);
            if (MEM64(x19 + 0x148) == 0) {
                x0 = t6;
                goto L_1D7C30C;
            }
            if (MEM64(MEM64(x19 + 0x148) + 0x88) == 0) {
                x0 = t6;
                goto L_1D7C30C;
            }
            if (MEM64(MEM64(MEM64(x19 + 0x148) + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x148) + 0x88) + 0xC8);
                goto L_1D7C30C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(MEM64(MEM64(x19 + 0x148) + 0x88) + 0xC8), MEM64(x19 + 0x100));
            t8 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(x19, MEM64(x19 + 0x100));
            if (*(0x3B06C10) != 0) {
                f9 = (float)((t6 < t7 ? t6 : t7));
                x19 = t8;
                goto L_1D7C1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f9 = (float)((t6 < t7 ? t6 : t7));
            x19 = t8;
            L_1D7C1F0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_1D7C20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_1D7C20C:
            t9 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t9;
                goto L_1D7C264;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t9;
                goto L_1D7C2C0;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t9;
            goto L_1D7C278;
            L_1D7C23C:
            if (f0 != ?) {
                f1 = ?;
                goto L_1D7C298;
            }
            f0 = local_8;
            f1 = ?;
            L_1D7C250:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1D7C2A0;
            L_1D7C264:
            if (f0 != ?) {
                f1 = ?;
                goto L_1D7C2CC;
            }
            f0 = local_8;
            f1 = ?;
            L_1D7C278:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1D7C2D4;
            L_1D7C28C:
            f0 = ((int)((f8 + f1)));
            goto L_1D7C2A0;
            L_1D7C298:
            f0 = ((int)((f8 + f1)));
            L_1D7C2A0:
            x0 = (x19 - (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))));
            goto L_1D7C2F8;
            L_1D7C2C0:
            f0 = ((int)((f8 + f1)));
            goto L_1D7C2D4;
            L_1D7C2CC:
            f0 = ((int)((f8 + f1)));
            L_1D7C2D4:
            x0 = (((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) > 1 ? (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) : (0 + 1)) + x19);
            L_1D7C2F8:
            return x0;
            L_1D7C30C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7BE3C Offset: 0x1D7BE3C
        public bool GetCurrentCostToPlayer(out int cost)
        {
            MEM32(cost) = 0;
            local_c = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentPrice(this, (sp + 12));
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1D7BE90;
            }
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            MEM32(cost) = (0 * (this.newPlayerQuantity - t2));
            x0 = 1;
            L_1D7BE90:
            return x0;
        }

        // RVA: 0x1D7BD58 Offset: 0x1D7BD58
        public bool CanDoTransfer()
        {
            local_c = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentCostToPlayer(this, (sp + 12));
            return (t1 & 1);
        }

        // RVA: 0x1D7C3C4 Offset: 0x1D7C3C4
        public bool CanAffordSliderTransfer()
        {
            local_c = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentCostToPlayer(this, (sp + 12));
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1D7C410;
            }
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerCredits(this);
            if (t2 >= x20) {
                x19 = this;
                goto L_1D7C404;
            }
            x0 = 0;
            goto L_1D7C410;
            L_1D7C404:
            t3 = Pixelfactor.IP.UI.CargoTradeItemScreen.CanTraderAffordCost(this, (-x20));
            x0 = t3;
            L_1D7C410:
            return (x0 & 1);
        }

        // RVA: 0x1D7BEA0 Offset: 0x1D7BEA0
        public bool CanPlayerAffordCost(int cost)
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerCredits(this);
            return (t1 >= cost ? 1 : 0);
        }

        // RVA: 0x1D7C420 Offset: 0x1D7C420
        public bool CanTraderAffordCost(int cost)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D7C45C;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D7C45C;
            }
            if (MEM64(t2 + 0xA8) == 0) {
                x0 = t2;
                goto L_1D7C45C;
            }
            return (MEM32(MEM64(t2 + 0xA8) + 0x160) >= cost ? 1 : 0);
            L_1D7C45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C460 Offset: 0x1D7C460
        public int GetPlayerCredits()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D7C490;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_Engine(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D7C490;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = MEM64(t2 + 0x4B0);
                goto L_1D7C490;
            }
            return Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t2 + 0x4B0)); // tail call
            L_1D7C490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7B478 Offset: 0x1D7B478
        public int get_BoughtQuantity()
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            return (this.newPlayerQuantity - t1);
        }

        // RVA: 0x1D7C494 Offset: 0x1D7C494
        public float CargoUsageAfterTransfer()
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (this.cargoClass == 0) {
                x0 = t1;
                goto L_1D7C4F0;
            }
            if (this.playerUnit == 0) {
                x0 = t1;
                goto L_1D7C4F0;
            }
            if (MEM64(this.playerUnit + 0x88) == 0) {
                x0 = t1;
                goto L_1D7C4F0;
            }
            if (MEM64(MEM64(this.playerUnit + 0x88) + 0xC8) == 0) {
                x0 = t1;
                goto L_1D7C4F0;
            }
            return t1;
            L_1D7C4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C4F4 Offset: 0x1D7C4F4
        public float CargoUsage01AfterTransfer()
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.CargoUsageAfterTransfer(this);
            if (this.playerUnit == 0) goto L_1D7C538;
            if (MEM64(this.playerUnit + 0x88) == 0) goto L_1D7C538;
            if (MEM64(MEM64(this.playerUnit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.playerUnit + 0x88) + 0xC8);
                goto L_1D7C538;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(MEM64(MEM64(this.playerUnit + 0x88) + 0xC8));
            return x0;
            L_1D7C538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7B494 Offset: 0x1D7B494
        public bool CanBuySell(out string msg)
        {
            if ((*(0x3B09D86) & 1) != 0) {
                x19 = msg;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7B538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Station owner has insufficient cargo space" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient cargo space" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trader does not " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("buy" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sell" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Station owner has insufficient credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient stock" /* string literal */);
            *(0x3B09D86) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7B538:
            MEM64(msg) = 0;
            IL2CPP_WRITE_BARRIER(msg, 0);
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.cargoClass;
                goto L_1D7B560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.cargoClass;
            L_1D7B560:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1D7B728;
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (cond_EQ) goto L_1D7B728;
            t3 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentCostToPlayer(this, (sp + 12));
            if ((t3 & 1) == 0) {
                x21 = (this.newPlayerQuantity - t2);
                goto L_1D7B5C8;
            }
            if ((this.newPlayerQuantity - t2) < 1) {
                x21 = (this.newPlayerQuantity - t2);
                x24 = &slot("Station owner has insufficient credits" /* string literal */);
                goto L_1D7B5FC;
            }
            t4 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetDockQuantity(this);
            if ((this.newPlayerQuantity - t2) <= t4) {
                x0 = t4;
                x21 = (this.newPlayerQuantity - t2);
                x24 = &slot("Station owner has insufficient credits" /* string literal */);
                goto L_1D7B6B4;
            }
            x8 = &slot("Insufficient stock" /* string literal */);
            goto L_1D7B714;
            L_1D7B5C8:
            MEM64(msg) = "Trader does not " /* string literal */;
            IL2CPP_WRITE_BARRIER(msg, "Trader does not " /* string literal */);
            if (x21 < 1) {
                x0 = MEM64(msg);
                goto L_1D7B694;
            }
            x0 = MEM64(msg);
            x8 = &slot("sell" /* string literal */);
            goto L_1D7B69C;
            L_1D7B5FC:
            t5 = Pixelfactor.IP.UI.CargoTradeHelper.DockHasInfiniteOfCurrentCargoClass(this.dockUnit, this.cargoClass);
            if ((t5 & 1) != 0) goto L_1D7B678;
            if (this.dockUnit == 0) {
                x0 = this.dockUnit;
                goto L_1D7B76C;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.dockUnit);
            if (*(0x3B09D98) != 0) {
                x22 = this.cargoClass;
                x23 = t6;
                goto L_1D7B644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x22 = this.cargoClass;
            x23 = t6;
            L_1D7B644:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1D7B65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1D7B65C:
            if (x23 == 0) goto L_1D7B76C;
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CanChangeCargo(x23, x22, (-x21));
            if ((t7 & 1) == 0) goto L_1D7B70C;
            L_1D7B678:
            t8 = Pixelfactor.IP.UI.CargoTradeHelper.DockHasInfiniteOfCurrentCargoClass(this.dockUnit, this.cargoClass);
            if ((t8 & 1) != 0) goto L_1D7B754;
            x1 = 0;
            goto L_1D7B748;
            L_1D7B694:
            x8 = &slot("buy" /* string literal */);
            L_1D7B69C:
            t9 = System.String.Concat(x0, MEM64(x8));
            MEM64(msg) = t9;
            x1 = t9;
            goto L_1D7B720;
            L_1D7B6B4:
            if (this.playerUnit == 0) goto L_1D7B76C;
            if (MEM64(this.playerUnit + 0x88) == 0) goto L_1D7B76C;
            if (MEM64(MEM64(this.playerUnit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.playerUnit + 0x88) + 0xC8);
                goto L_1D7B76C;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CanChangeCargo(MEM64(MEM64(this.playerUnit + 0x88) + 0xC8), this.cargoClass, x21);
            if ((t10 & 1) == 0) goto L_1D7B700;
            t11 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerCredits(this);
            if (t11 >= x21) goto L_1D7B744;
            x8 = &slot("Insufficient credits" /* string literal */);
            goto L_1D7B714;
            L_1D7B700:
            x8 = &slot("Insufficient cargo space" /* string literal */);
            goto L_1D7B714;
            L_1D7B70C:
            x8 = &slot("Station owner has insufficient cargo space" /* string literal */);
            L_1D7B714:
            MEM64(msg) = MEM64(x8);
            x1 = MEM64(x8);
            L_1D7B720:
            IL2CPP_WRITE_BARRIER(msg, x1);
            L_1D7B728:
            x0 = 0;
            L_1D7B72C:
            return x0;
            L_1D7B744:
            x1 = (-x21);
            L_1D7B748:
            t12 = Pixelfactor.IP.UI.CargoTradeItemScreen.CanTraderAffordCost(this, x1);
            if ((t12 & 1) == 0) goto L_1D7B75C;
            L_1D7B754:
            x0 = 1;
            goto L_1D7B72C;
            L_1D7B75C:
            MEM64(msg) = MEM64(x24);
            x1 = MEM64(x24);
            goto L_1D7B720;
            L_1D7B76C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C344 Offset: 0x1D7C344
        public int GetDockQuantity()
        {
            if ((*(0x3B09D87) & 1) != 0) {
                x19 = this;
                goto L_1D7C370;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B09D87) = 1;
            L_1D7C370:
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.DockHasInfiniteOfCurrentCargoClass(this);
            if ((t1 & 1) == 0) goto L_1D7C38C;
            return 0x3e7;
            L_1D7C38C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.cargoClass;
                x20 = this.dockUnit;
                goto L_1D7C3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.cargoClass;
            x20 = this.dockUnit;
            L_1D7C3AC:
            return Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x20, x19); // tail call
        }

        // RVA: 0x1D7C53C Offset: 0x1D7C53C
        private bool DockHasInfiniteOfCurrentCargoClass()
        {
            if (this.dockUnit == 0) {
                x0 = this;
                goto L_1D7C56C;
            }
            if (MEM64(this.dockUnit + 0x88) == 0) goto L_1D7C56C;
            if (MEM64(MEM64(this.dockUnit + 0x88) + 0x198) == 0) goto L_1D7C56C;
            return Pixelfactor.IP.Engine.CargoTrader.HasInfiniteOf(MEM64(MEM64(this.dockUnit + 0x88) + 0x198), this.cargoClass); // tail call
            L_1D7C56C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C570 Offset: 0x1D7C570
        public int GetTotalQuantity()
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetDockQuantity(this);
            return (t2 + t1);
        }

        // RVA: 0x1D7B114 Offset: 0x1D7B114
        public int GetPlayerQuantity()
        {
            return Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass); // tail call
        }

        // RVA: 0x1D7C5A0 Offset: 0x1D7C5A0
        public int GetPlayerQuantity(CargoClass c)
        {
            if ((*(0x3B09D88) & 1) != 0) {
                x1 = c;
                x19 = c;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7C5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D88) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7C5DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.playerUnit;
                goto L_1D7C5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.playerUnit;
            L_1D7C5F0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1D7C630;
            if (this.playerUnit == 0) {
                x0 = this.playerUnit;
                goto L_1D7C644;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.playerUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D7C644;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t2, c); // tail call
            L_1D7C630:
            return 0;
            L_1D7C644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C648 Offset: 0x1D7C648
        public int GetMaxSellable()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D7C674;
            }
            Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t1);
            return Pixelfactor.IP.UI.CargoTradeHelper.GetMaxSellable(x0, this.dockUnit, this.cargoClass); // tail call
            L_1D7C674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C678 Offset: 0x1D7C678
        public void BuySell()
        {
            if ((*(0x3B09D89) & 1) != 0) {
                x19 = this;
                goto L_1D7C6C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Playing buying / selling: " /* string literal */);
            *(0x3B09D89) = 1;
            L_1D7C6C0:
            local_c = 0;
            local_18 = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.CanBuySell(this, (sp + 0x18));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D7C738;
            }
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1D7C6F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1D7C6F0:
            local_c = 0;
            Pixelfactor.IP.UI.CargoTradeItemScreen.GetCurrentCostToPlayer(this, (sp + 12));
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            Pixelfactor.IP.UI.CargoTradeHelper.DoTransferToPlayerAndExchangeCredits(this.playerUnit, this.dockUnit, this.cargoClass, (this.newPlayerQuantity - t2), 0);
            Pixelfactor.IP.UI.CargoTradeItemScreen.OnBuyOrSell(this);
            goto L_1D7C794;
            L_1D7C738:
            if (0 == 0) goto L_1D7C794;
            if (*(0x3B067FC) != 0) goto L_1D7C760;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1D7C760:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1D7C7A4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1D7C7A4;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), 0, 0, 0);
            L_1D7C794:
            return;
            L_1D7C7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C7A8 Offset: 0x1D7C7A8
        private void OnBuyOrSell()
        {
            if ((*(0x3B09D8A) & 1) != 0) {
                x19 = this;
                goto L_1D7C7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D8A) = 1;
            L_1D7C7D4:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D7C85C;
            }
            Pixelfactor.IP.UI.DockUI.PlayBuySellBeep(t1);
            Pixelfactor.IP.UI.CargoTradeItemScreen.ResetPlayerQuantity(this);
            Pixelfactor.IP.UI.CargoTradeItemScreen.ResetSliderPosition(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.playerUnit;
                goto L_1D7C824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.playerUnit;
            L_1D7C824:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D7C850;
            if (this.playerUnit == 0) {
                x0 = this.playerUnit;
                goto L_1D7C85C;
            }
            Pixelfactor.IP.Engine.Unit.TryPlayCargoDoorAudio(this.playerUnit); // tail call
            return;
            L_1D7C850:
            return;
            L_1D7C85C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C860 Offset: 0x1D7C860
        public bool CanSellMax()
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetMaxSellable(this);
            return (t1 > 0 ? 1 : 0);
        }

        // RVA: 0x1D7C878 Offset: 0x1D7C878
        public void SellMax()
        {
            Pixelfactor.IP.UI.CargoTradeHelper.SellMax(this.playerUnit, this.dockUnit, this.cargoClass);
            Pixelfactor.IP.UI.CargoTradeItemScreen.OnBuyOrSell(this); // tail call
            return;
        }

        // RVA: 0x1D7C89C Offset: 0x1D7C89C
        public void BuyMax()
        {
            Pixelfactor.IP.UI.CargoTradeHelper.BuyMax(this.playerUnit, this.dockUnit, this.cargoClass);
            Pixelfactor.IP.UI.CargoTradeItemScreen.OnBuyOrSell(this); // tail call
            return;
        }

        // RVA: 0x1D7C8C0 Offset: 0x1D7C8C0
        protected override void awake()
        {
            if ((*(0x3B09D8B) & 1) != 0) {
                x19 = this;
                goto L_1D7C9A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.AddCargo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.BuyMax()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.BuySell()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.NextCargo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.PreviousCargo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.QuantitySlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.RemoveCargo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.SellMax()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.ShowCargoInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.ShowPrices()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CargoTradeScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OfType<CargoTradeScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B09D8B) = 1;
            L_1D7C9A4:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.BuyMaxButton == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.BuyMax()));
            if (MEM64(this.BuyMaxButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyMaxButton + 0xF8), x0);
            if (this.BuySellButton == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.BuySell()));
            if (MEM64(this.BuySellButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuySellButton + 0xF8), x0);
            if (this.SellMaxButton == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.SellMax()));
            if (MEM64(this.SellMaxButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SellMaxButton + 0xF8), x0);
            if (this.QuantitySlider == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.QuantitySlider_ValueChanged()));
            if (MEM64(this.QuantitySlider + 0x120) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.QuantitySlider + 0x120), x0);
            if (this.ShowPricesButton == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.ShowPrices()));
            if (MEM64(this.ShowPricesButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShowPricesButton + 0xF8), x0);
            if (this.InfoButton == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.ShowCargoInfo()));
            if (MEM64(this.InfoButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InfoButton + 0xF8), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.NextCargoButton;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D7CB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.NextCargoButton;
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D7CB94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D7CBF0;
            if (this.NextCargoButton == 0) {
                x0 = t1;
                goto L_1D7CD70;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.NextCargo()));
            if (MEM64(this.NextCargoButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NextCargoButton + 0xF8), x0);
            L_1D7CBF0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.PreviousCargoButton;
                goto L_1D7CC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.PreviousCargoButton;
            L_1D7CC04:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D7CC60;
            }
            if (this.PreviousCargoButton == 0) {
                x0 = t2;
                goto L_1D7CD70;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.PreviousCargo()));
            if (MEM64(this.PreviousCargoButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PreviousCargoButton + 0xF8), x0);
            L_1D7CC60:
            if (this.AddCargoButton == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.AddCargo()));
            if (MEM64(this.AddCargoButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AddCargoButton + 0xF8), x0);
            if (this.RemoveCargoButton == 0) goto L_1D7CD70;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoTradeItemScreen.RemoveCargo()));
            if (MEM64(this.RemoveCargoButton + 0xF8) == 0) goto L_1D7CD70;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveCargoButton + 0xF8), x0);
            if (*(0x3B067FC) != 0) goto L_1D7CD10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1D7CD10:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1D7CD70;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) goto L_1D7CD70;
            t3 = System.Linq.Enumerable.OfType<object>(MEM64(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) + 0x48));
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(t3);
            this.tradeMenu = t4;
            IL2CPP_WRITE_BARRIER((this + 0x1a0), t4); // tail call
            return;
            L_1D7CD70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7CD74 Offset: 0x1D7CD74
        protected override void update()
        {
            if ((*(0x3B09D8C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7CDA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D8C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7CDA8:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7CDC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.cargoClass;
            L_1D7CDC8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D7CEF4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.tradeMenu;
                goto L_1D7CDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.tradeMenu;
            L_1D7CDF0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D7CEF4;
            Pixelfactor.IP.UI.CargoTradeItemScreen.RefreshCargoUsageSlider(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BuyMaxButton;
                goto L_1D7CE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BuyMaxButton;
            L_1D7CE20:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D7CE60;
            t4 = Pixelfactor.IP.UI.CargoTradeHelper.GetMaxBuyable(this.playerUnit, this.dockUnit, this.cargoClass);
            if (this.BuyMaxButton == 0) {
                x0 = t4;
                goto L_1D7CF00;
            }
            UnityEngine.UI.Selectable.set_interactable(this.BuyMaxButton, (t4 > 0 ? 1 : 0));
            L_1D7CE60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SellMaxButton;
                goto L_1D7CE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SellMaxButton;
            L_1D7CE74:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1D7CEAC;
            t6 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetMaxSellable(this);
            if (this.SellMaxButton == 0) {
                x0 = t6;
                goto L_1D7CF00;
            }
            UnityEngine.UI.Selectable.set_interactable(this.SellMaxButton, (t6 > 0 ? 1 : 0));
            L_1D7CEAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7CEC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.cargoClass;
            L_1D7CEC0:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1D7CEF4;
            Pixelfactor.IP.UI.CargoTradeItemScreen.RefreshBuySellPrices(this);
            Pixelfactor.IP.UI.CargoTradeItemScreen.RefreshBuySellButtonState(this);
            Pixelfactor.IP.UI.CargoTradeItemScreen.RefreshQuantityAndCost(this); // tail call
            return;
            L_1D7CEF4:
            return;
            L_1D7CF00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7D1A8 Offset: 0x1D7D1A8
        protected override void onEnable()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            Pixelfactor.IP.UI.CargoTradeItemScreen.ResetSliderPosition(this); // tail call
            return;
        }

        // RVA: 0x1D7D1C4 Offset: 0x1D7D1C4
        protected override void refresh()
        {
            if ((*(0x3B09D8D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7D1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D8D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7D1F8:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7D218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1D7D218:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D7D278;
            Pixelfactor.IP.UI.CargoTradeItemScreen.RefreshItemNames(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D7D284;
            }
            if (MEM64(t2 + 0x210) == 0) {
                x0 = MEM64(t2 + 0x210);
                goto L_1D7D284;
            }
            t3 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(t2 + 0x210), this.cargoClass);
            if (this.CargoIconImage == 0) {
                x0 = t3;
                goto L_1D7D284;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoIconImage, t3); // tail call
            return;
            L_1D7D278:
            return;
            L_1D7D284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7D39C Offset: 0x1D7D39C
        protected override void onDestroy()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDestroy(this);
            Pixelfactor.IP.UI.CargoTradeItemScreen.set_DockedUnit(this, 0);
            Pixelfactor.IP.UI.CargoTradeItemScreen.set_DockUnit(this, 0); // tail call
            return;
        }

        // RVA: 0x1D7AE84 Offset: 0x1D7AE84
        private void ResetPlayerQuantity()
        {
            if ((*(0x3B09D8E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7AEB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D8E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7AEB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7AECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1D7AECC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D7AF04;
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (this.newPlayerQuantity == t2) goto L_1D7AF10;
            this.newPlayerQuantity = (t2 & ~ t2);
            goto L_1D7AF10;
            L_1D7AF04:
            if (this.newPlayerQuantity == 0) goto L_1D7AF10;
            this.newPlayerQuantity = 0;
            L_1D7AF10:
            return;
        }

        // RVA: 0x1D7D3C8 Offset: 0x1D7D3C8
        private void QuantitySlider_ValueChanged(float delta)
        {
            if (this.isSettingSliderManually != 0) goto L_1D7D3F0;
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetSliderCurrentQuantity(this);
            if (this.newPlayerQuantity == t1) goto L_1D7D3F0;
            this.newPlayerQuantity = (t1 & ~ t1);
            L_1D7D3F0:
            return;
        }

        // RVA: 0x1D7D3F8 Offset: 0x1D7D3F8
        private void RemoveCargo()
        {
            this.newPlayerQuantity = ((this.newPlayerQuantity - 1) & ~ (this.newPlayerQuantity - 1));
            Pixelfactor.IP.UI.CargoTradeItemScreen.ResetSliderPosition(this); // tail call
            return;
        }

        // RVA: 0x1D7D40C Offset: 0x1D7D40C
        private void AddCargo()
        {
            this.newPlayerQuantity = ((this.newPlayerQuantity + 1) & ~ (this.newPlayerQuantity + 1));
            Pixelfactor.IP.UI.CargoTradeItemScreen.ResetSliderPosition(this); // tail call
            return;
        }

        // RVA: 0x1D7D420 Offset: 0x1D7D420
        private void PreviousCargo()
        {
            Pixelfactor.IP.UI.CargoTradeItemScreen.SwitchCargo(this, -1); // tail call
            return;
        }

        // RVA: 0x1D7D428 Offset: 0x1D7D428
        private void NextCargo()
        {
            Pixelfactor.IP.UI.CargoTradeItemScreen.SwitchCargo(this, 1); // tail call
            return;
        }

        // RVA: 0x1D7D430 Offset: 0x1D7D430
        private void ShowCargoInfo()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D7D45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1D7D45C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1D7D48C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.cargoClass); // tail call
            return;
            L_1D7D48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7D490 Offset: 0x1D7D490
        private void ShowPrices()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D7D4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1D7D4BC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1D7D4EC;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPricesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.cargoClass); // tail call
            return;
            L_1D7D4EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7D4F0 Offset: 0x1D7D4F0
        private float GetSliderPosition()
        {
            if ((*(0x3B09D8F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7D528;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D8F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7D528:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7D53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1D7D53C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                f8 = ?;
                x0 = t1;
                goto L_1D7D5D4;
            }
            t2 = Pixelfactor.IP.UI.CargoTradeHelper.GetMaxPlayerQuantityIgnoreCredits(this.playerUnit, this.dockUnit, this.cargoClass);
            t3 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (cond_EQ) {
                f8 = ?;
                x0 = t3;
                goto L_1D7D5D4;
            }
            if (cond_LE) {
                x0 = t3;
                x9 = this.newPlayerQuantity;
                goto L_1D7D5B8;
            }
            if (cond_LE) {
                f8 = ?;
                x0 = t3;
                goto L_1D7D5D4;
            }
            t4 = powf(((float)((this.newPlayerQuantity - t3)) / (float)((t2 - t3))), (? / this.QuantitySliderPower));
            f8 = ((t4 * ?) + ?);
            goto L_1D7D5D4;
            L_1D7D5B8:
            t5 = powf(((float)(x9) / (float)(x0)), this.QuantitySliderPower);
            f8 = (t5 * ?);
            L_1D7D5D4:
            return x0;
        }

        // RVA: 0x1D7AF64 Offset: 0x1D7AF64
        private void RefreshVolumeLabel()
        {
            if ((*(0x3B09D90) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7AFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:0.0}" /* string literal */);
            *(0x3B09D90) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7AFC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1D7AFD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1D7AFD4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = this.VolumeText;
                goto L_1D7B058;
            }
            if (this.cargoClass == 0) {
                x0 = t1;
                goto L_1D7B088;
            }
            local_c = MEM32(this.cargoClass + 0x64);
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0:0.0}" /* string literal */, x0);
            if (this.VolumeText == 0) {
                x0 = t2;
                goto L_1D7B088;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.VolumeText) + 0x5E8))(this.VolumeText, t2, MEM64(MEM64(this.VolumeText) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_1D7B058:
            if (x20 == 0) goto L_1D7B088;
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_1D7B088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7AF1C Offset: 0x1D7AF1C
        private void ResetSliderPosition()
        {
            this.isSettingSliderManually = 1;
            Pixelfactor.IP.UI.CargoTradeItemScreen.GetSliderPosition(this);
            if (this.QuantitySlider == 0) goto L_1D7AF60;
            t1 = INDIRECT_CALL(MEM64(MEM64(this.QuantitySlider) + 0x428))(this.QuantitySlider, MEM64(MEM64(this.QuantitySlider) + 0x430), x2, x3, x4, x5, x6, x7);
            this.isSettingSliderManually = 0;
            return;
            L_1D7AF60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7D288 Offset: 0x1D7D288
        private void RefreshItemNames()
        {
            if ((*(0x3B09D91) & 1) != 0) {
                x19 = this;
                goto L_1D7D2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D91) = 1;
            L_1D7D2B4:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7D340;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.cargoClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7D2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.cargoClass;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7D2E0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D7D340;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CurrentCargoTypeLabel;
                goto L_1D7D308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CurrentCargoTypeLabel;
            L_1D7D308:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D7D38C;
            if (this.cargoClass == 0) {
                x0 = t3;
                goto L_1D7D398;
            }
            if (this.CurrentCargoTypeLabel == 0) {
                x0 = this.CurrentCargoTypeLabel;
                goto L_1D7D398;
            }
            goto L_1D7D380;
            L_1D7D340:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CurrentCargoTypeLabel;
                goto L_1D7D354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CurrentCargoTypeLabel;
            L_1D7D354:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1D7D38C;
            if (this.CurrentCargoTypeLabel == 0) {
                x0 = this.CurrentCargoTypeLabel;
                goto L_1D7D398;
            }
            L_1D7D380:
            goto MEM64(MEM64(this.CurrentCargoTypeLabel) + 0x5E8); // indirect jump / switch
            L_1D7D38C:
            return;
            L_1D7D398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7CF04 Offset: 0x1D7CF04
        private void RefreshBuySellPrices()
        {
            if ((*(0x3B09D92) & 1) != 0) {
                x19 = this;
                goto L_1D7CF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B09D92) = 1;
            L_1D7CF50:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeHelper.GetMaxBuyable(this.playerUnit, this.dockUnit, this.cargoClass);
            if (this.tradeMenu == 0) {
                x0 = t1;
                goto L_1D7D1A4;
            }
            t2 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetBuyPrice(this.tradeMenu, this.cargoClass, t1, (sp + 12));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = this.BuyAllPriceLabel;
                x22 = &slot("-" /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1D7D024;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.BuyAllPriceLabel;
                x21 = this.cargoClass;
                x22 = &slot("-" /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1D7CFB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.BuyAllPriceLabel;
            x21 = this.cargoClass;
            x22 = &slot("-" /* string literal */);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1D7CFB4:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 == 0) {
                x0 = t3;
                goto L_1D7D1A4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t3, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1D7D1A4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetPriceColor(t5, 1, this.cargoClass, 0);
            if (this.BuyAllPriceLabel == 0) {
                x0 = t6;
                goto L_1D7D1A4;
            }
            x0 = this.BuyAllPriceLabel;
            x1 = MEM64(MEM64(this.BuyAllPriceLabel) + 0x2B0);
            x9 = MEM64(MEM64(this.BuyAllPriceLabel) + 0x2A8);
            goto L_1D7D064;
            L_1D7D024:
            if (x20 == 0) goto L_1D7D1A4;
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, MEM64(x22), MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.BuyAllPriceLabel == 0) {
                x0 = this.BuyAllPriceLabel;
                goto L_1D7D1A4;
            }
            x0 = this.BuyAllPriceLabel;
            x1 = MEM64(MEM64(this.BuyAllPriceLabel) + 0x2B0);
            x9 = MEM64(MEM64(this.BuyAllPriceLabel) + 0x2A8);
            L_1D7D064:
            t8 = INDIRECT_CALL(x9)(x0, x1, x2, x3, x4, x5, x6, x7);
            local_8 = 0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.playerUnit;
                x21 = this.cargoClass;
                goto L_1D7D08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.playerUnit;
            x21 = this.cargoClass;
            L_1D7D08C:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x20, x21);
            if (t9 < 1) goto L_1D7D14C;
            if (this.tradeMenu == 0) {
                x0 = this.tradeMenu;
                x2 = t9;
                goto L_1D7D1A4;
            }
            t10 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetSellPrice(this.tradeMenu, this.cargoClass, t9, (sp + 8));
            if ((t10 & 1) == 0) goto L_1D7D14C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.SellAllPriceLabel;
                goto L_1D7D0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.SellAllPriceLabel;
            L_1D7D0DC:
            t11 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 == 0) {
                x0 = t11;
                goto L_1D7D1A4;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t11, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t13 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_1D7D1A4;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.GetPriceColor(t13, -1, this.cargoClass, 0);
            if (this.SellAllPriceLabel == 0) {
                x0 = t14;
                goto L_1D7D1A4;
            }
            x0 = this.SellAllPriceLabel;
            x1 = MEM64(MEM64(this.SellAllPriceLabel) + 0x2B0);
            x9 = MEM64(MEM64(this.SellAllPriceLabel) + 0x2A8);
            goto L_1D7D18C;
            L_1D7D14C:
            if (this.SellAllPriceLabel == 0) {
                x0 = this.SellAllPriceLabel;
                goto L_1D7D1A4;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(this.SellAllPriceLabel) + 0x5E8))(this.SellAllPriceLabel, MEM64(x22), MEM64(MEM64(this.SellAllPriceLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.SellAllPriceLabel == 0) {
                x0 = this.SellAllPriceLabel;
                goto L_1D7D1A4;
            }
            x0 = this.SellAllPriceLabel;
            x1 = MEM64(MEM64(this.SellAllPriceLabel) + 0x2B0);
            x9 = MEM64(MEM64(this.SellAllPriceLabel) + 0x2A8);
            L_1D7D18C:
            t16 = INDIRECT_CALL(x9)(x0, x1, x2, x3, x4, x5, x6, x7);
            return;
            L_1D7D1A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7BBA4 Offset: 0x1D7BBA4
        private void RefreshQuantityChangeLabel(int quantityChange)
        {
            if ((*(0x3B09D93) & 1) != 0) {
                x1 = quantityChange;
                x19 = this;
                x21 = quantityChange;
                goto L_1D7BBF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("({0})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("(+{0})" /* string literal */);
            *(0x3B09D93) = 1;
            L_1D7BBF0:
            if (quantityChange == 0) goto L_1D7BC8C;
            if (quantityChange < 1) {
                x20 = this.QuantityChangeLabel;
                x8 = &slot(typeof(int));
                goto L_1D7BCB4;
            }
            local_c = quantityChange;
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("(+{0})" /* string literal */, x0);
            if (this.QuantityChangeLabel == 0) {
                x0 = t1;
                goto L_1D7BD54;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.QuantityChangeLabel) + 0x5E8))(this.QuantityChangeLabel, t1, MEM64(MEM64(this.QuantityChangeLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D7BD54;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D7BD54;
            }
            if (this.QuantityChangeLabel == 0) {
                x0 = t4;
                goto L_1D7BD54;
            }
            x20 = this.QuantityChangeLabel;
            x8 = MEM64(this.QuantityChangeLabel);
            goto L_1D7BD34;
            L_1D7BC8C:
            if (this.QuantityChangeLabel == 0) {
                x0 = this.QuantityChangeLabel;
                goto L_1D7BD54;
            }
            goto MEM64(MEM64(this.QuantityChangeLabel) + 0x5E8); // indirect jump / switch
            L_1D7BCB4:
            local_8 = quantityChange;
            il2cpp_helper_0xB0EA88(MEM64(x8));
            t5 = System.String.Format("({0})" /* string literal */, x0);
            if (x20 == 0) {
                x0 = t5;
                goto L_1D7BD54;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t5, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1D7BD54;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1D7BD54;
            }
            if (this.QuantityChangeLabel == 0) {
                x0 = t8;
                goto L_1D7BD54;
            }
            x20 = this.QuantityChangeLabel;
            x8 = MEM64(this.QuantityChangeLabel);
            L_1D7BD34:
            t9 = INDIRECT_CALL(MEM64(x8 + 0x2A8))(x20, MEM64(x8 + 0x2B0), x2, x3, x4, x5, x6, x7);
            return;
            L_1D7BD54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7C310 Offset: 0x1D7C310
        private float GetSliderValueNormalized()
        {
            if (this.QuantitySlider == 0) {
                x0 = this.QuantitySlider;
                goto L_1D7C340;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.QuantitySlider) + 0x418))(this.QuantitySlider, MEM64(MEM64(this.QuantitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            return t1;
            L_1D7C340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7BD74 Offset: 0x1D7BD74
        private bool GetCurrentPrice(out int price)
        {
            t1 = Pixelfactor.IP.UI.CargoTradeItemScreen.GetPlayerQuantity(this, this.cargoClass);
            if (*(0x3B09D98) != 0) {
                x19 = price;
                x20 = this;
                x21 = t1;
                x22 = this.newPlayerQuantity;
                goto L_1D7BDBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x21 = t1;
            x22 = this.newPlayerQuantity;
            L_1D7BDBC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = (x22 - x21);
                goto L_1D7BDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = (x22 - x21);
            L_1D7BDD8:
            t2 = Pixelfactor.IP.UI.CargoTradeItemScreen.get_IsBuying(this);
            if (this.tradeMenu == 0) {
                x0 = t2;
                goto L_1D7BE38;
            }
            if ((t2 & 1) == 0) {
                x21 = (x21 < 0 ? -x21 : x21);
                x8 = this.tradeMenu;
                goto L_1D7BE18;
            }
            return Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetBuyPrice(this.tradeMenu, this.cargoClass, (x21 < 0 ? -x21 : x21), price); // tail call
            L_1D7BE18:
            return Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetSellPrice(x8, this.cargoClass, x21, price); // tail call
            L_1D7BE38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7D5E8 Offset: 0x1D7D5E8
        public void .ctor()
        {
            this.QuantitySliderPower = 0x40000000;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
