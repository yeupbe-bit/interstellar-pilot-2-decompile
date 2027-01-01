// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1467
// ============================================================================
public struct CreateShipsSeeder.SeedBuildLocation
{
    // ---- Fields ----
    public Unit Unit; // 0x0
    public Sector Sector; // 0x8
    public Vector3 SectorPosition; // 0x10
    public float Preference; // 0x1C

    // ---- Methods ----

    // RVA: 0x1FF50F0 Offset: 0x1FF50F0
    public static CreateShipsSeeder.SeedBuildLocation FromDock(Unit unit, float preference)
    {
        local_0 = unit;
        local_8 = 0;
        local_10 = 0;
        local_18 = 0;
        IL2CPP_WRITE_BARRIER(sp, unit);
        local_1c = f0;
        MEM64(x8) = unit;
        MEM64(x8 + 0x8) = 0;
        return x0;
    }

    // RVA: 0x1FF5134 Offset: 0x1FF5134
    public static CreateShipsSeeder.SeedBuildLocation FromSectorPosition(Sector sector, Vector3 sectorPosition, float preference)
    {
        local_0 = f0;
        local_8 = f0;
        local_8 = sector;
        IL2CPP_WRITE_BARRIER((sp | 8), sector);
        local_10 = f0;
        local_18 = f1;
        local_18 = f2;
        local_20 = f3;
        MEM64(x8) = f0;
        MEM64(x8 + 0x8) = sector;
        return x0;
    }
}
