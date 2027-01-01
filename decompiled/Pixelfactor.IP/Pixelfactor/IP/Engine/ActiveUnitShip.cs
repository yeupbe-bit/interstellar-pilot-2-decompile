// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1156
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveUnitShip : MonoBehaviour
    {
        // ---- Fields ----
        private float currentTurn; // 0x18
        private float desiredTurn; // 0x1C
        private Unit unit; // 0x20
        private ActiveUnit activeUnit; // 0x28

        // ---- Methods ----

        // RVA: 0x1F3457C Offset: 0x1F3457C
        public void Init()
        {
            if ((*(0x3B0AC7E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
                goto L_1F345B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
            *(0x3B0AC7E) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
            L_1F345B0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.activeUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1);
            if (MEM64((this + 0x28)) == 0) goto L_1F345F0;
            this.unit = MEM64(MEM64((this + 0x28)) + 0x70);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64((this + 0x28)) + 0x70)); // tail call
            return;
            L_1F345F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F345F4 Offset: 0x1F345F4
        private void ApplyTurn()
        {
            if (abs(this.currentTurn) <= 1) goto L_1F34720;
            t1 = UnityEngine.Time.get_deltaTime();
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F34734;
            }
            t2 = UnityEngine.Component.get_transform(this.unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F34734;
            }
            UnityEngine.Transform.get_localRotation(t2);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            t3 = UnityEngine.Quaternion.Internal_MakePositive(0);
            t4 = Pixelfactor.IP.Engine.ActiveUnitShip.get_Engine(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F34734;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F34734;
            }
            if (MEM8(t5 + 0x56C) == 0) {
                f10 = 0;
                f12 = this.currentTurn;
                f8 = t1;
                f9 = f1;
                x19 = this;
                goto L_1F346E4;
            }
            if (this.currentTurn == 0) {
                f10 = 0;
                f12 = this.currentTurn;
                f8 = t1;
                f9 = f1;
                goto L_1F346E4;
            }
            if (this.activeUnit == 0) {
                x0 = t5;
                goto L_1F34734;
            }
            if (MEM32(this.activeUnit + 0x64) <= 0) {
                f10 = 0;
                f12 = this.currentTurn;
                f8 = t1;
                f9 = f1;
                goto L_1F346E4;
            }
            t6 = Pixelfactor.IP.Engine.ActiveUnitShip.get_Engine(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F34734;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F34734;
            }
            if (MEM32(this.activeUnit + 0x64) >= 0) {
                f10 = 0;
                f12 = this.currentTurn;
                f8 = t1;
                f9 = f1;
                goto L_1F346E4;
            }
            t8 = Pixelfactor.IP.Engine.ActiveUnitShip.ApplyUnitTurnRoll(this, x1);
            f10 = t8;
            f12 = this.currentTurn;
            f8 = t1;
            f9 = f1;
            L_1F346E4:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F34734;
            }
            t9 = UnityEngine.Component.get_transform(this.unit);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F34734;
            }
            UnityEngine.Transform.set_localEulerAngles(t9, 0); // tail call
            return;
            L_1F34720:
            return;
            L_1F34734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F348AC Offset: 0x1F348AC
        private void MoveTurnToDesired()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F349BC;
            }
            if (MEM64(this.unit + 0x88) == 0) goto L_1F349BC;
            if (this.desiredTurn <= 1) goto L_1F349B0;
            t1 = UnityEngine.Time.get_deltaTime();
            if (this.currentTurn >= 0) {
                f0 = (MEM32(MEM64(this.unit + 0x88) + 0x18) * t1);
                f1 = this.currentTurn;
                f8 = (this.desiredTurn * MEM32(MEM64(this.unit + 0x88) + 0x1C));
                x19 = this;
                goto L_1F34918;
            }
            this.currentTurn = (this.currentTurn + (MEM32(MEM64(this.unit + 0x88) + 0x18) * t1));
            if ((this.currentTurn + (MEM32(MEM64(this.unit + 0x88) + 0x18) * t1)) > (this.desiredTurn * MEM32(MEM64(this.unit + 0x88) + 0x1C))) {
                f8 = (this.desiredTurn * MEM32(MEM64(this.unit + 0x88) + 0x1C));
                goto L_1F34928;
            }
            f0 = (this.currentTurn + (MEM32(MEM64(this.unit + 0x88) + 0x18) * t1));
            goto L_1F34930;
            L_1F34918:
            this.currentTurn = (f1 - f0);
            if ((f1 - f0) >= 0) {
                f0 = (f1 - f0);
                goto L_1F34930;
            }
            L_1F34928:
            this.currentTurn = f8;
            f0 = f8;
            L_1F34930:
            if (f0 != 0) goto L_1F349B0;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F349BC;
            }
            t2 = UnityEngine.Component.get_transform(this.unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F349BC;
            }
            UnityEngine.Transform.get_localRotation(t2);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F349BC;
            }
            t3 = UnityEngine.Component.get_transform(this.unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F349BC;
            }
            UnityEngine.Transform.set_localEulerAngles(t3, 0); // tail call
            return;
            L_1F349B0:
            return;
            L_1F349BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34738 Offset: 0x1F34738
        private EngineASX get_Engine()
        {
            if ((*(0x3B0AC7F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F34768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AC7F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F34768:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F34778;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F34778:
            if (*(0x3B067FB) != 0) goto L_1F34798;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F34798:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F347AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F347AC:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1F347C0 Offset: 0x1F347C0
        private float ApplyUnitTurnRoll(float currentAngleZ)
        {
            t1 = Pixelfactor.IP.Engine.ActiveUnitShip.get_Engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F348A8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F348A8;
            }
            t3 = Pixelfactor.IP.Engine.ActiveUnitShip.get_Engine(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F348A8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F348A8;
            }
            t5 = Pixelfactor.Maths.WrapValue(0, x1, x2);
            t6 = UnityEngine.Time.get_deltaTime();
            t7 = Pixelfactor.IP.Engine.ActiveUnitShip.get_Engine(x0);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F348A8;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F348A8;
            }
            return t8;
            L_1F348A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F349C0 Offset: 0x1F349C0
        private void FixedUpdate()
        {
            if ((*(0x3B0AC80) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F349F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC80) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F349F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F34A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1F34A08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F34A2C;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F34A48;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.unit);
            if ((t2 & 1) == 0) goto L_1F34A38;
            L_1F34A2C:
            return;
            L_1F34A38:
            Pixelfactor.IP.Engine.ActiveUnitShip.ApplyTurn(this); // tail call
            return;
            L_1F34A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34AD4 Offset: 0x1F34AD4
        private void Update()
        {
            if ((*(0x3B0AC81) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F34B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC81) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F34B08:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F34B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1F34B1C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F34BF0;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F34BFC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x20);
                goto L_1F34B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0x20);
            L_1F34B4C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F34BF0;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F34BFC;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.unit);
            if ((t3 & 1) != 0) goto L_1F34BF0;
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F34BFC;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t3;
                goto L_1F34BFC;
            }
            if (MEM32(MEM64(this.unit + 0xE0) + 0xE0) != 1) goto L_1F34BF0;
            Pixelfactor.IP.Engine.ActiveUnitShip.MoveTurnToDesired(this);
            if (this.unit == 0) goto L_1F34BFC;
            if (MEM64(this.unit + 0x88) == 0) goto L_1F34BFC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unit + 0x88) + 0x100);
                goto L_1F34BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.unit + 0x88) + 0x100);
            L_1F34BB8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F34BF0;
            if (this.unit == 0) {
                x0 = t4;
                goto L_1F34BFC;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t4;
                goto L_1F34BFC;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.UpdateEngineComponent(this, MEM64(MEM64(this.unit + 0x88) + 0x100)); // tail call
            return;
            L_1F34BF0:
            return;
            L_1F34BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34CF8 Offset: 0x1F34CF8
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F34D00 Offset: 0x1F34D00
        public void set_Unit(Unit value)
        {
            this.unit = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1F34D08 Offset: 0x1F34D08
        public float get_DesiredTurn()
        {
            return this;
        }

        // RVA: 0x1F34D10 Offset: 0x1F34D10
        public void set_DesiredTurn(float value)
        {
            this.desiredTurn = (f0 >= 0 ? min(f0, ?) : ?);
            return;
        }

        // RVA: 0x1F34D2C Offset: 0x1F34D2C
        public float get_CurrentTurn()
        {
            return this;
        }

        // RVA: 0x1F34D34 Offset: 0x1F34D34
        public void set_CurrentTurn(float value)
        {
            this.currentTurn = f0;
            return;
        }

        // RVA: 0x1F34D3C Offset: 0x1F34D3C
        public void RemoveForces()
        {
            if ((*(0x3B0AC82) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F34D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AC82) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F34D70:
            this.currentTurn = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.unit;
                goto L_1F34D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.unit;
            L_1F34D88:
            Pixelfactor.IP.Engine.UnitExtensions.ClearZAndXRotation(x19); // tail call
            return;
        }

        // RVA: 0x1F34C1C Offset: 0x1F34C1C
        private void UpdateEngineComponent(UnitEngineComponent unitEngine)
        {
            if ((*(0x3B0AC83) & 1) != 0) {
                x0 = this;
                x1 = unitEngine;
                x19 = unitEngine;
                x20 = this;
                goto L_1F34C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC83) = 1;
            L_1F34C50:
            if (unitEngine == 0) goto L_1F34CF4;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsPoweredAndEnergySupplied(unitEngine);
            if ((t1 & 1) == 0) goto L_1F34CE4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F34C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.unit;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F34C80:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F34CE4;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F34CF4;
            }
            if (MEM8(this.unit + 0xB1) == 0) goto L_1F34CE4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xC0);
                goto L_1F34CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.unit + 0xC0);
            L_1F34CB8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F34CE4;
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.ApplyForce(unitEngine); // tail call
            return;
            L_1F34CE4:
            return;
            L_1F34CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34D9C Offset: 0x1F34D9C
        internal void OnUnitInactive()
        {
            Pixelfactor.IP.Engine.ActiveUnitShip.RemoveForces(this); // tail call
            return;
        }

        // RVA: 0x1F34DA0 Offset: 0x1F34DA0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
