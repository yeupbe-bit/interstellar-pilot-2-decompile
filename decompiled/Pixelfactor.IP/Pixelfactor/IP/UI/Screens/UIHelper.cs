// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 366
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public static class UIHelper
    {
        // ---- Methods ----

        // RVA: 0x217683C Offset: 0x217683C
        public static CargoBayItem[] GetCargoItems(CargoBayComponent cargoBayComponent)
        {
            if ((*(0x3B0C0EF) & 1) != 0) {
                x0 = cargoBayComponent;
                x19 = cargoBayComponent;
                goto L_217689C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoBayItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<CargoBayItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UIHelper.<>c.<GetCargoItems>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
            *(0x3B0C0EF) = 1;
            L_217689C:
            if (cargoBayComponent == 0) goto L_2176970;
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCargoItems(cargoBayComponent);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c);
                goto L_21768D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c);
            L_21768D0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_217693C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<CargoBayItem, float>));
                goto L_21768F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<CargoBayItem, float>));
            x8 = MEM64(x22);
            L_21768F8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2176970;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UIHelper.<>c.<GetCargoItems>b__0_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_217693C:
            System.Linq.Enumerable.OrderByDescending<object, float>(x19, x20);
            return System.Linq.Enumerable.ToArray<object>(x0); // tail call
            L_2176970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2176974 Offset: 0x2176974
        public static CargoBayItem[] GetCargoItems(Fleet fleet)
        {
            if ((*(0x3B0C0F0) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.Dictionary<int, CargoBayItem>));
                x20 = fleet;
                goto L_2176A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoBayItem>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoBayItem>.get_Values()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoBayItem>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoBayItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<CargoBayItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UIHelper.<>c.<GetCargoItems>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
            *(0x3B0C0F0) = 1;
            x19 = &slot(typeof(System.Collections.Generic.Dictionary<int, CargoBayItem>));
            L_2176A70:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2176D3C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            if (fleet == 0) {
                x19 = x0;
                goto L_2176D3C;
            }
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                x19 = x0;
                goto L_2176D3C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_20 = local_0;
            local_30 = local_10;
            x0 = t1;
            x19 = x0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, CargoBayItem>.TryGetValue()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<int, CargoBayItem>.set_Item()));
            L_2176AF0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2176C10;
            }
            if (0x3b0c000 == 0) {
                x0 = t2;
                goto L_2176D30;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = *(0x3B0C0C8);
                x21 = 0x3b0c000;
                goto L_2176B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = *(0x3B0C0C8);
            x21 = 0x3b0c000;
            L_2176B1C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2176AF0;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = MEM64(x21 + 0xC8);
                goto L_2176D34;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCargoItems(MEM64(x21 + 0xC8));
            if (t4 == 0) {
                x0 = t4;
                goto L_2176D38;
            }
            if (MEM32(t4 + 0x18) < 1) {
                x0 = t4;
                goto L_2176AF0;
            }
            x0 = t4;
            x20 = t4;
            x8 = MEM32(t4 + 0x18);
            L_2176B58:
            if (x29 >= x8) goto L_2176D20;
            if (MEM64((x20 + x29) + 0x20) == 0) goto L_2176D18;
            if (MEM64(MEM64((x20 + x29) + 0x20) + 0x10) == 0) goto L_2176D1C;
            t5 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(x19, MEM32(MEM64(MEM64((x20 + x29) + 0x20) + 0x10) + 0x60), (sp + 0x18));
            if ((t5 & 1) == 0) {
                x0 = t5;
                x25 = MEM64((x20 + x29) + 0x20);
                goto L_2176BA8;
            }
            if (0 == 0) {
                x0 = t5;
                goto L_2176D2C;
            }
            *(0x18) = (MEM32(MEM64((x20 + x29) + 0x20) + 0x18) + *(0x18));
            x0 = t5;
            goto L_2176BFC;
            L_2176BA8:
            if (MEM64(x25 + 0x10) == 0) goto L_2176D24;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2176D28;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(x25 + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(x25 + 0x10));
            MEM32(x0 + 0x18) = MEM32(x25 + 0x18);
            System.Collections.Generic.Dictionary<int, object>.set_Item(x19, MEM32(MEM64(x25 + 0x10) + 0x60), x0);
            L_2176BFC:
            if (x29 < MEM32(x20 + 0x18)) {
                x8 = MEM32(x20 + 0x18);
                goto L_2176B58;
            }
            goto L_2176AF0;
            L_2176C10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
            L_2176C2C:
            t6 = System.Collections.Generic.Dictionary<int, object>.get_Values(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t6;
                x8 = MEM64(x21);
                goto L_2176C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t6;
            x8 = MEM64(x21);
            L_2176C5C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2176CD0;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_2176C7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x21);
            L_2176C7C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoBayItem, float>));
            if (x0 == 0) goto L_2176D3C;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UIHelper.<>c.<GetCargoItems>b__1_0()));
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_2176CD0:
            t7 = System.Linq.Enumerable.OrderByDescending<object, float>(x19, x20);
            t8 = System.Linq.Enumerable.ToArray<object>(t7);
            return t8;
            L_2176D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D20:
            il2cpp_helper_0xB0EBC8(x0);
            L_2176D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2176D3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2176D80;
            L_2176D80:
            if (x1 != 1) goto L_2176DBC;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
                goto L_2176C2C;
            }
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_2176DBC:
            x19 = x0;
            x20 = 0;
            goto L_2176DCC;
            L_2176DCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2176DEC;
            _Unwind_Resume(x19);
            L_2176DEC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
