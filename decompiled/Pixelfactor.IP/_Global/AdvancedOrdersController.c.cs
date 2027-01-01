// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 554
// ============================================================================
private sealed class AdvancedOrdersController.<>c
{
    // ---- Fields ----
    public static readonly AdvancedOrdersController.<>c <>9; // 0x0
    public static Func<Fleet, bool> <>9__61_0; // 0x8
    public static Func<Fleet, bool> <>9__63_0; // 0x10

    // ---- Methods ----

    // RVA: 0x21CEDE0 Offset: 0x21CEDE0
    private static void .cctor()
    {
        if ((*(0x3B0C441) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
            goto L_21CEE10;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
        *(0x3B0C441) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.AdvancedOrdersController.<>c));
        L_21CEE10:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21CEE4C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21CEE4C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21CEE50 Offset: 0x21CEE50
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CEE58 Offset: 0x21CEE58
    internal bool <GetFormationTightnessLabel>b__61_0(Fleet e)
    {
        if ((*(0x3B0C442) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21CEE8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C442) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21CEE8C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21CEE9C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21CEE9C:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }

    // RVA: 0x21CEEB4 Offset: 0x21CEEB4
    internal bool <GetPreferToCloakLabel>b__63_0(Fleet e)
    {
        if ((*(0x3B0C443) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21CEEE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C443) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21CEEE8:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21CEEF8;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21CEEF8:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }
}
