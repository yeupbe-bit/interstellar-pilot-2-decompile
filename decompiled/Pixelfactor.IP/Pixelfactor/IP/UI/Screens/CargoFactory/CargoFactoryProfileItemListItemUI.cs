// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 841
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryProfileItemListItemUI : ScrollListItem<CargoFactoryProfileItem>
    {
        // ---- Fields ----
        public CargoFactoryProfileItemUI ProfileItemUI; // 0x38

        // ---- Methods ----

        // RVA: 0x1EA14EC Offset: 0x1EA14EC
        public override void Refresh()
        {
            if ((*(0x3B0A6C1) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryProfileItem>.Refresh()));
                goto L_1EA1520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryProfileItem>.Refresh()));
            *(0x3B0A6C1) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryProfileItem>.Refresh()));
            L_1EA1520:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (this.ProfileItemUI == 0) {
                x0 = this.ProfileItemUI;
                goto L_1EA1544;
            }
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.Refresh(this.ProfileItemUI, MEM64(this + 0x18)); // tail call
            return;
            L_1EA1544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1548 Offset: 0x1EA1548
        public void .ctor()
        {
            if ((*(0x3B0A6C2) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryProfileItem>..ctor()));
                goto L_1EA157C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryProfileItem>..ctor()));
            *(0x3B0A6C2) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoFactoryProfileItem>..ctor()));
            L_1EA157C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
