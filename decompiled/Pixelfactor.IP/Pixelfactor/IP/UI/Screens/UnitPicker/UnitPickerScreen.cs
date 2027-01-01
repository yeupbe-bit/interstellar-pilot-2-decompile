// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitPicker
// TypeDefIndex: 397
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitPicker
{
    public class UnitPickerScreen : ScreenBase
    {
        // ---- Fields ----
        public Sector LocalSector; // 0xA8
        public Text TitleText; // 0xB0
        private UnitPickerScreen.UnitPickedHandler UnitPickResult; // 0xB8
        public bool AllowNone; // 0xC0
        public List<Unit> Units; // 0xC8
        public UnitPickerItemList ItemList; // 0xD0
        public Button CancelButton; // 0xD8

        // ---- Methods ----

        // RVA: 0x21873C8 Offset: 0x21873C8
        public void add_UnitPickResult(UnitPickerScreen.UnitPickedHandler value)
        {
            if ((*(0x3B0C191) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21873FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.UnitPickedHandler));
            *(0x3B0C191) = 1;
            L_21873FC:
            x20 = (this + 0xB8);
            x21 = this.UnitPickResult;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.UnitPickedHandler));
            L_2187408:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2187430;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_218745C;
            }
            x8 = t1;
            L_2187430:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2187408;
            }
            return;
            L_218745C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2187464 Offset: 0x2187464
        public void remove_UnitPickResult(UnitPickerScreen.UnitPickedHandler value)
        {
            if ((*(0x3B0C192) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2187498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.UnitPickedHandler));
            *(0x3B0C192) = 1;
            L_2187498:
            x20 = (this + 0xB8);
            x21 = this.UnitPickResult;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.UnitPickedHandler));
            L_21874A4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21874CC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21874F8;
            }
            x8 = t1;
            L_21874CC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21874A4;
            }
            return;
            L_21874F8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2187500 Offset: 0x2187500
        protected override void awake()
        {
            if ((*(0x3B0C193) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<UnitPickerItem>));
                goto L_2187564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitPickerItem>.add_ToggleValueOn()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<UnitPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.ItemList_ToggleValueOn()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C193) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<UnitPickerItem>));
            L_2187564:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2187610;
            Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.ItemList_ToggleValueOn()));
            if (this.ItemList == 0) goto L_2187610;
            Pixelfactor.IP.UI.ScrollList<object>.add_ToggleValueOn(this.ItemList, x0);
            if (this.CancelButton == 0) goto L_2187610;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2187610;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_2187610;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_2187610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2187614 Offset: 0x2187614
        private void CancelButtonClick()
        {
            if (this.UnitPickResult == 0) {
                x19 = this;
                goto L_2187640;
            }
            t1 = INDIRECT_CALL(MEM64(this.UnitPickResult + 0x18))(MEM64(this.UnitPickResult + 0x40), this, 0, 0, MEM64(this.UnitPickResult + 0x28), x5, x6, x7);
            L_2187640:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x2187650 Offset: 0x2187650
        private void ItemList_ToggleValueOn(ScrollList<UnitPickerItem> sender, ScrollListItem<UnitPickerItem> item)
        {
            if (this.UnitPickResult == 0) goto L_2187680;
            if (item == 0) {
                x0 = this;
                x1 = sender;
                x2 = item;
                goto L_2187688;
            }
            goto MEM64(this.UnitPickResult + 0x18); // indirect jump / switch
            L_2187680:
            return;
            L_2187688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218768C Offset: 0x218768C
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.GetItems(this);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_21876C4;
            }
            goto MEM64(MEM64(this.ItemList) + 0x1E8); // indirect jump / switch
            L_21876C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21876C8 Offset: 0x21876C8
        private List<UnitPickerItem> GetItems()
        {
            if ((*(0x3B0C194) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<UnitPickerItem>));
                x20 = this;
                goto L_2187760;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitPickerItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItem));
            *(0x3B0C194) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<UnitPickerItem>));
            L_2187760:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2187954;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.AllowNone == 0) {
                x19 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItem));
                x25 = &slot(methodof(System.Collections.Generic.List<UnitPickerItem>.Add()));
                goto L_2187834;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItem));
            if (x0 == 0) {
                x19 = x0;
                goto L_2187954;
            }
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            MEM64(x0 + 0x18) = this.LocalSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.LocalSector);
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) {
                x19 = x0;
                goto L_2187954;
            }
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x19 = x0;
                x21 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItem));
                x25 = &slot(methodof(System.Collections.Generic.List<UnitPickerItem>.Add()));
                x9 = methodof(System.Collections.Generic.List<UnitPickerItem>.Add());
                goto L_218781C;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), x0);
            x19 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItem));
            x25 = &slot(methodof(System.Collections.Generic.List<UnitPickerItem>.Add()));
            goto L_2187834;
            L_218781C:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            L_2187834:
            if (this.Units == 0) {
                x0 = this.Units;
                goto L_2187954;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Units);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_2187870:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2187920;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_218794C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x22;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x22);
            MEM64(x0 + 0x18) = this.LocalSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.LocalSector);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_2187950;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x21 = x0;
                x9 = MEM64(x25);
                goto L_2187904;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_2187870;
            L_2187904:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_2187870;
            L_2187920:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_218792C:
            return x19;
            L_218794C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2187950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2187954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_218796C;
            L_218796C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21879A0;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_218792C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_21879A0:
            x21 = 0;
            goto L_21879AC;
            L_21879AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21879C4;
            _Unwind_Resume(x20);
            L_21879C4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21879D0 Offset: 0x21879D0
        public void .ctor()
        {
            if ((*(0x3B0C195) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_2187A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0C195) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_2187A10:
            this.AllowNone = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2187A5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Units = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
            L_2187A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
