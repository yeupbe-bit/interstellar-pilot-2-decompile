// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 981
// ============================================================================
private class FactionObjectiveAssigner.WeightedUnit : IWeighted
{
    // ---- Fields ----
    private float <Weight>k__BackingField; // 0x10
    private Unit <Unit>k__BackingField; // 0x18

    // ---- Methods ----

    // RVA: 0x1ED2B6C Offset: 0x1ED2B6C
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x1ED2B74 Offset: 0x1ED2B74
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }

    // RVA: 0x1ED2B7C Offset: 0x1ED2B7C
    public Unit get_Unit()
    {
        return this.<Unit>k__BackingField;
    }

    // RVA: 0x1ED2B84 Offset: 0x1ED2B84
    public void set_Unit(Unit value)
    {
        this.<Unit>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
        return;
    }

    // RVA: 0x1ED2B8C Offset: 0x1ED2B8C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
