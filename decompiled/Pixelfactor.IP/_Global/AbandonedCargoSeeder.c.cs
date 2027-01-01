// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1559
// ============================================================================
private sealed class AbandonedCargoSeeder.<>c
{
    // ---- Fields ----
    public static readonly AbandonedCargoSeeder.<>c <>9; // 0x0
    public static Func<CargoClass, bool> <>9__7_0; // 0x8
    public static Func<CargoClass, bool> <>9__7_1; // 0x10

    // ---- Methods ----

    // RVA: 0x2012844 Offset: 0x2012844
    private static void .cctor()
    {
        if ((*(0x3B0B474) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c));
            goto L_2012874;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c));
        *(0x3B0B474) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c));
        L_2012874:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20128B0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20128B0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20128B4 Offset: 0x20128B4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20128BC Offset: 0x20128BC
    internal bool <GetSpawnableCargoClasses>b__7_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2012900;
        }
        if (MEM8(e + 0x25) == 0) goto L_20128D4;
        x0 = 0;
        goto L_20128E8;
        L_20128D4:
        if (MEM8(e + 0x48) != 0) goto L_20128E4;
        if (MEM8(e + 0x24) == 0) goto L_20128F0;
        L_20128E4:
        x0 = 1;
        L_20128E8:
        return x0;
        L_20128F0:
        x0 = (MEM8(e + 0x4A) != 0 ? 1 : 0);
        goto L_20128E8;
        L_2012900:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2012904 Offset: 0x2012904
    internal bool <GetSpawnableCargoClasses>b__7_1(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2012920;
        }
        return (MEM32(e + 0x28) > 0 ? 1 : 0);
        L_2012920:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
