// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1233
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitSpawnInfo : MonoBehaviour
    {
        // ---- Fields ----
        public List<ComponentBaySpawnData> ComponentBaySpawnData; // 0x18
        public float InitialHullNormalized; // 0x20
        public float[] ShieldNormalizedValues; // 0x28
        public bool StartWithChargedComponents; // 0x30

        // ---- Methods ----

        // RVA: 0x1F65B54 Offset: 0x1F65B54
        public void Apply()
        {
            if ((*(0x3B0AE86) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
                goto L_1F65B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            *(0x3B0AE86) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            L_1F65B88:
            t1 = UnityEngine.Component.GetComponent<object>(this);
        }

        // RVA: 0x1F65BA8 Offset: 0x1F65BA8
        public void Apply(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0AE87) & 1) != 0) {
                x1 = unitComponents;
                x19 = unitComponents;
                x20 = this;
                goto L_1F65C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBaySpawnData>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBaySpawnData>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBaySpawnData>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBaySpawnData>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE87) = 1;
            L_1F65C30:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.ComponentBaySpawnData == 0) {
                x0 = this.ComponentBaySpawnData;
                goto L_1F65E40;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.ComponentBaySpawnData);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBaySpawnData>.Dispose()));
            x23 = &slot(typeof(System.Math));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBase>()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBaySpawnData>.MoveNext()));
            L_1F65C8C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F65D1C;
            }
            if (x27 == 0) {
                x0 = t2;
                goto L_1F65C8C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x27 + 0x18);
                goto L_1F65CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x27 + 0x18);
            L_1F65CB8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F65C8C;
            }
            if (MEM64(x27 + 0x18) == 0) {
                x0 = t3;
                goto L_1F65E64;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x27 + 0x18) + 0x38);
                goto L_1F65CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(x27 + 0x18) + 0x38);
            L_1F65CE8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F65C8C;
            }
            if (MEM64(x27 + 0x18) == 0) {
                x0 = t4;
                goto L_1F65E6C;
            }
            if (MEM64(MEM64(x27 + 0x18) + 0x38) == 0) {
                x0 = MEM64(MEM64(x27 + 0x18) + 0x38);
                goto L_1F65E74;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(MEM64(MEM64(x27 + 0x18) + 0x38), 0);
            goto L_1F65C8C;
            L_1F65D1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F65D28:
            if (unitComponents == 0) goto L_1F65E40;
            if (MEM64(unitComponents + 0x188) == 0) goto L_1F65E40;
            if (MEM64(MEM64(unitComponents + 0x188) + 0x90) == 0) goto L_1F65E40;
            MEM32(MEM64(MEM64(unitComponents + 0x188) + 0x90) + 0x38) = (this.InitialHullNormalized * MEM32(MEM64(MEM64(unitComponents + 0x188) + 0x90) + 0x3C));
            if (this.StartWithChargedComponents == 0) goto L_1F65DA8;
            t5 = UnityEngine.Component.GetComponentsInChildren<object>(unitComponents, 1);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F65E40;
            }
            if (MEM32(t5 + 0x18) < 1) goto L_1F65DA8;
            x0 = t5;
            x21 = t5;
            x22 = 0;
            x8 = MEM32(t5 + 0x18);
            L_1F65D7C:
            if (x22 >= x8) goto L_1F65E60;
            if (MEM64((x21 + x22) + 0x20) == 0) {
                x0 = MEM64((x21 + x22) + 0x20);
                goto L_1F65E40;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(MEM64((x21 + x22) + 0x20));
            if ((x22 + 1) < MEM32(x21 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_1F65D7C;
            }
            L_1F65DA8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(unitComponents + 0x158);
                goto L_1F65DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(unitComponents + 0x158);
            L_1F65DBC:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1F65E44;
            if (this.ShieldNormalizedValues == 0) goto L_1F65E44;
            x21 = 0;
            x22 = this.ShieldNormalizedValues;
            L_1F65DDC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F65DEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F65DEC:
            t7 = System.Math.Min(6, MEM32(x22 + 0x18));
            if (x21 >= t7) goto L_1F65E44;
            if (this.ShieldNormalizedValues == 0) {
                x0 = t7;
                goto L_1F65E40;
            }
            if (x21 >= MEM32(this.ShieldNormalizedValues + 0x18)) {
                x0 = t7;
                goto L_1F65E60;
            }
            if (MEM64(unitComponents + 0x158) == 0) {
                x0 = MEM64(unitComponents + 0x158);
                goto L_1F65E40;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(MEM64(unitComponents + 0x158), x21, 0);
            if (this.ShieldNormalizedValues != 0) {
                x21 = (x21 + 1);
                x22 = this.ShieldNormalizedValues;
                goto L_1F65DDC;
            }
            L_1F65E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F65E44:
            return;
            L_1F65E60:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F65E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F65E6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F65E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x26 = x22;
            goto L_1F65EA0;
            L_1F65EA0:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F65ED4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_1F65D28;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x21 = x0;
            L_1F65ED4:
            x22 = 0;
            goto L_1F65EE0;
            L_1F65EE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1F65EF8;
            _Unwind_Resume(x21);
            L_1F65EF8:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F65F04 Offset: 0x1F65F04
        public void .ctor()
        {
            if ((*(0x3B0AE88) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ComponentBaySpawnData>));
                goto L_1F65F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBaySpawnData>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentBaySpawnData>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            *(0x3B0AE88) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ComponentBaySpawnData>));
            L_1F65F50:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F65FC8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ComponentBaySpawnData = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.InitialHullNormalized = 0x3f800000;
            il2cpp_helper_0xB0E9F0(typeof(float[]));
            this.ShieldNormalizedValues = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.StartWithChargedComponents = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F65FC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
