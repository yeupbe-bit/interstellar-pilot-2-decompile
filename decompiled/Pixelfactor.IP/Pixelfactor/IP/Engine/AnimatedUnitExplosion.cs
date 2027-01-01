// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1304
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AnimatedUnitExplosion : MonoBehaviour
    {
        // ---- Fields ----
        public DebrisMaker DebrisPrefab; // 0x18
        private EngineASX engine; // 0x20
        private float expireTime; // 0x28
        public ExplosionClass[] ExplosionClasses; // 0x30
        public float ExplosionMaxInterval; // 0x38
        public float ExplosionMinInterval; // 0x3C
        public ExplosionClass FinalExplosionClass; // 0x40
        private bool instaDeath; // 0x48
        public float InstaDeathProbability; // 0x4C
        public float MaxDuration; // 0x50
        public float MinDuration; // 0x54
        public float NextExplosionTime; // 0x58
        public float HighDetailMaxDistance; // 0x5C
        public Unit Unit; // 0x60

        // ---- Methods ----

        // RVA: 0x1FA6DA0 Offset: 0x1FA6DA0
        public bool get_IsPlaying()
        {
            if ((*(0x3B0B146) & 1) != 0) {
                x19 = this;
                goto L_1FA6DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B146) = 1;
            L_1FA6DCC:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA6E2C;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_1FA6E1C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.Unit;
                goto L_1FA6E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.Unit;
            L_1FA6E04:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1FA6E1C:
            return 0;
            L_1FA6E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA6E30 Offset: 0x1FA6E30
        public void Play()
        {
            if ((*(0x3B0B147) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA6E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B147) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA6E74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FA6E84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FA6E84:
            if (*(0x3B067FB) != 0) goto L_1FA6EA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FA6EA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FA6EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FA6EB8:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0x20) + 0x40) == 0) goto L_1FA6FE0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64((this + 0x20) + 0x40) + 0x70);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA6EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64((this + 0x20) + 0x40) + 0x70);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA6EF4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1FA6F28;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_1FA6FE0;
            }
            if (MEM64(this.Unit + 0x70) == 0) {
                x0 = t1;
                goto L_1FA6FE0;
            }
            if (MEM32(MEM64(this.Unit + 0x70) + 0x64) <= this.HighDetailMaxDistance) {
                x8 = this.Unit;
                goto L_1FA6F44;
            }
            L_1FA6F28:
            this.instaDeath = 1;
            L_1FA6F30:
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.CreateFinalExplosion(this); // tail call
            return;
            L_1FA6F44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x8 + 0x90);
                goto L_1FA6F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x8 + 0x90);
            L_1FA6F58:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FA6FA8;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_1FA6FE0;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = MEM64(this.Unit + 0x90);
                goto L_1FA6FE0;
            }
            t3 = Pixelfactor.IP.Engine.DestructableUnit.get_AllowInstantDestruction(MEM64(this.Unit + 0x90));
            if ((t3 & 1) == 0) goto L_1FA6FA8;
            t4 = UnityEngine.Random.get_value();
            this.instaDeath = (t4 < 0 ? 1 : 0);
            if (t4 < 0) goto L_1FA6F30;
            goto L_1FA6FAC;
            L_1FA6FA8:
            this.instaDeath = 0;
            L_1FA6FAC:
            t5 = UnityEngine.Time.get_time();
            t6 = UnityEngine.Random.Range(0, x1);
            this.expireTime = (t5 + t6);
            return;
            L_1FA6FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7128 Offset: 0x1FA7128
        private void Update()
        {
            if ((*(0x3B0B148) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA7184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ExplosionClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cleaning up AnimatedUnitExplosion because it has no unit reference" /* string literal */);
            *(0x3B0B148) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA7184:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1FA7198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_1FA7198:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA7214;
            t2 = UnityEngine.Component.get_transform(this);
            if (this.Unit == 0) {
                x0 = t2;
                goto L_1FA72EC;
            }
            t3 = UnityEngine.Component.get_transform(this.Unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA72EC;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (t2 == 0) {
                x0 = t4;
                goto L_1FA72EC;
            }
            UnityEngine.Transform.set_position(t2, 0);
            t5 = UnityEngine.Time.get_time();
            if (t5 <= this.expireTime) goto L_1FA7258;
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.CreateFinalExplosion(this); // tail call
            return;
            L_1FA7214:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cleaning up AnimatedUnitExplosion because it has no unit reference" /* string literal */);
                goto L_1FA7234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cleaning up AnimatedUnitExplosion because it has no unit reference" /* string literal */);
            L_1FA7234:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.Cleanup(this); // tail call
            return;
            L_1FA7258:
            t6 = UnityEngine.Time.get_time();
            if (t6 <= this.NextExplosionTime) goto L_1FA72DC;
            t7 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.ExplosionClasses);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t7;
                goto L_1FA7298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t7;
            L_1FA7298:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1FA72B8;
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.CreateSmallExplosion(this, x20);
            L_1FA72B8:
            t9 = UnityEngine.Time.get_time();
            t10 = UnityEngine.Random.Range(0, x1);
            this.NextExplosionTime = (t9 + t10);
            L_1FA72DC:
            return;
            L_1FA72EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7364 Offset: 0x1FA7364
        private void Cleanup()
        {
            if ((*(0x3B0B149) & 1) != 0) {
                x19 = this;
                goto L_1FA7390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B149) = 1;
            L_1FA7390:
            this.Unit = 0;
            IL2CPP_WRITE_BARRIER((this + 0x60), 0);
            if (MEM64((this + 0x60) - 0x40) == 0) goto L_1FA741C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64((this + 0x60) - 0x40) + 0x570);
                goto L_1FA73C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64((this + 0x60) - 0x40) + 0x570);
            L_1FA73C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA7410;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FA741C;
            }
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM64(this.engine + 0x570) == 0) {
                x0 = t2;
                goto L_1FA741C;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(this.engine + 0x570), t2); // tail call
            return;
            L_1FA7410:
            return;
            L_1FA741C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA6FE4 Offset: 0x1FA6FE4
        public void CreateFinalExplosion()
        {
            if ((*(0x3B0B14A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA7018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B14A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA7018:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FinalExplosionClass;
                goto L_1FA702C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FinalExplosionClass;
            L_1FA702C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA706C;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1FA7124;
            }
            t2 = UnityEngine.Component.get_transform(this.Unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FA7124;
            }
            UnityEngine.Transform.get_position(t2);
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.CreateExplosion(this, this.FinalExplosionClass, x2);
            L_1FA706C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DebrisPrefab;
                goto L_1FA7080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DebrisPrefab;
            L_1FA7080:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FA7114;
            if (this.Unit == 0) {
                x0 = t3;
                goto L_1FA7124;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x70);
                goto L_1FA70B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit + 0x70);
            L_1FA70B0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FA7114;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1FA7124;
            }
            if (MEM64(this.Unit + 0x70) == 0) {
                x0 = this.Unit;
                goto L_1FA7124;
            }
            if (MEM32(MEM64(this.Unit + 0x70) + 0x64) >= 0) goto L_1FA7114;
            t5 = UnityEngine.Component.get_transform(this.Unit);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FA7124;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (this.DebrisPrefab == 0) {
                x0 = t6;
                goto L_1FA7124;
            }
            Pixelfactor.IP.Engine.DebrisMaker.CreateDebris(this.DebrisPrefab, this.engine, 0);
            L_1FA7114:
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.Cleanup(this); // tail call
            return;
            L_1FA7124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA72F0 Offset: 0x1FA72F0
        private void CreateSmallExplosion(ExplosionClass explosionClass)
        {
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.GetSmallExplosionPosition(this);
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1FA7360;
            }
            t1 = UnityEngine.Component.get_transform(this.Unit);
            if (explosionClass == 0) {
                x0 = t1;
                goto L_1FA7360;
            }
            Pixelfactor.IP.Engine.ExplosionClass.CreateExplosionEffect(explosionClass, this.engine, t1, 0); // tail call
            return;
            L_1FA7360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7420 Offset: 0x1FA7420
        private void CreateExplosion(ExplosionClass explosionClass, Vector3 position)
        {
            if (explosionClass == 0) {
                x0 = this;
                x1 = explosionClass;
                x2 = position;
                goto L_1FA7444;
            }
            Pixelfactor.IP.Engine.ExplosionClass.CreateExplosionEffect(explosionClass, this.engine, 0, 0); // tail call
            return;
            L_1FA7444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7448 Offset: 0x1FA7448
        private Vector3 GetSmallExplosionPosition()
        {
            if ((*(0x3B0B14B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FA74B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitDamageParticlesInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Could not get DamageParticlesInfo from ActiveUnit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Positioning explosion using shield ring radius" /* string literal */);
            *(0x3B0B14B) = 1;
            L_1FA74B8:
            if (this.Unit == 0) goto L_1FA7654;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x70);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FA74DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x70);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FA74DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FA7568;
            }
            if (this.Unit == 0) {
                x0 = t1;
                goto L_1FA7654;
            }
            if (MEM64(this.Unit + 0x70) == 0) {
                x0 = t1;
                goto L_1FA7654;
            }
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(this.Unit + 0x70) + 0x48));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FA7534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Debug));
            L_1FA7534:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FA7584;
            if (x20 == 0) {
                x0 = t3;
                goto L_1FA7654;
            }
            t4 = UnityEngine.Component.get_transform(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FA7654;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            x0 = t5;
            goto L_1FA7634;
            L_1FA7568:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FA7578;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FA7578:
            x8 = &slot("Positioning explosion using shield ring radius" /* string literal */);
            goto L_1FA759C;
            L_1FA7584:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FA7594;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FA7594:
            x8 = &slot("Could not get DamageParticlesInfo from ActiveUnit" /* string literal */);
            L_1FA759C:
            UnityEngine.Debug.LogWarning(MEM64(x8), this);
            t6 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FA7654;
            }
            UnityEngine.Transform.get_position(t6);
            t7 = UnityEngine.Random.get_rotation();
            if (this.Unit == 0) {
                x0 = t7;
                goto L_1FA7654;
            }
            if (MEM64(this.Unit + 0xE0) == 0) {
                x0 = MEM64(this.Unit + 0xE0);
                goto L_1FA7654;
            }
            t8 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.Unit + 0xE0));
            t9 = UnityEngine.Quaternion.op_Multiply(0, x1);
            x0 = t9;
            L_1FA7634:
            return x0;
            L_1FA7654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7658 Offset: 0x1FA7658
        public void .ctor()
        {
            this.MinDuration = 0x3f800000;
            this.ExplosionMaxInterval = *(0x2B42DA8);
            this.InstaDeathProbability = *(0x2B42DB0);
            this.HighDetailMaxDistance = 0x43fa0000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
