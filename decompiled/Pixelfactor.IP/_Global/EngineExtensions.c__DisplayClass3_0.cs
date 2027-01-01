// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1272
// ============================================================================
private sealed class EngineExtensions.<>c__DisplayClass3_0
{
    // ---- Fields ----
    public int value; // 0x10

    // ---- Methods ----

    // RVA: 0x1F70D18 Offset: 0x1F70D18
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F71D98 Offset: 0x1F71D98
    internal void <AbandonedCargoValue>b__0(Unit unit)
    {
        if ((*(0x3B0AF03) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F71DD4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF03) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F71DD4:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F71DE4;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1F71DE4:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1F71E5C;
        if (unit == 0) {
            x0 = t1;
            goto L_1F71E6C;
        }
        if (MEM8(unit + 0x30) == 0) goto L_1F71E5C;
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 4) goto L_1F71E5C;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x21 = MEM64(unit + 0xA8);
            goto L_1F71E2C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x21 = MEM64(unit + 0xA8);
        L_1F71E2C:
        t3 = UnityEngine.Object.op_Equality(x21, 0);
        if ((t3 & 1) == 0) goto L_1F71E5C;
        if (MEM64(unit + 0x80) == 0) {
            x0 = MEM64(unit + 0x80);
            goto L_1F71E6C;
        }
        t4 = Pixelfactor.IP.Engine.Cargo.get_CreditsValue(MEM64(unit + 0x80));
        this.value = (t4 + this.value);
        L_1F71E5C:
        return;
        L_1F71E6C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
