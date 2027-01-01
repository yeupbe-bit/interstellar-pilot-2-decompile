// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 837
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryItemListUI : ScrollList<CargoFactoryItem>
    {
        // ---- Methods ----

        // RVA: 0x1EA0EC0 Offset: 0x1EA0EC0
        public void .ctor()
        {
            if ((*(0x3B0A6BB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoFactoryItem>));
                goto L_1EA0F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoFactoryItem>));
            *(0x3B0A6BB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoFactoryItem>));
            L_1EA0F00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryItem>..ctor()));
                goto L_1EA0F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryItem>..ctor()));
            L_1EA0F18:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
