// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1058
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DockAmbientSoundPlayer : MonoBehaviour
    {
        // ---- Fields ----
        public Unit CurrentShip; // 0x18
        public int MaxConcurrentSounds; // 0x20
        public float MaxTimeBeforePlay; // 0x24
        public float MinTimeBeforePlay; // 0x28
        private float nextSoundPlay; // 0x2C
        private List<DockAmbientSoundPlayer.PlayingSound> playingSounds; // 0x30

        // ---- Methods ----

        // RVA: 0x1F07288 Offset: 0x1F07288
        private AudioSource TryGetDockAmbientSound()
        {
            if ((*(0x3B0AAC8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F072F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAC8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F072F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CurrentShip;
                goto L_1F07308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CurrentShip;
            L_1F07308:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F074FC;
            if (this.CurrentShip == 0) {
                x0 = t1;
                goto L_1F07520;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.CurrentShip + 0x70);
                goto L_1F07338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.CurrentShip + 0x70);
            L_1F07338:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F074FC;
            if (this.CurrentShip == 0) {
                x0 = t2;
                goto L_1F07520;
            }
            if (MEM64(this.CurrentShip + 0x70) == 0) {
                x0 = t2;
                goto L_1F07520;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.CurrentShip + 0x70) + 0x30);
                goto L_1F07370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.CurrentShip + 0x70) + 0x30);
            L_1F07370:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F074FC;
            if (this.CurrentShip == 0) {
                x0 = t3;
                goto L_1F07520;
            }
            if (MEM64(this.CurrentShip + 0x70) == 0) {
                x0 = t3;
                goto L_1F07520;
            }
            if (MEM64(MEM64(this.CurrentShip + 0x70) + 0x30) == 0) {
                x0 = t3;
                goto L_1F07520;
            }
            t4 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(this.CurrentShip + 0x70) + 0x30) + 0x58));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F073C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_1F073C8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F074FC;
            if (x20 == 0) {
                x0 = t5;
                goto L_1F07520;
            }
            t6 = UnityEngine.Component.get_gameObject(x20);
            if (this.CurrentShip == 0) {
                x0 = t6;
                goto L_1F07520;
            }
            t7 = UnityEngine.Component.get_transform(this.CurrentShip);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F07520;
            }
            UnityEngine.Transform.get_position(t7);
            if (*(0x3B06670) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = t6;
                goto L_1F0743C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = t6;
            L_1F0743C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
                f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
                f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
                f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1F0746C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
            f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
            f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
            f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1F0746C:
            t8 = UnityEngine.Object.Instantiate<object>(x20, MEM64(x21), x2);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F07520;
            }
            t9 = UnityEngine.GameObject.get_transform(t8);
            t10 = UnityEngine.Component.get_transform(this);
            if (t9 == 0) {
                x0 = t10;
                goto L_1F07520;
            }
            UnityEngine.Transform.SetParent(t9, t10, 1);
            return UnityEngine.GameObject.GetComponent<object>(t8); // tail call
            L_1F074FC:
            return 0;
            L_1F07520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F07524 Offset: 0x1F07524
        private void Update()
        {
            if ((*(0x3B0AAC9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F07590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAC9) = 1;
            L_1F07590:
            local_8 = 0;
            if (this.playingSounds == 0) goto L_1F07758;
            if (MEM32(this.playingSounds + 0x18) >= this.MaxConcurrentSounds) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F076AC;
            }
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t1 <= this.nextSoundPlay) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F076AC;
            }
            t2 = Pixelfactor.IP.Engine.DockAmbientSoundPlayer.TryGetDockAmbientSound(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F075E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F075E8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F07688;
            if (x21 == 0) {
                x0 = t3;
                goto L_1F07758;
            }
            UnityEngine.AudioSource.Play(x21);
            local_8 = x21;
            IL2CPP_WRITE_BARRIER((sp + 8), x21);
            if (this.playingSounds == 0) goto L_1F07758;
            MEM32(this.playingSounds + 0x1C) = (MEM32(this.playingSounds + 0x1C) + 1);
            if (MEM64(this.playingSounds + 0x10) == 0) {
                x1 = x21;
                goto L_1F07758;
            }
            if (MEM64(this.playingSounds + 0x18) >= MEM32(MEM64(this.playingSounds + 0x10) + 0x18)) {
                x1 = x21;
                x20 = this.playingSounds;
                x9 = methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.Add());
                goto L_1F07674;
            }
            MEM32(this.playingSounds + 0x18) = (MEM64(this.playingSounds + 0x18) + 1);
            MEM64((MEM64(this.playingSounds + 0x10) + MEM64(this.playingSounds + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.playingSounds + 0x10) + MEM64(this.playingSounds + 0x18)) + 0x20), 0);
            goto L_1F07688;
            L_1F07674:
            System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.AddWithResize(x20, x1);
            L_1F07688:
            t4 = UnityEngine.Time.get_realtimeSinceStartup();
            t5 = UnityEngine.Random.Range(0, x1);
            this.nextSoundPlay = (t4 + t5);
            L_1F076AC:
            if (this.playingSounds == 0) {
                x0 = this.playingSounds;
                goto L_1F07758;
            }
            x0 = this.playingSounds;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item()));
            x24 = &slot(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.RemoveAt()));
            L_1F076C8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F0775C;
            t6 = System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item(x0, x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F07758;
            }
            t7 = UnityEngine.AudioSource.get_isPlaying(t6);
            if ((t7 & 1) != 0) goto L_1F0774C;
            if (this.playingSounds == 0) {
                x0 = this.playingSounds;
                goto L_1F07758;
            }
            t8 = System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item(this.playingSounds, x20);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F07758;
            }
            t9 = UnityEngine.Component.get_gameObject(t8);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t9;
                goto L_1F07728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t9;
            L_1F07728:
            UnityEngine.Object.Destroy(x21);
            if (this.playingSounds == 0) {
                x0 = this.playingSounds;
                goto L_1F07758;
            }
            System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.RemoveAt(this.playingSounds, x20);
            x20 = (x20 - 1);
            L_1F0774C:
            if (this.playingSounds != 0) {
                x0 = this.playingSounds;
                x20 = (x20 + 1);
                goto L_1F076C8;
            }
            x0 = this.playingSounds;
            L_1F07758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0775C:
            return;
        }

        // RVA: 0x1F07778 Offset: 0x1F07778
        private void OnDisable()
        {
        }

        // RVA: 0x1F0777C Offset: 0x1F0777C
        private void DestroyDockAmbientSounds()
        {
            if ((*(0x3B0AACA) & 1) != 0) {
                x19 = this;
                goto L_1F077D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AACA) = 1;
            L_1F077D0:
            if (this.playingSounds == 0) {
                x0 = this.playingSounds;
                goto L_1F07894;
            }
            x0 = this.playingSounds;
            x21 = &slot(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.RemoveAt()));
            L_1F077F0:
            if (MEM32(x0 + 0x18) <= 0) goto L_1F07898;
            t1 = System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item(x0, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F07820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_1F07820:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F0788C;
            if (this.playingSounds == 0) {
                x0 = this.playingSounds;
                goto L_1F07894;
            }
            t3 = System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.get_Item(this.playingSounds, 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F07894;
            }
            t4 = UnityEngine.Component.get_gameObject(t3);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F0786C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_1F0786C:
            UnityEngine.Object.Destroy(x20);
            if (this.playingSounds == 0) {
                x0 = this.playingSounds;
                goto L_1F07894;
            }
            System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.RemoveAt(this.playingSounds, 0);
            L_1F0788C:
            if (this.playingSounds != 0) {
                x0 = this.playingSounds;
                goto L_1F077F0;
            }
            x0 = this.playingSounds;
            L_1F07894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F07898:
            return;
        }

        // RVA: 0x1F078A8 Offset: 0x1F078A8
        public void .ctor()
        {
            if ((*(0x3B0AACB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>));
                goto L_1F078E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>));
            *(0x3B0AACB) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>));
            L_1F078E8:
            this.MaxConcurrentSounds = 3;
            this.MaxTimeBeforePlay = *(0x2B424B8);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F07940;
            System.Collections.Generic.List<DockAmbientSoundPlayer.PlayingSound>.ctor(x0);
            this.playingSounds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F07940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
