// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 836
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryItemListItemUI : ScrollListItem<CargoFactoryItem>
    {
        // ---- Fields ----
        public CargoFactoryProfileItemUI ProfileItemUI; // 0x38
        public CargoFactoryItemStatusUI ItemStatusUI; // 0x40

        // ---- Methods ----

        // RVA: 0x1EA0CD8 Offset: 0x1EA0CD8
        public override void Refresh()
        {
            if ((*(0x3B0A6B9) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryItem>.Refresh()));
                goto L_1EA0D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryItem>.Refresh()));
            *(0x3B0A6B9) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryItem>.Refresh()));
            L_1EA0D0C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1EA0D48;
            if (this.ProfileItemUI == 0) {
                x0 = this.ProfileItemUI;
                goto L_1EA0D48;
            }
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.Refresh(this.ProfileItemUI, MEM64(MEM64(this + 0x18) + 0x10));
            if (this.ItemStatusUI == 0) {
                x0 = this.ItemStatusUI;
                goto L_1EA0D48;
            }
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryItemStatusUI.Refresh(this.ItemStatusUI, MEM64(this + 0x18)); // tail call
            return;
            L_1EA0D48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA0E78 Offset: 0x1EA0E78
        public void .ctor()
        {
            if ((*(0x3B0A6BA) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryItem>..ctor()));
                goto L_1EA0EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryItem>..ctor()));
            *(0x3B0A6BA) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryItem>..ctor()));
            L_1EA0EAC:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
