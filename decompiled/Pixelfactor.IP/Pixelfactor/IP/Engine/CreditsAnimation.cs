// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1410
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CreditsAnimation : MonoBehaviour
    {
        // ---- Fields ----
        public bool AllowCreditBeepAudio; // 0x18
        private int animatedValue; // 0x1C
        public float CreditsAnimMaxLerp; // 0x20
        public float CreditsAnimMinLerp; // 0x24
        public int CreditsAnimMinMovement; // 0x28
        public AudioSource CreditsDownAudioSource; // 0x30
        public AudioSource CreditsUpAudioSource; // 0x38
        private EngineASX engine; // 0x40
        private bool isAnimatingPlayerCredits; // 0x48
        private float nextCreditsLabelAnimUpdate; // 0x4C
        public float TimeBetweenCreditLabelAnimUpdate; // 0x50

        // ---- Methods ----

        // RVA: 0x1FE27B4 Offset: 0x1FE27B4
        public int get_AnimatedValue()
        {
            return this.animatedValue;
        }

        // RVA: 0x1FE27BC Offset: 0x1FE27BC
        private void Start()
        {
            if ((*(0x3B0B349) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE2808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CreditsAnimation.engine_WorldLoaded()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            *(0x3B0B349) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE2808:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE2818;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE2818:
            if (*(0x3B067FB) != 0) goto L_1FE2838;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FE2838:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
                goto L_1FE2854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            L_1FE2854:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(MEM64(x0 + 0xB8) + 0x10));
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FE28B4;
            Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.CreditsAnimation.engine_WorldLoaded()));
            if (MEM64((this + 0x40)) == 0) goto L_1FE28B4;
            Pixelfactor.IP.Engine.EngineASX.add_WorldLoaded(MEM64((this + 0x40)), x0); // tail call
            return;
            L_1FE28B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE28B8 Offset: 0x1FE28B8
        private void engine_WorldLoaded(EngineASX sender)
        {
            if ((*(0x3B0B34A) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
                goto L_1FE2904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CreditsAnimation.engine_WorldLoaded()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            *(0x3B0B34A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            L_1FE2904:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FE29AC;
            Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.CreditsAnimation.engine_WorldLoaded()));
            if (this.engine == 0) goto L_1FE29AC;
            Pixelfactor.IP.Engine.EngineASX.remove_WorldLoaded(this.engine, x0);
            if (this.engine == 0) goto L_1FE29AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x4B0);
                goto L_1FE2968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x4B0);
            L_1FE2968:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FE2998;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FE29AC;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FE29AC;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(this.engine + 0x4B0));
            x0 = t2;
            goto L_1FE299C;
            L_1FE2998:
            x0 = 0;
            L_1FE299C:
            this.animatedValue = x0;
            return;
            L_1FE29AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE29B0 Offset: 0x1FE29B0
        private void Update()
        {
            if ((*(0x3B0B34B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FE29E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B34B) = 1;
            L_1FE29E4:
            if (this.engine == 0) goto L_1FE2BE4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x4B0);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FE2A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x4B0);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FE2A08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FE2BC8;
            if (x20 == 0) {
                x0 = t1;
                goto L_1FE2BE4;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_1FE2A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_1FE2A44:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FE2A70;
            t4 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FE2BE4;
            }
            x8 = MEM32(t4 + 0x160);
            goto L_1FE2A74;
            L_1FE2A70:
            x8 = 0;
            L_1FE2A74:
            if (this.isAnimatingPlayerCredits == 0) {
                x9 = this.animatedValue;
                goto L_1FE2BA8;
            }
            if (cond_EQ) goto L_1FE2BBC;
            t5 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t5 <= this.nextCreditsLabelAnimUpdate) goto L_1FE2BC8;
            if (*(0x3B09D98) != 0) {
                x20 = (x8 - this.animatedValue);
                goto L_1FE2ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x20 = (x8 - this.animatedValue);
            L_1FE2ABC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x22 = &slot(typeof(System.Math));
                goto L_1FE2AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x22 = &slot(typeof(System.Math));
            L_1FE2AD4:
            t6 = UnityEngine.Random.Range(0, x1);
            if (*(0x3B0729D) != 0) {
                f8 = t6;
                f9 = (float)((x20 < 0 ? -x20 : x20));
                x21 = (x20 < 0 ? -x20 : x20);
                goto L_1FE2B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t6;
            f9 = (float)((x20 < 0 ? -x20 : x20));
            x21 = (x20 < 0 ? -x20 : x20);
            L_1FE2B10:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_1FE2B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = (f8 * f9);
            L_1FE2B24:
            if (this.AllowCreditBeepAudio == 0) {
                x20 = ((((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8)) > x21 ? x21 : ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8))) * (x20 < 0 ? -1 : 1));
                goto L_1FE2B84;
            }
            if (((((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8)) > x21 ? x21 : ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8))) * (x20 < 0 ? -1 : 1)) < 1) {
                x20 = ((((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8)) > x21 ? x21 : ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8))) * (x20 < 0 ? -1 : 1));
                goto L_1FE2BDC;
            }
            if (this.CreditsUpAudioSource == 0) {
                x0 = this.CreditsUpAudioSource;
                goto L_1FE2BE4;
            }
            x0 = this.CreditsUpAudioSource;
            x20 = ((((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8)) > x21 ? x21 : ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) < this.CreditsAnimMinMovement ? this.CreditsAnimMinMovement : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8))) * (x20 < 0 ? -1 : 1));
            L_1FE2B7C:
            UnityEngine.AudioSource.Play(x0);
            L_1FE2B84:
            this.animatedValue = (this.animatedValue + x20);
            t7 = RealTime.get_time();
            this.nextCreditsLabelAnimUpdate = (t7 + this.TimeBetweenCreditLabelAnimUpdate);
            goto L_1FE2BC8;
            L_1FE2BA8:
            if (x8 == x9) goto L_1FE2BC8;
            this.isAnimatingPlayerCredits = 1;
            goto L_1FE2BC8;
            L_1FE2BBC:
            this.AllowCreditBeepAudio = 0;
            this.isAnimatingPlayerCredits = 0;
            this.animatedValue = x8;
            L_1FE2BC8:
            return;
            L_1FE2BDC:
            if (this.CreditsDownAudioSource != 0) {
                x0 = this.CreditsDownAudioSource;
                goto L_1FE2B7C;
            }
            x0 = this.CreditsDownAudioSource;
            L_1FE2BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE2BE8 Offset: 0x1FE2BE8
        private void StopCreditsAnimation(int playerCredits)
        {
            this.AllowCreditBeepAudio = 0;
            this.isAnimatingPlayerCredits = 0;
            this.animatedValue = playerCredits;
            return;
        }

        // RVA: 0x1FE2BF8 Offset: 0x1FE2BF8
        public void .ctor()
        {
            this.animatedValue = -1;
            this.CreditsAnimMinMovement = 0x32;
            this.CreditsAnimMaxLerp = *(0x2B43160);
            this.TimeBetweenCreditLabelAnimUpdate = 0x3d4c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
