// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup
// TypeDefIndex: 513
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup
{
    public class SkirmishTeamSetupShipList : ScrollList<SkirmishShipItem>
    {
        // ---- Fields ----
        public int TeamIndex; // 0xF8

        // ---- Methods ----

        // RVA: 0x21B8B68 Offset: 0x21B8B68
        public void .ctor()
        {
            if ((*(0x3B0C364) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>));
                goto L_21B8BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>));
            *(0x3B0C364) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>));
            L_21B8BA8:
            this.TeamIndex = -1;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>..ctor()));
                goto L_21B8BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>..ctor()));
            L_21B8BC8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
