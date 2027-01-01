// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1976
// ============================================================================
private sealed class FactionIntel.<>c__DisplayClass67_0
{
    // ---- Fields ----
    public Func<Unit, bool> predicate; // 0x10
    public FactionIntel <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x20F66F0 Offset: 0x20F66F0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20F96D4 Offset: 0x20F96D4
    internal void <DiscoverAllNormalWormholes>b__0(Unit unit)
    {
        if ((*(0x3B0BC2A) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_20F9710;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BC2A) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_20F9710:
        if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20F9720;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        L_20F9720:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_20F976C;
        if (unit == 0) {
            x0 = t1;
            goto L_20F97BC;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
        if ((t2 & 1) == 0) goto L_20F976C;
        t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t3 != 8) goto L_20F976C;
        if (MEM64(unit + 0xB8) == 0) {
            x0 = t3;
            goto L_20F97BC;
        }
        if (MEM8(MEM64(unit + 0xB8) + 0x30) == 0) goto L_20F977C;
        L_20F976C:
        return;
        L_20F977C:
        if (this.predicate == 0) goto L_20F979C;
        t4 = INDIRECT_CALL(MEM64(this.predicate + 0x18))(MEM64(this.predicate + 0x40), unit, MEM64(this.predicate + 0x28), x3, x4, x5, x6, x7);
        if ((t4 & 1) == 0) goto L_20F976C;
        L_20F979C:
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20F97BC;
        }
        return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this.<>4__this, unit, 1); // tail call
        L_20F97BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
