// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1864
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ExistingCargoTradeSearchOperation
    {
        // ---- Methods ----

        // RVA: 0x208C2DC Offset: 0x208C2DC
        public static AITradeRoute GetTradeRouteFromExistingTradeableCargo(Fleet fleet, TradeSearchFleetStats fleetStats, int maxJumpDist, out bool hadTradeableCargoUnableToSell)
        {
            if ((*(0x3B0B82D) & 1) != 0) {
                x0 = fleet;
                x1 = fleetStats;
                x19 = 0x3b0b000;
                x2 = maxJumpDist;
                x21 = fleet;
                x22 = hadTradeableCargoUnableToSell;
                x27 = maxJumpDist;
                x3 = hadTradeableCargoUnableToSell;
                goto L_208C3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0B82D) = 1;
            x19 = 0x3b0b000;
            L_208C3C4:
            local_b8 = 0;
            local_c0 = 0;
            local_a8 = 0;
            local_b0 = 0;
            local_a4 = 0;
            MEM8(hadTradeableCargoUnableToSell) = 0;
            if (fleet == 0) goto L_208CA64;
            Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(fleet);
            t1 = Pixelfactor.IP.Engine.Fleet.GetDistanceScorePerMetreTravelled(fleet, 0);
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedTradableCargoLoad(fleet);
            if (t2 >= ?) {
                f8 = t1;
                x19 = &slot(typeof(UnityEngine.Object));
                x25 = MEM64(fleet + 0xB0);
                goto L_208C438;
            }
            f13 = 0;
            f14 = -0x800001;
            x19 = &slot(typeof(UnityEngine.Object));
            x21 = 0;
            x23 = 0;
            x24 = 0;
            x25 = MEM64(fleet + 0xB0);
            x28 = 0;
            goto L_208C908;
            L_208C438:
            local_70 = hadTradeableCargoUnableToSell;
            if (MEM64(x21 + 0x128) == 0) {
                x0 = MEM64(x21 + 0x128);
                goto L_208CA64;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x128));
            local_7c = 0;
            local_80 = 0;
            local_b0 = local_88;
            local_c0 = local_98;
            f13 = 0;
            f14 = -0x800001;
            f9 = ?;
            x0 = t3;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = 0;
            x28 = 0;
            L_208C490:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208C8E4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x24 = 0;
                goto L_208C4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x24 = 0;
            L_208C4B4:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_208C490;
            }
            if (x24 == 0) {
                x0 = t5;
                goto L_208CA54;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0xC8);
                goto L_208C4E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = MEM64(x24 + 0xC8);
            L_208C4E0:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_208C490;
            }
            if (MEM64(x24 + 0xC8) == 0) {
                x0 = t6;
                goto L_208CA5C;
            }
            if (MEM32(MEM64(x24 + 0xC8) + 0x38) <= 0) {
                x0 = t6;
                goto L_208C490;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(MEM64(x24 + 0xC8));
            if (t7 == 0) {
                x0 = t7;
                goto L_208CA68;
            }
            local_4c = x28;
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x24 = t7;
                goto L_208C558;
            }
            x0 = t7;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x24 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_208C540:
            if (MEM64(x10 - 0x8) == x1) goto L_208C568;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208C540;
            }
            L_208C558:
            il2cpp_helper_0xB00148(x24);
            goto L_208C574;
            L_208C568:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208C574:
            t8 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_54 = f13;
            local_58 = 0;
            local_60 = x23;
            local_48 = maxJumpDist;
            local_68 = x25;
            local_50 = x28;
            f15 = f14;
            x0 = t8;
            x24 = t8;
            L_208C5A8:
            if (x24 == 0) goto L_208C848;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            L_208C5B4:
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_208C5E4;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_208C5CC:
            if (MEM64(x10 - 0x8) == x1) goto L_208C5F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208C5CC;
            }
            L_208C5E4:
            il2cpp_helper_0xB00148(x24);
            goto L_208C600;
            L_208C5F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208C600:
            t9 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_208C7A0;
            }
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>);
                goto L_208C648;
            }
            x0 = t9;
            x1 = typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_208C630:
            if (MEM64(x10 - 0x8) == x1) goto L_208C658;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208C630;
            }
            L_208C648:
            il2cpp_helper_0xB00148(x24);
            goto L_208C664;
            L_208C658:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208C664:
            t10 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t10 == 0) {
                x0 = t10;
                x25 = t10;
                goto L_208C840;
            }
            if (MEM8(t10 + 0x4A) == 0) {
                x0 = t10;
                goto L_208C5B4;
            }
            if (x1 < 1) {
                x0 = t10;
                goto L_208C5B4;
            }
            local_a8 = 0;
            t11 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(x21);
            t12 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                x20 = MEM64(x21 + 0x20);
                x25 = t10;
                x26 = x1;
                x27 = MEM64(x21 + 0x138);
                x28 = MEM64(x21 + 0x148);
                x8 = MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0);
                goto L_208C6E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            x20 = MEM64(x21 + 0x20);
            x25 = t10;
            x26 = x1;
            x27 = MEM64(x21 + 0x138);
            x28 = MEM64(x21 + 0x148);
            L_208C6E0:
            local_28 = (sp + 0xa4);
            local_30 = 0;
            local_18 = (sp + 0xac);
            local_20 = (sp + 0xa8);
            local_10 = 0;
            local_8 = 0;
            local_0 = x25;
            t13 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetBestSellLocation(x27, x28, x29, x20, x27, x25, x26, 0);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = t13;
                goto L_208C758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = t13;
            L_208C758:
            t14 = UnityEngine.Object.op_Inequality(x20, 0);
            if (((t14 & (0 > f15 ? 1 : 0)) & 1) == 0) {
                x0 = t14;
                x28 = 1;
                goto L_208C5A8;
            }
            local_54 = local_ac;
            local_50 = 0;
            local_58 = x25;
            local_60 = x20;
            f15 = 0;
            x0 = t14;
            x28 = 1;
            goto L_208C5A8;
            L_208C7A0:
            local_80 = x25;
            local_7c = x28;
            if (x24 == 0) {
                f14 = f15;
                x20 = 3;
                x23 = x20;
                x25 = 0;
                x28 = x29;
                goto L_208C828;
            }
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                f14 = f15;
                x1 = typeof(System.IDisposable);
                x20 = 3;
                x23 = x20;
                x25 = 0;
                x28 = x29;
                goto L_208C800;
            }
            f14 = f15;
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x20 = 3;
            x23 = x20;
            x25 = 0;
            x28 = x29;
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_208C7E8:
            if (MEM64(x10 - 0x8) == x1) goto L_208C810;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208C7E8;
            }
            L_208C800:
            il2cpp_helper_0xB00148(x24);
            goto L_208C81C;
            L_208C810:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208C81C:
            t15 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t15;
            L_208C828:
            if (x25 != 0) goto L_208CA70;
            if (x20 == 3) goto L_208C490;
            if (x20 == 0) goto L_208C490;
            goto L_208C9C8;
            L_208C840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208CA5C;
            L_208C848:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208CA70;
            L_208C8E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            x21 = (x28 & 1);
            L_208C908:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_208C918;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_208C918:
            t16 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t16 & 1) == 0) goto L_208C98C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            if (x0 == 0) goto L_208CA64;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            MEM64(x0 + 0x28) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x23);
            MEM64(x0 + 0x20) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x24);
            MEM32(x0 + 0x18) = 0;
            MEM64(x0 + 0x30) = f13;
            MEM64(x0 + 0x38) = f14;
            MEM32(x0 + 0x38) = x28;
            x20 = x0;
            goto L_208C994;
            L_208C98C:
            MEM8(x22) = x21;
            x20 = 0;
            L_208C994:
            return x20;
            L_208C9C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            goto L_208C994;
            L_208CA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208CA5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208CA64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208CA68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208CA70:
            il2cpp_helper_0xAF5570(x25);
            goto L_208CAC0;
            L_208CAC0:
            local_58 = x25;
            local_60 = x23;
            local_54 = f13;
            local_50 = x29;
            f15 = f14;
            x26 = x1;
            x27 = x0;
            goto L_208CB3C;
            L_208CB3C:
            if (x26 != 1) goto L_208CB88;
            t17 = __cxa_begin_catch(x27);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (MEM64(t17) != 0) {
                x20 = MEM64(t17);
                goto L_208CB90;
            }
            f14 = f15;
            x21 = (x28 & 1);
            goto L_208C908;
            L_208CB88:
            x20 = 0;
            goto L_208CB9C;
            L_208CB90:
            il2cpp_helper_0xAF5570(x20);
            x27 = x0;
            L_208CB9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (x20 != 0) goto L_208CBBC;
            _Unwind_Resume(x27);
            L_208CBBC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208CCCC Offset: 0x208CCCC
        public static AITradeRoute GetTradeRouteFromExistingIncompatibleEquipment(Fleet fleet, TradeSearchFleetStats fleetStats, int maxJumpDist)
        {
            if ((*(0x3B0B82E) & 1) != 0) {
                x0 = fleet;
                x1 = fleetStats;
                x2 = maxJumpDist;
                x25 = fleet;
                x27 = maxJumpDist;
                goto L_208CDB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0B82E) = 1;
            L_208CDB0:
            local_b8 = 0;
            local_c0 = 0;
            local_a8 = 0;
            local_b0 = 0;
            local_a4 = 0;
            if (fleet == 0) goto L_208D488;
            Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(fleet);
            t1 = Pixelfactor.IP.Engine.Fleet.GetDistanceScorePerMetreTravelled(fleet, 0);
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedIncompatibleEquipmentValue(fleet);
            if (t2 >= ?) {
                f8 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                x26 = MEM64(fleet + 0xB0);
                goto L_208CE1C;
            }
            f13 = -0x800001;
            f15 = 0;
            x20 = 0;
            x21 = 0;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = 0;
            x26 = MEM64(fleet + 0xB0);
            goto L_208D340;
            L_208CE1C:
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_208D488;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_70 = 0;
            local_78 = 0;
            local_84 = 0;
            local_b0 = local_88;
            local_c0 = local_98;
            f10 = ?;
            f13 = -0x800001;
            f14 = 0;
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_208CE68:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208D320;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = 0;
                goto L_208CE8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = 0;
            L_208CE8C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_208CE68;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_208D484;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0xC8);
                goto L_208CEB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x21 + 0xC8);
            L_208CEB8:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_208CE68;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x24 = t7;
                goto L_208CEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x24 = t7;
            L_208CEEC:
            t8 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_208CE68;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t8;
                goto L_208D48C;
            }
            if (MEM32(MEM64(x21 + 0xC8) + 0x34) <= 0) {
                x0 = t8;
                goto L_208CE68;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(MEM64(x21 + 0xC8));
            if (t9 == 0) {
                x0 = t9;
                goto L_208D498;
            }
            if (MEM16(MEM64(t9) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x21 = t9;
                goto L_208CF60;
            }
            x0 = t9;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t9) + 0xB0) + 8);
            x21 = t9;
            x8 = MEM64(t9);
            x9 = MEM16(MEM64(t9) + 0x12A);
            L_208CF48:
            if (MEM64(x10 - 0x8) == x1) goto L_208CF70;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208CF48;
            }
            L_208CF60:
            il2cpp_helper_0xB00148(x21);
            goto L_208CF7C;
            L_208CF70:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208CF7C:
            t10 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_60 = x26;
            local_68 = fleet;
            local_44 = 0;
            local_40 = f13;
            local_5c = maxJumpDist;
            local_48 = 0;
            local_50 = 0;
            if (t10 == 0) {
                x0 = t10;
                goto L_208D27C;
            }
            f15 = f14;
            x0 = t10;
            x23 = t10;
            L_208CFB8:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.Collections.IEnumerator);
                goto L_208CFF0;
            }
            x1 = typeof(System.Collections.IEnumerator);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_208CFD8:
            if (MEM64(x10 - 0x8) == x1) goto L_208D000;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208CFD8;
            }
            L_208CFF0:
            il2cpp_helper_0xB00148(x23);
            goto L_208D00C;
            L_208D000:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208D00C:
            t11 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_208D1C4;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>);
                goto L_208D054;
            }
            x0 = t11;
            x1 = typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_208D03C:
            if (MEM64(x10 - 0x8) == x1) goto L_208D064;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208D03C;
            }
            L_208D054:
            il2cpp_helper_0xB00148(x23);
            goto L_208D070;
            L_208D064:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208D070:
            t12 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t12 == 0) {
                x0 = t12;
                goto L_208D264;
            }
            if (MEM8(t12 + 0x48) == 0) {
                x0 = t12;
                goto L_208CFB8;
            }
            if (x1 < 1) {
                x0 = t12;
                x26 = x1;
                goto L_208CFB8;
            }
            if (x24 == 0) {
                x0 = t12;
                x26 = x1;
                goto L_208D270;
            }
            t13 = Pixelfactor.IP.Engine.NpcPilot.IsCargoClassCompatible(x24, t12);
            if ((t13 & 1) != 0) {
                x0 = t13;
                x26 = x1;
                goto L_208CFB8;
            }
            local_a8 = 0;
            t14 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(x21);
            t15 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f9 = f10;
                x19 = MEM64(x21 + 0x20);
                x25 = t12;
                x26 = x1;
                x27 = MEM64(x21 + 0x138);
                x28 = MEM64(x21 + 0x148);
                x8 = MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0);
                goto L_208D10C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f9 = f10;
            x19 = MEM64(x21 + 0x20);
            x25 = t12;
            x26 = x1;
            x27 = MEM64(x21 + 0x138);
            x28 = MEM64(x21 + 0x148);
            L_208D10C:
            local_28 = (sp + 0xa4);
            local_30 = 0;
            local_18 = (sp + 0xac);
            local_20 = (sp + 0xa8);
            local_10 = 0;
            local_8 = 0;
            local_0 = x26;
            t16 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetBestSellLocation(x27, x28, x29, x19, x27, x25, x26, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f9;
                x19 = t16;
                goto L_208D188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f9;
            x19 = t16;
            L_208D188:
            t17 = UnityEngine.Object.op_Inequality(x19, 0);
            if (((t17 & (0 > f13 ? 1 : 0)) & 1) == 0) {
                x0 = t17;
                goto L_208CFB8;
            }
            local_48 = x25;
            local_50 = x19;
            local_44 = 0;
            f13 = 0;
            x0 = t17;
            goto L_208CFB8;
            L_208D1C4:
            local_70 = x19;
            local_78 = x25;
            local_84 = 0;
            if (x23 == 0) {
                f14 = f15;
                x19 = 3;
                x26 = 0;
                goto L_208D24C;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                f14 = f15;
                x1 = typeof(System.IDisposable);
                x19 = 3;
                x26 = 0;
                goto L_208D224;
            }
            f14 = f15;
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x19 = 3;
            x26 = 0;
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_208D20C:
            if (MEM64(x10 - 0x8) == x1) goto L_208D234;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208D20C;
            }
            L_208D224:
            il2cpp_helper_0xB00148(x23);
            goto L_208D240;
            L_208D234:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208D240:
            t18 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t18;
            L_208D24C:
            if (x26 != 0) goto L_208D490;
            if (x19 == 3) goto L_208CE68;
            if (x19 == 0) goto L_208CE68;
            goto L_208D3F8;
            L_208D264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208D48C;
            L_208D270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208D49C;
            L_208D27C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208D49C;
            L_208D320:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            f15 = f14;
            L_208D340:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_208D350;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_208D350:
            t19 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t19 & 1) == 0) {
                x19 = 0;
                goto L_208D3C4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            if (x0 == 0) goto L_208D488;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            MEM64(x0 + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x20);
            MEM64(x0 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x21);
            MEM32(x0 + 0x18) = 0;
            MEM32(x0 + 0x38) = x23;
            MEM64(x0 + 0x30) = f15;
            MEM64(x0 + 0x38) = f13;
            x19 = x0;
            L_208D3C4:
            return x19;
            L_208D3F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            goto L_208D3C4;
            L_208D484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208D488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208D48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208D490:
            il2cpp_helper_0xAF5570(x26);
            L_208D498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208D49C:
            goto L_208D4E4;
            L_208D4E4:
            local_50 = x19;
            local_48 = x25;
            local_44 = 0;
            if (x1 != 1) {
                x24 = x0;
                goto L_208D548;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (MEM64(t20) == 0) {
                f15 = f14;
                goto L_208D340;
            }
            il2cpp_helper_0xAF5570(MEM64(t20));
            x24 = x0;
            L_208D548:
            x19 = 0;
            goto L_208D554;
            L_208D554:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (x19 != 0) goto L_208D574;
            _Unwind_Resume(x24);
            L_208D574:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208D580 Offset: 0x208D580
        public static AITradeRoute GetTradeRouteFromExistingCompatibleEquipment(Fleet fleet, TradeSearchFleetStats fleetStats, int maxJumpDist)
        {
            if ((*(0x3B0B82F) & 1) != 0) {
                x0 = fleet;
                x1 = fleetStats;
                x2 = maxJumpDist;
                x25 = fleet;
                x27 = maxJumpDist;
                goto L_208D664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0B82F) = 1;
            L_208D664:
            local_b8 = 0;
            local_c0 = 0;
            local_a8 = 0;
            local_b0 = 0;
            local_a4 = 0;
            if (fleet == 0) goto L_208DD3C;
            Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(fleet);
            t1 = Pixelfactor.IP.Engine.Fleet.GetDistanceScorePerMetreTravelled(fleet, 0);
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedCompatibleEquipmentLoad(fleet);
            if (t2 >= ?) {
                f8 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                x26 = MEM64(fleet + 0xB0);
                goto L_208D6D0;
            }
            f13 = -0x800001;
            f15 = 0;
            x20 = 0;
            x21 = 0;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = 0;
            x26 = MEM64(fleet + 0xB0);
            goto L_208DBF4;
            L_208D6D0:
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_208DD3C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_70 = 0;
            local_78 = 0;
            local_84 = 0;
            local_b0 = local_88;
            local_c0 = local_98;
            f10 = ?;
            f13 = -0x800001;
            f14 = 0;
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_208D71C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208DBD4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = 0;
                goto L_208D740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = 0;
            L_208D740:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_208D71C;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_208DD38;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0xC8);
                goto L_208D76C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x21 + 0xC8);
            L_208D76C:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_208D71C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x24 = t7;
                goto L_208D7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x24 = t7;
            L_208D7A0:
            t8 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_208D71C;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = t8;
                goto L_208DD40;
            }
            if (MEM32(MEM64(x21 + 0xC8) + 0x34) <= 0) {
                x0 = t8;
                goto L_208D71C;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(MEM64(x21 + 0xC8));
            if (t9 == 0) {
                x0 = t9;
                goto L_208DD4C;
            }
            if (MEM16(MEM64(t9) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x21 = t9;
                goto L_208D814;
            }
            x0 = t9;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t9) + 0xB0) + 8);
            x21 = t9;
            x8 = MEM64(t9);
            x9 = MEM16(MEM64(t9) + 0x12A);
            L_208D7FC:
            if (MEM64(x10 - 0x8) == x1) goto L_208D824;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208D7FC;
            }
            L_208D814:
            il2cpp_helper_0xB00148(x21);
            goto L_208D830;
            L_208D824:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208D830:
            t10 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_60 = x26;
            local_68 = fleet;
            local_44 = 0;
            local_40 = f13;
            local_5c = maxJumpDist;
            local_48 = 0;
            local_50 = 0;
            if (t10 == 0) {
                x0 = t10;
                goto L_208DB30;
            }
            f15 = f14;
            x0 = t10;
            x23 = t10;
            L_208D86C:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.Collections.IEnumerator);
                goto L_208D8A4;
            }
            x1 = typeof(System.Collections.IEnumerator);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_208D88C:
            if (MEM64(x10 - 0x8) == x1) goto L_208D8B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208D88C;
            }
            L_208D8A4:
            il2cpp_helper_0xB00148(x23);
            goto L_208D8C0;
            L_208D8B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208D8C0:
            t11 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_208DA78;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>);
                goto L_208D908;
            }
            x0 = t11;
            x1 = typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_208D8F0:
            if (MEM64(x10 - 0x8) == x1) goto L_208D918;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208D8F0;
            }
            L_208D908:
            il2cpp_helper_0xB00148(x23);
            goto L_208D924;
            L_208D918:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208D924:
            t12 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t12 == 0) {
                x0 = t12;
                goto L_208DB18;
            }
            if (MEM8(t12 + 0x48) == 0) {
                x0 = t12;
                goto L_208D86C;
            }
            if (x1 < 1) {
                x0 = t12;
                x26 = x1;
                goto L_208D86C;
            }
            if (x24 == 0) {
                x0 = t12;
                x26 = x1;
                goto L_208DB24;
            }
            t13 = Pixelfactor.IP.Engine.NpcPilot.IsCargoClassCompatible(x24, t12);
            if ((t13 & 1) == 0) {
                x0 = t13;
                x26 = x1;
                goto L_208D86C;
            }
            local_a8 = 0;
            t14 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(x21);
            t15 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f9 = f10;
                x19 = MEM64(x21 + 0x20);
                x25 = t12;
                x26 = x1;
                x27 = MEM64(x21 + 0x138);
                x28 = MEM64(x21 + 0x148);
                x8 = MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0);
                goto L_208D9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f9 = f10;
            x19 = MEM64(x21 + 0x20);
            x25 = t12;
            x26 = x1;
            x27 = MEM64(x21 + 0x138);
            x28 = MEM64(x21 + 0x148);
            L_208D9C0:
            local_28 = (sp + 0xa4);
            local_30 = 0;
            local_18 = (sp + 0xac);
            local_20 = (sp + 0xa8);
            local_10 = 0;
            local_8 = 0;
            local_0 = x26;
            t16 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetBestSellLocation(x27, x28, x29, x19, x27, x25, x26, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f9;
                x19 = t16;
                goto L_208DA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f9;
            x19 = t16;
            L_208DA3C:
            t17 = UnityEngine.Object.op_Inequality(x19, 0);
            if (((t17 & (0 > f13 ? 1 : 0)) & 1) == 0) {
                x0 = t17;
                goto L_208D86C;
            }
            local_48 = x25;
            local_50 = x19;
            local_44 = 0;
            f13 = 0;
            x0 = t17;
            goto L_208D86C;
            L_208DA78:
            local_70 = x19;
            local_78 = x25;
            local_84 = 0;
            if (x23 == 0) {
                f14 = f15;
                x19 = 3;
                x26 = 0;
                goto L_208DB00;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                f14 = f15;
                x1 = typeof(System.IDisposable);
                x19 = 3;
                x26 = 0;
                goto L_208DAD8;
            }
            f14 = f15;
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x19 = 3;
            x26 = 0;
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_208DAC0:
            if (MEM64(x10 - 0x8) == x1) goto L_208DAE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208DAC0;
            }
            L_208DAD8:
            il2cpp_helper_0xB00148(x23);
            goto L_208DAF4;
            L_208DAE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208DAF4:
            t18 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t18;
            L_208DB00:
            if (x26 != 0) goto L_208DD44;
            if (x19 == 3) goto L_208D71C;
            if (x19 == 0) goto L_208D71C;
            goto L_208DCAC;
            L_208DB18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208DD40;
            L_208DB24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208DD50;
            L_208DB30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208DD50;
            L_208DBD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            f15 = f14;
            L_208DBF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_208DC04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_208DC04:
            t19 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t19 & 1) == 0) {
                x19 = 0;
                goto L_208DC78;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            if (x0 == 0) goto L_208DD3C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            MEM64(x0 + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x20);
            MEM64(x0 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x21);
            MEM32(x0 + 0x18) = 0;
            MEM64(x0 + 0x30) = f15;
            MEM64(x0 + 0x38) = f13;
            MEM32(x0 + 0x38) = x23;
            x19 = x0;
            L_208DC78:
            return x19;
            L_208DCAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            goto L_208DC78;
            L_208DD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208DD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208DD40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208DD44:
            il2cpp_helper_0xAF5570(x26);
            L_208DD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208DD50:
            goto L_208DD98;
            L_208DD98:
            local_50 = x19;
            local_48 = x25;
            local_44 = 0;
            if (x1 != 1) {
                x24 = x0;
                goto L_208DDFC;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (MEM64(t20) == 0) {
                f15 = f14;
                goto L_208DBF4;
            }
            il2cpp_helper_0xAF5570(MEM64(t20));
            x24 = x0;
            L_208DDFC:
            x19 = 0;
            goto L_208DE08;
            L_208DE08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (x19 != 0) goto L_208DE28;
            _Unwind_Resume(x24);
            L_208DE28:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208DEA0 Offset: 0x208DEA0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
