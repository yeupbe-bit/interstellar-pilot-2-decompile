// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleets
// TypeDefIndex: 1530
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleets
{
    public class OrderFleetsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float ProbabilityOfOrderingOnSeed; // 0x18

        // ---- Methods ----

        // RVA: 0x20092C4 Offset: 0x20092C4
        public void .ctor()
        {
            this.ProbabilityOfOrderingOnSeed = 0x3f66;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
