// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1825
// ============================================================================
private sealed class PatrolOrder.<>c
{
    // ---- Fields ----
    public static readonly PatrolOrder.<>c <>9; // 0x0
    public static Func<AIPatrolPathNode, Sector> <>9__9_0; // 0x8
    public static Func<Sector, string> <>9__9_1; // 0x10

    // ---- Methods ----

    // RVA: 0x2084F54 Offset: 0x2084F54
    private static void .cctor()
    {
        if ((*(0x3B0B7D1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c));
            goto L_2084F84;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c));
        *(0x3B0B7D1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c));
        L_2084F84:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2084FC0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2084FC0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2084FC4 Offset: 0x2084FC4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2084FCC Offset: 0x2084FCC
    internal Sector <GetDescription>b__9_0(AIPatrolPathNode e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2084FE0;
        }
        return MEM64(e + 0x20);
        L_2084FE0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2084FE4 Offset: 0x2084FE4
    internal string <GetDescription>b__9_1(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2084FF8;
        }
        return MEM64(e + 0xB0);
        L_2084FF8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
