// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 804
// ============================================================================
private sealed class ComponentTradeItemList.<>c
{
    // ---- Fields ----
    public static readonly ComponentTradeItemList.<>c <>9; // 0x0
    public static Func<ComponentClass, bool> <>9__10_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1E96B58 Offset: 0x1E96B58
    private static void .cctor()
    {
        if ((*(0x3B0A62F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c));
            goto L_1E96B88;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c));
        *(0x3B0A62F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c));
        L_1E96B88:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E96BC4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E96BC4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E96BC8 Offset: 0x1E96BC8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E96BD0 Offset: 0x1E96BD0
    internal bool <OnRefreshing>b__10_0(ComponentClass e)
    {
        if ((*(0x3B0A630) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1E96C04;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A630) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1E96C04:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E96C14;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1E96C14:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }
}
