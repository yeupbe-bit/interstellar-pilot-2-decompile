// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1942
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIPatrolSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MaxPatrolScenes; // 0x18
        public int MinPatrolScenes; // 0x1C
        public int MinPatrolNodesInSector; // 0x20
        public int MaxPatrolNodesInSector; // 0x24

        // ---- Methods ----

        // RVA: 0x20EA6B4 Offset: 0x20EA6B4
        public void .ctor()
        {
            this.MaxPatrolScenes = *(0x2B446E0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
