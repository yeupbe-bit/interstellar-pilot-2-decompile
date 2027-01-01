// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1190
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitCargoLoadout : MonoBehaviour
    {
        // ---- Fields ----
        public bool IgnoreBayCapacity; // 0x18
        public List<UnitCargoLoadoutItem> Items; // 0x20
        public float Capacity; // 0x28

        // ---- Methods ----

        // RVA: 0x1F48248 Offset: 0x1F48248
        public void ApplyRandomQuantity(Unit unit, float minRandomQuantityPercentage = 1, float maxRandomQuantityPercentage = 1)
        {
            if ((*(0x3B0AD4C) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = unit;
                x19 = this;
                x2 = minRandomQuantityPercentage;
                x20 = unit;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = maxRandomQuantityPercentage;
                goto L_1F482F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Not attached to a gameobject with a unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Not attached to a unit with a cargo bay" /* string literal */);
            *(0x3B0AD4C) = 1;
            f8 = f1;
            f9 = f0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F482F8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F48310;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F48310:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F48474;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1F484A0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F48350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1F48350:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F48500;
            if (this.Items == 0) {
                x0 = this.Items;
                goto L_1F484A0;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(this.Items);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x21 = &slot(typeof(System.Math));
            x24 = -0x80000000;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            x27 = 0x3b07000;
            x28 = 1;
            L_1F483B0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F48480;
            }
            if (x23 == 0) {
                x0 = t5;
                goto L_1F48498;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x23 + 0x10);
                goto L_1F483DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x23 + 0x10);
            L_1F483DC:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F483B0;
            }
            t7 = UnityEngine.Random.Range(0, x1);
            if (MEM8(x27 + 0x29D) != 0) {
                f10 = t7;
                x22 = MEM32(x23 + 0x18);
                goto L_1F4841C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0x29D) = x28;
            f10 = t7;
            x22 = MEM32(x23 + 0x18);
            L_1F4841C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F4842C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F4842C:
            if ((((int)((f10 * (float)(x22)))) == x29 ? x24 : x8) < 1) goto L_1F483B0;
            t8 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F4849C;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t8, MEM64(x23 + 0x10), (((int)((f10 * (float)(x22)))) == x29 ? x24 : x8), this.IgnoreBayCapacity);
            x0 = t9;
            goto L_1F483B0;
            L_1F48474:
            x8 = &slot("{0}: Not attached to a gameobject with a unit" /* string literal */);
            goto L_1F48508;
            L_1F48480:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F4853C;
            L_1F48498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4849C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F484A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F484C4;
            L_1F484C4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F48564;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) != 0) {
                x21 = MEM64(t10);
                goto L_1F4856C;
            }
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1F48500:
            x8 = &slot("{0}: Not attached to a unit with a cargo bay" /* string literal */);
            L_1F48508:
            t12 = System.String.Format(MEM64(x8), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t12;
                goto L_1F48530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t12;
            L_1F48530:
            UnityEngine.Debug.LogWarning(x19);
            L_1F4853C:
            return;
            L_1F48564:
            x21 = 0;
            goto L_1F48578;
            L_1F4856C:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_1F48578:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F48598;
            _Unwind_Resume(x20);
            L_1F48598:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F485A4 Offset: 0x1F485A4
        public void Apply(Unit unit)
        {
            if ((*(0x3B0AD4D) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F48640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Not attached to a gameobject with a unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Not attached to a unit with a cargo bay" /* string literal */);
            *(0x3B0AD4D) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F48640:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F48658;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F48658:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F48758;
            }
            if (unit == 0) {
                x0 = t1;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F4877C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F48698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1F48698:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F487C4;
            if (this.Items == 0) {
                x0 = this.Items;
                goto L_1F4877C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(this.Items);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            L_1F486E8:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F48764;
            }
            if (x26 == 0) {
                x0 = t5;
                goto L_1F48774;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x26 + 0x10);
                goto L_1F48714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x26 + 0x10);
            L_1F48714:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F486E8;
            }
            if (MEM32(x26 + 0x18) < 1) {
                x0 = t6;
                goto L_1F486E8;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F48778;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t7, MEM64(x26 + 0x10), MEM32(x26 + 0x18), this.IgnoreBayCapacity);
            x0 = t8;
            goto L_1F486E8;
            L_1F48758:
            x8 = &slot("{0}: Not attached to a gameobject with a unit" /* string literal */);
            goto L_1F487CC;
            L_1F48764:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F48800;
            L_1F48774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F48778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4877C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F48798;
            L_1F48798:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F4881C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) != 0) {
                x21 = MEM64(t9);
                goto L_1F48824;
            }
            L_1F487C4:
            x8 = &slot("{0}: Not attached to a unit with a cargo bay" /* string literal */);
            L_1F487CC:
            t11 = System.String.Format(MEM64(x8), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t11;
                goto L_1F487F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t11;
            L_1F487F4:
            UnityEngine.Debug.LogWarning(x19);
            L_1F48800:
            return;
            L_1F4881C:
            x21 = 0;
            goto L_1F48830;
            L_1F48824:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_1F48830:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F48848;
            _Unwind_Resume(x20);
            L_1F48848:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F48854 Offset: 0x1F48854
        private void OnValidate()
        {
            if ((*(0x3B0AD4E) & 1) != 0) {
                x19 = this;
                goto L_1F488BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD4E) = 1;
            L_1F488BC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            this.Capacity = 0;
            if (this.Items == 0) {
                x0 = this.Items;
                goto L_1F4898C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Items);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F488FC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F48964;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1F488FC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x10);
                goto L_1F48928;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0x10);
            L_1F48928:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F488FC;
            }
            if (MEM64(x24 + 0x10) == 0) {
                x0 = t3;
                goto L_1F48988;
            }
            this.Capacity = (this.Capacity + (MEM32(MEM64(x24 + 0x10) + 0x64) * (float)(MEM32(x24 + 0x18))));
            x0 = t3;
            goto L_1F488FC;
            L_1F48964:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F48970:
            return;
            L_1F48988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4898C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F4899C;
            L_1F4899C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F489D0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F48970;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F489D0:
            x20 = 0;
            goto L_1F489DC;
            L_1F489DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F489F4;
            _Unwind_Resume(x19);
            L_1F489F4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F48A00 Offset: 0x1F48A00
        public void .ctor()
        {
            if ((*(0x3B0AD4F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UnitCargoLoadoutItem>));
                goto L_1F48A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitCargoLoadoutItem>));
            *(0x3B0AD4F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitCargoLoadoutItem>));
            L_1F48A40:
            this.IgnoreBayCapacity = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F48A8C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F48A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
