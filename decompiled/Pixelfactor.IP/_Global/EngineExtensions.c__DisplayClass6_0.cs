// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1275
// ============================================================================
private sealed class EngineExtensions.<>c__DisplayClass6_0
{
    // ---- Fields ----
    public int value; // 0x10

    // ---- Methods ----

    // RVA: 0x1F71084 Offset: 0x1F71084
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F72000 Offset: 0x1F72000
    internal void <AbandonedShipValue>b__0(Unit unit)
    {
        if ((*(0x3B0AF06) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F7203C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF06) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F7203C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F7204C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1F7204C:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1F720C8;
        if (unit == 0) {
            x0 = t1;
            goto L_1F720D8;
        }
        if (MEM8(unit + 0x30) == 0) goto L_1F720C8;
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 1) goto L_1F720C8;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x21 = MEM64(unit + 0xA8);
            goto L_1F72094;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x21 = MEM64(unit + 0xA8);
        L_1F72094:
        t3 = UnityEngine.Object.op_Equality(x21, 0);
        if ((t3 & 1) == 0) goto L_1F720C8;
        t4 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(unit, 1, 1);
        this.value = (t4 + this.value);
        L_1F720C8:
        return;
        L_1F720D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
