// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 191
// ============================================================================
private sealed class OptionsScreen.<>c
{
    // ---- Fields ----
    public static readonly OptionsScreen.<>c <>9; // 0x0
    public static Func<int, int> <>9__75_0; // 0x8
    public static Func<int, string> <>9__75_1; // 0x10
    public static Func<Resolution, bool> <>9__76_0; // 0x18
    public static Func<Resolution, string> <>9__76_1; // 0x20
    public static Func<Resolution, bool> <>9__76_2; // 0x28

    // ---- Methods ----

    // RVA: 0x1F966D8 Offset: 0x1F966D8
    private static void .cctor()
    {
        if ((*(0x3B0B072) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
            goto L_1F96708;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
        *(0x3B0B072) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
        L_1F96708:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F96744;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F96744:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F96748 Offset: 0x1F96748
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F96750 Offset: 0x1F96750
    internal int <refresh>b__75_0(int e)
    {
        return e;
    }

    // RVA: 0x1F96758 Offset: 0x1F96758
    internal string <refresh>b__75_1(int e)
    {
        local_c = e;
        t1 = System.Int32.ToString((sp + 12));
        return t1;
    }

    // RVA: 0x1F96774 Offset: 0x1F96774
    internal bool <RefreshScreenResolutionDropdown>b__76_0(Resolution e)
    {
        local_0 = e;
        local_8 = x2;
        if ((*(0x3B0B073) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_1F967B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0B073) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_1F967B0:
        t1 = UnityEngine.Resolution.get_width(sp);
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x19 = t1;
            goto L_1F967D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x19 = t1;
        L_1F967D4:
        if (*(0x3B07B16) != 0) {
            x21 = 0x3b07000;
            goto L_1F967F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        x21 = 0x3b07000;
        L_1F967F4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1F96808;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1F96808:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F968C4;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F968C4;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F968C4;
        if (x19 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x1C)) goto L_1F96838;
        x0 = 0;
        goto L_1F968B4;
        L_1F96838:
        t2 = UnityEngine.Resolution.get_height(sp);
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x19 = t2;
            goto L_1F9685C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x19 = t2;
        L_1F9685C:
        if (MEM8(x21 + 0xB16) != 0) goto L_1F96878;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        MEM8(x21 + 0xB16) = 1;
        L_1F96878:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1F9688C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1F9688C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F968C4;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F968C4;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F968C4;
        x0 = (x19 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x20) ? 1 : 0);
        L_1F968B4:
        return x0;
        L_1F968C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F968C8 Offset: 0x1F968C8
    internal string <RefreshScreenResolutionDropdown>b__76_1(Resolution e)
    {
        local_10 = e;
        local_18 = x2;
        if ((*(0x3B0B074) & 1) != 0) {
            x20 = &slot(typeof(object[]));
            x21 = &slot(typeof(int));
            goto L_1F96930;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        IL2CPP_RUNTIME_CLASS_INIT("{0:N0} x {1:N0} @ {2}Hz ({3:N2})" /* string literal */);
        *(0x3B0B074) = 1;
        x20 = &slot(typeof(object[]));
        x21 = &slot(typeof(int));
        L_1F96930:
        il2cpp_helper_0xB0E9F0(MEM64(x20));
        t1 = UnityEngine.Resolution.get_width((sp + 0x10));
        local_c = t1;
        il2cpp_helper_0xB0EA88(MEM64(x21));
        if (x0 == 0) goto L_1F96AFC;
        if (x0 == 0) {
            x19 = x0;
            x20 = x0;
            goto L_1F96980;
        }
        il2cpp_helper_0xB0EA84(x0);
        if (x0 == 0) goto L_1F96AF0;
        x19 = x0;
        x20 = x0;
        L_1F96980:
        if (MEM32(x19 + 0x18) == 0) goto L_1F96AEC;
        MEM64(x19 + 0x20) = x20;
        IL2CPP_WRITE_BARRIER((x19 + 0x20), x20);
        t2 = UnityEngine.Resolution.get_height((sp + 0x10));
        local_8 = t2;
        il2cpp_helper_0xB0EA88(MEM64(x21));
        if (x0 == 0) {
            x20 = x0;
            goto L_1F969D4;
        }
        il2cpp_helper_0xB0EA84(x0);
        if (x0 == 0) goto L_1F96AF0;
        x20 = x0;
        L_1F969D4:
        if (MEM32(x19 + 0x18) <= 1) goto L_1F96AEC;
        MEM64(x19 + 0x28) = x20;
        IL2CPP_WRITE_BARRIER((x19 + 0x28), x20);
        t3 = UnityEngine.Resolution.get_refreshRate((sp + 0x10));
        local_4 = t3;
        il2cpp_helper_0xB0EA88(MEM64(x21));
        if (x0 == 0) {
            x20 = x0;
            goto L_1F96A2C;
        }
        il2cpp_helper_0xB0EA84(x0);
        if (x0 == 0) goto L_1F96AF0;
        x20 = x0;
        L_1F96A2C:
        if (MEM32(x19 + 0x18) <= 2) goto L_1F96AEC;
        MEM64(x19 + 0x30) = x20;
        IL2CPP_WRITE_BARRIER((x19 + 0x30), x20);
        t4 = UnityEngine.Resolution.get_width((sp + 0x10));
        t5 = UnityEngine.Resolution.get_height((sp + 0x10));
        local_0 = ((float)(t4) / (float)(t5));
        il2cpp_helper_0xB0EA88(typeof(float));
        if (x0 == 0) {
            x20 = x0;
            goto L_1F96AA8;
        }
        il2cpp_helper_0xB0EA84(x0);
        if (x0 == 0) goto L_1F96AF0;
        x20 = x0;
        L_1F96AA8:
        if (MEM32(x19 + 0x18) <= 3) goto L_1F96AEC;
        MEM64(x19 + 0x38) = x20;
        IL2CPP_WRITE_BARRIER((x19 + 0x38), x20);
        t6 = System.String.Format("{0:N0} x {1:N0} @ {2}Hz ({3:N2})" /* string literal */, x19);
        return t6;
        L_1F96AEC:
        il2cpp_helper_0xB0EBC8(x0);
        L_1F96AF0:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
        L_1F96AFC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F96B00 Offset: 0x1F96B00
    internal bool <RefreshScreenResolutionDropdown>b__76_2(Resolution e)
    {
        local_10 = e;
        local_18 = x2;
        local_8 = 0;
        local_0 = 0;
        t1 = UnityEngine.Resolution.get_width((sp + 0x10));
        t2 = UnityEngine.Screen.get_width();
        if (t1 != t2) {
            x0 = 0;
            goto L_1F96B98;
        }
        t3 = UnityEngine.Resolution.get_height((sp + 0x10));
        t4 = UnityEngine.Screen.get_height();
        if (t3 != t4) goto L_1F96B94;
        t5 = UnityEngine.Resolution.get_refreshRate((sp + 0x10));
        t6 = UnityEngine.Screen.get_currentResolution();
        local_0 = t6;
        local_8 = x1;
        t7 = UnityEngine.Resolution.get_refreshRate(sp);
        x0 = (t5 == t7 ? 1 : 0);
        goto L_1F96B98;
        L_1F96B94:
        x0 = 0;
        L_1F96B98:
        return x0;
    }
}
