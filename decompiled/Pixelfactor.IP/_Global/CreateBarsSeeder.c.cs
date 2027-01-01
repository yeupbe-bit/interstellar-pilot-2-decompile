// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1544
// ============================================================================
private sealed class CreateBarsSeeder.<>c
{
    // ---- Fields ----
    public static readonly CreateBarsSeeder.<>c <>9; // 0x0
    public static Func<UnitClass, bool> <>9__2_0; // 0x8

    // ---- Methods ----

    // RVA: 0x200E6F0 Offset: 0x200E6F0
    private static void .cctor()
    {
        if ((*(0x3B0B458) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c));
            goto L_200E720;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c));
        *(0x3B0B458) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c));
        L_200E720:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_200E75C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_200E75C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x200E760 Offset: 0x200E760
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x200E768 Offset: 0x200E768
    internal bool <SeedFaction>b__2_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_200E7AC;
        }
        if (MEM8(e + 0xA8) == 0) goto L_200E78C;
        t1 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(e);
        if ((t1 & 1) == 0) {
            x19 = e;
            goto L_200E798;
        }
        L_200E78C:
        return 0;
        L_200E798:
        return Pixelfactor.IP.Engine.UnitClass.HasStrategy(e, 4); // tail call
        L_200E7AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
