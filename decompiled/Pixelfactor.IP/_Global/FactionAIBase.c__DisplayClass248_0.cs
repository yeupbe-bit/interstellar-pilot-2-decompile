// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1926
// ============================================================================
private sealed class FactionAIBase.<>c__DisplayClass248_0
{
    // ---- Fields ----
    public int sectorWithHostiles; // 0x10

    // ---- Methods ----

    // RVA: 0x20E3C78 Offset: 0x20E3C78
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20E3C80 Offset: 0x20E3C80
    internal bool <AssignOrdersToIdleFleet>b__0(SectorFinder.SectorResult e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20E3CA0;
        }
        return (MEM32(e + 0x70) == this.sectorWithHostiles ? 1 : 0);
        L_20E3CA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
