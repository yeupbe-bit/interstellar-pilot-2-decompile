// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 567
// ============================================================================
private sealed class StanceSettingsController.<>c__DisplayClass30_0
{
    // ---- Fields ----
    public bool firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21D18A8 Offset: 0x21D18A8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D2350 Offset: 0x21D2350
    internal bool <GetCanInterceptLabel>b__1(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21D2378;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21D2378;
        return (MEM8(MEM64(e + 0xC8) + 0x1C) == this.firstValue ? 1 : 0);
        L_21D2378:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
