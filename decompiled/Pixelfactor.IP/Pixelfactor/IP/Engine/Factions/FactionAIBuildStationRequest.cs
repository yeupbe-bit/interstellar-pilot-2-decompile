// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1932
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public struct FactionAIBuildStationRequest
    {
        // ---- Fields ----
        public UnitClass UnitClass; // 0x0
        public Sector Sector; // 0x8
        public Vector3 SectorPosition; // 0x10
        public double RequestTime; // 0x20

        // ---- Methods ----

        // RVA: 0x20E4154 Offset: 0x20E4154
        public void .ctor(UnitClass unitClass, Sector sector, Vector3 sectorPosition, double scenarioTime)
        {
            MEM64(this + 0x18) = f0;
            this.Sector = f0;
            this.UnitClass = unitClass;
            IL2CPP_WRITE_BARRIER(this, unitClass);
            MEM64((this + 0x8)) = sector;
            IL2CPP_WRITE_BARRIER((this + 0x8), sector);
            this.SectorPosition = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            this.RequestTime = f3;
            return;
        }
    }
}
