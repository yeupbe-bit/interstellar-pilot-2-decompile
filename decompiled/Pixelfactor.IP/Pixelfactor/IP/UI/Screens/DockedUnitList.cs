// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 324
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class DockedUnitList : ScrollList<UnitComponentHolder>
    {
        // ---- Methods ----

        // RVA: 0x21584AC Offset: 0x21584AC
        public void .ctor()
        {
            if ((*(0x3B0BFD3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>));
                goto L_21584EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>));
            *(0x3B0BFD3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>));
            L_21584EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>..ctor()));
                goto L_2158504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>..ctor()));
            L_2158504:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
