// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetPicker
// TypeDefIndex: 749
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetPicker
{
    public class FleetPickerList : ScrollList<FleetPickerItem>
    {
        // ---- Fields ----
        public FleetPickerListGenericItem NoneFleetItemPrefab; // 0xF8
        public FleetPickerListGenericItem CreateNewFleetItemPrefab; // 0x100

        // ---- Methods ----

        // RVA: 0x1E82AE4 Offset: 0x1E82AE4
        public override GameObject GetItemPrefab(FleetPickerItem item)
        {
            if ((*(0x3B0A54A) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = item;
                goto L_1E82B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>.GetItemPrefab()));
            *(0x3B0A54A) = 1;
            L_1E82B14:
            if (item == 0) goto L_1E82B40;
            if (MEM32(item + 0x18) == 0) goto L_1E82B50;
            if (MEM32(item + 0x18) != 1) goto L_1E82B40;
            if (this.CreateNewFleetItemPrefab == 0) {
                x0 = this.CreateNewFleetItemPrefab;
                goto L_1E82B58;
            }
            L_1E82B30:
            return UnityEngine.Component.get_gameObject(this.CreateNewFleetItemPrefab); // tail call
            L_1E82B40:
            return MEM64(this + 0x88);
            L_1E82B50:
            if (this.NoneFleetItemPrefab != 0) goto L_1E82B30;
            x0 = this.NoneFleetItemPrefab;
            L_1E82B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82B5C Offset: 0x1E82B5C
        public void .ctor()
        {
            if ((*(0x3B0A54B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>));
                goto L_1E82B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>));
            *(0x3B0A54B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>));
            L_1E82B9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>..ctor()));
                goto L_1E82BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FleetPickerItem>..ctor()));
            L_1E82BB4:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
