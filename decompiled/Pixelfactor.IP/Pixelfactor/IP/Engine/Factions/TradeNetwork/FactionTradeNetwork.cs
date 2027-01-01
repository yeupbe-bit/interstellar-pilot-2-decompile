// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.TradeNetwork
// TypeDefIndex: 2024
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.TradeNetwork
{
    public class FactionTradeNetwork
    {
        // ---- Fields ----
        private ActiveAutonomousTradeOrder lockingTradeOrder; // 0x10
        private Dictionary<int, FactionTradeNetwork.TradeLocation> tradeLocationByFleetId; // 0x18
        private Dictionary<int, FactionTradeNetwork.TradeLocation> tradeLocationsByTraderId; // 0x20

        // ---- Methods ----

        // RVA: 0x2108EC8 Offset: 0x2108EC8
        public int GetQuantityOfCargoClassBeingBoughtAt(Fleet askingFleet, Unit traderLocation, CargoClass cargoClass)
        {
            if ((*(0x3B0BCAC) & 1) != 0) {
                x0 = this;
                x1 = askingFleet;
                x19 = traderLocation;
                x2 = traderLocation;
                x20 = cargoClass;
                x21 = askingFleet;
                x22 = this;
                x3 = cargoClass;
                goto L_2108F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCAC) = 1;
            L_2108F4C:
            local_50 = 0;
            local_58 = 0;
            local_30 = f0;
            local_38 = f0;
            if (traderLocation == 0) goto L_210909C;
            if (this.tradeLocationsByTraderId == 0) {
                x0 = this.tradeLocationsByTraderId;
                goto L_210909C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.tradeLocationsByTraderId, MEM32(traderLocation + 0xD8), (sp + 0x58));
            if ((t1 & 1) == 0) goto L_2109068;
            if (0 == 0) {
                x0 = t1;
                goto L_210909C;
            }
            if (*(0x20) == 0) {
                x0 = *(0x20);
                goto L_210909C;
            }
            t2 = System.Collections.Generic.List<FactionTradeNetworkBuy>.GetEnumerator(*(0x20));
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t2;
            x19 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2108FD4:
            t3 = System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2109070;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = 0x3b0b000;
                goto L_2109000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = 0x3b0b000;
            L_2109000:
            t4 = UnityEngine.Object.op_Equality(x23, cargoClass);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2108FD4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2109024;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2109024:
            t5 = UnityEngine.Object.op_Inequality(this, askingFleet);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2108FD4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2109048;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2109048:
            t6 = UnityEngine.Object.op_Inequality(this, 0);
            x0 = t6;
            x19 = (((t6 & 1) != 0 ? x27 : 0) + x19);
            goto L_2108FD4;
            L_2109068:
            x19 = 0;
            goto L_210907C;
            L_2109070:
            System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.Dispose((sp + 0x30));
            L_210907C:
            return x19;
            L_210909C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21090B8;
            L_21090B8:
            if (x1 != 1) {
                x20 = x0;
                goto L_21090EC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) goto L_210907C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_21090EC:
            x21 = 0;
            goto L_21090F8;
            L_21090F8:
            System.Collections.Generic.List.Enumerator<FactionTradeNetworkBuy>.Dispose((sp + 0x30));
            if (x21 != 0) goto L_2109110;
            _Unwind_Resume(x20);
            L_2109110:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210911C Offset: 0x210911C
        public void RegisterBuyingCargo(Fleet fleet, Unit traderLocation, CargoClass cargoClass, int buyingQuantity)
        {
            if ((*(0x3B0BCAD) & 1) != 0) {
                x19 = fleet;
                x2 = traderLocation;
                x20 = cargoClass;
                x21 = buyingQuantity;
                x22 = this;
                x23 = traderLocation;
                x3 = cargoClass;
                x4 = buyingQuantity;
                goto L_2109188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.TradeLocation));
            *(0x3B0BCAD) = 1;
            L_2109188:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.RemoveFleetBuyingCargo(this, fleet);
            local_38 = 0;
            if (traderLocation == 0) goto L_2109338;
            if (this.tradeLocationsByTraderId == 0) {
                x0 = this.tradeLocationsByTraderId;
                goto L_2109338;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.tradeLocationsByTraderId, MEM32(traderLocation + 0xD8), (sp + 0x38));
            if ((t1 & 1) != 0) {
                x0 = t1;
                x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.set_Item()));
                goto L_210921C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.TradeLocation));
            if (x0 == 0) goto L_2109338;
            Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.TradeLocation.ctor(x0);
            MEM64(x0 + 0x18) = traderLocation;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), traderLocation);
            MEM32(x0 + 0x10) = MEM32(traderLocation + 0xD8);
            local_38 = x0;
            if (this.tradeLocationsByTraderId == 0) {
                x0 = this.tradeLocationsByTraderId;
                x1 = MEM32(traderLocation + 0xD8);
                goto L_2109338;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.tradeLocationsByTraderId, MEM32(traderLocation + 0xD8), x0);
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.set_Item()));
            L_210921C:
            if (fleet == 0) goto L_2109338;
            if (this.tradeLocationByFleetId == 0) {
                x0 = this.tradeLocationByFleetId;
                goto L_2109338;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.tradeLocationByFleetId, MEM32(fleet + 0x198), x0);
            if (x0 == 0) goto L_2109338;
            local_28 = 0;
            local_30 = 0;
            local_28 = buyingQuantity;
            local_20 = cargoClass;
            IL2CPP_WRITE_BARRIER((sp + 0x20), cargoClass);
            local_30 = fleet;
            IL2CPP_WRITE_BARRIER(((sp + 0x20) + 0x10), fleet);
            local_0 = cargoClass;
            local_10 = fleet;
            if (MEM64(x0 + 0x20) == 0) goto L_2109338;
            local_40 = cargoClass;
            local_50 = fleet;
            MEM32(MEM64(x0 + 0x20) + 0x1C) = (MEM32(MEM64(x0 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x0 + 0x20) + 0x10) == 0) goto L_2109338;
            if (MEM64(MEM64(x0 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x0 + 0x20) + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.Add());
                x22 = MEM64(x0 + 0x20);
                goto L_21092F8;
            }
            MEM32(MEM64(x0 + 0x20) + 0x18) = (MEM64(MEM64(x0 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x0 + 0x20) + 0x10) + (MEM64(MEM64(x0 + 0x20) + 0x18) * 0x18)) + 0x30) = fleet;
            MEM64((MEM64(MEM64(x0 + 0x20) + 0x10) + (MEM64(MEM64(x0 + 0x20) + 0x18) * 0x18)) + 0x20) = cargoClass;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x0 + 0x20) + 0x10) + (MEM64(MEM64(x0 + 0x20) + 0x18) * 0x18)) + 0x20), 0);
            goto L_2109320;
            L_21092F8:
            local_60 = cargoClass;
            local_70 = fleet;
            System.Collections.Generic.List<FactionTradeNetworkBuy>.AddWithResize(x22, (sp + 0x60));
            L_2109320:
            return;
            L_2109338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210933C Offset: 0x210933C
        public void RemoveFleetBuyingCargo(Fleet fleet)
        {
            if ((*(0x3B0BCAE) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_21093B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCAE) = 1;
            L_21093B8:
            local_28 = 0;
            if (fleet == 0) goto L_21094D4;
            if (this.tradeLocationByFleetId == 0) {
                x0 = this.tradeLocationByFleetId;
                goto L_21094D4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.tradeLocationByFleetId, MEM32(fleet + 0x198), (sp + 0x28));
            if ((t1 & 1) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.Remove()));
                goto L_21094A4;
            }
            if (0 == 0) {
                x0 = t1;
                goto L_21094D4;
            }
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>.Remove()));
            x24 = &slot(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.get_Item()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>.RemoveAt()));
            x8 = 0;
            L_2109410:
            if (MEM64(x8 + 0x20) == 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_21094D4;
            }
            if (x21 >= MEM32(MEM64(x8 + 0x20) + 0x18)) {
                x9 = MEM32(MEM64(x8 + 0x20) + 0x18);
                goto L_210948C;
            }
            System.Collections.Generic.List<FactionTradeNetworkBuy>.get_Item(MEM64(x8 + 0x20), x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2109448;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2109448:
            t2 = UnityEngine.Object.op_Equality(x22, fleet);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_210947C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_21094D4;
            }
            if (*(0x20) == 0) {
                x0 = *(0x20);
                goto L_21094D4;
            }
            System.Collections.Generic.List<FactionTradeNetworkBuy>.RemoveAt(*(0x20), x21);
            x21 = (x21 - 1);
            L_210947C:
            if (0 != 0) {
                x21 = (x21 + 1);
                x8 = 0;
                goto L_2109410;
            }
            goto L_21094D4;
            L_210948C:
            if (x9 != 0) goto L_21094A4;
            if (this.tradeLocationsByTraderId == 0) {
                x0 = this.tradeLocationsByTraderId;
                goto L_21094D4;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.tradeLocationsByTraderId, MEM32(x8 + 0x10));
            L_21094A4:
            if (this.tradeLocationByFleetId == 0) {
                x0 = this.tradeLocationByFleetId;
                goto L_21094D4;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.tradeLocationByFleetId, MEM32(fleet + 0x198));
            return;
            L_21094D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2109564 Offset: 0x2109564
        public bool IsLocked(ActiveAutonomousTradeOrder tradeOrder)
        {
            if ((*(0x3B0BCAF) & 1) != 0) {
                x1 = tradeOrder;
                x19 = this;
                x20 = tradeOrder;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21095A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCAF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21095A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x10);
                x21 = this.lockingTradeOrder;
                goto L_21095B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x10);
            x21 = this.lockingTradeOrder;
            L_21095B4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2109618;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x19);
                goto L_21095DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x19);
            L_21095DC:
            t2 = UnityEngine.Object.op_Inequality(x21, tradeOrder);
            if ((t2 & 1) == 0) goto L_2109618;
            if (MEM64(x19) == 0) {
                x0 = t2;
                goto L_2109634;
            }
            if (MEM64(MEM64(x19) + 0x78) == 0) goto L_2109608;
            if (MEM8(MEM64(MEM64(x19) + 0x78) + 0x20) == 0) goto L_210962C;
            L_2109608:
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0);
            L_2109618:
            x0 = 0;
            L_210961C:
            return x0;
            L_210962C:
            x0 = 1;
            goto L_210961C;
            L_2109634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2109638 Offset: 0x2109638
        internal void ObtainLock(ActiveAutonomousTradeOrder tradeOrder)
        {
            this.lockingTradeOrder = tradeOrder;
            IL2CPP_WRITE_BARRIER((this + 0x10), tradeOrder); // tail call
            return;
        }

        // RVA: 0x2109640 Offset: 0x2109640
        public void .ctor()
        {
            if ((*(0x3B0BCB0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>));
                goto L_2109684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>));
            *(0x3B0BCB0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, FactionTradeNetwork.TradeLocation>));
            L_2109684:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21096F4;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.tradeLocationByFleetId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21096F4;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.tradeLocationsByTraderId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21096F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
