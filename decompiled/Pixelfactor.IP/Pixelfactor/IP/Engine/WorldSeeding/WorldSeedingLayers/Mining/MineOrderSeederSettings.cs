// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining
// TypeDefIndex: 1537
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining
{
    public class MineOrderSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float ProbabilityOfSellingCargo; // 0x18
        public float MinFreeCargoSpaceUsage; // 0x1C
        public float MaxFreeCargoSpaceUsage; // 0x20

        // ---- Methods ----

        // RVA: 0x200B7E0 Offset: 0x200B7E0
        public void .ctor()
        {
            this.MaxFreeCargoSpaceUsage = 0x3f800000;
            this.ProbabilityOfSellingCargo = *(0x2B437F0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
