// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1587
// ============================================================================
private sealed class WorldBlueprintSectorTypeGenerator.<>c
{
    // ---- Fields ----
    public static readonly WorldBlueprintSectorTypeGenerator.<>c <>9; // 0x0
    public static Func<WorldPopulatorSectorType, float> <>9__5_0; // 0x8
    public static Func<WorldPopulatorSectorType, bool> <>9__5_1; // 0x10
    public static Func<SectorBlueprint, bool> <>9__5_2; // 0x18
    public static Func<SectorBlueprint, bool> <>9__5_3; // 0x20
    public static Func<WorldPopulatorSectorType, float> <>9__6_0; // 0x28
    public static Func<WorldPopulatorSectorType, bool> <>9__6_1; // 0x30
    public static Func<SectorBlueprint, bool> <>9__6_2; // 0x38
    public static Func<SectorBlueprint, bool> <>9__7_0; // 0x40
    public static Func<SectorBlueprint, bool> <>9__8_0; // 0x48
    public static Func<SectorBlueprint, bool> <>9__10_0; // 0x50
    public static Func<SectorBlueprint, bool> <>9__12_0; // 0x58

    // ---- Methods ----

    // RVA: 0x201CD38 Offset: 0x201CD38
    private static void .cctor()
    {
        if ((*(0x3B0B4CA) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            goto L_201CD68;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
        *(0x3B0B4CA) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
        L_201CD68:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_201CDA4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_201CDA4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CDA8 Offset: 0x201CDA8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x201CDB0 Offset: 0x201CDB0
    internal float <DetermineAsteroidSectors>b__5_0(WorldPopulatorSectorType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CDC4;
        }
        return this;
        L_201CDC4:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x201CDC8 Offset: 0x201CDC8
    internal bool <DetermineAsteroidSectors>b__5_1(WorldPopulatorSectorType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CDE4;
        }
        return (MEM32(e + 0x18) == 4 ? 1 : 0);
        L_201CDE4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CDE8 Offset: 0x201CDE8
    internal bool <DetermineAsteroidSectors>b__5_2(SectorBlueprint e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CE00;
        }
        return ((MEM8(e + 0x30) >> 2) & 0x1);
        L_201CE00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CE04 Offset: 0x201CE04
    internal bool <DetermineAsteroidSectors>b__5_3(SectorBlueprint e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CE1C;
        }
        return ((MEM8(e + 0x30) >> 1) & 0x1);
        L_201CE1C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CE2C Offset: 0x201CE2C
    internal float <DeterminePlanetSectors>b__6_0(WorldPopulatorSectorType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CE40;
        }
        return this;
        L_201CE40:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x201CE44 Offset: 0x201CE44
    internal bool <DeterminePlanetSectors>b__6_1(WorldPopulatorSectorType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CE60;
        }
        return (MEM32(e + 0x18) == 2 ? 1 : 0);
        L_201CE60:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CE64 Offset: 0x201CE64
    internal bool <DeterminePlanetSectors>b__6_2(SectorBlueprint e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CE7C;
        }
        return ((MEM8(e + 0x30) >> 1) & 0x1);
        L_201CE7C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CE80 Offset: 0x201CE80
    internal bool <SetUnspecifiedSectorsToDeepSpace>b__7_0(SectorBlueprint e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CE9C;
        }
        return (MEM32(e + 0x30) == 0 ? 1 : 0);
        L_201CE9C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CEA0 Offset: 0x201CEA0
    internal bool <GetBestSectorForPlanet>b__8_0(SectorBlueprint e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CEBC;
        }
        return ((MEM8(e + 0x30) & 2) == 0 ? 1 : 0);
        L_201CEBC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CEC0 Offset: 0x201CEC0
    internal bool <GetBestSectorForAsteroid>b__10_0(SectorBlueprint e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_201CEDC;
        }
        return ((MEM8(e + 0x30) & 4) == 0 ? 1 : 0);
        L_201CEDC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201CEE0 Offset: 0x201CEE0
    internal bool <GetSectorMinDistanceFromPlanetSector>b__12_0(SectorBlueprint sector)
    {
        if (sector == 0) {
            x0 = this;
            x1 = sector;
            goto L_201CEF8;
        }
        return ((MEM8(sector + 0x30) >> 1) & 0x1);
        L_201CEF8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
