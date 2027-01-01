// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1774
// ============================================================================
private sealed class DeliverShipMissionGenerator.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public DeliverShipMissionGenerator <>4__this; // 0x10
    public Unit missionsourceUnit; // 0x18
    public Unit destinationUnit; // 0x20
    public long playerNetWorth; // 0x28

    // ---- Methods ----

    // RVA: 0x20789C8 Offset: 0x20789C8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2078F0C Offset: 0x2078F0C
    internal bool <GetDeliverShipMissionUnitTypes>b__0(UnitClass e)
    {
        if (this.<>4__this == 0) {
            x0 = this;
            x1 = e;
            goto L_2078F28;
        }
        return Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.CanDeliverUnitClassToDestination(this, e, this.missionsourceUnit, this.destinationUnit, this.playerNetWorth); // tail call
        L_2078F28:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
