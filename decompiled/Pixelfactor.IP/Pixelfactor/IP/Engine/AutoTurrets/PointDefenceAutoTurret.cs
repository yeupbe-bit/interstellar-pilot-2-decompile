// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AutoTurrets
// TypeDefIndex: 2289
// ============================================================================
namespace Pixelfactor.IP.Engine.AutoTurrets
{
    public class PointDefenceAutoTurret : IAutoTurret
    {
        // ---- Fields ----
        private TurretComponent turretComponent; // 0x10
        private PointDefenceTargetter targetter; // 0x18
        private Unit currentTarget; // 0x20
        protected float nextCombatTargetSearch; // 0x28
        private float rangeCheckFreq; // 0x2C
        private float nextRangeCheck; // 0x30

        // ---- Methods ----

        // RVA: 0x214B724 Offset: 0x214B724
        public void .ctor(TurretComponent turretComponent)
        {
            if ((*(0x3B0BF40) & 1) != 0) {
                x19 = this;
                x20 = turretComponent;
                goto L_214B754;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter));
            *(0x3B0BF40) = 1;
            L_214B754:
            this.rangeCheckFreq = 0x3f19;
            System.Object.ctor(this);
            this.turretComponent = turretComponent;
            IL2CPP_WRITE_BARRIER((this + 0x10), turretComponent);
            if (MEM64((this + 0x10)) == 0) goto L_214B7D0;
            if (MEM64(MEM64((this + 0x10)) + 0x40) == 0) {
                x0 = MEM64(MEM64((this + 0x10)) + 0x40);
                goto L_214B7D0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitPointDefenceAutoTurretModuleIfNull(MEM64(MEM64((this + 0x10)) + 0x40));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter));
            if (x0 == 0) goto L_214B7D0;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.ctor(x0, this);
            this.targetter = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_214B7D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B87C Offset: 0x214B87C
        public TurretComponent get_TurretComponent()
        {
            return this.turretComponent;
        }

        // RVA: 0x214B884 Offset: 0x214B884
        public UnitComponentHolder get_ComponentHolder()
        {
            if (this.turretComponent == 0) {
                x0 = this;
                goto L_214B89C;
            }
            return MEM64(this.turretComponent + 0x40);
            L_214B89C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B8A0 Offset: 0x214B8A0
        public Unit get_Unit()
        {
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214B8B8;
            }
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent); // tail call
            L_214B8B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B8BC Offset: 0x214B8BC
        public Unit get_CurrentTarget()
        {
            return this.currentTarget;
        }

