// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9997
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelManualRepairFleetOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private InsufficientCreditsMode <InsufficientCreditsMode>k__BackingField; // 0x3C
        private ModelUnit <RepairLocationUnit>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F598 Offset: 0x1E5F598
        public InsufficientCreditsMode get_InsufficientCreditsMode()
        {
            return this.<InsufficientCreditsMode>k__BackingField;
        }

        // RVA: 0x1E5F5A0 Offset: 0x1E5F5A0
        public void set_InsufficientCreditsMode(InsufficientCreditsMode value)
        {
            this.<InsufficientCreditsMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F5A8 Offset: 0x1E5F5A8
        public ModelUnit get_RepairLocationUnit()
        {
            return this.<RepairLocationUnit>k__BackingField;
        }

        // RVA: 0x1E5F5B0 Offset: 0x1E5F5B0
        public void set_RepairLocationUnit(ModelUnit value)
        {
            this.<RepairLocationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F5B8 Offset: 0x1E5F5B8
        public override FleetOrderType get_OrderType()
        {
            return 0x16;
        }

        // RVA: 0x1E5F13C Offset: 0x1E5F13C
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
