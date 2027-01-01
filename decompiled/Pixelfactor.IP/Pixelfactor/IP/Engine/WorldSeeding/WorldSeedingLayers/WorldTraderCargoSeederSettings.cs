// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1447
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class WorldTraderCargoSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float ProbabilityOfSurplusCargo; // 0x18
        public float SurplusCargoMultiplier; // 0x1C
        public float InitialTraderCargoMaxStockMultiplier; // 0x20
        public float InitialTraderCargoMinStockMultiplier; // 0x24
        public float InitialTraderCargoPowerMin; // 0x28
        public float InitialTraderCargoPowerMax; // 0x2C
        public float InitialTraderCargoPower01; // 0x30
        public float CargoRarityMultiplier; // 0x34
        public float DefaultCargoPowerMultiplier; // 0x38
        public float ConsumerCargoPowerMultiplier; // 0x3C
        public float ProducerCargoPowerMultiplier; // 0x40
        public float GeneralCargoPowerMultiplier; // 0x44

        // ---- Methods ----

        // RVA: 0x1FEC184 Offset: 0x1FEC184
        public void .ctor()
        {
            this.InitialTraderCargoPowerMin = ?;
            this.ProbabilityOfSurplusCargo = *(0x2B43550);
            this.DefaultCargoPowerMultiplier = *(0x2B43560);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
