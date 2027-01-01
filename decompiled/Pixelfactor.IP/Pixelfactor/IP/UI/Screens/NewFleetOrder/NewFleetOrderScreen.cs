// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.NewFleetOrder
// TypeDefIndex: 663
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.NewFleetOrder
{
    public class NewFleetOrderScreen : EngineScreen
    {
        // ---- Fields ----
        public bool StackOrder; // 0xB2
        public OrdersScreenCategory OrderCategory; // 0xB4
        private List<IOrderButton> orderButtons; // 0xB8
        public Text FleetNameLabel; // 0xC0
        private NewOrderTarget orderTarget; // 0xC8
        public Transform OrderButtonsContainer; // 0xD0
        private Action <OrderIssuedCallback>k__BackingField; // 0xD8

        // ---- Methods ----

        // RVA: 0x21E5654 Offset: 0x21E5654
        protected override void awake()
        {
            Pixelfactor.IP.UI.EngineScreen.awake(this);
        }

        // RVA: 0x21E5884 Offset: 0x21E5884
        public Action get_OrderIssuedCallback()
        {
            return this.<OrderIssuedCallback>k__BackingField;
        }

        // RVA: 0x21E588C Offset: 0x21E588C
        public void set_OrderIssuedCallback(Action value)
        {
            this.<OrderIssuedCallback>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xD8), value); // tail call
            return;
        }

        // RVA: 0x21E5894 Offset: 0x21E5894
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.orderTarget == 0) goto L_21E58C8;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshOrderButtonsEnabled(this);
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshFleetNameText(this);
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshVisibleOrderButtons(this); // tail call
            return;
            L_21E58C8:
            return;
        }

        // RVA: 0x21E5E48 Offset: 0x21E5E48
        private void RefreshFleetNameText()
        {
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.GetFleetNameText(this.orderTarget);
            if (this.FleetNameLabel == 0) {
                x0 = t1;
                goto L_21E5E74;
            }
            goto MEM64(MEM64(this.FleetNameLabel) + 0x5E8); // indirect jump / switch
            L_21E5E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E5F40 Offset: 0x21E5F40
        public static string GetFleetNameText(NewOrderTarget orderTarget)
        {
            if ((*(0x3B0C561) & 1) != 0) {
                x0 = orderTarget;
                x19 = orderTarget;
                goto L_21E6000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Fleet, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Unit, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c.<GetFleetNameText>b__13_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c.<GetFleetNameText>b__13_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple fleets]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple targets]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Multiple ships]" /* string literal */);
            *(0x3B0C561) = 1;
            L_21E6000:
            if (orderTarget == 0) goto L_21E61E4;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_MixedUnitsAndFleets(orderTarget);
            if ((t1 & 1) == 0) goto L_21E601C;
            x8 = &slot("[Multiple targets]" /* string literal */);
            goto L_21E6088;
            L_21E601C:
            t2 = System.Linq.Enumerable.Count<object>(MEM64(orderTarget + 0x38));
            if (t2 == 0) {
                x20 = &slot(", " /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c));
                goto L_21E6064;
            }
            t3 = System.Linq.Enumerable.Count<object>(MEM64(orderTarget + 0x38));
            if (t3 <= 3) {
                x20 = &slot(", " /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c));
                goto L_21E609C;
            }
            x8 = &slot("[Multiple ships]" /* string literal */);
            goto L_21E6088;
            L_21E6064:
            t4 = System.Linq.Enumerable.Count<object>(MEM64(orderTarget + 0x30));
            if (t4 <= 3) goto L_21E612C;
            x8 = &slot("[Multiple fleets]" /* string literal */);
            L_21E6088:
            return MEM64(x8);
            L_21E609C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x19 = MEM64(orderTarget + 0x38);
                goto L_21E60B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x19 = MEM64(orderTarget + 0x38);
            L_21E60B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(x20);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21E6120;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x20);
                x21 = &slot(typeof(System.Func<Unit, string>));
                goto L_21E60DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = MEM64(x20);
            x21 = &slot(typeof(System.Func<Unit, string>));
            L_21E60DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E61E4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c.<GetFleetNameText>b__13_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21E6120:
            x8 = &slot(methodof(System.Linq.Enumerable.Select<Unit, string>()));
            goto L_21E61B8;
            L_21E612C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x19 = MEM64(x19 + 0x30);
                goto L_21E6144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x19 = MEM64(x19 + 0x30);
            L_21E6144:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(x20);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21E61B0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x20);
                x21 = &slot(typeof(System.Func<Fleet, string>));
                goto L_21E616C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = MEM64(x20);
            x21 = &slot(typeof(System.Func<Fleet, string>));
            L_21E616C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E61E4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c.<GetFleetNameText>b__13_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21E61B0:
            x8 = &slot(methodof(System.Linq.Enumerable.Select<Fleet, string>()));
            L_21E61B8:
            t5 = System.Linq.Enumerable.Select<object, object>(x19, x21);
            return System.String.Join(x20, t5); // tail call
            L_21E61E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E5670 Offset: 0x21E5670
        private void FindOrderButtons()
        {
            if ((*(0x3B0C562) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E56F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<OrderButton>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IOrderButton>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IOrderButton>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.OrderButton_Ordered()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.OrderButton_Ordering()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderingHandler));
            *(0x3B0C562) = 1;
            L_21E56F4:
            if (this.orderButtons == 0) goto L_21E587C;
            MEM32(this.orderButtons + 0x18) = 0;
            MEM32(this.orderButtons + 0x1C) = (MEM32(this.orderButtons + 0x1C) + 1);
            if (MEM32(this.orderButtons + 0x18) < 1) {
                x2 = MEM32(this.orderButtons + 0x18);
                goto L_21E5720;
            }
            System.Array.Clear(MEM64(this.orderButtons + 0x10), 0, MEM32(this.orderButtons + 0x18));
            L_21E5720:
            if (this.OrderButtonsContainer == 0) {
                x0 = this.OrderButtonsContainer;
                goto L_21E587C;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this.OrderButtonsContainer);
            if (t1 == 0) {
                x0 = t1;
                goto L_21E587C;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_21E5860;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<IOrderButton>.Add()));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderedHandler));
            x26 = &slot(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.OrderButton_Ordered()));
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderingHandler));
            x28 = &slot(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.OrderButton_Ordering()));
            x8 = MEM32(t1 + 0x18);
            L_21E5778:
            if (x23 >= x8) goto L_21E5880;
            if (this.orderButtons == 0) {
                x0 = this.orderButtons;
                goto L_21E587C;
            }
            MEM32(this.orderButtons + 0x1C) = (MEM32(this.orderButtons + 0x1C) + 1);
            if (MEM64(this.orderButtons + 0x10) == 0) {
                x0 = this.orderButtons;
                goto L_21E587C;
            }
            if (MEM64(this.orderButtons + 0x18) >= MEM32(MEM64(this.orderButtons + 0x10) + 0x18)) {
                x0 = this.orderButtons;
                x21 = MEM64((x20 + x23) + 0x20);
                x9 = MEM64(x24);
                goto L_21E57D8;
            }
            MEM32(this.orderButtons + 0x18) = (MEM64(this.orderButtons + 0x18) + 1);
            MEM64((MEM64(this.orderButtons + 0x10) + MEM64(this.orderButtons + 0x18)) + 0x20) = MEM64((x20 + x23) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this.orderButtons + 0x10) + MEM64(this.orderButtons + 0x18)) + 0x20), MEM64((x20 + x23) + 0x20));
            x21 = MEM64((x20 + x23) + 0x20);
            goto L_21E57EC;
            L_21E57D8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_21E57EC:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_21E587C;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderedHandler.ctor(x0, this, MEM64(x26));
            if (x21 == 0) goto L_21E587C;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.add_Ordered(x21, x0);
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_21E587C;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderingHandler.ctor(x0, this, MEM64(x28));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.add_Ordering(x21, x0);
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21E5778;
            }
            L_21E5860:
            return;
            L_21E587C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5880:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21E6260 Offset: 0x21E6260
        private void OrderButton_Ordering(OrderButton sender, out bool stack)
        {
            MEM8(stack) = this.StackOrder;
            return;
        }

        // RVA: 0x21E626C Offset: 0x21E626C
        public void SetCombatCategory()
        {
            this.OrderCategory = 1;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshVisibleOrderButtons(this); // tail call
            return;
        }

        // RVA: 0x21E6280 Offset: 0x21E6280
        public void SetTradeCategory()
        {
            this.OrderCategory = 3;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshVisibleOrderButtons(this); // tail call
            return;
        }

        // RVA: 0x21E628C Offset: 0x21E628C
        public void SetSpecialCategory()
        {
            this.OrderCategory = 2;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshVisibleOrderButtons(this); // tail call
            return;
        }

        // RVA: 0x21E5E78 Offset: 0x21E5E78
        public void RefreshVisibleOrderButtons()
        {
            if ((*(0x3B0C563) & 1) != 0) {
                x19 = this;
                goto L_21E5EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<OrdersScreenButtonCategory>()));
            *(0x3B0C563) = 1;
            L_21E5EA8:
            if (this.OrderButtonsContainer == 0) {
                x0 = this.OrderButtonsContainer;
                goto L_21E5F38;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this.OrderButtonsContainer, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_21E5F38;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_21E5F28;
            x0 = t1;
            x20 = t1;
            x22 = 0;
            x8 = MEM32(t1 + 0x18);
            L_21E5EDC:
            if (x22 >= x8) goto L_21E5F3C;
            if (MEM64((x20 + x22) + 0x20) == 0) goto L_21E5F38;
            t2 = UnityEngine.Component.get_gameObject(MEM64((x20 + x22) + 0x20));
            if (t2 == 0) {
                x0 = t2;
                goto L_21E5F38;
            }
            UnityEngine.GameObject.SetActive(t2, (this.OrderCategory == MEM32(MEM64((x20 + x22) + 0x20) + 0x18) ? 1 : 0));
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21E5EDC;
            }
            L_21E5F28:
            return;
            L_21E5F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5F3C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21E6298 Offset: 0x21E6298
        public void SetNavigationCategory()
        {
            this.OrderCategory = 0;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshVisibleOrderButtons(this); // tail call
            return;
        }

        // RVA: 0x21E6278 Offset: 0x21E6278
        private void SetOrderCategory(OrdersScreenCategory category)
        {
            this.OrderCategory = category;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.RefreshVisibleOrderButtons(this); // tail call
            return;
        }

        // RVA: 0x21E62A0 Offset: 0x21E62A0
        private void OrderButton_Ordered(OrderButton sender)
        {
            if ((*(0x3B0C564) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                goto L_21E62F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C564) = 1;
            L_21E62F4:
            if (this.orderTarget == 0) goto L_21E64AC;
            if (MEM64(this.orderTarget + 0x30) == 0) {
                x20 = MEM64(this.orderTarget + 0x30);
                goto L_21E64E4;
            }
            if (MEM16(MEM64(MEM64(this.orderTarget + 0x30)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = MEM64(this.orderTarget + 0x30);
                goto L_21E633C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(MEM64(this.orderTarget + 0x30)) + 0xB0) + 8);
            x20 = MEM64(this.orderTarget + 0x30);
            x8 = MEM64(MEM64(this.orderTarget + 0x30));
            x9 = MEM16(MEM64(MEM64(this.orderTarget + 0x30)) + 0x12A);
            L_21E6324:
            if (MEM64(x10 - 0x8) == x1) goto L_21E634C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6324;
            }
            L_21E633C:
            il2cpp_helper_0xB00148(x20);
            goto L_21E6358;
            L_21E634C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E6358:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21E64E8;
            }
            x0 = t1;
            x20 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x23 = &slot(typeof(System.IDisposable));
            L_21E6384:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21E63B4;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E639C:
            if (MEM64(x10 - 0x8) == x1) goto L_21E63C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E639C;
            }
            L_21E63B4:
            il2cpp_helper_0xB00148(x20);
            goto L_21E63D0;
            L_21E63C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E63D0:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E6448;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21E6410;
            }
            x0 = t2;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E63F8:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6420;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E63F8;
            }
            L_21E6410:
            il2cpp_helper_0xB00148(x20);
            goto L_21E642C;
            L_21E6420:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E642C:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21E64E0;
            }
            Pixelfactor.IP.Engine.Fleet.AssignNextOrderIfNoCurrentOrder(t3);
            goto L_21E6384;
            L_21E6448:
            x21 = 0;
            L_21E644C:
            if (x20 == 0) goto L_21E64A8;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21E6480;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E6468:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6490;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6468;
            }
            L_21E6480:
            il2cpp_helper_0xB00148(x20);
            goto L_21E649C;
            L_21E6490:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E649C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E64A8:
            if (x21 != 0) goto L_21E64EC;
            L_21E64AC:
            if (this.<OrderIssuedCallback>k__BackingField == 0) goto L_21E64D0;
            goto MEM64(this.<OrderIssuedCallback>k__BackingField + 0x18); // indirect jump / switch
            L_21E64D0:
            return;
            L_21E64E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E64E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E64E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E64EC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21E6500;
            L_21E6500:
            if (x1 != 1) {
                x22 = x0;
                goto L_21E6520;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x21 = MEM64(t5);
            goto L_21E644C;
            L_21E6520:
            if (x20 == 0) {
                x21 = 0;
                goto L_21E6580;
            }
            x21 = 0;
            L_21E6528:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21E6558;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E6540:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6568;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6540;
            }
            L_21E6558:
            il2cpp_helper_0xB00148(x20);
            goto L_21E6574;
            L_21E6568:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E6574:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E6580:
            if (x21 != 0) goto L_21E658C;
            _Unwind_Resume(x22);
            L_21E658C:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21E6528;
            }
            x22 = x0;
            goto L_21E6580;
        }

        // RVA: 0x21E65A4 Offset: 0x21E65A4
        private int GetButtonOrder(IOrderButton button)
        {
            if ((*(0x3B0C565) & 1) != 0) {
                x0 = this;
                x1 = button;
                x19 = button;
                x20 = this;
                goto L_21E65E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.IOrderButton));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IOrderButton>.IndexOf()));
            *(0x3B0C565) = 1;
            L_21E65E0:
            if (button == 0) goto L_21E668C;
            if (MEM16(MEM64(button) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.IOrderButton);
                goto L_21E661C;
            }
            x1 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.IOrderButton);
            x10 = (MEM64(MEM64(button) + 0xB0) + 8);
            x8 = MEM64(button);
            x9 = MEM16(MEM64(button) + 0x12A);
            L_21E6604:
            if (MEM64(x10 - 0x8) == x1) goto L_21E662C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6604;
            }
            L_21E661C:
            il2cpp_helper_0xB00148(button);
            goto L_21E663C;
            L_21E662C:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_21E663C:
            t1 = INDIRECT_CALL(MEM64(x0))(button, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_21E668C;
            }
            if (this.orderButtons == 0) {
                x0 = this.orderButtons;
                goto L_21E668C;
            }
            t2 = System.Collections.Generic.List<object>.IndexOf(this.orderButtons, button);
            return (t2 + (MEM8(t1 + 0xD0) == 0 ? 0x3e8 : 0));
            L_21E668C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E58D0 Offset: 0x21E58D0
        private void RefreshOrderButtonsEnabled()
        {
            if ((*(0x3B0C566) & 1) != 0) {
                x19 = this;
                goto L_21E5994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<IOrderButton, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IOrderButton, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<IOrderButton>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<IOrderButton>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.IOrderButton));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IOrderButton>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<RefreshOrderButtonsEnabled>b__24_0()));
            *(0x3B0C566) = 1;
            L_21E5994:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.orderButtons == 0) {
                x0 = this.orderButtons;
                goto L_21E5D0C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.orderButtons);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.IOrderButton));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<IOrderButton>));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerable<IOrderButton>));
            x27 = &slot(methodof(System.Linq.Enumerable.OrderBy<IOrderButton, int>()));
            x28 = &slot(methodof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<RefreshOrderButtonsEnabled>b__24_0()));
            L_21E5A10:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E5A84;
            }
            if (0x3b0c000 == 0) {
                x0 = t2;
                goto L_21E5CFC;
            }
            if (MEM16(*(0x3B0C000) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x20 = 0x3b0c000;
                goto L_21E5A58;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(*(0x3B0C000) + 0xB0) + 8);
            x20 = 0x3b0c000;
            x8 = *(0x3B0C000);
            x9 = MEM16(*(0x3B0C000) + 0x12A);
            L_21E5A40:
            if (MEM64(x10 - 0x8) == x1) goto L_21E5A68;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E5A40;
            }
            L_21E5A58:
            il2cpp_helper_0xB00148(x20);
            goto L_21E5A74;
            L_21E5A68:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E5A74:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t3;
            goto L_21E5A10;
            L_21E5A84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_21E5D0C;
            System.Func<object, int>.ctor(x0, this, MEM64(x28));
            t4 = System.Linq.Enumerable.OrderBy<object, int>(this.orderButtons, x0);
            if (t4 == 0) {
                x0 = t4;
                x21 = x0;
                goto L_21E5D0C;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x19 = t4;
                x21 = x0;
                goto L_21E5AFC;
            }
            x0 = t4;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x19 = t4;
            x21 = x0;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_21E5AE4:
            if (MEM64(x10 - 0x8) == x1) goto L_21E5B0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E5AE4;
            }
            L_21E5AFC:
            il2cpp_helper_0xB00148(x19);
            goto L_21E5B18;
            L_21E5B0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E5B18:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x19 = t5;
                goto L_21E5D10;
            }
            x0 = t5;
            x19 = t5;
            x20 = 0;
            L_21E5B30:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21E5B60;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21E5B48:
            if (MEM64(x10 - 0x8) == x1) goto L_21E5B70;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E5B48;
            }
            L_21E5B60:
            il2cpp_helper_0xB00148(x19);
            goto L_21E5B7C;
            L_21E5B70:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E5B7C:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21E5C70;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21E5BBC;
            }
            x0 = t6;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21E5BA4:
            if (MEM64(x10 - 0x8) == x1) goto L_21E5BCC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E5BA4;
            }
            L_21E5BBC:
            il2cpp_helper_0xB00148(x19);
            goto L_21E5BD8;
            L_21E5BCC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E5BD8:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                x21 = t7;
                goto L_21E5D00;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x21 = t7;
                goto L_21E5C1C;
            }
            x0 = t7;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x21 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_21E5C04:
            if (MEM64(x10 - 0x8) == x1) goto L_21E5C2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E5C04;
            }
            L_21E5C1C:
            il2cpp_helper_0xB00148(x21);
            goto L_21E5C3C;
            L_21E5C2C:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_21E5C3C:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_21E5D04;
            }
            t9 = UnityEngine.Component.get_transform(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_21E5D08;
            }
            UnityEngine.Transform.SetSiblingIndex(t9, x20);
            x20 = (x20 + 1);
            goto L_21E5B30;
            L_21E5C70:
            x21 = 0;
            L_21E5C74:
            if (x19 == 0) goto L_21E5CD8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21E5CB0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21E5C98:
            if (MEM64(x10 - 0x8) == x1) goto L_21E5CC0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E5C98;
            }
            L_21E5CB0:
            il2cpp_helper_0xB00148(x19);
            goto L_21E5CCC;
            L_21E5CC0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E5CCC:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E5CD8:
            if (x21 != 0) goto L_21E5D14;
            return;
            L_21E5CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5D04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E5D14:
            il2cpp_helper_0xAF5570(x21);
            goto L_21E5D9C;
            L_21E5D9C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21E5DBC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x21 = MEM64(t11);
            goto L_21E5C74;
            L_21E5DBC:
            if (x19 == 0) {
                x21 = 0;
                goto L_21E5E24;
            }
            x21 = 0;
            L_21E5DC4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21E5DFC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21E5DE4:
            if (MEM64(x10 - 0x8) == x1) goto L_21E5E0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E5DE4;
            }
            L_21E5DFC:
            il2cpp_helper_0xB00148(x19);
            goto L_21E5E18;
            L_21E5E0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E5E18:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E5E24:
            if (x21 != 0) goto L_21E5E30;
            _Unwind_Resume(x20);
            L_21E5E30:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_21E5DC4;
            }
            x20 = x0;
            goto L_21E5E24;
        }

        // RVA: 0x21E6690 Offset: 0x21E6690
        public NewOrderTarget get_OrderTarget()
        {
            return this.orderTarget;
        }

        // RVA: 0x21E6698 Offset: 0x21E6698
        public void set_OrderTarget(NewOrderTarget value)
        {
            if ((*(0x3B0C567) & 1) != 0) {
                x19 = this;
                x21 = value;
                goto L_21E6704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.IOrderButton));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IOrderButton>.GetEnumerator()));
            *(0x3B0C567) = 1;
            L_21E6704:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.orderTarget == value) goto L_21E6808;
            this.orderTarget = value;
            IL2CPP_WRITE_BARRIER((this + 0xC8), value);
            if (this.orderButtons == 0) {
                x0 = this.orderButtons;
                goto L_21E6824;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.orderButtons);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = (this + 0xC8);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<IOrderButton>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.IOrderButton));
            L_21E6770:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E67F0;
            }
            if (value == 0) {
                x0 = t2;
                goto L_21E6820;
            }
            if (MEM16(MEM64(value) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x22 = MEM64(x20);
                goto L_21E67BC;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(value) + 0xB0) + 8);
            x22 = MEM64(x20);
            x8 = MEM64(value);
            x9 = MEM16(MEM64(value) + 0x12A);
            L_21E67A4:
            if (MEM64(x10 - 0x8) == x1) goto L_21E67CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E67A4;
            }
            L_21E67BC:
            il2cpp_helper_0xB00148(value);
            goto L_21E67DC;
            L_21E67CC:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_21E67DC:
            t3 = INDIRECT_CALL(MEM64(x0))(value, x22, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            x0 = t3;
            goto L_21E6770;
            L_21E67F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21E67FC:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            L_21E6808:
            return;
            L_21E6820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E6830;
            L_21E6830:
            if (x1 != 1) {
                x20 = x0;
                goto L_21E6864;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_21E67FC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_21E6864:
            x21 = 0;
            goto L_21E6870;
            L_21E6870:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21E6888;
            _Unwind_Resume(x20);
            L_21E6888:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21E6894 Offset: 0x21E6894
        public void .ctor()
        {
            if ((*(0x3B0C568) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<IOrderButton>));
                goto L_21E68D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IOrderButton>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<IOrderButton>));
            *(0x3B0C568) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<IOrderButton>));
            L_21E68D4:
            this.StackOrder = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21E6924;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            this.orderButtons = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_21E6924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E6928 Offset: 0x21E6928
        private int <RefreshOrderButtonsEnabled>b__24_0(IOrderButton e)
        {
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.GetButtonOrder(this, e); // tail call
        }
    }
}
