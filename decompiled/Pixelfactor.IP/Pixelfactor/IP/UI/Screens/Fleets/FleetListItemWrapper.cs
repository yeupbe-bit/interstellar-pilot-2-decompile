// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 735
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetListItemWrapper : ScrollListItem<Fleet>
    {
        // ---- Fields ----
        public FleetListItem ListItemDisplay; // 0x38

        // ---- Methods ----

        // RVA: 0x1E7EAD4 Offset: 0x1E7EAD4
        public override void Refresh()
        {
            if ((*(0x3B0A515) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Fleet>.Refresh()));
                goto L_1E7EB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Fleet>.Refresh()));
            *(0x3B0A515) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Fleet>.Refresh()));
            L_1E7EB08:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (this.ListItemDisplay == 0) {
                x0 = this.ListItemDisplay;
                goto L_1E7EB2C;
            }
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.Refresh(this.ListItemDisplay, MEM64(this + 0x18)); // tail call
            return;
            L_1E7EB2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7EB30 Offset: 0x1E7EB30
        public void .ctor()
        {
            if ((*(0x3B0A516) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Fleet>..ctor()));
                goto L_1E7EB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Fleet>..ctor()));
            *(0x3B0A516) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Fleet>..ctor()));
            L_1E7EB64:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
