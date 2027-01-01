// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1466
// ============================================================================
public struct CreateShipsSeeder.SeedFactionItem
{
    // ---- Fields ----
    public Faction Faction; // 0x0
    public List<CreateShipsSeeder.ShipBuildLocationItem> BuildLocationItems; // 0x8

    // ---- Methods ----

    // RVA: 0x1FF4090 Offset: 0x1FF4090
    public void .ctor(Faction faction, List<CreateShipsSeeder.ShipBuildLocationItem> buildLocations)
    {
        this.BuildLocationItems = 0;
        this.Faction = faction;
        IL2CPP_WRITE_BARRIER(this, faction);
        MEM64((this + 0x8)) = buildLocations;
        IL2CPP_WRITE_BARRIER((this + 0x8), buildLocations); // tail call
        return;
    }
}
