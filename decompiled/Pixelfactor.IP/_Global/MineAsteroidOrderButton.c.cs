// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 615
// ============================================================================
private sealed class MineAsteroidOrderButton.<>c
{
    // ---- Fields ----
    public static readonly MineAsteroidOrderButton.<>c <>9; // 0x0
    public static Func<SectorMapSelectionItem, bool> <>9__3_2; // 0x8

    // ---- Methods ----

    // RVA: 0x21DD1B4 Offset: 0x21DD1B4
    private static void .cctor()
    {
        if ((*(0x3B0C4F4) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c));
            goto L_21DD1E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c));
        *(0x3B0C4F4) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c));
        L_21DD1E4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21DD220;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21DD220:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21DD224 Offset: 0x21DD224
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21DD22C Offset: 0x21DD22C
    internal bool <ShowSectorMap>b__3_2(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C4F5) & 1) != 0) {
            x1 = item;
            x19 = item;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21DD260;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C4F5) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21DD260:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21DD274;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(item);
        L_21DD274:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_21DD2BC;
        if (MEM64(item) == 0) {
            x0 = t1;
            goto L_21DD2CC;
        }
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = MEM64(MEM64(item) + 0x78);
            goto L_21DD2A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = MEM64(MEM64(item) + 0x78);
        L_21DD2A4:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_21DD2BC:
        return 0;
        L_21DD2CC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
