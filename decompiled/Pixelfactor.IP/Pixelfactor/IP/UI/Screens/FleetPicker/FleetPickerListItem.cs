// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetPicker
// TypeDefIndex: 751
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetPicker
{
    public class FleetPickerListItem : ScrollListItem<FleetPickerItem>
    {
        // ---- Fields ----
        public FleetListItem ListItemDisplay; // 0x38

        // ---- Methods ----

        // RVA: 0x1E82C10 Offset: 0x1E82C10
        public override void Refresh()
        {
            if ((*(0x3B0A54D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>.Refresh()));
                goto L_1E82C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>.Refresh()));
            *(0x3B0A54D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>.Refresh()));
            L_1E82C44:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1E82C70;
            if (this.ListItemDisplay == 0) {
                x0 = this.ListItemDisplay;
                goto L_1E82C70;
            }
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.Refresh(this.ListItemDisplay, MEM64(MEM64(this + 0x18) + 0x10)); // tail call
            return;
            L_1E82C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E82C74 Offset: 0x1E82C74
        public void .ctor()
        {
            if ((*(0x3B0A54E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>..ctor()));
                goto L_1E82CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>..ctor()));
            *(0x3B0A54E) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>..ctor()));
            L_1E82CA8:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
