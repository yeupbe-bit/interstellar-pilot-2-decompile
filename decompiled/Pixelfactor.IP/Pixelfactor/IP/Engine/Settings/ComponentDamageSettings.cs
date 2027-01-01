// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1651
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class ComponentDamageSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float AbsorbtionFromHullHealthPercent; // 0x18
        public float ArmourToDamageAbsorbtionMin; // 0x1C
        public float ArmourToDamageAbsorbtionMax; // 0x20
        public float ArmourAbsorbtionPower; // 0x24
        public float MinDamageToOneComponent; // 0x28
        public float MaxDamageToOneComponent; // 0x2C
        public float DamageToOneComponentPower; // 0x30
        public int MaxIterations; // 0x34
        public float ArmourRatingMultiplier; // 0x38
        public float BaseDamageToComponentDamage; // 0x3C
        public float MinComponentDamagePercent; // 0x40
        public float MaxComponentDamagePercent; // 0x44
        public float ComponentDamagePercentPower; // 0x48

        // ---- Methods ----

        // RVA: 0x2025E6C Offset: 0x2025E6C
        public void .ctor()
        {
            this.MinDamageToOneComponent = 0x3fc0;
            this.DamageToOneComponentPower = 0x4;
            this.AbsorbtionFromHullHealthPercent = *(0x2B43B90);
            this.ArmourRatingMultiplier = *(0x2B43BA0);
            this.ComponentDamagePercentPower = 0x3fc00000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
