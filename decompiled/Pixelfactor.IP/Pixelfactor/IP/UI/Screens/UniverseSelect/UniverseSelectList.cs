// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseSelect
// TypeDefIndex: 367
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseSelect
{
    public class UniverseSelectList : ScrollList<ScenarioInfo>
    {
        // ---- Methods ----

        // RVA: 0x2176EA0 Offset: 0x2176EA0
        public void .ctor()
        {
            if ((*(0x3B0C0F2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>));
                goto L_2176EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>));
            *(0x3B0C0F2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>));
            L_2176EE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>..ctor()));
                goto L_2176EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>..ctor()));
            L_2176EF8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
