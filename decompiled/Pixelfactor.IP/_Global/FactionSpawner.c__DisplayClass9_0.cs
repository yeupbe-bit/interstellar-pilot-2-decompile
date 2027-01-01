// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 984
// ============================================================================
private sealed class FactionSpawner.<>c__DisplayClass9_0
{
    // ---- Fields ----
    public FactionTypeInfo factionTypeInfo; // 0x10
    public bool isMajorFaction; // 0x18
    public float maxRandomness; // 0x1C

    // ---- Methods ----

    // RVA: 0x1ED44C4 Offset: 0x1ED44C4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED5EBC Offset: 0x1ED5EBC
    internal bool <GetBestHomeSectorForNewFactionType>b__0(Sector e)
    {
        return Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.IsValidSectorForFaction(e, this.factionTypeInfo); // tail call
    }

    // RVA: 0x1ED5ED0 Offset: 0x1ED5ED0
    internal float <GetBestHomeSectorForNewFactionType>b__1(Sector e)
    {
        t1 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetHomeSectorScore(e, this.factionTypeInfo, this.isMajorFaction, 0);
        t2 = UnityEngine.Random.get_value();
        return x0;
    }
}
