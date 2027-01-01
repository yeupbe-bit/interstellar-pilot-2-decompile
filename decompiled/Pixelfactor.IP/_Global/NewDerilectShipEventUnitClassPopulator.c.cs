// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1012
// ============================================================================
private sealed class NewDerilectShipEventUnitClassPopulator.<>c
{
    // ---- Fields ----
    public static readonly NewDerilectShipEventUnitClassPopulator.<>c <>9; // 0x0
    public static Func<UnitClass, bool> <>9__4_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F011BC Offset: 0x1F011BC
    private static void .cctor()
    {
        if ((*(0x3B0AA8A) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c));
            goto L_1F011EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c));
        *(0x3B0AA8A) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c));
        L_1F011EC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F01228;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F01228:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F0122C Offset: 0x1F0122C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F01234 Offset: 0x1F01234
    internal bool <GetUnitClasses>b__4_0(UnitClass e)
    {
        if ((*(0x3B0AA8B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1F01260;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AA8B) = 1;
        L_1F01260:
        if (e == 0) goto L_1F012D8;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(e + 0x58);
            goto L_1F01280;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(e + 0x58);
        L_1F01280:
        t1 = UnityEngine.Object.op_Equality(x20, 0);
        if ((t1 & 1) == 0) goto L_1F012A8;
        if (MEM32(e + 0xE0) != 1) goto L_1F012A8;
        if (MEM32(e + 0xA0) == 0) goto L_1F012B8;
        L_1F012A8:
        x0 = 0;
        L_1F012AC:
        return x0;
        L_1F012B8:
        if (MEM8(e + 0xA8) == 0) goto L_1F012A8;
        t2 = Pixelfactor.IP.Engine.UnitClass.get_Purposes(e);
        x0 = (t2 != 0 ? 1 : 0);
        goto L_1F012AC;
        L_1F012D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
