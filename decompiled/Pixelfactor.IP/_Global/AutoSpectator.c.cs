// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2162
// ============================================================================
private sealed class AutoSpectator.<>c
{
    // ---- Fields ----
    public static readonly AutoSpectator.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__5_1; // 0x8

    // ---- Methods ----

    // RVA: 0x212A858 Offset: 0x212A858
    private static void .cctor()
    {
        if ((*(0x3B0BDF3) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c));
            goto L_212A888;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c));
        *(0x3B0BDF3) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c));
        L_212A888:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_212A8C4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_212A8C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x212A8C8 Offset: 0x212A8C8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x212A8D0 Offset: 0x212A8D0
    internal bool <FindSpecateTargetUnit>b__5_1(Unit e)
    {
        if ((*(0x3B0BDF4) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_212A90C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BDF4) = 1;
        L_212A90C:
        if (e == 0) goto L_212AA80;
        if (MEM8(e + 0x30) == 0) goto L_212AA2C;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_212A930;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_212A930:
        if (*(0x3B067FB) != 0) {
            x22 = 0x3b06000;
            goto L_212A950;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        x22 = 0x3b06000;
        L_212A950:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_212A964;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_212A964:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212AA80;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x23 = &slot(typeof(UnityEngine.Object));
            goto L_212A98C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
        x23 = &slot(typeof(UnityEngine.Object));
        L_212A98C:
        t1 = UnityEngine.Object.op_Equality(x20, 0);
        if ((t1 & 1) != 0) goto L_212AA18;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(e + 0x20);
            goto L_212A9B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(e + 0x20);
        L_212A9B4:
        if (MEM8(x22 + 0x7FB) != 0) goto L_212A9D0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x22 + 0x7FB) = 1;
        L_212A9D0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_212A9E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_212A9E4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212AA80;
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_212AA04;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
        L_212AA04:
        t2 = UnityEngine.Object.op_Equality(x20, x21);
        if ((t2 & 1) == 0) goto L_212AA2C;
        L_212AA18:
        t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        if (t3 == 1) {
            x0 = t3;
            goto L_212AA70;
        }
        L_212AA2C:
        t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        if (t4 == 2) goto L_212AA54;
        t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        if (t5 != 0x10) goto L_212AA5C;
        L_212AA54:
        x0 = 1;
        goto L_212AA70;
        L_212AA5C:
        t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        x0 = (t6 == 4 ? 1 : 0);
        L_212AA70:
        return x0;
        L_212AA80:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
