// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.PilotRankings
// TypeDefIndex: 1721
// ============================================================================
namespace Pixelfactor.IP.Engine.PilotRankings
{
    public class PilotRank : MonoBehaviour
    {
        // ---- Fields ----
        public int UniqueId; // 0x18
        public bool IsUsable; // 0x1C
        public string Name; // 0x20
        public string ShortName; // 0x28
        public int Superiority; // 0x30

        // ---- Methods ----

        // RVA: 0x206475C Offset: 0x206475C
        public void .ctor()
        {
            this.UniqueId = -1;
            this.IsUsable = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
