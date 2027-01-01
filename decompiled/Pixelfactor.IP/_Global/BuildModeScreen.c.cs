// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 861
// ============================================================================
private sealed class BuildModeScreen.<>c
{
    // ---- Fields ----
    public static readonly BuildModeScreen.<>c <>9; // 0x0
    public static Func<BuildModeItemWrapper, bool> <>9__10_0; // 0x8
    public static Func<BuildModeItemWrapper, UnitClass> <>9__10_1; // 0x10
    public static Func<UnitClass, bool> <>9__15_0; // 0x18
    public static Func<UnitClass, BuildModeItemWrapper> <>9__15_1; // 0x20
    public static Func<CustomUnitVariant, BuildModeItemWrapper> <>9__15_2; // 0x28
    public static Func<BuildModeItemWrapper, int> <>9__15_3; // 0x30
    public static Func<BuildModeItemWrapper, int> <>9__15_4; // 0x38

    // ---- Methods ----

    // RVA: 0x1EA7C80 Offset: 0x1EA7C80
    private static void .cctor()
    {
        if ((*(0x3B0A710) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
            goto L_1EA7CB0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
        *(0x3B0A710) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
        L_1EA7CB0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EA7CEC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EA7CEC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA7CF0 Offset: 0x1EA7CF0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EA7CF8 Offset: 0x1EA7CF8
    internal bool <CreateNewVariant>b__10_0(BuildModeItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EA7D1C;
        }
        if (MEM64(e + 0x18) == 0) goto L_1EA7D1C;
        return (MEM32(MEM64(e + 0x18) + 0xE0) == 2 ? 1 : 0);
        L_1EA7D1C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA7D20 Offset: 0x1EA7D20
    internal UnitClass <CreateNewVariant>b__10_1(BuildModeItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EA7D34;
        }
        return MEM64(e + 0x18);
        L_1EA7D34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA7D38 Offset: 0x1EA7D38
    internal bool <GetBuildableItems>b__15_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EA7D84;
        }
        if (MEM8(e + 0xA8) == 0) goto L_1EA7D78;
        if (MEM32(e + 0xE0) == 2) goto L_1EA7D68;
        if (MEM32(e + 0xE0) != 1) goto L_1EA7D78;
        if (MEM32(e + 0xA0) != 1) goto L_1EA7D78;
        L_1EA7D68:
        x0 = (MEM8(e + 0xAA) != 0 ? 1 : 0);
        goto L_1EA7D7C;
        L_1EA7D78:
        x0 = 0;
        L_1EA7D7C:
        return x0;
        L_1EA7D84:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA7D88 Offset: 0x1EA7D88
    internal BuildModeItemWrapper <GetBuildableItems>b__15_1(UnitClass e)
    {
        return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.FromUnitClass(e); // tail call
    }

    // RVA: 0x1EA7D90 Offset: 0x1EA7D90
    internal BuildModeItemWrapper <GetBuildableItems>b__15_2(CustomUnitVariant e)
    {
        return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.FromCustomVariant(e); // tail call
    }

    // RVA: 0x1EA7D98 Offset: 0x1EA7D98
    internal int <GetBuildableItems>b__15_3(BuildModeItemWrapper e)
    {
        if ((*(0x3B0A711) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1EA7DC4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A711) = 1;
        L_1EA7DC4:
        if (e == 0) goto L_1EA7E28;
        if (MEM64(e + 0x18) == 0) goto L_1EA7E28;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(MEM64(e + 0x18) + 0xD8);
            goto L_1EA7DEC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(MEM64(e + 0x18) + 0xD8);
        L_1EA7DEC:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_1EA7E18;
        if (MEM64(e + 0x18) == 0) {
            x0 = t1;
            goto L_1EA7E28;
        }
        if (MEM64(MEM64(e + 0x18) + 0xD8) == 0) {
            x0 = t1;
            goto L_1EA7E28;
        }
        x0 = MEM32(MEM64(MEM64(e + 0x18) + 0xD8) + 0x38);
        goto L_1EA7E1C;
        L_1EA7E18:
        x0 = 0;
        L_1EA7E1C:
        return x0;
        L_1EA7E28:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA7E2C Offset: 0x1EA7E2C
    internal int <GetBuildableItems>b__15_4(BuildModeItemWrapper e)
    {
        if ((*(0x3B0A712) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1EA7E60;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0A712) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1EA7E60:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA7E70;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1EA7E70:
        if (*(0x3B067FB) != 0) goto L_1EA7E90;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1EA7E90:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1EA7EA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1EA7EA4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1EA7ED4;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (e == 0) {
            x0 = t1;
            goto L_1EA7ED4;
        }
        return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(0, t1, MEM64(e + 0x18), MEM64(e + 0x10)); // tail call
        L_1EA7ED4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
