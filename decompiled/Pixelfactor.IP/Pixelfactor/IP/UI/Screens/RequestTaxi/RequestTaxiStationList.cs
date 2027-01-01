// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.RequestTaxi
// TypeDefIndex: 539
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.RequestTaxi
{
    public class RequestTaxiStationList : ScrollList<Unit>
    {
        // ---- Methods ----

        // RVA: 0x21C4440 Offset: 0x21C4440
        public void .ctor()
        {
            if ((*(0x3B0C3E3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
                goto L_21C4480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            *(0x3B0C3E3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            L_21C4480:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
                goto L_21C4498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            L_21C4498:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
