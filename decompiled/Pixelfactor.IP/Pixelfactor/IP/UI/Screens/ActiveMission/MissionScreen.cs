// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ActiveMission
// TypeDefIndex: 874
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ActiveMission
{
    public class MissionScreen : EngineScreen
    {
        // ---- Fields ----
        public Text RewardText; // 0xB8
        public Button AbortMissionButton; // 0xC0
        public TextMeshProUGUI ActivateGuidanceButtonLabel; // 0xC8
        public Toggle ActivateGuidanceToggle; // 0xD0
        public Button CompleteMissionButton; // 0xD8
        public Text FactionLabel; // 0xE0
        public Mission Mission; // 0xE8
        public GameObject MissionOptionButtonsContainer; // 0xF0
        public Button MissionOptionsButtonPrefab; // 0xF8
        public MissionObjectivesGrid ObjectivesGrid; // 0x100
        public Text StageLabel; // 0x108
        public Text TitleLabel; // 0x110
        public MissionOptionsController MissionOptionsController; // 0x118
        private float lastMissionStateChangeTime; // 0x120

        // ---- Methods ----

        // RVA: 0x1EAD280 Offset: 0x1EAD280
        protected override void awake()
        {
            if ((*(0x3B0A743) & 1) != 0) {
                x19 = this;
                goto L_1EAD2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.AbortMissionButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.ActivateGuidanceToggleChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.CompleteMissionButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A743) = 1;
            L_1EAD2EC:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.CompleteMissionButton == 0) goto L_1EAD3F4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAD3F4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.CompleteMissionButton_Activated()));
            if (MEM64(this.CompleteMissionButton + 0xF8) == 0) goto L_1EAD3F4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CompleteMissionButton + 0xF8), x0);
            if (this.ActivateGuidanceToggle == 0) goto L_1EAD3F4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EAD3F4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.ActivateGuidanceToggleChanged()));
            if (MEM64(this.ActivateGuidanceToggle + 0x110) == 0) goto L_1EAD3F4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ActivateGuidanceToggle + 0x110), x0);
            if (this.AbortMissionButton == 0) goto L_1EAD3F4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAD3F4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.AbortMissionButton_Activated()));
            if (MEM64(this.AbortMissionButton + 0xF8) == 0) goto L_1EAD3F4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AbortMissionButton + 0xF8), x0); // tail call
            return;
            L_1EAD3F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD3F8 Offset: 0x1EAD3F8
        protected override void update()
        {
            if ((*(0x3B0A744) & 1) != 0) {
                x19 = this;
                goto L_1EAD424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A744) = 1;
            L_1EAD424:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EAD48C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Mission;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EAD45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Mission;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EAD45C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_1EAD4F4;
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EAD508;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.Mission) + 0x268))(this.Mission, MEM64(MEM64(this.Mission) + 0x270), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1EAD4F4;
            L_1EAD48C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Mission;
                goto L_1EAD4A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Mission;
            L_1EAD4A0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EAD4E8;
            if (this.Mission == 0) {
                x0 = t4;
                goto L_1EAD508;
            }
            if (MEM32(this.Mission + 0x80) <= this.lastMissionStateChangeTime) goto L_1EAD4E8;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.RefreshMissionStateChangeTime(this); // tail call
            return;
            L_1EAD4E8:
            return;
            L_1EAD4F4:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_1EAD508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD50C Offset: 0x1EAD50C
        public void RefreshMissionStateChangeTime()
        {
            if ((*(0x3B0A745) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EAD540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A745) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EAD540:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Mission;
                goto L_1EAD554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Mission;
            L_1EAD554:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EAD578;
            if (this.Mission == 0) {
                x0 = t1;
                goto L_1EAD584;
            }
            this.lastMissionStateChangeTime = MEM32(this.Mission + 0x80);
            L_1EAD578:
            return;
            L_1EAD584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD588 Offset: 0x1EAD588
        protected override void refresh()
        {
            if ((*(0x3B0A746) & 1) != 0) {
                x19 = this;
                goto L_1EAD610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionObjective>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("MissionWaypoint" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Guidance On" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Guidance Off" /* string literal */);
            *(0x3B0A746) = 1;
            L_1EAD610:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.MissionOptionsController == 0) {
                x0 = this.MissionOptionsController;
                goto L_1EAD964;
            }
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.set_Mission(this.MissionOptionsController, this.Mission);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Mission;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EAD648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Mission;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EAD648:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EAD948;
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EAD964;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.Mission) + 0x1A8))(this.Mission, MEM64(MEM64(this.Mission) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x20 = this.CompleteMissionButton;
                goto L_1EAD694;
            }
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EAD964;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.Mission) + 0x1E8))(this.Mission, MEM64(MEM64(this.Mission) + 0x1F0), x2, x3, x4, x5, x6, x7);
            if (this.CompleteMissionButton != 0) {
                x0 = t3;
                x20 = this.CompleteMissionButton;
                goto L_1EAD69C;
            }
            x0 = t3;
            goto L_1EAD964;
            L_1EAD694:
            if (x20 == 0) {
                x0 = 0;
                goto L_1EAD964;
            }
            x0 = 0;
            L_1EAD69C:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1));
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EAD964;
            }
            t4 = Pixelfactor.IP.Engine.Mission.IsGuidanceActive(this.Mission);
            if (this.ActivateGuidanceToggle == 0) {
                x0 = t4;
                goto L_1EAD964;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ActivateGuidanceToggle, (t4 & 1));
            t5 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite("MissionWaypoint" /* string literal */);
            if (this.Mission == 0) {
                x0 = t5;
                goto L_1EAD964;
            }
            t6 = Pixelfactor.IP.Engine.Mission.IsGuidanceActive(this.Mission);
            t7 = System.String.Concat(t5, MEM64(((t6 & 1) != 0 ? &slot("Guidance On" /* string literal */) : &slot("Guidance Off" /* string literal */))));
            if (this.ActivateGuidanceButtonLabel == 0) {
                x0 = t7;
                goto L_1EAD964;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.ActivateGuidanceButtonLabel) + 0x558))(this.ActivateGuidanceButtonLabel, t7, MEM64(MEM64(this.ActivateGuidanceButtonLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.Mission == 0) {
                x0 = t8;
                goto L_1EAD964;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.Mission + 0x30);
                goto L_1EAD764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.Mission + 0x30);
            L_1EAD764:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                x8 = this.StageLabel;
                goto L_1EAD7AC;
            }
            if (this.Mission == 0) {
                x0 = t9;
                goto L_1EAD964;
            }
            if (MEM64(this.Mission + 0x30) == 0) {
                x0 = t9;
                goto L_1EAD964;
            }
            if (this.StageLabel == 0) {
                x0 = t9;
                goto L_1EAD964;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.StageLabel) + 0x5E8))(this.StageLabel, MEM64(MEM64(this.Mission + 0x30) + 0x20), MEM64(MEM64(this.StageLabel) + 0x5F0), x3, x4, x5, x6, x7);
            goto L_1EAD7C8;
            L_1EAD7AC:
            if (x8 == 0) goto L_1EAD964;
            t11 = INDIRECT_CALL(MEM64(MEM64(x8) + 0x5E8))(x8, 0, MEM64(MEM64(x8) + 0x5F0), x3, x4, x5, x6, x7);
            L_1EAD7C8:
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EAD964;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.Mission) + 0x208))(this.Mission, MEM64(MEM64(this.Mission) + 0x210), x2, x3, x4, x5, x6, x7);
            if (this.TitleLabel == 0) {
                x0 = t12;
                goto L_1EAD964;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(this.TitleLabel) + 0x5E8))(this.TitleLabel, t12, MEM64(MEM64(this.TitleLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.ObjectivesGrid == 0) {
                x0 = t13;
                goto L_1EAD964;
            }
            MEM64(this.ObjectivesGrid + 0x128) = this.Mission;
            IL2CPP_WRITE_BARRIER((this.ObjectivesGrid + 0x128), this.Mission);
            if (this.ObjectivesGrid == 0) {
                x0 = this.ObjectivesGrid;
                goto L_1EAD964;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ObjectivesGrid);
            if (this.Mission == 0) goto L_1EAD964;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FactionLabel;
                x21 = MEM64(this.Mission + 0x40);
                goto L_1EAD850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FactionLabel;
            x21 = MEM64(this.Mission + 0x40);
            L_1EAD850:
            t14 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1EAD880;
            }
            if (this.Mission == 0) {
                x0 = t14;
                goto L_1EAD964;
            }
            if (MEM64(this.Mission + 0x40) == 0) {
                x0 = t14;
                goto L_1EAD964;
            }
            if (x20 != 0) {
                x8 = (MEM64(this.Mission + 0x40) + 0x1c0);
                goto L_1EAD894;
            }
            x0 = t14;
            goto L_1EAD964;
            L_1EAD880:
            if (x20 == 0) goto L_1EAD964;
            x8 = MEM64(typeof(string) + 0xB8);
            L_1EAD894:
            t15 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, MEM64(x8), MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EAD964;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(this.Mission) + 0x1B8))(this.Mission, MEM64(MEM64(this.Mission) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.AbortMissionButton == 0) {
                x0 = t16;
                goto L_1EAD964;
            }
            UnityEngine.UI.Selectable.set_interactable(this.AbortMissionButton, (t16 & 1));
            if (this.Mission == 0) goto L_1EAD964;
            if (MEM32(this.Mission + 0x58) <= 0) {
                x20 = this.RewardText;
                goto L_1EAD924;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.RewardText;
                x21 = MEM32(this.Mission + 0x58);
                goto L_1EAD908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.RewardText;
            x21 = MEM32(this.Mission + 0x58);
            L_1EAD908:
            t17 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 != 0) {
                x1 = t17;
                goto L_1EAD934;
            }
            x0 = t17;
            x1 = t17;
            goto L_1EAD964;
            L_1EAD924:
            if (x20 == 0) {
                x1 = "-" /* string literal */;
                goto L_1EAD964;
            }
            x1 = "-" /* string literal */;
            L_1EAD934:
            t18 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            L_1EAD948:
            if (this.MissionOptionsController == 0) {
                x0 = this.MissionOptionsController;
                goto L_1EAD964;
            }
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.Refresh(this.MissionOptionsController); // tail call
            return;
            L_1EAD964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD968 Offset: 0x1EAD968
        private void AbortMissionButton_Activated()
        {
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EAD98C;
            }
            Pixelfactor.IP.Engine.Mission.AbortMission(this.Mission);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.NavigateAwayWhenMissionInvalid(this); // tail call
            return;
            L_1EAD98C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD9B4 Offset: 0x1EAD9B4
        private void ActivateGuidanceToggleChanged(bool on)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EADA60;
            }
            if ((on & 1) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                x19 = this;
                goto L_1EAD9E4;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1EADA60;
            }
            x0 = MEM64(t1 + 0x4B0);
            x1 = this.Mission;
            goto L_1EAD9EC;
            L_1EAD9E4:
            if (x0 == 0) goto L_1EADA60;
            x1 = 0;
            L_1EAD9EC:
            Pixelfactor.IP.Engine.GamePlayer.set_ActiveMission(x0, x1);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EADA60;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = MEM64(t2 + 0x4B0);
                goto L_1EADA60;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(t2 + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_1EADA60;
            }
            Pixelfactor.IP.Engine.PlayerWaypointController.UpdateMissionPathWaypoints(t3);
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EADA60;
            }
            if (MEM64(t4 + 0x4B0) == 0) {
                x0 = MEM64(t4 + 0x4B0);
                goto L_1EADA60;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(t4 + 0x4B0));
            if (t5 == 0) {
                x0 = t5;
                goto L_1EADA60;
            }
            Pixelfactor.IP.Engine.PlayerWaypointController.RefreshActiveMissionPaths(t5);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1EADA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EADA64 Offset: 0x1EADA64
        private void CompleteMissionButton_Activated()
        {
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EADAAC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Mission) + 0x1E8))(this.Mission, MEM64(MEM64(this.Mission) + 0x1F0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1EADAA4;
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EADAAC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.Mission) + 0x1F8))(this.Mission, MEM64(MEM64(this.Mission) + 0x200), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.NavigateAwayWhenMissionInvalid(this); // tail call
            return;
            L_1EADAA4:
            return;
            L_1EADAAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD990 Offset: 0x1EAD990
        private void NavigateAwayWhenMissionInvalid()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EAD9B0;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(t1, 0); // tail call
            return;
            L_1EAD9B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EADAB0 Offset: 0x1EADAB0
        private bool ShouldShowCompleteMissionButton()
        {
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_1EADAE0;
            }
            if (MEM8(this.Mission + 0x54) == 0) {
                x0 = this.Mission;
                goto L_1EADAD0;
            }
            return 0;
            L_1EADAD0:
            goto MEM64(MEM64(x0) + 0x1A8); // indirect jump / switch
            L_1EADAE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EADAE4 Offset: 0x1EADAE4
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
