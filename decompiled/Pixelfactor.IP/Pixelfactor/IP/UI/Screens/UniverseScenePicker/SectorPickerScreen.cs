// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseScenePicker
// TypeDefIndex: 374
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseScenePicker
{
    public class SectorPickerScreen : ScreenBase
    {
        // ---- Fields ----
        private SectorPickerScreen.ScenePickedHandler ScenePicked; // 0xA8
        public bool AllowNone; // 0xB0
        public SectorPickerItemList ItemList; // 0xB8
        public Button ConfirmButton; // 0xC0
        public Button CancelButton; // 0xC8
        public Text TitleText; // 0xD0
        public bool ConfirmOnSelectionWhenSingleItem; // 0xD8

        // ---- Methods ----

        // RVA: 0x2177750 Offset: 0x2177750
        public void add_ScenePicked(SectorPickerScreen.ScenePickedHandler value)
        {
            if ((*(0x3B0C0FC) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2177784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ScenePickedHandler));
            *(0x3B0C0FC) = 1;
            L_2177784:
            x20 = (this + 0xA8);
            x21 = this.ScenePicked;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ScenePickedHandler));
            L_2177790:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21777B8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21777E4;
            }
            x8 = t1;
            L_21777B8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2177790;
            }
            return;
            L_21777E4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21777EC Offset: 0x21777EC
        public void remove_ScenePicked(SectorPickerScreen.ScenePickedHandler value)
        {
            if ((*(0x3B0C0FD) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2177820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ScenePickedHandler));
            *(0x3B0C0FD) = 1;
            L_2177820:
            x20 = (this + 0xA8);
            x21 = this.ScenePicked;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ScenePickedHandler));
            L_217782C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2177854;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2177880;
            }
            x8 = t1;
            L_2177854:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_217782C;
            }
            return;
            L_2177880:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2177888 Offset: 0x2177888
        protected override void awake()
        {
            if ((*(0x3B0C0FE) & 1) != 0) {
                x19 = this;
                goto L_21778F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ConfirmButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<SectorPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C0FE) = 1;
            L_21778F4:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.ConfirmButton == 0) goto L_21779F4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21779F4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ConfirmButtonClick()));
            if (MEM64(this.ConfirmButton + 0xF8) == 0) goto L_21779F4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_21779F4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21779F4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_21779F4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<SectorPickerItem>));
            if (x0 == 0) goto L_21779F4;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_21779F4;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0); // tail call
            return;
            L_21779F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21779F8 Offset: 0x21779F8
        public bool get_AutoConfirmOnSelection()
        {
            if (this.ConfirmOnSelectionWhenSingleItem == 0) goto L_2177A1C;
            if (this.ItemList == 0) {
                x0 = this;
                goto L_2177A28;
            }
            x0 = (MEM8(this.ItemList + 0x29) == 0 ? 1 : 0);
            goto L_2177A20;
            L_2177A1C:
            x0 = 0;
            L_2177A20:
            return x0;
            L_2177A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2177A2C Offset: 0x2177A2C
        private void ItemList_SelectedItemChanged(ScrollList<SectorPickerItem> sender, SectorPickerItem oldItem, SectorPickerItem newItem)
        {
            if ((*(0x3B0C0FF) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = oldItem;
                x20 = sender;
                x3 = newItem;
                goto L_2177A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SectorPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.get_SelectedItems()));
            *(0x3B0C0FF) = 1;
            L_2177A74:
            if (this.ConfirmOnSelectionWhenSingleItem == 0) goto L_2177AC0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_2177A94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_2177A94:
            t1 = UnityEngine.Object.op_Inequality(sender, 0);
            if ((t1 & 1) == 0) goto L_2177AC0;
            if (this.ConfirmOnSelectionWhenSingleItem == 0) goto L_2177AC0;
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_2177B0C;
            }
            if (MEM8(this.ItemList + 0x29) == 0) {
                x8 = this.ItemList;
                goto L_2177ACC;
            }
            L_2177AC0:
            return;
            L_2177ACC:
            if (this.ScenePicked == 0) goto L_2177AC0;
            t2 = System.Linq.Enumerable.ToList<object>(MEM64(x8 + 0xB8));
            goto MEM64(this.ScenePicked + 0x18); // indirect jump / switch
            L_2177B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2177B10 Offset: 0x2177B10
        private void ConfirmButtonClick()
        {
            if ((*(0x3B0C100) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2177B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SectorPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.get_SelectedItems()));
            *(0x3B0C100) = 1;
            L_2177B48:
            if (this.ScenePicked == 0) goto L_2177B90;
            if (this.ItemList == 0) goto L_2177B9C;
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(this.ItemList + 0xB8));
            goto MEM64(this.ScenePicked + 0x18); // indirect jump / switch
            L_2177B90:
            return;
            L_2177B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2177BA0 Offset: 0x2177BA0
        private void CancelButtonClick()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x2177BA8 Offset: 0x2177BA8
        protected override void refresh()
        {
            if ((*(0x3B0C101) & 1) != 0) {
                x19 = this;
                goto L_2177BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.Refresh()));
            *(0x3B0C101) = 1;
            L_2177BD4:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_2177C40;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList);
            if (this.ConfirmButton == 0) {
                x0 = this.ConfirmButton;
                goto L_2177C40;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ConfirmButton);
            if (this.ConfirmOnSelectionWhenSingleItem == 0) {
                x0 = t1;
                goto L_2177C38;
            }
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_2177C40;
            }
            if (t1 == 0) {
                x0 = t1;
                x1 = (MEM8(this.ItemList + 0x29) != 0 ? 1 : 0);
                goto L_2177C40;
            }
            L_2177C28:
            UnityEngine.GameObject.SetActive(t1, (MEM8(this.ItemList + 0x29) != 0 ? 1 : 0)); // tail call
            return;
            L_2177C38:
            if (x0 != 0) goto L_2177C28;
            x1 = 1;
            L_2177C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2177C44 Offset: 0x2177C44
        public static List<SectorPickerItem> GetItemsFromScenes(List<Sector> scenes, bool allowNone)
        {
            if ((*(0x3B0C102) & 1) != 0) {
                x1 = allowNone;
                x19 = &slot(typeof(System.Collections.Generic.List<SectorPickerItem>));
                x20 = scenes;
                x21 = allowNone;
                x22 = 0x3b0c000;
                goto L_2177CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorPickerItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
            *(0x3B0C102) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<SectorPickerItem>));
            x22 = 0x3b0c000;
            L_2177CE0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2177EC4;
            System.Collections.Generic.List<object>.ctor(x0);
            if ((allowNone & 1) == 0) {
                x19 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
                x24 = &slot(methodof(System.Collections.Generic.List<SectorPickerItem>.Add()));
                goto L_2177DAC;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
            if (x0 == 0) {
                x19 = x0;
                goto L_2177EC4;
            }
            MEM8(x0 + 0x10) = 1;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), 0);
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) {
                x19 = x0;
                goto L_2177EC4;
            }
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x19 = x0;
                x21 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
                x24 = &slot(methodof(System.Collections.Generic.List<SectorPickerItem>.Add()));
                x9 = methodof(System.Collections.Generic.List<SectorPickerItem>.Add());
                goto L_2177D94;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), x0);
            if (scenes != 0) {
                x19 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
                x24 = &slot(methodof(System.Collections.Generic.List<SectorPickerItem>.Add()));
                goto L_2177DB0;
            }
            x19 = x0;
            goto L_2177EC4;
            L_2177D94:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            L_2177DAC:
            if (scenes == 0) goto L_2177EC4;
            L_2177DB0:
            t1 = System.Collections.Generic.List<object>.GetEnumerator(scenes);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x26 = 1;
            L_2177DEC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2177E90;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2177EBC;
            MEM8(x0 + 0x10) = x26;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x21);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_2177EC0;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x20 = x0;
                x9 = MEM64(x24);
                goto L_2177E74;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_2177DEC;
            L_2177E74:
            System.Collections.Generic.List<object>.AddWithResize(x19, x20);
            goto L_2177DEC;
            L_2177E90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2177E9C:
            return x19;
            L_2177EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2177EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2177EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2177ED8;
            L_2177ED8:
            if (x1 != 1) {
                x20 = x0;
                goto L_2177F0C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_2177E9C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_2177F0C:
            x21 = 0;
            goto L_2177F18;
            L_2177F18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2177F30;
            _Unwind_Resume(x20);
            L_2177F30:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2177F3C Offset: 0x2177F3C
        public void .ctor()
        {
            this.AllowNone = 1;
            this.ConfirmOnSelectionWhenSingleItem = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
