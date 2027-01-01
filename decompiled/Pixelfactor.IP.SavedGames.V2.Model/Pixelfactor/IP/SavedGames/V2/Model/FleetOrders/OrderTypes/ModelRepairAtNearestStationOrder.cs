// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10008
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelRepairAtNearestStationOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private InsufficientCreditsMode <InsufficientCreditsMode>k__BackingField; // 0x3C

        // ---- Methods ----

        // RVA: 0x1E5F79C Offset: 0x1E5F79C
        public InsufficientCreditsMode get_InsufficientCreditsMode()
        {
            return this.<InsufficientCreditsMode>k__BackingField;
        }

        // RVA: 0x1E5F7A4 Offset: 0x1E5F7A4
        public void set_InsufficientCreditsMode(InsufficientCreditsMode value)
        {
            this.<InsufficientCreditsMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F7AC Offset: 0x1E5F7AC
        public override FleetOrderType get_OrderType()
        {
            return 0x18;
        }

        // RVA: 0x1E5F154 Offset: 0x1E5F154
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
