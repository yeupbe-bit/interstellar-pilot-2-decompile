// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1653
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class DistanceSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float AIMoveToWormholePreferredDistance; // 0x18
        public float VeryBasicFleetRadiusCalculationPerUnit; // 0x1C
        public float MoveToOrderTargetRadiusMultiplier; // 0x20

        // ---- Methods ----

        // RVA: 0x2025EE0 Offset: 0x2025EE0
        public void .ctor()
        {
            this.MoveToOrderTargetRadiusMultiplier = 0x40200000;
            this.AIMoveToWormholePreferredDistance = *(0x2B43AD8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
