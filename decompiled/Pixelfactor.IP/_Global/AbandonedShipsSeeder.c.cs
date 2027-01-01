// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1438
// ============================================================================
private sealed class AbandonedShipsSeeder.<>c
{
    // ---- Fields ----
    public static readonly AbandonedShipsSeeder.<>c <>9; // 0x0
    public static Func<UnitClass, int> <>9__2_0; // 0x8
    public static Func<UnitClass, int> <>9__2_1; // 0x10
    public static Func<CargoClass, bool> <>9__2_2; // 0x18
    public static Func<UnitClass, bool> <>9__11_0; // 0x20

    // ---- Methods ----

    // RVA: 0x1FEA638 Offset: 0x1FEA638
    private static void .cctor()
    {
        if ((*(0x3B0B380) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
            goto L_1FEA668;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
        *(0x3B0B380) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
        L_1FEA668:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FEA6A4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FEA6A4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FEA6A8 Offset: 0x1FEA6A8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FEA6B0 Offset: 0x1FEA6B0
    internal int <SeedShips>b__2_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FEA6C4;
        }
        return MEM32(e + 0xC0);
        L_1FEA6C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FEA6C8 Offset: 0x1FEA6C8
    internal int <SeedShips>b__2_1(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FEA6DC;
        }
        return MEM32(e + 0xC0);
        L_1FEA6DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FEA6E0 Offset: 0x1FEA6E0
    internal bool <SeedShips>b__2_2(CargoClass cargoClass)
    {
        if (cargoClass == 0) {
            x0 = this;
            x1 = cargoClass;
            goto L_1FEA6FC;
        }
        return (MEM8(cargoClass + 0x48) == 0 ? 1 : 0);
        L_1FEA6FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FEA700 Offset: 0x1FEA700
    internal bool <GetUnitClasses>b__11_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FEA748;
        }
        if (MEM32(e + 0xE0) != 1) goto L_1FEA71C;
        if (MEM32(e + 0xA0) == 0) goto L_1FEA728;
        L_1FEA71C:
        x0 = 0;
        L_1FEA720:
        return x0;
        L_1FEA728:
        if (MEM8(e + 0xA8) == 0) goto L_1FEA71C;
        t1 = Pixelfactor.IP.Engine.UnitClass.get_Purposes(e);
        x0 = (t1 != 0 ? 1 : 0);
        goto L_1FEA720;
        L_1FEA748:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
