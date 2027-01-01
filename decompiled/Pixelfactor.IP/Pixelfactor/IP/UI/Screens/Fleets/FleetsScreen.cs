// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 744
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetsScreen : EngineScreen
    {
        // ---- Fields ----
        public FleetsListSorter ListSorter; // 0xB8
        public ModalWindow ViewFilterModal; // 0xC0
        public SectorFilter SectorFilter; // 0xC8
        public PopupMenu SelectedFleetPopupMenu; // 0xD0
        public Button FleetSettingsButton; // 0xD8
        public Toggle ShowSingleShipsToggle; // 0xE0
        public FleetsList FleetsList; // 0xE8
        public Button ViewFleetButton; // 0xF0
        public Button OrdersButton; // 0xF8
        public Button RenameFleetButton; // 0x100
        public Button DisbandFleetButton; // 0x108
        public Button SplitFleetButton; // 0x110
        public Button NewOrderButton; // 0x118
        public Button ClearOrdersButton; // 0x120
        public Button EnterFleetButton; // 0x128
        public Button FleetCargoButton; // 0x130
        private double lastTimeRefreshedList; // 0x138
        private double nextCheckFleetsListStale; // 0x140
        public double MaxTimeBeforeFullRefresh; // 0x148
        private double nextTimeRefreshVisible; // 0x150
        public double RefreshVisibleItemsInterval; // 0x158
        public double CheckFleetsListStaleInterval; // 0x160

        // ---- Methods ----

        // RVA: 0x1E7FED0 Offset: 0x1E7FED0
        protected override void awake()
        {
            if ((*(0x3B0A526) & 1) != 0) {
                x19 = this;
                goto L_1E7FFFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ClearOrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.DisbandFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.EnterFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.FleetCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.FleetSettingsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.FleetsList_SelectedItemsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ListSorter_Applying()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.NewOrderButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.OrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.RenameFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.SectorFilter_Changed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.SelectedFleetPopupMenu_Opening()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowSingleShipsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.SplitFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ViewFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A526) = 1;
            L_1E7FFFC:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.RenameFleetButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.RenameFleetButtonClick()));
            if (MEM64(this.RenameFleetButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameFleetButton + 0xF8), x0);
            if (this.OrdersButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.OrdersButtonClick()));
            if (MEM64(this.OrdersButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrdersButton + 0xF8), x0);
            if (this.ViewFleetButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ViewFleetButtonClick()));
            if (MEM64(this.ViewFleetButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewFleetButton + 0xF8), x0);
            if (this.DisbandFleetButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.DisbandFleetButtonClick()));
            if (MEM64(this.DisbandFleetButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DisbandFleetButton + 0xF8), x0);
            if (this.SplitFleetButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.SplitFleetButtonClick()));
            if (MEM64(this.SplitFleetButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SplitFleetButton + 0xF8), x0);
            if (this.ShowSingleShipsToggle == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowSingleShipsToggleValueChanged()));
            if (MEM64(this.ShowSingleShipsToggle + 0x110) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowSingleShipsToggle + 0x110), x0);
            if (this.NewOrderButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.NewOrderButtonClick()));
            if (MEM64(this.NewOrderButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NewOrderButton + 0xF8), x0);
            if (this.ClearOrdersButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ClearOrdersButtonClick()));
            if (MEM64(this.ClearOrdersButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearOrdersButton + 0xF8), x0);
            if (this.EnterFleetButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.EnterFleetButtonClick()));
            if (MEM64(this.EnterFleetButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EnterFleetButton + 0xF8), x0);
            if (this.FleetCargoButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.FleetCargoButtonClick()));
            if (MEM64(this.FleetCargoButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetCargoButton + 0xF8), x0);
            if (this.FleetSettingsButton == 0) goto L_1E805A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E805A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.FleetSettingsButtonClick()));
            if (MEM64(this.FleetSettingsButton + 0xF8) == 0) goto L_1E805A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetSettingsButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            if (x0 == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.FleetsList_SelectedItemsChanged()));
            if (this.FleetsList == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.ScrollListBase.add_SelectedItemsChanged(this.FleetsList, x0);
            if (this.RenameFleetButton == 0) {
                x0 = this.RenameFleetButton;
                goto L_1E805A4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RenameFleetButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.OrdersButton == 0) {
                x0 = this.OrdersButton;
                goto L_1E805A4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.OrdersButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if (this.ViewFleetButton == 0) {
                x0 = this.ViewFleetButton;
                goto L_1E805A4;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ViewFleetButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            if (this.DisbandFleetButton == 0) {
                x0 = this.DisbandFleetButton;
                goto L_1E805A4;
            }
            t4 = UnityEngine.Component.get_gameObject(this.DisbandFleetButton);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t4, 0);
            if (this.SplitFleetButton == 0) {
                x0 = this.SplitFleetButton;
                goto L_1E805A4;
            }
            t5 = UnityEngine.Component.get_gameObject(this.SplitFleetButton);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t5, 0);
            if (this.NewOrderButton == 0) {
                x0 = this.NewOrderButton;
                goto L_1E805A4;
            }
            t6 = UnityEngine.Component.get_gameObject(this.NewOrderButton);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t6, 0);
            if (this.ClearOrdersButton == 0) {
                x0 = this.ClearOrdersButton;
                goto L_1E805A4;
            }
            t7 = UnityEngine.Component.get_gameObject(this.ClearOrdersButton);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t7, 0);
            if (this.FleetSettingsButton == 0) {
                x0 = this.FleetSettingsButton;
                goto L_1E805A4;
            }
            t8 = UnityEngine.Component.get_gameObject(this.FleetSettingsButton);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t8, 0);
            if (this.EnterFleetButton == 0) {
                x0 = this.EnterFleetButton;
                goto L_1E805A4;
            }
            t9 = UnityEngine.Component.get_gameObject(this.EnterFleetButton);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t9, 0);
            if (this.FleetCargoButton == 0) {
                x0 = this.FleetCargoButton;
                goto L_1E805A4;
            }
            t10 = UnityEngine.Component.get_gameObject(this.FleetCargoButton);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E805A4;
            }
            UnityEngine.GameObject.SetActive(t10, 0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            if (x0 == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.SectorFilter_Changed()));
            if (this.SectorFilter == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.SectorFilter.add_Changed(this.SectorFilter, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            if (x0 == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.SelectedFleetPopupMenu_Opening()));
            if (this.SelectedFleetPopupMenu == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.PopupMenu.add_Opening(this.SelectedFleetPopupMenu, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            if (x0 == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ListSorter_Applying()));
            if (this.ListSorter == 0) goto L_1E805A4;
            Pixelfactor.IP.UI.Controls.ListSorter.add_Applying(this.ListSorter, x0); // tail call
            return;
            L_1E805A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E805A8 Offset: 0x1E805A8
        private void ListSorter_Applying(ListSorter sender)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E805B0 Offset: 0x1E805B0
        private bool SelectedFleetPopupMenu_Opening(PopupMenu sender)
        {
            if (this.RenameFleetButton == 0) {
                x0 = this.RenameFleetButton;
                x1 = sender;
                goto L_1E8077C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RenameFleetButton);
            t2 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowRenameFleetButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (this.ViewFleetButton == 0) {
                x0 = this.ViewFleetButton;
                goto L_1E8077C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ViewFleetButton);
            t4 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowViewFleetButton(this);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            if (this.DisbandFleetButton == 0) {
                x0 = this.DisbandFleetButton;
                goto L_1E8077C;
            }
            t5 = UnityEngine.Component.get_gameObject(this.DisbandFleetButton);
            t6 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowDisbandFleetButton(this);
            if (t5 == 0) {
                x0 = t6;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t5, (t6 & 1));
            if (this.SplitFleetButton == 0) {
                x0 = this.SplitFleetButton;
                goto L_1E8077C;
            }
            t7 = UnityEngine.Component.get_gameObject(this.SplitFleetButton);
            t8 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowSplitFleetButton(this);
            if (t7 == 0) {
                x0 = t8;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t7, (t8 & 1));
            if (this.ClearOrdersButton == 0) {
                x0 = this.ClearOrdersButton;
                goto L_1E8077C;
            }
            t9 = UnityEngine.Component.get_gameObject(this.ClearOrdersButton);
            t10 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowClearOrdersButton(this);
            if (t9 == 0) {
                x0 = t10;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t9, (t10 & 1));
            if (this.NewOrderButton == 0) {
                x0 = this.NewOrderButton;
                goto L_1E8077C;
            }
            t11 = UnityEngine.Component.get_gameObject(this.NewOrderButton);
            t12 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowNewOrderButton(this);
            if (t11 == 0) {
                x0 = t12;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t11, (t12 & 1));
            if (this.FleetSettingsButton == 0) {
                x0 = this.FleetSettingsButton;
                goto L_1E8077C;
            }
            t13 = UnityEngine.Component.get_gameObject(this.FleetSettingsButton);
            t14 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowFleetSettingsButton(this);
            if (t13 == 0) {
                x0 = t14;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t13, (t14 & 1));
            if (this.EnterFleetButton == 0) {
                x0 = this.EnterFleetButton;
                goto L_1E8077C;
            }
            t15 = UnityEngine.Component.get_gameObject(this.EnterFleetButton);
            t16 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowEnterFleetButton(this);
            if (t15 == 0) {
                x0 = t16;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t15, (t16 & 1));
            if (this.FleetCargoButton == 0) {
                x0 = this.FleetCargoButton;
                goto L_1E8077C;
            }
            t17 = UnityEngine.Component.get_gameObject(this.FleetCargoButton);
            t18 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowFleetCargoButton(this);
            if (t17 == 0) {
                x0 = t18;
                goto L_1E8077C;
            }
            UnityEngine.GameObject.SetActive(t17, (t18 & 1));
            return 1;
            L_1E8077C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E80B90 Offset: 0x1E80B90
        private bool ShowFleetCargoButton()
        {
            if ((*(0x3B0A527) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E80BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A527) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E80BC4:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E80BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E80BE4:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1E80AC0 Offset: 0x1E80AC0
        private bool ShowEnterFleetButton()
        {
            if ((*(0x3B0A528) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E80B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A528) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E80B00:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E80B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E80B20:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E80B7C;
            t3 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E80B8C;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(t3);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t4;
                goto L_1E80B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t4;
            L_1E80B68:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitFromCurrentUnit(x19); // tail call
            L_1E80B7C:
            return 0;
            L_1E80B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E80A5C Offset: 0x1E80A5C
        private bool ShowFleetSettingsButton()
        {
            if ((*(0x3B0A529) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E80A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A529) = 1;
            L_1E80A94:
            if (this.FleetsList == 0) goto L_1E80ABC;
            if (MEM64(this.FleetsList + 0xB8) == 0) goto L_1E80ABC;
            return (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) > 0 ? 1 : 0);
            L_1E80ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E809F8 Offset: 0x1E809F8
        private bool ShowNewOrderButton()
        {
            if ((*(0x3B0A52A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E80A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A52A) = 1;
            L_1E80A30:
            if (this.FleetsList == 0) goto L_1E80A58;
            if (MEM64(this.FleetsList + 0xB8) == 0) goto L_1E80A58;
            return (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) > 0 ? 1 : 0);
            L_1E80A58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E80980 Offset: 0x1E80980
        private bool ShowClearOrdersButton()
        {
            if ((*(0x3B0A52B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E809B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A52B) = 1;
            L_1E809B8:
            if (this.FleetsList == 0) goto L_1E809F4;
            if (MEM64(this.FleetsList + 0xB8) == 0) goto L_1E809F4;
            if (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) < 1) goto L_1E809E4;
            return Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.AnySelectedFleetHasOrders(this); // tail call
            L_1E809E4:
            return 0;
            L_1E809F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E80908 Offset: 0x1E80908
        private bool ShowSplitFleetButton()
        {
            if ((*(0x3B0A52C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E80940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A52C) = 1;
            L_1E80940:
            if (this.FleetsList == 0) goto L_1E8097C;
            if (MEM64(this.FleetsList + 0xB8) == 0) goto L_1E8097C;
            if (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) < 1) goto L_1E8096C;
            return Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.CanSplitSelectedFleets(this); // tail call
            L_1E8096C:
            return 0;
            L_1E8097C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E808A4 Offset: 0x1E808A4
        private bool ShowDisbandFleetButton()
        {
            if ((*(0x3B0A52D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E808DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A52D) = 1;
            L_1E808DC:
            if (this.FleetsList == 0) goto L_1E80904;
            if (MEM64(this.FleetsList + 0xB8) == 0) goto L_1E80904;
            return (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) > 0 ? 1 : 0);
            L_1E80904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E80F60 Offset: 0x1E80F60
        private bool ShowOrdersButton()
        {
            if ((*(0x3B0A52E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E80F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A52E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E80F94:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E80FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E80FB4:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1E807EC Offset: 0x1E807EC
        private bool ShowViewFleetButton()
        {
            if ((*(0x3B0A52F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E80820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A52F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E80820:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E80840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1E80840:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E80890;
            t3 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E808A0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(t3 + 0x20);
                goto L_1E80878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(t3 + 0x20);
            L_1E80878:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1E80890:
            return 0;
            L_1E808A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E80780 Offset: 0x1E80780
        private bool ShowRenameFleetButton()
        {
            if ((*(0x3B0A530) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E807B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A530) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E807B4:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E807D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E807D4:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1E80FCC Offset: 0x1E80FCC
        private void SectorFilter_Changed(SectorFilter sender)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.FleetsList == 0) {
                x0 = this.FleetsList;
                goto L_1E80FF8;
            }
            goto MEM64(MEM64(this.FleetsList) + 0x208); // indirect jump / switch
            L_1E80FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E80FFC Offset: 0x1E80FFC
        private void FleetsList_SelectedItemsChanged(ScrollListBase sender)
        {
            if ((*(0x3B0A531) & 1) != 0) {
                x1 = sender;
                x19 = this;
                goto L_1E81034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A531) = 1;
            L_1E81034:
            if (this.SelectedFleetPopupMenu == 0) {
                x0 = this.SelectedFleetPopupMenu;
                goto L_1E8107C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SelectedFleetPopupMenu);
            if (this.FleetsList == 0) {
                x0 = t1;
                goto L_1E8107C;
            }
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = t1;
                goto L_1E8107C;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8107C;
            }
            UnityEngine.GameObject.SetActive(t1, (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) > 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.RefreshOrdersButtonVisible(this); // tail call
            return;
            L_1E8107C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E81080 Offset: 0x1E81080
        private void RefreshOrdersButtonVisible()
        {
            if (this.OrdersButton == 0) {
                x0 = this.OrdersButton;
                goto L_1E810C4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrdersButton);
            t2 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowOrdersButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1E810C4;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1E810C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E810C8 Offset: 0x1E810C8
        private void ShowSingleShipsToggleValueChanged(bool value)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E810D0 Offset: 0x1E810D0
        private void EnterFleetButtonClick()
        {
            if ((*(0x3B0A532) & 1) != 0) {
                x19 = this;
                goto L_1E81108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_FirstSelectedItem()));
            *(0x3B0A532) = 1;
            L_1E81108:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowEnterFleetButton(this);
            if ((t1 & 1) == 0) goto L_1E811AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E8112C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E8112C:
            if (*(0x3B067FB) != 0) goto L_1E8114C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E8114C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E81160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E81160:
            if (this.FleetsList == 0) goto L_1E811B8;
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.FleetsList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E811B8;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(t2);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t3;
                goto L_1E811B8;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t3); // tail call
            return;
            L_1E811AC:
            return;
            L_1E811B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E811BC Offset: 0x1E811BC
        private void FleetCargoButtonClick()
        {
            if ((*(0x3B0A533) & 1) != 0) {
                x19 = this;
                goto L_1E811E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_FirstSelectedItem()));
            *(0x3B0A533) = 1;
            L_1E811E8:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowFleetCargoButton(this);
            if ((t1 & 1) == 0) goto L_1E81260;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E81214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E81214:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E8126C;
            if (this.FleetsList == 0) {
                x0 = this.FleetsList;
                goto L_1E8126C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.FleetsList);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E81260:
            return;
            L_1E8126C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E81270 Offset: 0x1E81270
        private void NewOrderButtonClick()
        {
            if ((*(0x3B0A534) & 1) != 0) {
                x19 = this;
                goto L_1E812C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<NewOrderButtonClick>b__41_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A534) = 1;
            L_1E812C4:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowNewOrderButton(this);
            if ((t1 & 1) == 0) goto L_1E81388;
            if (this.FleetsList == 0) {
                x0 = t1;
                goto L_1E81398;
            }
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = MEM64(this.FleetsList + 0xB8);
                goto L_1E81398;
            }
            if (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) < 1) goto L_1E81388;
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromFleets(MEM64(this.FleetsList + 0xB8));
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x20 = t2;
                goto L_1E81318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t2;
            L_1E81318:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E81398;
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_1E81398;
            System.Action.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<NewOrderButtonClick>b__41_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowNewFleetOrderScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x20, x0, 1); // tail call
            return;
            L_1E81388:
            return;
            L_1E81398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8139C Offset: 0x1E8139C
        private void ClearOrdersButtonClick()
        {
            if ((*(0x3B0A535) & 1) != 0) {
                x19 = this;
                goto L_1E813FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A535) = 1;
            L_1E813FC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowClearOrdersButton(this);
            if ((t1 & 1) == 0) goto L_1E81480;
            if (this.FleetsList == 0) {
                x0 = t1;
                goto L_1E81494;
            }
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = MEM64(this.FleetsList + 0xB8);
                goto L_1E81494;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.FleetsList + 0xB8));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_1E81444:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E81468;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1E81490;
            }
            Pixelfactor.IP.Engine.Fleet.ClearOrders(0);
            goto L_1E81444;
            L_1E81468:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1E81474:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            L_1E81480:
            return;
            L_1E81490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E81494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E814A0;
            L_1E814A0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1E814DC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1E81474;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1E814DC:
            x21 = 0;
            goto L_1E814E8;
            L_1E814E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1E81508;
            _Unwind_Resume(x20);
            L_1E81508:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E81514 Offset: 0x1E81514
        private void FleetSettingsButtonClick()
        {
            if ((*(0x3B0A536) & 1) != 0) {
                x19 = this;
                goto L_1E81540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A536) = 1;
            L_1E81540:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowFleetSettingsButton(this);
            if ((t1 & 1) == 0) goto L_1E815A4;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E8156C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8156C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E815B0;
            if (this.FleetsList == 0) goto L_1E815B0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetSettingsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.FleetsList + 0xB8)); // tail call
            return;
            L_1E815A4:
            return;
            L_1E815B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E815B4 Offset: 0x1E815B4
        private void ViewFleetButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowViewFleetButton(this);
            if ((t1 & 1) == 0) goto L_1E815D4;
            Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ViewFleet(x0); // tail call
            return;
            L_1E815D4:
            return;
        }

        // RVA: 0x1E815DC Offset: 0x1E815DC
        private void OrdersButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowOrdersButton(this);
            if ((t1 & 1) == 0) goto L_1E8164C;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1E81610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E81610:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E81658;
            t2 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E8164C:
            return;
            L_1E81658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8165C Offset: 0x1E8165C
        private void RenameFleetButtonClick()
        {
            if ((*(0x3B0A537) & 1) != 0) {
                x19 = this;
                goto L_1E816A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.OnFleetRenamed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A537) = 1;
            L_1E816A8:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowRenameFleetButton(this);
            if ((t1 & 1) == 0) goto L_1E81820;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E816D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E816D4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E81834;
            t2 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E81834;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = MEM64(t2 + 0x88);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E8171C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = MEM64(t2 + 0x88);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E8171C:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1E8173C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1E8173C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E81750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E81750:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E81834;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E81834;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) == 0) goto L_1E81834;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x18);
                goto L_1E8178C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x22);
            x23 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x18);
            L_1E8178C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1E8179C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1E8179C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E81834;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E81834;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) == 0) goto L_1E81834;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E81834;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.OnFleetRenamed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x21, x23, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x1C), x0, 0, 0); // tail call
            return;
            L_1E81820:
            return;
            L_1E81834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E81838 Offset: 0x1E81838
        private void SplitFleetButtonClick()
        {
            if ((*(0x3B0A538) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1E818FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Last<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.AddToSelection()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.set_FirstSelectedItem()));
            *(0x3B0A538) = 1;
            x20 = 0x3b0a000;
            L_1E818FC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowSplitFleetButton(this);
            if ((t1 & 1) == 0) goto L_1E81AF8;
            if (this.FleetsList == 0) {
                x0 = t1;
                goto L_1E81B24;
            }
            t2 = System.Linq.Enumerable.ToList<object>(MEM64(this.FleetsList + 0xB8));
            if (this.FleetsList == 0) {
                x0 = t2;
                goto L_1E81B24;
            }
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = MEM64(this.FleetsList + 0xB8);
                x20 = t2;
                goto L_1E81B24;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.FleetsList + 0xB8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.AddToSelection()));
            x24 = 0x3b06000;
            x25 = 1;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1E8199C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E81A90;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E819C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E819C0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1E819D4;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = x25;
            L_1E819D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E819E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E819E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E81B18;
            t5 = Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.SplitFleet(x22, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t5;
                goto L_1E81A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t5;
            L_1E81A18:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1E8199C;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_1E81B20;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t6;
                goto L_1E81B1C;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = local_b0;
                goto L_1E81A74;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x22);
            goto L_1E8199C;
            L_1E81A74:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            goto L_1E8199C;
            L_1E81A90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E81A9C:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.FleetsList == 0) {
                x19 = this.FleetsList;
                goto L_1E81B24;
            }
            if (MEM8(this.FleetsList + 0x29) == 0) {
                x19 = this.FleetsList;
                goto L_1E81ACC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.AddToSelection(this.FleetsList, x20);
            goto L_1E81AF8;
            L_1E81ACC:
            t7 = System.Linq.Enumerable.Last<object>(x20);
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(x19, t7);
            L_1E81AF8:
            return;
            L_1E81B18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E81B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E81B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E81B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E81B48;
            L_1E81B48:
            if (x1 != 1) {
                x21 = x0;
                goto L_1E81B7C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_1E81A9C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x21 = x0;
            L_1E81B7C:
            x22 = 0;
            goto L_1E81B88;
            L_1E81B88:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1E81BA0;
            _Unwind_Resume(x21);
            L_1E81BA0:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E81BAC Offset: 0x1E81BAC
        public void DisbandFleetButtonClick()
        {
            if ((*(0x3B0A539) & 1) != 0) {
                x19 = this;
                goto L_1E81C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.DisbandFleetButtonClickConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT("Disband fleet" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure?" /* string literal */);
            *(0x3B0A539) = 1;
            L_1E81C14:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShowDisbandFleetButton(this);
            if ((t1 & 1) == 0) goto L_1E81CE0;
            if (this.FleetsList == 0) {
                x0 = t1;
                goto L_1E81CEC;
            }
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = t1;
                goto L_1E81CEC;
            }
            if (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) < 1) goto L_1E81CE0;
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1E81C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1E81C64:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E81CEC;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.DisbandFleetButtonClickConfirm()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E81CEC;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Are you sure?" /* string literal */, 2, x0, 1, "Disband fleet" /* string literal */, 0x202); // tail call
            return;
            L_1E81CE0:
            return;
            L_1E81CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E81CF0 Offset: 0x1E81CF0
        private void DisbandFleetButtonClickConfirm(MessageBoxScreen sender, MessageBoxResult result)
        {
            if ((*(0x3B0A53A) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                goto L_1E81D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A53A) = 1;
            L_1E81D40:
            if (result != 1) goto L_1E81DE4;
            if (this.FleetsList == 0) goto L_1E81DFC;
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = MEM64(this.FleetsList + 0xB8);
                goto L_1E81DFC;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(MEM64(this.FleetsList + 0xB8));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E81DFC;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_1E81DC8;
            x0 = t1;
            x20 = t1;
            x22 = 0;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x24 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_1E81D90:
            if (x22 >= x8) goto L_1E81DF8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x24[x22]);
                goto L_1E81DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x24[x22]);
            L_1E81DAC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.DisbandPlayerFleet(x21);
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1E81D90;
            }
            L_1E81DC8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E81DE4:
            return;
            L_1E81DF8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1E81DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E81E00 Offset: 0x1E81E00
        private void OnFleetRenamed(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0A53B) & 1) != 0) {
                x1 = handler;
                x19 = newName;
                x2 = rename;
                x20 = this;
                x21 = rename;
                x3 = newName;
                goto L_1E81E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedUIItem()));
            *(0x3B0A53B) = 1;
            L_1E81E38:
            if ((rename & 1) == 0) goto L_1E81E88;
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.get_SingleSelectedFleet(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E81E98;
            }
            MEM64(t1 + 0x88) = newName;
            IL2CPP_WRITE_BARRIER((t1 + 0x88), newName);
            if (this.FleetsList == 0) {
                x0 = this.FleetsList;
                goto L_1E81E98;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SelectedUIItem(this.FleetsList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E81E98;
            }
            goto MEM64(MEM64(t2) + 0x188); // indirect jump / switch
            L_1E81E88:
            return;
            L_1E81E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E81E9C Offset: 0x1E81E9C
        protected override void refresh()
        {
            if ((*(0x3B0A53C) & 1) != 0) {
                x19 = this;
                goto L_1E81ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A53C) = 1;
            L_1E81ED4:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.SectorFilter == 0) {
                x0 = this.SectorFilter;
                goto L_1E81F44;
            }
            Pixelfactor.IP.UI.Controls.SectorFilter.Refresh(this.SectorFilter);
            Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.RefreshFleetsList(this, 0);
            if (this.SelectedFleetPopupMenu == 0) {
                x0 = this.SelectedFleetPopupMenu;
                goto L_1E81F44;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SelectedFleetPopupMenu);
            if (this.FleetsList == 0) {
                x0 = t1;
                goto L_1E81F44;
            }
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = t1;
                goto L_1E81F44;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1E81F44;
            }
            UnityEngine.GameObject.SetActive(t1, (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) > 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.RefreshOrdersButtonVisible(this); // tail call
            return;
            L_1E81F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E81F48 Offset: 0x1E81F48
        private void RefreshFleetsList(IEnumerable<Fleet> fleets)
        {
            if ((*(0x3B0A53D) & 1) != 0) {
                x1 = fleets;
                x19 = this;
                x20 = fleets;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E81F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A53D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E81F90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E81FA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E81FA0:
            if (*(0x3B067FB) != 0) goto L_1E81FC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E81FC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E81FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E81FD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E82088;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E82008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_1E82008:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E82044;
            if (fleets != 0) goto L_1E8202C;
            t3 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.GetFilteredOrderedFleets(this);
            x20 = t3;
            L_1E8202C:
            if (this.FleetsList == 0) {
                x0 = this.FleetsList;
                goto L_1E82088;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.FleetsList) + 0x1E8))(this.FleetsList, x20, MEM64(MEM64(this.FleetsList) + 0x1F0), x3, x4, x5, x6, x7);
            L_1E82044:
            t5 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.lastTimeRefreshedList = t5;
            t6 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextCheckFleetsListStale = (t6 + this.CheckFleetsListStaleInterval);
            t7 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextTimeRefreshVisible = (t7 + this.RefreshVisibleItemsInterval);
            return;
            L_1E82088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8227C Offset: 0x1E8227C
        private void SetNextRefreshVisibleItemsTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextTimeRefreshVisible = (t1 + this.RefreshVisibleItemsInterval);
            return;
        }

        // RVA: 0x1E822A0 Offset: 0x1E822A0
        private IEnumerable<Fleet> GetFilteredFleets()
        {
            if ((*(0x3B0A53E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E822E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<GetFilteredFleets>b__54_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            *(0x3B0A53E) = 1;
            L_1E822E8:
            if (this.ShowSingleShipsToggle == 0) goto L_1E82354;
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.GetPlayerFleets(MEM8(this.ShowSingleShipsToggle + 0x118));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_1E82354;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<GetFilteredFleets>b__54_0()));
            return System.Linq.Enumerable.Where<object>(t1, x0); // tail call
            L_1E82354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8208C Offset: 0x1E8208C
        private IOrderedEnumerable<Fleet> GetFilteredOrderedFleets()
        {
            if ((*(0x3B0A53F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E820F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Fleet, Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c.<GetFilteredOrderedFleets>b__55_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
            *(0x3B0A53F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E820F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E82104;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E82104:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1E82124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1E82124:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E82138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E82138:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E82254;
            if (MEM8(x21 + 0x7FB) != 0) goto L_1E82160;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_1E82160:
            if (MEM32(x0 + 0xE0) != 0) goto L_1E82170;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1E82170:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E82254;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E82254;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1B8))(t1, MEM64(MEM64(t1) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.GetFilteredFleets(this);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c) + 0xE0) != 0) {
                x20 = t3;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c);
                goto L_1E821C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
            x20 = t3;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c);
            L_1E821C0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E8222C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Fleet, Fleet>));
                goto L_1E821E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Fleet, Fleet>));
            x8 = MEM64(x23);
            L_1E821E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E82254;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c.<GetFilteredOrderedFleets>b__55_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1E8222C:
            return System.Linq.Enumerable.OrderBy<object, object>(x20, x21, this.ListSorter); // tail call
            L_1E82254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82358 Offset: 0x1E82358
        private bool ShouldShowFleet(Fleet fleet)
        {
            if ((*(0x3B0A540) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_1E8238C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A540) = 1;
            L_1E8238C:
            if (this.SectorFilter == 0) goto L_1E82418;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.SectorFilter + 0x18);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E823B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.SectorFilter + 0x18);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E823B0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E82404;
            if (fleet == 0) {
                x0 = t1;
                goto L_1E82418;
            }
            if (this.SectorFilter == 0) {
                x0 = t1;
                goto L_1E82418;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(fleet + 0x20);
                x20 = MEM64(this.SectorFilter + 0x18);
                goto L_1E823E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(fleet + 0x20);
            x20 = MEM64(this.SectorFilter + 0x18);
            L_1E823E8:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1E82404:
            return 1;
            L_1E82418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8241C Offset: 0x1E8241C
        protected override void update()
        {
            if ((*(0x3B0A541) & 1) != 0) {
                x19 = this;
                goto L_1E824BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Fleet, Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<update>b__57_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<update>b__57_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c.<update>b__57_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
            *(0x3B0A541) = 1;
            L_1E824BC:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t1 <= this.nextCheckFleetsListStale) goto L_1E82644;
            t2 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.GetFilteredFleets(this);
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t3 > (this.lastTimeRefreshedList + this.MaxTimeBeforeFullRefresh)) {
                x20 = t2;
                goto L_1E82598;
            }
            if (this.FleetsList == 0) goto L_1E82698;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_1E82698;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<update>b__57_0()));
            t4 = System.Linq.Enumerable.Any<object>(MEM64(this.FleetsList + 0x40), x0);
            if ((t4 & 1) != 0) {
                x20 = t2;
                goto L_1E82598;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_1E82698;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<update>b__57_1()));
            t5 = System.Linq.Enumerable.Any<object>(t2, x0);
            if ((t5 & 1) == 0) goto L_1E82644;
            x20 = t2;
            L_1E82598:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
                goto L_1E825B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c));
            L_1E825B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E8261C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Fleet, Fleet>));
                goto L_1E825D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Fleet, Fleet>));
            L_1E825D8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E82698;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.<>c.<update>b__57_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1E8261C:
            t6 = System.Linq.Enumerable.OrderBy<object, object>(x20, x21, this.ListSorter);
            Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.RefreshFleetsList(this, t6);
            L_1E82644:
            t7 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t7 <= this.nextTimeRefreshVisible) goto L_1E82684;
            if (this.FleetsList == 0) {
                x0 = this.FleetsList;
                goto L_1E82698;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.FleetsList);
            t8 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextTimeRefreshVisible = (t8 + this.RefreshVisibleItemsInterval);
            L_1E82684:
            return;
            L_1E82698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82258 Offset: 0x1E82258
        public void SetNextCheckFleetsListStaleTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextCheckFleetsListStale = (t1 + this.CheckFleetsListStaleInterval);
            return;
        }

        // RVA: 0x1E80C4C Offset: 0x1E80C4C
        private bool AnySelectedFleetHasOrders()
        {
            if ((*(0x3B0A542) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E80CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A542) = 1;
            L_1E80CAC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.FleetsList == 0) goto L_1E80D4C;
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = MEM64(this.FleetsList + 0xB8);
                goto L_1E80D4C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.FleetsList + 0xB8));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_1E80CE8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E80D18;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1E80D48;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E80CE8;
            }
            x0 = t3;
            x20 = 1;
            x21 = 4;
            goto L_1E80D20;
            L_1E80D18:
            x20 = 0;
            x21 = 5;
            L_1E80D20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1E80D2C:
            return ((x21 == 4 ? 1 : 0) & x20);
            L_1E80D48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E80D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E80D58;
            L_1E80D58:
            if (x1 != 1) {
                x19 = x0;
                goto L_1E80D94;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1E80D9C;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1E80D2C;
            L_1E80D94:
            x20 = 0;
            goto L_1E80DA8;
            L_1E80D9C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1E80DA8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1E80DC8;
            _Unwind_Resume(x19);
            L_1E80DC8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E80DD4 Offset: 0x1E80DD4
        private bool CanSplitSelectedFleets()
        {
            if ((*(0x3B0A543) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E80E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SelectedItems()));
            *(0x3B0A543) = 1;
            L_1E80E40:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.FleetsList == 0) goto L_1E80EDC;
            if (MEM64(this.FleetsList + 0xB8) == 0) {
                x0 = MEM64(this.FleetsList + 0xB8);
                goto L_1E80EDC;
            }
            if (MEM32(MEM64(this.FleetsList + 0xB8) + 0x18) == 0) goto L_1E80EAC;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.FleetsList + 0xB8));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_1E80E84:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E80EB4;
            }
            t3 = Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.CanSplitFleet(0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1E80E84;
            }
            x0 = t3;
            x20 = 5;
            goto L_1E80EB8;
            L_1E80EAC:
            x0 = 0;
            goto L_1E80ECC;
            L_1E80EB4:
            x20 = 6;
            L_1E80EB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1E80EC4:
            x0 = (x20 != 5 ? 1 : 0);
            L_1E80ECC:
            return x0;
            L_1E80EDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E80EE4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1E80F20;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x19 = MEM64(t4);
                goto L_1E80F28;
            }
            x20 = 0;
            goto L_1E80EC4;
            L_1E80F20:
            x19 = 0;
            goto L_1E80F34;
            L_1E80F28:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_1E80F34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1E80F54;
            _Unwind_Resume(x20);
            L_1E80F54:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E80BFC Offset: 0x1E80BFC
        public Fleet get_SingleSelectedFleet()
        {
            if ((*(0x3B0A544) & 1) != 0) {
                x19 = this;
                goto L_1E80C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_SingleSelectedItem()));
            *(0x3B0A544) = 1;
            L_1E80C28:
            if (this.FleetsList == 0) {
                x0 = this.FleetsList;
                goto L_1E80C48;
            }
            return Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.FleetsList); // tail call
            L_1E80C48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8269C Offset: 0x1E8269C
        protected override void onDisable()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDisable(this);
            if (this.ViewFilterModal == 0) {
                x0 = this.ViewFilterModal;
                goto L_1E826C4;
            }
            Pixelfactor.IP.UI.Controls.ModalWindow.ToggleActive(this.ViewFilterModal, 0); // tail call
            return;
            L_1E826C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E826C8 Offset: 0x1E826C8
        public void ResetFiltersWhenShown()
        {
            if ((*(0x3B0A545) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E8270C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A545) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E8270C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E8271C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E8271C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1E8273C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1E8273C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E82750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E82750:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E8281C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1E82778;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1E82778:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E827E4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E8279C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E8279C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1E827B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1E827B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E827CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E827CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E8281C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            x20 = t2;
            L_1E827E4:
            if (this.SectorFilter == 0) {
                x0 = this.SectorFilter;
                goto L_1E8281C;
            }
            MEM64(this.SectorFilter + 0x18) = x20;
            IL2CPP_WRITE_BARRIER((this.SectorFilter + 0x18), x20);
            if (this.FleetsList == 0) {
                x0 = this.FleetsList;
                goto L_1E8281C;
            }
            goto MEM64(MEM64(this.FleetsList) + 0x208); // indirect jump / switch
            L_1E8281C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82820 Offset: 0x1E82820
        public void .ctor()
        {
            this.MaxTimeBeforeFullRefresh = 0x402e000000000000;
            MEM64((this + 0x158)) = *(0x2B42170);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E82840 Offset: 0x1E82840
        private void <NewOrderButtonClick>b__41_0()
        {
            if ((*(0x3B0A546) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E82874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A546) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E82874:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E82884;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E82884:
            t1 = UnityEngine.Object.op_Implicit(this);
            if ((t1 & 1) == 0) goto L_1E828F4;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E828B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E828B4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E82900;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E82900;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E828F4:
            return;
            L_1E82900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82904 Offset: 0x1E82904
        private bool <GetFilteredFleets>b__54_0(Fleet e)
        {
            return Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShouldShowFleet(this, e); // tail call
        }

        // RVA: 0x1E82908 Offset: 0x1E82908
        private bool <update>b__57_0(Fleet e)
        {
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ShouldShowFleet(e, 1);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x21 = 1;
                goto L_1E8293C;
            }
            t2 = Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ShouldShowFleet(this, e);
            x0 = t2;
            x21 = (t2 ^ 1);
            L_1E8293C:
            return (x21 & 1);
        }

        // RVA: 0x1E8294C Offset: 0x1E8294C
        private bool <update>b__57_1(Fleet e)
        {
            if ((*(0x3B0A547) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_1E82988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>.get_ActiveItems()));
            *(0x3B0A547) = 1;
            L_1E82988:
            if (this.FleetsList == 0) goto L_1E829C0;
            if (MEM64(this.FleetsList + 0x40) == 0) {
                x0 = MEM64(this.FleetsList + 0x40);
                goto L_1E829C0;
            }
            t1 = System.Collections.Generic.List<object>.Contains(MEM64(this.FleetsList + 0x40), e);
            return ((-t1) & 1);
            L_1E829C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
