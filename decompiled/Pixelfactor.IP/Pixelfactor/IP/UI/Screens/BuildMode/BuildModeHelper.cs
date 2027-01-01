// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildMode
// TypeDefIndex: 856
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildMode
{
    public static class BuildModeHelper
    {
        // ---- Methods ----

        // RVA: 0x1EA58B8 Offset: 0x1EA58B8
        public static void AttemptToBuildStation(BuildModeItemWrapper buildModeItemWrapper)
        {
            if ((*(0x3B0A6F1) & 1) != 0) {
                x0 = buildModeItemWrapper;
                x19 = buildModeItemWrapper;
                goto L_1EA58F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6F1) = 1;
            L_1EA58F4:
            local_8 = 0;
            if (buildModeItemWrapper == 0) goto L_1EA5A64;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(buildModeItemWrapper + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA5918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(buildModeItemWrapper + 0x18);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA5918:
            if (*(0x3B067FB) != 0) goto L_1EA5938;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA5938:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA594C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA594C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA5A64;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator) + 0xE0) != 0) {
                x21 = t1;
                goto L_1EA5980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            x21 = t1;
            L_1EA5980:
            t2 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuildInSector(x20, x21, (sp + 8));
            if ((t2 & 1) == 0) goto L_1EA59B8;
            t3 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.CanAffordToBuild(buildModeItemWrapper);
            if ((t3 & 1) == 0) goto L_1EA5A14;
            t4 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.ShowStoreScreenIfRequiresIAP(x20);
            if ((t4 & 1) != 0) goto L_1EA5A54;
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.NavigateToBuildPlacementScreen(buildModeItemWrapper);
            goto L_1EA5A54;
            L_1EA59B8:
            if (*(0x3B067FC) != 0) goto L_1EA59D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA59D8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EA5A64;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), 0, 1, 0, 1, 0, 0x202);
            goto L_1EA5A54;
            L_1EA5A14:
            if (*(0x3B067FC) != 0) goto L_1EA5A34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA5A34:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EA5A64;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)));
            L_1EA5A54:
            return;
            L_1EA5A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA5D14 Offset: 0x1EA5D14
        public static bool ShowStoreScreenIfRequiresIAP(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = unitClass;
                goto L_1EA5D9C;
            }
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.ItemRequiresIAP(unitClass);
            if ((t1 & 1) == 0) goto L_1EA5D3C;
            t2 = Pixelfactor.IP.billing.Products.HasProduct(MEM64(unitClass + 0x58));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x19 = MEM64(unitClass + 0x58);
                goto L_1EA5D44;
            }
            L_1EA5D3C:
            x0 = 0;
            goto L_1EA5D90;
            L_1EA5D44:
            if (*(0x3B067FC) != 0) goto L_1EA5D64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA5D64:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EA5D9C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowStoreScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x19);
            x0 = 1;
            L_1EA5D90:
            return x0;
            L_1EA5D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA5F3C Offset: 0x1EA5F3C
        public static bool ItemRequiresIAP(UnitClass unitClass)
        {
            if ((*(0x3B0A6F2) & 1) != 0) {
                x19 = unitClass;
                goto L_1EA5F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6F2) = 1;
            L_1EA5F68:
            t1 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t1 & 1) == 0) goto L_1EA5FAC;
            if (unitClass == 0) {
                x0 = t1;
                goto L_1EA5FBC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(unitClass + 0x58);
                goto L_1EA5F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(unitClass + 0x58);
            L_1EA5F94:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1EA5FAC:
            return 0;
            L_1EA5FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA5DA0 Offset: 0x1EA5DA0
        private static void NavigateToBuildPlacementScreen(BuildModeItemWrapper buildModeItemWrapper)
        {
            if ((*(0x3B0A6F3) & 1) != 0) {
                x19 = buildModeItemWrapper;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA5DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<BuildModePlacementScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c.<NavigateToBuildPlacementScreen>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c));
            *(0x3B0A6F3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA5DFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA5E0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA5E0C:
            if (*(0x3B067FB) != 0) goto L_1EA5E2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA5E2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA5E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA5E40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA5F38;
            }
            Pixelfactor.IP.Engine.EngineASX.TrySetHudCameraEnabled(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (*(0x3B067FC) != 0) goto L_1EA5E78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA5E78:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EA5F38;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c);
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c));
                goto L_1EA5EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c);
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c));
            L_1EA5EB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EA5F18;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<BuildModePlacementScreen>));
                goto L_1EA5ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action<BuildModePlacementScreen>));
            L_1EA5ED4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA5F38;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.<>c.<NavigateToBuildPlacementScreen>b__3_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1EA5F18:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBuildModePlacementScreen(x20, buildModeItemWrapper, x21); // tail call
            return;
            L_1EA5F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA5FC0 Offset: 0x1EA5FC0
        private static void Screen_OnBuilt(bool preferExit)
        {
            if ((*(0x3B0A6F4) & 1) != 0) {
                x19 = preferExit;
                goto L_1EA5FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6F4) = 1;
            L_1EA5FEC:
            if ((preferExit & 1) == 0) goto L_1EA605C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA6008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA6008:
            if (*(0x3B067FB) != 0) goto L_1EA6028;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA6028:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EA603C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EA603C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA6068;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(MEM64(MEM64(x0 + 0xB8) + 0x10), 0); // tail call
            return;
            L_1EA605C:
            return;
            L_1EA6068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA5C08 Offset: 0x1EA5C08
        public static bool CanAffordToBuild(BuildModeItemWrapper buildModeItemWrapper)
        {
            if ((*(0x3B0A6F5) & 1) != 0) {
                x19 = buildModeItemWrapper;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA5C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6F5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA5C40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA5C50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA5C50:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EA5C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EA5C70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA5C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA5C84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA5D10;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA5D10;
            }
            if (MEM8(x21 + 0x7FB) != 0) {
                x22 = MEM32(t1 + 0x160);
                goto L_1EA5CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x22 = MEM32(t1 + 0x160);
            L_1EA5CBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA5CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA5CD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA5D10;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (buildModeItemWrapper == 0) {
                x0 = t2;
                goto L_1EA5D10;
            }
            t3 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(0, t2, MEM64(buildModeItemWrapper + 0x18), MEM64(buildModeItemWrapper + 0x10));
            return (x22 >= t3 ? 1 : 0);
            L_1EA5D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA435C Offset: 0x1EA435C
        public static bool CanAffordToBuildMultiple(BuildModeItemWrapper buildModeItemWrapper)
        {
            if ((*(0x3B0A6F6) & 1) != 0) {
                x19 = buildModeItemWrapper;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA4394;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6F6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA4394:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA43A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA43A4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EA43C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EA43C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA43D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA43D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA4464;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA4464;
            }
            if (MEM8(x21 + 0x7FB) != 0) {
                x22 = MEM32(t1 + 0x160);
                goto L_1EA4410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x22 = MEM32(t1 + 0x160);
            L_1EA4410:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA4424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA4424:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA4464;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (buildModeItemWrapper == 0) {
                x0 = t2;
                goto L_1EA4464;
            }
            t3 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(0, t2, MEM64(buildModeItemWrapper + 0x18), MEM64(buildModeItemWrapper + 0x10));
            return (x22 >= t3 ? 1 : 0);
            L_1EA4464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA433C Offset: 0x1EA433C
        public static bool CanBuildMultiple(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = unitClass;
                goto L_1EA4358;
            }
            return (MEM32(unitClass + 0x38) != 0x400 ? 1 : 0);
            L_1EA4358:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6080 Offset: 0x1EA6080
        private static bool Screen_RequestBuild(BuildModeItemWrapper buildModeItemWrapper)
        {
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.CanAffordToBuild(buildModeItemWrapper);
            if ((t1 & 1) == 0) goto L_1EA6094;
            x0 = 1;
            goto L_1EA60D8;
            L_1EA6094:
            if (*(0x3B067FC) != 0) goto L_1EA60B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA60B4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EA60E0;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)));
            x0 = 0;
            L_1EA60D8:
            return x0;
            L_1EA60E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
