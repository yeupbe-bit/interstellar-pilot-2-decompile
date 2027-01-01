// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 186
// ============================================================================
private sealed class MissionObjectivesGrid.<>c
{
    // ---- Fields ----
    public static readonly MissionObjectivesGrid.<>c <>9; // 0x0
    public static Func<MissionObjective, bool> <>9__5_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F90150 Offset: 0x1F90150
    private static void .cctor()
    {
        if ((*(0x3B0B037) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c));
            goto L_1F90180;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c));
        *(0x3B0B037) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c));
        L_1F90180:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F901BC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F901BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F901C0 Offset: 0x1F901C0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F901C8 Offset: 0x1F901C8
    internal bool <OnRefreshing>b__5_0(MissionObjective e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F901DC;
        }
        return MEM8(e + 0x5C);
        L_1F901DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
