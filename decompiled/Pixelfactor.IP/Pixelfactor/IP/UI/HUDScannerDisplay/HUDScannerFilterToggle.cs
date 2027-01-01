// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 897
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public class HUDScannerFilterToggle : MonoBehaviour
    {
        // ---- Fields ----
        public HUDScannerFilterType HUDScannerFilterType; // 0x18
        public Toggle Toggle; // 0x20
        public GameObject AvailableObject; // 0x28

        // ---- Methods ----

        // RVA: 0x1EB6940 Offset: 0x1EB6940
        public void .ctor()
        {
            this.HUDScannerFilterType = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
