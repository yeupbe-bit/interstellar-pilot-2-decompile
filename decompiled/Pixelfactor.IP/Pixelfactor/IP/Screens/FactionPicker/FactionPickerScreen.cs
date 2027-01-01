// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Screens.FactionPicker
// TypeDefIndex: 72
// ============================================================================
namespace Pixelfactor.IP.Screens.FactionPicker
{
    public class FactionPickerScreen : EngineScreen
    {
        // ---- Fields ----
        private FactionPickerScreen.FactionPickedHandler FactionPicked; // 0xB8
        public Toggle ShowMinorFactionsToggle; // 0xC0
        public Toggle ShowBanditsToggle; // 0xC8
        public Toggle ShowFreelancersToggle; // 0xD0
        public FactionsScreenSorter Sorter; // 0xD8
        public FactionList ItemList; // 0xE0
        private bool allowNone; // 0xE8
        private List<Faction> <CustomFactionItems>k__BackingField; // 0xF0

        // ---- Methods ----

        // RVA: 0x1D7552C Offset: 0x1D7552C
        public void add_FactionPicked(FactionPickerScreen.FactionPickedHandler value)
        {
            if ((*(0x3B09D43) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1D75560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
            *(0x3B09D43) = 1;
            L_1D75560:
            x20 = (this + 0xB8);
            x21 = this.FactionPicked;
            x22 = &slot(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
            L_1D7556C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1D75594;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1D755C0;
            }
            x8 = t1;
            L_1D75594:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1D7556C;
            }
            return;
            L_1D755C0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1D755C8 Offset: 0x1D755C8
        public void remove_FactionPicked(FactionPickerScreen.FactionPickedHandler value)
        {
            if ((*(0x3B09D44) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1D755FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
            *(0x3B09D44) = 1;
            L_1D755FC:
            x20 = (this + 0xB8);
            x21 = this.FactionPicked;
            x22 = &slot(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
            L_1D75608:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1D75630;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1D7565C;
            }
            x8 = t1;
            L_1D75630:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1D75608;
            }
            return;
            L_1D7565C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1D75664 Offset: 0x1D75664
        public List<Faction> get_CustomFactionItems()
        {
            return this.<CustomFactionItems>k__BackingField;
        }

        // RVA: 0x1D7566C Offset: 0x1D7566C
        public void set_CustomFactionItems(List<Faction> value)
        {
            this.<CustomFactionItems>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xF0), value); // tail call
            return;
        }

        // RVA: 0x1D75674 Offset: 0x1D75674
        public bool get_ShowBandits()
        {
            if (this.ShowBanditsToggle == 0) {
                x0 = this;
                goto L_1D7568C;
            }
            return MEM8(this.ShowBanditsToggle + 0x118);
            L_1D7568C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D75690 Offset: 0x1D75690
        public void set_ShowBandits(bool value)
        {
            if (this.ShowBanditsToggle == 0) {
                x0 = this.ShowBanditsToggle;
                x1 = value;
                goto L_1D756AC;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ShowBanditsToggle, (value & 1)); // tail call
            return;
            L_1D756AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D756B0 Offset: 0x1D756B0
        public bool get_ShowFreelancers()
        {
            if (this.ShowFreelancersToggle == 0) {
                x0 = this;
                goto L_1D756C8;
            }
            return MEM8(this.ShowFreelancersToggle + 0x118);
            L_1D756C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D756CC Offset: 0x1D756CC
        public void set_ShowFreelancers(bool value)
        {
            if (this.ShowFreelancersToggle == 0) {
                x0 = this.ShowFreelancersToggle;
                x1 = value;
                goto L_1D756E8;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ShowFreelancersToggle, (value & 1)); // tail call
            return;
            L_1D756E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D756EC Offset: 0x1D756EC
        public bool get_ShowMinorFactions()
        {
            if (this.ShowMinorFactionsToggle == 0) {
                x0 = this;
                goto L_1D75704;
            }
            return MEM8(this.ShowMinorFactionsToggle + 0x118);
            L_1D75704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D75708 Offset: 0x1D75708
        public void set_ShowMinorFactions(bool value)
        {
            if (this.ShowMinorFactionsToggle == 0) {
                x0 = this.ShowMinorFactionsToggle;
                x1 = value;
                goto L_1D75724;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ShowMinorFactionsToggle, (value & 1)); // tail call
            return;
            L_1D75724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D75728 Offset: 0x1D75728
        public bool get_AllowNone()
        {
            return this.allowNone;
        }

        // RVA: 0x1D75730 Offset: 0x1D75730
        public void set_AllowNone(bool value)
        {
            this.allowNone = (value & 1);
            if (this.ItemList == 0) {
                x0 = this;
                x1 = value;
                goto L_1D75750;
            }
            MEM8(this.ItemList + 0x2A) = (value & 1);
            return;
            L_1D75750:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1D75754 Offset: 0x1D75754
        protected override void awake()
        {
            if ((*(0x3B09D45) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Faction>));
                goto L_1D757FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.OnFilterChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.Sorter_Applying()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.<awake>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B09D45) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Faction>));
            L_1D757FC:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D759D0;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_1D759D0;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            if (x0 == 0) goto L_1D759D0;
            Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler.ctor(x0, this, methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.Sorter_Applying()));
            if (this.Sorter == 0) goto L_1D759D0;
            Pixelfactor.IP.UI.Controls.ListSorter.add_Applying(this.Sorter, x0);
            if (MEM64(this + 0xA0) == 0) goto L_1D759D0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D759D0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.<awake>b__26_0()));
            if (MEM64(MEM64(this + 0xA0) + 0xF8) == 0) goto L_1D759D0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(this + 0xA0) + 0xF8), x0);
            if (this.ShowMinorFactionsToggle == 0) goto L_1D759D0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1D759D0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.OnFilterChanged()));
            if (MEM64(this.ShowMinorFactionsToggle + 0x110) == 0) goto L_1D759D0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowMinorFactionsToggle + 0x110), x0);
            if (this.ShowFreelancersToggle == 0) goto L_1D759D0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1D759D0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.OnFilterChanged()));
            if (MEM64(this.ShowFreelancersToggle + 0x110) == 0) goto L_1D759D0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowFreelancersToggle + 0x110), x0);
            if (this.ShowBanditsToggle == 0) goto L_1D759D0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1D759D0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.OnFilterChanged()));
            if (MEM64(this.ShowBanditsToggle + 0x110) == 0) goto L_1D759D0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowBanditsToggle + 0x110), x0); // tail call
            return;
            L_1D759D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D759D4 Offset: 0x1D759D4
        private void OnFilterChanged(bool value)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1D75A00;
            }
            goto MEM64(MEM64(this.ItemList) + 0x208); // indirect jump / switch
            L_1D75A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D75A04 Offset: 0x1D75A04
        protected override void refresh()
        {
            if ((*(0x3B09D46) & 1) != 0) {
                x19 = this;
                goto L_1D75A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.<refresh>b__28_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.<refresh>b__28_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Sort()));
            *(0x3B09D46) = 1;
            L_1D75A74:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.<CustomFactionItems>k__BackingField == 0) {
                x21 = &slot(typeof(System.Func<Faction, bool>));
                x22 = &slot(methodof(System.Collections.Generic.List<Faction>.Sort()));
                x23 = &slot(methodof(System.Linq.Enumerable.ToList<Faction>()));
                x24 = &slot(methodof(System.Linq.Enumerable.Where<Faction>()));
                goto L_1D75AC0;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) goto L_1D75B5C;
            x20 = this.<CustomFactionItems>k__BackingField;
            x22 = &slot(methodof(System.Collections.Generic.List<Faction>.Sort()));
            x23 = &slot(methodof(System.Linq.Enumerable.ToList<Faction>()));
            x24 = &slot(methodof(System.Linq.Enumerable.Where<Faction>()));
            x8 = &slot(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.<refresh>b__28_0()));
            goto L_1D75AE8;
            L_1D75AC0:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D75B5C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D75B5C;
            x20 = MEM64(t1 + 0x458);
            x8 = &slot(methodof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.<refresh>b__28_1()));
            L_1D75AE8:
            System.Func<object, bool>.ctor(x0, this, MEM64(x8));
            t2 = System.Linq.Enumerable.Where<object>(x20, x0);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D75B5C;
            }
            System.Collections.Generic.List<object>.Sort(t3, this.Sorter);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1D75B5C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ItemList) + 0x1E8))(this.ItemList, t3, MEM64(MEM64(this.ItemList) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.RefreshAcceptButton(this); // tail call
            return;
            L_1D75B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D75C1C Offset: 0x1D75C1C
        private bool ShouldShowFactionInList(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_1D75C74;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x19 = this;
                x20 = faction;
                goto L_1D75C60;
            }
            if (this.ShowFreelancersToggle == 0) {
                x0 = t1;
                goto L_1D75C74;
            }
            x8 = this.ShowFreelancersToggle;
            L_1D75C48:
            x0 = (MEM8(x8 + 0x118) != 0 ? 1 : 0);
            L_1D75C54:
            return x0;
            L_1D75C60:
            if (MEM32(faction + 0x1B4) != 0x40) goto L_1D75C78;
            if (this.ShowBanditsToggle != 0) {
                x8 = this.ShowBanditsToggle;
                goto L_1D75C48;
            }
            L_1D75C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D75C78:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(faction);
            if ((t2 & 1) == 0) goto L_1D75C94;
            if (this.ShowMinorFactionsToggle != 0) {
                x8 = this.ShowMinorFactionsToggle;
                goto L_1D75C48;
            }
            x0 = t2;
            goto L_1D75C74;
            L_1D75C94:
            x0 = 1;
            goto L_1D75C54;
        }

        // RVA: 0x1D75B60 Offset: 0x1D75B60
        private void RefreshAcceptButton()
        {
            if ((*(0x3B09D47) & 1) != 0) {
                x19 = this;
                goto L_1D75B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>.get_FirstSelectedItem()));
            *(0x3B09D47) = 1;
            L_1D75B98:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1D75C18;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0xA0);
                x21 = t1;
                goto L_1D75BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0xA0);
            x21 = t1;
            L_1D75BD4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D75BF4;
            }
            if (x20 != 0) goto L_1D75C04;
            x0 = t2;
            x1 = 1;
            goto L_1D75C18;
            L_1D75BF4:
            if (x20 == 0) {
                x1 = (this.allowNone != 0 ? 1 : 0);
                goto L_1D75C18;
            }
            L_1D75C04:
            UnityEngine.UI.Selectable.set_interactable(x20, (this.allowNone != 0 ? 1 : 0)); // tail call
            return;
            L_1D75C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D75C9C Offset: 0x1D75C9C
        private void Sorter_Applying(ListSorter sender)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1D75CA4 Offset: 0x1D75CA4
        private void ItemList_SelectedItemChanged(ScrollList<Faction> sender, Faction oldItem, Faction newItem)
        {
            Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.RefreshAcceptButton(this); // tail call
            return;
        }

        // RVA: 0x1D75CA8 Offset: 0x1D75CA8
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1D75CB0 Offset: 0x1D75CB0
        private void <awake>b__26_0()
        {
            if ((*(0x3B09D48) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D75CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>.get_SelectedItems()));
            *(0x3B09D48) = 1;
            L_1D75CE8:
            if (this.FactionPicked == 0) goto L_1D75D30;
            if (this.ItemList == 0) goto L_1D75D3C;
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(this.ItemList + 0xB8));
            goto MEM64(this.FactionPicked + 0x18); // indirect jump / switch
            L_1D75D30:
            return;
            L_1D75D3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D75D40 Offset: 0x1D75D40
        private bool <refresh>b__28_0(Faction e)
        {
            return Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.ShouldShowFactionInList(this, e); // tail call
        }

        // RVA: 0x1D75D44 Offset: 0x1D75D44
        private bool <refresh>b__28_1(Faction e)
        {
            return Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.ShouldShowFactionInList(this, e); // tail call
        }
    }
}
