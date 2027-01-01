// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 192
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class OptionsScreen : ScreenBase
    {
        // ---- Fields ----
        public DisplayOptionsReverter DisplayOptionsReverter; // 0xA8
        public Button KeyBindingsButton; // 0xB0
        public TMP_Dropdown ScreenResolutionDropdown; // 0xB8
        public TMP_Dropdown TargetFrameRateDropdown; // 0xC0
        public TMP_Dropdown FullScreenDropdown; // 0xC8
        public Toggle Video_RunInBackgroundToggle; // 0xD0
        public Toggle General_AllowFireAtNeutralToggle; // 0xD8
        public Toggle General_AllowFireAtAlliedToggle; // 0xE0
        public Toggle General_ReceiveDistressCallsToggle; // 0xE8
        public Toggle ShowPointDefenceTurretsToggle; // 0xF0
        public Toggle AutoHideShieldsToggle; // 0xF8
        public Toggle ScreenSpaceShieldsToggle; // 0x100
        public Toggle WorldSpaceShieldsToggle; // 0x108
        public DifficultySlider CombatDifficultySlider; // 0x110
        public Button AdjustSafeAreaButton; // 0x118
        public GameObject TimeAutoSaveOptionRoot; // 0x120
        public Text GraphicsQualityText; // 0x128
        public Slider GraphicsQualitySlider; // 0x130
        public Toggle AutoCloseInGameMenuToggle; // 0x138
        public Toggle ButtonSoundsToggle; // 0x140
        public Toggle MissileLockSoundToggle; // 0x148
        public Button CalibrateTiltButton; // 0x150
        public Slider InterfaceSizeSlider; // 0x158
        public Slider MasterVolumeSlider; // 0x160
        public Slider MusicVolumeSlider; // 0x168
        public Toggle PreferCameraLockToggle; // 0x170
        public Toggle AutoTargetHostilesToggle; // 0x178
        public Toggle PreferRespawnOnDeathToggle; // 0x180
        private float reizeUiTime; // 0x188
        private bool resizeUi; // 0x18C
        public Button SaveButton; // 0x190
        public Toggle SpaceFogEnabledToggle; // 0x198
        public Toggle RenderCloakedShipOutlinesEnabledToggle; // 0x1A0
        public Toggle WormholeAnimationToggle; // 0x1A8
        public Toggle LightingFXToggle; // 0x1B0
        public Toggle TiltControlEnabledToggle; // 0x1B8
        public Toggle ForceTouchControlEnabledToggle; // 0x1C0
        public Toggle AutoSaveOnWormholeExitToggle; // 0x1C8
        public Toggle AutoSaveOnDockingToggle; // 0x1D0
        public Toggle AutoSaveAfterDurationToggle; // 0x1D8
        public Slider TiltSensitivitySlider; // 0x1E0
        public Slider TouchTurnSensitivitySlider; // 0x1E8
        public Slider CameraDragRotationSensitivitySlider; // 0x1F0
        public Button DefaultPilotNameButton; // 0x1F8
        public Text DefaultPilotNameLabel; // 0x200
        public Button DefaultPilotTitleButton; // 0x208
        public Text DefaultPilotTitleLabel; // 0x210
        public Button DefaultFactionNameButton; // 0x218
        public Text DefaultFactionNameLabel; // 0x220
        public Button DefaultFactionShortNameButton; // 0x228
        public Text DefaultFactionShortNameLabel; // 0x230
        public Toggle CameraShakeOnShieldHitToggle; // 0x238
        public Toggle CameraShakeOnHullHitToggle; // 0x240
        private Resolution[] supportedResolutions; // 0x248

        // ---- Methods ----

        // RVA: 0x1F90660 Offset: 0x1F90660
        protected override void awake()
        {
            if ((*(0x3B0B03B) & 1) != 0) {
                x19 = this;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1F908D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.AdjustSafeAreaButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.AutoCloseInGameMenuToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.AutoHideShieldsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.AutoSaveAfterDurationToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.AutoSaveOnDockingToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.AutoSaveOnWormholeExitToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.AutoTargetHostilesToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.ButtonSoundsToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.CalibrateTiltButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.CameraDragRotationSensitivitySliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.CameraShakeOnHullHitToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.CameraShakeOnShieldHitToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultFactionNameButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultFactionShortNameButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultPilotNameButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultPilotTitleButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.ForceTouchControlEnabledToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.General_AllowFireAtNeutralToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.General_General_AllowFireAtAlliedChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.General_ReceiveDistressCallsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.GraphicsQualitySliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.InterfaceSizeSlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.KeyBindingsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.LightingFXToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.MasterVolumeSlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.MissileLockSoundToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.MusicVolumeSlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.PreferCameraToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.PreferRespawnOnDeathToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.RenderCloakedShipOutlinesEnabledToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.Save()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.ScreenSpaceShieldsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.ShowPointDefenceTurretsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.SpaceFogEnabledToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.TargetFrameRateDropdownValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.TiltControlToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.TiltSensitivitySlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.TouchTurnSensitivitySlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.WorldSpaceShieldsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.WormholeAnimationToggle_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<int>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0B03B) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F908D4:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.SaveButton;
                goto L_1F908F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.SaveButton;
            L_1F908F4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_1F90958;
            }
            if (this.SaveButton == 0) {
                x0 = t1;
                goto L_1F915DC;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.Save()));
            if (MEM64(this.SaveButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SaveButton + 0xF8), x0);
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_1F90958:
            if (this.MissileLockSoundToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.MissileLockSoundToggleValueChanged()));
            if (MEM64(this.MissileLockSoundToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.MissileLockSoundToggle + 0x110), x0);
            if (this.ButtonSoundsToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.ButtonSoundsToggle_ValueChanged()));
            if (MEM64(this.ButtonSoundsToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ButtonSoundsToggle + 0x110), x0);
            if (this.AutoCloseInGameMenuToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.AutoCloseInGameMenuToggleValueChanged()));
            if (MEM64(this.AutoCloseInGameMenuToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoCloseInGameMenuToggle + 0x110), x0);
            if (this.AutoHideShieldsToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.AutoHideShieldsToggleValueChanged()));
            if (MEM64(this.AutoHideShieldsToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoHideShieldsToggle + 0x110), x0);
            if (this.ShowPointDefenceTurretsToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.ShowPointDefenceTurretsToggleValueChanged()));
            if (MEM64(this.ShowPointDefenceTurretsToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowPointDefenceTurretsToggle + 0x110), x0);
            if (this.General_AllowFireAtNeutralToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.General_AllowFireAtNeutralToggleValueChanged()));
            if (MEM64(this.General_AllowFireAtNeutralToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.General_AllowFireAtNeutralToggle + 0x110), x0);
            if (this.General_AllowFireAtAlliedToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.General_General_AllowFireAtAlliedChanged()));
            if (MEM64(this.General_AllowFireAtAlliedToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.General_AllowFireAtAlliedToggle + 0x110), x0);
            if (this.General_ReceiveDistressCallsToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.General_ReceiveDistressCallsChanged()));
            if (MEM64(this.General_ReceiveDistressCallsToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.General_ReceiveDistressCallsToggle + 0x110), x0);
            if (this.ScreenSpaceShieldsToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.ScreenSpaceShieldsToggleValueChanged()));
            if (MEM64(this.ScreenSpaceShieldsToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ScreenSpaceShieldsToggle + 0x110), x0);
            if (this.WorldSpaceShieldsToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.WorldSpaceShieldsToggleValueChanged()));
            if (MEM64(this.WorldSpaceShieldsToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.WorldSpaceShieldsToggle + 0x110), x0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.TouchTurnSensitivitySlider;
                x23 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
                x24 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
                goto L_1F90C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.TouchTurnSensitivitySlider;
            x23 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
            x24 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            L_1F90C4C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x26 = &slot(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
                x27 = &slot(typeof(UnityEngine.Events.UnityAction<float>));
                goto L_1F90CB8;
            }
            if (this.TouchTurnSensitivitySlider == 0) {
                x0 = t2;
                goto L_1F915DC;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.TouchTurnSensitivitySlider_ValueChanged()));
            if (MEM64(this.TouchTurnSensitivitySlider + 0x120) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.TouchTurnSensitivitySlider + 0x120), x0);
            x26 = &slot(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            x27 = &slot(typeof(UnityEngine.Events.UnityAction<float>));
            L_1F90CB8:
            if (this.TiltSensitivitySlider == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.TiltSensitivitySlider_ValueChanged()));
            if (MEM64(this.TiltSensitivitySlider + 0x120) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.TiltSensitivitySlider + 0x120), x0);
            if (this.TiltControlEnabledToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.TiltControlToggle_ValueChanged()));
            if (MEM64(this.TiltControlEnabledToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.TiltControlEnabledToggle + 0x110), x0);
            if (this.ForceTouchControlEnabledToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.ForceTouchControlEnabledToggle_ValueChanged()));
            if (MEM64(this.ForceTouchControlEnabledToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ForceTouchControlEnabledToggle + 0x110), x0);
            if (this.AutoSaveOnDockingToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.AutoSaveOnDockingToggleValueChanged()));
            if (MEM64(this.AutoSaveOnDockingToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoSaveOnDockingToggle + 0x110), x0);
            if (this.AutoSaveOnWormholeExitToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.AutoSaveOnWormholeExitToggleValueChanged()));
            if (MEM64(this.AutoSaveOnWormholeExitToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoSaveOnWormholeExitToggle + 0x110), x0);
            if (this.AutoSaveAfterDurationToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.AutoSaveAfterDurationToggleValueChanged()));
            if (MEM64(this.AutoSaveAfterDurationToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoSaveAfterDurationToggle + 0x110), x0);
            if (this.CameraDragRotationSensitivitySlider == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.CameraDragRotationSensitivitySliderValueChanged()));
            if (MEM64(this.CameraDragRotationSensitivitySlider + 0x120) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.CameraDragRotationSensitivitySlider + 0x120), x0);
            Pixelfactor.IP.UI.OptionsScreen.AddAutoSaveAfterDurationMinutesHandlers(this);
            if (this.MasterVolumeSlider == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.MasterVolumeSlider_ValueChanged()));
            if (MEM64(this.MasterVolumeSlider + 0x120) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MasterVolumeSlider + 0x120), x0);
            if (this.MusicVolumeSlider == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.MusicVolumeSlider_ValueChanged()));
            if (MEM64(this.MusicVolumeSlider + 0x120) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MusicVolumeSlider + 0x120), x0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.InterfaceSizeSlider;
                goto L_1F90F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.InterfaceSizeSlider;
            L_1F90F5C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F90FB8;
            }
            if (this.InterfaceSizeSlider == 0) {
                x0 = t3;
                goto L_1F915DC;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.InterfaceSizeSlider_ValueChanged()));
            if (MEM64(this.InterfaceSizeSlider + 0x120) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.InterfaceSizeSlider + 0x120), x0);
            L_1F90FB8:
            if (this.PreferCameraLockToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.PreferCameraToggle_ValueChanged()));
            if (MEM64(this.PreferCameraLockToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PreferCameraLockToggle + 0x110), x0);
            if (this.AutoTargetHostilesToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.AutoTargetHostilesToggleValueChanged()));
            if (MEM64(this.AutoTargetHostilesToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoTargetHostilesToggle + 0x110), x0);
            if (this.PreferRespawnOnDeathToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.PreferRespawnOnDeathToggleValueChanged()));
            if (MEM64(this.PreferRespawnOnDeathToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PreferRespawnOnDeathToggle + 0x110), x0);
            if (this.CalibrateTiltButton == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.CalibrateTiltButton_Activated()));
            if (MEM64(this.CalibrateTiltButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CalibrateTiltButton + 0xF8), x0);
            if (this.SpaceFogEnabledToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.SpaceFogEnabledToggle_ValueChanged()));
            if (MEM64(this.SpaceFogEnabledToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.SpaceFogEnabledToggle + 0x110), x0);
            if (this.RenderCloakedShipOutlinesEnabledToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.RenderCloakedShipOutlinesEnabledToggle_ValueChanged()));
            if (MEM64(this.RenderCloakedShipOutlinesEnabledToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.RenderCloakedShipOutlinesEnabledToggle + 0x110), x0);
            if (this.WormholeAnimationToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.WormholeAnimationToggle_ValueChanged()));
            if (MEM64(this.WormholeAnimationToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.WormholeAnimationToggle + 0x110), x0);
            if (this.LightingFXToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.LightingFXToggleValueChanged()));
            if (MEM64(this.LightingFXToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.LightingFXToggle + 0x110), x0);
            t4 = UnityEngine.QualitySettings.get_names();
            if (this.GraphicsQualitySlider == 0) {
                x0 = t4;
                goto L_1F915DC;
            }
            UnityEngine.UI.Slider.set_minValue(this.GraphicsQualitySlider, 0);
            if (t4 == 0) goto L_1F915DC;
            if (this.GraphicsQualitySlider == 0) {
                x0 = this.GraphicsQualitySlider;
                goto L_1F915DC;
            }
            UnityEngine.UI.Slider.set_maxValue(this.GraphicsQualitySlider, 0);
            if (this.GraphicsQualitySlider == 0) {
                x0 = this.GraphicsQualitySlider;
                goto L_1F915DC;
            }
            UnityEngine.UI.Slider.set_wholeNumbers(this.GraphicsQualitySlider, 1);
            if (this.GraphicsQualitySlider == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.GraphicsQualitySliderValueChanged()));
            if (MEM64(this.GraphicsQualitySlider + 0x120) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.GraphicsQualitySlider + 0x120), x0);
            if (this.DefaultPilotNameButton == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultPilotNameButtonClick()));
            if (MEM64(this.DefaultPilotNameButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DefaultPilotNameButton + 0xF8), x0);
            if (this.DefaultPilotTitleButton == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultPilotTitleButtonClick()));
            if (MEM64(this.DefaultPilotTitleButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DefaultPilotTitleButton + 0xF8), x0);
            if (this.DefaultFactionNameButton == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultFactionNameButtonClick()));
            if (MEM64(this.DefaultFactionNameButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DefaultFactionNameButton + 0xF8), x0);
            if (this.DefaultFactionShortNameButton == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.DefaultFactionShortNameButtonClick()));
            if (MEM64(this.DefaultFactionShortNameButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DefaultFactionShortNameButton + 0xF8), x0);
            if (this.ForceTouchControlEnabledToggle == 0) {
                x0 = this.ForceTouchControlEnabledToggle;
                goto L_1F915DC;
            }
            t5 = UnityEngine.Component.get_gameObject(this.ForceTouchControlEnabledToggle);
            t6 = Pixelfactor.IP.UI.UI.get_IsMobileDevice();
            if (t5 == 0) {
                x0 = t6;
                goto L_1F915DC;
            }
            UnityEngine.GameObject.SetActive(t5, ((-t6) & 1));
            if (this.AdjustSafeAreaButton == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.AdjustSafeAreaButtonClick()));
            if (MEM64(this.AdjustSafeAreaButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AdjustSafeAreaButton + 0xF8), x0);
            if (this.ScreenResolutionDropdown == 0) {
                x0 = this.ScreenResolutionDropdown;
                goto L_1F915DC;
            }
            t7 = UnityEngine.Component.get_gameObject(this.ScreenResolutionDropdown);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F915DC;
            }
            UnityEngine.GameObject.SetActive(t7, 0);
            if (this.FullScreenDropdown == 0) {
                x0 = this.FullScreenDropdown;
                goto L_1F915DC;
            }
            t8 = UnityEngine.Component.get_gameObject(this.FullScreenDropdown);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F915DC;
            }
            UnityEngine.GameObject.SetActive(t8, 0);
            if (this.Video_RunInBackgroundToggle == 0) {
                x0 = this.Video_RunInBackgroundToggle;
                goto L_1F915DC;
            }
            t9 = UnityEngine.Component.get_gameObject(this.Video_RunInBackgroundToggle);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F915DC;
            }
            UnityEngine.GameObject.SetActive(t9, 0);
            if (this.TargetFrameRateDropdown == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<int>));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<int>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.TargetFrameRateDropdownValueChanged()));
            if (MEM64(this.TargetFrameRateDropdown + 0x138) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<int>.AddListener(MEM64(this.TargetFrameRateDropdown + 0x138), x0);
            if (this.CameraShakeOnHullHitToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.CameraShakeOnHullHitToggleValueChanged()));
            if (MEM64(this.CameraShakeOnHullHitToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CameraShakeOnHullHitToggle + 0x110), x0);
            if (this.CameraShakeOnShieldHitToggle == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.CameraShakeOnShieldHitToggleValueChanged()));
            if (MEM64(this.CameraShakeOnShieldHitToggle + 0x110) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CameraShakeOnShieldHitToggle + 0x110), x0);
            if (this.KeyBindingsButton == 0) goto L_1F915DC;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F915DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.KeyBindingsButtonClick()));
            if (MEM64(this.KeyBindingsButton + 0xF8) == 0) goto L_1F915DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.KeyBindingsButton + 0xF8), x0); // tail call
            return;
            L_1F915DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F917B8 Offset: 0x1F917B8
        private void KeyBindingsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F917DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F917DC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F91800;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowKeyBindingsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F91800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F918B0 Offset: 0x1F918B0
        private void TargetFrameRateDropdownValueChanged(int value)
        {
            if ((*(0x3B0B03C) & 1) != 0) {
                x1 = value;
                x19 = value;
                goto L_1F918DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B03C) = 1;
            L_1F918DC:
            if (((value >> 31) & 1) != 0) goto L_1F919D0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F918F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F918F8:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F91918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F91918:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9192C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9192C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F919DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_1F919DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8) == 0) goto L_1F919DC;
            if (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8) + 0x18) <= value) goto L_1F919D0;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F91960;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F91960:
            if (MEM8(x21 + 0xB16) != 0) goto L_1F9197C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1F9197C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F91990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F91990:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F919DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_1F919DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8) == 0) goto L_1F919DC;
            if (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8) + 0x18) <= value) goto L_1F919E0;
            UnityEngine.Application.set_targetFrameRate(MEM32((MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8) + value) + 0x20)); // tail call
            return;
            L_1F919D0:
            return;
            L_1F919DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F919E0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F919E4 Offset: 0x1F919E4
        private void ScreenResolutionDropdownValueChanged(int value)
        {
            local_8 = 0;
            local_0 = 0;
            if (((value >> 31) & 1) != 0) goto L_1F91B3C;
            if (this.supportedResolutions == 0) {
                x0 = this;
                x1 = value;
                goto L_1F91B5C;
            }
            if (MEM32(this.supportedResolutions + 0x18) <= value) goto L_1F91B3C;
            if (this.FullScreenDropdown == 0) goto L_1F91B5C;
            t1 = Pixelfactor.IP.UI.OptionsScreen.GetSelectedFullScreenMode(this, MEM32(this.FullScreenDropdown + 0x128));
            t2 = UnityEngine.Screen.get_width();
            t3 = UnityEngine.Screen.get_height();
            t4 = UnityEngine.Screen.get_fullScreenMode();
            t5 = UnityEngine.Screen.get_currentResolution();
            local_0 = t5;
            local_8 = x1;
            t6 = UnityEngine.Resolution.get_refreshRate(sp);
            if (this.supportedResolutions == 0) {
                x0 = t6;
                goto L_1F91B5C;
            }
            if (MEM32(this.supportedResolutions + 0x18) <= value) {
                x0 = t6;
                goto L_1F91B60;
            }
            t7 = UnityEngine.Resolution.get_width(((this.supportedResolutions + ((int)(value) * 12)) + 0x20));
            if (this.supportedResolutions == 0) {
                x0 = t7;
                goto L_1F91B5C;
            }
            if (MEM32(this.supportedResolutions + 0x18) <= value) {
                x0 = t7;
                goto L_1F91B60;
            }
            t8 = UnityEngine.Resolution.get_height(((this.supportedResolutions + ((int)(value) * 12)) + 0x20));
            if (this.supportedResolutions == 0) {
                x0 = t8;
                goto L_1F91B5C;
            }
            if (MEM32(this.supportedResolutions + 0x18) <= value) {
                x0 = t8;
                goto L_1F91B60;
            }
            t9 = UnityEngine.Resolution.get_refreshRate(((this.supportedResolutions + ((int)(value) * 12)) + 0x20));
            UnityEngine.Screen.SetResolution(t7, t8, t1, t9);
            if (this.DisplayOptionsReverter == 0) {
                x0 = this.DisplayOptionsReverter;
                goto L_1F91B5C;
            }
            Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.StartRevertCountdown(this.DisplayOptionsReverter, t2, t3, t4, t6);
            L_1F91B3C:
            return;
            L_1F91B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F91B60:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F91C1C Offset: 0x1F91C1C
        private void StartDisplayOptionRevertCountdown(int screenWidth, int screenHeight, FullScreenMode fullScreenMode, int refreshRate)
        {
            if (this.DisplayOptionsReverter == 0) {
                x0 = this.DisplayOptionsReverter;
                x1 = screenWidth;
                x2 = screenHeight;
                x3 = fullScreenMode;
                x4 = refreshRate;
                goto L_1F91C34;
            }
            Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.StartRevertCountdown(this.DisplayOptionsReverter, screenWidth, screenHeight, fullScreenMode, refreshRate); // tail call
            return;
            L_1F91C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F91C38 Offset: 0x1F91C38
        private void FullScreenDropdownValueChanged(int value)
        {
            if ((*(0x3B0B03D) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F91C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B03D) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F91C80:
            t1 = UnityEngine.Screen.get_width();
            t2 = UnityEngine.Screen.get_height();
            t3 = UnityEngine.Screen.get_fullScreenMode();
            t4 = UnityEngine.Screen.get_currentResolution();
            local_0 = t4;
            local_8 = x1;
            t5 = UnityEngine.Resolution.get_refreshRate(sp);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x23 = t3;
                x24 = t5;
                goto L_1F91CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t1;
            x21 = t2;
            x23 = t3;
            x24 = t5;
            L_1F91CD8:
            if (*(0x3B07B16) != 0) goto L_1F91CF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F91CF8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F91D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F91D0C:
            t6 = Pixelfactor.IP.UI.OptionsScreen.GetSelectedFullScreenMode(x0, value);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t6;
                goto L_1F91D6C;
            }
            Pixelfactor.IP.Engine.GameController.ApplyResolution(MEM64(MEM64(x0 + 0xB8) + 0x8), t6);
            if (this.DisplayOptionsReverter == 0) {
                x0 = this.DisplayOptionsReverter;
                goto L_1F91D6C;
            }
            Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.StartRevertCountdown(this.DisplayOptionsReverter, x20, x21, x23, x24);
            return;
            L_1F91D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F91D70 Offset: 0x1F91D70
        private int GetFullScreenDropdownIndex(FullScreenMode fullScreenMode)
        {
            return (fullScreenMode == 3 ? 2 : (fullScreenMode == 1 ? 1 : 0));
        }

        // RVA: 0x1F91B64 Offset: 0x1F91B64
        private FullScreenMode GetSelectedFullScreenMode(int value)
        {
            local_c = value;
            if ((*(0x3B0B03E) & 1) != 0) {
                x0 = this;
                x19 = value;
                goto L_1F91BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown drop-down value selected: " /* string literal */);
            *(0x3B0B03E) = 1;
            L_1F91BA0:
            if (value >= 3) goto L_1F91BB8;
            x0 = MEM32(0x2b42d90[value]);
            goto L_1F91C10;
            L_1F91BB8:
            t1 = System.Int32.ToString((sp + 12));
            t2 = System.String.Concat("Unknown drop-down value selected: " /* string literal */, t1);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_1F91C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_1F91C00:
            UnityEngine.Debug.LogError(x19);
            x0 = 0;
            L_1F91C10:
            return x0;
        }

        // RVA: 0x1F91D88 Offset: 0x1F91D88
        private void CameraShakeOnHullHitToggleValueChanged(bool value)
        {
            if ((*(0x3B0B03F) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F91DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B03F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F91DCC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F91DDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F91DDC:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F91DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F91DFC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F91E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F91E18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F91E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F91E34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F91EA4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F91E58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F91E58:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F91E74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F91E74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F91E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F91E88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F91EB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F91EB4;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1F) = (value & 1);
            L_1F91EA4:
            return;
            L_1F91EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F91EB8 Offset: 0x1F91EB8
        private void CameraShakeOnShieldHitToggleValueChanged(bool value)
        {
            if ((*(0x3B0B040) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F91EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B040) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F91EFC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F91F0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F91F0C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F91F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F91F2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F91F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F91F48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F91F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F91F64:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F91FD4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F91F88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F91F88:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F91FA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F91FA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F91FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F91FB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F91FE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F91FE4;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1E) = (value & 1);
            L_1F91FD4:
            return;
            L_1F91FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F91FE8 Offset: 0x1F91FE8
        private void AdjustSafeAreaButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F9200C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F9200C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F92034;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowAdjustSafeAreaScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_1F92034:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F915E0 Offset: 0x1F915E0
        private void AddAutoSaveAfterDurationMinutesHandlers()
        {
            if ((*(0x3B0B041) & 1) != 0) {
                x19 = this;
                goto L_1F91664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<TimedAutoSaveOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.<>c__DisplayClass64_0.<AddAutoSaveAfterDurationMinutesHandlers>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c__DisplayClass64_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0B041) = 1;
            L_1F91664:
            if (this.TimeAutoSaveOptionRoot == 0) {
                x0 = this.TimeAutoSaveOptionRoot;
                goto L_1F917B0;
            }
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(this.TimeAutoSaveOptionRoot, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F917B0;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F91794;
            x0 = t1;
            x20 = t1;
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(Pixelfactor.IP.UI.OptionsScreen.<>c__DisplayClass64_0.<AddAutoSaveAfterDurationMinutesHandlers>b__0()));
            x8 = MEM32(t1 + 0x18);
            L_1F916B8:
            if (x25 >= x8) goto L_1F917B4;
            if (MEM64((x20 + x25) + 0x20) == 0) goto L_1F917B0;
            t2 = UnityEngine.Component.GetComponent<object>(MEM64((x20 + x25) + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64((x20 + x25) + 0x20);
                x22 = t2;
                goto L_1F916F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64((x20 + x25) + 0x20);
            x22 = t2;
            L_1F916F0:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F91784;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c__DisplayClass64_0));
            if (x0 == 0) goto L_1F917B0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            MEM32((x0 + 0x18) - 0x8) = MEM32(x21 + 0x18);
            if (x22 == 0) goto L_1F917B0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1F917B0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, x0, MEM64(x28));
            if (MEM64(x22 + 0x110) == 0) goto L_1F917B0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(x22 + 0x110), x0);
            L_1F91784:
            if ((x25 + 1) < MEM32(x20 + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F916B8;
            }
            L_1F91794:
            return;
            L_1F917B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F917B4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F9210C Offset: 0x1F9210C
        private void DefaultPilotNameButtonClick()
        {
            if ((*(0x3B0B042) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F9215C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.OnDefaultPilotNameConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0B042) = 1;
            L_1F9215C:
            if (*(0x3B067FC) != 0) goto L_1F9217C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F9217C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F922E8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F921B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F921B0:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1F921D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1F921D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F921E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F921E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F922E8;
            if (MEM8(x24 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308);
                goto L_1F92210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308);
            L_1F92210:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F92220;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F92220:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F922E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F922E8;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x570);
                goto L_1F92254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x570);
            L_1F92254:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F92264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F92264:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F922E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F922E8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1F922E8;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.OnDefaultPilotNameConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x22, x22, x23, MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x574), x0, 0, 0);
            return;
            L_1F922E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9231C Offset: 0x1F9231C
        private void DefaultPilotTitleButtonClick()
        {
            if ((*(0x3B0B043) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F9236C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.OnDefaultPilotTitleConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0B043) = 1;
            L_1F9236C:
            if (*(0x3B067FC) != 0) goto L_1F9238C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F9238C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F924F8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F923C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F923C0:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1F923E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1F923E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F923F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F923F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F924F8;
            if (MEM8(x24 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50);
                goto L_1F92420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50);
            L_1F92420:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F92430;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F92430:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F924F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F924F8;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x578);
                goto L_1F92464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x578);
            L_1F92464:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F92474;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F92474:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F924F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F924F8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1F924F8;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.OnDefaultPilotTitleConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x22, x22, x23, MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x57C), x0, 0, 0);
            return;
            L_1F924F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F924FC Offset: 0x1F924FC
        private void DefaultFactionNameButtonClick()
        {
            if ((*(0x3B0B044) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F9254C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.OnRenameFactionNameConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0B044) = 1;
            L_1F9254C:
            if (*(0x3B067FC) != 0) goto L_1F9256C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F9256C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F926D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F925A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F925A0:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1F925C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1F925C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F925D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F925D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F926D8;
            if (MEM8(x24 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x58);
                goto L_1F92600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x58);
            L_1F92600:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F92610;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F92610:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F926D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F926D8;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x240);
                goto L_1F92644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x240);
            L_1F92644:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F92654;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F92654:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F926D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F926D8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1F926D8;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.OnRenameFactionNameConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x22, x22, x23, MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x23C), x0, 0, 0);
            return;
            L_1F926D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F926DC Offset: 0x1F926DC
        private void DefaultFactionShortNameButtonClick()
        {
            if ((*(0x3B0B045) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F9272C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.OnRenameFactionShortNameConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0B045) = 1;
            L_1F9272C:
            if (*(0x3B067FC) != 0) goto L_1F9274C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F9274C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F928B8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92780:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1F927A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1F927A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F927B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F927B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F928B8;
            if (MEM8(x24 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x60);
                goto L_1F927E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x60);
            L_1F927E0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F927F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F927F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F928B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F928B8;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x234);
                goto L_1F92824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x21);
            x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x234);
            L_1F92824:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F92834;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F92834:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F928B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F928B8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1F928B8;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.OnRenameFactionShortNameConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x22, x22, x23, MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x238), x0, 0, 0);
            return;
            L_1F928B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F928BC Offset: 0x1F928BC
        private void OnRenameFactionNameConfirmed(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0B046) & 1) != 0) {
                x1 = handler;
                x19 = newName;
                x2 = rename;
                x20 = this;
                x21 = rename;
                x3 = newName;
                goto L_1F928F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B046) = 1;
            L_1F928F4:
            if ((rename & 1) == 0) goto L_1F92970;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92910:
            if (*(0x3B07B16) != 0) goto L_1F92930;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F92930:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F92944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F92944:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F92980;
            }
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x58) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x58), newName);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultFactionNameLabel(this); // tail call
            return;
            L_1F92970:
            return;
            L_1F92980:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92A34 Offset: 0x1F92A34
        private void OnRenameFactionShortNameConfirmed(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0B047) & 1) != 0) {
                x1 = handler;
                x19 = newName;
                x2 = rename;
                x20 = this;
                x21 = rename;
                x3 = newName;
                goto L_1F92A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B047) = 1;
            L_1F92A6C:
            if ((rename & 1) == 0) goto L_1F92AE8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92A88:
            if (*(0x3B07B16) != 0) goto L_1F92AA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F92AA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F92ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F92ABC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F92AF8;
            }
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x60) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x60), newName);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultFactionShortNameLabel(this); // tail call
            return;
            L_1F92AE8:
            return;
            L_1F92AF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92BAC Offset: 0x1F92BAC
        private void OnDefaultPilotNameConfirmed(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0B048) & 1) != 0) {
                x1 = handler;
                x19 = newName;
                x2 = rename;
                x20 = this;
                x21 = rename;
                x3 = newName;
                goto L_1F92BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B048) = 1;
            L_1F92BE4:
            if ((rename & 1) == 0) goto L_1F92C64;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92C00:
            if (*(0x3B07B16) != 0) goto L_1F92C20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F92C20:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F92C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F92C34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F92C74;
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308), newName);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultPilotNameLabel(this); // tail call
            return;
            L_1F92C64:
            return;
            L_1F92C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92D28 Offset: 0x1F92D28
        private void OnDefaultPilotTitleConfirmed(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0B049) & 1) != 0) {
                x1 = handler;
                x19 = newName;
                x2 = rename;
                x20 = this;
                x21 = rename;
                x3 = newName;
                goto L_1F92D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B049) = 1;
            L_1F92D60:
            if ((rename & 1) == 0) goto L_1F92DDC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92D7C:
            if (*(0x3B07B16) != 0) goto L_1F92D9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F92D9C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F92DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F92DB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F92DEC;
            }
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50), newName);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultPilotTitleLabel(this); // tail call
            return;
            L_1F92DDC:
            return;
            L_1F92DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92EA0 Offset: 0x1F92EA0
        private void RefreshGraphicsQualityText()
        {
            if (this.GraphicsQualitySlider == 0) {
                x0 = this.GraphicsQualitySlider;
                goto L_1F92F34;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.GraphicsQualitySlider) + 0x418))(this.GraphicsQualitySlider, MEM64(MEM64(this.GraphicsQualitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            t2 = UnityEngine.QualitySettings.get_names();
            if ((((f0 == 0x7f800000 ? -0x80000000 : ((int)(f0))) >> 31) & 1) != 0) goto L_1F92F28;
            if (t2 == 0) {
                x0 = t2;
                goto L_1F92F34;
            }
            if ((f0 == 0x7f800000 ? -0x80000000 : ((int)(f0))) >= MEM32(t2 + 0x18)) goto L_1F92F28;
            if ((f0 == 0x7f800000 ? -0x80000000 : ((int)(f0))) >= MEM32(t2 + 0x18)) {
                x0 = t2;
                goto L_1F92F38;
            }
            if (this.GraphicsQualityText == 0) {
                x0 = t2;
                goto L_1F92F34;
            }
            goto MEM64(MEM64(this.GraphicsQualityText) + 0x5E8); // indirect jump / switch
            L_1F92F28:
            return;
            L_1F92F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F92F38:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F92F3C Offset: 0x1F92F3C
        protected override void refresh()
        {
            if ((*(0x3B0B04A) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = this;
                goto L_1F9301C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<int, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<int, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<int, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<int, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.TargetFrameRateDropdownValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<refresh>b__75_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<refresh>b__75_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<int>.AddListener()));
            *(0x3B0B04A) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9301C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F93038;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F93038:
            if (*(0x3B07B16) != 0) {
                x25 = 0x3b07000;
                goto L_1F93058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x25 = 0x3b07000;
            L_1F93058:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1F93074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F93074:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F93090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F93090:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F94020;
            if (this.TargetFrameRateDropdown == 0) {
                x0 = t1;
                goto L_1F9403C;
            }
            if (MEM64(this.TargetFrameRateDropdown + 0x138) == 0) {
                x0 = MEM64(this.TargetFrameRateDropdown + 0x138);
                goto L_1F9403C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.TargetFrameRateDropdown + 0x138));
            if (this.TargetFrameRateDropdown == 0) {
                x0 = this.TargetFrameRateDropdown;
                goto L_1F9403C;
            }
            TMPro.TMP_Dropdown.ClearOptions(this.TargetFrameRateDropdown);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.TargetFrameRateDropdown;
                goto L_1F930E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.TargetFrameRateDropdown;
            L_1F930E0:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F930FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F930FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93110:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_1F9403C;
            if (MEM32(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.OptionsScreen.<>c);
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8);
                x27 = &slot(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
                goto L_1F93144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.OptionsScreen.<>c);
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8);
            x27 = &slot(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
            L_1F93144:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F931AC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<int, int>));
                goto L_1F93168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x27);
            x23 = &slot(typeof(System.Func<int, int>));
            L_1F93168:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F9403C;
            System.Func<int, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<refresh>b__75_0()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_1F931AC:
            t2 = System.Linq.Enumerable.OrderBy<int, int>(x22, x23);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t2;
                x8 = MEM64(x27);
                goto L_1F931E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t2;
            x8 = MEM64(x27);
            L_1F931E0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F9324C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<int, string>));
                goto L_1F93208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<int, string>));
            x8 = MEM64(x27);
            L_1F93208:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F9403C;
            System.Func<int, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<refresh>b__75_1()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_1F9324C:
            t3 = System.Linq.Enumerable.Select<int, object>(x22, x23);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            if (x21 == 0) {
                x0 = t4;
                goto L_1F9403C;
            }
            TMPro.TMP_Dropdown.AddOptions(x21, t4);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.TargetFrameRateDropdown;
                goto L_1F9329C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.TargetFrameRateDropdown;
            L_1F9329C:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F932B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F932B8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F932CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F932CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_1F9403C;
            t5 = UnityEngine.Application.get_targetFrameRate();
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<int>(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0xD8), t5);
            if (x21 == 0) {
                x0 = t6;
                goto L_1F9403C;
            }
            TMPro.TMP_Dropdown.set_value(x21, t6);
            if (this.TargetFrameRateDropdown == 0) goto L_1F9403C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<int>));
            if (x0 == 0) goto L_1F9403C;
            UnityEngine.Events.UnityAction<int>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.TargetFrameRateDropdownValueChanged()));
            if (MEM64(this.TargetFrameRateDropdown + 0x138) == 0) goto L_1F9403C;
            UnityEngine.Events.UnityEvent<int>.AddListener(MEM64(this.TargetFrameRateDropdown + 0x138), x0);
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.MasterVolumeSlider;
                goto L_1F93390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.MasterVolumeSlider;
            L_1F93390:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F933A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F933A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x298), 0);
            if (x21 == 0) goto L_1F9403C;
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x25 + 0xB16) != 0) {
                f8 = ?;
                x21 = this.MusicVolumeSlider;
                goto L_1F933FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            f8 = ?;
            x21 = this.MusicVolumeSlider;
            L_1F933FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93410:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM8(x25 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F8);
                goto L_1F9343C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x25 + 0xB16) = 1;
            x0 = MEM64(x19);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F8);
            L_1F9343C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F9344C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1F9344C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(x22, 0);
            if (x21 == 0) goto L_1F9403C;
            t8 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.ButtonSoundsToggle;
                goto L_1F934A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.ButtonSoundsToggle;
            L_1F934A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F934B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F934B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.MissileLockSoundToggle;
                goto L_1F934F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.MissileLockSoundToggle;
            L_1F934F4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93508:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2B));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.AutoCloseInGameMenuToggle;
                goto L_1F93550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.AutoCloseInGameMenuToggle;
            L_1F93550:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93564:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x300));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.SpaceFogEnabledToggle;
                goto L_1F935A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.SpaceFogEnabledToggle;
            L_1F935A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F935B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F935B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x390));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.WormholeAnimationToggle;
                goto L_1F935F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.WormholeAnimationToggle;
            L_1F935F8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F9360C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F9360C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1D));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.RenderCloakedShipOutlinesEnabledToggle;
                goto L_1F93654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.RenderCloakedShipOutlinesEnabledToggle;
            L_1F93654:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93668:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x3CC));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.LightingFXToggle;
                goto L_1F936A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.LightingFXToggle;
            L_1F936A8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F936BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F936BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x391));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.ForceTouchControlEnabledToggle;
                goto L_1F936FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.ForceTouchControlEnabledToggle;
            L_1F936FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93710:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x401));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.TiltControlEnabledToggle;
                goto L_1F93750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.TiltControlEnabledToggle;
            L_1F93750:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93764:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x400));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.PreferCameraLockToggle;
                goto L_1F937A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.PreferCameraLockToggle;
            L_1F937A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F937B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F937B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x350));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.AutoTargetHostilesToggle;
                goto L_1F937F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.AutoTargetHostilesToggle;
            L_1F937F8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F9380C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F9380C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x360));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.PreferRespawnOnDeathToggle;
                goto L_1F9384C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.PreferRespawnOnDeathToggle;
            L_1F9384C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93860:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x441));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.AutoHideShieldsToggle;
                goto L_1F938A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.AutoHideShieldsToggle;
            L_1F938A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F938B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F938B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x18));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.ScreenSpaceShieldsToggle;
                goto L_1F938FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.ScreenSpaceShieldsToggle;
            L_1F938FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93910:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x19));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.WorldSpaceShieldsToggle;
                goto L_1F93958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.WorldSpaceShieldsToggle;
            L_1F93958:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F9396C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F9396C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x19) == 0 ? 1 : 0));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.ShowPointDefenceTurretsToggle;
                goto L_1F939BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.ShowPointDefenceTurretsToggle;
            L_1F939BC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F939D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F939D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1A));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.General_AllowFireAtAlliedToggle;
                goto L_1F93A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.General_AllowFireAtAlliedToggle;
            L_1F93A18:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93A2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1C));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.General_AllowFireAtNeutralToggle;
                goto L_1F93A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.General_AllowFireAtNeutralToggle;
            L_1F93A74:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93A88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1B));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.General_ReceiveDistressCallsToggle;
                goto L_1F93AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.General_ReceiveDistressCallsToggle;
            L_1F93AD0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93AE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x20));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.CameraShakeOnHullHitToggle;
                goto L_1F93B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.CameraShakeOnHullHitToggle;
            L_1F93B2C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93B40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1F));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.CameraShakeOnShieldHitToggle;
                goto L_1F93B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.CameraShakeOnShieldHitToggle;
            L_1F93B88:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93B9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1E));
            t9 = UnityEngine.QualitySettings.GetQualityLevel();
            if (this.GraphicsQualitySlider == 0) {
                x0 = t9;
                goto L_1F9403C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.GraphicsQualitySlider) + 0x428))(this.GraphicsQualitySlider, MEM64(MEM64(this.GraphicsQualitySlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.AutoSaveOnWormholeExitToggle;
                goto L_1F93C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.AutoSaveOnWormholeExitToggle;
            L_1F93C0C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93C20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x48));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.AutoSaveOnDockingToggle;
                goto L_1F93C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.AutoSaveOnDockingToggle;
            L_1F93C68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93C7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x38));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.AutoSaveAfterDurationToggle;
                goto L_1F93CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.AutoSaveAfterDurationToggle;
            L_1F93CC4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93CD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.UI.Toggle.set_isOn(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x18));
            if (MEM8(x25 + 0xB16) != 0) {
                x21 = this.TimeAutoSaveOptionRoot;
                goto L_1F93D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x21 = this.TimeAutoSaveOptionRoot;
            L_1F93D20:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93D34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            UnityEngine.GameObject.SetActive(x21, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x18));
            Pixelfactor.IP.UI.OptionsScreen.RefreshAutoSaveDurationToggle(this);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = this.TouchTurnSensitivitySlider;
                goto L_1F93D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = this.TouchTurnSensitivitySlider;
            L_1F93D78:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_1F93E00;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.TouchTurnSensitivitySlider;
                goto L_1F93DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.TouchTurnSensitivitySlider;
            L_1F93DA0:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F93DBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F93DBC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93DD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F9403C;
            }
            t12 = Pixelfactor.IP.Engine.GameController.get_TouchTurnRadiusNorm(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (x21 == 0) goto L_1F9403C;
            t13 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            L_1F93E00:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.TiltSensitivitySlider;
                goto L_1F93E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.TiltSensitivitySlider;
            L_1F93E14:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F93E30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F93E30:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93E44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F9403C;
            }
            Pixelfactor.IP.Engine.GameController.get_TiltSensitivityNorm(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (x21 == 0) goto L_1F9403C;
            t14 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = this.InterfaceSizeSlider;
                goto L_1F93E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = this.InterfaceSizeSlider;
            L_1F93E84:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_1F93F08;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.InterfaceSizeSlider;
                goto L_1F93EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.InterfaceSizeSlider;
            L_1F93EAC:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F93EC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F93EC8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93EDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            t16 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            L_1F93F08:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.CameraDragRotationSensitivitySlider;
                goto L_1F93F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.CameraDragRotationSensitivitySlider;
            L_1F93F1C:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F93F38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F93F38:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93F4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9403C;
            if (x21 == 0) goto L_1F9403C;
            t17 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.OptionsScreen.RefreshGraphicsQualityText(this);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultPilotNameLabel(this);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultPilotTitleLabel(this);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultFactionNameLabel(this);
            Pixelfactor.IP.UI.OptionsScreen.RefreshDefaultFactionShortNameLabel(this);
            if (this.CombatDifficultySlider == 0) {
                x0 = this.CombatDifficultySlider;
                goto L_1F9403C;
            }
            Pixelfactor.IP.UI.DifficultySlider.Init(this.CombatDifficultySlider);
            if (MEM8(x25 + 0xB16) != 0) {
                x20 = this.CombatDifficultySlider;
                goto L_1F93FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x20 = this.CombatDifficultySlider;
            L_1F93FCC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F93FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F93FE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F9403C;
            }
            t18 = Pixelfactor.IP.Engine.GameController.get_CombatDifficultyLevelIndex(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (x20 == 0) {
                x0 = t18;
                goto L_1F9403C;
            }
            Pixelfactor.IP.UI.DifficultySlider.SetDifficultyLevelIndex(x20, t18); // tail call
            return;
            L_1F94020:
            return;
            L_1F9403C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F941D4 Offset: 0x1F941D4
        private void RefreshScreenResolutionDropdown()
        {
            if ((*(0x3B0B04B) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_1F942B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<Resolution>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Resolution>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Resolution, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<Resolution>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Resolution>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Resolution, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Resolution, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.ScreenResolutionDropdownValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<RefreshScreenResolutionDropdown>b__76_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<RefreshScreenResolutionDropdown>b__76_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<RefreshScreenResolutionDropdown>b__76_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<int>.AddListener()));
            *(0x3B0B04B) = 1;
            x20 = 0x3b0b000;
            L_1F942B4:
            if (this.ScreenResolutionDropdown == 0) goto L_1F945AC;
            if (MEM64(this.ScreenResolutionDropdown + 0x138) == 0) {
                x0 = MEM64(this.ScreenResolutionDropdown + 0x138);
                goto L_1F945AC;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.ScreenResolutionDropdown + 0x138));
            if (this.ScreenResolutionDropdown == 0) {
                x0 = this.ScreenResolutionDropdown;
                goto L_1F945AC;
            }
            TMPro.TMP_Dropdown.ClearOptions(this.ScreenResolutionDropdown);
            if (this.supportedResolutions != 0) {
                x20 = (this + 0x248);
                x22 = this.supportedResolutions;
                x25 = &slot(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
                x26 = &slot(typeof(System.Func<Resolution, bool>));
                goto L_1F943BC;
            }
            t1 = UnityEngine.Screen.get_resolutions();
            if (MEM32(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c) + 0xE0) != 0) {
                x20 = (this + 0x248);
                x21 = t1;
                x25 = &slot(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
                x26 = &slot(typeof(System.Func<Resolution, bool>));
                x8 = typeof(Pixelfactor.IP.UI.OptionsScreen.<>c);
                goto L_1F9431C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
            x20 = (this + 0x248);
            x21 = t1;
            x25 = &slot(typeof(Pixelfactor.IP.UI.OptionsScreen.<>c));
            x26 = &slot(typeof(System.Func<Resolution, bool>));
            x8 = typeof(Pixelfactor.IP.UI.OptionsScreen.<>c);
            L_1F9431C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1F94380;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1F9433C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x25);
            L_1F9433C:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1F945AC;
            System.Func<Resolution, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<RefreshScreenResolutionDropdown>b__76_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_1F94380:
            t2 = System.Linq.Enumerable.Where<Resolution>(x21, x22);
            t3 = System.Linq.Enumerable.ToArray<Resolution>(t2);
            MEM64(x20) = t3;
            IL2CPP_WRITE_BARRIER(x20, t3);
            x22 = MEM64(x20);
            L_1F943BC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x21 = this.ScreenResolutionDropdown;
                goto L_1F943D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x21 = this.ScreenResolutionDropdown;
            L_1F943D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_1F9443C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<Resolution, string>));
                goto L_1F943F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<Resolution, string>));
            L_1F943F8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F945AC;
            System.Func<Resolution, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<RefreshScreenResolutionDropdown>b__76_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x20), x0);
            x23 = x0;
            L_1F9443C:
            t4 = System.Linq.Enumerable.Select<Resolution, object>(x22, x23);
            t5 = System.Linq.Enumerable.ToList<object>(t4);
            if (x21 == 0) {
                x0 = t5;
                goto L_1F945AC;
            }
            TMPro.TMP_Dropdown.AddOptions(x21, t5);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x20 = MEM64(x20);
                goto L_1F94490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x20 = MEM64(x20);
            L_1F94490:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_1F944F0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1F944AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_1F944AC:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1F945AC;
            System.Func<Resolution, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.OptionsScreen.<>c.<RefreshScreenResolutionDropdown>b__76_2()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_1F944F0:
            t6 = System.Linq.Enumerable.FirstOrDefault<Resolution>(x20, x21);
            t7 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<Resolution>(this.supportedResolutions, t6);
            if (this.ScreenResolutionDropdown == 0) {
                x0 = t7;
                goto L_1F945AC;
            }
            TMPro.TMP_Dropdown.SetValueWithoutNotify(this.ScreenResolutionDropdown, t7);
            if (this.ScreenResolutionDropdown == 0) goto L_1F945AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<int>));
            if (x0 == 0) goto L_1F945AC;
            UnityEngine.Events.UnityAction<int>.ctor(x0, this, methodof(Pixelfactor.IP.UI.OptionsScreen.ScreenResolutionDropdownValueChanged()));
            if (MEM64(this.ScreenResolutionDropdown + 0x138) == 0) goto L_1F945AC;
            UnityEngine.Events.UnityEvent<int>.AddListener(MEM64(this.ScreenResolutionDropdown + 0x138), x0); // tail call
            return;
            L_1F945AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94040 Offset: 0x1F94040
        private void RefreshAutoSaveDurationToggle()
        {
            if ((*(0x3B0B04C) & 1) != 0) {
                x19 = this;
                goto L_1F9409C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<TimedAutoSaveOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B04C) = 1;
            L_1F9409C:
            if (this.TimeAutoSaveOptionRoot == 0) {
                x0 = this.TimeAutoSaveOptionRoot;
                goto L_1F941CC;
            }
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(this.TimeAutoSaveOptionRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F941CC;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F941B4;
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = 0;
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<TimedAutoSaveOption>()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0x3b07000;
            x27 = 1;
            x8 = MEM32(t1 + 0x18);
            L_1F940EC:
            if (x23 >= x8) goto L_1F941D0;
            if (MEM64((x19 + x23) + 0x20) == 0) goto L_1F941CC;
            t2 = UnityEngine.Component.GetComponent<object>(MEM64((x19 + x23) + 0x20));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64((x19 + x23) + 0x20);
                x22 = t2;
                goto L_1F94124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64((x19 + x23) + 0x20);
            x22 = t2;
            L_1F94124:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F941A4;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1F941CC;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = MEM32(x22 + 0x18);
                goto L_1F94150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = MEM32(x22 + 0x18);
            L_1F94150:
            if (MEM8(x26 + 0xB16) != 0) goto L_1F94164;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0xB16) = x27;
            L_1F94164:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F94178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F94178:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F941CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F941CC;
            UnityEngine.UI.Toggle.set_isOn(x21, (x22 == MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x28) ? 1 : 0));
            L_1F941A4:
            if ((x23 + 1) < MEM32(x19 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F940EC;
            }
            L_1F941B4:
            return;
            L_1F941CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F941D0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F92984 Offset: 0x1F92984
        private void RefreshDefaultFactionNameLabel()
        {
            if ((*(0x3B0B04D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F929B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B04D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F929B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.DefaultFactionNameLabel;
                goto L_1F929CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.DefaultFactionNameLabel;
            L_1F929CC:
            if (*(0x3B07B16) != 0) goto L_1F929EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F929EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F92A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F92A00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F92A30;
            if (x19 == 0) goto L_1F92A30;
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1F92A30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92AFC Offset: 0x1F92AFC
        private void RefreshDefaultFactionShortNameLabel()
        {
            if ((*(0x3B0B04E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B04E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92B30:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.DefaultFactionShortNameLabel;
                goto L_1F92B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.DefaultFactionShortNameLabel;
            L_1F92B44:
            if (*(0x3B07B16) != 0) goto L_1F92B64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F92B64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F92B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F92B78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F92BA8;
            if (x19 == 0) goto L_1F92BA8;
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1F92BA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92C78 Offset: 0x1F92C78
        private void RefreshDefaultPilotNameLabel()
        {
            if ((*(0x3B0B04F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B04F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92CAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.DefaultPilotNameLabel;
                goto L_1F92CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.DefaultPilotNameLabel;
            L_1F92CC0:
            if (*(0x3B07B16) != 0) goto L_1F92CE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F92CE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F92CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F92CF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F92D24;
            if (x19 == 0) goto L_1F92D24;
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1F92D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92DF0 Offset: 0x1F92DF0
        private void RefreshDefaultPilotTitleLabel()
        {
            if ((*(0x3B0B050) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F92E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B050) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F92E24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.DefaultPilotTitleLabel;
                goto L_1F92E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.DefaultPilotTitleLabel;
            L_1F92E38:
            if (*(0x3B07B16) != 0) goto L_1F92E58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F92E58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F92E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F92E6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F92E9C;
            if (x19 == 0) goto L_1F92E9C;
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1F92E9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F945B0 Offset: 0x1F945B0
        protected override void update()
        {
            if ((*(0x3B0B051) & 1) != 0) {
                x19 = this;
                goto L_1F945E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B051) = 1;
            L_1F945E0:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.resizeUi == 0) goto L_1F946D8;
            t1 = RealTime.get_time();
            if (t1 <= this.reizeUiTime) goto L_1F946D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F94620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F94620:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F94640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F94640:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F94654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F94654:
            if (this.InterfaceSizeSlider == 0) goto L_1F946E8;
            t2 = INDIRECT_CALL(MEM64(MEM64(this.InterfaceSizeSlider) + 0x418))(this.InterfaceSizeSlider, MEM64(MEM64(this.InterfaceSizeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t2;
                goto L_1F946E8;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x274) = (? - f0);
            if (MEM8(x21 + 0xB16) != 0) goto L_1F946A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1F946A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F946B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F946B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F946E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158);
                goto L_1F946E8;
            }
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreens(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158));
            this.resizeUi = 0;
            L_1F946D8:
            return;
            L_1F946E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F946EC Offset: 0x1F946EC
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0B052) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F94720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B052) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F94720:
            Pixelfactor.IP.UI.OptionsScreen.Save(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F94738;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F94738:
            if (*(0x3B07B16) != 0) goto L_1F94758;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F94758:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9476C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9476C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F94794;
            }
            Pixelfactor.IP.Engine.GameController.ApplyAllPlayerPrefs(MEM64(MEM64(x0 + 0xB8) + 0x8));
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
            L_1F94794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94930 Offset: 0x1F94930
        private void CalibrateTiltButton_Activated()
        {
            if ((*(0x3B0B053) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9496C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT("Tilt control is calibrated for current angle" /* string literal */);
            *(0x3B0B053) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9496C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F9497C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F9497C:
            if (*(0x3B07B16) != 0) goto L_1F9499C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F9499C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F949B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F949B0:
            t1 = UnityEngine.Input.get_acceleration();
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t1;
                goto L_1F94A30;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x3E8) = f0;
            if (*(0x3B067FC) != 0) goto L_1F949E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F949E8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F94A30;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Tilt control is calibrated for current angle" /* string literal */, 1, 0, 3, 0, 0x202); // tail call
            return;
            L_1F94A30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94A34 Offset: 0x1F94A34
        private void GraphicsQualitySliderValueChanged(float value)
        {
            Pixelfactor.IP.UI.OptionsScreen.RefreshGraphicsQualityText(this); // tail call
            return;
        }

        // RVA: 0x1F94A38 Offset: 0x1F94A38
        private void InterfaceSizeSlider_ValueChanged(float change)
        {
            this.resizeUi = 1;
            t1 = RealTime.get_time();
            this.reizeUiTime = (t1 + ?);
            return;
        }

        // RVA: 0x1F94A64 Offset: 0x1F94A64
        private void MusicVolumeSlider_ValueChanged(float change)
        {
            if ((*(0x3B0B054) & 1) != 0) {
                x1 = change;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F94AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B054) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F94AA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94AB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94AB8:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F94AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F94AD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F94AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F94AF4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F94B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F94B10:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F94C1C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94B34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94B34:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F94B50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F94B50:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F94B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F94B64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F94C2C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
                goto L_1F94B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
            L_1F94B84:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F94C1C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94BA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94BA8:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F94BC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F94BC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F94BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F94BD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F94C2C;
            if (this.MusicVolumeSlider == 0) {
                x0 = this.MusicVolumeSlider;
                goto L_1F94C2C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.MusicVolumeSlider) + 0x418))(this.MusicVolumeSlider, MEM64(MEM64(this.MusicVolumeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0) == 0) {
                x0 = t3;
                goto L_1F94C2C;
            }
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.set_Volume(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0), 0); // tail call
            return;
            L_1F94C1C:
            return;
            L_1F94C2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94C30 Offset: 0x1F94C30
        private void CameraDragRotationSensitivitySliderValueChanged(float change)
        {
            if ((*(0x3B0B055) & 1) != 0) {
                x1 = change;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F94C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B055) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F94C74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94C84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94C84:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F94CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F94CA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F94CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F94CC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F94CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F94CDC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F94D5C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94D00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94D00:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F94D1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F94D1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F94D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F94D30:
            if (this.CameraDragRotationSensitivitySlider == 0) goto L_1F94D6C;
            t2 = INDIRECT_CALL(MEM64(MEM64(this.CameraDragRotationSensitivitySlider) + 0x418))(this.CameraDragRotationSensitivitySlider, MEM64(MEM64(this.CameraDragRotationSensitivitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t2;
                goto L_1F94D6C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98) = f0;
            L_1F94D5C:
            return;
            L_1F94D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94D70 Offset: 0x1F94D70
        private void MasterVolumeSlider_ValueChanged(float change)
        {
            if (this.MasterVolumeSlider == 0) {
                x0 = this.MasterVolumeSlider;
                x1 = change;
                goto L_1F94D98;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.MasterVolumeSlider) + 0x418))(this.MasterVolumeSlider, MEM64(MEM64(this.MasterVolumeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            UnityEngine.AudioListener.set_volume(0); // tail call
            return;
            L_1F94D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94D9C Offset: 0x1F94D9C
        private void TiltSensitivitySlider_ValueChanged(float change)
        {
            if ((*(0x3B0B056) & 1) != 0) {
                x1 = change;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F94DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B056) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F94DE0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94DF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94DF0:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F94E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F94E10:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F94E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F94E2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F94E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F94E48:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F94EDC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94E6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94E6C:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F94E88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F94E88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F94E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F94E9C:
            if (this.TiltSensitivitySlider == 0) goto L_1F94EEC;
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TiltSensitivitySlider) + 0x418))(this.TiltSensitivitySlider, MEM64(MEM64(this.TiltSensitivitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t2;
                goto L_1F94EEC;
            }
            Pixelfactor.IP.Engine.GameController.set_TiltSensitivityNorm(MEM64(MEM64(x0 + 0xB8) + 0x8), 0); // tail call
            return;
            L_1F94EDC:
            return;
            L_1F94EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94EF0 Offset: 0x1F94EF0
        private void TouchTurnSensitivitySlider_ValueChanged(float change)
        {
            if ((*(0x3B0B057) & 1) != 0) {
                x1 = change;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F94F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B057) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F94F34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94F44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94F44:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F94F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F94F64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F94F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F94F80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F94F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F94F9C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95038;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F94FC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F94FC0:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F94FDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F94FDC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F94FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F94FF0:
            if (this.TouchTurnSensitivitySlider == 0) goto L_1F95048;
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TouchTurnSensitivitySlider) + 0x418))(this.TouchTurnSensitivitySlider, MEM64(MEM64(this.TouchTurnSensitivitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t2;
                goto L_1F95048;
            }
            Pixelfactor.IP.Engine.GameController.set_TouchTurnRadiusNorm(MEM64(MEM64(x0 + 0xB8) + 0x8), 0); // tail call
            return;
            L_1F95038:
            return;
            L_1F95048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9504C Offset: 0x1F9504C
        private void AutoCloseInGameMenuToggleValueChanged(bool value)
        {
            if ((*(0x3B0B058) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B058) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95090:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F950A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F950A0:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F950C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F950C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F950DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F950DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F950F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F950F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95160;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F9511C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F9511C:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95138;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95138:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F9514C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F9514C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95170;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x300) = (value & 1);
            L_1F95160:
            return;
            L_1F95170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95174 Offset: 0x1F95174
        private void ButtonSoundsToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0B059) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F951B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B059) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F951B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F951C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F951C8:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F951E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F951E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F95204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F95204:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F95220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F95220:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95288;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95244;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95244:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95260;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95260:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F95274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F95274:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95298;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340) = (value & 1);
            L_1F95288:
            return;
            L_1F95298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9529C Offset: 0x1F9529C
        private void MissileLockSoundToggleValueChanged(bool value)
        {
            if ((*(0x3B0B05A) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F952E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B05A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F952E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F952F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F952F0:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F95310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F95310:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9532C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9532C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F95348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F95348:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F953B8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F9536C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F9536C:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95388;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95388:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F9539C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F9539C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F953C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F953C8;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2B) = (value & 1);
            L_1F953B8:
            return;
            L_1F953C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F953CC Offset: 0x1F953CC
        private void LightingFXToggleValueChanged(bool value)
        {
            if ((*(0x3B0B05B) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B05B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95410:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95420;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95420:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F95440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F95440:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9545C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9545C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F95478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F95478:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F954E0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F9549C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F9549C:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F954B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F954B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F954CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F954CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F954F0;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x391) = (value & 1);
            L_1F954E0:
            return;
            L_1F954F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F954F4 Offset: 0x1F954F4
        private void SpaceFogEnabledToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0B05C) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B05C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95538:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95548;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95548:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F95568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F95568:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F95584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F95584:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F955A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F955A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95608;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F955C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F955C4:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F955E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F955E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F955F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F955F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95618;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x390) = (value & 1);
            L_1F95608:
            return;
            L_1F95618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9561C Offset: 0x1F9561C
        private void RenderCloakedShipOutlinesEnabledToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0B05D) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B05D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95660:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95670;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95670:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F95690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F95690:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F956AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F956AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F956C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F956C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95730;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F956EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F956EC:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95708;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95708:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F9571C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F9571C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95740;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x3CC) = (value & 1);
            L_1F95730:
            return;
            L_1F95740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95744 Offset: 0x1F95744
        private void WormholeAnimationToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0B05E) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B05E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95788:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95798;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95798:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F957B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F957B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F957D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F957D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F957F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F957F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95860;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95814;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95814:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95830;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95830:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F95844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F95844:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95870;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F95870;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1D) = (value & 1);
            L_1F95860:
            return;
            L_1F95870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95874 Offset: 0x1F95874
        private void Video_RunInBackgroundToggleValueChanged(bool value)
        {
            if ((*(0x3B0B05F) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F958B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B05F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F958B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F958C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F958C4:
            if (*(0x3B07B16) != 0) goto L_1F958E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F958E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F95900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F95900:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F9591C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F9591C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95944;
            UnityEngine.Application.set_runInBackground((value & 1)); // tail call
            return;
            L_1F95944:
            return;
        }

        // RVA: 0x1F95950 Offset: 0x1F95950
        private void AutoTargetHostilesToggleValueChanged(bool value)
        {
            if ((*(0x3B0B060) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B060) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95994:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F959A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F959A4:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F959C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F959C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F959E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F959E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F959FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F959FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95A64;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95A20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95A20:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95A3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95A3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F95A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F95A50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95A74;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x360) = (value & 1);
            L_1F95A64:
            return;
            L_1F95A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95A78 Offset: 0x1F95A78
        private void PreferRespawnOnDeathToggleValueChanged(bool value)
        {
            if ((*(0x3B0B061) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B061) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95ABC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95ACC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95ACC:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F95AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F95AEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F95B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F95B08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F95B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F95B24:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95B8C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95B48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95B48:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95B64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95B64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F95B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F95B78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95B9C;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x441) = (value & 1);
            L_1F95B8C:
            return;
            L_1F95B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95BA0 Offset: 0x1F95BA0
        private void PreferCameraToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0B062) & 1) != 0) {
                x1 = value;
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B062) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95BE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95BF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95BF4:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F95C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F95C14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F95C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F95C30:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F95C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F95C4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F95CB4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F95C70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F95C70:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F95C8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F95C8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F95CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F95CA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95CC4;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x350) = (value & 1);
            L_1F95CB4:
            return;
            L_1F95CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95CC8 Offset: 0x1F95CC8
        private void TiltControlToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0B063) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B063) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95CFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F95D0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F95D0C:
            if (*(0x3B07B16) != 0) goto L_1F95D2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F95D2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F95D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F95D40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95D60;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x400) = (value & 1);
            return;
            L_1F95D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95D64 Offset: 0x1F95D64
        private void ForceTouchControlEnabledToggle_ValueChanged(bool value)
        {
            if ((*(0x3B0B064) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B064) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95D98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F95DA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F95DA8:
            if (*(0x3B07B16) != 0) goto L_1F95DC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F95DC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F95DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F95DDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95DFC;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x401) = (value & 1);
            return;
            L_1F95DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95E00 Offset: 0x1F95E00
        private void AutoSaveOnDockingToggleValueChanged(bool value)
        {
            if ((*(0x3B0B065) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B065) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95E34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F95E44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F95E44:
            if (*(0x3B07B16) != 0) goto L_1F95E64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F95E64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F95E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F95E78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95EA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F95EA0;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x38) = (value & 1);
            return;
            L_1F95EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95EA4 Offset: 0x1F95EA4
        private void AutoSaveOnWormholeExitToggleValueChanged(bool value)
        {
            if ((*(0x3B0B066) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B066) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95ED8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F95EE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F95EE8:
            if (*(0x3B07B16) != 0) goto L_1F95F08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F95F08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F95F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F95F1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95F44;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F95F44;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x48) = (value & 1);
            return;
            L_1F95F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95F48 Offset: 0x1F95F48
        private void AutoSaveAfterDurationToggleValueChanged(bool value)
        {
            if ((*(0x3B0B067) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = value;
                goto L_1F95F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B067) = 1;
            L_1F95F74:
            if ((value & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F95F84;
            }
            Pixelfactor.IP.UI.OptionsScreen.ResetEngineTimeOfLastAutoSave(x0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F95F84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F95F94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F95F94:
            if (*(0x3B07B16) != 0) goto L_1F95FB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F95FB4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F95FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F95FC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F95FF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F95FF0;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x18) = (value & 1);
            return;
            L_1F95FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96184 Offset: 0x1F96184
        private void AutoHideShieldsToggleValueChanged(bool value)
        {
            if ((*(0x3B0B068) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F961B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B068) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F961B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F961C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F961C8:
            if (*(0x3B07B16) != 0) goto L_1F961E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F961E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F961FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F961FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F96224;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F96224;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x18) = (value & 1);
            return;
            L_1F96224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96228 Offset: 0x1F96228
        private void ShowPointDefenceTurretsToggleValueChanged(bool value)
        {
            if ((*(0x3B0B069) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9625C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B069) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9625C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F9626C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F9626C:
            if (*(0x3B07B16) != 0) goto L_1F9628C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F9628C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F962A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F962A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F962C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F962C8;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1A) = (value & 1);
            return;
            L_1F962C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F962CC Offset: 0x1F962CC
        private void ScreenSpaceShieldsToggleValueChanged(bool value)
        {
            if ((*(0x3B0B06A) & 1) != 0) {
                x1 = value;
                x19 = value;
                goto L_1F962F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B06A) = 1;
            L_1F962F8:
            if ((value & 1) == 0) goto L_1F96364;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F96314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F96314:
            if (*(0x3B07B16) != 0) goto L_1F96334;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F96334:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F96348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F96348:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F96370;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F96370;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x19) = 1;
            L_1F96364:
            return;
            L_1F96370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96374 Offset: 0x1F96374
        private void General_AllowFireAtNeutralToggleValueChanged(bool value)
        {
            if ((*(0x3B0B06B) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F963A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B06B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F963A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F963B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F963B8:
            if (*(0x3B07B16) != 0) goto L_1F963D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F963D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F963EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F963EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F96414;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F96414;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1B) = (value & 1);
            return;
            L_1F96414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96418 Offset: 0x1F96418
        private void General_General_AllowFireAtAlliedChanged(bool value)
        {
            if ((*(0x3B0B06C) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9644C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B06C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9644C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F9645C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F9645C:
            if (*(0x3B07B16) != 0) goto L_1F9647C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F9647C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F96490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F96490:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F964B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F964B8;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1C) = (value & 1);
            return;
            L_1F964B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F964BC Offset: 0x1F964BC
        private void General_ReceiveDistressCallsChanged(bool value)
        {
            if ((*(0x3B0B06D) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F964F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B06D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F964F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F96500;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F96500:
            if (*(0x3B07B16) != 0) goto L_1F96520;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F96520:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F96534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F96534:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9655C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F9655C;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x20) = (value & 1);
            return;
            L_1F9655C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96560 Offset: 0x1F96560
        private void WorldSpaceShieldsToggleValueChanged(bool value)
        {
            if ((*(0x3B0B06E) & 1) != 0) {
                x1 = value;
                x19 = value;
                goto L_1F9658C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B06E) = 1;
            L_1F9658C:
            if ((value & 1) == 0) goto L_1F965F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F965A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F965A8:
            if (*(0x3B07B16) != 0) goto L_1F965C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F965C8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F965DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F965DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F96600;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F96600;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x19) = 0;
            L_1F965F4:
            return;
            L_1F96600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F95FF4 Offset: 0x1F95FF4
        private void ResetEngineTimeOfLastAutoSave()
        {
            if ((*(0x3B0B06F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F96040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B06F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F96040:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F96050;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F96050:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F96070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F96070:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9608C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9608C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F960A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F960A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F96170;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F960CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F960CC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F960E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F960E8:
            if (MEM32(MEM64(x19) + 0xE0) == 0) {
                x0 = MEM64(x19);
                goto L_1F96100;
            }
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            goto L_1F9612C;
            L_1F96100:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x21 + 0x7FB) != 0) {
                x0 = MEM64(x19);
                x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
                goto L_1F9612C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            L_1F9612C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F9613C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1F9613C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F96180;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            if (x20 == 0) goto L_1F96180;
            MEM64(x20 + 0x1D0) = 0;
            L_1F96170:
            return;
            L_1F96180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96604 Offset: 0x1F96604
        private void TimedAutoSaveOptionValueChanged(bool toggleValue, int minutes)
        {
            if ((*(0x3B0B070) & 1) != 0) {
                x0 = this;
                x1 = toggleValue;
                x19 = minutes;
                x2 = minutes;
                x20 = toggleValue;
                goto L_1F96634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B070) = 1;
            L_1F96634:
            Pixelfactor.IP.UI.OptionsScreen.ResetEngineTimeOfLastAutoSave(x0);
            if ((toggleValue & 1) == 0) goto L_1F966A0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F96654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F96654:
            if (*(0x3B07B16) != 0) goto L_1F96674;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F96674:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F96688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F96688:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F966AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1F966AC;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x28) = minutes;
            L_1F966A0:
            return;
            L_1F966AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F94798 Offset: 0x1F94798
        private void Save()
        {
            if ((*(0x3B0B071) & 1) != 0) {
                x19 = this;
                goto L_1F947E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT("Saving Options..." /* string literal */);
            *(0x3B0B071) = 1;
            L_1F947E0:
            if (this.GraphicsQualitySlider == 0) {
                x0 = this.GraphicsQualitySlider;
                goto L_1F9492C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.GraphicsQualitySlider) + 0x418))(this.GraphicsQualitySlider, MEM64(MEM64(this.GraphicsQualitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            UnityEngine.QualitySettings.SetQualityLevel((f0 == 0x7f800000 ? -0x80000000 : ((int)(f0))), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F94834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F94834:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F94854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F94854:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F94868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F94868:
            if (this.GraphicsQualitySlider == 0) goto L_1F9492C;
            t2 = INDIRECT_CALL(MEM64(MEM64(this.GraphicsQualitySlider) + 0x418))(this.GraphicsQualitySlider, MEM64(MEM64(this.GraphicsQualitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t2;
                goto L_1F9492C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xE8) = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Saving Options..." /* string literal */);
                goto L_1F948CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Saving Options..." /* string literal */);
            L_1F948CC:
            UnityEngine.Debug.Log(MEM64(x22), this);
            if (MEM8(x21 + 0xB16) != 0) goto L_1F948F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1F948F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9490C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9490C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F9492C;
            }
            Pixelfactor.IP.Engine.GameController.SavePlayerPrefs(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            return;
            L_1F9492C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F966B0 Offset: 0x1F966B0
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
