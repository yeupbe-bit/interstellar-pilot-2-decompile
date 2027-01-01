// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 842
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryProfileItemListUI : ScrollList<CargoFactoryProfileItem>
    {
        // ---- Methods ----

        // RVA: 0x1EA1590 Offset: 0x1EA1590
        public void .ctor()
        {
            if ((*(0x3B0A6C3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoFactoryProfileItem>));
                goto L_1EA15D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryProfileItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoFactoryProfileItem>));
            *(0x3B0A6C3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoFactoryProfileItem>));
            L_1EA15D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryProfileItem>..ctor()));
                goto L_1EA15E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryProfileItem>..ctor()));
            L_1EA15E8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
