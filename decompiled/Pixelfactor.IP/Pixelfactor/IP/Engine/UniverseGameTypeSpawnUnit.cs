// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1427
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UniverseGameTypeSpawnUnit : MonoBehaviour
    {
        // ---- Fields ----
        public float HealthMultiplier; // 0x18
        public UnitClass UnitClass; // 0x20

        // ---- Methods ----

        // RVA: 0x1FE5D28 Offset: 0x1FE5D28
        public void .ctor()
        {
            this.HealthMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
