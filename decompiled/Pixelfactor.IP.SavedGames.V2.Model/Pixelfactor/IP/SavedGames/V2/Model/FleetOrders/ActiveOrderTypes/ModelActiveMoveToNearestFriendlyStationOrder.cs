// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10040
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveMoveToNearestFriendlyStationOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TargetStationUnit>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FB1C Offset: 0x1E5FB1C
        public ModelUnit get_TargetStationUnit()
        {
            return this.<TargetStationUnit>k__BackingField;
        }

        // RVA: 0x1E5FB24 Offset: 0x1E5FB24
        public void set_TargetStationUnit(ModelUnit value)
        {
            this.<TargetStationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5E7D0 Offset: 0x1E5E7D0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
