// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1155
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveUnitMoon : MonoBehaviour
    {
        // ---- Fields ----
        private Unit unit; // 0x18
        private Moon moon; // 0x20
        private bool hasInit; // 0x28
        public float OrbitsPerSeconds; // 0x2C
        private ActiveUnit activeUnit; // 0x30

        // ---- Methods ----

        // RVA: 0x1F3411C Offset: 0x1F3411C
        public void Init()
        {
            if ((*(0x3B0AC7B) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
                goto L_1F34190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Moon>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Moon expected" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit expected" /* string literal */);
            *(0x3B0AC7B) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
            L_1F34190:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.activeUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1);
            if (MEM64((this + 0x30)) == 0) goto L_1F342C0;
            this.unit = MEM64(MEM64((this + 0x30)) + 0x70);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64((this + 0x30)) + 0x70));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = MEM64((this + 0x18));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F341E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x18);
            x21 = MEM64((this + 0x18));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F341E8:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F34238;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Unit expected" /* string literal */);
                goto L_1F3421C;
            }
            x0 = typeof(UnityEngine.Debug);
            x20 = &slot("Unit expected" /* string literal */);
            L_1F34218:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F3421C:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F34238:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F342C0;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(x20));
            this.moon = t3;
            IL2CPP_WRITE_BARRIER((this + 0x20), t3);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64((this + 0x20));
                goto L_1F34278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64((this + 0x20));
            L_1F34278:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F342A4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Moon expected" /* string literal */);
                goto L_1F3421C;
            }
            x0 = MEM64(x22);
            x20 = &slot("Moon expected" /* string literal */);
            goto L_1F34218;
            L_1F342A4:
            this.hasInit = 1;
            Pixelfactor.IP.Engine.ActiveUnitMoon.Reposition(this); // tail call
            return;
            L_1F342C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F344D8 Offset: 0x1F344D8
        public Unit get_OrbitUnit()
        {
            if ((*(0x3B0AC7C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F3450C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC7C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F3450C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.moon;
                goto L_1F34520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.moon;
            L_1F34520:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F34548;
            }
            if (this.moon == 0) {
                x0 = 0;
                goto L_1F34554;
            }
            x0 = MEM64(this.moon + 0x18);
            L_1F34548:
            return x0;
            L_1F34554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34558 Offset: 0x1F34558
        private void FixedUpdate()
        {
            if (this.hasInit == 0) goto L_1F34564;
            Pixelfactor.IP.Engine.ActiveUnitMoon.Reposition(this); // tail call
            return;
            L_1F34564:
            return;
        }

        // RVA: 0x1F342C4 Offset: 0x1F342C4
        public void Reposition()
        {
            if ((*(0x3B0AC7D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F34310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC7D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F34310:
            t1 = Pixelfactor.IP.Engine.ActiveUnitMoon.get_OrbitUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F34330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F34330:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F344BC;
            t3 = Pixelfactor.IP.Engine.ActiveUnitMoon.get_OrbitUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F34364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1F34364:
            t4 = UnityEngine.Object.op_Implicit(x20);
            if ((t4 & 1) == 0) goto L_1F344BC;
            if (this.unit == 0) {
                x0 = t4;
                goto L_1F344D4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM32(this.unit + 0x48);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F34398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM32(this.unit + 0x48);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F34398:
            if (*(0x3B067FB) != 0) goto L_1F343B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F343B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F343CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F343CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F344D4;
            t5 = fmodf((float)(x20), 0x43b40000);
            t6 = fmod(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) * ((int)(this.OrbitsPerSeconds))) * *(0x2B428E8)), *(0x2B428E8));
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F344D4;
            }
            t7 = UnityEngine.Component.get_transform(this.unit);
            t8 = Pixelfactor.IP.Engine.ActiveUnitMoon.get_OrbitUnit(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F344D4;
            }
            t9 = UnityEngine.Component.get_transform(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F344D4;
            }
            UnityEngine.Transform.get_localPosition(t9);
            t10 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (this.moon == 0) {
                x0 = t10;
                goto L_1F344D4;
            }
            t11 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (t7 == 0) {
                x0 = t11;
                goto L_1F344D4;
            }
            UnityEngine.Transform.set_localPosition(t7, 0); // tail call
            return;
            L_1F344BC:
            return;
            L_1F344D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34568 Offset: 0x1F34568
        public void .ctor()
        {
            this.OrbitsPerSeconds = 0x3983;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
