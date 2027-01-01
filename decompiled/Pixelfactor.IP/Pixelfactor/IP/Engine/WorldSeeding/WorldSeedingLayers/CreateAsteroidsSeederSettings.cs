// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1453
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateAsteroidsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MinAsteroidCount; // 0x18
        public int MaxAsteroidCount; // 0x1C
        public float MinDistanceBetweenAsteroids; // 0x20
        public float AsteroidCountReferenceRadius; // 0x24

        // ---- Methods ----

        // RVA: 0x1FEDA98 Offset: 0x1FEDA98
        public void .ctor()
        {
            this.MinAsteroidCount = *(0x2B43610);
            this.MinDistanceBetweenAsteroids = *(0x2B43618);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
