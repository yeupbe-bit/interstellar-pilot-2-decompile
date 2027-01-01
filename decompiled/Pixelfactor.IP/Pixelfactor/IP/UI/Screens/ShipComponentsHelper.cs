// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 361
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public static class ShipComponentsHelper
    {
        // ---- Methods ----

        // RVA: 0x21760BC Offset: 0x21760BC
        public static IEnumerable<ComponentBay> GetUnitVisibleBays(Unit unit)
        {
            if ((*(0x3B0C0E8) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_2176158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ComponentBay, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ComponentBay, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c.<GetUnitVisibleBays>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c.<GetUnitVisibleBays>b__0_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c.<GetUnitVisibleBays>b__0_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c));
            *(0x3B0C0E8) = 1;
            L_2176158:
            if (unit == 0) goto L_2176350;
            if (MEM64(unit + 0x88) == 0) goto L_2176350;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c);
                x19 = MEM64(MEM64(unit + 0x88) + 0xB8);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c));
                goto L_2176184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c);
            x19 = MEM64(MEM64(unit + 0x88) + 0xB8);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c));
            L_2176184:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21761EC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, bool>));
                goto L_21761A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<ComponentBay, bool>));
            L_21761A8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2176350;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c.<GetUnitVisibleBays>b__0_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_21761EC:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x22);
                goto L_2176220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            x8 = MEM64(x22);
            L_2176220:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_217628C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, int>));
                goto L_2176248;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<ComponentBay, int>));
            x8 = MEM64(x22);
            L_2176248:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2176350;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c.<GetUnitVisibleBays>b__0_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_217628C:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x22);
                goto L_21762C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            x8 = MEM64(x22);
            L_21762C0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_217632C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, string>));
                goto L_21762E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<ComponentBay, string>));
            x8 = MEM64(x22);
            L_21762E8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2176350;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c.<GetUnitVisibleBays>b__0_2()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_217632C:
            return System.Linq.Enumerable.ThenBy<object, object>(x19, x20); // tail call
            L_2176350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
