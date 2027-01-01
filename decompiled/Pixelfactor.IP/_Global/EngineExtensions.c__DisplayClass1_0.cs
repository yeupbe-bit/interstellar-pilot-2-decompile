// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1270
// ============================================================================
private sealed class EngineExtensions.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public int value; // 0x10

    // ---- Methods ----

    // RVA: 0x1F70B2C Offset: 0x1F70B2C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F71C3C Offset: 0x1F71C3C
    internal void <GetTotalAsteroidYieldValue>b__0(Unit unit)
    {
        if ((*(0x3B0AF01) & 1) != 0) {
            x1 = unit;
            x19 = this;
            x20 = unit;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_1F71C78;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF01) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_1F71C78:
        if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F71C88;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        L_1F71C88:
        t1 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t1 & 1) == 0) goto L_1F71CD8;
        if (unit == 0) {
            x0 = t1;
            goto L_1F71CE8;
        }
        if (MEM8(unit + 0x30) == 0) goto L_1F71CD8;
        t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t2 != 0x10) goto L_1F71CD8;
        if (MEM64(unit + 0x78) == 0) {
            x0 = MEM64(unit + 0x78);
            goto L_1F71CE8;
        }
        t3 = Pixelfactor.IP.Engine.Asteroid.EstimateYieldValue(MEM64(unit + 0x78));
        this.value = (t3 + this.value);
        L_1F71CD8:
        return;
        L_1F71CE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
