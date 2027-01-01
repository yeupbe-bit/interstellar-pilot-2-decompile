// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 505
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public class SkirmishTeamList : ScrollList<SkirmishTeam>
    {
        // ---- Methods ----

        // RVA: 0x21B6F48 Offset: 0x21B6F48
        public void .ctor()
        {
            if ((*(0x3B0C34A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>));
                goto L_21B6F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>));
            *(0x3B0C34A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>));
            L_21B6F88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>..ctor()));
                goto L_21B6FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>..ctor()));
            L_21B6FA0:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
