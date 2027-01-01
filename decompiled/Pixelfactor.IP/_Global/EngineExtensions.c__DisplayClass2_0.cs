// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1271
// ============================================================================
private sealed class EngineExtensions.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public int value; // 0x10

    // ---- Methods ----

    // RVA: 0x1F70BF4 Offset: 0x1F70BF4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F71CEC Offset: 0x1F71CEC
    internal void <GetTotalAsteroidYieldCount>b__0(Unit unit)
    {
        if ((*(0x3B0AF02) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_1F71D28;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF02) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_1F71D28:
        if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F71D38;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        L_1F71D38:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1F71D84;
        if (unit == 0) {
            x0 = t1;
            goto L_1F71D94;
        }
        if (MEM8(unit + 0x30) == 0) goto L_1F71D84;
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 0x10) goto L_1F71D84;
        if (MEM64(unit + 0x78) == 0) {
            x0 = t2;
            goto L_1F71D94;
        }
        this.value = (MEM32(MEM64(unit + 0x78) + 0x18) + this.value);
        L_1F71D84:
        return;
        L_1F71D94:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
