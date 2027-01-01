// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1145
// ============================================================================
public struct UnitRecentAttacksLog.RecentAttackDetailByUnit
{
    // ---- Fields ----
    public float TotalDamage; // 0x0
    public float TimeOfLastAttack; // 0x4

    // ---- Methods ----

    // RVA: 0x1F303B0 Offset: 0x1F303B0
    public void .ctor(float time, float damage)
    {
        this.TotalDamage = f1;
        MEM64(this + 0x8) = f0;
        return;
    }
}
