// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 561
// ============================================================================
private sealed class ChangeFleetHomeBase.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public IEnumerable<Fleet> fleets; // 0x10

    // ---- Methods ----

    // RVA: 0x21CF140 Offset: 0x21CF140
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CFAE4 Offset: 0x21CFAE4
    internal void <Change>b__0(UniverseMapScreen universeMap)
    {
        if ((*(0x3B0C449) & 1) != 0) {
            x0 = this;
            x1 = universeMap;
            x19 = universeMap;
            x20 = this;
            goto L_21CFB48;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.SectorPicked()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
        *(0x3B0C449) = 1;
        L_21CFB48:
        if (universeMap == 0) goto L_21CFC40;
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
        MEM8(universeMap + 0x158) = 1;
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            goto L_21CFB8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
        L_21CFB8C:
        t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectorsWithEnabledNavigation();
        MEM64(universeMap + 0x108) = t1;
        IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
        MEM8(universeMap + 0x118) = 0;
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_21CFC40;
        System.Action<object, object>.ctor(x0, 0, methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.SectorPicked()));
        MEM64(universeMap + 0x120) = x0;
        IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
        t2 = System.Linq.Enumerable.First<object>(this.fleets);
        if (t2 == 0) {
            x0 = t2;
            goto L_21CFC40;
        }
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(universeMap, MEM64(t2 + 0x20));
        t3 = System.Linq.Enumerable.First<object>(this.fleets);
        if (t3 == 0) {
            x0 = t3;
            goto L_21CFC40;
        }
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(universeMap, MEM64(t3 + 0x20));
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
        return;
        L_21CFC40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
