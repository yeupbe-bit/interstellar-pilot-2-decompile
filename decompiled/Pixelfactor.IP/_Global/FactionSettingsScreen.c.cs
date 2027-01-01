// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 768
// ============================================================================
private sealed class FactionSettingsScreen.<>c
{
    // ---- Fields ----
    public static readonly FactionSettingsScreen.<>c <>9; // 0x0
    public static Func<UniverseMapItemUI, bool> <>9__18_1; // 0x8
    public static Action<UniverseMapScreen> <>9__18_0; // 0x10
    public static Func<string, bool> <>9__20_0; // 0x18

    // ---- Methods ----

    // RVA: 0x1E89288 Offset: 0x1E89288
    private static void .cctor()
    {
        if ((*(0x3B0A596) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            goto L_1E892B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
        *(0x3B0A596) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
        L_1E892B8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E892F4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E892F4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E892F8 Offset: 0x1E892F8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E89300 Offset: 0x1E89300
    internal void <AutopilotExcludeSectorsButtonClick>b__18_0(UniverseMapScreen universeMap)
    {
        if ((*(0x3B0A597) & 1) != 0) {
            x0 = this;
            x1 = universeMap;
            x19 = universeMap;
            goto L_1E89354;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UniverseMapItemUI, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c.<AutopilotExcludeSectorsButtonClick>b__18_1()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
        IL2CPP_RUNTIME_CLASS_INIT("Select sectors to exclude navigation..." /* string literal */);
        *(0x3B0A597) = 1;
        L_1E89354:
        if (universeMap == 0) goto L_1E89428;
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select sectors to exclude navigation..." /* string literal */);
        MEM16(universeMap + 0x158) = 1;
        MEM8(universeMap + 0x118) = 0;
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c) + 0xE0) != 0) {
            x0 = typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
            goto L_1E89398;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
        x0 = typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c);
        x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c));
        L_1E89398:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            goto L_1E89400;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x20 = &slot(typeof(System.Func<UniverseMapItemUI, bool>));
            goto L_1E893BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x22);
        x20 = &slot(typeof(System.Func<UniverseMapItemUI, bool>));
        L_1E893BC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E89428;
        System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen.<>c.<AutopilotExcludeSectorsButtonClick>b__18_1()));
        MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
        x20 = x0;
        L_1E89400:
        MEM64(universeMap + 0xB8) = x20;
        IL2CPP_WRITE_BARRIER((universeMap + 0xB8), x20);
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
        return;
        L_1E89428:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E8942C Offset: 0x1E8942C
    internal bool <AutopilotExcludeSectorsButtonClick>b__18_1(UniverseMapItemUI item)
    {
        if ((*(0x3B0A598) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1E89460;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0A598) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1E89460:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E89470;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1E89470:
        if (*(0x3B067FB) != 0) goto L_1E89490;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1E89490:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1E894A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1E894A4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1E894E8;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (item == 0) {
            x0 = t1;
            goto L_1E894E8;
        }
        if (t1 == 0) {
            x0 = t1;
            goto L_1E894E8;
        }
        Pixelfactor.IP.Engine.Factions.Faction.ToggleAllowSectorNavigation(t1, MEM64(item + 0x88));
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Refresh(item);
        return 0;
        L_1E894E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E894EC Offset: 0x1E894EC
    internal bool <RandomizePilotTitleButtonClick>b__20_0(string e)
    {
        if ((*(0x3B0A599) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1E89520;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0A599) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1E89520:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E89530;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1E89530:
        if (*(0x3B067FB) != 0) goto L_1E89550;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1E89550:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1E89564;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1E89564:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E89598;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1E89598;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) goto L_1E89598;
        return System.String.op_Inequality(e, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x18)); // tail call
        L_1E89598:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
