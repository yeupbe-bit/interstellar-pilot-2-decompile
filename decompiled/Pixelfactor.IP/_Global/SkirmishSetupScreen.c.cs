// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 497
// ============================================================================
private sealed class SkirmishSetupScreen.<>c
{
    // ---- Fields ----
    public static readonly SkirmishSetupScreen.<>c <>9; // 0x0
    public static Func<SkirmishTeamParamsItem, bool> <>9__30_0; // 0x8
    public static Func<SkirmishTeamParamsItem, SkirmishShipItem> <>9__30_1; // 0x10
    public static Func<SkirmishTeam, bool> <>9__40_0; // 0x18
    public static Func<SkirmishTeam, int> <>9__40_1; // 0x20
    public static Func<SkirmishTeam, int> <>9__41_0; // 0x28
    public static Func<SkirmishShipItem, SkirmishShipItem> <>9__70_0; // 0x30
    public static Func<SkirmishTeam, bool> <>9__80_0; // 0x38
    public static Func<SkirmishTeam, bool> <>9__81_0; // 0x40
    public static Func<SkirmishShipItem, float> <>9__81_2; // 0x48
    public static Func<SkirmishTeam, float> <>9__81_1; // 0x50
    public static Func<SkirmishTeamParamsItem, float> <>9__82_0; // 0x58
    public static Func<SkirmishTeamParamsItem, float> <>9__82_1; // 0x60
    public static Func<SkirmishTeamParamsItem, SkirmishShipItem> <>9__82_2; // 0x68

    // ---- Methods ----

    // RVA: 0x21B687C Offset: 0x21B687C
    private static void .cctor()
    {
        if ((*(0x3B0C33E) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            goto L_21B68AC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
        *(0x3B0C33E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
        L_21B68AC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21B68E8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21B68E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B68EC Offset: 0x21B68EC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21B68F4 Offset: 0x21B68F4
    internal bool <GetTeamFromSkirmishParams>b__30_0(SkirmishTeamParamsItem e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x21B6900 Offset: 0x21B6900
    internal SkirmishShipItem <GetTeamFromSkirmishParams>b__30_1(SkirmishTeamParamsItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B6918;
        }
        return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.FromUnitClass(MEM64(e + 0x10), 0); // tail call
        L_21B6918:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B691C Offset: 0x21B691C
    internal bool <CountFriendlyShips>b__40_0(SkirmishTeam e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B6938;
        }
        return (MEM32(e + 0x20) == 0 ? 1 : 0);
        L_21B6938:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B693C Offset: 0x21B693C
    internal int <CountFriendlyShips>b__40_1(SkirmishTeam e)
    {
        if ((*(0x3B0C33F) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21B6968;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
        *(0x3B0C33F) = 1;
        L_21B6968:
        if (e == 0) goto L_21B6984;
        if (MEM64(e + 0x10) == 0) goto L_21B6984;
        return MEM32(MEM64(e + 0x10) + 0x18);
        L_21B6984:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6988 Offset: 0x21B6988
    internal int <CountHostileShips>b__41_0(SkirmishTeam e)
    {
        if ((*(0x3B0C340) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21B69B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
        *(0x3B0C340) = 1;
        L_21B69B4:
        if (e == 0) goto L_21B69D0;
        if (MEM64(e + 0x10) == 0) goto L_21B69D0;
        return MEM32(MEM64(e + 0x10) + 0x18);
        L_21B69D0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B69D4 Offset: 0x21B69D4
    internal SkirmishShipItem <RefreshSelectedTeamShipItems>b__70_0(SkirmishShipItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B69E0;
        }
        return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.Clone(e); // tail call
        L_21B69E0:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6A68 Offset: 0x21B6A68
    internal bool <get_NumTeamsWithShips>b__80_0(SkirmishTeam e)
    {
        if ((*(0x3B0C341) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21B6A94;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<SkirmishShipItem>()));
        *(0x3B0C341) = 1;
        L_21B6A94:
        if (e == 0) goto L_21B6AB4;
        return System.Linq.Enumerable.Any<object>(MEM64(e + 0x10)); // tail call
        L_21B6AB4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6AB8 Offset: 0x21B6AB8
    internal bool <RandomizeSelectedTeamButtonClick>b__81_0(SkirmishTeam e)
    {
        if ((*(0x3B0C342) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21B6AE4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<SkirmishShipItem>()));
        *(0x3B0C342) = 1;
        L_21B6AE4:
        if (e == 0) goto L_21B6B04;
        return System.Linq.Enumerable.Any<object>(MEM64(e + 0x10)); // tail call
        L_21B6B04:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6B08 Offset: 0x21B6B08
    internal float <RandomizeSelectedTeamButtonClick>b__81_1(SkirmishTeam e)
    {
        if ((*(0x3B0C343) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21B6B5C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Sum<SkirmishShipItem>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishShipItem, float>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeSelectedTeamButtonClick>b__81_2()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
        *(0x3B0C343) = 1;
        L_21B6B5C:
        if (e == 0) goto L_21B6C0C;
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x19 = MEM64(e + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            goto L_21B6B80;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
        x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
        x19 = MEM64(e + 0x10);
        x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
        L_21B6B80:
        if (MEM64(MEM64(x0 + 0xB8) + 0x48) != 0) {
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x48);
            goto L_21B6BE8;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x20 = &slot(typeof(System.Func<SkirmishShipItem, float>));
            goto L_21B6BA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x22);
        x20 = &slot(typeof(System.Func<SkirmishShipItem, float>));
        L_21B6BA4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21B6C0C;
        System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeSelectedTeamButtonClick>b__81_2()));
        MEM64(MEM64(MEM64(x22) + 0xB8) + 0x48) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x48), x0);
        x20 = x0;
        L_21B6BE8:
        return System.Linq.Enumerable.Sum<object>(x19, x20); // tail call
        L_21B6C0C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6C10 Offset: 0x21B6C10
    internal float <RandomizeSelectedTeamButtonClick>b__81_2(SkirmishShipItem ships)
    {
        if (ships == 0) {
            x0 = this;
            x1 = ships;
            goto L_21B6C1C;
        }
        return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.GetCombatRating(ships); // tail call
        L_21B6C1C:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6C58 Offset: 0x21B6C58
    internal float <RandomizeTeam>b__82_0(SkirmishTeamParamsItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B6C68;
        }
        return Pixelfactor.IP.Engine.SkirmishTeamParamsItem.GetCombatRating(e); // tail call
        L_21B6C68:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6C70 Offset: 0x21B6C70
    internal float <RandomizeTeam>b__82_1(SkirmishTeamParamsItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B6C80;
        }
        return Pixelfactor.IP.Engine.SkirmishTeamParamsItem.GetCombatRating(e); // tail call
        L_21B6C80:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B6C88 Offset: 0x21B6C88
    internal SkirmishShipItem <RandomizeTeam>b__82_2(SkirmishTeamParamsItem e)
    {
    }
}
