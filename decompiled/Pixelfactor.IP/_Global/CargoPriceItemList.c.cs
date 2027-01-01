// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 820
// ============================================================================
private sealed class CargoPriceItemList.<>c
{
    // ---- Fields ----
    public static readonly CargoPriceItemList.<>c <>9; // 0x0
    public static Func<CargoPriceData, bool> <>9__5_0; // 0x8
    public static Func<CargoPriceData, bool> <>9__5_1; // 0x10
    public static Func<CargoPriceData, Nullable<int>> <>9__5_2; // 0x18
    public static Func<CargoPriceData, bool> <>9__5_3; // 0x20
    public static Func<CargoPriceData, bool> <>9__5_4; // 0x28
    public static Func<CargoPriceData, Nullable<int>> <>9__5_5; // 0x30
    public static Func<CargoPriceData, int> <>9__5_6; // 0x38
    public static Func<CargoPriceData, int> <>9__5_7; // 0x40

    // ---- Methods ----

    // RVA: 0x1E9DDD8 Offset: 0x1E9DDD8
    private static void .cctor()
    {
        if ((*(0x3B0A689) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c));
            goto L_1E9DE08;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c));
        *(0x3B0A689) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c));
        L_1E9DE08:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E9DE44;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E9DE44:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9DE48 Offset: 0x1E9DE48
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E9DE50 Offset: 0x1E9DE50
    internal bool <GetTraders>b__5_0(CargoPriceData e)
    {
        if ((*(0x3B0A68A) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E9DE7C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B0A68A) = 1;
        L_1E9DE7C:
        if (e == 0) goto L_1E9DE98;
        return (MEM8(e + 0x10) == 0 ? 1 : 0);
        L_1E9DE98:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9DE9C Offset: 0x1E9DE9C
    internal bool <GetTraders>b__5_1(CargoPriceData e)
    {
        if ((*(0x3B0A68B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E9DEC8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B0A68B) = 1;
        L_1E9DEC8:
        if (e == 0) goto L_1E9DEE4;
        return (MEM8(e + 0x18) == 0 ? 1 : 0);
        L_1E9DEE4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9DEE8 Offset: 0x1E9DEE8
    internal Nullable<int> <GetTraders>b__5_2(CargoPriceData e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9DEFC;
        }
        return MEM64(e + 0x18);
        L_1E9DEFC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9DF00 Offset: 0x1E9DF00
    internal bool <GetTraders>b__5_3(CargoPriceData e)
    {
        if ((*(0x3B0A68C) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E9DF2C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B0A68C) = 1;
        L_1E9DF2C:
        if (e == 0) goto L_1E9DF48;
        return (MEM8(e + 0x10) == 0 ? 1 : 0);
        L_1E9DF48:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9DF4C Offset: 0x1E9DF4C
    internal bool <GetTraders>b__5_4(CargoPriceData e)
    {
        if ((*(0x3B0A68D) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E9DF78;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B0A68D) = 1;
        L_1E9DF78:
        if (e == 0) goto L_1E9DF94;
        return (MEM8(e + 0x18) == 0 ? 1 : 0);
        L_1E9DF94:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9DF98 Offset: 0x1E9DF98
    internal Nullable<int> <GetTraders>b__5_5(CargoPriceData e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9DFAC;
        }
        return MEM64(e + 0x18);
        L_1E9DFAC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9DFB0 Offset: 0x1E9DFB0
    internal int <GetTraders>b__5_6(CargoPriceData e)
    {
        if ((*(0x3B0A68E) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E9DFE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B0A68E) = 1;
        L_1E9DFE8:
        if (e == 0) goto L_1E9E008;
        return ((MEM32(e + 0x10) & 0xff) == 0 ? 0x3e7 : MEM32(e + 0x14));
        L_1E9E008:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9E00C Offset: 0x1E9E00C
    internal int <GetTraders>b__5_7(CargoPriceData e)
    {
        if ((*(0x3B0A68F) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E9E044;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B0A68F) = 1;
        L_1E9E044:
        if (e == 0) goto L_1E9E064;
        return ((MEM32(e + 0x10) & 0xff) == 0 ? 0x3e7 : MEM32(e + 0x14));
        L_1E9E064:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
