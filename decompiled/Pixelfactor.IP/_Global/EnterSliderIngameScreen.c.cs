// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 776
// ============================================================================
private sealed class EnterSliderIngameScreen.<>c
{
    // ---- Fields ----
    public static readonly EnterSliderIngameScreen.<>c <>9; // 0x0
    public static Func<float, string> <>9__21_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1E8A5B0 Offset: 0x1E8A5B0
    private static void .cctor()
    {
        if ((*(0x3B0A5A7) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c));
            goto L_1E8A5E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c));
        *(0x3B0A5A7) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.<>c));
        L_1E8A5E0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E8A61C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E8A61C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E8A620 Offset: 0x1E8A620
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E8A628 Offset: 0x1E8A628
    internal string <.ctor>b__21_0(float value)
    {
        if ((*(0x3B0A5A8) & 1) != 0) {
            f8 = f0;
            x1 = value;
            x19 = &slot("{0:N2}" /* string literal */);
            x20 = &slot(typeof(float));
            goto L_1E8A674;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        IL2CPP_RUNTIME_CLASS_INIT("{0:N2}" /* string literal */);
        *(0x3B0A5A8) = 1;
        f8 = f0;
        x19 = &slot("{0:N2}" /* string literal */);
        x20 = &slot(typeof(float));
        L_1E8A674:
        local_c = f8;
        il2cpp_helper_0xB0EA88(MEM64(x20));
        t1 = System.String.Format(MEM64(x19), x0);
        return t1;
    }
}
