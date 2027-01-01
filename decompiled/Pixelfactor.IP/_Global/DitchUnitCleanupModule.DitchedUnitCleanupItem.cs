// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2095
// ============================================================================
public struct DitchUnitCleanupModule.DitchedUnitCleanupItem
{
    // ---- Fields ----
    public Unit Unit; // 0x0
    public double TimeOfExpiry; // 0x8

    // ---- Methods ----

    // RVA: 0x2116754 Offset: 0x2116754
    public void .ctor(Unit unit, double timeOfExpiry)
    {
        this.Unit = unit;
        this.TimeOfExpiry = 0;
        IL2CPP_WRITE_BARRIER(this, unit);
        this.TimeOfExpiry = f0;
        return;
    }
}
