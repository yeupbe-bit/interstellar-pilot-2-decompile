// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 569
// ============================================================================
private sealed class StanceSettingsController.<>c__DisplayClass32_0
{
    // ---- Fields ----
    public float firstValue; // 0x10

    // ---- Methods ----

    // RVA: 0x21D1ABC Offset: 0x21D1ABC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D2508 Offset: 0x21D2508
    internal bool <GetAggressionLabel>b__1(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21D2530;
        }
        if (MEM64(e + 0xC8) == 0) goto L_21D2530;
        return (MEM32(MEM64(e + 0xC8) + 0x20) == this.firstValue ? 1 : 0);
        L_21D2530:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
