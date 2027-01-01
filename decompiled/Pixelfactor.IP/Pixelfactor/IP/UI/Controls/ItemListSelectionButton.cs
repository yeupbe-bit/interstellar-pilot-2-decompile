// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 915
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ItemListSelectionButton : MonoBehaviour
    {
        // ---- Fields ----
        public Graphic MultiSelectEnabledGraphic; // 0x18
        public Toggle ToggleMultiSelectButton; // 0x20
        public Button SelectAllButton; // 0x28
        public Button SelectNoneButton; // 0x30
        public TextMeshProUGUI SelectionCountLabel; // 0x38
        public ScrollListBase ItemList; // 0x40
        public PopupMenu SelectionPopupMenu; // 0x48
        private bool allowMultiSelect; // 0x50

        // ---- Methods ----

        // RVA: 0x1EB9A68 Offset: 0x1EB9A68
        private void Awake()
        {
            if ((*(0x3B0A7C9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
                goto L_1EB9B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.ItemList_ItemsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.ItemList_SelectedItemsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.SelectAllButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.SelectNoneButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.SelectionPopupMenu_Opening()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.ToggleMultiSelectButtonValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.ItemsChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A7C9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            L_1EB9B24:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EB9D14;
            Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.ItemList_SelectedItemsChanged()));
            if (this.ItemList == 0) goto L_1EB9D14;
            Pixelfactor.IP.UI.Controls.ScrollListBase.add_SelectedItemsChanged(this.ItemList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.ItemsChangedHandler));
            if (x0 == 0) goto L_1EB9D14;
            Pixelfactor.IP.UI.Controls.ScrollListBase.ItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.ItemList_ItemsChanged()));
            if (this.ItemList == 0) goto L_1EB9D14;
            Pixelfactor.IP.UI.Controls.ScrollListBase.add_ItemsChanged(this.ItemList, x0);
            if (this.ItemList == 0) goto L_1EB9D14;
            this.allowMultiSelect = MEM8(this.ItemList + 0x28);
            if (MEM8(this.ItemList + 0x28) != 0) goto L_1EB9BD0;
            if (this.ToggleMultiSelectButton == 0) {
                x0 = this.ToggleMultiSelectButton;
                goto L_1EB9D14;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ToggleMultiSelectButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB9D14;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            L_1EB9BD0:
            if (this.ToggleMultiSelectButton == 0) goto L_1EB9D14;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EB9D14;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.ToggleMultiSelectButtonValueChanged()));
            if (MEM64(this.ToggleMultiSelectButton + 0x110) == 0) goto L_1EB9D14;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ToggleMultiSelectButton + 0x110), x0);
            if (this.SelectNoneButton == 0) goto L_1EB9D14;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB9D14;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.SelectNoneButtonClick()));
            if (MEM64(this.SelectNoneButton + 0xF8) == 0) goto L_1EB9D14;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SelectNoneButton + 0xF8), x0);
            if (this.SelectAllButton == 0) goto L_1EB9D14;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB9D14;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.SelectAllButtonClick()));
            if (MEM64(this.SelectAllButton + 0xF8) == 0) goto L_1EB9D14;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SelectAllButton + 0xF8), x0);
            Pixelfactor.IP.UI.Controls.ItemListSelectionButton.RefreshSelectionCount(this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            if (x0 == 0) goto L_1EB9D14;
            Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ItemListSelectionButton.SelectionPopupMenu_Opening()));
            if (this.SelectionPopupMenu == 0) goto L_1EB9D14;
            Pixelfactor.IP.UI.Controls.PopupMenu.add_Opening(this.SelectionPopupMenu, x0); // tail call
            return;
            L_1EB9D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB9FAC Offset: 0x1EB9FAC
        private bool SelectionPopupMenu_Opening(PopupMenu sender)
        {
            if (this.ToggleMultiSelectButton == 0) {
                x0 = this.ToggleMultiSelectButton;
                x1 = sender;
                goto L_1EB9FEC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ToggleMultiSelectButton);
            t2 = Pixelfactor.IP.UI.UI.get_TouchInputEnabled();
            if (t1 == 0) {
                x0 = t2;
                goto L_1EB9FEC;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            return 1;
            L_1EB9FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB9FF0 Offset: 0x1EB9FF0
        private void Update()
        {
            if (this.ToggleMultiSelectButton == 0) {
                x0 = this.ToggleMultiSelectButton;
                goto L_1EBA048;
            }
            if (this.ItemList == 0) {
                x0 = this.ToggleMultiSelectButton;
                goto L_1EBA048;
            }
            if (MEM8(this.ToggleMultiSelectButton + 0x118) == MEM8(this.ItemList + 0x29)) {
                x19 = this;
                x8 = this.ItemList;
                goto L_1EBA030;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(this.ToggleMultiSelectButton, (MEM8(this.ItemList + 0x29) != 0 ? 1 : 0));
            if (this.ItemList == 0) goto L_1EBA048;
            x8 = this.ItemList;
            L_1EBA030:
            if (this.MultiSelectEnabledGraphic == 0) {
                x0 = this.MultiSelectEnabledGraphic;
                goto L_1EBA048;
            }
            UnityEngine.Behaviour.set_enabled(this.MultiSelectEnabledGraphic, MEM8(x8 + 0x29)); // tail call
            return;
            L_1EBA048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA04C Offset: 0x1EBA04C
        private void ItemList_ItemsChanged(ScrollListBase sender)
        {
            Pixelfactor.IP.UI.Controls.ItemListSelectionButton.RefreshSelectionCount(this); // tail call
            return;
        }

        // RVA: 0x1EBA050 Offset: 0x1EBA050
        private void SelectNoneButtonClick()
        {
            t1 = Pixelfactor.IP.UI.UI.get_TouchInputEnabled();
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1EBA08C;
            }
            if (this.ToggleMultiSelectButton == 0) {
                x0 = this.ToggleMultiSelectButton;
                goto L_1EBA0A8;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ToggleMultiSelectButton, 1);
            if (this.ItemList == 0) goto L_1EBA0A8;
            MEM8(this.ItemList + 0x29) = 1;
            L_1EBA08C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1EBA0A8;
            }
            goto MEM64(MEM64(this.ItemList) + 0x178); // indirect jump / switch
            L_1EBA0A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA0AC Offset: 0x1EBA0AC
        private void SelectAllButtonClick()
        {
            t1 = Pixelfactor.IP.UI.UI.get_TouchInputEnabled();
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1EBA0E8;
            }
            if (this.ToggleMultiSelectButton == 0) {
                x0 = this.ToggleMultiSelectButton;
                goto L_1EBA104;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ToggleMultiSelectButton, 1);
            if (this.ItemList == 0) goto L_1EBA104;
            MEM8(this.ItemList + 0x29) = 1;
            L_1EBA0E8:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1EBA104;
            }
            goto MEM64(MEM64(this.ItemList) + 0x188); // indirect jump / switch
            L_1EBA104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA108 Offset: 0x1EBA108
        private void ToggleMultiSelectButtonValueChanged(bool value)
        {
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                x1 = value;
                goto L_1EBA140;
            }
            if ((value & 1) != MEM8(this.ItemList + 0x29)) {
                x0 = this.ItemList;
                x8 = (value & 1);
                goto L_1EBA12C;
            }
            return;
            L_1EBA12C:
            MEM8(x0 + 0x29) = x8;
            goto MEM64(MEM64(x0) + 0x1C8); // indirect jump / switch
            L_1EBA140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA144 Offset: 0x1EBA144
        private void ItemList_SelectedItemsChanged(ScrollListBase sender)
        {
            Pixelfactor.IP.UI.Controls.ItemListSelectionButton.RefreshSelectionCount(this); // tail call
            return;
        }

        // RVA: 0x1EB9EBC Offset: 0x1EB9EBC
        private void RefreshSelectionCount()
        {
            if ((*(0x3B0A7CA) & 1) != 0) {
                x20 = this;
                goto L_1EB9EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0} / {1:N0} selected" /* string literal */);
            *(0x3B0A7CA) = 1;
            L_1EB9EF8:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1EB9FA8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.ItemList) + 0x198))(this.ItemList, MEM64(MEM64(this.ItemList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.ItemList == 0) goto L_1EB9FA8;
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ItemList) + 0x1A8))(this.ItemList, MEM64(MEM64(this.ItemList) + 0x1B0), x2, x3, x4, x5, x6, x7);
            local_8 = t2;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("{0:N0} / {1:N0} selected" /* string literal */, x0, x0);
            if (this.SelectionCountLabel == 0) {
                x0 = t3;
                goto L_1EB9FA8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.SelectionCountLabel) + 0x558))(this.SelectionCountLabel, t3, MEM64(MEM64(this.SelectionCountLabel) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_1EB9FA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA148 Offset: 0x1EBA148
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
