// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 627
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public static class OrderButtonHelper
    {
        // ---- Methods ----

        // RVA: 0x21D6EE8 Offset: 0x21D6EE8
        public static void OnShowedSectorMapForOrderTarget(NewOrderTarget newOrderTarget, SectorMapScreen sectorMapScreen)
        {
            if ((*(0x3B0C512) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = sectorMapScreen;
                x19 = newOrderTarget;
                x20 = sectorMapScreen;
                goto L_21D6F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C512) = 1;
            L_21D6F28:
            if (newOrderTarget == 0) goto L_21D6FF4;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsSingleFleet(newOrderTarget);
            if ((t1 & 1) != 0) goto L_21D6F4C;
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsSingleUnitWithoutFleet(newOrderTarget);
            if ((t2 & 1) == 0) goto L_21D6FE4;
            L_21D6F4C:
            t3 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_SingleSector(newOrderTarget);
            if (sectorMapScreen == 0) {
                x0 = t3;
                goto L_21D6FF4;
            }
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
            if (t4 == 0) {
                x0 = t4;
                goto L_21D6FF4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                x22 = MEM64(t4 + 0x30);
                goto L_21D6F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            x22 = MEM64(t4 + 0x30);
            L_21D6F90:
            t5 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t5 & 1) == 0) goto L_21D6FE4;
            if (MEM64(sectorMapScreen + 0xB8) == 0) {
                x0 = t5;
                goto L_21D6FF4;
            }
            t6 = System.Linq.Enumerable.First<object>(MEM64(newOrderTarget + 0x20));
            if (MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) == 0) {
                x0 = t6;
                goto L_21D6FF4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnUnit(MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58), t6); // tail call
            return;
            L_21D6FE4:
            return;
            L_21D6FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
