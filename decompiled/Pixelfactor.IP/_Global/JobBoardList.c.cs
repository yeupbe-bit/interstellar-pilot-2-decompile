// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 155
// ============================================================================
private sealed class JobBoardList.<>c
{
    // ---- Fields ----
    public static readonly JobBoardList.<>c <>9; // 0x0
    public static Func<MissionSpec, bool> <>9__1_0; // 0x8
    public static Func<MissionSpec, int> <>9__1_1; // 0x10

    // ---- Methods ----

    // RVA: 0x1E7688C Offset: 0x1E7688C
    private static void .cctor()
    {
        if ((*(0x3B0A4C0) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.JobBoardList.<>c));
            goto L_1E768BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.JobBoardList.<>c));
        *(0x3B0A4C0) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.JobBoardList.<>c));
        L_1E768BC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E768F8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E768F8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E768FC Offset: 0x1E768FC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E76904 Offset: 0x1E76904
    internal bool <GetMissionSpecs>b__1_0(MissionSpec e)
    {
        if ((*(0x3B0A4C1) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1E76938;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A4C1) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1E76938:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E76948;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1E76948:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }

    // RVA: 0x1E76960 Offset: 0x1E76960
    internal int <GetMissionSpecs>b__1_1(MissionSpec e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E76974;
        }
        return MEM32(e + 0x40);
        L_1E76974:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
