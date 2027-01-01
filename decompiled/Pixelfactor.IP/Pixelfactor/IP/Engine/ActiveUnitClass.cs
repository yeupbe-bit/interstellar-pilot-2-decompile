// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1150
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveUnitClass : MonoBehaviour
    {
        // ---- Fields ----
        public float ThrusterDrawDistanceMultiplier; // 0x18
        public float DamageParticlesDrawDistanceMultiplier; // 0x1C
        public float AmbientSoundPlayFar; // 0x20
        public float AmbientSoundPlayNear; // 0x24
        public List<AudioSource> AmbientSounds; // 0x28
        public List<ParticleSystem> DamageFlameParticlePrefabs; // 0x30
        public float DamageParticlesDrawFar; // 0x38
        public float DamageParticlesDrawNear; // 0x3C
        public List<ParticleSystem> DamageSmokeParticlePrefabs; // 0x40
        public GameObject DestructionPrefab; // 0x48
        public float DestructionAnimMaxPlayDistance; // 0x50
        public List<AudioSource> DockedAmbientSounds; // 0x58
        public float DrawDistFar; // 0x60
        public float DrawDistNear; // 0x64
        public AudioSource HullHitAudioSource; // 0x68
        public float MaxCameraDistance; // 0x70
        public float MaxCameraHeight; // 0x74
        public float MinCameraDistance; // 0x78
        public float MinCameraHeight; // 0x7C
        public float RigidBodyAngularDrag; // 0x80
        public bool RigidBodyApplyConstraints; // 0x84
        public bool RigidBodyCreate; // 0x85
        public bool RigidBodyFreezeY; // 0x86
        public AudioSource ShieldDownAudioSource; // 0x88
        public AudioSource ShieldHitAudioSource; // 0x90
        public GameObject ShieldHitPrefab; // 0x98
        public AudioSource ShieldUpAudioSource; // 0xA0

        // ---- Methods ----

        // RVA: 0x1F3394C Offset: 0x1F3394C
        public float get_ThrusterDrawFar()
        {
            if ((*(0x3B0AC73) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F33990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC73) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F33990:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F339A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F339A0:
            if (*(0x3B067FB) != 0) goto L_1F339C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F339C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F339D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F339D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F33A8C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F33A8C;
            }
            if (MEM64(t1 + 0x20) == 0) {
                x0 = t1;
                goto L_1F33A8C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(t1 + 0x20) + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F33A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(t1 + 0x20) + 0x18);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F33A10:
            if (*(0x3B07B16) != 0) goto L_1F33A30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F33A30:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F33A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F33A44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F33A8C;
            if (x20 == 0) goto L_1F33A8C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xE8) >= MEM32(x20 + 0x18)) goto L_1F33A90;
            if (MEM64((x20 + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xE8)) + 0x20) == 0) goto L_1F33A8C;
            return x0;
            L_1F33A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F33A90:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F33A94 Offset: 0x1F33A94
        public float get_ThrusterDrawNear()
        {
            if ((*(0x3B0AC74) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F33AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC74) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F33AD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F33AE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F33AE8:
            if (*(0x3B067FB) != 0) goto L_1F33B08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F33B08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F33B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F33B1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F33BD4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F33BD4;
            }
            if (MEM64(t1 + 0x20) == 0) {
                x0 = t1;
                goto L_1F33BD4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(t1 + 0x20) + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F33B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(t1 + 0x20) + 0x18);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F33B58:
            if (*(0x3B07B16) != 0) goto L_1F33B78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F33B78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F33B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F33B8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F33BD4;
            if (x20 == 0) goto L_1F33BD4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xE8) >= MEM32(x20 + 0x18)) goto L_1F33BD8;
            if (MEM64((x20 + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xE8)) + 0x20) == 0) goto L_1F33BD4;
            return x0;
            L_1F33BD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F33BD8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F33BDC Offset: 0x1F33BDC
        public void .ctor()
        {
            if ((*(0x3B0AC75) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<AudioSource>));
                goto L_1F33C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AudioSource>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ParticleSystem>));
            *(0x3B0AC75) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<AudioSource>));
            L_1F33C3C:
            this.ThrusterDrawDistanceMultiplier = *(0x2B42600);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F33D5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.AmbientSounds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ParticleSystem>));
            if (x0 == 0) goto L_1F33D5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.DamageFlameParticlePrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            MEM64((this + 0x30) + 0x8) = *(0x2B425C0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ParticleSystem>));
            if (x0 == 0) goto L_1F33D5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.DamageSmokeParticlePrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            MEM32((this + 0x40) + 0x10) = 0x45fa0000;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F33D5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.DockedAmbientSounds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            this.MaxCameraDistance = ?;
            this.RigidBodyApplyConstraints = 0x101;
            this.DrawDistFar = *(0x2B425C8);
            this.RigidBodyFreezeY = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F33D5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
