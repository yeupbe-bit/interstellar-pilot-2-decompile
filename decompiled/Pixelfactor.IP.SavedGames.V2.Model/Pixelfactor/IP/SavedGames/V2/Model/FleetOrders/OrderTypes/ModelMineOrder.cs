// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10000
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelMineOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelSector <TargetSector>k__BackingField; // 0x40
        private CollectCargoOwnerMode <CollectOwnerMode>k__BackingField; // 0x48
        private ModelUnit <ManualMineTarget>k__BackingField; // 0x50

        // ---- Methods ----

        // RVA: 0x1E5F610 Offset: 0x1E5F610
        public ModelSector get_TargetSector()
        {
            return this.<TargetSector>k__BackingField;
        }

        // RVA: 0x1E5F618 Offset: 0x1E5F618
        public void set_TargetSector(ModelSector value)
        {
            this.<TargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F620 Offset: 0x1E5F620
        public CollectCargoOwnerMode get_CollectOwnerMode()
        {
            return this.<CollectOwnerMode>k__BackingField;
        }

        // RVA: 0x1E5F628 Offset: 0x1E5F628
        public void set_CollectOwnerMode(CollectCargoOwnerMode value)
        {
            this.<CollectOwnerMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F630 Offset: 0x1E5F630
        public ModelUnit get_ManualMineTarget()
        {
            return this.<ManualMineTarget>k__BackingField;
        }

        // RVA: 0x1E5F638 Offset: 0x1E5F638
        public void set_ManualMineTarget(ModelUnit value)
        {
            this.<ManualMineTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5F640 Offset: 0x1E5F640
        public override FleetOrderType get_OrderType()
        {
            return 12;
        }

        // RVA: 0x1E5EED4 Offset: 0x1E5EED4
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
