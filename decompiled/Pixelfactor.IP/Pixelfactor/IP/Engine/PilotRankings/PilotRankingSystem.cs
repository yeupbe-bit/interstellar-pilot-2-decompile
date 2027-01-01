// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.PilotRankings
// TypeDefIndex: 1722
// ============================================================================
namespace Pixelfactor.IP.Engine.PilotRankings
{
    public class PilotRankingSystem : MonoBehaviour
    {
        // ---- Fields ----
        public int UniqueId; // 0x18
        public string Name; // 0x20
        public List<PilotRankingSystemRank> Ranks; // 0x28

        // ---- Methods ----

        // RVA: 0x2064774 Offset: 0x2064774
        public void .ctor()
        {
            this.UniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
