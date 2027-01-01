// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10116
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ModelAction_Player_NewMessage : ModelAction
    {
        // ---- Fields ----
        private ModelPlayerMessage <Message>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E61038 Offset: 0x1E61038
        public override ActionType get_Type()
        {
            return 0x28a0;
        }

        // RVA: 0x1E61040 Offset: 0x1E61040
        public ModelPlayerMessage get_Message()
        {
            return this.<Message>k__BackingField;
        }

        // RVA: 0x1E61048 Offset: 0x1E61048
        public void set_Message(ModelPlayerMessage value)
        {
            this.<Message>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E60D9C Offset: 0x1E60D9C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
