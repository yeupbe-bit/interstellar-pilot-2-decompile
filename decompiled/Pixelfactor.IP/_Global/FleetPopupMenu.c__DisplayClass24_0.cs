// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 910
// ============================================================================
private sealed class FleetPopupMenu.<>c__DisplayClass24_0
{
    // ---- Fields ----
    public ScreenBase currentScreen; // 0x10

    // ---- Methods ----

    // RVA: 0x1EB8AAC Offset: 0x1EB8AAC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB9258 Offset: 0x1EB9258
    internal void <NewOrderButtonClick>b__0()
    {
        if ((*(0x3B0A7C2) & 1) != 0) {
            x19 = this;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_1EB928C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A7C2) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_1EB928C:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = this.currentScreen;
            goto L_1EB92A0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = this.currentScreen;
        L_1EB92A0:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_1EB9308;
        if (*(0x3B067FC) != 0) {
            x0 = t1;
            goto L_1EB92D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1EB92D4:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB9314;
        if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
            x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            goto L_1EB9314;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.currentScreen); // tail call
        return;
        L_1EB9308:
        return;
        L_1EB9314:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
