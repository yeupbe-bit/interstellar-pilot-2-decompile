// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1904
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveTradeOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private ActiveTradeOrderState currentState; // 0x4C
        private double endBuySellTime; // 0x50
        private double lastStateChangeTime; // 0x58
        public TradeOrder TradeObjective; // 0x60
        private AITradeRoute tradeRoute; // 0x68

        // ---- Methods ----

        // RVA: 0x209E960 Offset: 0x209E960
        public override bool get_IsValid()
        {
            return 1;
        }

        // RVA: 0x209E968 Offset: 0x209E968
        public ActiveTradeOrderState get_CurrentState()
        {
            return this.currentState;
        }

        // RVA: 0x2092E5C Offset: 0x2092E5C
        public void set_CurrentState(ActiveTradeOrderState value)
        {
            if (this.currentState != value) {
                x0 = this;
                x1 = value;
                x8 = this.currentState;
                goto L_2092E7C;
            }
            return;
            L_2092E7C:
            if (x8 > 6) {
                x19 = this;
                x20 = value;
                goto L_2092EC8;
            }
            if (((1 << x8) & 0x46) == 0) goto L_2092EC8;
            if (value > 6) goto L_2092EBC;
            if (((1 << value) & 0x46) != 0) goto L_2092EEC;
            L_2092EBC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.DeregisterFromTradeNetwork(this);
            goto L_2092EEC;
            L_2092EC8:
            if (value > 6) goto L_2092EEC;
            if (((1 << value) & 0x46) == 0) goto L_2092EEC;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.RegisterOnTradeNetwork(this);
            L_2092EEC:
            if (MEM64(this + 0x30) == 0) goto L_2092F10;
            this.currentState = value;
            this.lastStateChangeTime = MEM64(MEM64(this + 0x30) + 0x600);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.OnStateChanged(this); // tail call
            return;
            L_2092F10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209E970 Offset: 0x209E970
        private void DeregisterFromTradeNetwork()
        {
            if ((*(0x3B0B8E2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_209E9A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8E2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_209E9A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_209E9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x38);
            L_209E9B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209EA24;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209EA30;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_209E9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this + 0x38) + 0x148);
            L_209E9E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_209EA24;
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                x1 = MEM64(this + 0x38);
                goto L_209EA30;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t2;
                x1 = MEM64(this + 0x38);
                goto L_209EA30;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x18) == 0) goto L_209EA24;
            Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.RemoveFleetBuyingCargo(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x18), MEM64(this + 0x38)); // tail call
            return;
            L_209EA24:
            return;
            L_209EA30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209ECB8 Offset: 0x209ECB8
        public AITradeRoute get_TradeRoute()
        {
            return this.tradeRoute;
        }

        // RVA: 0x20925BC Offset: 0x20925BC
        public void set_TradeRoute(AITradeRoute value)
        {
            if ((*(0x3B0B8E3) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                goto L_20925F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8E3) = 1;
            L_20925F0:
            if (this.tradeRoute == value) goto L_20926A0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.DeregisterFromTradeNetwork(this);
            this.tradeRoute = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value);
            if (this.tradeRoute == 0) goto L_20926A0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x68);
                x21 = MEM64(this.tradeRoute + 0x10);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_209263C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x68);
            x21 = MEM64(this.tradeRoute + 0x10);
            x22 = &slot(typeof(UnityEngine.Object));
            L_209263C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2092658;
            }
            goto L_209268C;
            L_2092658:
            if (MEM64(x20) == 0) goto L_20926B0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x20) + 0x28);
                goto L_2092674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x20) + 0x28);
            L_2092674:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20926A0;
            L_209268C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 3); // tail call
            return;
            L_20926A0:
            return;
            L_20926B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209ECC0 Offset: 0x209ECC0
        public static void ExchangeCargo(EngineASX engine, Unit localUnit, Unit dockUnit, CargoClass cargoClass, int units)
        {
            if ((*(0x3B0B8E4) & 1) != 0) {
                x0 = engine;
                x1 = localUnit;
                x19 = cargoClass;
                x2 = dockUnit;
                x20 = units;
                x21 = dockUnit;
                x22 = localUnit;
                x3 = cargoClass;
                x4 = units;
                goto L_209ED00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B8E4) = 1;
            L_209ED00:
            if (units == 0) goto L_209EE14;
            if (localUnit == 0) goto L_209EE28;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(localUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_209EE28;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t1, cargoClass, (-units));
            if (dockUnit == 0) {
                x0 = t2;
                goto L_209EE28;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(dockUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_209EE28;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t3, cargoClass, units);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_209ED64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_209ED64:
            if (*(0x3B067FB) != 0) goto L_209ED84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_209ED84:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_209ED98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_209ED98:
            if (*(0x3B09D98) != 0) {
                x21 = MEM64(dockUnit + 0xA8);
                x22 = MEM64(localUnit + 0xA8);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_209EDC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x21 = MEM64(dockUnit + 0xA8);
            x22 = MEM64(localUnit + 0xA8);
            x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_209EDC8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_209EDE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_209EDE0:
            if (x23 == 0) goto L_209EE28;
            Pixelfactor.IP.Engine.EngineASX.OnFactionTraded(x23, x22, x21, cargoClass, (units < 0 ? -units : units)); // tail call
            return;
            L_209EE14:
            return;
            L_209EE28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092A30 Offset: 0x2092A30
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8E5) & 1) != 0) {
                x20 = this;
                goto L_2092AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Finding trade route" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sell {0} at {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sell" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Transfer " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" to ship" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Buy {0} at {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" to dock" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo" /* string literal */);
            *(0x3B0B8E5) = 1;
            L_2092AD4:
            if (this.currentState > 6) goto L_2092C3C;
            goto (0x2092b18 + MEM8(0x2b44370[this.currentState])); // indirect jump / switch
            L_2092C3C:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(this, x1); // tail call
        }

        // RVA: 0x209EE2C Offset: 0x209EE2C
        public Nullable<int> GetBuyPrice(CargoTrader unitTrader)
        {
            if ((*(0x3B0B8E6) & 1) != 0) {
                x0 = this;
                x1 = unitTrader;
                x19 = unitTrader;
                x20 = this;
                goto L_209EE60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B8E6) = 1;
            L_209EE60:
            local_4 = 0;
            if (this.tradeRoute == 0) goto L_209EED4;
            if (MEM64(this + 0x38) == 0) goto L_209EED4;
            if (unitTrader == 0) goto L_209EED4;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetSellPrice(unitTrader, MEM64(this.tradeRoute + 0x20), MEM64(MEM64(this + 0x38) + 0x148), 1, (sp + 4));
            if ((t1 & 1) == 0) goto L_209EEBC;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), 0);
            x0 = 0;
            goto L_209EEC4;
            L_209EEBC:
            local_8 = 0;
            x0 = 0;
            L_209EEC4:
            return x0;
            L_209EED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209EED8 Offset: 0x209EED8
        public int GetAffordableCargoCount(CargoTrader unitTrader)
        {
            if ((*(0x3B0B8E7) & 1) != 0) {
                x0 = this;
                x1 = unitTrader;
                x19 = this;
                x20 = unitTrader;
                goto L_209EF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8E7) = 1;
            L_209EF30:
            local_8 = 0;
            if (MEM64(this + 0x38) == 0) goto L_209F02C;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_209F02C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(MEM64(this + 0x38) + 0x148));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = MEM64(this + 0x38);
                goto L_209EF5C;
            }
            if (MEM64(this + 0x38) != 0) {
                x0 = t1;
                x8 = MEM64(this + 0x38);
                goto L_209EF78;
            }
            x0 = t1;
            goto L_209F02C;
            L_209EF5C:
            if (x8 == 0) goto L_209F02C;
            if (MEM64(x8 + 0x138) == 0) goto L_209F02C;
            if (MEM64(MEM64(x8 + 0x138) + 0x678) == 0) goto L_209F02C;
            if (MEM8(MEM64(MEM64(x8 + 0x138) + 0x678) + 0xA0) == 0) goto L_209EFC4;
            L_209EF78:
            if (unitTrader == 0) goto L_209F02C;
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(unitTrader);
            if (t2 == 0) {
                x0 = t2;
                goto L_209F02C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(x8 + 0x148);
                x22 = MEM64(t2 + 0xA8);
                goto L_209EFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(x8 + 0x148);
            x22 = MEM64(t2 + 0xA8);
            L_209EFB0:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_209EFD8;
            L_209EFC4:
            x0 = 0x7fffffff;
            L_209EFC8:
            return x0;
            L_209EFD8:
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetBuyPrice(this, unitTrader);
            local_8 = t4;
            if ((t4 & 0xff) == 0) goto L_209F024;
            if ((t4 >> 32) < 1) goto L_209EFC4;
            t5 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_Credits(this);
            t6 = System.Nullable<int>.get_Value((sp + 8));
            x0 = (t5 / t6);
            goto L_209EFC8;
            L_209F024:
            x0 = 0;
            goto L_209EFC8;
            L_209F02C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209F030 Offset: 0x209F030
        public int GetMaxPurchasableCargo(CargoClass cargoClass, CargoTrader unitTrader)
        {
            if ((*(0x3B0B8E8) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = unitTrader;
                x2 = unitTrader;
                x20 = this;
                x21 = cargoClass;
                goto L_209F068;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[]));
            *(0x3B0B8E8) = 1;
            L_209F068:
            if (this.tradeRoute == 0) goto L_209F134;
            if (unitTrader == 0) goto L_209F134;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetCargoCountOf(unitTrader, MEM64(this.tradeRoute + 0x20));
            il2cpp_helper_0xB0E9F0(typeof(int[]));
            if (x0 == 0) goto L_209F134;
            if (MEM32(x0 + 0x18) == 0) goto L_209F138;
            MEM32(x0 + 0x20) = t1;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209F134;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetTotalCapacityForCargoCount(MEM64(this + 0x38), cargoClass);
            if (MEM32(x0 + 0x18) <= 1) {
                x0 = t2;
                goto L_209F138;
            }
            MEM32(x0 + 0x24) = t2;
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetAffordableCargoCount(this, unitTrader);
            if (MEM64(x0 + 0x18) <= 2) {
                x0 = t3;
                goto L_209F138;
            }
            MEM32(x0 + 0x28) = t3;
            if (MEM64(x0 + 0x18) < 2) {
                x0 = MEM32(x0 + 0x20);
                goto L_209F124;
            }
            x0 = MEM32(x0 + 0x20);
            x8 = ((MEM64(x0 + 0x18) & 0xffffffff) - 1);
            x9 = (x0 + 0x24);
            L_209F110:
            if (x10 != x0) {
                x0 = (x10 < x0 ? x10 : x0);
                x8 = (x8 - 1);
                goto L_209F110;
            }
            x0 = (x10 < x0 ? x10 : x0);
            L_209F124:
            return x0;
            L_209F134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209F138:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x209F13C Offset: 0x209F13C
        public void BuyMaxCargo()
        {
            if ((*(0x3B0B8E9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209F1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8E9) = 1;
            L_209F1B4:
            local_18 = 0;
            if (this.tradeRoute == 0) goto L_209F478;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.tradeRoute + 0x10);
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_209F1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.tradeRoute + 0x10);
            x27 = &slot(typeof(UnityEngine.Object));
            L_209F1DC:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_209F45C;
            if (x22 == 0) {
                x0 = t1;
                goto L_209F478;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (this.tradeRoute == 0) {
                x0 = t2;
                goto L_209F478;
            }
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetMaxPurchasableCargo(this, MEM64(this.tradeRoute + 0x20), x22);
            if (t3 < 1) goto L_209F45C;
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetBuyPrice(this, x22);
            local_18 = t4;
            if ((t4 & 0xff) == 0) goto L_209F45C;
            t5 = System.Nullable<int>.get_Value((sp + 0x18));
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_209F478;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_209F478;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t2;
                x21 = t3;
                x23 = t5;
                x24 = MEM64(MEM64(this + 0x38) + 0x148);
                x25 = MEM64(t6 + 0xA8);
                goto L_209F28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t2;
            x21 = t3;
            x23 = t5;
            x24 = MEM64(MEM64(this + 0x38) + 0x148);
            x25 = MEM64(t6 + 0xA8);
            L_209F28C:
            t7 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_209F334;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t7;
                goto L_209F478;
            }
            t8 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            t9 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (t9 == 0) {
                x0 = t9;
                goto L_209F478;
            }
            if (this.tradeRoute == 0) {
                x0 = t9;
                goto L_209F478;
            }
            local_10 = 0;
            System.Nullable<int>.ctor((sp + 0x10), x21);
            t10 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_CreditsSource(this);
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t10;
                goto L_209F478;
            }
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.RegisterNormalTradeWithFaction(MEM64(MEM64(this + 0x38) + 0x148), t8, MEM64(t9 + 0xA8), 4, MEM64(this.tradeRoute + 0x20), 0, 0, t10);
            L_209F334:
            x22 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            L_209F340:
            if (MEM64(this + 0x38) == 0) goto L_209F478;
            if (MEM64(MEM64(this + 0x38) + 0x120) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x120);
                goto L_209F478;
            }
            if (x22 >= MEM32(MEM64(MEM64(this + 0x38) + 0x120) + 0x18)) goto L_209F3F4;
            t11 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(this + 0x38) + 0x120), x22);
            if (t11 == 0) {
                x0 = t11;
                goto L_209F478;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(t11 + 0x18);
                goto L_209F384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(t11 + 0x18);
            L_209F384:
            t12 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_209F3E8;
            }
            if (x23 == 0) {
                x0 = t12;
                goto L_209F478;
            }
            t13 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x23);
            if (this.tradeRoute == 0) {
                x0 = t13;
                goto L_209F478;
            }
            if (t13 == 0) {
                x0 = t13;
                goto L_209F478;
            }
            t14 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(t13, MEM64(this.tradeRoute + 0x20));
            if (this.tradeRoute == 0) {
                x0 = t14;
                goto L_209F478;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.ExchangeCargo(t14, x23, x20, MEM64(this.tradeRoute + 0x20), (-(x21 < t14 ? x21 : t14)));
            x21 = (x21 - (x21 < t14 ? x21 : t14));
            L_209F3E8:
            if (x21 >= 1) {
                x22 = (x22 + 1);
                goto L_209F340;
            }
            L_209F3F4:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209F478;
            }
            t15 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(this + 0x38));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t15;
                goto L_209F41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t15;
            L_209F41C:
            t16 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t16 & 1) == 0) goto L_209F44C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209F478;
            }
            t17 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(this + 0x38));
            if (t17 == 0) {
                x0 = t17;
                goto L_209F478;
            }
            Pixelfactor.IP.Engine.Unit.TryPlayCargoDoorAudio(t17);
            L_209F44C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209F478;
            }
            Pixelfactor.IP.Engine.Fleet.InvalidateCargoUsageStats(MEM64(this + 0x38));
            L_209F45C:
            return;
            L_209F478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209F47C Offset: 0x209F47C
        public bool SellAllCargoIfAble()
        {
            if ((*(0x3B0B8EA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209F4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B8EA) = 1;
            L_209F4F8:
            local_3c = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.tradeRoute == 0) goto L_209F6C8;
            if (MEM64(this + 0x38) == 0) goto L_209F6C8;
            if (MEM64(MEM64(this + 0x38) + 0x168) == 0) goto L_209F6C8;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) == 0) goto L_209F6C8;
            if (MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88);
                goto L_209F6C8;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x18) + 0x88));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209F6C8;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetCargoCount(MEM64(this + 0x38), MEM64(this.tradeRoute + 0x20));
            if (this.tradeRoute == 0) {
                x0 = t2;
                goto L_209F6C8;
            }
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.CanSellCargo(MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.tradeRoute + 0x20), t2, t1, (sp + 0x3c), x5);
            if ((t3 & 1) == 0) goto L_209F674;
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209F6C8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x120) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x120);
                goto L_209F6C8;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x38) + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x20 = MEM64(this.tradeRoute + 0x20);
            x21 = t1;
            x22 = MEM64(MEM64(this + 0x38) + 0x148);
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_209F5D8:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_209F67C;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_209F6C0;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = MEM64(local_18 + 0x18);
                goto L_209F604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = MEM64(local_18 + 0x18);
            L_209F604:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_209F5D8;
            }
            if (MEM32(local_b0 + 0xE0) != 0) goto L_209F628;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_209F628:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x23, x20);
            if ((x26 < t7 ? x26 : t7) < 1) {
                x0 = t7;
                goto L_209F5D8;
            }
            t8 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_CreditsSource(this);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.SellCargo(x22, x23, x20, (x26 < t7 ? x26 : t7), x21, t8);
            x26 = (x26 - (x26 < t7 ? x26 : t7));
            goto L_209F5D8;
            L_209F674:
            x0 = 0;
            goto L_209F6A0;
            L_209F67C:
            local_3c = x26;
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_209F68C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209F6C8;
            }
            Pixelfactor.IP.Engine.Fleet.InvalidateCargoUsageStats(MEM64(this + 0x38));
            x0 = 1;
            L_209F6A0:
            return x0;
            L_209F6C0:
            local_3c = x26;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209F6C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x20 = x0;
            goto L_209F6F0;
            L_209F6F0:
            if (x1 != 1) goto L_209F720;
            t9 = __cxa_begin_catch(x20);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_209F68C;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_209F720:
            x21 = 0;
            goto L_209F72C;
            L_209F72C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_209F744;
            _Unwind_Resume(x20);
            L_209F744:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x209F750 Offset: 0x209F750
        private void SellCargoOnUnit(Faction faction, Unit localUnit, CargoClass cargoClass, int quantity, Unit dockUnit)
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_CreditsSource(this);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.SellCargo(faction, localUnit, cargoClass, quantity, dockUnit, t1); // tail call
            return;
        }

        // RVA: 0x209E478 Offset: 0x209E478
        public static void SellCargo(Faction ourFaction, Unit localUnit, CargoClass cargoClass, int quantity, Unit dockUnit, ICreditsSource creditsSource)
        {
            if ((*(0x3B0B8EB) & 1) != 0) {
                x0 = ourFaction;
                x1 = localUnit;
                x19 = localUnit;
                x2 = cargoClass;
                x20 = quantity;
                x21 = dockUnit;
                x22 = cargoClass;
                x23 = creditsSource;
                x24 = ourFaction;
                x3 = quantity;
                x4 = dockUnit;
                x5 = creditsSource;
                goto L_209E4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("AIActiveTradeObjective: No UnitTrader" /* string literal */);
            *(0x3B0B8EB) = 1;
            L_209E4EC:
            local_1c = 0;
            if (dockUnit == 0) goto L_209E670;
            if (MEM64(dockUnit + 0x88) == 0) goto L_209E670;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_209E518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
            x26 = &slot(typeof(UnityEngine.Object));
            L_209E518:
            t1 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t1 & 1) == 0) goto L_209E608;
            local_1c = 0;
            if (x25 == 0) {
                x0 = t1;
                goto L_209E670;
            }
            Pixelfactor.IP.Engine.CargoTrader.GetBuyPrice(x25, cargoClass, ourFaction, quantity, (sp + 0x1c));
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x25);
            if (t2 == 0) {
                x0 = t2;
                goto L_209E670;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x26 = MEM64(t2 + 0xA8);
                goto L_209E57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x26 = MEM64(t2 + 0xA8);
            L_209E57C:
            t3 = UnityEngine.Object.op_Inequality(ourFaction, x26);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_209E63C;
            }
            t4 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x25);
            t5 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x25);
            if (t5 == 0) {
                x0 = t5;
                goto L_209E670;
            }
            local_10 = 0;
            System.Nullable<int>.ctor((sp + 0x10), quantity);
            if (ourFaction == 0) goto L_209E670;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.RegisterNormalTradeWithFaction(ourFaction, t4, MEM64(t5 + 0xA8), 4, cargoClass, 0, 0, creditsSource);
            goto L_209E640;
            L_209E608:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("AIActiveTradeObjective: No UnitTrader" /* string literal */);
                goto L_209E628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("AIActiveTradeObjective: No UnitTrader" /* string literal */);
            L_209E628:
            UnityEngine.Debug.LogError(MEM64(x20), localUnit);
            goto L_209E654;
            L_209E63C:
            if (ourFaction == 0) goto L_209E670;
            L_209E640:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.ExchangeCargo(x0, localUnit, dockUnit, cargoClass, x20);
            L_209E654:
            return;
            L_209E670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209E2F8 Offset: 0x209E2F8
        public static bool CanSellCargo(Faction ourFaction, CargoClass cargoClass, int quantity, float buyPriceMultiplier, Unit dockUnit, out int maxSellable)
        {
            if ((*(0x3B0B8EC) & 1) != 0) {
                f8 = f0;
                x0 = ourFaction;
                x1 = cargoClass;
                x19 = quantity;
                x2 = quantity;
                x20 = cargoClass;
                x21 = buyPriceMultiplier;
                x22 = ourFaction;
                x23 = dockUnit;
                x3 = buyPriceMultiplier;
                x4 = dockUnit;
                x5 = maxSellable;
                goto L_209E348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8EC) = 1;
            f8 = f0;
            L_209E348:
            local_c = 0;
            MEM32(dockUnit) = 0;
            if (buyPriceMultiplier == 0) goto L_209E474;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = MEM64(buyPriceMultiplier + 0xA8);
                goto L_209E370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = MEM64(buyPriceMultiplier + 0xA8);
            L_209E370:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t1 & 1) == 0) goto L_209E448;
            if (ourFaction == 0) {
                x0 = t1;
                goto L_209E474;
            }
            if (MEM64(ourFaction + 0x198) == 0) {
                x0 = t1;
                goto L_209E474;
            }
            if (MEM64(MEM64(ourFaction + 0x198) + 0x678) == 0) {
                x0 = t1;
                goto L_209E474;
            }
            if (MEM8(MEM64(MEM64(ourFaction + 0x198) + 0x678) + 0xA0) != 0) {
                x0 = t1;
                goto L_209E3B4;
            }
            if (MEM64(buyPriceMultiplier + 0xA8) == 0) {
                x0 = MEM64(buyPriceMultiplier + 0xA8);
                goto L_209E474;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(buyPriceMultiplier + 0xA8));
            if ((t2 & 1) == 0) goto L_209E448;
            x0 = t2;
            L_209E3B4:
            if (MEM64(buyPriceMultiplier + 0x88) == 0) goto L_209E474;
            if (MEM64(MEM64(buyPriceMultiplier + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(buyPriceMultiplier + 0x88) + 0x198);
                goto L_209E474;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.GetMaxBuyable(MEM64(MEM64(buyPriceMultiplier + 0x88) + 0x198), quantity, ourFaction, cargoClass);
            MEM32(dockUnit) = t3;
            if (t3 < 1) goto L_209E450;
            local_c = 0;
            if (MEM64(buyPriceMultiplier + 0x88) == 0) {
                x0 = t3;
                goto L_209E474;
            }
            if (MEM64(MEM64(buyPriceMultiplier + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(buyPriceMultiplier + 0x88) + 0x198);
                x3 = t3;
                goto L_209E474;
            }
            t4 = Pixelfactor.IP.Engine.CargoTrader.GetBuyPrice(MEM64(MEM64(buyPriceMultiplier + 0x88) + 0x198), cargoClass, ourFaction, t3, (sp + 12));
            if ((t4 & 1) == 0) goto L_209E450;
            if ((float)(0) <= f8) goto L_209E450;
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(buyPriceMultiplier);
            if (t5 == 0) {
                x0 = t5;
                goto L_209E474;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CanChangeCargo(t5, cargoClass, quantity);
            x0 = t6;
            goto L_209E454;
            L_209E448:
            x0 = 1;
            goto L_209E454;
            L_209E450:
            x0 = 0;
            L_209E454:
            return (x0 & 1);
            L_209E474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209F79C Offset: 0x209F79C
        public bool ValidateTradeRouteAndClearIfInvalid()
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.ValidateTradeRoute(this, 0, 0);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_209F7BC;
            }
            x0 = 1;
            goto L_209F7CC;
            L_209F7BC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 0);
            x0 = 0;
            L_209F7CC:
            return x0;
        }

        // RVA: 0x209F958 Offset: 0x209F958
        private bool IsTradeRouteProfitable(out float newBuyPriceMultiplier, out float newSellPriceMultiplier)
        {
            MEM32(newBuyPriceMultiplier) = 0;
            MEM32(newSellPriceMultiplier) = 0;
            if (this.tradeRoute == 0) {
                x0 = this;
                x1 = newBuyPriceMultiplier;
                x2 = newSellPriceMultiplier;
                goto L_209FA6C;
            }
            if (MEM64(this.tradeRoute + 0x10) == 0) goto L_209FA6C;
            if (MEM64(MEM64(this.tradeRoute + 0x10) + 0x20) == 0) goto L_209FA6C;
            if (MEM64(MEM64(MEM64(this.tradeRoute + 0x10) + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(MEM64(this.tradeRoute + 0x10) + 0x20) + 0xC8);
                goto L_209FA6C;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(MEM64(MEM64(this.tradeRoute + 0x10) + 0x20) + 0xC8), MEM64(this.tradeRoute + 0x20));
            if (this.tradeRoute == 0) {
                x0 = t1;
                goto L_209FA6C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209FA6C;
            }
            Pixelfactor.IP.Engine.Fleet.GetCachedTotalCargoCapacity(MEM64(this + 0x38));
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetMinBuyQuantity(this, MEM64(this.tradeRoute + 0x20), x2);
            if (t2 > t1) goto L_209FA58;
            if (this.tradeRoute == 0) {
                x0 = t2;
                goto L_209FA6C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_209FA6C;
            }
            if (this.TradeObjective == 0) {
                x0 = t2;
                goto L_209FA6C;
            }
            if (MEM64(this.tradeRoute + 0x10) == 0) {
                x0 = MEM64(this.tradeRoute + 0x10);
                goto L_209FA6C;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.GetSellPriceMultiplier(MEM64(this.tradeRoute + 0x10), MEM64(this.tradeRoute + 0x20), MEM64(MEM64(this + 0x38) + 0x148), MEM32(this.TradeObjective + 0x58), newBuyPriceMultiplier);
            if ((t3 & 1) == 0) goto L_209FA58;
            if (this.tradeRoute == 0) {
                x0 = t3;
                goto L_209FA6C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209FA6C;
            }
            if (this.TradeObjective == 0) {
                x0 = t3;
                goto L_209FA6C;
            }
            if (MEM64(this.tradeRoute + 0x28) == 0) {
                x0 = MEM64(this.tradeRoute + 0x28);
                goto L_209FA6C;
            }
            t4 = Pixelfactor.IP.Engine.CargoTrader.GetBuyPriceMultiplier(MEM64(this.tradeRoute + 0x28), MEM64(this.tradeRoute + 0x20), MEM64(MEM64(this + 0x38) + 0x148), MEM32(this.TradeObjective + 0x58), newSellPriceMultiplier);
            if ((t4 & 1) == 0) goto L_209FA58;
            x0 = 1;
            goto L_209FA5C;
            L_209FA58:
            x0 = 0;
            L_209FA5C:
            return x0;
            L_209FA6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209F7D4 Offset: 0x209F7D4
        protected bool ValidateTradeRoute(bool checkProfitability = True, bool updateNewPrices = True)
        {
            if ((*(0x3B0B8ED) & 1) != 0) {
                x1 = checkProfitability;
                x19 = this;
                x2 = updateNewPrices;
                x20 = updateNewPrices;
                x21 = checkProfitability;
                goto L_209F810;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8ED) = 1;
            L_209F810:
            local_18 = 0;
            local_c = 0;
            if (this.tradeRoute == 0) goto L_209F874;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.tradeRoute + 0x20);
                goto L_209F83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.tradeRoute + 0x20);
            L_209F83C:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) goto L_209F858;
            L_209F850:
            x0 = 0;
            goto L_209F878;
            L_209F858:
            if ((this.currentState - 1) < 2) goto L_209F88C;
            if ((this.currentState - 3) <= 1) goto L_209F8E8;
            L_209F874:
            x0 = 1;
            L_209F878:
            return x0;
            L_209F88C:
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.BuyLocationIsInvalid(this);
            if ((t2 & 1) != 0) goto L_209F850;
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.SellLocationIsInvalid(this);
            if ((t3 & 1) != 0) goto L_209F850;
            if ((checkProfitability & 1) == 0) goto L_209F874;
            local_18 = 0;
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.IsTradeRouteProfitable(this, (sp + 0x1c), (sp + 0x18));
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_209F878;
            }
            if ((updateNewPrices & 1) == 0) goto L_209F874;
            if (this.tradeRoute == 0) {
                x0 = 0;
                goto L_209F954;
            }
            MEM32(this.tradeRoute + 0x18) = local_1c;
            MEM32(this.tradeRoute + 0x30) = 0;
            goto L_209F874;
            L_209F8E8:
            t5 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.SellLocationIsInvalid(this);
            if ((t5 & 1) != 0) goto L_209F850;
            if ((checkProfitability & 1) == 0) goto L_209F874;
            local_c = 0;
            if (this.tradeRoute == 0) {
                x0 = t5;
                goto L_209F954;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_209F954;
            }
            if (this.TradeObjective == 0) {
                x0 = t5;
                goto L_209F954;
            }
            if (MEM64(this.tradeRoute + 0x28) == 0) {
                x0 = MEM64(this.tradeRoute + 0x28);
                goto L_209F954;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.GetBuyPriceMultiplier(MEM64(this.tradeRoute + 0x28), MEM64(this.tradeRoute + 0x20), MEM64(MEM64(this + 0x38) + 0x148), MEM32(this.TradeObjective + 0x58), (sp + 12));
            if ((t6 & 1) == 0) goto L_209F850;
            if (this.tradeRoute == 0) {
                x0 = t6;
                goto L_209F954;
            }
            if (0 <= MEM32(this.tradeRoute + 0x18)) goto L_209F850;
            goto L_209F874;
            L_209F954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FA8C Offset: 0x209FA8C
        private bool BuyLocationIsInvalid()
        {
            if (this.tradeRoute == 0) {
                x0 = this;
                goto L_209FAA4;
            }
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.LocationIsInvalid(this, MEM64(this.tradeRoute + 0x10)); // tail call
            L_209FAA4:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x209FAA8 Offset: 0x209FAA8
        private bool SellLocationIsInvalid()
        {
            if (this.tradeRoute == 0) {
                x0 = this;
                goto L_209FAC0;
            }
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.LocationIsInvalid(this, MEM64(this.tradeRoute + 0x28)); // tail call
            L_209FAC0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2097E0C Offset: 0x2097E0C
        protected bool LocationIsInvalid(CargoTrader cargoTrader)
        {
            if ((*(0x3B0B8EE) & 1) != 0) {
                x1 = cargoTrader;
                x19 = this;
                x20 = cargoTrader;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2097E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8EE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2097E48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2097E58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2097E58:
            t1 = UnityEngine.Object.op_Equality(cargoTrader, 0);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_2097EE4;
            }
            if (cargoTrader == 0) {
                x0 = t1;
                goto L_2097F24;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(cargoTrader);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_2097E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_2097E94:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_2097EE4;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_2097F24;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2097EE4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_2097ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0xA8);
            L_2097ED0:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2097EFC;
            }
            x0 = t5;
            L_2097EE4:
            x8 = 1;
            L_2097EE8:
            return (x8 & 1);
            L_2097EFC:
            if (MEM64(this + 0x38) == 0) goto L_2097F24;
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = MEM64(x20 + 0xA8);
                goto L_2097F24;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(x20 + 0xA8), x20, MEM64(MEM64(this + 0x38) + 0x148));
            x0 = t6;
            x8 = (t6 ^ 1);
            goto L_2097EE8;
            L_2097F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FAC4 Offset: 0x209FAC4
        private double GetTradeCompletionDelay()
        {
        }

        // RVA: 0x209FB2C Offset: 0x209FB2C
        private double GetTradeCompletionTime()
        {
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetTradeCompletionTime(MEM64(this + 0x38), MEM64(this + 0x30)); // tail call
        }

        // RVA: 0x209FACC Offset: 0x209FACC
        public static double GetTradeCompletionDelay(Fleet group, EngineASX engine)
        {
            if (group == 0) {
                x0 = group;
                x1 = engine;
                goto L_209FB28;
            }
            if (MEM64(group + 0x148) == 0) {
                x0 = MEM64(group + 0x148);
                goto L_209FB28;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(group + 0x148));
            if (engine == 0) {
                x0 = t1;
                goto L_209FB28;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_209FB28;
            }
            return t2;
            L_209FB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D348 Offset: 0x209D348
        public static double GetTradeCompletionTime(Fleet group, EngineASX engine)
        {
            if (engine == 0) {
                x0 = group;
                x1 = engine;
                goto L_209D36C;
            }
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetTradeCompletionDelay(group, engine);
            return x0;
            L_209D36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2097AE0 Offset: 0x2097AE0
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8EF) & 1) != 0) {
                x19 = this;
                goto L_2097B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8EF) = 1;
            L_2097B0C:
            if (this.tradeRoute == 0) goto L_2097B5C;
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.ValidateTradeRoute(this, 1, 1);
            if ((t1 & 1) == 0) goto L_2097C78;
            if (this.currentState > 6) goto L_2097D34;
            goto (0x2097b4c + MEM8(0x2b44377[this.currentState])); // indirect jump / switch
            L_2097B5C:
            goto MEM64(MEM64(this) + 0x388); // indirect jump / switch
            L_2097C78:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute(this, 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 0); // tail call
            return;
            L_2097D34:
            return;
        }

        // RVA: 0x2092864 Offset: 0x2092864
        protected virtual void OnNoTradeRoute()
        {
            return;
        }

        // RVA: 0x2092E38 Offset: 0x2092E38
        protected override void onFinalizeObjective()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 0);
            this.tradeRoute = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0); // tail call
            return;
        }

        // RVA: 0x209FD08 Offset: 0x209FD08
        protected override void onFleetReachedTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.ValidateTradeRouteAndClearIfInvalid(this);
            if (this.currentState == 1) {
                x19 = this;
                goto L_209FD30;
            }
            if (this.currentState != 3) goto L_209FD40;
            goto L_209FD34;
            L_209FD30:
            L_209FD34:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 2); // tail call
            return;
            L_209FD40:
            return;
        }

        // RVA: 0x209FD48 Offset: 0x209FD48
        protected override void resetTargetPosition()
        {
            if (this.tradeRoute == 0) goto L_209FD9C;
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.ValidateTradeRoute(this, 1, 1);
            if ((t1 & 1) == 0) goto L_209FD9C;
            if ((this.currentState - 1) > 3) goto L_209FD9C;
            goto (0x209fd90 + MEM8(0x2b44385[(this.currentState - 1)])); // indirect jump / switch
            L_209FD9C:
            return;
        }

        // RVA: 0x209FB9C Offset: 0x209FB9C
        private bool CanTrade()
        {
            if ((*(0x3B0B8F0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209FBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8F0) = 1;
            L_209FBC8:
            if (this.currentState == 4) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_209FC28;
            }
            if (this.currentState != 2) goto L_209FC90;
            if (MEM64(this + 0x38) == 0) goto L_209FCA0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x168);
                goto L_209FC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x38) + 0x168);
            L_209FC00:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209FC90;
            if (this.tradeRoute == 0) {
                x0 = t1;
                goto L_209FCA0;
            }
            if (MEM64(this.tradeRoute + 0x10) != 0) {
                x0 = MEM64(this.tradeRoute + 0x10);
                goto L_209FC68;
            }
            x0 = MEM64(this.tradeRoute + 0x10);
            goto L_209FCA0;
            L_209FC28:
            if (MEM64(this + 0x38) == 0) goto L_209FCA0;
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x168);
                goto L_209FC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x20 = MEM64(MEM64(this + 0x38) + 0x168);
            L_209FC44:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_209FC90;
            if (this.tradeRoute == 0) {
                x0 = t2;
                goto L_209FCA0;
            }
            if (MEM64(this.tradeRoute + 0x28) == 0) {
                x0 = MEM64(this.tradeRoute + 0x28);
                goto L_209FCA0;
            }
            x0 = MEM64(this.tradeRoute + 0x28);
            L_209FC68:
            t3 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x0);
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209FCA0;
            }
            return Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), t3); // tail call
            L_209FC90:
            return 0;
            L_209FCA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FCA4 Offset: 0x209FCA4
        private bool CanBuy()
        {
            if (this.tradeRoute == 0) {
                x0 = this;
                goto L_209FD04;
            }
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetMaxPurchasableCargo(this, MEM64(this.tradeRoute + 0x20), MEM64(this.tradeRoute + 0x10));
            if (this.tradeRoute == 0) {
                x0 = t1;
                goto L_209FD04;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209FD04;
            }
            Pixelfactor.IP.Engine.Fleet.CalculateTotalCargoCapacity(MEM64(this + 0x38));
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetMinBuyQuantity(this, MEM64(this.tradeRoute + 0x20), x2);
            return (t2 <= t1 ? 1 : 0);
            L_209FD04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FE48 Offset: 0x209FE48
        public int GetMinBuyQuantity(CargoClass cargoClass, float fleetCargoCapacity)
        {
            if (this.TradeObjective == 0) {
                x0 = this;
                x1 = cargoClass;
                x2 = fleetCargoCapacity;
                goto L_209FE94;
            }
            if (cargoClass == 0) goto L_209FE94;
            return (MEM32(this.TradeObjective + 0x58) > (((MEM32(this.TradeObjective + 0x54) * f0) / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(this.TradeObjective + 0x54) * f0) / MEM32(cargoClass + 0x64))))) ? MEM32(this.TradeObjective + 0x58) : (((MEM32(this.TradeObjective + 0x54) * f0) / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(this.TradeObjective + 0x54) * f0) / MEM32(cargoClass + 0x64))))));
            L_209FE94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FA70 Offset: 0x209FA70
        public bool QuantityFulfilsMinOrder(CargoClass cargoClass, int quantity, float fleetTotalCargoCapacity)
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetMinBuyQuantity(this, cargoClass, quantity);
            return (t1 <= quantity ? 1 : 0);
        }

        // RVA: 0x209FB34 Offset: 0x209FB34
        public bool LocationHasMinBuyQuantity(CargoTrader trader, CargoClass cargoClass)
        {
            if (this.tradeRoute == 0) {
                x0 = this;
                x1 = trader;
                x2 = cargoClass;
                goto L_209FB98;
            }
            if (trader == 0) {
                x0 = trader;
                goto L_209FB98;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetCargoCountOf(trader, MEM64(this.tradeRoute + 0x20));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209FB98;
            }
            Pixelfactor.IP.Engine.Fleet.CalculateTotalCargoCapacity(MEM64(this + 0x38));
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetMinBuyQuantity(this, cargoClass, x2);
            return (t2 <= t1 ? 1 : 0);
            L_209FB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FDFC Offset: 0x209FDFC
        private void SetTargetToSellLocation()
        {
            if (this.tradeRoute == 0) {
                x0 = this;
                goto L_209FE44;
            }
            if (MEM64(this.tradeRoute + 0x28) == 0) {
                x0 = MEM64(this.tradeRoute + 0x28);
                goto L_209FE44;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(this.tradeRoute + 0x28));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209FE44;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, t1); // tail call
            return;
            L_209FE44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FDB0 Offset: 0x209FDB0
        private void SetTargetToBuyLocation()
        {
            if (this.tradeRoute == 0) {
                x0 = this;
                goto L_209FDF8;
            }
            if (MEM64(this.tradeRoute + 0x10) == 0) {
                x0 = MEM64(this.tradeRoute + 0x10);
                goto L_209FDF8;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(this.tradeRoute + 0x10));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209FDF8;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, t1); // tail call
            return;
            L_209FDF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209EB2C Offset: 0x209EB2C
        private void OnStateChanged()
        {
            if ((*(0x3B0B8F1) & 1) != 0) {
                x19 = this;
                goto L_209EB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("AI is attempting to buy but doesn't have a BuyLocation" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("AI is attempting to sell but doesn't have a SellLocation" /* string literal */);
            *(0x3B0B8F1) = 1;
            L_209EB7C:
            if (this.currentState > 6) goto L_209EC98;
            goto (0x209ebb0 + MEM8(0x2b4437e[this.currentState])); // indirect jump / switch
            L_209EC98:
            if (MEM8(this + 0x28) == 0) goto L_209ECA4;
            MEM8(this + 0x28) = 0;
            L_209ECA4:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
        }

        // RVA: 0x209EA34 Offset: 0x209EA34
        private void RegisterOnTradeNetwork()
        {
            if ((*(0x3B0B8F2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_209EA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8F2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_209EA68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_209EA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x38);
            L_209EA7C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209EB1C;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209EB28;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_209EAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this + 0x38) + 0x148);
            L_209EAAC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_209EB1C;
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_209EB28;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t2;
                goto L_209EB28;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x18) == 0) goto L_209EB1C;
            if (this.tradeRoute == 0) {
                x0 = t2;
                goto L_209EB28;
            }
            if (MEM64(this.tradeRoute + 0x10) == 0) {
                x0 = MEM64(this.tradeRoute + 0x10);
                goto L_209EB28;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(this.tradeRoute + 0x10));
            if (this.tradeRoute == 0) {
                x0 = t3;
                goto L_209EB28;
            }
            Pixelfactor.IP.Engine.Factions.TradeNetwork.FactionTradeNetwork.RegisterBuyingCargo(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x18), MEM64(this + 0x38), t3, MEM64(this.tradeRoute + 0x20), MEM32(this.tradeRoute + 0x38)); // tail call
            return;
            L_209EB1C:
            return;
            L_209EB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209FE98 Offset: 0x209FE98
        public double get_LastStateChangeTime()
        {
            return this;
        }

        // RVA: 0x209FEA0 Offset: 0x209FEA0
        public void set_LastStateChangeTime(double value)
        {
            this.lastStateChangeTime = f0;
            return;
        }

        // RVA: 0x209FEA8 Offset: 0x209FEA8
        public double get_EndBuySellTime()
        {
            return this;
        }

        // RVA: 0x209FEB0 Offset: 0x209FEB0
        public void set_EndBuySellTime(double value)
        {
            this.endBuySellTime = f0;
            return;
        }

        // RVA: 0x209FEB8 Offset: 0x209FEB8
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot controller, Unit unit, UnableToDockReason unableToDockReason)
        {
            if ((*(0x3B0B8F3) & 1) != 0) {
                x1 = controller;
                x19 = this;
                x2 = unit;
                x20 = unableToDockReason;
                x3 = unableToDockReason;
                goto L_209FF00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} refused permission to dock. Invalidating state of ${1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} unable to dock as bays full. Invalidating state of ${1}" /* string literal */);
            *(0x3B0B8F3) = 1;
            L_209FF00:
            if (this.currentState == 0) goto L_209FF48;
            if (unableToDockReason == 2) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_209FF78;
            }
            if (unableToDockReason != 1) goto L_209FF48;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_209FF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_209FF30:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_209FFDC;
            x8 = &slot("Fleet {0} refused permission to dock. Invalidating state of ${1}" /* string literal */);
            goto L_209FF9C;
            L_209FF48:
            if (MEM8(this + 0x28) != 1) goto L_209FF60;
            return;
            L_209FF60:
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
            L_209FF78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_209FF88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_209FF88:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_209FFDC;
            x8 = &slot("Fleet {0} unable to dock as bays full. Invalidating state of ${1}" /* string literal */);
            L_209FF9C:
            t3 = System.String.Format(MEM64(x8), MEM64(this + 0x38), this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_209FFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_209FFC8:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            L_209FFDC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(this, 0); // tail call
            return;
        }

        // RVA: 0x209FFF0 Offset: 0x209FFF0
        public override DockedPreference GetPreferToDockWhenIdle()
        {
            if (this.currentState != 2) {
                x8 = this.currentState;
                goto L_20A0004;
            }
            return 2;
            L_20A0004:
            return ((x8 - 4) <= 2 ? (1 + 1) : 1);
        }

        // RVA: 0x20A0018 Offset: 0x20A0018
        public override bool RequestUndock(NpcPilot npcPilot)
        {
            if (this.currentState != 2) {
                x8 = this.currentState;
                goto L_20A002C;
            }
            return 0;
            L_20A002C:
            return ((x8 - 4) > 2 ? 1 : 0);
        }

        // RVA: 0x209301C Offset: 0x209301C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
