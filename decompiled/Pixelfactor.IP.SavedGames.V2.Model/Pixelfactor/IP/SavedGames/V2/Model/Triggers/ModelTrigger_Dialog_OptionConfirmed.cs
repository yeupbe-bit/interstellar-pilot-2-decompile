// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9939
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Dialog_OptionConfirmed : ModelTrigger
    {
        // ---- Fields ----
        private ModelDialogOption <DialogOption>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D23C Offset: 0x1E5D23C
        public override TriggerType get_Type()
        {
            return 0xcb20;
        }

        // RVA: 0x1E5D244 Offset: 0x1E5D244
        public ModelDialogOption get_DialogOption()
        {
            return this.<DialogOption>k__BackingField;
        }

        // RVA: 0x1E5D24C Offset: 0x1E5D24C
        public void set_DialogOption(ModelDialogOption value)
        {
            this.<DialogOption>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D254 Offset: 0x1E5D254
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
