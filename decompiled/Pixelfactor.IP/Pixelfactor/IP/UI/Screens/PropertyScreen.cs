// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 344
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class PropertyScreen : EngineScreen
    {
        // ---- Fields ----
        public FleetPopupMenu FleetPopupMenu; // 0xB8
        public SectorFilter SectorFilterControl; // 0xC0
        public TMP_InputField PropertyListSearchFilter; // 0xC8
        public PropertyUnitPopupMenu PropertyUnitPopupMenu; // 0xD0
        public PropertyListSorter ListSorter; // 0xD8
        public ModalWindow ViewFilterModal; // 0xE0
        public Toggle ShowDockedShipsToggle; // 0xE8
        public Toggle ShowShipsToggle; // 0xF0
        public Toggle ShowCargoToggle; // 0xF8
        public Toggle ShowStationsToggle; // 0x100
        public Toggle ShowTurretsToggle; // 0x108
        private static float updatePropertyListFrequency; // 0x0
        private double lastTimeRefreshPropertyList; // 0x110
        private double nextPropertyListFullRefresh; // 0x118
        private double nextTimeRefreshVisible; // 0x120
        public double RefreshVisibleItemsInterval; // 0x128
        public PlayerPropertyList PropertyList; // 0x130
        public GameObject SelectedItemRoot; // 0x138
        public int MaxFilterableSectors; // 0x140
        public double TextFilterDebounceTime; // 0x148
        public double MaxTimeBeforeFullRefresh; // 0x150
        private bool isStale; // 0x158
        private List<Unit> propertyListCache; // 0x160

        // ---- Methods ----

        // RVA: 0x2169CA8 Offset: 0x2169CA8
        protected override void awake()
        {
            if ((*(0x3B0C072) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
                goto L_2169DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerPropertyChangedSectorHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.Instance_PlayerPropertyChangedSector()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.ListSorter_Applying()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.OnPropertyListTextFilterChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyListFilterChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyList_SelectedItemsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.SectorFilterControl_Changed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<string>.AddListener()));
            *(0x3B0C072) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
            L_2169DB0:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_216A134;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyList_SelectedItemChanged()));
            if (this.PropertyList == 0) goto L_216A134;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.PropertyList, x0);
            if (this.ShowDockedShipsToggle == 0) goto L_216A134;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_216A134;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyListFilterChanged()));
            if (MEM64(this.ShowDockedShipsToggle + 0x110) == 0) goto L_216A134;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowDockedShipsToggle + 0x110), x0);
            if (this.ShowShipsToggle == 0) goto L_216A134;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_216A134;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyListFilterChanged()));
            if (MEM64(this.ShowShipsToggle + 0x110) == 0) goto L_216A134;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowShipsToggle + 0x110), x0);
            if (this.ShowCargoToggle == 0) goto L_216A134;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_216A134;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyListFilterChanged()));
            if (MEM64(this.ShowCargoToggle + 0x110) == 0) goto L_216A134;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowCargoToggle + 0x110), x0);
            if (this.ShowStationsToggle == 0) goto L_216A134;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_216A134;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyListFilterChanged()));
            if (MEM64(this.ShowStationsToggle + 0x110) == 0) goto L_216A134;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowStationsToggle + 0x110), x0);
            if (this.ShowTurretsToggle == 0) goto L_216A134;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_216A134;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyListFilterChanged()));
            if (MEM64(this.ShowTurretsToggle + 0x110) == 0) goto L_216A134;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowTurretsToggle + 0x110), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            if (x0 == 0) goto L_216A134;
            Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.PropertyList_SelectedItemsChanged()));
            if (this.PropertyList == 0) goto L_216A134;
            Pixelfactor.IP.UI.Controls.ScrollListBase.add_SelectedItemsChanged(this.PropertyList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            if (x0 == 0) goto L_216A134;
            Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.ListSorter_Applying()));
            if (this.ListSorter == 0) goto L_216A134;
            Pixelfactor.IP.UI.Controls.ListSorter.add_Applying(this.ListSorter, x0);
            if (this.PropertyListSearchFilter == 0) goto L_216A134;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<string>));
            if (x0 == 0) goto L_216A134;
            UnityEngine.Events.UnityAction<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.OnPropertyListTextFilterChanged()));
            if (MEM64(this.PropertyListSearchFilter + 0x1D8) == 0) goto L_216A134;
            UnityEngine.Events.UnityEvent<object>.AddListener(MEM64(this.PropertyListSearchFilter + 0x1D8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            if (x0 == 0) goto L_216A134;
            Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.SectorFilterControl_Changed()));
            if (this.SectorFilterControl == 0) goto L_216A134;
            Pixelfactor.IP.UI.Controls.SectorFilter.add_Changed(this.SectorFilterControl, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_216A0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_216A0A4:
            if (*(0x3B067FB) != 0) goto L_216A0C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_216A0C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerPropertyChangedSectorHandler));
                goto L_216A0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerPropertyChangedSectorHandler));
            L_216A0E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_216A134;
            Pixelfactor.IP.Engine.EngineASX.PlayerPropertyChangedSectorHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.Instance_PlayerPropertyChangedSector()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_216A134;
            Pixelfactor.IP.Engine.EngineASX.add_PlayerPropertyChangedSector(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_216A134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A138 Offset: 0x216A138
        private void Instance_PlayerPropertyChangedSector(Unit unit, Sector oldSector, Sector newSector)
        {
            if ((*(0x3B0C073) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x2 = oldSector;
                x20 = newSector;
                x21 = oldSector;
                x3 = newSector;
                goto L_216A170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C073) = 1;
            L_216A170:
            if (this.SectorFilterControl == 0) goto L_216A220;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.SectorFilterControl + 0x18);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_216A194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.SectorFilterControl + 0x18);
            x23 = &slot(typeof(UnityEngine.Object));
            L_216A194:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) goto L_216A208;
            if (this.SectorFilterControl == 0) {
                x0 = t1;
                goto L_216A220;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this.SectorFilterControl + 0x18);
                goto L_216A1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this.SectorFilterControl + 0x18);
            L_216A1C4:
            t2 = UnityEngine.Object.op_Equality(oldSector, x22);
            if ((t2 & 1) != 0) goto L_216A208;
            if (this.SectorFilterControl == 0) {
                x0 = t2;
                goto L_216A220;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this.SectorFilterControl + 0x18);
                goto L_216A1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this.SectorFilterControl + 0x18);
            L_216A1F4:
            t3 = UnityEngine.Object.op_Equality(newSector, x21);
            if ((t3 & 1) == 0) goto L_216A210;
            L_216A208:
            this.isStale = 1;
            L_216A210:
            return;
            L_216A220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A240 Offset: 0x216A240
        public void Invalidate()
        {
            this.isStale = 1;
            return;
        }

        // RVA: 0x216A24C Offset: 0x216A24C
        private void SectorFilterControl_Changed(SectorFilter sender)
        {
            t1 = INDIRECT_CALL(MEM64(this.updatePropertyListFrequency + 0x208))(this, MEM64(this.updatePropertyListFrequency + 0x210), x2, x3, x4, x5, x6, x7);
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216A280;
            }
            goto MEM64(MEM64(this.PropertyList) + 0x208); // indirect jump / switch
            L_216A280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A284 Offset: 0x216A284
        private void OnPropertyListTextFilterChanged(string value)
        {
            if ((*(0x3B0C074) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = &slot(typeof(System.Math));
                goto L_216A2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0C074) = 1;
            x20 = &slot(typeof(System.Math));
            L_216A2C0:
            this.isStale = 1;
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = this.TextFilterDebounceTime;
                f8 = this.nextPropertyListFullRefresh;
                f9 = t1;
                goto L_216A2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = this.TextFilterDebounceTime;
            f8 = this.nextPropertyListFullRefresh;
            f9 = t1;
            L_216A2EC:
            t2 = System.Math.Max(0, x1);
            this.nextPropertyListFullRefresh = t2;
            return;
        }

        // RVA: 0x216A314 Offset: 0x216A314
        private void ListSorter_Applying(ListSorter sender)
        {
            goto MEM64(this.updatePropertyListFrequency + 0x208); // indirect jump / switch
        }

        // RVA: 0x216A324 Offset: 0x216A324
        private void PropertyList_SelectedItemsChanged(ScrollListBase sender)
        {
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshPropertyPopupMenuVisible(this);
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshFleetPopupMenu(this); // tail call
            return;
        }

        // RVA: 0x216A390 Offset: 0x216A390
        private void RefreshFleetPopupMenu()
        {
            if ((*(0x3B0C075) & 1) != 0) {
                x19 = this;
                goto L_216A3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C075) = 1;
            L_216A3BC:
            t1 = Pixelfactor.IP.UI.Screens.PropertyScreen.SingleSelectedFleet(this);
            if (this.FleetPopupMenu == 0) {
                x0 = t1;
                goto L_216A468;
            }
            t2 = UnityEngine.Component.get_gameObject(this.FleetPopupMenu);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                goto L_216A3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t2;
            L_216A3FC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_216A424;
            t4 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ShouldShowFleetContextMenu(x20);
            if (x21 != 0) {
                x0 = t4;
                goto L_216A42C;
            }
            x0 = t4;
            goto L_216A468;
            L_216A424:
            if (x21 == 0) {
                x0 = 0;
                goto L_216A468;
            }
            x0 = 0;
            L_216A42C:
            UnityEngine.GameObject.SetActive(x21, (x0 & 1));
            if (this.FleetPopupMenu == 0) {
                x0 = this.FleetPopupMenu;
                goto L_216A468;
            }
            MEM64(this.FleetPopupMenu + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((this.FleetPopupMenu + 0x20), x20);
            if (this.FleetPopupMenu == 0) {
                x0 = this.FleetPopupMenu;
                goto L_216A468;
            }
            Pixelfactor.IP.UI.Controls.FleetPopupMenu.Refresh(this.FleetPopupMenu); // tail call
            return;
            L_216A468:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A46C Offset: 0x216A46C
        public Fleet SingleSelectedFleet()
        {
            if ((*(0x3B0C076) & 1) != 0) {
                x19 = this;
                goto L_216A4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C076) = 1;
            L_216A4B0:
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216A550;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.PropertyList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
                goto L_216A4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            L_216A4E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_216A540;
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216A550;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.PropertyList);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t3;
                goto L_216A52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t3;
            L_216A52C:
            return Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x19); // tail call
            L_216A540:
            return 0;
            L_216A550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A33C Offset: 0x216A33C
        private void RefreshPropertyPopupMenuVisible()
        {
            if (this.PropertyUnitPopupMenu == 0) {
                x0 = this.PropertyUnitPopupMenu;
                goto L_216A38C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PropertyUnitPopupMenu);
            if (this.PropertyList == 0) {
                x0 = t1;
                goto L_216A38C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.PropertyList) + 0x198))(this.PropertyList, MEM64(MEM64(this.PropertyList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t2;
                goto L_216A38C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 > 0 ? 1 : 0)); // tail call
            return;
            L_216A38C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A554 Offset: 0x216A554
        protected override void update()
        {
            if ((*(0x3B0C077) & 1) != 0) {
                x19 = this;
                goto L_216A58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.TickVisibleItems()));
            *(0x3B0C077) = 1;
            L_216A58C:
            if (this.isStale != 0) goto L_216A5B0;
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if ((t1 - this.lastTimeRefreshPropertyList) <= this.MaxTimeBeforeFullRefresh) goto L_216A5E0;
            L_216A5B0:
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t2 <= this.nextPropertyListFullRefresh) goto L_216A5E0;
            goto MEM64(this.updatePropertyListFrequency + 0x208); // indirect jump / switch
            L_216A5E0:
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216A644;
            }
            if (t3 <= this.nextTimeRefreshVisible) goto L_216A62C;
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.PropertyList);
            t4 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextTimeRefreshVisible = (t4 + this.RefreshVisibleItemsInterval);
            return;
            L_216A62C:
            Pixelfactor.IP.UI.ScrollList<object>.TickVisibleItems(x0); // tail call
            return;
            L_216A644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A648 Offset: 0x216A648
        private void SetNextRefreshVisibleItemsTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextTimeRefreshVisible = (t1 + this.RefreshVisibleItemsInterval);
            return;
        }

        // RVA: 0x216A66C Offset: 0x216A66C
        public void SetNextUpdatePropertyList()
        {
            if ((*(0x3B0C078) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
                goto L_216A6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
            *(0x3B0C078) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
            L_216A6A4:
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                x0 = MEM64(x20);
                goto L_216A6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            x0 = MEM64(x20);
            L_216A6C4:
            this.nextPropertyListFullRefresh = (f8 + ((int)(MEM32(MEM64(x0 + 0xB8)))));
            return;
        }

        // RVA: 0x216A6E8 Offset: 0x216A6E8
        public void AssignUnitsToFleet(List<Unit> selectedUnits, FleetPickerItem fleetToAssignTo)
        {
            if ((*(0x3B0C079) & 1) != 0) {
                x1 = selectedUnits;
                x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_0));
                x2 = fleetToAssignTo;
                x20 = 0x3b0c000;
                x21 = selectedUnits;
                x22 = fleetToAssignTo;
                goto L_216A884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<IGrouping<Sector, Unit>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.GroupBy<Unit, Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<IGrouping<Sector, Unit>, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Unit, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IGrouping<Sector, Unit>, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Linq.IGrouping<Sector, Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<AssignUnitsToFleet>b__35_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<AssignUnitsToFleet>b__35_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<AssignUnitsToFleet>b__35_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_0.<AssignUnitsToFleet>b__4()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_1.<AssignUnitsToFleet>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_1));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            *(0x3B0C079) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_0));
            x20 = 0x3b0c000;
            L_216A884:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_216B134;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = fleetToAssignTo;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), fleetToAssignTo);
            if (MEM64((x0 + 0x10)) == 0) goto L_216B134;
            if (MEM32(MEM64((x0 + 0x10)) + 0x18) == 2) {
                x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
                x26 = (x0 + 0x10);
                x27 = x0;
                x28 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
                goto L_216B008;
            }
            if (MEM32(MEM64((x0 + 0x10)) + 0x18) != 1) goto L_216B108;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_1));
            if (x0 == 0) {
                x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
                goto L_216B134;
            }
            System.Object.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c);
                x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
                x22 = x0;
                x26 = (x0 + 0x10);
                x27 = x0;
                x28 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
                goto L_216A928;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c);
            x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            x22 = x0;
            x26 = (x0 + 0x10);
            x27 = x0;
            x28 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            L_216A928:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_216A990;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, Sector>));
                goto L_216A94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            x20 = &slot(typeof(System.Func<Unit, Sector>));
            L_216A94C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_216B134;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<AssignUnitsToFleet>b__35_0()));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_216A990:
            t1 = System.Linq.Enumerable.GroupBy<object, object>(selectedUnits, x23);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x23 = t1;
                x8 = MEM64(x19);
                goto L_216A9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x23 = t1;
            x8 = MEM64(x19);
            L_216A9C4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_216AA30;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<IGrouping<Sector, Unit>, int>));
                goto L_216A9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<IGrouping<Sector, Unit>, int>));
            x8 = MEM64(x19);
            L_216A9EC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_216B134;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<AssignUnitsToFleet>b__35_1()));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x10), x0);
            x24 = x0;
            L_216AA30:
            t2 = System.Linq.Enumerable.OrderByDescending<object, int>(x23, x24);
            t3 = System.Linq.Enumerable.First<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                x20 = &slot(methodof(System.Linq.Enumerable.First<IGrouping<Sector, Unit>>()));
                goto L_216B134;
            }
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(System.Linq.IGrouping<Sector, Unit>);
                x20 = &slot(methodof(System.Linq.Enumerable.First<IGrouping<Sector, Unit>>()));
                x23 = t3;
                goto L_216AA98;
            }
            x0 = t3;
            x1 = typeof(System.Linq.IGrouping<Sector, Unit>);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x20 = &slot(methodof(System.Linq.Enumerable.First<IGrouping<Sector, Unit>>()));
            x23 = t3;
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_216AA80:
            if (MEM64(x10 - 0x8) == x1) goto L_216AAA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216AA80;
            }
            L_216AA98:
            il2cpp_helper_0xB00148(x23);
            goto L_216AAB4;
            L_216AAA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216AAB4:
            t4 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_216B134;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_1.<AssignUnitsToFleet>b__2()));
            t5 = System.Linq.Enumerable.Where<object>(selectedUnits, x0);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = &slot(methodof(System.Linq.Enumerable.Where<Unit>()));
                x23 = t5;
                x8 = MEM64(x19);
                goto L_216AB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = &slot(methodof(System.Linq.Enumerable.Where<Unit>()));
            x23 = t5;
            x8 = MEM64(x19);
            L_216AB2C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_216AB98;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, float>));
                goto L_216AB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<Unit, float>));
            x8 = MEM64(x19);
            L_216AB54:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_216B134;
            }
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<AssignUnitsToFleet>b__35_3()));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x18), x0);
            x24 = x0;
            L_216AB98:
            t6 = System.Linq.Enumerable.OrderByDescending<object, float>(x23, x24);
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(t6);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = t7;
                goto L_216ABE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = t7;
            L_216ABE0:
            if (*(0x3B067FB) != 0) {
                x19 = 0x3b06000;
                goto L_216AC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x19 = 0x3b06000;
            L_216AC00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216AC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216AC14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216B134;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x25 == 0) {
                x0 = t8;
                goto L_216B134;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(x25) + 0x1B8))(x25, MEM64(MEM64(x25) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x19 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x23 = t8;
                x24 = MEM64(x25 + 0x20);
                goto L_216AC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x19 + 0x7FB) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x23 = t8;
            x24 = MEM64(x25 + 0x20);
            L_216AC6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216AC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216AC80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_216B134;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x25 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
                goto L_216ACA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x25 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
            L_216ACA8:
            local_0 = x27;
            local_8 = x26;
            t10 = Pixelfactor.IP.UI.Screens.OrdersHelper.CreateAndInitPlayerFleet(x23, x24, x25, x3);
            if (selectedUnits == 0) {
                x0 = t10;
                goto L_216B134;
            }
            local_10 = selectedUnits;
            t11 = System.Collections.Generic.List<object>.GetEnumerator(selectedUnits);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t11;
            x20 = 0x3b06000;
            x21 = 1;
            x23 = t10;
            x24 = &slot(typeof(System.Math));
            L_216AD0C:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_216AF34;
            }
            if (x25 == 0) {
                x0 = t12;
                goto L_216AF44;
            }
            if (x23 == 0) {
                x0 = t12;
                goto L_216AF48;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x26 = MEM64(x25 + 0x20);
                x27 = MEM64(x23 + 0x20);
                goto L_216AD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x26 = MEM64(x25 + 0x20);
            x27 = MEM64(x23 + 0x20);
            L_216AD48:
            t13 = UnityEngine.Object.op_Inequality(x26, x27);
            if ((t13 & 1) != 0) goto L_216ADEC;
            t14 = INDIRECT_CALL(MEM64(MEM64(x25) + 0x1B8))(x25, MEM64(MEM64(x25) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t15 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x20 + 0x710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_216ADA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x20 + 0x710) = x21;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_216ADA8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_216ADB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_216ADB8:
            if (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) <= 0x447a0000) goto L_216AEFC;
            L_216ADEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_216ADFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_216ADFC:
            if (MEM8(x19 + 0x7FB) != 0) goto L_216AE10;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x19 + 0x7FB) = x21;
            L_216AE10:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216AE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216AE24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216AF4C;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t17 = INDIRECT_CALL(MEM64(MEM64(x25) + 0x1B8))(x25, MEM64(MEM64(x25) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x19 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x26 = t16;
                x27 = MEM64(x25 + 0x20);
                goto L_216AE70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x19 + 0x7FB) = x21;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x26 = t16;
            x27 = MEM64(x25 + 0x20);
            L_216AE70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216AE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216AE84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_216AF50;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x28 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
                goto L_216AEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x28 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
            L_216AEAC:
            t18 = Pixelfactor.IP.UI.Screens.OrdersHelper.CreateAndInitPlayerFleet(x26, x27, x28, x3);
            t19 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(x25, 1);
            if (t19 == 0) {
                x0 = t19;
                goto L_216AF54;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t19, t18);
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMergeWithFleet(t18, x23, 0);
            goto L_216AD0C;
            L_216AEFC:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_216AF14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_216AF14:
            t20 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(x25, 1);
            if (t20 == 0) {
                x0 = t20;
                goto L_216AF58;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t20, x23);
            goto L_216AD0C;
            L_216AF34:
            x1 = methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose());
            goto L_216B100;
            L_216AF44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216AF48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216AF4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216AF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216AF54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216AF58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_216AFBC;
            L_216AFBC:
            if (x1 != 1) {
                x22 = x0;
                goto L_216B140;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t21) != 0) {
                x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
                x23 = MEM64(t21);
                goto L_216B148;
            }
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = x0;
            x26 = t18;
            x28 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            L_216B008:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_216B134;
            System.Func<object, bool>.ctor(x0, x27, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c__DisplayClass35_0.<AssignUnitsToFleet>b__4()));
            t23 = System.Linq.Enumerable.Count<object>(x21, x0);
            if (MEM64(x27 + 0x10) == 0) {
                x0 = t23;
                x22 = x0;
                goto L_216B134;
            }
            if (MEM64(MEM64(x27 + 0x10) + 0x10) == 0) {
                x0 = t23;
                x22 = x0;
                goto L_216B134;
            }
            if (MEM64(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x120) == 0) {
                x0 = t23;
                x22 = x0;
                goto L_216B134;
            }
            if ((MEM32(MEM64(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x120) + 0x18) + t23) >= 9) goto L_216B0F0;
            if (x21 == 0) {
                x0 = t23;
                x22 = x0;
                goto L_216B134;
            }
            t24 = System.Collections.Generic.List<object>.GetEnumerator(x21);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t24;
            x22 = x0;
            L_216B094:
            t25 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t25 & 1) == 0) {
                x0 = t25;
                goto L_216B0FC;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
                goto L_216B0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
            L_216B0C8:
            t26 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(x19, 1);
            if (MEM64(x26) == 0) {
                x0 = t26;
                goto L_216B138;
            }
            if (t26 == 0) {
                x0 = t26;
                goto L_216B13C;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t26, MEM64(MEM64(x26) + 0x10));
            goto L_216B094;
            L_216B0F0:
            Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.TooManyShipsInFleetMessage();
            goto L_216B108;
            L_216B0FC:
            x1 = MEM64(x20);
            L_216B100:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_216B108:
            return;
            L_216B134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216B138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216B13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216B140:
            x23 = 0;
            goto L_216B15C;
            L_216B148:
            il2cpp_helper_0xAF5570(x23);
            goto L_216B190;
            L_216B15C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x23 != 0) goto L_216B17C;
            L_216B174:
            _Unwind_Resume(x22);
            L_216B17C:
            il2cpp_helper_0xAF5570(x23);
            goto L_216B190;
            L_216B190:
            if (x1 != 1) {
                x22 = x0;
                goto L_216B1C4;
            }
            t27 = __cxa_begin_catch(x0);
            t28 = __cxa_end_catch(t27);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t27) == 0) goto L_216B108;
            il2cpp_helper_0xAF5570(MEM64(t27));
            x22 = x0;
            L_216B1C4:
            x19 = 0;
            goto L_216B1D0;
            L_216B1D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x19 == 0) goto L_216B174;
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x216B1FC Offset: 0x216B1FC
        protected override void refresh()
        {
            if ((*(0x3B0C07A) & 1) != 0) {
                x19 = this;
                goto L_216B228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C07A) = 1;
            L_216B228:
            if (this.SectorFilterControl == 0) {
                x0 = this.SectorFilterControl;
                goto L_216B324;
            }
            Pixelfactor.IP.UI.Controls.SectorFilter.Refresh(this.SectorFilterControl);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_216B264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_216B264:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_216B314;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_216B324;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t3);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_216B2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_216B2A8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_216B314;
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_216B324;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_216B324;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(t7);
            if ((t8 & 1) == 0) goto L_216B314;
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshPropertyPopupMenuVisible(this);
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshFleetPopupMenu(this);
            Pixelfactor.IP.UI.Screens.PropertyScreen.CacheProperty(this);
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshSelectedItemOptions(this);
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshPropertyList(this);
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshFilterLabels(this);
            L_216B314:
            this.isStale = 0;
            return;
            L_216B324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216B890 Offset: 0x216B890
        private void RefreshFilterLabels()
        {
            if ((*(0x3B0C07B) & 1) != 0) {
                x19 = this;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_216B97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Docked Ships" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Stations (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ships (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Docked ships (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Minor Stations (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ships" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Minor Stations" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Stations" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo" /* string literal */);
            *(0x3B0C07B) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_216B97C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_216B98C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_216B98C:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_216B9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_216B9AC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_216B9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_216B9C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216BE64;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_216BE64;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(t1, 1);
            if (this.ShowShipsToggle == 0) {
                x0 = t2;
                goto L_216BE64;
            }
            t3 = UnityEngine.Component.GetComponentInChildren<object>(this.ShowShipsToggle);
            if (t2 <= 0) {
                x0 = t3;
                x20 = t3;
                x25 = &slot(")" /* string literal */);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                x28 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
                goto L_216BA68;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = t3;
                x21 = t2;
                x22 = &slot("Ships (" /* string literal */);
                x25 = &slot(")" /* string literal */);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                x28 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
                goto L_216BA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = t3;
            x21 = t2;
            x22 = &slot("Ships (" /* string literal */);
            x25 = &slot(")" /* string literal */);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x28 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            L_216BA38:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x21);
            t5 = System.String.Concat(MEM64(x22), t4, MEM64(x25));
            if (x20 != 0) {
                x1 = t5;
                goto L_216BA78;
            }
            x0 = t5;
            x1 = t5;
            goto L_216BE64;
            L_216BA68:
            if (x20 == 0) {
                x1 = "Ships" /* string literal */;
                goto L_216BE64;
            }
            x1 = "Ships" /* string literal */;
            L_216BA78:
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_216BA9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_216BA9C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_216BAB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_216BAB8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_216BACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_216BACC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216BE64;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t7 == 0) {
                x0 = t7;
                goto L_216BE64;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(t7, 2);
            if (MEM8(x26 + 0x7FB) != 0) {
                x20 = t8;
                goto L_216BB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            x20 = t8;
            L_216BB10:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_216BB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_216BB24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216BE64;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t9 == 0) {
                x0 = t9;
                goto L_216BE64;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetValidNonMinorStationCount(t9);
            if (MEM8(x26 + 0x7FB) != 0) {
                x22 = t10;
                goto L_216BB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            x22 = t10;
            L_216BB64:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_216BB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_216BB78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216BE64;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = t11;
                goto L_216BBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = t11;
            L_216BBAC:
            t12 = Pixelfactor.IP.Engine.FactionExtensions.GetCountOfDockedShips(x21);
            if (this.ShowStationsToggle == 0) {
                x0 = t12;
                goto L_216BE64;
            }
            t13 = UnityEngine.Component.GetComponentInChildren<object>(this.ShowStationsToggle);
            if (x22 <= 0) {
                x0 = t13;
                x21 = t12;
                x23 = t13;
                goto L_216BC24;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t12;
                x23 = t13;
                goto L_216BBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t12;
            x23 = t13;
            L_216BBF4:
            t14 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x22);
            t15 = System.String.Concat(local_b0, t14, MEM64(x25));
            if (x23 != 0) {
                x1 = t15;
                goto L_216BC34;
            }
            x0 = t15;
            x1 = t15;
            goto L_216BE64;
            L_216BC24:
            if (x23 == 0) {
                x1 = "Stations" /* string literal */;
                goto L_216BE64;
            }
            x1 = "Stations" /* string literal */;
            L_216BC34:
            t16 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x5E8))(x23, x1, MEM64(MEM64(x23) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.ShowTurretsToggle == 0) {
                x0 = this.ShowTurretsToggle;
                goto L_216BE64;
            }
            t17 = UnityEngine.Component.GetComponentInChildren<object>(this.ShowTurretsToggle);
            if ((x20 - x22) <= 0) {
                x0 = t17;
                x20 = t17;
                goto L_216BCB0;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t17;
                x22 = (x20 - x22);
                x23 = &slot("Minor Stations (" /* string literal */);
                goto L_216BC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t17;
            x22 = (x20 - x22);
            x23 = &slot("Minor Stations (" /* string literal */);
            L_216BC80:
            t18 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x22);
            t19 = System.String.Concat(MEM64(x23), t18, MEM64(x25));
            if (x20 != 0) {
                x1 = t19;
                goto L_216BCC0;
            }
            x0 = t19;
            x1 = t19;
            goto L_216BE64;
            L_216BCB0:
            if (x20 == 0) {
                x1 = "Minor Stations" /* string literal */;
                goto L_216BE64;
            }
            x1 = "Minor Stations" /* string literal */;
            L_216BCC0:
            t20 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.ShowDockedShipsToggle == 0) {
                x0 = this.ShowDockedShipsToggle;
                goto L_216BE64;
            }
            t21 = UnityEngine.Component.GetComponentInChildren<object>(this.ShowDockedShipsToggle);
            if (x21 <= 0) {
                x0 = t21;
                x20 = t21;
                goto L_216BD38;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t21;
                x22 = &slot("Docked ships (" /* string literal */);
                goto L_216BD08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t21;
            x22 = &slot("Docked ships (" /* string literal */);
            L_216BD08:
            t22 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x21);
            t23 = System.String.Concat(MEM64(x22), t22, MEM64(x25));
            if (x20 != 0) {
                x1 = t23;
                goto L_216BD48;
            }
            x0 = t23;
            x1 = t23;
            goto L_216BE64;
            L_216BD38:
            if (x20 == 0) {
                x1 = "Docked Ships" /* string literal */;
                goto L_216BE64;
            }
            x1 = "Docked Ships" /* string literal */;
            L_216BD48:
            t24 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_216BD6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_216BD6C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_216BD88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_216BD88:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_216BD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_216BD9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216BE64;
            }
            t25 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t25 == 0) {
                x0 = t25;
                goto L_216BE64;
            }
            t26 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(t25, 4);
            if (this.ShowCargoToggle == 0) {
                x0 = t26;
                goto L_216BE64;
            }
            t27 = UnityEngine.Component.GetComponentInChildren<object>(this.ShowCargoToggle);
            if (t26 <= 0) {
                x0 = t27;
                x19 = t27;
                goto L_216BE54;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x19 = t27;
                x20 = t26;
                x21 = &slot("Cargo (" /* string literal */);
                goto L_216BDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x19 = t27;
            x20 = t26;
            x21 = &slot("Cargo (" /* string literal */);
            L_216BDFC:
            t28 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            t29 = System.String.Concat(MEM64(x21), t28, MEM64(x25));
            if (x19 == 0) {
                x0 = t29;
                x1 = t29;
                goto L_216BE64;
            }
            L_216BE28:
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_216BE54:
            if (x19 != 0) goto L_216BE28;
            x1 = "Cargo" /* string literal */;
            L_216BE64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216B840 Offset: 0x216B840
        private void RefreshPropertyList()
        {
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216B88C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.PropertyList) + 0x1E8))(this.PropertyList, this.propertyListCache, MEM64(MEM64(this.PropertyList) + 0x1F0), x3, x4, x5, x6, x7);
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.lastTimeRefreshPropertyList = t2;
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextTimeRefreshVisible = (t3 + this.RefreshVisibleItemsInterval);
            Pixelfactor.IP.UI.Screens.PropertyScreen.SetNextUpdatePropertyList(this); // tail call
            return;
            L_216B88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216BE68 Offset: 0x216BE68
        private void PropertyListFilterChanged(bool value)
        {
            goto MEM64(this.updatePropertyListFrequency + 0x208); // indirect jump / switch
        }

        // RVA: 0x216BE78 Offset: 0x216BE78
        private void PropertyList_SelectedItemChanged(ScrollList<Unit> sender, Unit oldItem, Unit newItem)
        {
            Pixelfactor.IP.UI.Screens.PropertyScreen.RefreshSelectedItemOptions(this); // tail call
            return;
        }

        // RVA: 0x216B72C Offset: 0x216B72C
        private void RefreshSelectedItemOptions()
        {
            if ((*(0x3B0C07C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_216B770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
            *(0x3B0C07C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_216B770:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SelectedItemRoot;
                goto L_216B784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SelectedItemRoot;
            L_216B784:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216B82C;
            if (this.SelectedItemRoot == 0) {
                x0 = this.SelectedItemRoot;
                goto L_216B83C;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.SelectedItemRoot);
            if (this.PropertyList == 0) {
                x0 = t2;
                goto L_216B83C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.PropertyList);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x21 = t3;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
                goto L_216B7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x21 = t3;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
            L_216B7E0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t4;
                goto L_216B83C;
            }
            UnityEngine.GameObject.SetActive(x20, (t4 & 1));
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216B83C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.PropertyList);
            return UnityEngine.Object.op_Inequality(x0, 0); // tail call
            L_216B82C:
            return;
            L_216B83C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216B328 Offset: 0x216B328
        private void CacheProperty()
        {
            if ((*(0x3B0C07D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_216B400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<CacheProperty>b__43_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<CacheProperty>b__43_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            *(0x3B0C07D) = 1;
            L_216B400:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.propertyListCache == 0) goto L_216B6B4;
            MEM32(this.propertyListCache + 0x18) = 0;
            MEM32(this.propertyListCache + 0x1C) = (MEM32(this.propertyListCache + 0x1C) + 1);
            if (MEM32(this.propertyListCache + 0x18) < 1) {
                x2 = MEM32(this.propertyListCache + 0x18);
                goto L_216B434;
            }
            System.Array.Clear(MEM64(this.propertyListCache + 0x10), 0, MEM32(this.propertyListCache + 0x18));
            L_216B434:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_216B6B4;
            }
            Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(t1);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_216B6B4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_216B6B4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_216B6B4;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<CacheProperty>b__43_0()));
            t4 = System.Linq.Enumerable.Where<object>(MEM64(t3 + 0x1F8), x0);
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_216B6B4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_216B6B4;
            }
            if (MEM64(t6 + 0x1F8) == 0) {
                x0 = t6;
                goto L_216B6B4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_216B6B4;
            System.Collections.Generic.List<object>.ctor(x0, (MEM32(MEM64(t6 + 0x1F8) + 0x20) << 1));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c);
                x20 = t4;
                x21 = x0;
                x24 = &slot(methodof(System.Linq.Enumerable.Where<Unit>()));
                x25 = &slot(typeof(System.Func<Unit, bool>));
                x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
                goto L_216B528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c);
            x20 = t4;
            x21 = x0;
            x24 = &slot(methodof(System.Linq.Enumerable.Where<Unit>()));
            x25 = &slot(typeof(System.Func<Unit, bool>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            L_216B528:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_216B588;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_216B544;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            L_216B544:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) {
                x23 = MEM64(MEM64(x0 + 0xB8));
                goto L_216B6B4;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<CacheProperty>b__43_1()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x20), x0);
            x22 = x0;
            L_216B588:
            t7 = System.Linq.Enumerable.Where<object>(x20, x22);
            Pixelfactor.IP.UI.Screens.PropertyScreen.OrderPropertyNonAlloc(this, t7, x2, x21);
            t8 = System.Collections.Generic.List<object>.GetEnumerator(x21);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_216B5E8:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_216B684;
            }
            t10 = Pixelfactor.IP.UI.Screens.PropertyScreen.IsUnitFiltered(this, x20);
            if ((t10 & 1) == 0) goto L_216B670;
            if (this.propertyListCache == 0) {
                x0 = this.propertyListCache;
                goto L_216B6AC;
            }
            MEM32(this.propertyListCache + 0x1C) = (MEM32(this.propertyListCache + 0x1C) + 1);
            if (MEM64(this.propertyListCache + 0x10) == 0) {
                x0 = this.propertyListCache;
                goto L_216B6B0;
            }
            if (MEM64(this.propertyListCache + 0x18) >= MEM32(MEM64(this.propertyListCache + 0x10) + 0x18)) {
                x0 = this.propertyListCache;
                x9 = MEM64(x25);
                goto L_216B65C;
            }
            MEM32(this.propertyListCache + 0x18) = (MEM64(this.propertyListCache + 0x18) + 1);
            MEM64((MEM64(this.propertyListCache + 0x10) + MEM64(this.propertyListCache + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.propertyListCache + 0x10) + MEM64(this.propertyListCache + 0x18)) + 0x20), x20);
            goto L_216B670;
            L_216B65C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            L_216B670:
            Pixelfactor.IP.UI.Screens.PropertyScreen.AddDockedShips(this, x20, this.propertyListCache);
            goto L_216B5E8;
            L_216B684:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_216B690:
            return;
            L_216B6AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216B6B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216B6B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_216B6C8;
            L_216B6C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_216B6FC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_216B690;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_216B6FC:
            x20 = 0;
            goto L_216B708;
            L_216B708:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_216B720;
            _Unwind_Resume(x19);
            L_216B720:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x216C124 Offset: 0x216C124
        private void AddDockedShips(Unit unit, List<Unit> propertyListCache)
        {
            L_216C124:
            if ((*(0x3B0C07E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x20 = x2;
                x21 = x1;
                x22 = x0;
                goto L_216C1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C07E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = x2;
            x21 = x1;
            x22 = x0;
            L_216C1B8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_216C1C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_216C1C8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.HasDockedUnits(x21);
            if ((t1 & 1) == 0) goto L_216C464;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_216C1E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_216C1E8:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetDockedUnits(x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_216C494;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>);
                x19 = t2;
                goto L_216C234;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_216C21C:
            if (MEM64(x10 - 0x8) == x1) goto L_216C244;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216C21C;
            }
            L_216C234:
            il2cpp_helper_0xB00148(x19);
            goto L_216C250;
            L_216C244:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216C250:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_216C498;
            }
            x0 = t3;
            x19 = t3;
            x26 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitComponentHolder>));
            L_216C284:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_216C2B4;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216C29C:
            if (MEM64(x10 - 0x8) == x1) goto L_216C2C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216C29C;
            }
            L_216C2B4:
            il2cpp_helper_0xB00148(x19);
            goto L_216C2D0;
            L_216C2C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216C2D0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_216C3F8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_216C310;
            }
            x0 = t4;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216C2F8:
            if (MEM64(x10 - 0x8) == x1) goto L_216C320;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216C2F8;
            }
            L_216C310:
            il2cpp_helper_0xB00148(x19);
            goto L_216C32C;
            L_216C320:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216C32C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_216C480;
            }
            if (MEM64(t5 + 0x188) == 0) {
                x0 = t5;
                goto L_216C484;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_216C488;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = t5;
                x24 = MEM64(MEM64(t5 + 0x188) + 0xA8);
                x25 = MEM64(x21 + 0xA8);
                goto L_216C364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = t5;
            x24 = MEM64(MEM64(t5 + 0x188) + 0xA8);
            x25 = MEM64(x21 + 0xA8);
            L_216C364:
            t6 = UnityEngine.Object.op_Equality(x24, x25);
            if ((t6 & 1) == 0) goto L_216C3E4;
            t7 = Pixelfactor.IP.UI.Screens.PropertyScreen.IsUnitFiltered(x22, MEM64(x23 + 0x188));
            if ((t7 & 1) == 0) goto L_216C3E4;
            if (x20 == 0) {
                x0 = t7;
                goto L_216C48C;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t7;
                x1 = MEM64(x23 + 0x188);
                goto L_216C490;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = MEM64(x23 + 0x188);
                x9 = MEM64(x26);
                goto L_216C3D0;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = MEM64(x23 + 0x188);
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), MEM64(x23 + 0x188));
            goto L_216C3E4;
            L_216C3D0:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            L_216C3E4:
            Pixelfactor.IP.UI.Screens.PropertyScreen.AddDockedShips(x22, MEM64(x23 + 0x188), x20);
            goto L_216C284;
            L_216C3F8:
            x20 = 0;
            L_216C3FC:
            if (x19 == 0) goto L_216C460;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_216C438;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216C420:
            if (MEM64(x10 - 0x8) == x1) goto L_216C448;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216C420;
            }
            L_216C438:
            il2cpp_helper_0xB00148(x19);
            goto L_216C454;
            L_216C448:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216C454:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216C460:
            if (x20 != 0) goto L_216C49C;
            L_216C464:
            return;
            L_216C480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216C484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216C488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216C48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216C490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216C494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216C498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216C49C:
            il2cpp_helper_0xAF5570(x20);
            goto L_216C4D0;
            L_216C4D0:
            if (x1 != 1) {
                x21 = x0;
                goto L_216C4F0;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_216C3FC;
            L_216C4F0:
            if (x19 == 0) {
                x20 = 0;
                goto L_216C558;
            }
            x20 = 0;
            L_216C4F8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_216C530;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216C518:
            if (MEM64(x10 - 0x8) == x1) goto L_216C540;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216C518;
            }
            L_216C530:
            il2cpp_helper_0xB00148(x19);
            goto L_216C54C;
            L_216C540:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216C54C:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216C558:
            if (x20 != 0) goto L_216C564;
            _Unwind_Resume(x21);
            L_216C564:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_216C4F8;
            }
            x21 = x0;
            goto L_216C558;
        }

        // RVA: 0x216BE7C Offset: 0x216BE7C
        private void OrderPropertyNonAlloc(IEnumerable<Unit> units, Unit localUnit, List<Unit> targetList)
        {
            if ((*(0x3B0C07F) & 1) != 0) {
                x1 = units;
                x19 = targetList;
                x2 = localUnit;
                x20 = units;
                x21 = this;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
                x3 = targetList;
                goto L_216BEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Unit, Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<OrderPropertyNonAlloc>b__45_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            *(0x3B0C07F) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            L_216BEF0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_216BF04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_216BF04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_216BF6C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Unit, Unit>));
                goto L_216BF28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<Unit, Unit>));
            L_216BF28:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_216BFB4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c.<OrderPropertyNonAlloc>b__45_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x28), x0);
            x22 = x0;
            L_216BF6C:
            t1 = System.Linq.Enumerable.OrderBy<object, object>(units, x22, this.ListSorter);
            if (targetList == 0) {
                x0 = t1;
                goto L_216BFB4;
            }
            System.Collections.Generic.List<object>.AddRange(targetList, t1); // tail call
            return;
            L_216BFB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216C57C Offset: 0x216C57C
        private bool IsUnitFilteredBySector(Unit unit)
        {
            if ((*(0x3B0C080) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_216C5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C080) = 1;
            L_216C5AC:
            if (this.SectorFilterControl == 0) goto L_216C628;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.SectorFilterControl + 0x18);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_216C5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.SectorFilterControl + 0x18);
            x21 = &slot(typeof(UnityEngine.Object));
            L_216C5D0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216C618;
            if (unit == 0) {
                x0 = t1;
                goto L_216C628;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(unit + 0x20);
                goto L_216C5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(unit + 0x20);
            L_216C5FC:
            t2 = UnityEngine.Object.op_Inequality(x19, x20);
            if ((t2 & 1) == 0) goto L_216C618;
            x0 = 0;
            goto L_216C61C;
            L_216C618:
            x0 = 1;
            L_216C61C:
            return x0;
            L_216C628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216C62C Offset: 0x216C62C
        private bool ShouldShowUnit(Unit unit)
        {
            if ((*(0x3B0C081) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_216C66C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
            *(0x3B0C081) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_216C66C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_216C67C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_216C67C:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_216C710;
            if (unit == 0) {
                x0 = t1;
                goto L_216C720;
            }
            if (MEM8(unit + 0x30) == 0) goto L_216C710;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x20);
                goto L_216C6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(unit + 0x20);
            L_216C6B0:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_216C710;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen) + 0xE0) != 0) {
                x0 = t3;
                x19 = t3;
                x8 = typeof(Pixelfactor.IP.UI.Screens.PropertyScreen);
                goto L_216C6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
            x19 = t3;
            L_216C6F0:
            if ((x19 - 1) > 3) goto L_216C710;
            x0 = ((11 >> ((x19 - 1) & 15)) & 1);
            goto L_216C714;
            L_216C710:
            x0 = 0;
            L_216C714:
            return x0;
            L_216C720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216C724 Offset: 0x216C724
        public static bool ShouldShowUnitType(UnitType unitType)
        {
            if ((unitType - 1) < 2) goto L_216C73C;
            return (unitType == 4 ? 1 : 0);
            L_216C73C:
            return 1;
        }

        // RVA: 0x216BFB8 Offset: 0x216BFB8
        private bool IsUnitFiltered(Unit unit)
        {
            if ((*(0x3B0C082) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_216BFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C082) = 1;
            L_216BFE8:
            if (unit == 0) goto L_216C120;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) {
                x0 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_216C024;
            }
            if (t1 == 2) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_216C050;
            }
            if (t1 != 4) goto L_216C110;
            if (this.ShowCargoToggle != 0) {
                x0 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x8 = this.ShowCargoToggle;
                goto L_216C0A8;
            }
            x0 = t1;
            goto L_216C120;
            L_216C024:
            if (this.ShowShipsToggle == 0) goto L_216C120;
            if (MEM8(this.ShowShipsToggle + 0x118) == 0) goto L_216C110;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_216C0B0;
            }
            if (this.ShowDockedShipsToggle != 0) {
                x0 = t2;
                x8 = this.ShowDockedShipsToggle;
                goto L_216C0A8;
            }
            x0 = t2;
            goto L_216C120;
            L_216C050:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216C060;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216C060:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(unit);
            if ((t3 & 1) == 0) goto L_216C080;
            if (this.ShowTurretsToggle == 0) {
                x0 = t3;
                goto L_216C120;
            }
            if (MEM8(this.ShowTurretsToggle + 0x118) == 0) goto L_216C110;
            L_216C080:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216C090;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216C090:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(unit);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_216C0B0;
            }
            if (this.ShowStationsToggle == 0) {
                x0 = t4;
                goto L_216C120;
            }
            x0 = t4;
            x8 = this.ShowStationsToggle;
            L_216C0A8:
            if (MEM8(x8 + 0x118) == 0) goto L_216C110;
            L_216C0B0:
            if (this.PropertyListSearchFilter == 0) goto L_216C120;
            t5 = System.String.IsNullOrEmpty(MEM64(this.PropertyListSearchFilter + 0x218));
            if ((t5 & 1) != 0) goto L_216C108;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216C0D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216C0D8:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (this.PropertyListSearchFilter == 0) {
                x0 = t6;
                goto L_216C120;
            }
            if (t6 == 0) {
                x0 = t6;
                goto L_216C120;
            }
            t7 = System.String.Contains(t6, MEM64(this.PropertyListSearchFilter + 0x218), 3);
            if ((t7 & 1) == 0) goto L_216C110;
            L_216C108:
            x0 = 1;
            goto L_216C114;
            L_216C110:
            x0 = 0;
            L_216C114:
            return x0;
            L_216C120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216C744 Offset: 0x216C744
        protected override void onDisable()
        {
            if (MEM8(this + 0x3E) == 0) {
                x19 = this;
                goto L_216C770;
            }
            if (MEM32(this + 0x48) == 0) goto L_216C770;
            MEM32(this + 0x48) = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, x1);
            L_216C770:
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216C7A0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.PropertyList) + 0x288))(this.PropertyList, MEM64(MEM64(this.PropertyList) + 0x290), x2, x3, x4, x5, x6, x7);
            if (this.ViewFilterModal == 0) {
                x0 = this.ViewFilterModal;
                goto L_216C7A0;
            }
            Pixelfactor.IP.UI.Controls.ModalWindow.ToggleActive(this.ViewFilterModal, 0); // tail call
            return;
            L_216C7A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216C7A4 Offset: 0x216C7A4
        public void ResetFiltersWhenShown()
        {
            if ((*(0x3B0C083) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_216C818;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.OnPropertyListTextFilterChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<string>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<string>.RemoveListener()));
            *(0x3B0C083) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_216C818:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216C828;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216C828:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_216C848;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_216C848:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_216C85C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_216C85C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_216C9DC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_216C884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_216C884:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_216C8F0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216C8A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216C8A8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_216C8C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_216C8C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_216C8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_216C8D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_216C9DC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            x20 = t2;
            L_216C8F0:
            if (this.SectorFilterControl == 0) {
                x0 = this.SectorFilterControl;
                goto L_216C9DC;
            }
            MEM64(this.SectorFilterControl + 0x18) = x20;
            IL2CPP_WRITE_BARRIER((this.SectorFilterControl + 0x18), x20);
            if (this.PropertyListSearchFilter == 0) goto L_216C9DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<string>));
            if (x0 == 0) goto L_216C9DC;
            UnityEngine.Events.UnityAction<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.OnPropertyListTextFilterChanged()));
            if (MEM64(this.PropertyListSearchFilter + 0x1D8) == 0) goto L_216C9DC;
            UnityEngine.Events.UnityEvent<object>.RemoveListener(MEM64(this.PropertyListSearchFilter + 0x1D8), x0);
            if (this.PropertyListSearchFilter == 0) {
                x0 = this.PropertyListSearchFilter;
                goto L_216C9DC;
            }
            TMPro.TMP_InputField.set_text(this.PropertyListSearchFilter, 0);
            if (this.PropertyListSearchFilter == 0) goto L_216C9DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<string>));
            if (x0 == 0) goto L_216C9DC;
            UnityEngine.Events.UnityAction<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PropertyScreen.OnPropertyListTextFilterChanged()));
            if (MEM64(this.PropertyListSearchFilter + 0x1D8) == 0) goto L_216C9DC;
            UnityEngine.Events.UnityEvent<object>.AddListener(MEM64(this.PropertyListSearchFilter + 0x1D8), x0);
            if (this.PropertyList == 0) {
                x0 = this.PropertyList;
                goto L_216C9DC;
            }
            goto MEM64(MEM64(this.PropertyList) + 0x208); // indirect jump / switch
            L_216C9DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216A224 Offset: 0x216A224
        public Sector get_SectorFilter()
        {
            if (this.SectorFilterControl == 0) {
                x0 = this;
                goto L_216A23C;
            }
            return MEM64(this.SectorFilterControl + 0x18);
            L_216A23C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216C9E0 Offset: 0x216C9E0
        public void set_SectorFilter(Sector value)
        {
            if (this.SectorFilterControl == 0) {
                x0 = this.SectorFilterControl;
                x1 = value;
                goto L_216C9F8;
            }
            MEM64(this.SectorFilterControl + 0x18) = value;
            IL2CPP_WRITE_BARRIER((this.SectorFilterControl + 0x18), value); // tail call
            return;
            L_216C9F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216C9FC Offset: 0x216C9FC
        public void .ctor()
        {
            if ((*(0x3B0C084) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_216CA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0C084) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_216CA3C:
            this.RefreshVisibleItemsInterval = 0x3ff0000000000000;
            this.MaxFilterableSectors = 0x10;
            MEM64((this + 0x148)) = *(0x2B45360);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_216CAA4;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            this.propertyListCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x160), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_216CAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216CAA8 Offset: 0x216CAA8
        private static void .cctor()
        {
            if ((*(0x3B0C085) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
                goto L_216CAD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
            *(0x3B0C085) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
            L_216CAD8:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = 0x3f000000;
            return;
        }

        // RVA: 0x216CAF4 Offset: 0x216CAF4
        private bool <CacheProperty>b__43_0(Unit e)
        {
            t1 = Pixelfactor.IP.UI.Screens.PropertyScreen.ShouldShowUnit(this, e);
            if ((t1 & 1) == 0) goto L_216CB20;
            return Pixelfactor.IP.UI.Screens.PropertyScreen.IsUnitFilteredBySector(this, e); // tail call
            L_216CB20:
            return 0;
        }
    }
}
