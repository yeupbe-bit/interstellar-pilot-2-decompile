// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 872
// ============================================================================
private sealed class MissionOptionsController.<>c__DisplayClass9_0
{
    // ---- Fields ----
    public MissionOptionsController <>4__this; // 0x10
    public MissionOption missionOption; // 0x18

    // ---- Methods ----

    // RVA: 0x1EAD100 Offset: 0x1EAD100
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EAD260 Offset: 0x1EAD260
    internal void <AddMissionOptionButton>b__0()
    {
        if (this.<>4__this == 0) {
            x0 = this;
            goto L_1EAD27C;
        }
        Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.MissionOptionButtonActivated(this.<>4__this, this.missionOption); // tail call
        return;
        L_1EAD27C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
