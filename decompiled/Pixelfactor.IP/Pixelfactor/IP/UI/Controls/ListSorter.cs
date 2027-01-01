// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 917
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ListSorter : MonoBehaviour
    {
        // ---- Fields ----
        private ListSorter.ListSorterApplyingHandler Applying; // 0x18
        public Sort SortOrder; // 0x20

        // ---- Methods ----

        // RVA: 0x1EBA150 Offset: 0x1EBA150
        public void add_Applying(ListSorter.ListSorterApplyingHandler value)
        {
            if ((*(0x3B0A7CB) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBA184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            *(0x3B0A7CB) = 1;
            L_1EBA184:
            x20 = (this + 0x18);
            x21 = this.Applying;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            L_1EBA190:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBA1B8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBA1E4;
            }
            x8 = t1;
            L_1EBA1B8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBA190;
            }
            return;
            L_1EBA1E4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBA1EC Offset: 0x1EBA1EC
        public void remove_Applying(ListSorter.ListSorterApplyingHandler value)
        {
            if ((*(0x3B0A7CC) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBA220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            *(0x3B0A7CC) = 1;
            L_1EBA220:
            x20 = (this + 0x18);
            x21 = this.Applying;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            L_1EBA22C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBA254;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBA280;
            }
            x8 = t1;
            L_1EBA254:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBA22C;
            }
            return;
            L_1EBA280:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBA288 Offset: 0x1EBA288
        public virtual int GetSortMode()
        {
            return 0;
        }

        // RVA: 0x1EBA290 Offset: 0x1EBA290
        public virtual void SetSortMode(int sortType)
        {
            return;
        }

        // RVA: 0x1EBA294 Offset: 0x1EBA294
        public virtual List<string> GetSortOptionNames()
        {
            if ((*(0x3B0A7CD) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_1EBA2D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            *(0x3B0A7CD) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<string>));
            L_1EBA2D0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EBA300;
            System.Collections.Generic.List<object>.ctor(x0);
            return x0;
            L_1EBA300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA304 Offset: 0x1EBA304
        public virtual void Apply()
        {
            if (this.Applying == 0) goto L_1EBA320;
            goto MEM64(this.Applying + 0x18); // indirect jump / switch
            L_1EBA320:
            return;
        }

        // RVA: 0x1EBA324 Offset: 0x1EBA324
        public void .ctor()
        {
            this.SortOrder = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
