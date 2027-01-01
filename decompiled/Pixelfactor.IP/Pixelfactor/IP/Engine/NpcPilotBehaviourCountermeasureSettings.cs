// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1332
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class NpcPilotBehaviourCountermeasureSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinMissileLifetimeLower; // 0x18
        public float MaxMissileLifetimeUpper; // 0x1C
        public bool DeploymentEnabled; // 0x20
        public float MinDeployCooldownTime; // 0x24
        public float MaxDeployCooldownTime; // 0x28
        public float MaxDeploymentRangeUpper; // 0x2C
        public float MaxDeploymentRangeLower; // 0x30
        public float MinDeploymentProbability; // 0x34
        public float MaxDeploymentProbability; // 0x38
        public float UpdateInterval; // 0x3C
        public bool UpdateEnabled; // 0x40

        // ---- Methods ----

        // RVA: 0x1FBAF5C Offset: 0x1FBAF5C
        public void .ctor()
        {
            this.MinMissileLifetimeLower = *(0x2B42E48);
            this.MinDeploymentProbability = 0x3f003f80;
            this.DeploymentEnabled = 1;
            this.UpdateInterval = 0x3f800000;
            this.MinDeployCooldownTime = *(0x2B42E70);
            this.UpdateEnabled = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
