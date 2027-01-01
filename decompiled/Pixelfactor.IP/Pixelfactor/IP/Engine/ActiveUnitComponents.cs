// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1151
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveUnitComponents : MonoBehaviour
    {
        // ---- Fields ----
        private List<ActiveTurret> activeTurrets; // 0x18
        private UnitComponentHolder unitComponents; // 0x20

        // ---- Methods ----

        // RVA: 0x1F33D60 Offset: 0x1F33D60
        public List<ActiveTurret> get_ActiveTurrets()
        {
            return this.activeTurrets;
        }

        // RVA: 0x1F33D68 Offset: 0x1F33D68
        public UnitComponentHolder get_UnitComponents()
        {
            return this.unitComponents;
        }

        // RVA: 0x1F33D70 Offset: 0x1F33D70
        public void set_UnitComponents(UnitComponentHolder value)
        {
            if ((*(0x3B0AC76) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F33DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC76) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F33DAC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x22 = this.unitComponents;
                goto L_1F33DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x20);
            x22 = this.unitComponents;
            L_1F33DC4:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F33E30;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F33DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F33DFC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F33E30;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F33E40;
            }
            MEM64(MEM64(x20) + 0xB0) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x20) + 0xB0), this); // tail call
            return;
            L_1F33E30:
            return;
            L_1F33E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F33E44 Offset: 0x1F33E44
        public Unit get_Unit()
        {
            if ((*(0x3B0AC77) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F33E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC77) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F33E78:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unitComponents;
                goto L_1F33E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unitComponents;
            L_1F33E8C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F33EB4;
            }
            if (this.unitComponents == 0) {
                x0 = 0;
                goto L_1F33EC0;
            }
            x0 = MEM64(this.unitComponents + 0x188);
            L_1F33EB4:
            return x0;
            L_1F33EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F33EC4 Offset: 0x1F33EC4
        private void OnDestroy()
        {
            if ((*(0x3B0AC78) & 1) != 0) {
                x19 = this;
                goto L_1F33F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC78) = 1;
            L_1F33F0C:
            if (this.activeTurrets == 0) {
                x0 = this.activeTurrets;
                goto L_1F33FB8;
            }
            x0 = this.activeTurrets;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<ActiveTurret>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F33F28:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F33FBC;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F33F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1F33F58:
            t2 = UnityEngine.Object.op_Implicit(x21);
            if ((t2 & 1) == 0) goto L_1F33FAC;
            if (this.activeTurrets == 0) {
                x0 = this.activeTurrets;
                goto L_1F33FB8;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.activeTurrets, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F33FB8;
            }
            t4 = UnityEngine.Component.get_gameObject(t3);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                goto L_1F33FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            L_1F33FA0:
            UnityEngine.Object.Destroy(x21);
            L_1F33FAC:
            if (this.activeTurrets != 0) {
                x0 = this.activeTurrets;
                x20 = (x20 + 1);
                goto L_1F33F28;
            }
            x0 = this.activeTurrets;
            L_1F33FB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F33FBC:
            return;
        }

        // RVA: 0x1F33FCC Offset: 0x1F33FCC
        public void .ctor()
        {
            if ((*(0x3B0AC79) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ActiveTurret>));
                goto L_1F3400C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ActiveTurret>));
            *(0x3B0AC79) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ActiveTurret>));
            L_1F3400C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F34050;
            System.Collections.Generic.List<object>.ctor(x0);
            this.activeTurrets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F34050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
