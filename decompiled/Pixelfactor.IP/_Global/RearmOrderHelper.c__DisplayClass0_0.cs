// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 638
// ============================================================================
private sealed class RearmOrderHelper.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public EnterSliderIngameScreen.EnterSliderConfirmedHandler handler; // 0x10

    // ---- Methods ----

    // RVA: 0x21E0E88 Offset: 0x21E0E88
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E0E90 Offset: 0x21E0E90
    internal void <ShowEquipmentUsagePrompt>b__0(EnterSliderIngameScreen enterSliderScreen)
    {
        if ((*(0x3B0C531) & 1) != 0) {
            x0 = this;
            x1 = enterSliderScreen;
            x19 = enterSliderScreen;
            x20 = this;
            goto L_21E0EE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<float, string>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c.<ShowEquipmentUsagePrompt>b__0_1()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c));
        IL2CPP_RUNTIME_CLASS_INIT("Enter cargo space for rearming..." /* string literal */);
        *(0x3B0C531) = 1;
        L_21E0EE8:
        if (enterSliderScreen == 0) goto L_21E100C;
        if (MEM64(enterSliderScreen + 0xD8) == 0) {
            x0 = MEM64(enterSliderScreen + 0xD8);
            goto L_21E100C;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(enterSliderScreen + 0xD8)) + 0x558))(MEM64(enterSliderScreen + 0xD8), "Enter cargo space for rearming..." /* string literal */, MEM64(MEM64(MEM64(enterSliderScreen + 0xD8)) + 0x560), x3, x4, x5, x6, x7);
        if (MEM64(enterSliderScreen + 0xB8) == 0) {
            x0 = MEM64(enterSliderScreen + 0xB8);
            goto L_21E100C;
        }
        UnityEngine.UI.Slider.set_minValue(MEM64(enterSliderScreen + 0xB8), 0);
        if (MEM64(enterSliderScreen + 0xB8) == 0) {
            x0 = MEM64(enterSliderScreen + 0xB8);
            goto L_21E100C;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(enterSliderScreen + 0xB8)) + 0x428))(MEM64(enterSliderScreen + 0xB8), MEM64(MEM64(MEM64(enterSliderScreen + 0xB8)) + 0x430), x2, x3, x4, x5, x6, x7);
        if (MEM64(enterSliderScreen + 0xB8) == 0) {
            x0 = MEM64(enterSliderScreen + 0xB8);
            goto L_21E100C;
        }
        UnityEngine.UI.Slider.set_maxValue(MEM64(enterSliderScreen + 0xB8), 0);
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c) + 0xE0) != 0) {
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c));
            goto L_21E0F74;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c));
        x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c);
        x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c));
        L_21E0F74:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            goto L_21E0FDC;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x21 = &slot(typeof(System.Func<float, string>));
            goto L_21E0F98;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x23);
        x21 = &slot(typeof(System.Func<float, string>));
        L_21E0F98:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_21E100C;
        System.Func<float, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c.<ShowEquipmentUsagePrompt>b__0_1()));
        MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
        x21 = x0;
        L_21E0FDC:
        MEM64(enterSliderScreen + 0xE8) = x21;
        IL2CPP_WRITE_BARRIER((enterSliderScreen + 0xE8), x21);
        MEM8(enterSliderScreen + 0xF0) = 0;
        Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.add_EnterSliderConfirmed(enterSliderScreen, this.handler); // tail call
        return;
        L_21E100C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
