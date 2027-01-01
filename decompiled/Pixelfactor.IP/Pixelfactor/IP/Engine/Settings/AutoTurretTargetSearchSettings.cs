// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1647
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class AutoTurretTargetSearchSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float PreferredTurretTargetScore; // 0x18
        public float ReferenceMaxDistance; // 0x1C
        public float DistanceScore; // 0x20

        // ---- Methods ----

        // RVA: 0x2025CE8 Offset: 0x2025CE8
        public void .ctor()
        {
            this.DistanceScore = 0x41200000;
            this.PreferredTurretTargetScore = *(0x2B43AC8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
