// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1977
// ============================================================================
private sealed class FactionIntel.<>c__DisplayClass68_0
{
    // ---- Fields ----
    public bool staticOnly; // 0x10
    public FactionIntel <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x20F66F8 Offset: 0x20F66F8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20F97C0 Offset: 0x20F97C0
    internal void <DiscoverAllUnits>b__0(Unit unit)
    {
        if ((*(0x3B0BC2B) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_20F97FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BC2B) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_20F97FC:
        if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20F980C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        L_20F980C:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_20F9870;
        if (unit == 0) {
            x0 = t1;
            goto L_20F9880;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
        if ((t2 & 1) == 0) goto L_20F9870;
        if (this.staticOnly == 0) goto L_20F9850;
        t3 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x178))(unit, MEM64(MEM64(unit) + 0x180), x2, x3, x4, x5, x6, x7);
        if ((t3 & 1) == 0) goto L_20F9870;
        L_20F9850:
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20F9880;
        }
        return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this.<>4__this, unit, 1); // tail call
        L_20F9870:
        return;
        L_20F9880:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
