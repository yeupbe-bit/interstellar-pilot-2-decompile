// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AutoTurrets
// TypeDefIndex: 2285
// ============================================================================
namespace Pixelfactor.IP.Engine.AutoTurrets
{
    public class AutoTurret : IAutoTurret
    {
        // ---- Fields ----
        private TurretComponent turretComponent; // 0x10
        private AutoTurretTargetter targetter; // 0x18
        private Unit currentTarget; // 0x20
        protected float nextCombatTargetSearch; // 0x28
        private float rangeCheckFreq; // 0x2C
        private float nextRangeCheck; // 0x30

        // ---- Methods ----

        // RVA: 0x214A39C Offset: 0x214A39C
        public void .ctor(TurretComponent turretComponent)
        {
            if ((*(0x3B0BF34) & 1) != 0) {
                x19 = this;
                x20 = turretComponent;
                goto L_214A3CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter));
            *(0x3B0BF34) = 1;
            L_214A3CC:
            this.rangeCheckFreq = 0x3f800000;
            System.Object.ctor(this);
            this.turretComponent = turretComponent;
            IL2CPP_WRITE_BARRIER((this + 0x10), turretComponent);
            if (MEM64((this + 0x10)) == 0) goto L_214A444;
            if (MEM64(MEM64((this + 0x10)) + 0x40) == 0) {
                x0 = MEM64(MEM64((this + 0x10)) + 0x40);
                goto L_214A444;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(MEM64(MEM64((this + 0x10)) + 0x40));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter));
            if (x0 == 0) goto L_214A444;
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.ctor(x0, this);
            this.targetter = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_214A444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A4F0 Offset: 0x214A4F0
        public TurretComponent get_TurretComponent()
        {
            return this.turretComponent;
        }

        // RVA: 0x214A4F8 Offset: 0x214A4F8
        public UnitComponentHolder get_ComponentHolder()
        {
            if (this.turretComponent == 0) {
                x0 = this;
                goto L_214A510;
            }
            return MEM64(this.turretComponent + 0x40);
            L_214A510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A514 Offset: 0x214A514
        public Unit get_Unit()
        {
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214A52C;
            }
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent); // tail call
            L_214A52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A530 Offset: 0x214A530
        public Unit get_CurrentTarget()
        {
            return this.currentTarget;
        }

