// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Missions
// TypeDefIndex: 1766
// ============================================================================
namespace Pixelfactor.IP.Engine.Missions
{
    public class MissionSettings : MonoBehaviour
    {
        // ---- Fields ----
        public CourierMissionSettings CourierMissionSettings; // 0x18
        public BreakdownMissionSettings BreakdownMissionSettings; // 0x20
        public float CompletionOpinionChangeReferenceValue; // 0x28
        public float CompletionMinOpinionChange; // 0x2C
        public float MissionProfitabilityPower; // 0x30
        public float MissionsMaxRewardRandomness; // 0x34

        // ---- Methods ----

        // RVA: 0x2076B70 Offset: 0x2076B70
        public void .ctor()
        {
            this.CompletionOpinionChangeReferenceValue = *(0x2B44130);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
