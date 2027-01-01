// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2013
// ============================================================================
private sealed class FactionWarFriendRequestor.<>c
{
    // ---- Fields ----
    public static readonly FactionWarFriendRequestor.<>c <>9; // 0x0
    public static Func<FactionWarFriendRequestor.ScoredFaction, float> <>9__1_0; // 0x8
    public static Func<FactionWarFriendRequestor.ScoredFaction, Faction> <>9__1_1; // 0x10

    // ---- Methods ----

    // RVA: 0x2106F80 Offset: 0x2106F80
    private static void .cctor()
    {
        if ((*(0x3B0BC9D) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c));
            goto L_2106FB0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c));
        *(0x3B0BC9D) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c));
        L_2106FB0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2106FEC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2106FEC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2106FF0 Offset: 0x2106FF0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2106FF8 Offset: 0x2106FF8
    internal float <MakeRequests>b__1_0(FactionWarFriendRequestor.ScoredFaction e)
    {
        return this;
    }

    // RVA: 0x2107000 Offset: 0x2107000
    internal Faction <MakeRequests>b__1_1(FactionWarFriendRequestor.ScoredFaction e)
    {
        return x2;
    }
}
