// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ShipTrade
// TypeDefIndex: 1643
// ============================================================================
namespace Pixelfactor.IP.Engine.ShipTrade
{
    public static class ShipTradeHelper
    {
        // ---- Methods ----

        // RVA: 0x2025BB4 Offset: 0x2025BB4
        public static int GetTradeInCost(EngineASX engine, Unit unitBeingSold, Faction sellerFaction, Faction buyerFaction)
        {
            if ((*(0x3B0B512) & 1) != 0) {
                x1 = unitBeingSold;
                x19 = engine;
                x2 = sellerFaction;
                x20 = sellerFaction;
                x21 = buyerFaction;
                x22 = unitBeingSold;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = buyerFaction;
                goto L_2025BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B512) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2025BFC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2025C0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2025C0C:
            t1 = UnityEngine.Object.op_Inequality(unitBeingSold, 0);
            if ((t1 & 1) == 0) goto L_2025C88;
            if (unitBeingSold == 0) {
                x0 = t1;
                goto L_2025CA0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(unitBeingSold, 1, 1);
            if (buyerFaction == 0) {
                x0 = t2;
                goto L_2025CA0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(buyerFaction, 1, sellerFaction, 0, x4);
            if (engine == 0) {
                x0 = t3;
                goto L_2025CA0;
            }
            if (MEM64(engine + 0x440) == 0) {
                x0 = t3;
                goto L_2025CA0;
            }
            return Pixelfactor.Maths.RoundUpToInt(MEM32(MEM64(engine + 0x440) + 0x28), 0); // tail call
            L_2025C88:
            return 0;
            L_2025CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
