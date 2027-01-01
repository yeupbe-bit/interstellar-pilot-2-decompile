// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitPicker
// TypeDefIndex: 394
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitPicker
{
    public class UnitPickerItemList : ScrollList<UnitPickerItem>
    {
        // ---- Methods ----

        // RVA: 0x2186D1C Offset: 0x2186D1C
        public void .ctor()
        {
            if ((*(0x3B0C18B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitPickerItem>));
                goto L_2186D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<UnitPickerItem>));
            *(0x3B0C18B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitPickerItem>));
            L_2186D5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitPickerItem>..ctor()));
                goto L_2186D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitPickerItem>..ctor()));
            L_2186D74:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
