// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.MultiCargoPicker
// TypeDefIndex: 666
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.MultiCargoPicker
{
    public class MultiCargoPickerList : ScrollList<MultiCargoPickerItem>
    {
        // ---- Methods ----

        // RVA: 0x21E8DC0 Offset: 0x21E8DC0
        public void .ctor()
        {
            if ((*(0x3B0C57E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>));
                goto L_21E8E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>));
            *(0x3B0C57E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>));
            L_21E8E00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>..ctor()));
                goto L_21E8E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>..ctor()));
            L_21E8E18:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
