// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 427
// ============================================================================
private class ChangeSectorAppearanceScreen.NebulaColourToggle
{
    // ---- Fields ----
    private Toggle <Toggle>k__BackingField; // 0x10
    private NebulaColour <NebulaColour>k__BackingField; // 0x18

    // ---- Methods ----

    // RVA: 0x219504C Offset: 0x219504C
    public Toggle get_Toggle()
    {
        return this.<Toggle>k__BackingField;
    }

    // RVA: 0x2195054 Offset: 0x2195054
    public void set_Toggle(Toggle value)
    {
        this.<Toggle>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
        return;
    }

    // RVA: 0x219505C Offset: 0x219505C
    public NebulaColour get_NebulaColour()
    {
        return this.<NebulaColour>k__BackingField;
    }

    // RVA: 0x2195064 Offset: 0x2195064
    public void set_NebulaColour(NebulaColour value)
    {
        this.<NebulaColour>k__BackingField = value;
        return;
    }

    // RVA: 0x219480C Offset: 0x219480C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
