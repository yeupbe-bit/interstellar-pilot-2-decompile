// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2033
// ============================================================================
private sealed class PatrolRouteCreator.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public Faction faction; // 0x10

    // ---- Methods ----

    // RVA: 0x210CA1C Offset: 0x210CA1C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x210CB68 Offset: 0x210CB68
    internal bool <GetPossibleSectorPosition>b__0(Unit e)
    {
        if (this.faction == 0) {
            x0 = this;
            x1 = e;
            goto L_210CB8C;
        }
        if (MEM64(this.faction + 0xA0) == 0) {
            x0 = MEM64(this.faction + 0xA0);
            goto L_210CB8C;
        }
        return Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(this.faction + 0xA0), e, 0); // tail call
        L_210CB8C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
