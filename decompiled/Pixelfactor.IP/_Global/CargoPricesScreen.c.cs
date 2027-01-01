// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 823
// ============================================================================
private sealed class CargoPricesScreen.<>c
{
    // ---- Fields ----
    public static readonly CargoPricesScreen.<>c <>9; // 0x0
    public static Func<CargoClass, bool> <>9__22_1; // 0x8
    public static Func<CargoClass, bool> <>9__22_2; // 0x10
    public static Func<CargoClass, string> <>9__22_3; // 0x18
    public static Func<CargoClass, CargoPriceTypeData> <>9__22_4; // 0x20

    // ---- Methods ----

    // RVA: 0x1E9F848 Offset: 0x1E9F848
    private static void .cctor()
    {
        if ((*(0x3B0A6A3) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c));
            goto L_1E9F878;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c));
        *(0x3B0A6A3) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen.<>c));
        L_1E9F878:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E9F8B4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E9F8B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9F8B8 Offset: 0x1E9F8B8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E9F8C0 Offset: 0x1E9F8C0
    internal bool <GetCargoPriceTypeDataItems>b__22_1(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9F8D4;
        }
        return MEM8(e + 0x49);
        L_1E9F8D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9F8D8 Offset: 0x1E9F8D8
    internal bool <GetCargoPriceTypeDataItems>b__22_2(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9F8EC;
        }
        return MEM8(e + 0x48);
        L_1E9F8EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9F8F0 Offset: 0x1E9F8F0
    internal string <GetCargoPriceTypeDataItems>b__22_3(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9F904;
        }
        return MEM64(e + 0x30);
        L_1E9F904:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9F908 Offset: 0x1E9F908
    internal CargoPriceTypeData <GetCargoPriceTypeDataItems>b__22_4(CargoClass e)
    {
        if ((*(0x3B0A6A4) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceTypeData));
            goto L_1E9F93C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceTypeData));
        *(0x3B0A6A4) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceTypeData));
        L_1E9F93C:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_1E9F97C;
        System.Object.ctor(x0);
        MEM64(x0 + 0x10) = e;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), e);
        MEM8(x0 + 0x18) = 1;
        return x0;
        L_1E9F97C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
