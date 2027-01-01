// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 215
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScenariosUI : ScenarioUI
    {
        // ---- Methods ----

        // RVA: 0x1F9C0EC Offset: 0x1F9C0EC
        public void .ctor()
        {
            MEM8(this + 0x110) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
