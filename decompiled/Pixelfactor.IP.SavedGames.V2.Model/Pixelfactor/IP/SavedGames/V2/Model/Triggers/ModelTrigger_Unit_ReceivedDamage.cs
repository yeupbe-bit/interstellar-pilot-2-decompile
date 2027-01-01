// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9962
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Unit_ReceivedDamage : ModelTrigger
    {
        // ---- Fields ----
        private ModelUnit <TargetUnit>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D65C Offset: 0x1E5D65C
        public override TriggerType get_Type()
        {
            return 0x7530;
        }

        // RVA: 0x1E5D664 Offset: 0x1E5D664
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5D66C Offset: 0x1E5D66C
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D674 Offset: 0x1E5D674
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
