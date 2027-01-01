// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 509
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public class SkirmishTeamShipLabelList : ScrollList<SkirmishShipItem>
    {
        // ---- Methods ----

        // RVA: 0x21B74C4 Offset: 0x21B74C4
        public void .ctor()
        {
            if ((*(0x3B0C351) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>));
                goto L_21B7504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>));
            *(0x3B0C351) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>));
            L_21B7504:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>..ctor()));
                goto L_21B751C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>..ctor()));
            L_21B751C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
