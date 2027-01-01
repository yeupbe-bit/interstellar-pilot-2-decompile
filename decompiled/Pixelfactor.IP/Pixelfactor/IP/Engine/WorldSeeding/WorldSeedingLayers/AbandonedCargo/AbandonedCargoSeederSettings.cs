// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo
// TypeDefIndex: 1562
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo
{
    public class AbandonedCargoSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MinCargoTypes; // 0x18
        public int MaxCargoTypes; // 0x1C
        public float CargoTypesCountPower; // 0x20
        public int MinCargoMoneyValue; // 0x24
        public int MaxCargoMoneyValue; // 0x28
        public float CargoMoneyValuePower; // 0x2C
        public List<GasCloudClass> SpawnInGasCloudClasses; // 0x30
        public float ProbabilityOfSpawnInGasCloud; // 0x38
        public float BaseProbability; // 0x3C
        public float LowSecurityProbability; // 0x40
        public float FringeSectorProbability; // 0x44
        public int MaxIterationsPerSector; // 0x48
        public float GateDistanceMultiplierPower; // 0x4C
        public float MaxSectorSecurity; // 0x50
        public float MinDistanceFromOtherShipsAndStations; // 0x54
        public float MaxYPositionOffset; // 0x58
        public float ProbabilityOfStorageLocker; // 0x5C

        // ---- Methods ----

        // RVA: 0x20129B0 Offset: 0x20129B0
        public void .ctor()
        {
            this.LowSecurityProbability = f0;
            this.CargoTypesCountPower = 0x40000000;
            this.MinCargoTypes = *(0x2B43178);
            this.CargoMoneyValuePower = 0x3fc00000;
            this.ProbabilityOfSpawnInGasCloud = 0x3f4c;
            this.MinCargoMoneyValue = *(0x2B43820);
            this.MaxIterationsPerSector = 3;
            this.GateDistanceMultiplierPower = *(0x2B43870);
            this.ProbabilityOfStorageLocker = 0x3e800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
