// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1120
// ============================================================================
private struct PathFinder.SectorPathNode
{
    // ---- Fields ----
    public int PreviousNodeIndex; // 0x0
    public Sector Sector; // 0x8
    public int Index; // 0x10
    public int TotalJumps; // 0x14
    public Wormhole GateToThisSector; // 0x18
    public Vector3 SectorPosition; // 0x20

    // ---- Methods ----

    // RVA: 0x1F1FF38 Offset: 0x1F1FF38
    public void .ctor(int index, int previousNodeIndex, Sector scene, int totalJumps, Wormhole gateToThisSector, Vector3 sectorPosition)
    {
        this.PreviousNodeIndex = previousNodeIndex;
        MEM64(this + 0x4) = f0;
        this.SectorPosition = f0;
        this.TotalJumps = f0;
        this.Index = index;
        this.Sector = scene;
        IL2CPP_WRITE_BARRIER((this + 0x8), scene);
        this.TotalJumps = totalJumps;
        this.GateToThisSector = gateToThisSector;
        IL2CPP_WRITE_BARRIER((this + 0x18), gateToThisSector);
        this.SectorPosition = f0;
        MEM64((this + 0x18) + 0xC) = f1;
        MEM64((this + 0x18) + 0x14) = f2;
        return;
    }
}
