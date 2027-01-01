// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9995
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelJoinFleetOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelFleet <TargetFleet>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F548 Offset: 0x1E5F548
        public ModelFleet get_TargetFleet()
        {
            return this.<TargetFleet>k__BackingField;
        }

        // RVA: 0x1E5F550 Offset: 0x1E5F550
        public void set_TargetFleet(ModelFleet value)
        {
            this.<TargetFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F558 Offset: 0x1E5F558
        public override FleetOrderType get_OrderType()
        {
            return 0x10;
        }

        // RVA: 0x1E5F0C4 Offset: 0x1E5F0C4
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
