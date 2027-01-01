// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 170
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MainMenuScreen : ScreenBase
    {
        // ---- Fields ----
        public Button QuitButton; // 0xA8
        public Button TutorialsButton; // 0xB0
        public Button StoreButton; // 0xB8
        public Button NewsButton; // 0xC0
        public Button ContinueGameButton; // 0xC8
        private EngineSaveGameHeader firstSaveGameHeader; // 0xD0
        public Button LoadGameButton; // 0xD8
        public SkirmishSetupScreen SkirmishSetupUI; // 0xE0
        public Text VersionText; // 0xE8
        private const float canLoadGameRefreshInterval = 1;
        private float lastCanLoadGameCheckTime; // 0xF0

        // ---- Methods ----

        // RVA: 0x1F89F94 Offset: 0x1F89F94
        protected override void awake()
        {
            if ((*(0x3B0AFF1) & 1) != 0) {
                x19 = this;
                goto L_1F89FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MainMenuScreen.TutorialsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MainMenuScreen.<>c.<awake>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0AFF1) = 1;
            L_1F89FE8:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.StoreButton == 0) {
                x0 = this.StoreButton;
                goto L_1F8A13C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.StoreButton);
            t2 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if (t1 == 0) {
                x0 = t2;
                goto L_1F8A13C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (this.TutorialsButton == 0) goto L_1F8A13C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8A13C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MainMenuScreen.TutorialsButtonClick()));
            if (MEM64(this.TutorialsButton + 0xF8) == 0) goto L_1F8A13C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TutorialsButton + 0xF8), x0);
            if (this.QuitButton == 0) {
                x0 = this.QuitButton;
                goto L_1F8A13C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.QuitButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8A13C;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            if (this.QuitButton == 0) goto L_1F8A13C;
            if (MEM32(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c);
                x19 = MEM64(this.QuitButton + 0xF8);
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                x23 = &slot(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c));
                goto L_1F8A0BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c);
            x19 = MEM64(this.QuitButton + 0xF8);
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            x23 = &slot(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c));
            L_1F8A0BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F8A11C;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1F8A0D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_1F8A0D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F8A13C;
            UnityEngine.Events.UnityAction.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.MainMenuScreen.<>c.<awake>b__11_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1F8A11C:
            if (x19 == 0) goto L_1F8A13C;
            UnityEngine.Events.UnityEvent.AddListener(x19, x20); // tail call
            return;
            L_1F8A13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A140 Offset: 0x1F8A140
        protected override void ApplyFadingState()
        {
            if ((*(0x3B0AFF2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8A180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFF2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8A180:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8A194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8A194:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8A250;
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_TimeSinceLastEnabled(this);
            if (t1 <= *(0x2ADDBE0)) goto L_1F8A250;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8A1CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8A1CC:
            if (*(0x3B067FB) != 0) goto L_1F8A1EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8A1EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8A200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8A200:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8A25C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1F8A228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1F8A228:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8A250;
            Pixelfactor.IP.UI.Screens.ScreenBase.ApplyFadingState(this); // tail call
            return;
            L_1F8A250:
            return;
            L_1F8A25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A260 Offset: 0x1F8A260
        private void TutorialsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F8A284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8A284:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8A2A8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowTutorialsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8A2A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A300 Offset: 0x1F8A300
        public void PromptForContinueGame()
        {
            if ((*(0x3B0AFF3) & 1) != 0) {
                x19 = this;
                goto L_1F8A344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MainMenuScreen.MessageBoxScreen_Dismissed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Continue last saved game?" /* string literal */);
            *(0x3B0AFF3) = 1;
            L_1F8A344:
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1F8A36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1F8A36C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F8A3E0;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.MainMenuScreen.MessageBoxScreen_Dismissed()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8A3E0;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Continue last saved game?" /* string literal */, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_1F8A3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A3E4 Offset: 0x1F8A3E4
        public void Credits()
        {
            if ((*(0x3B0AFF4) & 1) != 0) {
                x0 = this;
                goto L_1F8A408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<CreditsUI>()));
            *(0x3B0AFF4) = 1;
            L_1F8A408:
            if (*(0x3B067FC) != 0) goto L_1F8A428;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8A428:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8A45C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F8A45C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8A45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A460 Offset: 0x1F8A460
        public void LoadOptions()
        {
            if ((*(0x3B0AFF5) & 1) != 0) {
                x0 = this;
                goto L_1F8A484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<OptionsScreen>()));
            *(0x3B0AFF5) = 1;
            L_1F8A484:
            if (*(0x3B067FC) != 0) goto L_1F8A4A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8A4A4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8A4D8;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F8A4D8;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8A4D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A4DC Offset: 0x1F8A4DC
        public void NewGame()
        {
            if ((*(0x3B0AFF6) & 1) != 0) {
                x0 = this;
                goto L_1F8A500;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<GameModeScreen>()));
            *(0x3B0AFF6) = 1;
            L_1F8A500:
            if (*(0x3B067FC) != 0) goto L_1F8A520;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8A520:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8A554;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F8A554;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8A554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A558 Offset: 0x1F8A558
        public void LoadGame()
        {
            if ((*(0x3B0AFF7) & 1) != 0) {
                x0 = this;
                goto L_1F8A57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<LoadGameScreen>()));
            *(0x3B0AFF7) = 1;
            L_1F8A57C:
            if (*(0x3B067FC) != 0) goto L_1F8A59C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8A59C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8A5D0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F8A5D0;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8A5D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A5D4 Offset: 0x1F8A5D4
        public void StoryScene()
        {
            if ((*(0x3B0AFF8) & 1) != 0) {
                x0 = this;
                goto L_1F8A5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<StoreScreen>()));
            *(0x3B0AFF8) = 1;
            L_1F8A5F8:
            if (*(0x3B067FC) != 0) goto L_1F8A618;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8A618:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8A64C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F8A64C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8A64C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A650 Offset: 0x1F8A650
        public void InstantAction()
        {
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PlayRandomSkirmish(); // tail call
            return;
        }

        // RVA: 0x1F8A658 Offset: 0x1F8A658
        public void ContinueGame()
        {
            if ((*(0x3B0AFF9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_1F8A698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0AFF9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_1F8A698:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = 0x3b07000;
                goto L_1F8A6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = 0x3b07000;
            L_1F8A6AC:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.CanFindHeaders((this + 0xd0));
            if ((t1 & 1) == 0) goto L_1F8A738;
            if (MEM64((this + 0xd0)) == 0) {
                x0 = MEM64((this + 0xd0));
                goto L_1F8A744;
            }
            t2 = Pixelfactor.IP.Engine.EngineSaveGameHeader.get_CanBeLoaded(MEM64((this + 0xd0)));
            if ((t2 & 1) == 0) goto L_1F8A738;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = (this + 0xd0);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8A6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = (this + 0xd0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8A6EC:
            if (MEM8(x21 + 0xB16) != 0) goto L_1F8A708;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1F8A708:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8A71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8A71C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8A748;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                goto L_1F8A74C;
            }
            Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), MEM64(x19));
            L_1F8A738:
            return;
            L_1F8A744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8A748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8A74C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F8A76C;
            L_1F8A76C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F8A8D4;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t3;
                goto L_1F8A8AC;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t3);
                goto L_1F8A7C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t3);
            L_1F8A7C0:
            UnityEngine.Debug.LogException(x19);
            if (*(0x3B067FC) != 0) goto L_1F8A7EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8A7EC:
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.GameController));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8A81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8A81C:
            if (MEM8(x21 + 0xB16) != 0) goto L_1F8A838;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1F8A838:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8A84C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8A84C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8A8A8;
            il2cpp_helper_0xB0E95C("An error occured while attempting to load the saved game. Please contact " /* string literal */);
            il2cpp_helper_0xB0E95C(" for further assistance" /* string literal */);
            t4 = System.String.Concat(x0, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x30), x0);
            if (x19 == 0) {
                x0 = t4;
                goto L_1F8A8A8;
            }
            Pixelfactor.IP.UI.UIController.ShowError(x19, t4); // tail call
            return;
            L_1F8A8A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8A8AC:
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x19);
            t6 = __cxa_throw(t5);
            __cxa_end_catch(t6);
            x19 = t6;
            L_1F8A8D4:
            t7 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t7);
        }

        // RVA: 0x1F8A9FC Offset: 0x1F8A9FC
        protected override void start()
        {
            if ((*(0x3B0AFFA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8AA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MainMenuScreen.ScenarioLoader_LoadingScenario()));
            *(0x3B0AFFA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8AA48:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8AA64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8AA64:
            if (*(0x3B07B16) != 0) goto L_1F8AA84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F8AA84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8AA98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8AA98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8AAEC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            if (x0 == 0) goto L_1F8AAEC;
            Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.MainMenuScreen.ScenarioLoader_LoadingScenario()));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) goto L_1F8AAEC;
            Pixelfactor.IP.UI.ScenarioLoaderUI.add_LoadingScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), x0); // tail call
            return;
            L_1F8AAEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8AC98 Offset: 0x1F8AC98
        private static void ApplyLaunchOrigin()
        {
            if ((*(0x3B0AFFB) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8ACD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<SkirmishSetupScreen>()));
            *(0x3B0AFFB) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8ACD4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F8ACE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F8ACE4:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1F8AD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1F8AD04:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F8AD18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F8AD18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8AEC4;
            if ((MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) - 1) > 5) goto L_1F8AE68;
            goto (0x1f8ad4c + MEM8(0x2b42d59[(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) - 1)])); // indirect jump / switch
            L_1F8AE68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F8AE78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F8AE78:
            if (MEM8(x20 + 0xB16) != 0) goto L_1F8AE94;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1F8AE94:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F8AEA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F8AEA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8AEC4;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) = 0;
            return;
            L_1F8AEC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8AFC8 Offset: 0x1F8AFC8
        private void RefreshVersionText()
        {
            if ((*(0x3B0AFFC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Versioning));
                goto L_1F8B008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Versioning));
            IL2CPP_RUNTIME_CLASS_INIT("Version: {0}" /* string literal */);
            *(0x3B0AFFC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Versioning));
            L_1F8B008:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot("Version: {0}" /* string literal */);
                goto L_1F8B024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot("Version: {0}" /* string literal */);
            L_1F8B024:
            t1 = System.String.Format(MEM64(x21), MEM64(MEM64(x0 + 0xB8)));
            if (this.VersionText == 0) {
                x0 = t1;
                goto L_1F8B060;
            }
            goto MEM64(MEM64(this.VersionText) + 0x5E8); // indirect jump / switch
            L_1F8B060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8B064 Offset: 0x1F8B064
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1F8B088 Offset: 0x1F8B088
        protected override void refresh()
        {
            if ((*(0x3B0AFFD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8B0BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AFFD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8B0BC:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8B0D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8B0D8:
            if (*(0x3B07B16) != 0) goto L_1F8B0F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F8B0F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8B10C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8B10C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8B180;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x264) == 0) goto L_1F8B12C;
            Pixelfactor.IP.UI.MainMenuScreen.RefreshCanLoadGame(this);
            goto L_1F8B16C;
            L_1F8B12C:
            if (this.ContinueGameButton == 0) {
                x0 = this.ContinueGameButton;
                goto L_1F8B180;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ContinueGameButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8B180;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.LoadGameButton == 0) {
                x0 = this.LoadGameButton;
                goto L_1F8B180;
            }
            t2 = UnityEngine.Component.get_gameObject(this.LoadGameButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F8B180;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            L_1F8B16C:
            Pixelfactor.IP.UI.MainMenuScreen.ApplyLaunchOrigin();
            Pixelfactor.IP.UI.MainMenuScreen.RefreshVersionText(this); // tail call
            return;
            L_1F8B180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8B2FC Offset: 0x1F8B2FC
        protected override void update()
        {
            if ((*(0x3B0AFFE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8B330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AFFE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8B330:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8B340;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8B340:
            if (*(0x3B07B16) != 0) goto L_1F8B360;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F8B360:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8B374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8B374:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8B3C4;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x264) == 0) goto L_1F8B3B8;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t1 <= (this.lastCanLoadGameCheckTime + ?)) goto L_1F8B3B8;
            Pixelfactor.IP.UI.MainMenuScreen.RefreshCanLoadGame(this);
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastCanLoadGameCheckTime = t2;
            L_1F8B3B8:
            return;
            L_1F8B3C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8B184 Offset: 0x1F8B184
        private void RefreshCanLoadGame()
        {
            if ((*(0x3B0AFFF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_1F8B1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0AFFF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_1F8B1B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F8B1C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F8B1C8:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.CanFindHeaders((this + 0xd0));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = this.ContinueGameButton;
                goto L_1F8B1FC;
            }
            if (MEM64((this + 0xd0)) == 0) {
                x0 = MEM64((this + 0xd0));
                goto L_1F8B220;
            }
            t2 = Pixelfactor.IP.Engine.EngineSaveGameHeader.get_CanBeLoaded(MEM64((this + 0xd0)));
            if (this.ContinueGameButton != 0) {
                x1 = (t2 & 1);
                x20 = this.ContinueGameButton;
                goto L_1F8B204;
            }
            x0 = t2;
            x1 = (t2 & 1);
            goto L_1F8B21C;
            L_1F8B1FC:
            if (x20 == 0) {
                x1 = 0;
                goto L_1F8B21C;
            }
            x1 = 0;
            L_1F8B204:
            UnityEngine.UI.Selectable.set_interactable(x20, x1);
            return;
            L_1F8B21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8B220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F8B234;
            L_1F8B234:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F8B2F0;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t3;
                goto L_1F8B2C8;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(t3);
                goto L_1F8B288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(t3);
            L_1F8B288:
            UnityEngine.Debug.LogException(x20);
            if (this.ContinueGameButton == 0) {
                x0 = this.ContinueGameButton;
                goto L_1F8B2C4;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ContinueGameButton, 0);
            if (this.LoadGameButton == 0) {
                x0 = this.LoadGameButton;
                goto L_1F8B2C4;
            }
            UnityEngine.UI.Selectable.set_interactable(this.LoadGameButton, 1); // tail call
            return;
            L_1F8B2C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8B2C8:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x20);
            t5 = __cxa_throw(t4);
            __cxa_end_catch(t5);
            x20 = t5;
            L_1F8B2F0:
            t6 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x1F8B3C8 Offset: 0x1F8B3C8
        protected override void onDestroy()
        {
            if ((*(0x3B0B000) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8B424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MainMenuScreen.ScenarioLoader_LoadingScenario()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B000) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8B424:
            Pixelfactor.IP.UI.Screens.ScreenBase.onDestroy(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F8B440;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F8B440:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F8B460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F8B460:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F8B47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F8B47C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F8B498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F8B498:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F8B5B8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F8B4BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F8B4BC:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F8B4D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F8B4D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8B4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8B4EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8B5C8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                goto L_1F8B50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
            L_1F8B50C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8B5B8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F8B530;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F8B530:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F8B54C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F8B54C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8B560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8B560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8B5C8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            if (x0 == 0) goto L_1F8B5C8;
            Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.MainMenuScreen.ScenarioLoader_LoadingScenario()));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) goto L_1F8B5C8;
            Pixelfactor.IP.UI.ScenarioLoaderUI.remove_LoadingScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), x0); // tail call
            return;
            L_1F8B5B8:
            return;
            L_1F8B5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8B668 Offset: 0x1F8B668
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0B001) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1F8B6A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Quitting game" /* string literal */);
            *(0x3B0B001) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1F8B6A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Quitting game" /* string literal */);
                goto L_1F8B6C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Quitting game" /* string literal */);
            L_1F8B6C0:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            UnityEngine.Application.Quit();
            return 1;
        }

        // RVA: 0x1F8B6E8 Offset: 0x1F8B6E8
        private void MessageBoxScreen_Dismissed(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_1F8B6F4;
            Pixelfactor.IP.UI.MainMenuScreen.ContinueGame(this); // tail call
            return;
            L_1F8B6F4:
            return;
        }

        // RVA: 0x1F8B6F8 Offset: 0x1F8B6F8
        private void ScenarioLoader_LoadingScenario(ScenarioLoaderUI sender, ScenarioLoadData loadData)
        {
            if ((*(0x3B0B002) & 1) != 0) {
                x1 = sender;
                x2 = loadData;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8B738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B002) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8B738:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8B748;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8B748:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F8B768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F8B768:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F8B784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F8B784:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F8B7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F8B7A0:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1F8B8A0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8B7C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8B7C4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F8B7E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F8B7E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8B7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8B7F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8B8B0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_1F8B814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            L_1F8B814:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F8B8A0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8B838;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8B838:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F8B854;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F8B854:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8B868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8B868:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8B8B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_1F8B8B0;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8B8B0;
            }
            UnityEngine.GameObject.SetActive(t3, 0); // tail call
            return;
            L_1F8B8A0:
            return;
            L_1F8B8B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8B8B4 Offset: 0x1F8B8B4
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
