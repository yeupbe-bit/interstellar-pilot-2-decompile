// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2160
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class UnitEngineComponent : ComponentBase
    {
        // ---- Fields ----
        public UnitEngineClass EngineClass; // 0x50
        private Rigidbody unitRigidBody; // 0x58

        // ---- Methods ----

        // RVA: 0x2129698 Offset: 0x2129698
        public override ComponentClass get_ComponentClass()
        {
            return this.EngineClass;
        }

        // RVA: 0x21296A0 Offset: 0x21296A0
        public float get_EngineThrottle()
        {
            return this;
        }

        // RVA: 0x21296A8 Offset: 0x21296A8
        public void set_EngineThrottle(float value)
        {
            MEM32(this + 0x30) = (f0 >= 0 ? min(f0, ?) : 0);
            return;
        }

        // RVA: 0x21296C4 Offset: 0x21296C4
        public void CalculateEnergy(float deltaTime, bool ignoreAvailableCapacitorCharge, out float actualEnergyApplied, out float actualEnergyUsed)
        {
            MEM32(ignoreAvailableCapacitorCharge) = 0;
            MEM32(actualEnergyApplied) = 0;
            if (MEM32(this + 0x30) <= 0) goto L_2129804;
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                x1 = deltaTime;
                x2 = ignoreAvailableCapacitorCharge;
                x3 = actualEnergyApplied;
                x4 = actualEnergyUsed;
                goto L_2129824;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2129824;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (this.EngineClass == 0) {
                x0 = t1;
                goto L_2129824;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2129824;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this);
            if (this.EngineClass == 0) goto L_2129824;
            if (t2 <= 0) {
                f10 = ?;
                f11 = MEM32(this + 0x30);
                f12 = MEM32(this.EngineClass + 0x88);
                f13 = MEM32(this.EngineClass + 0x88);
                f14 = MEM32(t1 + 0x40C);
                f8 = t2;
                f9 = f0;
                x19 = ignoreAvailableCapacitorCharge;
                x20 = this;
                x21 = actualEnergyApplied;
                x22 = deltaTime;
                goto L_212978C;
            }
            if (MEM64(this + 0x40) == 0) goto L_2129824;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2129824;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t3 == 0) {
                x0 = t3;
                goto L_2129824;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_2129824;
            }
            f10 = ?;
            f11 = MEM32(this + 0x30);
            f12 = (MEM32(this.EngineClass + 0x88) * (? - (t2 * MEM32(MEM64(t3 + 0xC8) + 0x2C))));
            f13 = MEM32(this.EngineClass + 0x88);
            f14 = MEM32(t1 + 0x40C);
            f8 = t2;
            f9 = f0;
            x0 = t3;
            L_212978C:
            if ((deltaTime & 1) != 0) {
                f13 = (f13 * f14);
                f9 = ((f11 * (f13 * f14)) * f9);
                goto L_21297B4;
            }
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_2129824;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CapacitorCharge(MEM64(this + 0x40));
            f13 = (f13 * f14);
            f9 = (((f11 * (f13 * f14)) * f9) < 0 ? ((f11 * (f13 * f14)) * f9) : t4);
            L_21297B4:
            MEM32(actualEnergyApplied) = f9;
            MEM32(ignoreAvailableCapacitorCharge) = (f12 * (f9 / f13));
            if (f8 <= 0) goto L_2129804;
            if (MEM64(this + 0x40) == 0) goto L_2129824;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2129824;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t5 == 0) {
                x0 = t5;
                goto L_2129824;
            }
            if (MEM64(t5 + 0xC8) == 0) {
                x0 = t5;
                goto L_2129824;
            }
            MEM32(ignoreAvailableCapacitorCharge) = ((f12 * (f9 / f13)) * (f10 - (f8 * MEM32(MEM64(t5 + 0xC8) + 0x28))));
            L_2129804:
            return;
            L_2129824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129828 Offset: 0x2129828
        public float GetCurrentMaxSpeedConsideringDamage(Unit unit)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this);
            if (this.EngineClass == 0) goto L_21298BC;
            if (t1 <= 0) {
                f9 = MEM32(this.EngineClass + 0x88);
                x19 = unit;
                goto L_2129890;
            }
            if (MEM64(this + 0x40) == 0) goto L_21298BC;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_21298BC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t2 == 0) {
                x0 = t2;
                goto L_21298BC;
            }
            if (MEM64(t2 + 0xC8) == 0) {
                x0 = t2;
                goto L_21298BC;
            }
            f9 = (MEM32(this.EngineClass + 0x88) * (? - (t1 * MEM32(MEM64(t2 + 0xC8) + 0x2C))));
            x0 = t2;
            L_2129890:
            if (unit == 0) goto L_21298BC;
            if (MEM64(unit + 0xE0) == 0) goto L_21298BC;
            return x0;
            L_21298BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21298C0 Offset: 0x21298C0
        public float CalculateRelativeForceAndReduceCapacitor(bool reduceChargeEnergy, float deltaTime, bool ignoreAvailableCapacitorCharge = False)
        {
            local_8 = 0;
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.CalculateEnergy(this, (deltaTime & 1), (sp + 12), (sp + 8), x4);
            if ((reduceChargeEnergy & 1) == 0) goto L_2129910;
            if (MEM64(this + 0x40) == 0) goto L_2129920;
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CapacitorCharge(MEM64(this + 0x40));
            Pixelfactor.IP.Engine.UnitComponentHolder.set_CapacitorCharge(MEM64(this + 0x40), 0);
            L_2129910:
            return x0;
            L_2129920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129924 Offset: 0x2129924
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            if ((*(0x3B0BDE8) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_2129954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDE8) = 1;
            L_2129954:
            if (unit == 0) goto L_21299C8;
            MEM64(unit + 0x100) = this;
            IL2CPP_WRITE_BARRIER((unit + 0x100), this);
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.UpdateUnitRigidBody(this);
            MEM32(this + 0x30) = 0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x40);
                goto L_2129990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x40);
            L_2129990:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21299BC;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_21299C8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateMaxSpeed(MEM64(this + 0x40)); // tail call
            return;
            L_21299BC:
            return;
            L_21299C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129A98 Offset: 0x2129A98
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if ((*(0x3B0BDE9) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2129AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDE9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2129AD4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this + 0x40);
                goto L_2129AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this + 0x40);
            L_2129AE8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2129B0C;
            }
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_2129B34;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateMaxSpeed(MEM64(this + 0x40));
            L_2129B0C:
            if (unit == 0) goto L_2129B34;
            MEM64(unit + 0x100) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0x100), 0);
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.UpdateUnitRigidBody(this); // tail call
            return;
            L_2129B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129B38 Offset: 0x2129B38
        protected override void onUnitActive()
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.onUnitActive(this);
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.UpdateUnitRigidBody(this); // tail call
            return;
        }

        // RVA: 0x2129B50 Offset: 0x2129B50
        protected override void onUnitInactive()
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.onUnitInactive(this);
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.UpdateUnitRigidBody(this); // tail call
            return;
        }

        // RVA: 0x2129B68 Offset: 0x2129B68
        public void ApplyForce()
        {
            UnityEngine.Time.get_deltaTime();
            t1 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.CalculateRelativeForceAndReduceCapacitor(this, 1, 0, x3);
            if (t1 == 0) goto L_2129C04;
            if (*(0x3B0666E) != 0) {
                f8 = t1;
                x19 = this.unitRigidBody;
                goto L_2129BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f8 = t1;
            x19 = this.unitRigidBody;
            L_2129BC0:
            if (x19 == 0) goto L_2129C14;
            UnityEngine.Rigidbody.AddRelativeForce(x19, 1, 0); // tail call
            return;
            L_2129C04:
            return;
            L_2129C14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21299CC Offset: 0x21299CC
        private void UpdateUnitRigidBody()
        {
            if ((*(0x3B0BDEA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2129A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDEA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2129A0C:
            this.unitRigidBody = 0;
            IL2CPP_WRITE_BARRIER((this + 0x58), 0);
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x58);
                x21 = t1;
                goto L_2129A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x58);
            x21 = t1;
            L_2129A40:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2129A88;
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2129A94;
            }
            t4 = UnityEngine.Component.GetComponent<object>(t3);
            MEM64(x20) = t4;
            IL2CPP_WRITE_BARRIER(x20, t4); // tail call
            return;
            L_2129A88:
            return;
            L_2129A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129C18 Offset: 0x2129C18
        public override bool RequiresRecharge()
        {
            return 0;
        }

        // RVA: 0x2129C20 Offset: 0x2129C20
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
