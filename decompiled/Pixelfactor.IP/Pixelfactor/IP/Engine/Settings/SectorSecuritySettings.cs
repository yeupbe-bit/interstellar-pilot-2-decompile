// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1671
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class SectorSecuritySettings : MonoBehaviour
    {
        // ---- Fields ----
        public float CombatRatingToSecurityLevelMultiplier; // 0x18

        // ---- Methods ----

        // RVA: 0x2026294 Offset: 0x2026294
        public void .ctor()
        {
            this.CombatRatingToSecurityLevelMultiplier = 0x3cf5;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
