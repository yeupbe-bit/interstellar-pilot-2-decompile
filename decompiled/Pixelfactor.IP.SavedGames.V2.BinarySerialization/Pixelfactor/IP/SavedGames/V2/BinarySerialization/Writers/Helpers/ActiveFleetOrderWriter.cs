// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7755
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class ActiveFleetOrderWriter
    {
        // ---- Methods ----

        // RVA: 0x1D98414 Offset: 0x1D98414
        public static void Write(BinaryWriter writer, ModelActiveFleetOrder activeFleetOrder)
        {
            if ((*(0x3B09E27) & 1) != 0) {
                x0 = writer;
                x1 = activeFleetOrder;
                x19 = writer;
                x20 = activeFleetOrder;
                goto L_1D98560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Vec3>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Vec3>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Vec3>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vec3>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vec3>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder));
            *(0x3B09E27) = 1;
            L_1D98560:
            local_20 = f0;
            local_28 = f0;
            if (activeFleetOrder == 0) goto L_1D98C10;
            if (writer == 0) goto L_1D98C10;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(activeFleetOrder + 0x20) == 0) {
                x0 = MEM64(activeFleetOrder + 0x20);
                goto L_1D98C10;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(activeFleetOrder + 0x20)) + 0x178))(MEM64(activeFleetOrder + 0x20), MEM64(MEM64(MEM64(activeFleetOrder + 0x20)) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t3 - 3) > 0x23) goto L_1D98CA8;
            goto (0x1d985d8 + MEM16(0x2b4189c[(t3 - 3)])); // indirect jump / switch
            L_1D98C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D98C18:
            if (x1 != 1) {
                x22 = x0;
                goto L_1D98CC4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<Vec3>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x21 = MEM64(t4);
                goto L_1D98CCC;
            }
            if (MEM8(MEM64(activeFleetOrder) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest);
                x22 = x0;
                goto L_1D98CBC;
            }
            if (MEM64((MEM64(MEM64(activeFleetOrder) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest);
                x22 = x0;
                goto L_1D98CBC;
            }
            if (MEM64(activeFleetOrder + 0x28) == 0) goto L_1D98C90;
            x1 = MEM32(MEM64(activeFleetOrder + 0x28) + 0x10);
            goto L_1D98C94;
            L_1D98C90:
            x1 = -1;
            L_1D98C94:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            L_1D98CA8:
            return;
            L_1D98CBC:
            il2cpp_helper_0xB0EE7C(activeFleetOrder);
            L_1D98CC4:
            x21 = 0;
            goto L_1D98CD8;
            L_1D98CCC:
            il2cpp_helper_0xAF5570(x21);
            x22 = x0;
            L_1D98CD8:
            System.Collections.Generic.List.Enumerator<Vec3>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1D98CF8;
            _Unwind_Resume(x22);
            L_1D98CF8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
