// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1401
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveLaserTurret : ActiveTurret
    {
        // ---- Fields ----
        private static DamageType damageType; // 0x0
        protected bool hasHitTarget; // 0x90
        protected float laserLength; // 0x94
        private ActiveLaserState laserState; // 0x98
        private float laserStateChangeTime; // 0x9C
        public LaserTurretComponent LaserTurret; // 0xA0
        private LaserTurretClass laserTurretClass; // 0xA8
        protected Nullable<float> lastDistToTarget; // 0xB0
        private LineRenderer lastFireLineRenderer; // 0xB8
        protected Vector3 lastFireSubTargetPosition; // 0xC0
        protected Vector3 lastLaserHitRelativePosition; // 0xCC
        private ShieldHitInfo lastShieldHitInfo; // 0xD8
        private Vector3 lastTargetSectorPosition; // 0xE0
        private MaterialPropertyBlock lineRenderedMaterialPropertyBlock; // 0xF0

        // ---- Methods ----

        // RVA: 0x1FDCCE4 Offset: 0x1FDCCE4
        public LaserTurretClass get_LaserTurretClass()
        {
            return this.laserTurretClass;
        }

        // RVA: 0x1FDCCEC Offset: 0x1FDCCEC
        public void set_LaserTurretClass(LaserTurretClass value)
        {
            this.laserTurretClass = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x1FDCCF4 Offset: 0x1FDCCF4
        public ActiveLaserState get_LaserState()
        {
            return this.laserState;
        }

        // RVA: 0x1FDCCFC Offset: 0x1FDCCFC
        public void set_LaserState(ActiveLaserState value)
        {
            if ((*(0x3B0B312) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_1FDCD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B312) = 1;
            L_1FDCD2C:
            if (this.laserState != value) {
                x20 = this.laserState;
                goto L_1FDCD44;
            }
            return;
            L_1FDCD44:
            this.laserState = value;
            t1 = UnityEngine.Time.get_time();
            this.laserStateChangeTime = t1;
            if (this.laserState == 0) goto L_1FDCDA8;
            if (this.laserState != 1) goto L_1FDCDB4;
            this.laserLength = 0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.lastFireLineRenderer;
                goto L_1FDCD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.lastFireLineRenderer;
            L_1FDCD84:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FDCDB4;
            Pixelfactor.IP.Engine.ActiveLaserTurret.SetLineColors(this, x1);
            goto L_1FDCDB4;
            L_1FDCDA8:
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0);
            L_1FDCDB4:
            goto MEM64(this.damageType + 0x258); // indirect jump / switch
        }

        // RVA: 0x1FDCE3C Offset: 0x1FDCE3C
        public Unit get_LastFireTarget()
        {
            return MEM64(this + 0x60);
        }

        // RVA: 0x1FDCE44 Offset: 0x1FDCE44
        protected override void onInit()
        {
            if ((*(0x3B0B313) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FDCE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.MaterialPropertyBlock));
            *(0x3B0B313) = 1;
            L_1FDCE7C:
            if (MEM64(this + 0x70) == 0) goto L_1FDCF44;
            if (MEM64(MEM64(this + 0x70) + 0x78) == 0) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                goto L_1FDCEF4;
            }
            if (MEM8(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass);
                goto L_1FDCEE8;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C) - 1)]) != typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass);
                goto L_1FDCEE8;
            }
            this.laserTurretClass = MEM64(MEM64(this + 0x70) + 0x78);
            if (MEM8(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass);
                goto L_1FDCEE8;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C) - 1)]) == typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass)) {
                x0 = (this + 0xA8);
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                goto L_1FDCEFC;
            }
            x1 = MEM64(MEM64(this + 0x70) + 0x78);
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass);
            L_1FDCEE8:
            il2cpp_helper_0xB0EE7C(x1);
            L_1FDCEF4:
            this.laserTurretClass = 0;
            x0 = (this + 0xA8);
            L_1FDCEFC:
            IL2CPP_WRITE_BARRIER(x0, x1);
            this.laserState = 0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.MaterialPropertyBlock));
            if (x0 == 0) goto L_1FDCF44;
            UnityEngine.MaterialPropertyBlock.ctor(x0);
            this.lineRenderedMaterialPropertyBlock = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF0), x0);
            MEM64((this + 0xF0) - 0x40) = 0;
            return;
            L_1FDCF44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDCF4C Offset: 0x1FDCF4C
        protected override Quaternion GenerateInaccuracy()
        {
            if ((*(0x3B0B314) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FDCF80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B314) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FDCF80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FDCF90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FDCF90:
            if (*(0x3B07B16) != 0) goto L_1FDCFB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FDCFB0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDCFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDCFC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDCFF4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDCFF4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1FDCFF4;
            return Pixelfactor.IP.Engine.ActiveTurret.GenerateInaccuracyInternal(this, x1); // tail call
            L_1FDCFF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDD290 Offset: 0x1FDD290
        protected override void update()
        {
            if ((*(0x3B0B315) & 1) != 0) {
                x19 = this;
                goto L_1FDD2F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B315) = 1;
            L_1FDD2F8:
            local_28 = 0;
            local_20 = 0;
            local_3c = 0;
            local_18 = 0;
            local_10 = 0;
            if (MEM32(this + 0x44) == 0) goto L_1FDD78C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FDD330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x60);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FDD330:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDD360;
            t2 = Pixelfactor.IP.Engine.ActiveLaserTurret.IsLastFireTargetValid(this);
            if ((t2 & 1) == 0) goto L_1FDD360;
            Pixelfactor.IP.Engine.ActiveLaserTurret.UpdateLastTargetPosition(this);
            x20 = 1;
            goto L_1FDD364;
            L_1FDD360:
            x20 = 0;
            L_1FDD364:
            Pixelfactor.IP.Engine.ActiveTurret.get_SectorPosition(this);
            UnityEngine.Quaternion.op_Multiply(0, x1);
            local_20 = f0;
            local_28 = f1;
            local_28 = f2;
            if (*(0x3B067B8) != 0) {
                f10 = f1;
                f8 = f2;
                f9 = f0;
                goto L_1FDD3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f1;
            f8 = f2;
            f9 = f0;
            L_1FDD3D4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x23 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1FDD3F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1FDD3F4:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            this.lastDistToTarget = 0;
            if (x20 == 0) goto L_1FDD514;
            if (this.laserTurretClass == 0) goto L_1FDD7F4;
            if (MEM32(this.laserTurretClass + 0xF8) == 1) goto L_1FDD514;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDD7F4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_ShieldEnabled(MEM64(this + 0x60));
            if ((t3 & 1) == 0) goto L_1FDD514;
            if (MEM64(this + 0x60) == 0) {
                x0 = t3;
                goto L_1FDD7F4;
            }
            if (MEM64(MEM64(this + 0x60) + 0x88) == 0) {
                x0 = t3;
                goto L_1FDD7F4;
            }
            t4 = Pixelfactor.IP.Engine.ActiveLaserTurret.GetTargetShieldIndex(this);
            if (MEM64(MEM64(MEM64(this + 0x60) + 0x88) + 0x158) == 0) {
                x0 = t4;
                goto L_1FDD7F4;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(MEM64(MEM64(MEM64(this + 0x60) + 0x88) + 0x158), t4);
            if ((t5 & 1) != 0) goto L_1FDD514;
            if (MEM64(this + 0x60) == 0) {
                x0 = t5;
                goto L_1FDD7F4;
            }
            if (MEM64(MEM64(this + 0x60) + 0xE0) == 0) {
                x0 = MEM64(MEM64(this + 0x60) + 0xE0);
                goto L_1FDD7F4;
            }
            t6 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(MEM64(this + 0x60) + 0xE0));
            if ((this.lastDistToTarget & 0xff) == 0) goto L_1FDD4CC;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            x8 = 0;
            x9 = 0;
            goto L_1FDD4D4;
            L_1FDD4CC:
            x8 = 0;
            x9 = 0;
            L_1FDD4D4:
            this.lastDistToTarget = ((x8 & 0xffffffff) | x9);
            if ((x9 >> 32) >= 0) goto L_1FDD514;
            if ((x8 & 0xff) == 0) goto L_1FDD514;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            this.lastDistToTarget = 0;
            L_1FDD514:
            if (this.laserState == 3) goto L_1FDD6BC;
            if (this.laserState == 2) goto L_1FDD644;
            if (this.laserState != 1) goto L_1FDD754;
            Pixelfactor.IP.Engine.ActiveLaserTurret.IncreaseLaserLength(this);
            if (this.laserState == 1) goto L_1FDD60C;
            local_3c = 0;
            if (*(0x3B0666F) != 0) goto L_1FDD568;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FDD568:
            local_10 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_18 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            t7 = INDIRECT_CALL(MEM64(this.damageType + 0x238))(this, MEM64(this + 0x60), (sp + 0x20), (sp + 0x3c), (sp + 0x10), MEM64(this.damageType + 0x240), x6, x7);
            if ((t7 & 1) == 0) goto L_1FDD60C;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDD7F4;
            }
            t8 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t8 == 0) {
                x0 = t8;
                goto L_1FDD7F4;
            }
            UnityEngine.Transform.InverseTransformPoint(t8, 0);
            this.lastLaserHitRelativePosition = f0;
            MEM64(this + 0xD4) = f1;
            MEM32(this + 0xD4) = f2;
            this.hasHitTarget = 1;
            this.laserLength = 0;
            t9 = INDIRECT_CALL(MEM64(this.damageType + 0x248))(this, MEM64(this.damageType + 0x250), x2, x3, x4, x5, x6, x7);
            t10 = Pixelfactor.IP.Engine.ActiveLaserTurret.IsLastFireTargetValid(this);
            x20 = t10;
            L_1FDD60C:
            if (this.hasHitTarget != 0) goto L_1FDD754;
            t11 = UnityEngine.Time.get_time();
            if (this.laserTurretClass == 0) goto L_1FDD7F4;
            if ((t11 - MEM32(this + 0x68)) <= MEM32(this.laserTurretClass + 0x110)) goto L_1FDD7B0;
            L_1FDD638:
            x0 = this;
            x1 = 3;
            goto L_1FDD750;
            L_1FDD644:
            if ((x20 & 1) == 0) goto L_1FDD734;
            t12 = UnityEngine.Time.get_time();
            if (this.laserTurretClass == 0) goto L_1FDD7F4;
            if ((t12 - MEM32(this + 0x68)) <= MEM32(this.laserTurretClass + 0x108)) goto L_1FDD678;
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 3);
            L_1FDD678:
            Pixelfactor.IP.Engine.ActiveLaserTurret.UpdateShieldImpact(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.lastFireLineRenderer;
                goto L_1FDD694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.lastFireLineRenderer;
            L_1FDD694:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1FDD6B4;
            Pixelfactor.IP.Engine.ActiveLaserTurret.SetLineColors(this, x1);
            L_1FDD6B4:
            x20 = 1;
            goto L_1FDD754;
            L_1FDD6BC:
            if (this.hasHitTarget != 0) goto L_1FDD6CC;
            Pixelfactor.IP.Engine.ActiveLaserTurret.IncreaseLaserLength(this);
            L_1FDD6CC:
            t14 = UnityEngine.Time.get_time();
            if (this.laserTurretClass == 0) goto L_1FDD7F4;
            if ((? - ((t14 - this.laserStateChangeTime) / MEM32(this.laserTurretClass + 0x10C))) <= 0) goto L_1FDD748;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = (? - ((t14 - this.laserStateChangeTime) / MEM32(this.laserTurretClass + 0x10C)));
                x21 = this.lastFireLineRenderer;
                goto L_1FDD710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = (? - ((t14 - this.laserStateChangeTime) / MEM32(this.laserTurretClass + 0x10C)));
            x21 = this.lastFireLineRenderer;
            L_1FDD710:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_1FDD754;
            Pixelfactor.IP.Engine.ActiveLaserTurret.SetLineColors(this, x1);
            goto L_1FDD754;
            L_1FDD734:
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 3);
            x20 = 0;
            goto L_1FDD754;
            L_1FDD748:
            x0 = this;
            x1 = 0;
            L_1FDD750:
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, x1);
            L_1FDD754:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.lastFireLineRenderer;
                goto L_1FDD768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.lastFireLineRenderer;
            L_1FDD768:
            t16 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t16 & 1) == 0) goto L_1FDD78C;
            Pixelfactor.IP.Engine.ActiveLaserTurret.UpdateLineRenderer(this, (x20 & 1), (sp + 0x20));
            L_1FDD78C:
            return;
            L_1FDD7B0:
            if (this.lastDistToTarget == 0) goto L_1FDD754;
            if (this.lastDistToTarget == 0) goto L_1FDD754;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            if (0 == 0) goto L_1FDD754;
            if (this.laserLength > local_c) goto L_1FDD638;
            goto L_1FDD754;
            L_1FDD7F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDDE04 Offset: 0x1FDDE04
        protected override void fire(Unit target)
        {
            if ((*(0x3B0B316) & 1) != 0) {
                x1 = target;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FDDE38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B316) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FDDE38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                goto L_1FDDE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x60);
            L_1FDDE4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDDEE8;
            if (*(0x3B0666F) != 0) goto L_1FDDE80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FDDE80:
            this.lastFireSubTargetPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xC8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.lastFireLineRenderer = 0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), 0);
            this.hasHitTarget = 0;
            Pixelfactor.IP.Engine.ActiveLaserTurret.TryCreateLineRenderer(this);
            this.lastShieldHitInfo = 0;
            IL2CPP_WRITE_BARRIER((this + 0xD8), 0);
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 1);
            Pixelfactor.IP.Engine.ActiveLaserTurret.UpdateLastTargetPosition(this); // tail call
            return;
            L_1FDDEE8:
            return;
        }

        // RVA: 0x1FDDEF4 Offset: 0x1FDDEF4
        protected void TryCreateLineRenderer()
        {
            if ((*(0x3B0B317) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FDDF38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<LineRenderer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B317) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FDDF38:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.laserTurretClass;
                goto L_1FDDF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.laserTurretClass;
            L_1FDDF4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDE178;
            if (this.laserTurretClass == 0) {
                x0 = t1;
                goto L_1FDE188;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.laserTurretClass + 0x120);
                goto L_1FDDF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.laserTurretClass + 0x120);
            L_1FDDF7C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FDE178;
            if (MEM64(this + 0x28) == 0) {
                x0 = t2;
                goto L_1FDE188;
            }
            if (this.laserTurretClass == 0) {
                x0 = t2;
                goto L_1FDE188;
            }
            if (MEM64(MEM64(this + 0x28) + 0x570) == 0) {
                x0 = MEM64(MEM64(this + 0x28) + 0x570);
                goto L_1FDE188;
            }
            t3 = Pixelfactor.IP.Engine.EnginePooler.GetPooledObjectOrCreate(MEM64(MEM64(this + 0x28) + 0x570), MEM64(this.laserTurretClass + 0x120));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FDE188;
            }
            UnityEngine.GameObject.SetActive(t3, 1);
            t4 = UnityEngine.GameObject.get_transform(t3);
            t5 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t5;
                goto L_1FDE188;
            }
            UnityEngine.Transform.SetParent(t4, t5);
            t6 = UnityEngine.GameObject.get_transform(t3);
            if (*(0x3B0666F) != 0) {
                x0 = t6;
                x20 = t3;
                x21 = t6;
                goto L_1FDE028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t3;
            x21 = t6;
            L_1FDE028:
            if (x21 == 0) goto L_1FDE188;
            UnityEngine.Transform.set_localPosition(x21, 0);
            t7 = UnityEngine.GameObject.get_transform(x20);
            if (*(0x3B06670) != 0) {
                x0 = t7;
                x21 = t7;
                goto L_1FDE080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x21 = t7;
            L_1FDE080:
            if (x21 == 0) goto L_1FDE188;
            UnityEngine.Transform.set_localRotation(x21, 0);
            t8 = UnityEngine.GameObject.GetComponent<object>(x20);
            this.lastFireLineRenderer = t8;
            IL2CPP_WRITE_BARRIER((this + 0xB8), t8);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xB8);
                x21 = MEM64((this + 0xB8));
                goto L_1FDE0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xB8);
            x21 = MEM64((this + 0xB8));
            L_1FDE0E4:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1FDE178;
            t10 = UnityEngine.Component.get_transform(this);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FDE188;
            }
            t11 = UnityEngine.Transform.get_position(t10);
            if (this.lastFireLineRenderer == 0) {
                x0 = t11;
                goto L_1FDE188;
            }
            UnityEngine.LineRenderer.SetPosition(this.lastFireLineRenderer, 0, 0);
            t12 = UnityEngine.Component.get_transform(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_1FDE188;
            }
            t13 = UnityEngine.Transform.get_position(t12);
            if (this.lastFireLineRenderer == 0) {
                x0 = t13;
                goto L_1FDE188;
            }
            UnityEngine.LineRenderer.SetPosition(this.lastFireLineRenderer, 1, 0);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FDE188;
            }
            UnityEngine.Renderer.set_enabled(MEM64(x20), 1); // tail call
            return;
            L_1FDE178:
            return;
            L_1FDE188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDE190 Offset: 0x1FDE190
        protected override void OnFireStateChanged(TurretFireState oldFireState)
        {
            if (MEM32(this + 0x44) != 2) goto L_1FDE1A0;
            return;
            L_1FDE1A0:
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 0); // tail call
            return;
        }

        // RVA: 0x1FDE1AC Offset: 0x1FDE1AC
        protected virtual bool DetectTargetUnitCollision(Unit unit, ref Vector3 vectorToTarget, out float distance, out Vector3 intersectPointWorld)
        {
            if ((*(0x3B0B318) & 1) != 0) {
                x1 = unit;
                x19 = intersectPointWorld;
                x2 = vectorToTarget;
                x20 = distance;
                x21 = this;
                x23 = vectorToTarget;
                x3 = distance;
                x4 = intersectPointWorld;
                goto L_1FDE1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B318) = 1;
            L_1FDE1FC:
            local_4c = f0;
            local_30 = f0;
            local_38 = f0;
            MEM32(distance) = 0;
            if (*(0x3B0666F) != 0) {
                x24 = 0x3b06000;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FDE234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x24 = 0x3b06000;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FDE234:
            MEM64(intersectPointWorld) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(intersectPointWorld + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(this + 0x60);
                x25 = &slot(typeof(UnityEngine.Vector3));
                goto L_1FDE268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(this + 0x60);
            x25 = &slot(typeof(UnityEngine.Vector3));
            L_1FDE268:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1FDE470;
            if (MEM64(this + 0x60) == 0) {
                x0 = t1;
                goto L_1FDE498;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this + 0x60) + 0x68);
                goto L_1FDE298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(MEM64(this + 0x60) + 0x68);
            L_1FDE298:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FDE470;
            if (MEM8(x24 + 0x66F) != 0) {
                f8 = MEM32(vectorToTarget);
                f9 = MEM64(vectorToTarget + 0x4);
                goto L_1FDE2D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x24 + 0x66F) = 1;
            f8 = MEM32(vectorToTarget);
            f9 = MEM64(vectorToTarget + 0x4);
            L_1FDE2D0:
            if ((((f9 - MEM64(MEM64(MEM64(x25) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x25) + 0xB8) + 0x4))) + (((f8 - MEM32(MEM64(MEM64(x25) + 0xB8))) * (f8 - MEM32(MEM64(MEM64(x25) + 0xB8)))) + ((f9 - MEM64(MEM64(MEM64(x25) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x25) + 0xB8) + 0x4))))) < 0) goto L_1FDE384;
            if (*(0x3B0670F) != 0) {
                f10 = MEM32(vectorToTarget + 0x8);
                f8 = MEM32(vectorToTarget);
                f9 = MEM32(vectorToTarget + 0x4);
                goto L_1FDE334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = MEM32(vectorToTarget + 0x8);
            f8 = MEM32(vectorToTarget);
            f9 = MEM32(vectorToTarget + 0x4);
            L_1FDE334:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1FDE34C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FDE34C:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_1FDE3B0;
            f10 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            goto L_1FDE3DC;
            L_1FDE384:
            if (MEM64(this + 0x70) == 0) {
                x0 = MEM64(this + 0x70);
                goto L_1FDE498;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this + 0x70));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FDE498;
            }
            UnityEngine.Transform.get_forward(t3);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            goto L_1FDE3DC;
            L_1FDE3B0:
            if (MEM8(x24 + 0x66F) != 0) goto L_1FDE3CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x24 + 0x66F) = 1;
            L_1FDE3CC:
            f10 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x25) + 0xB8));
            f9 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x4);
            L_1FDE3DC:
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FDE498;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            UnityEngine.Ray.ctor((sp + 0x18), 0, x2);
            if (x22 == 0) goto L_1FDE498;
            local_0 = 0;
            local_10 = 0;
            t6 = UnityEngine.Collider.Raycast(x22, sp, (sp + 0x30), 0);
            if ((t6 & 1) == 0) goto L_1FDE470;
            t7 = UnityEngine.RaycastHit.get_distance((sp + 0x30));
            MEM32(distance) = t7;
            UnityEngine.RaycastHit.get_point((sp + 0x30));
            MEM64(intersectPointWorld) = f0;
            MEM64(intersectPointWorld + 0x8) = f1;
            MEM32(intersectPointWorld + 0x8) = f2;
            x0 = 1;
            goto L_1FDE474;
            L_1FDE470:
            x0 = 0;
            L_1FDE474:
            return x0;
            L_1FDE498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDE49C Offset: 0x1FDE49C
        protected virtual void OnLaserHitTarget()
        {
            if ((*(0x3B0B319) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FDE4DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B319) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FDE4DC:
            Pixelfactor.IP.Engine.ActiveLaserTurret.UpdateShieldImpact(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FDE4F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FDE4F4:
            if (*(0x3B07B16) != 0) goto L_1FDE514;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FDE514:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDE528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDE528:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDE5AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDE5AC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_1FDE5AC;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x54) == 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FDE55C;
            }
            Pixelfactor.IP.Engine.ActiveLaserTurret.CreateImpactParticles(this);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FDE55C:
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 2);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                goto L_1FDE57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x60);
            L_1FDE57C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDE5A0;
            Pixelfactor.IP.Engine.ActiveLaserTurret.ApplyDamage(this); // tail call
            return;
            L_1FDE5A0:
            return;
            L_1FDE5AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDE8E4 Offset: 0x1FDE8E4
        protected virtual void OnLaserStateChanged(ActiveLaserState oldState)
        {
            if ((*(0x3B0B31A) & 1) != 0) {
                x1 = oldState;
                x20 = this;
                goto L_1FDE914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B31A) = 1;
            L_1FDE914:
            if (this.laserState != 0) goto L_1FDE9E0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0xB8);
                x21 = this.lastFireLineRenderer;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FDE93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0xB8);
            x21 = this.lastFireLineRenderer;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FDE93C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FDE9E0;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_1FDE9F0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x28) + 0x570);
                goto L_1FDE96C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0x28) + 0x570);
            L_1FDE96C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FDE9C4;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FDE9F0;
            }
            UnityEngine.Renderer.set_enabled(MEM64(x19), 0);
            if (MEM64(this + 0x28) == 0) goto L_1FDE9F0;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FDE9F0;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(x19));
            if (MEM64(MEM64(this + 0x28) + 0x570) == 0) {
                x0 = t3;
                goto L_1FDE9F0;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(MEM64(this + 0x28) + 0x570), t3);
            L_1FDE9C4:
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
            L_1FDE9E0:
            return;
            L_1FDE9F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDD80C Offset: 0x1FDD80C
        private bool IsLastFireTargetValid()
        {
            if ((*(0x3B0B31B) & 1) != 0) {
                x19 = this;
                goto L_1FDD83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B31B) = 1;
            L_1FDD83C:
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_Faction(this);
            if (MEM64(this + 0x60) == 0) {
                x0 = t1;
                goto L_1FDD920;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsTargettable(MEM64(this + 0x60), t1);
            if ((t2 & 1) == 0) goto L_1FDD90C;
            if (MEM64(this + 0x60) == 0) {
                x0 = t2;
                goto L_1FDD920;
            }
            if (MEM64(this + 0x78) == 0) {
                x0 = t2;
                goto L_1FDD920;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x60) + 0x20);
                x21 = MEM64(MEM64(this + 0x78) + 0x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FDD890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x60) + 0x20);
            x21 = MEM64(MEM64(this + 0x78) + 0x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FDD890:
            t3 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t3 & 1) == 0) goto L_1FDD90C;
            if (MEM64(this + 0x60) == 0) {
                x0 = t3;
                goto L_1FDD920;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x60) + 0x70);
                goto L_1FDD8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(this + 0x60) + 0x70);
            L_1FDD8C0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FDD90C;
            if (MEM64(this + 0x60) == 0) {
                x0 = t4;
                goto L_1FDD920;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this + 0x60) + 0x68);
                goto L_1FDD8F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(this + 0x60) + 0x68);
            L_1FDD8F0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1FDD90C:
            return 0;
            L_1FDD920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDDAB4 Offset: 0x1FDDAB4
        private void UpdateLineRenderer(bool lastFireTargetValid, ref Vector3 vectorToTarget)
        {
            if ((*(0x3B0B31C) & 1) != 0) {
                x19 = this;
                x2 = vectorToTarget;
                x20 = vectorToTarget;
                x21 = lastFireTargetValid;
                goto L_1FDDB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT("_MainTex_ST" /* string literal */);
            *(0x3B0B31C) = 1;
            L_1FDDB04:
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDDE00;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (this.lastFireLineRenderer == 0) {
                x0 = t2;
                goto L_1FDDE00;
            }
            UnityEngine.LineRenderer.SetPosition(this.lastFireLineRenderer, 0, 0);
            if (((lastFireTargetValid & this.hasHitTarget) & 1) == 0) {
                x22 = &slot(typeof(System.Math));
                goto L_1FDDBF8;
            }
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDDE00;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FDDE00;
            }
            UnityEngine.Transform.TransformPoint(t3, 0);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FDDE00;
            }
            UnityEngine.Transform.get_position(t4);
            MEM64(vectorToTarget) = (f0 - f0);
            MEM64(vectorToTarget + 0x8) = (f1 - f1);
            MEM32(vectorToTarget + 0x8) = (f2 - f2);
            if (*(0x3B067B8) != 0) {
                f11 = (f1 - f1);
                f8 = (f0 - f0);
                f9 = (f2 - f2);
                x22 = &slot(typeof(System.Math));
                goto L_1FDDBCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f11 = MEM32(vectorToTarget + 0x4);
            f8 = MEM32(vectorToTarget);
            f9 = MEM32(vectorToTarget + 0x8);
            x22 = &slot(typeof(System.Math));
            L_1FDDBCC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FDDBDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FDDBDC:
            this.laserLength = sqrt((((f8 * f8) + (f11 * f11)) + (f9 * f9)));
            L_1FDDBF8:
            Pixelfactor.IP.Engine.ActiveLaserTurret.ClampLaserLength(this);
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FDDE00;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f11 = MEM32(vectorToTarget);
                f12 = MEM32(vectorToTarget + 0x4);
                f13 = MEM32(vectorToTarget + 0x8);
                f8 = f0;
                f9 = f1;
                x21 = this.lastFireLineRenderer;
                goto L_1FDDC50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f11 = MEM32(vectorToTarget);
            f12 = MEM32(vectorToTarget + 0x4);
            f13 = MEM32(vectorToTarget + 0x8);
            f8 = f0;
            f9 = f1;
            x21 = this.lastFireLineRenderer;
            L_1FDDC50:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FDDC60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FDDC60:
            if (sqrt(((f13 * f13) + ((f11 * f11) + (f12 * f12)))) <= *(0x2ADDC54)) goto L_1FDDC9C;
            if (x21 != 0) {
                f0 = (f11 / sqrt(((f13 * f13) + ((f11 * f11) + (f12 * f12)))));
                f1 = (f12 / sqrt(((f13 * f13) + ((f11 * f11) + (f12 * f12)))));
                f2 = (f13 / sqrt(((f13 * f13) + ((f11 * f11) + (f12 * f12)))));
                goto L_1FDDCD8;
            }
            goto L_1FDDE00;
            L_1FDDC9C:
            if (*(0x3B0666F) != 0) goto L_1FDDCBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FDDCBC:
            if (x21 == 0) goto L_1FDDE00;
            f0 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f1 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1FDDCD8:
            UnityEngine.LineRenderer.SetPosition(x21, 1, 0);
            if (this.lastFireLineRenderer == 0) {
                x0 = this.lastFireLineRenderer;
                goto L_1FDDE00;
            }
            UnityEngine.Renderer.GetPropertyBlock(this.lastFireLineRenderer, this.lineRenderedMaterialPropertyBlock);
            if (this.laserTurretClass == 0) goto L_1FDDE00;
            t6 = UnityEngine.Time.get_time();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = MEM32(this.laserTurretClass + 0x134);
                f11 = MEM32(this + 0x68);
                f8 = t6;
                f9 = this.laserLength;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FDDD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = MEM32(this.laserTurretClass + 0x134);
            f11 = MEM32(this + 0x68);
            f8 = t6;
            f9 = this.laserLength;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FDDD50:
            if (*(0x3B07B16) != 0) goto L_1FDDD70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FDDD70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDDD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDDD84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDDE00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDDE00;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1FDDE00;
            if (this.lineRenderedMaterialPropertyBlock == 0) {
                x0 = this.lineRenderedMaterialPropertyBlock;
                goto L_1FDDE00;
            }
            UnityEngine.MaterialPropertyBlock.SetVector(this.lineRenderedMaterialPropertyBlock, "_MainTex_ST" /* string literal */, 0);
            if (this.lastFireLineRenderer == 0) {
                x0 = this.lastFireLineRenderer;
                goto L_1FDDE00;
            }
            UnityEngine.Renderer.SetPropertyBlock(this.lastFireLineRenderer, this.lineRenderedMaterialPropertyBlock); // tail call
            return;
            L_1FDDE00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDD9F0 Offset: 0x1FDD9F0
        private void IncreaseLaserLength()
        {
            if (this.laserTurretClass == 0) {
                x0 = this;
                goto L_1FDDA30;
            }
            t1 = UnityEngine.Time.get_deltaTime();
            this.laserLength = (this.laserLength + (MEM32(this.laserTurretClass + 0x130) * t1));
            Pixelfactor.IP.Engine.ActiveLaserTurret.ClampLaserLength(this); // tail call
            return;
            L_1FDDA30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDEA90 Offset: 0x1FDEA90
        private void ClampLaserLength()
        {
            if ((*(0x3B0B31D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FDEAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B31D) = 1;
            L_1FDEAC0:
            if (this.laserTurretClass == 0) goto L_1FDEB5C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(this.laserTurretClass + 0xE0);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FDEAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(this.laserTurretClass + 0xE0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FDEAE4:
            if (*(0x3B07B16) != 0) goto L_1FDEB04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FDEB04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDEB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDEB18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDEB5C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDEB5C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1FDEB5C;
            if (this.laserLength <= (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xB4))) goto L_1FDEB4C;
            this.laserLength = (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xB4));
            L_1FDEB4C:
            return;
            L_1FDEB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDD924 Offset: 0x1FDD924
        private void UpdateLastTargetPosition()
        {
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDD97C;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDD97C;
            }
            t2 = UnityEngine.Transform.TransformPoint(t1, 0);
            if (MEM64(MEM64(this + 0x60) + 0x20) == 0) {
                x0 = t2;
                goto L_1FDD97C;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(MEM64(MEM64(this + 0x60) + 0x20), 0);
            this.lastTargetSectorPosition = f0;
            MEM64(this + 0xE8) = f1;
            MEM32(this + 0xE8) = f2;
            return;
            L_1FDD97C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDDA34 Offset: 0x1FDDA34
        private void UpdateShieldImpact()
        {
            if ((*(0x3B0B31E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FDDA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B31E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FDDA68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.lastShieldHitInfo;
                goto L_1FDDA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.lastShieldHitInfo;
            L_1FDDA7C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDDAA4;
            t2 = UnityEngine.Time.get_time();
            if (this.lastShieldHitInfo == 0) goto L_1FDDAB0;
            MEM32(this.lastShieldHitInfo + 0x34) = t2;
            L_1FDDAA4:
            return;
            L_1FDDAB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDE5B0 Offset: 0x1FDE5B0
        private void CreateImpactParticles()
        {
            if ((*(0x3B0B31F) & 1) != 0) {
                x19 = this;
                goto L_1FDE608;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineASX.GetPooledObject<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B31F) = 1;
            L_1FDE608:
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDE81C;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDE81C;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FDE648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FDE648:
            if (*(0x3B07B16) != 0) goto L_1FDE668;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FDE668:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDE67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDE67C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDE81C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1FDE81C;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FDE81C;
            }
            UnityEngine.Transform.get_position(t2);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1FDE6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1FDE6D0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                x0 = typeof(System.Math);
                goto L_1FDE6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1FDE6F4:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_1FDE820;
            if (this.laserTurretClass == 0) goto L_1FDE81C;
            x22 = 0;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(Pixelfactor.IP.Engine.EngineASX.GetPooledObject<ParticleSystem>()));
            x8 = this.laserTurretClass;
            L_1FDE738:
            if (MEM64(x8 + 0x118) == 0) goto L_1FDE81C;
            if (x22 >= MEM32(MEM64(x8 + 0x118) + 0x18)) goto L_1FDE820;
            if (x22 >= MEM32(MEM64(x8 + 0x118) + 0x18)) goto L_1FDE840;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64((MEM64(x8 + 0x118) + x22) + 0x20);
                goto L_1FDE76C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64((MEM64(x8 + 0x118) + x22) + 0x20);
            L_1FDE76C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FDE810;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1FDE81C;
            }
            t4 = UnityEngine.Component.get_gameObject(x20);
            if (MEM64(this + 0x28) == 0) {
                x0 = t4;
                goto L_1FDE81C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetPooledObject<object>(MEM64(this + 0x28), t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FDE81C;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            if (MEM64(this + 0x60) == 0) {
                x0 = t6;
                goto L_1FDE81C;
            }
            t7 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t6 == 0) {
                x0 = t7;
                goto L_1FDE81C;
            }
            UnityEngine.Transform.SetParent(t6, t7);
            t8 = UnityEngine.Component.get_transform(t5);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FDE81C;
            }
            UnityEngine.Transform.set_localPosition(t8, 0);
            UnityEngine.ParticleSystem.Play(t5);
            L_1FDE810:
            if (this.laserTurretClass != 0) {
                x22 = (x22 + 1);
                x8 = this.laserTurretClass;
                goto L_1FDE738;
            }
            L_1FDE81C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDE820:
            return;
            L_1FDE840:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FDD9BC Offset: 0x1FDD9BC
        private int GetTargetShieldIndex()
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDD9EC;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (MEM64(this + 0x60) == 0) {
                x0 = t2;
                goto L_1FDD9EC;
            }
            return Pixelfactor.IP.Engine.Unit.GetShieldIndex(MEM64(this + 0x60), 0); // tail call
            L_1FDD9EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDCDD4 Offset: 0x1FDCDD4
        private void SetLineColors(float alpha)
        {
            if (this.lastFireLineRenderer == 0) {
                x0 = this.lastFireLineRenderer;
                x1 = alpha;
                goto L_1FDCE30;
            }
            UnityEngine.LineRenderer.set_startColor(this.lastFireLineRenderer, 0);
            if (this.lastFireLineRenderer == 0) {
                x0 = this.lastFireLineRenderer;
                goto L_1FDCE30;
            }
            UnityEngine.LineRenderer.set_endColor(this.lastFireLineRenderer, 0); // tail call
            return;
            L_1FDCE30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDE844 Offset: 0x1FDE844
        private void ApplyDamage()
        {
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_1FDE8E0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x28));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDE8E0;
            }
            if (MEM8(t1 + 0x4BA) == 0) {
                x0 = t1;
                x19 = this;
                goto L_1FDE880;
            }
            t2 = Pixelfactor.IP.Engine.ActiveLaserTurret.ReduceLaserDamageWithRange(this, x1);
            f8 = t2;
            goto L_1FDE884;
            L_1FDE880:
            f8 = ?;
            L_1FDE884:
            if (MEM64(this + 0x70) == 0) goto L_1FDE8E0;
            if (this.laserTurretClass == 0) {
                x0 = this.laserTurretClass;
                goto L_1FDE8E0;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.TurretClass.GetRandomDamageFromEnergy(this.laserTurretClass, 0);
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDE8E0;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t4 == 0) {
                x0 = t4;
                goto L_1FDE8E0;
            }
            UnityEngine.Transform.TransformPoint(t4, 0);
            Pixelfactor.IP.Engine.ActiveLaserTurret.applyDamage(this, x1, x2); // tail call
            return;
            L_1FDE8E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDEB60 Offset: 0x1FDEB60
        private float ReduceLaserDamageWithRange(float damageDistMultiplier)
        {
            if (this.laserTurretClass == 0) {
                x0 = this;
                x1 = damageDistMultiplier;
                goto L_1FDEBC0;
            }
            if (this.laserLength >= 0) goto L_1FDEBB8;
            t1 = UnityEngine.Random.Range(0, damageDistMultiplier);
            if (this.laserTurretClass == 0) goto L_1FDEBC0;
            L_1FDEBB8:
            return x0;
            L_1FDEBC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDEBC4 Offset: 0x1FDEBC4
        private void applyDamage(ref Vector3 sourePosition, float damage)
        {
            if ((*(0x3B0B320) & 1) != 0) {
                f8 = f0;
                x1 = sourePosition;
                x19 = this;
                x2 = damage;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FDEC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot applyDamage. Target is null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot applyDamage. Target does not have Destructable" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Applying damage {0} to {1}" /* string literal */);
            *(0x3B0B320) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FDEC70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FDEC80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FDEC80:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
                goto L_1FDECF8;
            }
            local_8 = f8;
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("Applying damage {0} to {1}" /* string literal */, x0, MEM64(this + 0x60));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
                goto L_1FDECE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
            L_1FDECE4:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3);
            L_1FDECF8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FDED0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FDED0C:
            if (this.laserTurretClass == 0) goto L_1FDEF84;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FDEF84;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x10) = f8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = MEM32(this.laserTurretClass + 0xF8);
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x14) = (MEM32(this.laserTurretClass + 0x140) * f8);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FDED50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FDED50:
            if (*(0x3B07B16) != 0) goto L_1FDED70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FDED70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDED84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDED84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDEF84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDEF84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1FDEF84;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x18) == 0) goto L_1FDEF64;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FDEDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x60);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FDEDC4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FDEEE8;
            }
            if (MEM64(this + 0x60) == 0) {
                x0 = t3;
                goto L_1FDEF84;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x60) + 0x90);
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FDEDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this + 0x60) + 0x90);
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1FDEDFC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FDEF30;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDEF84;
            }
            if (MEM64(MEM64(this + 0x60) + 0x90) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDEF84;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t5 == 0) {
                x0 = t5;
                goto L_1FDEF84;
            }
            UnityEngine.Transform.TransformPoint(t5, 0);
            t6 = Pixelfactor.IP.Engine.ActiveTurret.get_Faction(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = MEM64(MEM64(this + 0x60) + 0xA8);
                x21 = MEM64(MEM64(this + 0x60) + 0x90);
                x22 = MEM64(this + 0x78);
                x23 = t6;
                x25 = MEM8(MEM64(MEM64(this + 0x60) + 0x90) + 0x2D);
                x8 = MEM64(x24);
                goto L_1FDEE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = MEM64(MEM64(this + 0x60) + 0xA8);
            x21 = MEM64(MEM64(this + 0x60) + 0x90);
            x22 = MEM64(this + 0x78);
            x23 = t6;
            x25 = MEM8(MEM64(MEM64(this + 0x60) + 0x90) + 0x2D);
            x8 = MEM64(x24);
            L_1FDEE78:
            Pixelfactor.IP.Engine.DestructableUnit.ApplyDamage(x21, x23, x22, 0, MEM64(MEM64(x8 + 0xB8)), 0);
            if (x25 != 0) goto L_1FDEED4;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FDEF84;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(MEM64(this + 0x60));
            if ((t7 & 1) == 0) goto L_1FDEED4;
            Pixelfactor.IP.Engine.ActiveLaserTurret.OnDestroyedTarget(this, MEM64(this + 0x60), x20);
            L_1FDEED4:
            this.lastShieldHitInfo = x21;
            IL2CPP_WRITE_BARRIER((this + 0xD8), x21);
            goto L_1FDEF64;
            L_1FDEEE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FDEEF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FDEEF8:
            t8 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t8 & 1) == 0) goto L_1FDEF64;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Cannot applyDamage. Target is null" /* string literal */);
                goto L_1FDEF1C;
            }
            x0 = MEM64(x22);
            x20 = &slot("Cannot applyDamage. Target is null" /* string literal */);
            L_1FDEF18:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FDEF1C:
            UnityEngine.Debug.LogError(MEM64(x20), x19);
            goto L_1FDEF64;
            L_1FDEF30:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FDEF40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FDEF40:
            t9 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t9 & 1) == 0) goto L_1FDEF64;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Cannot applyDamage. Target does not have Destructable" /* string literal */);
                goto L_1FDEF1C;
            }
            x0 = MEM64(x22);
            x20 = &slot("Cannot applyDamage. Target does not have Destructable" /* string literal */);
            goto L_1FDEF18;
            L_1FDEF64:
            return;
            L_1FDEF84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDEF88 Offset: 0x1FDEF88
        private void OnDestroyedTarget(Unit target, Faction targetFaction)
        {
            if ((*(0x3B0B321) & 1) != 0) {
                x1 = target;
                x19 = targetFaction;
                x2 = targetFaction;
                x20 = target;
                x21 = this;
                goto L_1FDEFDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B321) = 1;
            L_1FDEFDC:
            if (MEM64(this + 0x70) == 0) {
                x0 = MEM64(this + 0x70);
                goto L_1FDF248;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsMiningLaser(MEM64(this + 0x70));
            if ((t1 & 1) == 0) goto L_1FDF234;
            t2 = Pixelfactor.IP.Engine.ActiveTurret.get_Faction(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = t2;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FDF018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = t2;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FDF018:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1FDF038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1FDF038:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FDF04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FDF04C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDF248;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t3;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1FDF080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t3;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1FDF080:
            t4 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t4 & 1) == 0) goto L_1FDF234;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1FDF0AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FDF0AC:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(target);
            if ((t5 & 1) == 0) goto L_1FDF234;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FDF0CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FDF0CC:
            t6 = UnityEngine.Object.op_Inequality(targetFaction, 0);
            if ((t6 & 1) == 0) goto L_1FDF234;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FDF0F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FDF0F0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FDF10C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FDF10C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FDF120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FDF120:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDF248;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t7;
                goto L_1FDF14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t7;
            L_1FDF14C:
            t8 = UnityEngine.Object.op_Inequality(targetFaction, x20);
            if ((t8 & 1) == 0) goto L_1FDF234;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FDF170;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FDF170:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FDF18C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FDF18C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FDF1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FDF1A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDF248;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (targetFaction == 0) {
                x0 = t9;
                goto L_1FDF248;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(targetFaction, t9);
            if ((t10 & 1) == 0) goto L_1FDF234;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FDF1DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FDF1DC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FDF1F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FDF1F8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FDF20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FDF20C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FDF248;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FDF248;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x18) == 0) goto L_1FDF248;
            MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x18) + 0x28) = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x18) + 0x28) + 1);
            L_1FDF234:
            return;
            L_1FDF248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDF24C Offset: 0x1FDF24C
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1FDF278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FDF278:
            this.lastFireSubTargetPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xC8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.lastLaserHitRelativePosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xD4) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.lastTargetSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xE8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
        }

        // RVA: 0x1FDF328 Offset: 0x1FDF328
        private static void .cctor()
        {
            if ((*(0x3B0B322) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
                goto L_1FDF364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            *(0x3B0B322) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
            L_1FDF364:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FDF3A8;
            Pixelfactor.IP.Engine.DamageType.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret) + 0xB8), x0); // tail call
            return;
            L_1FDF3A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
