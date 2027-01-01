// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1274
// ============================================================================
private sealed class EngineExtensions.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public int count; // 0x10

    // ---- Methods ----

    // RVA: 0x1F70F60 Offset: 0x1F70F60
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F71F38 Offset: 0x1F71F38
    internal void <AbandonedShipCount>b__0(Unit unit)
    {
        if ((*(0x3B0AF05) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F71F74;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF05) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F71F74:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F71F84;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1F71F84:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1F71FEC;
        if (unit == 0) {
            x0 = t1;
            goto L_1F71FFC;
        }
        if (MEM8(unit + 0x30) == 0) goto L_1F71FEC;
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 1) goto L_1F71FEC;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(unit + 0xA8);
            goto L_1F71FCC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(unit + 0xA8);
        L_1F71FCC:
        t3 = UnityEngine.Object.op_Equality(x20, 0);
        if ((t3 & 1) == 0) goto L_1F71FEC;
        this.count = (this.count + 1);
        L_1F71FEC:
        return;
        L_1F71FFC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
