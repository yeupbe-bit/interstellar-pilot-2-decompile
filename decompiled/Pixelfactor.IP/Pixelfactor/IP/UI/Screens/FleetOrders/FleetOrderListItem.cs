// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetOrders
// TypeDefIndex: 758
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetOrders
{
    public class FleetOrderListItem : MonoBehaviour
    {
        // ---- Fields ----
        public TextMeshProUGUI OrderLabel; // 0x18
        private FleetOrderListItem.DeleteFleetOrderHandler DeleteFleetOrderEvent; // 0x20
        public Button DeleteButton; // 0x28
        public Button SettingsButton; // 0x30
        private FleetOrder <FleetOrder>k__BackingField; // 0x38
        private Fleet <Fleet>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E84CEC Offset: 0x1E84CEC
        public void add_DeleteFleetOrderEvent(FleetOrderListItem.DeleteFleetOrderHandler value)
        {
            if ((*(0x3B0A566) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E84D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteFleetOrderHandler));
            *(0x3B0A566) = 1;
            L_1E84D20:
            x20 = (this + 0x20);
            x21 = this.DeleteFleetOrderEvent;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteFleetOrderHandler));
            L_1E84D2C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E84D54;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E84D80;
            }
            x8 = t1;
            L_1E84D54:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E84D2C;
            }
            return;
            L_1E84D80:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E84D88 Offset: 0x1E84D88
        public void remove_DeleteFleetOrderEvent(FleetOrderListItem.DeleteFleetOrderHandler value)
        {
            if ((*(0x3B0A567) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E84DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteFleetOrderHandler));
            *(0x3B0A567) = 1;
            L_1E84DBC:
            x20 = (this + 0x20);
            x21 = this.DeleteFleetOrderEvent;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteFleetOrderHandler));
            L_1E84DC8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E84DF0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E84E1C;
            }
            x8 = t1;
            L_1E84DF0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E84DC8;
            }
            return;
            L_1E84E1C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E84E24 Offset: 0x1E84E24
        public FleetOrder get_FleetOrder()
        {
            return this.<FleetOrder>k__BackingField;
        }

        // RVA: 0x1E84E2C Offset: 0x1E84E2C
        public void set_FleetOrder(FleetOrder value)
        {
            this.<FleetOrder>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E84E34 Offset: 0x1E84E34
        public Fleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x1E84E3C Offset: 0x1E84E3C
        public void set_Fleet(Fleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E84E44 Offset: 0x1E84E44
        public void Awake()
        {
            if ((*(0x3B0A568) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E84E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.<Awake>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A568) = 1;
            L_1E84E8C:
            if (this.DeleteButton == 0) goto L_1E84F30;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E84F30;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteButtonClick()));
            if (MEM64(this.DeleteButton + 0xF8) == 0) goto L_1E84F30;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeleteButton + 0xF8), x0);
            if (this.SettingsButton == 0) goto L_1E84F30;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E84F30;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.<Awake>b__15_0()));
            if (MEM64(this.SettingsButton + 0xF8) == 0) goto L_1E84F30;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SettingsButton + 0xF8), x0); // tail call
            return;
            L_1E84F30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E84F34 Offset: 0x1E84F34
        private void DeleteButtonClick()
        {
            if (this.DeleteFleetOrderEvent == 0) goto L_1E84F54;
            goto MEM64(this.DeleteFleetOrderEvent + 0x18); // indirect jump / switch
            L_1E84F54:
            return;
        }

        // RVA: 0x1E84F58 Offset: 0x1E84F58
        public void Refresh()
        {
        }

        // RVA: 0x1E84F60 Offset: 0x1E84F60
        private void RefreshOrderLabel(FleetOrder fleetOrder)
        {
            if ((*(0x3B0A569) & 1) != 0) {
                x1 = fleetOrder;
                x19 = this;
                x21 = fleetOrder;
                x22 = &slot(typeof(System.Text.StringBuilder));
                goto L_1E84FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rotate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Clock" /* string literal */);
            *(0x3B0A569) = 1;
            x22 = &slot(typeof(System.Text.StringBuilder));
            L_1E84FF0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E85240;
            System.Text.StringBuilder.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E85020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E85020:
            if (*(0x3B067FB) != 0) goto L_1E85040;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E85040:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E85054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E85054:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E85240;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                x23 = this.<Fleet>k__BackingField;
                goto L_1E8508C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            x23 = this.<Fleet>k__BackingField;
            L_1E8508C:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) {
                x23 = 0;
                goto L_1E850B0;
            }
            if (this.<Fleet>k__BackingField == 0) {
                x0 = t2;
                goto L_1E85240;
            }
            x23 = MEM64(this.<Fleet>k__BackingField + 0x20);
            L_1E850B0:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_1E850C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_1E850C8:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetFleetOrderText(fleetOrder, x22, x23);
            t4 = System.Text.StringBuilder.Append(x20, t3);
            if (this.<FleetOrder>k__BackingField == 0) {
                x0 = t4;
                goto L_1E85240;
            }
            if (MEM32(this.<FleetOrder>k__BackingField + 0x38) != 2) {
                x21 = &slot(" " /* string literal */);
                x8 = this.<FleetOrder>k__BackingField;
                goto L_1E85158;
            }
            System.Text.StringBuilder.Append(x20, " " /* string literal */);
            t5 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite("Rotate" /* string literal */);
            t6 = Pixelfactor.IP.UnityRichTextHelper.SizeMultiplier(t5, 0);
            t7 = System.Text.StringBuilder.Append(x20, t6);
            if (this.<FleetOrder>k__BackingField == 0) {
                x0 = t7;
                goto L_1E85240;
            }
            x21 = &slot(" " /* string literal */);
            x8 = this.<FleetOrder>k__BackingField;
            x9 = 1;
            goto L_1E8515C;
            L_1E85158:
            x9 = 0;
            L_1E8515C:
            if (MEM8(x8 + 0x20) != 0) goto L_1E851B4;
            if ((x9 & 1) != 0) {
                x22 = &slot("Credits" /* string literal */);
                goto L_1E85180;
            }
            System.Text.StringBuilder.Append(x20, MEM64(x21));
            x22 = &slot("Credits" /* string literal */);
            L_1E85180:
            t8 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite(MEM64(x22));
            t9 = Pixelfactor.IP.UnityRichTextHelper.SizeMultiplier(t8, 0);
            t10 = System.Text.StringBuilder.Append(x20, t9);
            if (this.<FleetOrder>k__BackingField == 0) {
                x0 = t10;
                goto L_1E85240;
            }
            x8 = this.<FleetOrder>k__BackingField;
            x9 = 1;
            L_1E851B4:
            if (MEM32(x8 + 0x30) <= 0) goto L_1E85204;
            if ((x9 & 1) != 0) {
                x22 = &slot("Clock" /* string literal */);
                goto L_1E851DC;
            }
            System.Text.StringBuilder.Append(x20, MEM64(x21));
            x22 = &slot("Clock" /* string literal */);
            L_1E851DC:
            t11 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite(MEM64(x22));
            t12 = Pixelfactor.IP.UnityRichTextHelper.SizeMultiplier(t11, 0);
            System.Text.StringBuilder.Append(x20, t12);
            L_1E85204:
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            if (this.OrderLabel == 0) {
                x0 = t13;
                goto L_1E85240;
            }
            goto MEM64(MEM64(this.OrderLabel) + 0x558); // indirect jump / switch
            L_1E85240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E85244 Offset: 0x1E85244
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E8524C Offset: 0x1E8524C
        private void <Awake>b__15_0()
        {
            if ((*(0x3B0A56A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E85280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A56A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E85280:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<FleetOrder>k__BackingField;
                goto L_1E85294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<FleetOrder>k__BackingField;
            L_1E85294:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E852F8;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E852C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E852C8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E85304;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetOrderSettingsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Fleet>k__BackingField, this.<FleetOrder>k__BackingField); // tail call
            return;
            L_1E852F8:
            return;
            L_1E85304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
