// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 433
// ============================================================================
private sealed class CreditsOptions.<>c__DisplayClass16_0
{
    // ---- Fields ----
    public CreditsOptions <>4__this; // 0x10
    public TestCreditsOperation operation; // 0x18
    public int creditsValue; // 0x1C

    // ---- Methods ----

    // RVA: 0x2196154 Offset: 0x2196154
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21965A0 Offset: 0x21965A0
    internal void <CreateButton>b__0()
    {
        if (this.<>4__this == 0) {
            x0 = this;
            goto L_21965BC;
        }
        Pixelfactor.IP.UI.Screens.Test.CreditsOptions.Apply(this.<>4__this, this.operation, this.creditsValue); // tail call
        return;
        L_21965BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
