// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1133
// ============================================================================
private struct SectorFinder.QueueItem
{
    // ---- Fields ----
    private Sector <Sector>k__BackingField; // 0x0
    private int <Jumps>k__BackingField; // 0x8

    // ---- Methods ----

    // RVA: 0x1F2D894 Offset: 0x1F2D894
    public Sector get_Sector()
    {
        return this.<Sector>k__BackingField;
    }

    // RVA: 0x1F2D89C Offset: 0x1F2D89C
    public void set_Sector(Sector value)
    {
        this.<Sector>k__BackingField = value;
        IL2CPP_WRITE_BARRIER(this, value); // tail call
        return;
    }

    // RVA: 0x1F2D8A4 Offset: 0x1F2D8A4
    public int get_Jumps()
    {
        return this.<Jumps>k__BackingField;
    }

    // RVA: 0x1F2D8AC Offset: 0x1F2D8AC
    public void set_Jumps(int value)
    {
        this.<Jumps>k__BackingField = value;
        return;
    }
}
