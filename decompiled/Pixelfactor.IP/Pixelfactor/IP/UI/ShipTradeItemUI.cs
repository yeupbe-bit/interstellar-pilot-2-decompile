// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 257
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ShipTradeItemUI : ScrollListItem<ShipTraderItemWrapper>
    {
        // ---- Fields ----
        public Text ClassLabel; // 0x38
        public Text CostLabel; // 0x40
        public Text NameLabel; // 0x48
        public Text DescriptionLabel; // 0x50
        public Image ShipImage; // 0x58
        public RequiredProductItem RequiredProductItem; // 0x60

        // ---- Methods ----

        // RVA: 0x20ABDB0 Offset: 0x20ABDB0
        public ShipTradeScreen get_ShipTradeUI()
        {
            if ((*(0x3B0B967) & 1) != 0) {
                x19 = this;
                goto L_20ABDE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ShipTradeItemListUI));
            *(0x3B0B967) = 1;
            L_20ABDE8:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20ABE38;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.ShipTradeItemListUI) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.ShipTradeItemListUI);
                goto L_20ABE34;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.ShipTradeItemListUI) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.ShipTradeItemListUI)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.ShipTradeItemListUI);
                goto L_20ABE34;
            }
            return MEM64(MEM64(this + 0x20) + 0xF8);
            L_20ABE34:
            il2cpp_helper_0xB0EE7C(x0);
            L_20ABE38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ABE3C Offset: 0x20ABE3C
        public override void Refresh()
        {
            if ((*(0x3B0B968) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>.Refresh()));
                goto L_20ABE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>.Refresh()));
            *(0x3B0B968) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>.Refresh()));
            L_20ABE7C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_20ABF00;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_20ABEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x28);
            L_20ABEAC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20ABF00;
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshIconSprite(this);
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshNameLabel(this);
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshDescriptionLabel(this);
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshCostLabel(this);
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshAffordableLabelColor(this);
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshClassLabel(this);
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshProductInfo(this); // tail call
            return;
            L_20ABF00:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_20ABF24;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x5E8); // indirect jump / switch
            L_20ABF24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC1D8 Offset: 0x20AC1D8
        private void RefreshClassLabel()
        {
            if ((*(0x3B0B969) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20AC204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0B969) = 1;
            L_20AC204:
            if (MEM64(this + 0x18) == 0) goto L_20AC268;
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) goto L_20AC268;
            if (MEM32(MEM64(MEM64(this + 0x18) + 0x28) + 0xA0) == 0) {
                x19 = this.ClassLabel;
                x8 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_20AC254;
            }
            if (this.ClassLabel == 0) {
                x1 = MEM64(MEM64(typeof(string) + 0xB8));
                goto L_20AC268;
            }
            x19 = this.ClassLabel;
            L_20AC238:
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_20AC254:
            t1 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetUnitClassification(MEM64(x8 + 0xC8));
            if (x19 != 0) goto L_20AC238;
            x0 = t1;
            x1 = t1;
            L_20AC268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ABF28 Offset: 0x20ABF28
        private void RefreshIconSprite()
        {
            if ((*(0x3B0B96A) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20ABF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B96A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20ABF60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.ShipImage;
                goto L_20ABF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.ShipImage;
            L_20ABF74:
            if (*(0x3B067FB) != 0) goto L_20ABF94;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20ABF94:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20ABFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20ABFA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20ABFF0;
            if (MEM64(this + 0x18) == 0) goto L_20ABFF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_20ABFF0;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x28));
            if (x19 == 0) {
                x0 = t1;
                goto L_20ABFF0;
            }
            UnityEngine.UI.Image.set_sprite(x19, t1); // tail call
            return;
            L_20ABFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ABFF4 Offset: 0x20ABFF4
        private void RefreshNameLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20AC030;
            }
            t1 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.GetClassAndSeriesName(MEM64(this + 0x18));
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_20AC030;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x5E8); // indirect jump / switch
            L_20AC030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC034 Offset: 0x20AC034
        private void RefreshDescriptionLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20AC070;
            }
            t1 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.GetDescription(MEM64(this + 0x18));
            if (this.DescriptionLabel == 0) {
                x0 = t1;
                goto L_20AC070;
            }
            goto MEM64(MEM64(this.DescriptionLabel) + 0x5E8); // indirect jump / switch
            L_20AC070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC074 Offset: 0x20AC074
        private void RefreshCostLabel()
        {
            if ((*(0x3B0B96B) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_20AC0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B96B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_20AC0A8:
            t1 = Pixelfactor.IP.UI.ShipTradeItemUI.GetCost(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.CostLabel;
                x20 = t1;
                goto L_20AC0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.CostLabel;
            x20 = t1;
            L_20AC0CC:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t2;
                goto L_20AC100;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_20AC100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC3D4 Offset: 0x20AC3D4
        private int GetCost()
        {
            t1 = Pixelfactor.IP.UI.ShipTradeItemUI.get_ShipTradeUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20AC434;
            }
            t2 = Pixelfactor.IP.UI.ShipTradeScreen.get_ShipTraderFaction(t1);
            t3 = Pixelfactor.IP.UI.ShipTradeItemUI.get_ShipTradeUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20AC434;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_20AC434;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t4);
            if (MEM64(this + 0x18) == 0) {
                x0 = t5;
                goto L_20AC434;
            }
            return Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.GetCost(MEM64(this + 0x18), t2, t5); // tail call
            L_20AC434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC104 Offset: 0x20AC104
        private void RefreshAffordableLabelColor()
        {
            t1 = Pixelfactor.IP.UI.ShipTradeItemUI.GetCost(this);
            t2 = Pixelfactor.IP.UI.ShipTradeItemUI.get_ShipTradeUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_20AC1D4;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_20AC1D4;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = MEM64(t3 + 0x4B0);
                goto L_20AC1D4;
            }
            t4 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t3 + 0x4B0));
            t5 = Pixelfactor.IP.UI.ShipTradeItemUI.get_ShipTradeUI(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_20AC1D4;
            }
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_20AC1D4;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_20AC1D4;
            }
            if (t4 >= t1) {
                x0 = t7;
                x19 = this.CostLabel;
                goto L_20AC190;
            }
            if (this.CostLabel != 0) {
                x10 = (t7 + 0x540);
                x11 = (t7 + 0x544);
                x19 = this.CostLabel;
                x8 = (t7 + 0x538);
                x9 = (t7 + 0x53c);
                goto L_20AC1A4;
            }
            x0 = t7;
            goto L_20AC1D4;
            L_20AC190:
            if (x19 == 0) goto L_20AC1D4;
            x10 = (x0 + 0x324);
            x11 = (x0 + 0x328);
            x8 = (x0 + 0x31c);
            x9 = (x0 + 0x320);
            L_20AC1A4:
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_20AC1D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC4B4 Offset: 0x20AC4B4
        private void Update()
        {
            if ((*(0x3B0B96C) & 1) != 0) {
                x19 = this;
                goto L_20AC4E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B96C) = 1;
            L_20AC4E0:
            if (MEM64(this + 0x18) == 0) goto L_20AC530;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_20AC504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x28);
            L_20AC504:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20AC530;
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshCostLabel(this);
            Pixelfactor.IP.UI.ShipTradeItemUI.RefreshAffordableLabelColor(this); // tail call
            return;
            L_20AC530:
            return;
        }

        // RVA: 0x20AC26C Offset: 0x20AC26C
        private void RefreshProductInfo()
        {
            if ((*(0x3B0B96D) & 1) != 0) {
                x19 = this;
                goto L_20AC2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<IPProduct>));
            *(0x3B0B96D) = 1;
            L_20AC2B0:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20AC3D0;
            }
            t1 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.get_RequiresIap(MEM64(this + 0x18));
            if (this.RequiredProductItem == 0) {
                x0 = t1;
                goto L_20AC3D0;
            }
            t2 = UnityEngine.Component.get_gameObject(this.RequiredProductItem);
            if (t2 == 0) {
                x0 = t2;
                goto L_20AC3D0;
            }
            UnityEngine.GameObject.SetActive(t2, (t1 & 1));
            if ((t1 & 1) == 0) goto L_20AC398;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<IPProduct>));
            if (x0 == 0) goto L_20AC3D0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.RequiredProductItem == 0) goto L_20AC3D0;
            MEM64(this.RequiredProductItem + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((this.RequiredProductItem + 0x28), x0);
            if (this.RequiredProductItem == 0) goto L_20AC3D0;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20AC3D0;
            }
            t3 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.get_RequiredProduct(MEM64(this + 0x18));
            if (MEM64(this.RequiredProductItem + 0x28) == 0) {
                x0 = t3;
                goto L_20AC3D0;
            }
            MEM32(MEM64(this.RequiredProductItem + 0x28) + 0x1C) = (MEM32(MEM64(this.RequiredProductItem + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) == 0) {
                x0 = t3;
                goto L_20AC3D0;
            }
            if (MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18) >= MEM32(MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) + 0x18)) {
                x1 = t3;
                x20 = MEM64(this.RequiredProductItem + 0x28);
                x9 = methodof(System.Collections.Generic.List<IPProduct>.Add());
                goto L_20AC3A4;
            }
            MEM32(MEM64(this.RequiredProductItem + 0x28) + 0x18) = (MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) + MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) + MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18)) + 0x20), t3);
            goto L_20AC3B8;
            L_20AC398:
            return;
            L_20AC3A4:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            L_20AC3B8:
            if (this.RequiredProductItem == 0) {
                x0 = this.RequiredProductItem;
                goto L_20AC3D0;
            }
            Pixelfactor.IP.UI.IAP.RequiredProductItem.Refresh(this.RequiredProductItem); // tail call
            return;
            L_20AC3D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC53C Offset: 0x20AC53C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0B96E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>.OnButtonClick()));
                goto L_20AC588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>.OnButtonClick()));
            *(0x3B0B96E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>.OnButtonClick()));
            L_20AC588:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnButtonClick(this);
            t1 = Pixelfactor.IP.UI.ShipTradeItemUI.get_ShipTradeUI(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_20AC5B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_20AC5B4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20AC5E8;
            t3 = Pixelfactor.IP.UI.ShipTradeItemUI.get_ShipTradeUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20AC5F8;
            }
            Pixelfactor.IP.UI.ShipTradeScreen.AttemptToBuyShip(t3, MEM64(this + 0x18)); // tail call
            return;
            L_20AC5E8:
            return;
            L_20AC5F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC68C Offset: 0x20AC68C
        public void .ctor()
        {
            if ((*(0x3B0B96F) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>..ctor()));
                goto L_20AC6C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>..ctor()));
            *(0x3B0B96F) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ShipTraderItemWrapper>..ctor()));
            L_20AC6C0:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
