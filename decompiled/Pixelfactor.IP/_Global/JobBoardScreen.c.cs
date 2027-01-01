// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 158
// ============================================================================
private sealed class JobBoardScreen.<>c
{
    // ---- Fields ----
    public static readonly JobBoardScreen.<>c <>9; // 0x0
    public static Func<Mission, bool> <>9__13_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F867AC Offset: 0x1F867AC
    private static void .cctor()
    {
        if ((*(0x3B0AFD5) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c));
            goto L_1F867DC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c));
        *(0x3B0AFD5) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c));
        L_1F867DC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F86818;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F86818:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F8681C Offset: 0x1F8681C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F86824 Offset: 0x1F86824
    internal bool <OnAcceptMissionButton_Activated>b__13_0(Mission e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F86850;
        }
        if (MEM8(e + 0x54) == 0) goto L_1F86840;
        return 0;
        L_1F86840:
        return Pixelfactor.IP.Engine.Mission.get_DynamicMission(e); // tail call
        L_1F86850:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
