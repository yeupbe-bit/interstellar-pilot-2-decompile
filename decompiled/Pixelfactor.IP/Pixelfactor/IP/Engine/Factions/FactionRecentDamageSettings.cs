// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1994
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionRecentDamageSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float RecentAttacksThreshold; // 0x18
        public float RecentAttacksOpinionAddition; // 0x1C
        public float RecentAttacksAgressionFactor; // 0x20
        public float RecentAttacksDamageScale; // 0x24
        public float OpinionChangeBasedOnRecentDamage; // 0x28
        public float RecentAttacksDissipationRatePerSecond; // 0x2C
        public float RecentAttacksMaxValue; // 0x30
        public float RecentAttacksDissipationChkRate; // 0x34
        public float RecentAttacksTimeBeforeDissipation; // 0x38
        public float RecentAttacksExistingDamageFactor; // 0x3C
        public float MinDamageReceivedPerDestroyedUnit; // 0x40
        public float MaxDamageReceivedPerDestroyedUnit; // 0x44
        public float DestroyedUnitReferenceCreditsValue; // 0x48
        public float DamageReceivedPerKilledPerson; // 0x4C
        public float StolenCargoDamageConversion; // 0x50
        public float StolenCargoBaseDamage; // 0x54
        public DamageDirectType StolenCargoDamageType; // 0x58
        public bool ShipScanDamageEnabled; // 0x5C
        public float ClaimingSameUnitMaxDamage; // 0x60
        public float ScannedShipMaxDamage; // 0x64
        public float ScannedShipDamageMinAggression; // 0x68
        public float ScannedShipDamageMaxOpinion; // 0x6C
        public float IndirectDamageMultiplier; // 0x70
        public float NpcFactionIndirectDamageMultiplier; // 0x74
        public float MinDamagePerAttack; // 0x78

        // ---- Methods ----

        // RVA: 0x20FE75C Offset: 0x20FE75C
        public void .ctor()
        {
            this.RecentAttacksThreshold = *(0x2B44AD0);
            this.ShipScanDamageEnabled = 1;
            this.DestroyedUnitReferenceCreditsValue = *(0x2B44B00);
            this.IndirectDamageMultiplier = 0x3e803c23;
            this.OpinionChangeBasedOnRecentDamage = *(0x2B44AE0);
            this.RecentAttacksTimeBeforeDissipation = *(0x2B44AF0);
            this.ClaimingSameUnitMaxDamage = *(0x2B44B10);
            this.MinDamagePerAttack = 0x41200000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
