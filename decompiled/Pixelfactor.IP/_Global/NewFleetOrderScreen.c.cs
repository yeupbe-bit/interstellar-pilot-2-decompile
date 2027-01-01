// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 662
// ============================================================================
private sealed class NewFleetOrderScreen.<>c
{
    // ---- Fields ----
    public static readonly NewFleetOrderScreen.<>c <>9; // 0x0
    public static Func<Fleet, string> <>9__13_0; // 0x8
    public static Func<Unit, string> <>9__13_1; // 0x10

    // ---- Methods ----

    // RVA: 0x21E692C Offset: 0x21E692C
    private static void .cctor()
    {
        if ((*(0x3B0C569) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c));
            goto L_21E695C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c));
        *(0x3B0C569) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.<>c));
        L_21E695C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21E6998;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21E6998:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21E699C Offset: 0x21E699C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E69A4 Offset: 0x21E69A4
    internal string <GetFleetNameText>b__13_0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21E69B8;
        }
        return Pixelfactor.IP.Engine.Fleet.GetFriendlyName(e, 1); // tail call
        L_21E69B8:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21E69C0 Offset: 0x21E69C0
    internal string <GetFleetNameText>b__13_1(Unit e)
    {
        if ((*(0x3B0C56A) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_21E69F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0C56A) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_21E69F4:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21E6A04;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21E6A04:
        return Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(e, 0); // tail call
    }
}
