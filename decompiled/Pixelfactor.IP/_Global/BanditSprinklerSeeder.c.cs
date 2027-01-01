// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1548
// ============================================================================
private sealed class BanditSprinklerSeeder.<>c
{
    // ---- Fields ----
    public static readonly BanditSprinklerSeeder.<>c <>9; // 0x0
    public static Func<UnitClass, bool> <>9__1_0; // 0x8

    // ---- Methods ----

    // RVA: 0x200F548 Offset: 0x200F548
    private static void .cctor()
    {
        if ((*(0x3B0B45C) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c));
            goto L_200F578;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c));
        *(0x3B0B45C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c));
        L_200F578:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_200F5B4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_200F5B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x200F5B8 Offset: 0x200F5B8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x200F5C0 Offset: 0x200F5C0
    internal bool <SeedLayer>b__1_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_200F620;
        }
        if (MEM8(e + 0xA4) == 0) goto L_200F600;
        if (MEM8(e + 0xA8) == 0) goto L_200F600;
        if (MEM32(e + 0xE0) != 1) goto L_200F600;
        if (MEM32(e + 0xA0) != 0) goto L_200F600;
        t1 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(e);
        if ((t1 & 1) == 0) {
            x19 = e;
            goto L_200F60C;
        }
        L_200F600:
        return 0;
        L_200F60C:
        return Pixelfactor.IP.Engine.UnitClass.HasStrategy(e, 1); // tail call
        L_200F620:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
