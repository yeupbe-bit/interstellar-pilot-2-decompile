// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 988
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class FactionSpawnerSpawnType : MonoBehaviour
    {
        // ---- Fields ----
        public List<AvatarProfile> PersonAvatarProfiles; // 0x18
        public double MinTimeBeforeSpawn; // 0x20
        public bool SeedOnNewGame; // 0x28
        public bool CanSpawnDuringGame; // 0x29
        public bool ShouldHaveBountyBoard; // 0x2A
        public float SeedCountMultiplier; // 0x2C
        public float MinSeedCountMultiplier; // 0x30
        public float MaxSeedCountMultiplier; // 0x34
        public float MinPreferenceToPlaceBounty; // 0x38
        public float MaxPreferenceToPlaceBounty; // 0x3C
        public float SeedCreditsPower; // 0x40
        public int MinSeedCredits; // 0x44
        public int MaxSeedCredits; // 0x48
        public float SpawnCreditsPower; // 0x4C
        public int MinSpawnCredits; // 0x50
        public int MaxSpawnCredits; // 0x54
        public float MaxSpendOfSeededStations; // 0x58
        public int MinCreditsPerControllingFactionOwnedSectors; // 0x5C
        public int MaxCreditsPerControllingFactionOwnedSectors; // 0x60
        public int MinSectorsBeforeSpawn; // 0x64
        public float SpawnPriority; // 0x68
        public float NumFactionsPerSector; // 0x6C
        public FactionSpawnNumFactionsCountType NumFactionsCountType; // 0x70
        public FactionTypeInfo TypeInfo; // 0x78
        public int MinShipsInGroup; // 0x80
        public int MaxShipsInGroup; // 0x84
        public float MinVirtue; // 0x88
        public float MaxVirtue; // 0x8C
        public float VirtueRandomPower; // 0x90
        public float MinAggresion; // 0x94
        public float MaxAggresion; // 0x98
        public float AggressionRandomPower; // 0x9C
        public string CustomUnitDesignation; // 0xA0
        public float LargeShipPreferenceLower; // 0xA8
        public float LargeShipPreferenceUpper; // 0xAC
        public float LargeShipPreferencePower; // 0xB0
        public float CloakShipPreferenceLower; // 0xB4
        public float CloakShipPreferenceUpper; // 0xB8
        public float CloakShipPreferencePower; // 0xBC
        public int MinFixedShipCount; // 0xC0
        public int MaxFixedShipCount; // 0xC4
        public bool BuildShips; // 0xC8
        public bool IsBarOwner; // 0xC9
        public int MaxJumpDistanceFromHomeSector; // 0xCC
        public int MaxStationBuildDistanceFromHomeSector; // 0xD0
        public float MinStaticIntel; // 0xD4
        public float MaxStaticIntel; // 0xD8
        public float MinNonStaticIntel; // 0xDC
        public float MaxNonStaticIntel; // 0xE0
        public float MinPreferenceToBuildStations; // 0xE4
        public float MaxPreferenceToBuildStations; // 0xE8
        public int MinDailyIncome; // 0xEC
        public int MaxDailyIncome; // 0xF0
        public float SectorControlLikelihood; // 0xF4
        public PilotRankingSystem PilotRankingSystem; // 0xF8
        public List<PilotRankingSystem> PilotRankingSystems; // 0x100
        public float MinOffensiveStance; // 0x108
        public float MaxOffensiveStance; // 0x10C
        public float OffensiveStancePower; // 0x110
        public float MinNpcCombatEfficiency; // 0x114
        public float MaxNpcCombatEfficiency; // 0x118
        public float MinPreferenceToHaveAmmo; // 0x11C
        public float MaxPreferenceToHaveAmmo; // 0x120
        public float PreferenceToHaveAmmoPower; // 0x124

        // ---- Methods ----

        // RVA: 0x1EC9994 Offset: 0x1EC9994
        public bool get_IsFreelancer()
        {
            if (this.MinFixedShipCount != 1) goto L_1EC99B0;
            return (this.MaxFixedShipCount == 1 ? 1 : 0);
            L_1EC99B0:
            return 0;
        }

        // RVA: 0x1ED3520 Offset: 0x1ED3520
        public FactionFreelancerType get_FreelancerType()
        {
            if (this.MaxFixedShipCount != 1) goto L_1ED3534;
            return 1;
            L_1ED3534:
            return (this.MaxFixedShipCount > 1 ? 2 : 4);
        }

        // RVA: 0x1ED602C Offset: 0x1ED602C
        public void .ctor()
        {
            if ((*(0x3B0A8C2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AvatarProfile>));
                goto L_1ED606C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarProfile>));
            *(0x3B0A8C2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AvatarProfile>));
            L_1ED606C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1ED616C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.PersonAvatarProfiles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.MinShipsInGroup = f1;
            this.SpawnPriority = ?;
            this.MaxVirtue = ?;
            this.MaxAggresion = ?;
            this.MinFixedShipCount = ?;
            this.MinStaticIntel = ?;
            this.SeedCountMultiplier = *(0x2B41758);
            this.SpawnCreditsPower = 0x40000000;
            this.MaxSpendOfSeededStations = 0x3f000000;
            this.MaxPreferenceToPlaceBounty = *(0x2B42340);
            this.CloakShipPreferenceUpper = 0x3f8000003f800000;
            this.BuildShips = 1;
            this.MaxJumpDistanceFromHomeSector = -1;
            this.MinSeedCredits = *(0x2B42348);
            this.MinSpawnCredits = *(0x2B42348);
            this.LargeShipPreferenceLower = *(0x2B42380);
            this.SeedOnNewGame = 0x101;
            this.MaxSeedCountMultiplier = 0x3f800000;
            this.MaxPreferenceToBuildStations = 0x3f800000;
            this.SectorControlLikelihood = 0x3d4c;
            MEM64((this + 0x108)) = *(0x2B42390);
            MEM64((this + 0x108) + 0x8) = *(0x2B423A0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1ED616C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
