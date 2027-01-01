// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.TraderHeatmap
// TypeDefIndex: 1636
// ============================================================================
namespace Pixelfactor.IP.Engine.TraderHeatmap
{
    public class TraderHeatmapSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MaxTargetsPerSector; // 0x18

        // ---- Methods ----

        // RVA: 0x2025780 Offset: 0x2025780
        public void .ctor()
        {
            this.MaxTargetsPerSector = 4;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
