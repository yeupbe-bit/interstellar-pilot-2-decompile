// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1273
// ============================================================================
private sealed class EngineExtensions.<>c__DisplayClass4_0
{
    // ---- Fields ----
    public int count; // 0x10

    // ---- Methods ----

    // RVA: 0x1F70E3C Offset: 0x1F70E3C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F71E70 Offset: 0x1F71E70
    internal void <AbandonedStationCount>b__0(Unit unit)
    {
        if ((*(0x3B0AF04) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F71EAC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF04) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F71EAC:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F71EBC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1F71EBC:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1F71F24;
        if (unit == 0) {
            x0 = t1;
            goto L_1F71F34;
        }
        if (MEM8(unit + 0x30) == 0) goto L_1F71F24;
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 2) goto L_1F71F24;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(unit + 0xA8);
            goto L_1F71F04;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(unit + 0xA8);
        L_1F71F04:
        t3 = UnityEngine.Object.op_Equality(x20, 0);
        if ((t3 & 1) == 0) goto L_1F71F24;
        this.count = (this.count + 1);
        L_1F71F24:
        return;
        L_1F71F34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
