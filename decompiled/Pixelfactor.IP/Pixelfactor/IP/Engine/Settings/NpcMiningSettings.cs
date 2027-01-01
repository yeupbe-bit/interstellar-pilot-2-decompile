// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1666
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class NpcMiningSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float SearchDistanceFuzzinessPercentage; // 0x18
        public float SearchDistanceFuzzinessPercentagePlayer; // 0x1C
        public float MinFuzziness; // 0x20

        // ---- Methods ----

        // RVA: 0x20261D4 Offset: 0x20261D4
        public void .ctor()
        {
            this.SearchDistanceFuzzinessPercentage = f0;
            this.MinFuzziness = 0x43fa0000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
