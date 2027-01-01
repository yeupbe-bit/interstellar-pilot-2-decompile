// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1600
// ============================================================================
private sealed class NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1
{
    // ---- Fields ----
    public UnitComponentHolder ship; // 0x10
    public NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_0 CS$<>8__locals1; // 0x18

    // ---- Methods ----

    // RVA: 0x2021304 Offset: 0x2021304
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x202130C Offset: 0x202130C
    internal float <Validate>b__0(UnitComponentHolder e)
    {
        if (this.ship == 0) {
            x0 = this;
            x1 = e;
            goto L_20213E0;
        }
        if (MEM64(this.ship + 0x188) == 0) {
            x0 = MEM64(this.ship + 0x188);
            goto L_20213E0;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.ship + 0x188)) + 0x1B8))(MEM64(this.ship + 0x188), MEM64(MEM64(MEM64(this.ship + 0x188)) + 0x1C0), x2, x3, x4, x5, x6, x7);
        if (this.<>8__locals1 == 0) {
            x0 = t1;
            goto L_20213E0;
        }
        if (MEM64(this.<>8__locals1 + 0x10) == 0) {
            x0 = MEM64(this.<>8__locals1 + 0x10);
            goto L_20213E0;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.<>8__locals1 + 0x10)) + 0x1B8))(MEM64(this.<>8__locals1 + 0x10), MEM64(MEM64(MEM64(this.<>8__locals1 + 0x10)) + 0x1C0), x2, x3, x4, x5, x6, x7);
        if (*(0x3B06710) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            goto L_2021390;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
        *(0x3B06710) = 1;
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f8 = f0;
        f9 = f1;
        L_2021390:
        if (MEM32(typeof(System.Math) + 0xE0) != 0) {
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            x0 = typeof(System.Math);
            goto L_20213B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
        f11 = (f8 - f11);
        f8 = (f10 - f13);
        f9 = (f9 - f12);
        L_20213B4:
        return x0;
        L_20213E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20213E4 Offset: 0x20213E4
    internal float <Validate>b__1(UnitComponentHolder e)
    {
        if (this.ship == 0) {
            x0 = this;
            x1 = e;
            goto L_20214B8;
        }
        if (MEM64(this.ship + 0x188) == 0) {
            x0 = MEM64(this.ship + 0x188);
            goto L_20214B8;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.ship + 0x188)) + 0x1B8))(MEM64(this.ship + 0x188), MEM64(MEM64(MEM64(this.ship + 0x188)) + 0x1C0), x2, x3, x4, x5, x6, x7);
        if (this.<>8__locals1 == 0) {
            x0 = t1;
            goto L_20214B8;
        }
        if (MEM64(this.<>8__locals1 + 0x10) == 0) {
            x0 = MEM64(this.<>8__locals1 + 0x10);
            goto L_20214B8;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.<>8__locals1 + 0x10)) + 0x1B8))(MEM64(this.<>8__locals1 + 0x10), MEM64(MEM64(MEM64(this.<>8__locals1 + 0x10)) + 0x1C0), x2, x3, x4, x5, x6, x7);
        if (*(0x3B06710) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            goto L_2021468;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
        *(0x3B06710) = 1;
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f8 = f0;
        f9 = f1;
        L_2021468:
        if (MEM32(typeof(System.Math) + 0xE0) != 0) {
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            x0 = typeof(System.Math);
            goto L_202148C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
        f11 = (f8 - f11);
        f8 = (f10 - f13);
        f9 = (f9 - f12);
        L_202148C:
        return x0;
        L_20214B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20214BC Offset: 0x20214BC
    internal float <Validate>b__2(UnitComponentHolder e)
    {
        if (this.ship == 0) {
            x0 = this;
            x1 = e;
            goto L_2021590;
        }
        if (MEM64(this.ship + 0x188) == 0) {
            x0 = MEM64(this.ship + 0x188);
            goto L_2021590;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.ship + 0x188)) + 0x1B8))(MEM64(this.ship + 0x188), MEM64(MEM64(MEM64(this.ship + 0x188)) + 0x1C0), x2, x3, x4, x5, x6, x7);
        if (this.<>8__locals1 == 0) {
            x0 = t1;
            goto L_2021590;
        }
        if (MEM64(this.<>8__locals1 + 0x10) == 0) {
            x0 = MEM64(this.<>8__locals1 + 0x10);
            goto L_2021590;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.<>8__locals1 + 0x10)) + 0x1B8))(MEM64(this.<>8__locals1 + 0x10), MEM64(MEM64(MEM64(this.<>8__locals1 + 0x10)) + 0x1C0), x2, x3, x4, x5, x6, x7);
        if (*(0x3B06710) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            goto L_2021540;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
        *(0x3B06710) = 1;
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f8 = f0;
        f9 = f1;
        L_2021540:
        if (MEM32(typeof(System.Math) + 0xE0) != 0) {
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            x0 = typeof(System.Math);
            goto L_2021564;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
        f11 = (f8 - f11);
        f8 = (f10 - f13);
        f9 = (f9 - f12);
        L_2021564:
        return x0;
        L_2021590:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
