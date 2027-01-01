// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1069
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DamageType
    {
        // ---- Fields ----
        public float Damage; // 0x10
        public float MiningDamage; // 0x14
        public ShieldDamageType ShieldDamageType; // 0x18
        public float ComponentDamageMultiplier; // 0x1C

        // ---- Methods ----

        // RVA: 0x1F0F088 Offset: 0x1F0F088
        public void .ctor()
        {
            this.ComponentDamageMultiplier = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
