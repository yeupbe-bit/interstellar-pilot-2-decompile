// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9940
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Dialog_StageFinished : ModelTrigger
    {
        // ---- Fields ----
        private int <DialogStageId>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E5D25C Offset: 0x1E5D25C
        public override TriggerType get_Type()
        {
            return 0xcf08;
        }

        // RVA: 0x1E5D264 Offset: 0x1E5D264
        public int get_DialogStageId()
        {
            return this.<DialogStageId>k__BackingField;
        }

        // RVA: 0x1E5D26C Offset: 0x1E5D26C
        public void set_DialogStageId(int value)
        {
            this.<DialogStageId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D274 Offset: 0x1E5D274
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
