// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 325
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class DockedUnitListItem : ScrollListItem<UnitComponentHolder>
    {
        // ---- Methods ----

        // RVA: 0x2158518 Offset: 0x2158518
        public override void Refresh()
        {
            if ((*(0x3B0BFD4) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>.Refresh()));
                goto L_215854C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>.Refresh()));
            *(0x3B0BFD4) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>.Refresh()));
            L_215854C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this); // tail call
            return;
        }

        // RVA: 0x2158560 Offset: 0x2158560
        public void .ctor()
        {
            if ((*(0x3B0BFD5) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>..ctor()));
                goto L_2158594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>..ctor()));
            *(0x3B0BFD5) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>..ctor()));
            L_2158594:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
