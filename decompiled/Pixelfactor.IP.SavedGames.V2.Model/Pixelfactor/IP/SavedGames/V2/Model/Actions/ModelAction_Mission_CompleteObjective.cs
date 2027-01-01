// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10111
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ModelAction_Mission_CompleteObjective : ModelAction
    {
        // ---- Fields ----
        private ModelMissionObjective <MissionObjective>k__BackingField; // 0x10
        private bool <Success>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E60FE8 Offset: 0x1E60FE8
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x1E60FF4 Offset: 0x1E60FF4
        public ModelMissionObjective get_MissionObjective()
        {
            return this.<MissionObjective>k__BackingField;
        }

        // RVA: 0x1E60FFC Offset: 0x1E60FFC
        public void set_MissionObjective(ModelMissionObjective value)
        {
            this.<MissionObjective>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E61004 Offset: 0x1E61004
        public bool get_Success()
        {
            return this.<Success>k__BackingField;
        }

        // RVA: 0x1E6100C Offset: 0x1E6100C
        public void set_Success(bool value)
        {
            this.<Success>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E60D6C Offset: 0x1E60D6C
        public void .ctor()
        {
            this.<Success>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
