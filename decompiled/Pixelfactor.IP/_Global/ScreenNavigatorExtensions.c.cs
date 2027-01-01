// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 221
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c
{
    // ---- Fields ----
    public static readonly ScreenNavigatorExtensions.<>c <>9; // 0x0
    public static Func<Fleet, FleetPickerItem> <>9__20_0; // 0x8
    public static BuildModeScreen.BuildModeItemSelectedHandler <>9__58_0; // 0x10
    public static Action<SectorMapScreen> <>9__69_0; // 0x18

    // ---- Methods ----

    // RVA: 0x20A2C08 Offset: 0x20A2C08
    private static void .cctor()
    {
        if ((*(0x3B0B906) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            goto L_20A2C38;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
        *(0x3B0B906) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
        L_20A2C38:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20A2C74;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20A2C74:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20A2C78 Offset: 0x20A2C78
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A2C80 Offset: 0x20A2C80
    internal FleetPickerItem <ShowFleetPicker>b__20_0(Fleet e)
    {
        if ((*(0x3B0B907) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem));
            goto L_20A2CB4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem));
        *(0x3B0B907) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem));
        L_20A2CB4:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_20A2CF4;
        Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem.ctor(x0);
        MEM64(x0 + 0x10) = e;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), e);
        MEM32(x0 + 0x18) = 2;
        return x0;
        L_20A2CF4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20A2CF8 Offset: 0x20A2CF8
    internal void <ShowBuildModeScreen>b__58_0(BuildModeScreen sender, BuildModeItemWrapper buildItem)
    {
        Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.AttemptToBuildStation(buildItem); // tail call
        return;
    }

    // RVA: 0x20A2D04 Offset: 0x20A2D04
    internal void <ShowSectorMapScreenWhenPilotting>b__69_0(SectorMapScreen sectorMapScreen)
    {
        if ((*(0x3B0B908) & 1) != 0) {
            x1 = sectorMapScreen;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = sectorMapScreen;
            goto L_20A2D48;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B908) = 1;
        x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_20A2D48:
        if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20A2D58;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        L_20A2D58:
        if (*(0x3B067FB) != 0) {
            x23 = 0x3b06000;
            goto L_20A2D78;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        x23 = 0x3b06000;
        L_20A2D78:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_20A2D8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_20A2D8C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A304C;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20A304C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_20A2DBC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
        x22 = &slot(typeof(UnityEngine.Object));
        L_20A2DBC:
        t1 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_20A2F18;
        }
        if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20A2DE0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        L_20A2DE0:
        if (MEM8(x23 + 0x7FB) != 0) goto L_20A2DFC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x23 + 0x7FB) = 1;
        L_20A2DFC:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_20A2E10;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_20A2E10:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A304C;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20A304C;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_20A304C;
        if (MEM8(x23 + 0x7FB) != 0) {
            x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0x20);
            goto L_20A2E4C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(x19);
        MEM8(x23 + 0x7FB) = 1;
        x0 = MEM64(x19);
        x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0x20);
        L_20A2E4C:
        if (MEM32(x0 + 0xE0) != 0) goto L_20A2E5C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x19);
        L_20A2E5C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_20A304C;
        }
        t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (t2 == 0) {
            x0 = t2;
            goto L_20A304C;
        }
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x22 = MEM64(t2 + 0x20);
            goto L_20A2E8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x22 = MEM64(t2 + 0x20);
        L_20A2E8C:
        t3 = UnityEngine.Object.op_Equality(x21, x22);
        if ((t3 & 1) == 0) {
            x0 = t3;
            goto L_20A2F18;
        }
        if (sectorMapScreen == 0) {
            x0 = t3;
            goto L_20A304C;
        }
        t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x21 = t4;
            goto L_20A2EC8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x21 = t4;
        L_20A2EC8:
        if (MEM8(x23 + 0x7FB) != 0) goto L_20A2EE4;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x23 + 0x7FB) = 1;
        L_20A2EE4:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_20A2EF8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_20A2EF8:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A304C;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20A304C;
        if (x21 == 0) goto L_20A304C;
        x1 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
        goto L_20A2F8C;
        L_20A2F18:
        if (sectorMapScreen == 0) goto L_20A304C;
        t5 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x21 = t5;
            goto L_20A2F40;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x21 = t5;
        L_20A2F40:
        if (MEM8(x23 + 0x7FB) != 0) goto L_20A2F5C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x23 + 0x7FB) = 1;
        L_20A2F5C:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_20A2F70;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_20A2F70:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_20A304C;
        }
        t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (x21 == 0) {
            x0 = t6;
            goto L_20A304C;
        }
        x1 = t6;
        L_20A2F8C:
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.set_SelectedUnit(x21, x1);
        t7 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        if (t7 == 0) {
            x0 = t7;
            goto L_20A304C;
        }
        if (MEM64(t7 + 0xC0) == 0) {
            x0 = t7;
            goto L_20A304C;
        }
        MEM8(MEM64(t7 + 0xC0) + 0xA1) = 1;
        if (MEM64(sectorMapScreen + 0xB8) == 0) {
            x0 = t7;
            goto L_20A304C;
        }
        MEM8(MEM64(sectorMapScreen + 0xB8) + 0x68) = 0;
        t8 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x20 = t8;
            goto L_20A2FE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x20 = t8;
        L_20A2FE8:
        if (MEM8(x23 + 0x7FB) != 0) goto L_20A3004;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x23 + 0x7FB) = 1;
        L_20A3004:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_20A3018;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_20A3018:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_20A304C;
        }
        t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (x20 == 0) {
            x0 = t9;
            goto L_20A304C;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnUnit(x20, t9); // tail call
        return;
        L_20A304C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
