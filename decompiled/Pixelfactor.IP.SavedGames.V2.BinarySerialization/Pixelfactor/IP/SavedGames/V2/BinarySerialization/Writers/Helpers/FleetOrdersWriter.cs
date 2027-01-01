// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7759
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class FleetOrdersWriter
    {
        // ---- Methods ----

        // RVA: 0x1D942B4 Offset: 0x1D942B4
        public static void Write(BinaryWriter writer, ModelFleetOrderCollection fleetOrders)
        {
            if ((*(0x3B09E29) & 1) != 0) {
                x0 = writer;
                x1 = fleetOrders;
                x19 = fleetOrders;
                x20 = writer;
                goto L_1D94330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            *(0x3B09E29) = 1;
            L_1D94330:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleetOrders == 0) goto L_1D944DC;
            if (MEM64(fleetOrders + 0x10) == 0) goto L_1D944DC;
            if (writer == 0) goto L_1D944DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(fleetOrders + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetOrders + 0x10) == 0) {
                x0 = MEM64(fleetOrders + 0x10);
                goto L_1D944DC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleetOrders + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.IndexOf()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.GetEnumerator()));
            L_1D943A4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D943C4;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.FleetOrdersWriter.WriteOrder(writer, local_18);
            goto L_1D943A4;
            L_1D943C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(fleetOrders + 0x18) == 0) goto L_1D944DC;
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(fleetOrders + 0x18) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetOrders + 0x18) == 0) {
                x0 = MEM64(fleetOrders + 0x18);
                goto L_1D944DC;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleetOrders + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_1D94414:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1D94454;
            }
            if (MEM64(fleetOrders + 0x10) == 0) {
                x0 = MEM64(fleetOrders + 0x10);
                goto L_1D944D8;
            }
            t7 = System.Collections.Generic.List<object>.IndexOf(MEM64(fleetOrders + 0x10), local_18);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t7, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D94414;
            L_1D94454:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1D94460:
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(fleetOrders + 0x20) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(fleetOrders + 0x20) == 0) goto L_1D944BC;
            if (MEM64(fleetOrders + 0x10) == 0) {
                x0 = MEM64(fleetOrders + 0x10);
                goto L_1D944DC;
            }
            t10 = System.Collections.Generic.List<object>.IndexOf(MEM64(fleetOrders + 0x10), MEM64(MEM64(fleetOrders + 0x20) + 0x20));
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t10, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.ActiveFleetOrderWriter.Write(writer, MEM64(fleetOrders + 0x20));
            L_1D944BC:
            return;
            L_1D944D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D944DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D94540;
            L_1D94540:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D94574;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_1D94460;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_1D94574:
            x22 = 0;
            goto L_1D94580;
            L_1D94580:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1D94598;
            _Unwind_Resume(x21);
            L_1D94598:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D98DA8 Offset: 0x1D98DA8
        public static void WriteOrder(BinaryWriter writer, ModelFleetOrder order)
        {
            if ((*(0x3B09E2A) & 1) != 0) {
                x0 = writer;
                x1 = order;
                x19 = writer;
                x20 = order;
                goto L_1D98FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPatrolPathNode>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPatrolPathNode>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPatrolPathNode>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPatrolPathNode>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPatrolPathNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelCollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualSellShipOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolPathOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRearmAtNearestFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRepairAtNearestStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder));
            *(0x3B09E2A) = 1;
            L_1D98FA8:
            local_40 = 0;
            local_48 = 0;
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            if (order == 0) goto L_1D99B90;
            t1 = INDIRECT_CALL(MEM64(MEM64(order) + 0x178))(order, MEM64(MEM64(order) + 0x180), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D99B90;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(order + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(order + 0x1C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(order + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(order + 0x24), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(order + 0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(order + 0x2C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(order + 0x38), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(order) + 0x178))(order, MEM64(MEM64(order) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t13 - 1) > 0x25) goto L_1D99B94;
            goto (0x1d99114 + MEM16(0x2b418e4[(t13 - 1)])); // indirect jump / switch
            L_1D999B8:
            x1 = MEM8(order + 0x50);
            x8 = MEM64(writer);
            goto L_1D99AAC;
            L_1D99AA4:
            x1 = MEM8(order + 0x60);
            x8 = MEM64(writer);
            L_1D99AAC:
            x2 = MEM64(x8 + 0x1E0);
            x9 = MEM64(x8 + 0x1D8);
            goto L_1D99D0C;
            L_1D99B14:
            x1 = -1;
            goto L_1D99D00;
            L_1D99B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D99B94:
            il2cpp_helper_0x8B28EC(order);
            t14 = INDIRECT_CALL(MEM64(MEM64(order) + 0x178))(order, MEM64(MEM64(order) + 0x180), x2, x3, x4, x5, x6, x7);
            local_8 = t14;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unable to read data for objective of type {0}. Unknown type" /* string literal */);
            t15 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t15);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.FleetOrdersWriter.WriteOrder()));
            il2cpp_helper_0xB0EA70(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = t15;
            x20 = x0;
            goto L_1D99C3C;
            L_1D99C3C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D99C6C;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x38));
            if (MEM64(t16) == 0) goto L_1D999B8;
            x21 = x0;
            x22 = MEM64(t16);
            goto L_1D99D84;
            L_1D99C6C:
            x22 = 0;
            goto L_1D99C78;
            L_1D99C78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x38));
            if (x22 == 0) goto L_1D99DA8;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                x23 = x21;
                goto L_1D99D30;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            if (MEM64(t18) != 0) {
                x21 = x0;
                x22 = MEM64(t18);
                x23 = x21;
                goto L_1D99D84;
            }
            if (MEM8(MEM64(x20) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder);
                x21 = x0;
                x23 = x21;
                goto L_1D99D28;
            }
            if (MEM64((MEM64(MEM64(x20) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder);
                x21 = x0;
                x23 = x21;
                goto L_1D99D28;
            }
            if (MEM64(x20 + 0x40) == 0) goto L_1D99B14;
            x1 = MEM32(MEM64(x20 + 0x40) + 0x10);
            L_1D99D00:
            x2 = MEM64(MEM64(x19) + 0x280);
            x9 = MEM64(MEM64(x19) + 0x278);
            L_1D99D0C:
            t20 = INDIRECT_CALL(x9)(x19, x1, x2, x3, x4, x5, x6, x7);
            return;
            L_1D99D28:
            il2cpp_helper_0xB0EE7C(x20);
            L_1D99D30:
            x22 = 0;
            goto L_1D99D3C;
            L_1D99D3C:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            if (x22 == 0) goto L_1D99DA8;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                x23 = x21;
                goto L_1D99D8C;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            if (MEM64(t21) == 0) goto L_1D99AA4;
            x21 = x0;
            x22 = MEM64(t21);
            x23 = x21;
            L_1D99D84:
            il2cpp_helper_0xAF5570(x22);
            L_1D99D8C:
            x22 = 0;
            goto L_1D99D98;
            L_1D99D98:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1D99DB0;
            L_1D99DA8:
            _Unwind_Resume(x21);
            L_1D99DB0:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
