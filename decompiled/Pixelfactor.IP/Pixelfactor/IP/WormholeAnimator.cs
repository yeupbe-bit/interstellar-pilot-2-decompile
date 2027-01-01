// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 66
// ============================================================================
namespace Pixelfactor.IP
{
    public class WormholeAnimator : MonoBehaviour
    {
        // ---- Fields ----
        public AudioSource EntryAudioSourcePrefab; // 0x18
        public AudioSource FinishAudioSourcePrefab; // 0x20
        public MoveGameObject Mover; // 0x28
        private WormholeAnimator.AnimationFinishedHandler AnimationFinished; // 0x30

        // ---- Methods ----

        // RVA: 0x1D73B1C Offset: 0x1D73B1C
        public void add_AnimationFinished(WormholeAnimator.AnimationFinishedHandler value)
        {
            if ((*(0x3B09D2C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1D73B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.WormholeAnimator.AnimationFinishedHandler));
            *(0x3B09D2C) = 1;
            L_1D73B50:
            x20 = (this + 0x30);
            x21 = this.AnimationFinished;
            x22 = &slot(typeof(Pixelfactor.IP.WormholeAnimator.AnimationFinishedHandler));
            L_1D73B5C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1D73B84;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1D73BB0;
            }
            x8 = t1;
            L_1D73B84:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1D73B5C;
            }
            return;
            L_1D73BB0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1D73BB8 Offset: 0x1D73BB8
        public void remove_AnimationFinished(WormholeAnimator.AnimationFinishedHandler value)
        {
            if ((*(0x3B09D2D) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1D73BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.WormholeAnimator.AnimationFinishedHandler));
            *(0x3B09D2D) = 1;
            L_1D73BEC:
            x20 = (this + 0x30);
            x21 = this.AnimationFinished;
            x22 = &slot(typeof(Pixelfactor.IP.WormholeAnimator.AnimationFinishedHandler));
            L_1D73BF8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1D73C20;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1D73C4C;
            }
            x8 = t1;
            L_1D73C20:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1D73BF8;
            }
            return;
            L_1D73C4C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1D73C54 Offset: 0x1D73C54
        private void Awake()
        {
            if ((*(0x3B09D2E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D73C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D2E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D73C94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.EntryAudioSourcePrefab;
                x20 = &slot(methodof(UnityEngine.Object.Instantiate<AudioSource>()));
                goto L_1D73CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.EntryAudioSourcePrefab;
            x20 = &slot(methodof(UnityEngine.Object.Instantiate<AudioSource>()));
            L_1D73CB0:
            return UnityEngine.Object.Instantiate<object>(x19); // tail call
        }

        // RVA: 0x1D73CC4 Offset: 0x1D73CC4
        private void Update()
        {
            if ((*(0x3B09D2F) & 1) != 0) {
                x19 = this;
                goto L_1D73D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D2F) = 1;
            L_1D73D00:
            if (this.Mover == 0) {
                x0 = this.Mover;
                goto L_1D73DC8;
            }
            t1 = UnityEngine.Behaviour.get_enabled(this.Mover);
            if ((t1 & 1) == 0) goto L_1D73D24;
            return;
            L_1D73D24:
            if (this.AnimationFinished == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D73D48;
            }
            t2 = INDIRECT_CALL(MEM64(this.AnimationFinished + 0x18))(MEM64(this.AnimationFinished + 0x40), this, MEM64(this.AnimationFinished + 0x28), x3, x4, x5, x6, x7);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D73D48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FinishAudioSourcePrefab;
                goto L_1D73D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FinishAudioSourcePrefab;
            L_1D73D5C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D73DAC;
            if (this.FinishAudioSourcePrefab == 0) {
                x0 = this.FinishAudioSourcePrefab;
                goto L_1D73DC8;
            }
            t4 = UnityEngine.Component.get_gameObject(this.FinishAudioSourcePrefab);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1D73DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1D73DA0:
            UnityEngine.Object.Instantiate<object>(x20);
            L_1D73DAC:
            UnityEngine.Behaviour.set_enabled(this, 0); // tail call
            return;
            L_1D73DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D73DCC Offset: 0x1D73DCC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
