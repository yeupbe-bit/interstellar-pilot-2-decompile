// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetPicker
// TypeDefIndex: 750
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetPicker
{
    public class FleetPickerListGenericItem : ScrollListItem<FleetPickerItem>
    {
        // ---- Methods ----

        // RVA: 0x1E82BC8 Offset: 0x1E82BC8
        public void .ctor()
        {
            if ((*(0x3B0A54C) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>..ctor()));
                goto L_1E82BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>..ctor()));
            *(0x3B0A54C) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetPickerItem>..ctor()));
            L_1E82BFC:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
