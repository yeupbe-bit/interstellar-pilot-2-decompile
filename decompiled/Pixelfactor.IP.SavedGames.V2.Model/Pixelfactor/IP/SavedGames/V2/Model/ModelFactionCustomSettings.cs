// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9880
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionCustomSettings
    {
        // ---- Fields ----
        private bool <BuildStations>k__BackingField; // 0x10
        private bool <BuildShips>k__BackingField; // 0x11
        private bool <RepairShips>k__BackingField; // 0x12
        private bool <UpgradeShips>k__BackingField; // 0x13
        private bool <UpgradeStations>k__BackingField; // 0x14
        private int <RepairMinCreditsBeforeRepair>k__BackingField; // 0x18
        private float <PreferenceToPlaceBounty>k__BackingField; // 0x1C
        private float <LargeShipPreference>k__BackingField; // 0x20
        private float <CloakShipPreference>k__BackingField; // 0x24
        private int <DailyIncome>k__BackingField; // 0x28
        private bool <HostileWithAll>k__BackingField; // 0x2C
        private int <MinFleetUnitCount>k__BackingField; // 0x30
        private int <MaxFleetUnitCount>k__BackingField; // 0x34
        private float <OffensiveStance>k__BackingField; // 0x38
        private bool <AllowOtherFactionToUseDocks>k__BackingField; // 0x3C
        private float <PreferenceToBuildTurrets>k__BackingField; // 0x40
        private float <PreferenceToBuildStations>k__BackingField; // 0x44
        private bool <IgnoreStationCreditsReserve>k__BackingField; // 0x48
        private GenderChoice <PilotGender>k__BackingField; // 0x4C
        private int <MaxJumpDistanceFromHomeSector>k__BackingField; // 0x50
        private int <MaxStationBuildDistanceFromHomeSector>k__BackingField; // 0x54
        private int <FixedShipCount>k__BackingField; // 0x58
        private float <SectorControlLikelihood>k__BackingField; // 0x5C
        private float <PreferenceToHaveAmmo>k__BackingField; // 0x60

        // ---- Methods ----

        // RVA: 0x1E5A458 Offset: 0x1E5A458
        public bool get_BuildStations()
        {
            return this.<BuildStations>k__BackingField;
        }

        // RVA: 0x1E5A460 Offset: 0x1E5A460
        public void set_BuildStations(bool value)
        {
            this.<BuildStations>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A46C Offset: 0x1E5A46C
        public bool get_BuildShips()
        {
            return this.<BuildShips>k__BackingField;
        }

        // RVA: 0x1E5A474 Offset: 0x1E5A474
        public void set_BuildShips(bool value)
        {
            this.<BuildShips>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A480 Offset: 0x1E5A480
        public bool get_RepairShips()
        {
            return this.<RepairShips>k__BackingField;
        }

        // RVA: 0x1E5A488 Offset: 0x1E5A488
        public void set_RepairShips(bool value)
        {
            this.<RepairShips>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A494 Offset: 0x1E5A494
        public bool get_UpgradeShips()
        {
            return this.<UpgradeShips>k__BackingField;
        }

        // RVA: 0x1E5A49C Offset: 0x1E5A49C
        public void set_UpgradeShips(bool value)
        {
            this.<UpgradeShips>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A4A8 Offset: 0x1E5A4A8
        public bool get_UpgradeStations()
        {
            return this.<UpgradeStations>k__BackingField;
        }

        // RVA: 0x1E5A4B0 Offset: 0x1E5A4B0
        public void set_UpgradeStations(bool value)
        {
            this.<UpgradeStations>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A4BC Offset: 0x1E5A4BC
        public int get_RepairMinCreditsBeforeRepair()
        {
            return this.<RepairMinCreditsBeforeRepair>k__BackingField;
        }

        // RVA: 0x1E5A4C4 Offset: 0x1E5A4C4
        public void set_RepairMinCreditsBeforeRepair(int value)
        {
            this.<RepairMinCreditsBeforeRepair>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A4CC Offset: 0x1E5A4CC
        public float get_PreferenceToPlaceBounty()
        {
            return this;
        }

        // RVA: 0x1E5A4D4 Offset: 0x1E5A4D4
        public void set_PreferenceToPlaceBounty(float value)
        {
            this.<PreferenceToPlaceBounty>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A4DC Offset: 0x1E5A4DC
        public float get_LargeShipPreference()
        {
            return this;
        }

        // RVA: 0x1E5A4E4 Offset: 0x1E5A4E4
        public void set_LargeShipPreference(float value)
        {
            this.<LargeShipPreference>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A4EC Offset: 0x1E5A4EC
        public float get_CloakShipPreference()
        {
            return this;
        }

        // RVA: 0x1E5A4F4 Offset: 0x1E5A4F4
        public void set_CloakShipPreference(float value)
        {
            this.<CloakShipPreference>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A4FC Offset: 0x1E5A4FC
        public int get_DailyIncome()
        {
            return this.<DailyIncome>k__BackingField;
        }

        // RVA: 0x1E5A504 Offset: 0x1E5A504
        public void set_DailyIncome(int value)
        {
            this.<DailyIncome>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A50C Offset: 0x1E5A50C
        public bool get_HostileWithAll()
        {
            return this.<HostileWithAll>k__BackingField;
        }

        // RVA: 0x1E5A514 Offset: 0x1E5A514
        public void set_HostileWithAll(bool value)
        {
            this.<HostileWithAll>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A520 Offset: 0x1E5A520
        public int get_MinFleetUnitCount()
        {
            return this.<MinFleetUnitCount>k__BackingField;
        }

        // RVA: 0x1E5A528 Offset: 0x1E5A528
        public void set_MinFleetUnitCount(int value)
        {
            this.<MinFleetUnitCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A530 Offset: 0x1E5A530
        public int get_MaxFleetUnitCount()
        {
            return this.<MaxFleetUnitCount>k__BackingField;
        }

        // RVA: 0x1E5A538 Offset: 0x1E5A538
        public void set_MaxFleetUnitCount(int value)
        {
            this.<MaxFleetUnitCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A540 Offset: 0x1E5A540
        public float get_OffensiveStance()
        {
            return this;
        }

        // RVA: 0x1E5A548 Offset: 0x1E5A548
        public void set_OffensiveStance(float value)
        {
            this.<OffensiveStance>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A550 Offset: 0x1E5A550
        public bool get_AllowOtherFactionToUseDocks()
        {
            return this.<AllowOtherFactionToUseDocks>k__BackingField;
        }

        // RVA: 0x1E5A558 Offset: 0x1E5A558
        public void set_AllowOtherFactionToUseDocks(bool value)
        {
            this.<AllowOtherFactionToUseDocks>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A564 Offset: 0x1E5A564
        public float get_PreferenceToBuildTurrets()
        {
            return this;
        }

        // RVA: 0x1E5A56C Offset: 0x1E5A56C
        public void set_PreferenceToBuildTurrets(float value)
        {
            this.<PreferenceToBuildTurrets>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A574 Offset: 0x1E5A574
        public float get_PreferenceToBuildStations()
        {
            return this;
        }

        // RVA: 0x1E5A57C Offset: 0x1E5A57C
        public void set_PreferenceToBuildStations(float value)
        {
            this.<PreferenceToBuildStations>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A584 Offset: 0x1E5A584
        public bool get_IgnoreStationCreditsReserve()
        {
            return this.<IgnoreStationCreditsReserve>k__BackingField;
        }

        // RVA: 0x1E5A58C Offset: 0x1E5A58C
        public void set_IgnoreStationCreditsReserve(bool value)
        {
            this.<IgnoreStationCreditsReserve>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A598 Offset: 0x1E5A598
        public GenderChoice get_PilotGender()
        {
            return this.<PilotGender>k__BackingField;
        }

        // RVA: 0x1E5A5A0 Offset: 0x1E5A5A0
        public void set_PilotGender(GenderChoice value)
        {
            this.<PilotGender>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A5A8 Offset: 0x1E5A5A8
        public int get_MaxJumpDistanceFromHomeSector()
        {
            return this.<MaxJumpDistanceFromHomeSector>k__BackingField;
        }

        // RVA: 0x1E5A5B0 Offset: 0x1E5A5B0
        public void set_MaxJumpDistanceFromHomeSector(int value)
        {
            this.<MaxJumpDistanceFromHomeSector>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A5B8 Offset: 0x1E5A5B8
        public int get_MaxStationBuildDistanceFromHomeSector()
        {
            return this.<MaxStationBuildDistanceFromHomeSector>k__BackingField;
        }

        // RVA: 0x1E5A5C0 Offset: 0x1E5A5C0
        public void set_MaxStationBuildDistanceFromHomeSector(int value)
        {
            this.<MaxStationBuildDistanceFromHomeSector>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A5C8 Offset: 0x1E5A5C8
        public int get_FixedShipCount()
        {
            return this.<FixedShipCount>k__BackingField;
        }

        // RVA: 0x1E5A5D0 Offset: 0x1E5A5D0
        public void set_FixedShipCount(int value)
        {
            this.<FixedShipCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A5D8 Offset: 0x1E5A5D8
        public float get_SectorControlLikelihood()
        {
            return this;
        }

        // RVA: 0x1E5A5E0 Offset: 0x1E5A5E0
        public void set_SectorControlLikelihood(float value)
        {
            this.<SectorControlLikelihood>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A5E8 Offset: 0x1E5A5E8
        public float get_PreferenceToHaveAmmo()
        {
            return this;
        }

        // RVA: 0x1E5A5F0 Offset: 0x1E5A5F0
        public void set_PreferenceToHaveAmmo(float value)
        {
            this.<PreferenceToHaveAmmo>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A5F8 Offset: 0x1E5A5F8
        public void .ctor()
        {
            this.<UpgradeStations>k__BackingField = 0x1010101;
            this.<BuildStations>k__BackingField = 0x1010101;
            this.<MaxJumpDistanceFromHomeSector>k__BackingField = f0;
            this.<FixedShipCount>k__BackingField = -1;
            this.<PreferenceToHaveAmmo>k__BackingField = 0x3f000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
