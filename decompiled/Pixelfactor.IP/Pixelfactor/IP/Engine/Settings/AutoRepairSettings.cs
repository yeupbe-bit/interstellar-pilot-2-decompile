// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1646
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class AutoRepairSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float AutoRepairHealthPointsRestored; // 0x18
        public float AutoRepairComponentHealthPointsRestored; // 0x1C

        // ---- Methods ----

        // RVA: 0x2025CD0 Offset: 0x2025CD0
        public void .ctor()
        {
            this.AutoRepairHealthPointsRestored = f0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
