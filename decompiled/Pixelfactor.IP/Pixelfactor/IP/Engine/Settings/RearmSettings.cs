// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1670
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class RearmSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MaxRearmPriority; // 0x18
        public float EquipmentRequiredThreshold; // 0x1C
        public float EstimatedCostPerCargoUnit; // 0x20
        public float RearmPriorityThreshold; // 0x24

        // ---- Methods ----

        // RVA: 0x2026280 Offset: 0x2026280
        public void .ctor()
        {
            this.MaxRearmPriority = *(0x2B43CB0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
