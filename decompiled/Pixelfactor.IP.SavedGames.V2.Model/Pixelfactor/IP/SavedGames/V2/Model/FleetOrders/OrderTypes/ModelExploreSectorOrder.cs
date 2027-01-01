// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9994
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelExploreSectorOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelSector <Sector>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F530 Offset: 0x1E5F530
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5F538 Offset: 0x1E5F538
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F540 Offset: 0x1E5F540
        public override FleetOrderType get_OrderType()
        {
            return 0x1b;
        }

        // RVA: 0x1E5F20C Offset: 0x1E5F20C
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
