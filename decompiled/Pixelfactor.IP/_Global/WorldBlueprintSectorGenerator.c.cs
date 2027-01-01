// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1584
// ============================================================================
private sealed class WorldBlueprintSectorGenerator.<>c
{
    // ---- Fields ----
    public static readonly WorldBlueprintSectorGenerator.<>c <>9; // 0x0
    public static Func<SectorBlueprint, int> <>9__18_0; // 0x8
    public static Func<SectorBlueprint, Vector3> <>9__19_0; // 0x10
    public static Func<SectorConnection, SectorBlueprint> <>9__25_0; // 0x18
    public static Func<SectorConnection, SectorBlueprint> <>9__25_1; // 0x20

    // ---- Methods ----

    // RVA: 0x201B8B8 Offset: 0x201B8B8
    private static void .cctor()
    {
        if ((*(0x3B0B4BF) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            goto L_201B8E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
        *(0x3B0B4BF) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
        L_201B8E8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_201B924;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_201B924:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201B928 Offset: 0x201B928
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x201B930 Offset: 0x201B930
    internal int <WeightNodeBySnakinessSetting>b__18_0(SectorBlueprint e)
    {
        if ((*(0x3B0B4C0) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_201B95C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.get_Count()));
        *(0x3B0B4C0) = 1;
        L_201B95C:
        if (e == 0) goto L_201B978;
        if (MEM64(e + 0x28) == 0) goto L_201B978;
        return MEM32(MEM64(e + 0x28) + 0x18);
        L_201B978:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201B97C Offset: 0x201B97C
    internal Vector3 <Generate>b__19_0(SectorBlueprint s)
    {
        if (s == 0) {
            x0 = this;
            x1 = s;
            goto L_201B994;
        }
        return this;
        L_201B994:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x201B998 Offset: 0x201B998
    internal SectorBlueprint <AreConnected>b__25_0(SectorConnection c)
    {
        if (c == 0) {
            x0 = this;
            x1 = c;
            goto L_201B9AC;
        }
        return MEM64(c + 0x10);
        L_201B9AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x201B9B0 Offset: 0x201B9B0
    internal SectorBlueprint <AreConnected>b__25_1(SectorConnection c)
    {
        if (c == 0) {
            x0 = this;
            x1 = c;
            goto L_201B9C4;
        }
        return MEM64(c + 0x10);
        L_201B9C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
