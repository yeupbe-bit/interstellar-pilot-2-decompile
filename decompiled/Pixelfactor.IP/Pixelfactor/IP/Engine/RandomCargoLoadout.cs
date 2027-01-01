// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1415
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class RandomCargoLoadout : MonoBehaviour
    {
        // ---- Fields ----
        public bool IgnoreCargoSpace; // 0x18
        public int MaxQuantity; // 0x1C
        public int MinQuantity; // 0x20
        public float QuantityPower; // 0x24

        // ---- Methods ----

        // RVA: 0x1FE39A0 Offset: 0x1FE39A0
        private void Start()
        {
            if ((*(0x3B0B353) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE3A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("RandomCargoLoadout Not attached to a unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("RandomCargoLoadout: Adding {0} of \"{1}\"" /* string literal */);
            *(0x3B0B353) = 1;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE3A68:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FE3A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1FE3A94:
            if (*(0x3B067FB) != 0) goto L_1FE3AB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FE3AB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FE3AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FE3AD0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FE3AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1FE3AEC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1FE3C9C;
            }
            if (x21 == 0) {
                x0 = t2;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1FE3C40;
            }
            if (MEM64(x21 + 0x360) == 0) {
                x0 = MEM64(x21 + 0x360);
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1FE3C40;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x360));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = -0x80000000;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x27 = &slot(typeof(int));
            x28 = &slot("RandomCargoLoadout: Adding {0} of \"{1}\"" /* string literal */);
            L_1FE3B58:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FE3C1C;
            }
            UnityEngine.Random.get_value();
            t5 = powf(f0, this.QuantityPower);
            local_8 = (((t5 * (float)((this.MaxQuantity - this.MinQuantity))) == x29 ? x25 : ((int)((t5 * (float)((this.MaxQuantity - this.MinQuantity)))))) + this.MinQuantity);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            if (x21 == 0) {
                x1 = x0;
                goto L_1FE3C34;
            }
            t6 = System.String.Format(MEM64(x28), x0, MEM64(x21 + 0x30));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = (((t5 * (float)((this.MaxQuantity - this.MinQuantity))) == x29 ? x25 : ((int)((t5 * (float)((this.MaxQuantity - this.MinQuantity)))))) + this.MinQuantity);
                x23 = t6;
                goto L_1FE3BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = (((t5 * (float)((this.MaxQuantity - this.MinQuantity))) == x29 ? x25 : ((int)((t5 * (float)((this.MaxQuantity - this.MinQuantity)))))) + this.MinQuantity);
            x23 = t6;
            L_1FE3BE0:
            UnityEngine.Debug.Log(x23, this);
            if (x20 == 0) goto L_1FE3C38;
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FE3C3C;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t7, x21, x22, this.IgnoreCargoSpace);
            x0 = t8;
            goto L_1FE3B58;
            L_1FE3C1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1FE3CC4;
            L_1FE3C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE3C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE3C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE3C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE3C64;
            L_1FE3C64:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FE3CE4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) != 0) {
                x21 = MEM64(t9);
                goto L_1FE3CEC;
            }
            L_1FE3C9C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = &slot("RandomCargoLoadout Not attached to a unit" /* string literal */);
                goto L_1FE3CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = &slot("RandomCargoLoadout Not attached to a unit" /* string literal */);
            L_1FE3CB4:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            L_1FE3CC4:
            return;
            L_1FE3CE4:
            x21 = 0;
            goto L_1FE3CF8;
            L_1FE3CEC:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_1FE3CF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FE3D18;
            _Unwind_Resume(x20);
            L_1FE3D18:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE3D24 Offset: 0x1FE3D24
        public void .ctor()
        {
            this.IgnoreCargoSpace = 1;
            this.MaxQuantity = *(0x2B43168);
            this.QuantityPower = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
