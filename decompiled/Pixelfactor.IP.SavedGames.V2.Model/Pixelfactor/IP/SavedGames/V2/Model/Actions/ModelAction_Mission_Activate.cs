// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10108
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ModelAction_Mission_Activate : ModelAction
    {
        // ---- Fields ----
        private ModelMission <Mission>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E60F94 Offset: 0x1E60F94
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x1E60FA0 Offset: 0x1E60FA0
        public ModelMission get_Mission()
        {
            return this.<Mission>k__BackingField;
        }

        // RVA: 0x1E60FA8 Offset: 0x1E60FA8
        public void set_Mission(ModelMission value)
        {
            this.<Mission>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E60CD4 Offset: 0x1E60CD4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
