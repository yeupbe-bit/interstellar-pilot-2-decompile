// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1946
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAISettings : MonoBehaviour
    {
        // ---- Fields ----
        public float SectorControlLikelihood; // 0x18
        private HashSet<int> excludedUnitIds; // 0x20
        public FactionAIPatrolSettings PatrolSettings; // 0x28
        public bool IgnoreStationCreditsReserve; // 0x30
        public bool AllowForeignFactionToUseDocks; // 0x31
        public bool RepairShips; // 0x32
        public bool UpgradeShips; // 0x33
        public bool UpgradeStations; // 0x34
        public bool BuildShips; // 0x35
        public bool BuildStations; // 0x36
        public int RepairMinCreditsBeforeRepair; // 0x38
        public float PreferenceToPlaceBounty; // 0x3C
        public float LargeShipPreference; // 0x40
        public float CloakShipPreference; // 0x44
        public int DailyIncome; // 0x48
        public bool HostileWithAll; // 0x4C
        public int MaxGroupUnitCount; // 0x50
        public int MinGroupUnitCount; // 0x54
        public float OffensiveStance; // 0x58
        public float PreferenceToBuildStations; // 0x5C
        public float PreferenceToBuildTurrets; // 0x60
        public int MaxJumpDistanceFromHomeSector; // 0x64
        public GenderChoice PilotGender; // 0x68
        public int FixedShipCount; // 0x6C
        public int MaxStationBuildDistanceFromHomeSector; // 0x70
        public float PreferenceToHaveAmmo; // 0x74

        // ---- Methods ----

        // RVA: 0x20EB968 Offset: 0x20EB968
        public HashSet<int> get_ExcludedUnitIds()
        {
            return this.excludedUnitIds;
        }

        // RVA: 0x20EB970 Offset: 0x20EB970
        public bool get_PreferSingleShip()
        {
            return (this.FixedShipCount == 1 ? 1 : 0);
        }

        // RVA: 0x20EB980 Offset: 0x20EB980
        public bool get_IsGang()
        {
            return (this.FixedShipCount > 1 ? 1 : 0);
        }

        // RVA: 0x20EB990 Offset: 0x20EB990
        public void .ctor()
        {
            if ((*(0x3B0BBAE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_20EB9D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0BBAE) = 1;
            x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_20EB9D0:
            this.SectorControlLikelihood = 0x3d4c;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20EBA74;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.excludedUnitIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.BuildShips = 0x1010101;
            this.AllowForeignFactionToUseDocks = 0x1010101;
            this.RepairMinCreditsBeforeRepair = 0x7d0;
            this.MaxGroupUnitCount = f0;
            this.OffensiveStance = f1;
            this.FixedShipCount = f0;
            this.CloakShipPreference = 0xbe4c;
            this.PreferenceToBuildTurrets = -0xc100;
            this.PreferenceToPlaceBounty = *(0x2B44700);
            this.PreferenceToHaveAmmo = 0x3f000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20EBA74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
