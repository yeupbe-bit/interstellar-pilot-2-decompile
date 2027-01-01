// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 934
// ============================================================================
private sealed class ToggleSpriteSwap.<>c__DisplayClass3_0
{
    // ---- Fields ----
    public ToggleSpriteSwap <>4__this; // 0x10
    public Toggle toggle; // 0x18

    // ---- Methods ----

    // RVA: 0x1EBCAC0 Offset: 0x1EBCAC0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EBCB04 Offset: 0x1EBCB04
    internal void <Awake>b__0(bool value)
    {
        if (this.toggle == 0) {
            x0 = this;
            x1 = value;
            goto L_1EBCB24;
        }
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_1EBCB24;
        }
        Pixelfactor.IP.UI.Controls.ToggleSpriteSwap.Refresh(this.<>4__this, MEM8(this.toggle + 0x118)); // tail call
        return;
        L_1EBCB24:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
