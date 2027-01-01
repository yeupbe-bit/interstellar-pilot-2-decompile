// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 926
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ScrollListBase : MonoBehaviour
    {
        // ---- Fields ----
        private ScrollListBase.SelectedItemsChangedHandler SelectedItemsChanged; // 0x18
        private ScrollListBase.ItemsChangedHandler ItemsChanged; // 0x20
        public bool CanEnableMultiSelect; // 0x28
        public bool IsMultiSelectEnabled; // 0x29

        // ---- Methods ----

        // RVA: 0x1EAE810 Offset: 0x1EAE810
        public void add_SelectedItemsChanged(ScrollListBase.SelectedItemsChangedHandler value)
        {
            if ((*(0x3B0A7DE) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EAE844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            *(0x3B0A7DE) = 1;
            L_1EAE844:
            x20 = (this + 0x18);
            x21 = this.SelectedItemsChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            L_1EAE850:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EAE878;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EAE8A4;
            }
            x8 = t1;
            L_1EAE878:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EAE850;
            }
            return;
            L_1EAE8A4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBB6CC Offset: 0x1EBB6CC
        public void remove_SelectedItemsChanged(ScrollListBase.SelectedItemsChangedHandler value)
        {
            if ((*(0x3B0A7DF) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBB700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            *(0x3B0A7DF) = 1;
            L_1EBB700:
            x20 = (this + 0x18);
            x21 = this.SelectedItemsChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            L_1EBB70C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBB734;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBB760;
            }
            x8 = t1;
            L_1EBB734:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBB70C;
            }
            return;
            L_1EBB760:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EB9E20 Offset: 0x1EB9E20
        public void add_ItemsChanged(ScrollListBase.ItemsChangedHandler value)
        {
            if ((*(0x3B0A7E0) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EB9E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.ItemsChangedHandler));
            *(0x3B0A7E0) = 1;
            L_1EB9E54:
            x20 = (this + 0x20);
            x21 = this.ItemsChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.ItemsChangedHandler));
            L_1EB9E60:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EB9E88;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EB9EB4;
            }
            x8 = t1;
            L_1EB9E88:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EB9E60;
            }
            return;
            L_1EB9EB4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBB768 Offset: 0x1EBB768
        public void remove_ItemsChanged(ScrollListBase.ItemsChangedHandler value)
        {
            if ((*(0x3B0A7E1) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBB79C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.ItemsChangedHandler));
            *(0x3B0A7E1) = 1;
            L_1EBB79C:
            x20 = (this + 0x20);
            x21 = this.ItemsChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.ItemsChangedHandler));
            L_1EBB7A8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBB7D0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBB7FC;
            }
            x8 = t1;
            L_1EBB7D0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBB7A8;
            }
            return;
            L_1EBB7FC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBB804 Offset: 0x1EBB804
        public virtual void ClearSelection()
        {
            return;
        }

        // RVA: 0x1EBB808 Offset: 0x1EBB808
        public virtual void SelectAll()
        {
            return;
        }

        // RVA: 0x1EBB80C Offset: 0x1EBB80C
        public virtual int get_SelectedItemCount()
        {
            return 0;
        }

        // RVA: 0x1EBB814 Offset: 0x1EBB814
        public virtual int get_TotalItemCount()
        {
            return 0;
        }

        // RVA: 0x1EBB81C Offset: 0x1EBB81C
        protected void RaiseSelectedItemsChanged()
        {
            if (this.SelectedItemsChanged == 0) goto L_1EBB838;
            goto MEM64(this.SelectedItemsChanged + 0x18); // indirect jump / switch
            L_1EBB838:
            return;
        }

        // RVA: 0x1EBB83C Offset: 0x1EBB83C
        protected void RaiseItemsChanged()
        {
            if (this.ItemsChanged == 0) goto L_1EBB858;
            goto MEM64(this.ItemsChanged + 0x18); // indirect jump / switch
            L_1EBB858:
            return;
        }

        // RVA: 0x1EBB85C Offset: 0x1EBB85C
        protected virtual void OnSelectedItemsChanged()
        {
            return;
        }

        // RVA: 0x1EBB860 Offset: 0x1EBB860
        public virtual void OnMultiSelectChanged()
        {
            return;
        }

        // RVA: 0x1EBB864 Offset: 0x1EBB864
        public virtual void DeselectAllExcept(ScrollListItemBase item)
        {
            return;
        }

        // RVA: 0x1EBB868 Offset: 0x1EBB868
        public void .ctor()
        {
            this.CanEnableMultiSelect = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
