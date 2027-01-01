// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1588
// ============================================================================
private sealed class WorldBlueprintSectorTypeGenerator.<>c__DisplayClass8_0
{
    // ---- Fields ----
    public IEnumerable<SectorBlueprint> sectors; // 0x10

    // ---- Methods ----

    // RVA: 0x201C9E4 Offset: 0x201C9E4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x201CEFC Offset: 0x201CEFC
    internal float <GetBestSectorForPlanet>b__1(SectorBlueprint e)
    {
        return Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.ScoreSectorForPlanet(this.sectors, e); // tail call
    }
}
