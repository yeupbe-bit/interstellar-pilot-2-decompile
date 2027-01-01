// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetPicker
// TypeDefIndex: 753
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetPicker
{
    public class FleetPickerScreen : ScreenBase
    {
        // ---- Fields ----
        public Text TitleText; // 0xA8
        private FleetPickerScreen.FleetPickedHandler FleetPickedResult; // 0xB0
        public List<FleetPickerItem> FleetItems; // 0xB8
        public FleetPickerList ItemList; // 0xC0
        public Button CancelButton; // 0xC8

        // ---- Methods ----

        // RVA: 0x1E82CBC Offset: 0x1E82CBC
        public void add_FleetPickedResult(FleetPickerScreen.FleetPickedHandler value)
        {
            if ((*(0x3B0A54F) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E82CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            *(0x3B0A54F) = 1;
            L_1E82CF0:
            x20 = (this + 0xB0);
            x21 = this.FleetPickedResult;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            L_1E82CFC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E82D24;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E82D50;
            }
            x8 = t1;
            L_1E82D24:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E82CFC;
            }
            return;
            L_1E82D50:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E82D58 Offset: 0x1E82D58
        public void remove_FleetPickedResult(FleetPickerScreen.FleetPickedHandler value)
        {
            if ((*(0x3B0A550) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E82D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            *(0x3B0A550) = 1;
            L_1E82D8C:
            x20 = (this + 0xB0);
            x21 = this.FleetPickedResult;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            L_1E82D98:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E82DC0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E82DEC;
            }
            x8 = t1;
            L_1E82DC0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E82D98;
            }
            return;
            L_1E82DEC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E82DF4 Offset: 0x1E82DF4
        protected override void awake()
        {
            if ((*(0x3B0A551) & 1) != 0) {
                x19 = this;
                goto L_1E82E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A551) = 1;
            L_1E82E2C:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.CancelButton == 0) goto L_1E82E90;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E82E90;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_1E82E90;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_1E82E90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82E94 Offset: 0x1E82E94
        private void CreateNewButtonClick()
        {
            if (this.FleetPickedResult == 0) {
                x19 = this;
                goto L_1E82EC0;
            }
            t1 = INDIRECT_CALL(MEM64(this.FleetPickedResult + 0x18))(MEM64(this.FleetPickedResult + 0x40), this, 0, 0, MEM64(this.FleetPickedResult + 0x28), x5, x6, x7);
            L_1E82EC0:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1E82ED0 Offset: 0x1E82ED0
        private void CancelButtonClick()
        {
            if (this.FleetPickedResult == 0) {
                x19 = this;
                goto L_1E82EFC;
            }
            t1 = INDIRECT_CALL(MEM64(this.FleetPickedResult + 0x18))(MEM64(this.FleetPickedResult + 0x40), this, 0, 0, MEM64(this.FleetPickedResult + 0x28), x5, x6, x7);
            L_1E82EFC:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1E82F0C Offset: 0x1E82F0C
        private void ItemList_ToggleValueOn(ScrollList<FleetPickerItem> sender, ScrollListItem<FleetPickerItem> item)
        {
            if (this.FleetPickedResult == 0) goto L_1E82F3C;
            if (item == 0) {
                x0 = this;
                x1 = sender;
                x2 = item;
                goto L_1E82F44;
            }
            goto MEM64(this.FleetPickedResult + 0x18); // indirect jump / switch
            L_1E82F3C:
            return;
            L_1E82F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82F48 Offset: 0x1E82F48
        protected override void refresh()
        {
            if ((*(0x3B0A552) & 1) != 0) {
                x19 = this;
                goto L_1E82F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.ItemList_ToggleValueOn()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>.add_ToggleValueOn()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>.remove_ToggleValueOn()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<FleetPickerItem>));
            *(0x3B0A552) = 1;
            L_1E82F9C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8305C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.ItemList) + 0x1E8))(this.ItemList, this.FleetItems, MEM64(MEM64(this.ItemList) + 0x1F0), x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<FleetPickerItem>));
            if (x0 == 0) goto L_1E8305C;
            Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.ItemList_ToggleValueOn()));
            if (this.ItemList == 0) goto L_1E8305C;
            Pixelfactor.IP.UI.ScrollList<object>.remove_ToggleValueOn(this.ItemList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<FleetPickerItem>));
            if (x0 == 0) goto L_1E8305C;
            Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.ItemList_ToggleValueOn()));
            if (this.ItemList == 0) goto L_1E8305C;
            Pixelfactor.IP.UI.ScrollList<object>.add_ToggleValueOn(this.ItemList, x0); // tail call
            return;
            L_1E8305C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E83060 Offset: 0x1E83060
        public void .ctor()
        {
            if ((*(0x3B0A553) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FleetPickerItem>));
                goto L_1E830A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetPickerItem>));
            *(0x3B0A553) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FleetPickerItem>));
            L_1E830A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E830E4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.FleetItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
            L_1E830E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
