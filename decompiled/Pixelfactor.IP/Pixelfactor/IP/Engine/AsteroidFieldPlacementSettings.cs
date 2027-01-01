// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1054
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AsteroidFieldPlacementSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int Count; // 0x18
        public float CountReferenceRadius; // 0x1C
        public float MaxSize; // 0x20
        public float MinSize; // 0x24
        public float SizePower; // 0x28
        public float MaxSizeReferenceAsteroidFieldRadius; // 0x2C
        public float MinSpacing; // 0x30
        public float MinYPosition; // 0x34
        public float MaxPlacementRadiusMultiplier; // 0x38

        // ---- Methods ----

        // RVA: 0x1F07190 Offset: 0x1F07190
        public void .ctor()
        {
            this.Count = 0x14;
            this.CountReferenceRadius = *(0x2B424E0);
            this.MaxSizeReferenceAsteroidFieldRadius = *(0x2B424F0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
