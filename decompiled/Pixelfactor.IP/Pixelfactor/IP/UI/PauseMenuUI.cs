// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 194
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PauseMenuUI : EngineScreen
    {
        // ---- Fields ----
        public Button StoreButton; // 0xB8
        public Button LoadGameButton; // 0xC0
        public Button OptionsButton; // 0xC8
        public Button QuitButton; // 0xD0
        public Button ResumeButton; // 0xD8
        public Button SaveGameButton; // 0xE0
        private Nullable<bool> wasPaused; // 0xE8

        // ---- Methods ----

        // RVA: 0x1F96D08 Offset: 0x1F96D08
        protected override void awake()
        {
            if ((*(0x3B0B077) & 1) != 0) {
                x19 = this;
                goto L_1F96D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PauseMenuUI.LoadGameButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PauseMenuUI.OptionsButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PauseMenuUI.QuitButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PauseMenuUI.ResumeButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PauseMenuUI.SaveGameButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B077) = 1;
            L_1F96D74:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.SaveGameButton == 0) goto L_1F96EFC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PauseMenuUI.SaveGameButton_Activated()));
            if (MEM64(this.SaveGameButton + 0xF8) == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SaveGameButton + 0xF8), x0);
            if (this.LoadGameButton == 0) goto L_1F96EFC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PauseMenuUI.LoadGameButton_Activated()));
            if (MEM64(this.LoadGameButton + 0xF8) == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.LoadGameButton + 0xF8), x0);
            if (this.OptionsButton == 0) goto L_1F96EFC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PauseMenuUI.OptionsButton_Activated()));
            if (MEM64(this.OptionsButton + 0xF8) == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OptionsButton + 0xF8), x0);
            if (this.QuitButton == 0) goto L_1F96EFC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PauseMenuUI.QuitButton_Activated()));
            if (MEM64(this.QuitButton + 0xF8) == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.QuitButton + 0xF8), x0);
            if (this.ResumeButton == 0) goto L_1F96EFC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PauseMenuUI.ResumeButton_Activated()));
            if (MEM64(this.ResumeButton + 0xF8) == 0) goto L_1F96EFC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ResumeButton + 0xF8), x0); // tail call
            return;
            L_1F96EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96F00 Offset: 0x1F96F00
        protected override void refresh()
        {
            if ((*(0x3B0B078) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F96F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B078) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F96F34:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F96F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F96F54:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F96FE4;
            if (this.StoreButton == 0) {
                x0 = this.StoreButton;
                goto L_1F96FF0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.StoreButton);
            t2 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if (t1 == 0) {
                x0 = t2;
                goto L_1F96FF0;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            Pixelfactor.IP.UI.PauseMenuUI.RefreshSaveButtonInteractable(this);
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F96FF0;
            }
            if (MEM64(t3 + 0x678) == 0) {
                x0 = MEM64(t3 + 0x678);
                goto L_1F96FF0;
            }
            t4 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(t3 + 0x678));
            if (t4 == 0) {
                x0 = t4;
                goto L_1F96FF0;
            }
            if (this.LoadGameButton == 0) {
                x0 = t4;
                goto L_1F96FF0;
            }
            UnityEngine.UI.Selectable.set_interactable(this.LoadGameButton, (MEM8(t4 + 0x24) == 0 ? 1 : 0)); // tail call
            return;
            L_1F96FE4:
            return;
            L_1F96FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96FF4 Offset: 0x1F96FF4
        private void RefreshSaveButtonInteractable()
        {
            t1 = Pixelfactor.IP.UI.PauseMenuUI.AllowSave(this);
            if (this.SaveGameButton == 0) {
                x0 = t1;
                goto L_1F97018;
            }
            UnityEngine.UI.Selectable.set_interactable(this.SaveGameButton, (t1 & 1)); // tail call
            return;
            L_1F97018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97120 Offset: 0x1F97120
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0B079) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(System.Nullable<bool>.get_Value()));
                goto L_1F97154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            *(0x3B0B079) = 1;
            x21 = &slot(methodof(System.Nullable<bool>.get_Value()));
            L_1F97154:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t2 = System.Nullable<bool>.get_Value((this + 0xe8));
            if (t1 == 0) {
                x0 = t2;
                goto L_1F97198;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t1, (t2 & 1));
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
            L_1F97198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9719C Offset: 0x1F9719C
        private void ResumeButton_Activated()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1F971A4 Offset: 0x1F971A4
        private void MessageBox_Dismissed(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_1F97200;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F97208;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F97208;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F97208;
            }
            if (MEM8(t2 + 0x24) == 0) goto L_1F971F4;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F97208;
            }
            Pixelfactor.IP.Engine.EngineASX.AutoSaveIfPossible(t3);
            L_1F971F4:
            Pixelfactor.IP.UI.UI.QuitToMainMenu(); // tail call
            return;
            L_1F97200:
            return;
            L_1F97208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9701C Offset: 0x1F9701C
        private bool AllowSave()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9711C;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F9711C;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F9711C;
            }
            if (MEM8(t2 + 0x24) == 0) {
                x19 = this;
                goto L_1F97058;
            }
            L_1F9704C:
            x0 = 0;
            L_1F97050:
            return x0;
            L_1F97058:
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F9711C;
            }
            if (MEM64(t3 + 0x678) == 0) {
                x0 = MEM64(t3 + 0x678);
                goto L_1F9711C;
            }
            t4 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t3 + 0x678));
            if (t4 == 0) {
                x0 = t4;
                goto L_1F9711C;
            }
            if (MEM8(t4 + 0x27) == 0) goto L_1F9704C;
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F9711C;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F9711C;
            }
            if (MEM8(t6 + 0x228) == 0) goto L_1F970E0;
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F9711C;
            }
            if (MEM64(t7 + 0x4B0) == 0) {
                x0 = t7;
                goto L_1F9711C;
            }
            if (MEM64(MEM64(t7 + 0x4B0) + 0x48) == 0) {
                x0 = t7;
                goto L_1F9711C;
            }
            if (MEM64(MEM64(MEM64(t7 + 0x4B0) + 0x48) + 0x68) == 0) {
                x0 = MEM64(MEM64(MEM64(t7 + 0x4B0) + 0x48) + 0x68);
                goto L_1F9711C;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(MEM64(MEM64(t7 + 0x4B0) + 0x48) + 0x68));
            if (t8 != 2) goto L_1F970E8;
            L_1F970E0:
            x0 = 1;
            goto L_1F97050;
            L_1F970E8:
            t9 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F9711C;
            }
            if (MEM64(t9 + 0x4B0) == 0) {
                x0 = t9;
                goto L_1F9711C;
            }
            if (MEM64(MEM64(t9 + 0x4B0) + 0x48) == 0) {
                x0 = t9;
                goto L_1F9711C;
            }
            if (MEM64(MEM64(MEM64(t9 + 0x4B0) + 0x48) + 0x68) == 0) {
                x0 = MEM64(MEM64(MEM64(t9 + 0x4B0) + 0x48) + 0x68);
                goto L_1F9711C;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsDocked(MEM64(MEM64(MEM64(t9 + 0x4B0) + 0x48) + 0x68)); // tail call
            L_1F9711C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9720C Offset: 0x1F9720C
        private void QuitButton_Activated()
        {
            if ((*(0x3B0B07A) & 1) != 0) {
                x19 = this;
                x21 = &slot("Are you sure you want to quit?" /* string literal */);
                goto L_1F97268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PauseMenuUI.MessageBox_Dismissed()));
            IL2CPP_RUNTIME_CLASS_INIT(" All progress will be saved." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to quit?" /* string literal */);
            *(0x3B0B07A) = 1;
            x21 = &slot("Are you sure you want to quit?" /* string literal */);
            L_1F97268:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9734C;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F9734C;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F9734C;
            }
            if (MEM8(t2 + 0x24) == 0) {
                x20 = MEM64(x21);
                goto L_1F972B4;
            }
            t3 = System.String.Concat(MEM64(x21), " All progress will be saved." /* string literal */);
            x20 = t3;
            L_1F972B4:
            if (*(0x3B067FC) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1F972DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1F972DC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9734C;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.PauseMenuUI.MessageBox_Dismissed()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F9734C;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x20, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_1F9734C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97350 Offset: 0x1F97350
        private void OptionsButton_Activated()
        {
            if ((*(0x3B0B07B) & 1) != 0) {
                x0 = this;
                goto L_1F97374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<OptionsScreen>()));
            *(0x3B0B07B) = 1;
            L_1F97374:
            if (*(0x3B067FC) != 0) goto L_1F97394;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F97394:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F973C8;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F973C8;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F973C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F973CC Offset: 0x1F973CC
        private void LoadGameButton_Activated()
        {
            if ((*(0x3B0B07C) & 1) != 0) {
                x19 = this;
                goto L_1F97404;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<LoadGameScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT("Loading is not permitted in this scenario" /* string literal */);
            *(0x3B0B07C) = 1;
            L_1F97404:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F974B8;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F974B8;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F974B8;
            }
            if (*(0x3B067FC) != 0) {
                x19 = MEM8(t2 + 0x24);
                goto L_1F9744C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = MEM8(t2 + 0x24);
            L_1F9744C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F974B8;
            }
            if (x19 == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F97498;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Loading is not permitted in this scenario" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_1F97498:
            if (MEM64(x0 + 0x58) == 0) {
                x0 = MEM64(x0 + 0x58);
                goto L_1F974B8;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(x0 + 0x58)); // tail call
            return;
            L_1F974B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F974BC Offset: 0x1F974BC
        private void SaveGameButton_Activated()
        {
            if ((*(0x3B0B07D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F97520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT("Game save failed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(": " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Game saved OK" /* string literal */);
            *(0x3B0B07D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F97520:
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F97534;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F97534:
            if (*(0x3B067FB) != 0) goto L_1F97554;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F97554:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                x21 = &slot("Game saved OK" /* string literal */);
                goto L_1F97578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x21 = &slot("Game saved OK" /* string literal */);
            L_1F97578:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x21);
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F97594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x21);
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F97594:
            t1 = Pixelfactor.IP.Engine.SaveGame.EngineIO.Save(x20, (sp + 8));
            if ((t1 & 1) == 0) goto L_1F975B0;
            x20 = 3;
            goto L_1F975F0;
            L_1F975B0:
            t2 = System.String.IsNullOrWhiteSpace(0);
            if ((t2 & 1) != 0) {
                x19 = "Game save failed" /* string literal */;
                goto L_1F975EC;
            }
            t3 = System.String.Concat("Game save failed" /* string literal */, ": " /* string literal */, 0);
            x19 = t3;
            L_1F975EC:
            x20 = 2;
            L_1F975F0:
            if (*(0x3B067FC) != 0) goto L_1F97610;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F97610:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F97658;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, x20, 0, 0x202);
            return;
            L_1F97658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9765C Offset: 0x1F9765C
        public Nullable<bool> get_WasPaused()
        {
            return this.wasPaused;
        }

        // RVA: 0x1F97664 Offset: 0x1F97664
        public void set_WasPaused(Nullable<bool> value)
        {
            this.wasPaused = value;
            return;
        }

        // RVA: 0x1F9766C Offset: 0x1F9766C
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
