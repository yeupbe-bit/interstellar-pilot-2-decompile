// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1657
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class GameplaySettings : MonoBehaviour
    {
        // ---- Fields ----
        public float ComponentUpgradeTimeMultiplier; // 0x18
        public float ClaimTimePerHealthPoint; // 0x1C
        public float ClaimRate; // 0x20
        public float ClaimReverseRate; // 0x24
        public float ClaimMaxDistance; // 0x28
        public float ProbabilityOfAbandonedShipBroadcasted; // 0x2C
        public float CombatEfficiencyChangePerKill; // 0x30
        public float VirtueChangeRateMultiplier; // 0x34
        public float ProbabilityOfFactionAIUpgradingStation; // 0x38
        public float CaptureProbabilityMultiplier; // 0x3C
        public float WeaponsFireSensorRangeChange; // 0x40
        public bool ShieldsUpWhenCloaked; // 0x44
        public bool DecloakWhenReceiveDamage; // 0x45
        public bool DecloakUnitsWhenCollisionDamage; // 0x46
        public bool CanDetectCloakedUnits; // 0x47
        public bool CanTargetCloakedUnits; // 0x48
        public bool NotifyPlayerTargettedByCloakedShip; // 0x49
        public float NotifyPlayerTargettedMaxDistanceToTriggerInCombat; // 0x4C
        public float CargoLifetime; // 0x50
        public float CargoOreLifetime; // 0x54
        public double CargoPlayerEjectedLifetime; // 0x58
        public float CargoBaseHealth; // 0x60
        public float CargoHealthPerVolumeUnit; // 0x64
        public float CargoMaxHealth; // 0x68
        public float GlobalDamageMultiplier; // 0x6C
        public float GlobalHullDamageMultiplier; // 0x70
        public float ProbabilityOfBanditsRandomAttack; // 0x74
        public float ProbabilityOfNonBanditRandomAttack; // 0x78
        public float MinAsteroidHealth; // 0x7C
        public float MaxAsteroidHealth; // 0x80
        public float WormholeEntryScanCooldownTime; // 0x84
        public float SeededStaticIntelMultiplier; // 0x88
        public float MinTimeBeforeFactionSectorExpansion; // 0x8C
        public float MinDamageBeforeNpcShipNeedsRepair; // 0x90
        public float NpcFactionSmallShipRatio; // 0x94
        public float MinTimeBeforeFactionShipBuild; // 0x98
        public float MaxTimeBeforeFactionShipBuild; // 0x9C
        public float LaserInaccuracyMultiplier; // 0xA0
        public float PowerGeneratorRateMultiplier; // 0xA4
        public double TimeBeforeUnitRecapture; // 0xA8
        public float CapturedUnitAutoTurretCooldownTime; // 0xB0
        public float LaserOvershootMultiplier; // 0xB4
        public float ProbabilityCountermeasuresDisruptMissileInactiveSector; // 0xB8
        public float ProbabilityOfMaleNpc; // 0xBC
        public float DismantledStationRefundPercent; // 0xC0
        public float DismantledShipRefundPercent; // 0xC4
        public bool AllowBanditOnBanditAttack; // 0xC8
        public float FleetStrategyAssignment_ScoreFuzziness; // 0xCC
        public float FleetStrategyAssignment_ShipEffectivenessWeight; // 0xD0
        public float FleetStrategyAssignment_FactionStrategyWeight; // 0xD4
        public bool ClearPlayerTargetWhenInvalidInstantly; // 0xD8
        public bool ClearNpcTargetWhenInvalidInstantly; // 0xD9
        public float ExplosionComponentDamageMultiplier; // 0xDC
        public float MinTimeBetweenStationBroadcasts; // 0xE0
        public float FactionIncomeFromCompletedMission; // 0xE4

        // ---- Methods ----

        // RVA: 0x2025FDC Offset: 0x2025FDC
        public void .ctor()
        {
            this.ComponentUpgradeTimeMultiplier = *(0x2B43BC0);
            this.ProbabilityOfFactionAIUpgradingStation = 0x3e4c;
            this.WeaponsFireSensorRangeChange = 0x1010101010144bb;
            this.CanTargetCloakedUnits = 0x1010101;
            this.ClaimMaxDistance = *(0x2B43BD0);
            this.CargoOreLifetime = 0x44160000;
            this.NotifyPlayerTargettedMaxDistanceToTriggerInCombat = *(0x2B43AF0);
            this.CargoPlayerEjectedLifetime = 0xc00000004082;
            this.CargoHealthPerVolumeUnit = *(0x2B43BE0);
            this.CargoBaseHealth = 0x42700000;
            this.ProbabilityOfBanditsRandomAttack = *(0x2B43BF0);
            this.NpcFactionSmallShipRatio = 0x40004334;
            this.MaxTimeBeforeFactionShipBuild = 0x43b40000;
            this.PowerGeneratorRateMultiplier = 0x3fa00000;
            this.WormholeEntryScanCooldownTime = *(0x2B43C00);
            this.TimeBeforeUnitRecapture = 0x405e000000000000;
            this.CapturedUnitAutoTurretCooldownTime = *(0x2B43C10);
            this.DismantledStationRefundPercent = 0x3f803f00;
            this.FleetStrategyAssignment_ScoreFuzziness = *(0x2B43AF8);
            this.FleetStrategyAssignment_FactionStrategyWeight = 0x3e4c;
            this.ExplosionComponentDamageMultiplier = *(0x2B43B00);
            this.FactionIncomeFromCompletedMission = 0x41200000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
