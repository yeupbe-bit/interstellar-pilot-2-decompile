// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs
// TypeDefIndex: 9970
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs
{
    public class ModelMissionStage
    {
        // ---- Fields ----
        private ModelMission <Mission>k__BackingField; // 0x10
        private bool <CompletesMission>k__BackingField; // 0x18
        private string <JournalEntry>k__BackingField; // 0x20
        private bool <MissionSuccess>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5DFA8 Offset: 0x1E5DFA8
        public ModelMission get_Mission()
        {
            return this.<Mission>k__BackingField;
        }

        // RVA: 0x1E5DFB0 Offset: 0x1E5DFB0
        public void set_Mission(ModelMission value)
        {
            this.<Mission>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5DFB8 Offset: 0x1E5DFB8
        public bool get_CompletesMission()
        {
            return this.<CompletesMission>k__BackingField;
        }

        // RVA: 0x1E5DFC0 Offset: 0x1E5DFC0
        public void set_CompletesMission(bool value)
        {
            this.<CompletesMission>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DFCC Offset: 0x1E5DFCC
        public string get_JournalEntry()
        {
            return this.<JournalEntry>k__BackingField;
        }

        // RVA: 0x1E5DFD4 Offset: 0x1E5DFD4
        public void set_JournalEntry(string value)
        {
            this.<JournalEntry>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5DFDC Offset: 0x1E5DFDC
        public bool get_MissionSuccess()
        {
            return this.<MissionSuccess>k__BackingField;
        }

        // RVA: 0x1E5DFE4 Offset: 0x1E5DFE4
        public void set_MissionSuccess(bool value)
        {
            this.<MissionSuccess>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DFF0 Offset: 0x1E5DFF0
        public void .ctor()
        {
            this.<MissionSuccess>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
