// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Mercenaries
// TypeDefIndex: 1026
// ============================================================================
namespace Pixelfactor.IP.Mercenaries
{
    public class MercenarySettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<MercenaryHireDurationSetting> HireDurationSettings; // 0x18
        public float CombatRatingToHourRateConversion; // 0x20

        // ---- Methods ----

        // RVA: 0x1F02F78 Offset: 0x1F02F78
        public void .ctor()
        {
            this.CombatRatingToHourRateConversion = 0x44fa0000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
