// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 210
// ============================================================================
private sealed class ScenarioItemListUI.<>c
{
    // ---- Fields ----
    public static readonly ScenarioItemListUI.<>c <>9; // 0x0
    public static Func<ScenarioInfo, bool> <>9__3_1; // 0x8
    public static Func<ScenarioInfo, bool> <>9__3_2; // 0x10
    public static Func<ScenarioInfo, int> <>9__3_3; // 0x18
    public static Func<ScenarioInfo, int> <>9__3_4; // 0x20
    public static Func<ScenarioInfo, int> <>9__3_5; // 0x28

    // ---- Methods ----

    // RVA: 0x1F9B36C Offset: 0x1F9B36C
    private static void .cctor()
    {
        if ((*(0x3B0B0A5) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c));
            goto L_1F9B39C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c));
        *(0x3B0B0A5) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c));
        L_1F9B39C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F9B3D8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F9B3D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F9B3DC Offset: 0x1F9B3DC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F9B3E4 Offset: 0x1F9B3E4
    internal bool <OnRefreshing>b__3_1(ScenarioInfo e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F9B3F8;
        }
        return MEM8(e + 0x18);
        L_1F9B3F8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F9B3FC Offset: 0x1F9B3FC
    internal bool <OnRefreshing>b__3_2(ScenarioInfo e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F9B418;
        }
        return (MEM8(e + 0x40) == 0 ? 1 : 0);
        L_1F9B418:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F9B41C Offset: 0x1F9B41C
    internal int <OnRefreshing>b__3_3(ScenarioInfo e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F9B430;
        }
        return MEM32(e + 0x24);
        L_1F9B430:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F9B434 Offset: 0x1F9B434
    internal int <OnRefreshing>b__3_4(ScenarioInfo e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F9B448;
        }
        return MEM32(e + 0x20);
        L_1F9B448:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F9B44C Offset: 0x1F9B44C
    internal int <OnRefreshing>b__3_5(ScenarioInfo e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F9B460;
        }
        return MEM32(e + 0x1C);
        L_1F9B460:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
