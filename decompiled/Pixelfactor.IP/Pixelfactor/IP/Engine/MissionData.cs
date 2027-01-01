// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1318
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class MissionData : MonoBehaviour
    {
        // ---- Fields ----
        public bool BroadcastMessages; // 0x18
        public bool IsPrimary; // 0x19
        public Mission MissionPrefab; // 0x20
        public MissionObjectiveData[] Objectives; // 0x28
        public MissionStage[] Stages; // 0x30
        public string Title; // 0x38
        public int UniqueId; // 0x40

        // ---- Methods ----

        // RVA: 0x1FAB4D8 Offset: 0x1FAB4D8
        public void .ctor()
        {
            this.BroadcastMessages = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
