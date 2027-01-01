// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 88
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class CargoTradeHelper
    {
        // ---- Methods ----

        // RVA: 0x1D7A5B0 Offset: 0x1D7A5B0
        public static int GetUnitQuantity(Unit unit, CargoClass c)
        {
            if ((*(0x3B09D78) & 1) != 0) {
                x1 = c;
                x19 = c;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7A5EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D78) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7A5EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D7A5FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D7A5FC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1D7A674;
            if (unit == 0) {
                x0 = t1;
                goto L_1D7A688;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_1D7A638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_1D7A638:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1D7A674;
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D7A688;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t4, c); // tail call
            L_1D7A674:
            return 0;
            L_1D7A688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7A68C Offset: 0x1D7A68C
        public static int GetUnitFreeSpaceFor(Unit unit, CargoClass c)
        {
            if ((*(0x3B09D79) & 1) != 0) {
                x1 = c;
                x19 = c;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7A6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D79) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7A6C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D7A6D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D7A6D8:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1D7A750;
            if (unit == 0) {
                x0 = t1;
                goto L_1D7A764;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_1D7A714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_1D7A714:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1D7A750;
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D7A764;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(t4, c); // tail call
            L_1D7A750:
            return 0;
            L_1D7A764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7A768 Offset: 0x1D7A768
        public static bool DockHasInfiniteOfCurrentCargoClass(Unit dockUnit, CargoClass cargoClass)
        {
            if (dockUnit == 0) {
                x0 = dockUnit;
                x1 = cargoClass;
                goto L_1D7A78C;
            }
            if (MEM64(dockUnit + 0x88) == 0) goto L_1D7A78C;
            if (MEM64(MEM64(dockUnit + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
                goto L_1D7A78C;
            }
            return Pixelfactor.IP.Engine.CargoTrader.HasInfiniteOf(MEM64(MEM64(dockUnit + 0x88) + 0x198), cargoClass); // tail call
            L_1D7A78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7A790 Offset: 0x1D7A790
        public static int GetMaxSellable(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
        {
            t1 = Pixelfactor.IP.UI.CargoTradeHelper.GetUnitQuantity(playerUnit, cargoClass);
            if (dockUnit == 0) {
                x0 = t1;
                goto L_1D7A7E0;
            }
            if (MEM64(dockUnit + 0x88) == 0) {
                x0 = t1;
                goto L_1D7A7E0;
            }
            if (playerUnit == 0) {
                x0 = t1;
                goto L_1D7A7E0;
            }
            if (MEM64(MEM64(dockUnit + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
                x1 = t1;
                goto L_1D7A7E0;
            }
            return Pixelfactor.IP.Engine.CargoTrader.GetMaxBuyable(MEM64(MEM64(dockUnit + 0x88) + 0x198), t1, MEM64(playerUnit + 0xA8), cargoClass); // tail call
            L_1D7A7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7A7E4 Offset: 0x1D7A7E4
        public static int GetMaxBuyable(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
        {
            local_c = 0;
            if (playerUnit == 0) {
                x0 = playerUnit;
                x1 = dockUnit;
                x2 = cargoClass;
                goto L_1D7A8B8;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(playerUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D7A8B8;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(t1, cargoClass);
            t3 = Pixelfactor.IP.UI.CargoTradeHelper.DockHasInfiniteOfCurrentCargoClass(dockUnit, cargoClass);
            if ((t3 & 1) != 0) {
                x19 = playerUnit;
                x20 = t2;
                x21 = cargoClass;
                x22 = dockUnit;
                goto L_1D7A844;
            }
            t4 = Pixelfactor.IP.UI.CargoTradeHelper.GetUnitQuantity(dockUnit, cargoClass);
            x20 = (t4 < t2 ? t4 : t2);
            L_1D7A844:
            if (x20 < 1) goto L_1D7A894;
            local_c = 0;
            t5 = Pixelfactor.IP.UI.CargoTradeHelper.GetBuyPrice(MEM64(playerUnit + 0xA8), dockUnit, cargoClass, 1, (sp + 12));
            if ((t5 & 1) == 0) {
                x0 = 0;
                goto L_1D7A8A8;
            }
            if (0 < 1) goto L_1D7A89C;
            if (MEM64(playerUnit + 0xA8) == 0) {
                x0 = 0;
                goto L_1D7A8B8;
            }
            x8 = (MEM32(MEM64(playerUnit + 0xA8) + 0x160) / 0);
            goto L_1D7A8A0;
            L_1D7A894:
            x0 = 0;
            goto L_1D7A8A8;
            L_1D7A89C:
            x8 = 0x7fffffff;
            L_1D7A8A0:
            x0 = (x20 < x8 ? x20 : x8);
            L_1D7A8A8:
            return x0;
            L_1D7A8B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7A9B0 Offset: 0x1D7A9B0
        public static bool GetSellPrice(Faction playerFaction, Unit dockUnit, CargoClass cargoClass, int quantity, out int price)
        {
            if ((*(0x3B09D7A) & 1) != 0) {
                x0 = playerFaction;
                x1 = dockUnit;
                x19 = price;
                x2 = cargoClass;
                x20 = cargoClass;
                x21 = dockUnit;
                x22 = playerFaction;
                x23 = quantity;
                x3 = quantity;
                x4 = price;
                goto L_1D7A9F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D7A) = 1;
            L_1D7A9F4:
            if (dockUnit == 0) goto L_1D7AAA0;
            if (MEM64(dockUnit + 0x88) == 0) goto L_1D7AAA0;
            if (MEM64(MEM64(dockUnit + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
                goto L_1D7AAA0;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetBuyPrice(MEM64(MEM64(dockUnit + 0x88) + 0x198), cargoClass, playerFaction, quantity, price);
            if ((t1 & 1) == 0) goto L_1D7AA80;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(dockUnit + 0xA8);
                goto L_1D7AA40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(dockUnit + 0xA8);
            L_1D7AA40:
            t2 = UnityEngine.Object.op_Equality(x23, playerFaction);
            if ((t2 & 1) == 0) goto L_1D7AA78;
            if (MEM64(dockUnit + 0x88) == 0) {
                x0 = t2;
                goto L_1D7AAA0;
            }
            if (MEM64(MEM64(dockUnit + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
                goto L_1D7AAA0;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.HasInfiniteOf(MEM64(MEM64(dockUnit + 0x88) + 0x198), cargoClass);
            if ((t3 & 1) != 0) goto L_1D7AA78;
            MEM32(price) = 0;
            L_1D7AA78:
            x0 = 1;
            goto L_1D7AA8C;
            L_1D7AA80:
            MEM32(price) = -1;
            x0 = 0;
            L_1D7AA8C:
            return x0;
            L_1D7AAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7A8BC Offset: 0x1D7A8BC
        public static bool GetBuyPrice(Faction playerFaction, Unit dockUnit, CargoClass cargoClass, int quantity, out int price)
        {
            if ((*(0x3B09D7B) & 1) != 0) {
                x0 = playerFaction;
                x1 = dockUnit;
                x19 = price;
                x2 = cargoClass;
                x20 = cargoClass;
                x21 = dockUnit;
                x22 = playerFaction;
                x23 = quantity;
                x3 = quantity;
                x4 = price;
                goto L_1D7A900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D7B) = 1;
            L_1D7A900:
            if (dockUnit == 0) goto L_1D7A9AC;
            if (MEM64(dockUnit + 0x88) == 0) goto L_1D7A9AC;
            if (MEM64(MEM64(dockUnit + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
                goto L_1D7A9AC;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetSellPrice(MEM64(MEM64(dockUnit + 0x88) + 0x198), cargoClass, playerFaction, quantity, price);
            if ((t1 & 1) == 0) goto L_1D7A98C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(dockUnit + 0xA8);
                goto L_1D7A94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(dockUnit + 0xA8);
            L_1D7A94C:
            t2 = UnityEngine.Object.op_Equality(x23, playerFaction);
            if ((t2 & 1) == 0) goto L_1D7A984;
            if (MEM64(dockUnit + 0x88) == 0) {
                x0 = t2;
                goto L_1D7A9AC;
            }
            if (MEM64(MEM64(dockUnit + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(dockUnit + 0x88) + 0x198);
                goto L_1D7A9AC;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.HasInfiniteOf(MEM64(MEM64(dockUnit + 0x88) + 0x198), cargoClass);
            if ((t3 & 1) != 0) goto L_1D7A984;
            MEM32(price) = 0;
            L_1D7A984:
            x0 = 1;
            goto L_1D7A998;
            L_1D7A98C:
            MEM32(price) = -1;
            x0 = 0;
            L_1D7A998:
            return x0;
            L_1D7A9AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7AAA4 Offset: 0x1D7AAA4
        public static bool SellMax(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeHelper.GetMaxSellable(playerUnit, dockUnit, cargoClass);
            if (t1 < 1) goto L_1D7AB18;
            local_c = 0;
            if (playerUnit == 0) {
                x0 = t1;
                goto L_1D7AB2C;
            }
            t2 = Pixelfactor.IP.UI.CargoTradeHelper.GetSellPrice(MEM64(playerUnit + 0xA8), dockUnit, cargoClass, t1, (sp + 12));
            if ((t2 & 1) == 0) goto L_1D7AB18;
            Pixelfactor.IP.UI.CargoTradeHelper.DoTransferToPlayerAndExchangeCredits(playerUnit, dockUnit, cargoClass, (-t1), -(t1 * 0));
            x0 = 1;
            goto L_1D7AB1C;
            L_1D7AB18:
            x0 = 0;
            L_1D7AB1C:
            return x0;
            L_1D7AB2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7AC4C Offset: 0x1D7AC4C
        public static bool BuyMax(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeHelper.GetMaxBuyable(playerUnit, dockUnit, cargoClass);
            if (t1 < 1) goto L_1D7ACC0;
            local_c = 0;
            if (playerUnit == 0) {
                x0 = t1;
                goto L_1D7ACD4;
            }
            t2 = Pixelfactor.IP.UI.CargoTradeHelper.GetBuyPrice(MEM64(playerUnit + 0xA8), dockUnit, cargoClass, t1, (sp + 12));
            if ((t2 & 1) == 0) goto L_1D7ACC0;
            Pixelfactor.IP.UI.CargoTradeHelper.DoTransferToPlayerAndExchangeCredits(playerUnit, dockUnit, cargoClass, t1, (0 * t1));
            x0 = 1;
            goto L_1D7ACC4;
            L_1D7ACC0:
            x0 = 0;
            L_1D7ACC4:
            return x0;
            L_1D7ACD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7AB30 Offset: 0x1D7AB30
        public static void DoTransferToPlayerAndExchangeCredits(Unit playerUnit, Unit dockUnit, CargoClass cargoClass, int quantity, int costToPlayer)
        {
            if ((*(0x3B09D7C) & 1) != 0) {
                x19 = cargoClass;
                x20 = dockUnit;
                x21 = costToPlayer;
                x22 = quantity;
                x23 = playerUnit;
                x4 = costToPlayer;
                goto L_1D7AB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B09D7C) = 1;
            L_1D7AB80:
            Pixelfactor.IP.UI.CargoTradeHelper.DoTransferToPlayer(playerUnit, dockUnit, cargoClass, quantity);
            if (costToPlayer == 0) goto L_1D7AC34;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D7ABB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D7ABB0:
            if (*(0x3B067FB) != 0) goto L_1D7ABD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D7ABD0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x24 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_1D7ABEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x24 = &slot(methodof(System.Nullable<int>..ctor()));
            L_1D7ABEC:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), quantity);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D7AC48;
            Pixelfactor.IP.Engine.EngineASX.RegisterPlayerTrade(MEM64(MEM64(x0 + 0xB8) + 0x10), dockUnit, 4, cargoClass, 0, 0, 0);
            L_1D7AC34:
            return;
            L_1D7AC48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7ACD8 Offset: 0x1D7ACD8
        public static void DoTransferToPlayer(Unit playerUnit, Unit dockUnit, CargoClass cargoClass, int quantity)
        {
            if ((*(0x3B09D7D) & 1) != 0) {
                x1 = dockUnit;
                x19 = cargoClass;
                x2 = cargoClass;
                x20 = quantity;
                x21 = dockUnit;
                x22 = playerUnit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = quantity;
                goto L_1D7AD20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B09D7D) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D7AD20:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D7AD30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D7AD30:
            if (*(0x3B067FB) != 0) goto L_1D7AD50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D7AD50:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D7AD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D7AD64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D7ADE0;
            }
            Pixelfactor.IP.Engine.EngineASX.TransferToPlayerCargoWithMsg(MEM64(MEM64(x0 + 0xB8) + 0x10), playerUnit, cargoClass, quantity, 1);
            t1 = Pixelfactor.IP.UI.CargoTradeHelper.DockHasInfiniteOfCurrentCargoClass(dockUnit, cargoClass);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D7ADAC;
            }
            return;
            L_1D7ADAC:
            if (dockUnit == 0) goto L_1D7ADE0;
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(dockUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D7ADE0;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t2, cargoClass, (-quantity)); // tail call
            L_1D7ADE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7ADE4 Offset: 0x1D7ADE4
        public static int GetMaxPlayerQuantityIgnoreCredits(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.UI.CargoTradeHelper.DockHasInfiniteOfCurrentCargoClass(dockUnit, cargoClass);
            if ((t1 & 1) == 0) {
                x19 = cargoClass;
                x20 = playerUnit;
                x21 = dockUnit;
                goto L_1D7AE18;
            }
            x0 = t1;
            x22 = 0x3e7;
            goto L_1D7AE28;
            L_1D7AE18:
            t2 = Pixelfactor.IP.UI.CargoTradeHelper.GetUnitQuantity(dockUnit, cargoClass);
            x0 = t2;
            x22 = t2;
            L_1D7AE28:
            local_c = 0;
            if (playerUnit == 0) goto L_1D7AE78;
            t3 = Pixelfactor.IP.UI.CargoTradeHelper.GetBuyPrice(MEM64(playerUnit + 0xA8), dockUnit, cargoClass, 1, (sp + 12));
            if ((t3 & 1) == 0) goto L_1D7AE64;
            t4 = Pixelfactor.IP.UI.CargoTradeHelper.GetUnitFreeSpaceFor(playerUnit, cargoClass);
            x0 = (x22 < t4 ? x22 : t4);
            goto L_1D7AE68;
            L_1D7AE64:
            x0 = 0;
            L_1D7AE68:
            return x0;
            L_1D7AE78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
