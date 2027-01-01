// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 551
// ============================================================================
private sealed class AdvancedOrdersController.<>c__DisplayClass58_0
{
    // ---- Fields ----
    public Fleet firstFleet; // 0x10

    // ---- Methods ----

    // RVA: 0x21CD614 Offset: 0x21CD614
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CED3C Offset: 0x21CED3C
    internal bool <RefreshPreferToDockToggles>b__0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21CED74;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21CED74;
        if (this.firstFleet == 0) goto L_21CED74;
        if (MEM64(this.firstFleet + 0xC8) == 0) goto L_21CED74;
        return (MEM32(MEM64(e + 0xC8) + 0x30) == MEM32(MEM64(this.firstFleet + 0xC8) + 0x30) ? 1 : 0);
        L_21CED74:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
