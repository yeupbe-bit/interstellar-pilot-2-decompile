// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1465
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreatePlanetsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<Unit> PlanetPrefabs; // 0x18
        public List<Unit> MoonPrefabs; // 0x20
        public int MinPlanets; // 0x28
        public int MaxPlanets; // 0x2C
        public float ProbabilityOfPlanetMoon; // 0x30
        public float MinPlanetPositionY; // 0x34
        public float MaxPlanetPositionY; // 0x38
        public float MinPlanetDistance; // 0x3C
        public float MaxPlanetDistance; // 0x40
        public float MinMoonDistanceFromPlanet; // 0x44
        public float MaxMoonDistanceFromPlanet; // 0x48
        public float MaxMoonAngleXFromPlanet; // 0x4C
        public float MinPlanetRotationX; // 0x50
        public float MaxPlanetRotationX; // 0x54

        // ---- Methods ----

        // RVA: 0x1FF1C74 Offset: 0x1FF1C74
        public void .ctor()
        {
            this.MinPlanets = f0;
            this.ProbabilityOfPlanetMoon = *(0x2B43590);
            this.MaxPlanetPositionY = *(0x2B435A0);
            this.MinPlanetRotationX = 0x40a041a0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
