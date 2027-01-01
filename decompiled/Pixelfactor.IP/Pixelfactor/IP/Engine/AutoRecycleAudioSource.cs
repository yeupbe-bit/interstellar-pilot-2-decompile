// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1353
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AutoRecycleAudioSource : MonoBehaviour
    {
        // ---- Fields ----
        private AudioSource audioSource; // 0x18

        // ---- Methods ----

        // RVA: 0x1FC01F4 Offset: 0x1FC01F4
        private void Awake()
        {
            if ((*(0x3B0B230) & 1) != 0) {
                x19 = this;
                goto L_1FC0220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<AudioSource>()));
            *(0x3B0B230) = 1;
            L_1FC0220:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC0258;
            }
            t2 = UnityEngine.GameObject.GetComponent<object>(t1);
            this.audioSource = t2;
            IL2CPP_WRITE_BARRIER((this + 0x18), t2); // tail call
            return;
            L_1FC0258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC025C Offset: 0x1FC025C
        private void Update()
        {
            if ((*(0x3B0B231) & 1) != 0) {
                x19 = this;
                goto L_1FC0294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B231) = 1;
            L_1FC0294:
            if (this.audioSource == 0) {
                x0 = this.audioSource;
                goto L_1FC037C;
            }
            t1 = UnityEngine.AudioSource.get_isPlaying(this.audioSource);
            if ((t1 & 1) == 0) goto L_1FC02C0;
            if (this.audioSource == 0) {
                x0 = this.audioSource;
                goto L_1FC037C;
            }
            t2 = UnityEngine.AudioSource.get_volume(this.audioSource);
            if (t2 != 0) goto L_1FC0370;
            L_1FC02C0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC02D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC02D8:
            if (*(0x3B067FB) != 0) goto L_1FC02F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC02F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC030C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC030C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC037C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x570);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC0334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x570);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1FC0334:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FC0370;
            t4 = UnityEngine.Component.get_gameObject(this);
            if (MEM64(x21 + 0x570) == 0) {
                x0 = t4;
                goto L_1FC037C;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(x21 + 0x570), t4); // tail call
            return;
            L_1FC0370:
            return;
            L_1FC037C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC0588 Offset: 0x1FC0588
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
