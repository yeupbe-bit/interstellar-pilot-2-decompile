// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1050
// ============================================================================
private sealed class FleetUtils.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public Fleet fleet; // 0x10

    // ---- Methods ----

    // RVA: 0x1F06854 Offset: 0x1F06854
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F0685C Offset: 0x1F0685C
    internal bool <SplitFleet>b__0(UnitComponentHolder e)
    {
        if ((*(0x3B0AAC2) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1F0688C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AAC2) = 1;
        L_1F0688C:
        if (this.fleet == 0) {
            x0 = this.fleet;
            goto L_1F068D4;
        }
        t1 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.fleet);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = t1;
            goto L_1F068BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = t1;
        L_1F068BC:
        return UnityEngine.Object.op_Inequality(e, x20); // tail call
        L_1F068D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
