// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1258
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DebrisSimple : MonoBehaviour
    {
        // ---- Fields ----
        public float Duration; // 0x18
        private EngineASX engine; // 0x20
        private float expireTime; // 0x28
        public float MaxMoveSpeed; // 0x2C
        public float MaxRotationSpeed; // 0x30
        public float MinMoveSpeed; // 0x34
        public float MinRotationSpeed; // 0x38
        private float moveSpeed; // 0x3C
        private Vector3 moveVector; // 0x40
        private Vector3 rotateAngles; // 0x4C
        private List<ParticleSystem> trailParticlesSystems; // 0x58
        public ParticleSystem[] TrailParticleSystems; // 0x60

        // ---- Methods ----

        // RVA: 0x1F6CAF4 Offset: 0x1F6CAF4
        public void Play(EngineASX engine)
        {
            if ((*(0x3B0AECE) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_1F6CB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.Clear()));
            *(0x3B0AECE) = 1;
            L_1F6CB3C:
            if (this.trailParticlesSystems == 0) goto L_1F6CD8C;
            MEM32(this.trailParticlesSystems + 0x18) = 0;
            MEM32(this.trailParticlesSystems + 0x1C) = (MEM32(this.trailParticlesSystems + 0x1C) + 1);
            if (MEM32(this.trailParticlesSystems + 0x18) < 1) {
                x2 = MEM32(this.trailParticlesSystems + 0x18);
                goto L_1F6CB68;
            }
            System.Array.Clear(MEM64(this.trailParticlesSystems + 0x10), 0, MEM32(this.trailParticlesSystems + 0x18));
            L_1F6CB68:
            this.engine = engine;
            IL2CPP_WRITE_BARRIER((this + 0x20), engine);
            t1 = UnityEngine.Random.Range(0, x1);
            MEM32((this + 0x20) + 0x1C) = t1;
            t2 = UnityEngine.Random.Range(0, x1);
            t3 = UnityEngine.Random.Range(0, x1);
            t4 = UnityEngine.Random.Range(0, x1);
            MEM64((this + 0x20) + 0x2C) = t2;
            MEM64((this + 0x20) + 0x34) = t3;
            MEM32((this + 0x20) + 0x34) = t4;
            t5 = UnityEngine.Random.get_value();
            if (t5 <= ?) {
                f8 = ?;
                goto L_1F6CBFC;
            }
            this.rotateAngles = (-this.rotateAngles);
            f8 = ?;
            L_1F6CBFC:
            t6 = UnityEngine.Random.get_value();
            if (t6 <= f8) goto L_1F6CC18;
            MEM32(this + 0x50) = (-MEM32(this + 0x50));
            L_1F6CC18:
            t7 = UnityEngine.Random.get_value();
            if (t7 <= f8) goto L_1F6CC34;
            MEM32(this + 0x54) = (-MEM32(this + 0x54));
            L_1F6CC34:
            t8 = UnityEngine.Component.get_transform(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F6CD8C;
            }
            t9 = UnityEngine.Transform.get_forward(t8);
            this.moveVector = (f0 * this.moveSpeed);
            MEM64(this + 0x48) = (f1 * this.moveSpeed);
            MEM32(this + 0x48) = (f2 * this.moveSpeed);
            if (this.TrailParticleSystems == 0) {
                x0 = t9;
                goto L_1F6CD8C;
            }
            x0 = t9;
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<ParticleSystem>.Add()));
            x8 = this.TrailParticleSystems;
            L_1F6CC78:
            if (x22 >= MEM32(x8 + 0x18)) goto L_1F6CD90;
            if (x22 >= MEM32(x8 + 0x18)) goto L_1F6CDBC;
            if (MEM64((x8 + x22) + 0x20) == 0) {
                x0 = MEM64((x8 + x22) + 0x20);
                goto L_1F6CD8C;
            }
            t10 = UnityEngine.Component.get_gameObject(MEM64((x8 + x22) + 0x20));
            t11 = UnityEngine.Component.get_transform(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1F6CD8C;
            }
            UnityEngine.Transform.get_position(t11);
            t12 = UnityEngine.Component.get_transform(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F6CD8C;
            }
            t13 = UnityEngine.Transform.get_rotation(t12);
            if (engine == 0) {
                x0 = t13;
                goto L_1F6CD8C;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.PlayPooledParticleSystem(engine, t10, 0, x3);
            if (this.trailParticlesSystems == 0) {
                x0 = t14;
                goto L_1F6CD8C;
            }
            MEM32(this.trailParticlesSystems + 0x1C) = (MEM32(this.trailParticlesSystems + 0x1C) + 1);
            if (MEM64(this.trailParticlesSystems + 0x10) == 0) {
                x0 = t14;
                goto L_1F6CD8C;
            }
            if (MEM64(this.trailParticlesSystems + 0x18) >= MEM32(MEM64(this.trailParticlesSystems + 0x10) + 0x18)) {
                x1 = t14;
                x10 = MEM64(x23);
                x8 = this.trailParticlesSystems;
                goto L_1F6CD6C;
            }
            MEM32(this.trailParticlesSystems + 0x18) = (MEM64(this.trailParticlesSystems + 0x18) + 1);
            MEM64((MEM64(this.trailParticlesSystems + 0x10) + MEM64(this.trailParticlesSystems + 0x18)) + 0x20) = t14;
            IL2CPP_WRITE_BARRIER(((MEM64(this.trailParticlesSystems + 0x10) + MEM64(this.trailParticlesSystems + 0x18)) + 0x20), t14);
            goto L_1F6CD80;
            L_1F6CD6C:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1F6CD80:
            if (this.TrailParticleSystems != 0) {
                x22 = (x22 + 1);
                x8 = this.TrailParticleSystems;
                goto L_1F6CC78;
            }
            L_1F6CD8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6CD90:
            t15 = UnityEngine.Time.get_time();
            this.expireTime = (t15 + this.Duration);
            return;
            L_1F6CDBC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F6CDC0 Offset: 0x1F6CDC0
        public void Stop()
        {
            if ((*(0x3B0AECF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6CE14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AECF) = 1;
            L_1F6CE14:
            if (this.engine == 0) goto L_1F6CF48;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x570);
                goto L_1F6CE38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x570);
            L_1F6CE38:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F6CF00;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F6CF48;
            }
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM64(this.engine + 0x570) == 0) {
                x0 = t2;
                goto L_1F6CF48;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(this.engine + 0x570), t2);
            if (this.trailParticlesSystems == 0) {
                x0 = this.trailParticlesSystems;
                goto L_1F6CF48;
            }
            x0 = this.trailParticlesSystems;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<ParticleSystem>.get_Item()));
            L_1F6CE8C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F6CF08;
            t3 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F6CF48;
            }
            UnityEngine.ParticleSystem.Stop(t3);
            if (this.engine == 0) goto L_1F6CF48;
            if (this.trailParticlesSystems == 0) {
                x0 = this.trailParticlesSystems;
                goto L_1F6CF48;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(this.trailParticlesSystems, x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F6CF48;
            }
            t5 = UnityEngine.Component.get_gameObject(t4);
            if (MEM64(this.engine + 0x570) == 0) {
                x0 = t5;
                goto L_1F6CF48;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(this.engine + 0x570), t5);
            if (this.trailParticlesSystems != 0) {
                x0 = this.trailParticlesSystems;
                x20 = (x20 + 1);
                goto L_1F6CE8C;
            }
            x0 = this.trailParticlesSystems;
            goto L_1F6CF48;
            L_1F6CF00:
            if (this.trailParticlesSystems == 0) {
                x0 = this.trailParticlesSystems;
                goto L_1F6CF48;
            }
            x0 = this.trailParticlesSystems;
            L_1F6CF08:
            MEM32(x0 + 0x18) = 0;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM32(x0 + 0x18) < 1) goto L_1F6CF38;
            System.Array.Clear(MEM64(x0 + 0x10), 0, MEM32(x0 + 0x18)); // tail call
            return;
            L_1F6CF38:
            return;
            L_1F6CF48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6CF4C Offset: 0x1F6CF4C
        private void Update()
        {
            if ((*(0x3B0AED0) & 1) != 0) {
                x19 = this;
                goto L_1F6CF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.get_Item()));
            *(0x3B0AED0) = 1;
            L_1F6CF90:
            t1 = UnityEngine.Component.get_transform(this);
            t2 = UnityEngine.Time.get_deltaTime();
            if (t1 == 0) goto L_1F6D084;
            UnityEngine.Transform.Translate(t1, 0, 0);
            t3 = UnityEngine.Component.get_transform(this);
            t4 = UnityEngine.Time.get_deltaTime();
            if (t3 == 0) goto L_1F6D084;
            UnityEngine.Transform.Rotate(t3, 0);
            if (this.trailParticlesSystems == 0) {
                x0 = this.trailParticlesSystems;
                goto L_1F6D084;
            }
            x0 = this.trailParticlesSystems;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<ParticleSystem>.get_Item()));
            L_1F6D028:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F6D088;
            t5 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F6D084;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            t7 = UnityEngine.Component.get_transform(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F6D084;
            }
            t8 = UnityEngine.Transform.get_position(t7);
            if (t6 == 0) {
                x0 = t8;
                goto L_1F6D084;
            }
            UnityEngine.Transform.set_position(t6, 0);
            if (this.trailParticlesSystems != 0) {
                x0 = this.trailParticlesSystems;
                x20 = (x20 + 1);
                goto L_1F6D028;
            }
            x0 = this.trailParticlesSystems;
            L_1F6D084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6D088:
            t9 = UnityEngine.Time.get_time();
            if (t9 <= this.expireTime) goto L_1F6D0B8;
            Pixelfactor.IP.Engine.DebrisSimple.Stop(this); // tail call
            return;
            L_1F6D0B8:
            return;
        }

        // RVA: 0x1F6D0D0 Offset: 0x1F6D0D0
        public void .ctor()
        {
            if ((*(0x3B0AED1) & 1) != 0) {
                x19 = this;
                goto L_1F6D10C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ParticleSystem>));
            *(0x3B0AED1) = 1;
            L_1F6D10C:
            this.Duration = 0x41200000;
            this.MaxMoveSpeed = *(0x2B42BA0);
            if (*(0x3B0666E) != 0) goto L_1F6D140;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            L_1F6D140:
            this.moveVector = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x48);
            MEM32(this + 0x48) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x50);
            if (*(0x3B0666F) != 0) {
                x21 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
                x8 = typeof(UnityEngine.Vector3);
                goto L_1F6D188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
            x8 = typeof(UnityEngine.Vector3);
            L_1F6D188:
            this.rotateAngles = MEM64(MEM64(x8 + 0xB8));
            MEM32(this + 0x54) = MEM32(MEM64(x8 + 0xB8) + 0x8);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F6D1E4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.trailParticlesSystems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F6D1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
