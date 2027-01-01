// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1650
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class ComponentDamageEffectSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float DamagedPowerGeneratorMaxAffect; // 0x18
        public float DamagedTurretChargeRateEffect; // 0x1C
        public float DamagedCapacitorChargeMaxAffect; // 0x20
        public float DamagedShieldRechargeAffect; // 0x24
        public float DamagedEngineWastedEnergyEffect; // 0x28
        public float DamagedEngineMaxPowerDrawEffect; // 0x2C

        // ---- Methods ----

        // RVA: 0x2025E48 Offset: 0x2025E48
        public void .ctor()
        {
            this.DamagedPowerGeneratorMaxAffect = *(0x2B43B80);
            this.DamagedEngineWastedEnergyEffect = 0x3e80;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
