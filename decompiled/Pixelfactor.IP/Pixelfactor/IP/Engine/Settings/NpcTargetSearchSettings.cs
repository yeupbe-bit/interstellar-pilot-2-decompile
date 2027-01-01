// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1667
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class NpcTargetSearchSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float AITargetSearchInFrontScore; // 0x18
        public float AITargetSearchExistingScore; // 0x1C
        public float AITargetSearchDistanceScore; // 0x20
        public float AITargetSearchPositiveDistanceScore; // 0x24
        public float AITargetSearchNegativeDistanceScore; // 0x28
        public float AITargetSearchNegativeScoreLowerDistance; // 0x2C
        public float AITargetSearchNegativeScoreUpperDistance; // 0x30
        public float AITargetSearchTurretScore; // 0x34
        public float AITargetSearchArmedScore; // 0x38
        public float AITargetSearchArmedPilottedScore; // 0x3C
        public float AITargetSearchClassScore; // 0x40
        public float AITargetSearchRecentAttacksBaseScore; // 0x44
        public float AITargetSearchAttackingFleetScore; // 0x48
        public float AITargetSearchAttackingFactionScore; // 0x4C
        public float AITargetSearchScoreRandomness; // 0x50
        public float AITargetSearchLowCombatRatingNegativeScore; // 0x54
        public float InterceptTargetScoreThreshold; // 0x58
        public float AttackTargetScoreThreshold; // 0x5C

        // ---- Methods ----

        // RVA: 0x20261F4 Offset: 0x20261F4
        public void .ctor()
        {
            this.AITargetSearchInFrontScore = *(0x2B43C50);
            this.AITargetSearchNegativeDistanceScore = *(0x2B43C60);
            this.AITargetSearchArmedScore = *(0x2B43C70);
            this.AITargetSearchAttackingFleetScore = *(0x2B43C80);
            this.InterceptTargetScoreThreshold = *(0x2B43B28);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
