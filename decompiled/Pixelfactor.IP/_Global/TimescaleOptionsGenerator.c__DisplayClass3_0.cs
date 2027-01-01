// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 483
// ============================================================================
private sealed class TimescaleOptionsGenerator.<>c__DisplayClass3_0
{
    // ---- Fields ----
    public float timescale; // 0x10
    public TimescaleOptionsGenerator <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x21AB13C Offset: 0x21AB13C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21AB1DC Offset: 0x21AB1DC
    internal void <Generate>b__0()
    {
        if (this.<>4__this == 0) {
            x0 = this;
            goto L_21AB1F8;
        }
        UnityEngine.Time.set_timeScale(0); // tail call
        return;
        L_21AB1F8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
