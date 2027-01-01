// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9992
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelEnterWormholeOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TargetWormhole>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F510 Offset: 0x1E5F510
        public ModelUnit get_TargetWormhole()
        {
            return this.<TargetWormhole>k__BackingField;
        }

        // RVA: 0x1E5F518 Offset: 0x1E5F518
        public void set_TargetWormhole(ModelUnit value)
        {
            this.<TargetWormhole>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F520 Offset: 0x1E5F520
        public override FleetOrderType get_OrderType()
        {
            return 0x1a;
        }

        // RVA: 0x1E5F1F4 Offset: 0x1E5F1F4
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
