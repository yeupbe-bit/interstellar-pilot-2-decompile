// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 216
// ============================================================================
private sealed class ScenarioUI.<>c
{
    // ---- Fields ----
    public static readonly ScenarioUI.<>c <>9; // 0x0
    public static Func<ScenarioInfo, bool> <>9__34_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F9D7B4 Offset: 0x1F9D7B4
    private static void .cctor()
    {
        if ((*(0x3B0B0C2) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c));
            goto L_1F9D7E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c));
        *(0x3B0B0C2) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c));
        L_1F9D7E4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F9D820;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F9D820:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F9D824 Offset: 0x1F9D824
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F9D82C Offset: 0x1F9D82C
    internal bool <SelectBestItem>b__34_0(ScenarioInfo e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F9D874;
        }
        if (MEM8(e + 0x18) != 0) goto L_1F9D864;
        t1 = Pixelfactor.IP.Engine.ScenarioInfo.GetIsUnlocked(e);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_1F9D864;
        }
        t2 = Pixelfactor.IP.Engine.ScenarioInfo.IsCompleted(e);
        x0 = t2;
        x8 = (t2 ^ 1);
        goto L_1F9D868;
        L_1F9D864:
        x8 = 0;
        L_1F9D868:
        return (x8 & 1);
        L_1F9D874:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
