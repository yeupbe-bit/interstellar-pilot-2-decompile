// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 120
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class EndGameUI : EngineScreen
    {
        // ---- Fields ----
        private bool hasShownButtons; // 0xB2
        public GameObject ScenarioButtonsRoot; // 0xB8
        public Button ScenarioContinueButton; // 0xC0
        public Button ScenarioQuitButton; // 0xC8
        public Button ScenarioRetryButton; // 0xD0
        public Text ScenarioStatusLabel; // 0xD8
        public Button SkipFadeInButton; // 0xE0
        public GraphicColourLerp TextFadeIn; // 0xE8

        // ---- Methods ----

        // RVA: 0x1E6C758 Offset: 0x1E6C758
        public void OnTextFadedIn()
        {
            if (this.TextFadeIn == 0) {
                x0 = this.TextFadeIn;
                goto L_1E6C844;
            }
            MEM32(this.TextFadeIn + 0x1C) = MEM32(this.TextFadeIn + 0x18);
            Pixelfactor.IP.UI.GraphicColourLerp.SetColor(this.TextFadeIn, MEM64(this.TextFadeIn + 0x30));
            if (this.ScenarioRetryButton == 0) {
                x0 = this.ScenarioRetryButton;
                goto L_1E6C844;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ScenarioRetryButton);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6C844;
            }
            if (MEM64(t2 + 0x678) == 0) {
                x0 = t2;
                goto L_1E6C844;
            }
            if (MEM8(MEM64(t2 + 0x678) + 0x138) == 0) {
                x19 = this;
                x20 = t1;
                goto L_1E6C7B8;
            }
            if (t1 != 0) {
                x1 = 0;
                x20 = t1;
                goto L_1E6C7E8;
            }
            x0 = t2;
            x1 = 0;
            goto L_1E6C844;
            L_1E6C7B8:
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6C844;
            }
            if (MEM64(t3 + 0x678) == 0) {
                x0 = MEM64(t3 + 0x678);
                goto L_1E6C844;
            }
            t4 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(t3 + 0x678));
            if (t4 == 0) {
                x0 = t4;
                goto L_1E6C844;
            }
            if (x20 == 0) {
                x0 = t4;
                x1 = (MEM8(t4 + 0x24) == 0 ? 1 : 0);
                goto L_1E6C844;
            }
            x1 = (MEM8(t4 + 0x24) == 0 ? 1 : 0);
            L_1E6C7E8:
            UnityEngine.GameObject.SetActive(x20, x1);
            this.hasShownButtons = 1;
            if (this.ScenarioButtonsRoot == 0) {
                x0 = this.ScenarioButtonsRoot;
                goto L_1E6C844;
            }
            t5 = UnityEngine.GameObject.get_gameObject(this.ScenarioButtonsRoot);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6C844;
            }
            UnityEngine.GameObject.SetActive(t5, 1);
            if (this.TextFadeIn == 0) {
                x0 = this.TextFadeIn;
                goto L_1E6C844;
            }
            t6 = UnityEngine.Component.get_gameObject(this.TextFadeIn);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E6C844;
            }
            UnityEngine.GameObject.SetActive(t6, 0); // tail call
            return;
            L_1E6C844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C858 Offset: 0x1E6C858
        protected override void awake()
        {
            if ((*(0x3B0A44F) & 1) != 0) {
                x19 = this;
                goto L_1E6C8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.EndGameUI.ScenarioContinueButton_Pressed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.EndGameUI.ScenarioQuitButton_Pressed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.EndGameUI.ScenarioRetryButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A44F) = 1;
            L_1E6C8AC:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.ScenarioButtonsRoot == 0) {
                x0 = this.ScenarioButtonsRoot;
                goto L_1E6C9C0;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.ScenarioButtonsRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6C9C0;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.ScenarioQuitButton == 0) goto L_1E6C9C0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6C9C0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.EndGameUI.ScenarioQuitButton_Pressed()));
            if (MEM64(this.ScenarioQuitButton + 0xF8) == 0) goto L_1E6C9C0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScenarioQuitButton + 0xF8), x0);
            if (this.ScenarioContinueButton == 0) goto L_1E6C9C0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6C9C0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.EndGameUI.ScenarioContinueButton_Pressed()));
            if (MEM64(this.ScenarioContinueButton + 0xF8) == 0) goto L_1E6C9C0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScenarioContinueButton + 0xF8), x0);
            if (this.ScenarioRetryButton == 0) goto L_1E6C9C0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6C9C0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.EndGameUI.ScenarioRetryButton_Activated()));
            if (MEM64(this.ScenarioRetryButton + 0xF8) == 0) goto L_1E6C9C0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScenarioRetryButton + 0xF8), x0); // tail call
            return;
            L_1E6C9C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CAE0 Offset: 0x1E6CAE0
        protected override void refresh()
        {
            if ((*(0x3B0A450) & 1) != 0) {
                x19 = this;
                goto L_1E6CB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Mission Failed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mission Accomplished" /* string literal */);
            *(0x3B0A450) = 1;
            L_1E6CB18:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6CC0C;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t1, 0);
            if (this.ScenarioContinueButton == 0) {
                x0 = this.ScenarioContinueButton;
                goto L_1E6CC0C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ScenarioContinueButton);
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6CC0C;
            }
            if (MEM64(t3 + 0x678) == 0) {
                x0 = t3;
                goto L_1E6CC0C;
            }
            if (MEM8(MEM64(t3 + 0x678) + 0x138) == 0) {
                x0 = t3;
                x20 = t2;
                goto L_1E6CBA0;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E6CC0C;
            }
            if (MEM64(t4 + 0x678) == 0) {
                x0 = MEM64(t4 + 0x678);
                goto L_1E6CC0C;
            }
            t5 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t4 + 0x678));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6CC0C;
            }
            if (t2 != 0) {
                x1 = (MEM8(t5 + 0x19) != 0 ? 1 : 0);
                x20 = t2;
                goto L_1E6CBA8;
            }
            x0 = t5;
            x1 = (MEM8(t5 + 0x19) != 0 ? 1 : 0);
            goto L_1E6CC0C;
            L_1E6CBA0:
            if (x20 == 0) {
                x1 = 0;
                goto L_1E6CC0C;
            }
            x1 = 0;
            L_1E6CBA8:
            UnityEngine.GameObject.SetActive(x20, x1);
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E6CC0C;
            }
            if (MEM64(t6 + 0x678) == 0) {
                x0 = t6;
                goto L_1E6CC0C;
            }
            if (this.ScenarioStatusLabel == 0) {
                x0 = this.ScenarioStatusLabel;
                goto L_1E6CC0C;
            }
            if (MEM8(MEM64(t6 + 0x678) + 0x138) == 0) {
                x0 = this.ScenarioStatusLabel;
                goto L_1E6CBE8;
            }
            x8 = MEM64(this.ScenarioStatusLabel);
            x9 = &slot("Mission Accomplished" /* string literal */);
            goto L_1E6CBF4;
            L_1E6CBE8:
            x8 = MEM64(x0);
            x9 = &slot("Mission Failed" /* string literal */);
            L_1E6CBF4:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_1E6CC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CC10 Offset: 0x1E6CC10
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.hasShownButtons == 0) {
                x19 = this;
                goto L_1E6CC30;
            }
            L_1E6CC28:
            return;
            L_1E6CC30:
            t1 = UnityEngine.Input.GetMouseButtonDown(0);
            if ((t1 & 1) != 0) goto L_1E6CC5C;
            if (this.TextFadeIn == 0) {
                x0 = t1;
                goto L_1E6CC68;
            }
            if ((MEM32(this.TextFadeIn + 0x1C) / MEM32(this.TextFadeIn + 0x18)) < ?) goto L_1E6CC28;
            L_1E6CC5C:
            Pixelfactor.IP.UI.EndGameUI.OnTextFadedIn(this); // tail call
            return;
            L_1E6CC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CC84 Offset: 0x1E6CC84
        private void ScenarioContinueButton_Pressed()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6CCA8;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1E6CCA8;
            }
            Pixelfactor.IP.Engine.WorldBase.NotifyPlayerRequireExit(MEM64(t1 + 0x678), 1); // tail call
            return;
            L_1E6CCA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CCAC Offset: 0x1E6CCAC
        private void ScenarioQuitButton_Pressed()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6CCD0;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1E6CCD0;
            }
            Pixelfactor.IP.Engine.WorldBase.NotifyPlayerRequireExit(MEM64(t1 + 0x678), 0); // tail call
            return;
            L_1E6CCD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CCD4 Offset: 0x1E6CCD4
        private void ScenarioRetryButton_Activated()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6CCF4;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1E6CCF4;
            }
            Pixelfactor.IP.Engine.WorldBase.NotifyPlayerRequireRetry(MEM64(t1 + 0x678)); // tail call
            return;
            L_1E6CCF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CCF8 Offset: 0x1E6CCF8
        public void .ctor()
        {
            MEM8(this + 0xB1) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
