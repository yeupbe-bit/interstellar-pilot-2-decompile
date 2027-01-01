// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 611
// ============================================================================
private sealed class ManualTradeOrderButton.<>c
{
    // ---- Fields ----
    public static readonly ManualTradeOrderButton.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__4_0; // 0x8
    public static Action<CargoPickerScreen> <>9__9_0; // 0x10

    // ---- Methods ----

    // RVA: 0x21DC128 Offset: 0x21DC128
    private static void .cctor()
    {
        if ((*(0x3B0C4E4) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
            goto L_21DC158;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
        *(0x3B0C4E4) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
        L_21DC158:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21DC194;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21DC194:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21DC198 Offset: 0x21DC198
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21DC1A0 Offset: 0x21DC1A0
    internal bool <BuyLocationSectorPicked>b__4_0(Unit unit)
    {
        if ((*(0x3B0C4E5) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_21DC1D8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C4E5) = 1;
        L_21DC1D8:
        if (unit == 0) goto L_21DC258;
        t1 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(unit);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = t1;
            goto L_21DC208;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = t1;
        L_21DC208:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_21DC248;
        t3 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(unit);
        if (t3 == 0) {
            x0 = t3;
            goto L_21DC258;
        }
        t4 = Pixelfactor.IP.Engine.CargoTrader.get_SoldTradableCargoClasses(t3);
        if (t4 == 0) {
            x0 = t4;
            goto L_21DC258;
        }
        x0 = (MEM32(t4 + 0x20) > 0 ? 1 : 0);
        goto L_21DC24C;
        L_21DC248:
        x0 = 0;
        L_21DC24C:
        return x0;
        L_21DC258:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21DC25C Offset: 0x21DC25C
    internal void <SellLocationSectorMapItemPicked>b__9_0(CargoPickerScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21DC270;
        }
        MEM8(screen + 0xF9) = 0;
        return;
        L_21DC270:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
