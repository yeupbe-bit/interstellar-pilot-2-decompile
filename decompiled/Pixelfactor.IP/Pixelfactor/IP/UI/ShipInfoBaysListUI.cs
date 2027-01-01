// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 253
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ShipInfoBaysListUI : ScrollList<ComponentBay>
    {
        // ---- Methods ----

        // RVA: 0x20AAC44 Offset: 0x20AAC44
        public void .ctor()
        {
            if ((*(0x3B0B95C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
                goto L_20AAC84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            *(0x3B0B95C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            L_20AAC84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
                goto L_20AAC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            L_20AAC9C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
