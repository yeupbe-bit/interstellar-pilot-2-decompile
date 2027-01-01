// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Components.SectorFilter
// TypeDefIndex: 943
// ============================================================================
namespace Pixelfactor.IP.UI.Components.SectorFilter
{
    public class SectorFilterList : ScrollList<SectorFilterItem>
    {
        // ---- Methods ----

        // RVA: 0x1EBF1F4 Offset: 0x1EBF1F4
        public void .ctor()
        {
            if ((*(0x3B0A80E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SectorFilterItem>));
                goto L_1EBF234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorFilterItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<SectorFilterItem>));
            *(0x3B0A80E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SectorFilterItem>));
            L_1EBF234:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorFilterItem>..ctor()));
                goto L_1EBF24C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorFilterItem>..ctor()));
            L_1EBF24C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
