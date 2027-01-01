// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ComponentTrade
// TypeDefIndex: 801
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ComponentTrade
{
    public class ComponentTradeColumnHeaderGroup : ColumnHeaderGroupUI
    {
        // ---- Fields ----
        public ComponentTradeItemList ItemList; // 0x30

        // ---- Methods ----

        // RVA: 0x1E960B8 Offset: 0x1E960B8
        protected override void applySort()
        {
            if ((*(0x3B0A628) & 1) != 0) {
                x19 = this;
                goto L_1E960E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ComponentTradeSortMode>()));
            *(0x3B0A628) = 1;
            L_1E960E4:
            Pixelfactor.IP.UI.ColumnHeaderGroupUI.applySort(this);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1E9612C;
            }
            t1 = UnityEngine.Component.GetComponent<object>(MEM64(this + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9612C;
            }
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_1E9612C;
            }
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.SortItems(this.ItemList, MEM32(t1 + 0x18), MEM32(this + 0x28)); // tail call
            return;
            L_1E9612C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E96198 Offset: 0x1E96198
        public void .ctor()
        {
            Pixelfactor.IP.UI.ColumnHeaderGroupUI.ctor(this); // tail call
            return;
        }
    }
}
