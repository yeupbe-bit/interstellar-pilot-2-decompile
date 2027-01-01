// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 570
// ============================================================================
private sealed class StanceSettingsController.<>c__DisplayClass34_0
{
    // ---- Fields ----
    public bool firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21D1CD0 Offset: 0x21D1CD0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D2534 Offset: 0x21D2534
    internal bool <GetAttackLabelText>b__1(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21D255C;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21D255C;
        return (MEM8(MEM64(e + 0xC8) + 0x1D) == this.firstValue ? 1 : 0);
        L_21D255C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
