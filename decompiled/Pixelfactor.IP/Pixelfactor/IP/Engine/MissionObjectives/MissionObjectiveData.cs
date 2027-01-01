// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionObjectives
// TypeDefIndex: 1768
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionObjectives
{
    public class MissionObjectiveData : MonoBehaviour
    {
        // ---- Fields ----
        public string Description; // 0x18
        public bool IsOptional; // 0x20
        public int Order; // 0x24
        public string Title; // 0x28

        // ---- Methods ----

        // RVA: 0x2077110 Offset: 0x2077110
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
