// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Dialog
// TypeDefIndex: 10080
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Dialog
{
    public class ModelDialogMessage
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private string <Message>k__BackingField; // 0x18
        private int <NumTimesConfirmed>k__BackingField; // 0x20
        private bool <AllowShow>k__BackingField; // 0x24

        // ---- Methods ----

        // RVA: 0x1E60280 Offset: 0x1E60280
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E60288 Offset: 0x1E60288
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E60290 Offset: 0x1E60290
        public string get_Message()
        {
            return this.<Message>k__BackingField;
        }

        // RVA: 0x1E60298 Offset: 0x1E60298
        public void set_Message(string value)
        {
            this.<Message>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E602A0 Offset: 0x1E602A0
        public int get_NumTimesConfirmed()
        {
            return this.<NumTimesConfirmed>k__BackingField;
        }

        // RVA: 0x1E602A8 Offset: 0x1E602A8
        public void set_NumTimesConfirmed(int value)
        {
            this.<NumTimesConfirmed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E602B0 Offset: 0x1E602B0
        public bool get_AllowShow()
        {
            return this.<AllowShow>k__BackingField;
        }

        // RVA: 0x1E602B8 Offset: 0x1E602B8
        public void set_AllowShow(bool value)
        {
            this.<AllowShow>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E602C4 Offset: 0x1E602C4
        public void .ctor()
        {
            this.<Id>k__BackingField = -1;
            this.<AllowShow>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
