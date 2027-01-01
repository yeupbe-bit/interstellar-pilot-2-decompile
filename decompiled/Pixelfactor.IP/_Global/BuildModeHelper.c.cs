// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 855
// ============================================================================
private sealed class BuildModeHelper.<>c
{
    // ---- Fields ----
    public static readonly BuildModeHelper.<>c <>9; // 0x0
    public static Action<BuildModePlacementScreen> <>9__3_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EA60E4 Offset: 0x1EA60E4
    private static void .cctor()
    {
        if ((*(0x3B0A6F7) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c));
            goto L_1EA6114;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c));
        *(0x3B0A6F7) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c));
        L_1EA6114:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EA6150;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EA6150:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA6154 Offset: 0x1EA6154
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EA615C Offset: 0x1EA615C
    internal void <NavigateToBuildPlacementScreen>b__3_0(BuildModePlacementScreen screen)
    {
        if ((*(0x3B0A6F8) & 1) != 0) {
            x1 = screen;
            x19 = screen;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler));
            goto L_1EA61B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.Screen_OnBuilt()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.Screen_RequestBuild()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.OnBuiltHandler));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler));
        *(0x3B0A6F8) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler));
        L_1EA61B4:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_1EA6228;
        Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler.ctor(x0, 0, methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.Screen_RequestBuild()));
        if (screen == 0) goto L_1EA6228;
        Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.add_RequestBuild(screen, x0);
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.OnBuiltHandler));
        if (x0 == 0) goto L_1EA6228;
        Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.OnBuiltHandler.ctor(x0, 0, methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.Screen_OnBuilt()));
        Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.add_OnBuilt(screen, x0); // tail call
        return;
        L_1EA6228:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
