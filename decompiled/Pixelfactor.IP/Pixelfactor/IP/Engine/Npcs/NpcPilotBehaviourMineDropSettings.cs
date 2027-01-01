// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Npcs
// TypeDefIndex: 1739
// ============================================================================
namespace Pixelfactor.IP.Engine.Npcs
{
    public class NpcPilotBehaviourMineDropSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float TargetDistanceMultiplierUpper; // 0x18
        public float TargetDistanceMultiplierLower; // 0x1C
        public float AvoidDamageDistanceMultiplierLower; // 0x20
        public float AvoidDamageDistanceMultiplierUpper; // 0x24
        public bool AIActivePilotMineCheckFriendlies; // 0x28
        public float AIActivePilotMineDropMinFriendlyDistMultiplier; // 0x2C

        // ---- Methods ----

        // RVA: 0x2069AD4 Offset: 0x2069AD4
        public void .ctor()
        {
            this.AIActivePilotMineCheckFriendlies = 1;
            this.TargetDistanceMultiplierUpper = *(0x2B43F00);
            this.AIActivePilotMineDropMinFriendlyDistMultiplier = 0x40400000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
