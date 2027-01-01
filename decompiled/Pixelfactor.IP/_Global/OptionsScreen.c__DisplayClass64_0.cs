// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 190
// ============================================================================
private sealed class OptionsScreen.<>c__DisplayClass64_0
{
    // ---- Fields ----
    public int minutes; // 0x10
    public OptionsScreen <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x1F92104 Offset: 0x1F92104
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F966B8 Offset: 0x1F966B8
    internal void <AddAutoSaveAfterDurationMinutesHandlers>b__0(bool value)
    {
        if (this.<>4__this == 0) {
            x0 = this;
            x1 = value;
            goto L_1F966D4;
        }
        Pixelfactor.IP.UI.OptionsScreen.TimedAutoSaveOptionValueChanged(this, (value & 1), this.minutes); // tail call
        return;
        L_1F966D4:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
