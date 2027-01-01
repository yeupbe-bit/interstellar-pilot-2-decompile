// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes
// TypeDefIndex: 1515
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes
{
    public class UnstableWormholeSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float UnstableWormholeToSectorRatio; // 0x18
        public UnitClass WormholeUnitClass; // 0x20
        public float MinGateDistanceMultiplier; // 0x28
        public float MaxGateDistanceMultiplier; // 0x2C
        public float MinDistanceFromOtherWormholesAndStations; // 0x30
        public int MinDesignationRandomValue; // 0x34
        public int MaxDesignationRandomValue; // 0x38
        public float ProbabilityOfGreekAlphabetSuffix; // 0x3C

        // ---- Methods ----

        // RVA: 0x20062FC Offset: 0x20062FC
        public void .ctor()
        {
            this.UnstableWormholeToSectorRatio = 0x3e4c;
            this.MinDistanceFromOtherWormholesAndStations = 0x44480000;
            this.MinGateDistanceMultiplier = *(0x2B437E0);
            this.MinDesignationRandomValue = *(0x2B437E8);
            this.ProbabilityOfGreekAlphabetSuffix = 0x3f33;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
