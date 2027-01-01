// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 568
// ============================================================================
private sealed class StanceSettingsController.<>c
{
    // ---- Fields ----
    public static readonly StanceSettingsController.<>c <>9; // 0x0
    public static Func<Fleet, bool> <>9__30_0; // 0x8
    public static Func<Fleet, bool> <>9__32_0; // 0x10
    public static Func<Fleet, bool> <>9__34_0; // 0x18

    // ---- Methods ----

    // RVA: 0x21D237C Offset: 0x21D237C
    private static void .cctor()
    {
        if ((*(0x3B0C45E) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
            goto L_21D23AC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
        *(0x3B0C45E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.StanceSettingsController.<>c));
        L_21D23AC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21D23E8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21D23E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21D23EC Offset: 0x21D23EC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D23F4 Offset: 0x21D23F4
    internal bool <GetCanInterceptLabel>b__30_0(Fleet e)
    {
        if ((*(0x3B0C45F) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21D2428;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C45F) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21D2428:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21D2438;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21D2438:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }

    // RVA: 0x21D2450 Offset: 0x21D2450
    internal bool <GetAggressionLabel>b__32_0(Fleet e)
    {
        if ((*(0x3B0C460) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21D2484;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C460) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21D2484:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21D2494;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21D2494:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }

    // RVA: 0x21D24AC Offset: 0x21D24AC
    internal bool <GetAttackLabelText>b__34_0(Fleet e)
    {
        if ((*(0x3B0C461) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21D24E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C461) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21D24E0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21D24F0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21D24F0:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }
}