        // RVA: 0x214B8C4 Offset: 0x214B8C4
        public void set_CurrentTarget(Unit value)
        {
            this.currentTarget = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x214B8CC Offset: 0x214B8CC
        public void Update(float elapsedTime)
        {
            if ((*(0x3B0BF41) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_214B928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BF41) = 1;
            f8 = f0;
            L_214B928:
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214BB40;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t1 == 0) {
                x0 = t1;
                goto L_214BB40;
            }
            if (MEM8(t1 + 0x18) == 0) goto L_214BAE8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = t1;
                x22 = this.currentTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_214B968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x20);
            x21 = t1;
            x22 = this.currentTarget;
            x23 = &slot(typeof(UnityEngine.Object));
            L_214B968:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_214BAFC;
            t3 = UnityEngine.Time.get_time();
            if (t3 <= this.nextRangeCheck) goto L_214BAE8;
            t4 = UnityEngine.Time.get_time();
            this.nextRangeCheck = (t4 + this.rangeCheckFreq);
            t5 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t6 = Pixelfactor.IP.Engine.AutoTurrets.PointDefenceAutoTurret.IsTargetValidAndInRange(this, this.currentTarget, x2);
            if ((t6 & 1) == 0) goto L_214BB20;
            if (this.turretComponent == 0) {
                x0 = t6;
                goto L_214BB40;
            }
            if (MEM64(this.turretComponent + 0x40) == 0) {
                x0 = t6;
                goto L_214BB40;
            }
            if (MEM64(MEM64(this.turretComponent + 0x40) + 0x1A8) == 0) {
                x0 = t6;
                goto L_214BB40;
            }
            t7 = UnityEngine.Time.get_time();
            if (MEM8(MEM64(MEM64(this.turretComponent + 0x40) + 0x1A8) + 0x10) == 0) goto L_214B9FC;
            if (MEM32(MEM64(MEM64(this.turretComponent + 0x40) + 0x1A8) + 0x14) > t7) goto L_214BAE8;
            L_214B9FC:
            if (this.turretComponent == 0) {
                x21 = this.turretComponent;
                goto L_214BA90;
            }
            if (MEM8(MEM64(this.turretComponent) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) goto L_214BA8C;
            if (MEM64((MEM64(MEM64(this.turretComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent)) goto L_214BA8C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.turretComponent;
                x22 = MEM64(this.turretComponent + 0x80);
                goto L_214BA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.turretComponent;
            x22 = MEM64(this.turretComponent + 0x80);
            L_214BA4C:
            t8 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t8 & 1) != 0) goto L_214BA78;
            t9 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2A8))(x21, MEM64(MEM64(x21) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_214BA8C;
            }
            L_214BA78:
            t10 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectRandomConventionalProjectileClass(x21, 0, 0);
            x0 = t10;
            L_214BA8C:
            x21 = this.turretComponent;
            L_214BA90:
            if (x21 == 0) goto L_214BB40;
            t11 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2F8))(x21, MEM64(x20), 0, MEM64(MEM64(x21) + 0x300), x4, x5, x6, x7);
            if ((t11 & 1) == 0) goto L_214BAE8;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214BB40;
            }
            t12 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(this.turretComponent, this.currentTarget);
            if (this.turretComponent == 0) {
                x0 = t12;
                goto L_214BB40;
            }
            if (MEM64(this.turretComponent + 0x78) == 0) {
                x0 = t12;
                goto L_214BB40;
            }
            this.nextRangeCheck = (this.nextRangeCheck + MEM32(MEM64(this.turretComponent + 0x78) + 0xF4));
            L_214BAE8:
            return;
            L_214BAFC:
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
            L_214BB20:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0); // tail call
            return;
            L_214BB40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214BBD0 Offset: 0x214BBD0
        protected virtual void UpdateTargetting(float elapsedTime)
        {
            if (this.turretComponent == 0) {
                x0 = this;
                x1 = elapsedTime;
                goto L_214BC88;
            }
            if (MEM64(this.turretComponent + 0x40) == 0) goto L_214BC88;
            if (MEM64(MEM64(this.turretComponent + 0x40) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(this.turretComponent + 0x40) + 0x1A8);
                goto L_214BC88;
            }
            t1 = Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTurretModule.get_HasHostileTargets(MEM64(MEM64(this.turretComponent + 0x40) + 0x1A8));
            if ((t1 & 1) == 0) goto L_214BC7C;
            if (this.targetter == 0) {
                x0 = this.targetter;
                goto L_214BC88;
            }
            if (MEM8(this.targetter + 0x18) == 0) {
                x19 = this;
                goto L_214BC34;
            }
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.ProcessSearch(this.targetter, x1);
            if (this.targetter == 0) goto L_214BC88;
            if (MEM8(this.targetter + 0x18) != 0) goto L_214BC7C;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceAutoTurret.OnTargetterFinishedSearching(this);
            goto L_214BC54;
            L_214BC34:
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextCombatTargetSearch) goto L_214BC7C;
            if (this.targetter == 0) {
                x0 = this.targetter;
                goto L_214BC88;
            }
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.StartNewSearch(this.targetter);
            L_214BC54:
            t3 = UnityEngine.Time.get_time();
            t4 = UnityEngine.Random.Range(0, x1);
            this.nextCombatTargetSearch = (t3 + t4);
            L_214BC7C:
            return;
            L_214BC88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214BF0C Offset: 0x214BF0C
        private void SetNextSearchTime()
        {
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Random.Range(0, x1);
            this.nextCombatTargetSearch = (t1 + t2);
            return;
        }

        // RVA: 0x214BEEC Offset: 0x214BEEC
        private void OnTargetterFinishedSearching()
        {
            if (this.targetter == 0) {
                x0 = this;
                goto L_214BF08;
            }
            this.currentTarget = MEM64(this.targetter + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(this.targetter + 0x20)); // tail call
            return;
            L_214BF08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214C1DC Offset: 0x214C1DC
        public bool IsTargetValid(Unit target, Vector3 ourSectorPosition)
        {
            if ((*(0x3B0BF42) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = target;
                x19 = target;
                x2 = ourSectorPosition;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_214C230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF42) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_214C230:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_214C240;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_214C240:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_214C474;
            if (target == 0) {
                x0 = t1;
                goto L_214C494;
            }
            if (MEM8(target + 0x30) == 0) goto L_214C474;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214C494;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t2 == 0) {
                x0 = t2;
                goto L_214C494;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(target + 0x20);
                x22 = MEM64(t2 + 0x20);
                goto L_214C290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(target + 0x20);
            x22 = MEM64(t2 + 0x20);
            L_214C290:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_214C474;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214C494;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t4 == 0) {
                x0 = t4;
                goto L_214C494;
            }
            t5 = Pixelfactor.IP.Engine.Unit.IsTargettable(target, MEM64(t4 + 0xA8));
            if ((t5 & 1) == 0) goto L_214C474;
            t6 = INDIRECT_CALL(MEM64(MEM64(target) + 0x1B8))(target, MEM64(MEM64(target) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B0670F) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_214C308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_214C308:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f9 - f12);
                f11 = (f10 - f11);
                f8 = (f8 - f13);
                x21 = &slot(typeof(System.Math));
                goto L_214C32C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f9 - f12);
            f11 = (f10 - f11);
            f8 = (f8 - f13);
            x21 = &slot(typeof(System.Math));
            L_214C32C:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f10 * f10)))) <= *(0x2ADDC54)) goto L_214C364;
            f10 = (f10 / sqrt(((f8 * f8) + ((f11 * f11) + (f10 * f10)))));
            f8 = (f8 / sqrt(((f8 * f8) + ((f11 * f11) + (f10 * f10)))));
            f9 = (f11 / sqrt(((f8 * f8) + ((f11 * f11) + (f10 * f10)))));
            goto L_214C39C;
            L_214C364:
            if (*(0x3B0666F) != 0) goto L_214C384;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_214C384:
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            L_214C39C:
            t7 = UnityEngine.Component.get_transform(target);
            if (t7 == 0) {
                x0 = t7;
                goto L_214C494;
            }
            UnityEngine.Transform.get_position(t7);
            if (abs(f1) > ?) goto L_214C474;
            if (*(0x3B067B8) != 0) goto L_214C3E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            L_214C3E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_214C3F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_214C3F4:
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214C494;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t8 == 0) {
                x0 = t8;
                goto L_214C494;
            }
            if (sqrt((((f9 * f9) + (f10 * f10)) + (f8 * f8))) <= (MEM32(t8 + 0x60) + MEM32(t8 + 0x60))) goto L_214C46C;
            t9 = UnityEngine.Component.get_transform(target);
            if (t9 == 0) {
                x0 = t9;
                goto L_214C494;
            }
            UnityEngine.Transform.get_forward(t9);
            if (((f8 * f2) + ((f9 * f0) + (f10 * f1))) < 0) goto L_214C474;
            L_214C46C:
            x0 = 1;
            goto L_214C478;
            L_214C474:
            x0 = 0;
            L_214C478:
            return x0;
            L_214C494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214BB44 Offset: 0x214BB44
        public bool IsTargetValidAndInRange(Unit target, Vector3 ourSectorPosition)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.Engine.AutoTurrets.PointDefenceAutoTurret.IsTargetValid(this, target, ourSectorPosition);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_214BBBC;
            }
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214BBCC;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsTargetInFiringRange(this.turretComponent, target, (sp + 12));
            if ((t2 & 1) == 0) goto L_214BBB8;
            if (target == 0) {
                x0 = t2;
                goto L_214BBCC;
            }
            t3 = UnityEngine.Component.get_transform(target);
            if (t3 == 0) {
                x0 = t3;
                goto L_214BBCC;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.turretComponent == 0) {
                x0 = t4;
                goto L_214BBCC;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsPositionInFiringArc(this.turretComponent, 0);
            x0 = t5;
            goto L_214BBBC;
            L_214BBB8:
            x0 = 0;
            L_214BBBC:
            return (x0 & 1);
            L_214BBCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
