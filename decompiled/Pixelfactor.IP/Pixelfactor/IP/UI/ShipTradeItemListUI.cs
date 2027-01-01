// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 256
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ShipTradeItemListUI : ScrollList<ShipTraderItemWrapper>
    {
        // ---- Fields ----
        public ShipTradeScreen ShipTradeUI; // 0xF8

        // ---- Methods ----

        // RVA: 0x20ABD44 Offset: 0x20ABD44
        public void .ctor()
        {
            if ((*(0x3B0B966) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>));
                goto L_20ABD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>));
            *(0x3B0B966) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>));
            L_20ABD84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>..ctor()));
                goto L_20ABD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>..ctor()));
            L_20ABD9C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
