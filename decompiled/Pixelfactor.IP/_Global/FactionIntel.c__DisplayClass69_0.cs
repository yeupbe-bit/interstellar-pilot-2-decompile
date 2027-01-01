// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1978
// ============================================================================
private sealed class FactionIntel.<>c__DisplayClass69_0
{
    // ---- Fields ----
    public bool includeUnstable; // 0x10
    public FactionIntel <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x20F6700 Offset: 0x20F6700
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20F9884 Offset: 0x20F9884
    internal void <EnterAllWormholes>b__0(Unit unit)
    {
        if ((*(0x3B0BC2C) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_20F98C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BC2C) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_20F98C0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F98D0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_20F98D0:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_20F9944;
        if (unit == 0) {
            x0 = t1;
            goto L_20F9954;
        }
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x21 = MEM64(unit + 0xB8);
            goto L_20F98FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x21 = MEM64(unit + 0xB8);
        L_20F98FC:
        t2 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t2 & 1) == 0) goto L_20F9944;
        if (this.includeUnstable == 0) {
            x0 = t2;
            goto L_20F9934;
        }
        L_20F9918:
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20F9954;
        }
        Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormhole(this.<>4__this, MEM64(unit + 0xB8)); // tail call
        return;
        L_20F9934:
        if (MEM64(unit + 0xB8) == 0) goto L_20F9954;
        if (MEM8(MEM64(unit + 0xB8) + 0x30) == 0) goto L_20F9918;
        L_20F9944:
        return;
        L_20F9954:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
