// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1337
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PassengerFareSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int BaseCredits; // 0x18
        public float CreditsPerDistUnit; // 0x1C
        public int Rounding; // 0x20
        public float MaxRandomMultiplier; // 0x24
        public float RandomMultiplierPower; // 0x28
        public float RewardPerPersonMultiplier; // 0x2C
        public float LowSecurityRewardBonusMultiplier; // 0x30
        public float RewardForShipTargetMultiplier; // 0x34

        // ---- Methods ----

        // RVA: 0x1FBB2C8 Offset: 0x1FBB2C8
        public void .ctor()
        {
            this.BaseCredits = 0x3e80;
            this.Rounding = 10;
            this.MaxRandomMultiplier = *(0x2B42E90);
            this.RewardForShipTargetMultiplier = 0x40000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
