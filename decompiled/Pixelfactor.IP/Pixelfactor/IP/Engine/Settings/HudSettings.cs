// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1660
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class HudSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool ShowTargetBracketsForProjectiles; // 0x18
        public float AutoPickTargetMaxRange; // 0x1C
        public float SectorMapScanRangeRange; // 0x20

        // ---- Methods ----

        // RVA: 0x2026140 Offset: 0x2026140
        public void .ctor()
        {
            this.AutoPickTargetMaxRange = *(0x2B43B18);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
