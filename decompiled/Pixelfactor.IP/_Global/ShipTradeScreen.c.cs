// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 258
// ============================================================================
private sealed class ShipTradeScreen.<>c
{
    // ---- Fields ----
    public static readonly ShipTradeScreen.<>c <>9; // 0x0
    public static Func<ShipTraderItemWrapper, bool> <>9__17_0; // 0x8
    public static Func<ShipTraderItemWrapper, UnitClass> <>9__17_1; // 0x10
    public static Func<ShipTraderItemWrapper, int> <>9__24_0; // 0x18

    // ---- Methods ----

    // RVA: 0x20AD9F8 Offset: 0x20AD9F8
    private static void .cctor()
    {
        if ((*(0x3B0B979) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
            goto L_20ADA28;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
        *(0x3B0B979) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
        L_20ADA28:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20ADA64;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20ADA64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ADA68 Offset: 0x20ADA68
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20ADA70 Offset: 0x20ADA70
    internal bool <CreateNewVariant>b__17_0(ShipTraderItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20ADA8C;
        }
        return (MEM64(e + 0x18) != 0 ? 1 : 0);
        L_20ADA8C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ADA90 Offset: 0x20ADA90
    internal UnitClass <CreateNewVariant>b__17_1(ShipTraderItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20ADAA4;
        }
        return MEM64(e + 0x28);
        L_20ADAA4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ADAA8 Offset: 0x20ADAA8
    internal int <GetItems>b__24_0(ShipTraderItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20ADACC;
        }
        if (MEM64(e + 0x28) == 0) goto L_20ADACC;
        if (MEM64(MEM64(e + 0x28) + 0xD8) == 0) goto L_20ADACC;
        return MEM32(MEM64(MEM64(e + 0x28) + 0xD8) + 0x38);
        L_20ADACC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
