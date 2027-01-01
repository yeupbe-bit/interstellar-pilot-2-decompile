// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 639
// ============================================================================
private sealed class RearmOrderHelper.<>c
{
    // ---- Fields ----
    public static readonly RearmOrderHelper.<>c <>9; // 0x0
    public static Func<float, string> <>9__0_1; // 0x8

    // ---- Methods ----

    // RVA: 0x21E1010 Offset: 0x21E1010
    private static void .cctor()
    {
        if ((*(0x3B0C532) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c));
            goto L_21E1040;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c));
        *(0x3B0C532) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c));
        L_21E1040:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21E107C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21E107C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21E1080 Offset: 0x21E1080
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E1088 Offset: 0x21E1088
    internal string <ShowEquipmentUsagePrompt>b__0_1(float value)
    {
        if ((*(0x3B0C533) & 1) != 0) {
            f8 = f0;
            x1 = value;
            x19 = &slot("{0:P0}" /* string literal */);
            x20 = &slot(typeof(float));
            goto L_21E10D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        IL2CPP_RUNTIME_CLASS_INIT("{0:P0}" /* string literal */);
        *(0x3B0C533) = 1;
        f8 = f0;
        x19 = &slot("{0:P0}" /* string literal */);
        x20 = &slot(typeof(float));
        L_21E10D4:
        t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.GetDesiredEquipmentUsage01(0);
        local_c = t1;
        il2cpp_helper_0xB0EA88(MEM64(x20));
        t2 = System.String.Format(MEM64(x19), x0);
        return t2;
    }
}
