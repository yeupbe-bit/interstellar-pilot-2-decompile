// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPicker
// TypeDefIndex: 831
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPicker
{
    public class CargoPickerList : ScrollList<CargoPickerItem>
    {
        // ---- Methods ----

        // RVA: 0x1E9FF58 Offset: 0x1E9FF58
        public void .ctor()
        {
            if ((*(0x3B0A6AD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>));
                goto L_1E9FF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>));
            *(0x3B0A6AD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>));
            L_1E9FF98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>..ctor()));
                goto L_1E9FFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPickerItem>..ctor()));
            L_1E9FFB0:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
