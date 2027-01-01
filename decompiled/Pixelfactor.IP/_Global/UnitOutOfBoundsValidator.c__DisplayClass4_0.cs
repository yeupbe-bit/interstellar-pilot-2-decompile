// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1224
// ============================================================================
private sealed class UnitOutOfBoundsValidator.<>c__DisplayClass4_0
{
    // ---- Fields ----
    public float maxDistance; // 0x10

    // ---- Methods ----

    // RVA: 0x1F654C8 Offset: 0x1F654C8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F654D0 Offset: 0x1F654D0
    internal void <ValidateUnits>b__0(Unit unit)
    {
        Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.ValidateUnit(unit, 0); // tail call
        return;
    }
}
