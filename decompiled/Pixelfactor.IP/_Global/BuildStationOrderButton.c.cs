// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 585
// ============================================================================
private sealed class BuildStationOrderButton.<>c
{
    // ---- Fields ----
    public static readonly BuildStationOrderButton.<>c <>9; // 0x0
    public static Func<SectorMapSelectionItem, bool> <>9__5_1; // 0x8

    // ---- Methods ----

    // RVA: 0x21D6694 Offset: 0x21D6694
    private static void .cctor()
    {
        if ((*(0x3B0C496) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c));
            goto L_21D66C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c));
        *(0x3B0C496) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c));
        L_21D66C4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21D6700;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21D6700:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21D6704 Offset: 0x21D6704
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D670C Offset: 0x21D670C
    internal bool <ShowSectorMap>b__5_1(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C497) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21D6740;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C497) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_21D6740:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x19 = MEM64(item);
            goto L_21D6754;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x19 = MEM64(item);
        L_21D6754:
        return UnityEngine.Object.op_Equality(x19, 0); // tail call
    }
}
