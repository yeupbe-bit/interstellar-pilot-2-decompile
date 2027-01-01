// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1127
// ============================================================================
private struct Sector.ConnectingSceneNode
{
    // ---- Fields ----
    public int Jumps; // 0x0
    public Sector Sector; // 0x8

    // ---- Methods ----

    // RVA: 0x1F25288 Offset: 0x1F25288
    public void .ctor(Sector sector, int jumps)
    {
        this.Sector = sector;
        IL2CPP_WRITE_BARRIER((this + 0x8), sector);
        this.Jumps = jumps;
        return;
    }
}
