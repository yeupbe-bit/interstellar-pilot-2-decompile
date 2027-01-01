// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2122
// ============================================================================
private sealed class CustomUnitVariantReader.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public int bayId; // 0x10

    // ---- Methods ----

    // RVA: 0x211E430 Offset: 0x211E430
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x211E440 Offset: 0x211E440
    internal bool <Read>b__0(CustomUnitVariantBayMod e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_211E460;
        }
        return (MEM32(e + 0x10) == this.bayId ? 1 : 0);
        L_211E460:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
