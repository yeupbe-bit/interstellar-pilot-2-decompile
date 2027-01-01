// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 251
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ShipComponentsItemList : ScrollList<ComponentBay>
    {
        // ---- Methods ----

        // RVA: 0x20AA58C Offset: 0x20AA58C
        public void SetItemsFromUnitComponents(UnitComponentHolder unitComponents)
        {
            if (unitComponents == 0) {
                x0 = this;
                x1 = unitComponents;
                goto L_20AA5BC;
            }
            t1 = Pixelfactor.IP.UI.Screens.ShipComponentsHelper.GetUnitVisibleBays(MEM64(unitComponents + 0x188));
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_20AA5BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA5C0 Offset: 0x20AA5C0
        public void .ctor()
        {
            if ((*(0x3B0B956) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
                goto L_20AA600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            *(0x3B0B956) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            L_20AA600:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
                goto L_20AA618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            L_20AA618:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
