// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9942
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Fleet_HostileTargets : ModelTrigger
    {
        // ---- Fields ----
        private ModelFleet <Fleet>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D29C Offset: 0x1E5D29C
        public override TriggerType get_Type()
        {
            return 0x55f0;
        }

        // RVA: 0x1E5D2A4 Offset: 0x1E5D2A4
        public ModelFleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x1E5D2AC Offset: 0x1E5D2AC
        public void set_Fleet(ModelFleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D2B4 Offset: 0x1E5D2B4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
