// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10013
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelTowOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TargetUnit>k__BackingField; // 0x40
        private ModelSectorTarget <Destination>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5F894 Offset: 0x1E5F894
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5F89C Offset: 0x1E5F89C
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F8A4 Offset: 0x1E5F8A4
        public ModelSectorTarget get_Destination()
        {
            return this.<Destination>k__BackingField;
        }

        // RVA: 0x1E5F8AC Offset: 0x1E5F8AC
        public void set_Destination(ModelSectorTarget value)
        {
            this.<Destination>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5F8B4 Offset: 0x1E5F8B4
        public override FleetOrderType get_OrderType()
        {
            return 0x26;
        }

        // RVA: 0x1E5F2CC Offset: 0x1E5F2CC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
