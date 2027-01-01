// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2036
// ============================================================================
private struct IntelUniversePathCalculator.UniversePathCalcNode
{
    // ---- Fields ----
    public int Jumps; // 0x0
    public Sector Sector; // 0x8
    public int PreviousNodeIndex; // 0x10
    public int Index; // 0x14
    public Wormhole Wormhole; // 0x18

    // ---- Methods ----

    // RVA: 0x210D7A8 Offset: 0x210D7A8
    public void .ctor(Wormhole wormhole, Sector sector, int jumps, int index, int previousNodeIndex)
    {
        this.Wormhole = wormhole;
        IL2CPP_WRITE_BARRIER((this + 0x18), wormhole);
        this.Sector = sector;
        IL2CPP_WRITE_BARRIER((this + 0x8), sector);
        this.Jumps = jumps;
        this.PreviousNodeIndex = previousNodeIndex;
        this.Index = index;
        return;
    }
}
