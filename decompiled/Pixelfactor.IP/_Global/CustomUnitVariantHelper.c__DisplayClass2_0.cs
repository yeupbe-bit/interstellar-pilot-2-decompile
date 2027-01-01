// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2114
// ============================================================================
private sealed class CustomUnitVariantHelper.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public ComponentBay bay; // 0x10

    // ---- Methods ----

    // RVA: 0x21199B0 Offset: 0x21199B0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x211B988 Offset: 0x211B988
    internal bool <GetBayComponentClass>b__0(CustomUnitVariantBayMod e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_211B9B0;
        }
        if (this.bay == 0) goto L_211B9B0;
        return (MEM32(e + 0x10) == MEM32(this.bay + 0x2C) ? 1 : 0);
        L_211B9B0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
