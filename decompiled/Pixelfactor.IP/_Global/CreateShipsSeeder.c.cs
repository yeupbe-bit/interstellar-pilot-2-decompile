// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1471
// ============================================================================
private sealed class CreateShipsSeeder.<>c
{
    // ---- Fields ----
    public static readonly CreateShipsSeeder.<>c <>9; // 0x0
    public static Func<CreateShipsSeeder.ShipBuildLocationItem, float> <>9__12_2; // 0x8
    public static Func<CreateShipsSeeder.ShipBuildLocationItem, float> <>9__14_2; // 0x10

    // ---- Methods ----

    // RVA: 0x1FF54CC Offset: 0x1FF54CC
    private static void .cctor()
    {
        if ((*(0x3B0B3C1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
            goto L_1FF54FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
        *(0x3B0B3C1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
        L_1FF54FC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FF5538;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FF5538:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FF553C Offset: 0x1FF553C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FF5544 Offset: 0x1FF5544
    internal float <BuildShipsForFixedCountFactions>b__12_2(CreateShipsSeeder.ShipBuildLocationItem e)
    {
        return this;
    }

    // RVA: 0x1FF554C Offset: 0x1FF554C
    internal float <BuildShips>b__14_2(CreateShipsSeeder.ShipBuildLocationItem e)
    {
        return this;
    }
}
