// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1576
// ============================================================================
private struct FindNearestSectorBlueprint.SectorBlueprintNode
{
    // ---- Fields ----
    public SectorBlueprint SectorBlueprint; // 0x0
    public int JumpDistance; // 0x8

    // ---- Methods ----

    // RVA: 0x2018144 Offset: 0x2018144
    public void .ctor(SectorBlueprint sectorBlueprint, int jumpDistance)
    {
        this.SectorBlueprint = sectorBlueprint;
        this.JumpDistance = 0;
        IL2CPP_WRITE_BARRIER(this, sectorBlueprint);
        this.JumpDistance = jumpDistance;
        return;
    }
}
