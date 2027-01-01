// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1579
// ============================================================================
private sealed class WorldBlueprintSectorAsteroidTypeGenerator.<>c
{
    // ---- Fields ----
    public static readonly WorldBlueprintSectorAsteroidTypeGenerator.<>c <>9; // 0x0
    public static Func<AsteroidType, float> <>9__6_0; // 0x8
    public static Func<SectorBlueprint, bool> <>9__7_0; // 0x10

    // ---- Methods ----

    // RVA: 0x2019B20 Offset: 0x2019B20
    private static void .cctor()
    {
        if ((*(0x3B0B4AC) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
            goto L_2019B50;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
        *(0x3B0B4AC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
        L_2019B50:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2019B8C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2019B8C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2019B90 Offset: 0x2019B90
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2019B98 Offset: 0x2019B98
    internal float <GetRandomAsteroidTypeForSector>b__6_0(AsteroidType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2019BAC;
        }
        return this;
        L_2019BAC:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x2019BB0 Offset: 0x2019BB0
    internal bool <GetNumAsteroidSectors>b__7_0(SectorBlueprint e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2019BC8;
        }
        return ((MEM8(e + 0x30) >> 2) & 0x1);
        L_2019BC8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
