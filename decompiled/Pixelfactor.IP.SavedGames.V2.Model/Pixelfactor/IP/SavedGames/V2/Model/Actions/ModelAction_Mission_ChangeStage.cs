// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10110
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ModelAction_Mission_ChangeStage : ModelAction
    {
        // ---- Fields ----
        private ModelMissionStage <Stage>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E60FCC Offset: 0x1E60FCC
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x1E60FD8 Offset: 0x1E60FD8
        public ModelMissionStage get_Stage()
        {
            return this.<Stage>k__BackingField;
        }

        // RVA: 0x1E60FE0 Offset: 0x1E60FE0
        public void set_Stage(ModelMissionStage value)
        {
            this.<Stage>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E60D64 Offset: 0x1E60D64
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
