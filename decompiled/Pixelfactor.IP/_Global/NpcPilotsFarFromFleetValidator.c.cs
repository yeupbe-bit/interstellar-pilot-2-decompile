// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1601
// ============================================================================
private sealed class NpcPilotsFarFromFleetValidator.<>c
{
    // ---- Fields ----
    public static readonly NpcPilotsFarFromFleetValidator.<>c <>9; // 0x0
    public static Func<UnitComponentHolder, string> <>9__0_3; // 0x8

    // ---- Methods ----

    // RVA: 0x2021594 Offset: 0x2021594
    private static void .cctor()
    {
        if ((*(0x3B0B4DD) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c));
            goto L_20215C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c));
        *(0x3B0B4DD) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c));
        L_20215C4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2021600;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2021600:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2021604 Offset: 0x2021604
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x202160C Offset: 0x202160C
    internal string <Validate>b__0_3(UnitComponentHolder e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2021634;
        }
        if (MEM64(e + 0x188) == 0) goto L_2021634;
        if (MEM64(MEM64(e + 0x188) + 0xE0) == 0) {
            x0 = MEM64(MEM64(e + 0x188) + 0xE0);
            goto L_2021634;
        }
        return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(MEM64(e + 0x188) + 0xE0), 0); // tail call
        L_2021634:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
