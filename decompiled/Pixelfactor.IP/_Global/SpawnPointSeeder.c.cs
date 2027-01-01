// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1503
// ============================================================================
private sealed class SpawnPointSeeder.<>c
{
    // ---- Fields ----
    public static readonly SpawnPointSeeder.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__8_0; // 0x8
    public static Func<Unit, bool> <>9__8_3; // 0x10
    public static Func<Unit, int> <>9__8_4; // 0x18
    public static Func<Unit, bool> <>9__10_0; // 0x20
    public static Func<Faction, bool> <>9__10_1; // 0x28
    public static Func<Unit, bool> <>9__10_3; // 0x30
    public static Func<Unit, int> <>9__10_4; // 0x38
    public static Func<Unit, bool> <>9__17_0; // 0x40
    public static Func<Unit, bool> <>9__17_1; // 0x48
    public static Func<Faction, bool> <>9__18_0; // 0x50

    // ---- Methods ----

    // RVA: 0x200439C Offset: 0x200439C
    private static void .cctor()
    {
        if ((*(0x3B0B415) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            goto L_20043CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
        *(0x3B0B415) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
        L_20043CC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2004408;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2004408:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x200440C Offset: 0x200440C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2004414 Offset: 0x2004414
    internal bool <SetupEmpireGameMode>b__8_0(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2004438;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        return (t1 == 1 ? 1 : 0);
        L_2004438:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x200443C Offset: 0x200443C
    internal bool <SetupEmpireGameMode>b__8_3(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2004460;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        return (t1 == 2 ? 1 : 0);
        L_2004460:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004464 Offset: 0x2004464
    internal int <SetupEmpireGameMode>b__8_4(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2004480;
        }
        if (MEM64(e + 0xE0) == 0) goto L_2004480;
        return MEM32(MEM64(e + 0xE0) + 0xC0);
        L_2004480:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004484 Offset: 0x2004484
    internal bool <SetupBanditsGameMode>b__10_0(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20044A8;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        return (t1 == 1 ? 1 : 0);
        L_20044A8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20044AC Offset: 0x20044AC
    internal bool <SetupBanditsGameMode>b__10_1(Faction e)
    {
        if ((*(0x3B0B416) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20044D8;
        }
        IL2CPP_RUNTIME_CLASS_INIT("Bandits" /* string literal */);
        *(0x3B0B416) = 1;
        L_20044D8:
        if (e == 0) goto L_200452C;
        if (MEM32(e + 0x1B4) != 0x40) goto L_2004518;
        t1 = System.String.op_Inequality(MEM64(e + 0x1E8), "Bandits" /* string literal */);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_2004518;
        }
        t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(e);
        x0 = t2;
        x8 = (t2 ^ 1);
        goto L_200451C;
        L_2004518:
        x8 = 0;
        L_200451C:
        return (x8 & 1);
        L_200452C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004530 Offset: 0x2004530
    internal bool <SetupBanditsGameMode>b__10_3(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2004554;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        return (t1 == 2 ? 1 : 0);
        L_2004554:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004558 Offset: 0x2004558
    internal int <SetupBanditsGameMode>b__10_4(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2004574;
        }
        if (MEM64(e + 0xE0) == 0) goto L_2004574;
        return MEM32(MEM64(e + 0xE0) + 0xC0);
        L_2004574:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004578 Offset: 0x2004578
    internal bool <GetRefineryOwnerSpawnSectorPosition>b__17_0(Unit unit)
    {
        if ((*(0x3B0B417) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_20045B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B417) = 1;
        L_20045B0:
        if (unit == 0) goto L_200463C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(unit + 0xA8);
            goto L_20045D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(unit + 0xA8);
        L_20045D0:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_2004600;
        if (MEM64(unit + 0xA8) == 0) {
            x0 = t1;
            goto L_200463C;
        }
        if (MEM32(MEM64(unit + 0xA8) + 0x1B4) != 0x40) {
            x19 = MEM64(unit + 0xA8);
            goto L_2004610;
        }
        x0 = 1;
        goto L_2004604;
        L_2004600:
        x0 = 0;
        L_2004604:
        return x0;
        L_2004610:
        if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) goto L_2004628;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
        L_2004628:
        return Pixelfactor.IP.Engine.FactionExtensions.IsHostileToAll(x19); // tail call
        L_200463C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004640 Offset: 0x2004640
    internal bool <GetRefineryOwnerSpawnSectorPosition>b__17_1(Unit unit)
    {
        if ((*(0x3B0B418) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_2004678;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B418) = 1;
        L_2004678:
        if (unit == 0) goto L_2004704;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(unit + 0xA8);
            goto L_2004698;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(unit + 0xA8);
        L_2004698:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_20046C8;
        if (MEM64(unit + 0xA8) == 0) {
            x0 = t1;
            goto L_2004704;
        }
        if (MEM32(MEM64(unit + 0xA8) + 0x1B4) != 0x40) {
            x19 = MEM64(unit + 0xA8);
            goto L_20046D8;
        }
        x0 = 1;
        goto L_20046CC;
        L_20046C8:
        x0 = 0;
        L_20046CC:
        return x0;
        L_20046D8:
        if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) goto L_20046F0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
        L_20046F0:
        return Pixelfactor.IP.Engine.FactionExtensions.IsHostileToAll(x19); // tail call
        L_2004704:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004708 Offset: 0x2004708
    internal bool <ScoreSectorForRefineryOwnerGameType>b__18_0(Faction e)
    {
        if ((*(0x3B0B419) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            goto L_200473C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
        *(0x3B0B419) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
        L_200473C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200474C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_200474C:
        t1 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(e);
        return ((-t1) & 1);
    }
}
