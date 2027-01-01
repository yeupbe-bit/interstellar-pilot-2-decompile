// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 647
// ============================================================================
private sealed class SellCargoTypeOrderButton.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public MultiCargoPickerResult result; // 0x10

    // ---- Methods ----

    // RVA: 0x21E1FFC Offset: 0x21E1FFC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E23A8 Offset: 0x21E23A8
    internal void <Screen_Finished>b__0(SellCargoOrder order)
    {
        if ((*(0x3B0C545) & 1) != 0) {
            x0 = this;
            x1 = order;
            x19 = order;
            x20 = this;
            goto L_21E23D8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.AddRange()));
        *(0x3B0C545) = 1;
        L_21E23D8:
        if (order == 0) goto L_21E2410;
        MEM8(order + 0x79) = 1;
        if (this.result == 0) goto L_21E2410;
        if (MEM64(order + 0x70) == 0) {
            x0 = MEM64(order + 0x70);
            goto L_21E2410;
        }
        System.Collections.Generic.List<object>.AddRange(MEM64(order + 0x70), MEM64(this.result + 0x10)); // tail call
        return;
        L_21E2410:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
