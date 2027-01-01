// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9941
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Fleet_DestroyedOrNoPilots : ModelTrigger
    {
        // ---- Fields ----
        private ModelFleet <Fleet>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D27C Offset: 0x1E5D27C
        public override TriggerType get_Type()
        {
            return 0x59d8;
        }

        // RVA: 0x1E5D284 Offset: 0x1E5D284
        public ModelFleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x1E5D28C Offset: 0x1E5D28C
        public void set_Fleet(ModelFleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D294 Offset: 0x1E5D294
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
