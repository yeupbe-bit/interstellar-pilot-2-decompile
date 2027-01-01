// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 443
// ============================================================================
private sealed class GodModeGeneralOptions.<>c__DisplayClass13_0
{
    // ---- Fields ----
    public Unit targetUnit; // 0x10

    // ---- Methods ----

    // RVA: 0x219D0A4 Offset: 0x219D0A4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x219D0AC Offset: 0x219D0AC
    internal void <Awake>b__6(EditUnitScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_219D0CC;
        }
        MEM64(screen + 0xC0) = this.targetUnit;
        IL2CPP_WRITE_BARRIER((screen + 0xC0), this.targetUnit); // tail call
        return;
        L_219D0CC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
