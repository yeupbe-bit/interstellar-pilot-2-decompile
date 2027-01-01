// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2030
// ============================================================================
private sealed class BorderPatrolRouteCreator.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public Faction faction; // 0x10
    public Sector startSector; // 0x18
    public Sector currentSector; // 0x20
    public Func<BorderPatrolRouteCreator.BorderSector, int> <>9__3; // 0x28

    // ---- Methods ----

    // RVA: 0x210BDF4 Offset: 0x210BDF4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x210C374 Offset: 0x210C374
    internal bool <TryCreate>b__0(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_210C398;
        }
        return Pixelfactor.IP.Engine.Sector.IsSectorAControlledBorderSector(e, this.faction, 0); // tail call
        L_210C398:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x210C39C Offset: 0x210C39C
    internal BorderPatrolRouteCreator.BorderSector <TryCreate>b__1(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_210C3EC;
        }
        t1 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(e, this.startSector);
        local_0 = e;
        local_8 = 0;
        IL2CPP_WRITE_BARRIER(sp, e);
        local_8 = t1;
        return e;
        L_210C3EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x210C3F0 Offset: 0x210C3F0
    internal int <TryCreate>b__3(BorderPatrolRouteCreator.BorderSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_210C410;
        }
        return Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(e, this.currentSector); // tail call
        L_210C410:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
