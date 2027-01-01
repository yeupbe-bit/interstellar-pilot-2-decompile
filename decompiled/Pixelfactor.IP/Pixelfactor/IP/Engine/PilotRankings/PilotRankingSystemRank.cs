// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.PilotRankings
// TypeDefIndex: 1723
// ============================================================================
namespace Pixelfactor.IP.Engine.PilotRankings
{
    public class PilotRankingSystemRank
    {
        // ---- Fields ----
        public PilotRank Rank; // 0x10
        public int RequiredPilotCount; // 0x18
        public int MinNumber; // 0x1C
        public int MaxNumber; // 0x20

        // ---- Methods ----

        // RVA: 0x2064784 Offset: 0x2064784
        public void .ctor()
        {
            this.MaxNumber = 0x1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
