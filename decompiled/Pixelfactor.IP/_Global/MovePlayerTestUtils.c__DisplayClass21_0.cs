// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 962
// ============================================================================
private sealed class MovePlayerTestUtils.<>c__DisplayClass21_0
{
    // ---- Fields ----
    public List<Unit> list; // 0x10
    public Func<Unit, bool> predicate; // 0x18

    // ---- Methods ----

    // RVA: 0x1ECCC04 Offset: 0x1ECCC04
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ECE130 Offset: 0x1ECE130
    internal void <GetRandomUnit>b__0(Unit unit)
    {
        if ((*(0x3B0A889) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            goto L_1ECE160;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
        *(0x3B0A889) = 1;
        L_1ECE160:
        if (this.list == 0) {
            x0 = this.list;
            goto L_1ECE1D8;
        }
        MEM32(this.list + 0x1C) = (MEM32(this.list + 0x1C) + 1);
        if (MEM64(this.list + 0x10) == 0) {
            x0 = this.list;
            goto L_1ECE1D8;
        }
        if (MEM64(this.list + 0x18) >= MEM32(MEM64(this.list + 0x10) + 0x18)) {
            x9 = methodof(System.Collections.Generic.List<Unit>.Add());
            goto L_1ECE1BC;
        }
        MEM32(this.list + 0x18) = (MEM64(this.list + 0x18) + 1);
        MEM64((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20) = unit;
        IL2CPP_WRITE_BARRIER(((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20), unit); // tail call
        return;
        L_1ECE1BC:
        System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20), unit); // tail call
        return;
        L_1ECE1D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECE1DC Offset: 0x1ECE1DC
    internal bool <GetRandomUnit>b__1(Unit unit)
    {
        if ((*(0x3B0A88A) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            x20 = this;
            goto L_1ECE218;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A88A) = 1;
        L_1ECE218:
        if (this.predicate == 0) goto L_1ECE2E0;
        t1 = INDIRECT_CALL(MEM64(this.predicate + 0x18))(MEM64(this.predicate + 0x40), unit, MEM64(this.predicate + 0x28), x3, x4, x5, x6, x7);
        if ((t1 & 1) == 0) goto L_1ECE2D0;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1ECE250;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1ECE250:
        if (*(0x3B067FB) != 0) goto L_1ECE270;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1ECE270:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1ECE284;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1ECE284:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1ECE2E0;
        }
        t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = t2;
            goto L_1ECE2B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = t2;
        L_1ECE2B8:
        return UnityEngine.Object.op_Inequality(unit, x20); // tail call
        L_1ECE2D0:
        return 0;
        L_1ECE2E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
