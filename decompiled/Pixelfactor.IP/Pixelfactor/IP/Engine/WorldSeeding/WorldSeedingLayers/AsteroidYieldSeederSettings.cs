// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1443
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class AsteroidYieldSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float BaseProbabilityOfYield; // 0x18
        public int MaxYieldIterations; // 0x1C
        public float LowSecurityProbability; // 0x20
        public float UnclaimedSectorProbability; // 0x24

        // ---- Methods ----

        // RVA: 0x1FEAD58 Offset: 0x1FEAD58
        public void .ctor()
        {
            this.BaseProbabilityOfYield = 0x4;
            this.LowSecurityProbability = *(0x2B43190);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
