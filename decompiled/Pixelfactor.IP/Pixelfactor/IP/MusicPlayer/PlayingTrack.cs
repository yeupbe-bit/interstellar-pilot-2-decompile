// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.MusicPlayer
// TypeDefIndex: 1018
// ============================================================================
namespace Pixelfactor.IP.MusicPlayer
{
    public class PlayingTrack
    {
        // ---- Fields ----
        private AudioSource <AudioSource>k__BackingField; // 0x10
        private Track <Track>k__BackingField; // 0x18
        private SimpleMusicPlayer.PlayerState <State>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1F01994 Offset: 0x1F01994
        public AudioSource get_AudioSource()
        {
            return this.<AudioSource>k__BackingField;
        }

        // RVA: 0x1F0199C Offset: 0x1F0199C
        public void set_AudioSource(AudioSource value)
        {
            this.<AudioSource>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1F019A4 Offset: 0x1F019A4
        public Track get_Track()
        {
            return this.<Track>k__BackingField;
        }

        // RVA: 0x1F019AC Offset: 0x1F019AC
        public void set_Track(Track value)
        {
            this.<Track>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1F019B4 Offset: 0x1F019B4
        public SimpleMusicPlayer.PlayerState get_State()
        {
            return this.<State>k__BackingField;
        }

        // RVA: 0x1F019BC Offset: 0x1F019BC
        public void set_State(SimpleMusicPlayer.PlayerState value)
        {
            this.<State>k__BackingField = value;
            return;
        }

        // RVA: 0x1F019C4 Offset: 0x1F019C4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
