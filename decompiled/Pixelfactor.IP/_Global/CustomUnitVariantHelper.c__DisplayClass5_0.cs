// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2116
// ============================================================================
private sealed class CustomUnitVariantHelper.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public ComponentBay bay; // 0x10

    // ---- Methods ----

    // RVA: 0x2119C50 Offset: 0x2119C50
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x211BC08 Offset: 0x211BC08
    internal bool <SetComponentClass>b__0(CustomUnitVariantBayMod e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_211BC30;
        }
        if (this.bay == 0) goto L_211BC30;
        return (MEM32(e + 0x10) == MEM32(this.bay + 0x2C) ? 1 : 0);
        L_211BC30:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
