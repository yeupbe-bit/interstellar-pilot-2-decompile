// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1375
// ============================================================================
private sealed class WorldHelper.<>c__DisplayClass17_0
{
    // ---- Fields ----
    public UnitClass unitClass; // 0x10
    public Sector originSector; // 0x18
    public Vector3 originSectorPosition; // 0x20
    public float nearestDistance; // 0x2C
    public Unit nearestUnit; // 0x30

    // ---- Methods ----

    // RVA: 0x1FD3050 Offset: 0x1FD3050
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FD51CC Offset: 0x1FD51CC
    internal void <GetNearestSellerOfUnitClass>b__0(Unit unit)
    {
        if ((*(0x3B0B2D0) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            x20 = this;
            goto L_1FD5234;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
        *(0x3B0B2D0) = 1;
        L_1FD5234:
        local_8 = 0;
        if (unit == 0) goto L_1FD5348;
        if (MEM8(unit + 0x30) == 0) goto L_1FD5328;
        if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
            x21 = this.unitClass;
            goto L_1FD5260;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        x21 = this.unitClass;
        L_1FD5260:
        t1 = Pixelfactor.IP.Engine.UnitExtensions.IsSellerOfUnitClass(unit, x21);
        if ((t1 & 1) == 0) goto L_1FD5328;
        t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
        if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
            f10 = this.originSectorPosition;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = MEM32(this + 0x28);
            f9 = MEM32(this + 0x24);
            x21 = this.originSector;
            x22 = MEM64(unit + 0x20);
            goto L_1FD52B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
        f10 = this.originSectorPosition;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f8 = MEM32(this + 0x28);
        f9 = MEM32(this + 0x24);
        x21 = this.originSector;
        x22 = MEM64(unit + 0x20);
        L_1FD52B8:
        t3 = Pixelfactor.IP.Engine.WorldHelper.GetTotalDistanceBetweenSceneTargets(x21, x22, x2, x3);
        local_8 = t3;
        if ((t3 & 0xff) == 0) goto L_1FD5328;
        t4 = System.Nullable<float>.get_Value((sp + 8));
        if (t4 >= 0) goto L_1FD5328;
        t5 = System.Nullable<float>.get_Value((sp + 8));
        this.nearestUnit = unit;
        MEM32((this + 0x30) - 0x4) = t5;
        IL2CPP_WRITE_BARRIER((this + 0x30), unit);
        L_1FD5328:
        return;
        L_1FD5348:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
