// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1933
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionAICargoBuySellCheck
    {
        // ---- Methods ----

        // RVA: 0x20E41C4 Offset: 0x20E41C4
        public static bool FactionWillSellItem(FactionAIBase faction, Unit unit, CargoClass cargoClass, Faction otherFaction, out int price, out Nullable<int> maxQuantity)
        {
            MEM32(price) = 0;
            MEM64(maxQuantity) = 0;
            if (faction == 0) {
                x0 = faction;
                x1 = unit;
                x2 = cargoClass;
                x3 = otherFaction;
                x4 = price;
                x5 = maxQuantity;
                goto L_20E4260;
            }
            if (MEM64(faction + 0xA8) == 0) {
                x0 = MEM64(faction + 0xA8);
                goto L_20E4260;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.WillTradeCargoType(MEM64(faction + 0xA8), cargoClass);
            if ((t1 & 1) == 0) goto L_20E4248;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.WillFactionTradeItem(t1, unit, cargoClass, -1, maxQuantity);
            if ((t2 & 1) == 0) goto L_20E4248;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.GetCargoPrice(faction, cargoClass, otherFaction, -1);
            MEM32(price) = t3;
            x0 = 1;
            goto L_20E424C;
            L_20E4248:
            x0 = 0;
            L_20E424C:
            return x0;
            L_20E4260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E4444 Offset: 0x20E4444
        public static bool FactionWillBuyItem(FactionAIBase factionAI, Unit buyingUnit, CargoClass cargoClass, int maxQuantityForSale, Faction otherFaction, out int price, out Nullable<int> resultingMaxQuantityToBuy)
        {
            if ((*(0x3B0BB6B) & 1) != 0) {
                x0 = factionAI;
                x1 = buyingUnit;
                x19 = resultingMaxQuantityToBuy;
                x2 = cargoClass;
                x20 = price;
                x21 = otherFaction;
                x22 = cargoClass;
                x23 = factionAI;
                x24 = buyingUnit;
                x25 = maxQuantityForSale;
                x3 = maxQuantityForSale;
                x4 = otherFaction;
                x5 = price;
                x6 = resultingMaxQuantityToBuy;
                goto L_20E44E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB6B) = 1;
            L_20E44E0:
            local_68 = 0;
            local_5c = 0;
            MEM32(price) = 0;
            MEM64(resultingMaxQuantityToBuy) = 0;
            if (factionAI == 0) goto L_20E47EC;
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_20E47EC;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.WillTradeCargoType(MEM64(factionAI + 0xA8), cargoClass);
            if ((t1 & 1) == 0) goto L_20E47BC;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.WillFactionTradeItem(t1, buyingUnit, cargoClass, 1, resultingMaxQuantityToBuy);
            if ((t2 & 1) == 0) goto L_20E47BC;
            if (cargoClass == 0) {
                x0 = t2;
                goto L_20E47EC;
            }
            if (MEM8(cargoClass + 0x4A) == 0) goto L_20E45E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20E4548;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20E4548:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(buyingUnit);
            if (buyingUnit == 0) {
                x0 = t3;
                goto L_20E47EC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x26 = MEM64(buyingUnit + 0xA8);
                x27 = &slot(typeof(UnityEngine.Object));
                x28 = t3;
                goto L_20E4580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x26 = MEM64(buyingUnit + 0xA8);
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = t3;
            L_20E4580:
            t4 = Pixelfactor.IP.Engine.FactionExtensions.GetMaxJumpDistanceFromHomeSector(x26);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x27 = t4;
                goto L_20E45A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x27 = t4;
            L_20E45A4:
            t5 = UnityEngine.Object.op_Inequality(x28, 0);
            if ((t5 & 1) == 0) goto L_20E4600;
            if (x28 == 0) {
                x0 = t5;
                goto L_20E47EC;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_HomeSectorOrFactionHomeSector(x28);
            if (MEM64(x28 + 0xC8) == 0) {
                x0 = t6;
                goto L_20E47EC;
            }
            local_40 = MEM64(x28 + 0xB0);
            local_48 = t6;
            x27 = MEM32(MEM64(x28 + 0xC8) + 0x34);
            goto L_20E4604;
            L_20E45E0:
            t7 = Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.GetCargoPrice(factionAI, cargoClass, otherFaction, 1);
            MEM32(price) = t7;
            x24 = 1;
            goto L_20E47C0;
            L_20E4600:
            local_40 = 0;
            local_48 = 0;
            L_20E4604:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E461C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E461C:
            if (*(0x3B067FB) != 0) goto L_20E463C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E463C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20E4650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20E4650:
            t8 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x1B8))(x24, MEM64(MEM64(x24) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x26 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x27 = (x27 < 3 ? x27 : 3);
                x28 = MEM64(x24 + 0x20);
                x8 = MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0);
                x9 = 3;
                goto L_20E46A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x26 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x27 = (x27 < 3 ? x27 : 3);
            x28 = MEM64(x24 + 0x20);
            L_20E46A0:
            local_28 = (sp + 0x68);
            local_30 = 0;
            local_10 = 0;
            local_8 = 0;
            local_18 = (sp + 0x6c);
            local_20 = (sp + 0x5c);
            local_0 = 0;
            t9 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetBestSellLocation(x26, x29, 0, x28, x27, cargoClass, maxQuantityForSale, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = t9;
                goto L_20E4718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = t9;
            L_20E4718:
            t10 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t10 & 1) != 0) goto L_20E47BC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20E4748;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20E4748:
            t11 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x24, cargoClass);
            local_68 = (x25 - t11);
            if ((x25 - t11) < 1) goto L_20E47BC;
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_20E47EC;
            }
            t12 = Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(MEM64(factionAI + 0xA8), 1, otherFaction, 0, x4);
            MEM32(price) = t12;
            local_50 = 0;
            System.Nullable<int>.ctor((sp + 0x50), (x25 - t11));
            MEM64(resultingMaxQuantityToBuy) = 0;
            x24 = 1;
            goto L_20E47C0;
            L_20E47BC:
            x24 = 0;
            L_20E47C0:
            return x24;
            L_20E47EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E43F0 Offset: 0x20E43F0
        private static int GetCargoPrice(FactionAIBase faction, CargoClass cargoClass, Faction otherFaction, TradeType aiTradeType)
        {
            if (cargoClass == 0) {
                x0 = faction;
                x1 = cargoClass;
                x2 = otherFaction;
                x3 = aiTradeType;
                goto L_20E4440;
            }
            if (faction == 0) goto L_20E4440;
            if (MEM64(faction + 0xA8) == 0) {
                x0 = MEM64(faction + 0xA8);
                goto L_20E4440;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(MEM64(faction + 0xA8), aiTradeType, otherFaction, 0, x4); // tail call
            L_20E4440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E4264 Offset: 0x20E4264
        private static bool WillFactionTradeItem(FactionAIBase factionAI, Unit tradingUnit, CargoClass cargoClass, TradeType tradeType, out Nullable<int> maxQuantity)
        {
            if ((*(0x3B0BB6C) & 1) != 0) {
                x1 = tradingUnit;
                x19 = maxQuantity;
                x2 = cargoClass;
                x20 = cargoClass;
                x21 = tradingUnit;
                x22 = tradeType;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = tradeType;
                x4 = maxQuantity;
                goto L_20E42B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB6C) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20E42B8:
            MEM64(maxQuantity) = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20E42D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20E42D4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(tradingUnit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = t1;
                goto L_20E42F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = t1;
            L_20E42F8:
            t2 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E4324;
            }
            x0 = 0;
            L_20E4310:
            return x0;
            L_20E4324:
            if (x23 == 0) goto L_20E43EC;
            if (MEM32(x23 + 0x40) <= 0x10) {
                x8 = MEM32(x23 + 0x40);
                goto L_20E4354;
            }
            if (MEM32(x23 + 0x40) <= 0x40) {
                x8 = MEM32(x23 + 0x40);
                goto L_20E437C;
            }
            if (MEM32(x23 + 0x40) == 0x80) goto L_20E43B4;
            if (MEM32(x23 + 0x40) == 0x200) goto L_20E43B4;
            goto L_20E43B4;
            L_20E4354:
            if (x8 <= 4) goto L_20E438C;
            if (x8 == 8) goto L_20E43AC;
            if (x8 != 0x10) goto L_20E43B4;
            if (cargoClass == 0) goto L_20E43EC;
            if (MEM8(cargoClass + 0x24) != 0) goto L_20E43AC;
            goto L_20E43B8;
            L_20E437C:
            if (x8 == 0x20) goto L_20E43B4;
            goto L_20E43B4;
            L_20E438C:
            if ((x8 - 1) < 2) goto L_20E43B4;
            if (x8 != 4) goto L_20E43B4;
            if (cargoClass == 0) goto L_20E43EC;
            if (MEM8(cargoClass + 0x4A) == 0) goto L_20E43B8;
            L_20E43AC:
            x0 = 1;
            goto L_20E4310;
            L_20E43B4:
            if (cargoClass == 0) goto L_20E43EC;
            L_20E43B8:
            if (tradeType != 1) {
                x0 = 0;
                goto L_20E4310;
            }
            if (MEM8(cargoClass + 0x48) == 0) {
                x0 = 0;
                goto L_20E4310;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.WillFactionBuyEquipment(tradingUnit, cargoClass, maxQuantity); // tail call
            L_20E43EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E47F0 Offset: 0x20E47F0
        private static bool WillFactionBuyEquipment(Unit tradingUnit, CargoClass cargoClass, out Nullable<int> maxQuantity)
        {
            if ((*(0x3B0BB6D) & 1) != 0) {
                x19 = maxQuantity;
                x2 = maxQuantity;
                x20 = cargoClass;
                x21 = tradingUnit;
                goto L_20E4838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB6D) = 1;
            L_20E4838:
            MEM64(maxQuantity) = 0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.UnitCanUseEquipment(tradingUnit, cargoClass);
            if ((t1 & 1) == 0) goto L_20E49CC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20E4864;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20E4864:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(tradingUnit);
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIRearmer.GetFleetEquipmentUsageWhenRearming(t2);
            if (tradingUnit == 0) goto L_20E49E4;
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(tradingUnit);
            if (t4 == 0) {
                x0 = t4;
                goto L_20E49E4;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(t4);
            if (*(0x3B06C10) != 0) {
                f8 = t3;
                f9 = t5;
                goto L_20E48B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = t3;
            f9 = t5;
            L_20E48B8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_20E48D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_20E48D4:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_20E4904;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_20E492C;
            }
            f0 = local_18;
            f1 = ?;
            goto L_20E4918;
            L_20E4904:
            if (f0 != ?) {
                f1 = ?;
                goto L_20E4938;
            }
            f0 = local_18;
            f1 = ?;
            L_20E4918:
            f8 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_20E4940;
            L_20E492C:
            f8 = ((int)((f8 + f1)));
            goto L_20E4940;
            L_20E4938:
            f8 = ((int)((f8 + f1)));
            L_20E4940:
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(tradingUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_20E49E4;
            }
            if (((f8 == 0x7ff0000000000000 ? -0x31000000 : (float)(((int)(f8)))) - MEM32(t6 + 0x34)) <= 0) goto L_20E49CC;
            if (cargoClass == 0) {
                x0 = t6;
                goto L_20E49E4;
            }
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), ((((f8 == 0x7ff0000000000000 ? -0x31000000 : (float)(((int)(f8)))) - MEM32(t6 + 0x34)) / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((((f8 == 0x7ff0000000000000 ? -0x31000000 : (float)(((int)(f8)))) - MEM32(t6 + 0x34)) / MEM32(cargoClass + 0x64))))));
            MEM64(maxQuantity) = 0;
            x0 = 1;
            goto L_20E49D0;
            L_20E49CC:
            x0 = 0;
            L_20E49D0:
            return x0;
            L_20E49E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E49E8 Offset: 0x20E49E8
        private static bool UnitCanUseEquipment(Unit unit, CargoClass cargoClass)
        {
            if ((*(0x3B0BB6E) & 1) != 0) {
                x0 = unit;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = unit;
                x21 = 0x3b0b000;
                goto L_20E4A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BB6E) = 1;
            x21 = 0x3b0b000;
            L_20E4A60:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_20E4B94;
            if (MEM64(unit + 0x88) == 0) goto L_20E4B94;
            if (MEM64(MEM64(unit + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x178);
                goto L_20E4B94;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x24 = &slot(typeof(UnityEngine.Object));
            L_20E4AC0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E4B58;
            }
            if (local_18 == 0) goto L_20E4AF0;
            if (MEM8(MEM64(local_18) + 0x12C) >= MEM8(MEM64(x23) + 0x12C)) {
                x10 = MEM64(local_18);
                x11 = MEM8(MEM64(x23) + 0x12C);
                x8 = local_18;
                x9 = MEM64(x23);
                goto L_20E4AF8;
            }
            L_20E4AF0:
            x20 = 0;
            goto L_20E4B0C;
            L_20E4AF8:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_20E4B0C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20E4B1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20E4B1C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E4AC0;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20E4B90;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x198))(x20, cargoClass, MEM64(MEM64(x20) + 0x1A0), x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E4AC0;
            }
            x0 = t4;
            x19 = 1;
            x20 = 4;
            goto L_20E4B60;
            L_20E4B58:
            x19 = 0;
            x20 = 5;
            L_20E4B60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E4B6C:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_20E4B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E4B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E4BA8;
            L_20E4BA8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E4BDC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_20E4BE4;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_20E4B6C;
            L_20E4BDC:
            x20 = 0;
            goto L_20E4BF0;
            L_20E4BE4:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20E4BF0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E4C08;
            _Unwind_Resume(x19);
            L_20E4C08:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E4CAC Offset: 0x20E4CAC
        private static Nullable<int> GetRequiredCountOFEquipment(Unit unit)
        {
            return 0;
        }
    }
}
