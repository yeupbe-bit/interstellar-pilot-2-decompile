// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 342
// ============================================================================
private sealed class PropertyScreen.<>c__DisplayClass35_1
{
    // ---- Fields ----
    public Sector commonSector; // 0x10

    // ---- Methods ----

    // RVA: 0x216B1F4 Offset: 0x216B1F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x216CC38 Offset: 0x216CC38
    internal bool <AssignUnitsToFleet>b__2(Unit e)
    {
        if ((*(0x3B0C087) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_216CC68;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C087) = 1;
        L_216CC68:
        if (e == 0) goto L_216CCA4;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x20);
            x20 = this.commonSector;
            goto L_216CC8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x20);
        x20 = this.commonSector;
        L_216CC8C:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_216CCA4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
