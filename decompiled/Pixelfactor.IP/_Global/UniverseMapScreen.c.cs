// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 380
// ============================================================================
private sealed class UniverseMapScreen.<>c
{
    // ---- Fields ----
    public static readonly UniverseMapScreen.<>c <>9; // 0x0
    public static Func<Faction, long> <>9__75_1; // 0x8
    public static Func<Faction, string> <>9__75_2; // 0x10
    public static Func<Sector, float> <>9__133_0; // 0x18
    public static Func<Sector, float> <>9__133_1; // 0x20
    public static Func<Sector, float> <>9__133_2; // 0x28
    public static Func<Sector, float> <>9__133_3; // 0x30

    // ---- Methods ----

    // RVA: 0x2183914 Offset: 0x2183914
    private static void .cctor()
    {
        if ((*(0x3B0C16A) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
            goto L_2183944;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
        *(0x3B0C16A) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
        L_2183944:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2183980;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2183980:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2183984 Offset: 0x2183984
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x218398C Offset: 0x218398C
    internal long <GetSectorHomeSectorsDescription>b__75_1(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_218399C;
        }
        return Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(e); // tail call
        L_218399C:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21839A4 Offset: 0x21839A4
    internal string <GetSectorHomeSectorsDescription>b__75_2(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21839B8;
        }
        return Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(e, 0); // tail call
        L_21839B8:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21839C0 Offset: 0x21839C0
    internal float <GetMapRect>b__133_0(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21839D4;
        }
        return this;
        L_21839D4:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x21839D8 Offset: 0x21839D8
    internal float <GetMapRect>b__133_1(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21839EC;
        }
        return this;
        L_21839EC:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x21839F0 Offset: 0x21839F0
    internal float <GetMapRect>b__133_2(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2183A04;
        }
        return this;
        L_2183A04:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x2183A08 Offset: 0x2183A08
    internal float <GetMapRect>b__133_3(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2183A1C;
        }
        return this;
        L_2183A1C:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
