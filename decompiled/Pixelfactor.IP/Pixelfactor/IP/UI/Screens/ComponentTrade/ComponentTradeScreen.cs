// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ComponentTrade
// TypeDefIndex: 807
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ComponentTrade
{
    public class ComponentTradeScreen : EngineScreen
    {
        // ---- Fields ----
        public Button CancelUpgradeButton; // 0xB8
        public bool InstantInstall; // 0xC0
        public bool IgnoreCost; // 0xC1
        public bool IgnoreCompatibility; // 0xC2
        public GameObject BayDetailsRoot; // 0xC8
        private Unit unit; // 0xD0
        public Unit DockUnit; // 0xD8
        public ComponentTradeBayList BayList; // 0xE0
        private UnitComponentTrader componentTrader; // 0xE8
        public Button BuyButton; // 0xF0
        public Text BuyCostLabel; // 0xF8
        public GameObject BuyRoot; // 0x100
        public Text ComponentBayLabel; // 0x108
        private ComponentBay currentBay; // 0x110
        public string IncompatibleLimitReachedText; // 0x118
        public string IncompatibleRatingText; // 0x120
        public Button InstalledItemInfoButton; // 0x128
        public Text InstalledLabel; // 0x130
        public ComponentTradeItemList AvailableComponentsList; // 0x138
        public GameObject SelectedComponentRoot; // 0x140
        public Button SelectedItemInfoButton; // 0x148
        public Text SelectedLabel; // 0x150
        public Button SellButton; // 0x158
        public Text SellPriceLabel; // 0x160
        public GameObject SellRoot; // 0x168
        public Transform SellCostRoot; // 0x170
        public Transform BuyCostRoot; // 0x178
        public Text Title; // 0x180

        // ---- Methods ----

        // RVA: 0x1E97460 Offset: 0x1E97460
        public Faction get_DockFaction()
        {
            if ((*(0x3B0A638) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E97494;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A638) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E97494:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DockUnit;
                goto L_1E974A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DockUnit;
            L_1E974A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1E974D0;
            }
            if (this.DockUnit == 0) {
                x0 = 0;
                goto L_1E974DC;
            }
            x0 = MEM64(this.DockUnit + 0xA8);
            L_1E974D0:
            return x0;
            L_1E974DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E974E0 Offset: 0x1E974E0
        public UnitComponentTrader get_ComponentTrader()
        {
            return this.componentTrader;
        }

        // RVA: 0x1E974E8 Offset: 0x1E974E8
        public void set_ComponentTrader(UnitComponentTrader value)
        {
            if ((*(0x3B0A639) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E97524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A639) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E97524:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xE8);
                x21 = this.componentTrader;
                goto L_1E97538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xE8);
            x21 = this.componentTrader;
            L_1E97538:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E97568;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1E97568:
            return;
        }

        // RVA: 0x1E97578 Offset: 0x1E97578
        public ComponentBay get_CurrentBay()
        {
            return this.currentBay;
        }

        // RVA: 0x1E97580 Offset: 0x1E97580
        public void set_CurrentBay(ComponentBay value)
        {
            if ((*(0x3B0A63A) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E975BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A63A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E975BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.currentBay;
                goto L_1E975D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.currentBay;
            L_1E975D0:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E9760C;
            this.currentBay = value;
            IL2CPP_WRITE_BARRIER((this + 0x110), value);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.set_CurrentComponentClass(this, 0); // tail call
            return;
            L_1E9760C:
            return;
        }

        // RVA: 0x1E97674 Offset: 0x1E97674
        public ComponentClass get_CurrentComponentClass()
        {
            if ((*(0x3B0A63B) & 1) != 0) {
                x19 = this;
                goto L_1E976A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A63B) = 1;
            L_1E976A0:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E976C0;
            }
            return Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList); // tail call
            L_1E976C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9761C Offset: 0x1E9761C
        public void set_CurrentComponentClass(ComponentClass value)
        {
            if ((*(0x3B0A63C) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                goto L_1E9764C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.set_FirstSelectedItem()));
            *(0x3B0A63C) = 1;
            L_1E9764C:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E97670;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.AvailableComponentsList, value); // tail call
            return;
            L_1E97670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E96AEC Offset: 0x1E96AEC
        public int GetBuyPrice(ComponentClass componentClass)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t2 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.get_DockFaction(this);
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E96B54;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t3);
            return Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassSaleCost(t1, componentClass, t2, t4); // tail call
            L_1E96B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E976C4 Offset: 0x1E976C4
        public int GetSellPrice(ComponentBase component)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E9772C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t2);
            t4 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.get_DockFaction(this);
            return Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentBuyCost(t1, component, t3, t4); // tail call
            L_1E9772C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97730 Offset: 0x1E97730
        public void BuyComponent()
        {
            if ((*(0x3B0A63D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E97774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A63D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E97774:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E97788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentBay;
            L_1E97788:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9781C;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E9782C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
                goto L_1E977CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            L_1E977CC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E9781C;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E9782C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.BuyNewComponent(this, this.currentBay, t4);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E9781C:
            return;
            L_1E9782C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97944 Offset: 0x1E97944
        private void RefreshIsModified()
        {
            if (this.currentBay == 0) {
                x0 = this;
                goto L_1E97974;
            }
            if (MEM64(this.currentBay + 0x48) == 0) goto L_1E97974;
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateIsModded(MEM64(this.currentBay + 0x48));
            MEM8(MEM64(this.currentBay + 0x48) + 0xA0) = (t1 & 1);
            return;
            L_1E97974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97978 Offset: 0x1E97978
        public bool IsSelectedComponentAffordable()
        {
            if ((*(0x3B0A63E) & 1) != 0) {
                x19 = this;
                goto L_1E979A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A63E) = 1;
            L_1E979A4:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E979D0;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            return Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsComponentAffordable(this, t1); // tail call
            L_1E979D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9735C Offset: 0x1E9735C
        public bool IsComponentAffordable(ComponentClass componentClass)
        {
            if (this.IgnoreCost == 0) {
                x0 = this;
                x1 = componentClass;
                goto L_1E97374;
            }
            x0 = 1;
            goto L_1E973B0;
            L_1E97374:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E973BC;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1E973BC;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t1 + 0x4B0));
            t3 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetInstallCost(x0, componentClass);
            x0 = (t2 >= t3 ? 1 : 0);
            L_1E973B0:
            return x0;
            L_1E973BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97830 Offset: 0x1E97830
        public void BuyNewComponent(ComponentBay bay, ComponentClass componentClass)
        {
            if ((*(0x3B0A63F) & 1) != 0) {
                x19 = componentClass;
                x20 = bay;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot("Player buying component: {0} for bay {1}" /* string literal */);
                goto L_1E97894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Player buying component: {0} for bay {1}" /* string literal */);
            *(0x3B0A63F) = 1;
            x22 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot("Player buying component: {0} for bay {1}" /* string literal */);
            L_1E97894:
            t1 = System.String.Format(MEM64(x24), componentClass, bay);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_1E978C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_1E978C0:
            UnityEngine.Debug.Log(x22, this);
            if (this.InstantInstall != 0) goto L_1E97924;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x22 = this.unit;
                goto L_1E978F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x22 = this.unit;
            L_1E978F4:
            t2 = Pixelfactor.IP.Engine.WorldHelper.ShouldUpgradeComponentsOverTime(x22);
            if ((t2 & 1) == 0) goto L_1E97924;
            return Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.StartNewComponentUpgrade(this, bay, componentClass); // tail call
            L_1E97924:
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.BuyNewComponentInstant(this, bay, componentClass); // tail call
            return;
        }

        // RVA: 0x1E97BB0 Offset: 0x1E97BB0
        private ComponentBayUpgrade StartNewComponentUpgrade(ComponentBay bay, ComponentClass componentClass)
        {
            if ((*(0x3B0A640) & 1) != 0) {
                x0 = this;
                x1 = bay;
                x2 = componentClass;
                x20 = this;
                x21 = componentClass;
                x22 = bay;
                goto L_1E97BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A640) = 1;
            L_1E97BEC:
            if (this.IgnoreCost == 0) goto L_1E97C1C;
            if (bay == 0) goto L_1E97D10;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.StartUpgrade(bay, componentClass);
            if (t1 != 0) {
                x19 = 0;
                x21 = t1;
                x23 = 0;
                goto L_1E97CF4;
            }
            x0 = t1;
            goto L_1E97D10;
            L_1E97C1C:
            if (bay == 0) goto L_1E97D10;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(bay + 0x38);
                goto L_1E97C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(bay + 0x38);
            L_1E97C3C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E97C64;
            t3 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSellPrice(this, MEM64(bay + 0x38));
            x19 = t3;
            goto L_1E97C68;
            L_1E97C64:
            x19 = 0;
            L_1E97C68:
            t4 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetBuyPrice(this, x21);
            t5 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetBuyPrice(this, x21);
            t6 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.StartUpgrade(bay, x21);
            if ((((x19 - t5) >> 31) & 1) == 0) {
                x0 = t6;
                x21 = t6;
                x23 = t4;
                goto L_1E97CF0;
            }
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t8 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E97D10;
            }
            t9 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t8);
            if (t7 == 0) {
                x0 = t9;
                goto L_1E97D10;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterTaxedPlayerTrade(t7, t9, 3, 0, 0, 0, 0);
            x21 = t6;
            x23 = t4;
            L_1E97CF0:
            if (x21 == 0) goto L_1E97D10;
            L_1E97CF4:
            MEM32(x21 + 0x34) = x23;
            MEM32(x21 + 0x38) = x19;
            return x21;
            L_1E97D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97A78 Offset: 0x1E97A78
        private void BuyNewComponentInstant(ComponentBay bay, ComponentClass componentClass)
        {
            if ((*(0x3B0A641) & 1) != 0) {
                x0 = this;
                x1 = bay;
                x19 = this;
                x2 = componentClass;
                x20 = componentClass;
                x23 = bay;
                goto L_1E97AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A641) = 1;
            L_1E97AB4:
            if (bay == 0) goto L_1E97BAC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(bay + 0x38);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1E97AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(bay + 0x38);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1E97AD4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E97B0C;
            t2 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSellPrice(this, MEM64(bay + 0x38));
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SellInstalledComponent(this, bay, 0);
            x22 = t2;
            goto L_1E97B10;
            L_1E97B0C:
            x22 = 0;
            L_1E97B10:
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(bay, componentClass);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E97BAC;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(t3, 1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t3;
                goto L_1E97B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t3;
            L_1E97B44:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E97B70;
            t5 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x278))(x23, x21, MEM64(MEM64(x23) + 0x280), x3, x4, x5, x6, x7);
            L_1E97B70:
            if (this.IgnoreCost != 0) goto L_1E97B94;
            t6 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetBuyPrice(this, componentClass);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.ChangeCreditsAndAddMessage(this, x1, 0, (x22 - t6));
            L_1E97B94:
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshIsModified(this); // tail call
            return;
            L_1E97BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97E18 Offset: 0x1E97E18
        public void ChangeCreditsAndAddMessage(ComponentClass componentClass, bool installed, int creditsChange)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E97E7C;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1E97E7C;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterTaxedPlayerTrade(t1, t3, 3, 0, 0, 0, 0); // tail call
            return;
            L_1E97E7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97D14 Offset: 0x1E97D14
        public bool SellInstalledComponent(ComponentBay bay, bool changeCredits)
        {
            if ((*(0x3B0A642) & 1) != 0) {
                x1 = bay;
                x19 = this;
                x2 = changeCredits;
                x20 = bay;
                x21 = changeCredits;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E97D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A642) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E97D54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E97D64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E97D64:
            t1 = UnityEngine.Object.op_Inequality(bay, 0);
            if ((t1 & 1) == 0) goto L_1E97E00;
            if (bay == 0) {
                x0 = t1;
                goto L_1E97E14;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(bay + 0x38);
                goto L_1E97D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(bay + 0x38);
            L_1E97D90:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1E97E00;
            if ((changeCredits & 1) == 0) goto L_1E97DE0;
            t3 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSellPrice(this, MEM64(bay + 0x38));
            if (MEM64(bay + 0x38) == 0) {
                x0 = t3;
                goto L_1E97E14;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(bay + 0x38)) + 0x178))(MEM64(bay + 0x38), MEM64(MEM64(MEM64(bay + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.ChangeCreditsAndAddMessage(this, x1, 0, t3);
            L_1E97DE0:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.DestroyInstalledComponent(bay, 0);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshIsModified(this);
            x0 = 1;
            goto L_1E97E04;
            L_1E97E00:
            x0 = 0;
            L_1E97E04:
            return x0;
            L_1E97E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97E80 Offset: 0x1E97E80
        public void SellInstalled()
        {
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SellInstalledComponent(this, this.currentBay, (this.IgnoreCost == 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E97EAC Offset: 0x1E97EAC
        public ComponentBay[] GetSelectableBays()
        {
            if ((*(0x3B0A643) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E97EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ComponentBay[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A643) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E97EF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1E97F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1E97F0C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E97F44;
            Pixelfactor.IP.UI.Screens.ShipComponentsHelper.GetUnitVisibleBays(this.unit);
            return System.Linq.Enumerable.ToArray<object>(x0); // tail call
            L_1E97F44:
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.UnitComponents.ComponentBay[])); // tail call
            return x0;
        }

        // RVA: 0x1E97F60 Offset: 0x1E97F60
        public void ChangeComponentBay(int change)
        {
            if ((*(0x3B0A644) & 1) != 0) {
                x1 = change;
                x19 = this;
                x21 = change;
                goto L_1E97F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<ComponentBay>()));
            *(0x3B0A644) = 1;
            L_1E97F90:
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSelectableBays(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9800C;
            }
            if (MEM64(t1 + 0x18) == 0) goto L_1E98000;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(t1, this.currentBay);
            t3 = Pixelfactor.Maths.WrapValue((t2 + change), 0, MEM32(t1 + 0x18));
            if (((t3 >> 31) & 1) != 0) goto L_1E98000;
            if (t3 >= MEM32(t1 + 0x18)) goto L_1E98000;
            if (t3 >= MEM32(t1 + 0x18)) {
                x0 = t3;
                goto L_1E98010;
            }
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.set_CurrentBay(this, MEM64((t1 + t3) + 0x20)); // tail call
            return;
            L_1E98000:
            return;
            L_1E9800C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E98010:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E98014 Offset: 0x1E98014
        public ComponentClass SwitchItem(int movement)
        {
            if ((*(0x3B0A645) & 1) != 0) {
                x1 = movement;
                x19 = movement;
                x20 = this;
                goto L_1E98044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A645) = 1;
            L_1E98044:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E98074;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            return Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SwitchItem(this, movement, t1); // tail call
            L_1E98074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98078 Offset: 0x1E98078
        public ComponentClass SwitchItem(int movement, ComponentClass curComponentClass)
        {
            if ((*(0x3B0A646) & 1) != 0) {
                x0 = this;
                x1 = movement;
                x19 = this;
                x2 = curComponentClass;
                x20 = movement;
                x21 = curComponentClass;
                goto L_1E980D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_ActiveItems()));
            *(0x3B0A646) = 1;
            L_1E980D4:
            if (this.AvailableComponentsList == 0) goto L_1E9816C;
            if (MEM64(this.AvailableComponentsList + 0x40) == 0) {
                x0 = MEM64(this.AvailableComponentsList + 0x40);
                goto L_1E9816C;
            }
            if (MEM32(MEM64(this.AvailableComponentsList + 0x40) + 0x18) < 1) goto L_1E98158;
            t1 = System.Collections.Generic.List<object>.IndexOf(MEM64(this.AvailableComponentsList + 0x40), curComponentClass);
            if (this.AvailableComponentsList == 0) {
                x0 = t1;
                goto L_1E9816C;
            }
            if (MEM64(this.AvailableComponentsList + 0x40) == 0) {
                x0 = t1;
                goto L_1E9816C;
            }
            t2 = Pixelfactor.Maths.WrapValue((t1 + movement), 0, MEM32(MEM64(this.AvailableComponentsList + 0x40) + 0x18));
            if (this.AvailableComponentsList == 0) {
                x0 = t2;
                goto L_1E9816C;
            }
            if (MEM64(this.AvailableComponentsList + 0x40) == 0) {
                x0 = MEM64(this.AvailableComponentsList + 0x40);
                x1 = t2;
                goto L_1E9816C;
            }
            return System.Collections.Generic.List<object>.get_Item(MEM64(this.AvailableComponentsList + 0x40), t2); // tail call
            L_1E98158:
            return 0;
            L_1E9816C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98170 Offset: 0x1E98170
        public bool IsComponentCompatible(ComponentBay componentBay, ComponentClass componentClass, bool considerRating)
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsComponentCompatible(this, componentBay, componentClass, (considerRating & 1), (sp + 8));
            return (t1 & 1);
        }

        // RVA: 0x1E96830 Offset: 0x1E96830
        public bool IsComponentCompatible(ComponentBay componentBay, ComponentClass componentClass, bool considerRating, out string error)
        {
            if ((*(0x3B0A647) & 1) != 0) {
                x19 = error;
                x2 = componentClass;
                x20 = this;
                x21 = componentClass;
                x22 = componentBay;
                x23 = considerRating;
                x3 = considerRating;
                x4 = error;
                goto L_1E96874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A647) = 1;
            L_1E96874:
            MEM64(error) = 0;
            IL2CPP_WRITE_BARRIER(error, 0);
            if (componentBay == 0) goto L_1E96948;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentCorrectType(componentBay, componentClass);
            if ((t1 & 1) == 0) goto L_1E96918;
            if ((considerRating & 1) == 0) goto L_1E968B4;
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentCorrectRating(componentBay, componentClass);
            if ((t2 & 1) == 0) goto L_1E96918;
            L_1E968B4:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(componentBay + 0x38);
                goto L_1E968D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(componentBay + 0x38);
            L_1E968D0:
            t3 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t3 & 1) == 0) goto L_1E96910;
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(componentBay);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E96948;
            }
            if (componentClass == 0) {
                x0 = t4;
                goto L_1E96948;
            }
            if (MEM64(t4 + 0x88) == 0) {
                x0 = MEM64(t4 + 0x88);
                goto L_1E96948;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.SupportsAdditionalComponentOfType(MEM64(t4 + 0x88), MEM64(componentClass + 0x48));
            if ((t5 & 1) == 0) goto L_1E96940;
            L_1E96910:
            x0 = 1;
            goto L_1E9692C;
            L_1E96918:
            x1 = this.IncompatibleRatingText;
            L_1E9691C:
            MEM64(error) = x1;
            IL2CPP_WRITE_BARRIER(error, x1);
            x0 = 0;
            L_1E9692C:
            return x0;
            L_1E96940:
            x1 = this.IncompatibleLimitReachedText;
            goto L_1E9691C;
            L_1E96948:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98190 Offset: 0x1E98190
        protected override void awake()
        {
            if ((*(0x3B0A648) & 1) != 0) {
                x19 = this;
                goto L_1E98244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.AvailableComponentsListSelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.BayList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.BuyButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.CancelUpgradeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.InstalledItemInfoButtonActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SelectedItemInfoButtonActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SellButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A648) = 1;
            L_1E98244:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.SellButton == 0) goto L_1E9846C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9846C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SellButton_Activated()));
            if (MEM64(this.SellButton + 0xF8) == 0) goto L_1E9846C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SellButton + 0xF8), x0);
            if (this.BuyButton == 0) goto L_1E9846C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9846C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.BuyButton_Activated()));
            if (MEM64(this.BuyButton + 0xF8) == 0) goto L_1E9846C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyButton + 0xF8), x0);
            if (this.SelectedItemInfoButton == 0) goto L_1E9846C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9846C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SelectedItemInfoButtonActivated()));
            if (MEM64(this.SelectedItemInfoButton + 0xF8) == 0) goto L_1E9846C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SelectedItemInfoButton + 0xF8), x0);
            if (this.InstalledItemInfoButton == 0) goto L_1E9846C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9846C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.InstalledItemInfoButtonActivated()));
            if (MEM64(this.InstalledItemInfoButton + 0xF8) == 0) goto L_1E9846C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InstalledItemInfoButton + 0xF8), x0);
            if (this.CancelUpgradeButton == 0) goto L_1E9846C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9846C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.CancelUpgradeButtonClick()));
            if (MEM64(this.CancelUpgradeButton + 0xF8) == 0) goto L_1E9846C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelUpgradeButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentClass>));
            if (x0 == 0) goto L_1E9846C;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.AvailableComponentsListSelectedItemChanged()));
            if (this.AvailableComponentsList == 0) goto L_1E9846C;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.AvailableComponentsList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentBay>));
            if (x0 == 0) goto L_1E9846C;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.BayList_SelectedItemChanged()));
            if (this.BayList == 0) goto L_1E9846C;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.BayList, x0); // tail call
            return;
            L_1E9846C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98470 Offset: 0x1E98470
        private void BayList_SelectedItemChanged(ScrollList<ComponentBay> sender, ComponentBay oldItem, ComponentBay newItem)
        {
            if ((*(0x3B0A649) & 1) != 0) {
                x19 = this;
                x2 = oldItem;
                x20 = newItem;
                x3 = newItem;
                goto L_1E984A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.Refresh()));
            *(0x3B0A649) = 1;
            L_1E984A0:
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.set_CurrentBay(this, newItem);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshCurrentBayInfo(this);
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E984EC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.AvailableComponentsList);
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E984EC;
            }
            goto MEM64(MEM64(this.AvailableComponentsList) + 0x208); // indirect jump / switch
            L_1E984EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E989C4 Offset: 0x1E989C4
        protected override void update()
        {
            if ((*(0x3B0A64A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E989F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A64A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E989F8:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E98A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentBay;
            L_1E98A18:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E98A3C;
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshCurrentBayInfo(this); // tail call
            return;
            L_1E98A3C:
            return;
        }

        // RVA: 0x1E98A48 Offset: 0x1E98A48
        protected override void refresh()
        {
            if ((*(0x3B0A64B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E98AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Remove" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Buy" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sell" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Install" /* string literal */);
            *(0x3B0A64B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E98AB0:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshBayList(this);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshTitle(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.componentTrader;
                goto L_1E98AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.componentTrader;
            L_1E98AE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E98B04;
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.AutoSelectBayIfNull(this);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshCurrentBayInfo(this);
            L_1E98B04:
            if (this.SellCostRoot == 0) {
                x0 = this.SellCostRoot;
                goto L_1E98BB0;
            }
            t2 = UnityEngine.Component.get_gameObject(this.SellCostRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E98BB0;
            }
            UnityEngine.GameObject.SetActive(t2, (this.IgnoreCost == 0 ? 1 : 0));
            if (this.BuyCostRoot == 0) {
                x0 = this.BuyCostRoot;
                goto L_1E98BB0;
            }
            t3 = UnityEngine.Component.get_gameObject(this.BuyCostRoot);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E98BB0;
            }
            UnityEngine.GameObject.SetActive(t3, (this.IgnoreCost == 0 ? 1 : 0));
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(this.SellButton, MEM64((this.IgnoreCost == 0 ? &slot("Sell" /* string literal */) : &slot("Remove" /* string literal */))));
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(this.BuyButton, MEM64((this.IgnoreCost == 0 ? &slot("Buy" /* string literal */) : &slot("Install" /* string literal */)))); // tail call
            return;
            L_1E98BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98BE4 Offset: 0x1E98BE4
        private void RefreshTitle()
        {
            if ((*(0x3B0A64C) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x20 = this;
                goto L_1E98C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Upgrade " /* string literal */);
            *(0x3B0A64C) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E98C24:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.Title;
                x20 = this.unit;
                x21 = &slot("Upgrade " /* string literal */);
                goto L_1E98C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.Title;
            x20 = this.unit;
            x21 = &slot("Upgrade " /* string literal */);
            L_1E98C44:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            t2 = System.String.Concat(MEM64(x21), t1);
            if (x19 == 0) {
                x0 = t2;
                goto L_1E98C8C;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E98C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98C90 Offset: 0x1E98C90
        private void AutoSelectBayIfNull()
        {
            if ((*(0x3B0A64D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E98CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A64D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E98CC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E98CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentBay;
            L_1E98CD8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E98CFC;
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.AutoSelectNextBay(this); // tail call
            return;
            L_1E98CFC:
            return;
        }

        // RVA: 0x1E98BB4 Offset: 0x1E98BB4
        private void RefreshBayList()
        {
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSelectableBays(this);
            if (this.BayList == 0) {
                x0 = t1;
                goto L_1E98BE0;
            }
            goto MEM64(MEM64(this.BayList) + 0x1E8); // indirect jump / switch
            L_1E98BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E984F0 Offset: 0x1E984F0
        private void RefreshCurrentBayInfo()
        {
            if ((*(0x3B0A64E) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E98540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.RefreshVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A64E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E98540:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.BayDetailsRoot;
                x21 = this.currentBay;
                goto L_1E98558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.BayDetailsRoot;
            x21 = this.currentBay;
            L_1E98558:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E989C0;
            }
            UnityEngine.GameObject.SetActive(x20, (t1 & 1));
            t2 = UnityEngine.Object.op_Inequality(this.currentBay, 0);
            if ((t2 & 1) == 0) goto L_1E9893C;
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshBayNameLabel(this, this.currentBay);
            if (this.currentBay == 0) goto L_1E989C0;
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshInstalledComponentInfo(this, MEM64(this.currentBay + 0x38));
            if (this.SellRoot == 0) {
                x0 = this.SellRoot;
                goto L_1E989C0;
            }
            t3 = UnityEngine.GameObject.get_gameObject(this.SellRoot);
            if (this.currentBay == 0) {
                x0 = t3;
                goto L_1E989C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                x21 = MEM64(this.currentBay + 0x38);
                goto L_1E985E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            x21 = MEM64(this.currentBay + 0x38);
            L_1E985E0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E98658;
            }
            if (this.currentBay == 0) {
                x0 = t4;
                goto L_1E989C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.currentBay + 0x20);
                goto L_1E98610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.currentBay + 0x20);
            L_1E98610:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E98658;
            }
            if (this.currentBay == 0) {
                x0 = t5;
                goto L_1E989C0;
            }
            if (MEM64(this.currentBay + 0x38) == 0) {
                x0 = MEM64(this.currentBay + 0x38);
                goto L_1E989C0;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x178))(MEM64(this.currentBay + 0x38), MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E989C0;
            }
            if (MEM64(t6 + 0x48) == 0) {
                x0 = t6;
                goto L_1E989C0;
            }
            if (x20 != 0) {
                x8 = MEM8(MEM64(t6 + 0x48) + 0x18);
                goto L_1E98660;
            }
            x0 = t6;
            goto L_1E989C0;
            L_1E98658:
            if (x20 == 0) goto L_1E989C0;
            x8 = 0;
            L_1E98660:
            UnityEngine.GameObject.SetActive(x20, (x8 != 0 ? 1 : 0));
            if (this.SelectedComponentRoot == 0) {
                x0 = this.SelectedComponentRoot;
                goto L_1E989C0;
            }
            t7 = UnityEngine.GameObject.get_gameObject(this.SelectedComponentRoot);
            if (this.AvailableComponentsList == 0) {
                x0 = t7;
                goto L_1E989C0;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t7;
                x21 = t8;
                x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
                goto L_1E986BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t7;
            x21 = t8;
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            L_1E986BC:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t9;
                goto L_1E989C0;
            }
            UnityEngine.GameObject.SetActive(x20, (t9 & 1));
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E989C0;
            }
            t10 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            t11 = UnityEngine.Object.op_Inequality(t10, 0);
            if ((t11 & 1) == 0) goto L_1E988E8;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E989C0;
            }
            t12 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t12;
                goto L_1E98728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t12;
            L_1E98728:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1E987A4;
            if (this.currentBay == 0) {
                x0 = t13;
                goto L_1E989C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.currentBay + 0x20);
                goto L_1E98758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.currentBay + 0x20);
            L_1E98758:
            t14 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t14 & 1) == 0) goto L_1E987A4;
            if (this.currentBay == 0) {
                x0 = t14;
                goto L_1E989C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.currentBay + 0x38);
                goto L_1E98788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.currentBay + 0x38);
            L_1E98788:
            t15 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t15 & 1) == 0) goto L_1E98960;
            x20 = 1;
            goto L_1E987A8;
            L_1E987A4:
            x20 = 0;
            L_1E987A8:
            if (this.BuyRoot == 0) {
                x0 = this.BuyRoot;
                goto L_1E989C0;
            }
            t16 = UnityEngine.GameObject.get_gameObject(this.BuyRoot);
            if (t16 == 0) {
                x0 = t16;
                goto L_1E989C0;
            }
            UnityEngine.GameObject.SetActive(t16, (x20 & 1));
            if ((x20 & 1) == 0) goto L_1E988A8;
            t17 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetBuyCostText(this);
            if (this.BuyCostLabel == 0) {
                x0 = t17;
                goto L_1E989C0;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(this.BuyCostLabel) + 0x5E8))(this.BuyCostLabel, t17, MEM64(MEM64(this.BuyCostLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t19 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsSelectedComponentAffordable(this);
            t20 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t20 == 0) {
                x0 = t20;
                goto L_1E989C0;
            }
            t21 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t20);
            if (t21 == 0) {
                x0 = t21;
                goto L_1E989C0;
            }
            if ((t19 & 1) == 0) {
                x0 = t21;
                x20 = this.BuyCostLabel;
                goto L_1E9883C;
            }
            if (this.BuyCostLabel != 0) {
                x10 = (t21 + 0x324);
                x11 = (t21 + 0x328);
                x20 = this.BuyCostLabel;
                x8 = (t21 + 0x31c);
                x9 = (t21 + 0x320);
                goto L_1E98850;
            }
            x0 = t21;
            goto L_1E989C0;
            L_1E9883C:
            if (x20 == 0) goto L_1E989C0;
            x10 = (x0 + 0x540);
            x11 = (x0 + 0x544);
            x8 = (x0 + 0x538);
            x9 = (x0 + 0x53c);
            L_1E98850:
            t22 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E989C0;
            }
            t23 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            t24 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.CanBuyComponent(this, t23);
            if (this.BuyButton == 0) {
                x0 = t24;
                goto L_1E989C0;
            }
            UnityEngine.UI.Selectable.set_interactable(this.BuyButton, (t24 & 1));
            L_1E988A8:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E989C0;
            }
            t25 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (t25 == 0) {
                x0 = t25;
                goto L_1E989C0;
            }
            t26 = INDIRECT_CALL(MEM64(MEM64(t25) + 0x178))(t25, MEM64(MEM64(t25) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.SelectedLabel == 0) {
                x0 = t26;
                goto L_1E989C0;
            }
            t27 = INDIRECT_CALL(MEM64(MEM64(this.SelectedLabel) + 0x5E8))(this.SelectedLabel, t26, MEM64(MEM64(this.SelectedLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_1E988E8:
            if (this.CancelUpgradeButton == 0) {
                x0 = this.CancelUpgradeButton;
                goto L_1E989C0;
            }
            t28 = UnityEngine.Component.get_gameObject(this.CancelUpgradeButton);
            if (this.currentBay == 0) {
                x0 = t28;
                goto L_1E989C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t28;
                x21 = MEM64(this.currentBay + 0x20);
                goto L_1E98918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t28;
            x21 = MEM64(this.currentBay + 0x20);
            L_1E98918:
            t29 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t29;
                goto L_1E989C0;
            }
            UnityEngine.GameObject.SetActive(x20, (t29 & 1));
            L_1E9893C:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E989C0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.AvailableComponentsList); // tail call
            return;
            L_1E98960:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E989C0;
            }
            t30 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (this.currentBay == 0) {
                x0 = t30;
                goto L_1E989C0;
            }
            if (MEM64(this.currentBay + 0x38) == 0) {
                x0 = MEM64(this.currentBay + 0x38);
                goto L_1E989C0;
            }
            t31 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x178))(MEM64(this.currentBay + 0x38), MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t30;
                x21 = t31;
                goto L_1E989A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t30;
            x21 = t31;
            L_1E989A8:
            t32 = UnityEngine.Object.op_Inequality(x20, x21);
            x20 = t32;
            goto L_1E987A8;
            L_1E989C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E99090 Offset: 0x1E99090
        private string GetBuyCostText()
        {
            if ((*(0x3B0A64F) & 1) != 0) {
                x19 = this;
                goto L_1E990D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A64F) = 1;
            L_1E990D4:
            if (this.IgnoreCost == 0) goto L_1E990F4;
            return "-" /* string literal */;
            L_1E990F4:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E99150;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            t2 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetInstallCost(this, t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E99138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = t2;
            L_1E99138:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x19, 1); // tail call
            L_1E99150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E991A8 Offset: 0x1E991A8
        private void AvailableComponentsListSelectedItemChanged(ScrollList<ComponentClass> sender, ComponentClass oldItem, ComponentClass newItem)
        {
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.RefreshCurrentBayInfo(this); // tail call
            return;
        }

        // RVA: 0x1E991AC Offset: 0x1E991AC
        private void SelectedItemInfoButtonActivated()
        {
            if ((*(0x3B0A650) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E991D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A650) = 1;
            L_1E991D8:
            if (*(0x3B067FC) != 0) goto L_1E991F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E991F8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E99244;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E99244;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowComponentInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t1); // tail call
            return;
            L_1E99244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E99248 Offset: 0x1E99248
        private void InstalledItemInfoButtonActivated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E99274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E99274:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E992C4;
            if (this.currentBay == 0) goto L_1E992C4;
            if (MEM64(this.currentBay + 0x38) == 0) {
                x0 = MEM64(this.currentBay + 0x38);
                goto L_1E992C4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x178))(MEM64(this.currentBay + 0x38), MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowComponentInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t1); // tail call
            return;
            L_1E992C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E992C8 Offset: 0x1E992C8
        private void BuyButton_Activated()
        {
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.BuyComponent(this); // tail call
            return;
        }

        // RVA: 0x1E992CC Offset: 0x1E992CC
        private void SellButton_Activated()
        {
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.SellInstalledComponent(this, this.currentBay, (this.IgnoreCost == 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E99154 Offset: 0x1E99154
        private bool CanBuyComponent(ComponentClass componentClass)
        {
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsComponentAffordable(this, componentClass);
            if ((t1 & 1) == 0) goto L_1E99194;
            local_8 = 0;
            t2 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsComponentCompatible(this, this.currentBay, componentClass, (this.IgnoreCompatibility == 0 ? 1 : 0), (sp + 8));
            x0 = t2;
            goto L_1E99198;
            L_1E99194:
            x0 = 0;
            L_1E99198:
            return (x0 & 1);
        }

        // RVA: 0x1E979D4 Offset: 0x1E979D4
        private int GetInstallCost(ComponentClass componentClass)
        {
            if ((*(0x3B0A651) & 1) != 0) {
                x19 = this;
                x20 = componentClass;
                goto L_1E97A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A651) = 1;
            L_1E97A04:
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetBuyPrice(this, componentClass);
            if (this.currentBay == 0) {
                x0 = t1;
                goto L_1E97A74;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.currentBay + 0x38);
                goto L_1E97A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.currentBay + 0x38);
            L_1E97A38:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E97A64;
            if (this.currentBay == 0) {
                x0 = t2;
                goto L_1E97A74;
            }
            t3 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSellPrice(this, MEM64(this.currentBay + 0x38));
            x20 = (x20 - t3);
            L_1E97A64:
            return x20;
            L_1E97A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98D08 Offset: 0x1E98D08
        private void AutoSelectNextBay()
        {
            if ((*(0x3B0A652) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E98D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A652) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E98D3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1E98D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1E98D50:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E98DEC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E98D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentBay;
            L_1E98D78:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_1E98DCC;
            if (this.currentBay == 0) {
                x0 = this.currentBay;
                goto L_1E98E0C;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(this.currentBay);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                x21 = t3;
                goto L_1E98DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            x21 = t3;
            L_1E98DB8:
            t4 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t4 & 1) == 0) goto L_1E98E00;
            L_1E98DCC:
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.set_CurrentBay(this, 0);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.ChangeComponentBay(this, 1); // tail call
            return;
            L_1E98DEC:
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.set_CurrentBay(this, 0); // tail call
            return;
            L_1E98E00:
            return;
            L_1E98E0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E992F8 Offset: 0x1E992F8
        public void NextBay()
        {
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.ChangeComponentBay(this, 1); // tail call
            return;
        }

        // RVA: 0x1E99300 Offset: 0x1E99300
        public void PreviousBay()
        {
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.ChangeComponentBay(this, -1); // tail call
            return;
        }

        // RVA: 0x1E98E10 Offset: 0x1E98E10
        private void RefreshBayNameLabel(ComponentBay componentBay)
        {
            if ((*(0x3B0A653) & 1) != 0) {
                x1 = componentBay;
                x19 = componentBay;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E98E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A653) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E98E4C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E98E5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E98E5C:
            t1 = UnityEngine.Object.op_Inequality(componentBay, 0);
            if ((t1 & 1) == 0) goto L_1E98EAC;
            if (componentBay == 0) {
                x0 = t1;
                goto L_1E98EBC;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyName(componentBay);
            if (this.ComponentBayLabel == 0) {
                x0 = t2;
                goto L_1E98EBC;
            }
            goto MEM64(MEM64(this.ComponentBayLabel) + 0x5E8); // indirect jump / switch
            L_1E98EAC:
            return;
            L_1E98EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E98EC0 Offset: 0x1E98EC0
        private void RefreshInstalledComponentInfo(ComponentBase component)
        {
            if ((*(0x3B0A654) & 1) != 0) {
                x1 = component;
                x19 = this;
                x20 = component;
                goto L_1E98F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            *(0x3B0A654) = 1;
            L_1E98F08:
            if (this.InstalledItemInfoButton == 0) {
                x0 = this.InstalledItemInfoButton;
                goto L_1E9908C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.InstalledItemInfoButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E98F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_1E98F38:
            t2 = UnityEngine.Object.op_Inequality(component, 0);
            if (x21 == 0) {
                x0 = t2;
                goto L_1E9908C;
            }
            UnityEngine.GameObject.SetActive(x21, (t2 & 1));
            t3 = UnityEngine.Object.op_Inequality(component, 0);
            if ((t3 & 1) == 0) goto L_1E99034;
            t4 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSellPrice(this, component);
            t5 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetSellPriceText(this, t4);
            if (this.SellPriceLabel == 0) {
                x0 = t5;
                goto L_1E9908C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.SellPriceLabel) + 0x5E8))(this.SellPriceLabel, t5, MEM64(MEM64(this.SellPriceLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E9908C;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E9908C;
            }
            if (this.SellPriceLabel == 0) {
                x0 = t8;
                goto L_1E9908C;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.SellPriceLabel) + 0x2A8))(this.SellPriceLabel, MEM64(MEM64(this.SellPriceLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (component == 0) {
                x0 = t9;
                goto L_1E9908C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(component) + 0x178))(component, MEM64(MEM64(component) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E9908C;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(t10) + 0x178))(t10, MEM64(MEM64(t10) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.InstalledLabel == 0) {
                x0 = t11;
                goto L_1E9908C;
            }
            goto L_1E99080;
            L_1E99034:
            if (MEM64(x19 + 0x130) == 0) {
                x0 = MEM64(x19 + 0x130);
                goto L_1E9908C;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x130)) + 0x5E8))(MEM64(x19 + 0x130), "None" /* string literal */, MEM64(MEM64(MEM64(x19 + 0x130)) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x160) == 0) {
                x0 = MEM64(x19 + 0x160);
                goto L_1E9908C;
            }
            L_1E99080:
            goto MEM64(MEM64(MEM64(x19 + 0x160)) + 0x5E8); // indirect jump / switch
            L_1E9908C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E99308 Offset: 0x1E99308
        private string GetSellPriceText(int sellPrice)
        {
            if ((*(0x3B0A655) & 1) != 0) {
                x1 = sellPrice;
                x19 = sellPrice;
                x20 = this;
                goto L_1E99344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A655) = 1;
            L_1E99344:
            if (this.IgnoreCost == 0) goto L_1E99364;
            return "-" /* string literal */;
            L_1E99364:
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) goto L_1E9937C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1E9937C:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(sellPrice, 1); // tail call
        }

        // RVA: 0x1E99394 Offset: 0x1E99394
        public Unit get_UpgradingUnit()
        {
            return this.unit;
        }

        // RVA: 0x1E9939C Offset: 0x1E9939C
        public void set_UpgradingUnit(Unit value)
        {
            if ((*(0x3B0A656) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E993D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A656) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E993D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xD0);
                x21 = this.unit;
                goto L_1E993EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xD0);
            x21 = this.unit;
            L_1E993EC:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E9941C;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1E9941C:
            return;
        }

        // RVA: 0x1E9942C Offset: 0x1E9942C
        private void CancelUpgradeButtonClick()
        {
            if ((*(0x3B0A657) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9946C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A657) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9946C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E99480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentBay;
            L_1E99480:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9955C;
            if (this.currentBay == 0) {
                x0 = t1;
                goto L_1E99568;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.currentBay + 0x20);
                goto L_1E994B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.currentBay + 0x20);
            L_1E994B0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9955C;
            if (this.currentBay == 0) {
                x0 = this.currentBay;
                goto L_1E99568;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.CancelUpgrade(this.currentBay, (this.IgnoreCost == 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.IgnoreCost != 0) goto L_1E9955C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E9950C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E9950C:
            if (*(0x3B067FB) != 0) goto L_1E9952C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9952C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E99540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E99540:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E99568;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) == 0) goto L_1E99568;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) + 0x18) = 1;
            L_1E9955C:
            return;
            L_1E99568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9956C Offset: 0x1E9956C
        public void .ctor()
        {
            if ((*(0x3B0A658) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot("This component is not compatible with the current bay" /* string literal */);
                x22 = &slot("An additional component of this type cannot be installed" /* string literal */);
                goto L_1E995B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("An additional component of this type cannot be installed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("This component is not compatible with the current bay" /* string literal */);
            *(0x3B0A658) = 1;
            x20 = &slot("This component is not compatible with the current bay" /* string literal */);
            x22 = &slot("An additional component of this type cannot be installed" /* string literal */);
            L_1E995B8:
            this.IncompatibleLimitReachedText = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x118), MEM64(x22));
            this.IncompatibleRatingText = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x120), MEM64(x20));
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
