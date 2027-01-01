// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1968
// ============================================================================
private struct FactionHomeScenePicker.HomeSectorScore
{
    // ---- Fields ----
    private float <Score>k__BackingField; // 0x0
    private Sector <Sector>k__BackingField; // 0x8

    // ---- Methods ----

    // RVA: 0x20F2578 Offset: 0x20F2578
    public float get_Score()
    {
        return this;
    }

    // RVA: 0x20F2580 Offset: 0x20F2580
    public void set_Score(float value)
    {
        this.<Score>k__BackingField = f0;
        return;
    }

    // RVA: 0x20F2588 Offset: 0x20F2588
    public Sector get_Sector()
    {
        return this.<Sector>k__BackingField;
    }

    // RVA: 0x20F2590 Offset: 0x20F2590
    public void set_Sector(Sector value)
    {
        this.<Sector>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
        return;
    }
}
