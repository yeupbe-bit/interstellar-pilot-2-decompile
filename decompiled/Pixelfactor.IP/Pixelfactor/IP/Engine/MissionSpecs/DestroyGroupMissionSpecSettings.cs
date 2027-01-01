// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionSpecs
// TypeDefIndex: 1757
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionSpecs
{
    public class DestroyGroupMissionSpecSettings : MonoBehaviour
    {
        // ---- Fields ----
        public ModdedUnitSeederSettings ModdedUnitSettings; // 0x18
        public float EnemyShipTypeMultiplier; // 0x20
        public float MaxEnemyNetWorthMultiplier; // 0x24
        public float MinEnemyNetWorthMultiplier; // 0x28
        public float MinPlayerNetWorthBasis; // 0x2C
        public float MinReward; // 0x30
        public float RewardCombatRatingMultiplier; // 0x34

        // ---- Methods ----

        // RVA: 0x2072C74 Offset: 0x2072C74
        public void .ctor()
        {
            this.EnemyShipTypeMultiplier = *(0x2B43F20);
            this.MinReward = 0x43fa44ed;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
