// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1773
// ============================================================================
private sealed class DeliverShipMissionGenerator.<>c
{
    // ---- Fields ----
    public static readonly DeliverShipMissionGenerator.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__4_0; // 0x8

    // ---- Methods ----

    // RVA: 0x2078E08 Offset: 0x2078E08
    private static void .cctor()
    {
        if ((*(0x3B0B741) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c));
            goto L_2078E38;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c));
        *(0x3B0B741) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c));
        L_2078E38:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2078E74;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2078E74:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2078E78 Offset: 0x2078E78
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2078E80 Offset: 0x2078E80
    internal bool <GetDestination>b__4_0(Unit e)
    {
        if ((*(0x3B0B742) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_2078EB4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B742) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_2078EB4:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2078EC4;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2078EC4:
        t1 = UnityEngine.Object.op_Inequality(e, 0);
        if ((t1 & 1) == 0) goto L_2078EF8;
        if (e == 0) {
            x0 = t1;
            goto L_2078F08;
        }
        if (MEM8(e + 0x30) == 0) goto L_2078EF8;
        return Pixelfactor.IP.Engine.Unit.get_IsDockable(e); // tail call
        L_2078EF8:
        return 0;
        L_2078F08:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
