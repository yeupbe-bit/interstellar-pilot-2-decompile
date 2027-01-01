// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1924
// ============================================================================
private struct FactionAIBase.RecentlyLostUnit
{
    // ---- Fields ----
    public UnitClass UnitClass; // 0x0
    public Unit Attacker; // 0x8
    public Faction AttackerFaction; // 0x10

    // ---- Methods ----

    // RVA: 0x20E3B48 Offset: 0x20E3B48
    public void .ctor(UnitClass unitClass, Unit attacker, Faction attackerFaction)
    {
        this.AttackerFaction = 0;
        this.Attacker = 0;
        this.UnitClass = unitClass;
        IL2CPP_WRITE_BARRIER(this, unitClass);
        MEM64((this + 0x8)) = attacker;
        IL2CPP_WRITE_BARRIER((this + 0x8), attacker);
        MEM64((this + 0x10)) = attackerFaction;
        IL2CPP_WRITE_BARRIER((this + 0x10), attackerFaction); // tail call
        return;
    }
}
