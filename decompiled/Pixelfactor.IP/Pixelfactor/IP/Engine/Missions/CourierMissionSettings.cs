// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Missions
// TypeDefIndex: 1763
// ============================================================================
namespace Pixelfactor.IP.Engine.Missions
{
    public class CourierMissionSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float RewardPerMetreTravelled; // 0x18
        public float RewardLoadMultiplier; // 0x1C
        public int MinReward; // 0x20

        // ---- Methods ----

        // RVA: 0x207556C Offset: 0x207556C
        public void .ctor()
        {
            this.MinReward = 0x12c;
            this.RewardPerMetreTravelled = *(0x2B43F60);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
