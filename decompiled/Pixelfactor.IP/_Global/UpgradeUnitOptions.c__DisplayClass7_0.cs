// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 478
// ============================================================================
private sealed class UpgradeUnitOptions.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public ComponentClass componentClass; // 0x10
    public UpgradeUnitOptions <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x21A9BF4 Offset: 0x21A9BF4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21AA8D0 Offset: 0x21AA8D0
    internal void <Awake>b__1()
    {
        if (this.<>4__this == 0) {
            x0 = this;
            goto L_21AA8EC;
        }
        Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.UpgradeUnit(this.<>4__this, this.componentClass); // tail call
        return;
        L_21AA8EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
