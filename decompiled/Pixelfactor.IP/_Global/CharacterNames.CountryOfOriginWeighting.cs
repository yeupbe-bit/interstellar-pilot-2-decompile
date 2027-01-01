// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1247
// ============================================================================
private class CharacterNames.CountryOfOriginWeighting : IWeighted
{
    // ---- Fields ----
    private CountryOrigin <CountryOfOrigin>k__BackingField; // 0x10
    private float <Weight>k__BackingField; // 0x14

    // ---- Methods ----

    // RVA: 0x1F6AB10 Offset: 0x1F6AB10
    public CountryOrigin get_CountryOfOrigin()
    {
        return this.<CountryOfOrigin>k__BackingField;
    }

    // RVA: 0x1F6AB18 Offset: 0x1F6AB18
    public void set_CountryOfOrigin(CountryOrigin value)
    {
        this.<CountryOfOrigin>k__BackingField = value;
        return;
    }

    // RVA: 0x1F6AB20 Offset: 0x1F6AB20
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x1F6AB28 Offset: 0x1F6AB28
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }

    // RVA: 0x1F69D84 Offset: 0x1F69D84
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
