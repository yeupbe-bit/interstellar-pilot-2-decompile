// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9947
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Player_DockedAtUnit : ModelTrigger
    {
        // ---- Fields ----
        private ModelUnit <TargetUnit>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D364 Offset: 0x1E5D364
        public override TriggerType get_Type()
        {
            return 0x36b0;
        }

        // RVA: 0x1E5D36C Offset: 0x1E5D36C
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5D374 Offset: 0x1E5D374
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D37C Offset: 0x1E5D37C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
