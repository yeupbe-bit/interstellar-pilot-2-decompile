// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1909
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class TradeSearchOperation
    {
        // ---- Fields ----
        private CargoClass bestCargoClass; // 0x10
        private CargoTrader bestBuyLocation; // 0x18
        private CargoTrader bestSellLocation; // 0x20
        private float bestBuyPrice; // 0x28
        private float bestSellPrice; // 0x2C
        private float bestTraderScore; // 0x30
        private int bestEstimatedQuantity; // 0x34
        private static List<WorldNavpoint> pathFindCache; // 0x0
        private HashSet<int> tradeSpecificCargoTypes; // 0x38
        private bool hasFinished; // 0x40
        private AITradeRoute tradeRouteResult; // 0x48
        private ActiveAutonomousTradeOrder tradeObjective; // 0x50
        private Fleet fleet; // 0x58
        private Queue<TradeSearchOperationItem> searchItems; // 0x60
        private TradeSearchOptions <TradeSearchOptions>k__BackingField; // 0x68
        private TradeSearchFleetStats <FleetStats>k__BackingField; // 0x70
        private int searchItemsInitialCount; // 0x78
        private Sector homeSector; // 0x80
        private int maxJumpDistanceFromHomeSector; // 0x88
        private Faction ourFaction; // 0x90
        private bool hasObtainedTradeLock; // 0x98

        // ---- Methods ----

        // RVA: 0x20BD380 Offset: 0x20BD380
        public TradeSearchOptions get_TradeSearchOptions()
        {
            return this.<TradeSearchOptions>k__BackingField;
        }

        // RVA: 0x20BD388 Offset: 0x20BD388
        public void set_TradeSearchOptions(TradeSearchOptions value)
        {
            this.<TradeSearchOptions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x20BD390 Offset: 0x20BD390
        public TradeSearchFleetStats get_FleetStats()
        {
            return this.<FleetStats>k__BackingField;
        }

        // RVA: 0x20BD398 Offset: 0x20BD398
        public void set_FleetStats(TradeSearchFleetStats value)
        {
            this.<FleetStats>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x20BD3A0 Offset: 0x20BD3A0
        public void Initialise(ActiveAutonomousTradeOrder objective)
        {
            if ((*(0x3B0BA0D) & 1) != 0) {
                x19 = this;
                x20 = objective;
                goto L_20BD3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions));
            *(0x3B0BA0D) = 1;
            L_20BD3D0:
            this.hasFinished = 0;
            this.bestCargoClass = 0;
            IL2CPP_WRITE_BARRIER((this + 0x10), 0);
            this.bestBuyLocation = 0;
            IL2CPP_WRITE_BARRIER((this + 0x18), 0);
            this.bestSellLocation = 0;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            this.bestBuyPrice = 0;
            this.bestTraderScore = -0x800001;
            this.tradeRouteResult = 0;
            IL2CPP_WRITE_BARRIER((this + 0x48), 0);
            this.tradeObjective = objective;
            MEM32((this + 0x50) + 0x28) = 0;
            MEM32((this + 0x50) - 0x1C) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x50), objective);
            if (MEM64((this + 0x50)) == 0) goto L_20BD54C;
            this.fleet = MEM64(MEM64((this + 0x50)) + 0x38);
            IL2CPP_WRITE_BARRIER((this + 0x58), MEM64(MEM64((this + 0x50)) + 0x38));
            if (MEM64((this + 0x58)) == 0) goto L_20BD54C;
            this.ourFaction = MEM64(MEM64((this + 0x58)) + 0x148);
            IL2CPP_WRITE_BARRIER((this + 0x90), MEM64(MEM64((this + 0x58)) + 0x148));
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.TryGetTradeNetworkLock(this);
            this.hasObtainedTradeLock = (t1 & 1);
            if (this.fleet == 0) {
                x0 = t1;
                goto L_20BD54C;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(this.fleet);
            if (MEM64((this + 0x58)) == 0) {
                x0 = t2;
                goto L_20BD54C;
            }
            if ((t2 & 1) == 0) {
                x20 = (this + 0x58);
                x21 = (this + 0x50);
                x8 = MEM64((this + 0x58));
                goto L_20BD4B4;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(MEM64((this + 0x58)));
            x1 = t3;
            x20 = (this + 0x58);
            x21 = (this + 0x50);
            goto L_20BD4B8;
            L_20BD4B4:
            x1 = MEM64(x8 + 0x20);
            L_20BD4B8:
            this.homeSector = x1;
            IL2CPP_WRITE_BARRIER((this + 0x80), x1);
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_20BD54C;
            }
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(MEM64(x21));
            MEM32((this + 0x70) + 0x18) = t4;
            if (this.<FleetStats>k__BackingField != 0) goto L_20BD500;
            t5 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchFleetStats.Create(MEM64(x20));
            MEM64((this + 0x70)) = t5;
            IL2CPP_WRITE_BARRIER((this + 0x70), t5);
            L_20BD500:
            if (this.<TradeSearchOptions>k__BackingField == 0) {
                x19 = (this + 0x68);
                goto L_20BD514;
            }
            return;
            L_20BD514:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions));
            if (x0 == 0) goto L_20BD54C;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions.ctor(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_20BD54C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BD550 Offset: 0x20BD550
        private bool TryGetTradeNetworkLock()
        {
            if ((*(0x3B0BA0E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20BD57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA0E) = 1;
            L_20BD57C:
            if (this.ourFaction == 0) goto L_20BD610;
            if (MEM64(this.ourFaction + 0x18) == 0) goto L_20BD600;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.tradeObjective;
                goto L_20BD5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.tradeObjective;
            L_20BD5A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20BD600;
            if (this.ourFaction == 0) {
                x0 = t1;
                goto L_20BD610;
            }
            if (MEM64(this.ourFaction + 0x18) == 0) {
                x0 = MEM64(this.ourFaction + 0x18);
                goto L_20BD610;
            }
            t2 = Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.IsLocked(MEM64(this.ourFaction + 0x18), this.tradeObjective);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20BD5E4;
            }
            x0 = 0;
            goto L_20BD604;
            L_20BD5E4:
            if (this.ourFaction == 0) goto L_20BD610;
            if (MEM64(this.ourFaction + 0x18) == 0) {
                x0 = MEM64(this.ourFaction + 0x18);
                goto L_20BD610;
            }
            MEM64(MEM64(this.ourFaction + 0x18) + 0x10) = this.tradeObjective;
            IL2CPP_WRITE_BARRIER((MEM64(this.ourFaction + 0x18) + 0x10), this.tradeObjective);
            L_20BD600:
            x0 = 1;
            L_20BD604:
            return x0;
            L_20BD610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BD614 Offset: 0x20BD614
        public void InitialiseAndStartSearch(ActiveAutonomousTradeOrder objective)
        {
            if ((*(0x3B0BA0F) & 1) != 0) {
                x19 = this;
                x20 = objective;
                goto L_20BD644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>.get_Count()));
            *(0x3B0BA0F) = 1;
            L_20BD644:
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.Initialise(this, objective);
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.PopulateSearchItems(this);
            if (this.searchItems == 0) goto L_20BD67C;
            if (MEM32(this.searchItems + 0x20) != 0) goto L_20BD670;
            this.hasFinished = 1;
            L_20BD670:
            return;
            L_20BD67C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BD680 Offset: 0x20BD680
        public void PopulateSearchItems()
        {
            if ((*(0x3B0BA10) & 1) != 0) {
                x19 = this;
                goto L_20BD768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0BA10) = 1;
            L_20BD768:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_20BDB5C;
            }
            System.Collections.Generic.Queue<TradeSearchOperationItem>.Clear(this.searchItems);
            if (this.fleet == 0) goto L_20BDB5C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x148);
                goto L_20BD7B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.fleet + 0x148);
            L_20BD7B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20BDAE0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.PopulateSpecificCargoTypesCache(this);
            if (x20 == 0) goto L_20BDB5C;
            Pixelfactor.IP.Engine.Factions.Faction.RecacheValidTradeTargetIfNeeded(x20);
            if (MEM64(x20 + 0xB0) == 0) {
                x0 = MEM64(x20 + 0xB0);
                goto L_20BDB5C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0xB0));
            local_50 = local_70;
            local_60 = local_80;
            x0 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = ((sp + 0x18) + 8);
            x26 = 1;
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            L_20BD834:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20BDACC;
            }
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.IsValidBuyLocation(t3, x22);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20BD834;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_20BDB50;
            }
            t5 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (t5 == 0) {
                x0 = t5;
                x23 = t5;
                goto L_20BDB54;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t5;
                x24 = MEM64(t5 + 0x20);
                x25 = this.homeSector;
                goto L_20BD894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t5;
            x24 = MEM64(t5 + 0x20);
            x25 = this.homeSector;
            L_20BD894:
            t6 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20BD8E4;
            }
            if (this.fleet == 0) {
                x0 = t6;
                goto L_20BDB60;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = t6;
                goto L_20BDB64;
            }
            if (MEM64(MEM64(this.fleet + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this.fleet + 0x148) + 0xA0);
                goto L_20BDB68;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(MEM64(this.fleet + 0x148) + 0xA0), this.homeSector, MEM64(x23 + 0x20));
            if (t7 == 0) {
                x0 = t7;
                goto L_20BD834;
            }
            if (MEM32(t7 + 0x10) > this.maxJumpDistanceFromHomeSector) {
                x0 = t7;
                goto L_20BD834;
            }
            x0 = t7;
            L_20BD8E4:
            if (this.fleet == 0) goto L_20BDB58;
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                x24 = MEM64(this.fleet + 0xB0);
                goto L_20BD908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            x24 = MEM64(this.fleet + 0xB0);
            L_20BD908:
            t8 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.CanAllGroupUnitsDockAtUnitIgnoreOccupancy(x24, x23);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20BD834;
            }
            t9 = Pixelfactor.IP.Engine.CargoTrader.get_SoldTradableCargoClasses(x22);
            if (t9 == 0) {
                x0 = t9;
                goto L_20BDB6C;
            }
            t10 = System.Collections.Generic.HashSet<int>.GetEnumerator(t9);
            local_30 = local_0;
            local_40 = local_10;
            x0 = t10;
            L_20BD94C:
            t11 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x30));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20BDA40;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20BD970;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20BD970:
            if (local_b7fb != 0) goto L_20BD984;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            local_b7fb = x26;
            L_20BD984:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20BD998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20BD998:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20BDA70;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), x23);
            if (this.tradeSpecificCargoTypes == 0) {
                x24 = t12;
                goto L_20BD9CC;
            }
            t13 = System.Collections.Generic.HashSet<int>.Contains(this.tradeSpecificCargoTypes, x23);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_20BD94C;
            }
            x24 = t12;
            L_20BD9CC:
            t14 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.CanTradeCargoClass(this, x24);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20BD94C;
            }
            MEM64(x21) = 0;
            MEM64(x21 + 0x8) = 0;
            local_18 = x22;
            IL2CPP_WRITE_BARRIER((sp + 0x18), x22);
            local_20 = x24;
            IL2CPP_WRITE_BARRIER(x21, x24);
            local_0 = x22;
            local_10 = 0;
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_20BDA78;
            }
            local_70 = x22;
            local_80 = 0;
            System.Collections.Generic.Queue<TradeSearchOperationItem>.Enqueue(this.searchItems, (sp + 0x70));
            goto L_20BD94C;
            L_20BDA40:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x30));
            if (0 != 0) {
                x23 = 0;
                goto L_20BDB70;
            }
            if (3 == 3) {
                x23 = 0;
                goto L_20BD834;
            }
            if (3 == 0) {
                x23 = 0;
                goto L_20BD834;
            }
            goto L_20BDB10;
            L_20BDA70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BDB50;
            L_20BDA78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BDB50;
            L_20BDACC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_20BDAE0:
            if (this.searchItems == 0) goto L_20BDB5C;
            this.searchItemsInitialCount = MEM32(this.searchItems + 0x20);
            L_20BDAF0:
            return;
            L_20BDB10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            goto L_20BDAF0;
            L_20BDB50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDB70:
            il2cpp_helper_0xAF5570(x23);
            goto L_20BDBCC;
            L_20BDBCC:
            if (x1 != 1) {
                x22 = x0;
                goto L_20BDC0C;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t15) == 0) goto L_20BDAE0;
            il2cpp_helper_0xAF5570(MEM64(t15));
            x22 = x0;
            L_20BDC0C:
            x20 = 0;
            goto L_20BDC18;
            L_20BDC18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x20 != 0) goto L_20BDC38;
            _Unwind_Resume(x22);
            L_20BDC38:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20BE084 Offset: 0x20BE084
        private bool CanTradeCargoClass(CargoClass cargoClass)
        {
            if ((*(0x3B0BA11) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_20BE0B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0BA11) = 1;
            L_20BE0B4:
            if (this.tradeObjective == 0) goto L_20BE118;
            if (MEM64(this.tradeObjective + 0x70) == 0) goto L_20BE118;
            if (MEM8(MEM64(this.tradeObjective + 0x70) + 0x5C) == 0) goto L_20BE0F4;
            if (this.tradeSpecificCargoTypes == 0) {
                x0 = this.tradeSpecificCargoTypes;
                goto L_20BE10C;
            }
            if (cargoClass == 0) {
                x0 = this.tradeSpecificCargoTypes;
                goto L_20BE118;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.tradeSpecificCargoTypes, MEM32(cargoClass + 0x60)); // tail call
            L_20BE0F4:
            if (this.ourFaction == 0) {
                x0 = this.ourFaction;
                goto L_20BE118;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.WillTradeCargoType(this.ourFaction, cargoClass); // tail call
            L_20BE10C:
            return x0;
            L_20BE118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BE194 Offset: 0x20BE194
        public float GetSearchPercentageComplete()
        {
            if ((*(0x3B0BA12) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20BE1C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>.get_Count()));
            *(0x3B0BA12) = 1;
            L_20BE1C0:
            if (this.searchItemsInitialCount == 0) goto L_20BE1EC;
            if (this.searchItems == 0) goto L_20BE1FC;
            goto L_20BE1F0;
            L_20BE1EC:
            L_20BE1F0:
            return x0;
            L_20BE1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BE200 Offset: 0x20BE200
        public void ProcessUntilCompletion()
        {
            if (this.hasFinished != 0) goto L_20BE230;
            f8 = *(0x2ADDD84);
            x19 = this;
            L_20BE21C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.Process(this, x1);
            if (this.hasFinished == 0) goto L_20BE21C;
            L_20BE230:
            return;
        }

        // RVA: 0x20BE23C Offset: 0x20BE23C
        public void Process(float elapsedTime)
        {
            if ((*(0x3B0BA13) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_20BE270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>.get_Count()));
            *(0x3B0BA13) = 1;
            f8 = f0;
            L_20BE270:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetTradeSearchesCount(this, x1);
            if (t1 < 1) goto L_20BE2AC;
            x0 = t1;
            x20 = t1;
            L_20BE288:
            if (this.searchItems == 0) goto L_20BE2D0;
            if (MEM32(this.searchItems + 0x20) < 1) goto L_20BE2BC;
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.ProcessNextItem(this);
            if (MEM32(this.searchItems + 0x20) != 1) {
                x20 = (x20 - 1);
                goto L_20BE288;
            }
            L_20BE2AC:
            return;
            L_20BE2BC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.OnNoMoreSearchItems(this); // tail call
            return;
            L_20BE2D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BE2D4 Offset: 0x20BE2D4
        private int GetTradeSearchesCount(float elapsedTime)
        {
            if ((*(0x3B0BA14) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20BE310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BA14) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20BE310:
            t1 = Pixelfactor.IP.Engine.Core.FleetExtensions.IsPlayerFaction(this.fleet);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_20BE334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_20BE334:
            if (*(0x3B067FB) != 0) goto L_20BE354;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20BE354:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20BE368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20BE368:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20BE404;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20BE404;
            }
            if ((x19 & 1) == 0) {
                x0 = t2;
                goto L_20BE398;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t2 + 0x40);
                goto L_20BE3BC;
            }
            f9 = MEM32(t2 + 0x40);
            x19 = 0x3b07000;
            goto L_20BE3A8;
            L_20BE398:
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(x0 + 0x38);
                goto L_20BE3BC;
            }
            f9 = MEM32(x0 + 0x38);
            x19 = 0x3b07000;
            L_20BE3A8:
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x19 + 0x29D) = 1;
            L_20BE3BC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_20BE3D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_20BE3D8:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_20BE404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BE408 Offset: 0x20BE408
        private void ProcessNextItem()
        {
            if ((*(0x3B0BA15) & 1) != 0) {
                x19 = this;
                goto L_20BE488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0BA15) = 1;
            L_20BE488:
            local_70 = 0;
            local_78 = 0;
            if (this.hasObtainedTradeLock == 0) goto L_20BE790;
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_20BEA68;
            }
            t1 = System.Collections.Generic.Queue<TradeSearchOperationItem>.Dequeue(this.searchItems);
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.IsValidBuyLocation(t1, x21);
            if ((t2 & 1) == 0) goto L_20BE7A0;
            if (x21 == 0) {
                x0 = t2;
                goto L_20BEA68;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x21);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                x22 = t3;
                x23 = this.ourFaction;
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_20BE4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = 0x3b0b000;
            x22 = t3;
            x23 = this.ourFaction;
            x28 = &slot(typeof(UnityEngine.Object));
            L_20BE4F4:
            t4 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t4 & 1) != 0) goto L_20BE7A0;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                goto L_20BE524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            L_20BE524:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20BEA68;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_20BE554;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_20BE554:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_20BEA68;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.fleet) + 0x1B8))(this.fleet, MEM64(MEM64(this.fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) {
                x0 = t5;
                goto L_20BEA68;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x1B8))(x22, MEM64(MEM64(x22) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x23 = MEM64(this.fleet + 0x20);
                x24 = MEM64(x22 + 0x20);
                x25 = MEM64(MEM64(local_b0 + 0xB8));
                x26 = this.ourFaction;
                goto L_20BE5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x23 = MEM64(this.fleet + 0x20);
            x24 = MEM64(x22 + 0x20);
            x25 = MEM64(MEM64(local_b0 + 0xB8));
            x26 = this.ourFaction;
            L_20BE5C4:
            t7 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.Pathfind(x23, x24, x26, 0, x25, 0, x6);
            if (((t7 >> 32) & 1) == 0) goto L_20BE7A0;
            if (this.<TradeSearchOptions>k__BackingField == 0) {
                x0 = t7;
                goto L_20BEA68;
            }
            if (MEM8(this.<TradeSearchOptions>k__BackingField + 0x10) != 0) {
                f14 = 0;
                x0 = t7;
                goto L_20BE624;
            }
            if (this.<FleetStats>k__BackingField == 0) {
                x0 = t7;
                goto L_20BEA68;
            }
            f14 = (MEM32(this.<FleetStats>k__BackingField + 0x18) * x1);
            x0 = t7;
            L_20BE624:
            if (this.fleet == 0) goto L_20BEA68;
            if (MEM64(this.fleet + 0x138) == 0) goto L_20BEA68;
            if (this.tradeObjective == 0) {
                x0 = this.tradeObjective;
                goto L_20BEA68;
            }
            t8 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this.tradeObjective);
            if (this.fleet == 0) {
                x0 = t8;
                goto L_20BEA68;
            }
            if (MEM64(MEM64(this.fleet + 0x138) + 0x440) == 0) {
                x0 = t8;
                goto L_20BEA68;
            }
            if (this.ourFaction == 0) {
                x0 = t8;
                goto L_20BEA68;
            }
            if (MEM64(x21 + 0x20) == 0) {
                x0 = t8;
                goto L_20BEA68;
            }
            if (MEM64(MEM64(x21 + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x21 + 0x20) + 0xC8);
                goto L_20BEA68;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(MEM64(x21 + 0x20) + 0xC8), x20);
            if (t9 == 0) goto L_20BE7A0;
            if (this.ourFaction == 0) {
                x0 = t9;
                goto L_20BEA68;
            }
            if (MEM64(this.ourFaction + 0x18) == 0) {
                f10 = MEM32(MEM64(MEM64(this.fleet + 0x138) + 0x440) + 0x4C);
                f12 = (MEM32(this.ourFaction + 0x148) >= 0 ? min(MEM32(this.ourFaction + 0x148), ?) : 0);
                f15 = MEM32(MEM64(MEM64(this.fleet + 0x138) + 0x440) + 0x48);
                f9 = ?;
                x0 = MEM64(this.ourFaction + 0x18);
                x23 = t8;
                x24 = MEM64(MEM64(this.fleet + 0x138) + 0x440);
                x25 = MEM64(this.fleet + 0xB0);
                x26 = t9;
                goto L_20BE6CC;
            }
            t10 = Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.GetQuantityOfCargoClassBeingBoughtAt(MEM64(this.ourFaction + 0x18), this.fleet, x22, x20);
            f10 = MEM32(MEM64(MEM64(this.fleet + 0x138) + 0x440) + 0x4C);
            f12 = (MEM32(this.ourFaction + 0x148) >= 0 ? min(MEM32(this.ourFaction + 0x148), ?) : 0);
            f15 = MEM32(MEM64(MEM64(this.fleet + 0x138) + 0x440) + 0x48);
            f9 = ?;
            x0 = t10;
            x23 = t8;
            x24 = MEM64(MEM64(this.fleet + 0x138) + 0x440);
            x25 = MEM64(this.fleet + 0xB0);
            x26 = (t9 - t10);
            L_20BE6CC:
            if (this.<FleetStats>k__BackingField == 0) goto L_20BEA68;
            if (this.tradeObjective == 0) {
                x0 = this.tradeObjective;
                goto L_20BEA68;
            }
            t11 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetMinBuyQuantity(this.tradeObjective, x20, 0);
            if (x26 < t11) goto L_20BE7A0;
            if (this.<FleetStats>k__BackingField == 0) {
                x0 = t11;
                goto L_20BEA68;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                f8 = MEM32(this.<FleetStats>k__BackingField + 0x10);
                x0 = local_b0;
                x27 = t11;
                goto L_20BE714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            f8 = MEM32(this.<FleetStats>k__BackingField + 0x10);
            x27 = t11;
            L_20BE714:
            if (x20 == 0) goto L_20BEA68;
            local_7c = 0;
            local_54 = (((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) < x26 ? ((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) : x26);
            if (this.fleet == 0) goto L_20BEA68;
            t12 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(x21, x20, MEM64(this.fleet + 0x148), -1, x27, (sp + 0x7c));
            if ((t12 & 1) == 0) goto L_20BE7A0;
            if (this.<TradeSearchOptions>k__BackingField == 0) {
                x0 = t12;
                goto L_20BEA68;
            }
            if (MEM8(this.<TradeSearchOptions>k__BackingField + 0x11) == 0) {
                x0 = t12;
                goto L_20BE7D0;
            }
            f0 = 0x42c80000;
            x0 = t12;
            goto L_20BE7FC;
            L_20BE790:
            t13 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.TryGetTradeNetworkLock(this);
            this.hasObtainedTradeLock = (t13 & 1);
            L_20BE7A0:
            return;
            L_20BE7D0:
            if (this.ourFaction == 0) goto L_20BEA68;
            if (MEM32(local_b0 + 0xE0) != 0) {
                f8 = MEM32(this.ourFaction + 0x148);
                goto L_20BE7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            f8 = MEM32(this.ourFaction + 0x148);
            L_20BE7EC:
            t14 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetObscuredPrice(x24, x20, x2);
            f0 = t14;
            L_20BE7FC:
            if (this.<FleetStats>k__BackingField == 0) goto L_20BEA68;
            if (MEM32(this.<FleetStats>k__BackingField + 0x14) <= 0) {
                f8 = (f0 * (0 * (float)((((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) < x26 ? ((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) : x26))));
                goto L_20BE85C;
            }
            f8 = ((f0 * (0 * (float)((((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) < x26 ? ((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) : x26)))) * (f9 - (MEM32(x24 + 0x58) * ((((MEM32(x20 + 0x64) * (float)(x26)) / MEM32(this.<FleetStats>k__BackingField + 0x14)) >= 0 ? (((MEM32(x20 + 0x64) * (float)(x26)) / MEM32(this.<FleetStats>k__BackingField + 0x14)) > MEM32(x24 + 0x5C) ? MEM32(x24 + 0x5C) : ((MEM32(x20 + 0x64) * (float)(x26)) / MEM32(this.<FleetStats>k__BackingField + 0x14))) : 0) / MEM32(x24 + 0x5C)))));
            L_20BE85C:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = MEM64(x22 + 0xA8);
                x26 = this.ourFaction;
                goto L_20BE874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = MEM64(x22 + 0xA8);
            x26 = this.ourFaction;
            L_20BE874:
            t15 = UnityEngine.Object.op_Equality(x22, x26);
            if ((t15 & 1) == 0) goto L_20BE894;
            f8 = (f8 * (f9 - MEM32(x24 + 0xE4)));
            L_20BE894:
            t16 = UnityEngine.Random.get_value();
            local_74 = 0;
            local_78 = 0;
            if (this.fleet == 0) goto L_20BEA68;
            local_4c = x23;
            t17 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x21);
            if (t17 == 0) {
                x0 = t17;
                goto L_20BEA68;
            }
            local_50 = f10;
            t18 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x21);
            if (t18 == 0) {
                x0 = t18;
                goto L_20BEA68;
            }
            local_44 = t16;
            local_4c = f8;
            t19 = INDIRECT_CALL(MEM64(MEM64(t18) + 0x1B8))(t18, MEM64(MEM64(t18) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.<FleetStats>k__BackingField == 0) {
                x0 = t19;
                goto L_20BEA68;
            }
            if (this.<TradeSearchOptions>k__BackingField == 0) {
                x0 = t19;
                goto L_20BEA68;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f13 = MEM32(this.<FleetStats>k__BackingField + 0x18);
                f8 = f12;
                f9 = f0;
                x22 = MEM8(this.<TradeSearchOptions>k__BackingField + 0x11);
                x23 = MEM64(t17 + 0x20);
                x24 = MEM64(this.fleet + 0x138);
                x26 = this.ourFaction;
                x27 = this.homeSector;
                goto L_20BE934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            f10 = f1;
            f11 = f2;
            f13 = MEM32(this.<FleetStats>k__BackingField + 0x18);
            f8 = f12;
            f9 = f0;
            x22 = MEM8(this.<TradeSearchOptions>k__BackingField + 0x11);
            x23 = MEM64(t17 + 0x20);
            x24 = MEM64(this.fleet + 0x138);
            x26 = this.ourFaction;
            x27 = this.homeSector;
            L_20BE934:
            local_10 = (x22 != 0 ? 1 : 0);
            local_0 = x25;
            local_20 = (sp + 0x74);
            local_28 = (sp + 0x70);
            local_18 = (sp + 0x78);
            local_8 = (x29 != 0 ? 1 : 0);
            t20 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetBestSellLocation(x24, x26, x27, x23, f8, x20, (((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) < x26 ? ((f8 / MEM32(x20 + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f8 / MEM32(x20 + 0x64))))) : x26), x21);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t20;
                goto L_20BE9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t20;
            L_20BE9B4:
            t21 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t21 & 1) == 0) goto L_20BE7A0;
            if (((f14 - (local_48 * (((f10 + ((f15 - f10) * f8)) * t16) + ?))) + 0) <= this.bestTraderScore) goto L_20BE7A0;
            this.bestBuyPrice = (0 * (float)(MEM32(x20 + 0x28)));
            this.bestSellPrice = (0 * (float)(MEM32(x20 + 0x28)));
            this.bestSellLocation = x22;
            IL2CPP_WRITE_BARRIER((this + 0x20), x22);
            this.bestBuyLocation = x21;
            IL2CPP_WRITE_BARRIER((this + 0x18), x21);
            this.bestCargoClass = x20;
            MEM32((this + 0x10) + 0x20) = ((f14 - (local_48 * (((f10 + ((f15 - f10) * f8)) * t16) + ?))) + 0);
            IL2CPP_WRITE_BARRIER((this + 0x10), x20);
            MEM32((this + 0x10) + 0x24) = 0;
            goto L_20BE7A0;
            L_20BEA68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BEB84 Offset: 0x20BEB84
        public static int GetMaxPurchasable(CargoClass cargoClass, int quantityAvailable, float fleetCargoSpace)
        {
            if (cargoClass == 0) {
                x0 = cargoClass;
                x1 = quantityAvailable;
                x2 = fleetCargoSpace;
                goto L_20BEBBC;
            }
            return (((f0 / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f0 / MEM32(cargoClass + 0x64))))) < quantityAvailable ? ((f0 / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((f0 / MEM32(cargoClass + 0x64))))) : quantityAvailable);
            L_20BEBBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BEA6C Offset: 0x20BEA6C
        private void OnNoMoreSearchItems()
        {
            if ((*(0x3B0BA16) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20BEAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA16) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20BEAAC:
            this.hasFinished = 1;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.bestCargoClass;
                goto L_20BEAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.bestCargoClass;
            L_20BEAC8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20BEB74;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            if (x0 == 0) goto L_20BEB80;
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute.ctor(x0);
            if (this.bestCargoClass == 0) goto L_20BEB80;
            MEM32(x0 + 0x30) = (this.bestSellPrice / (float)(MEM32(this.bestCargoClass + 0x28)));
            MEM32(x0 + 0x18) = (this.bestBuyPrice / (float)(MEM32(this.bestCargoClass + 0x28)));
            MEM64(x0 + 0x10) = this.bestBuyLocation;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this.bestBuyLocation);
            MEM64(x0 + 0x28) = this.bestSellLocation;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this.bestSellLocation);
            MEM64(x0 + 0x20) = this.bestCargoClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this.bestCargoClass);
            MEM64(x0 + 0x34) = this.bestTraderScore;
            this.tradeRouteResult = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0); // tail call
            return;
            L_20BEB74:
            return;
            L_20BEB80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BDEDC Offset: 0x20BDEDC
        private bool IsValidBuyLocation(CargoTrader trader)
        {
            if ((*(0x3B0BA17) & 1) != 0) {
                x1 = trader;
                x19 = trader;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20BDF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA17) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20BDF1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20BDF2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20BDF2C:
            t1 = UnityEngine.Object.op_Inequality(trader, 0);
            if ((t1 & 1) == 0) goto L_20BDFA0;
            if (trader == 0) {
                x0 = t1;
                goto L_20BDFB0;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(trader);
            if (t2 == 0) {
                x0 = t2;
                goto L_20BDFB0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(t2 + 0xA8);
                goto L_20BDF6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(t2 + 0xA8);
            L_20BDF6C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20BDFA0;
            t4 = Pixelfactor.IP.Engine.CargoTrader.get_SoldTradableCargoClasses(trader);
            if (t4 == 0) {
                x0 = t4;
                goto L_20BDFB0;
            }
            x0 = (MEM32(t4 + 0x20) > 0 ? 1 : 0);
            goto L_20BDFA4;
            L_20BDFA0:
            x0 = 0;
            L_20BDFA4:
            return x0;
            L_20BDFB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BDC44 Offset: 0x20BDC44
        private void PopulateSpecificCargoTypesCache()
        {
            if ((*(0x3B0BA18) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20BDCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA18) = 1;
            L_20BDCDC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.tradeObjective == 0) goto L_20BDE20;
            if (MEM64(this.tradeObjective + 0x70) == 0) goto L_20BDE20;
            if (MEM8(MEM64(this.tradeObjective + 0x70) + 0x5C) == 0) goto L_20BDE64;
            if (this.tradeSpecificCargoTypes == 0) {
                x20 = (this + 0x38);
                goto L_20BDD1C;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.tradeSpecificCargoTypes);
            x20 = (this + 0x38);
            goto L_20BDD58;
            L_20BDD1C:
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20BDE20;
            System.Collections.Generic.HashSet<int>.ctor(x0, 8);
            MEM64(x20) = x0;
            IL2CPP_WRITE_BARRIER(x20, x0);
            L_20BDD58:
            if (this.tradeObjective == 0) goto L_20BDE20;
            if (MEM64(this.tradeObjective + 0x70) == 0) goto L_20BDE20;
            if (MEM64(MEM64(this.tradeObjective + 0x70) + 0x60) == 0) {
                x0 = MEM64(MEM64(this.tradeObjective + 0x70) + 0x60);
                goto L_20BDE20;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.tradeObjective + 0x70) + 0x60));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_20BDDB4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20BDE08;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = x0;
                goto L_20BDDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = x0;
            L_20BDDD8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20BDDB4;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_20BDE18;
            }
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20BDE1C;
            }
            t4 = System.Collections.Generic.HashSet<int>.Add(MEM64(x20), MEM32(x21 + 0x60));
            x0 = t4;
            goto L_20BDDB4;
            L_20BDE08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20BDE74;
            L_20BDE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BDE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BDE38;
            L_20BDE38:
            if (x1 != 1) {
                x20 = x0;
                goto L_20BDE8C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x21 = MEM64(t5);
                goto L_20BDE94;
            }
            L_20BDE64:
            this.tradeSpecificCargoTypes = 0;
            IL2CPP_WRITE_BARRIER((this + 0x38), 0);
            L_20BDE74:
            return;
            L_20BDE8C:
            x21 = 0;
            goto L_20BDEA0;
            L_20BDE94:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_20BDEA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20BDEB8;
            _Unwind_Resume(x20);
            L_20BDEB8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20BF2FC Offset: 0x20BF2FC
        public AITradeRoute get_Result()
        {
            return this.tradeRouteResult;
        }

        // RVA: 0x20BF304 Offset: 0x20BF304
        public bool get_HasFinished()
        {
            return this.hasFinished;
        }

        // RVA: 0x20BEC24 Offset: 0x20BEC24
        public static CargoTrader GetBestSellLocation(EngineASX engine, Faction ourFaction, Sector homeSector, Sector currentSector, Vector3 currentSectorPosition, int maxJumpDist, float distanceScorePerMetre, CargoClass cargoClass, int quantityToSell, float minPriceMultiplier, CargoTrader buyLocation, List<ShipHullType> hullTypes, bool ignoreDistanceCost, bool ignoreProfitability, out float bestTraderPriceMultiplier, out float bestTraderScore, out int bestTraderMaxBuyable)
        {
            local_5c = distanceScorePerMetre;
            if ((*(0x3B0BA19) & 1) != 0) {
                f10 = f2;
                f11 = f1;
                f12 = f0;
                f8 = f4;
                f9 = f3;
                x0 = engine;
                x1 = ourFaction;
                x19 = engine;
                x2 = homeSector;
                x20 = cargoClass;
                x22 = maxJumpDist;
                x23 = homeSector;
                x24 = currentSectorPosition;
                x26 = ourFaction;
                x27 = currentSector;
                x3 = currentSector;
                x4 = currentSectorPosition;
                x5 = maxJumpDist;
                x6 = distanceScorePerMetre;
                x7 = cargoClass;
                goto L_20BED0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0BA19) = 1;
            f10 = f2;
            f11 = f1;
            f12 = f0;
            f8 = f4;
            f9 = f3;
            L_20BED0C:
            local_88 = 0;
            local_90 = 0;
            local_80 = 0;
            local_7c = 0;
            MEM32(x28) = 0;
            local_b0 = 0;
            MEM32(x25) = 0;
            if (engine == 0) goto L_20BF1F0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(engine + 0x440);
                goto L_20BED44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(engine + 0x440);
            L_20BED44:
            t1 = UnityEngine.Object.op_Equality(ourFaction, 0);
            if ((t1 & 1) != 0) {
                x8 = 0;
                goto L_20BF1AC;
            }
            if ((local_150 & 1) == 0) {
                x0 = t1;
                goto L_20BED74;
            }
            if (ourFaction == 0) {
                x0 = t1;
                goto L_20BF1F0;
            }
            local_1c = 0x42c80000;
            goto L_20BEDA8;
            L_20BED74:
            if (ourFaction == 0) goto L_20BF1F0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                f13 = MEM32(ourFaction + 0x148);
                goto L_20BED94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            f13 = MEM32(ourFaction + 0x148);
            L_20BED94:
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetObscuredPrice(x19, maxJumpDist, x2);
            local_1c = t2;
            L_20BEDA8:
            local_20 = x19;
            local_28 = x28;
            local_8 = x29;
            local_10 = x25;
            local_4c = currentSectorPosition;
            Pixelfactor.IP.Engine.Factions.Faction.RecacheValidTradeTargetIfNeeded(ourFaction);
            if (MEM64(ourFaction + 0xB0) == 0) {
                x0 = MEM64(ourFaction + 0xB0);
                goto L_20BF1F0;
            }
            local_34 = local_148;
            local_38 = local_140;
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(ourFaction + 0xB0));
            local_50 = 0;
            local_80 = local_60;
            local_90 = local_70;
            x0 = t3;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_20BEE0C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20BF194;
            }
            if (x29 == 0) {
                x0 = t4;
                goto L_20BF1E4;
            }
            t5 = Pixelfactor.IP.Engine.CargoTrader.get_BoughtCargoClasses(x29);
            if (maxJumpDist == 0) {
                x0 = t5;
                goto L_20BF1E8;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_20BF1E0;
            }
            t6 = System.Collections.Generic.HashSet<int>.Contains(t5, MEM32(maxJumpDist + 0x60));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20BEE0C;
            }
            t7 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x29);
            if (t7 == 0) {
                x0 = t7;
                goto L_20BF1EC;
            }
            if (MEM8(t7 + 0x30) == 0) {
                x0 = t7;
                goto L_20BEE0C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = t7;
                goto L_20BEE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = t7;
            L_20BEE7C:
            t8 = UnityEngine.Object.op_Equality(x29, cargoClass);
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_20BEE0C;
            }
            t9 = Pixelfactor.IP.Engine.CargoTrader.GetMaxBuyable(x29, distanceScorePerMetre, ourFaction, maxJumpDist);
            if (t9 < 1) {
                x0 = t9;
                goto L_20BEE0C;
            }
            local_7c = 0;
            t10 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(x29, maxJumpDist, ourFaction, 1, t9, (sp + 0x7c));
            if (0 < 0) {
                x0 = t10;
                goto L_20BEE0C;
            }
            if (((t10 ^ 1) & 1) != 0) {
                x0 = t10;
                goto L_20BEE0C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = MEM64(x24 + 0x20);
                x28 = t9;
                goto L_20BEF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = MEM64(x24 + 0x20);
            x28 = t9;
            L_20BEF08:
            t11 = UnityEngine.Object.op_Inequality(x25, homeSector);
            if ((t11 & 1) == 0) goto L_20BEF5C;
            local_4c = (currentSectorPosition >= 0 ? currentSectorPosition : 0x3e7);
            if (MEM64(ourFaction + 0xA0) == 0) {
                x0 = MEM64(ourFaction + 0xA0);
                goto L_20BF1F8;
            }
            t12 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(ourFaction + 0xA0), homeSector, MEM64(x24 + 0x20));
            if (t12 == 0) {
                x0 = t12;
                goto L_20BEE0C;
            }
            if (MEM32(t12 + 0x10) > (currentSectorPosition >= 0 ? currentSectorPosition : 0x3e7)) {
                x0 = t12;
                goto L_20BEE0C;
            }
            L_20BEF5C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation);
                goto L_20BEF80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            x0 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation);
            L_20BEF80:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20BF1FC;
            local_40 = currentSector;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_20BEFB4;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_20BEFB4:
            t13 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x1B8))(x24, MEM64(MEM64(x24) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xE0) != 0) {
                f13 = f2;
                f14 = f0;
                f15 = f1;
                x25 = MEM64(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xB8));
                x27 = MEM64(x24 + 0x20);
                goto L_20BF000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            f13 = f2;
            f14 = f0;
            f15 = f1;
            x25 = MEM64(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xB8));
            x27 = MEM64(x24 + 0x20);
            L_20BF000:
            t14 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.Pathfind(currentSector, x27, ourFaction, 0, x25, 0, x6);
            if (((t14 >> 32) & 1) == 0) {
                x0 = t14;
                goto L_20BEE0C;
            }
            if ((local_148 & 1) != 0) {
                f13 = 0;
                goto L_20BF058;
            }
            f13 = ((x1 * f9) + 0);
            L_20BF058:
            if (local_140 == 0) goto L_20BF088;
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) goto L_20BF078;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            L_20BF078:
            t15 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.CanAllGroupUnitsDockAtUnitIgnoreOccupancy(local_140, x24);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_20BEE0C;
            }
            L_20BF088:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = MEM64(x24 + 0xA8);
                goto L_20BF0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = MEM64(x24 + 0xA8);
            L_20BF0A8:
            t16 = UnityEngine.Object.op_Equality(x24, ourFaction);
            if ((t16 & 1) == 0) {
                f14 = ((t2 * f14) * (float)(x28));
                goto L_20BF0E4;
            }
            if (x19 == 0) {
                x0 = t16;
                goto L_20BF200;
            }
            f14 = (((t2 * f14) * (float)(x28)) * (MEM32(x19 + 0xE4) + ?));
            L_20BF0E4:
            if (MEM8(maxJumpDist + 0x4A) == 0) goto L_20BF128;
            t17 = Pixelfactor.IP.Engine.CargoTrader.GetStockLevelsForCargoPercent(x29, maxJumpDist);
            if (x19 == 0) goto L_20BF1F4;
            if (t17 >= 0) goto L_20BF128;
            f14 = (f14 * ((MEM32(x19 + 0x60) * (? - (t17 / MEM32(x19 + 0x60)))) + ?));
            L_20BF128:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f15 = MEM32(maxJumpDist + 0x1C);
                goto L_20BF144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f15 = MEM32(maxJumpDist + 0x1C);
            L_20BF144:
            t18 = UnityEngine.Object.op_Equality(0, 0);
            if ((t18 & 1) != 0) {
                f0 = (f13 + (f14 * f15));
                x0 = t18;
                goto L_20BF170;
            }
            if ((f13 + (f14 * f15)) <= MEM32(x28)) {
                x0 = t18;
                goto L_20BEE0C;
            }
            f0 = (f13 + (f14 * f15));
            x0 = t18;
            L_20BF170:
            local_50 = x29;
            MEM32(x29) = 0;
            MEM32(x28) = f0;
            MEM32(x25) = x28;
            goto L_20BEE0C;
            L_20BF194:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            x8 = x29;
            L_20BF1AC:
            return x8;
            L_20BF1E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF1E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF1EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF1F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF1F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF1F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BF284;
            L_20BF284:
            if (x1 != 1) {
                x20 = x0;
                goto L_20BF2C4;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (MEM64(t19) == 0) {
                x8 = x29;
                goto L_20BF1AC;
            }
            il2cpp_helper_0xAF5570(MEM64(t19));
            x20 = x0;
            L_20BF2C4:
            x21 = 0;
            goto L_20BF2D0;
            L_20BF2D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (x21 != 0) goto L_20BF2F0;
            _Unwind_Resume(x20);
            L_20BF2F0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20BEBC0 Offset: 0x20BEBC0
        public static float GetObscuredPrice(EngineEconomySettings economySettings, CargoClass cargoClass, float tradeEfficiency)
        {
            if (economySettings == 0) {
                x0 = economySettings;
                x1 = cargoClass;
                x2 = tradeEfficiency;
                goto L_20BEC20;
            }
            if (cargoClass == 0) goto L_20BEC20;
            return economySettings;
            L_20BEC20:
            IL2CPP_THROW_NULL_REFERENCE(economySettings);
        }

        // RVA: 0x20BF30C Offset: 0x20BF30C
        public static bool CanAllGroupUnitsDockAtUnit(List<ShipHullType> groupHullTypes, Unit unit)
        {
            if ((*(0x3B0BA1A) & 1) != 0) {
                x1 = unit;
                x19 = groupHullTypes;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20BF354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA1A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20BF354:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20BF36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_20BF36C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_20BF390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_20BF390:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20BF3C4;
            if (x20 == 0) {
                x0 = t2;
                goto L_20BF3D8;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangar(x20, groupHullTypes); // tail call
            L_20BF3C4:
            return 0;
            L_20BF3D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BDFB4 Offset: 0x20BDFB4
        public static bool CanAllGroupUnitsDockAtUnitIgnoreOccupancy(List<ShipHullType> groupHullTypes, Unit unit)
        {
            if ((*(0x3B0BA1B) & 1) != 0) {
                x1 = unit;
                x19 = groupHullTypes;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20BDFFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BA1B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20BDFFC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20BE014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_20BE014:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_20BE038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_20BE038:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20BE06C;
            if (x20 == 0) {
                x0 = t2;
                goto L_20BE080;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangarIgnoreOccupancy(x20, groupHullTypes); // tail call
            L_20BE06C:
            return 0;
            L_20BE080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BF3DC Offset: 0x20BF3DC
        public void .ctor()
        {
            if ((*(0x3B0BA1C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.Queue<TradeSearchOperationItem>));
                goto L_20BF41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<TradeSearchOperationItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<TradeSearchOperationItem>));
            *(0x3B0BA1C) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Queue<TradeSearchOperationItem>));
            L_20BF41C:
            this.bestTraderScore = -0x800001;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20BF47C;
            System.Collections.Generic.Queue<TradeSearchOperationItem>.ctor(x0, 0x64);
            this.searchItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            this.maxJumpDistanceFromHomeSector = -1;
            this.hasObtainedTradeLock = 1;
            System.Object.ctor(this); // tail call
            return;
            L_20BF47C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BF480 Offset: 0x20BF480
        private static void .cctor()
        {
            if ((*(0x3B0BA1D) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
                goto L_20BF4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<WorldNavpoint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0BA1D) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
            L_20BF4C8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20BF518;
            System.Collections.Generic.List<WorldNavpoint>.ctor(x0, 0x1e);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xB8), x0); // tail call
            return;
            L_20BF518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
