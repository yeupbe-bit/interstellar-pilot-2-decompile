// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1585
// ============================================================================
private sealed class WorldBlueprintSectorGenerator.<>c__DisplayClass28_0
{
    // ---- Fields ----
    public WorldBlueprintSectorGenerator <>4__this; // 0x10
    public WorldGeneratorSettings settings; // 0x18
    public SectorBlueprint currentNode; // 0x20

    // ---- Methods ----

    // RVA: 0x201B584 Offset: 0x201B584
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x201B9C8 Offset: 0x201B9C8
    internal bool <GetSnapNode>b__0(SectorBlueprint e)
    {
        if (this.<>4__this == 0) {
            x0 = this;
            x1 = e;
            goto L_201B9E8;
        }
        return Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.CanSnapToNode(this.<>4__this, this.settings, this.currentNode, e); // tail call
        L_201B9E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
