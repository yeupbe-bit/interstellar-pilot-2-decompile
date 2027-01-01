// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ComponentTrade
// TypeDefIndex: 800
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ComponentTrade
{
    public class ComponentTradeBayList : ScrollList<ComponentBay>
    {
        // ---- Methods ----

        // RVA: 0x1E95FDC Offset: 0x1E95FDC
        protected override void update()
        {
            if ((*(0x3B0A626) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.TickVisibleItems()));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.update()));
                goto L_1E96028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.TickVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.update()));
            *(0x3B0A626) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.TickVisibleItems()));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.update()));
            L_1E96028:
            Pixelfactor.IP.UI.ScrollList<object>.update(this);
            Pixelfactor.IP.UI.ScrollList<object>.TickVisibleItems(this); // tail call
            return;
        }

        // RVA: 0x1E9604C Offset: 0x1E9604C
        public void .ctor()
        {
            if ((*(0x3B0A627) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
                goto L_1E9608C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            *(0x3B0A627) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            L_1E9608C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
                goto L_1E960A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            L_1E960A4:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
