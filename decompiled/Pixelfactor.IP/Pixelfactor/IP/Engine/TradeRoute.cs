// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1395
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class TradeRoute
    {
        // ---- Fields ----
        public CargoTrader BuyLocation; // 0x10
        public CargoClass CargoClass; // 0x18
        public float EstimatedTotalProfit; // 0x20
        public int JumpDistance; // 0x24
        public float ProfitPerOneVolumeUnit; // 0x28
        public float ProfitPerUnit; // 0x2C
        public CargoTrader SellLocation; // 0x30
        public int UnitsAvailable; // 0x38

        // ---- Methods ----

        // RVA: 0x1FDB88C Offset: 0x1FDB88C
        public override string ToString()
        {
            if ((*(0x3B0B30B) & 1) != 0) {
                x19 = this;
                x20 = &slot("[TradeRoute Cargo: {0} BuyLoc: {1} SellLoc: {2}]" /* string literal */);
                goto L_1FDB8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("[TradeRoute Cargo: {0} BuyLoc: {1} SellLoc: {2}]" /* string literal */);
            *(0x3B0B30B) = 1;
            x20 = &slot("[TradeRoute Cargo: {0} BuyLoc: {1} SellLoc: {2}]" /* string literal */);
            L_1FDB8C0:
            return System.String.Format(MEM64(x20), this.CargoClass, this.BuyLocation, this.SellLocation); // tail call
        }

        // RVA: 0x1FDB8DC Offset: 0x1FDB8DC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
