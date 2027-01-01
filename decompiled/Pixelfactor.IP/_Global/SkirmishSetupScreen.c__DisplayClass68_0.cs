// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 500
// ============================================================================
private sealed class SkirmishSetupScreen.<>c__DisplayClass68_0
{
    // ---- Fields ----
    public SkirmishSetupScreen <>4__this; // 0x10
    public SkirmishScenarioParams s; // 0x18

    // ---- Methods ----

    // RVA: 0x21B5870 Offset: 0x21B5870
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21B6D7C Offset: 0x21B6D7C
    internal SkirmishTeam <SetDefaultShipSelection>b__0(SkirmishTeamParams e)
    {
        if ((*(0x3B0C344) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_21B6DAC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParams>.IndexOf()));
        *(0x3B0C344) = 1;
        L_21B6DAC:
        if (this.s == 0) goto L_21B6DF0;
        if (MEM64(this.s + 0x18) == 0) {
            x0 = MEM64(this.s + 0x18);
            goto L_21B6DF0;
        }
        t1 = System.Collections.Generic.List<object>.IndexOf(MEM64(this.s + 0x18), e);
        if (this.<>4__this == 0) {
            x0 = t1;
            goto L_21B6DF0;
        }
        return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetTeamFromSkirmishParams(this.<>4__this, e, t1); // tail call
        L_21B6DF0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
