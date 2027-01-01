// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1449
// ============================================================================
private sealed class CreateAsteroidClustersSeeder.<>c
{
    // ---- Fields ----
    public static readonly CreateAsteroidClustersSeeder.<>c <>9; // 0x0
    public static Func<Sector, bool> <>9__1_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1FECF7C Offset: 0x1FECF7C
    private static void .cctor()
    {
        if ((*(0x3B0B393) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c));
            goto L_1FECFAC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c));
        *(0x3B0B393) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c));
        L_1FECFAC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FECFE8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FECFE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FECFEC Offset: 0x1FECFEC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FECFF4 Offset: 0x1FECFF4
    internal bool <SeedLayer>b__1_0(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FED00C;
        }
        return ((MEM8(e + 0x5C) >> 2) & 0x1);
        L_1FED00C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
