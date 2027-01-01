// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10024
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveAttackFleetOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelFleet <TargetFleet>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FA30 Offset: 0x1E5FA30
        public ModelFleet get_TargetFleet()
        {
            return this.<TargetFleet>k__BackingField;
        }

        // RVA: 0x1E5FA38 Offset: 0x1E5FA38
        public void set_TargetFleet(ModelFleet value)
        {
            this.<TargetFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5E780 Offset: 0x1E5E780
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
