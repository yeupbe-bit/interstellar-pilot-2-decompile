// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1488
// ============================================================================
private sealed class FactionSeeder.<>c
{
    // ---- Fields ----
    public static readonly FactionSeeder.<>c <>9; // 0x0
    public static Func<FactionSpawnerSpawnType, bool> <>9__3_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1FFB668 Offset: 0x1FFB668
    private static void .cctor()
    {
        if ((*(0x3B0B3DD) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c));
            goto L_1FFB698;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c));
        *(0x3B0B3DD) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c));
        L_1FFB698:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FFB6D4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FFB6D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FFB6D8 Offset: 0x1FFB6D8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FFB6E0 Offset: 0x1FFB6E0
    internal bool <SeedLayer>b__3_0(FactionSpawnerSpawnType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FFB6F4;
        }
        return MEM8(e + 0x28);
        L_1FFB6F4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
