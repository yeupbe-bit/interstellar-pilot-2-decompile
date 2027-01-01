// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2190
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class UnitGasCloud : MonoBehaviour
    {
        // ---- Fields ----
        public GasCloudClass GasCloudClass; // 0x18
        private Unit unit; // 0x20

        // ---- Methods ----

        // RVA: 0x2132C80 Offset: 0x2132C80
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x2132C88 Offset: 0x2132C88
        public void set_Unit(Unit value)
        {
            this.unit = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2132C90 Offset: 0x2132C90
        public void ApplyRadius()
        {
            if ((*(0x3B0BE34) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2132CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<SphereCollider>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting to have sphere collider" /* string literal */);
            *(0x3B0BE34) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2132CEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_2132D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_2132D00:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<SphereCollider>()));
                goto L_2132D24;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitGasCloud.Init(this);
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<SphereCollider>()));
            L_2132D24:
            t2 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_2132D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_2132D48:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2132D8C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Expecting to have sphere collider" /* string literal */);
                goto L_2132D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Expecting to have sphere collider" /* string literal */);
            L_2132D7C:
            UnityEngine.Debug.LogError(MEM64(x21), this);
            L_2132D8C:
            if (this.unit == 0) goto L_2132DB4;
            if (x20 == 0) goto L_2132DB4;
            UnityEngine.SphereCollider.set_radius(x20, 0); // tail call
            return;
            L_2132DB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2132DB8 Offset: 0x2132DB8
        public void Init()
        {
            if ((*(0x3B0BE35) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2132DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE35) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2132DFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.unit;
                goto L_2132E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x20);
            x21 = this.unit;
            L_2132E14:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_2132E58;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.unit = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_2132E58:
            return;
        }

        // RVA: 0x2132E68 Offset: 0x2132E68
        private void OnTriggerEnter(Collider other)
        {
            if ((*(0x3B0BE36) & 1) != 0) {
                x0 = this;
                x1 = other;
                x19 = this;
                x20 = other;
                goto L_2132EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unit {0} entered gas cloud {1}" /* string literal */);
            *(0x3B0BE36) = 1;
            L_2132EC0:
            if (other == 0) goto L_2132FDC;
            t1 = UnityEngine.Component.GetComponent<object>(other);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2132EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2132EF8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2132FCC;
            if (x20 == 0) {
                x0 = t2;
                goto L_2132FDC;
            }
            if (this.unit == 0) {
                x0 = t2;
                goto L_2132FDC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                x22 = MEM64(this.unit + 0x20);
                goto L_2132F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x20);
            x22 = MEM64(this.unit + 0x20);
            L_2132F30:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_2132FCC;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2132F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2132F5C:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_2132FB0;
            t5 = System.String.Format("Unit {0} entered gas cloud {1}" /* string literal */, x20, this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t5;
                goto L_2132F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t5;
            L_2132F9C:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 2);
            L_2132FB0:
            Pixelfactor.IP.Engine.Unit.ChangeGasCloud(x20, this); // tail call
            return;
            L_2132FCC:
            return;
            L_2132FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2132FE0 Offset: 0x2132FE0
        private void OnTriggerExit(Collider other)
        {
            if ((*(0x3B0BE37) & 1) != 0) {
                x0 = this;
                x1 = other;
                x19 = this;
                x20 = other;
                goto L_2133034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unit {0} exited gas cloud {1}" /* string literal */);
            *(0x3B0BE37) = 1;
            L_2133034:
            if (other == 0) goto L_213313C;
            t1 = UnityEngine.Component.GetComponent<object>(other);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_213306C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_213306C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2133130;
            if (x20 == 0) {
                x0 = t2;
                goto L_213313C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x58);
                goto L_2133098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x58);
            L_2133098:
            t3 = UnityEngine.Object.op_Equality(x21, this);
            if ((t3 & 1) == 0) goto L_2133130;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_21330C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_21330C4:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_2133118;
            t5 = System.String.Format("Unit {0} exited gas cloud {1}" /* string literal */, x20, this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t5;
                goto L_2133104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t5;
            L_2133104:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 2);
            L_2133118:
            Pixelfactor.IP.Engine.Unit.ChangeGasCloud(x20, 0); // tail call
            return;
            L_2133130:
            return;
            L_213313C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133140 Offset: 0x2133140
        public float GetDetectionRangeMultiplier()
        {
            if (this.GasCloudClass == 0) {
                x0 = this;
                goto L_2133158;
            }
            return this;
            L_2133158:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x213315C Offset: 0x213315C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
