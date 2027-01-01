// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTrade
// TypeDefIndex: 817
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTrade
{
    public class TradeMenuCargoItem : ScrollListItem<CargoClass>
    {
        // ---- Fields ----
        public Image CargoImage; // 0x38
        public Text CargoItemNameLabel; // 0x40
        public Text CompatibleEquipmentLabel; // 0x48
        public Text DockCargoAmountLabel; // 0x50
        public Text PlayerCargoAmountLabel; // 0x58
        public TradePriceDisplay BuyTradePriceDisplay; // 0x60
        public TradePriceDisplay SellTradePriceDisplay; // 0x68
        public BuySellMaxButton BuyMaxButton; // 0x70
        public BuySellMaxButton SellMaxButton; // 0x78

        // ---- Methods ----

        // RVA: 0x1E9C4F4 Offset: 0x1E9C4F4
        public CargoTradeScreen get_TradeUI()
        {
            if ((*(0x3B0A67C) & 1) != 0) {
                x19 = this;
                goto L_1E9C52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TradeItemListUI));
            *(0x3B0A67C) = 1;
            L_1E9C52C:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1E9C57C;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.TradeItemListUI) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.TradeItemListUI);
                goto L_1E9C578;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.TradeItemListUI) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.TradeItemListUI)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.TradeItemListUI);
                goto L_1E9C578;
            }
            return MEM64(MEM64(this + 0x20) + 0xF8);
            L_1E9C578:
            il2cpp_helper_0xB0EE7C(x0);
            L_1E9C57C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C580 Offset: 0x1E9C580
        public override void OnActiveInList()
        {
            if ((*(0x3B0A67D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.OnActiveInList()));
                goto L_1E9C5B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.OnActiveInList()));
            *(0x3B0A67D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.OnActiveInList()));
            L_1E9C5B4:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnActiveInList(this);
            if (this.BuyTradePriceDisplay == 0) {
                x0 = this.BuyTradePriceDisplay;
                goto L_1E9C5E8;
            }
            Pixelfactor.IP.UI.TradePriceDisplay.ResetCachedPrice(this.BuyTradePriceDisplay);
            if (this.SellTradePriceDisplay == 0) {
                x0 = this.SellTradePriceDisplay;
                goto L_1E9C5E8;
            }
            Pixelfactor.IP.UI.TradePriceDisplay.ResetCachedPrice(this.SellTradePriceDisplay); // tail call
            return;
            L_1E9C5E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C5EC Offset: 0x1E9C5EC
        public override void Refresh()
        {
            if ((*(0x3B0A67E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.Refresh()));
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1E9C654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A67E) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.Refresh()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1E9C654:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E9C674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(this + 0x18);
            L_1E9C674:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9C870;
            t2 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E9C8DC;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E9C8DC;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = MEM64(t3 + 0x4B0);
                goto L_1E9C8DC;
            }
            t4 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t3 + 0x4B0));
            t5 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E9C8DC;
            }
            if (MEM64(t5 + 0x108) == 0) {
                x0 = t5;
                goto L_1E9C8DC;
            }
            t6 = UnityEngine.Component.GetComponent<object>(MEM64(t5 + 0x108));
            if (this.SellMaxButton == 0) {
                x0 = t6;
                goto L_1E9C8DC;
            }
            MEM64(this.SellMaxButton + 0x20) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER((this.SellMaxButton + 0x20), MEM64(this + 0x18));
            if (this.BuyMaxButton == 0) goto L_1E9C8DC;
            MEM64(this.BuyMaxButton + 0x20) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER((this.BuyMaxButton + 0x20), MEM64(this + 0x18));
            if (this.SellMaxButton == 0) {
                x0 = this.SellMaxButton;
                goto L_1E9C8DC;
            }
            MEM64(this.SellMaxButton + 0x28) = MEM64(t5 + 0x108);
            IL2CPP_WRITE_BARRIER((this.SellMaxButton + 0x28), MEM64(t5 + 0x108));
            if (this.BuyMaxButton == 0) goto L_1E9C8DC;
            MEM64(this.BuyMaxButton + 0x28) = MEM64(t5 + 0x108);
            IL2CPP_WRITE_BARRIER((this.BuyMaxButton + 0x28), MEM64(t5 + 0x108));
            t7 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E9C8DC;
            }
            if (this.SellMaxButton == 0) {
                x0 = t7;
                goto L_1E9C8DC;
            }
            MEM64(this.SellMaxButton + 0x30) = MEM64(t7 + 0x100);
            IL2CPP_WRITE_BARRIER((this.SellMaxButton + 0x30), MEM64(t7 + 0x100));
            if (this.BuyMaxButton == 0) goto L_1E9C8DC;
            MEM64(this.BuyMaxButton + 0x30) = MEM64(t7 + 0x100);
            IL2CPP_WRITE_BARRIER((this.BuyMaxButton + 0x30), MEM64(t7 + 0x100));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t4;
                x21 = t6;
                x22 = this.CompatibleEquipmentLabel;
                goto L_1E9C790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t4;
            x21 = t6;
            x22 = this.CompatibleEquipmentLabel;
            L_1E9C790:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) goto L_1E9C7E0;
            if (this.CompatibleEquipmentLabel == 0) {
                x0 = this.CompatibleEquipmentLabel;
                goto L_1E9C8DC;
            }
            t9 = UnityEngine.Component.get_gameObject(this.CompatibleEquipmentLabel);
            t10 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E9C8DC;
            }
            t11 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.IsCargoClassCompatible(t10, MEM64(this + 0x18));
            if (t9 == 0) {
                x0 = t11;
                goto L_1E9C8DC;
            }
            UnityEngine.GameObject.SetActive(t9, (t11 & 1));
            L_1E9C7E0:
            Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.RefreshPrices(this, x21, x20);
            if (MEM64(this + 0x18) == 0) goto L_1E9C8DC;
            if (this.CargoItemNameLabel == 0) {
                x0 = this.CargoItemNameLabel;
                goto L_1E9C8DC;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.CargoItemNameLabel) + 0x5E8))(this.CargoItemNameLabel, MEM64(MEM64(this + 0x18) + 0x30), MEM64(MEM64(this.CargoItemNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.RefreshCargoCounts(this);
            t13 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E9C8DC;
            }
            t14 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t13);
            if (t14 == 0) {
                x0 = t14;
                goto L_1E9C8DC;
            }
            if (MEM64(t14 + 0x210) == 0) {
                x0 = MEM64(t14 + 0x210);
                goto L_1E9C8DC;
            }
            t15 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(t14 + 0x210), MEM64(this + 0x18));
            if (this.CargoImage == 0) {
                x0 = t15;
                goto L_1E9C8DC;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoImage, t15); // tail call
            return;
            L_1E9C870:
            if (this.DockCargoAmountLabel == 0) {
                x0 = this.DockCargoAmountLabel;
                goto L_1E9C8DC;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(this.DockCargoAmountLabel) + 0x5E8))(this.DockCargoAmountLabel, "-" /* string literal */, MEM64(MEM64(this.DockCargoAmountLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.CargoItemNameLabel == 0) {
                x0 = this.CargoItemNameLabel;
                goto L_1E9C8DC;
            }
            t17 = INDIRECT_CALL(MEM64(MEM64(this.CargoItemNameLabel) + 0x5E8))(this.CargoItemNameLabel, 0, MEM64(MEM64(this.CargoItemNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.PlayerCargoAmountLabel == 0) {
                x0 = this.PlayerCargoAmountLabel;
                goto L_1E9C8DC;
            }
            goto MEM64(MEM64(this.PlayerCargoAmountLabel) + 0x5E8); // indirect jump / switch
            L_1E9C8DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C974 Offset: 0x1E9C974
        private void RefreshCargoCounts()
        {
            if ((*(0x3B0A67F) & 1) != 0) {
                x19 = this;
                goto L_1E9C9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A67F) = 1;
            L_1E9C9A0:
            local_c = 0;
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9CA7C;
            }
            if (MEM64(t1 + 0x108) == 0) {
                x0 = t1;
                goto L_1E9CA7C;
            }
            if (MEM64(MEM64(t1 + 0x108) + 0x88) == 0) {
                x0 = t1;
                goto L_1E9CA7C;
            }
            if (MEM64(MEM64(MEM64(t1 + 0x108) + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(MEM64(t1 + 0x108) + 0x88) + 0x198);
                goto L_1E9CA7C;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.GetCargoCountStr(MEM64(MEM64(MEM64(t1 + 0x108) + 0x88) + 0x198), MEM64(this + 0x18));
            if (this.DockCargoAmountLabel == 0) {
                x0 = t2;
                goto L_1E9CA7C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.DockCargoAmountLabel) + 0x5E8))(this.DockCargoAmountLabel, t2, MEM64(MEM64(this.DockCargoAmountLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E9CA7C;
            }
            if (MEM64(t4 + 0x100) == 0) {
                x0 = MEM64(t4 + 0x100);
                goto L_1E9CA7C;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(t4 + 0x100));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E9CA7C;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t5, MEM64(this + 0x18));
            local_c = t6;
            if (t6 < 1) {
                x0 = t6;
                x19 = this.PlayerCargoAmountLabel;
                goto L_1E9CA4C;
            }
            t7 = System.Int32.ToString((sp + 12));
            if (this.PlayerCargoAmountLabel == 0) {
                x0 = t7;
                goto L_1E9CA7C;
            }
            x1 = t7;
            x19 = this.PlayerCargoAmountLabel;
            x8 = MEM64(this.PlayerCargoAmountLabel);
            goto L_1E9CA60;
            L_1E9CA4C:
            if (x19 == 0) goto L_1E9CA7C;
            x1 = "-" /* string literal */;
            x8 = MEM64(x19);
            L_1E9CA60:
            t8 = INDIRECT_CALL(MEM64(x8 + 0x5E8))(x19, x1, MEM64(x8 + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_1E9CA7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9C8E0 Offset: 0x1E9C8E0
        private void RefreshPrices(CargoTrader trader, Faction playerFaction)
        {
            if (this.BuyTradePriceDisplay == 0) {
                x0 = this.BuyTradePriceDisplay;
                x1 = trader;
                x2 = playerFaction;
                goto L_1E9C970;
            }
            MEM64(this.BuyTradePriceDisplay + 0x40) = trader;
            IL2CPP_WRITE_BARRIER((this.BuyTradePriceDisplay + 0x40), trader);
            if (this.BuyTradePriceDisplay == 0) {
                x0 = this.BuyTradePriceDisplay;
                goto L_1E9C970;
            }
            MEM64(this.BuyTradePriceDisplay + 0x48) = playerFaction;
            IL2CPP_WRITE_BARRIER((this.BuyTradePriceDisplay + 0x48), playerFaction);
            if (this.BuyTradePriceDisplay == 0) {
                x0 = this.BuyTradePriceDisplay;
                goto L_1E9C970;
            }
            MEM64(this.BuyTradePriceDisplay + 0x50) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER((this.BuyTradePriceDisplay + 0x50), MEM64(this + 0x18));
            if (this.SellTradePriceDisplay == 0) {
                x0 = this.SellTradePriceDisplay;
                goto L_1E9C970;
            }
            MEM64(this.SellTradePriceDisplay + 0x40) = trader;
            IL2CPP_WRITE_BARRIER((this.SellTradePriceDisplay + 0x40), trader);
            if (this.SellTradePriceDisplay == 0) {
                x0 = this.SellTradePriceDisplay;
                goto L_1E9C970;
            }
            MEM64(this.SellTradePriceDisplay + 0x48) = playerFaction;
            IL2CPP_WRITE_BARRIER((this.SellTradePriceDisplay + 0x48), playerFaction);
            if (this.SellTradePriceDisplay == 0) {
                x0 = this.SellTradePriceDisplay;
                goto L_1E9C970;
            }
            MEM64(this.SellTradePriceDisplay + 0x50) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER((this.SellTradePriceDisplay + 0x50), MEM64(this + 0x18)); // tail call
            return;
            L_1E9C970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9CA80 Offset: 0x1E9CA80
        private void Update()
        {
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        // RVA: 0x1E9CA8C Offset: 0x1E9CA8C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0A680) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.OnButtonClick()));
                goto L_1E9CAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.OnButtonClick()));
            *(0x3B0A680) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>.OnButtonClick()));
            L_1E9CAC0:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnButtonClick(this);
        }

        // RVA: 0x1E9CADC Offset: 0x1E9CADC
        public void TryShowItem()
        {
            if ((*(0x3B0A681) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9CB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A681) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9CB10:
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E9CB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E9CB30:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9CBBC;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1E9CB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E9CB64:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E9CBC8;
            t3 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E9CBC8;
            }
            t4 = Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuCargoItem.get_TradeUI(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E9CBC8;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoTradeItemScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t3 + 0x100), MEM64(t4 + 0x108), MEM64(this + 0x18)); // tail call
            return;
            L_1E9CBBC:
            return;
            L_1E9CBC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9CBCC Offset: 0x1E9CBCC
        public void .ctor()
        {
            if ((*(0x3B0A682) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>..ctor()));
                goto L_1E9CC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>..ctor()));
            *(0x3B0A682) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoClass>..ctor()));
            L_1E9CC00:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
