// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CustomUnitVariants
// TypeDefIndex: 2112
// ============================================================================
namespace Pixelfactor.IP.Engine.CustomUnitVariants
{
    public class CustomUnitVariant
    {
        // ---- Fields ----
        private string <Name>k__BackingField; // 0x10
        private string <Description>k__BackingField; // 0x18
        private UnitClass <UnitClass>k__BackingField; // 0x20
        private List<CustomUnitVariantBayMod> <BayMods>k__BackingField; // 0x28
        private List<CargoBayItem> <CargoItems>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x2118784 Offset: 0x2118784
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x211878C Offset: 0x211878C
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2118794 Offset: 0x2118794
        public string get_FullName()
        {
            if ((*(0x3B0BD2B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21187D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0BD2B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21187D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<UnitClass>k__BackingField;
                goto L_21187E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<UnitClass>k__BackingField;
            L_21187E8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_211882C;
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = this.<UnitClass>k__BackingField;
                goto L_211883C;
            }
            Pixelfactor.IP.Engine.UnitClass.GetSeriesName(this.<UnitClass>k__BackingField);
            return System.String.Concat(x0, "-" /* string literal */, this.<Name>k__BackingField); // tail call
            L_211882C:
            return this.<Name>k__BackingField;
            L_211883C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2118840 Offset: 0x2118840
        public string get_Description()
        {
            return this.<Description>k__BackingField;
        }

        // RVA: 0x2118848 Offset: 0x2118848
        public void set_Description(string value)
        {
            this.<Description>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2118850 Offset: 0x2118850
        public UnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x2118858 Offset: 0x2118858
        public void set_UnitClass(UnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2118860 Offset: 0x2118860
        public List<CustomUnitVariantBayMod> get_BayMods()
        {
            return this.<BayMods>k__BackingField;
        }

        // RVA: 0x2118868 Offset: 0x2118868
        public void set_BayMods(List<CustomUnitVariantBayMod> value)
        {
            this.<BayMods>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2118870 Offset: 0x2118870
        public List<CargoBayItem> get_CargoItems()
        {
            return this.<CargoItems>k__BackingField;
        }

        // RVA: 0x2118878 Offset: 0x2118878
        public void set_CargoItems(List<CargoBayItem> value)
        {
            this.<CargoItems>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x2118880 Offset: 0x2118880
        public float GetCargoUsage()
        {
            if ((*(0x3B0BD2C) & 1) != 0) {
                x19 = this;
                goto L_21188D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            *(0x3B0BD2C) = 1;
            L_21188D8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.<CargoItems>k__BackingField == 0) {
                x0 = this.<CargoItems>k__BackingField;
                goto L_2118960;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.<CargoItems>k__BackingField);
            f8 = 0;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            L_2118910:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2118938;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_211895C;
            }
            t3 = Pixelfactor.IP.Engine.CargoBayItem.get_Load(0);
            f8 = (f8 + t3);
            goto L_2118910;
            L_2118938:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2118944:
            return x0;
            L_211895C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2118960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211896C;
            L_211896C:
            if (x1 != 1) {
                x19 = x0;
                goto L_21189A8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_2118944;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_21189A8:
            x20 = 0;
            goto L_21189B4;
            L_21189B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21189D4;
            _Unwind_Resume(x19);
            L_21189D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21189E0 Offset: 0x21189E0
        public float GetCargoCapacity()
        {
            if ((*(0x3B0BD2D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2118A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            *(0x3B0BD2D) = 1;
            L_2118A0C:
            if (this.<UnitClass>k__BackingField == 0) goto L_2118A40;
            if (MEM64(this.<UnitClass>k__BackingField + 0xC8) == 0) {
                x0 = MEM64(this.<UnitClass>k__BackingField + 0xC8);
                goto L_2118A40;
            }
            t1 = UnityEngine.Component.GetComponent<object>(MEM64(this.<UnitClass>k__BackingField + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_2118A40;
            }
            return t1;
            L_2118A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2118A44 Offset: 0x2118A44
        public float GetAvailableCargoCapacity()
        {
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.GetCargoCapacity(this);
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.GetCargoUsage(this);
            return x0;
        }

        // RVA: 0x2118A70 Offset: 0x2118A70
        public CustomUnitVariant Clone()
        {
            if ((*(0x3B0BD2E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
                x20 = this;
                goto L_2118B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.GetEnumerator()));
            *(0x3B0BD2E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            L_2118B30:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2118D64;
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.ctor(x0);
            MEM64(x0 + 0x20) = this.<UnitClass>k__BackingField;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this.<UnitClass>k__BackingField);
            MEM64(x0 + 0x10) = this.<Name>k__BackingField;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this.<Name>k__BackingField);
            MEM64(x0 + 0x18) = this.<Description>k__BackingField;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.<Description>k__BackingField);
            if (this.<BayMods>k__BackingField == 0) {
                x0 = this.<BayMods>k__BackingField;
                x19 = x0;
                goto L_2118D64;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.<BayMods>k__BackingField);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.Dispose()));
            x28 = &slot(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add()));
            L_2118BE8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2118C68;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_2118D4C;
            }
            t3 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod.Clone(local_18);
            if (MEM64(x19 + 0x28) == 0) {
                x0 = t3;
                x1 = t3;
                goto L_2118D50;
            }
            MEM32(MEM64(x19 + 0x28) + 0x1C) = (MEM32(MEM64(x19 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x28) + 0x10) == 0) {
                x0 = t3;
                x1 = t3;
                goto L_2118D54;
            }
            if (MEM64(MEM64(x19 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x28) + 0x10) + 0x18)) {
                x1 = t3;
                x21 = MEM64(x19 + 0x28);
                x9 = MEM64(x28);
                goto L_2118C50;
            }
            MEM32(MEM64(x19 + 0x28) + 0x18) = (MEM64(MEM64(x19 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x28) + 0x10) + MEM64(MEM64(x19 + 0x28) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x28) + 0x10) + MEM64(MEM64(x19 + 0x28) + 0x18)) + 0x20), t3);
            goto L_2118BE8;
            L_2118C50:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            goto L_2118BE8;
            L_2118C68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2118C74:
            if (this.<CargoItems>k__BackingField == 0) {
                x0 = this.<CargoItems>k__BackingField;
                goto L_2118D64;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(this.<CargoItems>k__BackingField);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_2118C98:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2118D1C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_2118D5C;
            }
            t6 = Pixelfactor.IP.Engine.CargoBayItem.Clone(local_18);
            if (MEM64(x19 + 0x30) == 0) {
                x0 = t6;
                x1 = t6;
                goto L_2118D60;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = t6;
                x1 = t6;
                goto L_2118D58;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x1 = t6;
                x20 = MEM64(x19 + 0x30);
                x9 = MEM64(x25);
                goto L_2118D04;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20), t6);
            goto L_2118C98;
            L_2118D04:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            goto L_2118C98;
            L_2118D1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2118D28:
            return x19;
            L_2118D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2118D50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2118D54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2118D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2118D5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2118D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2118D64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2118D80;
            L_2118D80:
            if (x1 != 1) {
                x21 = x0;
                goto L_2118DB4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_2118D28;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x21 = x0;
            L_2118DB4:
            x20 = 0;
            goto L_2118DC0;
            L_2118DC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 == 0) goto L_2118E28;
            il2cpp_helper_0xAF5570(x20);
            if (x1 != 1) {
                x21 = x0;
                goto L_2118E0C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) {
                x22 = MEM64(t9);
                goto L_2118C74;
            }
            il2cpp_helper_0xAF5570(MEM64(t9));
            x21 = x0;
            L_2118E0C:
            x22 = 0;
            goto L_2118E18;
            L_2118E18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_2118E30;
            L_2118E28:
            _Unwind_Resume(x21);
            L_2118E30:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2118FC8 Offset: 0x2118FC8
        public bool IsValid()
        {
            if ((*(0x3B0BD2F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2118FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD2F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2118FFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<UnitClass>k__BackingField;
                goto L_2119010;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<UnitClass>k__BackingField;
            L_2119010:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_211904C;
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = t1;
                goto L_211905C;
            }
            if ((MEM32(this.<UnitClass>k__BackingField + 0xE0) - 1) > 1) goto L_211904C;
            x0 = (MEM8(this.<UnitClass>k__BackingField + 0xA8) != 0 ? 1 : 0);
            goto L_2119050;
            L_211904C:
            x0 = 0;
            L_2119050:
            return x0;
            L_211905C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119060 Offset: 0x2119060
        public override bool Equals(object obj)
        {
            if ((*(0x3B0BD30) & 1) != 0) {
                x0 = this;
                x1 = obj;
                x19 = this;
                x20 = obj;
                goto L_21190A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD30) = 1;
            L_21190A0:
            if (obj == 0) goto L_2119130;
            if (MEM8(MEM64(obj) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) + 0x12C)) goto L_2119130;
            if (MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant)) goto L_2119130;
            if ((MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) ? obj : 0) == 0) goto L_2119144;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64((MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) ? obj : 0) + 0x20);
                x21 = this.<UnitClass>k__BackingField;
                x22 = (MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) ? obj : 0);
                goto L_2119100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64((MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) ? obj : 0) + 0x20);
            x21 = this.<UnitClass>k__BackingField;
            x22 = (MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant) ? obj : 0);
            L_2119100:
            t1 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t1 & 1) == 0) goto L_2119130;
            return System.String.op_Equality(MEM64(x22 + 0x10), this.<Name>k__BackingField); // tail call
            L_2119130:
            return 0;
            L_2119144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119148 Offset: 0x2119148
        public override int GetHashCode()
        {
            if ((*(0x3B0BD31) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2119194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.HashCode.Combine<int, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.HashCode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD31) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2119194:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<UnitClass>k__BackingField;
                goto L_21191A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<UnitClass>k__BackingField;
            L_21191A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21191CC;
            }
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = t1;
                goto L_2119224;
            }
            x0 = t1;
            x20 = MEM32(this.<UnitClass>k__BackingField + 0xC4);
            goto L_21191D0;
            L_21191CC:
            x20 = -1;
            L_21191D0:
            if (this.<Name>k__BackingField == 0) goto L_21191E8;
            if (this.<UnitClass>k__BackingField == 0) goto L_2119224;
            x19 = MEM32(this.<UnitClass>k__BackingField + 0xC4);
            goto L_21191EC;
            L_21191E8:
            x19 = -1;
            L_21191EC:
            if (MEM32(typeof(System.HashCode) + 0xE0) != 0) {
                x21 = &slot(methodof(System.HashCode.Combine<int, int>()));
                goto L_211920C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.HashCode));
            x21 = &slot(methodof(System.HashCode.Combine<int, int>()));
            L_211920C:
            return System.HashCode.Combine<int, int>(x20, x19); // tail call
            L_2119224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2118E3C Offset: 0x2118E3C
        public void .ctor()
        {
            if ((*(0x3B0BD32) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariantBayMod>));
                x21 = &slot("" /* string literal */);
                goto L_2118EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CustomUnitVariantBayMod>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0BD32) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariantBayMod>));
            x21 = &slot("" /* string literal */);
            L_2118EAC:
            this.<Name>k__BackingField = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x10), MEM64(x21));
            this.<Description>k__BackingField = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x21));
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2118F4C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<BayMods>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CargoBayItem>));
            if (x0 == 0) goto L_2118F4C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<CargoItems>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2118F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
