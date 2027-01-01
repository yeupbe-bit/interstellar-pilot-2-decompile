// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 557
// ============================================================================
private sealed class AdvancedOrdersController.<>c__DisplayClass71_0
{
    // ---- Fields ----
    public bool firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21CE5E0 Offset: 0x21CE5E0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CEF68 Offset: 0x21CEF68
    internal bool <GetNotifyHostileTargetScannedLabel>b__0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21CEF90;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21CEF90;
        return (MEM8(MEM64(e + 0xC8) + 0x19) == this.firstValue ? 1 : 0);
        L_21CEF90:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
