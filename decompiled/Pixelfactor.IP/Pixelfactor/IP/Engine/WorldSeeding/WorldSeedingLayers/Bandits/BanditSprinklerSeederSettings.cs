// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits
// TypeDefIndex: 1551
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits
{
    public class BanditSprinklerSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinSectorDistanceMultiplier; // 0x18
        public float MaxSectorDistanceMultiplier; // 0x1C
        public FactionSpawnerSpawnType BanditsSpawnType; // 0x20
        public float MinShipCombatRating; // 0x28
        public float MaxShipCombatRating; // 0x2C
        public float ShipCombatRatingPower; // 0x30
        public int MinShipCount; // 0x34
        public int MaxShipCount; // 0x38
        public float ShipCountPower; // 0x3C
        public float ProbabilityOfSpawnMultiplierMin; // 0x40
        public float ProbabilityOfSpawnMultiplierMax; // 0x44
        public float ProbabilityOfBounty; // 0x48
        public float ProbabilityOfBountyKnownPosition; // 0x4C
        public bool ManualHostileWithAll; // 0x50

        // ---- Methods ----

        // RVA: 0x200F648 Offset: 0x200F648
        public void .ctor()
        {
            this.MinSectorDistanceMultiplier = *(0x2B43800);
            this.ShipCombatRatingPower = 0x40000000;
            this.MinShipCombatRating = *(0x2B43808);
            this.MinShipCount = *(0x2B43810);
            this.ShipCountPower = *(0x2B43840);
            this.ProbabilityOfBountyKnownPosition = 0x3f000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
