// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1284
// ============================================================================
private sealed class AIPatrolPath.<>c
{
    // ---- Fields ----
    public static readonly AIPatrolPath.<>c <>9; // 0x0
    public static Func<AIPatrolPathNodeBehaviour, int> <>9__16_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F75604 Offset: 0x1F75604
    private static void .cctor()
    {
        if ((*(0x3B0AF31) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.AIPatrolPath.<>c));
            goto L_1F75634;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AIPatrolPath.<>c));
        *(0x3B0AF31) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.AIPatrolPath.<>c));
        L_1F75634:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F75670;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F75670:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F75674 Offset: 0x1F75674
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F7567C Offset: 0x1F7567C
    internal int <FindNodes>b__16_0(AIPatrolPathNodeBehaviour e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F75690;
        }
        return MEM32(e + 0x18);
        L_1F75690:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
