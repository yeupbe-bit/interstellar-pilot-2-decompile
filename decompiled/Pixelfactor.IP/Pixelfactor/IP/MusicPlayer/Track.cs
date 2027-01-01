// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.MusicPlayer
// TypeDefIndex: 1021
// ============================================================================
namespace Pixelfactor.IP.MusicPlayer
{
    public class Track
    {
        // ---- Fields ----
        private string <TrackName>k__BackingField; // 0x10
        private TrackFinishMode <FinishMode>k__BackingField; // 0x18
        private bool <Loop>k__BackingField; // 0x1C

        // ---- Methods ----

        // RVA: 0x1F024F0 Offset: 0x1F024F0
        public string get_TrackName()
        {
            return this.<TrackName>k__BackingField;
        }

        // RVA: 0x1F024F8 Offset: 0x1F024F8
        public void set_TrackName(string value)
        {
            this.<TrackName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1F02500 Offset: 0x1F02500
        public TrackFinishMode get_FinishMode()
        {
            return this.<FinishMode>k__BackingField;
        }

        // RVA: 0x1F02508 Offset: 0x1F02508
        public void set_FinishMode(TrackFinishMode value)
        {
            this.<FinishMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1F02510 Offset: 0x1F02510
        public bool get_Loop()
        {
            return this.<Loop>k__BackingField;
        }

        // RVA: 0x1F02518 Offset: 0x1F02518
        public void set_Loop(bool value)
        {
            this.<Loop>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1F01B38 Offset: 0x1F01B38
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
