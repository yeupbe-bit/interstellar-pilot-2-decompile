// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitCargo
// TypeDefIndex: 410
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitCargo
{
    public class ShipCargoItemList : ScrollList<CargoBayItem>
    {
        // ---- Methods ----

        // RVA: 0x218EFC4 Offset: 0x218EFC4
        public void .ctor()
        {
            if ((*(0x3B0C1DB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>));
                goto L_218F004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>));
            *(0x3B0C1DB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>));
            L_218F004:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>..ctor()));
                goto L_218F01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>..ctor()));
            L_218F01C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
