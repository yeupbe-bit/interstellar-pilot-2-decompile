// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10006
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelProtectOrder : ModelMoveToOrder
    {
        // ---- Methods ----

        // RVA: 0x1E5F76C Offset: 0x1E5F76C
        public override FleetOrderType get_OrderType()
        {
            return 0x12;
        }

        // RVA: 0x1E5F0F4 Offset: 0x1E5F0F4
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
