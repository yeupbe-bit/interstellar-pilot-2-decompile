// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1132
// ============================================================================
public struct SectorFinder.SectorResult
{
    // ---- Fields ----
    public Sector Sector; // 0x0
    public int Distance; // 0x8

    // ---- Methods ----

    // RVA: 0x1F2D0AC Offset: 0x1F2D0AC
    public void .ctor(Sector sector, int distance)
    {
        this.Sector = sector;
        this.Distance = 0;
        IL2CPP_WRITE_BARRIER(this, sector);
        this.Distance = distance;
        return;
    }
}
