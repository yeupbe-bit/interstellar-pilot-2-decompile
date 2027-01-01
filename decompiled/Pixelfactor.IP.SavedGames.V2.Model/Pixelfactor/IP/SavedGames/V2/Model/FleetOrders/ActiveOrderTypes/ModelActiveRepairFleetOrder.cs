// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10046
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveRepairFleetOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ActiveRepairFleetOrderState <RepairState>k__BackingField; // 0x28
        private ModelUnit <CurrentRepairLocationUnit>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5FB7C Offset: 0x1E5FB7C
        public ActiveRepairFleetOrderState get_RepairState()
        {
            return this.<RepairState>k__BackingField;
        }

        // RVA: 0x1E5FB84 Offset: 0x1E5FB84
        public void set_RepairState(ActiveRepairFleetOrderState value)
        {
            this.<RepairState>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FB8C Offset: 0x1E5FB8C
        public ModelUnit get_CurrentRepairLocationUnit()
        {
            return this.<CurrentRepairLocationUnit>k__BackingField;
        }

        // RVA: 0x1E5FB94 Offset: 0x1E5FB94
        public void set_CurrentRepairLocationUnit(ModelUnit value)
        {
            this.<CurrentRepairLocationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5E7B0 Offset: 0x1E5E7B0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
