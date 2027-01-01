// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1333
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class NpcPilotBehaviourSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinAttackRunDistance; // 0x18
        public NpcPilotBehaviourCombatSettings CombatSettings; // 0x20
        public float MinWeaponFireCooldownTime; // 0x28
        public float MaxWeaponFireCooldownTime; // 0x2C
        public float MinUndockComponentUseCooldownTime; // 0x30
        public float MaxUndockComponentUseCooldownTime; // 0x34
        public float RequirePathfindThresholdDistance; // 0x38
        public float PathfindFrequency; // 0x3C

        // ---- Methods ----

        // RVA: 0x1FBAF9C Offset: 0x1FBAF9C
        public void .ctor()
        {
            this.MinAttackRunDistance = 0x42c80000;
            this.MinWeaponFireCooldownTime = *(0x2B42E80);
            this.RequirePathfindThresholdDistance = 0x41f04080;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
