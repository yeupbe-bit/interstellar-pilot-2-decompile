// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9949
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Player_HasOpenedMessage : ModelTrigger
    {
        // ---- Fields ----
        private ModelPlayerMessage <Message>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D394 Offset: 0x1E5D394
        public override TriggerType get_Type()
        {
            return 0x4650;
        }

        // RVA: 0x1E5D39C Offset: 0x1E5D39C
        public ModelPlayerMessage get_Message()
        {
            return this.<Message>k__BackingField;
        }

        // RVA: 0x1E5D3A4 Offset: 0x1E5D3A4
        public void set_Message(ModelPlayerMessage value)
        {
            this.<Message>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D3AC Offset: 0x1E5D3AC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
