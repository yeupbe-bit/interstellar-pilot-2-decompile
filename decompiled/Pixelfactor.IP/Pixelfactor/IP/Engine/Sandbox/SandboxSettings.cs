// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Sandbox
// TypeDefIndex: 1718
// ============================================================================
namespace Pixelfactor.IP.Engine.Sandbox
{
    public class SandboxSettings : MonoBehaviour
    {
        // ---- Fields ----
        public SandboxSectorCount[] SectorCounts; // 0x18
        public SandboxSectorCount DefaultSectorCount; // 0x20
        public int GenerationDefaultMaxWormholes; // 0x28
        public bool DefaultDiscoverAllSectors; // 0x2C
        public bool DefaultDiscoverEverything; // 0x2D
        public float GenerationDefaultSnakiness; // 0x30
        public float GenerationDefaultMinSectorSize; // 0x34
        public float GenerationDefaultMaxSectorSize; // 0x38
        public float GenerationDefaultAsteroidDustCloudsProbability; // 0x3C
        public bool DefaultFactionSeedingBandits; // 0x40
        public bool DefaultFactionSeedingNonBandits; // 0x41
        public bool DefaultFactionSeedingFreelancers; // 0x42
        public float DefaultFactionSeedingBanditPower; // 0x44
        public float DefaultFactionSeedingNonBanditPower; // 0x48
        public float DefaultFactionSeedingCargoVolume; // 0x4C
        public bool DefaultFactionSpawning; // 0x50
        public bool DefaultRespawnOnDeath; // 0x51
        public bool DefaultAllowTeleporting; // 0x52
        public bool DefaultPermadeath; // 0x53
        public bool DefaultAsteroidRespawningEnabled; // 0x54
        public float DefaultAsteroidRespawnTime; // 0x58
        public bool DefaultSuperchargedBanditsEnabled; // 0x5C
        public int DefaultFactionSeedingMinEmpireExpansion; // 0x60
        public int DefaultFactionSeedingMaxEmpireExpansion; // 0x64
        public int DefaultFactionSeedingMinEmpireFactions; // 0x68
        public int DefaultFactionSeedingMaxEmpireFactions; // 0x6C
        public bool DefaultFactionSeedingGroupEmpireFactions; // 0x70

        // ---- Methods ----

        // RVA: 0x2063AAC Offset: 0x2063AAC
        public void .ctor()
        {
            this.DefaultFactionSeedingBanditPower = f0;
            this.GenerationDefaultMaxWormholes = 5;
            this.DefaultFactionSeedingBandits = 0x101;
            this.DefaultFactionSpawning = 0x101;
            this.GenerationDefaultMinSectorSize = *(0x2B43F38);
            this.GenerationDefaultAsteroidDustCloudsProbability = 0x3f400000;
            this.DefaultFactionSeedingFreelancers = 1;
            this.DefaultFactionSeedingCargoVolume = 0x3f000000;
            this.DefaultAllowTeleporting = 1;
            this.DefaultAsteroidRespawningEnabled = 1;
            this.DefaultAsteroidRespawnTime = 0x3f000000;
            this.DefaultFactionSeedingMinEmpireExpansion = 1;
            this.DefaultFactionSeedingMaxEmpireFactions = 10;
            this.DefaultFactionSeedingMaxEmpireExpansion = *(0x2B43F40);
            this.DefaultFactionSeedingGroupEmpireFactions = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
