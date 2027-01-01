// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1927
// ============================================================================
private sealed class FactionAIBase.<>c__DisplayClass255_0
{
    // ---- Fields ----
    public Fleet fleet; // 0x10
    public Func<SectorFinder.SectorResult, int> <>9__0; // 0x18

    // ---- Methods ----

    // RVA: 0x20E3CA4 Offset: 0x20E3CA4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20E3CAC Offset: 0x20E3CAC
    internal int <TryOrderScavengerToRecentlyDestroyedShip>b__0(SectorFinder.SectorResult e)
    {
        if (this.fleet == 0) {
            x0 = this;
            x1 = e;
            goto L_20E3CCC;
        }
        if (MEM64(this.fleet + 0x20) == 0) {
            x0 = MEM64(this.fleet + 0x20);
            goto L_20E3CCC;
        }
        return Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(this.fleet + 0x20), e); // tail call
        L_20E3CCC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
