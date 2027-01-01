// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.TopPilots
// TypeDefIndex: 414
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.TopPilots
{
    public class TopPilotsList : ScrollList<Person>
    {
        // ---- Methods ----

        // RVA: 0x2191078 Offset: 0x2191078
        public void .ctor()
        {
            if ((*(0x3B0C1F2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Person>));
                goto L_21910B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Person>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Person>));
            *(0x3B0C1F2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Person>));
            L_21910B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Person>..ctor()));
                goto L_21910D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Person>..ctor()));
            L_21910D0:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
