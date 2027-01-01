// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Heatmaps
// TypeDefIndex: 1784
// ============================================================================
namespace Pixelfactor.IP.Engine.Heatmaps
{
    public class HeatmapSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int HeatmapCellSize; // 0x18
        public float MaxCombatRatingReferenceValue; // 0x1C
        public float ThreatDissipationRatePerSecond; // 0x20
        public int NewThreatCellRange; // 0x24
        public float HostileTargetStaleTime; // 0x28

        // ---- Methods ----

        // RVA: 0x207B924 Offset: 0x207B924
        public void .ctor()
        {
            this.HeatmapCellSize = 0x64;
            this.MaxCombatRatingReferenceValue = *(0x2B44168);
            this.NewThreatCellRange = 0x4270;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
