// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10010
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelScavengeOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private CollectCargoOwnerMode <CollectOwnerMode>k__BackingField; // 0x3C
        private ModelSector <TargetSector>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F7BC Offset: 0x1E5F7BC
        public CollectCargoOwnerMode get_CollectOwnerMode()
        {
            return this.<CollectOwnerMode>k__BackingField;
        }

        // RVA: 0x1E5F7C4 Offset: 0x1E5F7C4
        public void set_CollectOwnerMode(CollectCargoOwnerMode value)
        {
            this.<CollectOwnerMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F7CC Offset: 0x1E5F7CC
        public ModelSector get_TargetSector()
        {
            return this.<TargetSector>k__BackingField;
        }

        // RVA: 0x1E5F7D4 Offset: 0x1E5F7D4
        public void set_TargetSector(ModelSector value)
        {
            this.<TargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F7DC Offset: 0x1E5F7DC
        public override FleetOrderType get_OrderType()
        {
            return 6;
        }

        // RVA: 0x1E5EFCC Offset: 0x1E5EFCC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
