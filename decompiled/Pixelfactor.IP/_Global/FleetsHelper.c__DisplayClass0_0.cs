// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 736
// ============================================================================
private sealed class FleetsHelper.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public bool includeSingleShips; // 0x10

    // ---- Methods ----

    // RVA: 0x1E7ECC0 Offset: 0x1E7ECC0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E7F6AC Offset: 0x1E7F6AC
    internal bool <GetPlayerFleets>b__0(Fleet e)
    {
        return Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ShouldShowFleet(e, this.includeSingleShips); // tail call
    }
}
