// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders
// TypeDefIndex: 566
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders
{
    public class OrdersScreenShipList : ScrollList<Unit>
    {
        // ---- Methods ----

        // RVA: 0x21D0170 Offset: 0x21D0170
        public void .ctor()
        {
            if ((*(0x3B0C44E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
                goto L_21D01B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            *(0x3B0C44E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            L_21D01B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
                goto L_21D01C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            L_21D01C8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
