// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1672
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class SkirmishSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MaxSkirmishTeams; // 0x18
        public int MaxSkirmishTeamShips; // 0x1C
        public List<Color> DefaultTeamColours; // 0x20

        // ---- Methods ----

        // RVA: 0x20262A8 Offset: 0x20262A8
        public void .ctor()
        {
            if ((*(0x3B0B515) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Color>));
                goto L_20262E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Color>));
            *(0x3B0B515) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Color>));
            L_20262E8:
            this.MaxSkirmishTeams = *(0x2B43B30);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2026338;
            System.Collections.Generic.List<Color>.ctor(x0);
            this.DefaultTeamColours = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2026338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
