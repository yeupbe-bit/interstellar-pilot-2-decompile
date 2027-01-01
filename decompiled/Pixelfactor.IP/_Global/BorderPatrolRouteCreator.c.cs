// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2031
// ============================================================================
private sealed class BorderPatrolRouteCreator.<>c
{
    // ---- Fields ----
    public static readonly BorderPatrolRouteCreator.<>c <>9; // 0x0
    public static Func<BorderPatrolRouteCreator.BorderSector, int> <>9__0_2; // 0x8

    // ---- Methods ----

    // RVA: 0x210C414 Offset: 0x210C414
    private static void .cctor()
    {
        if ((*(0x3B0BCC5) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c));
            goto L_210C444;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c));
        *(0x3B0BCC5) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c));
        L_210C444:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_210C480;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_210C480:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x210C484 Offset: 0x210C484
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x210C48C Offset: 0x210C48C
    internal int <TryCreate>b__0_2(BorderPatrolRouteCreator.BorderSector e)
    {
        return x2;
    }
}
