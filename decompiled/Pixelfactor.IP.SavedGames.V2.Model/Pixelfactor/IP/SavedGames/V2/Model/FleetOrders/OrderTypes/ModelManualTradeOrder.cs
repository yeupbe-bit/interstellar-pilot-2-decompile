// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9999
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelManualTradeOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private int <MinBuyQuantity>k__BackingField; // 0x3C
        private float <MinBuyCargoPercentage>k__BackingField; // 0x40
        private ModelCustomTradeRoute <CustomTradeRoute>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5F5D8 Offset: 0x1E5F5D8
        public int get_MinBuyQuantity()
        {
            return this.<MinBuyQuantity>k__BackingField;
        }

        // RVA: 0x1E5F5E0 Offset: 0x1E5F5E0
        public void set_MinBuyQuantity(int value)
        {
            this.<MinBuyQuantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F5E8 Offset: 0x1E5F5E8
        public float get_MinBuyCargoPercentage()
        {
            return this;
        }

        // RVA: 0x1E5F5F0 Offset: 0x1E5F5F0
        public void set_MinBuyCargoPercentage(float value)
        {
            this.<MinBuyCargoPercentage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F5F8 Offset: 0x1E5F5F8
        public ModelCustomTradeRoute get_CustomTradeRoute()
        {
            return this.<CustomTradeRoute>k__BackingField;
        }

        // RVA: 0x1E5F600 Offset: 0x1E5F600
        public void set_CustomTradeRoute(ModelCustomTradeRoute value)
        {
            this.<CustomTradeRoute>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5F608 Offset: 0x1E5F608
        public override FleetOrderType get_OrderType()
        {
            return 11;
        }

        // RVA: 0x1E5EEBC Offset: 0x1E5EEBC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
