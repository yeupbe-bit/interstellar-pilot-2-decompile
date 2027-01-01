// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Pathfinding
// TypeDefIndex: 1728
// ============================================================================
namespace Pixelfactor.IP.Engine.Pathfinding
{
    public struct UniversePathNode
    {
        // ---- Fields ----
        public Wormhole Wormhole; // 0x0
        public Sector Sector; // 0x8

        // ---- Methods ----

        // RVA: 0x2066100 Offset: 0x2066100
        public void .ctor(Sector sector, Wormhole wormhole)
        {
            this.Wormhole = 0;
            this.Sector = sector;
            IL2CPP_WRITE_BARRIER((this + 0x8), sector);
            this.Wormhole = wormhole;
            IL2CPP_WRITE_BARRIER(this, wormhole); // tail call
            return;
        }
    }
}
