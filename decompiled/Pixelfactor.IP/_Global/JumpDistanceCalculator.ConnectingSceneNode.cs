// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1591
// ============================================================================
private struct JumpDistanceCalculator.ConnectingSceneNode
{
    // ---- Fields ----
    public int Jumps; // 0x0
    public SectorBlueprint Sector; // 0x8

    // ---- Methods ----

    // RVA: 0x201D314 Offset: 0x201D314
    public void .ctor(SectorBlueprint sector, int jumps)
    {
        this.Sector = sector;
        IL2CPP_WRITE_BARRIER((this + 0x8), sector);
        this.Jumps = jumps;
        return;
    }
}
