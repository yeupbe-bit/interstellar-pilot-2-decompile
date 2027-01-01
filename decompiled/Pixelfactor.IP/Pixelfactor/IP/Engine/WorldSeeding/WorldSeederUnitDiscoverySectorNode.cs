// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding
// TypeDefIndex: 1434
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding
{
    public struct WorldSeederUnitDiscoverySectorNode
    {
        // ---- Fields ----
        public Sector Sector; // 0x0
        public int JumpDistance; // 0x8

        // ---- Methods ----

        // RVA: 0x1FE6C8C Offset: 0x1FE6C8C
        public void .ctor(Sector sector, int jumpDistance)
        {
            this.Sector = sector;
            this.JumpDistance = 0;
            IL2CPP_WRITE_BARRIER(this, sector);
            this.JumpDistance = jumpDistance;
            return;
        }
    }
}
