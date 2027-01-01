// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9998
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelManualSellShipOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <ShipTraderUnit>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F5C0 Offset: 0x1E5F5C0
        public ModelUnit get_ShipTraderUnit()
        {
            return this.<ShipTraderUnit>k__BackingField;
        }

        // RVA: 0x1E5F5C8 Offset: 0x1E5F5C8
        public void set_ShipTraderUnit(ModelUnit value)
        {
            this.<ShipTraderUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F5D0 Offset: 0x1E5F5D0
        public override FleetOrderType get_OrderType()
        {
            return 0x25;
        }

        // RVA: 0x1E5F2B4 Offset: 0x1E5F2B4
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
