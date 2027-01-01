// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 993
// ============================================================================
private sealed class TradeRouteScenarioWorld.<>c
{
    // ---- Fields ----
    public static readonly TradeRouteScenarioWorld.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__7_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1ED8E94 Offset: 0x1ED8E94
    private static void .cctor()
    {
        if ((*(0x3B0A8D8) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c));
            goto L_1ED8EC4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c));
        *(0x3B0A8D8) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c));
        L_1ED8EC4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED8F00;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1ED8F00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED8F04 Offset: 0x1ED8F04
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED8F0C Offset: 0x1ED8F0C
    internal bool <OnNewGame>b__7_0(Unit unit)
    {
        if ((*(0x3B0A8D9) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_1ED8F44;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT("Dymapa 753" /* string literal */);
        *(0x3B0A8D9) = 1;
        L_1ED8F44:
        if (unit == 0) goto L_1ED8FDC;
        if (MEM64(unit + 0x20) == 0) goto L_1ED8FDC;
        t1 = System.String.op_Equality(MEM64(MEM64(unit + 0x20) + 0xB0), "Dymapa 753" /* string literal */);
        if ((t1 & 1) != 0) goto L_1ED8FCC;
        if (MEM64(unit + 0xB8) == 0) {
            x0 = t1;
            goto L_1ED8FDC;
        }
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(MEM64(unit + 0xB8) + 0x18);
            x21 = &slot("Dymapa 753" /* string literal */);
            goto L_1ED8F90;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(MEM64(unit + 0xB8) + 0x18);
        x21 = &slot("Dymapa 753" /* string literal */);
        L_1ED8F90:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_1ED8FCC;
        if (MEM64(unit + 0xB8) == 0) {
            x0 = t2;
            goto L_1ED8FDC;
        }
        if (MEM64(MEM64(unit + 0xB8) + 0x18) == 0) {
            x0 = t2;
            goto L_1ED8FDC;
        }
        return System.String.op_Inequality(MEM64(MEM64(MEM64(unit + 0xB8) + 0x18) + 0xB0), MEM64(x21)); // tail call
        L_1ED8FCC:
        return 0;
        L_1ED8FDC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
