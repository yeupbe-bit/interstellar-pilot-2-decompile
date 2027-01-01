// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9946
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Player_CurrentHudTarget : ModelTrigger
    {
        // ---- Fields ----
        private ModelUnit <TargetUnit>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D344 Offset: 0x1E5D344
        public override TriggerType get_Type()
        {
            return 0x3e80;
        }

        // RVA: 0x1E5D34C Offset: 0x1E5D34C
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5D354 Offset: 0x1E5D354
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D35C Offset: 0x1E5D35C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
