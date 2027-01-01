// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 690
// ============================================================================
private sealed class HudAutoPilotController.<>c
{
    // ---- Fields ----
    public static readonly HudAutoPilotController.<>c <>9; // 0x0
    public static Action <>9__9_0; // 0x8

    // ---- Methods ----

    // RVA: 0x21F07A0 Offset: 0x21F07A0
    private static void .cctor()
    {
        if ((*(0x3B0C5CF) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c));
            goto L_21F07D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c));
        *(0x3B0C5CF) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c));
        L_21F07D0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21F080C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21F080C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21F0810 Offset: 0x21F0810
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21F0818 Offset: 0x21F0818
    internal void <SetOrderButtonClick>b__9_0()
    {
        if (*(0x3B067FC) != 0) {
            x0 = this;
            goto L_21F083C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_21F083C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F087C;
        if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) goto L_21F087C;
        t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_RootScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
        Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToRootScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t1); // tail call
        return;
        L_21F087C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
