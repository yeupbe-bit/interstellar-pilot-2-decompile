// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1668
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class PassengerGroupSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MaxDestinationJumpDistance; // 0x18
        public float MaxDistancePower; // 0x1C

        // ---- Methods ----

        // RVA: 0x2026238 Offset: 0x2026238
        public void .ctor()
        {
            this.MaxDestinationJumpDistance = 0x4000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
