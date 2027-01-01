// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10009
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelReturnToBaseOrder : ModelFleetOrder
    {
        // ---- Methods ----

        // RVA: 0x1E5F7B4 Offset: 0x1E5F7B4
        public override FleetOrderType get_OrderType()
        {
            return 5;
        }

        // RVA: 0x1E5EFB4 Offset: 0x1E5EFB4
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
