// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 387
// ============================================================================
private sealed class UniverseGameTypeScreen.<>c
{
    // ---- Fields ----
    public static readonly UniverseGameTypeScreen.<>c <>9; // 0x0
    public static Func<UniverseGameTypeOption, UniverseGameTypeInfo> <>9__13_1; // 0x8
    public static Func<UniverseGameTypeSpawnUnit, string> <>9__15_0; // 0x10

    // ---- Methods ----

    // RVA: 0x2184D5C Offset: 0x2184D5C
    private static void .cctor()
    {
        if ((*(0x3B0C17B) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
            goto L_2184D8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
        *(0x3B0C17B) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
        L_2184D8C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2184DC8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2184DC8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2184DCC Offset: 0x2184DCC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2184DD4 Offset: 0x2184DD4
    internal UniverseGameTypeInfo <get_ShownGameTypes>b__13_1(UniverseGameTypeOption e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2184DE8;
        }
        return MEM64(e + 0x18);
        L_2184DE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2184DEC Offset: 0x2184DEC
    internal string <GameTypeList_SelectedItemChanged>b__15_0(UniverseGameTypeSpawnUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2184E0C;
        }
        if (MEM64(e + 0x20) == 0) {
            x0 = MEM64(e + 0x20);
            goto L_2184E0C;
        }
        return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(e + 0x20), 0); // tail call
        L_2184E0C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
