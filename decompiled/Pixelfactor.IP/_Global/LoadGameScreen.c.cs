// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 876
// ============================================================================
private sealed class LoadGameScreen.<>c
{
    // ---- Fields ----
    public static readonly LoadGameScreen.<>c <>9; // 0x0
    public static Func<EngineSaveGameHeader, string> <>9__31_0; // 0x8
    public static Action<bool> <>9__31_1; // 0x10
    public static Action<bool> <>9__32_0; // 0x18

    // ---- Methods ----

    // RVA: 0x1EB0FDC Offset: 0x1EB0FDC
    private static void .cctor()
    {
        if ((*(0x3B0A762) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
            goto L_1EB100C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
        *(0x3B0A762) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
        L_1EB100C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EB1048;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EB1048:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EB104C Offset: 0x1EB104C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB1054 Offset: 0x1EB1054
    internal string <ExportMultipleVariants>b__31_0(EngineSaveGameHeader e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EB1068;
        }
        return MEM64(e + 0x20);
        L_1EB1068:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EB106C Offset: 0x1EB106C
    internal void <ExportMultipleVariants>b__31_1(bool success)
    {
        if ((*(0x3B0A763) & 1) != 0) {
            x1 = success;
            x19 = success;
            goto L_1EB1098;
        }
        IL2CPP_RUNTIME_CLASS_INIT("Saved games were exported successfully." /* string literal */);
        *(0x3B0A763) = 1;
        L_1EB1098:
        if ((success & 1) == 0) goto L_1EB1104;
        if (*(0x3B067FC) != 0) goto L_1EB10BC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1EB10BC:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_1EB1110;
        }
        Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Saved games were exported successfully." /* string literal */, 1, 0, 3, 0, 0x202); // tail call
        return;
        L_1EB1104:
        return;
        L_1EB1110:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EB1114 Offset: 0x1EB1114
    internal void <ExportVariant>b__32_0(bool success)
    {
        if ((*(0x3B0A764) & 1) != 0) {
            x1 = success;
            x19 = success;
            goto L_1EB1140;
        }
        IL2CPP_RUNTIME_CLASS_INIT("Saved game was exported successfully." /* string literal */);
        *(0x3B0A764) = 1;
        L_1EB1140:
        if ((success & 1) == 0) goto L_1EB11AC;
        if (*(0x3B067FC) != 0) goto L_1EB1164;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1EB1164:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_1EB11B8;
        }
        Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Saved game was exported successfully." /* string literal */, 1, 0, 3, 0, 0x202); // tail call
        return;
        L_1EB11AC:
        return;
        L_1EB11B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
