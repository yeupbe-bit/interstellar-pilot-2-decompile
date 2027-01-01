// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2097
// ============================================================================
private struct DitchUnitModule.PossibleUnitToDitch
{
    // ---- Fields ----
    public Unit Unit; // 0x0
    public Faction DamageSourceFaction; // 0x8
    public Unit DamageSourceUnit; // 0x10
    public DamageDirectType DamageDirectType; // 0x18

    // ---- Methods ----

    // RVA: 0x2116E48 Offset: 0x2116E48
    public void .ctor(Unit unit, Faction damageSourceFaction, Unit damageSourceUnit, DamageDirectType damageDirectType)
    {
        this.Unit = f0;
        this.DamageSourceUnit = f0;
        this.DamageSourceFaction = damageSourceFaction;
        IL2CPP_WRITE_BARRIER((this + 0x8), damageSourceFaction);
        MEM64((this + 0x10)) = damageSourceUnit;
        IL2CPP_WRITE_BARRIER((this + 0x10), damageSourceUnit);
        this.Unit = unit;
        IL2CPP_WRITE_BARRIER(this, unit);
        this.DamageDirectType = damageDirectType;
        return;
    }
}
