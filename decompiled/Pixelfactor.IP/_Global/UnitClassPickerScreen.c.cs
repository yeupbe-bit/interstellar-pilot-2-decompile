// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 408
// ============================================================================
private sealed class UnitClassPickerScreen.<>c
{
    // ---- Fields ----
    public static readonly UnitClassPickerScreen.<>c <>9; // 0x0
    public static Func<UnitClass, bool> <>9__13_0; // 0x8
    public static Func<UnitClass, int> <>9__13_1; // 0x10
    public static Func<UnitClass, int> <>9__13_2; // 0x18
    public static Func<UnitClass, bool> <>9__13_3; // 0x20
    public static Func<UnitClass, int> <>9__13_4; // 0x28
    public static Func<UnitClass, int> <>9__13_5; // 0x30

    // ---- Methods ----

    // RVA: 0x218EE4C Offset: 0x218EE4C
    private static void .cctor()
    {
        if ((*(0x3B0C1DA) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c));
            goto L_218EE7C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c));
        *(0x3B0C1DA) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c));
        L_218EE7C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_218EEB8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_218EEB8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x218EEBC Offset: 0x218EEBC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x218EEC4 Offset: 0x218EEC4
    internal bool <refresh>b__13_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_218EF14;
        }
        if (MEM32(e + 0xE0) != 1) goto L_218EEE0;
        if (MEM32(e + 0xA0) == 0) goto L_218EEF0;
        L_218EEE0:
        x8 = 0;
        L_218EEE4:
        return (x8 & 1);
        L_218EEF0:
        if (MEM8(e + 0xA8) == 0) {
            x8 = MEM8(e + 0xA8);
            goto L_218EEE4;
        }
        if (MEM8(e + 0xAB) == 0) {
            x8 = MEM8(e + 0xAB);
            goto L_218EEE4;
        }
        t1 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(e);
        x0 = t1;
        x8 = (t1 ^ 1);
        goto L_218EEE4;
        L_218EF14:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x218EF18 Offset: 0x218EF18
    internal int <refresh>b__13_1(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_218EF34;
        }
        if (MEM64(e + 0xD8) == 0) goto L_218EF34;
        return MEM32(MEM64(e + 0xD8) + 0x38);
        L_218EF34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x218EF38 Offset: 0x218EF38
    internal int <refresh>b__13_2(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_218EF4C;
        }
        return MEM32(e + 0xC0);
        L_218EF4C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x218EF50 Offset: 0x218EF50
    internal bool <refresh>b__13_3(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_218EF88;
        }
        if (MEM32(e + 0xE0) != 2) goto L_218EF7C;
        if (MEM8(e + 0xA8) == 0) goto L_218EF7C;
        x0 = (MEM8(e + 0xAA) != 0 ? 1 : 0);
        goto L_218EF80;
        L_218EF7C:
        x0 = 0;
        L_218EF80:
        return x0;
        L_218EF88:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x218EF8C Offset: 0x218EF8C
    internal int <refresh>b__13_4(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_218EFA8;
        }
        if (MEM64(e + 0xD8) == 0) goto L_218EFA8;
        return MEM32(MEM64(e + 0xD8) + 0x38);
        L_218EFA8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x218EFAC Offset: 0x218EFAC
    internal int <refresh>b__13_5(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_218EFC0;
        }
        return MEM32(e + 0xC0);
        L_218EFC0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
