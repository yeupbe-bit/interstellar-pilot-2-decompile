// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 501
// ============================================================================
private sealed class SkirmishSetupScreen.<>c__DisplayClass82_0
{
    // ---- Fields ----
    public float remainingCombatRating; // 0x10
    public Func<SkirmishTeamParamsItem, bool> <>9__3; // 0x18

    // ---- Methods ----

    // RVA: 0x21B63EC Offset: 0x21B63EC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21B6DF4 Offset: 0x21B6DF4
    internal bool <RandomizeTeam>b__3(SkirmishTeamParamsItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B6E20;
        }
        t1 = Pixelfactor.IP.Engine.SkirmishTeamParamsItem.GetCombatRating(e);
        return (t1 <= this.remainingCombatRating ? 1 : 0);
        L_21B6E20:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
