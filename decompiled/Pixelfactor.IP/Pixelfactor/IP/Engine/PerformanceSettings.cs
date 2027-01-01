// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1381
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PerformanceSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinNpcCargoCollectorCheckInterval; // 0x18
        public float MaxNpcCargoCollectorCheckInterval; // 0x1C
        public ThrusterDrawDistanceSettings ThrusterDrawDistanceSettings; // 0x20
        public float NpcTargetScanActiveFrequency; // 0x28
        public float NpcTargetScanInactiveFrequency; // 0x2C
        public float NpcTargetScanProcessedUnitsPerSecond; // 0x30
        public float PassengerManagerTimeBetweenReplenish; // 0x34
        public float AITradeSearchSearchesPerSecond; // 0x38
        public float AIBountyHunterSearchSearchesPerSecond; // 0x3C
        public float AITradeSearchSearchesPerSecondPlayer; // 0x40
        public float AICargoSearchSearchesPerSecond; // 0x44
        public float AICargoSearchSearchesPerSecondPlayer; // 0x48
        public float PreferredTimeBetweenUnitUpdates; // 0x4C
        public float PreferredTimeBetweenGroupUpdates; // 0x50
        public bool CreateImpactParticles; // 0x54
        public bool ShowDamageEffects; // 0x55
        public bool ShowShieldHitEffects; // 0x56
        public float UnitRollMaxDistance; // 0x58
        public float AIActivePilotMineCalcInterval; // 0x5C
        public float MaxShieldHitDist; // 0x60
        public float UnitTrailsDrawLowerDist; // 0x64
        public float UnitTrailsDrawUpperDist; // 0x68
        public float FactionAIUpdateInterval; // 0x6C
        public int FactionIntelMaxScansProcessedPerSecond; // 0x70
        public float FactionIntelScanInterval; // 0x74
        public int MaxHeatmapCellsUpdatedPerSecond; // 0x78
        public float HeatmapDissipationUpdateFrequency; // 0x7C
        public float EmpireAIExpansionSearchItemsPerSecond; // 0x80
        public float PassengerGroupDestinationSearchItemsPerSecond; // 0x84
        public float FactionTraderTargetCacheMaxAge; // 0x88
        public bool DisableCollidersInActiveSector; // 0x8C
        public float DisableCollidersInActiveSectorLowerDistance; // 0x90
        public float DisableCollidersInActiveSectorUpperDistance; // 0x94
        public float NpcPilotTargetScoresPerSecond; // 0x98
        public float AutoTurretTargetScoresPerSecond; // 0x9C
        public int AIMineSearchSearchesPerSecond; // 0xA0
        public float LightingFxMaxCameraDistanceMultiplier; // 0xA4
        public float EjectedCargoPhysicsMaxRangeFromCamera; // 0xA8
        public float CountermeasureParticlesMaxDistance; // 0xAC

        // ---- Methods ----

        // RVA: 0x1FD6954 Offset: 0x1FD6954
        public void .ctor()
        {
            this.MinNpcCargoCollectorCheckInterval = *(0x2B43140);
            this.PreferredTimeBetweenGroupUpdates = 0x40400000;
            this.CreateImpactParticles = 0x101;
            this.NpcTargetScanActiveFrequency = *(0x2B43320);
            this.UnitTrailsDrawUpperDist = 0x42c84040;
            this.FactionIntelMaxScansProcessedPerSecond = 0x4000;
            this.AITradeSearchSearchesPerSecond = *(0x2B43330);
            this.UnitRollMaxDistance = *(0x2B43340);
            this.HeatmapDissipationUpdateFrequency = *(0x2B43350);
            this.MaxHeatmapCellsUpdatedPerSecond = 10;
            this.DisableCollidersInActiveSectorLowerDistance = *(0x2B43148);
            this.NpcPilotTargetScoresPerSecond = ?;
            this.AICargoSearchSearchesPerSecondPlayer = 0x42f04040;
            this.ShowShieldHitEffects = 1;
            this.DisableCollidersInActiveSector = 1;
            this.AIMineSearchSearchesPerSecond = 0x1e;
            this.LightingFxMaxCameraDistanceMultiplier = *(0x2B43150);
            this.CountermeasureParticlesMaxDistance = 0x447a0000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
