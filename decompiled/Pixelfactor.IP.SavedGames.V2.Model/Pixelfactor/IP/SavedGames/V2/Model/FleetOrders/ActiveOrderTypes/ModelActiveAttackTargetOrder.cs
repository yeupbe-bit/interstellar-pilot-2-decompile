// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10026
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveAttackTargetOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TargetUnit>k__BackingField; // 0x28
        private ModelFaction <OriginalTargetFaction>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5FA48 Offset: 0x1E5FA48
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5FA50 Offset: 0x1E5FA50
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5FA58 Offset: 0x1E5FA58
        public ModelFaction get_OriginalTargetFaction()
        {
            return this.<OriginalTargetFaction>k__BackingField;
        }

        // RVA: 0x1E5FA60 Offset: 0x1E5FA60
        public void set_OriginalTargetFaction(ModelFaction value)
        {
            this.<OriginalTargetFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5E718 Offset: 0x1E5E718
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
