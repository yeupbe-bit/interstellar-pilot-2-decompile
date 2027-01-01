// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1339
// ============================================================================
private struct PassengerManager.PassengerGroupDestination : IWeighted
{
    // ---- Fields ----
    private Unit <Unit>k__BackingField; // 0x0
    private float <Weight>k__BackingField; // 0x8

    // ---- Methods ----

    // RVA: 0x1FBD774 Offset: 0x1FBD774
    public Unit get_Unit()
    {
        return this.<Unit>k__BackingField;
    }

    // RVA: 0x1FBD77C Offset: 0x1FBD77C
    public void set_Unit(Unit value)
    {
        this.<Unit>k__BackingField = value;
        IL2CPP_WRITE_BARRIER(this, value); // tail call
        return;
    }

    // RVA: 0x1FBD784 Offset: 0x1FBD784
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x1FBD78C Offset: 0x1FBD78C
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }
}
