// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10003
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelMoveToSectorOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelSector <TargetSector>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F6C8 Offset: 0x1E5F6C8
        public ModelSector get_TargetSector()
        {
            return this.<TargetSector>k__BackingField;
        }

        // RVA: 0x1E5F6D0 Offset: 0x1E5F6D0
        public void set_TargetSector(ModelSector value)
        {
            this.<TargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F6D8 Offset: 0x1E5F6D8
        public override FleetOrderType get_OrderType()
        {
            return 0x1d;
        }

        // RVA: 0x1E5F224 Offset: 0x1E5F224
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
