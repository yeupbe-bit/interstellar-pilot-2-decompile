// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1964
// ============================================================================
public struct FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem
{
    // ---- Fields ----
    public Sector Sector; // 0x0

    // ---- Methods ----

    // RVA: 0x20EF88C Offset: 0x20EF88C
    public void .ctor(Sector sector)
    {
        this.Sector = sector;
        IL2CPP_WRITE_BARRIER(this, sector); // tail call
        return;
    }
}
