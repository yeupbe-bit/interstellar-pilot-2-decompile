// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1498
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class RandomShipDamageSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float SpawnedShipProbabilityOfDamage; // 0x18
        public float SpawnedShipDamageMinDamage; // 0x1C
        public float SpawnedShipDamageMaxDamage; // 0x20
        public float SpawnedShipDamagePower; // 0x24

        // ---- Methods ----

        // RVA: 0x1FFE850 Offset: 0x1FFE850
        public void .ctor()
        {
            this.SpawnedShipProbabilityOfDamage = *(0x2B43600);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
