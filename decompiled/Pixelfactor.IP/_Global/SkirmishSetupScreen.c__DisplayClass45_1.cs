// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 499
// ============================================================================
private sealed class SkirmishSetupScreen.<>c__DisplayClass45_1
{
    // ---- Fields ----
    public string customVariantFullName; // 0x10

    // ---- Methods ----

    // RVA: 0x21B4498 Offset: 0x21B4498
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21B6D50 Offset: 0x21B6D50
    internal bool <LoadShipSelection>b__1(CustomUnitVariant e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B6D78;
        }
        Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(e);
        return System.String.op_Equality(x0, this.customVariantFullName); // tail call
        L_21B6D78:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
