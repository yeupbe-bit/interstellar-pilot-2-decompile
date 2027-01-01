// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 787
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class CreateUnitVariantComponentList : ScrollList<ComponentClass>
    {
        // ---- Fields ----
        public CreateUnitVariantComponentsScreen ParentScreen; // 0xF8
        private CreateUnitVariantComponentList.ComponentItemComparer ItemComparer; // 0x100

        // ---- Methods ----

        // RVA: 0x1E8DC60 Offset: 0x1E8DC60
        public void SortItems(CreateUnitVariantComponentList.SortPriceMode sortMode, int sortDirection)
        {
            if ((*(0x3B0A5D1) & 1) != 0) {
                x0 = this;
                x1 = sortMode;
                x19 = sortMode;
                x2 = sortDirection;
                x20 = sortDirection;
                x21 = this;
                goto L_1E8DC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.Refresh()));
            *(0x3B0A5D1) = 1;
            L_1E8DC98:
            if (this.ItemComparer == 0) goto L_1E8DCC4;
            MEM32(this.ItemComparer + 0x10) = sortDirection;
            MEM32(this.ItemComparer + 0x14) = sortMode;
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this); // tail call
            return;
            L_1E8DCC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8DCC8 Offset: 0x1E8DCC8
        protected override void awake()
        {
            if ((*(0x3B0A5D2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList.ComponentItemComparer));
                goto L_1E8DD08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList.ComponentItemComparer));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.awake()));
            *(0x3B0A5D2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList.ComponentItemComparer));
            L_1E8DD08:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E8DD54;
            MEM64(x0 + 0x10) = f0;
            System.Object.ctor(x0);
            this.ItemComparer = x0;
            IL2CPP_WRITE_BARRIER((this + 0x100), x0);
            Pixelfactor.IP.UI.ScrollList<object>.awake(this); // tail call
            return;
            L_1E8DD54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8DD68 Offset: 0x1E8DD68
        protected override void OnRefreshing()
        {
            if ((*(0x3B0A5D3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.OnRefreshing()));
                goto L_1E8DE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Sort()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.OnRefreshing()));
            *(0x3B0A5D3) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.OnRefreshing()));
            L_1E8DE30:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E8E078;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E8DE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E8DE7C:
            if (*(0x3B067FB) != 0) goto L_1E8DE9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E8DE9C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E8DEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E8DEB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E8E078;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0);
                goto L_1E8E078;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ComponentClass>.Sort()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            L_1E8DF10:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E8E018;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1E8DF34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1E8DF34:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E8DF10;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1E8E068;
            }
            if (MEM8(x21 + 0x30) == 0) {
                x0 = t3;
                goto L_1E8DF10;
            }
            if (this.ParentScreen == 0) {
                x0 = t3;
                goto L_1E8E06C;
            }
            if (MEM64(this.ParentScreen + 0x100) == 0) {
                x0 = t3;
                goto L_1E8E070;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x38);
                x23 = MEM64(MEM64(this.ParentScreen + 0x100) + 0x18);
                goto L_1E8DF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x21 + 0x38);
            x23 = MEM64(MEM64(this.ParentScreen + 0x100) + 0x18);
            L_1E8DF7C:
            t4 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E8DF10;
            }
            if (this.ParentScreen == 0) {
                x0 = t4;
                goto L_1E8E074;
            }
            local_8 = 0;
            t5 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.IsComponentCompatible(MEM64(this.ParentScreen + 0xC0), MEM64(this.ParentScreen + 0x100), x21, (sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E8DF10;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t5;
                goto L_1E8E07C;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_1E8DFFC;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x21);
            goto L_1E8DF10;
            L_1E8DFFC:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_1E8DF10;
            L_1E8E018:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E8E024:
            System.Collections.Generic.List<object>.Sort(x20, this.ItemComparer);
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, x20, MEM64(MEM64(this) + 0x1F0), x3, x4, x5, x6, x7);
            return;
            L_1E8E068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8E06C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8E070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8E074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8E078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8E07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E8E0AC;
            L_1E8E0AC:
            if (x1 != 1) {
                x21 = x0;
                goto L_1E8E0E0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1E8E024;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x21 = x0;
            L_1E8E0E0:
            x22 = 0;
            goto L_1E8E0EC;
            L_1E8E0EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1E8E104;
            _Unwind_Resume(x21);
            L_1E8E104:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E8E134 Offset: 0x1E8E134
        public void .ctor()
        {
            if ((*(0x3B0A5D4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentClass>));
                goto L_1E8E174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ComponentClass>));
            *(0x3B0A5D4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentClass>));
            L_1E8E174:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>..ctor()));
                goto L_1E8E18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>..ctor()));
            L_1E8E18C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
