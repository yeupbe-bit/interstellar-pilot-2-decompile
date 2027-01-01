// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Sandbox
// TypeDefIndex: 1716
// ============================================================================
namespace Pixelfactor.IP.Engine.Sandbox
{
    public class SandboxPlayerSettings : MonoBehaviour
    {
        // ---- Fields ----
        public string GenerationNumSectorsIndexKey; // 0x18
        public string DiscoverAllSectorsKey; // 0x20
        public string DiscoverEverythingKey; // 0x28
        public string GenerationMaxWormholesKey; // 0x30
        public string GenerationSnakinessKey; // 0x38
        public string GenerationMinSectorSizeKey; // 0x40
        public string GenerationMaxSectorSizeKey; // 0x48
        public string GenerationAsteroidDustCloudsProbabilityKey; // 0x50
        public string FactionSeedingBanditFactionsKey; // 0x58
        public string FactionSeedingNonBanditFactionsKey; // 0x60
        public string FactionSeedingFreelancersKey; // 0x68
        public string FactionSeedingBanditPowerKey; // 0x70
        public string FactionSeedingNonBanditPowerKey; // 0x78
        public string FactionSeedingMinEmpireFactionsKey; // 0x80
        public string FactionSeedingMaxEmpireFactionsKey; // 0x88
        public string FactionSeedingMinEmpireExpansionKey; // 0x90
        public string FactionSeedingMaxEmpireExpansionKey; // 0x98
        public string FactionSeedingGroupEmpireFactionsKey; // 0xA0
        public string FactionSeedingCargoVolumeKey; // 0xA8
        public string PermadeathKey; // 0xB0
        public string AllowTeleportingKey; // 0xB8
        public string AsteroidRespawningEnabledKey; // 0xC0
        public string AsteroidRespawnTimeKey; // 0xC8
        public string SuperchargedBanditsEnabledKey; // 0xD0
        public string FactionSpawningKey; // 0xD8
        public string RespawnOnDeathKey; // 0xE0
        public float GenerationAsteroidDustCloudsProbability; // 0xE8
        public int GenerationNumSectorsIndex; // 0xEC
        public int GenerationMaxWormholes; // 0xF0
        public bool DiscoverAllSectors; // 0xF4
        public bool DiscoverEverything; // 0xF5
        public float GenerationSnakiness; // 0xF8
        public float GenerationMinSectorSize; // 0xFC
        public float GenerationMaxSectorSize; // 0x100
        public bool FactionSeedingBanditFactions; // 0x104
        public bool FactionSeedingNonBanditFactions; // 0x105
        public bool FactionSeedingFreelancers; // 0x106
        public float FactionSeedingBanditPower; // 0x108
        public float FactionSeedingNonBanditPower; // 0x10C
        public int FactionSeedingMaxEmpireFactions; // 0x110
        public int FactionSeedingMinEmpireFactions; // 0x114
        public int FactionSeedingMinEmpireExpansion; // 0x118
        public int FactionSeedingMaxEmpireExpansion; // 0x11C
        public bool FactionSeedingGroupEmpireFactions; // 0x120
        public float FactionSeedingCargoVolume; // 0x124
        public bool FactionSpawning; // 0x128
        public bool RespawnOnDeath; // 0x129
        public bool Permadeath; // 0x12A
        public bool AllowTeleporting; // 0x12B
        public bool AsteroidRespawningEnabled; // 0x12C
        public float AsteroidRespawnTime; // 0x130
        public bool SuperchargedBanditsEnabled; // 0x134

        // ---- Methods ----

