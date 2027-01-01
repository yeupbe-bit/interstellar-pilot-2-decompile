// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 555
// ============================================================================
private sealed class AdvancedOrdersController.<>c__DisplayClass63_0
{
    // ---- Fields ----
    public bool firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21CDA44 Offset: 0x21CDA44
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CEF10 Offset: 0x21CEF10
    internal bool <GetPreferToCloakLabel>b__1(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21CEF38;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21CEF38;
        return (MEM8(MEM64(e + 0xC8) + 0x2C) == this.firstValue ? 1 : 0);
        L_21CEF38:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
