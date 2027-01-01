// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter
// TypeDefIndex: 1555
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter
{
    public class AsteroidDepleterSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float DestructionDistanceThreshold; // 0x18
        public float DepletionDistanceThresholdLower; // 0x1C
        public float DepletionDistanceThresholdUpper; // 0x20
        public float MinDepletionPercentage; // 0x24
        public float MaxDepletionPercentage; // 0x28
        public float DepletionPercentagePower; // 0x2C

        // ---- Methods ----

        // RVA: 0x20109C4 Offset: 0x20109C4
        public void .ctor()
        {
            this.DestructionDistanceThreshold = *(0x2B43860);
            this.MaxDepletionPercentage = 0x3f004000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
