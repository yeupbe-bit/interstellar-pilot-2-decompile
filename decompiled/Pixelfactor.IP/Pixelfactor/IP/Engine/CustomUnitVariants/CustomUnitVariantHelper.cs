// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CustomUnitVariants
// TypeDefIndex: 2118
// ============================================================================
namespace Pixelfactor.IP.Engine.CustomUnitVariants
{
    public static class CustomUnitVariantHelper
    {
        // ---- Methods ----

        // RVA: 0x2119250 Offset: 0x2119250
        public static int CalculateMoneyValue(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0BD34) & 1) != 0) {
                x19 = customUnitVariant;
                goto L_2119334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadoutProfile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expected: customUnitVariant.UnitClass" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Expected: customUnitVariant" /* string literal */);
            *(0x3B0BD34) = 1;
            L_2119334:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (customUnitVariant == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_2119394;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(customUnitVariant + 0x20);
                x21 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2119368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(customUnitVariant + 0x20);
            x21 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2119368:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_21193C0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = &slot("Expected: customUnitVariant.UnitClass" /* string literal */);
                goto L_21193AC;
            }
            x0 = MEM64(x21);
            x19 = &slot("Expected: customUnitVariant.UnitClass" /* string literal */);
            goto L_21193A8;
            L_2119394:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = &slot("Expected: customUnitVariant" /* string literal */);
                goto L_21193AC;
            }
            x0 = MEM64(x21);
            x19 = &slot("Expected: customUnitVariant" /* string literal */);
            L_21193A8:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21193AC:
            UnityEngine.Debug.LogError(MEM64(x19));
            x19 = 0;
            goto L_2119644;
            L_21193C0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21193D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21193D8:
            if (*(0x3B067FB) != 0) goto L_21193F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21193F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_211940C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_211940C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2119664;
            if (MEM64(x19 + 0x20) == 0) goto L_2119664;
            if (MEM64(MEM64(x19 + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x19 + 0x20) + 0xC8);
                goto L_2119664;
            }
            t2 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(MEM64(x19 + 0x20) + 0xC8));
            if (t2 == 0) {
                x0 = t2;
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440);
                x23 = MEM32(MEM64(x19 + 0x20) + 0xC0);
                goto L_2119664;
            }
            if (MEM32(t2 + 0x18) < 1) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440);
                x23 = MEM32(MEM64(x19 + 0x20) + 0xC0);
                goto L_21194D8;
            }
            x0 = t2;
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440);
            x21 = t2;
            x23 = MEM32(MEM64(x19 + 0x20) + 0xC0);
            x25 = 0;
            x8 = MEM32(t2 + 0x18);
            L_2119458:
            if (x25 >= x8) goto L_2119670;
            if (MEM64((x21 + x25) + 0x20) == 0) goto L_2119664;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64((x21 + x25) + 0x20) + 0x30);
                x26 = MEM64((x21 + x25) + 0x20);
                goto L_2119480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64((x21 + x25) + 0x20) + 0x30);
            x26 = MEM64((x21 + x25) + 0x20);
            L_2119480:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21194C8;
            }
            if (MEM64(x26 + 0x30) == 0) {
                x0 = MEM64(x26 + 0x30);
                goto L_2119664;
            }
            if (((MEM32(MEM64(x26 + 0x30) + 0x34) >> 31) & 1) == 0) {
                x8 = MEM32(MEM64(x26 + 0x30) + 0x34);
                goto L_21194B4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x26 + 0x30)) + 0x198))(MEM64(x26 + 0x30), MEM64(MEM64(MEM64(x26 + 0x30)) + 0x1A0), x2, x3, x4, x5, x6, x7);
            x8 = t4;
            L_21194B4:
            t5 = Pixelfactor.IP.Engine.ComponentTradeHelper.AdjustComponentPrice(x8, x20);
            x0 = t5;
            x23 = (x23 - t5);
            L_21194C8:
            if ((x25 + 1) < MEM32(x21 + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_2119458;
            }
            L_21194D8:
            if (MEM64(x19 + 0x20) == 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_2119664;
            }
            t6 = UnityEngine.Component.GetComponent<object>(MEM64(x19 + 0x20));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t6;
                goto L_2119508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t6;
            L_2119508:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_21195C8;
            if (x21 == 0) {
                x0 = t7;
                goto L_2119664;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x18);
                goto L_2119534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21 + 0x18);
            L_2119534:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) goto L_21195C8;
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t8;
                goto L_2119664;
            }
            if (MEM64(MEM64(x21 + 0x18) + 0x20) == 0) {
                x0 = MEM64(MEM64(x21 + 0x18) + 0x20);
                goto L_2119664;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x21 + 0x18) + 0x20));
            local_30 = local_0;
            local_40 = local_10;
            x0 = t9;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            L_211958C:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_21195BC;
            }
            if (local_10 == 0) {
                x0 = t10;
                goto L_2119674;
            }
            if (MEM64(local_10 + 0x10) == 0) {
                x0 = t10;
                goto L_2119678;
            }
            x0 = t10;
            x23 = (x23 - (MEM32(local_10 + 0x18) * MEM32(MEM64(local_10 + 0x10) + 0x28)));
            goto L_211958C;
            L_21195BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_21195C8:
            t11 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetDefaultComponentsMoneyValue(x19, x20);
            if (MEM64(x19 + 0x30) == 0) {
                x0 = t11;
                goto L_2119664;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x19 + 0x30));
            x0 = t12;
            x19 = (t11 + x23);
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            L_2119608:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_2119638;
            }
            if (0 == 0) {
                x0 = t13;
                goto L_2119668;
            }
            if (*(0x10) == 0) {
                x0 = t13;
                goto L_211966C;
            }
            x0 = t13;
            x19 = (x19 + (*(0x18) * MEM32(*(0x10) + 0x28)));
            goto L_2119608;
            L_2119638:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_2119644:
            return x19;
            L_2119664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2119668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211966C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2119670:
            il2cpp_helper_0xB0EBC8(x0);
            L_2119674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2119678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211968C;
            L_211968C:
            if (x1 != 1) {
                x21 = x0;
                goto L_21196C0;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t14) == 0) goto L_21195C8;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x21 = x0;
            L_21196C0:
            x22 = 0;
            goto L_21196CC;
            L_21196CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 == 0) goto L_2119734;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_2119718;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t16) == 0) goto L_2119644;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x21 = x0;
            L_2119718:
            x20 = 0;
            goto L_2119724;
            L_2119724:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x20 != 0) goto L_211973C;
            L_2119734:
            _Unwind_Resume(x21);
            L_211973C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2119764 Offset: 0x2119764
        public static int GetDefaultComponentsMoneyValue(CustomUnitVariant customUnitVariant, EngineEconomySettings economySettings)
        {
            if ((*(0x3B0BD35) & 1) != 0) {
                x0 = customUnitVariant;
                x1 = economySettings;
                x19 = economySettings;
                x20 = customUnitVariant;
                goto L_21197AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD35) = 1;
            L_21197AC:
            if (customUnitVariant == 0) goto L_21198A0;
            if (MEM64(customUnitVariant + 0x20) == 0) goto L_21198A0;
            if (MEM64(MEM64(customUnitVariant + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(customUnitVariant + 0x20) + 0xC8);
                goto L_21198A0;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(MEM64(customUnitVariant + 0x20) + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_21198A0;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_211987C;
            x0 = t1;
            x21 = t1;
            x22 = 0;
            x24 = 0;
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_21197FC:
            if (x24 >= x8) goto L_211989C;
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(customUnitVariant, MEM64(x26[x24]));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t2;
                goto L_2119828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t2;
            L_2119828:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2119868;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_21198A0;
            }
            if (((MEM32(x23 + 0x34) >> 31) & 1) == 0) {
                x0 = MEM32(x23 + 0x34);
                goto L_2119858;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x198))(x23, MEM64(MEM64(x23) + 0x1A0), x2, x3, x4, x5, x6, x7);
            x0 = t4;
            L_2119858:
            t5 = Pixelfactor.IP.Engine.ComponentTradeHelper.AdjustComponentPrice(x0, economySettings);
            x0 = t5;
            x22 = (t5 + x22);
            L_2119868:
            if ((x24 + 1) < MEM32(x21 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_21197FC;
            }
            goto L_2119880;
            L_211987C:
            x22 = 0;
            L_2119880:
            return x22;
            L_211989C:
            il2cpp_helper_0xB0EBC8(x0);
            L_21198A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21198A4 Offset: 0x21198A4
        public static ComponentClass GetBayComponentClass(CustomUnitVariant customUnitVariant, ComponentBay bay)
        {
            if ((*(0x3B0BD36) & 1) != 0) {
                x1 = bay;
                x19 = customUnitVariant;
                x20 = bay;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass2_0));
                goto L_2119904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CustomUnitVariantBayMod>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariantBayMod, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass2_0.<GetBayComponentClass>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass2_0));
            *(0x3B0BD36) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass2_0));
            L_2119904:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21199AC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = bay;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), bay);
            if (customUnitVariant == 0) goto L_21199AC;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CustomUnitVariantBayMod, bool>));
            if (x0 == 0) goto L_21199AC;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass2_0.<GetBayComponentClass>b__0()));
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(customUnitVariant + 0x28), x0);
            if (t1 == 0) {
                x0 = t1;
                x21 = (x0 + 0x10);
                goto L_211998C;
            }
            x8 = (t1 + 0x18);
            goto L_2119998;
            L_211998C:
            if (MEM64(x21) == 0) goto L_21199AC;
            x8 = (MEM64(x21) + 0x30);
            L_2119998:
            return MEM64(x8);
            L_21199AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21199B8 Offset: 0x21199B8
        public static IEnumerable<ComponentClass> GetAllComponentClasses(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0BD37) & 1) != 0) {
                x19 = customUnitVariant;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<GetAllComponentClasses>d__3));
                goto L_21199EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<GetAllComponentClasses>d__3));
            *(0x3B0BD37) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<GetAllComponentClasses>d__3));
            L_21199EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2119A38;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x30) = customUnitVariant;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), customUnitVariant);
            return x0;
            L_2119A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119A70 Offset: 0x2119A70
        public static void RemoveComponentClass(CustomUnitVariant unitVariant, ComponentBay bay)
        {
        }

        // RVA: 0x2119A78 Offset: 0x2119A78
        public static void SetComponentClass(CustomUnitVariant unitVariant, ComponentBay bay, ComponentClass componentClass)
        {
            if ((*(0x3B0BD38) & 1) != 0) {
                x1 = bay;
                x19 = componentClass;
                x2 = componentClass;
                x20 = unitVariant;
                x22 = bay;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass5_0));
                goto L_2119AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CustomUnitVariantBayMod>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariantBayMod, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass5_0.<SetComponentClass>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass5_0));
            *(0x3B0BD38) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass5_0));
            L_2119AF8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2119C4C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = bay;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), bay);
            if (unitVariant == 0) goto L_2119C4C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CustomUnitVariantBayMod, bool>));
            if (x0 == 0) goto L_2119C4C;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass5_0.<SetComponentClass>b__0()));
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(unitVariant + 0x28), x0);
            if (t1 == 0) {
                x21 = (x0 + 0x10);
                goto L_2119B84;
            }
            MEM64(t1 + 0x18) = componentClass;
            goto L_2119C10;
            L_2119B84:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            if (x0 == 0) goto L_2119C4C;
            System.Object.ctor(x0);
            if (MEM64(x21) == 0) goto L_2119C4C;
            MEM64(x0 + 0x18) = componentClass;
            MEM32((x0 + 0x18) - 0x8) = MEM32(MEM64(x21) + 0x2C);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), componentClass);
            if (MEM64(unitVariant + 0x28) == 0) goto L_2119C4C;
            MEM32(MEM64(unitVariant + 0x28) + 0x1C) = (MEM32(MEM64(unitVariant + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(unitVariant + 0x28) + 0x10) == 0) goto L_2119C4C;
            if (MEM64(MEM64(unitVariant + 0x28) + 0x18) >= MEM32(MEM64(MEM64(unitVariant + 0x28) + 0x10) + 0x18)) {
                x20 = MEM64(unitVariant + 0x28);
                x22 = x0;
                x9 = methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add());
                goto L_2119C24;
            }
            MEM32(MEM64(unitVariant + 0x28) + 0x18) = (MEM64(MEM64(unitVariant + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(unitVariant + 0x28) + 0x10) + MEM64(MEM64(unitVariant + 0x28) + 0x18)) + 0x20) = x0;
            L_2119C10:
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(unitVariant + 0x28) + 0x10) + MEM64(MEM64(unitVariant + 0x28) + 0x18)) + 0x20), x0); // tail call
            return;
            L_2119C24:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22); // tail call
            return;
            L_2119C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119C58 Offset: 0x2119C58
        public static bool IsComponentCompatible(CustomUnitVariant customUnitVariant, ComponentBay componentBay, ComponentClass componentClass, out string error)
        {
            if ((*(0x3B0BD39) & 1) != 0) {
                x19 = error;
                x2 = componentClass;
                x20 = componentClass;
                x21 = customUnitVariant;
                x22 = componentBay;
                x3 = error;
                goto L_2119CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("An additional component of this type cannot be installed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("This component is not compatible with the current bay" /* string literal */);
            *(0x3B0BD39) = 1;
            L_2119CAC:
            MEM64(error) = 0;
            IL2CPP_WRITE_BARRIER(error, 0);
            if (customUnitVariant == 0) goto L_2119D78;
            if (MEM64(customUnitVariant + 0x20) == 0) goto L_2119D78;
            if (componentBay == 0) goto L_2119D78;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentClassCompatible(componentBay, componentClass, MEM32(MEM64(customUnitVariant + 0x20) + 0x9C));
            if ((t1 & 1) == 0) goto L_2119D3C;
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(customUnitVariant, componentBay);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t2;
                goto L_2119D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t2;
            L_2119D0C:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_2119D34;
            if (componentClass == 0) {
                x0 = t3;
                goto L_2119D78;
            }
            t4 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.SupportsAdditionalComponentOfType(customUnitVariant, MEM64(componentClass + 0x48));
            if ((t4 & 1) == 0) goto L_2119D6C;
            L_2119D34:
            x0 = 1;
            goto L_2119D5C;
            L_2119D3C:
            x8 = &slot("This component is not compatible with the current bay" /* string literal */);
            L_2119D44:
            MEM64(error) = MEM64(x8);
            IL2CPP_WRITE_BARRIER(error, MEM64(x8));
            x0 = 0;
            L_2119D5C:
            return x0;
            L_2119D6C:
            x8 = &slot("An additional component of this type cannot be installed" /* string literal */);
            goto L_2119D44;
            L_2119D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119DD8 Offset: 0x2119DD8
        public static bool SupportsAdditionalComponentOfType(CustomUnitVariant customUnitVariant, ComponentType componentType)
        {
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CountComponentsOfType(customUnitVariant, componentType);
            if (componentType == 0) {
                x0 = t1;
                goto L_2119E14;
            }
            if ((t1 + 1) >= MEM32(componentType + 0x38)) {
                x19 = componentType;
                x8 = (t1 + 1);
                goto L_2119E00;
            }
            x0 = 0;
            goto L_2119E0C;
            L_2119E00:
            x0 = (x8 <= MEM32(componentType + 0x34) ? 1 : 0);
            L_2119E0C:
            return x0;
            L_2119E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119E18 Offset: 0x2119E18
        public static int CountComponentsOfType(CustomUnitVariant customUnitVariant, ComponentType componentType)
        {
            if ((*(0x3B0BD3A) & 1) != 0) {
                x1 = componentType;
                x19 = customUnitVariant;
                x21 = componentType;
                goto L_2119E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD3A) = 1;
            L_2119E84:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetAllComponentClasses(customUnitVariant);
            if (t1 == 0) {
                x0 = t1;
                goto L_211A090;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
                x19 = t1;
                goto L_2119ECC;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2119EB4:
            if (MEM64(x10 - 0x8) == x1) goto L_2119EDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2119EB4;
            }
            L_2119ECC:
            il2cpp_helper_0xB00148(x19);
            goto L_2119EE8;
            L_2119EDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2119EE8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_211A094;
            }
            x0 = t2;
            x19 = t2;
            x20 = 0;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2119F20:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2119F50;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2119F38:
            if (MEM64(x10 - 0x8) == x1) goto L_2119F60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2119F38;
            }
            L_2119F50:
            il2cpp_helper_0xB00148(x19);
            goto L_2119F6C;
            L_2119F60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2119F6C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_211A00C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2119FAC;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2119F94:
            if (MEM64(x10 - 0x8) == x1) goto L_2119FBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2119F94;
            }
            L_2119FAC:
            il2cpp_helper_0xB00148(x19);
            goto L_2119FC8;
            L_2119FBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2119FC8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_211A08C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(t4 + 0x48);
                goto L_2119FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(t4 + 0x48);
            L_2119FF0:
            t5 = UnityEngine.Object.op_Equality(x22, componentType);
            x0 = t5;
            x20 = (x20 + (t5 & 1));
            goto L_2119F20;
            L_211A00C:
            x21 = 0;
            L_211A010:
            if (x19 == 0) goto L_211A06C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_211A044;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211A02C:
            if (MEM64(x10 - 0x8) == x1) goto L_211A054;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A02C;
            }
            L_211A044:
            il2cpp_helper_0xB00148(x19);
            goto L_211A060;
            L_211A054:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A060:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211A06C:
            if (x21 != 0) goto L_211A098;
            return x20;
            L_211A08C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211A090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211A094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211A098:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            goto L_211A0B8;
            L_211A0B8:
            if (x1 != 1) goto L_211A0D0;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_211A010;
            L_211A0D0:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_211A134;
            }
            x20 = x0;
            x21 = 0;
            L_211A0DC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_211A10C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211A0F4:
            if (MEM64(x10 - 0x8) == x1) goto L_211A11C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A0F4;
            }
            L_211A10C:
            il2cpp_helper_0xB00148(x19);
            goto L_211A128;
            L_211A11C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A128:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211A134:
            if (x21 != 0) goto L_211A140;
            _Unwind_Resume(x20);
            L_211A140:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_211A0DC;
            }
            x20 = x0;
            goto L_211A134;
        }

        // RVA: 0x211A158 Offset: 0x211A158
        public static List<CargoClass> GetCompatibleCargoClasses(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0BD3B) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                x20 = customUnitVariant;
                x21 = 0x3b0b000;
                goto L_211A248;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0BD3B) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            x21 = 0x3b0b000;
            L_211A248:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_211A610;
            System.Collections.Generic.List<object>.ctor(x0);
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetAllComponentClasses(customUnitVariant);
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_211A610;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
                x19 = x0;
                x20 = t1;
                goto L_211A2B8;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = x0;
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_211A2A0:
            if (MEM64(x10 - 0x8) == x1) goto L_211A2C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A2A0;
            }
            L_211A2B8:
            il2cpp_helper_0xB00148(x20);
            goto L_211A2D4;
            L_211A2C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A2D4:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                goto L_211A61C;
            }
            x0 = t2;
            x20 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            x28 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            L_211A320:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_211A350;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211A338:
            if (MEM64(x10 - 0x8) == x1) goto L_211A360;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A338;
            }
            L_211A350:
            il2cpp_helper_0xB00148(x20);
            goto L_211A36C;
            L_211A360:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A36C:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_211A554;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_211A3AC;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211A394:
            if (MEM64(x10 - 0x8) == x1) goto L_211A3BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A394;
            }
            L_211A3AC:
            il2cpp_helper_0xB00148(x20);
            goto L_211A3C8;
            L_211A3BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A3C8:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_211A320;
            }
            if (MEM8(MEM64(t4) + 0x12C) < MEM8(MEM64(x27) + 0x12C)) {
                x0 = t4;
                goto L_211A320;
            }
            if (MEM64((MEM64(MEM64(t4) + 0xC8) + MEM8(MEM64(x27) + 0x12C)) - 0x8) != MEM64(x27)) {
                x0 = t4;
                goto L_211A320;
            }
            if (MEM64(t4 + 0x108) == 0) {
                x0 = t4;
                goto L_211A60C;
            }
            if (MEM32(MEM64(t4 + 0x108) + 0x18) < 1) {
                x0 = t4;
                goto L_211A320;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t4 + 0x108));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_211A440:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_211A4F0;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_211A510;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x22 + 0x38);
                goto L_211A46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x22 + 0x38);
            L_211A46C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_211A440;
            }
            t8 = System.Collections.Generic.List<object>.Contains(x19, MEM64(x22 + 0x38));
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_211A440;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t8;
                x1 = MEM64(x22 + 0x38);
                goto L_211A518;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = MEM64(x22 + 0x38);
                x9 = MEM64(x28);
                goto L_211A4D8;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = MEM64(x22 + 0x38);
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), MEM64(x22 + 0x38));
            goto L_211A440;
            L_211A4D8:
            System.Collections.Generic.List<object>.AddWithResize(x19, x1);
            goto L_211A440;
            L_211A4F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_211A320;
            }
            x22 = 0;
            goto L_211A614;
            L_211A510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211A60C;
            L_211A518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211A60C;
            L_211A554:
            x21 = 0;
            L_211A558:
            if (x20 == 0) goto L_211A5BC;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_211A594;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211A57C:
            if (MEM64(x10 - 0x8) == x1) goto L_211A5A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A57C;
            }
            L_211A594:
            il2cpp_helper_0xB00148(x20);
            goto L_211A5B0;
            L_211A5A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A5B0:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211A5BC:
            if (x21 != 0) goto L_211A620;
            return x19;
            L_211A60C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211A610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211A614:
            il2cpp_helper_0xAF5570(x22);
            L_211A61C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211A620:
            il2cpp_helper_0xAF5570(x21);
            goto L_211A64C;
            L_211A64C:
            local_0 = x0;
            if (x1 != 1) goto L_211A670;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x21 = MEM64(t10);
            goto L_211A558;
            L_211A670:
            if (x20 == 0) {
                x21 = 0;
                goto L_211A6D8;
            }
            x21 = 0;
            L_211A678:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_211A6B0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211A698:
            if (MEM64(x10 - 0x8) == x1) goto L_211A6C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A698;
            }
            L_211A6B0:
            il2cpp_helper_0xB00148(x20);
            goto L_211A6CC;
            L_211A6C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A6CC:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211A6D8:
            if (x21 != 0) goto L_211A6E4;
            _Unwind_Resume(x0);
            L_211A6E4:
            il2cpp_helper_0xAF5570(x21);
            local_0 = x0;
            if (x20 != 0) goto L_211A678;
            goto L_211A6D8;
        }

        // RVA: 0x211A6FC Offset: 0x211A6FC
        public static List<CargoBayItem> GetDefaultCompatibleCargoItems(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0BD3C) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoBayItem>));
                x20 = customUnitVariant;
                x21 = 0x3b0b000;
                goto L_211A81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CargoBayItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass10_0.<GetDefaultCompatibleCargoItems>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass10_0));
            *(0x3B0BD3C) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoBayItem>));
            x21 = 0x3b0b000;
            L_211A81C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_211AD3C;
            System.Collections.Generic.List<object>.ctor(x0);
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetAllComponentClasses(customUnitVariant);
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_211AD3C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
                x19 = x0;
                x20 = t1;
                goto L_211A88C;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = x0;
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_211A874:
            if (MEM64(x10 - 0x8) == x1) goto L_211A89C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A874;
            }
            L_211A88C:
            il2cpp_helper_0xB00148(x20);
            goto L_211A8A8;
            L_211A89C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A8A8:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                goto L_211AD48;
            }
            x0 = t2;
            x20 = t2;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass10_0));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            L_211A8EC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_211A91C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211A904:
            if (MEM64(x10 - 0x8) == x1) goto L_211A92C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A904;
            }
            L_211A91C:
            il2cpp_helper_0xB00148(x20);
            goto L_211A938;
            L_211A92C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A938:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_211AC78;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_211A978;
            }
            x0 = t3;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211A960:
            if (MEM64(x10 - 0x8) == x1) goto L_211A988;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211A960;
            }
            L_211A978:
            il2cpp_helper_0xB00148(x20);
            goto L_211A994;
            L_211A988:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211A994:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_211A8EC;
            }
            if (MEM8(MEM64(t4) + 0x12C) < MEM8(MEM64(x28) + 0x12C)) {
                x0 = t4;
                goto L_211A8EC;
            }
            if (MEM64((MEM64(MEM64(t4) + 0xC8) + MEM8(MEM64(x28) + 0x12C)) - 0x8) != MEM64(x28)) {
                x0 = t4;
                goto L_211A8EC;
            }
            if (MEM64(t4 + 0x108) == 0) {
                x0 = t4;
                goto L_211AD38;
            }
            if (MEM32(MEM64(t4 + 0x108) + 0x18) < 1) {
                x0 = t4;
                goto L_211A8EC;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t4 + 0x108));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_211AA0C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_211ABB0;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_211ABD0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = local_18;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), local_18);
            if (MEM64((x0 + 0x10)) == 0) {
                x21 = (x0 + 0x10);
                goto L_211ABD8;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64(MEM64((x0 + 0x10)) + 0x38);
                goto L_211AA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = (x0 + 0x10);
            x22 = x0;
            x23 = MEM64(MEM64((x0 + 0x10)) + 0x38);
            L_211AA68:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_211AA0C;
            }
            if (MEM64(x21) == 0) {
                x0 = t7;
                goto L_211ABE0;
            }
            if (MEM32(MEM64(x21) + 0x58) < 1) {
                x0 = t7;
                goto L_211AA0C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoBayItem, bool>));
            if (x0 == 0) goto L_211ABE8;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<>c__DisplayClass10_0.<GetDefaultCompatibleCargoItems>b__0()));
            t8 = System.Linq.Enumerable.FirstOrDefault<object>(x19, x0);
            if (t8 == 0) goto L_211AAFC;
            if (MEM64(x21) == 0) {
                x0 = t8;
                goto L_211ABF0;
            }
            MEM32(t8 + 0x18) = (MEM32(MEM64(x21) + 0x58) + MEM32(t8 + 0x18));
            x0 = t8;
            goto L_211AA0C;
            L_211AAFC:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_211ABF8;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            if (MEM64(x21) == 0) goto L_211AC00;
            MEM64(x0 + 0x10) = MEM64(MEM64(x21) + 0x38);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(MEM64(x21) + 0x38));
            if (MEM64(x21) == 0) goto L_211AC08;
            MEM32(x0 + 0x18) = MEM32(MEM64(x21) + 0x58);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_211AC10;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x22 = x0;
                x9 = methodof(System.Collections.Generic.List<CargoBayItem>.Add());
                goto L_211AB94;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_211AA0C;
            L_211AB94:
            System.Collections.Generic.List<object>.AddWithResize(x19, x22);
            goto L_211AA0C;
            L_211ABB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_211A8EC;
            }
            x21 = 0;
            goto L_211AD40;
            L_211ABD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD38;
            L_211ABD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD38;
            L_211ABE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD38;
            L_211ABE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD38;
            L_211ABF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD38;
            L_211ABF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD3C;
            L_211AC00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD3C;
            L_211AC08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD3C;
            L_211AC10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211AD3C;
            L_211AC78:
            x21 = 0;
            L_211AC7C:
            if (x20 == 0) goto L_211ACE0;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_211ACB8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211ACA0:
            if (MEM64(x10 - 0x8) == x1) goto L_211ACC8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211ACA0;
            }
            L_211ACB8:
            il2cpp_helper_0xB00148(x20);
            goto L_211ACD4;
            L_211ACC8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211ACD4:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211ACE0:
            if (x21 != 0) goto L_211AD4C;
            return x19;
            L_211AD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211AD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211AD40:
            il2cpp_helper_0xAF5570(x21);
            L_211AD48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211AD4C:
            il2cpp_helper_0xAF5570(x21);
            goto L_211AD78;
            L_211AD78:
            local_0 = x0;
            if (x1 != 1) goto L_211AD98;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x21 = MEM64(t10);
            goto L_211AC7C;
            L_211AD98:
            if (x20 == 0) {
                x21 = 0;
                goto L_211AE00;
            }
            x21 = 0;
            L_211ADA0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_211ADD8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_211ADC0:
            if (MEM64(x10 - 0x8) == x1) goto L_211ADE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211ADC0;
            }
            L_211ADD8:
            il2cpp_helper_0xB00148(x20);
            goto L_211ADF4;
            L_211ADE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211ADF4:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211AE00:
            if (x21 != 0) goto L_211AE0C;
            _Unwind_Resume(x0);
            L_211AE0C:
            il2cpp_helper_0xAF5570(x21);
            local_0 = x0;
            if (x20 != 0) goto L_211ADA0;
            goto L_211AE00;
        }

        // RVA: 0x211AE2C Offset: 0x211AE2C
        public static void InstallComponentsAddCargoAndRename(CustomUnitVariant customUnitVariant, Unit newUnit)
        {
            if ((*(0x3B0BD3D) & 1) != 0) {
                x0 = customUnitVariant;
                x1 = newUnit;
                x19 = newUnit;
                x20 = customUnitVariant;
                goto L_211AEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD3D) = 1;
            L_211AEDC:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (customUnitVariant == 0) goto L_211B104;
            if (newUnit == 0) goto L_211B104;
            MEM64(newUnit + 0x28) = MEM64(customUnitVariant + 0x10);
            IL2CPP_WRITE_BARRIER((newUnit + 0x28), MEM64(customUnitVariant + 0x10));
            if (MEM64((newUnit + 0x28) + 0x60) == 0) goto L_211B104;
            if (MEM64(MEM64((newUnit + 0x28) + 0x60) + 0xB8) == 0) {
                x0 = MEM64(MEM64((newUnit + 0x28) + 0x60) + 0xB8);
                goto L_211B104;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64((newUnit + 0x28) + 0x60) + 0xB8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            L_211AF6C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_211AFDC;
            }
            t3 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(customUnitVariant, (newUnit + 0x28));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (newUnit + 0x28);
                x22 = t3;
                goto L_211AFA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (newUnit + 0x28);
            x22 = t3;
            L_211AFA0:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_211AF6C;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_211B0F8;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(x21, x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_211B0FC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x218))(t5, MEM64(MEM64(t5) + 0x220), x2, x3, x4, x5, x6, x7);
            x0 = t6;
            goto L_211AF6C;
            L_211AFDC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_211AFE8:
            if (MEM64(customUnitVariant + 0x30) == 0) goto L_211B104;
            if (MEM32(MEM64(customUnitVariant + 0x30) + 0x18) < 1) goto L_211B0C8;
            if (MEM64(newUnit + 0x88) == 0) goto L_211B104;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(newUnit + 0x88) + 0xC8);
                goto L_211B018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(newUnit + 0x88) + 0xC8);
            L_211B018:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_211B0C8;
            if (MEM64(customUnitVariant + 0x30) == 0) {
                x0 = MEM64(customUnitVariant + 0x30);
                goto L_211B104;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(customUnitVariant + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_211B050:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_211B0BC;
            }
            if (x21 == 0) {
                x0 = t9;
                goto L_211B100;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0x10);
                goto L_211B07C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(x21 + 0x10);
            L_211B07C:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_211B050;
            }
            if (MEM32(x21 + 0x18) < 1) {
                x0 = t10;
                x2 = MEM32(x21 + 0x18);
                goto L_211B050;
            }
            if (MEM64(newUnit + 0x88) == 0) {
                x0 = t10;
                x2 = MEM32(x21 + 0x18);
                goto L_211B108;
            }
            if (MEM64(MEM64(newUnit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(newUnit + 0x88) + 0xC8);
                x2 = MEM32(x21 + 0x18);
                goto L_211B10C;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(MEM64(MEM64(newUnit + 0x88) + 0xC8), MEM64(x21 + 0x10), MEM32(x21 + 0x18), 1);
            x0 = t11;
            goto L_211B050;
            L_211B0BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_211B0C8:
            if (MEM64(newUnit + 0x88) == 0) {
                x0 = MEM64(newUnit + 0x88);
                goto L_211B104;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RefreshIsModded(MEM64(newUnit + 0x88));
            return;
            L_211B0F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B0FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B10C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211B130;
            L_211B130:
            if (x1 != 1) {
                x20 = x0;
                goto L_211B160;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_211B0C8;
            x21 = MEM64(t12);
            goto L_211B1B8;
            L_211B160:
            x21 = 0;
            goto L_211B16C;
            L_211B16C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 == 0) goto L_211B1E0;
            il2cpp_helper_0xAF5570(x21);
            goto L_211B194;
            L_211B194:
            if (x1 != 1) goto L_211B1C0;
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t14) == 0) goto L_211AFE8;
            x21 = MEM64(t14);
            L_211B1B8:
            il2cpp_helper_0xAF5570(x21);
            L_211B1C0:
            x20 = x0;
            x21 = 0;
            goto L_211B1D0;
            L_211B1D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_211B1E8;
            L_211B1E0:
            _Unwind_Resume(x20);
            L_211B1E8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x211B554 Offset: 0x211B554
        public static string GetNewUnitVariantName(UnitClass unitClass)
        {
            if ((*(0x3B0BD3E) & 1) != 0) {
                x20 = unitClass;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_211B5A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0BD3E) = 1;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_211B5A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211B670;
            System.Text.StringBuilder.ctor(x0);
            if (unitClass == 0) goto L_211B670;
            if (MEM64(unitClass + 0xC8) == 0) goto L_211B670;
            t1 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(unitClass + 0xC8) + 0x28));
            if ((t1 & 1) != 0) {
                x19 = x0;
                goto L_211B604;
            }
            if (MEM64(unitClass + 0xC8) == 0) {
                x0 = t1;
                goto L_211B670;
            }
            System.Text.StringBuilder.Append(x0, MEM64(MEM64(unitClass + 0xC8) + 0x28));
            System.Text.StringBuilder.Append(x0, "-" /* string literal */);
            x19 = x0;
            L_211B604:
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            x21 = 3;
            L_211B610:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_211B620;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_211B620:
            if (x21 == 0) {
                x0 = 0;
                goto L_211B644;
            }
            t2 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomNumeral();
            System.Text.StringBuilder.Append(x19, t2);
            x21 = (x21 - 1);
            goto L_211B610;
            L_211B644:
            t3 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomChar();
            System.Text.StringBuilder.Append(x19, t3);
            goto MEM64(MEM64(x19) + 0x168); // indirect jump / switch
            L_211B670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211B674 Offset: 0x211B674
        public static CustomUnitVariant CreateFromUnitClass(UnitClass unitClass)
        {
            if ((*(0x3B0BD3F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
                x20 = unitClass;
                goto L_211B70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD3F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            L_211B70C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_211B900;
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.ctor(x0);
            MEM64(x0 + 0x20) = unitClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), unitClass);
            if (unitClass == 0) {
                x19 = x0;
                goto L_211B900;
            }
            MEM64(x0 + 0x10) = MEM64(unitClass + 0x70);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(unitClass + 0x70));
            t1 = Pixelfactor.IP.Engine.UnitClass.GetDefaultCargoLoadout(unitClass);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = x0;
                x20 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_211B778;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = x0;
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_211B778:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_211B8D0;
            if (x20 == 0) {
                x0 = t2;
                goto L_211B900;
            }
            if (MEM64(x20 + 0x20) == 0) {
                x0 = MEM64(x20 + 0x20);
                goto L_211B900;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            x26 = &slot(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            L_211B7DC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_211B8C4;
            }
            if (x27 == 0) {
                x0 = t4;
                goto L_211B8F0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x27 + 0x10);
                goto L_211B808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x27 + 0x10);
            L_211B808:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_211B7DC;
            }
            if (MEM32(x27 + 0x18) < 1) {
                x0 = t5;
                goto L_211B7DC;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_211B8F4;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(x27 + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(x27 + 0x10));
            MEM32(x0 + 0x18) = MEM32(x27 + 0x18);
            if (MEM64(x19 + 0x30) == 0) goto L_211B8F8;
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) goto L_211B8FC;
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x20 = MEM64(x19 + 0x30);
                x21 = x0;
                x9 = MEM64(x26);
                goto L_211B8A8;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20), x0);
            goto L_211B7DC;
            L_211B8A8:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_211B7DC;
            L_211B8C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_211B8D0:
            return x19;
            L_211B8F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B8F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B8F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B8FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211B924;
            L_211B924:
            if (x1 != 1) {
                x20 = x0;
                goto L_211B958;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_211B8D0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_211B958:
            x21 = 0;
            goto L_211B964;
            L_211B964:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_211B97C;
            _Unwind_Resume(x20);
            L_211B97C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
