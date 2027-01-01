// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9944
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Fleet_InState : ModelTrigger
    {
        // ---- Fields ----
        private ModelFleet <Fleet>k__BackingField; // 0x18
        public FleetState State; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5D2EC Offset: 0x1E5D2EC
        public override TriggerType get_Type()
        {
            return 0x5208;
        }

        // RVA: 0x1E5D2F4 Offset: 0x1E5D2F4
        public ModelFleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x1E5D2FC Offset: 0x1E5D2FC
        public void set_Fleet(ModelFleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D304 Offset: 0x1E5D304
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
