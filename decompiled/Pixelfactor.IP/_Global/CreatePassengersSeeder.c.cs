// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1462
// ============================================================================
private sealed class CreatePassengersSeeder.<>c
{
    // ---- Fields ----
    public static readonly CreatePassengersSeeder.<>c <>9; // 0x0
    public static Action<Unit> <>9__1_0; // 0x8
    public static Func<Unit, bool> <>9__1_1; // 0x10

    // ---- Methods ----

    // RVA: 0x1FF1018 Offset: 0x1FF1018
    private static void .cctor()
    {
        if ((*(0x3B0B3AC) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c));
            goto L_1FF1048;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c));
        *(0x3B0B3AC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c));
        L_1FF1048:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FF1084;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FF1084:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FF1088 Offset: 0x1FF1088
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FF1090 Offset: 0x1FF1090
    internal void <Seed>b__1_0(Unit unit)
    {
        Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.SeedAtUnit(unit); // tail call
        return;
    }

    // RVA: 0x1FF1098 Offset: 0x1FF1098
    internal bool <Seed>b__1_1(Unit unit)
    {
        if ((*(0x3B0B3AD) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
            goto L_1FF10CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
        *(0x3B0B3AD) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
        L_1FF10CC:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF10DC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1FF10DC:
        return Pixelfactor.IP.Engine.PassengerManager.ShouldCreatePassengersAtUnit(unit); // tail call
    }
}
