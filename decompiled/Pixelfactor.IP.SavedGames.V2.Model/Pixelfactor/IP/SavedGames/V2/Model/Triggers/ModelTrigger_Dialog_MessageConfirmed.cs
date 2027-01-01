// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9937
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Dialog_MessageConfirmed : ModelTrigger
    {
        // ---- Fields ----
        private int <DialogMessageId>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E5D1EC Offset: 0x1E5D1EC
        public override TriggerType get_Type()
        {
            return 0xc350;
        }

        // RVA: 0x1E5D1F4 Offset: 0x1E5D1F4
        public int get_DialogMessageId()
        {
            return this.<DialogMessageId>k__BackingField;
        }

        // RVA: 0x1E5D1FC Offset: 0x1E5D1FC
        public void set_DialogMessageId(int value)
        {
            this.<DialogMessageId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D204 Offset: 0x1E5D204
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
