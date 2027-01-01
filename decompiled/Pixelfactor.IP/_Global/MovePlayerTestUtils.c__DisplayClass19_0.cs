// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 960
// ============================================================================
private sealed class MovePlayerTestUtils.<>c__DisplayClass19_0
{
    // ---- Fields ----
    public List<Unit> list; // 0x10
    public StationPurpose stationPurpose; // 0x18

    // ---- Methods ----

    // RVA: 0x1ECCBF4 Offset: 0x1ECCBF4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ECDD5C Offset: 0x1ECDD5C
    internal void <GetRandomUnitWithStationPurpose>b__0(Unit unit)
    {
        if ((*(0x3B0A885) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            goto L_1ECDD8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
        *(0x3B0A885) = 1;
        L_1ECDD8C:
        if (this.list == 0) {
            x0 = this.list;
            goto L_1ECDE04;
        }
        MEM32(this.list + 0x1C) = (MEM32(this.list + 0x1C) + 1);
        if (MEM64(this.list + 0x10) == 0) {
            x0 = this.list;
            goto L_1ECDE04;
        }
        if (MEM64(this.list + 0x18) >= MEM32(MEM64(this.list + 0x10) + 0x18)) {
            x9 = methodof(System.Collections.Generic.List<Unit>.Add());
            goto L_1ECDDE8;
        }
        MEM32(this.list + 0x18) = (MEM64(this.list + 0x18) + 1);
        MEM64((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20) = unit;
        IL2CPP_WRITE_BARRIER(((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20), unit); // tail call
        return;
        L_1ECDDE8:
        System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.list + 0x10) + MEM64(this.list + 0x18)) + 0x20), unit); // tail call
        return;
        L_1ECDE04:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECDE08 Offset: 0x1ECDE08
    internal bool <GetRandomUnitWithStationPurpose>b__1(Unit unit)
    {
        if ((*(0x3B0A886) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1ECDE50;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A886) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1ECDE50:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1ECDE60;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1ECDE60:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1ECDF38;
        if (unit == 0) {
            x0 = t1;
            goto L_1ECDF4C;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 2) goto L_1ECDF38;
        if (MEM64(unit + 0xE0) == 0) {
            x0 = t2;
            goto L_1ECDF4C;
        }
        if (MEM32(MEM64(unit + 0xE0) + 0x38) != this.stationPurpose) goto L_1ECDF38;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1ECDEBC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1ECDEBC:
        if (*(0x3B067FB) != 0) goto L_1ECDEDC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1ECDEDC:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1ECDEF0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1ECDEF0:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1ECDF4C;
        }
        t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = t3;
            goto L_1ECDF1C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = t3;
        L_1ECDF1C:
        return UnityEngine.Object.op_Inequality(unit, x20); // tail call
        L_1ECDF38:
        return 0;
        L_1ECDF4C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
