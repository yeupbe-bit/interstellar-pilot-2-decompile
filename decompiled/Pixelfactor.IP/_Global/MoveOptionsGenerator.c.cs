// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 487
// ============================================================================
private sealed class MoveOptionsGenerator.<>c
{
    // ---- Fields ----
    public static readonly MoveOptionsGenerator.<>c <>9; // 0x0
    public static Func<SectorMapSelectionItem, bool> <>9__12_1; // 0x8

    // ---- Methods ----

    // RVA: 0x21AD6D4 Offset: 0x21AD6D4
    private static void .cctor()
    {
        if ((*(0x3B0C2E7) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c));
            goto L_21AD704;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c));
        *(0x3B0C2E7) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c));
        L_21AD704:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21AD740;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21AD740:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AD744 Offset: 0x21AD744
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21AD74C Offset: 0x21AD74C
    internal bool <ShowSectorMap>b__12_1(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C2E8) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21AD780;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C2E8) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_21AD780:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x19 = MEM64(item);
            goto L_21AD794;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x19 = MEM64(item);
        L_21AD794:
        return UnityEngine.Object.op_Equality(x19, 0); // tail call
    }
}
