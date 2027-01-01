// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 737
// ============================================================================
private sealed class FleetsHelper.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public Sector localSector; // 0x10
    public Vector3 localPosition; // 0x18

    // ---- Methods ----

    // RVA: 0x1E7F010 Offset: 0x1E7F010
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E7F6BC Offset: 0x1E7F6BC
    internal float <GetOrderedPlayerFleets>b__0(Fleet e)
    {
        return Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.GetDistanceOfFleetFromLocalUnit(e, this.localSector, x2); // tail call
    }
}
