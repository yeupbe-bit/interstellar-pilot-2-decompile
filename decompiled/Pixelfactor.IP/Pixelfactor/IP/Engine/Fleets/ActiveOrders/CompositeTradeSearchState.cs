// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1863
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public enum CompositeTradeSearchState
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const CompositeTradeSearchState None = 0;
        public const CompositeTradeSearchState SearchingExistingTradeableCargo = 1;
        public const CompositeTradeSearchState SearchingTradeRoutes = 2;
        public const CompositeTradeSearchState SearchingExistingIncompatibleEquipment = 3;
        public const CompositeTradeSearchState SearchingExistingCompatibleEquipment = 4;

    }
}
