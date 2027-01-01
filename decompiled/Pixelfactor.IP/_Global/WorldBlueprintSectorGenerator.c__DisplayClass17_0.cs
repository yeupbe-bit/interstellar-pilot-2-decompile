// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1583
// ============================================================================
private sealed class WorldBlueprintSectorGenerator.<>c__DisplayClass17_0
{
    // ---- Fields ----
    public WorldBlueprintSectorGenerator <>4__this; // 0x10
    public List<SectorBlueprint> nodes; // 0x18
    public WorldGeneratorSettings settings; // 0x20

    // ---- Methods ----

    // RVA: 0x201A0BC Offset: 0x201A0BC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x201B85C Offset: 0x201B85C
    internal WorldBlueprintSectorGenerator.WeightedNode <GetNextNode>b__0(SectorBlueprint e)
    {
        local_8 = 0;
        local_10 = x20;
        local_0 = e;
        IL2CPP_WRITE_BARRIER(sp, e);
        if (this.settings == 0) goto L_201B8B4;
        if (this.<>4__this == 0) goto L_201B8B4;
        t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.WeightNodeBySnakinessSetting(x0, this.nodes, e, x3);
        local_8 = t1;
        return e;
        L_201B8B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
