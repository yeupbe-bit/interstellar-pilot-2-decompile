// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler
// TypeDefIndex: 1553
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler
{
    public class AsteroidSprinklerSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float SectorSprinkleProbability; // 0x18
        public int MinClusterCount; // 0x1C
        public int MaxClusterCount; // 0x20
        public float ClusterCountPower; // 0x24
        public int MinAsteroidsInClusterCount; // 0x28
        public int MaxAsteroidsInClusterCount; // 0x2C
        public float AsteroidsInClusterPower; // 0x30
        public float MinDistanceFromOtherStaticObjects; // 0x34
        public float MaxAsteroidDistanceFromCluster; // 0x38
        public float AsteroidDistanceFromClusterPower; // 0x3C
        public float ProbabilityOfClusterFringePosition; // 0x40

        // ---- Methods ----

        // RVA: 0x2010124 Offset: 0x2010124
        public void .ctor()
        {
            this.MinClusterCount = *(0x2B3F160);
            this.SectorSprinkleProbability = 0x3dcc;
            this.MinAsteroidsInClusterCount = *(0x2B43818);
            this.ClusterCountPower = 0x40000000;
            this.AsteroidsInClusterPower = *(0x2B43850);
            this.ProbabilityOfClusterFringePosition = 0x3ecc;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
