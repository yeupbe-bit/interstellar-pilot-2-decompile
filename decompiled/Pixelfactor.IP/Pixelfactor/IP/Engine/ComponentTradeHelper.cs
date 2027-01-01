// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1065
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class ComponentTradeHelper
    {
        // ---- Methods ----

        // RVA: 0x1F0DB5C Offset: 0x1F0DB5C
        public static int GetComponentClassSaleCost(EngineASX engine, ComponentClass componentClass, Faction sellerFaction, Faction buyerFaction)
        {
            if ((*(0x3B0AAF7) & 1) != 0) {
                x0 = engine;
                x1 = componentClass;
                x19 = buyerFaction;
                x2 = sellerFaction;
                x20 = sellerFaction;
                x21 = componentClass;
                x3 = buyerFaction;
                goto L_1F0DB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAF7) = 1;
            L_1F0DB94:
            if (componentClass == 0) goto L_1F0DC3C;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetActualCost(componentClass);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F0DBC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F0DBC4:
            t2 = UnityEngine.Object.op_Inequality(sellerFaction, 0);
            if ((t2 & 1) == 0) goto L_1F0DC20;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F0DBE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F0DBE8:
            t3 = UnityEngine.Object.op_Inequality(buyerFaction, 0);
            if ((t3 & 1) == 0) goto L_1F0DC20;
            if (sellerFaction == 0) {
                x0 = t3;
                goto L_1F0DC3C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(sellerFaction, -1, buyerFaction, 0, x4);
            x21 = t4;
            L_1F0DC20:
            return Pixelfactor.Maths.RoundUpToInt(0x19, 0); // tail call
            L_1F0DC3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0DC40 Offset: 0x1F0DC40
        public static int GetComponentClassBuyCost(EngineASX engine, ComponentClass componentClass, Faction sellerFaction, Faction buyerFaction)
        {
            if ((*(0x3B0AAF8) & 1) != 0) {
                x0 = engine;
                x1 = componentClass;
                x19 = sellerFaction;
                x2 = sellerFaction;
                x20 = buyerFaction;
                x21 = componentClass;
                x3 = buyerFaction;
                goto L_1F0DC78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAF8) = 1;
            L_1F0DC78:
            if (componentClass == 0) goto L_1F0DD20;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetActualCost(componentClass);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F0DCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F0DCA8:
            t2 = UnityEngine.Object.op_Inequality(buyerFaction, 0);
            if ((t2 & 1) == 0) goto L_1F0DD04;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F0DCCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F0DCCC:
            t3 = UnityEngine.Object.op_Inequality(sellerFaction, 0);
            if ((t3 & 1) == 0) goto L_1F0DD04;
            if (buyerFaction == 0) {
                x0 = t3;
                goto L_1F0DD20;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(buyerFaction, 1, sellerFaction, 0, x4);
            x21 = t4;
            L_1F0DD04:
            return Pixelfactor.Maths.RoundUpToInt(0x19, 0); // tail call
            L_1F0DD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0DD24 Offset: 0x1F0DD24
        public static int GetComponentBuyCost(EngineASX engine, ComponentBase component, Faction sellerFaction, Faction buyerFaction)
        {
            if ((*(0x3B0AAF9) & 1) != 0) {
                x0 = engine;
                x1 = component;
                x19 = sellerFaction;
                x2 = sellerFaction;
                x20 = buyerFaction;
                x21 = component;
                x3 = buyerFaction;
                goto L_1F0DD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAF9) = 1;
            L_1F0DD5C:
            if (component == 0) goto L_1F0DE04;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.CalculateMoneyValue(component);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F0DD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F0DD8C:
            t2 = UnityEngine.Object.op_Inequality(buyerFaction, 0);
            if ((t2 & 1) == 0) goto L_1F0DDE8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F0DDB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F0DDB0:
            t3 = UnityEngine.Object.op_Inequality(sellerFaction, 0);
            if ((t3 & 1) == 0) goto L_1F0DDE8;
            if (buyerFaction == 0) {
                x0 = t3;
                goto L_1F0DE04;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(buyerFaction, 1, sellerFaction, 0, x4);
            x21 = t4;
            L_1F0DDE8:
            return Pixelfactor.Maths.RoundUpToInt(0x19, 0); // tail call
            L_1F0DE04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0DE08 Offset: 0x1F0DE08
        public static int AdjustComponentPrice(int price)
        {
            if ((*(0x3B0AAFA) & 1) != 0) {
                x19 = price;
                goto L_1F0DE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AAFA) = 1;
            L_1F0DE34:
            if (price < 1) goto L_1F0DEBC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0DE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0DE54:
            if (*(0x3B067FB) != 0) goto L_1F0DE74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F0DE74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0DE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0DE88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0DECC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_1F0DECC;
            return Pixelfactor.Maths.RoundUpToInt(0x19, 0); // tail call
            L_1F0DEBC:
            return 0;
            L_1F0DECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0DED0 Offset: 0x1F0DED0
        public static int AdjustComponentPrice(int price, EngineEconomySettings engineEconomySettings)
        {
            if (price < 1) goto L_1F0DEFC;
            if (engineEconomySettings == 0) {
                x0 = price;
                x1 = engineEconomySettings;
                goto L_1F0DF08;
            }
            return Pixelfactor.Maths.RoundUpToInt(0x19, 0); // tail call
            L_1F0DEFC:
            return 0;
            L_1F0DF08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
