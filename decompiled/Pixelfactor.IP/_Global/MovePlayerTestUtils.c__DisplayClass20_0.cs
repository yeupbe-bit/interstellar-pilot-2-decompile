// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 961
// ============================================================================
private sealed class MovePlayerTestUtils.<>c__DisplayClass20_0
{
    // ---- Fields ----
    public List<Unit> list; // 0x10
    public UnitType unitType; // 0x18

    // ---- Methods ----

    // RVA: 0x1ECCBFC Offset: 0x1ECCBFC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ECDF50 Offset: 0x1ECDF50
    internal void <GetRandomUnitOfType>b__0(Unit unit)
    {
        if ((*(0x3B0A887) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            goto L_1ECDF80;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
        *(0x3B0A887) = 1;
        L_1ECDF80:
        if (this.list == 0) {
            x0 = this.list;
            goto L_1ECDFF8;
        }
        MEM32(this.list + 0x1C) = (MEM32(this.list + 0x1C) + 1);
        if (MEM64(this.list + 0x10) == 0) {
            x0 = this.list;
            goto L_1ECDFF8;
        }
        if (MEM64(this.list + 0x18) >= MEM32(MEM64(this.list + 0x10) + 0x18)) {
            x9 = methodof(System.Collections.Generic.List<Unit>.Add());
            goto L_1ECDFDC;
        }
        MEM32(this.list + 0x18) = (MEM64(this.list + 0x18) + 1);
        MEM64((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20) = unit;
        IL2CPP_WRITE_BARRIER(((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20), unit); // tail call
        return;
        L_1ECDFDC:
        System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20), unit); // tail call
        return;
        L_1ECDFF8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECDFFC Offset: 0x1ECDFFC
    internal bool <GetRandomUnitOfType>b__1(Unit unit)
    {
        if ((*(0x3B0A888) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1ECE044;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A888) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1ECE044:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1ECE054;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1ECE054:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1ECE118;
        if (unit == 0) {
            x0 = t1;
            goto L_1ECE12C;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != this.unitType) goto L_1ECE118;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1ECE09C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1ECE09C:
        if (*(0x3B067FB) != 0) goto L_1ECE0BC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1ECE0BC:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1ECE0D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1ECE0D0:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1ECE12C;
        }
        t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = t3;
            goto L_1ECE0FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = t3;
        L_1ECE0FC:
        return UnityEngine.Object.op_Inequality(unit, x20); // tail call
        L_1ECE118:
        return 0;
        L_1ECE12C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
