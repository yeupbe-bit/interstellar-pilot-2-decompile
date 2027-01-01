// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 940
// ============================================================================
public struct ShipIconsController.ShipIconItem
{
    // ---- Fields ----
    public UnitClass UnitClass; // 0x0
    public float HealthNormalized; // 0x8

    // ---- Methods ----

    // RVA: 0x1EBF1B4 Offset: 0x1EBF1B4
    public void .ctor(UnitClass unitClass, float healthNormalized)
    {
        this.UnitClass = unitClass;
        this.HealthNormalized = 0;
        IL2CPP_WRITE_BARRIER(this, unitClass);
        this.HealthNormalized = f0;
        return;
    }
}
