// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10033
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveEnterWormholeOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private EnterWormholeState <State>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FA70 Offset: 0x1E5FA70
        public EnterWormholeState get_State()
        {
            return this.<State>k__BackingField;
        }

        // RVA: 0x1E5FA78 Offset: 0x1E5FA78
        public void set_State(EnterWormholeState value)
        {
            this.<State>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5E7D8 Offset: 0x1E5E7D8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
