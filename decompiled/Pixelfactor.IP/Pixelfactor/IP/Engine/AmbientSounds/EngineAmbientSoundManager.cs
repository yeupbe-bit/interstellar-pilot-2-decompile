// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AmbientSounds
// TypeDefIndex: 2296
// ============================================================================
namespace Pixelfactor.IP.Engine.AmbientSounds
{
    public class EngineAmbientSoundManager : MonoBehaviour
    {
        // ---- Fields ----
        private List<AmbientSound> ambientSounds; // 0x18
        private EngineASX engine; // 0x20

        // ---- Methods ----

        // RVA: 0x214E230 Offset: 0x214E230
        private void Awake()
        {
            if ((*(0x3B0BF58) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<EngineASX>()));
                goto L_214E264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<EngineASX>()));
            *(0x3B0BF58) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<EngineASX>()));
            L_214E264:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.engine = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
        }

        // RVA: 0x214E290 Offset: 0x214E290
        public AmbientSound PlayAmbientSound(AudioSource audioSourcePrefab, Transform parent, float volume = 1)
        {
            if ((*(0x3B0BF59) & 1) != 0) {
                f8 = f0;
                x1 = audioSourcePrefab;
                x19 = this;
                x2 = parent;
                x20 = parent;
                x21 = audioSourcePrefab;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = volume;
                goto L_214E320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AmbientSounds.AmbientSound));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Trying to play ambient sound without parent" /* string literal */);
            *(0x3B0BF59) = 1;
            f8 = f0;
            x23 = &slot(typeof(UnityEngine.Object));
            L_214E320:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_214E330;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_214E330:
            t1 = UnityEngine.Object.op_Inequality(parent, 0);
            if ((t1 & 1) == 0) goto L_214E4A8;
            if (this.engine == 0) {
                x0 = t1;
                goto L_214E534;
            }
            if (audioSourcePrefab == 0) {
                x0 = t1;
                goto L_214E534;
            }
            t2 = UnityEngine.Component.get_gameObject(audioSourcePrefab);
            if (MEM64(this.engine + 0x570) == 0) {
                x0 = t2;
                goto L_214E534;
            }
            t3 = Pixelfactor.IP.Engine.EnginePooler.GetPooledObjectOrCreate(MEM64(this.engine + 0x570), t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_214E534;
            }
            t4 = UnityEngine.GameObject.get_gameObject(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_214E534;
            }
            UnityEngine.GameObject.SetActive(t4, 1);
            t5 = UnityEngine.GameObject.GetComponent<object>(t3);
            if (t5 == 0) {
                x0 = t5;
                goto L_214E534;
            }
            UnityEngine.AudioSource.set_volume(t5, 0);
            t6 = UnityEngine.Component.get_transform(t5);
            if (parent == 0) {
                x0 = t6;
                goto L_214E534;
            }
            t7 = UnityEngine.Component.get_transform(parent);
            if (t7 == 0) {
                x0 = t7;
                goto L_214E534;
            }
            t8 = UnityEngine.Transform.get_position(t7);
            if (t6 == 0) {
                x0 = t8;
                goto L_214E534;
            }
            UnityEngine.Transform.set_position(t6, 0);
            UnityEngine.AudioSource.Play(t5);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AmbientSounds.AmbientSound));
            if (x0 == 0) goto L_214E534;
            MEM32(x0 + 0x10) = 0x3f800000;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t5);
            MEM64(x0 + 0x20) = parent;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), parent);
            MEM32(x0 + 0x10) = f8;
            if (this.ambientSounds == 0) {
                x0 = this.ambientSounds;
                goto L_214E534;
            }
            MEM32(this.ambientSounds + 0x1C) = (MEM32(this.ambientSounds + 0x1C) + 1);
            if (MEM64(this.ambientSounds + 0x10) == 0) {
                x0 = this.ambientSounds;
                goto L_214E534;
            }
            if (MEM64(this.ambientSounds + 0x18) >= MEM32(MEM64(this.ambientSounds + 0x10) + 0x18)) {
                x0 = this.ambientSounds;
                x22 = x0;
                x9 = methodof(System.Collections.Generic.List<AmbientSound>.Add());
                goto L_214E508;
            }
            MEM32(this.ambientSounds + 0x18) = (MEM64(this.ambientSounds + 0x18) + 1);
            MEM64((MEM64(this.ambientSounds + 0x10) + MEM64(this.ambientSounds + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.ambientSounds + 0x10) + MEM64(this.ambientSounds + 0x18)) + 0x20), x0);
            x22 = x0;
            goto L_214E51C;
            L_214E4A8:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_214E4C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_214E4C0:
            t9 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t9 & 1) == 0) {
                x22 = 0;
                goto L_214E51C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Trying to play ambient sound without parent" /* string literal */);
                goto L_214E4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Trying to play ambient sound without parent" /* string literal */);
            L_214E4F0:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            x22 = 0;
            goto L_214E51C;
            L_214E508:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_214E51C:
            return x22;
            L_214E534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214E538 Offset: 0x214E538
        public void Clear()
        {
            if ((*(0x3B0BF5A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214E564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.Clear()));
            *(0x3B0BF5A) = 1;
            L_214E564:
            if (this.ambientSounds == 0) goto L_214E5A4;
            MEM32(this.ambientSounds + 0x18) = 0;
            MEM32(this.ambientSounds + 0x1C) = (MEM32(this.ambientSounds + 0x1C) + 1);
            if (MEM32(this.ambientSounds + 0x18) < 1) goto L_214E598;
            System.Array.Clear(MEM64(this.ambientSounds + 0x10), 0, MEM32(this.ambientSounds + 0x18)); // tail call
            return;
            L_214E598:
            return;
            L_214E5A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214E5A8 Offset: 0x214E5A8
        private void Update()
        {
            if ((*(0x3B0BF5B) & 1) != 0) {
                x19 = this;
                goto L_214E600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF5B) = 1;
            L_214E600:
            if (this.ambientSounds == 0) {
                x0 = this.ambientSounds;
                goto L_214E724;
            }
            x0 = this.ambientSounds;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<AmbientSound>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<AmbientSound>.RemoveAt()));
            L_214E624:
            if (x20 >= MEM32(x0 + 0x18)) goto L_214E728;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_214E724;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(t1 + 0x18);
                goto L_214E658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x22 = MEM64(t1 + 0x18);
            L_214E658:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_214E700;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x20);
                goto L_214E680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21 + 0x20);
            L_214E680:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_214E6D0;
            }
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_214E724;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(x21 + 0x18));
            if (MEM64(x21 + 0x20) == 0) {
                x0 = t4;
                goto L_214E724;
            }
            t5 = UnityEngine.Transform.get_position(MEM64(x21 + 0x20));
            if (t4 == 0) {
                x0 = t5;
                goto L_214E724;
            }
            UnityEngine.Transform.set_position(t4, 0);
            goto L_214E718;
            L_214E6D0:
            if (this.engine == 0) goto L_214E724;
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_214E724;
            }
            t6 = UnityEngine.Component.get_gameObject(MEM64(x21 + 0x18));
            if (MEM64(this.engine + 0x570) == 0) {
                x0 = t6;
                goto L_214E724;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(this.engine + 0x570), t6);
            L_214E700:
            if (this.ambientSounds == 0) {
                x0 = this.ambientSounds;
                goto L_214E724;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.ambientSounds, x20);
            x20 = (x20 - 1);
            L_214E718:
            if (this.ambientSounds != 0) {
                x0 = this.ambientSounds;
                x20 = (x20 + 1);
                goto L_214E624;
            }
            x0 = this.ambientSounds;
            L_214E724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214E728:
            return;
        }

        // RVA: 0x214E73C Offset: 0x214E73C
        public void .ctor()
        {
            if ((*(0x3B0BF5C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AmbientSound>));
                goto L_214E77C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AmbientSound>));
            *(0x3B0BF5C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AmbientSound>));
            L_214E77C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_214E7C0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ambientSounds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_214E7C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
