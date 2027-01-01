// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1456
// ============================================================================
private class CreateEmpireFactionsSeeder.ExpansionOperation
{
    // ---- Fields ----
    private Faction <Faction>k__BackingField; // 0x10
    private int <RemainingSectorCount>k__BackingField; // 0x18
    private FactionEmpireExpansionSearch <ExpansionSearch>k__BackingField; // 0x20

    // ---- Methods ----

    // RVA: 0x1FEFB60 Offset: 0x1FEFB60
    public Faction get_Faction()
    {
        return this.<Faction>k__BackingField;
    }

    // RVA: 0x1FEFB68 Offset: 0x1FEFB68
    public void set_Faction(Faction value)
    {
        this.<Faction>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
        return;
    }

    // RVA: 0x1FEFB70 Offset: 0x1FEFB70
    public int get_RemainingSectorCount()
    {
        return this.<RemainingSectorCount>k__BackingField;
    }

    // RVA: 0x1FEFB78 Offset: 0x1FEFB78
    public void set_RemainingSectorCount(int value)
    {
        this.<RemainingSectorCount>k__BackingField = value;
        return;
    }

    // RVA: 0x1FEFB80 Offset: 0x1FEFB80
    public FactionEmpireExpansionSearch get_ExpansionSearch()
    {
        return this.<ExpansionSearch>k__BackingField;
    }

    // RVA: 0x1FEFB88 Offset: 0x1FEFB88
    public void set_ExpansionSearch(FactionEmpireExpansionSearch value)
    {
        this.<ExpansionSearch>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
        return;
    }

    // RVA: 0x1FEF284 Offset: 0x1FEF284
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
