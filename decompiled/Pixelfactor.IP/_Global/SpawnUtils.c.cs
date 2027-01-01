// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 954
// ============================================================================
private sealed class SpawnUtils.<>c
{
    // ---- Fields ----
    public static readonly SpawnUtils.<>c <>9; // 0x0
    public static Func<UnitClass, bool> <>9__0_0; // 0x8
    public static Func<UnitClass, int> <>9__0_1; // 0x10
    public static Func<UnitClass, bool> <>9__2_0; // 0x18
    public static Func<UnitClass, int> <>9__2_1; // 0x20
    public static Func<Faction, bool> <>9__4_0; // 0x28
    public static Func<FactionSpawnerSpawnType, bool> <>9__4_1; // 0x30
    public static Func<FactionSpawnerSpawnType, bool> <>9__5_0; // 0x38
    public static Func<FactionSpawnerSpawnType, bool> <>9__7_0; // 0x40
    public static Func<UnitClass, Unit> <>9__18_1; // 0x48
    public static Func<UnitClass, bool> <>9__25_1; // 0x50
    public static Func<UnitClass, bool> <>9__25_2; // 0x58

    // ---- Methods ----

    // RVA: 0x1EC97E0 Offset: 0x1EC97E0
    private static void .cctor()
    {
        if ((*(0x3B0A85E) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            goto L_1EC9810;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
        *(0x3B0A85E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
        L_1EC9810:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EC984C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EC984C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC9850 Offset: 0x1EC9850
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EC9858 Offset: 0x1EC9858
    internal bool <SpawnEveryShip>b__0_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9884;
        }
        if (MEM8(e + 0xA8) == 0) goto L_1EC9878;
        x0 = (MEM32(e + 0xE0) == 1 ? 1 : 0);
        goto L_1EC987C;
        L_1EC9878:
        x0 = 0;
        L_1EC987C:
        return x0;
        L_1EC9884:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC9888 Offset: 0x1EC9888
    internal int <SpawnEveryShip>b__0_1(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC989C;
        }
        return MEM32(e + 0xC0);
        L_1EC989C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC98A0 Offset: 0x1EC98A0
    internal bool <SpawnEveryStation>b__2_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC98D8;
        }
        if (MEM8(e + 0xA8) == 0) goto L_1EC98CC;
        if (MEM32(e + 0xE0) != 2) goto L_1EC98CC;
        x0 = (MEM8(e + 0xAB) != 0 ? 1 : 0);
        goto L_1EC98D0;
        L_1EC98CC:
        x0 = 0;
        L_1EC98D0:
        return x0;
        L_1EC98D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC98DC Offset: 0x1EC98DC
    internal int <SpawnEveryStation>b__2_1(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC98F0;
        }
        return MEM32(e + 0xC0);
        L_1EC98F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC98F4 Offset: 0x1EC98F4
    internal bool <GetOrCreateHostileWithAllBanditFaction>b__4_0(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9940;
        }
        t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(e);
        if ((t1 & 1) == 0) goto L_1EC9934;
        if (MEM32(e + 0x1B4) != 0x40) goto L_1EC9934;
        if (MEM64(e + 0x110) == 0) {
            x0 = t1;
            goto L_1EC9940;
        }
        x0 = (MEM8(MEM64(e + 0x110) + 0x4C) != 0 ? 1 : 0);
        goto L_1EC9938;
        L_1EC9934:
        x0 = 0;
        L_1EC9938:
        return x0;
        L_1EC9940:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC9944 Offset: 0x1EC9944
    internal bool <GetOrCreateHostileWithAllBanditFaction>b__4_1(FactionSpawnerSpawnType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9990;
        }
        if (MEM64(e + 0x78) == 0) goto L_1EC9990;
        if (MEM32(MEM64(e + 0x78) + 0x28) != 0x40) goto L_1EC997C;
        if (MEM32(e + 0xC0) != 1) goto L_1EC9984;
        x0 = (MEM32(e + 0xC4) != 1 ? 1 : 0);
        goto L_1EC9988;
        L_1EC997C:
        x0 = 0;
        goto L_1EC9988;
        L_1EC9984:
        x0 = 1;
        L_1EC9988:
        return x0;
        L_1EC9990:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC99B8 Offset: 0x1EC99B8
    internal bool <SpawnBanditHordesAtRandomSectorPositions>b__5_0(FactionSpawnerSpawnType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9A04;
        }
        if (MEM64(e + 0x78) == 0) goto L_1EC9A04;
        if (MEM32(MEM64(e + 0x78) + 0x28) != 0x40) goto L_1EC99F0;
        if (MEM32(e + 0xC0) != 1) goto L_1EC99F8;
        x0 = (MEM32(e + 0xC4) != 1 ? 1 : 0);
        goto L_1EC99FC;
        L_1EC99F0:
        x0 = 0;
        goto L_1EC99FC;
        L_1EC99F8:
        x0 = 1;
        L_1EC99FC:
        return x0;
        L_1EC9A04:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC9A08 Offset: 0x1EC9A08
    internal bool <SpawnBanditHordesAtSectorPosition>b__7_0(FactionSpawnerSpawnType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9A54;
        }
        if (MEM64(e + 0x78) == 0) goto L_1EC9A54;
        if (MEM32(MEM64(e + 0x78) + 0x28) != 0x40) goto L_1EC9A40;
        if (MEM32(e + 0xC0) != 1) goto L_1EC9A48;
        x0 = (MEM32(e + 0xC4) != 1 ? 1 : 0);
        goto L_1EC9A4C;
        L_1EC9A40:
        x0 = 0;
        goto L_1EC9A4C;
        L_1EC9A48:
        x0 = 1;
        L_1EC9A4C:
        return x0;
        L_1EC9A54:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC9A58 Offset: 0x1EC9A58
    internal Unit <SpawnCombatShips>b__18_1(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9A6C;
        }
        return MEM64(e + 0xC8);
        L_1EC9A6C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC9A70 Offset: 0x1EC9A70
    internal bool <SpawnPropertyEverywhere>b__25_1(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9AC4;
        }
        if (MEM32(e + 0x38) != 0x400) goto L_1EC9A8C;
        L_1EC9A84:
        x8 = 0;
        goto L_1EC9AB8;
        L_1EC9A8C:
        if (MEM8(e + 0xAB) == 0) {
            x8 = MEM8(e + 0xAB);
            goto L_1EC9AB8;
        }
        if (MEM8(e + 0xA8) == 0) {
            x8 = MEM8(e + 0xA8);
            goto L_1EC9AB8;
        }
        if (MEM32(e + 0xE0) != 2) goto L_1EC9A84;
        t1 = Pixelfactor.IP.Engine.UnitClass.IsMinorStation(e);
        x0 = t1;
        x8 = (t1 ^ 1);
        L_1EC9AB8:
        return (x8 & 1);
        L_1EC9AC4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC9AC8 Offset: 0x1EC9AC8
    internal bool <SpawnPropertyEverywhere>b__25_2(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9B10;
        }
        if (MEM32(e + 0xE0) != 1) goto L_1EC9B00;
        if (MEM8(e + 0xAB) == 0) {
            x8 = MEM8(e + 0xAB);
            goto L_1EC9B04;
        }
        if (MEM8(e + 0xA8) == 0) {
            x8 = MEM8(e + 0xA8);
            goto L_1EC9B04;
        }
        t1 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(e);
        x0 = t1;
        x8 = (t1 ^ 1);
        goto L_1EC9B04;
        L_1EC9B00:
        x8 = 0;
        L_1EC9B04:
        return (x8 & 1);
        L_1EC9B10:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
