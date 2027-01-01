// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 488
// ============================================================================
private sealed class MoveOptionsGenerator.<>c__DisplayClass15_0
{
    // ---- Fields ----
    public MoveCurrentUnitDestinationType moveType; // 0x10
    public MoveOptionsGenerator <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x21AD7AC Offset: 0x21AD7AC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21AD7B4 Offset: 0x21AD7B4
    internal void <Generate>b__0()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21AD7D4;
        }
        Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.OnButtonClick(this.<>4__this, this.moveType); // tail call
        return;
        L_21AD7D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
