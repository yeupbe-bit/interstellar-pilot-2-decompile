// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2159
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class UnitEngineClass : ComponentClass
    {
        // ---- Fields ----
        private const float costPower = 3.3;
        private const float costPowerMinRef = 5;
        private const float costPricePerUnitOfPower = 1200;
        private const float costMin = 750;
        public float EnginePower; // 0x88

        // ---- Methods ----

        // RVA: 0x2129354 Offset: 0x2129354
        public static float CalculateMaxSpeed(float enginePower, float drag, float mass)
        {
            return enginePower;
        }

        // RVA: 0x2129360 Offset: 0x2129360
        public override string GetFriendlyName()
        {
            if ((*(0x3B0BDE5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.ShipHullType));
                x21 = &slot("{0} Engine {1:0.0}" /* string literal */);
                x22 = &slot(typeof(float));
                goto L_21293C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0} Engine {1:0.0}" /* string literal */);
            *(0x3B0BDE5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ShipHullType));
            x21 = &slot("{0} Engine {1:0.0}" /* string literal */);
            x22 = &slot(typeof(float));
            L_21293C4:
            local_c = MEM32(this + 0x70);
            il2cpp_helper_0xB0EA88(MEM64(x20));
            local_8 = this.EnginePower;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0, x0);
            return t1;
        }

        // RVA: 0x212941C Offset: 0x212941C
        public float GetMaxEnergyUsage(GameSettings gameSettings)
        {
            if (gameSettings == 0) {
                x0 = this;
                x1 = gameSettings;
                goto L_2129438;
            }
            return this;
            L_2129438:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x212943C Offset: 0x212943C
        public float GetCurrentMaxSpeed(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_2129468;
            }
            if (MEM64(unit + 0xE0) == 0) goto L_2129468;
            return this;
            L_2129468:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x212946C Offset: 0x212946C
        public float GetDefaultMaxSpeed(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_2129498;
            }
            if (MEM64(unitClass + 0xC8) == 0) goto L_2129498;
            return this;
            L_2129498:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x212949C Offset: 0x212949C
        public float CalculateMaxSpeed(Rigidbody r)
        {
            if ((*(0x3B0BDE6) & 1) != 0) {
                x1 = r;
                x19 = r;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21294DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDE6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21294DC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21294EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21294EC:
            t1 = UnityEngine.Object.op_Inequality(r, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2129530;
            }
            if (r == 0) {
                x0 = t1;
                goto L_2129544;
            }
            t2 = UnityEngine.Rigidbody.get_drag(r);
            t3 = UnityEngine.Rigidbody.get_mass(r);
            L_2129530:
            return x0;
            L_2129544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129548 Offset: 0x2129548
        public float CalculateMaxSpeed(float drag, float mass)
        {
            return this;
        }

        // RVA: 0x2129558 Offset: 0x2129558
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDE7) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_2129588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<UnitEngineComponent>()));
            *(0x3B0BDE7) = 1;
            L_2129588:
            if (target == 0) goto L_21295C4;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_21295C4;
            }
            MEM64(t1 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x50), this);
            return t1;
            L_21295C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21295C8 Offset: 0x21295C8
        protected override int CalculateCost()
        {
            t1 = powf(((this.EnginePower * ?) + ?), *(0x2B44DFC));
            if (*(0x3B0729D) != 0) {
                f8 = (t1 + ((((this.EnginePower * ?) + ?) * 0x44960000) + *(0x2B44E00)));
                f9 = ?;
                x19 = MEM32(this + 0x70);
                goto L_212963C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (t1 + ((((this.EnginePower * ?) + ?) * 0x44960000) + *(0x2B44E00)));
            f9 = ?;
            x19 = MEM32(this + 0x70);
            L_212963C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 / f9);
                goto L_2129658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 / f9);
            L_2129658:
            return ((((int)(f8)) == 0x7f800000 ? -0x80000000 : (x8 * 0x19)) + (x19 * 0x190));
        }

        // RVA: 0x2129694 Offset: 0x2129694
        public void .ctor()
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentClass.ctor(this); // tail call
            return;
        }
    }
}
