// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 559
// ============================================================================
private sealed class AdvancedOrdersController.<>c__DisplayClass75_0
{
    // ---- Fields ----
    public bool firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21CE878 Offset: 0x21CE878
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CEFC0 Offset: 0x21CEFC0
    internal bool <GetNotifyWhenAbandonedCargoFoundLabel>b__0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21CEFE8;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21CEFE8;
        return (MEM8(MEM64(e + 0xC8) + 0x1B) == this.firstValue ? 1 : 0);
        L_21CEFE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
