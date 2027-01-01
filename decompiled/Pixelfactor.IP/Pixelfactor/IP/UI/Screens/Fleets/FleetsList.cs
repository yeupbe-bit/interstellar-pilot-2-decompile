// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 740
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetsList : ScrollList<Fleet>
    {
        // ---- Methods ----

        // RVA: 0x1E7F7B0 Offset: 0x1E7F7B0
        public void .ctor()
        {
            if ((*(0x3B0A521) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Fleet>));
                goto L_1E7F7F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Fleet>));
            *(0x3B0A521) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Fleet>));
            L_1E7F7F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>..ctor()));
                goto L_1E7F808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Fleet>..ctor()));
            L_1E7F808:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
