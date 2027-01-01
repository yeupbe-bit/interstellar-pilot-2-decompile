// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs
// TypeDefIndex: 9969
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs
{
    public class ModelMissionObjective
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private string <Title>k__BackingField; // 0x18
        private string <Description>k__BackingField; // 0x20
        private bool <IsOptional>k__BackingField; // 0x28
        private int <Order>k__BackingField; // 0x2C
        private bool <IsActive>k__BackingField; // 0x30
        private bool <IsComplete>k__BackingField; // 0x31
        private bool <Success>k__BackingField; // 0x32
        private bool <ShowInJournal>k__BackingField; // 0x33

        // ---- Methods ----

        // RVA: 0x1E5DEFC Offset: 0x1E5DEFC
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5DF04 Offset: 0x1E5DF04
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DF0C Offset: 0x1E5DF0C
        public string get_Title()
        {
            return this.<Title>k__BackingField;
        }

        // RVA: 0x1E5DF14 Offset: 0x1E5DF14
        public void set_Title(string value)
        {
            this.<Title>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5DF1C Offset: 0x1E5DF1C
        public string get_Description()
        {
            return this.<Description>k__BackingField;
        }

        // RVA: 0x1E5DF24 Offset: 0x1E5DF24
        public void set_Description(string value)
        {
            this.<Description>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5DF2C Offset: 0x1E5DF2C
        public bool get_IsOptional()
        {
            return this.<IsOptional>k__BackingField;
        }

        // RVA: 0x1E5DF34 Offset: 0x1E5DF34
        public void set_IsOptional(bool value)
        {
            this.<IsOptional>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DF40 Offset: 0x1E5DF40
        public int get_Order()
        {
            return this.<Order>k__BackingField;
        }

        // RVA: 0x1E5DF48 Offset: 0x1E5DF48
        public void set_Order(int value)
        {
            this.<Order>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DF50 Offset: 0x1E5DF50
        public bool get_IsActive()
        {
            return this.<IsActive>k__BackingField;
        }

        // RVA: 0x1E5DF58 Offset: 0x1E5DF58
        public void set_IsActive(bool value)
        {
            this.<IsActive>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DF64 Offset: 0x1E5DF64
        public bool get_IsComplete()
        {
            return this.<IsComplete>k__BackingField;
        }

        // RVA: 0x1E5DF6C Offset: 0x1E5DF6C
        public void set_IsComplete(bool value)
        {
            this.<IsComplete>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DF78 Offset: 0x1E5DF78
        public bool get_Success()
        {
            return this.<Success>k__BackingField;
        }

        // RVA: 0x1E5DF80 Offset: 0x1E5DF80
        public void set_Success(bool value)
        {
            this.<Success>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DF8C Offset: 0x1E5DF8C
        public bool get_ShowInJournal()
        {
            return this.<ShowInJournal>k__BackingField;
        }

        // RVA: 0x1E5DF94 Offset: 0x1E5DF94
        public void set_ShowInJournal(bool value)
        {
            this.<ShowInJournal>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DFA0 Offset: 0x1E5DFA0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
