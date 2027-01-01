// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10054
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveUniverseBountyHunterOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelPerson <TargetPerson>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FC50 Offset: 0x1E5FC50
        public ModelPerson get_TargetPerson()
        {
            return this.<TargetPerson>k__BackingField;
        }

        // RVA: 0x1E5FC58 Offset: 0x1E5FC58
        public void set_TargetPerson(ModelPerson value)
        {
            this.<TargetPerson>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5E7A0 Offset: 0x1E5E7A0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
