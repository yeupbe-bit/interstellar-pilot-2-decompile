// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1451
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateAsteroidClustersSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MinAsteroidClusterCount; // 0x18
        public int MaxAsteroidClusterCount; // 0x1C
        public float MinDistanceBetweenAsteroidClusters; // 0x20
        public float MinAsteroidClusterRadius; // 0x24
        public float MaxAsteroidClusterRadius; // 0x28
        public float AsteroidClusterRadiusPower; // 0x2C
        public float ProbabilityOfGeneratingGasCloud; // 0x30

        // ---- Methods ----

        // RVA: 0x1FED010 Offset: 0x1FED010
        public void .ctor()
        {
            this.MinAsteroidClusterCount = *(0x2B43610);
            this.MinDistanceBetweenAsteroidClusters = *(0x2B43570);
            this.ProbabilityOfGeneratingGasCloud = 0x3f400000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
