// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 127
// ============================================================================
private sealed class FactionsScreen.<>c
{
    // ---- Fields ----
    public static readonly FactionsScreen.<>c <>9; // 0x0
    public static Func<Faction, long> <>9__61_2; // 0x8
    public static Func<Faction, long> <>9__62_2; // 0x10

    // ---- Methods ----

    // RVA: 0x1E6F920 Offset: 0x1E6F920
    private static void .cctor()
    {
        if ((*(0x3B0A475) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
            goto L_1E6F950;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
        *(0x3B0A475) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
        L_1E6F950:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E6F98C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E6F98C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E6F990 Offset: 0x1E6F990
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E6F998 Offset: 0x1E6F998
    internal long <RefreshEnemiesLabel>b__61_2(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E6F9A8;
        }
        return Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(e); // tail call
        L_1E6F9A8:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E6F9B0 Offset: 0x1E6F9B0
    internal long <RefreshFriendsLabel>b__62_2(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E6F9C0;
        }
        return Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(e); // tail call
        L_1E6F9C0:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
