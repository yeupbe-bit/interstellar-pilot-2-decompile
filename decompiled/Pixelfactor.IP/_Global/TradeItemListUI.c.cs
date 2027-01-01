// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 285
// ============================================================================
private sealed class TradeItemListUI.<>c
{
    // ---- Fields ----
    public static readonly TradeItemListUI.<>c <>9; // 0x0
    public static Func<CargoClass, bool> <>9__1_0; // 0x8
    public static Func<KeyValuePair<CargoClass, int>, CargoClass> <>9__1_1; // 0x10
    public static Func<CargoClass, string> <>9__5_0; // 0x18
    public static Func<CargoClass, string> <>9__5_1; // 0x20
    public static Func<CargoClass, bool> <>9__5_4; // 0x28
    public static Func<CargoClass, bool> <>9__5_5; // 0x30
    public static Func<CargoClass, string> <>9__5_7; // 0x38

    // ---- Methods ----

    // RVA: 0x20B27CC Offset: 0x20B27CC
    private static void .cctor()
    {
        if ((*(0x3B0B9AB) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
            goto L_20B27FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
        *(0x3B0B9AB) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
        L_20B27FC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20B2838;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20B2838:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B283C Offset: 0x20B283C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20B2844 Offset: 0x20B2844
    internal bool <OnRefreshing>b__1_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B2860;
        }
        return (MEM8(e + 0x25) == 0 ? 1 : 0);
        L_20B2860:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B2864 Offset: 0x20B2864
    internal CargoClass <OnRefreshing>b__1_1(KeyValuePair<CargoClass, int> e)
    {
        if ((*(0x3B0B9AC) & 1) != 0) {
            x19 = e;
            goto L_20B2890;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
        *(0x3B0B9AC) = 1;
        L_20B2890:
        return e;
    }

    // RVA: 0x20B28A0 Offset: 0x20B28A0
    internal string <SortItems>b__5_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B28B4;
        }
        return MEM64(e + 0x30);
        L_20B28B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B28B8 Offset: 0x20B28B8
    internal string <SortItems>b__5_1(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B28CC;
        }
        return MEM64(e + 0x30);
        L_20B28CC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B28D0 Offset: 0x20B28D0
    internal bool <SortItems>b__5_4(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B28E4;
        }
        return MEM8(e + 0x48);
        L_20B28E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B28E8 Offset: 0x20B28E8
    internal bool <SortItems>b__5_5(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B28FC;
        }
        return MEM8(e + 0x49);
        L_20B28FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B2900 Offset: 0x20B2900
    internal string <SortItems>b__5_7(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B2914;
        }
        return MEM64(e + 0x30);
        L_20B2914:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
