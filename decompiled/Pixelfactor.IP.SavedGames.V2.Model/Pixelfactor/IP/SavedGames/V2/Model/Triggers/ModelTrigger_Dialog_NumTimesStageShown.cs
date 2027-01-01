// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9938
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Dialog_NumTimesStageShown : ModelTrigger
    {
        // ---- Fields ----
        private int <Count>k__BackingField; // 0x14
        private int <DialogStageId>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D20C Offset: 0x1E5D20C
        public override TriggerType get_Type()
        {
            return 0xc738;
        }

        // RVA: 0x1E5D214 Offset: 0x1E5D214
        public int get_Count()
        {
            return this.<Count>k__BackingField;
        }

        // RVA: 0x1E5D21C Offset: 0x1E5D21C
        public void set_Count(int value)
        {
            this.<Count>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D224 Offset: 0x1E5D224
        public int get_DialogStageId()
        {
            return this.<DialogStageId>k__BackingField;
        }

        // RVA: 0x1E5D22C Offset: 0x1E5D22C
        public void set_DialogStageId(int value)
        {
            this.<DialogStageId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D234 Offset: 0x1E5D234
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
