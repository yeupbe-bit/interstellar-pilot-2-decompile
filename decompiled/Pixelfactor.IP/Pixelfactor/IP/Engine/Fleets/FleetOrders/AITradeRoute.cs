// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1800
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class AITradeRoute
    {
        // ---- Fields ----
        public CargoTrader BuyLocation; // 0x10
        public float BuyPriceMultiplier; // 0x18
        public CargoClass CargoClass; // 0x20
        public CargoTrader SellLocation; // 0x28
        public float SellPriceMultiplier; // 0x30
        public float EstimatedProfit; // 0x34
        public int EstimatedQuantity; // 0x38

        // ---- Methods ----

        // RVA: 0x2081528 Offset: 0x2081528
        public override string ToString()
        {
            if ((*(0x3B0B78E) & 1) != 0) {
                x19 = this;
                x20 = &slot("[TradeRoute Cargo: {0} BuyLoc: {1} SellLoc: {2}]" /* string literal */);
                goto L_208155C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("[TradeRoute Cargo: {0} BuyLoc: {1} SellLoc: {2}]" /* string literal */);
            *(0x3B0B78E) = 1;
            x20 = &slot("[TradeRoute Cargo: {0} BuyLoc: {1} SellLoc: {2}]" /* string literal */);
            L_208155C:
            return System.String.Format(MEM64(x20), this.CargoClass, this.BuyLocation, this.SellLocation); // tail call
        }

        // RVA: 0x2081578 Offset: 0x2081578
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
