// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10051
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveTowOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TractorerUnit>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FC00 Offset: 0x1E5FC00
        public ModelUnit get_TractorerUnit()
        {
            return this.<TractorerUnit>k__BackingField;
        }

        // RVA: 0x1E5FC08 Offset: 0x1E5FC08
        public void set_TractorerUnit(ModelUnit value)
        {
            this.<TractorerUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5E8A4 Offset: 0x1E5E8A4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
