// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1362
// ============================================================================
private sealed class World.<>c
{
    // ---- Fields ----
    public static readonly World.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__13_1; // 0x8

    // ---- Methods ----

    // RVA: 0x1FC3078 Offset: 0x1FC3078
    private static void .cctor()
    {
        if ((*(0x3B0B249) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.World.<>c));
            goto L_1FC30A8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.World.<>c));
        *(0x3B0B249) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.World.<>c));
        L_1FC30A8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FC30E4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FC30E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FC30E8 Offset: 0x1FC30E8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FC30F0 Offset: 0x1FC30F0
    internal bool <OnNewGame>b__13_1(Unit unit)
    {
        if ((*(0x3B0B24A) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_1FC3124;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B24A) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_1FC3124:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FC3134;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1FC3134:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1FC31A0;
        if (unit == 0) {
            x0 = t1;
            goto L_1FC31C8;
        }
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = MEM64(unit + 0xA8);
            goto L_1FC3160;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = MEM64(unit + 0xA8);
        L_1FC3160:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_1FC31A0;
        t3 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
        if ((t3 & 1) == 0) goto L_1FC31A0;
        t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t4 != 2) goto L_1FC31B0;
        x0 = 1;
        goto L_1FC31A4;
        L_1FC31A0:
        x0 = 0;
        L_1FC31A4:
        return x0;
        L_1FC31B0:
        t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        x0 = (t5 == 0x10 ? 1 : 0);
        goto L_1FC31A4;
        L_1FC31C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
