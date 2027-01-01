// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseScenePicker
// TypeDefIndex: 371
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseScenePicker
{
    public class SectorPickerItemList : ScrollList<SectorPickerItem>
    {
        // ---- Methods ----

        // RVA: 0x2177388 Offset: 0x2177388
        public void .ctor()
        {
            if ((*(0x3B0C0F9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>));
                goto L_21773C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>));
            *(0x3B0C0F9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>));
            L_21773C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>..ctor()));
                goto L_21773E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>..ctor()));
            L_21773E0:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
