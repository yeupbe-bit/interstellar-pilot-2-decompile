// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1589
// ============================================================================
private sealed class WorldBlueprintSectorTypeGenerator.<>c__DisplayClass10_0
{
    // ---- Fields ----
    public IEnumerable<SectorBlueprint> sectors; // 0x10
    public Random random; // 0x18

    // ---- Methods ----

    // RVA: 0x201CC68 Offset: 0x201CC68
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x201CF04 Offset: 0x201CF04
    internal float <GetBestSectorForAsteroid>b__1(SectorBlueprint e)
    {
        return Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.ScoreSectorForAsteroid(this.sectors, e, this.random); // tail call
    }
}
