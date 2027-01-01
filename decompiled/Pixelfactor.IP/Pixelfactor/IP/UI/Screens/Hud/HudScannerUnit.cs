// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 697
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public struct HudScannerUnit
    {
        // ---- Fields ----
        public Unit Unit; // 0x0
        public float DistanceFromLocalUnitIgnoringY; // 0x8

        // ---- Methods ----

        // RVA: 0x21F251C Offset: 0x21F251C
        public void .ctor(Unit unit, float distance)
        {
            this.Unit = unit;
            this.DistanceFromLocalUnitIgnoringY = 0;
            IL2CPP_WRITE_BARRIER(this, unit);
            this.DistanceFromLocalUnitIgnoringY = f0;
            return;
        }
    }
}
