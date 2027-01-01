// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetFormations
// TypeDefIndex: 760
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetFormations
{
    public class FleetFormationStyleList : ScrollList<FleetFormationStyle>
    {
        // ---- Methods ----

        // RVA: 0x1E85530 Offset: 0x1E85530
        public void .ctor()
        {
            if ((*(0x3B0A56D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>));
                goto L_1E85570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>));
            *(0x3B0A56D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>));
            L_1E85570:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>..ctor()));
                goto L_1E85588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>..ctor()));
            L_1E85588:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
