// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9989
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelCollectCargoOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TargetUnit>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F4D8 Offset: 0x1E5F4D8
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5F4E0 Offset: 0x1E5F4E0
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F4E8 Offset: 0x1E5F4E8
        public override FleetOrderType get_OrderType()
        {
            return 1;
        }

        // RVA: 0x1E5EE8C Offset: 0x1E5EE8C
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
