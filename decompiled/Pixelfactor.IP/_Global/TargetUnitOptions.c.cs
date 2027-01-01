// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 474
// ============================================================================
private sealed class TargetUnitOptions.<>c
{
    // ---- Fields ----
    public static readonly TargetUnitOptions.<>c <>9; // 0x0
    public static Func<SectorMapSelectionItem, bool> <>9__24_1; // 0x8

    // ---- Methods ----

    // RVA: 0x21A8FDC Offset: 0x21A8FDC
    private static void .cctor()
    {
        if ((*(0x3B0C2C8) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c));
            goto L_21A900C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c));
        *(0x3B0C2C8) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c));
        L_21A900C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21A9048;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21A9048:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A904C Offset: 0x21A904C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A9054 Offset: 0x21A9054
    internal bool <ShowSectorMap>b__24_1(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C2C9) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21A9088;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C2C9) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_21A9088:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x19 = MEM64(item);
            goto L_21A909C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x19 = MEM64(item);
        L_21A909C:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
    }
}
