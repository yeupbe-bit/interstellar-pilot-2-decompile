// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 362
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public static class ShipListHelper
    {
        // ---- Methods ----

        // RVA: 0x217642C Offset: 0x217642C
        public static string GetShipNameClassAndFleetWithEmbeddedFleetSprite(Unit unit, bool shortName = False, bool omitFleetNameIfSingleShip = False, bool shortFleetName = True)
        {
            if ((*(0x3B0C0EA) & 1) != 0) {
                x1 = shortName;
                x19 = shortFleetName;
                x2 = omitFleetNameIfSingleShip;
                x20 = omitFleetNameIfSingleShip;
                x21 = shortName;
                x22 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = shortFleetName;
                goto L_2176498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" <sprite index=0>" /* string literal */);
            *(0x3B0C0EA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2176498:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21764B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = &slot(typeof(UnityEngine.Object));
            L_21764B0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, (shortName & 1));
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                x22 = t2;
                goto L_21764E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            x22 = t2;
            L_21764E8:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2176518;
            if ((omitFleetNameIfSingleShip & 1) == 0) {
                x0 = t3;
                goto L_2176530;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_2176570;
            }
            if (MEM64(x22 + 0x128) == 0) {
                x0 = t3;
                goto L_2176570;
            }
            if (MEM32(MEM64(x22 + 0x128) + 0x18) > 1) goto L_2176534;
            L_2176518:
            return x21;
            L_2176530:
            if (x22 == 0) goto L_2176570;
            L_2176534:
            t4 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(x22, (shortFleetName & 1));
            return System.String.Concat(x21, " <sprite index=0>" /* string literal */, t4); // tail call
            L_2176570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
