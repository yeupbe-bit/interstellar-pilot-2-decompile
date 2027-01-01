// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 792
// ============================================================================
private sealed class CreateUnitVariantScreen.<>c
{
    // ---- Fields ----
    public static readonly CreateUnitVariantScreen.<>c <>9; // 0x0
    public static Func<CargoBayItem, bool> <>9__56_0; // 0x8
    public static Func<CargoBayItem, int> <>9__56_1; // 0x10
    public static Func<CargoBayItem, string> <>9__56_2; // 0x18
    public static Func<ComponentClass, int> <>9__57_0; // 0x20
    public static Func<ComponentClass, int> <>9__57_1; // 0x28
    public static Func<ComponentClass, string> <>9__57_2; // 0x30

    // ---- Methods ----

    // RVA: 0x1E92EF4 Offset: 0x1E92EF4
    private static void .cctor()
    {
        if ((*(0x3B0A601) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
            goto L_1E92F24;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
        *(0x3B0A601) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
        L_1E92F24:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E92F60;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E92F60:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E92F64 Offset: 0x1E92F64
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E92F6C Offset: 0x1E92F6C
    internal bool <GetCargoText>b__56_0(CargoBayItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E92F88;
        }
        return (MEM32(e + 0x18) > 0 ? 1 : 0);
        L_1E92F88:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E92F8C Offset: 0x1E92F8C
    internal int <GetCargoText>b__56_1(CargoBayItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E92FA0;
        }
        return MEM32(e + 0x18);
        L_1E92FA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E92FA4 Offset: 0x1E92FA4
    internal string <GetCargoText>b__56_2(CargoBayItem e)
    {
        if ((*(0x3B0A602) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E92FDC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT("{0} x {1:N0}" /* string literal */);
        *(0x3B0A602) = 1;
        L_1E92FDC:
        if (e == 0) goto L_1E93034;
        if (MEM64(e + 0x10) == 0) goto L_1E93034;
        il2cpp_helper_0x1EAAFF0(typeof(int)); // tail call
        return x0;
        L_1E93034:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E93038 Offset: 0x1E93038
    internal int <GetBaysText>b__57_0(ComponentClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E93054;
        }
        if (MEM64(e + 0x38) == 0) goto L_1E93054;
        return MEM32(MEM64(e + 0x38) + 0x34);
        L_1E93054:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E93058 Offset: 0x1E93058
    internal int <GetBaysText>b__57_1(ComponentClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9306C;
        }
        return MEM32(e + 0x34);
        L_1E9306C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E93070 Offset: 0x1E93070
    internal string <GetBaysText>b__57_2(ComponentClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E9308C;
        }
        goto MEM64(MEM64(e) + 0x178); // indirect jump / switch
        L_1E9308C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
