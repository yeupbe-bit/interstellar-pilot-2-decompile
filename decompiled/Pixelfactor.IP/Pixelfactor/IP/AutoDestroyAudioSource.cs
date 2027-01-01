// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 9
// ============================================================================
namespace Pixelfactor.IP
{
    public class AutoDestroyAudioSource : MonoBehaviour
    {
        // ---- Fields ----
        private AudioSource audioSource; // 0x18

        // ---- Methods ----

        // RVA: 0x1D686CC Offset: 0x1D686CC
        private void Start()
        {
            if ((*(0x3B09CB8) & 1) != 0) {
                x19 = this;
                goto L_1D686F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<AudioSource>()));
            *(0x3B09CB8) = 1;
            L_1D686F8:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D68730;
            }
            t2 = UnityEngine.GameObject.GetComponent<object>(t1);
            this.audioSource = t2;
            IL2CPP_WRITE_BARRIER((this + 0x18), t2); // tail call
            return;
            L_1D68730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D68734 Offset: 0x1D68734
        private void Update()
        {
            if ((*(0x3B09CB9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D68768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CB9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D68768:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.audioSource;
                goto L_1D6877C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.audioSource;
            L_1D6877C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1D687B0;
            if (this.audioSource == 0) {
                x0 = this.audioSource;
                goto L_1D687E8;
            }
            t2 = UnityEngine.AudioSource.get_isPlaying(this.audioSource);
            if ((t2 & 1) == 0) goto L_1D687B0;
            return;
            L_1D687B0:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_1D687D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1D687D4:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1D687E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D687EC Offset: 0x1D687EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
