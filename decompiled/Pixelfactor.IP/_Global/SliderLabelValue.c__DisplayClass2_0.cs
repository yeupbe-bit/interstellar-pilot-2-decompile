// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 931
// ============================================================================
private sealed class SliderLabelValue.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public SliderLabelValue <>4__this; // 0x10
    public Slider slider; // 0x18

    // ---- Methods ----

    // RVA: 0x1EBC71C Offset: 0x1EBC71C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EBC838 Offset: 0x1EBC838
    internal void <Awake>b__0(float value)
    {
        if (this.<>4__this == 0) {
            x0 = this;
            x1 = value;
            goto L_1EBC854;
        }
        Pixelfactor.IP.UI.Controls.SliderLabelValue.RefreshLabel(this.<>4__this, this.slider, x2); // tail call
        return;
        L_1EBC854:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
