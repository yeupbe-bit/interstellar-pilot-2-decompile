// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1482
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionIntelSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MaxDiscoveryDistance; // 0x18
        public int MinWormholeDiscoveryDistance; // 0x1C
        public float ProbabilityOfDiscoveringOtherFaction; // 0x20
        public float StationProbability; // 0x24
        public float CargoProbability; // 0x28
        public float WormholeDiscoveryCost; // 0x2C
        public float WormholeEntryCost; // 0x30
        public float MinBaseStaticIntel; // 0x34
        public float MaxBaseStaticIntel; // 0x38
        public float BaseStaticIntelPower; // 0x3C
        public float MinBaseNonStaticIntel; // 0x40
        public float MaxBaseNonStaticIntel; // 0x44
        public float BaseNonStaticIntelPower; // 0x48
        public float FreelancerIntelMultiplier; // 0x4C
        public float MaxStaticIntelSectorRandomness; // 0x50

        // ---- Methods ----

        // RVA: 0x1FFA410 Offset: 0x1FFA410
        public void .ctor()
        {
            this.MaxDiscoveryDistance = *(0x2B43630);
            this.ProbabilityOfDiscoveringOtherFaction = *(0x2B435C0);
            this.CargoProbability = *(0x2B435D0);
            this.MinBaseNonStaticIntel = *(0x2B435E0);
            this.MaxStaticIntelSectorRandomness = 0x41200000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
