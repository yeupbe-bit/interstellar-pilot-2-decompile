// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1402
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveProjectileTurret : ActiveTurret
    {
        // ---- Fields ----
        private Projectile lastFiredProjectile; // 0x90
        public ProjectileTurretComponent ProjectileTurret; // 0x98
        private ProjectileTurretClass projectileTurretClass; // 0xA0
        private Vector3 targetFireLocalPosition; // 0xA8

        // ---- Methods ----

        // RVA: 0x1FDF3AC Offset: 0x1FDF3AC
        public ProjectileTurretClass get_ProjectileTurretClass()
        {
            return this.projectileTurretClass;
        }

        // RVA: 0x1FDF3B4 Offset: 0x1FDF3B4
        public void set_ProjectileTurretClass(ProjectileTurretClass value)
        {
            this.projectileTurretClass = value;
            IL2CPP_WRITE_BARRIER((this + 0xA0), value); // tail call
            return;
        }

        // RVA: 0x1FDF3BC Offset: 0x1FDF3BC
        public Projectile get_LastFiredProjectile()
        {
            return this.lastFiredProjectile;
        }

        // RVA: 0x1FDF3C4 Offset: 0x1FDF3C4
        public ProjectileClass get_CurProjectileClass()
        {
            if (this.ProjectileTurret == 0) {
                x0 = this;
                goto L_1FDF3DC;
            }
            return MEM64(this.ProjectileTurret + 0x80);
            L_1FDF3DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDF3E0 Offset: 0x1FDF3E0
        public void set_CurProjectileClass(ProjectileClass value)
        {
            if (this.ProjectileTurret == 0) {
                x0 = this.ProjectileTurret;
                x1 = value;
                goto L_1FDF3F8;
            }
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.set_CurProjectileClass(this.ProjectileTurret, value); // tail call
            return;
            L_1FDF3F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDF3FC Offset: 0x1FDF3FC
        protected override void onInit()
        {
            if ((*(0x3B0B323) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FDF428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0B323) = 1;
            L_1FDF428:
            if (MEM64(this + 0x70) == 0) goto L_1FDF4B0;
            if (MEM64(MEM64(this + 0x70) + 0x78) == 0) goto L_1FDF49C;
            if (MEM8(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_1FDF490;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C) - 1)]) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_1FDF490;
            }
            this.projectileTurretClass = MEM64(MEM64(this + 0x70) + 0x78);
            if (MEM8(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x19 = (this + 0xA0);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_1FDF490;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C) - 1)]) == typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass)) {
                x19 = (this + 0xA0);
                goto L_1FDF4A0;
            }
            x1 = MEM64(MEM64(this + 0x70) + 0x78);
            x19 = (this + 0xA0);
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
            L_1FDF490:
            il2cpp_helper_0xB0EE7C(x1);
            L_1FDF49C:
            MEM64(x19 + 0xA0) = 0;
            x19 = (x19 + 0xA0);
            L_1FDF4A0:
            IL2CPP_WRITE_BARRIER(x19, x1); // tail call
            return;
            L_1FDF4B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDF4B4 Offset: 0x1FDF4B4
        protected override void fire(Unit target)
        {
            if ((*(0x3B0B324) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_1FDF520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Projectile turret fired but doesn't have an assigned projectile type or the projectile type has no prefab. ProjectileType: " /* string literal */);
            *(0x3B0B324) = 1;
            L_1FDF520:
            local_0 = 0;
            local_8 = 0;
            if (this.ProjectileTurret == 0) goto L_1FDF744;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.ProjectileTurret + 0x80);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FDF548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.ProjectileTurret + 0x80);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FDF548:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FDF6B4;
            }
            if (x21 == 0) {
                x0 = t1;
                goto L_1FDF744;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x90);
                goto L_1FDF574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21 + 0x90);
            L_1FDF574:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FDF6B4;
            }
            if (MEM64(this + 0x28) == 0) {
                x0 = t2;
                goto L_1FDF744;
            }
            if (MEM64(MEM64(this + 0x28) + 0x570) == 0) {
                x0 = MEM64(MEM64(this + 0x28) + 0x570);
                goto L_1FDF744;
            }
            t3 = Pixelfactor.IP.Engine.EnginePooler.GetPooledObjectOrCreate(MEM64(MEM64(this + 0x28) + 0x570), MEM64(x21 + 0x90));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FDF744;
            }
            UnityEngine.GameObject.SetActive(t3, 1);
            t4 = UnityEngine.GameObject.get_transform(t3);
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FDF744;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (t4 == 0) {
                x0 = t6;
                goto L_1FDF744;
            }
            UnityEngine.Transform.set_position(t4, 0);
            t7 = UnityEngine.GameObject.GetComponent<object>(t3);
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t7;
                goto L_1FDF620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t7;
            L_1FDF620:
            t8 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FDF66C;
            }
            if (target == 0) {
                x0 = t8;
                goto L_1FDF744;
            }
            t9 = UnityEngine.Component.get_transform(target);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FDF744;
            }
            UnityEngine.Transform.TransformPoint(t9, 0);
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            L_1FDF66C:
            if (MEM64(this + 0x78) == 0) goto L_1FDF744;
            if (x22 == 0) goto L_1FDF744;
            Pixelfactor.IP.Engine.Projectile.Initialise(x22, MEM64(MEM64(this + 0x78) + 0x20), x21, this, target, 0, 0);
            this.lastFiredProjectile = x22;
            IL2CPP_WRITE_BARRIER((this + 0x90), x22);
            goto L_1FDF724;
            L_1FDF6B4:
            if (this.ProjectileTurret == 0) goto L_1FDF744;
            if (MEM64(this.ProjectileTurret + 0x80) == 0) {
                x20 = "Projectile turret fired but doesn't have an assigned projectile type or the projectile type has no prefab. ProjectileType: " /* string literal */;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FDF6EC;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.ProjectileTurret + 0x80)) + 0x168))(MEM64(this.ProjectileTurret + 0x80), MEM64(MEM64(MEM64(this.ProjectileTurret + 0x80)) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t10;
            x20 = "Projectile turret fired but doesn't have an assigned projectile type or the projectile type has no prefab. ProjectileType: " /* string literal */;
            x21 = &slot(typeof(UnityEngine.Debug));
            goto L_1FDF6F0;
            L_1FDF6EC:
            x1 = 0;
            L_1FDF6F0:
            t11 = System.String.Concat(x20, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t11;
                goto L_1FDF714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t11;
            L_1FDF714:
            UnityEngine.Debug.LogWarning(x20, this);
            L_1FDF724:
            Pixelfactor.IP.Engine.ActiveTurret.FinishFiring(this);
            return;
            L_1FDF744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDF76C Offset: 0x1FDF76C
        protected override Quaternion GenerateInaccuracy()
        {
            if (this.ProjectileTurret == 0) {
                x0 = this;
                goto L_1FDF794;
            }
            if (MEM64(this.ProjectileTurret + 0x80) == 0) goto L_1FDF788;
            goto L_1FDF78C;
            L_1FDF788:
            L_1FDF78C:
            return Pixelfactor.IP.Engine.ActiveTurret.GenerateInaccuracyInternal(this, x1); // tail call
            L_1FDF794:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1FDF798 Offset: 0x1FDF798
        protected override void UpdateBurstCharge()
        {
            if ((*(0x3B0B325) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FDF7C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B325) = 1;
            L_1FDF7C4:
            if (this.ProjectileTurret == 0) goto L_1FDF880;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ProjectileTurret + 0x80);
                goto L_1FDF7E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ProjectileTurret + 0x80);
            L_1FDF7E8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDF860;
            if (MEM64(this + 0x70) == 0) {
                x0 = MEM64(this + 0x70);
                goto L_1FDF880;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x70)) + 0x288))(MEM64(this + 0x70), MEM64(MEM64(MEM64(this + 0x70)) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1FDF834;
            if (MEM64(this + 0x70) == 0) {
                x0 = MEM64(this + 0x70);
                goto L_1FDF880;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x70)) + 0x2A8))(MEM64(this + 0x70), MEM64(MEM64(MEM64(this + 0x70)) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1FDF860;
            L_1FDF834:
            t4 = UnityEngine.Time.get_time();
            if (x20 == 0) goto L_1FDF880;
            if (t4 <= (MEM32(this + 0x68) + MEM32(x20 + 0x48))) goto L_1FDF874;
            goto L_1FDF868;
            L_1FDF860:
            L_1FDF868:
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0); // tail call
            return;
            L_1FDF874:
            return;
            L_1FDF880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDFB3C Offset: 0x1FDFB3C
        protected override void OnFireStateChanged(TurretFireState oldFireState)
        {
            if ((*(0x3B0B326) & 1) != 0) {
                x1 = oldFireState;
                x19 = this;
                goto L_1FDFB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B326) = 1;
            L_1FDFB68:
            if (MEM32(this + 0x44) != 1) goto L_1FDFC00;
            if (*(0x3B0666F) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FDFB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FDFB9C:
            this.targetFireLocalPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xB0) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                goto L_1FDFBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x60);
            L_1FDFBD0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDFC00;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x238))(this, MEM64(MEM64(this) + 0x240), x2, x3, x4, x5, x6, x7);
            this.targetFireLocalPosition = f0;
            MEM64(this + 0xB0) = f1;
            MEM32(this + 0xB0) = f2;
            L_1FDFC00:
            return;
        }

        // RVA: 0x1FDFC0C Offset: 0x1FDFC0C
        protected virtual Vector3 GetSubTargetLocalPosition()
        {
            if (this.projectileTurretClass == 0) {
                x0 = this;
                goto L_1FDFC70;
            }
            if (MEM8(this.projectileTurretClass + 0x114) == 0) goto L_1FDFC30;
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.GetUnitSubTargetLocalPosition(MEM64(this + 0x60));
            x0 = t1;
            goto L_1FDFC68;
            L_1FDFC30:
            if (*(0x3B0666F) != 0) goto L_1FDFC50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FDFC50:
            L_1FDFC68:
            return x0;
            L_1FDFC70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDFC74 Offset: 0x1FDFC74
        protected override int GetFireBurstRounds()
        {
            if ((*(0x3B0B327) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FDFCA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B327) = 1;
            L_1FDFCA0:
            if (this.ProjectileTurret == 0) goto L_1FDFCF4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.ProjectileTurret + 0x80);
                goto L_1FDFCC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.ProjectileTurret + 0x80);
            L_1FDFCC4:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1FDFCE4;
            if (x19 == 0) {
                x0 = t1;
                goto L_1FDFCF4;
            }
            x0 = MEM32(x19 + 0x44);
            goto L_1FDFCE8;
            L_1FDFCE4:
            x0 = 1;
            L_1FDFCE8:
            return x0;
            L_1FDFCF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDFD00 Offset: 0x1FDFD00
        public void .ctor()
        {
            Pixelfactor.IP.Engine.ActiveTurret.ctor(this); // tail call
            return;
        }
    }
}
