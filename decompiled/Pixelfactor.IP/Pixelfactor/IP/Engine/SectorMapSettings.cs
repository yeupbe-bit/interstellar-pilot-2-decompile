// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1382
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SectorMapSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float UnimportantZoomLevel; // 0x18
        public float GridLineSpacing; // 0x1C

        // ---- Methods ----

        // RVA: 0x1FD6A08 Offset: 0x1FD6A08
        public void .ctor()
        {
            this.UnimportantZoomLevel = *(0x2B43158);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
