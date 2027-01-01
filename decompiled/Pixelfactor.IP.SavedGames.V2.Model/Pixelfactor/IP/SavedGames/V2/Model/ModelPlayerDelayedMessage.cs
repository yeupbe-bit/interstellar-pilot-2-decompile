// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9903
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayerDelayedMessage
    {
        // ---- Fields ----
        private ModelPlayerMessage <Message>k__BackingField; // 0x10
        private double <ShowTime>k__BackingField; // 0x18
        private bool <Important>k__BackingField; // 0x20
        private bool <Notifications>k__BackingField; // 0x21

        // ---- Methods ----

        // RVA: 0x1E5BB90 Offset: 0x1E5BB90
        public ModelPlayerMessage get_Message()
        {
            return this.<Message>k__BackingField;
        }

        // RVA: 0x1E5BB98 Offset: 0x1E5BB98
        public void set_Message(ModelPlayerMessage value)
        {
            this.<Message>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5BBA0 Offset: 0x1E5BBA0
        public double get_ShowTime()
        {
            return this;
        }

        // RVA: 0x1E5BBA8 Offset: 0x1E5BBA8
        public void set_ShowTime(double value)
        {
            this.<ShowTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5BBB0 Offset: 0x1E5BBB0
        public bool get_Important()
        {
            return this.<Important>k__BackingField;
        }

        // RVA: 0x1E5BBB8 Offset: 0x1E5BBB8
        public void set_Important(bool value)
        {
            this.<Important>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BBC4 Offset: 0x1E5BBC4
        public bool get_Notifications()
        {
            return this.<Notifications>k__BackingField;
        }

        // RVA: 0x1E5BBCC Offset: 0x1E5BBCC
        public void set_Notifications(bool value)
        {
            this.<Notifications>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BBD8 Offset: 0x1E5BBD8
        public void .ctor()
        {
            this.<Notifications>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
