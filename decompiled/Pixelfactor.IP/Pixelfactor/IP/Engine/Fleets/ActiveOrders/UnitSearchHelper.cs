// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1873
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public static class UnitSearchHelper
    {
        // ---- Methods ----

        // RVA: 0x2090028 Offset: 0x2090028
        public static bool HasGoodRelationsWithUnitToDock(Unit unit, Faction localFaction)
        {
            if ((*(0x3B0B83E) & 1) != 0) {
                x0 = unit;
                x1 = localFaction;
                x19 = localFaction;
                x20 = unit;
                goto L_2090058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B83E) = 1;
            L_2090058:
            if (unit == 0) goto L_20900E0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_2090078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            L_2090078:
            t1 = UnityEngine.Object.op_Equality(x21, localFaction);
            if ((t1 & 1) == 0) goto L_2090094;
            x0 = 1;
            goto L_20900D4;
            L_2090094:
            t2 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(unit, localFaction);
            if ((t2 & 1) == 0) goto L_20900B0;
            x0 = 0;
            goto L_20900D4;
            L_20900B0:
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_20900E0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(unit + 0xA8), localFaction);
            x0 = (t3 > *(0x2B433BC) ? 1 : 0);
            L_20900D4:
            return x0;
            L_20900E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
