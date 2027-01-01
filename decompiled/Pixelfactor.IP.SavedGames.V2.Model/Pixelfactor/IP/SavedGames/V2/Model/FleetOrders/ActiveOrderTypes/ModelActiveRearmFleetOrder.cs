// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10045
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveRearmFleetOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ActiveRearmFleetOrderState <State>k__BackingField; // 0x28
        private ModelUnit <CurrentRearmLocationUnit>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5FB5C Offset: 0x1E5FB5C
        public ActiveRearmFleetOrderState get_State()
        {
            return this.<State>k__BackingField;
        }

        // RVA: 0x1E5FB64 Offset: 0x1E5FB64
        public void set_State(ActiveRearmFleetOrderState value)
        {
            this.<State>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FB6C Offset: 0x1E5FB6C
        public ModelUnit get_CurrentRearmLocationUnit()
        {
            return this.<CurrentRearmLocationUnit>k__BackingField;
        }

        // RVA: 0x1E5FB74 Offset: 0x1E5FB74
        public void set_CurrentRearmLocationUnit(ModelUnit value)
        {
            this.<CurrentRearmLocationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5E7B8 Offset: 0x1E5E7B8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
