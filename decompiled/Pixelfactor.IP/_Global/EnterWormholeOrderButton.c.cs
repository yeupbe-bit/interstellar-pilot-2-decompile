// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 600
// ============================================================================
private sealed class EnterWormholeOrderButton.<>c
{
    // ---- Fields ----
    public static readonly EnterWormholeOrderButton.<>c <>9; // 0x0
    public static Func<SectorMapSelectionItem, bool> <>9__2_2; // 0x8

    // ---- Methods ----

    // RVA: 0x21D96DC Offset: 0x21D96DC
    private static void .cctor()
    {
        if ((*(0x3B0C4C1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c));
            goto L_21D970C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c));
        *(0x3B0C4C1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c));
        L_21D970C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21D9748;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21D9748:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21D974C Offset: 0x21D974C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D9754 Offset: 0x21D9754
    internal bool <SectorPicked>b__2_2(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C4C2) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21D9788;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C4C2) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_21D9788:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21D979C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = MEM64(item);
        L_21D979C:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_21D97CC;
        if (MEM64(item) == 0) {
            x0 = MEM64(item);
            goto L_21D97DC;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(item));
        x0 = (t2 == 8 ? 1 : 0);
        goto L_21D97D0;
        L_21D97CC:
        x0 = 0;
        L_21D97D0:
        return x0;
        L_21D97DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