        // RVA: 0x214A538 Offset: 0x214A538
        public void set_CurrentTarget(Unit value)
        {
            this.currentTarget = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x214A540 Offset: 0x214A540
        public void Update(float elapsedTime)
        {
            if ((*(0x3B0BF35) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_214A5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BF35) = 1;
            f8 = f0;
            L_214A5AC:
            local_c = 0;
            local_0 = 0;
            if (this.turretComponent == 0) goto L_214A7E8;
            if (MEM64(this.turretComponent + 0x40) == 0) goto L_214A7E8;
            if (MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0) == 0) goto L_214A7E8;
            if (MEM32(MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0) + 0x10) == 0) goto L_214A7BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.currentTarget;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_214A5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x20);
            x21 = this.currentTarget;
            x22 = &slot(typeof(UnityEngine.Object));
            L_214A5F4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_214A7A8;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextRangeCheck) goto L_214A7BC;
            t3 = UnityEngine.Time.get_time();
            this.nextRangeCheck = (t3 + this.rangeCheckFreq);
            t4 = Pixelfactor.IP.Engine.AutoTurrets.AutoTurret.IsTargetValidAndInRange(this, this.currentTarget, (sp + 12));
            if ((t4 & 1) == 0) goto L_214A7D4;
            if (this.turretComponent == 0) {
                x0 = t4;
                goto L_214A7E8;
            }
            if (MEM64(this.turretComponent + 0x40) == 0) {
                x0 = t4;
                goto L_214A7E8;
            }
            t5 = UnityEngine.Time.get_time();
            if (MEM8(MEM64(this.turretComponent + 0x40) + 0x44) == 0) goto L_214A670;
            if (MEM32(MEM64(this.turretComponent + 0x40) + 0x48) > t5) goto L_214A7BC;
            L_214A670:
            if (this.turretComponent == 0) {
                x21 = this.turretComponent;
                goto L_214A74C;
            }
            if (MEM8(MEM64(this.turretComponent) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) goto L_214A748;
            if (MEM64((MEM64(MEM64(this.turretComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent)) goto L_214A748;
            t6 = INDIRECT_CALL(MEM64(MEM64(this.turretComponent) + 0x288))(this.turretComponent, MEM64(MEM64(this.turretComponent) + 0x290), x2, x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.Engine.NpcPilot.TurretRequiresChangeOfAmmo(this.turretComponent, (t6 & 1), MEM64(x20), 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_214A748;
            }
            local_0 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.turretComponent;
                x22 = MEM64(x20);
                goto L_214A6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.turretComponent;
            x22 = MEM64(x20);
            L_214A6F0:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) goto L_214A734;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_214A7E8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x178))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) != 0) goto L_214A734;
            System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
            L_214A734:
            t10 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectRandomConventionalProjectileClass(x21, 0, 0);
            x0 = t10;
            L_214A748:
            x21 = this.turretComponent;
            L_214A74C:
            if (x21 == 0) goto L_214A7E8;
            t11 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2F8))(x21, MEM64(x20), 0, MEM64(MEM64(x21) + 0x300), x4, x5, x6, x7);
            if ((t11 & 1) == 0) goto L_214A7BC;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214A7E8;
            }
            t12 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(this.turretComponent, this.currentTarget);
            if (this.turretComponent == 0) {
                x0 = t12;
                goto L_214A7E8;
            }
            if (MEM64(this.turretComponent + 0x78) == 0) {
                x0 = t12;
                goto L_214A7E8;
            }
            this.nextRangeCheck = (this.nextRangeCheck + MEM32(MEM64(this.turretComponent + 0x78) + 0xF4));
            goto L_214A7BC;
            L_214A7A8:
            t13 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, MEM64(MEM64(this) + 0x190), x2, x3, x4, x5, x6, x7);
            L_214A7BC:
            return;
            L_214A7D4:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            goto L_214A7BC;
            L_214A7E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A934 Offset: 0x214A934
        protected virtual void UpdateTargetting(float elapsedTime)
        {
            if ((*(0x3B0BF36) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_214A968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF36) = 1;
            f8 = f0;
            L_214A968:
            if (this.turretComponent == 0) goto L_214AAB8;
            if (MEM64(this.turretComponent + 0x40) == 0) goto L_214AAB8;
            if (MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0);
                goto L_214AAB8;
            }
            if (MEM32(MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0) + 0x10) == 2) {
                x0 = MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0);
                goto L_214A9D4;
            }
            if (MEM32(MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0) + 0x10) != 1) goto L_214AAA8;
            t1 = Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule.get_HasHostileTargets(MEM64(MEM64(this.turretComponent + 0x40) + 0x1A0));
            if ((t1 & 1) == 0) goto L_214AAA8;
            if (this.targetter == 0) {
                x0 = this.targetter;
                goto L_214AAB8;
            }
            if (MEM8(this.targetter + 0x18) == 0) goto L_214AA58;
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.ProcessSearch(this.targetter, x1);
            if (this.targetter == 0) goto L_214AAB8;
            if (MEM8(this.targetter + 0x18) != 0) goto L_214AAA8;
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurret.OnTargetterFinishedSearching(this);
            goto L_214AA94;
            L_214A9D4:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(x0 + 0x20);
                goto L_214A9F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(x0 + 0x20);
            L_214A9F4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_214AAA8;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214AAB8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t3 == 0) {
                x0 = t3;
                goto L_214AAB8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileTo(t3, x20);
            if ((t4 & 1) == 0) goto L_214AAA8;
            t5 = Pixelfactor.IP.Engine.AutoTurrets.AutoTurret.IsTargetValid(this, x20);
            if ((t5 & 1) == 0) goto L_214AAA8;
            this.currentTarget = x20;
            IL2CPP_WRITE_BARRIER((this + 0x20), x20); // tail call
            return;
            L_214AA58:
            t6 = UnityEngine.Time.get_time();
            if (t6 <= MEM32(x19 + 0x28)) goto L_214AAA8;
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                goto L_214AAB8;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x10)) + 0x2E8))(MEM64(x19 + 0x10), MEM64(MEM64(MEM64(x19 + 0x10)) + 0x2F0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_214AA94;
            if (MEM64(x19 + 0x18) == 0) {
                x0 = MEM64(x19 + 0x18);
                goto L_214AAB8;
            }
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.StartNewSearch(MEM64(x19 + 0x18));
            L_214AA94:
            t8 = UnityEngine.Time.get_time();
            MEM32(x19 + 0x28) = (t8 + ?);
            L_214AAA8:
            return;
            L_214AAB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214ACB8 Offset: 0x214ACB8
        private void OnTargetterFinishedSearching()
        {
            if ((*(0x3B0BF37) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214ACF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF37) = 1;
            L_214ACF4:
            if (MEM64((this + 0x20) - 0x8) == 0) goto L_214AE20;
            MEM64((this + 0x20)) = MEM64(MEM64((this + 0x20) - 0x8) + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64((this + 0x20) - 0x8) + 0x20));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.currentTarget;
                x22 = MEM64((this + 0x20));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_214AD30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x20);
            x21 = this.currentTarget;
            x22 = MEM64((this + 0x20));
            x23 = &slot(typeof(UnityEngine.Object));
            L_214AD30:
            t1 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t1 & 1) == 0) goto L_214AE10;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_214AD58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_214AD58:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_214AE10;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_214AE20;
            }
            if (MEM8(MEM64(x20) + 0x30) == 0) goto L_214AE10;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(x20));
            if ((t3 & 1) == 0) goto L_214AE10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214ADA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214ADA0:
            if (*(0x3B067FB) != 0) goto L_214ADC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214ADC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_214ADD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_214ADD4:
            if (this.turretComponent == 0) goto L_214AE20;
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t4;
                goto L_214AE20;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyPlayerTargettedByHostileNpc(MEM64(MEM64(x0 + 0xB8) + 0x10), t4); // tail call
            return;
            L_214AE10:
            return;
            L_214AE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B008 Offset: 0x214B008
        public bool IsTargetValid(Unit target)
        {
            if ((*(0x3B0BF38) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_214B044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF38) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_214B044:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_214B054;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_214B054:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_214B10C;
            if (target == 0) {
                x0 = t1;
                goto L_214B120;
            }
            if (MEM8(target + 0x30) == 0) goto L_214B10C;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214B120;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t2 == 0) {
                x0 = t2;
                goto L_214B120;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(target + 0x20);
                x22 = MEM64(t2 + 0x20);
                goto L_214B0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(target + 0x20);
            x22 = MEM64(t2 + 0x20);
            L_214B0A4:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_214B10C;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214B120;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t4 == 0) {
                x0 = t4;
                goto L_214B120;
            }
            t5 = Pixelfactor.IP.Engine.Unit.IsHostileTo(t4, target);
            if ((t5 & 1) == 0) goto L_214B10C;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214B120;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t6 == 0) {
                x0 = t6;
                goto L_214B120;
            }
            return Pixelfactor.IP.Engine.Unit.IsTargettable(target, MEM64(t6 + 0xA8)); // tail call
            L_214B10C:
            return 0;
            L_214B120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A7EC Offset: 0x214A7EC
        public bool IsTargetValidAndInRange(Unit target, out float targetDistance)
        {
            if ((*(0x3B0BF39) & 1) != 0) {
                x19 = target;
                x2 = targetDistance;
                x20 = this;
                x21 = targetDistance;
                goto L_214A82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BF39) = 1;
            L_214A82C:
            MEM32(targetDistance) = 0;
            t1 = Pixelfactor.IP.Engine.AutoTurrets.AutoTurret.IsTargetValid(this, target);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_214A914;
            }
            t2 = Pixelfactor.IP.Engine.AutoTurrets.AutoTurret.GetIntelMaxAgeOfNonStaticTarget(this);
            if (target == 0) goto L_214A930;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(target);
            if (t3 == 0x80) goto L_214A8C4;
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214A930;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t4 == 0) {
                x0 = t4;
                goto L_214A930;
            }
            if (MEM64(t4 + 0xA8) == 0) {
                x0 = t4;
                goto L_214A930;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (MEM64(MEM64(t4 + 0xA8) + 0xA0) == 0) goto L_214A930;
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(MEM64(t4 + 0xA8) + 0xA0), target, 0);
            if ((t5 & 1) == 0) goto L_214A910;
            L_214A8C4:
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214A930;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsTargetInFiringRange(this.turretComponent, target, targetDistance);
            if ((t6 & 1) == 0) goto L_214A910;
            t7 = UnityEngine.Component.get_transform(target);
            if (t7 == 0) {
                x0 = t7;
                goto L_214A930;
            }
            t8 = UnityEngine.Transform.get_position(t7);
            if (this.turretComponent == 0) {
                x0 = t8;
                goto L_214A930;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsPositionInFiringArc(this.turretComponent, 0);
            x0 = t9;
            goto L_214A914;
            L_214A910:
            x0 = 0;
            L_214A914:
            return (x0 & 1);
            L_214A930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B124 Offset: 0x214B124
        private float GetIntelMaxAgeOfNonStaticTarget()
        {
            if ((*(0x3B0BF3A) & 1) != 0) {
                x19 = this;
                goto L_214B150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BF3A) = 1;
            L_214B150:
            if (this.turretComponent == 0) {
                x0 = this.turretComponent;
                goto L_214B1F4;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this.turretComponent);
            if (t1 == 0) {
                x0 = t1;
                goto L_214B1F4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM8(t1 + 0x18);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214B184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM8(t1 + 0x18);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214B184:
            if (*(0x3B07B16) != 0) goto L_214B1A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_214B1A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_214B1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_214B1B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214B1F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214B1F4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_214B1F4;
            return x0;
            L_214B1F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
