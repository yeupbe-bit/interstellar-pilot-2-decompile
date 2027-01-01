// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2123
// ============================================================================
private sealed class CustomUnitVariantReader.<>c__DisplayClass0_1
{
    // ---- Fields ----
    public CargoClass cargoClass; // 0x10

    // ---- Methods ----

    // RVA: 0x211E438 Offset: 0x211E438
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x211E464 Offset: 0x211E464
    internal bool <Read>b__1(CargoBayItem e)
    {
        if ((*(0x3B0BD5C) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_211E494;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BD5C) = 1;
        L_211E494:
        if (e == 0) goto L_211E4D0;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x10);
            x20 = this.cargoClass;
            goto L_211E4B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x10);
        x20 = this.cargoClass;
        L_211E4B8:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_211E4D0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
