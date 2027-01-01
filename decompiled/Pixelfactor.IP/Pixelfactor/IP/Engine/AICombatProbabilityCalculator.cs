// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1325
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class AICombatProbabilityCalculator
    {
        // ---- Methods ----

        // RVA: 0x1FAE640 Offset: 0x1FAE640
        public static float GetSimpleFleetProbabilityAgainstUnitOrUnitFleet(Fleet ourFleet, Unit foreignUnit)
        {
            t1 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetUnitOrFleetCombatRating(foreignUnit);
            if (t1 != 0) {
                f0 = t1;
                x19 = ourFleet;
                goto L_1FAE664;
            }
            goto L_1FAE68C;
            L_1FAE664:
            if (ourFleet == 0) goto L_1FAE694;
            L_1FAE68C:
            return x0;
            L_1FAE694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAE698 Offset: 0x1FAE698
        public static float GetUnitOrFleetCombatRating(Unit foreignUnit)
        {
            if ((*(0x3B0B18B) & 1) != 0) {
                x19 = foreignUnit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FAE6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B18B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FAE6D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FAE6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FAE6F0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(foreignUnit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FAE714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1FAE714:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAE73C;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_1FAE754;
            }
            return t2;
            L_1FAE73C:
            if (foreignUnit == 0) goto L_1FAE754;
            return Pixelfactor.IP.Engine.Unit.get_CombatRating(foreignUnit); // tail call
            L_1FAE754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAE7A4 Offset: 0x1FAE7A4
        public static float GetSimpleFleetProbabilityAgainstFleet(Fleet fleet, Fleet otherFleet)
        {
            if (otherFleet == 0) {
                x0 = fleet;
                x1 = otherFleet;
                goto L_1FAE7F4;
            }
            if (MEM32(otherFleet + 0x178) != 0) {
                f0 = MEM32(otherFleet + 0x178);
                goto L_1FAE7C4;
            }
            goto L_1FAE7EC;
            L_1FAE7C4:
            if (fleet == 0) goto L_1FAE7F4;
            L_1FAE7EC:
            return fleet;
            L_1FAE7F4:
            IL2CPP_THROW_NULL_REFERENCE(fleet);
        }

        // RVA: 0x1FAE758 Offset: 0x1FAE758
        public static float GetSimpleFleetProbabilityAgainstRating(Fleet fleet, float enemyCombatRating)
        {
            if (f0 != 0) {
                x0 = fleet;
                x1 = enemyCombatRating;
                goto L_1FAE770;
            }
            goto L_1FAE798;
            L_1FAE770:
            if (fleet == 0) goto L_1FAE7A0;
            L_1FAE798:
            return fleet;
            L_1FAE7A0:
            IL2CPP_THROW_NULL_REFERENCE(fleet);
        }

        // RVA: 0x1FAE7F8 Offset: 0x1FAE7F8
        public static float GetSimpleFleetProbabilityAgainstRating(float combatRating, float enemyCombatRating)
        {
            if (f1 == 0) {
                x0 = combatRating;
                goto L_1FAE824;
            }
            return combatRating;
            L_1FAE824:
            return combatRating;
        }
    }
}
