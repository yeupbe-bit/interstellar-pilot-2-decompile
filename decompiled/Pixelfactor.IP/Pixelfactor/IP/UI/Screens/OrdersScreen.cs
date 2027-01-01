// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 336
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class OrdersScreen : EngineScreen
    {
        // ---- Fields ----
        public Button RenameFleetButton; // 0xB8
        public Button FleetCargoButton; // 0xC0
        public UnitContextButton UnitContextButton; // 0xC8
        public OrdersScreenShipList OrdersScreenShipList; // 0xD0
        public Button ClearOrdersButton; // 0xD8
        public Button NewOrderButton; // 0xE0
        public bool NavigateBackWhenFleetInvalid; // 0xE8
        public TextMeshProUGUI FleetNameLabel; // 0xF0
        public Text CurrentLocationLabel; // 0xF8
        private static double ordersButtonAndTextUpdateFrequency; // 0x0
        private double nextUpdateOrdersButtonAndText; // 0x100
        public Transform FleetOrdersTransform; // 0x108
        public FleetActiveOrderListItem FleetActiveOrderListItem; // 0x110
        public FleetOrderListItem FleetOrderListItemPrefab; // 0x118
        private List<FleetOrderListItem> fleetOrderListItems; // 0x120
        public TextMeshProUGUI NoOrdersText; // 0x128
        private Fleet orderedFleet; // 0x130
        public Button FleetSettingsButton; // 0x138

        // ---- Methods ----

        // RVA: 0x215AAD4 Offset: 0x215AAD4
        public Fleet get_OrderedFleet()
        {
            return this.orderedFleet;
        }

        // RVA: 0x215AADC Offset: 0x215AADC
        public void set_OrderedFleet(Fleet value)
        {
            if ((*(0x3B0BFEB) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215AB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFEB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_215AB18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.orderedFleet;
                goto L_215AB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.orderedFleet;
            L_215AB2C:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_215AB70;
            this.orderedFleet = value;
            IL2CPP_WRITE_BARRIER((this + 0x130), value);
            goto MEM64(this.ordersButtonAndTextUpdateFrequency + 0x208); // indirect jump / switch
            L_215AB70:
            return;
        }

        // RVA: 0x215AB80 Offset: 0x215AB80
        protected override void awake()
        {
            if ((*(0x3B0BFEC) & 1) != 0) {
                x19 = this;
                goto L_215AC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteFleetOrderHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteFleetOrderHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrderListItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.ClearOrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.FleetActiveOrderListItem_DeleteFleetOrderEvent()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.FleetCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.FleetSettingsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.NewFleetOrderListItem_DeleteFleetOrderEvent()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.NewOrderButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<awake>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<FleetOrderListItem>()));
            *(0x3B0BFEC) = 1;
            L_215AC4C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(UnityEngine.Vector3));
            x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.NewFleetOrderListItem_DeleteFleetOrderEvent()));
            x25 = 0x3b06000;
            x26 = 0x3b07000;
            x27 = &slot(methodof(System.Collections.Generic.List<FleetOrderListItem>.Add()));
            x28 = 0;
            L_215AC8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_215AC9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_215AC9C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_215ACB4;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x7FB) = 1;
            L_215ACB4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_215ACC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_215ACC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_215AFBC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_215AFBC;
            }
            if (x28 >= MEM32(t1 + 0x590)) goto L_215ADEC;
            t2 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.FleetOrderListItemPrefab, this.FleetOrdersTransform);
            if (t2 == 0) {
                x0 = t2;
                goto L_215AFBC;
            }
            t3 = UnityEngine.Component.get_transform(t2);
            if (MEM8(x26 + 0xB17) != 0) {
                x0 = t3;
                x22 = t2;
                x23 = t3;
                goto L_215AD30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0xB17) = 1;
            x22 = t2;
            x23 = t3;
            L_215AD30:
            if (x23 == 0) goto L_215AFBC;
            UnityEngine.Transform.set_localScale(x23, 0);
            if (this.fleetOrderListItems == 0) {
                x0 = this.fleetOrderListItems;
                goto L_215AFBC;
            }
            MEM32(this.fleetOrderListItems + 0x1C) = (MEM32(this.fleetOrderListItems + 0x1C) + 1);
            if (MEM64(this.fleetOrderListItems + 0x10) == 0) {
                x0 = this.fleetOrderListItems;
                goto L_215AFBC;
            }
            if (MEM64(this.fleetOrderListItems + 0x18) >= MEM32(MEM64(this.fleetOrderListItems + 0x10) + 0x18)) {
                x0 = this.fleetOrderListItems;
                x9 = MEM64(x27);
                goto L_215ADA0;
            }
            MEM32(this.fleetOrderListItems + 0x18) = (MEM64(this.fleetOrderListItems + 0x18) + 1);
            MEM64((MEM64(this.fleetOrderListItems + 0x10) + MEM64(this.fleetOrderListItems + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this.fleetOrderListItems + 0x10) + MEM64(this.fleetOrderListItems + 0x18)) + 0x20), x22);
            goto L_215ADB4;
            L_215ADA0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_215ADB4:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_215AFBC;
            Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.DeleteFleetOrderHandler.ctor(x0, this, MEM64(x24));
            Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.add_DeleteFleetOrderEvent(x22, x0);
            x28 = (x28 + 1);
            goto L_215AC8C;
            L_215ADEC:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteFleetOrderHandler));
            if (x0 == 0) goto L_215AFBC;
            Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.DeleteFleetOrderHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.FleetActiveOrderListItem_DeleteFleetOrderEvent()));
            if (this.FleetActiveOrderListItem == 0) goto L_215AFBC;
            Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.add_DeleteFleetOrderEvent(this.FleetActiveOrderListItem, x0);
            if (this.NewOrderButton == 0) goto L_215AFBC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215AFBC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.NewOrderButtonClick()));
            if (MEM64(this.NewOrderButton + 0xF8) == 0) goto L_215AFBC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NewOrderButton + 0xF8), x0);
            if (this.ClearOrdersButton == 0) goto L_215AFBC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215AFBC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.ClearOrdersButtonClick()));
            if (MEM64(this.ClearOrdersButton + 0xF8) == 0) goto L_215AFBC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearOrdersButton + 0xF8), x0);
            if (this.FleetSettingsButton == 0) goto L_215AFBC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215AFBC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.FleetSettingsButtonClick()));
            if (MEM64(this.FleetSettingsButton + 0xF8) == 0) goto L_215AFBC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetSettingsButton + 0xF8), x0);
            if (this.FleetCargoButton == 0) goto L_215AFBC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215AFBC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.FleetCargoButtonClick()));
            if (MEM64(this.FleetCargoButton + 0xF8) == 0) goto L_215AFBC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetCargoButton + 0xF8), x0);
            if (this.RenameFleetButton == 0) goto L_215AFBC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215AFBC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<awake>b__21_0()));
            if (MEM64(this.RenameFleetButton + 0xF8) == 0) goto L_215AFBC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameFleetButton + 0xF8), x0); // tail call
            return;
            L_215AFBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215AFC0 Offset: 0x215AFC0
        private void FleetCargoButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_215AFEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_215AFEC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_215B01C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.orderedFleet); // tail call
            return;
            L_215B01C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B020 Offset: 0x215B020
        private void ClearOrdersButtonClick()
        {
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215B050;
            }
            Pixelfactor.IP.Engine.Fleet.ClearOrders(this.orderedFleet);
            goto MEM64(this.ordersButtonAndTextUpdateFrequency + 0x208); // indirect jump / switch
            L_215B050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B054 Offset: 0x215B054
        private void FleetSettingsButtonClick()
        {
            if ((*(0x3B0BFED) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_215B088;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFED) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_215B088:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.orderedFleet;
                goto L_215B09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.orderedFleet;
            L_215B09C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_215B100;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_215B0D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_215B0D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_215B10C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetSettingsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.orderedFleet); // tail call
            return;
            L_215B100:
            return;
            L_215B10C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B110 Offset: 0x215B110
        private void NewOrderButtonClick()
        {
            if ((*(0x3B0BFEE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_215B170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<NewOrderButtonClick>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot stack any more orders" /* string literal */);
            *(0x3B0BFEE) = 1;
            L_215B170:
            if (this.orderedFleet == 0) goto L_215B2BC;
            if (MEM64(this.orderedFleet + 0x180) == 0) goto L_215B2BC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM32(MEM64(this.orderedFleet + 0x180) + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_215B19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM32(MEM64(this.orderedFleet + 0x180) + 0x18);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_215B19C:
            if (*(0x3B067FB) != 0) goto L_215B1BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_215B1BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_215B1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_215B1D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_215B2BC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_215B2BC;
            }
            if (*(0x3B067FC) != 0) {
                x21 = MEM32(t1 + 0x590);
                goto L_215B20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = MEM32(t1 + 0x590);
            L_215B20C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_215B2BC;
            }
            if (x20 >= x21) goto L_215B288;
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_215B2BC;
            System.Action.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<NewOrderButtonClick>b__25_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowNewFleetOrderScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.orderedFleet, x0, 1); // tail call
            return;
            L_215B288:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), "Cannot stack any more orders" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_215B2BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B2C0 Offset: 0x215B2C0
        private void NewFleetOrderListItem_DeleteFleetOrderEvent(FleetOrderListItem sender, FleetOrder fleetOrder)
        {
            if ((*(0x3B0BFEF) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = fleetOrder;
                x20 = fleetOrder;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215B314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFEF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_215B314:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.orderedFleet;
                goto L_215B328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.orderedFleet;
            L_215B328:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_215B3B4;
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215B3D4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.orderedFleet) + 0x1C8))(this.orderedFleet, MEM64(MEM64(this.orderedFleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_215B3B4;
            if (this.orderedFleet == 0) {
                x0 = t2;
                goto L_215B3D4;
            }
            if (MEM64(this.orderedFleet + 0x180) == 0) {
                x0 = MEM64(this.orderedFleet + 0x180);
                goto L_215B3D4;
            }
            t3 = System.Collections.Generic.List<object>.Contains(MEM64(this.orderedFleet + 0x180), fleetOrder);
            if ((t3 & 1) == 0) goto L_215B3B4;
            if (this.orderedFleet == 0) {
                x0 = t3;
                goto L_215B3D4;
            }
            if (MEM64(this.orderedFleet + 0x180) == 0) {
                x0 = MEM64(this.orderedFleet + 0x180);
                goto L_215B3D4;
            }
            t4 = System.Collections.Generic.List<object>.Remove(MEM64(this.orderedFleet + 0x180), fleetOrder);
            if (fleetOrder == 0) {
                x0 = t4;
                goto L_215B3D4;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SafeDestroy(fleetOrder, this.orderedFleet);
            L_215B3B4:
            goto MEM64(this.ordersButtonAndTextUpdateFrequency + 0x208); // indirect jump / switch
            L_215B3D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B3D8 Offset: 0x215B3D8
        private void FleetActiveOrderListItem_DeleteFleetOrderEvent(FleetActiveOrderListItem sender, ActiveFleetOrder activeFleetOrder)
        {
            if ((*(0x3B0BFF0) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = activeFleetOrder;
                x20 = activeFleetOrder;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_215B414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFF0) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_215B414:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.orderedFleet;
                goto L_215B428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.orderedFleet;
            L_215B428:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_215B49C;
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215B4BC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.orderedFleet) + 0x1C8))(this.orderedFleet, MEM64(MEM64(this.orderedFleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_215B49C;
            if (this.orderedFleet == 0) {
                x0 = t2;
                goto L_215B4BC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.orderedFleet + 0x110);
                goto L_215B470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.orderedFleet + 0x110);
            L_215B470:
            t3 = UnityEngine.Object.op_Equality(x21, activeFleetOrder);
            if ((t3 & 1) == 0) goto L_215B49C;
            if (this.orderedFleet == 0) {
                x0 = t3;
                goto L_215B4BC;
            }
            if (MEM64(this.orderedFleet + 0x110) == 0) {
                x0 = MEM64(this.orderedFleet + 0x110);
                goto L_215B4BC;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.SafeDestroy(MEM64(this.orderedFleet + 0x110));
            L_215B49C:
            goto MEM64(this.ordersButtonAndTextUpdateFrequency + 0x208); // indirect jump / switch
            L_215B4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B4C0 Offset: 0x215B4C0
        protected override void refresh()
        {
            if ((*(0x3B0BFF1) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_215B514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.ShipList_SelectedItemsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            *(0x3B0BFF1) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_215B514:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.orderedFleet;
                goto L_215B528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.orderedFleet;
            L_215B528:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_215B65C;
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215B670;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.orderedFleet) + 0x1C8))(this.orderedFleet, MEM64(MEM64(this.orderedFleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_215B65C;
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshFleetNameText(this);
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshCurrentLocationText(this);
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshFleetOrderListItems(this);
            Pixelfactor.IP.UI.Screens.OrdersScreen.PopulateShipList(this);
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshContextButton(this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            if (x0 == 0) goto L_215B670;
            Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.ShipList_SelectedItemsChanged()));
            if (this.OrdersScreenShipList == 0) goto L_215B670;
            Pixelfactor.IP.UI.Controls.ScrollListBase.remove_SelectedItemsChanged(this.OrdersScreenShipList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            if (x0 == 0) goto L_215B670;
            Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.ShipList_SelectedItemsChanged()));
            if (this.OrdersScreenShipList == 0) goto L_215B670;
            Pixelfactor.IP.UI.Controls.ScrollListBase.add_SelectedItemsChanged(this.OrdersScreenShipList, x0);
            if (this.RenameFleetButton == 0) {
                x0 = this.RenameFleetButton;
                goto L_215B670;
            }
            t3 = UnityEngine.Component.get_gameObject(this.RenameFleetButton);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                x20 = this.orderedFleet;
                goto L_215B628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            x20 = this.orderedFleet;
            L_215B628:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t4;
                goto L_215B670;
            }
            UnityEngine.GameObject.SetActive(x19, (t4 & 1)); // tail call
            return;
            L_215B65C:
            return;
            L_215B670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B9B8 Offset: 0x215B9B8
        private void PopulateShipList()
        {
            if ((*(0x3B0BFF2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_215BA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Unit, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitComponentHolder, Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenByDescending<Unit, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c.<PopulateShipList>b__29_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c.<PopulateShipList>b__29_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c.<PopulateShipList>b__29_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c));
            *(0x3B0BFF2) = 1;
            L_215BA54:
            if (this.orderedFleet == 0) goto L_215BC64;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c);
                x20 = MEM64(this.orderedFleet + 0x128);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c));
                goto L_215BA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c);
            x20 = MEM64(this.orderedFleet + 0x128);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c));
            L_215BA7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_215BAE4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<UnitComponentHolder, Unit>));
                goto L_215BAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<UnitComponentHolder, Unit>));
            L_215BAA0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_215BC64;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c.<PopulateShipList>b__29_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_215BAE4:
            t1 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_215BB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_215BB18:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_215BB84;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_215BB40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            x8 = MEM64(x23);
            L_215BB40:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_215BC64;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c.<PopulateShipList>b__29_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_215BB84:
            t2 = System.Linq.Enumerable.OrderByDescending<object, bool>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_215BBB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_215BBB8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_215BC24;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, float>));
                goto L_215BBE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Unit, float>));
            x8 = MEM64(x23);
            L_215BBE0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_215BC64;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c.<PopulateShipList>b__29_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_215BC24:
            t3 = System.Linq.Enumerable.ThenByDescending<object, float>(x20, x21);
            if (this.OrdersScreenShipList == 0) {
                x0 = t3;
                goto L_215BC64;
            }
            goto MEM64(MEM64(this.OrdersScreenShipList) + 0x1E8); // indirect jump / switch
            L_215BC64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B6F0 Offset: 0x215B6F0
        private void RefreshFleetOrderListItems()
        {
            if ((*(0x3B0BFF3) & 1) != 0) {
                x19 = this;
                goto L_215B758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrderListItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFF3) = 1;
            L_215B758:
            if (this.FleetActiveOrderListItem == 0) {
                x0 = this.FleetActiveOrderListItem;
                goto L_215B9B4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.FleetActiveOrderListItem);
            if (this.orderedFleet == 0) {
                x0 = t1;
                goto L_215B9B4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.orderedFleet + 0x110);
                goto L_215B790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.orderedFleet + 0x110);
            L_215B790:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_215B9B4;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1));
            if (this.orderedFleet == 0) goto L_215B9B4;
            if (this.FleetActiveOrderListItem == 0) {
                x0 = this.FleetActiveOrderListItem;
                goto L_215B9B4;
            }
            MEM64(this.FleetActiveOrderListItem + 0x40) = MEM64(this.orderedFleet + 0x110);
            IL2CPP_WRITE_BARRIER((this.FleetActiveOrderListItem + 0x40), MEM64(this.orderedFleet + 0x110));
            if (this.orderedFleet == 0) goto L_215B9B4;
            t3 = UnityEngine.Object.op_Inequality(MEM64(this.orderedFleet + 0x110), 0);
            if ((t3 & 1) == 0) goto L_215B7FC;
            if (this.FleetActiveOrderListItem == 0) {
                x0 = this.FleetActiveOrderListItem;
                goto L_215B9B4;
            }
            Pixelfactor.IP.UI.Screens.FleetOrders.FleetActiveOrderListItem.Refresh(this.FleetActiveOrderListItem);
            L_215B7FC:
            x20 = 0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List<FleetOrderListItem>.get_Item()));
            x24 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            x25 = 0x3b06000;
            x26 = 1;
            L_215B820:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_215B830;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_215B830:
            if (MEM8(x25 + 0x7FB) != 0) goto L_215B844;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x7FB) = x26;
            L_215B844:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_215B858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_215B858:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_215B9B4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_215B9B4;
            }
            if (x20 >= MEM32(t4 + 0x590)) goto L_215B960;
            if (this.orderedFleet == 0) {
                x0 = t4;
                goto L_215B9B4;
            }
            if (MEM64(this.orderedFleet + 0x180) == 0) {
                x0 = t4;
                goto L_215B9B4;
            }
            if (this.fleetOrderListItems == 0) {
                x0 = this.fleetOrderListItems;
                goto L_215B9B4;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(this.fleetOrderListItems, x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_215B9B4;
            }
            t6 = UnityEngine.Component.get_gameObject(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_215B9B4;
            }
            UnityEngine.GameObject.SetActive(t6, (x20 < MEM32(MEM64(this.orderedFleet + 0x180) + 0x18) ? 1 : 0));
            if (x20 >= MEM32(MEM64(this.orderedFleet + 0x180) + 0x18)) goto L_215B958;
            if (this.fleetOrderListItems == 0) {
                x0 = this.fleetOrderListItems;
                goto L_215B9B4;
            }
            t7 = System.Collections.Generic.List<object>.get_Item(this.fleetOrderListItems, x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_215B9B4;
            }
            MEM64(t7 + 0x40) = this.orderedFleet;
            IL2CPP_WRITE_BARRIER((t7 + 0x40), this.orderedFleet);
            if (this.fleetOrderListItems == 0) {
                x0 = this.fleetOrderListItems;
                goto L_215B9B4;
            }
            t8 = System.Collections.Generic.List<object>.get_Item(this.fleetOrderListItems, x20);
            if (this.orderedFleet == 0) {
                x0 = t8;
                goto L_215B9B4;
            }
            if (MEM64(this.orderedFleet + 0x180) == 0) {
                x0 = MEM64(this.orderedFleet + 0x180);
                goto L_215B9B4;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(this.orderedFleet + 0x180), x20);
            if (t8 == 0) {
                x0 = t9;
                goto L_215B9B4;
            }
            MEM64(t8 + 0x38) = t9;
            IL2CPP_WRITE_BARRIER((t8 + 0x38), t9);
            if (this.fleetOrderListItems == 0) {
                x0 = this.fleetOrderListItems;
                goto L_215B9B4;
            }
            t10 = System.Collections.Generic.List<object>.get_Item(this.fleetOrderListItems, x20);
            if (t10 == 0) {
                x0 = t10;
                goto L_215B9B4;
            }
            Pixelfactor.IP.UI.Screens.FleetOrders.FleetOrderListItem.Refresh(t10);
            L_215B958:
            x20 = (x20 + 1);
            goto L_215B820;
            L_215B960:
            if (this.NoOrdersText == 0) {
                x0 = this.NoOrdersText;
                goto L_215B9B4;
            }
            t11 = UnityEngine.Component.get_gameObject(this.NoOrdersText);
            if (this.orderedFleet == 0) {
                x0 = t11;
                goto L_215B9B4;
            }
            t12 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(this.orderedFleet);
            if (t11 == 0) {
                x0 = t12;
                goto L_215B9B4;
            }
            UnityEngine.GameObject.SetActive(t11, ((-t12) & 1)); // tail call
            return;
            L_215B9B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215BCD8 Offset: 0x215BCD8
        public bool get_OrderedFleetIsValid()
        {
            if ((*(0x3B0BFF4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215BD0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFF4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_215BD0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.orderedFleet;
                goto L_215BD20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.orderedFleet;
            L_215BD20:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_215BD8C;
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215BD9C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.orderedFleet) + 0x1C8))(this.orderedFleet, MEM64(MEM64(this.orderedFleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_215BD8C;
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215BD9C;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.orderedFleet);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_215BD74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_215BD74:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_215BD8C:
            return 0;
            L_215BD9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215BDA0 Offset: 0x215BDA0
        protected override void update()
        {
            if ((*(0x3B0BFF5) & 1) != 0) {
                x19 = this;
                goto L_215BE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.TickVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT("Lost contact with target" /* string literal */);
            *(0x3B0BFF5) = 1;
            L_215BE00:
            if (this.NavigateBackWhenFleetInvalid == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215BF30;
            }
            t1 = Pixelfactor.IP.UI.Screens.OrdersScreen.get_OrderedFleetIsValid(this);
            if ((t1 & 1) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215BF30;
            }
            t2 = INDIRECT_CALL(MEM64(this.ordersButtonAndTextUpdateFrequency + 0x178))(this, MEM64(this.ordersButtonAndTextUpdateFrequency + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215BE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            L_215BE44:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_215BF30;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_215C054;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_215BE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_215BE88:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_215BF1C;
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_215C054;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_215C054;
            }
            if (MEM8(t8 + 0x30) == 0) goto L_215BF1C;
            if (*(0x3B067FC) != 0) {
                x0 = t8;
                goto L_215BEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_215BEE0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_215C054;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_215C054;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Lost contact with target" /* string literal */, 0, 0);
            L_215BF1C:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_215BF30:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.orderedFleet;
                goto L_215BF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.orderedFleet;
            L_215BF44:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_215C044;
            t10 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t10 <= this.nextUpdateOrdersButtonAndText) goto L_215BFBC;
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshCurrentLocationText(this);
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshFleetOrderListItems(this);
            Pixelfactor.IP.UI.Screens.OrdersScreen.PopulateShipList(this);
            t11 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen) + 0xE0) != 0) {
                f8 = t11;
                x0 = typeof(Pixelfactor.IP.UI.Screens.OrdersScreen);
                goto L_215BFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen));
            f8 = t11;
            x0 = typeof(Pixelfactor.IP.UI.Screens.OrdersScreen);
            L_215BFAC:
            this.nextUpdateOrdersButtonAndText = (f8 + MEM64(MEM64(x0 + 0xB8)));
            L_215BFBC:
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215C054;
            }
            t12 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(this.orderedFleet);
            if (this.ClearOrdersButton == 0) {
                x0 = t12;
                goto L_215C054;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ClearOrdersButton, (t12 & 1));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = this.NewOrderButton;
                x21 = this.orderedFleet;
                goto L_215C004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = this.NewOrderButton;
            x21 = this.orderedFleet;
            L_215C004:
            t13 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanStackOrderOn(x21);
            if (x20 == 0) {
                x0 = t13;
                goto L_215C054;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t13 & 1));
            if (this.OrdersScreenShipList == 0) {
                x0 = this.OrdersScreenShipList;
                goto L_215C054;
            }
            Pixelfactor.IP.UI.ScrollList<object>.TickVisibleItems(this.OrdersScreenShipList); // tail call
            return;
            L_215C044:
            return;
            L_215C054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B674 Offset: 0x215B674
        private void RefreshFleetNameText()
        {
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                goto L_215B6B4;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(this.orderedFleet, 1);
            if (this.FleetNameLabel == 0) {
                x0 = t1;
                goto L_215B6B4;
            }
            goto MEM64(MEM64(this.FleetNameLabel) + 0x558); // indirect jump / switch
            L_215B6B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215B6B8 Offset: 0x215B6B8
        private void RefreshCurrentLocationText()
        {
            t1 = Pixelfactor.IP.Engine.Core.Units.SectorObjectExtensions.GetSectorAndLocationText(this.orderedFleet);
            if (this.CurrentLocationLabel == 0) {
                x0 = t1;
                goto L_215B6EC;
            }
            goto MEM64(MEM64(this.CurrentLocationLabel) + 0x5E8); // indirect jump / switch
            L_215B6EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C0FC Offset: 0x215C0FC
        protected override void onDisable()
        {
            if (MEM8(this + 0x3E) == 0) {
                x19 = this;
                goto L_215C128;
            }
            if (MEM32(this + 0x48) == 0) goto L_215C128;
            MEM32(this + 0x48) = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, x1);
            L_215C128:
            if (this.OrdersScreenShipList == 0) {
                x0 = this.OrdersScreenShipList;
                goto L_215C144;
            }
            goto MEM64(MEM64(this.OrdersScreenShipList) + 0x288); // indirect jump / switch
            L_215C144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215BC68 Offset: 0x215BC68
        private void RefreshContextButton()
        {
            if ((*(0x3B0BFF6) & 1) != 0) {
                x19 = this;
                goto L_215BC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0BFF6) = 1;
            L_215BC94:
            if (this.OrdersScreenShipList == 0) {
                x0 = this.OrdersScreenShipList;
                goto L_215BCD4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.OrdersScreenShipList);
            if (this.UnitContextButton == 0) {
                x0 = t1;
                goto L_215BCD4;
            }
            MEM64(this.UnitContextButton + 0x40) = t1;
            IL2CPP_WRITE_BARRIER((this.UnitContextButton + 0x40), t1);
            Pixelfactor.IP.UI.UnitContextButton.Refresh(this.UnitContextButton); // tail call
            return;
            L_215BCD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C16C Offset: 0x215C16C
        private void ShipList_SelectedItemsChanged(ScrollListBase sender)
        {
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshContextButton(this); // tail call
            return;
        }

        // RVA: 0x215C170 Offset: 0x215C170
        public void .ctor()
        {
            if ((*(0x3B0BFF7) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FleetOrderListItem>));
                goto L_215C1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrderListItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetOrderListItem>));
            *(0x3B0BFF7) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FleetOrderListItem>));
            L_215C1B0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_215C1F4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.fleetOrderListItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x120), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_215C1F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C1F8 Offset: 0x215C1F8
        private static void .cctor()
        {
            if ((*(0x3B0BFF8) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen));
                goto L_215C228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen));
            *(0x3B0BFF8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen));
            L_215C228:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = 0x3ff0000000000000;
            return;
        }

        // RVA: 0x215C244 Offset: 0x215C244
        private void <awake>b__21_0()
        {
            if ((*(0x3B0BFF9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_215C2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<awake>b__21_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0BFF9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_215C2A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.orderedFleet;
                goto L_215C2B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.orderedFleet;
            L_215C2B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_215C430;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_215C2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_215C2EC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_215C444;
            if (this.orderedFleet == 0) goto L_215C444;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = MEM64(this.orderedFleet + 0x88);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_215C32C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = MEM64(this.orderedFleet + 0x88);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_215C32C:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_215C34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_215C34C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_215C360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_215C360:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_215C444;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_215C444;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) == 0) goto L_215C444;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x18);
                goto L_215C39C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x22);
            x23 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x18);
            L_215C39C:
            if (MEM32(x0 + 0xE0) != 0) goto L_215C3AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_215C3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_215C444;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_215C444;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) == 0) goto L_215C444;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_215C444;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.OrdersScreen.<awake>b__21_1()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x21, x23, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x1C), x0, 0, 0); // tail call
            return;
            L_215C430:
            return;
            L_215C444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C448 Offset: 0x215C448
        private void <awake>b__21_1(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_215C474;
            if (this.orderedFleet == 0) {
                x0 = this.orderedFleet;
                x1 = handler;
                x2 = rename;
                x3 = newName;
                goto L_215C47C;
            }
            MEM64(this.orderedFleet + 0x88) = newName;
            IL2CPP_WRITE_BARRIER((this.orderedFleet + 0x88), newName);
            Pixelfactor.IP.UI.Screens.OrdersScreen.RefreshFleetNameText(this); // tail call
            return;
            L_215C474:
            return;
            L_215C47C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C480 Offset: 0x215C480
        private void <NewOrderButtonClick>b__25_0()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_215C4AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_215C4AC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_215C4F0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_215C4F0;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this);
            goto MEM64(this.ordersButtonAndTextUpdateFrequency + 0x208); // indirect jump / switch
            L_215C4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
