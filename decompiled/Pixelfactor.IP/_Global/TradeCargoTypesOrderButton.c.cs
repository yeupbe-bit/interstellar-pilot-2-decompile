// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 653
// ============================================================================
private sealed class TradeCargoTypesOrderButton.<>c
{
    // ---- Fields ----
    public static readonly TradeCargoTypesOrderButton.<>c <>9; // 0x0
    public static Func<CargoClass, string> <>9__1_1; // 0x8
    public static Func<CargoClass, MultiCargoPickerItem> <>9__1_2; // 0x10

    // ---- Methods ----

    // RVA: 0x21E493C Offset: 0x21E493C
    private static void .cctor()
    {
        if ((*(0x3B0C556) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c));
            goto L_21E496C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c));
        *(0x3B0C556) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c));
        L_21E496C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21E49A8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21E49A8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21E49AC Offset: 0x21E49AC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E49B4 Offset: 0x21E49B4
    internal string <OnButtonClick>b__1_1(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21E49C8;
        }
        return MEM64(e + 0x30);
        L_21E49C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21E49CC Offset: 0x21E49CC
    internal MultiCargoPickerItem <OnButtonClick>b__1_2(CargoClass e)
    {
        if ((*(0x3B0C557) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerItem));
            goto L_21E4A00;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerItem));
        *(0x3B0C557) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerItem));
        L_21E4A00:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_21E4A34;
        Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerItem.ctor(x0);
        MEM64(x0 + 0x18) = e;
        IL2CPP_WRITE_BARRIER((x0 + 0x18), e);
        return x0;
        L_21E4A34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
