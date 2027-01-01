// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Assets.Scripts.Engine.Core
// TypeDefIndex: 1052
// ============================================================================
namespace Pixelfactor.IP.Assets.Scripts.Engine.Core
{
    public static class FleetUtils
    {
        // ---- Methods ----

        // RVA: 0x1F062CC Offset: 0x1F062CC
        public static bool CanSplitFleet(Fleet fleet)
        {
            if ((*(0x3B0AAC0) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F0630C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAC0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F0630C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0631C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0631C:
            t1 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t1 & 1) == 0) goto L_1F06350;
            if (fleet == 0) {
                x0 = t1;
                goto L_1F06360;
            }
            if (MEM64(fleet + 0x128) == 0) {
                x0 = t1;
                goto L_1F06360;
            }
            if (MEM32(MEM64(fleet + 0x128) + 0x18) >= 2) goto L_1F06350;
            x0 = 0;
            goto L_1F06354;
            L_1F06350:
            x0 = 1;
            L_1F06354:
            return x0;
            L_1F06360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F06364 Offset: 0x1F06364
        public static Fleet SplitFleet(Fleet fleet, Fleet fleetPrefab)
        {
            if ((*(0x3B0AAC1) & 1) != 0) {
                x1 = fleetPrefab;
                x19 = fleetPrefab;
                x21 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c__DisplayClass1_0));
                goto L_1F0646C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<UnitComponentHolder, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c.<SplitFleet>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c__DisplayClass1_0.<SplitFleet>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c__DisplayClass1_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot split fleet. Ship count is {0}" /* string literal */);
            *(0x3B0AAC1) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c__DisplayClass1_0));
            L_1F0646C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F0684C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = fleet;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), fleet);
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = MEM64((x0 + 0x10));
                goto L_1F0684C;
            }
            if (MEM64(MEM64((x0 + 0x10)) + 0x128) == 0) {
                x0 = MEM64((x0 + 0x10));
                goto L_1F0684C;
            }
            if (MEM32(MEM64(MEM64((x0 + 0x10)) + 0x128) + 0x18) <= 1) {
                x20 = (x0 + 0x10);
                x8 = MEM32(MEM64(MEM64((x0 + 0x10)) + 0x128) + 0x18);
                goto L_1F067B4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64((x0 + 0x10))) + 0x1B8))(MEM64((x0 + 0x10)), MEM64(MEM64(MEM64((x0 + 0x10))) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = (x0 + 0x10);
                x21 = MEM64(MEM64((x0 + 0x10)) + 0x20);
                x22 = x0;
                x23 = MEM64(MEM64((x0 + 0x10)) + 0x148);
                goto L_1F064EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = (x0 + 0x10);
            x21 = MEM64(MEM64((x0 + 0x10)) + 0x20);
            x22 = x0;
            x23 = MEM64(MEM64((x0 + 0x10)) + 0x148);
            L_1F064EC:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CreateAndInitPlayerFleet(x23, x21, fleetPrefab, 0);
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_1F0684C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitComponentHolder, bool>));
            if (x0 == 0) goto L_1F0684C;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c__DisplayClass1_0.<SplitFleet>b__0()));
            t3 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(x20) + 0x128), x0);
            if (MEM32(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c) + 0xE0) != 0) {
                x19 = t2;
                x21 = t3;
                x24 = &slot(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c));
                x8 = typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c);
                goto L_1F06588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c));
            x19 = t2;
            x21 = t3;
            x24 = &slot(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c));
            x8 = typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c);
            L_1F06588:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1F065F4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<UnitComponentHolder, int>));
                goto L_1F065B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<UnitComponentHolder, int>));
            x8 = MEM64(x24);
            L_1F065B0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F0684C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c.<SplitFleet>b__1_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1F065F4:
            t4 = System.Linq.Enumerable.OrderBy<object, int>(x21, x22);
            t5 = System.Linq.Enumerable.ToArray<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F0684C;
            }
            if (MEM32(t5 + 0x18) < 1) {
                x0 = t5;
                goto L_1F06674;
            }
            x0 = t5;
            x21 = t5;
            x22 = 0;
            x8 = MEM32(t5 + 0x18);
            L_1F06634:
            if (x22 >= x8) goto L_1F06850;
            if (MEM64((x21 + x22) + 0x20) == 0) goto L_1F0684C;
            if (MEM64(MEM64((x21 + x22) + 0x20) + 0x140) == 0) goto L_1F0684C;
            if (MEM64(MEM64(MEM64((x21 + x22) + 0x20) + 0x140) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64((x21 + x22) + 0x20) + 0x140) + 0x58);
                goto L_1F0684C;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(MEM64(MEM64(MEM64((x21 + x22) + 0x20) + 0x140) + 0x58), x19);
            if ((x22 + 2) < MEM32(x21 + 0x18)) {
                x22 = (x22 + 2);
                x8 = MEM32(x21 + 0x18);
                goto L_1F06634;
            }
            L_1F06674:
            if (x19 == 0) goto L_1F0684C;
            t6 = Pixelfactor.IP.Engine.Fleet.VeryBasicFleetRadiusCalculation(x19);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F0684C;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.VeryBasicFleetRadiusCalculation(MEM64(x20));
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F0684C;
            }
            t8 = UnityEngine.Component.get_transform(MEM64(x20));
            if (MEM64(x20) == 0) {
                x0 = t8;
                goto L_1F0684C;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x1B8))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f13 = f0;
                f14 = f1;
                f15 = f2;
                f8 = t6;
                f9 = t7;
                x20 = t8;
                x21 = MEM64(MEM64(x20) + 0x20);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F06704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f13 = f0;
            f14 = f1;
            f15 = f2;
            f8 = t6;
            f9 = t7;
            x20 = t8;
            x21 = MEM64(MEM64(x20) + 0x20);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F06704:
            if (*(0x3B07B16) != 0) goto L_1F06724;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F06724:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F06738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F06738:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0684C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f11 + ((f8 + f9) * f14));
                f11 = (f12 + ((f8 + f9) * f15));
                f9 = (f10 + ((f8 + f9) * f13));
                x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_1F0677C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f11 + ((f8 + f9) * f14));
            f11 = (f12 + ((f8 + f9) * f15));
            f9 = (f10 + ((f8 + f9) * f13));
            x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_1F0677C:
            t10 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x21, x22, 4, 0, x4);
            if (x20 == 0) {
                x0 = t10;
                goto L_1F0684C;
            }
            UnityEngine.Transform.set_localPosition(x20, 0);
            goto L_1F06820;
            L_1F067B4:
            local_c = x8;
            il2cpp_helper_0xB0EA88(typeof(int));
            t11 = System.String.Format("Cannot split fleet. Ship count is {0}" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = MEM64(x20);
                x20 = t11;
                goto L_1F0680C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = MEM64(x20);
            x20 = t11;
            L_1F0680C:
            UnityEngine.Debug.LogWarning(x20, x19);
            x19 = 0;
            L_1F06820:
            return x19;
            L_1F0684C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F06850:
            il2cpp_helper_0xB0EBC8(x0);
        }
    }
}
