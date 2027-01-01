// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 138
// ============================================================================
private sealed class HudCurrentTargetUI.<>c
{
    // ---- Fields ----
    public static readonly HudCurrentTargetUI.<>c <>9; // 0x0
    public static Func<ClaimingFaction, bool> <>9__25_0; // 0x8
    public static Func<ClaimingFaction, float> <>9__25_1; // 0x10

    // ---- Methods ----

    // RVA: 0x1E71E5C Offset: 0x1E71E5C
    private static void .cctor()
    {
        if ((*(0x3B0A489) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c));
            goto L_1E71E8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c));
        *(0x3B0A489) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c));
        L_1E71E8C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E71EC8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E71EC8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E71ECC Offset: 0x1E71ECC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E71ED4 Offset: 0x1E71ED4
    internal bool <RefreshAdditionalInfo>b__25_0(ClaimingFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E71EFC;
        }
        if (MEM64(e + 0x18) == 0) {
            x0 = MEM64(e + 0x18);
            goto L_1E71EFC;
        }
        t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(e + 0x18));
        return ((-t1) & 1);
        L_1E71EFC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E71F00 Offset: 0x1E71F00
    internal float <RefreshAdditionalInfo>b__25_1(ClaimingFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E71F14;
        }
        return this;
        L_1E71F14:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
