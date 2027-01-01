// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 445
// ============================================================================
private sealed class GodModeGeneralOptions.<>c
{
    // ---- Fields ----
    public static readonly GodModeGeneralOptions.<>c <>9; // 0x0
    public static MessageBoxScreen.MessageBoxDismissedHandler <>9__13_5; // 0x8
    public static UnityAction <>9__13_2; // 0x10
    public static UnityAction <>9__13_3; // 0x18
    public static UnityAction <>9__13_4; // 0x20
    public static Func<Sector, bool> <>9__35_0; // 0x28
    public static Func<Sector, bool> <>9__36_0; // 0x30

    // ---- Methods ----

    // RVA: 0x219D0FC Offset: 0x219D0FC
    private static void .cctor()
    {
        if ((*(0x3B0C25A) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            goto L_219D12C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
        *(0x3B0C25A) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
        L_219D12C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_219D168;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_219D168:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219D16C Offset: 0x219D16C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x219D174 Offset: 0x219D174
    internal void <Awake>b__13_2()
    {
        if ((*(0x3B0C25B) & 1) != 0) goto L_219D1D0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_5()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
        IL2CPP_RUNTIME_CLASS_INIT("Disable God Mode" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to disable god mode for this scenario? This action cannot be reversed." /* string literal */);
        *(0x3B0C25B) = 1;
        L_219D1D0:
        if (*(0x3B067FC) != 0) {
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            goto L_219D1F8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
        L_219D1F8:
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x0 = MEM64(x23);
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x20 = &slot("Are you sure you want to disable god mode for this scenario? This action cannot be reversed." /* string literal */);
            goto L_219D228;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x0 = MEM64(x23);
        x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
        x20 = &slot("Are you sure you want to disable god mode for this scenario? This action cannot be reversed." /* string literal */);
        L_219D228:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
            x20 = MEM64(x20);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            goto L_219D294;
        }
        if (MEM32(x0 + 0xE0) != 0) {
            x20 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            goto L_219D250;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x23);
        x20 = MEM64(x20);
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
        L_219D250:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_219D2D0;
        Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_5()));
        MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
        x21 = x0;
        L_219D294:
        if (x19 == 0) goto L_219D2D0;
        Pixelfactor.IP.UI.UIController.ShowMessageBox(x19, x20, 2, x21, 1, "Disable God Mode" /* string literal */, 0x202); // tail call
        return;
        L_219D2D0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219D2D4 Offset: 0x219D2D4
    internal void <Awake>b__13_5(MessageBoxScreen screen, MessageBoxResult result)
    {
        if ((*(0x3B0C25C) & 1) != 0) {
            x0 = this;
            x1 = screen;
            x19 = result;
            x2 = result;
            goto L_219D310;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<GodModeScreen>()));
        *(0x3B0C25C) = 1;
        L_219D310:
        local_8 = 0;
        if (result != 1) goto L_219D43C;
        if (*(0x3B067FC) != 0) {
            x19 = 0x3b06000;
            goto L_219D33C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        x19 = 0x3b06000;
        L_219D33C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219D44C;
        if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
            x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            goto L_219D44C;
        }
        t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
        if ((t1 & 1) == 0) goto L_219D43C;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_219D38C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_219D38C:
        if (*(0x3B067FB) != 0) goto L_219D3AC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_219D3AC:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_219D3C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_219D3C0:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219D44C;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            goto L_219D44C;
        }
        t2 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
        if (t2 == 0) {
            x0 = t2;
            goto L_219D44C;
        }
        MEM8(t2 + 0x29) = 0;
        if (MEM8(x19 + 0x7FC) != 0) {
            x0 = t2;
            goto L_219D400;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        MEM8(x19 + 0x7FC) = 1;
        L_219D400:
        if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_219D44C;
        if (0 == 0) {
            x0 = 0;
            goto L_219D44C;
        }
        t3 = INDIRECT_CALL(MEM64(*(0x0) + 0x178))(0, MEM64(*(0x0) + 0x180), x2, x3, x4, x5, x6, x7);
        if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x58) == 0) {
            x0 = t3;
            goto L_219D44C;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x58), t3);
        L_219D43C:
        return;
        L_219D44C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219D450 Offset: 0x219D450
    internal void <Awake>b__13_3()
    {
        if ((*(0x3B0C25D) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_0));
            goto L_219D4C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EditUnitScreen>));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScreen<EditUnitScreen>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_0.<Awake>b__6()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_0));
        *(0x3B0C25D) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_0));
        L_219D4C0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_219D61C;
        System.Object.ctor(x0);
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_219D4F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x19 = x0;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_219D4F0:
        if (*(0x3B067FB) != 0) goto L_219D510;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_219D510:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219D524;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219D524:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_219D61C;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
        MEM64(x19 + 0x10) = t1;
        IL2CPP_WRITE_BARRIER((x19 + 0x10), t1);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64((x19 + 0x10));
            goto L_219D568;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64((x19 + 0x10));
        L_219D568:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_219D60C;
        if (*(0x3B067FC) != 0) {
            x0 = t2;
            goto L_219D59C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_219D59C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219D61C;
        il2cpp_helper_0xB0EBB0(typeof(System.Action<EditUnitScreen>));
        if (x0 == 0) goto L_219D61C;
        System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_0.<Awake>b__6()));
        Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
        return;
        L_219D60C:
        return;
        L_219D61C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219D620 Offset: 0x219D620
    internal void <Awake>b__13_4()
    {
        if ((*(0x3B0C25E) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_1));
            goto L_219D690;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EditUnitScreen>));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScreen<EditUnitScreen>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_1.<Awake>b__7()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_1));
        *(0x3B0C25E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_1));
        L_219D690:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_219D7EC;
        System.Object.ctor(x0);
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_219D6C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x19 = x0;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_219D6C0:
        if (*(0x3B067FB) != 0) goto L_219D6E0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_219D6E0:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219D6F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219D6F4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_219D7EC;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        MEM64(x19 + 0x10) = t1;
        IL2CPP_WRITE_BARRIER((x19 + 0x10), t1);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64((x19 + 0x10));
            goto L_219D738;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64((x19 + 0x10));
        L_219D738:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_219D7DC;
        if (*(0x3B067FC) != 0) {
            x0 = t2;
            goto L_219D76C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_219D76C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219D7EC;
        il2cpp_helper_0xB0EBB0(typeof(System.Action<EditUnitScreen>));
        if (x0 == 0) goto L_219D7EC;
        System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c__DisplayClass13_1.<Awake>b__7()));
        Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
        return;
        L_219D7DC:
        return;
        L_219D7EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219D7F0 Offset: 0x219D7F0
    internal bool <TakeControlOfAllSectorsButtonClick>b__35_0(Sector sector)
    {
        return 1;
    }

    // RVA: 0x219D7F8 Offset: 0x219D7F8
    internal bool <TakeControlOfAllUnclaimedSectorsButtonClick>b__36_0(Sector sector)
    {
        if ((*(0x3B0C25F) & 1) != 0) {
            x0 = this;
            x1 = sector;
            x19 = sector;
            goto L_219D824;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C25F) = 1;
        L_219D824:
        if (sector == 0) goto L_219D85C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(sector + 0x110);
            goto L_219D844;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(sector + 0x110);
        L_219D844:
        return UnityEngine.Object.op_Equality(x19, 0); // tail call
        L_219D85C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
