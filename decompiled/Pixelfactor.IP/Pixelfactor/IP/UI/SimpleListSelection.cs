// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 266
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SimpleListSelection : MonoBehaviour
    {
        // ---- Fields ----
        private List<SimpleListSelectionItem> items; // 0x18
        private SimpleListSelectionItem selectedItem; // 0x20
        public bool SelectFirstByDefault; // 0x28
        private SimpleListSelection.SelectedItemChangedHandler SelectedItemChanged; // 0x30

        // ---- Methods ----

        // RVA: 0x20AE37C Offset: 0x20AE37C
        public void add_SelectedItemChanged(SimpleListSelection.SelectedItemChangedHandler value)
        {
            if ((*(0x3B0B981) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_20AE3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.SimpleListSelection.SelectedItemChangedHandler));
            *(0x3B0B981) = 1;
            L_20AE3B0:
            x20 = (this + 0x30);
            x21 = this.SelectedItemChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.SimpleListSelection.SelectedItemChangedHandler));
            L_20AE3BC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_20AE3E4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_20AE410;
            }
            x8 = t1;
            L_20AE3E4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_20AE3BC;
            }
            return;
            L_20AE410:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x20AE418 Offset: 0x20AE418
        public void remove_SelectedItemChanged(SimpleListSelection.SelectedItemChangedHandler value)
        {
            if ((*(0x3B0B982) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_20AE44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.SimpleListSelection.SelectedItemChangedHandler));
            *(0x3B0B982) = 1;
            L_20AE44C:
            x20 = (this + 0x30);
            x21 = this.SelectedItemChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.SimpleListSelection.SelectedItemChangedHandler));
            L_20AE458:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_20AE480;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_20AE4AC;
            }
            x8 = t1;
            L_20AE480:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_20AE458;
            }
            return;
            L_20AE4AC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x20AE4B4 Offset: 0x20AE4B4
        public SimpleListSelectionItem get_SelectedItem()
        {
            return this.selectedItem;
        }

        // RVA: 0x20AE4BC Offset: 0x20AE4BC
        public void set_SelectedItem(SimpleListSelectionItem value)
        {
            if ((*(0x3B0B983) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20AE4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B983) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20AE4F8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.selectedItem;
                goto L_20AE510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x20);
            x21 = this.selectedItem;
            L_20AE510:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_20AE598;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                x22 = MEM64(x20);
                goto L_20AE54C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            x22 = MEM64(x20);
            L_20AE54C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20AE56C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20AE5A8;
            }
            Pixelfactor.IP.UI.SimpleListSelectionItem.Awake(MEM64(x20));
            L_20AE56C:
            if (this.SelectedItemChanged == 0) goto L_20AE598;
            goto MEM64(this.SelectedItemChanged + 0x18); // indirect jump / switch
            L_20AE598:
            return;
            L_20AE5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AE60C Offset: 0x20AE60C
        public IEnumerable<SimpleListSelectionItem> get_Items()
        {
            return this.items;
        }

        // RVA: 0x20AE614 Offset: 0x20AE614
        public void SelectFirstItem()
        {
            if ((*(0x3B0B984) & 1) != 0) {
                x19 = this;
                goto L_20AE640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentInChildren<SimpleListSelectionItem>()));
            *(0x3B0B984) = 1;
            L_20AE640:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20AE674;
            }
            t2 = UnityEngine.GameObject.GetComponentInChildren<object>(t1);
            Pixelfactor.IP.UI.SimpleListSelection.set_SelectedItem(this, t2); // tail call
            return;
            L_20AE674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AE678 Offset: 0x20AE678
        public void RegisterItem(SimpleListSelectionItem item)
        {
            if ((*(0x3B0B985) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                goto L_20AE6B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SimpleListSelectionItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SimpleListSelectionItem>.Contains()));
            *(0x3B0B985) = 1;
            L_20AE6B4:
            if (this.items == 0) {
                x0 = this.items;
                goto L_20AE758;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.items, item);
            if ((t1 & 1) == 0) goto L_20AE6E0;
            return;
            L_20AE6E0:
            if (this.items == 0) {
                x0 = this.items;
                goto L_20AE758;
            }
            MEM32(this.items + 0x1C) = (MEM32(this.items + 0x1C) + 1);
            if (MEM64(this.items + 0x10) == 0) {
                x0 = this.items;
                goto L_20AE758;
            }
            if (MEM64(this.items + 0x18) >= MEM32(MEM64(this.items + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<SimpleListSelectionItem>.Add());
                goto L_20AE73C;
            }
            MEM32(this.items + 0x18) = (MEM64(this.items + 0x18) + 1);
            MEM64((MEM64(this.items + 0x10) + MEM64(this.items + 0x18)) + 0x20) = item;
            IL2CPP_WRITE_BARRIER(((MEM64(this.items + 0x10) + MEM64(this.items + 0x18)) + 0x20), item); // tail call
            return;
            L_20AE73C:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.items + 0x10) + MEM64(this.items + 0x18)) + 0x20), item); // tail call
            return;
            L_20AE758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AE75C Offset: 0x20AE75C
        public bool DeregisterItem(SimpleListSelectionItem item)
        {
            if ((*(0x3B0B986) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = item;
                goto L_20AE798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SimpleListSelectionItem>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B986) = 1;
            L_20AE798:
            if (this.items == 0) {
                x0 = this.items;
                goto L_20AE80C;
            }
            t1 = System.Collections.Generic.List<object>.Remove(this.items, item);
            if ((t1 & 1) == 0) goto L_20AE7FC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.selectedItem;
                goto L_20AE7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.selectedItem;
            L_20AE7D4:
            t2 = UnityEngine.Object.op_Equality(item, x21);
            if ((t2 & 1) == 0) goto L_20AE7F4;
            Pixelfactor.IP.UI.SimpleListSelection.set_SelectedItem(this, 0);
            L_20AE7F4:
            x0 = 1;
            goto L_20AE800;
            L_20AE7FC:
            x0 = 0;
            L_20AE800:
            return x0;
            L_20AE80C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AE810 Offset: 0x20AE810
        private void Start()
        {
            if (this.SelectFirstByDefault == 0) goto L_20AE81C;
            Pixelfactor.IP.UI.SimpleListSelection.SelectFirstItem(this); // tail call
            return;
            L_20AE81C:
            return;
        }

        // RVA: 0x20AE820 Offset: 0x20AE820
        public void .ctor()
        {
            if ((*(0x3B0B987) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<SimpleListSelectionItem>));
                goto L_20AE860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SimpleListSelectionItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SimpleListSelectionItem>));
            *(0x3B0B987) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<SimpleListSelectionItem>));
            L_20AE860:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20AE8AC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.SelectFirstByDefault = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20AE8AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
