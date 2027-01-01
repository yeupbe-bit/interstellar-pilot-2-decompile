// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 358
// ============================================================================
private sealed class ShipBuyScreen.<>c
{
    // ---- Fields ----
    public static readonly ShipBuyScreen.<>c <>9; // 0x0
    public static Action<CreateUnitVariantScreen> <>9__66_0; // 0x8

    // ---- Methods ----

    // RVA: 0x2176028 Offset: 0x2176028
    private static void .cctor()
    {
        if ((*(0x3B0C0E7) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c));
            goto L_2176058;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c));
        *(0x3B0C0E7) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipBuyScreen.<>c));
        L_2176058:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2176094;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2176094:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2176098 Offset: 0x2176098
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21760A0 Offset: 0x21760A0
    internal void <CustomizeButtonClick>b__66_0(CreateUnitVariantScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21760B8;
        }
        MEM8(screen + 0xAC) = 1;
        return;
        L_21760B8:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
