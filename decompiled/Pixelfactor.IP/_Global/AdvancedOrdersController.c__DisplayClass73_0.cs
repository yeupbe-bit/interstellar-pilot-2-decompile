// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 558
// ============================================================================
private sealed class AdvancedOrdersController.<>c__DisplayClass73_0
{
    // ---- Fields ----
    public bool firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21CE72C Offset: 0x21CE72C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CEF94 Offset: 0x21CEF94
    internal bool <GetNotifyAbandonedUnitScannedLabel>b__0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21CEFBC;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21CEFBC;
        return (MEM8(MEM64(e + 0xC8) + 0x1A) == this.firstValue ? 1 : 0);
        L_21CEFBC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
