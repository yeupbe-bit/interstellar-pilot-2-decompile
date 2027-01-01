// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 562
// ============================================================================
private sealed class ChangeFleetHomeBase.<>c
{
    // ---- Fields ----
    public static readonly ChangeFleetHomeBase.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__4_1; // 0x8
    public static Func<SectorMapSelectionItem, bool> <>9__4_2; // 0x10
    public static Action<SectorMapScreen> <>9__4_0; // 0x18

    // ---- Methods ----

    // RVA: 0x21CFC44 Offset: 0x21CFC44
    private static void .cctor()
    {
        if ((*(0x3B0C44A) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
            goto L_21CFC74;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
        *(0x3B0C44A) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
        L_21CFC74:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21CFCB0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21CFCB0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21CFCB4 Offset: 0x21CFCB4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21CFCBC Offset: 0x21CFCBC
    internal void <ShowSectorMap>b__4_0(SectorMapScreen sectorMap)
    {
        if ((*(0x3B0C44B) & 1) != 0) {
            x0 = this;
            x1 = sectorMap;
            x19 = sectorMap;
            goto L_21CFD40;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.SectorMapItemPicked()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c.<ShowSectorMap>b__4_1()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c.<ShowSectorMap>b__4_2()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
        IL2CPP_RUNTIME_CLASS_INIT("Select home base" /* string literal */);
        *(0x3B0C44B) = 1;
        L_21CFD40:
        if (sectorMap == 0) goto L_21CFF08;
        if (MEM64(sectorMap + 0xB8) == 0) {
            x0 = MEM64(sectorMap + 0xB8);
            goto L_21CFF08;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select home base" /* string literal */);
        if (MEM64(sectorMap + 0xB8) == 0) goto L_21CFF08;
        MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c) + 0xE0) != 0) {
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c);
            x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
            goto L_21CFD90;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
        x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c);
        x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
        x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
        L_21CFD90:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            goto L_21CFDF8;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x21 = &slot(typeof(System.Func<Unit, bool>));
            goto L_21CFDB4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x23);
        x21 = &slot(typeof(System.Func<Unit, bool>));
        L_21CFDB4:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_21CFF08;
        System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c.<ShowSectorMap>b__4_1()));
        MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
        x21 = x0;
        L_21CFDF8:
        if (x20 == 0) goto L_21CFF08;
        MEM64(x20 + 0xD0) = x21;
        IL2CPP_WRITE_BARRIER((x20 + 0xD0), x21);
        if (MEM64(sectorMap + 0xB8) == 0) goto L_21CFF08;
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x0 = MEM64(x23);
            x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            goto L_21CFE2C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x0 = MEM64(x23);
        x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
        L_21CFE2C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_21CFE94;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x21 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            goto L_21CFE50;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x23);
        x21 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
        L_21CFE50:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_21CFF08;
        System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c.<ShowSectorMap>b__4_2()));
        MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
        x21 = x0;
        L_21CFE94:
        if (x20 == 0) goto L_21CFF08;
        MEM64(x20 + 0xE0) = x21;
        IL2CPP_WRITE_BARRIER((x20 + 0xE0), x21);
        il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
        if (x0 == 0) goto L_21CFF08;
        System.Action<object, SectorMapSelectionItem>.ctor(x0, 0, methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.SectorMapItemPicked()));
        if (MEM64(sectorMap + 0xB8) == 0) goto L_21CFF08;
        MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
        return;
        L_21CFF08:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21CFF0C Offset: 0x21CFF0C
    internal bool <ShowSectorMap>b__4_1(Unit unit)
    {
        if ((*(0x3B0C44C) & 1) != 0) {
            x19 = unit;
            goto L_21CFF38;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0C44C) = 1;
        L_21CFF38:
        t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
        if ((t1 & 1) != 0) goto L_21CFF5C;
        if (unit == 0) {
            x0 = t1;
            goto L_21CFFE0;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
        if ((t2 & 1) == 0) goto L_21CFF6C;
        L_21CFF5C:
        return 1;
        L_21CFF6C:
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21CFF84;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_21CFF84:
        if (*(0x3B067FB) != 0) goto L_21CFFA4;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_21CFFA4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21CFFB8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21CFFB8:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_21CFFE0;
        }
        t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
        return Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.CanUnitBeHomeBase(unit, t3); // tail call
        L_21CFFE0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21CFFE4 Offset: 0x21CFFE4
    internal bool <ShowSectorMap>b__4_2(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C44D) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21D004C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<Fleet>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0C44D) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_21D004C:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21D0060;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = MEM64(item);
        L_21D0060:
        t1 = UnityEngine.Object.op_Equality(x20, 0);
        if ((t1 & 1) == 0) goto L_21D007C;
        x0 = 1;
        goto L_21D00D8;
        L_21D007C:
        if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8));
            x21 = MEM64(item);
            x22 = &slot(methodof(System.Linq.Enumerable.Contains<Fleet>()));
            goto L_21D00B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8));
        x21 = MEM64(item);
        x22 = &slot(methodof(System.Linq.Enumerable.Contains<Fleet>()));
        L_21D00B4:
        t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
        t3 = System.Linq.Enumerable.Contains<object>(x20, t2);
        if ((t3 & 1) == 0) goto L_21D00E8;
        x0 = 0;
        L_21D00D8:
        return x0;
        L_21D00E8:
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x19 = MEM64(item);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21D0104;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x19 = MEM64(item);
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_21D0104:
        if (*(0x3B067FB) != 0) goto L_21D0124;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_21D0124:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21D0138;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21D0138:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_21D0164;
        }
        t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
        return Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.CanUnitBeHomeBase(x19, t4); // tail call
        L_21D0164:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
