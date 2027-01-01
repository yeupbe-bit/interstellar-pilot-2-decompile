// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 217
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScenarioUI : ScreenBase
    {
        // ---- Fields ----
        public Text TitleText; // 0xA8
        public GameObject SelectedScenarioRoot; // 0xB0
        public DifficultySlider CombatDifficultySlider; // 0xB8
        private bool isStarted; // 0xC0
        public GameController.EngineLaunchSource LaunchOrigin; // 0xC4
        public Button PlayButton; // 0xC8
        public Text ScenarioDescriptionLabel; // 0xD0
        public ScrollRect ScenarioDescriptionScrollRect; // 0xD8
        public Text ScenarioFactionLabel; // 0xE0
        public ScenarioItemListUI ScenarioItemList; // 0xE8
        public Text ScenarioPilotLabel; // 0xF0
        public Text ScenarioSectorLabel; // 0xF8
        public Text ScenarioStarDateLabel; // 0x100
        public Text ScenarioTitleLabel; // 0x108
        public bool UseFactionShortName; // 0x110

        // ---- Methods ----

        // RVA: 0x1F9C10C Offset: 0x1F9C10C
        public ScenarioInfo get_SelectedScenario()
        {
            if ((*(0x3B0B0B0) & 1) != 0) {
                x19 = this;
                goto L_1F9C138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
            *(0x3B0B0B0) = 1;
            L_1F9C138:
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9C158;
            }
            return Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ScenarioItemList); // tail call
            L_1F9C158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9C15C Offset: 0x1F9C15C
        public void set_SelectedScenario(ScenarioInfo value)
        {
            if ((*(0x3B0B0B1) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                goto L_1F9C18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.set_FirstSelectedItem()));
            *(0x3B0B0B1) = 1;
            L_1F9C18C:
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9C1B0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.ScenarioItemList, value); // tail call
            return;
            L_1F9C1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9C1B4 Offset: 0x1F9C1B4
        public static void PlayScenario(ScenarioLoadData scenarioLoadData, GameController.EngineLaunchSource launchOrigin)
        {
            if ((*(0x3B0B0B2) & 1) != 0) {
                x1 = launchOrigin;
                x19 = scenarioLoadData;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = launchOrigin;
                goto L_1F9C1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B0B2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9C1F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F9C200;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F9C200:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F9C220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F9C220:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9C234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9C234:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9C324;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) = launchOrigin;
            if (MEM8(x22 + 0xB16) != 0) goto L_1F9C260;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            x0 = MEM64(x20);
            L_1F9C260:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F9C270;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F9C270:
            if (scenarioLoadData == 0) goto L_1F9C324;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9C324;
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280) = MEM64(scenarioLoadData + 0x18);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280), MEM64(scenarioLoadData + 0x18));
            if (MEM8(x22 + 0xB16) != 0) goto L_1F9C2AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F9C2AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9C2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9C2C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9C324;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x288) = 0;
            if (MEM8(x22 + 0xB16) != 0) goto L_1F9C2EC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            x0 = MEM64(x20);
            L_1F9C2EC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F9C2FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F9C2FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9C324;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                goto L_1F9C324;
            }
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), scenarioLoadData); // tail call
            L_1F9C324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9C328 Offset: 0x1F9C328
        public void PlaySelectedScenario()
        {
            if ((*(0x3B0B0B3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9C35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0B3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9C35C:
            t1 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F9C37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F9C37C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F9C3B8;
            t3 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            goto MEM64(MEM64(this) + 0x2B8); // indirect jump / switch
            L_1F9C3B8:
            return;
        }

        // RVA: 0x1F9C3C4 Offset: 0x1F9C3C4
        protected override void awake()
        {
            if ((*(0x3B0B0B4) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F9C3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0B4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F9C3F8:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            t1 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.SelectedScenarioRoot;
                x20 = t1;
                goto L_1F9C428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.SelectedScenarioRoot;
            x20 = t1;
            L_1F9C428:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t2;
                goto L_1F9C454;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_1F9C454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9C458 Offset: 0x1F9C458
        protected override void onEnable()
        {
            if ((*(0x3B0B0B5) & 1) != 0) {
                x19 = this;
                goto L_1F9C484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.Refresh()));
            *(0x3B0B0B5) = 1;
            L_1F9C484:
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            Pixelfactor.IP.UI.ScenarioUI.UpdatePlayButtonEnabled(this);
            if (this.isStarted == 0) goto L_1F9C4C0;
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9C4CC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ScenarioItemList); // tail call
            return;
            L_1F9C4C0:
            return;
            L_1F9C4CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9C61C Offset: 0x1F9C61C
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.ScenarioUI.UpdatePlayButtonEnabled(this); // tail call
            return;
        }

        // RVA: 0x1F9C638 Offset: 0x1F9C638
        protected override void start()
        {
            if ((*(0x3B0B0B6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ScenarioInfo>));
                goto L_1F9C6B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioUI.PlaySelectedScenario()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioUI.ScenarioItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B0B6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ScenarioInfo>));
            L_1F9C6B4:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F9C7D4;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.ScenarioUI.ScenarioItemList_SelectedItemChanged()));
            if (this.ScenarioItemList == 0) goto L_1F9C7D4;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ScenarioItemList, x0);
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9C7D4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ScenarioItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
                goto L_1F9C740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
            L_1F9C740:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F9C770;
            }
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9C7D4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ScenarioItemList);
            Pixelfactor.IP.UI.ScenarioUI.ScenarioItemList_SelectedItemChanged(this, x1, 0, x3);
            L_1F9C770:
            if (this.PlayButton == 0) goto L_1F9C7D4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F9C7D4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.ScenarioUI.PlaySelectedScenario()));
            if (MEM64(this.PlayButton + 0xF8) == 0) goto L_1F9C7D4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PlayButton + 0xF8), x0);
            this.isStarted = 1;
            return;
            L_1F9C7D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9C8BC Offset: 0x1F9C8BC
        protected override void refresh()
        {
            if ((*(0x3B0B0B7) & 1) != 0) {
                x19 = this;
                goto L_1F9C910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<GameCombatDifficultyLevel>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.Refresh()));
            *(0x3B0B0B7) = 1;
            L_1F9C910:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9CAAC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ScenarioItemList);
            Pixelfactor.IP.UI.ScenarioUI.SelectBestItem(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9C954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9C954:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1F9C974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1F9C974:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9C988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9C988:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9CAAC;
            if (MEM8(x23 + 0xB16) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x250);
                goto L_1F9C9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0xB16) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x250);
            L_1F9C9B4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F9C9C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F9C9C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9CAAC;
            if (MEM8(x23 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x258);
                goto L_1F9C9F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0xB16) = 1;
            x0 = MEM64(x20);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x258);
            L_1F9C9F0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F9CA00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F9CA00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9CAAC;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(x22, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x248));
            t2 = UnityEngine.PlayerPrefs.GetInt(x21, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.CombatDifficultySlider;
                goto L_1F9CA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = this.CombatDifficultySlider;
            L_1F9CA58:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F9CA9C;
            if (this.CombatDifficultySlider == 0) {
                x0 = this.CombatDifficultySlider;
                goto L_1F9CAAC;
            }
            Pixelfactor.IP.UI.DifficultySlider.Init(this.CombatDifficultySlider);
            if (this.CombatDifficultySlider == 0) {
                x0 = this.CombatDifficultySlider;
                goto L_1F9CAAC;
            }
            Pixelfactor.IP.UI.DifficultySlider.SetDifficultyLevelIndex(this.CombatDifficultySlider, x20); // tail call
            return;
            L_1F9CA9C:
            return;
            L_1F9CAAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9CFE0 Offset: 0x1F9CFE0
        protected override void onDisable()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDisable(this);
        }

        // RVA: 0x1F9CFFC Offset: 0x1F9CFFC
        private void PersistDifficultySliderSetting()
        {
            if ((*(0x3B0B0B8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9D03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0B8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9D03C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CombatDifficultySlider;
                goto L_1F9D050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CombatDifficultySlider;
            L_1F9D050:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9D0E4;
            if (this.CombatDifficultySlider == 0) {
                x0 = this.CombatDifficultySlider;
                goto L_1F9D0F0;
            }
            Pixelfactor.IP.UI.DifficultySlider.SetGameDifficultyFromSliderValue(this.CombatDifficultySlider);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9D08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9D08C:
            if (*(0x3B07B16) != 0) goto L_1F9D0AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F9D0AC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F9D0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F9D0C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F9D0F0;
            }
            Pixelfactor.IP.Engine.GameController.SaveCombatDifficultyPreference(MEM64(MEM64(x0 + 0xB8) + 0x8));
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_1F9D0E4:
            return;
            L_1F9D0F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9D0F4 Offset: 0x1F9D0F4
        protected override bool onNavigatingBack()
        {
            Pixelfactor.IP.UI.ScenarioUI.PersistDifficultySliderSetting(this);
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
        }

        // RVA: 0x1F9D110 Offset: 0x1F9D110
        protected virtual string GetDescriptionText(ScenarioInfo scenarioInfo)
        {
            if ((*(0x3B0B0B9) & 1) != 0) {
                x1 = scenarioInfo;
                x19 = scenarioInfo;
                x20 = this;
                goto L_1F9D15C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("\n\n" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("<b>Mission Log</b>\n\n" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\n\nComplete \"{0}\" to unlock" /* string literal */);
            *(0x3B0B0B9) = 1;
            L_1F9D15C:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9D210;
            }
            t2 = Pixelfactor.IP.Engine.ScenarioInfo.GetIsUnlocked(t1, (sp + 8));
            if (scenarioInfo == 0) {
                x0 = t2;
                goto L_1F9D210;
            }
            if ((t2 & 1) != 0) {
                x20 = MEM64(scenarioInfo + 0x30);
                goto L_1F9D1B8;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F9D210;
            }
            t3 = System.String.Format("\n\nComplete \"{0}\" to unlock" /* string literal */, *(0x88));
            t4 = System.String.Concat(MEM64(scenarioInfo + 0x30), t3);
            x20 = t4;
            L_1F9D1B8:
            t5 = System.String.IsNullOrEmpty(MEM64(scenarioInfo + 0x48));
            if ((t5 & 1) != 0) goto L_1F9D1FC;
            t6 = System.String.Concat(x20, "\n\n" /* string literal */);
            t7 = System.String.Concat(t6, "<b>Mission Log</b>\n\n" /* string literal */, MEM64(scenarioInfo + 0x48));
            x20 = t7;
            L_1F9D1FC:
            return x20;
            L_1F9D210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9D214 Offset: 0x1F9D214
        protected virtual void OnSelectedItemChanged(ScenarioInfo oldItem)
        {
            if ((*(0x3B0B0BA) & 1) != 0) {
                x1 = oldItem;
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F9D268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}-{1}-{2}" /* string literal */);
            *(0x3B0B0BA) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F9D268:
            t1 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F9D288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_1F9D288:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F9D52C;
            Pixelfactor.IP.UI.ScenarioUI.RefreshScenarioDescription(this);
            t3 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F9D550;
            }
            if (this.ScenarioTitleLabel == 0) {
                x0 = t3;
                goto L_1F9D550;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ScenarioTitleLabel) + 0x5E8))(this.ScenarioTitleLabel, MEM64(t3 + 0x88), MEM64(MEM64(this.ScenarioTitleLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ScenarioFactionLabel;
                goto L_1F9D2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ScenarioFactionLabel;
            L_1F9D2E4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F9D39C;
            t6 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F9D550;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ScenarioFactionLabel;
                x21 = MEM64(t6 + 0x58);
                x23 = this.UseFactionShortName;
                goto L_1F9D324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ScenarioFactionLabel;
            x21 = MEM64(t6 + 0x58);
            x23 = this.UseFactionShortName;
            L_1F9D324:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x23 == 0) {
                x0 = t7;
                goto L_1F9D358;
            }
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F9D378;
            }
            t8 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F9D550;
            }
            if (MEM64(t8 + 0x58) == 0) {
                x0 = t8;
                goto L_1F9D550;
            }
            x0 = t8;
            x1 = MEM64(MEM64(t8 + 0x58) + 0x1E8);
            goto L_1F9D37C;
            L_1F9D358:
            if ((x0 & 1) == 0) goto L_1F9D378;
            t9 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F9D550;
            }
            if (MEM64(t9 + 0x58) == 0) {
                x0 = t9;
                goto L_1F9D550;
            }
            x0 = t9;
            x1 = MEM64(MEM64(t9 + 0x58) + 0x1C0);
            goto L_1F9D37C;
            L_1F9D378:
            x1 = 0;
            L_1F9D37C:
            t10 = Pixelfactor.IP.UI.ScenarioUI.StringOrUnknown(x0, x1);
            if (x20 == 0) {
                x0 = t10;
                goto L_1F9D550;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t10, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            L_1F9D39C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ScenarioPilotLabel;
                goto L_1F9D3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ScenarioPilotLabel;
            L_1F9D3B0:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) goto L_1F9D3F8;
            t13 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_1F9D550;
            }
            t14 = Pixelfactor.IP.UI.ScenarioUI.StringOrUnknown(t13, MEM64(t13 + 0x60));
            if (this.ScenarioPilotLabel == 0) {
                x0 = t14;
                goto L_1F9D550;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(this.ScenarioPilotLabel) + 0x5E8))(this.ScenarioPilotLabel, t14, MEM64(MEM64(this.ScenarioPilotLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_1F9D3F8:
            t16 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t16 == 0) {
                x0 = t16;
                goto L_1F9D550;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t16 + 0x38);
                goto L_1F9D41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t16 + 0x38);
            L_1F9D41C:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            t18 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t18 == 0) {
                x0 = t18;
                goto L_1F9D550;
            }
            if ((t17 & 1) == 0) {
                x0 = t18;
                x20 = this.ScenarioSectorLabel;
                goto L_1F9D454;
            }
            if (MEM64(t18 + 0x38) == 0) {
                x0 = t18;
                goto L_1F9D550;
            }
            x0 = t18;
            x1 = MEM64(MEM64(t18 + 0x38) + 0xB0);
            x20 = this.ScenarioSectorLabel;
            goto L_1F9D458;
            L_1F9D454:
            x1 = MEM64(x0 + 0x70);
            L_1F9D458:
            t19 = Pixelfactor.IP.UI.ScenarioUI.StringOrUnknown(x0, x1);
            if (x20 == 0) {
                x0 = t19;
                goto L_1F9D550;
            }
            t20 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t19, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t21 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t21 == 0) {
                x0 = t21;
                goto L_1F9D550;
            }
            local_c = MEM32(t21 + 0x24);
            il2cpp_helper_0xB0EA88(typeof(int));
            t22 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t22 == 0) {
                x0 = t22;
                goto L_1F9D550;
            }
            local_8 = MEM32(t22 + 0x20);
            il2cpp_helper_0xB0EA88(typeof(int));
            t23 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t23 == 0) {
                x0 = t23;
                goto L_1F9D550;
            }
            local_4 = MEM32(t23 + 0x1C);
            il2cpp_helper_0xB0EA88(typeof(int));
            t24 = System.String.Format("{0}-{1}-{2}" /* string literal */, x0, x0, x0);
            if (this.ScenarioStarDateLabel == 0) {
                x0 = t24;
                goto L_1F9D550;
            }
            t25 = INDIRECT_CALL(MEM64(MEM64(this.ScenarioStarDateLabel) + 0x5E8))(this.ScenarioStarDateLabel, t24, MEM64(MEM64(this.ScenarioStarDateLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_1F9D52C:
            Pixelfactor.IP.UI.ScenarioUI.ResetDescriptionScroll(this);
            Pixelfactor.IP.UI.ScenarioUI.UpdatePlayButtonEnabled(this);
            return;
            L_1F9D550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9D554 Offset: 0x1F9D554
        protected void RefreshScenarioDescription()
        {
            if ((*(0x3B0B0BB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F9D588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0BB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F9D588:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ScenarioDescriptionLabel;
                goto L_1F9D59C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ScenarioDescriptionLabel;
            L_1F9D59C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9D62C;
            t2 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F9D5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F9D5D0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F9D62C;
            t4 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            t5 = INDIRECT_CALL(MEM64(MEM64(this) + 0x298))(this, t4, MEM64(MEM64(this) + 0x2A0), x3, x4, x5, x6, x7);
            if (this.ScenarioDescriptionLabel == 0) {
                x0 = t5;
                goto L_1F9D638;
            }
            goto MEM64(MEM64(this.ScenarioDescriptionLabel) + 0x5E8); // indirect jump / switch
            L_1F9D62C:
            return;
            L_1F9D638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9D710 Offset: 0x1F9D710
        protected virtual void OnPlayingScenario(ScenarioInfo scenario)
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2C8))(this, scenario, MEM64(MEM64(this) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScenarioUI.PlayScenario(t1, this.LaunchOrigin); // tail call
            return;
        }

        // RVA: 0x1F9D734 Offset: 0x1F9D734
        protected virtual ScenarioLoadData GetLoadData(ScenarioInfo scenario)
        {
            if ((*(0x3B0B0BC) & 1) != 0) {
                x1 = scenario;
                x19 = scenario;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
                goto L_1F9D768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            *(0x3B0B0BC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            L_1F9D768:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F9D7B0;
            Pixelfactor.IP.Engine.ScenarioLoadData.ctor(x0);
            MEM64(x0 + 0x18) = scenario;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), scenario);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            return x0;
            L_1F9D7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9C7D8 Offset: 0x1F9C7D8
        private void ScenarioItemList_SelectedItemChanged(ScrollList<ScenarioInfo> sender, ScenarioInfo oldItem, ScenarioInfo newItem)
        {
            if ((*(0x3B0B0BD) & 1) != 0) {
                x19 = this;
                x20 = oldItem;
                x21 = &slot(typeof(UnityEngine.Object));
                x3 = newItem;
                goto L_1F9C814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0BD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F9C814:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2A8))(this, oldItem, MEM64(MEM64(this) + 0x2B0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SelectedScenarioRoot;
                goto L_1F9C840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SelectedScenarioRoot;
            L_1F9C840:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F9C8A8;
            t3 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x20 = this.SelectedScenarioRoot;
                goto L_1F9C878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            x20 = this.SelectedScenarioRoot;
            L_1F9C878:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if (x20 == 0) {
                x0 = t4;
                goto L_1F9C8B8;
            }
            UnityEngine.GameObject.SetActive(x20, (t4 & 1)); // tail call
            return;
            L_1F9C8A8:
            return;
            L_1F9C8B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9CAB0 Offset: 0x1F9CAB0
        private void SelectBestItem()
        {
            if ((*(0x3B0B0BE) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9CBC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ScenarioInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<ScenarioInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ScenarioInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ScenarioInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScenarioInfo, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.ScrollToSelected()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.TrySelectFirstItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.set_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioUI.<>c.<SelectBestItem>b__34_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("ScenarioUI: Last attempted scenario was " /* string literal */);
            *(0x3B0B0BE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9CBC4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F9CBD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F9CBD4:
            if (*(0x3B07B16) != 0) {
                x25 = 0x3b07000;
                goto L_1F9CBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x25 = 0x3b07000;
            L_1F9CBF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F9CC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F9CC08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9CFDC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F9CC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F9CC30:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.set_FirstSelectedItem()));
                goto L_1F9CE58;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.set_FirstSelectedItem()));
                goto L_1F9CC5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.set_FirstSelectedItem()));
            L_1F9CC5C:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F9CC78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F9CC78:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F9CC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F9CC8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9CFDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280) == 0) {
                x20 = "ScenarioUI: Last attempted scenario was " /* string literal */;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1F9CCC8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280)) + 0x168))(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280), MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280)) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t2;
            x20 = "ScenarioUI: Last attempted scenario was " /* string literal */;
            x21 = &slot(typeof(UnityEngine.Debug));
            goto L_1F9CCCC;
            L_1F9CCC8:
            x1 = 0;
            L_1F9CCCC:
            t3 = System.String.Concat(x20, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F9CCF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1F9CCF0:
            UnityEngine.Debug.Log(x20, this);
            if (this.ScenarioItemList == 0) goto L_1F9CFDC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.ScenarioItemList + 0x40);
                goto L_1F9CD1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.ScenarioItemList + 0x40);
            L_1F9CD1C:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F9CD38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F9CD38:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F9CD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F9CD4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9CFDC;
            if (x20 == 0) goto L_1F9CFDC;
            t4 = System.Collections.Generic.List<object>.IndexOf(x20, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280));
            if (((t4 >> 31) & 1) != 0) goto L_1F9CE58;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_1F9CD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_1F9CD8C:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F9CDA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F9CDA8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F9CDBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F9CDBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9CFDC;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x288) == 0) {
                x25 = &slot(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Item()));
                goto L_1F9CE30;
            }
            if ((x21 + 1) >= MEM32(x20 + 0x18)) {
                x25 = &slot(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Item()));
                goto L_1F9CE30;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(x20, (x21 + 1));
            if (t5 == 0) {
                x0 = t5;
                goto L_1F9CFDC;
            }
            t6 = Pixelfactor.IP.Engine.ScenarioInfo.GetIsUnlocked(t5);
            if ((t6 & 1) == 0) {
                x25 = &slot(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Item()));
                goto L_1F9CE30;
            }
            t7 = System.Collections.Generic.List<object>.get_Item(x20, (x21 + 1));
            if (this.ScenarioItemList == 0) {
                x0 = t7;
                goto L_1F9CFDC;
            }
            x0 = this.ScenarioItemList;
            x1 = t7;
            x2 = MEM64(x23);
            goto L_1F9CE54;
            L_1F9CE30:
            t8 = System.Collections.Generic.List<object>.get_Item(x20, x21);
            if (this.ScenarioItemList == 0) {
                x0 = t8;
                goto L_1F9CFDC;
            }
            x0 = this.ScenarioItemList;
            x1 = t8;
            x2 = MEM64(x23);
            L_1F9CE54:
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(x0, x1);
            L_1F9CE58:
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9CFDC;
            }
            t9 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ScenarioItemList);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t9;
                goto L_1F9CE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t9;
            L_1F9CE88:
            t10 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t10 & 1) == 0) goto L_1F9CFB4;
            if (this.ScenarioItemList == 0) {
                x0 = t10;
                goto L_1F9CFDC;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.ScenarioUI.<>c);
                x20 = MEM64(this.ScenarioItemList + 0x40);
                x24 = &slot(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c));
                goto L_1F9CEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c));
            x0 = typeof(Pixelfactor.IP.UI.ScenarioUI.<>c);
            x20 = MEM64(this.ScenarioItemList + 0x40);
            x24 = &slot(typeof(Pixelfactor.IP.UI.ScenarioUI.<>c));
            L_1F9CEC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F9CF2C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ScenarioInfo, bool>));
                goto L_1F9CEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<ScenarioInfo, bool>));
            L_1F9CEE8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F9CFDC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ScenarioUI.<>c.<SelectBestItem>b__34_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F9CF2C:
            t11 = System.Linq.Enumerable.Where<object>(x20, x21);
            t12 = System.Linq.Enumerable.ToList<object>(t11);
            t13 = System.Linq.Enumerable.Any<object>(t12);
            if ((t13 & 1) == 0) {
                x0 = t13;
                x20 = this.ScenarioItemList;
                goto L_1F9CF9C;
            }
            t14 = System.Linq.Enumerable.First<object>(t12);
            if (this.ScenarioItemList == 0) {
                x0 = t14;
                goto L_1F9CFDC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.ScenarioItemList, t14);
            goto L_1F9CFB4;
            L_1F9CF9C:
            if (x20 == 0) goto L_1F9CFDC;
            Pixelfactor.IP.UI.ScrollList<object>.TrySelectFirstItem(x20);
            L_1F9CFB4:
            if (this.ScenarioItemList == 0) {
                x0 = this.ScenarioItemList;
                goto L_1F9CFDC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ScrollToSelected(this.ScenarioItemList); // tail call
            return;
            L_1F9CFDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9D694 Offset: 0x1F9D694
        private void ResetDescriptionScroll()
        {
            if ((*(0x3B0B0BF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9D6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0BF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9D6C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ScenarioDescriptionScrollRect;
                goto L_1F9D6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ScenarioDescriptionScrollRect;
            L_1F9D6DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9D704;
            Pixelfactor.IP.UI.Extensions.ScrollRectExtensions.ResetScrollPosition(this.ScenarioDescriptionScrollRect); // tail call
            return;
            L_1F9D704:
            return;
        }

        // RVA: 0x1F9C4D0 Offset: 0x1F9C4D0
        private void UpdatePlayButtonEnabled()
        {
            if ((*(0x3B0B0C0) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F9C510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0C0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F9C510:
            t1 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.PlayButton;
                x21 = t1;
                goto L_1F9C534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.PlayButton;
            x21 = t1;
            L_1F9C534:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F9C570;
            }
            t3 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F9C618;
            }
            if (MEM8(t3 + 0x7B) == 0) {
                x0 = t3;
                goto L_1F9C570;
            }
            t4 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F9C618;
            }
            if (MEM8(t4 + 0x18) == 0) goto L_1F9C58C;
            x0 = t4;
            L_1F9C570:
            if (x19 == 0) {
                x1 = 0;
                goto L_1F9C618;
            }
            L_1F9C578:
            UnityEngine.UI.Selectable.set_interactable(x19, 0); // tail call
            return;
            L_1F9C58C:
            t5 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F9C618;
            }
            t6 = Pixelfactor.IP.Engine.ScenarioInfo.GetIsUnlocked(t5);
            if ((t6 & 1) == 0) goto L_1F9C5B0;
            if (x19 != 0) goto L_1F9C578;
            x0 = t6;
            x1 = 1;
            goto L_1F9C618;
            L_1F9C5B0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9C5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9C5C8:
            if (*(0x3B07B16) != 0) goto L_1F9C5E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F9C5E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9C5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9C5FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9C618;
            if (x19 != 0) goto L_1F9C578;
            x1 = (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x270) != 0 ? 1 : 0);
            L_1F9C618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9D63C Offset: 0x1F9D63C
        private string StringOrUnknown(string str)
        {
            if ((*(0x3B0B0C1) & 1) != 0) {
                x19 = str;
                x20 = &slot("Unknown" /* string literal */);
                goto L_1F9D670;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0B0C1) = 1;
            x20 = &slot("Unknown" /* string literal */);
            L_1F9D670:
            t1 = System.String.IsNullOrEmpty(str);
            return ((t1 & 1) != 0 ? MEM64(x20) : str);
        }

        // RVA: 0x1F9C0FC Offset: 0x1F9C0FC
        public void .ctor()
        {
            this.UseFactionShortName = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
