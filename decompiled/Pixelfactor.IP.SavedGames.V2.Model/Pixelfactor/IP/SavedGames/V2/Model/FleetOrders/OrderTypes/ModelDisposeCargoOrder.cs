// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9990
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelDisposeCargoOrder : ModelFleetOrder
    {
        // ---- Methods ----

        // RVA: 0x1E5F4F0 Offset: 0x1E5F4F0
        public override FleetOrderType get_OrderType()
        {
            return 0x11;
        }

        // RVA: 0x1E5F0DC Offset: 0x1E5F0DC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
