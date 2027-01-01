// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1582
// ============================================================================
private struct WorldBlueprintSectorGenerator.WeightedNode : IWeighted
{
    // ---- Fields ----
    private SectorBlueprint <Node>k__BackingField; // 0x0
    private float <Weight>k__BackingField; // 0x8

    // ---- Methods ----

    // RVA: 0x201B83C Offset: 0x201B83C
    public SectorBlueprint get_Node()
    {
        return this.<Node>k__BackingField;
    }

    // RVA: 0x201B844 Offset: 0x201B844
    public void set_Node(SectorBlueprint value)
    {
        this.<Node>k__BackingField = value;
        IL2CPP_WRITE_BARRIER(this, value); // tail call
        return;
    }

    // RVA: 0x201B84C Offset: 0x201B84C
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x201B854 Offset: 0x201B854
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }
}
