// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 958
// ============================================================================
private sealed class MovePlayerTestUtils.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public Unit playerUnit; // 0x10
    public Unit nearestUnit; // 0x18
    public float nearestDistance; // 0x20
    public StationPurpose stationPurpose; // 0x24

    // ---- Methods ----

    // RVA: 0x1ECAB24 Offset: 0x1ECAB24
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ECD320 Offset: 0x1ECD320
    internal void <MoveToNearestStationOfPurpose>b__0(Unit unit)
    {
        if ((*(0x3B0A87A) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            x20 = this;
            goto L_1ECD370;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A87A) = 1;
        L_1ECD370:
        if (unit == 0) goto L_1ECD57C;
        if (this.playerUnit == 0) goto L_1ECD57C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(unit + 0x20);
            x22 = MEM64(this.playerUnit + 0x20);
            x23 = &slot(typeof(UnityEngine.Object));
            goto L_1ECD39C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(unit + 0x20);
        x22 = MEM64(this.playerUnit + 0x20);
        x23 = &slot(typeof(UnityEngine.Object));
        L_1ECD39C:
        t1 = UnityEngine.Object.op_Equality(x21, x22);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_1ECD464;
        }
        if (this.playerUnit == 0) {
            x0 = this.playerUnit;
            goto L_1ECD57C;
        }
        t2 = UnityEngine.Component.get_transform(this.playerUnit);
        if (t2 == 0) {
            x0 = t2;
            goto L_1ECD57C;
        }
        UnityEngine.Transform.get_position(t2);
        t3 = UnityEngine.Component.get_transform(unit);
        if (t3 == 0) {
            x0 = t3;
            goto L_1ECD57C;
        }
        UnityEngine.Transform.get_position(t3);
        if (*(0x3B06710) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            goto L_1ECD41C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
        *(0x3B06710) = 1;
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f8 = f0;
        f9 = f1;
        L_1ECD41C:
        if (MEM32(typeof(System.Math) + 0xE0) != 0) {
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            goto L_1ECD440;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
        f11 = (f8 - f11);
        f8 = (f10 - f13);
        f9 = (f9 - f12);
        L_1ECD440:
        f8 = (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) + 0);
        goto L_1ECD4F4;
        L_1ECD464:
        if (this.playerUnit == 0) goto L_1ECD57C;
        if (MEM64(unit + 0x20) == 0) {
            x0 = MEM64(unit + 0x20);
            goto L_1ECD57C;
        }
        t4 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(unit + 0x20), MEM64(this.playerUnit + 0x20));
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x21 = t4;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1ECD4A0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x21 = t4;
        x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1ECD4A0:
        if (*(0x3B067FB) != 0) goto L_1ECD4C0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1ECD4C0:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x0 = MEM64(x22);
            goto L_1ECD4D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x0 = MEM64(x22);
        L_1ECD4D4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECD57C;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1ECD57C;
        f8 = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0xE8) * (float)(x21));
        L_1ECD4F4:
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x21 = (this + 0x18);
            x22 = this.nearestUnit;
            goto L_1ECD50C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x21 = (this + 0x18);
        x22 = this.nearestUnit;
        L_1ECD50C:
        t5 = UnityEngine.Object.op_Equality(x22, 0);
        if ((t5 & 1) != 0) goto L_1ECD52C;
        if (f8 >= 0) goto L_1ECD55C;
        L_1ECD52C:
        this.nearestDistance = f8;
        this.nearestUnit = unit;
        IL2CPP_WRITE_BARRIER(x21, unit); // tail call
        return;
        L_1ECD55C:
        return;
        L_1ECD57C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD580 Offset: 0x1ECD580
    internal bool <MoveToNearestStationOfPurpose>b__1(Unit unit)
    {
        if ((*(0x3B0A87B) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_1ECD5BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A87B) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_1ECD5BC:
        if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ECD5CC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        L_1ECD5CC:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1ECD61C;
        if (unit == 0) {
            x0 = t1;
            goto L_1ECD630;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 2) goto L_1ECD61C;
        if (MEM8(unit + 0x30) == 0) goto L_1ECD61C;
        if (MEM64(unit + 0xE0) == 0) {
            x0 = t2;
            goto L_1ECD630;
        }
        x0 = (MEM32(MEM64(unit + 0xE0) + 0x38) == this.stationPurpose ? 1 : 0);
        goto L_1ECD620;
        L_1ECD61C:
        x0 = 0;
        L_1ECD620:
        return x0;
        L_1ECD630:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
