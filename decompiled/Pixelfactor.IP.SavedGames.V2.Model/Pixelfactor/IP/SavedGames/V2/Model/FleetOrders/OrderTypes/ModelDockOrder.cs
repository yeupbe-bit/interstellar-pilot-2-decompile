// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9991
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelDockOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TargetDock>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F4F8 Offset: 0x1E5F4F8
        public ModelUnit get_TargetDock()
        {
            return this.<TargetDock>k__BackingField;
        }

        // RVA: 0x1E5F500 Offset: 0x1E5F500
        public void set_TargetDock(ModelUnit value)
        {
            this.<TargetDock>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F508 Offset: 0x1E5F508
        public override FleetOrderType get_OrderType()
        {
            return 2;
        }

        // RVA: 0x1E5EEA4 Offset: 0x1E5EEA4
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
