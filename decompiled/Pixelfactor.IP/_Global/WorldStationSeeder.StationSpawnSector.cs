// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1570
// ============================================================================
private struct WorldStationSeeder.StationSpawnSector : IWeighted
{
    // ---- Fields ----
    private Sector <Sector>k__BackingField; // 0x0
    private float <Weight>k__BackingField; // 0x8

    // ---- Methods ----

    // RVA: 0x20178D0 Offset: 0x20178D0
    public Sector get_Sector()
    {
        return this.<Sector>k__BackingField;
    }

    // RVA: 0x20178D8 Offset: 0x20178D8
    public void set_Sector(Sector value)
    {
        this.<Sector>k__BackingField = value;
        IL2CPP_WRITE_BARRIER(this, value); // tail call
        return;
    }

    // RVA: 0x20178E0 Offset: 0x20178E0
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x20178E8 Offset: 0x20178E8
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }
}
