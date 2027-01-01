// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1178
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Missile : MonoBehaviour
    {
        // ---- Fields ----
        public const float CollisionRequiredDistance = 1;
        private bool disrupted; // 0x18
        private bool hasAquiredTarget; // 0x19
        private float lastDotToTarget; // 0x1C
        private Vector3 lastTargetVector; // 0x20
        private float lastTargetDist; // 0x2C
        private float maxSpd; // 0x30
        private Unit oldTarget; // 0x38
        private Projectile projectile; // 0x40
        private float thrust; // 0x48
        private bool isGuidanceActive; // 0x4C
        public float LoseTargetDistance; // 0x50
        private float timeWhenGuidanceActivates; // 0x54

        // ---- Methods ----

        // RVA: 0x1F3D78C Offset: 0x1F3D78C
        public float get_Thrust()
        {
            return this;
        }

        // RVA: 0x1F3D794 Offset: 0x1F3D794
        public void set_Thrust(float value)
        {
            t1 = Pixelfactor.IP.Engine.Missile.get_MinThrust(this);
            this.thrust = (t1 < 0 ? f0 : t1);
            return;
        }

        // RVA: 0x1F3D7E4 Offset: 0x1F3D7E4
        public Unit get_Target()
        {
            if (this.projectile == 0) {
                x0 = this;
                goto L_1F3D7FC;
            }
            return MEM64(this.projectile + 0x58);
            L_1F3D7FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3D800 Offset: 0x1F3D800
        public ProjectileClass get_ProjectileClass()
        {
            if (this.projectile == 0) {
                x0 = this;
                goto L_1F3D818;
            }
            return MEM64(this.projectile + 0x40);
            L_1F3D818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3D81C Offset: 0x1F3D81C
        public bool get_IsDisrupted()
        {
            return this.disrupted;
        }

        // RVA: 0x1F3D824 Offset: 0x1F3D824
        public void set_IsDisrupted(bool value)
        {
            this.disrupted = (value & 1);
            return;
        }

        // RVA: 0x1F3D830 Offset: 0x1F3D830
        public Projectile get_Projectile()
        {
            return this.projectile;
        }

        // RVA: 0x1F3D838 Offset: 0x1F3D838
        public Rigidbody get_RBody()
        {
            if (this.projectile == 0) goto L_1F3D848;
            return MEM64(this.projectile + 0x78);
            L_1F3D848:
            return 0;
        }

        // RVA: 0x1F3D850 Offset: 0x1F3D850
        public void Init()
        {
            if ((*(0x3B0ACCB) & 1) != 0) {
                x19 = this;
                goto L_1F3D880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACCB) = 1;
            L_1F3D880:
            this.disrupted = 0;
            this.lastDotToTarget = 0;
            this.lastTargetDist = 0;
            this.oldTarget = 0;
            IL2CPP_WRITE_BARRIER((this + 0x38), 0);
            this.isGuidanceActive = 0;
            t1 = Pixelfactor.IP.Engine.Missile.get_MinThrust(this);
            this.thrust = t1;
            if (this.projectile == 0) goto L_1F3D9A4;
            if (MEM64(this.projectile + 0x70) == 0) {
                x0 = MEM64(this.projectile + 0x70);
                goto L_1F3D9A4;
            }
            Pixelfactor.IP.Engine.Unit.SetRBody(MEM64(this.projectile + 0x70));
            if (this.projectile == 0) goto L_1F3D9A4;
            if (MEM64(this.projectile + 0x40) == 0) goto L_1F3D9A4;
            if (MEM64(this.projectile + 0x78) == 0) {
                x0 = MEM64(this.projectile + 0x78);
                goto L_1F3D9A4;
            }
            t2 = UnityEngine.Rigidbody.get_drag(MEM64(this.projectile + 0x78));
            if (this.projectile == 0) goto L_1F3D9A4;
            if (MEM64(this.projectile + 0x78) == 0) {
                x0 = MEM64(this.projectile + 0x78);
                goto L_1F3D9A4;
            }
            t3 = UnityEngine.Rigidbody.get_mass(MEM64(this.projectile + 0x78));
            t4 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(0, x1, x2);
            this.maxSpd = t4;
            t5 = UnityEngine.Time.get_time();
            if (this.projectile == 0) goto L_1F3D9A4;
            if (MEM64(this.projectile + 0x40) == 0) goto L_1F3D9A4;
            t6 = UnityEngine.Random.Range(0, x1);
            this.timeWhenGuidanceActivates = (t5 + t6);
            if (this.projectile == 0) goto L_1F3D9A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.projectile + 0x58);
                goto L_1F3D96C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.projectile + 0x58);
            L_1F3D96C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F3D994;
            Pixelfactor.IP.Engine.Missile.UpdateTargetDistAndBearing(this); // tail call
            return;
            L_1F3D994:
            return;
            L_1F3D9A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3DAE4 Offset: 0x1F3DAE4
        public void Disrupt(Unit target)
        {
            this.disrupted = 1;
            if (this.projectile == 0) {
                x0 = this.projectile;
                x1 = target;
                goto L_1F3DB14;
            }
            Pixelfactor.IP.Engine.Projectile.set_Target(this.projectile, target);
            this.hasAquiredTarget = 1;
            return;
            L_1F3DB14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3DC48 Offset: 0x1F3DC48
        public void LoseTarget()
        {
            this.hasAquiredTarget = 0;
            return;
        }

        // RVA: 0x1F3DC50 Offset: 0x1F3DC50
        public void LoseTargetPermanently()
        {
            this.hasAquiredTarget = 0;
            if (this.projectile == 0) {
                x0 = this.projectile;
                goto L_1F3DC70;
            }
            Pixelfactor.IP.Engine.Projectile.set_Target(this.projectile, 0); // tail call
            return;
            L_1F3DC70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3DC74 Offset: 0x1F3DC74
        private void Awake()
        {
            if ((*(0x3B0ACCC) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Projectile>()));
                goto L_1F3DCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            *(0x3B0ACCC) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            L_1F3DCA8:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.projectile = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1); // tail call
            return;
        }

        // RVA: 0x1F3DCCC Offset: 0x1F3DCCC
        private void OnDisable()
        {
            if (this.projectile == 0) {
                x0 = this.projectile;
                goto L_1F3DCF0;
            }
            Pixelfactor.IP.Engine.Projectile.set_Target(this.projectile, 0);
            Pixelfactor.IP.Engine.Missile.UpdateTarget(this); // tail call
            return;
            L_1F3DCF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3DE5C Offset: 0x1F3DE5C
        private void Update()
        {
            if ((*(0x3B0ACCD) & 1) != 0) {
                x19 = this;
                goto L_1F3DE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACCD) = 1;
            L_1F3DE90:
            Pixelfactor.IP.Engine.Missile.UpdateTarget(this);
            if (this.projectile == 0) goto L_1F3E06C;
            if (MEM64(this.projectile + 0x40) == 0) goto L_1F3E06C;
            if (MEM8(MEM64(this.projectile + 0x40) + 0x7C) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3DF10;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.projectile + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3DECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.projectile + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3DECC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F3DF44;
            }
            if (this.hasAquiredTarget == 0) goto L_1F3DEF4;
            t2 = Pixelfactor.IP.Engine.Missile.get_IsTargetValid(this);
            if ((t2 & 1) == 0) goto L_1F3DF1C;
            L_1F3DEF4:
            if (this.isGuidanceActive == 0) goto L_1F3DF28;
            Pixelfactor.IP.Engine.Missile.UpdateHoming(this);
            Pixelfactor.IP.Engine.Missile.ControlThrust(this);
            goto L_1F3DF44;
            L_1F3DF10:
            this.thrust = 0x3f800000;
            goto L_1F3DF44;
            L_1F3DF1C:
            Pixelfactor.IP.Engine.Missile.LoseTargetPermanently(this);
            goto L_1F3DF44;
            L_1F3DF28:
            t3 = UnityEngine.Time.get_time();
            if (t3 <= this.timeWhenGuidanceActivates) goto L_1F3DF44;
            this.isGuidanceActive = 1;
            L_1F3DF44:
            if (this.projectile == 0) goto L_1F3E06C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.projectile + 0x40);
                goto L_1F3DF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.projectile + 0x40);
            L_1F3DF60:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F3E020;
            if (this.projectile == 0) {
                x0 = t4;
                x8 = this.projectile;
                goto L_1F3DF84;
            }
            x0 = t4;
            x20 = MEM64(this.projectile + 0x78);
            x8 = this.projectile;
            goto L_1F3DF88;
            L_1F3DF84:
            x20 = 0;
            L_1F3DF88:
            if (*(0x3B0666E) != 0) goto L_1F3DFAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            x8 = this.projectile;
            L_1F3DFAC:
            if (x8 == 0) goto L_1F3E06C;
            if (MEM64(x8 + 0x40) == 0) goto L_1F3E06C;
            local_0 = this.thrust;
            local_10 = MEM32(MEM64(x8 + 0x40) + 0xA0);
            t5 = UnityEngine.Time.get_deltaTime();
            if (x20 == 0) goto L_1F3E06C;
            UnityEngine.Rigidbody.AddRelativeForce(x20, 1, 0);
            L_1F3E020:
            Pixelfactor.IP.Engine.Missile.UpdateCollision(this);
            if (this.projectile == 0) goto L_1F3E06C;
            if (MEM64(this.projectile + 0x40) == 0) goto L_1F3E06C;
            if (MEM8(MEM64(this.projectile + 0x40) + 0xA8) == 0) goto L_1F3E058;
            Pixelfactor.IP.Engine.Missile.UpdateFuel(this); // tail call
            return;
            L_1F3E058:
            return;
            L_1F3E06C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E3F0 Offset: 0x1F3E3F0
        private void UpdateFuel()
        {
            if (this.projectile == 0) {
                x0 = this;
                goto L_1F3E4A0;
            }
            if (MEM64(this.projectile + 0x78) == 0) {
                x0 = MEM64(this.projectile + 0x78);
                goto L_1F3E4A0;
            }
            UnityEngine.Rigidbody.get_velocity(MEM64(this.projectile + 0x78));
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = this;
                goto L_1F3E448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F3E448:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F3E460;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F3E460:
            t1 = UnityEngine.Time.get_deltaTime();
            if (this.projectile == 0) {
                x0 = this.projectile;
                goto L_1F3E4A0;
            }
            return Pixelfactor.IP.Engine.Projectile.FinalizeWhenNoFuel(this.projectile, x1); // tail call
            L_1F3E4A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E070 Offset: 0x1F3E070
        public bool get_IsTargetValid()
        {
            if ((*(0x3B0ACCE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3E09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACCE) = 1;
            L_1F3E09C:
            if (this.projectile == 0) goto L_1F3E108;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.projectile + 0x58);
                goto L_1F3E0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.projectile + 0x58);
            L_1F3E0C0:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F3E0E4;
            }
            if (x19 == 0) {
                x0 = t1;
                goto L_1F3E108;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(x19);
            if ((t2 & 1) == 0) goto L_1F3E0EC;
            x0 = t2;
            L_1F3E0E4:
            x8 = 0;
            goto L_1F3E0F8;
            L_1F3E0EC:
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x19);
            x0 = t3;
            x8 = (t3 ^ 1);
            L_1F3E0F8:
            return (x8 & 1);
            L_1F3E108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3D7C0 Offset: 0x1F3D7C0
        private float get_MinThrust()
        {
            if (this.projectile == 0) {
                x0 = this;
                goto L_1F3D7E0;
            }
            if (MEM64(this.projectile + 0x40) == 0) goto L_1F3D7E0;
            return this;
            L_1F3D7E0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F3E1A8 Offset: 0x1F3E1A8
        private void ControlThrust()
        {
            t1 = Pixelfactor.IP.Engine.Missile.get_MinThrust(this);
            t2 = Pixelfactor.IP.Engine.Missile.get_MinThrust(this);
            if (this.lastDotToTarget <= t1) {
                f8 = t2;
                x19 = this;
                goto L_1F3E218;
            }
            t3 = Pixelfactor.IP.Engine.Missile.get_MinThrust(this);
            t4 = Pixelfactor.IP.Engine.Missile.get_MinThrust(this);
            t5 = Pixelfactor.IP.Engine.Missile.get_MinThrust(this);
            f8 = (t2 + (((this.lastDotToTarget - t3) / (? - t4)) * (? - t5)));
            L_1F3E218:
            this.thrust = f8;
            return;
        }

        // RVA: 0x1F3E22C Offset: 0x1F3E22C
        private void UpdateCollision()
        {
            if ((*(0x3B0ACCF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3E264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACCF) = 1;
            L_1F3E264:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            local_0 = 0;
            if (this.projectile == 0) goto L_1F3E3EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.projectile + 0x40);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3E298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.projectile + 0x40);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3E298:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F3E3D4;
            if (this.projectile == 0) {
                x0 = t1;
                goto L_1F3E3EC;
            }
            if (MEM64(this.projectile + 0x40) == 0) {
                x0 = t1;
                goto L_1F3E3EC;
            }
            if (MEM8(MEM64(this.projectile + 0x40) + 0x4C) == 0) goto L_1F3E3D4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.projectile + 0x58);
                goto L_1F3E2D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.projectile + 0x58);
            L_1F3E2D8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F3E3D4;
            if (this.projectile == 0) {
                x0 = this.projectile;
                goto L_1F3E3EC;
            }
            t3 = Pixelfactor.IP.Engine.Projectile.CollisionDelayExpired(this.projectile);
            if ((t3 & 1) == 0) goto L_1F3E3D4;
            if (this.projectile == 0) {
                x0 = t3;
                goto L_1F3E3EC;
            }
            if (MEM64(this.projectile + 0x78) == 0) {
                x0 = MEM64(this.projectile + 0x78);
                goto L_1F3E3EC;
            }
            UnityEngine.Rigidbody.get_velocity(MEM64(this.projectile + 0x78));
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F3E340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F3E340:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F3E358;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F3E358:
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F3E3EC;
            }
            UnityEngine.Transform.get_forward(t4);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F3E3EC;
            }
            UnityEngine.Transform.get_position(t5);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if ((sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) / ?) <= 0) goto L_1F3E3D4;
            Pixelfactor.IP.Engine.Missile.CheckMissileCollision(this, sp, (sp + 0x10), x3);
            L_1F3E3D4:
            return;
            L_1F3E3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E5E8 Offset: 0x1F3E5E8
        public void CheckMissileCollision(ref Vector3 currentPosition, ref Vector3 direction, float movement)
        {
            if ((*(0x3B0ACD0) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = currentPosition;
                x19 = this;
                x2 = direction;
                x20 = direction;
                x21 = currentPosition;
                x3 = movement;
                goto L_1F3E62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD0) = 1;
            f8 = f0;
            L_1F3E62C:
            local_80 = 0;
            local_88 = 0;
            local_78 = 0;
            local_5c = f0;
            local_40 = f0;
            local_48 = f0;
            if (this.projectile == 0) goto L_1F3E71C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.projectile + 0x60);
                goto L_1F3E664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.projectile + 0x60);
            L_1F3E664:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F3E704;
            UnityEngine.Ray.ctor((sp + 0x78), 0, x2);
            if (this.projectile == 0) goto L_1F3E71C;
            local_20 = 0;
            local_30 = 0;
            if (MEM64(this.projectile + 0x60) == 0) {
                x0 = MEM64(this.projectile + 0x60);
                goto L_1F3E71C;
            }
            local_0 = 0;
            local_10 = 0;
            t2 = UnityEngine.Collider.Raycast(MEM64(this.projectile + 0x60), sp, (sp + 0x40), 0);
            if ((t2 & 1) == 0) goto L_1F3E704;
            if (this.projectile == 0) {
                x0 = t2;
                goto L_1F3E71C;
            }
            UnityEngine.RaycastHit.get_point((sp + 0x40));
            Pixelfactor.IP.Engine.Projectile.OnHitTarget(this.projectile, MEM64(this.projectile + 0x58), x2);
            L_1F3E704:
            return;
            L_1F3E71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E10C Offset: 0x1F3E10C
        private void UpdateHoming()
        {
            Pixelfactor.IP.Engine.Missile.UpdateTargetDistAndBearing(this);
            if (this.lastTargetDist <= this.LoseTargetDistance) {
                f8 = this.lastTargetDist;
                x19 = this;
                goto L_1F3E144;
            }
            this.hasAquiredTarget = 0;
            return;
            L_1F3E144:
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3E1A4;
            }
            UnityEngine.Transform.get_forward(t1);
            this.lastDotToTarget = (((MEM32(this + 0x28) / f8) * f2) + (((this.lastTargetVector / f8) * f0) + ((MEM32(this + 0x24) / f8) * f1)));
            Pixelfactor.IP.Engine.Missile.RotateTowardsTarget(this);
            Pixelfactor.IP.Engine.Missile.UpdateHomingTargetting(this); // tail call
            return;
            L_1F3E1A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3DA00 Offset: 0x1F3DA00
        private void UpdateTargetDistAndBearing()
        {
            if (this.projectile == 0) {
                x0 = this;
                goto L_1F3DAE0;
            }
            if (MEM64(this.projectile + 0x58) == 0) {
                x0 = MEM64(this.projectile + 0x58);
                goto L_1F3DAE0;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(this.projectile + 0x58));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3DAE0;
            }
            UnityEngine.Transform.get_position(t1);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3DAE0;
            }
            UnityEngine.Transform.get_position(t2);
            this.lastTargetVector = (f0 - f0);
            MEM64(this + 0x28) = (f1 - f1);
            MEM32(this + 0x28) = (f2 - f2);
            if (*(0x3B067B8) != 0) {
                f11 = (f1 - f1);
                f8 = (f0 - f0);
                f9 = (f2 - f2);
                x19 = this;
                goto L_1F3DA98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f11 = MEM32(this + 0x24);
            f8 = this.lastTargetVector;
            f9 = MEM32(this + 0x28);
            L_1F3DA98:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F3DAB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F3DAB0:
            this.lastTargetDist = sqrt((((f8 * f8) + (f11 * f11)) + (f9 * f9)));
            return;
            L_1F3DAE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3EDD8 Offset: 0x1F3EDD8
        public bool get_HasAquiredTarget()
        {
            return this.hasAquiredTarget;
        }

        // RVA: 0x1F3ED74 Offset: 0x1F3ED74
        private void UpdateHomingTargetting()
        {
            if (this.projectile == 0) {
                x0 = this;
                goto L_1F3EDD4;
            }
            if (MEM64(this.projectile + 0x40) == 0) goto L_1F3EDD4;
            if (MEM8(MEM64(this.projectile + 0x40) + 0x74) == 0) goto L_1F3EDCC;
            if (this.hasAquiredTarget == 0) {
                f0 = this.lastDotToTarget;
                x9 = MEM64(this.projectile + 0x40);
                goto L_1F3EDB8;
            }
            if (this.lastDotToTarget >= 0) goto L_1F3EDCC;
            Pixelfactor.IP.Engine.Projectile.set_Target(this.projectile, 0); // tail call
            return;
            L_1F3EDB8:
            if (f0 <= MEM32(x9 + 0x70)) goto L_1F3EDCC;
            MEM8(x0 + 0x19) = 1;
            L_1F3EDCC:
            return;
            L_1F3EDD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3E908 Offset: 0x1F3E908
        private void RotateTowardsTarget()
        {
            if ((*(0x3B0ACD1) & 1) != 0) {
                x19 = this;
                goto L_1F3E94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD1) = 1;
            L_1F3E94C:
            local_48 = 0;
            local_40 = 0;
            local_38 = 0;
            local_30 = 0;
            local_28 = 0;
            local_20 = 0;
            local_18 = 0;
            local_10 = 0;
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3ED70;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            local_40 = f0;
            local_48 = f1;
            local_48 = f2;
            if (this.projectile == 0) {
                x0 = t2;
                goto L_1F3ED70;
            }
            if (MEM64(this.projectile + 0x58) == 0) {
                x0 = MEM64(this.projectile + 0x58);
                goto L_1F3ED70;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this.projectile + 0x58));
            if (this.projectile == 0) {
                x0 = t3;
                goto L_1F3ED70;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1F3ED70;
            }
            t4 = UnityEngine.Transform.TransformPoint(t3, 0);
            local_30 = f0;
            local_38 = f1;
            local_38 = f2;
            if (this.projectile == 0) {
                x0 = t4;
                goto L_1F3ED70;
            }
            if (MEM64(this.projectile + 0x40) == 0) {
                x0 = t4;
                goto L_1F3ED70;
            }
            if (MEM8(MEM64(this.projectile + 0x40) + 0xC4) == 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F3EC0C;
            }
            if (this.lastTargetDist >= 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F3EC0C;
            }
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x21 = 0x3b06000;
                x8 = this.projectile;
                goto L_1F3EA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = 0x3b06000;
            x8 = this.projectile;
            L_1F3EA2C:
            local_20 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_28 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (x8 == 0) goto L_1F3ED70;
            if (MEM64(x8 + 0x58) == 0) goto L_1F3ED70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x8 + 0x58) + 0xC0);
                x22 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F3EA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(x8 + 0x58) + 0xC0);
            x22 = &slot(typeof(UnityEngine.Vector3));
            L_1F3EA74:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F3EAA0;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_1F3ED70;
            }
            t6 = UnityEngine.Rigidbody.get_velocity(x20);
            local_20 = f0;
            local_28 = f1;
            local_28 = f2;
            x0 = t6;
            L_1F3EAA0:
            if (MEM8(x21 + 0x66F) != 0) {
                f8 = this.maxSpd;
                goto L_1F3EAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x21 + 0x66F) = 1;
            f8 = this.maxSpd;
            L_1F3EAC0:
            local_10 = MEM64(MEM64(MEM64(x22) + 0xB8));
            local_18 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x8);
            t7 = Pixelfactor.IP.Geometry.GetInteceptPosition((sp + 0x40), (sp + 0x30), (sp + 0x20), (sp + 0x10), 0);
            if ((t7 & 1) == 0) goto L_1F3ED4C;
            t8 = UnityEngine.Component.get_transform(this);
            t9 = UnityEngine.Component.get_transform(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F3ED70;
            }
            UnityEngine.Transform.get_rotation(t9);
            local_9c = f2;
            t10 = UnityEngine.Quaternion.LookRotation(0);
            if (this.projectile == 0) {
                x0 = t10;
                goto L_1F3ED70;
            }
            if (MEM64(this.projectile + 0x40) == 0) {
                x0 = t10;
                goto L_1F3ED70;
            }
            t11 = UnityEngine.Time.get_deltaTime();
            local_c = f1;
            local_98 = f0;
            if (min(abs(((f3 * f3) + ((f2 * f2) + ((f0 * f0) + (f1 * f1))))), ?) > *(0x2B4290C)) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x20 = t8;
                goto L_1F3ED2C;
            }
            t12 = acosf(min(abs(((f3 * f3) + ((f2 * f2) + ((f0 * f0) + (f1 * f1))))), ?));
            if (((t12 + t12) * *(0x2ADDC48)) == 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x20 = t8;
                goto L_1F3ED2C;
            }
            local_0 = min(((MEM32(MEM64(this.projectile + 0x40) + 0xB0) * t11) / ((t12 + t12) * *(0x2ADDC48))), ?);
            f10 = f2;
            f11 = f3;
            f9 = f1;
            x20 = t8;
            goto L_1F3ED08;
            L_1F3EC0C:
            t13 = UnityEngine.Component.get_transform(this);
            t14 = UnityEngine.Component.get_transform(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_1F3ED70;
            }
            UnityEngine.Transform.get_rotation(t14);
            local_98 = f1;
            local_a0 = f0;
            t15 = UnityEngine.Quaternion.LookRotation(0);
            if (this.projectile == 0) {
                x0 = t15;
                goto L_1F3ED70;
            }
            if (MEM64(this.projectile + 0x40) == 0) {
                x0 = t15;
                goto L_1F3ED70;
            }
            local_c = MEM32(MEM64(this.projectile + 0x40) + 0xB0);
            t16 = UnityEngine.Time.get_deltaTime();
            if (min(abs(((f3 * f3) + ((f2 * f2) + ((f2 * f0) + (f1 * f1))))), ?) > *(0x2B4290C)) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x20 = t13;
                goto L_1F3ED2C;
            }
            t17 = acosf(min(abs(((f3 * f3) + ((f2 * f2) + ((f2 * f0) + (f1 * f1))))), ?));
            if (((t17 + t17) * *(0x2ADDC48)) == 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x20 = t13;
                goto L_1F3ED2C;
            }
            local_0 = min(((MEM32(MEM64(this.projectile + 0x40) + 0xB0) * t16) / ((t17 + t17) * *(0x2ADDC48))), ?);
            f10 = f2;
            f11 = f3;
            f9 = f1;
            x20 = t13;
            L_1F3ED08:
            t18 = UnityEngine.Quaternion.SlerpUnclamped(0, x1, x2);
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            x0 = t18;
            L_1F3ED2C:
            if (x20 == 0) goto L_1F3ED70;
            UnityEngine.Transform.set_rotation(x20, 0);
            L_1F3ED4C:
            return;
            L_1F3ED70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3DCF4 Offset: 0x1F3DCF4
        private void UpdateTarget()
        {
            if ((*(0x3B0ACD2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3DD24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD2) = 1;
            L_1F3DD24:
            if (this.projectile == 0) goto L_1F3DE58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x38);
                x21 = MEM64(this.projectile + 0x58);
                x22 = this.oldTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F3DD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x38);
            x21 = MEM64(this.projectile + 0x58);
            x22 = this.oldTarget;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F3DD50:
            t1 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t1 & 1) == 0) goto L_1F3DE48;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F3DD78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F3DD78:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F3DDC4;
            }
            if (this.projectile == 0) {
                x0 = t2;
                goto L_1F3DE58;
            }
            if (MEM64(this.projectile + 0x40) == 0) {
                x0 = t2;
                goto L_1F3DE58;
            }
            if (MEM8(MEM64(this.projectile + 0x40) + 0x7C) == 0) {
                x0 = t2;
                goto L_1F3DDC4;
            }
            if (MEM64(this.projectile + 0x28) == 0) {
                x0 = t2;
                goto L_1F3DE58;
            }
            if (MEM64(MEM64(this.projectile + 0x28) + 0x6F8) == 0) {
                x0 = MEM64(MEM64(this.projectile + 0x28) + 0x6F8);
                goto L_1F3DE58;
            }
            Pixelfactor.IP.Engine.MissileLockController.RemoveMissileLock(MEM64(MEM64(this.projectile + 0x28) + 0x6F8), this, this.oldTarget);
            L_1F3DDC4:
            if (this.projectile == 0) goto L_1F3DE58;
            MEM64(x20) = MEM64(this.projectile + 0x58);
            IL2CPP_WRITE_BARRIER(x20, MEM64(this.projectile + 0x58));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x20);
                goto L_1F3DDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x20);
            L_1F3DDF0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F3DE48;
            if (this.projectile == 0) {
                x0 = t3;
                goto L_1F3DE58;
            }
            if (MEM64(this.projectile + 0x40) == 0) {
                x0 = t3;
                goto L_1F3DE58;
            }
            if (MEM8(MEM64(this.projectile + 0x40) + 0x7C) == 0) goto L_1F3DE48;
            if (MEM64(this.projectile + 0x28) == 0) {
                x0 = t3;
                goto L_1F3DE58;
            }
            if (MEM64(MEM64(this.projectile + 0x28) + 0x6F8) == 0) {
                x0 = MEM64(MEM64(this.projectile + 0x28) + 0x6F8);
                goto L_1F3DE58;
            }
            Pixelfactor.IP.Engine.MissileLockController.AddMissileLock(MEM64(MEM64(this.projectile + 0x28) + 0x6F8), this, this.oldTarget); // tail call
            return;
            L_1F3DE48:
            return;
            L_1F3DE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3EDE0 Offset: 0x1F3EDE0
        public bool IsLockedOnTo(Unit unit)
        {
            if ((*(0x3B0ACD3) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F3EE10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACD3) = 1;
            L_1F3EE10:
            if (this.hasAquiredTarget == 0) goto L_1F3EE20;
            if (this.disrupted == 0) goto L_1F3EE30;
            L_1F3EE20:
            return 0;
            L_1F3EE30:
            if (this.projectile == 0) goto L_1F3EE6C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.projectile + 0x58);
                goto L_1F3EE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.projectile + 0x58);
            L_1F3EE54:
            return UnityEngine.Object.op_Equality(x20, unit); // tail call
            L_1F3EE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3EE70 Offset: 0x1F3EE70
        public void .ctor()
        {
            this.thrust = 0x3f800000;
            this.LoseTargetDistance = 0x447a0000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
