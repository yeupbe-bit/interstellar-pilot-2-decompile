// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1923
// ============================================================================
private class FactionAIBase.WeightedUnit : IWeighted
{
    // ---- Fields ----
    private float <DefendPriority>k__BackingField; // 0x10
    private float <Weight>k__BackingField; // 0x14
    private Unit <Unit>k__BackingField; // 0x18

    // ---- Methods ----

    // RVA: 0x20E3B10 Offset: 0x20E3B10
    public float get_DefendPriority()
    {
        return this;
    }

    // RVA: 0x20E3B18 Offset: 0x20E3B18
    public void set_DefendPriority(float value)
    {
        this.<DefendPriority>k__BackingField = f0;
        return;
    }

    // RVA: 0x20E3B20 Offset: 0x20E3B20
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x20E3B28 Offset: 0x20E3B28
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }

    // RVA: 0x20E3B30 Offset: 0x20E3B30
    public Unit get_Unit()
    {
        return this.<Unit>k__BackingField;
    }

    // RVA: 0x20E3B38 Offset: 0x20E3B38
    public void set_Unit(Unit value)
    {
        this.<Unit>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
        return;
    }

    // RVA: 0x20E3B40 Offset: 0x20E3B40
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
