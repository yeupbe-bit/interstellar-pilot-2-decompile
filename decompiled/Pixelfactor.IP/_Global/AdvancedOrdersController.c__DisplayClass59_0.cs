// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 552
// ============================================================================
private sealed class AdvancedOrdersController.<>c__DisplayClass59_0
{
    // ---- Fields ----
    public Fleet firstFleet; // 0x10

    // ---- Methods ----

    // RVA: 0x21CD61C Offset: 0x21CD61C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CED78 Offset: 0x21CED78
    internal bool <RefreshControls>b__0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21CEDB0;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21CEDB0;
        if (this.firstFleet == 0) goto L_21CEDB0;
        if (MEM64(this.firstFleet + 0xC8) == 0) goto L_21CEDB0;
        return (MEM32(MEM64(e + 0xC8) + 0x40) == MEM32(MEM64(this.firstFleet + 0xC8) + 0x40) ? 1 : 0);
        L_21CEDB0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
