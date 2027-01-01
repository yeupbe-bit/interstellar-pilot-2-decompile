// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 644
// ============================================================================
private sealed class SellAllCargoOrderButton.<>c
{
    // ---- Fields ----
    public static readonly SellAllCargoOrderButton.<>c <>9; // 0x0
    public static Action<SellCargoOrder> <>9__1_0; // 0x8

    // ---- Methods ----

    // RVA: 0x21E1CE4 Offset: 0x21E1CE4
    private static void .cctor()
    {
        if ((*(0x3B0C53F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c));
            goto L_21E1D14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c));
        *(0x3B0C53F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c));
        L_21E1D14:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21E1D50;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21E1D50:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21E1D54 Offset: 0x21E1D54
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E1D5C Offset: 0x21E1D5C
    internal void <OnButtonClick>b__1_0(SellCargoOrder order)
    {
        if (order == 0) {
            x0 = this;
            x1 = order;
            goto L_21E1D74;
        }
        MEM16(order + 0x78) = 1;
        return;
        L_21E1D74:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
