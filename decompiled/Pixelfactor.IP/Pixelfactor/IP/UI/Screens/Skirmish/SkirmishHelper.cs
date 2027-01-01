// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 496
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public static class SkirmishHelper
    {
        // ---- Methods ----

        // RVA: 0x21B13CC Offset: 0x21B13CC
        public static IEnumerable<UnitClass> GetAvailableVanillaShips()
        {
            if ((*(0x3B0C312) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.<GetAvailableVanillaShips>d__0));
                goto L_21B13FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.<GetAvailableVanillaShips>d__0));
            *(0x3B0C312) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.<GetAvailableVanillaShips>d__0));
            L_21B13FC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21B1438;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            return x0;
            L_21B1438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B1470 Offset: 0x21B1470
        public static List<SkirmishTeamParamsItem> GetAvailableShips(bool includeCustomVariants, IEnumerable<CustomUnitVariant> loadedCustomUnitVariants)
        {
            if ((*(0x3B0C313) & 1) != 0) {
                x1 = loadedCustomUnitVariants;
                x19 = 0x3b0c000;
                x20 = loadedCustomUnitVariants;
                x21 = includeCustomVariants;
                x22 = &slot(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
                goto L_21B1524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            *(0x3B0C313) = 1;
            x19 = 0x3b0c000;
            x22 = &slot(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
            L_21B1524:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B1A18;
            System.Collections.Generic.List<object>.ctor(x0);
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.GetAvailableVanillaShips();
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_21B1A18;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x19 = x0;
                x22 = t1;
                goto L_21B1588;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = x0;
            x22 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21B1570:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1598;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1570;
            }
            L_21B1588:
            il2cpp_helper_0xB00148(x22);
            goto L_21B15A4;
            L_21B1598:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B15A4:
            t2 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x22 = t2;
                x25 = &slot(typeof(System.IDisposable));
                goto L_21B1A1C;
            }
            x0 = t2;
            x22 = t2;
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            L_21B15E0:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21B1610;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_21B15F8:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1620;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B15F8;
            }
            L_21B1610:
            il2cpp_helper_0xB00148(x22);
            goto L_21B162C;
            L_21B1620:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B162C:
            t3 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21B1724;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_21B166C;
            }
            x0 = t3;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_21B1654:
            if (MEM64(x10 - 0x8) == x1) goto L_21B167C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1654;
            }
            L_21B166C:
            il2cpp_helper_0xB00148(x22);
            goto L_21B1688;
            L_21B167C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1688:
            t4 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) {
                x24 = t4;
                goto L_21B1A04;
            }
            Pixelfactor.IP.Engine.SkirmishTeamParamsItem.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x24 = t4;
                goto L_21B1A08;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x23 = x0;
                x9 = local_b0;
                goto L_21B1708;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_21B15E0;
            L_21B1708:
            System.Collections.Generic.List<object>.AddWithResize(x19, x23);
            goto L_21B15E0;
            L_21B1724:
            if (x22 == 0) {
                x24 = 0;
                goto L_21B1784;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x24 = 0;
                goto L_21B175C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x24 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_21B1744:
            if (MEM64(x10 - 0x8) == x1) goto L_21B176C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1744;
            }
            L_21B175C:
            il2cpp_helper_0xB00148(x22);
            goto L_21B1778;
            L_21B176C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1778:
            t5 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_21B1784:
            if (x24 != 0) goto L_21B1A20;
            if (loadedCustomUnitVariants == 0) goto L_21B19E4;
            if ((includeCustomVariants & 1) == 0) goto L_21B19E4;
            if (MEM16(MEM64(loadedCustomUnitVariants) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>);
                goto L_21B17C8;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>);
            x10 = (MEM64(MEM64(loadedCustomUnitVariants) + 0xB0) + 8);
            x8 = MEM64(loadedCustomUnitVariants);
            x9 = MEM16(MEM64(loadedCustomUnitVariants) + 0x12A);
            L_21B17B0:
            if (MEM64(x10 - 0x8) == x1) goto L_21B17D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B17B0;
            }
            L_21B17C8:
            il2cpp_helper_0xB00148(loadedCustomUnitVariants);
            goto L_21B17E4;
            L_21B17D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B17E4:
            t6 = INDIRECT_CALL(MEM64(x0))(loadedCustomUnitVariants, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x20 = t6;
                goto L_21B1A28;
            }
            x0 = t6;
            x20 = t6;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<CustomUnitVariant>));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            x27 = &slot(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.Add()));
            L_21B1818:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21B1848;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B1830:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1858;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1830;
            }
            L_21B1848:
            il2cpp_helper_0xB00148(x20);
            goto L_21B1864;
            L_21B1858:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1864:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21B1980;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21B18A4;
            }
            x0 = t7;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B188C:
            if (MEM64(x10 - 0x8) == x1) goto L_21B18B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B188C;
            }
            L_21B18A4:
            il2cpp_helper_0xB00148(x20);
            goto L_21B18C0;
            L_21B18B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B18C0:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t9 = Pixelfactor.IP.Engine.CombatRatings.CombatRatingHelper.CalculateCustomVariantCombatRating(t8);
            if (t9 <= 0) {
                x22 = t8;
                goto L_21B1818;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) {
                x21 = x0;
                x22 = t8;
                goto L_21B1A0C;
            }
            Pixelfactor.IP.Engine.SkirmishTeamParamsItem.ctor(x0);
            if (t8 == 0) {
                x21 = x0;
                x22 = t8;
                goto L_21B1A10;
            }
            MEM64(x0 + 0x10) = MEM64(t8 + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(t8 + 0x20));
            MEM64(x0 + 0x18) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t8);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x21 = x0;
                x22 = t8;
                goto L_21B1A14;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x21 = x0;
                x22 = t8;
                x9 = MEM64(x27);
                goto L_21B1964;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            x22 = t8;
            goto L_21B1818;
            L_21B1964:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_21B1818;
            L_21B1980:
            x21 = 0;
            L_21B1984:
            if (x20 == 0) goto L_21B19E0;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21B19B8;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B19A0:
            if (MEM64(x10 - 0x8) == x1) goto L_21B19C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B19A0;
            }
            L_21B19B8:
            il2cpp_helper_0xB00148(x20);
            goto L_21B19D4;
            L_21B19C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B19D4:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21B19E0:
            if (x21 != 0) goto L_21B1A2C;
            L_21B19E4:
            return x19;
            L_21B1A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A20:
            il2cpp_helper_0xAF5570(x24);
            L_21B1A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B1A2C:
            il2cpp_helper_0xAF5570(x21);
            goto L_21B1A64;
            L_21B1A64:
            if (x1 != 1) {
                x23 = x0;
                goto L_21B1A84;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x21 = MEM64(t11);
            goto L_21B1984;
            L_21B1A84:
            if (x20 == 0) {
                x21 = 0;
                goto L_21B1AE4;
            }
            x21 = 0;
            L_21B1A8C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21B1ABC;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B1AA4:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1ACC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1AA4;
            }
            L_21B1ABC:
            il2cpp_helper_0xB00148(x20);
            goto L_21B1AD8;
            L_21B1ACC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1AD8:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21B1AE4:
            if (x21 == 0) goto L_21B1B8C;
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x23 = x0;
                goto L_21B1A8C;
            }
            x23 = x0;
            goto L_21B1AE4;
            L_21B1B30:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21B1B60;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_21B1B48:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1B70;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1B48;
            }
            L_21B1B60:
            il2cpp_helper_0xB00148(x22);
            goto L_21B1B7C;
            L_21B1B70:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1B7C:
            t14 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21B1B88:
            if (x24 != 0) goto L_21B1B94;
            L_21B1B8C:
            _Unwind_Resume(x23);
            L_21B1B94:
            il2cpp_helper_0xAF5570(x24);
            if (x22 != 0) {
                x23 = x0;
                goto L_21B1B30;
            }
            x23 = x0;
            goto L_21B1B88;
        }

        // RVA: 0x21B1BAC Offset: 0x21B1BAC
        public static List<SkirmishTeamParamsItem> GetAvailableShipsIncludingCustomVariants(IEnumerable<CustomUnitVariant> loadedCustomUnitVariants)
        {
            if ((*(0x3B0C314) & 1) != 0) {
                x19 = 0x3b0c000;
                x20 = loadedCustomUnitVariants;
                x21 = &slot(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
                goto L_21B1C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            *(0x3B0C314) = 1;
            x19 = 0x3b0c000;
            x21 = &slot(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
            L_21B1C5C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B213C;
            System.Collections.Generic.List<object>.ctor(x0);
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.GetAvailableVanillaShips();
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_21B213C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x19 = x0;
                x21 = t1;
                goto L_21B1CC0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = x0;
            x21 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21B1CA8:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1CD0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1CA8;
            }
            L_21B1CC0:
            il2cpp_helper_0xB00148(x21);
            goto L_21B1CDC;
            L_21B1CD0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1CDC:
            t2 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x21 = t2;
                x24 = &slot(typeof(System.IDisposable));
                goto L_21B2140;
            }
            x0 = t2;
            x21 = t2;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            x28 = &slot(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.Add()));
            L_21B1D18:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21B1D48;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21B1D30:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1D58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1D30;
            }
            L_21B1D48:
            il2cpp_helper_0xB00148(x21);
            goto L_21B1D64;
            L_21B1D58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1D64:
            t3 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21B1E5C;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21B1DA4;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21B1D8C:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1DB4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1D8C;
            }
            L_21B1DA4:
            il2cpp_helper_0xB00148(x21);
            goto L_21B1DC0;
            L_21B1DB4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1DC0:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) {
                x23 = t4;
                goto L_21B2128;
            }
            Pixelfactor.IP.Engine.SkirmishTeamParamsItem.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x23 = t4;
                goto L_21B212C;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x22 = x0;
                x9 = MEM64(x28);
                goto L_21B1E40;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_21B1D18;
            L_21B1E40:
            System.Collections.Generic.List<object>.AddWithResize(x19, x22);
            goto L_21B1D18;
            L_21B1E5C:
            if (x21 == 0) {
                x23 = 0;
                goto L_21B1EBC;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x23 = 0;
                goto L_21B1E94;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x23 = 0;
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21B1E7C:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1EA4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1E7C;
            }
            L_21B1E94:
            il2cpp_helper_0xB00148(x21);
            goto L_21B1EB0;
            L_21B1EA4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1EB0:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_21B1EBC:
            if (x23 != 0) goto L_21B2144;
            if (loadedCustomUnitVariants == 0) goto L_21B213C;
            if (MEM16(MEM64(loadedCustomUnitVariants) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>);
                goto L_21B1EFC;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>);
            x10 = (MEM64(MEM64(loadedCustomUnitVariants) + 0xB0) + 8);
            x8 = MEM64(loadedCustomUnitVariants);
            x9 = MEM16(MEM64(loadedCustomUnitVariants) + 0x12A);
            L_21B1EE4:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1F0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1EE4;
            }
            L_21B1EFC:
            il2cpp_helper_0xB00148(loadedCustomUnitVariants);
            goto L_21B1F18;
            L_21B1F0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1F18:
            t6 = INDIRECT_CALL(MEM64(x0))(loadedCustomUnitVariants, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x20 = t6;
                goto L_21B214C;
            }
            x0 = t6;
            x20 = t6;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<CustomUnitVariant>));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            x27 = &slot(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.Add()));
            L_21B1F4C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21B1F7C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B1F64:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1F8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1F64;
            }
            L_21B1F7C:
            il2cpp_helper_0xB00148(x20);
            goto L_21B1F98;
            L_21B1F8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1F98:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21B20A4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21B1FD8;
            }
            x0 = t7;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B1FC0:
            if (MEM64(x10 - 0x8) == x1) goto L_21B1FE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B1FC0;
            }
            L_21B1FD8:
            il2cpp_helper_0xB00148(x20);
            goto L_21B1FF4;
            L_21B1FE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B1FF4:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) {
                x21 = x0;
                goto L_21B2130;
            }
            Pixelfactor.IP.Engine.SkirmishTeamParamsItem.ctor(x0);
            if (t8 == 0) {
                x21 = x0;
                goto L_21B2134;
            }
            MEM64(x0 + 0x10) = MEM64(t8 + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(t8 + 0x20));
            MEM64(x0 + 0x18) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t8);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x21 = x0;
                goto L_21B2138;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x21 = x0;
                x9 = MEM64(x27);
                goto L_21B2088;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_21B1F4C;
            L_21B2088:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_21B1F4C;
            L_21B20A4:
            x21 = 0;
            L_21B20A8:
            if (x20 == 0) goto L_21B2104;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21B20DC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B20C4:
            if (MEM64(x10 - 0x8) == x1) goto L_21B20EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B20C4;
            }
            L_21B20DC:
            il2cpp_helper_0xB00148(x20);
            goto L_21B20F8;
            L_21B20EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B20F8:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21B2104:
            if (x21 != 0) goto L_21B2150;
            return x19;
            L_21B2128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B212C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B2130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B2134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B2138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B213C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B2140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B2144:
            il2cpp_helper_0xAF5570(x23);
            L_21B214C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B2150:
            il2cpp_helper_0xAF5570(x21);
            goto L_21B218C;
            L_21B218C:
            if (x1 != 1) {
                x22 = x0;
                goto L_21B21AC;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x21 = MEM64(t10);
            goto L_21B20A8;
            L_21B21AC:
            if (x20 == 0) {
                x21 = 0;
                goto L_21B220C;
            }
            x21 = 0;
            L_21B21B4:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21B21E4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21B21CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21B21F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B21CC;
            }
            L_21B21E4:
            il2cpp_helper_0xB00148(x20);
            goto L_21B2200;
            L_21B21F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B2200:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21B220C:
            if (x21 == 0) goto L_21B22AC;
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21B21B4;
            }
            x22 = x0;
            goto L_21B220C;
            L_21B2250:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21B2280;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21B2268:
            if (MEM64(x10 - 0x8) == x1) goto L_21B2290;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21B2268;
            }
            L_21B2280:
            il2cpp_helper_0xB00148(x21);
            goto L_21B229C;
            L_21B2290:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21B229C:
            t13 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21B22A8:
            if (x23 != 0) goto L_21B22B4;
            L_21B22AC:
            _Unwind_Resume(x22);
            L_21B22B4:
            il2cpp_helper_0xAF5570(x23);
            if (x21 != 0) {
                x22 = x0;
                goto L_21B2250;
            }
            x22 = x0;
            goto L_21B22A8;
        }
    }
}
