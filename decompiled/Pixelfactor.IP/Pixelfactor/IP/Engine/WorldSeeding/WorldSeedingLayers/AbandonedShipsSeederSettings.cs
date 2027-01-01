// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1441
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class AbandonedShipsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<GasCloudClass> SpawnInGasCloudClasses; // 0x18
        public float ProbabilityOfSpawnInGasCloud; // 0x20
        public float BaseProbability; // 0x24
        public float LowSecurityProbability; // 0x28
        public float FringeSectorProbability; // 0x2C
        public int MaxIterationsPerSector; // 0x30
        public float MaxShipHealth; // 0x34
        public float MinShipHealth; // 0x38
        public float MinComponentHealth; // 0x3C
        public float MaxComponentHealth; // 0x40
        public float MinShieldHealth; // 0x44
        public float MaxShieldHealth; // 0x48
        public float ProbabilityOfShieldBeingUp; // 0x4C
        public float GateDistanceMultiplierPower; // 0x50
        public float MaxSectorSecurity; // 0x54
        public float MinShipHealthPower; // 0x58
        public float MaxShipHealthPower; // 0x5C
        public float SmallShipFactor; // 0x60
        public float ProbabilityOfAllComponentsOff; // 0x64
        public float ProbabilityOfIndividualComponentsOff; // 0x68
        public float MinDistanceFromOtherShipsAndStations; // 0x6C
        public float ProbabilityOfShipHavingCargo; // 0x70
        public float ProbabilityOfShipHavingEquipment; // 0x74
        public float ProbabilityOfTurretAmmo; // 0x78
        public int MinShipCargoTypes; // 0x7C
        public int MaxShipCargoTypes; // 0x80
        public float CargoTypesCountPower; // 0x84
        public int MinCargoMoneyValue; // 0x88
        public int MaxCargoMoneyValue; // 0x8C
        public float CargoMoneyValuePower; // 0x90
        public float ProbabilityOfAbandonedCargoNearShip; // 0x94

        // ---- Methods ----

        // RVA: 0x1FEA7D8 Offset: 0x1FEA7D8
        public void .ctor()
        {
            this.ProbabilityOfSpawnInGasCloud = 0x3f4c;
            this.MaxIterationsPerSector = 3;
            this.LowSecurityProbability = f0;
            this.MaxShipHealth = *(0x2B43370);
            this.MaxShieldHealth = *(0x2B43380);
            this.ProbabilityOfTurretAmmo = 0x3e4c;
            this.MinShipHealthPower = *(0x2B43390);
            this.ProbabilityOfIndividualComponentsOff = *(0x2B433A0);
            this.MinShipCargoTypes = *(0x2B43178);
            this.CargoTypesCountPower = 0x40000000;
            this.MinCargoMoneyValue = *(0x2B43180);
            this.CargoMoneyValuePower = *(0x2B43188);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
