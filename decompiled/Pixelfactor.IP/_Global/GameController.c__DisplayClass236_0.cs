// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1107
// ============================================================================
private sealed class GameController.<>c__DisplayClass236_0
{
    // ---- Fields ----
    public TextInfo textInfo; // 0x10

    // ---- Methods ----

    // RVA: 0x1F1B3C8 Offset: 0x1F1B3C8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F1B3D0 Offset: 0x1F1B3D0
    internal string <Awake>b__0(string e)
    {
        if (this.textInfo == 0) {
            x0 = this.textInfo;
            x1 = e;
            goto L_1F1B3E8;
        }
        return System.Globalization.TextInfo.ToTitleCase(this.textInfo, e); // tail call
        L_1F1B3E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F1B3EC Offset: 0x1F1B3EC
    internal string <Awake>b__1(string e)
    {
        if (this.textInfo == 0) {
            x0 = this.textInfo;
            x1 = e;
            goto L_1F1B404;
        }
        return System.Globalization.TextInfo.ToTitleCase(this.textInfo, e); // tail call
        L_1F1B404:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
