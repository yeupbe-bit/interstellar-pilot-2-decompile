// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1535
// ============================================================================
private sealed class MineOrderSeeder.<>c
{
    // ---- Fields ----
    public static readonly MineOrderSeeder.<>c <>9; // 0x0
    public static Func<AsteroidYieldItem, float> <>9__4_0; // 0x8

    // ---- Methods ----

    // RVA: 0x200B750 Offset: 0x200B750
    private static void .cctor()
    {
        if ((*(0x3B0B447) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c));
            goto L_200B780;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c));
        *(0x3B0B447) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c));
        L_200B780:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_200B7BC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_200B7BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x200B7C0 Offset: 0x200B7C0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x200B7C8 Offset: 0x200B7C8
    internal float <SpawnFleetWithMinedCargo>b__4_0(AsteroidYieldItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_200B7DC;
        }
        return this;
        L_200B7DC:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
