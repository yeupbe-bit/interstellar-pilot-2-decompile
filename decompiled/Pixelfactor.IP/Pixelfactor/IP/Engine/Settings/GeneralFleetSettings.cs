// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1658
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class GeneralFleetSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MinNameLength; // 0x18
        public int MaxNameLength; // 0x1C

        // ---- Methods ----

        // RVA: 0x20260D8 Offset: 0x20260D8
        public void .ctor()
        {
            this.MinNameLength = *(0x2B43B08);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
