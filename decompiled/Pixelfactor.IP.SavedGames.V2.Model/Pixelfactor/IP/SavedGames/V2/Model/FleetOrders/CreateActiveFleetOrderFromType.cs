// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
// TypeDefIndex: 9980
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
{
    public static class CreateActiveFleetOrderFromType
    {
        // ---- Methods ----

        // RVA: 0x1E5E2F0 Offset: 0x1E5E2F0
        public static ModelActiveFleetOrder Create(FleetOrderType orderType)
        {
            if ((*(0x3B0A3C8) & 1) != 0) {
                x19 = orderType;
                x8 = *(0x3B0A3C8);
                goto L_1E5E4A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveCollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDisposeCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveManualSellShipOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveReturnToBaseOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUndockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder));
            *(0x3B0A3C8) = 1;
            x8 = 1;
            L_1E5E4A8:
            if ((orderType - 1) > 0x25) goto L_1E5E69C;
            goto (0x1e5e4cc + MEM8(0x2b41f10[(orderType - 1)])); // indirect jump / switch
            L_1E5E69C:
            local_c = orderType;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Order type {0}" /* string literal */);
            t1 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.NotImplementedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.NotImplementedException.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateActiveFleetOrderFromType.Create()));
            il2cpp_helper_0xB0EA70(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
