// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1741
// ============================================================================
private struct NpcPilotTargetter.UnitTarget
{
    // ---- Fields ----
    public Unit Unit; // 0x0
    public float BaseScore; // 0x8
    public float DistanceFromFleet; // 0xC

    // ---- Methods ----

    // RVA: 0x206A9A0 Offset: 0x206A9A0
    public void .ctor(Unit unit, float baseScore, float distanceFromFleet)
    {
        this.Unit = unit;
        this.BaseScore = 0;
        IL2CPP_WRITE_BARRIER(this, unit);
        this.BaseScore = f0;
        MEM64(this + 0x10) = f1;
        return;
    }
}
