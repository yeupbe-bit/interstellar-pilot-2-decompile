// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AmbientSounds
// TypeDefIndex: 2295
// ============================================================================
namespace Pixelfactor.IP.Engine.AmbientSounds
{
    public class AmbientSound
    {
        // ---- Fields ----
        private float volumeMultiplier; // 0x10
        private AudioSource <AudioSource>k__BackingField; // 0x18
        private Transform <Parent>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x214E1F0 Offset: 0x214E1F0
        public AudioSource get_AudioSource()
        {
            return this.<AudioSource>k__BackingField;
        }

        // RVA: 0x214E1F8 Offset: 0x214E1F8
        public void set_AudioSource(AudioSource value)
        {
            this.<AudioSource>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x214E200 Offset: 0x214E200
        public Transform get_Parent()
        {
            return this.<Parent>k__BackingField;
        }

        // RVA: 0x214E208 Offset: 0x214E208
        public void set_Parent(Transform value)
        {
            this.<Parent>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x214E210 Offset: 0x214E210
        public float get_MaxVolume()
        {
            return this;
        }

        // RVA: 0x214E218 Offset: 0x214E218
        public void set_MaxVolume(float value)
        {
            this.volumeMultiplier = f0;
            return;
        }

        // RVA: 0x214E220 Offset: 0x214E220
        public void .ctor()
        {
            this.volumeMultiplier = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
