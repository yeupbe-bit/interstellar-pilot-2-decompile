// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.RequestTaxi
// TypeDefIndex: 536
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.RequestTaxi
{
    public class RequestTaxiSceneList : ScrollList<Sector>
    {
        // ---- Methods ----

        // RVA: 0x21C3A14 Offset: 0x21C3A14
        public void .ctor()
        {
            if ((*(0x3B0C3DA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Sector>));
                goto L_21C3A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Sector>));
            *(0x3B0C3DA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Sector>));
            L_21C3A54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Sector>..ctor()));
                goto L_21C3A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Sector>..ctor()));
            L_21C3A6C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
