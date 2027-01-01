// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings.Performance
// TypeDefIndex: 1679
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings.Performance
{
    public class ThrusterDrawDistanceSetting : MonoBehaviour
    {
        // ---- Fields ----
        public float FarDrawDistance; // 0x18
        public float NearDrawDistance; // 0x1C

        // ---- Methods ----

        // RVA: 0x2026408 Offset: 0x2026408
        public void .ctor()
        {
            this.FarDrawDistance = *(0x2B43B50);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
