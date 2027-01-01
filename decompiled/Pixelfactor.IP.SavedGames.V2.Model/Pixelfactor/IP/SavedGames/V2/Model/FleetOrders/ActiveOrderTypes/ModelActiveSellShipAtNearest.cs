// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10050
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveSellShipAtNearest : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <ShipTraderUnit>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FBF0 Offset: 0x1E5FBF0
        public ModelUnit get_ShipTraderUnit()
        {
            return this.<ShipTraderUnit>k__BackingField;
        }

        // RVA: 0x1E5FBF8 Offset: 0x1E5FBF8
        public void set_ShipTraderUnit(ModelUnit value)
        {
            this.<ShipTraderUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5E894 Offset: 0x1E5E894
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
