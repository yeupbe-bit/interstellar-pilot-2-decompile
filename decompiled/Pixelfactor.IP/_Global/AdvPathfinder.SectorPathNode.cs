// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1726
// ============================================================================
private struct AdvPathfinder.SectorPathNode
{
    // ---- Fields ----
    public int PreviousNodeIndex; // 0x0
    public int Index; // 0x4
    public int CellX; // 0x8
    public int CellZ; // 0xC
    public float TotalCost; // 0x10

    // ---- Methods ----

    // RVA: 0x2065CF4 Offset: 0x2065CF4
    public void .ctor(int index, int previousNodeIndex, int cellX, int cellY, float totalCost)
    {
        this.PreviousNodeIndex = previousNodeIndex;
        this.Index = index;
        this.CellX = cellX;
        this.CellZ = cellY;
        this.TotalCost = f0;
        return;
    }
}
