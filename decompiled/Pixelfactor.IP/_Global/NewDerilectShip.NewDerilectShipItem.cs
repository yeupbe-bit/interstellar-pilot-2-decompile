// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1009
// ============================================================================
private class NewDerilectShip.NewDerilectShipItem : IWeighted
{
    // ---- Fields ----
    private UnitClass <UnitClass>k__BackingField; // 0x10
    private float <Weight>k__BackingField; // 0x18

    // ---- Methods ----

    // RVA: 0x1EE2E98 Offset: 0x1EE2E98
    public UnitClass get_UnitClass()
    {
        return this.<UnitClass>k__BackingField;
    }

    // RVA: 0x1EE2EA0 Offset: 0x1EE2EA0
    public void set_UnitClass(UnitClass value)
    {
        this.<UnitClass>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
        return;
    }

    // RVA: 0x1EE2EA8 Offset: 0x1EE2EA8
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x1EE2EB0 Offset: 0x1EE2EB0
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }

    // RVA: 0x1EE22E8 Offset: 0x1EE22E8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
