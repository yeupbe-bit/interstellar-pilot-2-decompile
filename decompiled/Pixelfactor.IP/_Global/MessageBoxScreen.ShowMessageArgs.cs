// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 332
// ============================================================================
public class MessageBoxScreen.ShowMessageArgs
{
    // ---- Fields ----
    public MessageBoxIcon Icon; // 0x10
    public MessageBoxButtons Buttons; // 0x14
    public string Text; // 0x18
    public string Title; // 0x20
    public TextAlignmentOptions TextAlignment; // 0x28

    // ---- Methods ----

    // RVA: 0x215A800 Offset: 0x215A800
    public void .ctor()
    {
        this.Buttons = 1;
        this.TextAlignment = 0x202;
        System.Object.ctor(this); // tail call
        return;
    }
}
