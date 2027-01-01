// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1571
// ============================================================================
private struct WorldStationSeeder.NewStation : IWeighted
{
    // ---- Fields ----
    private UnitClass <UnitClass>k__BackingField; // 0x0
    private float <Weight>k__BackingField; // 0x8

    // ---- Methods ----

    // RVA: 0x20178F0 Offset: 0x20178F0
    public UnitClass get_UnitClass()
    {
        return this.<UnitClass>k__BackingField;
    }

    // RVA: 0x20178F8 Offset: 0x20178F8
    public void set_UnitClass(UnitClass value)
    {
        this.<UnitClass>k__BackingField = value;
        IL2CPP_WRITE_BARRIER(this, value); // tail call
        return;
    }

    // RVA: 0x2017900 Offset: 0x2017900
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x2017908 Offset: 0x2017908
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }
}
