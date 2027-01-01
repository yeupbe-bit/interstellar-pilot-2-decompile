// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10117
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ModelAction_Player_NewMessageSimple : ModelAction
    {
        // ---- Fields ----
        private bool <Notifications>k__BackingField; // 0x10
        private string <From>k__BackingField; // 0x18
        private string <Message>k__BackingField; // 0x20
        private string <Subject>k__BackingField; // 0x28
        private string <To>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E61050 Offset: 0x1E61050
        public override ActionType get_Type()
        {
            return 0x28a1;
        }

        // RVA: 0x1E61058 Offset: 0x1E61058
        public bool get_Notifications()
        {
            return this.<Notifications>k__BackingField;
        }

        // RVA: 0x1E61060 Offset: 0x1E61060
        public void set_Notifications(bool value)
        {
            this.<Notifications>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E6106C Offset: 0x1E6106C
        public string get_From()
        {
            return this.<From>k__BackingField;
        }

        // RVA: 0x1E61074 Offset: 0x1E61074
        public void set_From(string value)
        {
            this.<From>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E6107C Offset: 0x1E6107C
        public string get_Message()
        {
            return this.<Message>k__BackingField;
        }

        // RVA: 0x1E61084 Offset: 0x1E61084
        public void set_Message(string value)
        {
            this.<Message>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E6108C Offset: 0x1E6108C
        public string get_Subject()
        {
            return this.<Subject>k__BackingField;
        }

        // RVA: 0x1E61094 Offset: 0x1E61094
        public void set_Subject(string value)
        {
            this.<Subject>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E6109C Offset: 0x1E6109C
        public string get_To()
        {
            return this.<To>k__BackingField;
        }

        // RVA: 0x1E610A4 Offset: 0x1E610A4
        public void set_To(string value)
        {
            this.<To>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E60DA4 Offset: 0x1E60DA4
        public void .ctor()
        {
            if ((*(0x3B0A3D7) & 1) != 0) {
                x19 = this;
                x20 = &slot("#player#" /* string literal */);
                goto L_1E60DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            *(0x3B0A3D7) = 1;
            x20 = &slot("#player#" /* string literal */);
            L_1E60DD8:
            this.<Notifications>k__BackingField = 1;
            this.<To>k__BackingField = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(x20));
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
