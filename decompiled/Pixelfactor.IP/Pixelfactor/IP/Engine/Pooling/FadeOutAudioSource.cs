// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Pooling
// TypeDefIndex: 1719
// ============================================================================
namespace Pixelfactor.IP.Engine.Pooling
{
    public class FadeOutAudioSource : MonoBehaviour
    {
        // ---- Fields ----
        private AudioSource audioSource; // 0x18

        // ---- Methods ----

        // RVA: 0x2063B1C Offset: 0x2063B1C
        private void Awake()
        {
            if ((*(0x3B0B67A) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
                goto L_2063B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
            *(0x3B0B67A) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
            L_2063B50:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.audioSource = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x2063B74 Offset: 0x2063B74
        private void Update()
        {
            if ((*(0x3B0B67B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2063BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B67B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2063BAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.audioSource;
                goto L_2063BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.audioSource;
            L_2063BC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2063C28;
            if (this.audioSource == 0) {
                x0 = this.audioSource;
                goto L_2063C44;
            }
            t2 = UnityEngine.AudioSource.get_volume(this.audioSource);
            t3 = UnityEngine.Time.get_deltaTime();
            if (this.audioSource == 0) {
                x0 = this.audioSource;
                goto L_2063C44;
            }
            if ((t2 - (t3 + t3)) <= 0) {
                x0 = this.audioSource;
                goto L_2063C1C;
            }
            UnityEngine.AudioSource.set_volume(this.audioSource, 0); // tail call
            return;
            L_2063C1C:
            UnityEngine.AudioSource.set_volume(x0, 0);
            L_2063C28:
            UnityEngine.Behaviour.set_enabled(this, 0); // tail call
            return;
            L_2063C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2063C48 Offset: 0x2063C48
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
