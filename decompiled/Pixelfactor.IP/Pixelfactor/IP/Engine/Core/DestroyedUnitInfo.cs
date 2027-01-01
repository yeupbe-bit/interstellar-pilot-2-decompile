// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2167
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class DestroyedUnitInfo
    {
        // ---- Fields ----
        public Faction AttackerFaction; // 0x10
        public Unit Attacker; // 0x18
        public UnitClass UnitClass; // 0x20
        public double TimeOfDestruction; // 0x28
        public Sector Sector; // 0x30
        public Vector3 SectorPosition; // 0x38

        // ---- Methods ----

        // RVA: 0x212BC8C Offset: 0x212BC8C
        public void .ctor(UnitClass unitClass, Sector sector, Vector3 sectorPosition, Unit attacker, Faction attackerFaction, double timeOfDestruction)
        {
            System.Object.ctor(this);
            this.UnitClass = unitClass;
            IL2CPP_WRITE_BARRIER((this + 0x20), unitClass);
            this.Sector = sector;
            IL2CPP_WRITE_BARRIER((this + 0x30), sector);
            this.SectorPosition = f0;
            MEM64(this + 0x40) = f1;
            MEM32(this + 0x40) = f2;
            this.Attacker = sectorPosition;
            IL2CPP_WRITE_BARRIER((this + 0x18), sectorPosition);
            this.AttackerFaction = attacker;
            IL2CPP_WRITE_BARRIER((this + 0x10), attacker);
            MEM64((this + 0x10) + 0x18) = f3;
            return;
        }
    }
}
