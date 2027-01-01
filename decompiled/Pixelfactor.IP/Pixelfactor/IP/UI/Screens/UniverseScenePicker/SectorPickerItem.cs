// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseScenePicker
// TypeDefIndex: 370
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseScenePicker
{
    public class SectorPickerItem
    {
        // ---- Fields ----
        public bool ShowExploredStatus; // 0x10
        public Sector Sector; // 0x18

        // ---- Methods ----

        // RVA: 0x2177378 Offset: 0x2177378
        public void .ctor()
        {
            this.ShowExploredStatus = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
