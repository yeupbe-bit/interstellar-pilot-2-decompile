// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1999
// ============================================================================
public struct FactionShipBuilder.ShipBuildLocationItem
{
    // ---- Fields ----
    public UnitClass UnitClass; // 0x0
    public Unit Dock; // 0x8
    public float Score; // 0x10

    // ---- Methods ----

    // RVA: 0x2101340 Offset: 0x2101340
    public void .ctor(Unit dock, UnitClass unitClass, float score)
    {
        this.Score = 0;
        this.UnitClass = 0;
        this.Dock = dock;
        IL2CPP_WRITE_BARRIER((this + 0x8), dock);
        this.UnitClass = unitClass;
        IL2CPP_WRITE_BARRIER(this, unitClass);
        this.Score = f0;
        return;
    }
}
