// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionSpecs
// TypeDefIndex: 1752
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionSpecs
{
    public class BreakdownMissionSpecSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float BaseReward; // 0x18
        public float RewardPerMetreTravelled; // 0x1C
        public float RewardMultiplierPerMass; // 0x20

        // ---- Methods ----

        // RVA: 0x2070014 Offset: 0x2070014
        public void .ctor()
        {
            this.BaseReward = *(0x2B43F50);
            this.RewardMultiplierPerMass = 0x3c23;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
