// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1280
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FactionSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float TimeBetweenExpansionSearches; // 0x18
        public FactionRelationSettings FactionRelationSettings; // 0x20
        public FactionRecentDamageSettings FactionRecentDamageSettings; // 0x28
        public FactionWarDeclarationSettings FactionWarDeclarationSettings; // 0x30
        public float BanditsHostileVirtueThreshold; // 0x38
        public FactionShipBuildSettings ShipBuildSettings; // 0x40
        public FactionAIPatrolSettings AIPatrolSettings; // 0x48
        public float ProbabilityOfDistressCall; // 0x50
        public float ProbabilityOfDistressCallGoingToPlayer; // 0x54
        public int FactionRetireNotificationMinHighestNetWorth; // 0x58
        public float FactionRetireMaxTimeWithNoUnitsBuilt; // 0x5C
        public double FactionRetireMinFactionAge; // 0x60
        public float MinAIBuildUnitsInterval; // 0x68
        public float MaxAIBuildUnitsInterval; // 0x6C
        public float TradeOpinionChangePerMillionCr; // 0x70
        public float OpinionChangeBasedOnRecentDamage; // 0x74
        public float MaxHostilityCoolDownTime; // 0x78
        public float MinHostilityCoolDownTime; // 0x7C
        public float HostilityCoolDownTimePower; // 0x80
        public float HostilityCoolDownTimeAggressionPower; // 0x84
        public float OpinionRolloverScale; // 0x88
        public float InCombatFriendlyFireDamageMultiplier; // 0x8C
        public float AssistedDamageOpinionEffect; // 0x90
        public float AIOrderCooldownTime; // 0x94
        public float MinOpinionChangeOnMakePeace; // 0x98
        public float MaxOpinionChangeOnMakePeace; // 0x9C
        public float TaxedTradeValueMultiplierForOpinionChange; // 0xA0

        // ---- Methods ----

        // RVA: 0x1F74160 Offset: 0x1F74160
        public void .ctor()
        {
            this.TimeBetweenExpansionSearches = 0x43700000;
            this.ProbabilityOfDistressCall = *(0x2B42B90);
            this.BanditsHostileVirtueThreshold = 0x3eb3;
            this.MinAIBuildUnitsInterval = *(0x2B42BC0);
            this.FactionRetireNotificationMinHighestNetWorth = 0x4416;
            this.MaxHostilityCoolDownTime = *(0x2B42BD0);
            this.OpinionRolloverScale = 0x3e803f00;
            this.AssistedDamageOpinionEffect = *(0x2B42BE0);
            this.TaxedTradeValueMultiplierForOpinionChange = 0x3e800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
