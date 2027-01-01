// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 556
// ============================================================================
private sealed class AdvancedOrdersController.<>c__DisplayClass69_0
{
    // ---- Fields ----
    public bool firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21CE494 Offset: 0x21CE494
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CEF3C Offset: 0x21CEF3C
    internal bool <GetNotifyWhenOrderCompleteLabel>b__0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21CEF64;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21CEF64;
        return (MEM8(MEM64(e + 0xC8) + 0x18) == this.firstValue ? 1 : 0);
        L_21CEF64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
