// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2286
// ============================================================================
private struct AutoTurretTargetter.UnitTarget
{
    // ---- Fields ----
    public Unit Unit; // 0x0
    public float BaseScore; // 0x8

    // ---- Methods ----

    // RVA: 0x214B6FC Offset: 0x214B6FC
    public void .ctor(Unit unit, float baseScore)
    {
        this.Unit = unit;
        this.BaseScore = 0;
        IL2CPP_WRITE_BARRIER(this, unit);
        this.BaseScore = f0;
        return;
    }
}
