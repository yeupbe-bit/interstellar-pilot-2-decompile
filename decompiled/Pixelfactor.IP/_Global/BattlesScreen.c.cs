// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 869
// ============================================================================
private sealed class BattlesScreen.<>c
{
    // ---- Fields ----
    public static readonly BattlesScreen.<>c <>9; // 0x0
    public static Func<SkirmishTeamParamsItem, UnitClass> <>9__9_0; // 0x8
    public static Func<IGrouping<UnitClass, SkirmishTeamParamsItem>, float> <>9__9_1; // 0x10

    // ---- Methods ----

    // RVA: 0x1EABFEC Offset: 0x1EABFEC
    private static void .cctor()
    {
        il2cpp_helper_0x1EC87E4(x0); // tail call
        return;
    }

    // RVA: 0x1EAC05C Offset: 0x1EAC05C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EAC064 Offset: 0x1EAC064
    internal UnitClass <PopulateShips>b__9_0(SkirmishTeamParamsItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EAC078;
        }
        return MEM64(e + 0x10);
        L_1EAC078:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EAC07C Offset: 0x1EAC07C
    internal float <PopulateShips>b__9_1(IGrouping<UnitClass, SkirmishTeamParamsItem> e)
    {
        if ((*(0x3B0A737) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1EAC0A8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Linq.IGrouping<UnitClass, SkirmishTeamParamsItem>));
        *(0x3B0A737) = 1;
        L_1EAC0A8:
        if (e == 0) goto L_1EAC120;
        if (MEM16(MEM64(e) + 0x12A) == 0) {
            x1 = typeof(System.Linq.IGrouping<UnitClass, SkirmishTeamParamsItem>);
            goto L_1EAC0E4;
        }
        x1 = typeof(System.Linq.IGrouping<UnitClass, SkirmishTeamParamsItem>);
        x10 = (MEM64(MEM64(e) + 0xB0) + 8);
        x8 = MEM64(e);
        x9 = MEM16(MEM64(e) + 0x12A);
        L_1EAC0CC:
        if (MEM64(x10 - 0x8) == x1) goto L_1EAC0F4;
        if (MEM64(x10 - 0x8) != x1) {
            x10 = (x10 + 0x10);
            x9 = (x9 - 1);
            goto L_1EAC0CC;
        }
        L_1EAC0E4:
        il2cpp_helper_0xB00148(e);
        goto L_1EAC100;
        L_1EAC0F4:
        x0 = ((x8 + MEM64(x10)) + 0x138);
        L_1EAC100:
        t1 = INDIRECT_CALL(MEM64(x0))(e, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
        if (t1 == 0) {
            x0 = t1;
            goto L_1EAC120;
        }
        return t1;
        L_1EAC120:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
