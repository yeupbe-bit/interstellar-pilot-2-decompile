// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1572
// ============================================================================
private sealed class WorldStationSeeder.<>c
{
    // ---- Fields ----
    public static readonly WorldStationSeeder.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__24_0; // 0x8
    public static Func<Unit, float> <>9__24_1; // 0x10
    public static Func<Unit, float> <>9__25_1; // 0x18
    public static Func<SectorNeighbour, bool> <>9__28_0; // 0x20

    // ---- Methods ----

    // RVA: 0x2017910 Offset: 0x2017910
    private static void .cctor()
    {
        if ((*(0x3B0B49C) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            goto L_2017940;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
        *(0x3B0B49C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
        L_2017940:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_201797C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_201797C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2017980 Offset: 0x2017980
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2017988 Offset: 0x2017988
    internal bool <GetBestStationToDefend>b__24_0(Unit e)
    {
        if ((*(0x3B0B49D) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_20179BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B49D) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_20179BC:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20179CC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_20179CC:
        t1 = UnityEngine.Object.op_Inequality(e, 0);
        if ((t1 & 1) == 0) goto L_2017A04;
        if (e == 0) {
            x0 = t1;
            goto L_2017A14;
        }
        if (MEM8(e + 0x30) == 0) goto L_2017A04;
        if (MEM64(e + 0xE0) == 0) {
            x0 = t1;
            goto L_2017A14;
        }
        x0 = (MEM32(MEM64(e + 0xE0) + 0x38) != 0x40 ? 1 : 0);
        goto L_2017A08;
        L_2017A04:
        x0 = 0;
        L_2017A08:
        return x0;
        L_2017A14:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2017A18 Offset: 0x2017A18
    internal float <GetBestStationToDefend>b__24_1(Unit e)
    {
        if ((*(0x3B0B49E) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            goto L_2017A4C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
        *(0x3B0B49E) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
        L_2017A4C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2017A5C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2017A5C:
        return Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetStationToDefendPriority(e); // tail call
    }

    // RVA: 0x2017A6C Offset: 0x2017A6C
    internal float <GetBestStationToDefendInSector>b__25_1(Unit e)
    {
        if ((*(0x3B0B49F) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            goto L_2017AA0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
        *(0x3B0B49F) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
        L_2017AA0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2017AB0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2017AB0:
        return Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetStationToDefendPriority(e); // tail call
    }

    // RVA: 0x2017AC0 Offset: 0x2017AC0
    internal bool <CanBuildStationInSector>b__28_0(SectorNeighbour e)
    {
        local_8 = x2;
        local_10 = x30;
        local_0 = e;
        t1 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection(sp);
        if ((t1 & 1) == 0) goto L_2017AF4;
        if (e == 0) {
            x0 = t1;
            goto L_2017B04;
        }
        x0 = (MEM8(e + 0x11A) != 0 ? 1 : 0);
        goto L_2017AF8;
        L_2017AF4:
        x0 = 0;
        L_2017AF8:
        return x0;
        L_2017B04:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
