// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SkirmishUniverseGenerator
// TypeDefIndex: 1527
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SkirmishUniverseGenerator
{
    public class SkirmishUniverseGeneratorSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float ChanceOfAsteroidSector; // 0x18
        public float ChanceOfPlanetSector; // 0x1C

        // ---- Methods ----

        // RVA: 0x2009184 Offset: 0x2009184
        public void .ctor()
        {
            this.ChanceOfAsteroidSector = f0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
