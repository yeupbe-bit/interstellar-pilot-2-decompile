// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10001
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelMoveToNearestFriendlyStationOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private bool <CompleteOnReachTarget>k__BackingField; // 0x39

        // ---- Methods ----

        // RVA: 0x1E5F648 Offset: 0x1E5F648
        public bool get_CompleteOnReachTarget()
        {
            return this.<CompleteOnReachTarget>k__BackingField;
        }

        // RVA: 0x1E5F650 Offset: 0x1E5F650
        public void set_CompleteOnReachTarget(bool value)
        {
            this.<CompleteOnReachTarget>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F65C Offset: 0x1E5F65C
        public override FleetOrderType get_OrderType()
        {
            return 0x19;
        }

        // RVA: 0x1E5F1DC Offset: 0x1E5F1DC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
