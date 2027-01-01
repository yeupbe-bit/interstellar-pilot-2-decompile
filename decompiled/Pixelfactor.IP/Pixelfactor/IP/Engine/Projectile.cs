// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1180
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Projectile : MonoBehaviour
    {
        // ---- Fields ----
        private Countermeasure countermeasure; // 0x18
        private DamageType damageType; // 0x20
        private EngineASX engine; // 0x28
        private double fireTime; // 0x30
        private Missile missile; // 0x38
        public ProjectileClass ProjectileClass; // 0x40
        private float remainingMovement; // 0x48
        private Unit sourceUnit; // 0x50
        private Unit target; // 0x58
        internal Collider targetCollider; // 0x60
        private Rigidbody targetRigidBody; // 0x68
        private Unit unit; // 0x70
        private Rigidbody rBody; // 0x78
        internal Vector3 targetLocalPosition; // 0x80

        // ---- Methods ----

        // RVA: 0x1F3EE98 Offset: 0x1F3EE98
        public Rigidbody get_RBody()
        {
            return this.rBody;
        }

        // RVA: 0x1F3EEA0 Offset: 0x1F3EEA0
        public bool get_IsMine()
        {
            if (this.ProjectileClass == 0) {
                x0 = this;
                goto L_1F3EEB8;
            }
            return MEM8(this.ProjectileClass + 0x7D);
            L_1F3EEB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3EEBC Offset: 0x1F3EEBC
        public Missile get_Missile()
        {
            return this.missile;
        }

        // RVA: 0x1F3EEC4 Offset: 0x1F3EEC4
        public bool get_IsMissile()
        {
            if ((*(0x3B0ACD4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F3EEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F3EEF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.missile;
                goto L_1F3EF0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.missile;
            L_1F3EF0C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1F3EF24 Offset: 0x1F3EF24
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F3EF2C Offset: 0x1F3EF2C
        public Faction get_SourceFaction()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F3EF44;
            }
            return MEM64(this.unit + 0xA8);
            L_1F3EF44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3EF48 Offset: 0x1F3EF48
        public double get_FireTime()
        {
            return this;
        }

        // RVA: 0x1F3EF50 Offset: 0x1F3EF50
        public void set_FireTime(double value)
        {
            this.fireTime = f0;
            return;
        }

        // RVA: 0x1F3EF58 Offset: 0x1F3EF58
        public double get_LifeTime()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F3EF78;
            }
            return this;
            L_1F3EF78:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F3EF7C Offset: 0x1F3EF7C
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F3EF84 Offset: 0x1F3EF84
        public Unit get_Target()
        {
            return this.target;
        }

        // RVA: 0x1F3DB18 Offset: 0x1F3DB18
        public void set_Target(Unit value)
        {
            if ((*(0x3B0ACD5) & 1) != 0) {
                x1 = value;
                x20 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F3DB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD5) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F3DB54:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = (this + 0x58);
                x22 = this.target;
                goto L_1F3DB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = (this + 0x58);
            x22 = this.target;
            L_1F3DB6C:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F3DC34;
            this.target = value;
            IL2CPP_WRITE_BARRIER(x19, value);
            this.targetRigidBody = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            this.targetCollider = 0;
            IL2CPP_WRITE_BARRIER((this + 0x60), 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x68);
                x22 = this.target;
                goto L_1F3DBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x68);
            x22 = this.target;
            L_1F3DBC8:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F3DC34;
            Pixelfactor.IP.Engine.Projectile.AssignTargetcollider(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.target;
                goto L_1F3DBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.target;
            L_1F3DBF8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x1 = 0;
                goto L_1F3DC1C;
            }
            if (MEM64(x19) == 0) {
                x0 = t3;
                x1 = 0;
                goto L_1F3DC44;
            }
            x1 = MEM64(MEM64(x19) + 0xC0);
            L_1F3DC1C:
            MEM64(x21) = x1;
            IL2CPP_WRITE_BARRIER(x21, x1); // tail call
            return;
            L_1F3DC34:
            return;
            L_1F3DC44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3F078 Offset: 0x1F3F078
        public Unit get_SourceUnit()
        {
            return this.sourceUnit;
        }

        // RVA: 0x1F3F080 Offset: 0x1F3F080
        public void set_SourceUnit(Unit value)
        {
            this.sourceUnit = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1F3F088 Offset: 0x1F3F088
        public void Initialise(Sector sector, ProjectileClass projectileClass, ActiveTurret sourceActiveTurret, Unit target, Nullable<Vector3> targetPosition, Vector3 targetLocalPosition)
        {
            local_0 = targetPosition;
            local_8 = targetLocalPosition;
            if ((*(0x3B0ACD6) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = this;
                x2 = projectileClass;
                x20 = sector;
                x21 = sourceActiveTurret;
                x23 = target;
                x24 = projectileClass;
                x27 = &slot(typeof(UnityEngine.Object));
                x3 = sourceActiveTurret;
                x4 = target;
                x5 = targetPosition;
                x6 = targetLocalPosition;
                goto L_1F3F128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Projectile.unit_Killed()));
            *(0x3B0ACD6) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_1F3F128:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1F3F138;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1F3F138:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) != 0) goto L_1F3F838;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1F3F15C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1F3F15C:
            t2 = UnityEngine.Object.op_Equality(sourceActiveTurret, 0);
            if ((t2 & 1) != 0) goto L_1F3F85C;
            this.targetLocalPosition = f10;
            MEM64(this + 0x88) = f9;
            MEM32(this + 0x88) = f8;
            t3 = UnityEngine.Component.get_transform(this);
            if (sector == 0) {
                x0 = t3;
                goto L_1F3F834;
            }
            t4 = UnityEngine.Component.get_transform(sector);
            if (t3 == 0) {
                x0 = t4;
                goto L_1F3F834;
            }
            UnityEngine.Transform.SetParent(t3, t4);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F3F834;
            }
            MEM32(this.unit + 0xD8) = -1;
            MEM8(this.unit + 0xB0) = 0;
            Pixelfactor.IP.Engine.Unit.Init(this.unit, 0);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F3F834;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(this.unit, sector);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3F1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3F1F4:
            if (local_b7fb != 0) goto L_1F3F214;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1F3F214:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F3F228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F3F228:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3F834;
            this.ProjectileClass = projectileClass;
            MEM64((this + 0x40) - 0x10) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            IL2CPP_WRITE_BARRIER((this + 0x40), projectileClass);
            if (sourceActiveTurret == 0) goto L_1F3F834;
            this.sourceUnit = MEM64(sourceActiveTurret + 0x78);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(sourceActiveTurret + 0x78));
            t5 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(sourceActiveTurret);
            Pixelfactor.IP.Engine.Projectile.SetDamage(this, t5);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = (this + 0x40);
                x22 = (this + 0x50);
                x25 = this.unit;
                x26 = MEM64((this + 0x50));
                goto L_1F3F298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = (this + 0x40);
            x22 = (this + 0x50);
            x25 = this.unit;
            x26 = MEM64((this + 0x50));
            L_1F3F298:
            t6 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                x1 = 0;
                goto L_1F3F2BC;
            }
            if (MEM64(x22) == 0) {
                x0 = t6;
                x1 = 0;
                goto L_1F3F834;
            }
            x0 = t6;
            x1 = MEM64(MEM64(x22) + 0xA8);
            L_1F3F2BC:
            if (x25 == 0) goto L_1F3F834;
            Pixelfactor.IP.Engine.Unit.set_Faction(x25, x1);
            Pixelfactor.IP.Engine.Projectile.set_Target(this, target);
            if (projectileClass == 0) goto L_1F3F834;
            this.remainingMovement = MEM32(projectileClass + 0x80);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = this.countermeasure;
                goto L_1F3F2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = this.countermeasure;
            L_1F3F2F4:
            t7 = UnityEngine.Object.op_Implicit(x25);
            if ((t7 & 1) != 0) goto L_1F3F3A0;
            t8 = Pixelfactor.IP.Engine.Projectile.get_IsMissile(this);
            if ((t8 & 1) == 0) goto L_1F3F320;
            if (MEM64(x20) == 0) {
                x0 = t8;
                goto L_1F3F834;
            }
            if (MEM8(MEM64(x20) + 0x7C) != 0) goto L_1F3F3A0;
            L_1F3F320:
            t9 = Pixelfactor.IP.Engine.Projectile.GetAdjustedTargetPosition(this, sp);
            if (this.ProjectileClass == 0) {
                x0 = t9;
                goto L_1F3F834;
            }
            if (MEM8(this.ProjectileClass + 0x98) == 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = t9;
                goto L_1F3F36C;
            }
            if (MEM8(this.ProjectileClass + 0x7C) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = t9;
                goto L_1F3F36C;
            }
            if (targetPosition == 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = t9;
                goto L_1F3F36C;
            }
            Pixelfactor.IP.Engine.Projectile.SetRotationToTarget(this, x1);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F3F36C:
            if (MEM8(projectileClass + 0xA8) == 0) goto L_1F3F390;
            Pixelfactor.IP.Engine.Projectile.ApplyTimedExplosion(this, projectileClass, target, x3);
            L_1F3F390:
            if (MEM64(x20) == 0) goto L_1F3F834;
            if (MEM8(MEM64(x20) + 0x7D) == 0) goto L_1F3F3D8;
            L_1F3F3A0:
            t10 = UnityEngine.Component.get_transform(this);
            t11 = UnityEngine.Component.get_transform(sourceActiveTurret);
            if (t11 == 0) {
                x0 = t11;
                goto L_1F3F834;
            }
            t12 = UnityEngine.Transform.get_rotation(t11);
            if (t10 == 0) {
                x0 = t12;
                goto L_1F3F834;
            }
            UnityEngine.Transform.set_rotation(t10, 0);
            L_1F3F3D8:
            Pixelfactor.IP.Engine.Projectile.ApplyInaccuracy(this, (sourceActiveTurret + 0x48));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = this.rBody;
                goto L_1F3F3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = this.rBody;
            L_1F3F3F8:
            t13 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1F3F458;
            }
            if (*(0x3B0666F) != 0) {
                x0 = t13;
                x23 = this.rBody;
                goto L_1F3F430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x23 = this.rBody;
            L_1F3F430:
            if (x23 == 0) goto L_1F3F834;
            UnityEngine.Rigidbody.set_velocity(x23, 0);
            L_1F3F458:
            if (MEM64(x20) == 0) goto L_1F3F834;
            if (MEM8(MEM64(x20) + 0xB4) == 0) goto L_1F3F594;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = this.sourceUnit;
                x24 = this.rBody;
                goto L_1F3F480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = this.sourceUnit;
            x24 = this.rBody;
            L_1F3F480:
            t14 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t14 & 1) == 0) goto L_1F3F594;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1F3F4A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1F3F4A4:
            t15 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t15 & 1) == 0) goto L_1F3F594;
            if (x23 == 0) {
                x0 = t15;
                goto L_1F3F834;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0xC0);
                goto L_1F3F4D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = MEM64(x23 + 0xC0);
            L_1F3F4D0:
            t16 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t16 & 1) == 0) goto L_1F3F594;
            if (MEM64(x23 + 0xC0) == 0) {
                x0 = MEM64(x23 + 0xC0);
                goto L_1F3F834;
            }
            UnityEngine.Rigidbody.get_velocity(MEM64(x23 + 0xC0));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f10 = f2;
                f8 = f1;
                f9 = f0;
                x23 = this.rBody;
                goto L_1F3F514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f10 = f2;
            f8 = f1;
            f9 = f0;
            x23 = this.rBody;
            L_1F3F514:
            if (1 != 0) goto L_1F3F530;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1F3F530:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F3F544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F3F544:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3F834;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t17 == 0) {
                x0 = t17;
                goto L_1F3F834;
            }
            if (MEM64(x20) == 0) {
                x0 = t17;
                goto L_1F3F834;
            }
            if (x23 == 0) {
                x0 = t17;
                goto L_1F3F834;
            }
            UnityEngine.Rigidbody.set_velocity(x23, 0);
            L_1F3F594:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = this.missile;
                goto L_1F3F5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = this.missile;
            L_1F3F5A8:
            t18 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t18 & 1) == 0) goto L_1F3F5F4;
            if (this.missile == 0) {
                x0 = this.missile;
                goto L_1F3F834;
            }
            Pixelfactor.IP.Engine.Missile.Init(this.missile);
            t19 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(sourceActiveTurret);
            if (t19 == 0) {
                x0 = t19;
                goto L_1F3F834;
            }
            if (this.missile == 0) {
                x0 = t19;
                goto L_1F3F834;
            }
            MEM32(this.missile + 0x50) = (MEM32(t19 + 0xE0) * *(0x2ADDF9C));
            L_1F3F5F4:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = this.countermeasure;
                goto L_1F3F608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = this.countermeasure;
            L_1F3F608:
            t20 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t20 & 1) == 0) goto L_1F3F770;
            if (this.countermeasure == 0) {
                x0 = this.countermeasure;
                goto L_1F3F834;
            }
            Pixelfactor.IP.Engine.Countermeasure.Init(this.countermeasure);
            if (MEM64(x20) == 0) goto L_1F3F834;
            if (MEM8(MEM64(x20) + 0xB4) == 0) goto L_1F3F720;
            if (MEM64(x22) == 0) goto L_1F3F834;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x22) + 0xC0);
                goto L_1F3F658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(MEM64(x22) + 0xC0);
            L_1F3F658:
            t21 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_1F3F720;
            }
            if (this.sourceUnit == 0) {
                x0 = t21;
                goto L_1F3F834;
            }
            if (MEM64(this.sourceUnit + 0xC0) == 0) {
                x0 = MEM64(this.sourceUnit + 0xC0);
                goto L_1F3F834;
            }
            UnityEngine.Rigidbody.get_velocity(MEM64(this.sourceUnit + 0xC0));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f10 = f2;
                f8 = f1;
                f9 = f0;
                x21 = this.countermeasure;
                goto L_1F3F6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f10 = f2;
            f8 = f1;
            f9 = f0;
            x21 = this.countermeasure;
            L_1F3F6A4:
            if (1 != 0) goto L_1F3F6C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1F3F6C0:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F3F6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F3F6D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3F834;
            }
            t22 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t22 == 0) {
                x0 = t22;
                goto L_1F3F834;
            }
            if (MEM64(x20) == 0) {
                x0 = t22;
                goto L_1F3F834;
            }
            if (x21 == 0) {
                x0 = t22;
                goto L_1F3F834;
            }
            MEM64(x21 + 0x18) = ((f9 * MEM32(t22 + 0x598)) * MEM32(MEM64(x20) + 0xB8));
            MEM64(x21 + 0x20) = ((f8 * MEM32(t22 + 0x598)) * MEM32(MEM64(x20) + 0xB8));
            MEM32(x21 + 0x20) = ((f10 * MEM32(t22 + 0x598)) * MEM32(MEM64(x20) + 0xB8));
            x0 = t22;
            L_1F3F720:
            if (this.countermeasure == 0) goto L_1F3F834;
            t23 = UnityEngine.Component.get_transform(this);
            if (t23 == 0) {
                x0 = t23;
                goto L_1F3F834;
            }
            t24 = UnityEngine.Transform.get_forward(t23);
            if (MEM64(x20) == 0) {
                x0 = t24;
                goto L_1F3F834;
            }
            MEM64(this.countermeasure + 0x18) = (MEM64(this.countermeasure + 0x18) + (f1 * MEM32(MEM64(x20) + 0x88)));
            MEM32(this.countermeasure + 0x20) = (MEM32(this.countermeasure + 0x20) + (f2 * MEM32(MEM64(x20) + 0x88)));
            L_1F3F770:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            if (x0 == 0) goto L_1F3F834;
            Pixelfactor.IP.Engine.Unit.KilledHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Projectile.unit_Killed()));
            if (this.unit == 0) goto L_1F3F834;
            Pixelfactor.IP.Engine.Unit.add_Killed(this.unit, x0);
            if (this.unit == 0) goto L_1F3F834;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x90);
                goto L_1F3F7CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(this.unit + 0x90);
            L_1F3F7CC:
            t25 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t25 & 1) == 0) goto L_1F3F80C;
            if (this.unit == 0) {
                x0 = t25;
                goto L_1F3F834;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = MEM64(this.unit + 0x90);
                goto L_1F3F834;
            }
            Pixelfactor.IP.Engine.DestructableUnit.set_IsDestroyed(MEM64(this.unit + 0x90), 0);
            if (this.unit == 0) goto L_1F3F834;
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = MEM64(this.unit + 0x90);
                goto L_1F3F834;
            }
            Pixelfactor.IP.Engine.DestructableUnit.RestoreHealth(MEM64(this.unit + 0x90));
            L_1F3F80C:
            return;
            L_1F3F834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F3F838:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("sector" /* string literal */);
            x19 = x0;
            goto L_1F3F87C;
            L_1F3F85C:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("sourceActiveUnit" /* string literal */);
            x19 = x0;
            L_1F3F87C:
            il2cpp_helper_0xB0E95C(x0);
            System.NullReferenceException.ctor(x19, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Projectile.Initialise()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0x1F3FF60 Offset: 0x1F3FF60
        public bool IsTargetValid(Unit target)
        {
            if ((*(0x3B0ACD7) & 1) != 0) {
                x1 = target;
                x19 = target;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3FF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD7) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3FF94:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F3FFA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F3FFA4:
            t1 = UnityEngine.Object.op_Implicit(target);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F3FFE4;
            }
            if (target == 0) {
                x0 = t1;
                goto L_1F3FFF8;
            }
            t2 = UnityEngine.Component.get_gameObject(target);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3FFF8;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(t2);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F3FFE4;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDocked(target);
            x0 = t4;
            x8 = (t4 ^ 1);
            goto L_1F3FFE8;
            L_1F3FFE4:
            x8 = 0;
            L_1F3FFE8:
            return (x8 & 1);
            L_1F3FFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E4A4 Offset: 0x1F3E4A4
        public bool FinalizeWhenNoFuel(float fuelReduction)
        {
            this.remainingMovement = (this.remainingMovement - f0);
            if ((this.remainingMovement - f0) >= 0) goto L_1F3E510;
            if (this.ProjectileClass == 0) {
                x0 = this;
                x1 = fuelReduction;
                goto L_1F3E520;
            }
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3E520;
            }
            UnityEngine.Transform.get_position(t1);
            Pixelfactor.IP.Engine.Projectile.FinalizeProjectile(this, (MEM8(this.ProjectileClass + 0x4D) != 0 ? 1 : 0), 0, this.target, x4);
            x0 = 1;
            goto L_1F3E514;
            L_1F3E510:
            x0 = 0;
            L_1F3E514:
            return x0;
            L_1F3E520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E720 Offset: 0x1F3E720
        public void OnHitTarget(Unit target, Vector3 hitPosition)
        {
            if ((*(0x3B0ACD8) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = target;
                x19 = target;
                x2 = hitPosition;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F3E780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD8) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F3E780:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.engine;
                goto L_1F3E794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.engine;
            L_1F3E794:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F3E8E8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F3E7B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F3E7B8:
            t2 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t2 & 1) == 0) goto L_1F3E8B0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3E7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3E7E4:
            if (*(0x3B07B16) != 0) goto L_1F3E804;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F3E804:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3E818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3E818:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F3E904;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F3E904;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F3E904;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x18) == 0) goto L_1F3E8B0;
            if (target == 0) goto L_1F3E904;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(target + 0x90);
                goto L_1F3E854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(target + 0x90);
            L_1F3E854:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F3E8B0;
            t4 = INDIRECT_CALL(MEM64(MEM64(target) + 0x1C8))(target, MEM64(MEM64(target) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_1F3E8B0;
            if (this.unit == 0) {
                x0 = t4;
                goto L_1F3E904;
            }
            if (MEM64(target + 0x90) == 0) {
                x0 = MEM64(target + 0x90);
                goto L_1F3E904;
            }
            Pixelfactor.IP.Engine.DestructableUnit.ApplyDamage(MEM64(target + 0x90), MEM64(this.unit + 0xA8), this.sourceUnit, 0, this.damageType, x5);
            L_1F3E8B0:
            Pixelfactor.IP.Engine.Projectile.FinalizeProjectile(this, 1, 0, target, x4); // tail call
            return;
            L_1F3E8E8:
            return;
            L_1F3E904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3FFFC Offset: 0x1F3FFFC
        public void FinalizeProjectile(bool createExplosion, Transform explosionParent, Unit target, Vector3 hitPosition)
        {
            if ((*(0x3B0ACD9) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = createExplosion;
                x19 = this;
                x2 = explosionParent;
                x20 = target;
                x21 = explosionParent;
                x22 = createExplosion;
                x3 = target;
                x4 = hitPosition;
                goto L_1F4005C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<TrailRenderer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD9) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F4005C:
            if (this.ProjectileClass == 0) goto L_1F40244;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(this.ProjectileClass + 0x68);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F40080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(this.ProjectileClass + 0x68);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F40080:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_1F40150;
            if ((createExplosion & 1) == 0) goto L_1F40150;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F40244;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(this.unit + 0x20);
                goto L_1F400B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(this.unit + 0x20);
            L_1F400B4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F40150;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F40244;
            }
            if (MEM64(this.unit + 0x20) == 0) {
                x0 = MEM64(this.unit + 0x20);
                goto L_1F40244;
            }
            t3 = Pixelfactor.IP.Engine.Sector.get_IsActive(MEM64(this.unit + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F40110;
            }
            if (this.ProjectileClass == 0) {
                x0 = t3;
                goto L_1F40244;
            }
            if (MEM64(this.ProjectileClass + 0x68) == 0) {
                x0 = MEM64(this.ProjectileClass + 0x68);
                goto L_1F40244;
            }
            Pixelfactor.IP.Engine.ExplosionClass.CreateExplosionEffect(MEM64(this.ProjectileClass + 0x68), this.engine, explosionParent, 0);
            L_1F40110:
            if (this.ProjectileClass == 0) goto L_1F40244;
            if (this.unit == 0) {
                x5 = this.unit;
                goto L_1F40244;
            }
            if (MEM64(this.ProjectileClass + 0x68) == 0) {
                x0 = MEM64(this.ProjectileClass + 0x68);
                x5 = this.unit;
                goto L_1F40244;
            }
            Pixelfactor.IP.Engine.ExplosionClass.ApplyToAllSectorUnits(MEM64(this.ProjectileClass + 0x68), this.engine, MEM64(this.unit + 0x20), MEM64(this.unit + 0xA8), this.sourceUnit, this.unit, target, 0);
            L_1F40150:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F40244;
            }
            Pixelfactor.IP.Engine.Unit.CleanupUnit(this.unit);
            if (this.engine == 0) goto L_1F40244;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x570);
                goto L_1F40178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this.engine + 0x570);
            L_1F40178:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F40228;
            t5 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F40244;
            }
            if (MEM32(t5 + 0x18) < 1) {
                x0 = t5;
                goto L_1F401E4;
            }
            x0 = t5;
            x20 = t5;
            x21 = 0;
            x8 = MEM32(t5 + 0x18);
            L_1F401B8:
            if (x21 >= x8) goto L_1F40248;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_1F40244;
            }
            UnityEngine.TrailRenderer.Clear(MEM64((x20 + x21) + 0x20));
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F401B8;
            }
            L_1F401E4:
            if (this.engine == 0) goto L_1F40244;
            t6 = UnityEngine.Component.get_gameObject(this);
            if (MEM64(this.engine + 0x570) == 0) {
                x0 = t6;
                goto L_1F40244;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(this.engine + 0x570), t6); // tail call
            return;
            L_1F40228:
            return;
            L_1F40244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F40248:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F403AC Offset: 0x1F403AC
        private void Awake()
        {
            if ((*(0x3B0ACDA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponent<Countermeasure>()));
                goto L_1F40424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Countermeasure>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Missile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACDA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x23 = &slot(methodof(UnityEngine.Component.GetComponent<Countermeasure>()));
            L_1F40424:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.countermeasure = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.unit = t2;
            IL2CPP_WRITE_BARRIER((this + 0x70), t2);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F4046C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F4046C:
            if (*(0x3B067FB) != 0) goto L_1F4048C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4048C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<Missile>()));
                goto L_1F404B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Missile>()));
            L_1F404B0:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(MEM64(x0 + 0xB8) + 0x10));
            t3 = UnityEngine.Component.GetComponent<object>(this);
            this.missile = t3;
            IL2CPP_WRITE_BARRIER((this + 0x38), t3);
            t4 = UnityEngine.Component.GetComponent<object>(this);
            this.rBody = t4;
            IL2CPP_WRITE_BARRIER((this + 0x78), t4); // tail call
            return;
        }

        // RVA: 0x1F40508 Offset: 0x1F40508
        private void unit_Killed(Unit sender, DestroyedUnitArgs args)
        {
            if ((*(0x3B0ACDB) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = args;
                x20 = sender;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
                goto L_1F40550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Projectile.unit_Killed()));
            *(0x3B0ACDB) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            L_1F40550:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F405C0;
            Pixelfactor.IP.Engine.Unit.KilledHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Projectile.unit_Killed()));
            if (sender == 0) goto L_1F405C0;
            Pixelfactor.IP.Engine.Unit.remove_Killed(sender, x0);
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F405C0;
            }
            UnityEngine.Transform.get_position(t1);
            Pixelfactor.IP.Engine.Projectile.FinalizeProjectile(this, 1, 0, this.target, x4); // tail call
            return;
            L_1F405C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3F938 Offset: 0x1F3F938
        private Vector3 GetAdjustedTargetPosition(ref Nullable<Vector3> targetPosition)
        {
            if ((*(0x3B0ACDC) & 1) != 0) {
                x0 = this;
                x1 = targetPosition;
                x19 = this;
                x20 = targetPosition;
                goto L_1F3F978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            *(0x3B0ACDC) = 1;
            L_1F3F978:
            local_8 = 0;
            local_0 = 0;
            if (*(0x3B0666F) != 0) goto L_1F3F9A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F3F9A0:
            local_8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            local_0 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_4 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            if (this.ProjectileClass == 0) goto L_1F3FA54;
            if (MEM8(this.ProjectileClass + 0x98) == 0) goto L_1F3FA44;
            if (MEM8(targetPosition) == 0) goto L_1F3FA44;
            if (MEM8(this.ProjectileClass + 0x7C) != 0) goto L_1F3FA44;
            System.Nullable<Vector3>.get_Value(targetPosition);
            t1 = Pixelfactor.IP.Engine.Projectile.CalculateInitialHeading(this, this.ProjectileClass, sp, x3);
            if ((t1 & 1) == 0) goto L_1F3FA20;
            x0 = t1;
            goto L_1F3FA44;
            L_1F3FA20:
            if (this.target == 0) {
                x0 = this.target;
                goto L_1F3FA54;
            }
            t2 = UnityEngine.Component.get_transform(this.target);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3FA54;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            x0 = t3;
            L_1F3FA44:
            return x0;
            L_1F3FA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3FA58 Offset: 0x1F3FA58
        private void SetRotationToTarget(Vector3 worldPosition)
        {
            t1 = UnityEngine.Component.get_transform(this);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3FBC8;
            }
            UnityEngine.Transform.get_position(t2);
            if (*(0x3B0670F) != 0) {
                f10 = f0;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f2;
                f9 = f1;
                x19 = t1;
                goto L_1F3FACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f0;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f2;
            f9 = f1;
            x19 = t1;
            L_1F3FACC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f13);
                f11 = (f10 - f11);
                f9 = (f9 - f12);
                goto L_1F3FAF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f13);
            f11 = (f10 - f11);
            f9 = (f9 - f12);
            L_1F3FAF0:
            if (sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))) <= *(0x2ADDC54)) {
                x20 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F3FB30;
            }
            f10 = (f10 / sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))));
            f8 = (f11 / sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))));
            x20 = &slot(typeof(UnityEngine.Vector3));
            goto L_1F3FB60;
            L_1F3FB30:
            if (*(0x3B0666F) != 0) goto L_1F3FB50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F3FB50:
            f10 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x20) + 0xB8));
            f9 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x4);
            L_1F3FB60:
            if (*(0x3B06671) != 0) goto L_1F3FB80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            L_1F3FB80:
            t3 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x19 == 0) {
                x0 = t3;
                goto L_1F3FBC8;
            }
            UnityEngine.Transform.set_rotation(x19, 0); // tail call
            return;
            L_1F3FBC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3FBCC Offset: 0x1F3FBCC
        private void ApplyTimedExplosion(ProjectileClass projectileClass, Unit target, Vector3 pointOfInterception)
        {
            if ((*(0x3B0ACDD) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = projectileClass;
                x19 = this;
                x2 = target;
                x20 = projectileClass;
                x21 = target;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = pointOfInterception;
                goto L_1F3FC24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACDD) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F3FC24:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F3FC34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F3FC34:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_1F3FCE4;
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3FD00;
            }
            UnityEngine.Transform.get_position(t2);
            if (*(0x3B067B8) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1F3FC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1F3FC8C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F3FCA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F3FCA4:
            t3 = UnityEngine.Random.get_value();
            if (projectileClass == 0) goto L_1F3FD00;
            this.remainingMovement = (sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12))))) + (t3 * MEM32(projectileClass + 0xAC)));
            L_1F3FCE4:
            return;
            L_1F3FD00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3EF8C Offset: 0x1F3EF8C
        private void AssignTargetcollider()
        {
            if ((*(0x3B0ACDE) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F3EFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACDE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F3EFC4:
            this.targetCollider = 0;
            IL2CPP_WRITE_BARRIER((this + 0x60), 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x60);
                x21 = MEM64((this + 0x60) - 0x8);
                goto L_1F3EFEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x60);
            x21 = MEM64((this + 0x60) - 0x8);
            L_1F3EFEC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F3F064;
            if (this.target == 0) {
                x0 = t1;
                goto L_1F3F074;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.target + 0x70);
                goto L_1F3F01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.target + 0x70);
            L_1F3F01C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F3F064;
            if (this.ProjectileClass == 0) {
                x0 = t2;
                goto L_1F3F074;
            }
            if (MEM8(this.ProjectileClass + 0x4C) == 0) goto L_1F3F064;
            if (this.target == 0) {
                x0 = t2;
                goto L_1F3F074;
            }
            MEM64(x20) = MEM64(this.target + 0x68);
            IL2CPP_WRITE_BARRIER(x20, MEM64(this.target + 0x68)); // tail call
            return;
            L_1F3F064:
            return;
            L_1F3F074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40798 Offset: 0x1F40798
        private void CheckTargetHasCollider()
        {
            if ((*(0x3B0ACDF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F407F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Projectile {0} fired against target which has no collider. Will not be able to collide. Target:{1}" /* string literal */);
            *(0x3B0ACDF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F407F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.target;
                goto L_1F40804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.target;
            L_1F40804:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F408F4;
            if (this.target == 0) {
                x0 = t1;
                goto L_1F40900;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.target + 0x70);
                goto L_1F40834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.target + 0x70);
            L_1F40834:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F408F4;
            if (this.ProjectileClass == 0) {
                x0 = t2;
                goto L_1F40900;
            }
            if (MEM8(this.ProjectileClass + 0x4C) == 0) goto L_1F408F4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetCollider;
                goto L_1F4086C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetCollider;
            L_1F4086C:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F408F4;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1F40898;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1F40898:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_1F408F4;
            t5 = System.String.Format("Projectile {0} fired against target which has no collider. Will not be able to collide. Target:{1}" /* string literal */, this, this.target);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t5;
                goto L_1F408E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t5;
            L_1F408E0:
            UnityEngine.Debug.LogWarning(x19); // tail call
            return;
            L_1F408F4:
            return;
            L_1F40900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3FD04 Offset: 0x1F3FD04
        private void ApplyInaccuracy(ref Quaternion fireInaccuracy)
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3FDB4;
            }
            UnityEngine.Transform.get_rotation(t1);
            UnityEngine.Transform.set_rotation(t1, 0); // tail call
            return;
            L_1F3FDB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3F8A8 Offset: 0x1F3F8A8
        private void SetDamage(TurretClass turretClass)
        {
            if (this.ProjectileClass == 0) {
                x0 = this.ProjectileClass;
                x1 = turretClass;
                goto L_1F3F934;
            }
            if (this.damageType == 0) {
                x0 = this.ProjectileClass;
                goto L_1F3F934;
            }
            MEM32(this.damageType + 0x18) = MEM32(this.ProjectileClass + 0x9C);
            if (MEM8(this.ProjectileClass + 0x99) == 0) {
                x0 = this.ProjectileClass;
                x19 = this;
                x20 = this.damageType;
                goto L_1F3F8FC;
            }
            if (turretClass == 0) {
                x0 = this.ProjectileClass;
                goto L_1F3F934;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretClass.GetRandomDamageFromEnergyAtFullCharge(turretClass);
            if (this.ProjectileClass == 0) goto L_1F3F934;
            f0 = (t1 / (float)(MEM32(this.ProjectileClass + 0x44)));
            x20 = this.damageType;
            goto L_1F3F904;
            L_1F3F8FC:
            t2 = Pixelfactor.IP.Engine.ProjectileClass.GetFuzzyDamage(x0);
            f0 = t2;
            L_1F3F904:
            MEM32(x20 + 0x10) = f0;
            if (this.damageType == 0) goto L_1F3F934;
            if (this.ProjectileClass == 0) goto L_1F3F934;
            MEM32(this.damageType + 0x14) = (MEM32(this.damageType + 0x10) * MEM32(this.ProjectileClass + 0x84));
            return;
            L_1F3F934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40660 Offset: 0x1F40660
        private bool CalculateInitialHeading(ProjectileClass projectileClass, Vector3 targetPosition, out Vector3 pointOfInterception)
        {
            local_20 = f0;
            local_28 = f1;
            local_28 = f2;
            if ((*(0x3B0ACE0) & 1) != 0) {
                x19 = targetPosition;
                x2 = targetPosition;
                x20 = projectileClass;
                x21 = this;
                x3 = pointOfInterception;
                goto L_1F406A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACE0) = 1;
            L_1F406A4:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            local_0 = 0;
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F40794;
            }
            UnityEngine.Transform.get_position(t1);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            if (*(0x3B0666F) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F406FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F406FC:
            local_0 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.targetRigidBody;
                goto L_1F40730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.targetRigidBody;
            L_1F40730:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4075C;
            }
            if (this.targetRigidBody == 0) {
                x0 = this.targetRigidBody;
                goto L_1F40794;
            }
            t3 = UnityEngine.Rigidbody.get_velocity(this.targetRigidBody);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            x0 = t3;
            L_1F4075C:
            if (projectileClass == 0) goto L_1F40794;
            t4 = Pixelfactor.IP.Geometry.GetInteceptPosition((sp + 0x10), (sp + 0x20), sp, targetPosition, 0);
            return (t4 & 1);
            L_1F40794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40904 Offset: 0x1F40904
        private void Update()
        {
            if ((*(0x3B0ACE1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F40938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACE1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F40938:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.target;
                goto L_1F4094C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.target;
            L_1F4094C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F40978;
            t2 = Pixelfactor.IP.Engine.Projectile.IsTargetValid(t1, this.target);
            if ((t2 & 1) != 0) goto L_1F40978;
            Pixelfactor.IP.Engine.Projectile.set_Target(this, 0);
            L_1F40978:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ProjectileClass;
                goto L_1F4098C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ProjectileClass;
            L_1F4098C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F40A0C;
            if (this.ProjectileClass == 0) {
                x0 = t3;
                goto L_1F40A18;
            }
            if (MEM32(this.ProjectileClass + 0xD0) <= 0) goto L_1F40A0C;
            if (this.engine == 0) {
                x0 = t3;
                goto L_1F40A18;
            }
            if ((MEM64(this.engine + 0x600) - this.fireTime) <= ((int)(MEM32(this.ProjectileClass + 0xD0)))) goto L_1F40A0C;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F40A18;
            }
            UnityEngine.Transform.get_position(t4);
            Pixelfactor.IP.Engine.Projectile.FinalizeProjectile(this, 0, 0, this.target, x4); // tail call
            return;
            L_1F40A0C:
            return;
            L_1F40A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40A1C Offset: 0x1F40A1C
        private void FixedUpdate()
        {
            if ((*(0x3B0ACE2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F40A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACE2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F40A5C:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            local_0 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ProjectileClass;
                goto L_1F40A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ProjectileClass;
            L_1F40A80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F40C08;
            t2 = Pixelfactor.IP.Engine.Projectile.get_IsMissile(this);
            if ((t2 & 1) != 0) goto L_1F40C08;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.countermeasure;
                goto L_1F40AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.countermeasure;
            L_1F40AB4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F40C08;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F40C20;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            if (this.ProjectileClass == 0) {
                x0 = t5;
                goto L_1F40C20;
            }
            t6 = UnityEngine.Time.get_deltaTime();
            t7 = UnityEngine.Component.get_transform(this);
            if (*(0x3B0666E) != 0) {
                f8 = t6;
                f9 = MEM32(this.ProjectileClass + 0x88);
                x0 = t7;
                x20 = t7;
                goto L_1F40B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f8 = t6;
            f9 = MEM32(this.ProjectileClass + 0x88);
            x20 = t7;
            L_1F40B30:
            if (x20 == 0) goto L_1F40C20;
            UnityEngine.Transform.Translate(x20, 1, 0);
            if (this.ProjectileClass == 0) goto L_1F40C20;
            if (MEM32(this.ProjectileClass + 0x80) <= 0) {
                f8 = (f9 * f8);
                x8 = this.ProjectileClass;
                goto L_1F40B98;
            }
            t8 = Pixelfactor.IP.Engine.Projectile.FinalizeWhenNoFuel(this, x1);
            if ((t8 & 1) != 0) goto L_1F40C08;
            if (this.ProjectileClass == 0) {
                x0 = t8;
                goto L_1F40C20;
            }
            f8 = (f9 * f8);
            x8 = this.ProjectileClass;
            L_1F40B98:
            if (MEM8(x8 + 0x4C) == 0) goto L_1F40C08;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.target;
                goto L_1F40BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.target;
            L_1F40BB4:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1F40C08;
            t10 = Pixelfactor.IP.Engine.Projectile.CollisionDelayExpired(this);
            if ((t10 & 1) == 0) goto L_1F40C08;
            t11 = UnityEngine.Component.get_transform(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1F40C20;
            }
            UnityEngine.Transform.get_forward(t11);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            Pixelfactor.IP.Engine.Projectile.CheckCollision(this, (sp + 0x10), sp, x3);
            L_1F40C08:
            return;
            L_1F40C20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E5AC Offset: 0x1F3E5AC
        public bool CollisionDelayExpired()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F3E5E4;
            }
            if (this.ProjectileClass == 0) goto L_1F3E5E4;
            return (MEM64(this.engine + 0x600) > (this.fireTime + ((int)(MEM32(this.ProjectileClass + 0x60)))) ? 1 : 0);
            L_1F3E5E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40C24 Offset: 0x1F40C24
        public void CheckCollision(ref Vector3 currentPosition, ref Vector3 direction, float movement)
        {
            if ((*(0x3B0ACE3) & 1) != 0) {
                f8 = f0;
                x1 = currentPosition;
                x19 = this;
                x2 = direction;
                x20 = direction;
                x21 = currentPosition;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = movement;
                goto L_1F40C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACE3) = 1;
            f8 = f0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F40C70:
            local_80 = 0;
            local_88 = 0;
            local_78 = 0;
            local_5c = f0;
            local_40 = f0;
            local_48 = f0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.targetCollider;
                goto L_1F40C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.targetCollider;
            L_1F40C98:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F40D34;
            UnityEngine.Ray.ctor((sp + 0x78), 0, x2);
            local_20 = 0;
            local_30 = 0;
            if (this.targetCollider == 0) {
                x0 = this.targetCollider;
                goto L_1F40D4C;
            }
            local_0 = 0;
            local_10 = 0;
            t2 = UnityEngine.Collider.Raycast(this.targetCollider, sp, (sp + 0x40), 0);
            if ((t2 & 1) == 0) goto L_1F40D34;
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F40D4C;
            }
            UnityEngine.Transform.get_position(t3);
            Pixelfactor.IP.Engine.Projectile.OnHitTarget(this, this.target, x2);
            L_1F40D34:
            return;
            L_1F40D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40D50 Offset: 0x1F40D50
        private void OnDisable()
        {
            if ((*(0x3B0ACE4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F40D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Projectile.unit_Killed()));
            *(0x3B0ACE4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F40D9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F40DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1F40DB0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F40E0C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            if (x0 == 0) goto L_1F40E18;
            Pixelfactor.IP.Engine.Unit.KilledHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Projectile.unit_Killed()));
            if (this.unit == 0) goto L_1F40E18;
            Pixelfactor.IP.Engine.Unit.remove_Killed(this.unit, x0); // tail call
            return;
            L_1F40E0C:
            return;
            L_1F40E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40E1C Offset: 0x1F40E1C
        public DamageType get_Damage()
        {
            return this.damageType;
        }

        // RVA: 0x1F40E24 Offset: 0x1F40E24
        public void set_Damage(DamageType value)
        {
            this.damageType = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1F40E2C Offset: 0x1F40E2C
        public float get_RemainingMovement()
        {
            return this;
        }

        // RVA: 0x1F40E34 Offset: 0x1F40E34
        public void set_RemainingMovement(float value)
        {
            this.remainingMovement = f0;
            return;
        }

        // RVA: 0x1F40E3C Offset: 0x1F40E3C
        public float get_RemainingTimeBeforeFuelDepletionAtMaxMoveSpeed()
        {
            if (this.ProjectileClass == 0) {
                x0 = this;
                goto L_1F40E5C;
            }
            return this;
            L_1F40E5C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F40E60 Offset: 0x1F40E60
        public void .ctor()
        {
            if ((*(0x3B0ACE5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
                goto L_1F40E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            *(0x3B0ACE5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
            L_1F40E94:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F40ED0;
            Pixelfactor.IP.Engine.DamageType.ctor(x0);
            this.damageType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F40ED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
