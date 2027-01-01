// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2029
// ============================================================================
private struct BorderPatrolRouteCreator.BorderSector
{
    // ---- Fields ----
    public Sector Sector; // 0x0
    public int JumpDist; // 0x8

    // ---- Methods ----

    // RVA: 0x210C34C Offset: 0x210C34C
    public void .ctor(Sector sector, int jumpDist)
    {
        this.Sector = sector;
        IL2CPP_WRITE_BARRIER(this, sector);
        this.JumpDist = jumpDist;
        return;
    }
}
