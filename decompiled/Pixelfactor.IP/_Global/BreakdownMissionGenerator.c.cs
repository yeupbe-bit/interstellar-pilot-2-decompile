// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1769
// ============================================================================
private sealed class BreakdownMissionGenerator.<>c
{
    // ---- Fields ----
    public static readonly BreakdownMissionGenerator.<>c <>9; // 0x0
    public static Func<SectorFinder.SectorResult, Sector> <>9__6_0; // 0x8
    public static Func<Unit, bool> <>9__8_0; // 0x10

    // ---- Methods ----

    // RVA: 0x2077BE4 Offset: 0x2077BE4
    private static void .cctor()
    {
        if ((*(0x3B0B735) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
            goto L_2077C14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
        *(0x3B0B735) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
        L_2077C14:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2077C50;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2077C50:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2077C54 Offset: 0x2077C54
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2077C5C Offset: 0x2077C5C
    internal Sector <GetBreakdownSectorAndPosition>b__6_0(SectorFinder.SectorResult e)
    {
        return e;
    }

    // RVA: 0x2077C64 Offset: 0x2077C64
    internal bool <GetBreakdownUnitClass>b__8_0(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2077C80;
        }
        if (MEM64(e + 0xE0) == 0) goto L_2077C80;
        return MEM8(MEM64(e + 0xE0) + 0xAB);
        L_2077C80:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
