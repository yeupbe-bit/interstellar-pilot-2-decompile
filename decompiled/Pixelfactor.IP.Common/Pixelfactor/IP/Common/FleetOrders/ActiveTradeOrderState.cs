// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common.FleetOrders
// TypeDefIndex: 11502
// ============================================================================
namespace Pixelfactor.IP.Common.FleetOrders
{
    public enum ActiveTradeOrderState
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const ActiveTradeOrderState None = 0;
        public const ActiveTradeOrderState GoBuy = 1;
        public const ActiveTradeOrderState Buying = 2;
        public const ActiveTradeOrderState GoSell = 3;
        public const ActiveTradeOrderState Selling = 4;
        public const ActiveTradeOrderState PostSell = 5;
        public const ActiveTradeOrderState PostBuy = 6;

    }
}
