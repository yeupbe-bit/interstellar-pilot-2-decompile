// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 245
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScrollList<T_Item> : ScrollListBase
    {
        // ---- Fields ----
        public bool AllowSwitchOff; // 0x0
        public bool ForceRefreshAllItems; // 0x0
        public bool LegacyUpdate; // 0x0
        public int VisibleItemRangeFudge; // 0x0
        public AudioClip ItemClickAudioClip; // 0x0
        private static List<T_Item> itemCache; // 0x0
        private List<T_Item> activeItems; // 0x0
        public bool AutoSelectFirstItem; // 0x0
        public bool ClearOnDisable; // 0x0
        private EngineASX engine; // 0x0
        public Graphic FilterWidget; // 0x0
        public Vector3 FilterWidgetOffsetFromHeader; // 0x0
        public int InitialPoolSize; // 0x0
        private bool isAwake; // 0x0
        private bool isStale; // 0x0
        public IComparer<T_Item> ItemComparer; // 0x0
        public GameObject ItemContainer; // 0x0
        public GameObject ItemPrefab; // 0x0
        private List<ScrollListItem<T_Item>> uiItemPool; // 0x0
        private List<bool> refreshedItems; // 0x0
        public Text NoItemsLabel; // 0x0
        public bool RefreshOnEnable; // 0x0
        public bool ResetScrollPositionOnEnable; // 0x0
        protected ScrollRect scrollRect; // 0x0
        private List<T_Item> selectedItems; // 0x0
        public bool SelectionEnabled; // 0x0
        public bool UsePool; // 0x0
        public ToggleGroup ToggleGroup; // 0x0
        private ScrollList.SelectedItemChangedHandler<T_Item> SelectedItemChanged; // 0x0
        private ScrollList.ItemClickedHandler<T_Item> ItemClicked; // 0x0
        private ScrollList.ToggleValueOnHandler<T_Item> ToggleValueOn; // 0x0
        private bool suppressToggleValueChanged; // 0x0
        private ToggleGroupButtonSoundsController toggleGroupButtonSoundsController; // 0x0

        // ---- Methods ----

        public void add_SelectedItemChanged(ScrollList.SelectedItemChangedHandler<T_Item> value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.add_SelectedItemChanged
        // RVA: 0x18904B0 Offset: 0x18904B0
        public void add_SelectedItemChanged(ScrollList.SelectedItemChangedHandler<T_Item> value)
        {
            x19 = x2;
            x20 = (this + 0xD0);
            x21 = value;
            x22 = MEM64(this + 0xD0);
            L_18904D0:
            t1 = System.Delegate.Combine(x22, value);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x23 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
                x24 = t1;
                goto L_1890504;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
            x23 = x0;
            x24 = t1;
            L_1890504:
            if (x24 == 0) goto L_1890520;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 != 0) {
                x1 = x0;
                goto L_1890524;
            }
            goto L_1890550;
            L_1890520:
            x1 = 0;
            L_1890524:
            il2cpp_helper_0xAC2B68(x20);
            if (x22 != x0) {
                x22 = x0;
                goto L_18904D0;
            }
            return;
            L_1890550:
            il2cpp_helper_0xB0EE7C(x24);
        }

        public void remove_SelectedItemChanged(ScrollList.SelectedItemChangedHandler<T_Item> value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.remove_SelectedItemChanged
        // RVA: 0x189055C Offset: 0x189055C
        public void remove_SelectedItemChanged(ScrollList.SelectedItemChangedHandler<T_Item> value)
        {
            x19 = x2;
            x20 = (this + 0xD0);
            x21 = value;
            x22 = MEM64(this + 0xD0);
            L_189057C:
            t1 = System.Delegate.Remove(x22, value);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x23 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
                x24 = t1;
                goto L_18905B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
            x23 = x0;
            x24 = t1;
            L_18905B0:
            if (x24 == 0) goto L_18905CC;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 != 0) {
                x1 = x0;
                goto L_18905D0;
            }
            goto L_18905FC;
            L_18905CC:
            x1 = 0;
            L_18905D0:
            il2cpp_helper_0xAC2B68(x20);
            if (x22 != x0) {
                x22 = x0;
                goto L_189057C;
            }
            return;
            L_18905FC:
            il2cpp_helper_0xB0EE7C(x24);
        }

        public void add_ItemClicked(ScrollList.ItemClickedHandler<T_Item> value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.add_ItemClicked
        // RVA: 0x1890608 Offset: 0x1890608
        public void add_ItemClicked(ScrollList.ItemClickedHandler<T_Item> value)
        {
            x19 = x2;
            x20 = (this + 0xD8);
            x21 = value;
            x22 = MEM64(this + 0xD8);
            L_1890628:
            t1 = System.Delegate.Combine(x22, value);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
                x23 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18);
                x24 = t1;
                goto L_189065C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18));
            x23 = x0;
            x24 = t1;
            L_189065C:
            if (x24 == 0) goto L_1890678;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 != 0) {
                x1 = x0;
                goto L_189067C;
            }
            goto L_18906A8;
            L_1890678:
            x1 = 0;
            L_189067C:
            il2cpp_helper_0xAC2B68(x20);
            if (x22 != x0) {
                x22 = x0;
                goto L_1890628;
            }
            return;
            L_18906A8:
            il2cpp_helper_0xB0EE7C(x24);
        }

        public void remove_ItemClicked(ScrollList.ItemClickedHandler<T_Item> value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.remove_ItemClicked
        // RVA: 0x18906B4 Offset: 0x18906B4
        public void remove_ItemClicked(ScrollList.ItemClickedHandler<T_Item> value)
        {
            x19 = x2;
            x20 = (this + 0xD8);
            x21 = value;
            x22 = MEM64(this + 0xD8);
            L_18906D4:
            t1 = System.Delegate.Remove(x22, value);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
                x23 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18);
                x24 = t1;
                goto L_1890708;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18));
            x23 = x0;
            x24 = t1;
            L_1890708:
            if (x24 == 0) goto L_1890724;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 != 0) {
                x1 = x0;
                goto L_1890728;
            }
            goto L_1890754;
            L_1890724:
            x1 = 0;
            L_1890728:
            il2cpp_helper_0xAC2B68(x20);
            if (x22 != x0) {
                x22 = x0;
                goto L_18906D4;
            }
            return;
            L_1890754:
            il2cpp_helper_0xB0EE7C(x24);
        }

        public void add_ToggleValueOn(ScrollList.ToggleValueOnHandler<T_Item> value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.add_ToggleValueOn
        // RVA: 0x1890760 Offset: 0x1890760
        public void add_ToggleValueOn(ScrollList.ToggleValueOnHandler<T_Item> value)
        {
            x19 = x2;
            x20 = (this + 0xE0);
            x21 = value;
            x22 = MEM64(this + 0xE0);
            L_1890780:
            t1 = System.Delegate.Combine(x22, value);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x28) + 0x132) & 1) != 0) {
                x23 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x28);
                x24 = t1;
                goto L_18907B4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x28));
            x23 = x0;
            x24 = t1;
            L_18907B4:
            if (x24 == 0) goto L_18907D0;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 != 0) {
                x1 = x0;
                goto L_18907D4;
            }
            goto L_1890800;
            L_18907D0:
            x1 = 0;
            L_18907D4:
            il2cpp_helper_0xAC2B68(x20);
            if (x22 != x0) {
                x22 = x0;
                goto L_1890780;
            }
            return;
            L_1890800:
            il2cpp_helper_0xB0EE7C(x24);
        }

        public void remove_ToggleValueOn(ScrollList.ToggleValueOnHandler<T_Item> value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.remove_ToggleValueOn
        // RVA: 0x189080C Offset: 0x189080C
        public void remove_ToggleValueOn(ScrollList.ToggleValueOnHandler<T_Item> value)
        {
            x19 = x2;
            x20 = (this + 0xE0);
            x21 = value;
            x22 = MEM64(this + 0xE0);
            L_189082C:
            t1 = System.Delegate.Remove(x22, value);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x28) + 0x132) & 1) != 0) {
                x23 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x28);
                x24 = t1;
                goto L_1890860;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x28));
            x23 = x0;
            x24 = t1;
            L_1890860:
            if (x24 == 0) goto L_189087C;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 != 0) {
                x1 = x0;
                goto L_1890880;
            }
            goto L_18908AC;
            L_189087C:
            x1 = 0;
            L_1890880:
            il2cpp_helper_0xAC2B68(x20);
            if (x22 != x0) {
                x22 = x0;
                goto L_189082C;
            }
            return;
            L_18908AC:
            il2cpp_helper_0xB0EE7C(x24);
        }

        public List<T_Item> get_ActiveItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_ActiveItems
        // RVA: 0x18908B8 Offset: 0x18908B8
        public List<T_Item> get_ActiveItems()
        {
            return MEM64(this + 0x40);
        }

        public EngineASX get_Engine() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_Engine
        // RVA: 0x18908C0 Offset: 0x18908C0
        public EngineASX get_Engine()
        {
            return MEM64(this + 0x50);
        }

        public int get_SelectedIndex() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_SelectedIndex
        // RVA: 0x18908C8 Offset: 0x18908C8
        public int get_SelectedIndex()
        {
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (MEM64(this + 0x40) == 0) {
                x0 = t1;
                goto L_189090C;
            }
            return System.Collections.Generic.List<object>.IndexOf(MEM64(this + 0x40), t1); // tail call
            L_189090C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public T_Item get_SingleSelectedItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_SingleSelectedItem
        // RVA: 0x1890910 Offset: 0x1890910
        public T_Item get_SingleSelectedItem()
        {
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_189094C;
            }
            if (MEM32(MEM64(this + 0xB8) + 0x18) != 1) goto L_1890940;
            return System.Collections.Generic.List<object>.get_Item(MEM64(this + 0xB8), 0); // tail call
            L_1890940:
            return 0;
            L_189094C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public T_Item get_FirstSelectedItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_FirstSelectedItem
        // RVA: 0x1890950 Offset: 0x1890950
        public T_Item get_FirstSelectedItem()
        {
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_189098C;
            }
            if (MEM32(MEM64(this + 0xB8) + 0x18) < 1) goto L_1890980;
            return System.Collections.Generic.List<object>.get_Item(MEM64(this + 0xB8), 0); // tail call
            L_1890980:
            return 0;
            L_189098C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void set_FirstSelectedItem(T_Item value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.set_FirstSelectedItem
        // RVA: 0x1890990 Offset: 0x1890990
        public void set_FirstSelectedItem(T_Item value)
        {
            if ((*(0x3B07AEA) & 1) != 0) {
                x19 = this;
                x20 = x2;
                x21 = value;
                goto L_18909E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Attempting to select item that is not in the list" /* string literal */);
            *(0x3B07AEA) = 1;
            x20 = x2;
            L_18909E0:
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            t2 = System.Object.Equals(t1, value);
            if ((t2 & 1) != 0) goto L_1890BB0;
            if (value == 0) goto L_1890A84;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_1890BC0;
            }
            t3 = System.Collections.Generic.List<object>.Contains(MEM64(this + 0x40), value);
            if ((t3 & 1) != 0) goto L_1890A84;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1890A40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1890A40:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) {
                x21 = 0;
                goto L_1890A84;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Attempting to select item that is not in the list" /* string literal */);
                goto L_1890A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Attempting to select item that is not in the list" /* string literal */);
            L_1890A70:
            UnityEngine.Debug.LogError(MEM64(x21), this);
            x21 = 0;
            L_1890A84:
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (MEM64(this + 0xB8) == 0) {
                x0 = t5;
                goto L_1890BC0;
            }
            MEM32(MEM64(this + 0xB8) + 0x18) = 0;
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            if (MEM32(MEM64(this + 0xB8) + 0x18) < 1) {
                x2 = MEM32(MEM64(this + 0xB8) + 0x18);
                x22 = t5;
                goto L_1890AC8;
            }
            System.Array.Clear(MEM64(MEM64(this + 0xB8) + 0x10), 0, MEM32(MEM64(this + 0xB8) + 0x18));
            x22 = t5;
            L_1890AC8:
            if (x21 == 0) goto L_1890B38;
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_1890BC0;
            }
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0xB8) + 0x10) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_1890BC0;
            }
            if (MEM64(MEM64(this + 0xB8) + 0x18) >= MEM32(MEM64(MEM64(this + 0xB8) + 0x10) + 0x18)) {
                x0 = MEM64(this + 0xB8);
                x9 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78);
                goto L_1890B24;
            }
            MEM32(MEM64(this + 0xB8) + 0x18) = (MEM64(MEM64(this + 0xB8) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0xB8) + 0x10) + MEM64(MEM64(this + 0xB8) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0xB8) + 0x10) + MEM64(MEM64(this + 0xB8) + 0x18)) + 0x20), x21);
            goto L_1890B38;
            L_1890B24:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1890B38:
            Pixelfactor.IP.UI.ScrollList<object>.ActivateSelectedButtons(this);
            t6 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1B8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseSelectedItemsChanged(this);
            if (MEM64(this + 0xD0) == 0) goto L_1890BB0;
            t7 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            goto MEM64(MEM64(this + 0xD0) + 0x18); // indirect jump / switch
            L_1890BB0:
            return;
            L_1890BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public List<T_Item> get_SelectedItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_SelectedItems
        // RVA: 0x1890BC4 Offset: 0x1890BC4
        public List<T_Item> get_SelectedItems()
        {
            return MEM64(this + 0xB8);
        }

        public List<ScrollListItem<T_Item>> get_UIItemPool() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_UIItemPool
        // RVA: 0x1890BCC Offset: 0x1890BCC
        public List<ScrollListItem<T_Item>> get_UIItemPool()
        {
            return MEM64(this + 0x90);
        }

        public ScrollListItem<T_Item> get_SelectedUIItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_SelectedUIItem
        // RVA: 0x1890BD4 Offset: 0x1890BD4
        public ScrollListItem<T_Item> get_SelectedUIItem()
        {
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SelectedIndex(this);
            if (((t1 >> 31) & 1) != 0) goto L_1890C34;
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SelectedIndex(this);
            if (MEM64(this + 0x90) == 0) {
                x0 = t2;
                goto L_1890C44;
            }
            return System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), t2); // tail call
            L_1890C34:
            return 0;
            L_1890C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public ScrollListItem<T_Item> TryGetPooledListItem(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.TryGetPooledListItem
        // RVA: 0x1890C48 Offset: 0x1890C48
        public ScrollListItem<T_Item> TryGetPooledListItem(T_Item item)
        {
            if ((*(0x3B07AEB) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = this;
                x20 = item;
                x21 = x2;
                goto L_1890C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<bool>.Add()));
            *(0x3B07AEB) = 1;
            x21 = x2;
            L_1890C80:
            if (MEM8(this + 0xC1) == 0) goto L_1890CC4;
            if (MEM64(this + 0x40) == 0) goto L_1890DC0;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1890DC0;
            }
            if (MEM32(MEM64(this + 0x40) + 0x18) >= MEM32(MEM64(this + 0x90) + 0x18)) {
                x8 = MEM64(MEM64(x21 + 0x20) + 0xC0);
                goto L_1890CCC;
            }
            return System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), MEM32(MEM64(this + 0x40) + 0x18)); // tail call
            L_1890CC4:
            x8 = MEM64(MEM64(x21 + 0x20) + 0xC0);
            L_1890CCC:
            t1 = Pixelfactor.IP.UI.ScrollList<object>.CreateItem(this, item);
            if (MEM64(this + 0x90) == 0) {
                x0 = t1;
                goto L_1890DC0;
            }
            MEM32(MEM64(this + 0x90) + 0x1C) = (MEM32(MEM64(this + 0x90) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x90) + 0x10) == 0) {
                x0 = t1;
                goto L_1890DC0;
            }
            if (MEM64(MEM64(this + 0x90) + 0x18) >= MEM32(MEM64(MEM64(this + 0x90) + 0x10) + 0x18)) {
                x10 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xC8);
                x20 = t1;
                x8 = MEM64(this + 0x90);
                goto L_1890D34;
            }
            MEM32(MEM64(this + 0x90) + 0x18) = (MEM64(MEM64(this + 0x90) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0x90) + 0x10) + MEM64(MEM64(this + 0x90) + 0x18)) + 0x20) = t1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0x90) + 0x10) + MEM64(MEM64(this + 0x90) + 0x18)) + 0x20), t1);
            x20 = t1;
            goto L_1890D4C;
            L_1890D34:
            System.Collections.Generic.List<object>.AddWithResize(x8, x20);
            L_1890D4C:
            if (MEM64(this + 0x98) == 0) {
                x0 = MEM64(this + 0x98);
                goto L_1890DC0;
            }
            MEM32(MEM64(this + 0x98) + 0x1C) = (MEM32(MEM64(this + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x98) + 0x10) == 0) {
                x0 = MEM64(this + 0x98);
                goto L_1890DC0;
            }
            if (MEM64(MEM64(this + 0x98) + 0x18) >= MEM32(MEM64(MEM64(this + 0x98) + 0x10) + 0x18)) {
                x0 = MEM64(this + 0x98);
                x9 = methodof(System.Collections.Generic.List<bool>.Add());
                goto L_1890D98;
            }
            MEM32(MEM64(this + 0x98) + 0x18) = (MEM64(MEM64(this + 0x98) + 0x18) + 1);
            MEM8((MEM64(MEM64(this + 0x98) + 0x10) + MEM64(MEM64(this + 0x98) + 0x18)) + 0x20) = 0;
            goto L_1890DAC;
            L_1890D98:
            System.Collections.Generic.List<bool>.AddWithResize(x0, 0);
            L_1890DAC:
            return x20;
            L_1890DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void MarkAllItemsAsNeedRefresh() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.MarkAllItemsAsNeedRefresh
        // RVA: 0x1890DC4 Offset: 0x1890DC4
        public void MarkAllItemsAsNeedRefresh()
        {
            if ((*(0x3B07AEC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1890DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<bool>.set_Item()));
            *(0x3B07AEC) = 1;
            L_1890DF0:
            if (MEM64(this + 0x40) == 0) goto L_1890E34;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<bool>.set_Item()));
            x8 = MEM64(this + 0x40);
            L_1890E04:
            if (x20 >= MEM32(x8 + 0x18)) goto L_1890E38;
            if (MEM64(this + 0x98) == 0) {
                x0 = MEM64(this + 0x98);
                goto L_1890E34;
            }
            System.Collections.Generic.List<bool>.set_Item(MEM64(this + 0x98), x20, 0);
            if (MEM64(this + 0x40) != 0) {
                x20 = (x20 + 1);
                x8 = MEM64(this + 0x40);
                goto L_1890E04;
            }
            L_1890E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1890E38:
            return;
        }

        public void Update() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.Update
        // RVA: 0x1890E44 Offset: 0x1890E44
        public void Update()
        {
            if (MEM8(this + 0x2C) == 0) goto L_1890E5C;
            Pixelfactor.IP.UI.ScrollList<object>.Tick(this); // tail call
            return;
            L_1890E5C:
            return;
        }

        public void Tick() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.Tick
        // RVA: 0x1890E60 Offset: 0x1890E60
        public void Tick()
        {
            if (MEM8(this + 0x71) != 0) {
                x19 = this;
                x20 = x1;
                goto L_1890E98;
            }
            t1 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x238))(this, MEM64(this.toggleGroupButtonSoundsController + 0x240), x2, x3, x4, x5, x6, x7);
            MEM8(this + 0x71) = (t1 & 1);
            if ((t1 & 1) == 0) goto L_1890EB0;
            x20 = x1;
            L_1890E98:
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this);
            MEM8(this + 0x71) = 0;
            L_1890EB0:
            goto MEM64(this.toggleGroupButtonSoundsController + 0x248); // indirect jump / switch
        }

        public void TickItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.TickItems
        // RVA: 0x1890ECC Offset: 0x1890ECC
        public void TickItems()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                goto L_1890F2C;
            }
            x19 = this;
            x20 = x1;
            x21 = 0;
            x8 = MEM64(this + 0x40);
            L_1890EE8:
            if (x21 >= MEM32(x8 + 0x18)) goto L_1890F30;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1890F2C;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1890F2C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1E8))(t1, MEM64(MEM64(t1) + 0x1F0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x40) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(this + 0x40);
                goto L_1890EE8;
            }
            x0 = t2;
            L_1890F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1890F30:
            return;
        }

        public void ClearActiveItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ClearActiveItems
        // RVA: 0x1890F3C Offset: 0x1890F3C
        public void ClearActiveItems()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xF8) + 0x132) & 1) != 0) {
                x19 = this;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xF8);
                goto L_1890F64;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xF8));
            x8 = x0;
            L_1890F64:
            il2cpp_helper_0xB0E9F0(x8);
            goto MEM64(this.toggleGroupButtonSoundsController + 0x1E8); // indirect jump / switch
        }

        public void Add(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.Add
        // RVA: 0x1890F88 Offset: 0x1890F88
        public void Add(T_Item item)
        {
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(this + 0x40));
            if (t1 == 0) {
                x0 = t1;
                goto L_1891044;
            }
            MEM32(t1 + 0x1C) = (MEM32(t1 + 0x1C) + 1);
            if (MEM64(t1 + 0x10) == 0) {
                x0 = t1;
                goto L_1891044;
            }
            if (MEM64(t1 + 0x18) >= MEM32(MEM64(t1 + 0x10) + 0x18)) {
                x19 = this;
                x20 = t1;
                x21 = item;
                x9 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x78);
                goto L_189100C;
            }
            MEM32(t1 + 0x18) = (MEM64(t1 + 0x18) + 1);
            MEM64((MEM64(t1 + 0x10) + MEM64(t1 + 0x18)) + 0x20) = item;
            IL2CPP_WRITE_BARRIER(((MEM64(t1 + 0x10) + MEM64(t1 + 0x18)) + 0x20), item);
            x20 = t1;
            goto L_1891024;
            L_189100C:
            System.Collections.Generic.List<object>.AddWithResize(x20, item);
            L_1891024:
            goto MEM64(this.toggleGroupButtonSoundsController + 0x1E8); // indirect jump / switch
            L_1891044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void AddRange(IEnumerable<T_Item> items) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.AddRange
        // RVA: 0x1891048 Offset: 0x1891048
        public void AddRange(IEnumerable<T_Item> items)
        {
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(this + 0x40));
            if (t1 == 0) {
                x0 = t1;
                goto L_18910B4;
            }
            System.Collections.Generic.List<object>.AddRange(t1, items);
            goto MEM64(this.toggleGroupButtonSoundsController + 0x1E8); // indirect jump / switch
            L_18910B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void Remove(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.Remove
        // RVA: 0x18910B8 Offset: 0x18910B8
        public void Remove(T_Item item)
        {
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(this + 0x40));
            if (t1 == 0) {
                x0 = t1;
                goto L_1891124;
            }
            System.Collections.Generic.List<object>.Remove(t1, item);
            goto MEM64(this.toggleGroupButtonSoundsController + 0x1E8); // indirect jump / switch
            L_1891124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void RemoveAt(int index) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.RemoveAt
        // RVA: 0x1891128 Offset: 0x1891128
        public void RemoveAt(int index)
        {
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(this + 0x40));
            if (t1 == 0) {
                x0 = t1;
                goto L_1891194;
            }
            System.Collections.Generic.List<object>.RemoveAt(t1, index);
            goto MEM64(this.toggleGroupButtonSoundsController + 0x1E8); // indirect jump / switch
            L_1891194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public virtual void SetItems(IEnumerable<T_Item> items) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.SetItems
        // RVA: 0x1891198 Offset: 0x1891198
        public virtual void SetItems(IEnumerable<T_Item> items)
        {
            if ((*(0x3B07AED) & 1) != 0) {
                x19 = x2;
                x20 = this;
                x22 = items;
                goto L_18911F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Not possible to refresh only visible items as this gameObject is not currently active" /* string literal */);
            *(0x3B07AED) = 1;
            x19 = x2;
            L_18911F0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if ((MEM8(MEM64(MEM64(MEM64((x19 + 0x20)) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x19 = (x19 + 0x20);
                x21 = t1;
                x8 = MEM64(MEM64(MEM64((x19 + 0x20)) + 0xC0) + 0x130);
                goto L_1891230;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64((x19 + 0x20)) + 0xC0) + 0x130));
            x19 = (x19 + 0x20);
            x21 = t1;
            x8 = x0;
            L_1891230:
            if (MEM32(x8 + 0xE0) != 0) goto L_1891240;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            L_1891240:
            if ((MEM8(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130);
                goto L_1891258;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130));
            L_1891258:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_18917A8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1891288;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1891288:
            if (items == 0) goto L_18912E8;
            if ((MEM8(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130);
                goto L_18912A4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130));
            L_18912A4:
            if (MEM32(x0 + 0xE0) != 0) goto L_18912B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_18912B0:
            if ((MEM8(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130);
                goto L_18912C8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130));
            L_18912C8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_18917A8;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(MEM64(x0 + 0xB8)), items);
            L_18912E8:
            if (MEM64(this + 0x78) == 0) goto L_189134C;
            if ((MEM8(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130);
                goto L_1891308;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130));
            L_1891308:
            if (MEM32(x0 + 0xE0) != 0) goto L_1891314;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1891314:
            if ((MEM8(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130);
                goto L_189132C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130));
            L_189132C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_18917A8;
            }
            System.Collections.Generic.List<object>.Sort(MEM64(MEM64(x0 + 0xB8)), MEM64(this + 0x78));
            L_189134C:
            if (MEM64(this + 0x40) == 0) goto L_18917A8;
            MEM32(MEM64(this + 0x40) + 0x18) = 0;
            MEM32(MEM64(this + 0x40) + 0x1C) = (MEM32(MEM64(this + 0x40) + 0x1C) + 1);
            if (MEM32(MEM64(this + 0x40) + 0x18) < 1) {
                x23 = MEM32(MEM64(this + 0x40) + 0x18);
                goto L_189137C;
            }
            System.Array.Clear(MEM64(MEM64(this + 0x40) + 0x10), 0, MEM32(MEM64(this + 0x40) + 0x18));
            x23 = MEM32(MEM64(this + 0x40) + 0x18);
            L_189137C:
            if (MEM8(this + 0xC0) == 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_18913A8;
            }
            t2 = System.Linq.Enumerable.ToList<object>(MEM64(this + 0xB8));
            x22 = t2;
            x24 = &slot(typeof(UnityEngine.Object));
            goto L_18913AC;
            L_18913A8:
            x22 = 0;
            L_18913AC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x24 = MEM64(this + 0x80);
                goto L_18913C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x24 = MEM64(this + 0x80);
            L_18913C0:
            t3 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1891514;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130);
                goto L_18913EC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130));
            L_18913EC:
            if (MEM32(x0 + 0xE0) != 0) goto L_18913F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_18913F8:
            if ((MEM8(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130);
                goto L_1891410;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19) + 0xC0) + 0x130));
            L_1891410:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_18917A8;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8)));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1891440:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_18914E4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.GetListItemForObject(this, x24);
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_18917AC;
            }
            MEM32(MEM64(this + 0x40) + 0x1C) = (MEM32(MEM64(this + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x40) + 0x10) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_18917B0;
            }
            if (MEM64(MEM64(this + 0x40) + 0x18) >= MEM32(MEM64(MEM64(this + 0x40) + 0x10) + 0x18)) {
                x0 = MEM64(this + 0x40);
                x9 = MEM64(MEM64(MEM64(x19) + 0xC0) + 0x78);
                goto L_18914CC;
            }
            MEM32(MEM64(this + 0x40) + 0x18) = (MEM64(MEM64(this + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0x40) + 0x10) + MEM64(MEM64(this + 0x40) + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0x40) + 0x10) + MEM64(MEM64(this + 0x40) + 0x18)) + 0x20), x24);
            goto L_1891440;
            L_18914CC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            goto L_1891440;
            L_18914E4:
            x24 = 0;
            L_18914E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_18917B4;
            Pixelfactor.IP.UI.ScrollList<object>.MarkAllItemsAsNeedRefresh(this);
            L_1891514:
            if (MEM64(this + 0x40) == 0) goto L_18917A8;
            if (x23 == MEM32(MEM64(this + 0x40) + 0x18)) goto L_189153C;
            Pixelfactor.IP.UI.ScrollList<object>.DeactivateUnusedPoolItems(this);
            L_189153C:
            if (MEM8(this + 0xC0) == 0) goto L_1891654;
            if (x22 == 0) goto L_18917A8;
            if (MEM32(x22 + 0x18) < 1) {
                x8 = MEM32(x22 + 0x18);
                goto L_18915C0;
            }
            x23 = 0;
            L_1891558:
            t6 = System.Collections.Generic.List<object>.get_Item(x22, x23);
            if (MEM64(this + 0x40) == 0) {
                x0 = t6;
                x24 = MEM64(this + 0x40);
                goto L_18917A8;
            }
            t7 = System.Collections.Generic.List<object>.Contains(MEM64(this + 0x40), t6);
            if ((t7 & 1) == 0) {
                x24 = MEM64(this + 0x40);
                goto L_18915B0;
            }
            System.Collections.Generic.List<object>.RemoveAt(x22, x23);
            x23 = (x23 - 1);
            x24 = MEM64(this + 0x40);
            L_18915B0:
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x23 = (x23 + 1);
                goto L_1891558;
            }
            x23 = (x23 + 1);
            x8 = MEM32(x22 + 0x18);
            L_18915C0:
            if (x8 < 1) {
                x9 = MEM64(MEM64(x19) + 0xC0);
                goto L_1891628;
            }
            x9 = MEM64(MEM64(x19) + 0xC0);
            L_18915D0:
            t8 = System.Collections.Generic.List<object>.get_Item(x22, 0);
            Pixelfactor.IP.UI.ScrollList<object>.SetItemSelected(this, t8, 0);
            System.Collections.Generic.List<object>.RemoveAt(x22, 0);
            if (MEM32(x22 + 0x18) > 0) {
                x9 = MEM64(MEM64(x19) + 0xC0);
                goto L_18915D0;
            }
            x9 = MEM64(MEM64(x19) + 0xC0);
            L_1891628:
            t9 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (t9 != 0) goto L_1891654;
            if (MEM8(this + 0x48) == 0) goto L_1891654;
            Pixelfactor.IP.UI.ScrollList<object>.TrySelectFirstItem(this);
            L_1891654:
            Pixelfactor.IP.UI.ScrollList<object>.ActivateSelectedButtons(this);
            Pixelfactor.IP.UI.ScrollList<object>.RefreshNoItemsLabel(this);
            if (x21 == 0) goto L_18916B8;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_18917A8;
            }
            t10 = System.Collections.Generic.List<object>.IndexOf(MEM64(this + 0x40), x21);
            if (t10 != 1) goto L_18916BC;
            t11 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1F8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x200), x2, x3, x4, x5, x6, x7);
            goto L_18916BC;
            L_18916B8:
            if (this == 0) goto L_18917A8;
            L_18916BC:
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseItemsChanged(this);
            if (MEM8(this + 0x2B) != 0) goto L_189177C;
            t12 = UnityEngine.Component.get_gameObject(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_18917A8;
            }
            t13 = UnityEngine.GameObject.get_activeInHierarchy(t12);
            if ((t13 & 1) == 0) goto L_189174C;
            if (*(0x3B067FC) != 0) {
                x21 = 0x3b06000;
                goto L_189170C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = 0x3b06000;
            L_189170C:
            t14 = Pixelfactor.IP.UI.ScrollList<object>.StartVisibleItemRefreshCoroutine(this);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t14;
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_18917A8;
            }
            UnityEngine.MonoBehaviour.StartCoroutine(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t14);
            goto L_1891790;
            L_189174C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Not possible to refresh only visible items as this gameObject is not currently active" /* string literal */);
                goto L_189176C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Not possible to refresh only visible items as this gameObject is not currently active" /* string literal */);
            L_189176C:
            UnityEngine.Debug.LogWarning(MEM64(x21), this);
            L_189177C:
            Pixelfactor.IP.UI.ScrollList<object>.RefreshAllItems(this);
            L_1891790:
            return;
            L_18917A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18917AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18917B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18917B4:
            il2cpp_helper_0xAF5570(x24);
            goto L_18917C8;
            L_18917C8:
            if (x1 != 1) {
                x25 = x0;
                goto L_18917E8;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            x0 = t16;
            x24 = MEM64(t15);
            goto L_18914E8;
            L_18917E8:
            x24 = 0;
            goto L_18917F4;
            L_18917F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_1891814;
            _Unwind_Resume(x25);
            L_1891814:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        private IEnumerator StartVisibleItemRefreshCoroutine() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.StartVisibleItemRefreshCoroutine
        // RVA: 0x1891820 Offset: 0x1891820
        private IEnumerator StartVisibleItemRefreshCoroutine()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x1C0) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x1C0);
                goto L_1891850;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x1C0));
            x20 = x1;
            x8 = x0;
            L_1891850:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_1891894;
            Pixelfactor.IP.UI.ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>.ctor(x0, 0);
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            return x0;
            L_1891894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        protected virtual void OnLostActiveItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.OnLostActiveItem
        // RVA: 0x1891898 Offset: 0x1891898
        protected virtual void OnLostActiveItem()
        {
            goto MEM64(this.toggleGroupButtonSoundsController + 0x208); // indirect jump / switch
        }

        public virtual void ResetScrollPosition() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ResetScrollPosition
        // RVA: 0x18918A8 Offset: 0x18918A8
        public virtual void ResetScrollPosition()
        {
            if ((*(0x3B07AEE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_18918DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AEE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_18918DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0xB0);
                goto L_18918F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0xB0);
            L_18918F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1891950;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t1;
                goto L_189195C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0xB0) + 0x48);
                goto L_1891920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this + 0xB0) + 0x48);
            L_1891920:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1891950;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t2;
                goto L_189195C;
            }
            Pixelfactor.IP.UI.Extensions.UnityUIExtensions.ResetScrollValue(MEM64(MEM64(this + 0xB0) + 0x48)); // tail call
            return;
            L_1891950:
            return;
            L_189195C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void Refresh() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.Refresh
        // RVA: 0x1891960 Offset: 0x1891960
        public void Refresh()
        {
            if (MEM8(this + 0x70) != 0) {
                x19 = this;
                x20 = x1;
                goto L_189198C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Awake(this);
            x20 = x1;
            L_189198C:
            t1 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x268))(this, MEM64(this.toggleGroupButtonSoundsController + 0x270), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScrollList<object>.RefreshNoItemsLabel(this);
            Pixelfactor.IP.UI.ScrollList<object>.ActivateSelectedButtons(this); // tail call
            return;
        }

        public T_Item SwitchItem(T_Item curItem, int movement) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.SwitchItem
        // RVA: 0x18919D0 Offset: 0x18919D0
        public T_Item SwitchItem(T_Item curItem, int movement)
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                x1 = curItem;
                x2 = movement;
                goto L_1891A5C;
            }
            t1 = System.Collections.Generic.List<object>.IndexOf(MEM64(this + 0x40), curItem);
            if (MEM64(this + 0x40) == 0) {
                x0 = t1;
                goto L_1891A5C;
            }
            t2 = Pixelfactor.Maths.WrapValue((t1 + movement), 0, MEM32(MEM64(this + 0x40) + 0x18));
            if (((t2 >> 31) & 1) != 0) goto L_1891A4C;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                x1 = t2;
                goto L_1891A5C;
            }
            if (t2 >= MEM32(MEM64(this + 0x40) + 0x18)) goto L_1891A4C;
            return System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x40), t2); // tail call
            L_1891A4C:
            return 0;
            L_1891A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void NotifyItemButtonClick(ScrollListItem<T_Item> item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.NotifyItemButtonClick
        // RVA: 0x1891A60 Offset: 0x1891A60
        public void NotifyItemButtonClick(ScrollListItem<T_Item> item)
        {
            Pixelfactor.IP.UI.ScrollList<object>.TryPlayClickAudioClip(this);
            if (MEM64(this + 0xD8) == 0) goto L_1891A9C;
            goto MEM64(MEM64(this + 0xD8) + 0x18); // indirect jump / switch
            L_1891A9C:
            return;
        }

        private void TryPlayClickAudioClip() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.TryPlayClickAudioClip
        // RVA: 0x1891AA8 Offset: 0x1891AA8
        private void TryPlayClickAudioClip()
        {
            if ((*(0x3B07AEF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1891AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AEF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1891AE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_1891AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x38);
            L_1891AFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1891B88;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1891B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1891B28:
            if (*(0x3B07B16) != 0) goto L_1891B48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1891B48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1891B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1891B5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1891B94;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340) == 0) goto L_1891B88;
            return Pixelfactor.IP.AudioHelper.PlaySound(MEM64(this + 0x38), 0); // tail call
            L_1891B88:
            return;
            L_1891B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void NotifyToggleValueChanged(ScrollListItem<T_Item> item, bool isOn) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.NotifyToggleValueChanged
        // RVA: 0x1891B98 Offset: 0x1891B98
        public void NotifyToggleValueChanged(ScrollListItem<T_Item> item, bool isOn)
        {
            if ((*(0x3B07AF0) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = this;
                x2 = isOn;
                x20 = item;
                x21 = isOn;
                x22 = x3;
                goto L_1891BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AF0) = 1;
            x22 = x3;
            L_1891BD8:
            if (MEM8(this + 0xE8) != 0) goto L_1891DE8;
            if (MEM8(this + 0xC0) == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1891C20;
            }
            if (MEM8(this + 0x29) == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1891CC4;
            }
            L_1891BF8:
            if (item == 0) goto L_1891E54;
            Pixelfactor.IP.UI.ScrollList<object>.SetItemSelected(this, MEM64(item + 0x18), (isOn & 1));
            if ((isOn & 1) != 0) goto L_1891C8C;
            goto L_1891DE8;
            L_1891C20:
            if (item == 0) goto L_1891E54;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(item + 0x28);
                goto L_1891C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(item + 0x28);
            L_1891C38:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1891C88;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this + 0xC8);
                goto L_1891C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this + 0xC8);
            L_1891C60:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) == 0) goto L_1891C88;
            if (MEM64(item + 0x28) == 0) {
                x0 = MEM64(item + 0x28);
                goto L_1891E54;
            }
            UnityEngine.UI.Toggle.set_isOn(MEM64(item + 0x28), 0);
            L_1891C88:
            if ((isOn & 1) == 0) goto L_1891DE8;
            L_1891C8C:
            Pixelfactor.IP.UI.ScrollList<object>.TryPlayClickAudioClip(this);
            if (MEM64(this + 0xE0) == 0) goto L_1891DE8;
            goto MEM64(MEM64(this + 0xE0) + 0x18); // indirect jump / switch
            L_1891CC4:
            if (MEM8(this + 0x28) == 0) goto L_1891D2C;
            if (*(0x3B067FC) != 0) goto L_1891CEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1891CEC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1891E54;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x18) == 0) goto L_1891E54;
            if (MEM64(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x18) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x18) + 0x20);
                goto L_1891E54;
            }
            t3 = UnityEngine.InputSystem.InputActionReference.get_action(MEM64(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x18) + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_1891E54;
            }
            t4 = UnityEngine.InputSystem.InputAction.IsPressed(t3);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1891BF8;
            }
            x0 = t4;
            L_1891D2C:
            if ((isOn & 1) == 0) goto L_1891D44;
            if (MEM64(this + 0xB8) == 0) goto L_1891E54;
            if (MEM32(MEM64(this + 0xB8) + 0x18) != 1) goto L_1891DC8;
            L_1891D44:
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (item == 0) {
                x0 = t5;
                goto L_1891E54;
            }
            if (t5 != MEM64(item + 0x18)) goto L_1891DCC;
            if ((isOn & 1) != 0) goto L_1891C8C;
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (t6 != MEM64(item + 0x18)) goto L_1891DE8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0xC8);
                goto L_1891DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0xC8);
            L_1891DA0:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1891DFC;
            if (MEM64(this + 0xC8) == 0) {
                x0 = t7;
                goto L_1891E54;
            }
            if (MEM8(MEM64(this + 0xC8) + 0x18) != 0) goto L_1891E2C;
            x20 = MEM64(this + 0xC8);
            goto L_1891E00;
            L_1891DC8:
            if (x20 == 0) goto L_1891E54;
            L_1891DCC:
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this, MEM64(x20 + 0x18));
            if ((isOn & 1) != 0) goto L_1891C8C;
            L_1891DE8:
            return;
            L_1891DFC:
            x20 = MEM64(this + 0xC8);
            L_1891E00:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1891E10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1891E10:
            t8 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t8 & 1) == 0) goto L_1891DE8;
            if (MEM8(this + 0x2A) == 0) goto L_1891DE8;
            L_1891E2C:
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this, 0); // tail call
            return;
            L_1891E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public ScrollListItem<T_Item> GetActiveListItem(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.GetActiveListItem
        // RVA: 0x1891E58 Offset: 0x1891E58
        public ScrollListItem<T_Item> GetActiveListItem(T_Item item)
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                x1 = item;
                goto L_1891EB8;
            }
            x0 = MEM64(this + 0x40);
            x19 = x2;
            x20 = 0;
            x21 = this;
            x22 = item;
            L_1891E7C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1891EBC;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            t2 = System.Object.Equals(t1, item);
            if ((t2 & 1) != 0) goto L_1891ED0;
            if (MEM64(this + 0x40) != 0) {
                x0 = MEM64(this + 0x40);
                x20 = (x20 + 1);
                goto L_1891E7C;
            }
            x0 = MEM64(this + 0x40);
            L_1891EB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1891EBC:
            return 0;
            L_1891ED0:
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1891EB8;
            }
            return System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x20); // tail call
        }

        public void ScrollToSelected() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ScrollToSelected
        // RVA: 0x1891EF8 Offset: 0x1891EF8
        public void ScrollToSelected()
        {
            if ((*(0x3B07AF1) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1891F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AF1) = 1;
            x20 = x1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1891F34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this + 0xB0);
                goto L_1891F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this + 0xB0);
            L_1891F48:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1891FEC;
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (t2 == 0) goto L_1891FEC;
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (MEM64(this + 0x40) == 0) {
                x0 = t3;
                goto L_1891FFC;
            }
            t4 = System.Collections.Generic.List<object>.IndexOf(MEM64(this + 0x40), t3);
            if (MEM64(this + 0x40) == 0) {
                x0 = t4;
                goto L_1891FFC;
            }
            Pixelfactor.IP.UI.Extensions.ScrollRectExtensions.ScrollToPosition(MEM64(this + 0xB0), 0); // tail call
            return;
            L_1891FEC:
            return;
            L_1891FFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void SelectFirstItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.SelectFirstItem
        // RVA: 0x1892000 Offset: 0x1892000
        public void SelectFirstItem()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_189204C;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x40), 0);
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this, t1); // tail call
            return;
            L_189204C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void SetItemSelected(T_Item item, bool selected) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.SetItemSelected
        // RVA: 0x1892050 Offset: 0x1892050
        public void SetItemSelected(T_Item item, bool selected)
        {
            t1 = Pixelfactor.IP.UI.ScrollList<object>.IsItemSelected(this, item);
            if (((t1 ^ selected) & 1) == 0) goto L_18920F4;
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (MEM64(this + 0xB8) == 0) {
                x0 = t2;
                goto L_18921C4;
            }
            if ((selected & 1) == 0) {
                x10 = MEM64(MEM64(x3 + 0x20) + 0xC0);
                x19 = this;
                x20 = x3;
                x21 = t2;
                x22 = item;
                x8 = MEM64(this + 0xB8);
                goto L_1892104;
            }
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0xB8) + 0x10) == 0) {
                x0 = t2;
                goto L_18921C4;
            }
            if (MEM64(MEM64(this + 0xB8) + 0x18) >= MEM32(MEM64(MEM64(this + 0xB8) + 0x10) + 0x18)) {
                x10 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x78);
                x20 = x3;
                x21 = t2;
                x8 = MEM64(this + 0xB8);
                goto L_1892118;
            }
            MEM32(MEM64(this + 0xB8) + 0x18) = (MEM64(MEM64(this + 0xB8) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0xB8) + 0x10) + MEM64(MEM64(this + 0xB8) + 0x18)) + 0x20) = item;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0xB8) + 0x10) + MEM64(MEM64(this + 0xB8) + 0x18)) + 0x20), item);
            x20 = x3;
            x21 = t2;
            goto L_1892130;
            L_18920F4:
            return;
            L_1892104:
            System.Collections.Generic.List<object>.Remove(x8, item);
            goto L_1892130;
            L_1892118:
            System.Collections.Generic.List<object>.AddWithResize(x8, item);
            L_1892130:
            Pixelfactor.IP.UI.ScrollList<object>.ActivateSelectedButtons(this);
            t3 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1B8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1C0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (t4 == x21) goto L_18921AC;
            if (MEM64(this + 0xD0) == 0) goto L_18921AC;
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            t6 = INDIRECT_CALL(MEM64(MEM64(this + 0xD0) + 0x18))(MEM64(MEM64(this + 0xD0) + 0x40), this, x21, t5, MEM64(MEM64(this + 0xD0) + 0x28), x5, x6, x7);
            L_18921AC:
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseSelectedItemsChanged(this); // tail call
            return;
            L_18921C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public override void ClearSelection() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ClearSelection
        // RVA: 0x18921C8 Offset: 0x18921C8
        public override void ClearSelection()
        {
            if (MEM64(this + 0xB8) == 0) {
                x0 = this;
                goto L_1892228;
            }
            if (MEM32(MEM64(this + 0xB8) + 0x18) < 1) goto L_1892220;
            MEM32(MEM64(this + 0xB8) + 0x18) = 0;
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            System.Array.Clear(MEM64(MEM64(this + 0xB8) + 0x10), 0, MEM32(MEM64(this + 0xB8) + 0x18));
            t1 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1B8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseSelectedItemsChanged(this); // tail call
            return;
            L_1892220:
            return;
            L_1892228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void SetSelectedItems(IEnumerable<T_Item> items) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.SetSelectedItems
        // RVA: 0x189222C Offset: 0x189222C
        public void SetSelectedItems(IEnumerable<T_Item> items)
        {
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                x1 = items;
                x19 = this;
                goto L_18922BC;
            }
            MEM32(MEM64(this + 0xB8) + 0x18) = 0;
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            if (MEM32(MEM64(this + 0xB8) + 0x18) < 1) {
                x0 = MEM64(this + 0xB8);
                x20 = items;
                x21 = x2;
                goto L_1892274;
            }
            System.Array.Clear(MEM64(MEM64(this + 0xB8) + 0x10), 0, MEM32(MEM64(this + 0xB8) + 0x18));
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_18922BC;
            }
            x0 = MEM64(this + 0xB8);
            x21 = x2;
            L_1892274:
            System.Collections.Generic.List<object>.AddRange(x0, items);
            Pixelfactor.IP.UI.ScrollList<object>.SuppressToggleSounds(this);
            t1 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1B8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseSelectedItemsChanged(this);
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this); // tail call
            return;
            L_18922BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x21 = x0;
                goto L_18922F4;
            }
            t2 = __cxa_begin_catch(x0);
            __cxa_end_catch(t2);
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this);
            if (MEM64(t2) != 0) {
                x20 = MEM64(t2);
                goto L_18922FC;
            }
            return;
            L_18922F4:
            x20 = 0;
            goto L_1892308;
            L_18922FC:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            L_1892308:
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this);
            if (x20 != 0) goto L_189231C;
            _Unwind_Resume(x21);
            L_189231C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        public override void SelectAll() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.SelectAll
        // RVA: 0x1892328 Offset: 0x1892328
        public override void SelectAll()
        {
            if (this == 0) {
                x0 = this;
                goto L_18923E0;
            }
            t1 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x198))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1A0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1A8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1B0), x2, x3, x4, x5, x6, x7);
            if (t1 >= t2) goto L_189240C;
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                x19 = this;
                goto L_18923E0;
            }
            MEM32(MEM64(this + 0xB8) + 0x18) = 0;
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            if (MEM32(MEM64(this + 0xB8) + 0x18) < 1) {
                x0 = MEM64(this + 0xB8);
                x20 = x1;
                goto L_1892398;
            }
            System.Array.Clear(MEM64(MEM64(this + 0xB8) + 0x10), 0, MEM32(MEM64(this + 0xB8) + 0x18));
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_18923E0;
            }
            x0 = MEM64(this + 0xB8);
            x20 = x1;
            L_1892398:
            System.Collections.Generic.List<object>.AddRange(x0, MEM64(this + 0x40));
            Pixelfactor.IP.UI.ScrollList<object>.SuppressToggleSounds(this);
            t3 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1B8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseSelectedItemsChanged(this);
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this); // tail call
            return;
            L_18923E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x21 = x0;
                goto L_1892418;
            }
            t4 = __cxa_begin_catch(x0);
            __cxa_end_catch(t4);
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this);
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1892420;
            }
            L_189240C:
            return;
            L_1892418:
            x20 = 0;
            goto L_189242C;
            L_1892420:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            L_189242C:
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this);
            if (x20 != 0) goto L_1892440;
            _Unwind_Resume(x21);
            L_1892440:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        public void AddToSelection(IEnumerable<T_Item> selectedFleets) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.AddToSelection
        // RVA: 0x189244C Offset: 0x189244C
        public void AddToSelection(IEnumerable<T_Item> selectedFleets)
        {
            if ((*(0x3B07AF2) & 1) != 0) {
                x1 = selectedFleets;
                x19 = this;
                x20 = x2;
                x21 = 0x3b07000;
                x22 = selectedFleets;
                goto L_18924C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT("Specified item is not in the list" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Multi select not enabled" /* string literal */);
            *(0x3B07AF2) = 1;
            x20 = x2;
            x21 = 0x3b07000;
            L_18924C0:
            if (MEM8(this + 0x28) == 0) {
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1892550;
            }
            MEM8(this + 0x29) = 1;
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (selectedFleets == 0) {
                x0 = t1;
                goto L_18928BC;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x108) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x108);
                x21 = t1;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1892514;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x108));
            x1 = x0;
            x21 = t1;
            x24 = &slot(typeof(UnityEngine.Debug));
            L_1892514:
            if (MEM16(MEM64(selectedFleets) + 0x12A) == 0) goto L_1892540;
            x10 = (MEM64(MEM64(selectedFleets) + 0xB0) + 8);
            x8 = MEM64(selectedFleets);
            x9 = MEM16(MEM64(selectedFleets) + 0x12A);
            L_1892528:
            if (MEM64(x10 - 0x8) == x1) goto L_189258C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1892528;
            }
            L_1892540:
            il2cpp_helper_0xB00148(selectedFleets);
            goto L_1892598;
            L_1892550:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = &slot("Multi select not enabled" /* string literal */);
                goto L_1892568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = &slot("Multi select not enabled" /* string literal */);
            L_1892568:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_189258C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1892598:
            t2 = INDIRECT_CALL(MEM64(x0))(selectedFleets, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x22 = t2;
                x26 = &slot(typeof(System.IDisposable));
                goto L_18928C0;
            }
            x0 = t2;
            x22 = t2;
            x26 = &slot(typeof(System.IDisposable));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot("Specified item is not in the list" /* string literal */);
            L_18925C8:
            x25 = x29;
            L_18925CC:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_18925FC;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_18925E4:
            if (MEM64(x10 - 0x8) == x1) goto L_189260C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_18925E4;
            }
            L_18925FC:
            il2cpp_helper_0xB00148(x22);
            goto L_1892618;
            L_189260C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1892618:
            t3 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1892778;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x228) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x228);
                goto L_1892648;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x228));
            x1 = x0;
            L_1892648:
            if (MEM16(MEM64(x22) + 0x12A) == 0) goto L_1892674;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_189265C:
            if (MEM64(x10 - 0x8) == x1) goto L_1892684;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_189265C;
            }
            L_1892674:
            il2cpp_helper_0xB00148(x22);
            goto L_1892690;
            L_1892684:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1892690:
            t4 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x40) == 0) {
                x0 = MEM64(x19 + 0x40);
                x23 = t4;
                goto L_18928B0;
            }
            t5 = System.Collections.Generic.List<object>.Contains(MEM64(x19 + 0x40), t4);
            if ((t5 & 1) == 0) goto L_18926E0;
            t6 = Pixelfactor.IP.UI.ScrollList<object>.IsItemSelected(x19, t4);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_18925CC;
            }
            x23 = t4;
            goto L_1892700;
            L_18926E0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_18926F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_18926F0:
            UnityEngine.Debug.LogError(MEM64(x28));
            goto L_18925CC;
            L_1892700:
            if (MEM64(x19 + 0xB8) == 0) {
                x0 = MEM64(x19 + 0xB8);
                goto L_18928B4;
            }
            MEM32(MEM64(x19 + 0xB8) + 0x1C) = (MEM32(MEM64(x19 + 0xB8) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(x19 + 0xB8);
                goto L_18928B8;
            }
            if (MEM64(MEM64(x19 + 0xB8) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0xB8) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0xB8);
                x9 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78);
                goto L_189275C;
            }
            MEM32(MEM64(x19 + 0xB8) + 0x18) = (MEM64(MEM64(x19 + 0xB8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0xB8) + 0x10) + MEM64(MEM64(x19 + 0xB8) + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0xB8) + 0x10) + MEM64(MEM64(x19 + 0xB8) + 0x18)) + 0x20), x23);
            goto L_18925C8;
            L_189275C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            goto L_18925C8;
            L_1892778:
            if (x22 == 0) {
                x23 = 0;
                x24 = 6;
                goto L_18927DC;
            }
            x23 = 0;
            x24 = 6;
            L_1892784:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_18927B4;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_189279C:
            if (MEM64(x10 - 0x8) == x1) goto L_18927C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_189279C;
            }
            L_18927B4:
            il2cpp_helper_0xB00148(x22);
            goto L_18927D0;
            L_18927C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_18927D0:
            t7 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_18927DC:
            if (x23 != 0) goto L_18928C4;
            if (x24 == 6) goto L_18927EC;
            if (x24 != 0) goto L_1892894;
            L_18927EC:
            if ((x25 & 1) == 0) goto L_1892894;
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(x19);
            if (t8 == x21) goto L_1892848;
            if (MEM64(x19 + 0xD0) == 0) {
                x22 = MEM64(x19 + 0xD0);
                goto L_1892848;
            }
            t9 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(x19);
            t10 = INDIRECT_CALL(MEM64(MEM64(x19 + 0xD0) + 0x18))(MEM64(MEM64(x19 + 0xD0) + 0x40), x19, x21, t9, MEM64(MEM64(x19 + 0xD0) + 0x28), x5, x6, x7);
            x22 = MEM64(x19 + 0xD0);
            L_1892848:
            Pixelfactor.IP.UI.ScrollList<object>.ActivateSelectedButtons(x19);
            if (x19 == 0) goto L_18928BC;
            t11 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x1B8))(x19, MEM64(MEM64(x19) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseSelectedItemsChanged(x19); // tail call
            return;
            L_1892894:
            return;
            L_18928B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18928B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18928B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18928BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18928C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18928C4:
            il2cpp_helper_0xAF5570(x23);
            x24 = x0;
            x25 = 0;
            goto L_18928F8;
            L_18928F8:
            if (x1 != 1) goto L_189291C;
            t12 = __cxa_begin_catch(x24);
            t13 = __cxa_end_catch(t12);
            if (x22 != 0) {
                x0 = t13;
                x23 = MEM64(t12);
                x24 = 0;
                goto L_1892784;
            }
            x23 = MEM64(t12);
            x24 = 0;
            goto L_18927DC;
            L_189291C:
            if (x22 == 0) {
                x23 = 0;
                goto L_189297C;
            }
            x23 = 0;
            L_1892924:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1892954;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_189293C:
            if (MEM64(x10 - 0x8) == x1) goto L_1892964;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_189293C;
            }
            L_1892954:
            il2cpp_helper_0xB00148(x22);
            goto L_1892970;
            L_1892964:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1892970:
            t14 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_189297C:
            if (x23 != 0) goto L_1892988;
            _Unwind_Resume(x24);
            L_1892988:
            il2cpp_helper_0xAF5570(x23);
            if (x22 != 0) {
                x24 = x0;
                goto L_1892924;
            }
            x24 = x0;
            goto L_189297C;
        }

        public bool IsItemSelected(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.IsItemSelected
        // RVA: 0x18929A0 Offset: 0x18929A0
        public bool IsItemSelected(T_Item item)
        {
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                x1 = item;
                goto L_18929C0;
            }
            return System.Collections.Generic.List<object>.Contains(MEM64(this + 0xB8), item); // tail call
            L_18929C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        protected virtual void awake() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.awake
        // RVA: 0x18929C4 Offset: 0x18929C4
        protected virtual void awake()
        {
            return;
        }

        protected virtual void start() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.start
        // RVA: 0x18929C8 Offset: 0x18929C8
        protected virtual void start()
        {
            return;
        }

        protected virtual bool DetermineIsStale() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.DetermineIsStale
        // RVA: 0x18929CC Offset: 0x18929CC
        protected virtual bool DetermineIsStale()
        {
            return 0;
        }

        protected virtual void update() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.update
        // RVA: 0x18929D4 Offset: 0x18929D4
        protected virtual void update()
        {
            return;
        }

        public void TickVisibleItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.TickVisibleItems
        // RVA: 0x18929D8 Offset: 0x18929D8
        public void TickVisibleItems()
        {
            local_8 = 0;
            Pixelfactor.IP.UI.ScrollList<object>.GetVisibleItemRange(this, (sp + 12), (sp + 8));
            if (x21 < 1) goto L_1892A64;
            x19 = x1;
            x20 = this;
            x23 = 0;
            L_1892A20:
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1892A78;
            }
            if ((x22 + x23) >= MEM32(MEM64(this + 0x90) + 0x18)) {
                x1 = (x22 + x23);
                goto L_1892A58;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), (x22 + x23));
            if (t1 == 0) {
                x0 = t1;
                goto L_1892A78;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1E8))(t1, MEM64(MEM64(t1) + 0x1F0), x2, x3, x4, x5, x6, x7);
            L_1892A58:
            if ((x23 + 1) < x21) {
                x23 = (x23 + 1);
                goto L_1892A20;
            }
            L_1892A64:
            return;
            L_1892A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void RefreshVisibleItemsIfRequired() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.RefreshVisibleItemsIfRequired
        // RVA: 0x1892A7C Offset: 0x1892A7C
        public void RefreshVisibleItemsIfRequired()
        {
            if ((*(0x3B07AF3) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1892AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AF3) = 1;
            x20 = x1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1892AC0:
            local_18 = 0;
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this + 0xB0);
                goto L_1892ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this + 0xB0);
            L_1892ADC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_1892B54;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t1;
                goto L_1892C28;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0xB0) + 0x48);
                goto L_1892B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0xB0) + 0x48);
            L_1892B0C:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_1892B54;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t2;
                goto L_1892C28;
            }
            if (MEM64(MEM64(this + 0xB0) + 0x18) == 0) {
                x0 = MEM64(MEM64(this + 0xB0) + 0x18);
                goto L_1892C28;
            }
            UnityEngine.RectTransform.get_rect(MEM64(MEM64(this + 0xB0) + 0x18));
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t3 = UnityEngine.Rect.get_height(sp);
            if (t3 != 0) goto L_1892B80;
            L_1892B54:
            Pixelfactor.IP.UI.ScrollList<object>.RefreshAllItems(this);
            L_1892B68:
            return;
            L_1892B80:
            Pixelfactor.IP.UI.ScrollList<object>.GetVisibleItemRange(this, (sp + 0x1c), (sp + 0x18));
            if (x22 < 1) goto L_1892B68;
            x24 = 0;
            L_1892BB0:
            if (x22 < 0) {
                x21 = (x23 + x24);
                goto L_1892C18;
            }
            if (MEM64(this + 0x40) == 0) goto L_1892C28;
            if ((x23 + x24) >= MEM32(MEM64(this + 0x40) + 0x18)) {
                x21 = (x23 + x24);
                goto L_1892C18;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.ItemNeedsRefresh(this, (x23 + x24));
            if ((t4 & 1) == 0) {
                x0 = t4;
                x21 = (x23 + x24);
                goto L_1892C18;
            }
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1892C28;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), (x23 + x24));
            if (t5 == 0) {
                x0 = t5;
                goto L_1892C28;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x188))(t5, MEM64(MEM64(t5) + 0x190), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScrollList<object>.MarkItemAsRefreshed(this, (x23 + x24), 1);
            x21 = (x23 + x24);
            L_1892C18:
            if ((x24 + 1) < x22) {
                x24 = (x24 + 1);
                goto L_1892BB0;
            }
            goto L_1892B68;
            L_1892C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private void MarkItemAsRefreshed(int index, bool refreshed) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.MarkItemAsRefreshed
        // RVA: 0x1892C2C Offset: 0x1892C2C
        private void MarkItemAsRefreshed(int index, bool refreshed)
        {
            if ((*(0x3B07AF4) & 1) != 0) {
                x1 = index;
                x19 = index;
                x2 = refreshed;
                x20 = refreshed;
                x21 = this;
                goto L_1892C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<bool>.set_Item()));
            *(0x3B07AF4) = 1;
            L_1892C64:
            if (MEM64(this + 0x98) == 0) {
                x0 = MEM64(this + 0x98);
                goto L_1892C90;
            }
            System.Collections.Generic.List<bool>.set_Item(MEM64(this + 0x98), index, (refreshed & 1)); // tail call
            return;
            L_1892C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private bool ItemNeedsRefresh(int index) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ItemNeedsRefresh
        // RVA: 0x1892C94 Offset: 0x1892C94
        private bool ItemNeedsRefresh(int index)
        {
            if ((*(0x3B07AF5) & 1) != 0) {
                x1 = index;
                x19 = index;
                x20 = this;
                goto L_1892CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<bool>.get_Item()));
            *(0x3B07AF5) = 1;
            L_1892CC4:
            if (MEM64(this + 0x98) == 0) {
                x0 = MEM64(this + 0x98);
                goto L_1892CF4;
            }
            t1 = System.Collections.Generic.List<bool>.get_Item(MEM64(this + 0x98), index);
            return ((-t1) & 1);
            L_1892CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void RefreshVisibleItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.RefreshVisibleItems
        // RVA: 0x1892CF8 Offset: 0x1892CF8
        public void RefreshVisibleItems()
        {
            if ((*(0x3B07AF6) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1892D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AF6) = 1;
            x20 = x1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1892D38:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this + 0xB0);
                goto L_1892D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this + 0xB0);
            L_1892D54:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_1892DCC;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t1;
                goto L_1892E78;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0xB0) + 0x48);
                goto L_1892D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0xB0) + 0x48);
            L_1892D84:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_1892DCC;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t2;
                goto L_1892E78;
            }
            if (MEM64(MEM64(this + 0xB0) + 0x18) == 0) {
                x0 = MEM64(MEM64(this + 0xB0) + 0x18);
                goto L_1892E78;
            }
            t3 = UnityEngine.RectTransform.get_rect(MEM64(MEM64(this + 0xB0) + 0x18));
            local_8 = f0;
            local_10 = f1;
            local_10 = f2;
            local_18 = f3;
            t4 = UnityEngine.Rect.get_height((sp + 8));
            if (t4 != 0) goto L_1892DF4;
            L_1892DCC:
            Pixelfactor.IP.UI.ScrollList<object>.RefreshAllItems(this);
            L_1892DE0:
            return;
            L_1892DF4:
            Pixelfactor.IP.UI.ScrollList<object>.GetVisibleItemRange(this, (sp + 0x1c), (sp + 0x18));
            if (x21 < 1) goto L_1892DE0;
            x23 = 0;
            L_1892E24:
            if (x21 < 0) {
                x1 = (x22 + x23);
                goto L_1892E68;
            }
            if (MEM64(this + 0x40) == 0) {
                x1 = (x22 + x23);
                goto L_1892E78;
            }
            if ((x22 + x23) >= MEM32(MEM64(this + 0x40) + 0x18)) {
                x1 = (x22 + x23);
                goto L_1892E68;
            }
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                x1 = (x22 + x23);
                goto L_1892E78;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), (x22 + x23));
            if (t5 == 0) {
                x0 = t5;
                goto L_1892E78;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x188))(t5, MEM64(MEM64(t5) + 0x190), x2, x3, x4, x5, x6, x7);
            x0 = t6;
            L_1892E68:
            if ((x23 + 1) < x21) {
                x23 = (x23 + 1);
                goto L_1892E24;
            }
            goto L_1892DE0;
            L_1892E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void GetVisibleItemRange(out int startIndex, out int count) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.GetVisibleItemRange
        // RVA: 0x1892E7C Offset: 0x1892E7C
        public void GetVisibleItemRange(out int startIndex, out int count)
        {
            if ((*(0x3B07AF7) & 1) != 0) {
                x0 = this;
                x1 = startIndex;
                x19 = count;
                x2 = count;
                x20 = startIndex;
                x21 = this;
                goto L_1892ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.RectTransform));
            *(0x3B07AF7) = 1;
            L_1892ECC:
            local_0 = 0;
            local_8 = 0;
            MEM32(startIndex) = 0;
            MEM32(count) = 0;
            if (MEM64(this + 0x40) == 0) goto L_189311C;
            if (MEM32(MEM64(this + 0x40) + 0x18) < 1) goto L_1893100;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this + 0xB0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1892F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this + 0xB0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1892F08:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1893100;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t1;
                goto L_189311C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this + 0xB0) + 0x48);
                goto L_1892F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(this + 0xB0) + 0x48);
            L_1892F38:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1893100;
            if (MEM64(this + 0xB0) == 0) {
                x0 = t2;
                goto L_189311C;
            }
            if (MEM64(MEM64(this + 0xB0) + 0x18) == 0) {
                x0 = MEM64(MEM64(this + 0xB0) + 0x18);
                goto L_189311C;
            }
            UnityEngine.RectTransform.get_rect(MEM64(MEM64(this + 0xB0) + 0x18));
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t3 = UnityEngine.Rect.get_height(sp);
            if (t3 == 0) goto L_1893100;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_189311C;
            }
            if (MEM64(t4) != typeof(UnityEngine.RectTransform)) {
                x0 = t4;
                x1 = typeof(UnityEngine.RectTransform);
                goto L_1893120;
            }
            UnityEngine.RectTransform.get_rect(t4);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t5 = UnityEngine.Rect.get_height(sp);
            if (MEM64(this + 0x40) == 0) goto L_189311C;
            if (*(0x3B0729D) != 0) {
                f10 = (float)(MEM32(MEM64(this + 0x40) + 0x18));
                f8 = (t3 / (float)(MEM32(MEM64(this + 0x40) + 0x18)));
                f9 = t5;
                goto L_1893000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f10 = (float)(MEM32(MEM64(this + 0x40) + 0x18));
            f8 = (t3 / (float)(MEM32(MEM64(this + 0x40) + 0x18)));
            f9 = t5;
            L_1893000:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 / f8);
                x0 = typeof(System.Math);
                goto L_189301C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 / f8);
            L_189301C:
            MEM32(count) = (MEM32(this + 0x30) + (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8));
            if (MEM64(this + 0xB0) == 0) goto L_189311C;
            if (MEM64(MEM64(this + 0xB0) + 0x18) == 0) {
                x0 = MEM64(MEM64(this + 0xB0) + 0x18);
                goto L_189311C;
            }
            t6 = UnityEngine.RectTransform.get_offsetMax(MEM64(MEM64(this + 0xB0) + 0x18));
            if (MEM64(this + 0xB0) == 0) {
                x0 = t6;
                goto L_189311C;
            }
            if (MEM64(MEM64(this + 0xB0) + 0x18) == 0) {
                x0 = MEM64(MEM64(this + 0xB0) + 0x18);
                goto L_189311C;
            }
            UnityEngine.RectTransform.get_rect(MEM64(MEM64(this + 0xB0) + 0x18));
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t7 = UnityEngine.Rect.get_height(sp);
            MEM32(startIndex) = ((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10))));
            if (MEM64(this + 0x40) == 0) goto L_189311C;
            MEM32(startIndex) = (((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))) < 0 ? 0 : (((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))) > (MEM32(MEM64(this + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this + 0x40) + 0x18) - 1) : ((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10))))));
            if (MEM32(count) <= (MEM32(MEM64(this + 0x40) + 0x18) - (((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))) < 0 ? 0 : (((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))) > (MEM32(MEM64(this + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this + 0x40) + 0x18) - 1) : ((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))))))) goto L_1893100;
            MEM32(count) = (MEM32(MEM64(this + 0x40) + 0x18) - (((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))) < 0 ? 0 : (((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))) > (MEM32(MEM64(this + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this + 0x40) + 0x18) - 1) : ((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10) == 0x7f800000 ? -0x80000000 : ((int)((((f1 / t7) >= 0 ? min((f1 / t7), ?) : 0) * f10)))))));
            L_1893100:
            return;
            L_189311C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893120:
            il2cpp_helper_0xB0EE7C(x0);
        }

        private List<T_Item> GetVisibleItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.GetVisibleItems
        // RVA: 0x1893124 Offset: 0x1893124
        private List<T_Item> GetVisibleItems()
        {
            local_8 = 0;
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x38) + 0x132) & 1) != 0) {
                x19 = x1;
                x20 = this;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x38);
                goto L_1893160;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x38));
            x19 = x1;
            x8 = x0;
            L_1893160:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_1893250;
            System.Collections.Generic.List<object>.ctor(x0);
            Pixelfactor.IP.UI.ScrollList<object>.GetVisibleItemRange(this, (sp + 12), (sp + 8));
            if (x23 >= x24) {
                x21 = x0;
                goto L_1893238;
            }
            L_18931AC:
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_1893250;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x40), x22);
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t1;
                goto L_1893250;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x1 = t1;
                x9 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78);
                goto L_1893214;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = t1;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), t1);
            goto L_1893228;
            L_1893214:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            L_1893228:
            if ((x23 + 1) < x24) {
                x22 = (x22 + 1);
                x23 = (x23 + 1);
                goto L_18931AC;
            }
            L_1893238:
            return x21;
            L_1893250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        protected virtual bool IsItemFiltered(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.IsItemFiltered
        // RVA: 0x1893254 Offset: 0x1893254
        protected virtual bool IsItemFiltered(T_Item item)
        {
            return 1;
        }

        protected virtual void OnRefreshing() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.OnRefreshing
        // RVA: 0x189325C Offset: 0x189325C
        protected virtual void OnRefreshing()
        {
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this); // tail call
            return;
        }

        public void RefreshAllItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.RefreshAllItems
        // RVA: 0x189326C Offset: 0x189326C
        public void RefreshAllItems()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                goto L_18932CC;
            }
            x19 = this;
            x20 = x1;
            x21 = 0;
            x8 = MEM64(this + 0x40);
            L_1893288:
            if (x21 >= MEM32(x8 + 0x18)) goto L_18932D0;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_18932CC;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_18932CC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x188))(t1, MEM64(MEM64(t1) + 0x190), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x40) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(this + 0x40);
                goto L_1893288;
            }
            x0 = t2;
            L_18932CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18932D0:
            return;
        }

        protected override void OnSelectedItemsChanged() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.OnSelectedItemsChanged
        // RVA: 0x18932DC Offset: 0x18932DC
        protected override void OnSelectedItemsChanged()
        {
            if ((*(0x3B07AF8) & 1) != 0) {
                x0 = this;
                x19 = x1;
                x20 = this;
                goto L_1893310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AF8) = 1;
            x19 = x1;
            L_1893310:
            if (MEM64(this + 0x40) == 0) goto L_18933F8;
            x21 = 0;
            x23 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(this + 0x40);
            L_1893324:
            if (x21 >= MEM32(x8 + 0x18)) goto L_18933FC;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_18933F8;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_18933F8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(t1 + 0x28);
                goto L_1893368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(t1 + 0x28);
            L_1893368:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_18933EC;
            }
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_18933F8;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_18933F8;
            }
            if (MEM64(this + 0x40) == 0) {
                x0 = t3;
                goto L_18933F8;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x40), x21);
            t5 = Pixelfactor.IP.UI.ScrollList<object>.IsItemSelected(this, t4);
            if (MEM64(t3 + 0x28) == 0) {
                x0 = t5;
                goto L_18933F8;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(MEM64(t3 + 0x28), (t5 & 1));
            L_18933EC:
            if (MEM64(this + 0x40) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(this + 0x40);
                goto L_1893324;
            }
            L_18933F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18933FC:
            return;
        }

        private void CreatePool() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.CreatePool
        // RVA: 0x189340C Offset: 0x189340C
        private void CreatePool()
        {
        }

        private void AddToPool(int count) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.AddToPool
        // RVA: 0x189341C Offset: 0x189341C
        private void AddToPool(int count)
        {
            if (MEM32(this + 0x6C) < 1) goto L_189347C;
            x19 = this;
            x20 = x2;
            x21 = 0;
            L_189343C:
            t1 = Pixelfactor.IP.UI.ScrollList<object>.CreateItem(this, 0);
            Pixelfactor.IP.UI.ScrollList<object>.AddItemToPool(this, t1);
            if ((x21 + 1) < MEM32(this + 0x6C)) {
                x21 = (x21 + 1);
                goto L_189343C;
            }
            L_189347C:
            return;
        }

        private void AddItemToPool(ScrollListItem<T_Item> item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.AddItemToPool
        // RVA: 0x1893488 Offset: 0x1893488
        private void AddItemToPool(ScrollListItem<T_Item> item)
        {
            if ((*(0x3B07AF9) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = item;
                x21 = x2;
                goto L_18934C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<bool>.Add()));
            *(0x3B07AF9) = 1;
            x21 = x2;
            L_18934C0:
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_18935A4;
            }
            MEM32(MEM64(this + 0x90) + 0x1C) = (MEM32(MEM64(this + 0x90) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x90) + 0x10) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_18935A4;
            }
            if (MEM64(MEM64(this + 0x90) + 0x18) >= MEM32(MEM64(MEM64(this + 0x90) + 0x10) + 0x18)) {
                x0 = MEM64(this + 0x90);
                x9 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xC8);
                goto L_1893518;
            }
            MEM32(MEM64(this + 0x90) + 0x18) = (MEM64(MEM64(this + 0x90) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0x90) + 0x10) + MEM64(MEM64(this + 0x90) + 0x18)) + 0x20) = item;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0x90) + 0x10) + MEM64(MEM64(this + 0x90) + 0x18)) + 0x20), item);
            goto L_189352C;
            L_1893518:
            System.Collections.Generic.List<object>.AddWithResize(x0, item);
            L_189352C:
            if (MEM64(this + 0x98) == 0) {
                x0 = MEM64(this + 0x98);
                goto L_18935A4;
            }
            MEM32(MEM64(this + 0x98) + 0x1C) = (MEM32(MEM64(this + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x98) + 0x10) == 0) {
                x0 = MEM64(this + 0x98);
                goto L_18935A4;
            }
            if (MEM64(MEM64(this + 0x98) + 0x18) >= MEM32(MEM64(MEM64(this + 0x98) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<bool>.Add());
                goto L_1893584;
            }
            MEM32(MEM64(this + 0x98) + 0x18) = (MEM64(MEM64(this + 0x98) + 0x18) + 1);
            MEM8((MEM64(MEM64(this + 0x98) + 0x10) + MEM64(MEM64(this + 0x98) + 0x18)) + 0x20) = 0;
            return;
            L_1893584:
            System.Collections.Generic.List<bool>.AddWithResize(MEM64(this + 0x98), 0); // tail call
            return;
            L_18935A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private void DeactivateUnusedPoolItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.DeactivateUnusedPoolItems
        // RVA: 0x18935A8 Offset: 0x18935A8
        private void DeactivateUnusedPoolItems()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                goto L_1893614;
            }
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1893614;
            }
            x0 = MEM64(this + 0x90);
            x19 = this;
            x20 = x1;
            x21 = MEM32(MEM64(this + 0x40) + 0x18);
            L_18935CC:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1893618;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1893614;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1893614;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if (MEM64(this + 0x90) != 0) {
                x0 = MEM64(this + 0x90);
                x21 = (x21 + 1);
                goto L_18935CC;
            }
            x0 = MEM64(this + 0x90);
            L_1893614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893618:
            return;
        }

        public void Awake() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.Awake
        // RVA: 0x1893624 Offset: 0x1893624
        public void Awake()
        {
            if ((*(0x3B07AFA) & 1) != 0) {
                x19 = this;
                x20 = x1;
                goto L_18936C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ScrollRect>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ToggleGroupButtonSoundsController>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ToggleGroupButtonSoundsController>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<Vector2>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<Vector2>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ScrollRect>()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot select multiple when using toggle group" /* string literal */);
            *(0x3B07AFA) = 1;
            x20 = x1;
            L_18936C4:
            if (MEM8(this + 0x70) != 0) goto L_189399C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = (this + 0xB0);
                x22 = MEM64(this + 0xB0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_18936EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = (this + 0xB0);
            x22 = MEM64(this + 0xB0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_18936EC:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) goto L_1893778;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            MEM64(this + 0xB0) = t2;
            IL2CPP_WRITE_BARRIER(x21, t2);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this + 0xB0);
                goto L_1893738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this + 0xB0);
            L_1893738:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_1893778;
            t4 = UnityEngine.Component.get_gameObject(this);
            t5 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t4);
            MEM64(this + 0xB0) = t5;
            IL2CPP_WRITE_BARRIER(x21, t5);
            L_1893778:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_189378C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21);
            L_189378C:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_18937F8;
            if (MEM64(x21) == 0) {
                x0 = t6;
                goto L_18939AC;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<Vector2>));
            if (x0 == 0) goto L_18939AC;
            UnityEngine.Events.UnityAction<Vector2>.ctor(x0, this, MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x278));
            if (MEM64(MEM64(x21) + 0x60) == 0) goto L_18939AC;
            UnityEngine.Events.UnityEvent<Vector2>.AddListener(MEM64(MEM64(x21) + 0x60), x0);
            L_18937F8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1893810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1893810:
            if (*(0x3B067FB) != 0) goto L_1893830;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1893830:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1893844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1893844:
            MEM64(this + 0x50) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8((this + 0x50) + 0x71) == 0) goto L_1893884;
            Pixelfactor.IP.UI.ScrollList<object>.AddToPool(this, x1);
            L_1893884:
            Pixelfactor.IP.UI.ScrollList<object>.DeactivateUnusedPoolItems(this);
            t7 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x218))(this, MEM64(this.toggleGroupButtonSoundsController + 0x220), x2, x3, x4, x5, x6, x7);
            MEM8(this + 0x70) = 1;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0xC8);
                goto L_18938C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0xC8);
            L_18938C8:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ToggleGroupButtonSoundsController>()));
                goto L_1893918;
            }
            if (MEM8(this + 0x29) == 0) {
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ToggleGroupButtonSoundsController>()));
                goto L_1893918;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot select multiple when using toggle group" /* string literal */);
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ToggleGroupButtonSoundsController>()));
                goto L_189390C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot select multiple when using toggle group" /* string literal */);
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ToggleGroupButtonSoundsController>()));
            L_189390C:
            UnityEngine.Debug.LogError(MEM64(x20));
            L_1893918:
            t9 = UnityEngine.Component.GetComponent<object>(this);
            MEM64(this + 0xF0) = t9;
            IL2CPP_WRITE_BARRIER((this + 0xF0), t9);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0xF0);
                x21 = MEM64((this + 0xF0));
                goto L_189394C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0xF0);
            x21 = MEM64((this + 0xF0));
            L_189394C:
            t10 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t10 & 1) == 0) goto L_189399C;
            t11 = UnityEngine.Component.get_gameObject(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_18939AC;
            }
            t12 = UnityEngine.GameObject.AddComponent<object>(t11);
            MEM64(x20) = t12;
            IL2CPP_WRITE_BARRIER(x20, t12); // tail call
            return;
            L_189399C:
            return;
            L_18939AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private void ScrollRectValueChanged(Vector2 arg0) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ScrollRectValueChanged
        // RVA: 0x18939B0 Offset: 0x18939B0
        private void ScrollRectValueChanged(Vector2 arg0)
        {
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItemsIfRequired(this); // tail call
            return;
        }

        private void Start() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.Start
        // RVA: 0x18939C0 Offset: 0x18939C0
        private void Start()
        {
            goto MEM64(this.toggleGroupButtonSoundsController + 0x228); // indirect jump / switch
        }

        private void OnDisable() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.OnDisable
        // RVA: 0x18939D0 Offset: 0x18939D0
        private void OnDisable()
        {
            goto MEM64(this.toggleGroupButtonSoundsController + 0x288); // indirect jump / switch
        }

        private void OnEnable() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.OnEnable
        // RVA: 0x18939E0 Offset: 0x18939E0
        private void OnEnable()
        {
            if ((*(0x3B07AFB) & 1) != 0) {
                x19 = this;
                x20 = x1;
                goto L_1893A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(": Relying on OnEnable to call is no longer guaranteed" /* string literal */);
            *(0x3B07AFB) = 1;
            x20 = x1;
            L_1893A20:
            if (MEM8(this + 0xA8) == 0) goto L_1893A88;
            t1 = UnityEngine.Object.get_name(this);
            t2 = System.String.Concat(t1, ": Relying on OnEnable to call is no longer guaranteed" /* string literal */);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t2;
                goto L_1893A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t2;
            L_1893A68:
            UnityEngine.Debug.LogError(x21);
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this);
            L_1893A88:
            if (MEM8(this + 0xA9) == 0) goto L_1893AB0;
            goto MEM64(this.toggleGroupButtonSoundsController + 0x208); // indirect jump / switch
            L_1893AB0:
            return;
        }

        public void TrySelectFirstItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.TrySelectFirstItem
        // RVA: 0x1893AC0 Offset: 0x1893AC0
        public void TrySelectFirstItem()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_1893B24;
            }
            if (MEM32(MEM64(this + 0x40) + 0x18) < 1) goto L_1893B18;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x40), 0);
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this, t1); // tail call
            return;
            L_1893B18:
            return;
            L_1893B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private void ActivateSelectedButtons() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ActivateSelectedButtons
        // RVA: 0x1893B28 Offset: 0x1893B28
        private void ActivateSelectedButtons()
        {
            if ((*(0x3B07AFC) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1893B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AFC) = 1;
            x20 = x1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1893B68:
            MEM8(this + 0xE8) = 1;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this + 0xC8);
                goto L_1893B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this + 0xC8);
            L_1893B84:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1893BB0;
            if (MEM64(this + 0xC8) == 0) {
                x0 = t1;
                goto L_1893D08;
            }
            MEM8(MEM64(this + 0xC8) + 0x18) = 1;
            x24 = MEM8(MEM64(this + 0xC8) + 0x18);
            goto L_1893BB4;
            L_1893BB0:
            x24 = 0;
            L_1893BB4:
            Pixelfactor.IP.UI.ScrollList<object>.SuppressToggleSounds(this);
            if (MEM64(this + 0x90) == 0) goto L_1893C9C;
            x21 = 0;
            x8 = MEM64(this + 0x90);
            L_1893BC8:
            if (x21 >= MEM32(x8 + 0x18)) goto L_1893CA0;
            t2 = System.Collections.Generic.List<object>.get_Item(x8, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_1893CF0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(t2 + 0x28);
                goto L_1893C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(t2 + 0x28);
            L_1893C08:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1893C90;
            }
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1893CFC;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1893D00;
            }
            if (MEM64(this + 0x90) == 0) {
                x0 = t4;
                goto L_1893CF4;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x21);
            if (t5 == 0) {
                x0 = t5;
                goto L_1893D04;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.IsItemSelected(this, MEM64(t5 + 0x18));
            if (MEM64(t4 + 0x28) == 0) {
                x0 = t6;
                goto L_1893CF8;
            }
            UnityEngine.UI.Toggle.set_isOn(MEM64(t4 + 0x28), (t6 & 1));
            L_1893C90:
            if (MEM64(this + 0x90) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(this + 0x90);
                goto L_1893BC8;
            }
            L_1893C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893CA0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0xC8);
                goto L_1893CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0xC8);
            L_1893CB4:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1893CD4;
            if (MEM64(this + 0xC8) == 0) {
                x0 = t7;
                goto L_1893D0C;
            }
            MEM8(MEM64(this + 0xC8) + 0x18) = x24;
            L_1893CD4:
            MEM8(this + 0xE8) = 0;
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this); // tail call
            return;
            L_1893CF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893D04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1893D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1893D5C;
            L_1893D5C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1893D9C;
            }
            t8 = __cxa_begin_catch(x0);
            __cxa_end_catch(t8);
            MEM8(this + 0xE8) = 0;
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this);
            if (MEM64(t8) != 0) {
                x21 = MEM64(t8);
                goto L_1893DA4;
            }
            return;
            L_1893D9C:
            x21 = 0;
            goto L_1893DB0;
            L_1893DA4:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_1893DB0:
            MEM8(this + 0xE8) = 0;
            Pixelfactor.IP.UI.ScrollList<object>.ResumeToggleSounds(this);
            if (x21 != 0) goto L_1893DC8;
            _Unwind_Resume(x20);
            L_1893DC8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        private void SuppressToggleSounds() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.SuppressToggleSounds
        // RVA: 0x1893DD4 Offset: 0x1893DD4
        private void SuppressToggleSounds()
        {
            if ((*(0x3B07AFD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1893E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AFD) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1893E08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0xF0);
                goto L_1893E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0xF0);
            L_1893E1C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1893E3C;
            if (MEM64(this + 0xF0) == 0) {
                x0 = t1;
                goto L_1893E48;
            }
            MEM8(MEM64(this + 0xF0) + 0x18) = 0;
            L_1893E3C:
            return;
            L_1893E48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private void ResumeToggleSounds() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.ResumeToggleSounds
        // RVA: 0x1893E4C Offset: 0x1893E4C
        private void ResumeToggleSounds()
        {
            if ((*(0x3B07AFE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1893E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AFE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1893E80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0xF0);
                goto L_1893E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0xF0);
            L_1893E94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1893EB8;
            if (MEM64(this + 0xF0) == 0) {
                x0 = t1;
                goto L_1893EC4;
            }
            MEM8(MEM64(this + 0xF0) + 0x18) = 1;
            L_1893EB8:
            return;
            L_1893EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private void RefreshNoItemsLabel() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.RefreshNoItemsLabel
        // RVA: 0x1893EC8 Offset: 0x1893EC8
        private void RefreshNoItemsLabel()
        {
            if ((*(0x3B07AFF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1893EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07AFF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1893EFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0xA0);
                goto L_1893F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0xA0);
            L_1893F10:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1893F5C;
            if (MEM64(this + 0xA0) == 0) {
                x0 = MEM64(this + 0xA0);
                goto L_1893F68;
            }
            t2 = UnityEngine.Component.get_gameObject(MEM64(this + 0xA0));
            if (MEM64(this + 0x40) == 0) {
                x0 = t2;
                goto L_1893F68;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_1893F68;
            }
            UnityEngine.GameObject.SetActive(t2, (MEM32(MEM64(this + 0x40) + 0x18) == 0 ? 1 : 0)); // tail call
            return;
            L_1893F5C:
            return;
            L_1893F68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private ScrollListItem<T_Item> GetListItemForObject(T_Item c) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.GetListItemForObject
        // RVA: 0x1893F6C Offset: 0x1893F6C
        private ScrollListItem<T_Item> GetListItemForObject(T_Item c)
        {
            t1 = Pixelfactor.IP.UI.ScrollList<object>.TryGetPooledListItem(this, c);
            if (t1 == 0) {
                x0 = t1;
                goto L_1893FF4;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1893FF4;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(t2);
            if ((t3 & 1) != 0) {
                x19 = t1;
                x20 = c;
                goto L_1893FC4;
            }
            t4 = UnityEngine.Component.get_gameObject(t1);
            if (t4 == 0) {
                x0 = t4;
                goto L_1893FF4;
            }
            UnityEngine.GameObject.SetActive(t4, 1);
            x19 = t1;
            L_1893FC4:
            MEM64(x19 + 0x18) = c;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), c);
            t5 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x198))(x19, MEM64(MEM64(x19) + 0x1A0), x2, x3, x4, x5, x6, x7);
            return x19;
            L_1893FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public virtual GameObject GetItemPrefab(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.GetItemPrefab
        // RVA: 0x1893FF8 Offset: 0x1893FF8
        public virtual GameObject GetItemPrefab(T_Item item)
        {
            return MEM64(this + 0x88);
        }

        private ScrollListItem<T_Item> CreateItem(T_Item item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.CreateItem
        // RVA: 0x1894000 Offset: 0x1894000
        private ScrollListItem<T_Item> CreateItem(T_Item item)
        {
            if ((*(0x3B07B00) & 1) != 0) {
                x19 = x2;
                x20 = this;
                x21 = item;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1894064;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Error creating item for list {0}. Item prefab \"{1}\" did not have expected component type" /* string literal */);
            *(0x3B07B00) = 1;
            x19 = x2;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1894064:
            t1 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x278))(this, item, MEM64(this.toggleGroupButtonSoundsController + 0x280), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_189409C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_189409C:
            t2 = UnityEngine.Object.Instantiate<object>(x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_18942A8;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            t4 = UnityEngine.Object.op_Inequality(t3, 0);
            if ((t4 & 1) == 0) {
                x19 = t3;
                goto L_1894238;
            }
            if (t3 == 0) {
                x0 = t4;
                goto L_18942A8;
            }
            MEM64(t3 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((t3 + 0x20), this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t3;
                x21 = t2;
                x22 = MEM64((t3 + 0x20) + 0x8);
                goto L_1894100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t3;
            x21 = t2;
            x22 = MEM64((t3 + 0x20) + 0x8);
            L_1894100:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1894128;
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_18942A8;
            }
            UnityEngine.UI.Toggle.set_group(MEM64(x19 + 0x28), MEM64(this + 0xC8));
            L_1894128:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this + 0x80);
                goto L_189413C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this + 0x80);
            L_189413C:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_189418C;
            t7 = UnityEngine.GameObject.get_transform(x21);
            if (MEM64(this + 0x80) == 0) {
                x0 = t7;
                goto L_18942A8;
            }
            t8 = UnityEngine.GameObject.get_transform(MEM64(this + 0x80));
            if (t7 == 0) {
                x0 = t8;
                goto L_18942A8;
            }
            UnityEngine.Transform.SetParent(t7, t8, 0);
            L_189418C:
            t9 = UnityEngine.GameObject.get_transform(x21);
            if (*(0x3B0666F) != 0) {
                x0 = t9;
                x20 = t9;
                goto L_18941BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t9;
            L_18941BC:
            if (x20 == 0) goto L_18942A8;
            UnityEngine.Transform.set_localPosition(x20, 0);
            t10 = UnityEngine.GameObject.get_transform(x21);
            if (*(0x3B07B17) != 0) {
                x0 = t10;
                x20 = t10;
                x22 = &slot(typeof(UnityEngine.Vector3));
                goto L_1894214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x20 = t10;
            x22 = &slot(typeof(UnityEngine.Vector3));
            L_1894214:
            if (x20 == 0) goto L_18942A8;
            UnityEngine.Transform.set_localScale(x20, 0);
            goto L_1894294;
            L_1894238:
            t11 = UnityEngine.Object.get_name(x20);
            t12 = System.String.Format("Error creating item for list {0}. Item prefab \"{1}\" did not have expected component type" /* string literal */, t11, MEM64(x20 + 0x88));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t12;
                goto L_1894284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t12;
            L_1894284:
            UnityEngine.Debug.LogError(x21, x20);
            L_1894294:
            return x19;
            L_18942A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public virtual void CleanupOnDisable() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.CleanupOnDisable
        // RVA: 0x18942AC Offset: 0x18942AC
        public virtual void CleanupOnDisable()
        {
            if ((*(0x3B07B01) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = x1;
                goto L_18942FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(": Relying on OnDisable to call is no longer guaranteed" /* string literal */);
            *(0x3B07B01) = 1;
            x20 = x1;
            L_18942FC:
            if (MEM64(this + 0x40) == 0) goto L_189446C;
            x21 = 0;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot(": Relying on OnDisable to call is no longer guaranteed" /* string literal */);
            x8 = MEM64(this + 0x40);
            L_1894320:
            if (x21 >= MEM32(x8 + 0x18)) goto L_1894368;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_189446C;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_189446C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1F8))(t1, MEM64(MEM64(t1) + 0x200), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x40) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(this + 0x40);
                goto L_1894320;
            }
            x0 = t2;
            goto L_189446C;
            L_1894368:
            if (MEM8(this + 0x49) == 0) goto L_18943F0;
            t3 = UnityEngine.Object.get_name(this);
            t4 = System.String.Concat(t3, MEM64(x24));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                goto L_18943A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            L_18943A0:
            UnityEngine.Debug.LogWarning(x21, this);
            if (MEM64(this + 0x40) == 0) goto L_189446C;
            MEM32(MEM64(this + 0x40) + 0x18) = 0;
            MEM32(MEM64(this + 0x40) + 0x1C) = (MEM32(MEM64(this + 0x40) + 0x1C) + 1);
            if (MEM32(MEM64(this + 0x40) + 0x18) < 1) {
                x2 = MEM32(MEM64(this + 0x40) + 0x18);
                goto L_18943DC;
            }
            System.Array.Clear(MEM64(MEM64(this + 0x40) + 0x10), 0, MEM32(MEM64(this + 0x40) + 0x18));
            L_18943DC:
            Pixelfactor.IP.UI.ScrollList<object>.DeactivateUnusedPoolItems(this);
            L_18943F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this + 0xB0);
                goto L_1894404;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this + 0xB0);
            L_1894404:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1894458;
            if (*(0x3B0670E) != 0) {
                x0 = t5;
                x19 = MEM64(this + 0xB0);
                goto L_189443C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            x19 = MEM64(this + 0xB0);
            L_189443C:
            if (x19 == 0) goto L_189446C;
            MEM64(x19 + 0xB0) = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            L_1894458:
            return;
            L_189446C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public override void OnMultiSelectChanged() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.OnMultiSelectChanged
        // RVA: 0x1894470 Offset: 0x1894470
        public override void OnMultiSelectChanged()
        {
            if (MEM8(this + 0x29) != 0) goto L_1894544;
            if (MEM64(this + 0xB8) == 0) {
                x0 = this;
                goto L_18945A0;
            }
            if (MEM32(MEM64(this + 0xB8) + 0x18) < 2) goto L_1894544;
            if (MEM8(this + 0x48) == 0) {
                x19 = this;
                goto L_1894550;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this);
            if (MEM64(this + 0xB8) == 0) {
                x0 = t1;
                goto L_18945A0;
            }
            MEM32(MEM64(this + 0xB8) + 0x18) = 0;
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            if (MEM32(MEM64(this + 0xB8) + 0x18) < 1) {
                x2 = MEM32(MEM64(this + 0xB8) + 0x18);
                x20 = t1;
                x21 = x1;
                goto L_18944E8;
            }
            System.Array.Clear(MEM64(MEM64(this + 0xB8) + 0x10), 0, MEM32(MEM64(this + 0xB8) + 0x18));
            x20 = t1;
            x21 = x1;
            L_18944E8:
            if (x20 == 0) goto L_189457C;
            if (MEM64(this + 0xB8) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_18945A0;
            }
            MEM32(MEM64(this + 0xB8) + 0x1C) = (MEM32(MEM64(this + 0xB8) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0xB8) + 0x10) == 0) {
                x0 = MEM64(this + 0xB8);
                goto L_18945A0;
            }
            if (MEM64(MEM64(this + 0xB8) + 0x18) >= MEM32(MEM64(MEM64(this + 0xB8) + 0x10) + 0x18)) {
                x0 = MEM64(this + 0xB8);
                x9 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x78);
                goto L_1894568;
            }
            MEM32(MEM64(this + 0xB8) + 0x18) = (MEM64(MEM64(this + 0xB8) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0xB8) + 0x10) + MEM64(MEM64(this + 0xB8) + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0xB8) + 0x10) + MEM64(MEM64(this + 0xB8) + 0x18)) + 0x20), x20);
            goto L_189457C;
            L_1894544:
            return;
            L_1894550:
            goto MEM64(this.toggleGroupButtonSoundsController + 0x178); // indirect jump / switch
            L_1894568:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            L_189457C:
            t2 = INDIRECT_CALL(MEM64(this.toggleGroupButtonSoundsController + 0x1B8))(this, MEM64(this.toggleGroupButtonSoundsController + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Controls.ScrollListBase.RaiseSelectedItemsChanged(this); // tail call
            return;
            L_18945A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public override int get_SelectedItemCount() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_SelectedItemCount
        // RVA: 0x18945A4 Offset: 0x18945A4
        public override int get_SelectedItemCount()
        {
            if (MEM64(this + 0xB8) == 0) {
                x0 = this;
                goto L_18945BC;
            }
            return MEM32(MEM64(this + 0xB8) + 0x18);
            L_18945BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public override int get_TotalItemCount() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.get_TotalItemCount
        // RVA: 0x18945C0 Offset: 0x18945C0
        public override int get_TotalItemCount()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                goto L_18945D8;
            }
            return MEM32(MEM64(this + 0x40) + 0x18);
            L_18945D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public override void DeselectAllExcept(ScrollListItemBase item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>.DeselectAllExcept
        // RVA: 0x18945DC Offset: 0x18945DC
        public override void DeselectAllExcept(ScrollListItemBase item)
        {
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this == 0) {
                x0 = this;
                x1 = item;
                goto L_18946D4;
            }
            Pixelfactor.IP.UI.Controls.ScrollListBase.DeselectAllExcept(this, item);
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(this + 0xB8));
            if (t1 == 0) {
                x0 = t1;
                x19 = x2;
                x20 = item;
                goto L_18946D4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = x2;
            x21 = this;
            L_1894648:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_18946A4;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.GetActiveListItem(this, x22);
            if (t4 == item) {
                x0 = t4;
                goto L_1894648;
            }
            Pixelfactor.IP.UI.ScrollList<object>.SetItemSelected(this, x22, 0);
            goto L_1894648;
            L_18946A4:
            x20 = 0;
            L_18946A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_18946D8;
            return;
            L_18946D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18946D8:
            il2cpp_helper_0xAF5570(x20);
            goto L_18946E8;
            L_18946E8:
            if (x1 != 1) {
                x21 = x0;
                goto L_1894708;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x20 = MEM64(t5);
            goto L_18946A8;
            L_1894708:
            x20 = 0;
            goto L_1894714;
            L_1894714:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1894734;
            _Unwind_Resume(x21);
            L_1894734:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        public void .ctor() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>..ctor
        // RVA: 0x1894740 Offset: 0x1894740
        public void .ctor()
        {
            if ((*(0x3B07B02) & 1) != 0) {
                x19 = this;
                x20 = x1;
                goto L_1894780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<bool>));
            *(0x3B07B02) = 1;
            x20 = x1;
            L_1894780:
            MEM8(this + 0x2C) = 1;
            MEM32(this + 0x30) = 2;
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38);
                goto L_18947A8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38));
            L_18947A8:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_18948DC;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(this + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            MEM8((this + 0x40) + 0x8) = 1;
            MEM64((this + 0x40) + 0x20) = *(0x2ADE7A8);
            MEM64((this + 0x40) + 0x28) = 0xa00000000;
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_189480C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_189480C:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_18948DC;
            System.Collections.Generic.List<object>.ctor(x0, 0x18);
            MEM64(this + 0x90) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x90), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<bool>));
            if (x0 == 0) goto L_18948DC;
            System.Collections.Generic.List<bool>.ctor(x0, 0x18);
            MEM64(this + 0x98) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x98), x0);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38);
                goto L_1894890;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38));
            L_1894890:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_18948DC;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(this + 0xB8) = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            MEM16(this + 0xC0) = 0x101;
            Pixelfactor.IP.UI.Controls.ScrollListBase.ctor(this); // tail call
            return;
            L_18948DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private static void .cctor() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollList<object>..cctor
        // RVA: 0x18948E0 Offset: 0x18948E0
        private static void .cctor()
        {
            if ((MEM8(MEM64(x0 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x0 + 0x20);
                x19 = x0;
                goto L_18948FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x0 + 0x20));
            x19 = x0;
            L_18948FC:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0) + 0x38) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0) + 0x38);
                goto L_1894910;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0) + 0x38));
            L_1894910:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_18949A0;
            if ((MEM8(MEM64(x19 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x19 + 0x20);
                x20 = x0;
                goto L_189492C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x19 + 0x20));
            x20 = x0;
            L_189492C:
            System.Collections.Generic.List<object>.ctor(x20);
            if ((MEM8(MEM64(x19 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_189494C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x19 + 0x20));
            L_189494C:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0) + 0x130);
                goto L_1894960;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0) + 0x130));
            L_1894960:
            MEM64(MEM64(x0 + 0xB8)) = x20;
            if ((MEM8(MEM64(x19 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_1894978;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x19 + 0x20));
            L_1894978:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0) + 0x130) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0) + 0x130);
                goto L_189498C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0) + 0x130));
            L_189498C:
            IL2CPP_WRITE_BARRIER(MEM64(x0 + 0xB8), x20); // tail call
            return;
            L_18949A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
