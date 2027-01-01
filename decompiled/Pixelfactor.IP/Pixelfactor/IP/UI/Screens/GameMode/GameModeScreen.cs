// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.GameMode
// TypeDefIndex: 729
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.GameMode
{
    public class GameModeScreen : ScreenBase
    {
        // ---- Methods ----

        // RVA: 0x1E7C720 Offset: 0x1E7C720
        public void NavigateToUniverse()
        {
            if ((*(0x3B0A4FE) & 1) != 0) {
                x0 = this;
                goto L_1E7C744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<UniverseSelectScreen>()));
            *(0x3B0A4FE) = 1;
            L_1E7C744:
            if (*(0x3B067FC) != 0) goto L_1E7C764;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C764:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C798;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E7C798;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E7C798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C79C Offset: 0x1E7C79C
        public void NavigateToUniverseSandbox()
        {
            if ((*(0x3B0A4FF) & 1) != 0) {
                x0 = this;
                goto L_1E7C7C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<UniverseSandboxSettingsScreen>()));
            *(0x3B0A4FF) = 1;
            L_1E7C7C0:
            if (*(0x3B067FC) != 0) goto L_1E7C7E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C7E0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C814;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E7C814;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E7C814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C818 Offset: 0x1E7C818
        public void NavigateToScenarios()
        {
            if ((*(0x3B0A500) & 1) != 0) {
                x0 = this;
                goto L_1E7C83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Scenarios" /* string literal */);
            *(0x3B0A500) = 1;
            L_1E7C83C:
            if (*(0x3B067FC) != 0) goto L_1E7C85C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C85C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C89C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScenariosScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 4, 0, 1, "Scenarios" /* string literal */); // tail call
            return;
            L_1E7C89C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C8A0 Offset: 0x1E7C8A0
        public void NavigateToSkirmish()
        {
            if ((*(0x3B0A501) & 1) != 0) {
                x0 = this;
                goto L_1E7C8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<SkirmishSetupScreen>()));
            *(0x3B0A501) = 1;
            L_1E7C8C4:
            if (*(0x3B067FC) != 0) goto L_1E7C8E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C8E4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C918;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E7C918;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E7C918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C91C Offset: 0x1E7C91C
        public void NavigateToTutorials()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E7C940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C940:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C968;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowTutorialsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E7C968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C96C Offset: 0x1E7C96C
        public void NavigateToBattles()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E7C990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C990:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C9B8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBattlesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E7C9B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C9BC Offset: 0x1E7C9BC
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
