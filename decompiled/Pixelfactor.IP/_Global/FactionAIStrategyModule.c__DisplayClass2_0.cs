// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1952
// ============================================================================
private sealed class FactionAIStrategyModule.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public FactionStrategy unachievableFleetPurposes; // 0x10

    // ---- Methods ----

    // RVA: 0x20EE0E4 Offset: 0x20EE0E4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20EE188 Offset: 0x20EE188
    internal bool <GetBestStrategyForFleet>b__0(KeyValuePair<FactionStrategy, float> e)
    {
        if ((*(0x3B0BBBB) & 1) != 0) {
            x0 = this;
            x19 = e;
            x20 = this;
            goto L_20EE1B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<FactionStrategy, float>.get_Key()));
        *(0x3B0BBBB) = 1;
        L_20EE1B8:
        return ((this.unachievableFleetPurposes == 0 ? 1 : 0) | ((this.unachievableFleetPurposes & e) != 0 ? 1 : 0));
    }
}
