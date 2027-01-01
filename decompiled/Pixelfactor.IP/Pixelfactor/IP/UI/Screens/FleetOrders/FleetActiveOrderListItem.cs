// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetOrders
// TypeDefIndex: 756
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetOrders
{
    public class FleetActiveOrderListItem : MonoBehaviour
    {
        // ---- Fields ----
        public TextMeshProUGUI OrderLabel; // 0x18
        public TextMeshProUGUI OrderStatusLabel; // 0x20
        private FleetActiveOrderListItem.DeleteFleetOrderHandler DeleteFleetOrderEvent; // 0x28
        public Button DeleteButton; // 0x30
        public Button SettingsButton; // 0x38
        private ActiveFleetOrder <ActiveFleetOrder>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E84494 Offset: 0x1E84494
        public void add_DeleteFleetOrderEvent(FleetActiveOrderListItem.DeleteFleetOrderHandler value)
        {
            if ((*(0x3B0A561) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E844C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteFleetOrderHandler));
            *(0x3B0A561) = 1;
            L_1E844C8:
            x20 = (this + 0x28);
            x21 = this.DeleteFleetOrderEvent;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteFleetOrderHandler));
            L_1E844D4:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E844FC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E84528;
            }
            x8 = t1;
            L_1E844FC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E844D4;
            }
            return;
            L_1E84528:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E84530 Offset: 0x1E84530
        public void remove_DeleteFleetOrderEvent(FleetActiveOrderListItem.DeleteFleetOrderHandler value)
        {
            if ((*(0x3B0A562) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E84564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteFleetOrderHandler));
            *(0x3B0A562) = 1;
            L_1E84564:
            x20 = (this + 0x28);
            x21 = this.DeleteFleetOrderEvent;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteFleetOrderHandler));
            L_1E84570:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E84598;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E845C4;
            }
            x8 = t1;
            L_1E84598:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E84570;
            }
            return;
            L_1E845C4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E845CC Offset: 0x1E845CC
        public void Awake()
        {
            if ((*(0x3B0A563) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E84614;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.<Awake>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A563) = 1;
            L_1E84614:
            if (this.DeleteButton == 0) goto L_1E846B8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E846B8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteButtonClick()));
            if (MEM64(this.DeleteButton + 0xF8) == 0) goto L_1E846B8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeleteButton + 0xF8), x0);
            if (this.SettingsButton == 0) goto L_1E846B8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E846B8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.<Awake>b__8_0()));
            if (MEM64(this.SettingsButton + 0xF8) == 0) goto L_1E846B8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SettingsButton + 0xF8), x0); // tail call
            return;
            L_1E846B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E846BC Offset: 0x1E846BC
        private void DeleteButtonClick()
        {
            if (this.DeleteFleetOrderEvent == 0) goto L_1E846DC;
            goto MEM64(this.DeleteFleetOrderEvent + 0x18); // indirect jump / switch
            L_1E846DC:
            return;
        }

        // RVA: 0x1E846E0 Offset: 0x1E846E0
        public ActiveFleetOrder get_ActiveFleetOrder()
        {
            return this.<ActiveFleetOrder>k__BackingField;
        }

        // RVA: 0x1E846E8 Offset: 0x1E846E8
        public void set_ActiveFleetOrder(ActiveFleetOrder value)
        {
            this.<ActiveFleetOrder>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E846F0 Offset: 0x1E846F0
        public void Refresh()
        {
            if ((*(0x3B0A564) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E84780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rotate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Clock" /* string literal */);
            *(0x3B0A564) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E84780:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<ActiveFleetOrder>k__BackingField;
                goto L_1E84794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<ActiveFleetOrder>k__BackingField;
            L_1E84794:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E848FC;
            il2cpp_helper_0xB0EBB0(typeof(System.Text.StringBuilder));
            if (x0 == 0) goto L_1E84A98;
            System.Text.StringBuilder.ctor(x0);
            if (this.<ActiveFleetOrder>k__BackingField == 0) goto L_1E84A98;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(this.<ActiveFleetOrder>k__BackingField + 0x40);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E847EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = MEM64(this.<ActiveFleetOrder>k__BackingField + 0x40);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E847EC:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_1E8480C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_1E8480C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1E84820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1E84820:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E84A98;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.<ActiveFleetOrder>k__BackingField == 0) {
                x0 = t2;
                goto L_1E84A98;
            }
            if (MEM64(this.<ActiveFleetOrder>k__BackingField + 0x38) == 0) {
                x0 = t2;
                goto L_1E84A98;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t2;
                x23 = MEM64(MEM64(this.<ActiveFleetOrder>k__BackingField + 0x38) + 0x20);
                goto L_1E84864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t2;
            x23 = MEM64(MEM64(this.<ActiveFleetOrder>k__BackingField + 0x38) + 0x20);
            L_1E84864:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetFleetOrderText(x21, x22, x23);
            t4 = System.Text.StringBuilder.Append(x20, t3);
            if (this.<ActiveFleetOrder>k__BackingField == 0) {
                x0 = t4;
                goto L_1E84A98;
            }
            if (MEM64(this.<ActiveFleetOrder>k__BackingField + 0x40) == 0) {
                x0 = t4;
                goto L_1E84A98;
            }
            if (MEM32(MEM64(this.<ActiveFleetOrder>k__BackingField + 0x40) + 0x38) != 2) {
                x0 = t4;
                x21 = &slot(" " /* string literal */);
                x8 = this.<ActiveFleetOrder>k__BackingField;
                goto L_1E84910;
            }
            System.Text.StringBuilder.Append(x20, " " /* string literal */);
            t5 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite("Rotate" /* string literal */);
            t6 = Pixelfactor.IP.UnityRichTextHelper.SizeMultiplier(t5, 0);
            t7 = System.Text.StringBuilder.Append(x20, t6);
            if (this.<ActiveFleetOrder>k__BackingField == 0) {
                x0 = t7;
                goto L_1E84A98;
            }
            x0 = t7;
            x21 = &slot(" " /* string literal */);
            x8 = this.<ActiveFleetOrder>k__BackingField;
            x9 = 1;
            goto L_1E84914;
            L_1E848FC:
            return;
            L_1E84910:
            x9 = 0;
            L_1E84914:
            if (MEM64(x8 + 0x40) == 0) goto L_1E84A98;
            if (MEM8(MEM64(x8 + 0x40) + 0x20) != 0) goto L_1E84974;
            if ((x9 & 1) != 0) {
                x22 = &slot("Credits" /* string literal */);
                goto L_1E84940;
            }
            System.Text.StringBuilder.Append(x20, MEM64(x21));
            x22 = &slot("Credits" /* string literal */);
            L_1E84940:
            t8 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite(MEM64(x22));
            t9 = Pixelfactor.IP.UnityRichTextHelper.SizeMultiplier(t8, 0);
            t10 = System.Text.StringBuilder.Append(x20, t9);
            if (this.<ActiveFleetOrder>k__BackingField == 0) {
                x0 = t10;
                goto L_1E84A98;
            }
            x0 = t10;
            x8 = this.<ActiveFleetOrder>k__BackingField;
            x9 = 1;
            L_1E84974:
            if (MEM64(x8 + 0x40) == 0) goto L_1E84A98;
            if (MEM32(MEM64(x8 + 0x40) + 0x30) <= 0) goto L_1E849CC;
            if ((x9 & 1) != 0) {
                x22 = &slot("Clock" /* string literal */);
                goto L_1E849A4;
            }
            System.Text.StringBuilder.Append(x20, MEM64(x21));
            x22 = &slot("Clock" /* string literal */);
            L_1E849A4:
            t11 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite(MEM64(x22));
            t12 = Pixelfactor.IP.UnityRichTextHelper.SizeMultiplier(t11, 0);
            System.Text.StringBuilder.Append(x20, t12);
            L_1E849CC:
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            if (this.OrderLabel == 0) {
                x0 = t13;
                goto L_1E84A98;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(this.OrderLabel) + 0x558))(this.OrderLabel, t13, MEM64(MEM64(this.OrderLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = this.<ActiveFleetOrder>k__BackingField;
                x20 = this.OrderStatusLabel;
                goto L_1E84A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = this.<ActiveFleetOrder>k__BackingField;
            x20 = this.OrderStatusLabel;
            L_1E84A14:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1E84A30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1E84A30:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1E84A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1E84A44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E84A98;
            }
            t15 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x19 == 0) {
                x0 = t15;
                goto L_1E84A98;
            }
            t16 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusText(x19, t15);
            if (x20 == 0) {
                x0 = t16;
                goto L_1E84A98;
            }
            goto MEM64(MEM64(x20) + 0x558); // indirect jump / switch
            L_1E84A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E84A9C Offset: 0x1E84A9C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E84AA4 Offset: 0x1E84AA4
        private void <Awake>b__8_0()
        {
            if ((*(0x3B0A565) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E84AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A565) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E84AD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<ActiveFleetOrder>k__BackingField;
                goto L_1E84AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<ActiveFleetOrder>k__BackingField;
            L_1E84AEC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E84B88;
            if (this.<ActiveFleetOrder>k__BackingField == 0) {
                x0 = t1;
                goto L_1E84B94;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.<ActiveFleetOrder>k__BackingField + 0x40);
                goto L_1E84B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.<ActiveFleetOrder>k__BackingField + 0x40);
            L_1E84B1C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E84B88;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1E84B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E84B50:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E84B94;
            if (this.<ActiveFleetOrder>k__BackingField == 0) goto L_1E84B94;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetOrderSettingsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.<ActiveFleetOrder>k__BackingField + 0x38), MEM64(this.<ActiveFleetOrder>k__BackingField + 0x40)); // tail call
            return;
            L_1E84B88:
            return;
            L_1E84B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
