// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 864
// ============================================================================
private sealed class BountyScreen.<>c
{
    // ---- Fields ----
    public static readonly BountyScreen.<>c <>9; // 0x0
    public static Func<FactionBountyItem, bool> <>9__16_0; // 0x8
    public static Func<FactionBountyItem, int> <>9__18_0; // 0x10
    public static Func<FactionBountyItem, int> <>9__18_1; // 0x18

    // ---- Methods ----

    // RVA: 0x1EA96C0 Offset: 0x1EA96C0
    private static void .cctor()
    {
        if ((*(0x3B0A724) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
            goto L_1EA96F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
        *(0x3B0A724) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
        L_1EA96F0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EA972C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EA972C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA9730 Offset: 0x1EA9730
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EA9738 Offset: 0x1EA9738
    internal bool <GetBountyItemsFromBountyBoard>b__16_0(FactionBountyItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EA9748;
        }
        return Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(e); // tail call
        L_1EA9748:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA9750 Offset: 0x1EA9750
    internal int <GetItems>b__18_0(FactionBountyItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EA9764;
        }
        return MEM32(e + 0x20);
        L_1EA9764:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA9768 Offset: 0x1EA9768
    internal int <GetItems>b__18_1(FactionBountyItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EA977C;
        }
        return MEM32(e + 0x20);
        L_1EA977C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
