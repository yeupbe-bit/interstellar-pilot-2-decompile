// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10119
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ModelAction_TriggerGroup_Activate : ModelAction
    {
        // ---- Fields ----
        private ModelTriggerGroup <TriggerGroup>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E610B4 Offset: 0x1E610B4
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x1E610C0 Offset: 0x1E610C0
        public ModelTriggerGroup get_TriggerGroup()
        {
            return this.<TriggerGroup>k__BackingField;
        }

        // RVA: 0x1E610C8 Offset: 0x1E610C8
        public void set_TriggerGroup(ModelTriggerGroup value)
        {
            this.<TriggerGroup>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E60E04 Offset: 0x1E60E04
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
