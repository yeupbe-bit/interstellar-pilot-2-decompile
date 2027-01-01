// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1261
// ============================================================================
private sealed class DialogController.<>c
{
    // ---- Fields ----
    public static readonly DialogController.<>c <>9; // 0x0
    public static Func<ICommsStageOption, ICommsStageOptionGroup> <>9__41_1; // 0x8

    // ---- Methods ----

    // RVA: 0x1F7028C Offset: 0x1F7028C
    private static void .cctor()
    {
        if ((*(0x3B0AEEC) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.<>c));
            goto L_1F702BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DialogController.<>c));
        *(0x3B0AEEC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.<>c));
        L_1F702BC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F702F8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F702F8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F702FC Offset: 0x1F702FC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F70304 Offset: 0x1F70304
    internal ICommsStageOptionGroup <GetStageOptionsToDisplay>b__41_1(ICommsStageOption e)
    {
        if ((*(0x3B0AEED) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1F70330;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption));
        *(0x3B0AEED) = 1;
        L_1F70330:
        if (e == 0) goto L_1F703A0;
        if (MEM16(MEM64(e) + 0x12A) == 0) {
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
            goto L_1F7036C;
        }
        x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
        x10 = (MEM64(MEM64(e) + 0xB0) + 8);
        x8 = MEM64(e);
        x9 = MEM16(MEM64(e) + 0x12A);
        L_1F70354:
        if (MEM64(x10 - 0x8) == x1) goto L_1F7037C;
        if (MEM64(x10 - 0x8) != x1) {
            x10 = (x10 + 0x10);
            x9 = (x9 - 1);
            goto L_1F70354;
        }
        L_1F7036C:
        il2cpp_helper_0xB00148(e);
        goto L_1F7038C;
        L_1F7037C:
        x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
        L_1F7038C:
        goto MEM64(x0); // indirect jump / switch
        L_1F703A0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
