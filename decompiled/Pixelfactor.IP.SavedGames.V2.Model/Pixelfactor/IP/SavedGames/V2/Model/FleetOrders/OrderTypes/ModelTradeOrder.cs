// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10014
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelTradeOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private int <MinBuyQuantity>k__BackingField; // 0x3C
        private float <MinBuyCargoPercentage>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F8BC Offset: 0x1E5F8BC
        public int get_MinBuyQuantity()
        {
            return this.<MinBuyQuantity>k__BackingField;
        }

        // RVA: 0x1E5F8C4 Offset: 0x1E5F8C4
        public void set_MinBuyQuantity(int value)
        {
            this.<MinBuyQuantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F8CC Offset: 0x1E5F8CC
        public float get_MinBuyCargoPercentage()
        {
            return this;
        }

        // RVA: 0x1E5F8D4 Offset: 0x1E5F8D4
        public void set_MinBuyCargoPercentage(float value)
        {
            this.<MinBuyCargoPercentage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F8DC Offset: 0x1E5F8DC
        public override FleetOrderType get_OrderType()
        {
            return 15;
        }

        // RVA: 0x1E5F07C Offset: 0x1E5F07C
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
