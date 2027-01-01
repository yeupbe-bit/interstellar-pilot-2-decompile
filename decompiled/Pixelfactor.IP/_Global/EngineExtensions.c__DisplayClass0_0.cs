// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1269
// ============================================================================
private sealed class EngineExtensions.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public int count; // 0x10

    // ---- Methods ----

    // RVA: 0x1F70A64 Offset: 0x1F70A64
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F71B74 Offset: 0x1F71B74
    internal void <AbandonedCargoCount>b__0(Unit unit)
    {
        if ((*(0x3B0AF00) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F71BB0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF00) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F71BB0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F71BC0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1F71BC0:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1F71C28;
        if (unit == 0) {
            x0 = t1;
            goto L_1F71C38;
        }
        if (MEM8(unit + 0x30) == 0) goto L_1F71C28;
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 4) goto L_1F71C28;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(unit + 0xA8);
            goto L_1F71C08;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(unit + 0xA8);
        L_1F71C08:
        t3 = UnityEngine.Object.op_Equality(x20, 0);
        if ((t3 & 1) == 0) goto L_1F71C28;
        this.count = (this.count + 1);
        L_1F71C28:
        return;
        L_1F71C38:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
