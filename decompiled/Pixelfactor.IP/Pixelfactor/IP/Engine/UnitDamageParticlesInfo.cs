// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1211
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitDamageParticlesInfo : UnitFX
    {
        // ---- Fields ----
        public float Duration; // 0x2C
        private float expiryTime; // 0x30
        private ParticleSystem flameParticleSystem; // 0x38
        private bool isPlaying; // 0x40
        private ParticleSystem plumeParticleSystem; // 0x48

        // ---- Methods ----

        // RVA: 0x1F5B160 Offset: 0x1F5B160
        public void Play()
        {
            this.isPlaying = 1;
            return;
        }

        // RVA: 0x1F5B16C Offset: 0x1F5B16C
        protected override void awake()
        {
            if ((*(0x3B0AE01) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F5B198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.Add()));
            *(0x3B0AE01) = 1;
            L_1F5B198:
            if (MEM64(this + 0x18) == 0) goto L_1F5B218;
            if (MEM64(MEM64(this + 0x18) + 0x48) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x48);
                goto L_1F5B218;
            }
            MEM32(MEM64(MEM64(this + 0x18) + 0x48) + 0x1C) = (MEM32(MEM64(MEM64(this + 0x18) + 0x48) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x10) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x48);
                goto L_1F5B218;
            }
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x18) >= MEM32(MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.Add());
                goto L_1F5B1FC;
            }
            MEM32(MEM64(MEM64(this + 0x18) + 0x48) + 0x18) = (MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x10) + MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x10) + MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x18)) + 0x20), this); // tail call
            return;
            L_1F5B1FC:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x10) + MEM64(MEM64(MEM64(this + 0x18) + 0x48) + 0x18)) + 0x20), this); // tail call
            return;
            L_1F5B218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5B220 Offset: 0x1F5B220
        protected override void OnFxActive()
        {
            Pixelfactor.IP.Engine.UnitDamageParticlesInfo.CreateParticles(this);
            t1 = UnityEngine.Time.get_time();
            this.expiryTime = (t1 + this.Duration);
            return;
        }

        // RVA: 0x1F5B4F4 Offset: 0x1F5B4F4
        protected override void update()
        {
            if (this.isPlaying == 0) goto L_1F5B51C;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.expiryTime) goto L_1F5B51C;
            this.isPlaying = 0;
            L_1F5B51C:
            return;
        }

        // RVA: 0x1F5B528 Offset: 0x1F5B528
        protected override bool ShouldBeActive()
        {
            if (this.isPlaying == 0) goto L_1F5B534;
            return Pixelfactor.IP.Engine.UnitFX.ShouldBeActive(this); // tail call
            L_1F5B534:
            return 0;
        }

        // RVA: 0x1F5B5D0 Offset: 0x1F5B5D0
        protected override void RecycleObjects()
        {
            if ((*(0x3B0AE02) & 1) != 0) {
                x20 = this;
                goto L_1F5B604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE02) = 1;
            L_1F5B604:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F5B85C;
            }
            t1 = Pixelfactor.IP.Engine.ActiveUnit.get_Engine(MEM64(this + 0x18));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F5B634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F5B634:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F5B848;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (this + 0x48);
                x22 = this.plumeParticleSystem;
                goto L_1F5B660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (this + 0x48);
            x22 = this.plumeParticleSystem;
            L_1F5B660:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F5B740;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F5B85C;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(x21));
            if (t4 == 0) {
                x0 = t4;
                goto L_1F5B85C;
            }
            t5 = UnityEngine.Transform.get_parent(t4);
            t6 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                x23 = t6;
                goto L_1F5B6B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            x23 = t6;
            L_1F5B6B8:
            t7 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t7 & 1) == 0) goto L_1F5B740;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F5B85C;
            }
            UnityEngine.ParticleSystem.Stop(MEM64(x21));
            if (x19 == 0) goto L_1F5B85C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x570);
                goto L_1F5B6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x19 + 0x570);
            L_1F5B6F4:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) goto L_1F5B730;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F5B85C;
            }
            t9 = UnityEngine.Component.get_gameObject(MEM64(x21));
            if (MEM64(x19 + 0x570) == 0) {
                x0 = t9;
                goto L_1F5B85C;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(x19 + 0x570), t9);
            L_1F5B730:
            MEM64(x21) = 0;
            IL2CPP_WRITE_BARRIER(x21, 0);
            L_1F5B740:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (this + 0x38);
                x22 = this.flameParticleSystem;
                goto L_1F5B758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (this + 0x38);
            x22 = this.flameParticleSystem;
            L_1F5B758:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) goto L_1F5B848;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F5B85C;
            }
            t11 = UnityEngine.Component.get_transform(MEM64(x21));
            if (t11 == 0) {
                x0 = t11;
                goto L_1F5B85C;
            }
            t12 = UnityEngine.Transform.get_parent(t11);
            t13 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t13;
                x22 = t12;
                goto L_1F5B7B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t13;
            x22 = t12;
            L_1F5B7B0:
            t14 = UnityEngine.Object.op_Equality(x22, x20);
            if ((t14 & 1) == 0) goto L_1F5B848;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F5B85C;
            }
            UnityEngine.ParticleSystem.Stop(MEM64(x21));
            if (x19 == 0) goto L_1F5B85C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x570);
                goto L_1F5B7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(x19 + 0x570);
            L_1F5B7EC:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) goto L_1F5B828;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F5B85C;
            }
            t16 = UnityEngine.Component.get_gameObject(MEM64(x21));
            if (MEM64(x19 + 0x570) == 0) {
                x0 = t16;
                goto L_1F5B85C;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(x19 + 0x570), t16);
            L_1F5B828:
            MEM64(x21) = 0;
            IL2CPP_WRITE_BARRIER(x21, 0); // tail call
            return;
            L_1F5B848:
            return;
            L_1F5B85C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5B248 Offset: 0x1F5B248
        private void CreateParticles()
        {
            if ((*(0x3B0AE03) & 1) != 0) {
                x19 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F5B298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE03) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F5B298:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = (this + 0x48);
                x21 = this.plumeParticleSystem;
                goto L_1F5B2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = (this + 0x48);
            x21 = this.plumeParticleSystem;
            L_1F5B2B0:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ParticleSystem>()));
                goto L_1F5B3B0;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1F5B4F0;
            }
            if (MEM64(MEM64(this + 0x18) + 0x30) == 0) {
                x0 = t1;
                goto L_1F5B4F0;
            }
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(this + 0x18) + 0x30) + 0x40));
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1F5B4F0;
            }
            t3 = Pixelfactor.IP.Engine.ActiveUnit.get_Engine(MEM64(this + 0x18));
            if (t2 == 0) {
                x0 = t3;
                goto L_1F5B4F0;
            }
            t4 = UnityEngine.Component.get_gameObject(t2);
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_1F5B4F0;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t5 == 0) {
                x0 = t5;
                goto L_1F5B4F0;
            }
            UnityEngine.Transform.get_position(t5);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F5B4F0;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F5B4F0;
            }
            t7 = UnityEngine.Transform.get_rotation(t6);
            if (t3 == 0) {
                x0 = t7;
                goto L_1F5B4F0;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.PlayPooledParticleSystem(t3, t4, 0, x3);
            MEM64(x20) = t8;
            IL2CPP_WRITE_BARRIER(x20, t8);
            x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ParticleSystem>()));
            L_1F5B3B0:
            Pixelfactor.IP.Engine.UnitDamageParticlesInfo.InitialiseParticleSystem(this, this.plumeParticleSystem);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = (this + 0x38);
                x21 = this.flameParticleSystem;
                goto L_1F5B3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = (this + 0x38);
            x21 = this.flameParticleSystem;
            L_1F5B3D4:
            t9 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t9 & 1) == 0) goto L_1F5B4CC;
            if (MEM64(this + 0x18) == 0) {
                x0 = t9;
                goto L_1F5B4F0;
            }
            if (MEM64(MEM64(this + 0x18) + 0x30) == 0) {
                x0 = t9;
                goto L_1F5B4F0;
            }
            t10 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(this + 0x18) + 0x30) + 0x30));
            if (MEM64(this + 0x18) == 0) {
                x0 = t10;
                goto L_1F5B4F0;
            }
            t11 = Pixelfactor.IP.Engine.ActiveUnit.get_Engine(MEM64(this + 0x18));
            if (t10 == 0) {
                x0 = t11;
                goto L_1F5B4F0;
            }
            t12 = UnityEngine.Component.get_gameObject(t10);
            if (MEM64(this + 0x18) == 0) {
                x0 = t12;
                goto L_1F5B4F0;
            }
            t13 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t13 == 0) {
                x0 = t13;
                goto L_1F5B4F0;
            }
            UnityEngine.Transform.get_position(t13);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F5B4F0;
            }
            t14 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t14 == 0) {
                x0 = t14;
                goto L_1F5B4F0;
            }
            t15 = UnityEngine.Transform.get_rotation(t14);
            if (t11 == 0) {
                x0 = t15;
                goto L_1F5B4F0;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.PlayPooledParticleSystem(t11, t12, 0, x3);
            MEM64(x20) = t16;
            IL2CPP_WRITE_BARRIER(x20, t16);
            L_1F5B4CC:
            Pixelfactor.IP.Engine.UnitDamageParticlesInfo.InitialiseParticleSystem(this, this.flameParticleSystem); // tail call
            return;
            L_1F5B4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5B864 Offset: 0x1F5B864
        private void InitialiseParticleSystem(ParticleSystem p)
        {
            if (p == 0) {
                x0 = this;
                x1 = p;
                goto L_1F5B940;
            }
            t1 = UnityEngine.Component.get_transform(p);
            t2 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F5B940;
            }
            UnityEngine.Transform.SetParent(t1, t2);
            t3 = UnityEngine.Component.get_transform(p);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F5B940;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (t3 == 0) {
                x0 = t5;
                goto L_1F5B940;
            }
            UnityEngine.Transform.set_position(t3, 0);
            t6 = UnityEngine.Component.get_transform(p);
            if (*(0x3B06670) != 0) {
                x0 = t6;
                x19 = t6;
                goto L_1F5B910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x19 = t6;
            L_1F5B910:
            if (x19 == 0) goto L_1F5B940;
            UnityEngine.Transform.set_localRotation(x19, 0); // tail call
            return;
            L_1F5B940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5B944 Offset: 0x1F5B944
        public void .ctor()
        {
            this.Duration = 0x41400000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
