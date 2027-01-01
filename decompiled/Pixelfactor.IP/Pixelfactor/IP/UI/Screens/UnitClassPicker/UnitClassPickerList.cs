// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitClassPicker
// TypeDefIndex: 405
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitClassPicker
{
    public class UnitClassPickerList : ScrollList<UnitClass>
    {
        // ---- Methods ----

        // RVA: 0x218D11C Offset: 0x218D11C
        public void .ctor()
        {
            if ((*(0x3B0C1D0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitClass>));
                goto L_218D15C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<UnitClass>));
            *(0x3B0C1D0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitClass>));
            L_218D15C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitClass>..ctor()));
                goto L_218D174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitClass>..ctor()));
            L_218D174:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
