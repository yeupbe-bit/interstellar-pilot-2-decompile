// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.SellShip
// TypeDefIndex: 315
// ============================================================================
namespace Pixelfactor.IP.UI.SellShip
{
    public class SellShipScreen : EngineScreen
    {
        // ---- Fields ----
        public Image ShipImage; // 0xB8
        public Button ConfirmSaleButton; // 0xC0
        private int saleCredits; // 0xC8
        private Unit unitBeingSold; // 0xD0
        public Text SellShipLabel; // 0xD8

        // ---- Methods ----

        // RVA: 0x2156600 Offset: 0x2156600
        protected override void awake()
        {
            if ((*(0x3B0BFC0) & 1) != 0) {
                x19 = this;
                goto L_2156638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.SellShip.SellShipScreen.ConfirmSale()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0BFC0) = 1;
            L_2156638:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.ConfirmSaleButton == 0) goto L_215669C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215669C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.SellShip.SellShipScreen.ConfirmSale()));
            if (MEM64(this.ConfirmSaleButton + 0xF8) == 0) goto L_215669C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmSaleButton + 0xF8), x0); // tail call
            return;
            L_215669C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21566A0 Offset: 0x21566A0
        protected override void refresh()
        {
            if ((*(0x3B0BFC1) & 1) != 0) {
                x19 = this;
                goto L_21566F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("The ship dealer is offering you {0} credits for \"{1}\", a {2} class. Sell the ship?" /* string literal */);
            *(0x3B0BFC1) = 1;
            L_21566F8:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2156924;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_2156730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_2156730:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2156910;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_2156924;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t4);
            this.unitBeingSold = t5;
            IL2CPP_WRITE_BARRIER((this + 0xD0), t5);
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_2156924;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t7);
            t9 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_2156924;
            }
            t10 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_2156924;
            }
            t11 = Pixelfactor.IP.Engine.ShipTrade.ShipTradeHelper.GetTradeInCost(t6, MEM64((this + 0xD0)), t8, MEM64(t10 + 0xA8));
            this.saleCredits = t11;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = (this + 0xD0);
                x21 = this.SellShipLabel;
                x22 = t11;
                goto L_21567F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = (this + 0xD0);
            x21 = this.SellShipLabel;
            x22 = t11;
            L_21567F8:
            t12 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x22, 0);
            if (MEM64(x20) == 0) {
                x0 = t12;
                goto L_2156924;
            }
            if (MEM64(MEM64(x20) + 0x88) == 0) {
                x0 = t12;
                goto L_2156924;
            }
            if (MEM64(MEM64(x20) + 0xE0) == 0) {
                x0 = MEM64(MEM64(x20) + 0xE0);
                goto L_2156924;
            }
            t13 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(MEM64(x20) + 0xE0), 0);
            t14 = System.String.Format("The ship dealer is offering you {0} credits for \"{1}\", a {2} class. Sell the ship?" /* string literal */, t12, MEM64(MEM64(MEM64(x20) + 0x88) + 0x168), t13);
            if (x21 == 0) {
                x0 = t14;
                goto L_2156924;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t14, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.ShipImage;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2156890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.ShipImage;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2156890:
            if (*(0x3B067FB) != 0) goto L_21568B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21568B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21568C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21568C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2156924;
            if (MEM64(x20) == 0) goto L_2156924;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_2156924;
            }
            t16 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(x20) + 0xE0));
            if (x19 == 0) {
                x0 = t16;
                goto L_2156924;
            }
            UnityEngine.UI.Image.set_sprite(x19, t16); // tail call
            return;
            L_2156910:
            return;
            L_2156924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215692C Offset: 0x215692C
        private void ConfirmSale()
        {
            if ((*(0x3B0BFC2) & 1) != 0) {
                x19 = this;
                goto L_2156964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} Sold" /* string literal */);
            *(0x3B0BFC2) = 1;
            L_2156964:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_2156AD0;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t2);
            if (this.unitBeingSold == 0) {
                x0 = t3;
                goto L_2156AD0;
            }
            if (t1 == 0) {
                x0 = t3;
                goto L_2156AD0;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterTaxedPlayerTrade(t1, t3, 2, 0, MEM64(this.unitBeingSold + 0xE0), 0, 0);
            if (*(0x3B067FC) != 0) goto L_21569E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21569E0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2156AD0;
            if (this.unitBeingSold == 0) {
                x0 = this.unitBeingSold;
                goto L_2156AD0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(this.unitBeingSold, 0);
            if (this.unitBeingSold == 0) {
                x0 = t4;
                goto L_2156AD0;
            }
            if (MEM64(this.unitBeingSold + 0x88) == 0) {
                x0 = t4;
                goto L_2156AD0;
            }
            t5 = System.String.Format("{0} Sold" /* string literal */, t4, MEM64(MEM64(this.unitBeingSold + 0x88) + 0x168));
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = t5;
                goto L_2156AD0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), t5, 0, 0);
            t6 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_2156AD0;
            }
            Pixelfactor.IP.UI.DockUI.MovePlayerToDockUnit(t6);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.unitBeingSold;
                goto L_2156A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.unitBeingSold;
            L_2156A8C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_2156AB0;
            if (this.unitBeingSold == 0) {
                x0 = this.unitBeingSold;
                goto L_2156AD0;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(this.unitBeingSold);
            L_2156AB0:
            t8 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_2156AD0;
            }
            Pixelfactor.IP.UI.DockUI.NavigateToInitialScreen(t8); // tail call
            return;
            L_2156AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2156AD4 Offset: 0x2156AD4
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
