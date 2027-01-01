// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1437
// ============================================================================
private struct AbandonedShipsSeeder.NewDerilectShipItem : IWeighted
{
    // ---- Fields ----
    private UnitClass <UnitClass>k__BackingField; // 0x0
    private float <Weight>k__BackingField; // 0x8

    // ---- Methods ----

    // RVA: 0x1FEA618 Offset: 0x1FEA618
    public UnitClass get_UnitClass()
    {
        return this.<UnitClass>k__BackingField;
    }

    // RVA: 0x1FEA620 Offset: 0x1FEA620
    public void set_UnitClass(UnitClass value)
    {
        this.<UnitClass>k__BackingField = value;
        IL2CPP_WRITE_BARRIER(this, value); // tail call
        return;
    }

    // RVA: 0x1FEA628 Offset: 0x1FEA628
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x1FEA630 Offset: 0x1FEA630
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }
}
