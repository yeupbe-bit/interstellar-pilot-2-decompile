// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2158
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class TurretComponent : ComponentBase
    {
        // ---- Fields ----
        private IAutoTurret autoTurret; // 0x50
        private bool autoFire; // 0x58
        private ActiveTurret activeTurret; // 0x60
        public float AiNextRestrictedWeaponsFireTime; // 0x68
        private float chargedEnergy; // 0x6C
        private bool hasMinimumEnergyCharge; // 0x70
        protected bool isCharged; // 0x71
        private float lastFireEnergy; // 0x74
        public TurretClass TurretClass; // 0x78

        // ---- Methods ----

        // RVA: 0x21283A4 Offset: 0x21283A4
        public override ComponentClass get_ComponentClass()
        {
            return this.TurretClass;
        }

        // RVA: 0x21283AC Offset: 0x21283AC
        public float get_LastFireEnergy()
        {
            return this;
        }

        // RVA: 0x21283B4 Offset: 0x21283B4
        public void set_LastFireEnergy(float value)
        {
            this.lastFireEnergy = f0;
            return;
        }

        // RVA: 0x21283BC Offset: 0x21283BC
        public bool get_HasFullEnergyCharge()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_21283E0;
            }
            return (this.chargedEnergy >= MEM32(this.TurretClass + 0xB4) ? 1 : 0);
            L_21283E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21283E4 Offset: 0x21283E4
        public ActiveTurret get_ActiveTurret()
        {
            return this.activeTurret;
        }

        // RVA: 0x21283EC Offset: 0x21283EC
        public void set_ActiveTurret(ActiveTurret value)
        {
            this.activeTurret = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x21283F4 Offset: 0x21283F4
        public virtual bool get_UsesAmmo()
        {
            return 0;
        }

        // RVA: 0x21283FC Offset: 0x21283FC
        public virtual int get_GetAvailableAmmoCount()
        {
            return 0;
        }

        // RVA: 0x2128404 Offset: 0x2128404
        public virtual bool get_HasRequiredAmmo()
        {
            return 0;
        }

        // RVA: 0x2127C84 Offset: 0x2127C84
        public virtual bool get_IsFiring()
        {
            if ((*(0x3B0BDD9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2127CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDD9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2127CB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeTurret;
                goto L_2127CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeTurret;
            L_2127CCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2127CF8;
            if (this.activeTurret == 0) {
                x0 = this.activeTurret;
                goto L_2127D08;
            }
            return Pixelfactor.IP.Engine.ActiveTurret.get_IsFiring(this.activeTurret); // tail call
            L_2127CF8:
            return 0;
            L_2127D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212840C Offset: 0x212840C
        public float get_ChargedEnergy()
        {
            return this;
        }

        // RVA: 0x2121698 Offset: 0x2121698
        public void set_ChargedEnergy(float value)
        {
            if (this.chargedEnergy == f0) goto L_2121710;
            if (this.TurretClass == 0) {
                x0 = this.TurretClass;
                x1 = value;
                goto L_212171C;
            }
            this.chargedEnergy = (f0 >= 0 ? (MEM32(this.TurretClass + 0xB4) < 0 ? MEM32(this.TurretClass + 0xB4) : f0) : 0);
            this.isCharged = ((f0 >= 0 ? (MEM32(this.TurretClass + 0xB4) < 0 ? MEM32(this.TurretClass + 0xB4) : f0) : 0) >= MEM32(this.TurretClass + 0xB4) ? 1 : 0);
            t1 = INDIRECT_CALL(MEM64(MEM64(this.TurretClass) + 0x1D8))(this.TurretClass, MEM64(MEM64(this.TurretClass) + 0x1E0), x2, x3, x4, x5, x6, x7);
            this.hasMinimumEnergyCharge = ((f0 >= 0 ? (MEM32(this.TurretClass + 0xB4) < 0 ? MEM32(this.TurretClass + 0xB4) : f0) : 0) >= f0 ? 1 : 0);
            if (this.isCharged != 0) goto L_2121710;
            if (MEM64(this + 0x40) == 0) {
                x0 = t1;
                goto L_212171C;
            }
            MEM8(MEM64(this + 0x40) + 0x1B0) = 1;
            L_2121710:
            return;
            L_212171C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128414 Offset: 0x2128414
        public float get_ChargedEnergyNormalized()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_2128434;
            }
            return this;
            L_2128434:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2128438 Offset: 0x2128438
        public bool get_HasMinimumEnergyCharge()
        {
            return this.hasMinimumEnergyCharge;
        }

        // RVA: 0x2128440 Offset: 0x2128440
        public static Vector3 GetUnitSubTargetLocalPosition(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_212845C;
            }
            if (MEM64(unit + 0x70) == 0) {
                x0 = MEM64(unit + 0x70);
                goto L_212845C;
            }
            return Pixelfactor.IP.Engine.ActiveUnit.GetRandomHullTargetLocalPosition(MEM64(unit + 0x70)); // tail call
            L_212845C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128460 Offset: 0x2128460
        public override bool RequiresRecharge()
        {
            return (this.isCharged == 0 ? 1 : 0);
        }

        // RVA: 0x2128470 Offset: 0x2128470
        public virtual bool CanChargeTurret()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x288))(this, MEM64(MEM64(this) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_21284A4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2A8))(this, MEM64(MEM64(this) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21284C0;
            }
            L_21284A4:
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2B8))(this, MEM64(MEM64(this) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_21284C4;
            L_21284C0:
            x8 = 0;
            L_21284C4:
            return (x8 & 1);
        }

        // RVA: 0x2120C70 Offset: 0x2120C70
        public bool Fire(Unit target)
        {
            if ((*(0x3B0BDDA) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2120CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDDA) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2120CAC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.activeTurret;
                goto L_2120CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.activeTurret;
            L_2120CC0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2120CF0;
            }
            if (this.activeTurret == 0) {
                x0 = this.activeTurret;
                goto L_2120DC0;
            }
            t2 = Pixelfactor.IP.Engine.ActiveTurret.get_IsFiring(this.activeTurret);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2120CF0;
            }
            x0 = 0;
            goto L_2120DB0;
            L_2120CF0:
            if (this.TurretClass == 0) goto L_2120DC0;
            if (MEM8(this.TurretClass + 0x9D) == 0) goto L_2120D10;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_2120DC0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RegisterWeaponsFire(MEM64(this + 0x40));
            L_2120D10:
            this.lastFireEnergy = this.chargedEnergy;
            if (MEM64(this + 0x40) == 0) goto L_2120DC0;
            MEM8(MEM64(this + 0x40) + 0x1B0) = 1;
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x328))(this, target, MEM64(MEM64(this) + 0x330), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.activeTurret;
                goto L_2120D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.activeTurret;
            L_2120D54:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2120D80;
            if (this.activeTurret == 0) {
                x0 = this.activeTurret;
                goto L_2120DC0;
            }
            Pixelfactor.IP.Engine.ActiveTurret.FireInternal(this.activeTurret, target);
            goto L_2120DAC;
            L_2120D80:
            t5 = INDIRECT_CALL(MEM64(MEM64(this) + 0x228))(this, MEM64(MEM64(this) + 0x230), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x338))(this, target, MEM64(MEM64(this) + 0x340), x3, x4, x5, x6, x7);
            L_2120DAC:
            x0 = 1;
            L_2120DB0:
            return x0;
            L_2120DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21284D0 Offset: 0x21284D0
        public virtual void RemoveAmmoForFiring()
        {
            return;
        }

        // RVA: 0x2120E00 Offset: 0x2120E00
        public void CancelFiring()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2B8))(this, MEM64(MEM64(this) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2120E34;
            goto MEM64(MEM64(this) + 0x348); // indirect jump / switch
            L_2120E34:
            return;
        }

        // RVA: 0x21284D4 Offset: 0x21284D4
        public virtual bool IsReadyToFireIgnoringTarget()
        {
            if ((*(0x3B0BDDB) & 1) != 0) {
                x19 = this;
                goto L_2128500;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDDB) = 1;
            L_2128500:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsPoweredAndEnergySupplied(this);
            if ((t1 & 1) == 0) goto L_2128574;
            t2 = UnityEngine.Behaviour.get_enabled(this);
            if ((t2 & 1) == 0) goto L_2128574;
            if (this.hasMinimumEnergyCharge == 0) goto L_2128574;
            t3 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsUnitReadyToFire(this);
            if ((t3 & 1) == 0) goto L_2128574;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeTurret;
                goto L_212854C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeTurret;
            L_212854C:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) goto L_2128584;
            if (this.activeTurret == 0) {
                x0 = this.activeTurret;
                goto L_21285C0;
            }
            t5 = Pixelfactor.IP.Engine.ActiveTurret.get_IsFiring(this.activeTurret);
            if ((t5 & 1) == 0) goto L_2128584;
            L_2128574:
            x0 = 0;
            L_2128578:
            return x0;
            L_2128584:
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x288))(this, MEM64(MEM64(this) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_21285B8;
            goto MEM64(MEM64(this) + 0x2A8); // indirect jump / switch
            L_21285B8:
            x0 = 1;
            goto L_2128578;
            L_21285C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2120AE8 Offset: 0x2120AE8
        public virtual bool IsReadyToFire(Unit target, bool ignoreFiringArc = False)
        {
            if ((*(0x3B0BDDC) & 1) != 0) {
                x1 = target;
                x19 = target;
                x2 = ignoreFiringArc;
                x20 = this;
                x21 = ignoreFiringArc;
                goto L_2120B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDDC) = 1;
            L_2120B24:
            local_c = 0;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsPoweredAndEnergySupplied(this);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2120C34;
            }
            t2 = UnityEngine.Behaviour.get_enabled(this);
            if ((t2 & 1) == 0) goto L_2120C30;
            if (this.hasMinimumEnergyCharge == 0) goto L_2120C30;
            t3 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsUnitReadyToFire(this);
            if ((t3 & 1) == 0) goto L_2120C30;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = this.activeTurret;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2120B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = this.activeTurret;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2120B7C:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) != 0) goto L_2120BAC;
            if (this.activeTurret == 0) {
                x0 = this.activeTurret;
                goto L_2120C54;
            }
            t5 = Pixelfactor.IP.Engine.ActiveTurret.IsReadyToFire(this.activeTurret, target, (ignoreFiringArc & 1));
            if ((t5 & 1) == 0) goto L_2120C30;
            L_2120BAC:
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x288))(this, MEM64(MEM64(this) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2120BDC;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2A8))(this, MEM64(MEM64(this) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_2120C30;
            x0 = t7;
            L_2120BDC:
            if (this.TurretClass == 0) goto L_2120C54;
            if (MEM8(this.TurretClass + 0xF0) == 0) goto L_2120C4C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2120BFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2120BFC:
            t8 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t8 & 1) == 0) goto L_2120C30;
            if (target == 0) {
                x0 = t8;
                goto L_2120C54;
            }
            if (MEM8(target + 0x30) == 0) goto L_2120C30;
            t9 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsTargetInFiringRange(this, target, (sp + 12));
            x0 = t9;
            goto L_2120C34;
            L_2120C30:
            x0 = 0;
            L_2120C34:
            return (x0 & 1);
            L_2120C4C:
            x0 = 1;
            goto L_2120C34;
            L_2120C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21285C4 Offset: 0x21285C4
        public bool IsUnitReadyToFire()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2128618;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(t1);
            if ((t2 & 1) != 0) goto L_212860C;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_2128618;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsFullyDecloaked(MEM64(this + 0x40));
            if ((t3 & 1) == 0) goto L_212860C;
            if (MEM64(this + 0x40) == 0) {
                x0 = t3;
                goto L_2128618;
            }
            x0 = (MEM32(MEM64(this + 0x40) + 0xA8) == 0 ? 1 : 0);
            goto L_2128610;
            L_212860C:
            x0 = 0;
            L_2128610:
            return x0;
            L_2128618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212861C Offset: 0x212861C
        public bool IsTargetInFiringRange(Unit target, out float distance)
        {
            if (target == 0) {
                x0 = this;
                x1 = target;
                x2 = distance;
                goto L_21286B0;
            }
            t1 = UnityEngine.Component.get_transform(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_21286B0;
            }
            UnityEngine.Transform.get_position(t1);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21286B0;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            t4 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.GetDistance2D(t3, x1);
            MEM32(distance) = t4;
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsTargetInFiringRange(this, 0, x2); // tail call
            L_21286B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21286B4 Offset: 0x21286B4
        private static float GetDistance2D(Vector3 ourPosition, Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = targetPosition;
                goto L_21286F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_21286F0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_2128710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_2128710:
            return x0;
        }

        // RVA: 0x2128730 Offset: 0x2128730
        public bool IsTargetInFiringRange(float distance, bool ignoreMinFiringRange = False)
        {
            if ((distance & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = distance;
                x19 = this;
                x2 = ignoreMinFiringRange;
                goto L_2128780;
            }
            if (this.TurretClass == 0) goto L_21287A8;
            if (MEM32(this.TurretClass + 0xEC) <= 0) {
                f8 = f0;
                goto L_2128780;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21287A8;
            }
            if (MEM8(t1 + 0xB1) == 0) {
                f8 = f0;
                x0 = t1;
                goto L_2128780;
            }
            if (this.TurretClass == 0) {
                x0 = t1;
                goto L_21287A8;
            }
            if (MEM32(this.TurretClass + 0xEC) >= 0) goto L_21287A0;
            f8 = f0;
            x0 = t1;
            L_2128780:
            if (this.TurretClass == 0) goto L_21287A8;
            x0 = (MEM32(this.TurretClass + 0xE0) > f8 ? 1 : 0);
            L_2128794:
            return x0;
            L_21287A0:
            x0 = 0;
            goto L_2128794;
            L_21287A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21287AC Offset: 0x21287AC
        public virtual bool CanCancelFire()
        {
            return 0;
        }

        // RVA: 0x21287B4 Offset: 0x21287B4
        protected override void onUnitInactive()
        {
            if ((*(0x3B0BDDD) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21287EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDDD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21287EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x60);
                x21 = this.activeTurret;
                goto L_2128804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x60);
            x21 = this.activeTurret;
            L_2128804:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2128828;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_212884C;
            }
            Pixelfactor.IP.Engine.ActiveTurret.SafeDestroy(MEM64(x20));
            L_2128828:
            this.activeTurret = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.onUnitInactive(this); // tail call
            return;
            L_212884C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128850 Offset: 0x2128850
        protected override GameObject CreateActiveGameObject()
        {
            if ((*(0x3B0BDDE) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21288A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDDE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21288A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.TurretClass;
                goto L_21288B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.TurretClass;
            L_21288B4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x20 = 0;
                goto L_2128B0C;
            }
            if (this.TurretClass == 0) {
                x0 = t1;
                goto L_2128B20;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.TurretClass + 0x100);
                goto L_21288E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.TurretClass + 0x100);
            L_21288E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_212894C;
            if (this.TurretClass == 0) {
                x0 = t2;
                goto L_2128B20;
            }
            t3 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.TurretClass + 0x100);
                x21 = t3;
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_2128934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.TurretClass + 0x100);
            x21 = t3;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_2128934:
            t4 = UnityEngine.Object.Instantiate<object>(x20, x21);
            x20 = t4;
            goto L_212899C;
            L_212894C:
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.GameObject));
            if (x0 == 0) goto L_2128B20;
            UnityEngine.GameObject.ctor(x0);
            t5 = UnityEngine.GameObject.get_transform(x0);
            t6 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t6;
                goto L_2128B20;
            }
            UnityEngine.Transform.SetParent(t5, t6);
            x20 = x0;
            L_212899C:
            if (this.TurretClass == 0) {
                x0 = this.TurretClass;
                goto L_2128B20;
            }
            t7 = UnityEngine.Object.get_name(this.TurretClass);
            if (x20 == 0) {
                x0 = t7;
                goto L_2128B20;
            }
            UnityEngine.Object.set_name(x20, t7);
            t8 = INDIRECT_CALL(MEM64(MEM64(this) + 0x318))(this, x20, MEM64(MEM64(this) + 0x320), x3, x4, x5, x6, x7);
            this.activeTurret = t8;
            IL2CPP_WRITE_BARRIER((this + 0x60), t8);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = (this + 0x60);
                x22 = MEM64((this + 0x60));
                goto L_2128A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = (this + 0x60);
            x22 = MEM64((this + 0x60));
            L_2128A00:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_2128B0C;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2128B20;
            }
            t10 = UnityEngine.Component.get_transform(MEM64(x21));
            if (*(0x3B0666F) != 0) {
                x0 = t10;
                x22 = t10;
                goto L_2128A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = t10;
            L_2128A48:
            if (x22 == 0) goto L_2128B20;
            UnityEngine.Transform.set_localPosition(x22, 0);
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2128B20;
            }
            t11 = UnityEngine.Component.get_transform(MEM64(x21));
            if (*(0x3B06670) != 0) {
                x0 = t11;
                x22 = t11;
                goto L_2128AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x22 = t11;
            L_2128AA4:
            if (x22 == 0) goto L_2128B20;
            UnityEngine.Transform.set_localRotation(x22, 0);
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2128B20;
            }
            MEM64(MEM64(x21) + 0x70) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x21) + 0x70), this);
            if (MEM64(this + 0x40) == 0) goto L_2128B20;
            if (this.activeTurret == 0) {
                x0 = this.activeTurret;
                goto L_2128B20;
            }
            Pixelfactor.IP.Engine.ActiveTurret.set_ActiveUnitComponents(this.activeTurret, MEM64(MEM64(this + 0x40) + 0xB0));
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2128B20;
            }
            Pixelfactor.IP.Engine.ActiveTurret.Init(MEM64(x21));
            L_2128B0C:
            return x20;
            L_2128B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2121240 Offset: 0x2121240
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            if ((*(0x3B0BDDF) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_2121270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.Add()));
            *(0x3B0BDDF) = 1;
            L_2121270:
            if (unit == 0) goto L_21213C4;
            if (MEM64(unit + 0x178) == 0) {
                x0 = MEM64(unit + 0x178);
                goto L_21213C4;
            }
            MEM32(MEM64(unit + 0x178) + 0x1C) = (MEM32(MEM64(unit + 0x178) + 0x1C) + 1);
            if (MEM64(MEM64(unit + 0x178) + 0x10) == 0) {
                x0 = MEM64(unit + 0x178);
                goto L_21213C4;
            }
            if (MEM64(MEM64(unit + 0x178) + 0x18) >= MEM32(MEM64(MEM64(unit + 0x178) + 0x10) + 0x18)) {
                x0 = MEM64(unit + 0x178);
                x9 = methodof(System.Collections.Generic.List<TurretComponent>.Add());
                goto L_21212CC;
            }
            MEM32(MEM64(unit + 0x178) + 0x18) = (MEM64(MEM64(unit + 0x178) + 0x18) + 1);
            MEM64((MEM64(MEM64(unit + 0x178) + 0x10) + MEM64(MEM64(unit + 0x178) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(unit + 0x178) + 0x10) + MEM64(MEM64(unit + 0x178) + 0x18)) + 0x20), this);
            goto L_21212E0;
            L_21212CC:
            System.Collections.Generic.List<object>.AddWithResize(x0, this);
            L_21212E0:
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateTurretRangesWithTurret(unit, this);
            if (this.TurretClass == 0) goto L_21213C4;
            if (MEM8(this.TurretClass + 0x9C) == 0) {
                x8 = this.TurretClass;
                goto L_2121308;
            }
            MEM8(unit + 0x58) = 1;
            x8 = this.TurretClass;
            L_2121308:
            if (MEM8(x8 + 0x9D) == 0) goto L_2121360;
            MEM32(unit + 0x88) = (MEM32(unit + 0x88) + 1);
            MEM8(unit + 0x74) = 1;
            t1 = Pixelfactor.IP.Scenarios.TurretControllerSpawner.ShouldAutomateTurrets(MEM64(unit + 0x188));
            if ((t1 & 1) == 0) goto L_2121360;
            Pixelfactor.IP.Scenarios.TurretControllerSpawner.SetupAutoTurretModule(MEM64(unit + 0x188));
            if (this.autoFire == 1) goto L_2121360;
            this.autoFire = 1;
            if (MEM64(this + 0x40) == 0) goto L_21213C4;
            MEM8(MEM64(this + 0x40) + 0x4C) = 1;
            L_2121360:
            Pixelfactor.IP.Engine.UnitComponentHolder.InvalidateCombatRating(unit);
            if (this.TurretClass == 0) goto L_21213C4;
            if (MEM8(this.TurretClass + 0x88) == 0) goto L_2121394;
            if (this.autoFire != 1) goto L_21213A0;
            if (MEM64(this + 0x40) != 0) goto L_21213B4;
            x0 = MEM64(this + 0x40);
            goto L_21213C4;
            L_2121394:
            return;
            L_21213A0:
            this.autoFire = 1;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_21213C4;
            }
            MEM8(MEM64(this + 0x40) + 0x4C) = 1;
            L_21213B4:
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateEstimatedPointDefenceEffectiveness(MEM64(this + 0x40)); // tail call
            return;
            L_21213C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2121418 Offset: 0x2121418
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if ((*(0x3B0BDE0) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_2121448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.Remove()));
            *(0x3B0BDE0) = 1;
            L_2121448:
            if (this.TurretClass == 0) goto L_21214EC;
            if (MEM8(this.TurretClass + 0x9D) == 0) goto L_212146C;
            if (unit == 0) goto L_21214EC;
            MEM32(unit + 0x88) = (MEM32(unit + 0x88) - 1);
            goto L_2121470;
            L_212146C:
            if (unit == 0) goto L_21214EC;
            L_2121470:
            if (MEM64(unit + 0x178) == 0) {
                x0 = MEM64(unit + 0x178);
                goto L_21214EC;
            }
            System.Collections.Generic.List<object>.Remove(MEM64(unit + 0x178), this);
            Pixelfactor.IP.Engine.UnitComponentHolder.InvalidateCombatRating(unit);
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateTurretRanges(unit);
            Pixelfactor.IP.Engine.UnitComponentHolder.RefreshIsArmed(unit);
            Pixelfactor.IP.Engine.UnitComponentHolder.RefreshAnyTurretUsesAmmo(unit);
            if (this.TurretClass == 0) goto L_21214EC;
            if (MEM8(this.TurretClass + 0x88) == 0) goto L_21214E0;
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateEstimatedPointDefenceEffectiveness(unit); // tail call
            return;
            L_21214E0:
            return;
            L_21214EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124164 Offset: 0x2124164
        protected override void rechargeTick(float elapsedTime)
        {
            if (this.isCharged != 0) goto L_21241A4;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2C8))(this, MEM64(MEM64(this) + 0x2D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_21241A4;
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.chargeTurret(this, x1); // tail call
            return;
            L_21241A4:
            return;
        }

        // RVA: 0x2128C40 Offset: 0x2128C40
        protected override void removeCharge()
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_ChargedEnergy(this, x1); // tail call
            return;
        }

        // RVA: 0x2128C48 Offset: 0x2128C48
        protected override void rechargeFull()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_2128C60;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_ChargedEnergy(this, x1); // tail call
            return;
            L_2128C60:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2128C64 Offset: 0x2128C64
        protected override void OnUserPoweredChanged()
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.OnUserPoweredChanged(this);
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsPoweredAndEnergySupplied(this);
            if ((t1 & 1) != 0) goto L_2128CC4;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x308))(this, MEM64(MEM64(this) + 0x310), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_2128CC4;
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2B8))(this, MEM64(MEM64(this) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_2128CC4;
            goto MEM64(MEM64(this) + 0x348); // indirect jump / switch
            L_2128CC4:
            return;
        }

        // RVA: 0x2128CCC Offset: 0x2128CCC
        protected virtual ActiveTurret AddActiveTurretComponent(GameObject g)
        {
            return 0;
        }

        // RVA: 0x2121504 Offset: 0x2121504
        protected virtual void onFired(Unit target)
        {
            return;
        }

        // RVA: 0x21244CC Offset: 0x21244CC
        protected virtual void InactiveFire(Unit target)
        {
            return;
        }

        // RVA: 0x2123FB0 Offset: 0x2123FB0
        protected virtual void OnFiringCancelled()
        {
            if ((*(0x3B0BDE1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2123FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDE1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2123FE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeTurret;
                goto L_2123FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeTurret;
            L_2123FF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2124024;
            if (this.activeTurret == 0) {
                x0 = this.activeTurret;
                goto L_2124030;
            }
            Pixelfactor.IP.Engine.ActiveTurret.CancelFiring(this.activeTurret); // tail call
            return;
            L_2124024:
            return;
            L_2124030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128B5C Offset: 0x2128B5C
        private void chargeTurret(float elapsedTime)
        {
            if (this.TurretClass == 0) {
                x0 = this;
                x1 = elapsedTime;
                goto L_2128C3C;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2128C3C;
            }
            if (MEM64(t1 + 0x88) == 0) {
                x0 = MEM64(t1 + 0x88);
                goto L_2128C3C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CapacitorCharge(MEM64(t1 + 0x88));
            if ((((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) < 0 ? ((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) : t2) <= 0) goto L_2128C30;
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this);
            if (t3 <= 0) {
                f0 = (((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) < 0 ? ((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) : t2);
                f8 = (((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) < 0 ? ((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) : t2);
                x19 = this;
                goto L_2128BDC;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.GetChargeMultiplierFromDamage(this);
            f0 = ((((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) < 0 ? ((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) : t2) * t4);
            f8 = (((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) < 0 ? ((MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) < 0 ? (MEM32(this.TurretClass + 0xB4) - this.chargedEnergy) : ((MEM32(this.TurretClass + 0x58) * MEM32(this + 0x30)) * f0)) : t2);
            L_2128BDC:
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_ChargedEnergy(this, x1);
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_2128C3C;
            }
            if (MEM64(t5 + 0x88) == 0) {
                x0 = t5;
                goto L_2128C3C;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CapacitorCharge(MEM64(t5 + 0x88));
            Pixelfactor.IP.Engine.UnitComponentHolder.set_CapacitorCharge(MEM64(t5 + 0x88), 0); // tail call
            return;
            L_2128C30:
            return;
            L_2128C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128CD4 Offset: 0x2128CD4
        private float GetChargeMultiplierFromDamage()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2128D54;
            }
            if ((MEM32(this + 0x38) / MEM32(t1 + 0x68)) >= 0) {
                x0 = t1;
                goto L_2128D48;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this);
            if (MEM64(this + 0x40) == 0) goto L_2128D54;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2128D54;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t3 == 0) {
                x0 = t3;
                goto L_2128D54;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_2128D54;
            }
            x0 = t3;
            L_2128D48:
            return x0;
            L_2128D54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128D58 Offset: 0x2128D58
        public bool IsPositionInFiringArc(Vector3 position)
        {
            if (this.TurretClass == 0) {
                x0 = this;
                x1 = position;
                goto L_2128DEC;
            }
            if (MEM8(this.TurretClass + 0x5C) != 0) goto L_2128DD8;
            if (MEM64(this + 0x28) == 0) goto L_2128DEC;
            if (MEM32(MEM64(this + 0x28) + 0x54) >= 0x43b40000) goto L_2128DD8;
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2128DEC;
            }
            UnityEngine.Transform.InverseTransformPoint(t1, 0);
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsLocalPositionInFiringArcInternal(this, x1); // tail call
            L_2128DD8:
            return 1;
            L_2128DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128ED0 Offset: 0x2128ED0
        public bool IsLocalPositionInFiringArc(Vector3 localPosition)
        {
            if (MEM64(this + 0x28) == 0) {
                x0 = this;
                x1 = localPosition;
                goto L_2128F04;
            }
            if (MEM32(MEM64(this + 0x28) + 0x54) >= 0x43b40000) goto L_2128EF8;
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsLocalPositionInFiringArcInternal(this, localPosition); // tail call
            L_2128EF8:
            return 1;
            L_2128F04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128DF0 Offset: 0x2128DF0
        private bool IsLocalPositionInFiringArcInternal(Vector3 localPosition)
        {
            if (*(0x3B0670F) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = localPosition;
                x19 = this;
                goto L_2128E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2128E30:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_2128E48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_2128E48:
            if (sqrt(((f8 * f8) + ((f10 * f10) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_2128E80;
            goto L_2128EB8;
            L_2128E80:
            if (*(0x3B0666F) != 0) goto L_2128EA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2128EA0:
            L_2128EB8:
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsLocalDirectionInFiringArcInternal(this, x1); // tail call
        }

        // RVA: 0x2128FDC Offset: 0x2128FDC
        public bool IsLocalDirectionInFiringArc(Vector3 direction)
        {
            if (MEM64(this + 0x28) == 0) {
                x0 = this;
                x1 = direction;
                goto L_2129010;
            }
            if (MEM32(MEM64(this + 0x28) + 0x54) >= 0x43b40000) goto L_2129004;
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsLocalDirectionInFiringArcInternal(this, direction); // tail call
            L_2129004:
            return 1;
            L_2129010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128F08 Offset: 0x2128F08
        private bool IsLocalDirectionInFiringArcInternal(Vector3 direction)
        {
            if (*(0x3B06671) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = direction;
                x19 = this;
                goto L_2128F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2128F48:
            UnityEngine.Quaternion.LookRotation(0, x1);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t1 = Pixelfactor.IP.Geometry.WrapDegreesForBearing(0);
            if (MEM64(this + 0x28) == 0) goto L_2128FD8;
            return (abs(t1) <= (MEM32(MEM64(this + 0x28) + 0x54) * ?) ? 1 : 0);
            L_2128FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129014 Offset: 0x2129014
        public bool get_IsMiningLaser()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2129044;
            }
            if (MEM64(t1 + 0x38) == 0) {
                x0 = t1;
                goto L_2129044;
            }
            return (MEM32(MEM64(t1 + 0x38) + 0x20) == 11 ? 1 : 0);
            L_2129044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129048 Offset: 0x2129048
        public bool get_AutoFire()
        {
            return this.autoFire;
        }

        // RVA: 0x2128B24 Offset: 0x2128B24
        public void set_AutoFire(bool value)
        {
            if (this.autoFire == (value & 1)) goto L_2128B50;
            this.autoFire = (value & 1);
            if ((value & 1) == 0) goto L_2128B50;
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                x1 = value;
                goto L_2128B58;
            }
            MEM8(MEM64(this + 0x40) + 0x4C) = 1;
            L_2128B50:
            return;
            L_2128B58:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2129050 Offset: 0x2129050
        public bool get_IsAlwaysAutoFire()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_2129068;
            }
            return MEM8(this.TurretClass + 0x88);
            L_2129068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212906C Offset: 0x212906C
        public bool get_AutoFireActive()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_21290BC;
            }
            if (MEM8(this.TurretClass + 0x88) == 0) goto L_2129088;
            x0 = 1;
            goto L_21290B4;
            L_2129088:
            if (MEM8(x0 + 0x58) == 0) goto L_21290B0;
            if (MEM64(x0 + 0x40) == 0) goto L_21290BC;
            if (MEM64(MEM64(x0 + 0x40) + 0x1A0) == 0) goto L_21290B0;
            x0 = (MEM32(MEM64(MEM64(x0 + 0x40) + 0x1A0) + 0x10) != 0 ? 1 : 0);
            goto L_21290B4;
            L_21290B0:
            x0 = 0;
            L_21290B4:
            return x0;
            L_21290BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21290C0 Offset: 0x21290C0
        public bool get_IsWeapon()
        {
            if (this.TurretClass == 0) {
                x0 = this.TurretClass;
                goto L_21290DC;
            }
            goto MEM64(MEM64(this.TurretClass) + 0x1B8); // indirect jump / switch
            L_21290DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21290E0 Offset: 0x21290E0
        public void UpdateAutoFire(float elapsedTime)
        {
            if ((*(0x3B0BDE2) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x20 = this;
                goto L_2129114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AutoTurrets.IAutoTurret));
            *(0x3B0BDE2) = 1;
            f8 = f0;
            L_2129114:
            if (this.autoTurret != 0) {
                x19 = this.autoTurret;
                goto L_2129140;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CreateAutoTurret(this);
            this.autoTurret = t1;
            IL2CPP_WRITE_BARRIER((this + 0x50), t1);
            if (this.autoTurret == 0) goto L_21291B0;
            x19 = this.autoTurret;
            L_2129140:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.AutoTurrets.IAutoTurret);
                goto L_2129178;
            }
            x1 = typeof(Pixelfactor.IP.Engine.AutoTurrets.IAutoTurret);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2129160:
            if (MEM64(x10 - 0x8) == x1) goto L_2129188;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2129160;
            }
            L_2129178:
            il2cpp_helper_0xB00148(x19);
            goto L_2129194;
            L_2129188:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2129194:
            goto MEM64(x0); // indirect jump / switch
            L_21291B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21291B4 Offset: 0x21291B4
        public IAutoTurret CreateAutoTurret()
        {
            if ((*(0x3B0BDE3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21291EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AutoTurrets.AutoTurret));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AutoTurrets.PointDefenceAutoTurret));
            *(0x3B0BDE3) = 1;
            L_21291EC:
            if (this.TurretClass == 0) goto L_2129258;
            if (MEM8(this.TurretClass + 0x88) == 0) goto L_2129224;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AutoTurrets.PointDefenceAutoTurret));
            if (x0 == 0) goto L_2129258;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceAutoTurret.ctor(x0, this);
            x20 = x0;
            goto L_2129248;
            L_2129224:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AutoTurrets.AutoTurret));
            if (x0 == 0) goto L_2129258;
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurret.ctor(x0, this);
            x20 = x0;
            L_2129248:
            return x20;
            L_2129258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212925C Offset: 0x212925C
        public bool CanAutoFire()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_2129274;
            }
            return MEM8(this.TurretClass + 0x9D);
            L_2129274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129278 Offset: 0x2129278
        public override bool ShouldShowFiringArcSprite()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_2129298;
            }
            return (MEM8(this.TurretClass + 0x5C) == 0 ? 1 : 0);
            L_2129298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212929C Offset: 0x212929C
        public bool get_IsMineDropper()
        {
            if (this.TurretClass == 0) {
                x0 = this;
                goto L_21292BC;
            }
            return (MEM32(this.TurretClass + 0xB0) == 2 ? 1 : 0);
            L_21292BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21292C0 Offset: 0x21292C0
        public override void OnUpgradedFrom(ComponentBase oldComponent)
        {
            if ((*(0x3B0BDE4) & 1) != 0) {
                x0 = this;
                x1 = oldComponent;
                x19 = this;
                x20 = oldComponent;
                goto L_21292F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            *(0x3B0BDE4) = 1;
            L_21292F0:
            if (oldComponent == 0) goto L_212932C;
            if (MEM8(MEM64(oldComponent) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) goto L_212932C;
            if (MEM64((MEM64(MEM64(oldComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent)) {
                x8 = (MEM64((MEM64(MEM64(oldComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) ? oldComponent : 0);
                goto L_2129338;
            }
            L_212932C:
            return;
            L_2129338:
            if (x8 == 0) goto L_2129350;
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_ChargedEnergy(this, x1); // tail call
            return;
            L_2129350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212181C Offset: 0x212181C
        public void .ctor()
        {
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
