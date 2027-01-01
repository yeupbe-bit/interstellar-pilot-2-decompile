// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2156
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class TractorTurretComponent : LaserTurretComponent
    {
        // ---- Fields ----
        public TractorTurretClass TractorTurretClass; // 0x88
        private Unit tractorTarget; // 0x90

        // ---- Methods ----

        // RVA: 0x2127BD0 Offset: 0x2127BD0
        public bool get_IsPullingUnit()
        {
            if ((*(0x3B0BDD1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2127C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDD1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2127C04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.tractorTarget;
                goto L_2127C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.tractorTarget;
            L_2127C18:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2127C48;
            if (this.tractorTarget == 0) {
                x0 = this.tractorTarget;
                goto L_2127C58;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.tractorTarget);
            x0 = (t2 != 4 ? 1 : 0);
            goto L_2127C4C;
            L_2127C48:
            x0 = 0;
            L_2127C4C:
            return x0;
            L_2127C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127C5C Offset: 0x2127C5C
        public override bool get_IsFiring()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsFiring(this);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_2127C78;
            }
            return 1;
            L_2127C78:
            return Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.get_IsPullingUnit(this); // tail call
        }

        // RVA: 0x2127D0C Offset: 0x2127D0C
        public void PullUnit(Unit unit)
        {
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(this, 0);
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(this, unit); // tail call
            return;
        }

        // RVA: 0x2127E78 Offset: 0x2127E78
        public override bool IsReadyToFire(Unit target, bool ignoreFiringArc = False)
        {
            if ((*(0x3B0BDD2) & 1) != 0) {
                x19 = this;
                x2 = ignoreFiringArc;
                x20 = target;
                x21 = ignoreFiringArc;
                goto L_2127EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDD2) = 1;
            L_2127EB0:
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsReadyToFire(this, target, (ignoreFiringArc & 1));
            if ((t1 & 1) == 0) goto L_2127F00;
            if (target == 0) {
                x0 = t1;
                goto L_2127F44;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(target + 0xD0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2127EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(target + 0xD0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2127EE4:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_2127F14;
            x0 = 1;
            goto L_2127F04;
            L_2127F00:
            x0 = 0;
            L_2127F04:
            return x0;
            L_2127F14:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(target + 0xD0);
                goto L_2127F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(target + 0xD0);
            L_2127F28:
            return UnityEngine.Object.op_Equality(x20, this); // tail call
            L_2127F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127F48 Offset: 0x2127F48
        public Unit get_TractorTarget()
        {
            return this.tractorTarget;
        }

        // RVA: 0x2127D40 Offset: 0x2127D40
        public void set_TractorTarget(Unit value)
        {
            if ((*(0x3B0BDD3) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2127D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDD3) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2127D7C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x90);
                x21 = this.tractorTarget;
                goto L_2127D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x90);
            x21 = this.tractorTarget;
            L_2127D94:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_2127E64;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2127DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_2127DCC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2127E1C;
            if (x21 == 0) {
                x0 = t2;
                goto L_2127E74;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xD0);
                goto L_2127DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0xD0);
            L_2127DF8:
            t3 = UnityEngine.Object.op_Equality(x22, this);
            if ((t3 & 1) == 0) goto L_2127E1C;
            Pixelfactor.IP.Engine.Unit.set_TractorerTurret(x21, 0);
            L_2127E1C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2127E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_2127E30:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2127E64;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2127E74;
            }
            Pixelfactor.IP.Engine.Unit.set_TractorerTurret(MEM64(x20), this); // tail call
            return;
            L_2127E64:
            return;
            L_2127E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127F50 Offset: 0x2127F50
        public bool CanPullUnitThroughWormhole(Unit unit)
        {
            return Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass.IsUnitTractorableType(unit); // tail call
        }

        // RVA: 0x2127D38 Offset: 0x2127D38
        public void StopPullingUnit()
        {
        }

        // RVA: 0x2127F58 Offset: 0x2127F58
        public override bool CanCancelFire()
        {
            return 1;
        }

        // RVA: 0x2127F60 Offset: 0x2127F60
        public void TractorInCargo(Cargo cargo)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (cargo == 0) {
                x0 = t1;
                goto L_2128004;
            }
            if (MEM64(cargo + 0x40) == 0) {
                x0 = t1;
                goto L_2128004;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2128004;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t1);
            t3 = Pixelfactor.IP.Engine.Cargo.CollectAndDestroyIfEmpty(cargo, t2);
            if (MEM64(this + 0x40) == 0) {
                x0 = t3;
                goto L_2128004;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                x6 = t3;
                goto L_2128004;
            }
            Pixelfactor.IP.Engine.EngineASX.HandleCargoTractoredByUnit(MEM64(MEM64(this + 0x40) + 0xF8), cargo, MEM64(MEM64(cargo + 0x40) + 0xA8), MEM64(cargo + 0x18), t1, MEM32(cargo + 0x38), t3);
            Pixelfactor.IP.Engine.Cargo.DestroyIfEmpty(cargo);
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(this, 0); // tail call
            return;
            L_2128004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128008 Offset: 0x2128008
        protected override ActiveTurret AddActiveTurretComponent(GameObject g)
        {
            if ((*(0x3B0BDD4) & 1) != 0) {
                x0 = this;
                x1 = g;
                x19 = this;
                x20 = g;
                goto L_2128038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveTractorTurret>()));
            *(0x3B0BDD4) = 1;
            L_2128038:
            if (g == 0) goto L_2128078;
            t1 = UnityEngine.GameObject.AddComponent<object>(g);
            if (t1 == 0) {
                x0 = t1;
                goto L_2128078;
            }
            MEM64(t1 + 0x110) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x110), this);
            return t1;
            L_2128078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212807C Offset: 0x212807C
        protected override void InactiveFire(Unit target)
        {
            if ((*(0x3B0BDD5) & 1) != 0) {
                x1 = target;
                x19 = this;
                x20 = target;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21280B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDD5) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21280B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21280C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21280C8:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_2128148;
            t2 = Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass.IsUnitTractorableType(target);
            if ((t2 & 1) == 0) goto L_2128148;
            if (target == 0) {
                x0 = t2;
                goto L_2128170;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(target);
            if (t3 == 1) goto L_2128158;
            if (t3 != 4) goto L_2128148;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(target + 0x80);
                goto L_212811C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(target + 0x80);
            L_212811C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2128148;
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.TractorInCargo(this, x20); // tail call
            return;
            L_2128148:
            return;
            L_2128158:
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(this, x20); // tail call
            return;
            L_2128170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128174 Offset: 0x2128174
        protected override void OnFiringCancelled()
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.OnFiringCancelled(this);
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(this, 0); // tail call
            return;
        }

        // RVA: 0x2128190 Offset: 0x2128190
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onAttachedToUnit(this, unit);
            if (unit == 0) goto L_21281C0;
            MEM64(unit + 0x160) = this;
            IL2CPP_WRITE_BARRIER((unit + 0x160), this); // tail call
            return;
            L_21281C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21281C4 Offset: 0x21281C4
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if ((*(0x3B0BDD6) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_21281F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDD6) = 1;
            L_21281F4:
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onDetachedFromUnit(this, unit);
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(this, 0);
            if (unit == 0) goto L_2128264;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x160);
                goto L_212822C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x160);
            L_212822C:
            t1 = UnityEngine.Object.op_Equality(x21, this);
            if ((t1 & 1) == 0) goto L_2128258;
            MEM64((unit + 0x160)) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0x160), 0); // tail call
            return;
            L_2128258:
            return;
            L_2128264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128268 Offset: 0x2128268
        public void .ctor()
        {
            if ((*(0x3B0BDD7) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
                goto L_212829C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            *(0x3B0BDD7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            L_212829C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21282AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21282AC:
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