        // RVA: 0x20635F0 Offset: 0x20635F0
        public void .ctor()
        {
            if ((*(0x3B0B678) & 1) != 0) {
                x19 = this;
                x20 = &slot("sandbox_min_sector_size" /* string literal */);
                x21 = &slot("sandbox_snakiness" /* string literal */);
                x22 = &slot("sandbox_max_wormholes" /* string literal */);
                x23 = &slot("sandbox_discover_everything" /* string literal */);
                x24 = &slot("sandbox_discover_all_sectors" /* string literal */);
                x26 = &slot("sandbox_num_sectors" /* string literal */);
                x27 = &slot("sandbox_seed_bandits" /* string literal */);
                x28 = &slot("sandbox_asteroid_dust_cloud_probability" /* string literal */);
                goto L_20637A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_asteroid_respawn_time" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_bandit_power" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_max_sector_size" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_max_empire_factions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_min_sector_size" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("faction_spawning" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_asteroid_respawning_enabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_max_wormholes" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_respawn_on_death" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_discover_all_sectors" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_seed_freelancers" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_min_empire_factions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_group_empire_factions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_asteroid_dust_cloud_probability" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_max_empire_expansion" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_discover_everything" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_cargo_volume" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_seed_factions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_snakiness" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_num_sectors" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_seed_bandits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_min_empire_expansion" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_allow_teleporting" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_permadeath" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_non_bandit_power" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("sandbox_supercharged_bandits_enabled" /* string literal */);
            *(0x3B0B678) = 1;
            x20 = &slot("sandbox_min_sector_size" /* string literal */);
            x21 = &slot("sandbox_snakiness" /* string literal */);
            x22 = &slot("sandbox_max_wormholes" /* string literal */);
            x23 = &slot("sandbox_discover_everything" /* string literal */);
            x24 = &slot("sandbox_discover_all_sectors" /* string literal */);
            x26 = &slot("sandbox_num_sectors" /* string literal */);
            x27 = &slot("sandbox_seed_bandits" /* string literal */);
            x28 = &slot("sandbox_asteroid_dust_cloud_probability" /* string literal */);
            L_20637A0:
            this.GenerationNumSectorsIndexKey = MEM64(x26);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x26));
            this.DiscoverAllSectorsKey = MEM64(x24);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x24));
            this.DiscoverEverythingKey = MEM64(x23);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(x23));
            this.GenerationMaxWormholesKey = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(x22));
            this.GenerationSnakinessKey = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x38), MEM64(x21));
            this.GenerationMinSectorSizeKey = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(x20));
            this.GenerationMaxSectorSizeKey = local_b0;
            IL2CPP_WRITE_BARRIER((this + 0x48), local_b0);
            this.GenerationAsteroidDustCloudsProbabilityKey = MEM64(x28);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(x28));
            this.FactionSeedingBanditFactionsKey = MEM64(x27);
            IL2CPP_WRITE_BARRIER((this + 0x58), MEM64(x27));
            this.FactionSeedingNonBanditFactionsKey = "sandbox_seed_factions" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x60), "sandbox_seed_factions" /* string literal */);
            this.FactionSeedingFreelancersKey = "sandbox_seed_freelancers" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x68), "sandbox_seed_freelancers" /* string literal */);
            this.FactionSeedingBanditPowerKey = "sandbox_bandit_power" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x70), "sandbox_bandit_power" /* string literal */);
            this.FactionSeedingNonBanditPowerKey = "sandbox_non_bandit_power" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x78), "sandbox_non_bandit_power" /* string literal */);
            this.FactionSeedingMinEmpireFactionsKey = "sandbox_min_empire_factions" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x80), "sandbox_min_empire_factions" /* string literal */);
            this.FactionSeedingMaxEmpireFactionsKey = "sandbox_max_empire_factions" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x88), "sandbox_max_empire_factions" /* string literal */);
            this.FactionSeedingMinEmpireExpansionKey = "sandbox_min_empire_expansion" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x90), "sandbox_min_empire_expansion" /* string literal */);
            this.FactionSeedingMaxEmpireExpansionKey = "sandbox_max_empire_expansion" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x98), "sandbox_max_empire_expansion" /* string literal */);
            this.FactionSeedingGroupEmpireFactionsKey = "sandbox_group_empire_factions" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xA0), "sandbox_group_empire_factions" /* string literal */);
            this.FactionSeedingCargoVolumeKey = "sandbox_cargo_volume" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xA8), "sandbox_cargo_volume" /* string literal */);
            this.PermadeathKey = "sandbox_permadeath" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xB0), "sandbox_permadeath" /* string literal */);
            this.AllowTeleportingKey = "sandbox_allow_teleporting" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xB8), "sandbox_allow_teleporting" /* string literal */);
            this.AsteroidRespawningEnabledKey = "sandbox_asteroid_respawning_enabled" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xC0), "sandbox_asteroid_respawning_enabled" /* string literal */);
            this.AsteroidRespawnTimeKey = "sandbox_asteroid_respawn_time" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xC8), "sandbox_asteroid_respawn_time" /* string literal */);
            this.SuperchargedBanditsEnabledKey = "sandbox_supercharged_bandits_enabled" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xD0), "sandbox_supercharged_bandits_enabled" /* string literal */);
            this.FactionSpawningKey = "faction_spawning" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xD8), "faction_spawning" /* string literal */);
            this.RespawnOnDeathKey = "sandbox_respawn_on_death" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xE0), "sandbox_respawn_on_death" /* string literal */);
            this.GenerationMaxWormholes = -1;
            this.GenerationAsteroidDustCloudsProbability = 0x3f400000;
            this.FactionSeedingBanditPower = 0x3f0000003f000000;
            this.FactionSeedingBanditFactions = 0x101;
            this.FactionSeedingFreelancers = 1;
            this.FactionSeedingGroupEmpireFactions = 1;
            this.FactionSeedingCargoVolume = 0x3f000000;
            this.FactionSpawning = 0x101;
            this.FactionSeedingMaxEmpireFactions = *(0x2B43ED0);
            MEM16((this + 0x12b)) = 0x101;
            this.AsteroidRespawnTime = 0x3f000000;
            this.SuperchargedBanditsEnabled = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
