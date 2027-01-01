// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 510
// ============================================================================
private sealed class SkirmishTeamSetupScreen.<>c
{
    // ---- Fields ----
    public static readonly SkirmishTeamSetupScreen.<>c <>9; // 0x0
    public static Func<SkirmishTeamParamsItem, int> <>9__21_0; // 0x8
    public static Func<SkirmishTeamParamsItem, int> <>9__21_1; // 0x10
    public static Func<SkirmishTeamParamsItem, SkirmishShipItem> <>9__21_2; // 0x18
    public static Func<SkirmishShipItem, SkirmishShipItem> <>9__28_0; // 0x20

    // ---- Methods ----

    // RVA: 0x21B86D8 Offset: 0x21B86D8
    private static void .cctor()
    {
        if ((*(0x3B0C361) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
            goto L_21B8708;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
        *(0x3B0C361) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
        L_21B8708:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21B8744;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21B8744:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B8748 Offset: 0x21B8748
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21B8750 Offset: 0x21B8750
    internal int <LoadAvailableShipData>b__21_0(SkirmishTeamParamsItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B8774;
        }
        if (MEM64(e + 0x10) == 0) goto L_21B8774;
        if (MEM64(MEM64(e + 0x10) + 0xD8) == 0) goto L_21B8774;
        return MEM32(MEM64(MEM64(e + 0x10) + 0xD8) + 0x38);
        L_21B8774:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B8778 Offset: 0x21B8778
    internal int <LoadAvailableShipData>b__21_1(SkirmishTeamParamsItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B8788;
        }
        return Pixelfactor.IP.Engine.SkirmishTeamParamsItem.get_SaleCost(e); // tail call
        L_21B8788:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B8790 Offset: 0x21B8790
    internal SkirmishShipItem <LoadAvailableShipData>b__21_2(SkirmishTeamParamsItem e)
    {
        return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.FromSkirmishTeamParamsItem(e, 0); // tail call
    }

    // RVA: 0x21B879C Offset: 0x21B879C
    internal SkirmishShipItem <set_SkirmishSetupUI>b__28_0(SkirmishShipItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B87A8;
        }
        return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.Clone(e); // tail call
        L_21B87A8:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
