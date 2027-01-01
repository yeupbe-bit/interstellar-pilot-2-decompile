// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitInfo
// TypeDefIndex: 399
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitInfo
{
    public class HangarBayList : ScrollList<UnitHangarBay>
    {
        // ---- Methods ----

        // RVA: 0x2187DD4 Offset: 0x2187DD4
        public void .ctor()
        {
            if ((*(0x3B0C199) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitHangarBay>));
                goto L_2187E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitHangarBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<UnitHangarBay>));
            *(0x3B0C199) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitHangarBay>));
            L_2187E14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitHangarBay>..ctor()));
                goto L_2187E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitHangarBay>..ctor()));
            L_2187E2C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
