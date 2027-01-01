// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 991
// ============================================================================
private sealed class SkirmishWorld.<>c
{
    // ---- Fields ----
    public static readonly SkirmishWorld.<>c <>9; // 0x0
    public static Func<SkirmishTeamParamsItem, bool> <>9__20_1; // 0x8
    public static Func<SkirmishTeamParams, bool> <>9__20_0; // 0x10
    public static Func<SkirmishTeamParamsItem, bool> <>9__27_1; // 0x18
    public static Func<SkirmishTeamParams, bool> <>9__27_0; // 0x20
    public static Func<SkirmishTeamParamsItem, bool> <>9__27_3; // 0x28
    public static Func<SkirmishTeamParamsItem, bool> <>9__27_4; // 0x30
    public static Func<SkirmishTeamParamsItem, bool> <>9__27_2; // 0x38

    // ---- Methods ----

    // RVA: 0x1ED891C Offset: 0x1ED891C
    private static void .cctor()
    {
        if ((*(0x3B0A8D2) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            goto L_1ED894C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        *(0x3B0A8D2) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        L_1ED894C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED8988;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1ED8988:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED898C Offset: 0x1ED898C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED8994 Offset: 0x1ED8994
    internal bool <IsScenarioDataValid>b__20_0(SkirmishTeamParams team)
    {
        if ((*(0x3B0A8D3) & 1) != 0) {
            x0 = this;
            x1 = team;
            x19 = team;
            goto L_1ED89E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SkirmishTeamParamsItem>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<IsScenarioDataValid>b__20_1()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        *(0x3B0A8D3) = 1;
        L_1ED89E8:
        if (team == 0) goto L_1ED8AA4;
        if (MEM32(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xE0) != 0) {
            x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
            x19 = MEM64(team + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            goto L_1ED8A0C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
        x19 = MEM64(team + 0x10);
        x22 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        L_1ED8A0C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            goto L_1ED8A74;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x20 = &slot(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            goto L_1ED8A30;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x22);
        x20 = &slot(typeof(System.Func<SkirmishTeamParamsItem, bool>));
        L_1ED8A30:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED8AA4;
        System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<IsScenarioDataValid>b__20_1()));
        MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
        x20 = x0;
        L_1ED8A74:
        t1 = System.Linq.Enumerable.Count<object>(x19, x20);
        return (t1 > 0 ? 1 : 0);
        L_1ED8AA4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED8AA8 Offset: 0x1ED8AA8
    internal bool <IsScenarioDataValid>b__20_1(SkirmishTeamParamsItem shipItem)
    {
        if ((*(0x3B0A8D4) & 1) != 0) {
            x0 = this;
            x1 = shipItem;
            x19 = shipItem;
            goto L_1ED8AD4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A8D4) = 1;
        L_1ED8AD4:
        if (shipItem == 0) goto L_1ED8B0C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(shipItem + 0x10);
            goto L_1ED8AF4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(shipItem + 0x10);
        L_1ED8AF4:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_1ED8B0C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED8B10 Offset: 0x1ED8B10
    internal bool <CreateTeamsAndShips>b__27_0(SkirmishTeamParams e)
    {
        if ((*(0x3B0A8D5) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1ED8B64;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<SkirmishTeamParamsItem>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_1()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        *(0x3B0A8D5) = 1;
        L_1ED8B64:
        if (e == 0) goto L_1ED8C14;
        if (MEM32(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xE0) != 0) {
            x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
            x19 = MEM64(e + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            goto L_1ED8B88;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
        x19 = MEM64(e + 0x10);
        x22 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
        L_1ED8B88:
        if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x18);
            goto L_1ED8BF0;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x20 = &slot(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            goto L_1ED8BAC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x22);
        x20 = &slot(typeof(System.Func<SkirmishTeamParamsItem, bool>));
        L_1ED8BAC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED8C14;
        System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_1()));
        MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
        x20 = x0;
        L_1ED8BF0:
        return System.Linq.Enumerable.Any<object>(x19, x20); // tail call
        L_1ED8C14:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED8C18 Offset: 0x1ED8C18
    internal bool <CreateTeamsAndShips>b__27_1(SkirmishTeamParamsItem f)
    {
        return (f != 0 ? 1 : 0);
    }

    // RVA: 0x1ED8C24 Offset: 0x1ED8C24
    internal bool <CreateTeamsAndShips>b__27_3(SkirmishTeamParamsItem e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x1ED8C30 Offset: 0x1ED8C30
    internal bool <CreateTeamsAndShips>b__27_4(SkirmishTeamParamsItem e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x1ED8C3C Offset: 0x1ED8C3C
    internal bool <CreateTeamsAndShips>b__27_2(SkirmishTeamParamsItem e)
    {
        return (e != 0 ? 1 : 0);
    }
}
