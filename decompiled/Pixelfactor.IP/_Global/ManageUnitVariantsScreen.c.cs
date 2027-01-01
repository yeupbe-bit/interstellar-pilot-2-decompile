// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 797
// ============================================================================
private sealed class ManageUnitVariantsScreen.<>c
{
    // ---- Fields ----
    public static readonly ManageUnitVariantsScreen.<>c <>9; // 0x0
    public static Func<ManageUnitVariantItemWrapper, int> <>9__14_0; // 0x8
    public static Func<ManageUnitVariantItemWrapper, int> <>9__14_1; // 0x10
    public static Func<ManageUnitVariantItemWrapper, CustomUnitVariant> <>9__16_0; // 0x18
    public static Func<ManageUnitVariantItemWrapper, CustomUnitVariant> <>9__18_0; // 0x20
    public static Action<bool> <>9__20_2; // 0x28
    public static Action<bool> <>9__21_0; // 0x30
    public static Func<ManageUnitVariantItemWrapper, string> <>9__31_1; // 0x38

    // ---- Methods ----

    // RVA: 0x1E95410 Offset: 0x1E95410
    private static void .cctor()
    {
        if ((*(0x3B0A61A) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            goto L_1E95440;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
        *(0x3B0A61A) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
        L_1E95440:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E9547C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E9547C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E95480 Offset: 0x1E95480
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E95488 Offset: 0x1E95488
    internal int <refresh>b__14_0(ManageUnitVariantItemWrapper e)
    {
        if ((*(0x3B0A61B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E954B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A61B) = 1;
        L_1E954B4:
        if (e == 0) goto L_1E95528;
        if (MEM64(e + 0x10) == 0) goto L_1E95528;
        if (MEM64(MEM64(e + 0x10) + 0x20) == 0) goto L_1E95528;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(MEM64(MEM64(e + 0x10) + 0x20) + 0xD8);
            goto L_1E954E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(MEM64(MEM64(e + 0x10) + 0x20) + 0xD8);
        L_1E954E4:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_1E95518;
        if (MEM64(e + 0x10) == 0) {
            x0 = t1;
            goto L_1E95528;
        }
        if (MEM64(MEM64(e + 0x10) + 0x20) == 0) {
            x0 = t1;
            goto L_1E95528;
        }
        if (MEM64(MEM64(MEM64(e + 0x10) + 0x20) + 0xD8) == 0) {
            x0 = t1;
            goto L_1E95528;
        }
        x0 = MEM32(MEM64(MEM64(MEM64(e + 0x10) + 0x20) + 0xD8) + 0x38);
        goto L_1E9551C;
        L_1E95518:
        x0 = 0;
        L_1E9551C:
        return x0;
        L_1E95528:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E9552C Offset: 0x1E9552C
    internal int <refresh>b__14_1(ManageUnitVariantItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E95544;
        }
        return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(MEM64(e + 0x10)); // tail call
        L_1E95544:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E95548 Offset: 0x1E95548
    internal CustomUnitVariant <ImportMultipleVariantsFromPaths>b__16_0(ManageUnitVariantItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9555C;
        }
        return MEM64(e + 0x10);
        L_1E9555C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E95560 Offset: 0x1E95560
    internal CustomUnitVariant <ImportVariantFromFilePath>b__18_0(ManageUnitVariantItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E95574;
        }
        return MEM64(e + 0x10);
        L_1E95574:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E95578 Offset: 0x1E95578
    internal void <ExportMultipleVariants>b__20_2(bool success)
    {
        if ((*(0x3B0A61C) & 1) != 0) {
            x1 = success;
            x19 = success;
            goto L_1E955A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT("Variants were exported successfully." /* string literal */);
        *(0x3B0A61C) = 1;
        L_1E955A4:
        if ((success & 1) == 0) goto L_1E95610;
        if (*(0x3B067FC) != 0) goto L_1E955C8;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1E955C8:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_1E9561C;
        }
        Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Variants were exported successfully." /* string literal */, 1, 0, 3, 0, 0x202); // tail call
        return;
        L_1E95610:
        return;
        L_1E9561C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E95620 Offset: 0x1E95620
    internal void <ExportVariant>b__21_0(bool success)
    {
        if ((*(0x3B0A61D) & 1) != 0) {
            x1 = success;
            x19 = success;
            goto L_1E9564C;
        }
        IL2CPP_RUNTIME_CLASS_INIT("Variant was exported successfully." /* string literal */);
        *(0x3B0A61D) = 1;
        L_1E9564C:
        if ((success & 1) == 0) goto L_1E956B8;
        if (*(0x3B067FC) != 0) goto L_1E95670;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1E95670:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_1E956C4;
        }
        Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Variant was exported successfully." /* string literal */, 1, 0, 3, 0, 0x202); // tail call
        return;
        L_1E956B8:
        return;
        L_1E956C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E956C8 Offset: 0x1E956C8
    internal string <DeleteButtonClick>b__31_1(ManageUnitVariantItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E956DC;
        }
        return MEM64(e + 0x18);
        L_1E956DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
