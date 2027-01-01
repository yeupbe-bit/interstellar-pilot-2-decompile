// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 654
// ============================================================================
private sealed class TradeCargoTypesOrderButton.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public MultiCargoPickerResult result; // 0x10

    // ---- Methods ----

    // RVA: 0x21E4494 Offset: 0x21E4494
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E4A90 Offset: 0x21E4A90
    internal void <Screen_Finished>b__0(AutonomousTradeOrder order)
    {
        if ((*(0x3B0C558) & 1) != 0) {
            x0 = this;
            x1 = order;
            x19 = order;
            x20 = this;
            goto L_21E4AC0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.AddRange()));
        *(0x3B0C558) = 1;
        L_21E4AC0:
        if (order == 0) goto L_21E4AF8;
        MEM8(order + 0x5C) = 1;
        if (this.result == 0) goto L_21E4AF8;
        if (MEM64(order + 0x60) == 0) {
            x0 = MEM64(order + 0x60);
            goto L_21E4AF8;
        }
        System.Collections.Generic.List<object>.AddRange(MEM64(order + 0x60), MEM64(this.result + 0x10)); // tail call
        return;
        L_21E4AF8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
