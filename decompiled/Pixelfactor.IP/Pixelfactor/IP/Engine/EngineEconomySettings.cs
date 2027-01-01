// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1379
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EngineEconomySettings : MonoBehaviour
    {
        // ---- Fields ----
        public float FactionAIMinTradeEfficiency; // 0x18
        public float FactionAITradeEfficiencyPower; // 0x1C
        public float StationMiscTaxRate; // 0x20
        public float StationShipSaleTaxRate; // 0x24
        public int ShipSaleRounding; // 0x28
        public int GeneralRounding; // 0x2C
        public float EquipmentCostMultiplier; // 0x30
        public float MiningMinPower; // 0x34
        public float MiningMaxPower; // 0x38
        public float CargoFactoryBayInputReserve; // 0x3C
        public float CargoFactoryBayOutputReserve; // 0x40
        public float AITradeSearchScorePerMetreTravelled; // 0x44
        public float AITradeEfficiencyMinCostFuzziness; // 0x48
        public float AITradeEfficiencyMaxCostFuzziness; // 0x4C
        public float AITradeSearchMinPriceObscure; // 0x50
        public float AITradeSearchMaxPriceObscure; // 0x54
        public float AITradeSearchHighStockLevelCostDiscount; // 0x58
        public float AITradeSearchHighStockReferenceValue; // 0x5C
        public float AITradeSearchLowStockLevelCostDiscount; // 0x60
        public float AITradeSearchLowStockLevelThreshold; // 0x64
        public float AITradeSearchHighStockLevelThreshold; // 0x68
        public float ClearTraderCachedPricesInterval; // 0x6C
        public bool ApplyGoodRelationsMarkup; // 0x70
        public bool ApplyTraderMarkup; // 0x71
        public float AsteroidYieldQuantityMultiplier; // 0x74
        public float CargoFactoryMaxBuyPrice; // 0x78
        public float CargoFactoryMaxSellPrice; // 0x7C
        public float CargoFactoryMinBuyPrice; // 0x80
        public float CargoFactoryMinSellPrice; // 0x84
        public float CargoFactoryHighStock; // 0x88
        public float CargoFactoryLowStock; // 0x8C
        public float CargoFactoryLowStockMin; // 0x90
        public float CargoFactoryRequiredInputsMultiplier; // 0x94
        public float CargoGoodOpinionMultiplier; // 0x98
        public float CargoGoodOpinionPower; // 0x9C
        public float CargoPriceMultiplierColorAffect; // 0xA0
        public float ConsumerRevenueMultiplier; // 0xA4
        public float ConsumerProductionTimeMultiplier; // 0xA8
        public float PreferredProductionTimeCycle; // 0xAC
        public float ProductionTimePerCredits; // 0xB0
        public bool SetMiscPrices; // 0xB4
        public float TraderInitWithCargoMaxVolume; // 0xB8
        public float TraderInitWithCargoMinVolume; // 0xBC
        public float TraderInitWithCargoProbability; // 0xC0
        public float TraderMarkupUpper; // 0xC4
        public float TraderMarkupLower; // 0xC8
        public bool TrimTraderCargo; // 0xCC
        public float TrimTraderCargoThresholdCargoUsage; // 0xD0
        public float TrimTraderCargoTrimLevel; // 0xD4
        public float RepairCostPerHullPoint; // 0xD8
        public float HullValuePerHullPoint; // 0xDC
        public float TradeIllegalCargoThreshold; // 0xE0
        public float OwnStationTradeScorePercentage; // 0xE4

        // ---- Methods ----

        // RVA: 0x1FD5418 Offset: 0x1FD5418
        public void .ctor()
        {
            this.FactionAIMinTradeEfficiency = *(0x2B42EC0);
            this.ShipSaleRounding = *(0x2B42E60);
            this.EquipmentCostMultiplier = *(0x2B42ED0);
            this.MiningMaxPower = *(0x2B42EE0);
            this.AITradeSearchHighStockLevelCostDiscount = *(0x2B42EF0);
            this.AsteroidYieldQuantityMultiplier = *(0x2B42F00);
            this.CargoFactoryRequiredInputsMultiplier = *(0x2B42F20);
            this.AITradeSearchMinPriceObscure = 0x3f4c;
            this.ConsumerRevenueMultiplier = *(0x2B42F30);
            this.AITradeSearchHighStockLevelThreshold = 0x4120;
            this.TraderInitWithCargoMaxVolume = *(0x2B42F40);
            this.ApplyGoodRelationsMarkup = 0x101;
            this.TrimTraderCargoThresholdCargoUsage = *(0x2B42E68);
            this.TraderMarkupLower = 0x3e4c;
            this.CargoFactoryMinSellPrice = *(0x2B42F10);
            this.TrimTraderCargo = 1;
            this.RepairCostPerHullPoint = *(0x2B42F50);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
