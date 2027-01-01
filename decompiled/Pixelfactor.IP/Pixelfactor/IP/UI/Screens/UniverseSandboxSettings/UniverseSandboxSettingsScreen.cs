// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseSandboxSettings
// TypeDefIndex: 375
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseSandboxSettings
{
    public class UniverseSandboxSettingsScreen : ScreenBase
    {
        // ---- Fields ----
        public int MaxWormholesMinValue; // 0xA8
        public int MaxWormholesMaxValue; // 0xAC
        public float SectorSizeLowerValue; // 0xB0
        public float SectorSizeUpperValue; // 0xB4
        public ScenarioInfo SandboxScenarioInfo; // 0xB8
        public Button NextButton; // 0xC0
        public Button PreviewButton; // 0xC8
        public Slider NumSectorsSlider; // 0xD0
        public Slider SnakinessSlider; // 0xD8
        public Slider MinSectorSizeSlider; // 0xE0
        public Slider MaxSectorSizeSlider; // 0xE8
        public Slider MaxWormholesSlider; // 0xF0
        public Slider AsteroidDustCloudsSlider; // 0xF8
        public Toggle DiscoverAllSectorsToggle; // 0x100
        public Toggle DiscoverEverythingToggle; // 0x108
        public Toggle FactionSeedingToggle; // 0x110
        public Toggle BanditFactionSeedingToggle; // 0x118
        public Toggle FreelancerSeedingToggle; // 0x120
        public Toggle FactionSpawningToggle; // 0x128
        public Toggle RespawnOnDeathToggle; // 0x130
        public Toggle AllowTeleportingToggle; // 0x138
        public Toggle PermadeathToggle; // 0x140
        public Toggle AsteroidRespawningToggle; // 0x148
        public Slider AsteroidRespawnTimeSlider; // 0x150
        public Toggle SuperChargedBanditsToggle; // 0x158
        public Slider FactionSeedingBanditPowerSlider; // 0x160
        public Slider FactionSeedingNonBanditPowerSlider; // 0x168
        public Slider FactionSeedingMinEmpireFactionsSlider; // 0x170
        public Slider FactionSeedingMaxEmpireFactionsSlider; // 0x178
        public Slider FactionSeedingMinEmpireExpansionSlider; // 0x180
        public Slider FactionSeedingMaxEmpireExpansionSlider; // 0x188
        public Slider FactionSeedingCargoVolumeSlider; // 0x190
        public Toggle GroupEmpireFactionsToggle; // 0x198
        public Text SectorCountLabel; // 0x1A0
        public Text MaxWormholesLabel; // 0x1A8
        private WorldBlueprint worldBlueprint; // 0x1B0
        private WorldSeedSettings seedSettings; // 0x1B8
        public Button GenerationSeedButton; // 0x1C0
        public Button RestoreDefaultsButton; // 0x1C8

        // ---- Methods ----

        // RVA: 0x21780A4 Offset: 0x21780A4
        protected override void awake()
        {
            if ((*(0x3B0C103) & 1) != 0) {
                x19 = this;
                goto L_2178110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.GenerationSeedButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.Next()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.Preview()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RestoreDefaultsButtonClick()));
            *(0x3B0C103) = 1;
            L_2178110:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.NextButton == 0) goto L_21782A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21782A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.Next()));
            if (MEM64(this.NextButton + 0xF8) == 0) goto L_21782A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NextButton + 0xF8), x0);
            if (this.PreviewButton == 0) goto L_21782A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21782A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.Preview()));
            if (MEM64(this.PreviewButton + 0xF8) == 0) goto L_21782A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PreviewButton + 0xF8), x0);
            if (this.GenerationSeedButton == 0) goto L_21782A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21782A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.GenerationSeedButtonClick()));
            if (MEM64(this.GenerationSeedButton + 0xF8) == 0) goto L_21782A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.GenerationSeedButton + 0xF8), x0);
            t1 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.CreateSeedSettings(this);
            this.seedSettings = t1;
            IL2CPP_WRITE_BARRIER((this + 0x1b8), t1);
            if (this.seedSettings == 0) {
                x0 = this.seedSettings;
                goto L_21782A4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.seedSettings);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_2178244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_2178244:
            UnityEngine.Object.DontDestroyOnLoad(x20);
            if (this.RestoreDefaultsButton == 0) goto L_21782A4;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21782A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RestoreDefaultsButtonClick()));
            if (MEM64(this.RestoreDefaultsButton + 0xF8) == 0) goto L_21782A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RestoreDefaultsButton + 0xF8), x0); // tail call
            return;
            L_21782A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217837C Offset: 0x217837C
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0C104) & 1) != 0) {
                x19 = this;
                goto L_21783A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C104) = 1;
            L_21783A8:
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this);
            if ((t1 & 1) == 0) goto L_2178424;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.seedSettings;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21783D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.seedSettings;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21783D4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_217841C;
            if (this.seedSettings == 0) {
                x0 = this.seedSettings;
                goto L_2178434;
            }
            t3 = UnityEngine.Component.get_gameObject(this.seedSettings);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_2178410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_2178410:
            UnityEngine.Object.Destroy(x19);
            L_217841C:
            x0 = 1;
            goto L_2178428;
            L_2178424:
            x0 = 0;
            L_2178428:
            return x0;
            L_2178434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2178438 Offset: 0x2178438
        protected override void start()
        {
            if ((*(0x3B0C105) & 1) != 0) {
                x19 = this;
                goto L_2178538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.MaxSectorSizeSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.MaxWormholesSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.MinSectorSizeSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.NumSectorsSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.SnakinessSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_5()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_6()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_7()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_8()));
            *(0x3B0C105) = 1;
            L_2178538:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitAllInputs(this);
            if (this.NumSectorsSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.NumSectorsSliderValueChanged()));
            if (MEM64(this.NumSectorsSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.NumSectorsSlider + 0x120), x0);
            if (this.SnakinessSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.SnakinessSliderValueChanged()));
            if (MEM64(this.SnakinessSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.SnakinessSlider + 0x120), x0);
            if (this.MaxWormholesSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.MaxWormholesSliderValueChanged()));
            if (MEM64(this.MaxWormholesSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MaxWormholesSlider + 0x120), x0);
            if (this.MinSectorSizeSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.MinSectorSizeSliderValueChanged()));
            if (MEM64(this.MinSectorSizeSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MinSectorSizeSlider + 0x120), x0);
            if (this.MaxSectorSizeSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.MaxSectorSizeSliderValueChanged()));
            if (MEM64(this.MaxSectorSizeSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.MaxSectorSizeSlider + 0x120), x0);
            if (this.FactionSeedingToggle == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_0()));
            if (MEM64(this.FactionSeedingToggle + 0x110) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.FactionSeedingToggle + 0x110), x0);
            if (this.BanditFactionSeedingToggle == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_1()));
            if (MEM64(this.BanditFactionSeedingToggle + 0x110) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.BanditFactionSeedingToggle + 0x110), x0);
            if (this.DiscoverEverythingToggle == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_2()));
            if (MEM64(this.DiscoverEverythingToggle + 0x110) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.DiscoverEverythingToggle + 0x110), x0);
            if (this.PermadeathToggle == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_3()));
            if (MEM64(this.PermadeathToggle + 0x110) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PermadeathToggle + 0x110), x0);
            if (this.AsteroidRespawningToggle == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_4()));
            if (MEM64(this.AsteroidRespawningToggle + 0x110) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AsteroidRespawningToggle + 0x110), x0);
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_5()));
            if (MEM64(this.FactionSeedingMinEmpireExpansionSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.FactionSeedingMinEmpireExpansionSlider + 0x120), x0);
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_6()));
            if (MEM64(this.FactionSeedingMaxEmpireExpansionSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.FactionSeedingMaxEmpireExpansionSlider + 0x120), x0);
            if (this.FactionSeedingMinEmpireFactionsSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_7()));
            if (MEM64(this.FactionSeedingMinEmpireFactionsSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.FactionSeedingMinEmpireFactionsSlider + 0x120), x0);
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) goto L_21789A0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21789A0;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.<start>b__41_8()));
            if (MEM64(this.FactionSeedingMaxEmpireFactionsSlider + 0x120) == 0) goto L_21789A0;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.FactionSeedingMaxEmpireFactionsSlider + 0x120), x0);
            if (this.worldBlueprint != 0) goto L_217898C;
            if (this.seedSettings == 0) goto L_21789A0;
            t1 = UnityEngine.Random.Range(1, 0xf);
            if (MEM64(this.seedSettings + 0x68) == 0) {
                x0 = t1;
                goto L_21789A0;
            }
            MEM32(MEM64(this.seedSettings + 0x68) + 0x28) = t1;
            L_217898C:
            return;
            L_21789A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2178CB0 Offset: 0x2178CB0
        private void RefreshRespawnOnDeathToggleActive()
        {
            if (this.RespawnOnDeathToggle == 0) {
                x0 = this.RespawnOnDeathToggle;
                goto L_2178CEC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RespawnOnDeathToggle);
            if (this.PermadeathToggle == 0) {
                x0 = t1;
                goto L_2178CEC;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2178CEC;
            }
            UnityEngine.GameObject.SetActive(t1, (MEM8(this.PermadeathToggle + 0x118) == 0 ? 1 : 0)); // tail call
            return;
            L_2178CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2178CF0 Offset: 0x2178CF0
        private void RefreshAsteroidRespawnTimeSliderActive()
        {
            if (this.AsteroidRespawnTimeSlider == 0) {
                x0 = this.AsteroidRespawnTimeSlider;
                goto L_2178D24;
            }
            t1 = UnityEngine.Component.get_gameObject(this.AsteroidRespawnTimeSlider);
            if (this.AsteroidRespawningToggle == 0) {
                x0 = t1;
                goto L_2178D24;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2178D24;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(this.AsteroidRespawningToggle + 0x118)); // tail call
            return;
            L_2178D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2178D28 Offset: 0x2178D28
        private void RefreshFactionSeedingBanditPowerSliderVisible()
        {
            if (this.FactionSeedingBanditPowerSlider == 0) {
                x0 = this.FactionSeedingBanditPowerSlider;
                goto L_2178D5C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.FactionSeedingBanditPowerSlider);
            if (this.BanditFactionSeedingToggle == 0) {
                x0 = t1;
                goto L_2178D5C;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2178D5C;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(this.BanditFactionSeedingToggle + 0x118)); // tail call
            return;
            L_2178D5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2178D60 Offset: 0x2178D60
        private void RefreshBanditSuperChargeToggleVisible()
        {
            if (this.SuperChargedBanditsToggle == 0) {
                x0 = this.SuperChargedBanditsToggle;
                goto L_2178D94;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SuperChargedBanditsToggle);
            if (this.BanditFactionSeedingToggle == 0) {
                x0 = t1;
                goto L_2178D94;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2178D94;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(this.BanditFactionSeedingToggle + 0x118)); // tail call
            return;
            L_2178D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2178D98 Offset: 0x2178D98
        private void RefreshFactionSeedingDependents()
        {
            if (this.FactionSeedingNonBanditPowerSlider == 0) {
                x0 = this.FactionSeedingNonBanditPowerSlider;
                goto L_2178EE8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.FactionSeedingNonBanditPowerSlider);
            if (this.FactionSeedingToggle == 0) {
                x0 = t1;
                goto L_2178EE8;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2178EE8;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(this.FactionSeedingToggle + 0x118));
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireExpansionSlider;
                goto L_2178EE8;
            }
            t2 = UnityEngine.Component.get_gameObject(this.FactionSeedingMaxEmpireExpansionSlider);
            if (this.FactionSeedingToggle == 0) {
                x0 = t2;
                goto L_2178EE8;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_2178EE8;
            }
            UnityEngine.GameObject.SetActive(t2, MEM8(this.FactionSeedingToggle + 0x118));
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMinEmpireExpansionSlider;
                goto L_2178EE8;
            }
            t3 = UnityEngine.Component.get_gameObject(this.FactionSeedingMinEmpireExpansionSlider);
            if (this.FactionSeedingToggle == 0) {
                x0 = t3;
                goto L_2178EE8;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_2178EE8;
            }
            UnityEngine.GameObject.SetActive(t3, MEM8(this.FactionSeedingToggle + 0x118));
            if (this.FactionSeedingMinEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMinEmpireFactionsSlider;
                goto L_2178EE8;
            }
            t4 = UnityEngine.Component.get_gameObject(this.FactionSeedingMinEmpireFactionsSlider);
            if (this.FactionSeedingToggle == 0) {
                x0 = t4;
                goto L_2178EE8;
            }
            if (t4 == 0) {
                x0 = t4;
                goto L_2178EE8;
            }
            UnityEngine.GameObject.SetActive(t4, MEM8(this.FactionSeedingToggle + 0x118));
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireFactionsSlider;
                goto L_2178EE8;
            }
            t5 = UnityEngine.Component.get_gameObject(this.FactionSeedingMaxEmpireFactionsSlider);
            if (this.FactionSeedingToggle == 0) {
                x0 = t5;
                goto L_2178EE8;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_2178EE8;
            }
            UnityEngine.GameObject.SetActive(t5, MEM8(this.FactionSeedingToggle + 0x118));
            if (this.GroupEmpireFactionsToggle == 0) {
                x0 = this.GroupEmpireFactionsToggle;
                goto L_2178EE8;
            }
            t6 = UnityEngine.Component.get_gameObject(this.GroupEmpireFactionsToggle);
            if (this.FactionSeedingToggle == 0) {
                x0 = t6;
                goto L_2178EE8;
            }
            if (t6 == 0) {
                x0 = t6;
                goto L_2178EE8;
            }
            UnityEngine.GameObject.SetActive(t6, MEM8(this.FactionSeedingToggle + 0x118));
            if (this.FreelancerSeedingToggle == 0) {
                x0 = this.FreelancerSeedingToggle;
                goto L_2178EE8;
            }
            t7 = UnityEngine.Component.get_gameObject(this.FreelancerSeedingToggle);
            if (this.FactionSeedingToggle == 0) {
                x0 = t7;
                goto L_2178EE8;
            }
            if (t7 == 0) {
                x0 = t7;
                goto L_2178EE8;
            }
            UnityEngine.GameObject.SetActive(t7, MEM8(this.FactionSeedingToggle + 0x118));
            if (this.FactionSeedingToggle == 0) goto L_2178EE8;
            if (MEM8(this.FactionSeedingToggle + 0x118) == 0) {
                x19 = this;
                goto L_2178ED0;
            }
            return;
            L_2178ED0:
            if (this.FreelancerSeedingToggle == 0) {
                x0 = this.FreelancerSeedingToggle;
                goto L_2178EE8;
            }
            UnityEngine.UI.Toggle.set_isOn(this.FreelancerSeedingToggle, 0); // tail call
            return;
            L_2178EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21789A4 Offset: 0x21789A4
        private void InitAllInputs()
        {
            if ((*(0x3B0C106) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21789DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C106) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21789DC:
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitSectorCountSlider(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitIntelCheckboxes(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitFactionSeedingOptions(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FactionSpawningToggle;
                goto L_2178A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FactionSpawningToggle;
            L_2178A08:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_2178A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_2178A28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2178A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2178A3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2178CAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2178CAC;
            if (x20 == 0) goto L_2178CAC;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x128));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.AllowTeleportingToggle;
                goto L_2178A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.AllowTeleportingToggle;
            L_2178A84:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2178A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2178A98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2178CAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2178CAC;
            if (x20 == 0) goto L_2178CAC;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x12B));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.RespawnOnDeathToggle;
                goto L_2178AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.RespawnOnDeathToggle;
            L_2178AE0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2178AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2178AF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2178CAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2178CAC;
            if (x20 == 0) goto L_2178CAC;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x129));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.PermadeathToggle;
                goto L_2178B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.PermadeathToggle;
            L_2178B3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2178B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2178B50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2178CAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2178CAC;
            if (x20 == 0) goto L_2178CAC;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x12A));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.AsteroidRespawningToggle;
                goto L_2178B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.AsteroidRespawningToggle;
            L_2178B98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2178BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2178BAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2178CAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2178CAC;
            if (x20 == 0) goto L_2178CAC;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x12C));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.SuperChargedBanditsToggle;
                goto L_2178BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.SuperChargedBanditsToggle;
            L_2178BF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2178C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2178C08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2178CAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2178CAC;
            if (x20 == 0) goto L_2178CAC;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x134));
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitAsteroidRespawnTimeSlider(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitSnakinessSlider(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitMaxWormholesSlider(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitMinSectorSizeSlider(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitMaxSectorSizeSlider(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitAsteroidDustCloudsSlider(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshSectorCountLabel(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshMaxWormholesLabel(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshFactionSeedingBanditPowerSliderVisible(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshBanditSuperChargeToggleVisible(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshFactionSeedingDependents(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshRespawnOnDeathToggleActive(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshAsteroidRespawnTimeSliderActive(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshDiscoverSectorsToggleActive(this); // tail call
            return;
            L_2178CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179BCC Offset: 0x2179BCC
        private void RefreshDiscoverSectorsToggleActive()
        {
            if (this.DiscoverAllSectorsToggle == 0) {
                x0 = this.DiscoverAllSectorsToggle;
                goto L_2179C08;
            }
            t1 = UnityEngine.Component.get_gameObject(this.DiscoverAllSectorsToggle);
            if (this.DiscoverEverythingToggle == 0) {
                x0 = t1;
                goto L_2179C08;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2179C08;
            }
            UnityEngine.GameObject.SetActive(t1, (MEM8(this.DiscoverEverythingToggle + 0x118) == 0 ? 1 : 0)); // tail call
            return;
            L_2179C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179C0C Offset: 0x2179C0C
        private void RestoreDefaultsButtonClick()
        {
            if ((*(0x3B0C107) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2179C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C107) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2179C40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2179C50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2179C50:
            if (*(0x3B07B16) != 0) goto L_2179C70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2179C70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2179C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2179C84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2179CA8;
            }
            Pixelfactor.IP.Engine.GameController.ResetSandboxPlayerSettings(MEM64(MEM64(x0 + 0xB8) + 0x8));
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.InitAllInputs(this); // tail call
            return;
            L_2179CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179CAC Offset: 0x2179CAC
        public void Next()
        {
            if ((*(0x3B0C108) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2179CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C108) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2179CE0:
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.PopulateSeedSettings(this, this.seedSettings);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2179CFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2179CFC:
            if (*(0x3B07B16) != 0) goto L_2179D1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2179D1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2179D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2179D30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2179DA0;
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x138) = this.worldBlueprint;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x138), this.worldBlueprint);
            if (*(0x3B067FC) != 0) goto L_2179D6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2179D6C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2179DA0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUniverseGameTypeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.SandboxScenarioInfo, this.seedSettings); // tail call
            return;
            L_2179DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179DA4 Offset: 0x2179DA4
        private void PopulateSeedSettings(WorldSeedSettings seedSettings)
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.GetCurrentSectorCountSetting(this);
            if (seedSettings == 0) {
                x0 = t1;
                goto L_217A25C;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_217A25C;
            }
            if (MEM64(seedSettings + 0x68) == 0) {
                x0 = t1;
                goto L_217A25C;
            }
            MEM64(MEM64(seedSettings + 0x68) + 0x30) = MEM64(t1 + 0x20);
            t2 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.GetCurrentMaxWormholesSetting(this);
            MEM32(MEM64(seedSettings + 0x68) + 0x44) = t2;
            if (this.SnakinessSlider == 0) {
                x0 = this.SnakinessSlider;
                goto L_217A25C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.SnakinessSlider) + 0x418))(this.SnakinessSlider, MEM64(MEM64(this.SnakinessSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0x68) == 0) {
                x0 = t3;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0x68) + 0x38) = f0;
            if (this.MinSectorSizeSlider == 0) {
                x0 = this.MinSectorSizeSlider;
                goto L_217A25C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.MinSectorSizeSlider) + 0x418))(this.MinSectorSizeSlider, MEM64(MEM64(this.MinSectorSizeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0x68) == 0) {
                x0 = t4;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0x68) + 0x3C) = (this.SectorSizeLowerValue + ((this.SectorSizeUpperValue - this.SectorSizeLowerValue) * (f0 >= 0 ? min(f0, ?) : 0)));
            if (this.MaxSectorSizeSlider == 0) {
                x0 = this.MaxSectorSizeSlider;
                goto L_217A25C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.MaxSectorSizeSlider) + 0x418))(this.MaxSectorSizeSlider, MEM64(MEM64(this.MaxSectorSizeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0x68) == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0x68) + 0x40) = (this.SectorSizeLowerValue + ((this.SectorSizeUpperValue - this.SectorSizeLowerValue) * (f0 >= 0 ? min(f0, ?) : 0)));
            if (this.DiscoverAllSectorsToggle == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            if (MEM64(seedSettings + 0x60) == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            MEM8(MEM64(seedSettings + 0x60) + 0x18) = MEM8(this.DiscoverAllSectorsToggle + 0x118);
            if (this.DiscoverEverythingToggle == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            MEM8(MEM64(seedSettings + 0x60) + 0x19) = MEM8(this.DiscoverEverythingToggle + 0x118);
            if (this.FactionSeedingToggle == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            if (MEM64(seedSettings + 0xA8) == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            MEM8(MEM64(seedSettings + 0xA8) + 0x18) = MEM8(this.FactionSeedingToggle + 0x118);
            if (this.BanditFactionSeedingToggle == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            MEM8(MEM64(seedSettings + 0xA8) + 0x19) = MEM8(this.BanditFactionSeedingToggle + 0x118);
            if (this.FreelancerSeedingToggle == 0) {
                x0 = t5;
                goto L_217A25C;
            }
            MEM8(MEM64(seedSettings + 0xA8) + 0x1A) = MEM8(this.FreelancerSeedingToggle + 0x118);
            if (this.FactionSeedingBanditPowerSlider == 0) {
                x0 = this.FactionSeedingBanditPowerSlider;
                goto L_217A25C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingBanditPowerSlider) + 0x418))(this.FactionSeedingBanditPowerSlider, MEM64(MEM64(this.FactionSeedingBanditPowerSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            MEM32(MEM64(seedSettings + 0xA8) + 0x1C) = f0;
            if (this.FactionSeedingNonBanditPowerSlider == 0) {
                x0 = this.FactionSeedingNonBanditPowerSlider;
                goto L_217A25C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingNonBanditPowerSlider) + 0x418))(this.FactionSeedingNonBanditPowerSlider, MEM64(MEM64(this.FactionSeedingNonBanditPowerSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0xA8) == 0) {
                x0 = t7;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0xA8) + 0x20) = f0;
            if (this.FactionSeedingCargoVolumeSlider == 0) {
                x0 = this.FactionSeedingCargoVolumeSlider;
                goto L_217A25C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingCargoVolumeSlider) + 0x418))(this.FactionSeedingCargoVolumeSlider, MEM64(MEM64(this.FactionSeedingCargoVolumeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0x50) == 0) {
                x0 = t8;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0x50) + 0x30) = f0;
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMinEmpireExpansionSlider;
                goto L_217A25C;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x418))(this.FactionSeedingMinEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0xD8) == 0) {
                x0 = t9;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0xD8) + 0x1C) = f0;
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireExpansionSlider;
                goto L_217A25C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x418))(this.FactionSeedingMaxEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0xD8) == 0) {
                x0 = t10;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0xD8) + 0x20) = f0;
            if (this.GroupEmpireFactionsToggle == 0) {
                x0 = t10;
                goto L_217A25C;
            }
            if (MEM64(seedSettings + 0xD8) == 0) {
                x0 = t10;
                goto L_217A25C;
            }
            MEM8(MEM64(seedSettings + 0xD8) + 0x18) = MEM8(this.GroupEmpireFactionsToggle + 0x118);
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireFactionsSlider;
                goto L_217A25C;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x418))(this.FactionSeedingMaxEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                x19 = seedSettings;
                x20 = this;
                x21 = 0x3b06000;
                x22 = MEM64(seedSettings + 0xD8);
                goto L_217A000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            x21 = 0x3b06000;
            x22 = MEM64(seedSettings + 0xD8);
            L_217A000:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x23 = &slot(typeof(System.Math));
                goto L_217A018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x23 = &slot(typeof(System.Math));
            L_217A018:
            modf((sp + 8));
            if (f8 >= 0) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f9 = ((int)(f8));
                goto L_217A058;
            }
            if (f0 != ?) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f9 = ((int)(f8));
                goto L_217A078;
            }
            f0 = local_8;
            f1 = (local_8 + ?);
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f13 = ?;
            x8 = ((int)(local_8));
            goto L_217A06C;
            L_217A058:
            if (f0 != f11) goto L_217A084;
            f0 = local_8;
            f1 = (local_8 + f10);
            x8 = ((int)(local_8));
            L_217A06C:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_217A08C;
            L_217A078:
            f0 = ((int)((f9 + f13)));
            goto L_217A08C;
            L_217A084:
            f0 = ((int)((f9 + f11)));
            L_217A08C:
            MEM32(x22 + 0x44) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireFactionsSlider;
                goto L_217A25C;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x418))(this.FactionSeedingMaxEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM8(x21 + 0xC10) != 0) {
                f8 = f0;
                x22 = MEM64(seedSettings + 0xD8);
                goto L_217A0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x21 + 0xC10) = 1;
            f8 = f0;
            x22 = MEM64(seedSettings + 0xD8);
            L_217A0E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_217A0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_217A0F4:
            t13 = modf((sp + 8));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                x0 = t13;
                goto L_217A124;
            }
            if (f0 != f13) {
                f9 = ((int)(f8));
                x0 = t13;
                goto L_217A148;
            }
            f0 = local_8;
            f1 = (local_8 + f12);
            x0 = t13;
            x8 = ((int)(local_8));
            goto L_217A138;
            L_217A124:
            if (f0 != f11) goto L_217A158;
            f0 = local_8;
            f1 = (local_8 + f10);
            x8 = ((int)(local_8));
            L_217A138:
            if (x22 != 0) {
                f0 = ((x8 & 1) == 0 ? f0 : f1);
                goto L_217A164;
            }
            goto L_217A25C;
            L_217A148:
            if (x22 != 0) {
                f0 = ((int)((f9 + f13)));
                goto L_217A164;
            }
            goto L_217A25C;
            L_217A158:
            if (x22 == 0) goto L_217A25C;
            f0 = ((int)((f9 + f11)));
            L_217A164:
            MEM32(x22 + 0x48) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (this.FactionSpawningToggle == 0) goto L_217A25C;
            if (MEM64(seedSettings + 0x108) == 0) goto L_217A25C;
            MEM8(MEM64(seedSettings + 0x108) + 0x18) = MEM8(this.FactionSpawningToggle + 0x118);
            if (this.RespawnOnDeathToggle == 0) goto L_217A25C;
            MEM32(MEM64(seedSettings + 0x108) + 0x20) = ((MEM8(this.RespawnOnDeathToggle + 0x118) == 0 ? 1 : 0) << 1);
            if (this.AllowTeleportingToggle == 0) goto L_217A25C;
            MEM8(MEM64(seedSettings + 0x108) + 0x25) = MEM8(this.AllowTeleportingToggle + 0x118);
            if (this.PermadeathToggle == 0) goto L_217A25C;
            MEM8(MEM64(seedSettings + 0x108) + 0x24) = MEM8(this.PermadeathToggle + 0x118);
            if (this.AsteroidRespawningToggle == 0) goto L_217A25C;
            MEM8(MEM64(seedSettings + 0x108) + 0x19) = MEM8(this.AsteroidRespawningToggle + 0x118);
            if (this.AsteroidRespawnTimeSlider == 0) {
                x0 = this.AsteroidRespawnTimeSlider;
                goto L_217A25C;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(this.AsteroidRespawnTimeSlider) + 0x418))(this.AsteroidRespawnTimeSlider, MEM64(MEM64(this.AsteroidRespawnTimeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            MEM32(MEM64(seedSettings + 0x108) + 0x1C) = f0;
            if (this.SuperChargedBanditsToggle == 0) {
                x0 = t14;
                goto L_217A25C;
            }
            if (MEM64(seedSettings + 0xA8) == 0) {
                x0 = t14;
                goto L_217A25C;
            }
            MEM8(MEM64(seedSettings + 0xA8) + 0x24) = MEM8(this.SuperChargedBanditsToggle + 0x118);
            if (this.AsteroidDustCloudsSlider == 0) {
                x0 = this.AsteroidDustCloudsSlider;
                goto L_217A25C;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(this.AsteroidDustCloudsSlider) + 0x418))(this.AsteroidDustCloudsSlider, MEM64(MEM64(this.AsteroidDustCloudsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(seedSettings + 0x70) == 0) {
                x0 = t15;
                goto L_217A25C;
            }
            MEM32(MEM64(seedSettings + 0x70) + 0x30) = f0;
            return;
            L_217A25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217A354 Offset: 0x217A354
        private int GetCurrentMaxWormholesSetting()
        {
            if (this.MaxWormholesSlider == 0) {
                x0 = this.MaxWormholesSlider;
                goto L_217A448;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.MaxWormholesSlider) + 0x418))(this.MaxWormholesSlider, MEM64(MEM64(this.MaxWormholesSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                goto L_217A39C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            L_217A39C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_217A3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_217A3B4:
            modf((sp + 8));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                goto L_217A3E4;
            }
            if (f0 != ?) {
                f1 = ?;
                f9 = ((int)(f8));
                goto L_217A40C;
            }
            f0 = local_8;
            f1 = ?;
            goto L_217A3F8;
            L_217A3E4:
            if (f0 != ?) {
                f1 = ?;
                goto L_217A418;
            }
            f0 = local_8;
            f1 = ?;
            L_217A3F8:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_217A420;
            L_217A40C:
            f0 = ((int)((f9 + f1)));
            goto L_217A420;
            L_217A418:
            f0 = ((int)((f9 + f1)));
            L_217A420:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_217A448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217A44C Offset: 0x217A44C
        protected override void onNotCurrentPanel()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onNotCurrentPanel(this);
        }

        // RVA: 0x217A468 Offset: 0x217A468
        private void SavePreferences()
        {
            if ((*(0x3B0C109) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = this;
                goto L_217A4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C109) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_217A4B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_217A4C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_217A4C0:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_217A4E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_217A4E0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217A4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217A4F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.BanditFactionSeedingToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x104) = MEM8(this.BanditFactionSeedingToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217A534;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217A534:
            if (MEM32(x0 + 0xE0) != 0) goto L_217A544;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217A544:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x105) = MEM8(this.FactionSeedingToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217A584;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217A584:
            if (MEM32(x0 + 0xE0) != 0) goto L_217A594;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217A594:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FreelancerSeedingToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x106) = MEM8(this.FreelancerSeedingToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217A5D4;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217A5D4:
            if (MEM32(x0 + 0xE0) != 0) goto L_217A5E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217A5E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingNonBanditPowerSlider == 0) {
                x0 = this.FactionSeedingNonBanditPowerSlider;
                goto L_217B1DC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingNonBanditPowerSlider) + 0x418))(this.FactionSeedingNonBanditPowerSlider, MEM64(MEM64(this.FactionSeedingNonBanditPowerSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t1;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x10C) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217A630;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217A630:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217A644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217A644:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingBanditPowerSlider == 0) {
                x0 = this.FactionSeedingBanditPowerSlider;
                goto L_217B1DC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingBanditPowerSlider) + 0x418))(this.FactionSeedingBanditPowerSlider, MEM64(MEM64(this.FactionSeedingBanditPowerSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t2;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x108) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217A690;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217A690:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217A6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217A6A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingMinEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMinEmpireFactionsSlider;
                goto L_217B1DC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x418))(this.FactionSeedingMinEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                x22 = 0x3b06000;
                x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
                goto L_217A6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            x22 = 0x3b06000;
            x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
            L_217A6F0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x23 = &slot(typeof(System.Math));
                goto L_217A708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x23 = &slot(typeof(System.Math));
            L_217A708:
            t4 = modf((sp + 0x38));
            if (f8 >= 0) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f9 = ((int)(f8));
                x0 = t4;
                goto L_217A748;
            }
            if (f0 != ?) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f9 = ((int)(f8));
                x0 = t4;
                goto L_217A76C;
            }
            f0 = local_38;
            f1 = (local_38 + ?);
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f13 = ?;
            x0 = t4;
            x8 = ((int)(local_38));
            goto L_217A75C;
            L_217A748:
            if (f0 != f11) goto L_217A77C;
            f0 = local_38;
            f1 = (local_38 + f10);
            x8 = ((int)(local_38));
            L_217A75C:
            if (x24 != 0) {
                f0 = ((x8 & 1) == 0 ? f0 : f1);
                goto L_217A788;
            }
            goto L_217B1DC;
            L_217A76C:
            if (x24 != 0) {
                f0 = ((int)((f9 + f13)));
                goto L_217A788;
            }
            goto L_217B1DC;
            L_217A77C:
            if (x24 == 0) goto L_217B1DC;
            f0 = ((int)((f9 + f11)));
            L_217A788:
            MEM32(x24 + 0x114) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (MEM8(x21 + 0xB16) != 0) goto L_217A7C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217A7C0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217A7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217A7D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireFactionsSlider;
                goto L_217B1DC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x418))(this.FactionSeedingMaxEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xC10) != 0) {
                f8 = f0;
                x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
                goto L_217A81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x22 + 0xC10) = 1;
            f8 = f0;
            x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
            L_217A81C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_217A82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_217A82C:
            t6 = modf((sp + 0x38));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                x0 = t6;
                goto L_217A85C;
            }
            if (f0 != f13) {
                f9 = ((int)(f8));
                x0 = t6;
                goto L_217A880;
            }
            f0 = local_38;
            f1 = (local_38 + f12);
            x0 = t6;
            x8 = ((int)(local_38));
            goto L_217A870;
            L_217A85C:
            if (f0 != f11) goto L_217A890;
            f0 = local_38;
            f1 = (local_38 + f10);
            x8 = ((int)(local_38));
            L_217A870:
            if (x24 != 0) {
                f0 = ((x8 & 1) == 0 ? f0 : f1);
                goto L_217A89C;
            }
            goto L_217B1DC;
            L_217A880:
            if (x24 != 0) {
                f0 = ((int)((f9 + f13)));
                goto L_217A89C;
            }
            goto L_217B1DC;
            L_217A890:
            if (x24 == 0) goto L_217B1DC;
            f0 = ((int)((f9 + f11)));
            L_217A89C:
            MEM32(x24 + 0x110) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (MEM8(x21 + 0xB16) != 0) goto L_217A8D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217A8D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217A8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217A8E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMinEmpireExpansionSlider;
                goto L_217B1DC;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x418))(this.FactionSeedingMinEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xC10) != 0) {
                f8 = f0;
                x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
                goto L_217A930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x22 + 0xC10) = 1;
            f8 = f0;
            x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
            L_217A930:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_217A940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_217A940:
            t8 = modf((sp + 0x38));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                x0 = t8;
                goto L_217A970;
            }
            if (f0 != f13) {
                f9 = ((int)(f8));
                x0 = t8;
                goto L_217A994;
            }
            f0 = local_38;
            f1 = (local_38 + f12);
            x0 = t8;
            x8 = ((int)(local_38));
            goto L_217A984;
            L_217A970:
            if (f0 != f11) goto L_217A9A4;
            f0 = local_38;
            f1 = (local_38 + f10);
            x8 = ((int)(local_38));
            L_217A984:
            if (x24 != 0) {
                f0 = ((x8 & 1) == 0 ? f0 : f1);
                goto L_217A9B0;
            }
            goto L_217B1DC;
            L_217A994:
            if (x24 != 0) {
                f0 = ((int)((f9 + f13)));
                goto L_217A9B0;
            }
            goto L_217B1DC;
            L_217A9A4:
            if (x24 == 0) goto L_217B1DC;
            f0 = ((int)((f9 + f11)));
            L_217A9B0:
            MEM32(x24 + 0x118) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (MEM8(x21 + 0xB16) != 0) goto L_217A9E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217A9E8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217A9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217A9FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireExpansionSlider;
                goto L_217B1DC;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x418))(this.FactionSeedingMaxEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xC10) != 0) {
                f8 = f0;
                x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
                goto L_217AA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x22 + 0xC10) = 1;
            f8 = f0;
            x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
            L_217AA44:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_217AA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_217AA54:
            t10 = modf((sp + 0x38));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                x0 = t10;
                goto L_217AA84;
            }
            if (f0 != f13) {
                f9 = ((int)(f8));
                x0 = t10;
                goto L_217AAA8;
            }
            f0 = local_38;
            f1 = (local_38 + f12);
            x0 = t10;
            x8 = ((int)(local_38));
            goto L_217AA98;
            L_217AA84:
            if (f0 != f11) goto L_217AAB8;
            f0 = local_38;
            f1 = (local_38 + f10);
            x8 = ((int)(local_38));
            L_217AA98:
            if (x24 != 0) {
                f0 = ((x8 & 1) == 0 ? f0 : f1);
                goto L_217AAC4;
            }
            goto L_217B1DC;
            L_217AAA8:
            if (x24 != 0) {
                f0 = ((int)((f9 + f13)));
                goto L_217AAC4;
            }
            goto L_217B1DC;
            L_217AAB8:
            if (x24 == 0) goto L_217B1DC;
            f0 = ((int)((f9 + f11)));
            L_217AAC4:
            MEM32(x24 + 0x11C) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (MEM8(x21 + 0xB16) != 0) goto L_217AAFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217AAFC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217AB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217AB10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.GroupEmpireFactionsToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x120) = MEM8(this.GroupEmpireFactionsToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217AB50;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217AB50:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AB60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AB60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSeedingCargoVolumeSlider == 0) {
                x0 = this.FactionSeedingCargoVolumeSlider;
                goto L_217B1DC;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingCargoVolumeSlider) + 0x418))(this.FactionSeedingCargoVolumeSlider, MEM64(MEM64(this.FactionSeedingCargoVolumeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t11;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x124) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217ABAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217ABAC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217ABC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217ABC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.FactionSpawningToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x128) = MEM8(this.FactionSpawningToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217AC00;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217AC00:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AC10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AC10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.RespawnOnDeathToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x129) = MEM8(this.RespawnOnDeathToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217AC50;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217AC50:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AC60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AC60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.AllowTeleportingToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x12B) = MEM8(this.AllowTeleportingToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217ACA0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217ACA0:
            if (MEM32(x0 + 0xE0) != 0) goto L_217ACB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217ACB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.PermadeathToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x12A) = MEM8(this.PermadeathToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217ACF0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217ACF0:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AD00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AD00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.AsteroidRespawningToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x12C) = MEM8(this.AsteroidRespawningToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217AD40;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217AD40:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AD50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AD50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.AsteroidRespawnTimeSlider == 0) {
                x0 = this.AsteroidRespawnTimeSlider;
                goto L_217B1DC;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.AsteroidRespawnTimeSlider) + 0x418))(this.AsteroidRespawnTimeSlider, MEM64(MEM64(this.AsteroidRespawnTimeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t12;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x130) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217AD9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217AD9C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217ADB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217ADB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.SuperChargedBanditsToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x134) = MEM8(this.SuperChargedBanditsToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217ADF0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217ADF0:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AE00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AE00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.DiscoverEverythingToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xF5) = MEM8(this.DiscoverEverythingToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217AE40;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217AE40:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AE50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AE50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.DiscoverAllSectorsToggle == 0) goto L_217B1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217B1DC;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xF4) = MEM8(this.DiscoverAllSectorsToggle + 0x118);
            if (MEM8(x21 + 0xB16) != 0) goto L_217AE90;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            L_217AE90:
            if (MEM32(x0 + 0xE0) != 0) goto L_217AEA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217AEA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.NumSectorsSlider == 0) {
                x0 = this.NumSectorsSlider;
                goto L_217B1DC;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(this.NumSectorsSlider) + 0x418))(this.NumSectorsSlider, MEM64(MEM64(this.NumSectorsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t13;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xEC) = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            if (MEM8(x21 + 0xB16) != 0) goto L_217AF04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217AF04:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217AF18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217AF18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.MaxWormholesSlider == 0) {
                x0 = this.MaxWormholesSlider;
                goto L_217B1DC;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(this.MaxWormholesSlider) + 0x418))(this.MaxWormholesSlider, MEM64(MEM64(this.MaxWormholesSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xC10) != 0) {
                f8 = f0;
                x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
                goto L_217AF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x22 + 0xC10) = 1;
            f8 = f0;
            x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148);
            L_217AF60:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_217AF70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_217AF70:
            t15 = modf((sp + 0x38));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                x0 = t15;
                goto L_217AFA0;
            }
            if (f0 != f13) {
                f9 = ((int)(f8));
                x0 = t15;
                goto L_217AFC4;
            }
            f0 = local_38;
            f1 = (local_38 + f12);
            x0 = t15;
            x8 = ((int)(local_38));
            goto L_217AFB4;
            L_217AFA0:
            if (f0 != f11) goto L_217AFD4;
            f0 = local_38;
            f1 = (local_38 + f10);
            x8 = ((int)(local_38));
            L_217AFB4:
            if (x24 != 0) {
                f0 = ((x8 & 1) == 0 ? f0 : f1);
                goto L_217AFE0;
            }
            goto L_217B1DC;
            L_217AFC4:
            if (x24 != 0) {
                f0 = ((int)((f9 + f13)));
                goto L_217AFE0;
            }
            goto L_217B1DC;
            L_217AFD4:
            if (x24 == 0) goto L_217B1DC;
            f0 = ((int)((f9 + f11)));
            L_217AFE0:
            MEM32(x24 + 0xF0) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (MEM8(x21 + 0xB16) != 0) goto L_217B018;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217B018:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217B02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217B02C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.SnakinessSlider == 0) {
                x0 = this.SnakinessSlider;
                goto L_217B1DC;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(this.SnakinessSlider) + 0x418))(this.SnakinessSlider, MEM64(MEM64(this.SnakinessSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t16;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xF8) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217B078;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217B078:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217B08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217B08C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.MinSectorSizeSlider == 0) {
                x0 = this.MinSectorSizeSlider;
                goto L_217B1DC;
            }
            t17 = INDIRECT_CALL(MEM64(MEM64(this.MinSectorSizeSlider) + 0x418))(this.MinSectorSizeSlider, MEM64(MEM64(this.MinSectorSizeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t17;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xFC) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217B0D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217B0D8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217B0EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217B0EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.MaxSectorSizeSlider == 0) {
                x0 = this.MaxSectorSizeSlider;
                goto L_217B1DC;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(this.MaxSectorSizeSlider) + 0x418))(this.MaxSectorSizeSlider, MEM64(MEM64(this.MaxSectorSizeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t18;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x100) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217B138;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217B138:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217B14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217B14C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B1DC;
            if (this.AsteroidDustCloudsSlider == 0) {
                x0 = this.AsteroidDustCloudsSlider;
                goto L_217B1DC;
            }
            t19 = INDIRECT_CALL(MEM64(MEM64(this.AsteroidDustCloudsSlider) + 0x418))(this.AsteroidDustCloudsSlider, MEM64(MEM64(this.AsteroidDustCloudsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) {
                x0 = t19;
                goto L_217B1DC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xE8) = f0;
            if (MEM8(x21 + 0xB16) != 0) goto L_217B198;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_217B198:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217B1AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217B1AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_217B1DC;
            }
            Pixelfactor.IP.Engine.GameController.SaveSandboxPlayerSettings(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            return;
            L_217B1DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B1E0 Offset: 0x217B1E0
        private void GenerationSeedButtonClick()
        {
            if ((*(0x3B0C10A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_217B234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.EnterGenerationSeedValueConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT("Enter seed value" /* string literal */);
            *(0x3B0C10A) = 1;
            L_217B234:
            if (*(0x3B067FC) != 0) goto L_217B254;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_217B254:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_217B300;
            if (this.seedSettings == 0) goto L_217B300;
            if (MEM64(this.seedSettings + 0x68) == 0) goto L_217B300;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(MEM64(this.seedSettings + 0x68) + 0x28));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            if (x0 == 0) goto L_217B300;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.EnterGenerationSeedValueConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0, x0, "Enter seed value" /* string literal */, 0);
            return;
            L_217B300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B304 Offset: 0x217B304
        private void EnterGenerationSeedValueConfirmed(EnterNumberScreen sender, bool confirmed, Nullable<int> newValue)
        {
            local_8 = newValue;
            if ((*(0x3B0C10B) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = confirmed;
                x20 = confirmed;
                x3 = newValue;
                goto L_217B33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0C10B) = 1;
            L_217B33C:
            if ((confirmed & 1) == 0) goto L_217B378;
            if (this.seedSettings == 0) goto L_217B388;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM64(this.seedSettings + 0x68) == 0) {
                x0 = t1;
                goto L_217B388;
            }
            MEM32(MEM64(this.seedSettings + 0x68) + 0x28) = t1;
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.UpdateSeedButtonText(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.ApplySettingsAndCreateWorldBlueprint(this);
            L_217B378:
            return;
            L_217B388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B38C Offset: 0x217B38C
        private void UpdateSeedButtonText()
        {
            if ((*(0x3B0C10C) & 1) != 0) {
                x19 = this;
                goto L_217B3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Seed: {0}" /* string literal */);
            *(0x3B0C10C) = 1;
            L_217B3D0:
            if (this.GenerationSeedButton == 0) {
                x0 = this.GenerationSeedButton;
                goto L_217B45C;
            }
            t1 = UnityEngine.Component.GetComponentInChildren<object>(this.GenerationSeedButton);
            if (this.seedSettings == 0) {
                x0 = t1;
                goto L_217B45C;
            }
            if (MEM64(this.seedSettings + 0x68) == 0) {
                x0 = t1;
                goto L_217B45C;
            }
            local_c = MEM32(MEM64(this.seedSettings + 0x68) + 0x28);
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = System.String.Format("Seed: {0}" /* string literal */, x0);
            if (t1 == 0) {
                x0 = t2;
                goto L_217B45C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x5E8))(t1, t2, MEM64(MEM64(t1) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_217B45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21782A8 Offset: 0x21782A8
        private WorldSeedSettings CreateSeedSettings()
        {
            if ((*(0x3B0C10D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21782E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<WorldSeedSettings>()));
            *(0x3B0C10D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21782E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21782F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21782F8:
            if (*(0x3B07B16) != 0) goto L_2178318;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2178318:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217832C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217832C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2178378;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2178378;
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218), 0);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.PopulateSeedSettings(this, t1);
            return t1;
            L_2178378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179A70 Offset: 0x2179A70
        private void InitAsteroidDustCloudsSlider()
        {
            if ((*(0x3B0C10E) & 1) != 0) {
                x19 = this;
                goto L_2179A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C10E) = 1;
            L_2179A9C:
            if (this.AsteroidDustCloudsSlider == 0) {
                x0 = this.AsteroidDustCloudsSlider;
                goto L_2179B4C;
            }
            UnityEngine.UI.Slider.set_minValue(this.AsteroidDustCloudsSlider, 0);
            if (this.AsteroidDustCloudsSlider == 0) {
                x0 = this.AsteroidDustCloudsSlider;
                goto L_2179B4C;
            }
            UnityEngine.UI.Slider.set_maxValue(this.AsteroidDustCloudsSlider, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = this.AsteroidDustCloudsSlider;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2179AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = this.AsteroidDustCloudsSlider;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2179AE0:
            if (*(0x3B07B16) != 0) goto L_2179B00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2179B00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2179B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2179B14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2179B4C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2179B4C;
            if (x19 == 0) goto L_2179B4C;
            goto MEM64(MEM64(x19) + 0x428); // indirect jump / switch
            L_2179B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21797AC Offset: 0x21797AC
        private void InitMaxWormholesSlider()
        {
            if ((*(0x3B0C10F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21797E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C10F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21797E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MaxWormholesSlider;
                goto L_21797F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MaxWormholesSlider;
            L_21797F8:
            if (*(0x3B07B16) != 0) goto L_2179818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2179818:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217982C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217982C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217989C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217989C;
            if (x20 == 0) goto L_217989C;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (this.MaxWormholesSlider == 0) {
                x0 = this.MaxWormholesSlider;
                goto L_217989C;
            }
            UnityEngine.UI.Slider.set_minValue(this.MaxWormholesSlider, 0);
            if (this.MaxWormholesSlider == 0) {
                x0 = this.MaxWormholesSlider;
                goto L_217989C;
            }
            UnityEngine.UI.Slider.set_maxValue(this.MaxWormholesSlider, 0); // tail call
            return;
            L_217989C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2178EEC Offset: 0x2178EEC
        private void InitSectorCountSlider()
        {
            if ((*(0x3B0C110) & 1) != 0) {
                x19 = this;
                goto L_2178F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C110) = 1;
            L_2178F1C:
            if (this.NumSectorsSlider == 0) {
                x0 = this.NumSectorsSlider;
                goto L_2179048;
            }
            UnityEngine.UI.Slider.set_wholeNumbers(this.NumSectorsSlider, 1);
            if (this.NumSectorsSlider == 0) {
                x0 = this.NumSectorsSlider;
                goto L_2179048;
            }
            UnityEngine.UI.Slider.set_minValue(this.NumSectorsSlider, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.NumSectorsSlider;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2178F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.NumSectorsSlider;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2178F60:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_2178F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_2178F80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2178F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2178F94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2179048;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2179048;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) == 0) goto L_2179048;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x18) == 0) goto L_2179048;
            if (x20 == 0) goto L_2179048;
            UnityEngine.UI.Slider.set_maxValue(x20, 0);
            if (MEM8(x22 + 0xB16) != 0) {
                x19 = this.NumSectorsSlider;
                goto L_2178FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x19 = this.NumSectorsSlider;
            L_2178FF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179008:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2179048;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2179048;
            if (x19 == 0) goto L_2179048;
            goto MEM64(MEM64(x19) + 0x428); // indirect jump / switch
            L_2179048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217904C Offset: 0x217904C
        private void InitIntelCheckboxes()
        {
            if ((*(0x3B0C111) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2179084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C111) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2179084:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DiscoverAllSectorsToggle;
                goto L_2179098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DiscoverAllSectorsToggle;
            L_2179098:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_21790B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_21790B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21790CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21790CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217915C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217915C;
            if (x20 == 0) goto L_217915C;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xF4));
            if (MEM8(x22 + 0xB16) != 0) {
                x19 = this.DiscoverEverythingToggle;
                goto L_2179114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x19 = this.DiscoverEverythingToggle;
            L_2179114:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179128:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217915C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_217915C;
            if (x19 == 0) goto L_217915C;
            UnityEngine.UI.Toggle.set_isOn(x19, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0xF5)); // tail call
            return;
            L_217915C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179160 Offset: 0x2179160
        private void InitFactionSeedingOptions()
        {
            if ((*(0x3B0C112) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2179198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C112) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2179198:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FactionSeedingToggle;
                goto L_21791AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FactionSeedingToggle;
            L_21791AC:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_21791CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_21791CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21791E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21791E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x105));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.BanditFactionSeedingToggle;
                goto L_2179228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.BanditFactionSeedingToggle;
            L_2179228:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217923C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217923C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x104));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.FreelancerSeedingToggle;
                goto L_2179284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.FreelancerSeedingToggle;
            L_2179284:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179298:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x106));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.FactionSeedingBanditPowerSlider;
                goto L_21792E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.FactionSeedingBanditPowerSlider;
            L_21792E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21792F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21792F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.FactionSeedingNonBanditPowerSlider;
                goto L_2179344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.FactionSeedingNonBanditPowerSlider;
            L_2179344:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179358:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.FactionSeedingMinEmpireFactionsSlider;
                goto L_21793A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.FactionSeedingMinEmpireFactionsSlider;
            L_21793A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21793BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21793BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.FactionSeedingMaxEmpireFactionsSlider;
                goto L_2179410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.FactionSeedingMaxEmpireFactionsSlider;
            L_2179410:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179424:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.FactionSeedingMinEmpireExpansionSlider;
                goto L_2179478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.FactionSeedingMinEmpireExpansionSlider;
            L_2179478:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217948C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217948C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            t5 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.FactionSeedingMaxEmpireExpansionSlider;
                goto L_21794E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.FactionSeedingMaxEmpireExpansionSlider;
            L_21794E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21794F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21794F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.GroupEmpireFactionsToggle;
                goto L_2179548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.GroupEmpireFactionsToggle;
            L_2179548:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217955C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217955C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x20 == 0) goto L_21795F4;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x120));
            if (MEM8(x22 + 0xB16) != 0) {
                x19 = this.FactionSeedingCargoVolumeSlider;
                goto L_21795A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x19 = this.FactionSeedingCargoVolumeSlider;
            L_21795A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21795B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21795B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21795F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21795F4;
            if (x19 == 0) goto L_21795F4;
            goto MEM64(MEM64(x19) + 0x428); // indirect jump / switch
            L_21795F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21796C4 Offset: 0x21796C4
        private void InitSnakinessSlider()
        {
            if ((*(0x3B0C113) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21796FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C113) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21796FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SnakinessSlider;
                goto L_2179710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SnakinessSlider;
            L_2179710:
            if (*(0x3B07B16) != 0) goto L_2179730;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2179730:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179744:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21797A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21797A8;
            if (x20 == 0) goto L_21797A8;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (this.SnakinessSlider == 0) {
                x0 = this.SnakinessSlider;
                goto L_21797A8;
            }
            UnityEngine.UI.Slider.set_minValue(this.SnakinessSlider, 0);
            if (this.SnakinessSlider == 0) {
                x0 = this.SnakinessSlider;
                goto L_21797A8;
            }
            UnityEngine.UI.Slider.set_maxValue(this.SnakinessSlider, 0); // tail call
            return;
            L_21797A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21798A0 Offset: 0x21798A0
        private void InitMinSectorSizeSlider()
        {
            if ((*(0x3B0C114) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21798D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C114) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21798D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MinSectorSizeSlider;
                goto L_21798EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MinSectorSizeSlider;
            L_21798EC:
            if (*(0x3B07B16) != 0) goto L_217990C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_217990C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179920:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2179984;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2179984;
            if (x20 == 0) goto L_2179984;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (this.MinSectorSizeSlider == 0) {
                x0 = this.MinSectorSizeSlider;
                goto L_2179984;
            }
            UnityEngine.UI.Slider.set_minValue(this.MinSectorSizeSlider, 0);
            if (this.MinSectorSizeSlider == 0) {
                x0 = this.MinSectorSizeSlider;
                goto L_2179984;
            }
            UnityEngine.UI.Slider.set_maxValue(this.MinSectorSizeSlider, 0); // tail call
            return;
            L_2179984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179988 Offset: 0x2179988
        private void InitMaxSectorSizeSlider()
        {
            if ((*(0x3B0C115) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21799C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C115) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21799C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MaxSectorSizeSlider;
                goto L_21799D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MaxSectorSizeSlider;
            L_21799D4:
            if (*(0x3B07B16) != 0) goto L_21799F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21799F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2179A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2179A08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2179A6C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2179A6C;
            if (x20 == 0) goto L_2179A6C;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x428))(x20, MEM64(MEM64(x20) + 0x430), x2, x3, x4, x5, x6, x7);
            if (this.MaxSectorSizeSlider == 0) {
                x0 = this.MaxSectorSizeSlider;
                goto L_2179A6C;
            }
            UnityEngine.UI.Slider.set_minValue(this.MaxSectorSizeSlider, 0);
            if (this.MaxSectorSizeSlider == 0) {
                x0 = this.MaxSectorSizeSlider;
                goto L_2179A6C;
            }
            UnityEngine.UI.Slider.set_maxValue(this.MaxSectorSizeSlider, 0); // tail call
            return;
            L_2179A6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21795F8 Offset: 0x21795F8
        private void InitAsteroidRespawnTimeSlider()
        {
            if ((*(0x3B0C116) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_217962C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C116) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_217962C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.AsteroidRespawnTimeSlider;
                goto L_2179640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.AsteroidRespawnTimeSlider;
            L_2179640:
            if (*(0x3B07B16) != 0) goto L_2179660;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2179660:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2179674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2179674:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21796C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_21796C0;
            if (x19 == 0) goto L_21796C0;
            goto MEM64(MEM64(x19) + 0x428); // indirect jump / switch
            L_21796C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B494 Offset: 0x217B494
        private void NumSectorsSliderValueChanged(float arg0)
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshSectorCountLabel(this);
            this.worldBlueprint = 0;
            IL2CPP_WRITE_BARRIER((this + 0x1b0), 0); // tail call
            return;
        }

        // RVA: 0x217B4B4 Offset: 0x217B4B4
        private void SnakinessSliderValueChanged(float arg0)
        {
            this.worldBlueprint = 0;
            IL2CPP_WRITE_BARRIER((this + 0x1b0), 0); // tail call
            return;
        }

        // RVA: 0x217B4C8 Offset: 0x217B4C8
        private void MaxWormholesSliderValueChanged(float arg0)
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshMaxWormholesLabel(this);
            this.worldBlueprint = 0;
            IL2CPP_WRITE_BARRIER((this + 0x1b0), 0); // tail call
            return;
        }

        // RVA: 0x217B4E8 Offset: 0x217B4E8
        private void MinSectorSizeSliderValueChanged(float arg0)
        {
            this.worldBlueprint = 0;
            IL2CPP_WRITE_BARRIER((this + 0x1b0), 0);
            if (this.MaxSectorSizeSlider == 0) {
                x0 = this.MaxSectorSizeSlider;
                goto L_217B558;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.MaxSectorSizeSlider) + 0x418))(this.MaxSectorSizeSlider, MEM64(MEM64(this.MaxSectorSizeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (f0 >= 0) goto L_217B54C;
            if (this.MaxSectorSizeSlider == 0) {
                x0 = this.MaxSectorSizeSlider;
                goto L_217B558;
            }
            goto MEM64(MEM64(this.MaxSectorSizeSlider) + 0x428); // indirect jump / switch
            L_217B54C:
            return;
            L_217B558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B55C Offset: 0x217B55C
        private void MaxSectorSizeSliderValueChanged(float arg0)
        {
            this.worldBlueprint = 0;
            IL2CPP_WRITE_BARRIER((this + 0x1b0), 0);
            if (this.MinSectorSizeSlider == 0) {
                x0 = this.MinSectorSizeSlider;
                goto L_217B5CC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.MinSectorSizeSlider) + 0x418))(this.MinSectorSizeSlider, MEM64(MEM64(this.MinSectorSizeSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (f0 <= f0) goto L_217B5C0;
            if (this.MinSectorSizeSlider == 0) {
                x0 = this.MinSectorSizeSlider;
                goto L_217B5CC;
            }
            goto MEM64(MEM64(this.MinSectorSizeSlider) + 0x428); // indirect jump / switch
            L_217B5C0:
            return;
            L_217B5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179B50 Offset: 0x2179B50
        private void RefreshSectorCountLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.GetSectorCountText(this);
            if (this.SectorCountLabel == 0) {
                x0 = t1;
                goto L_2179B7C;
            }
            goto MEM64(MEM64(this.SectorCountLabel) + 0x5E8); // indirect jump / switch
            L_2179B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2179B80 Offset: 0x2179B80
        private void RefreshMaxWormholesLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.GetCurrentMaxWormholesSetting(this);
            local_c = t1;
            t2 = System.Int32.ToString((sp + 12));
            if (this.MaxWormholesLabel == 0) {
                x0 = t2;
                goto L_2179BC8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.MaxWormholesLabel) + 0x5E8))(this.MaxWormholesLabel, t2, MEM64(MEM64(this.MaxWormholesLabel) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_2179BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B5D0 Offset: 0x217B5D0
        private string GetSectorCountText()
        {
            if ((*(0x3B0C117) & 1) != 0) {
                x19 = this;
                goto L_217B62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}-{1}" /* string literal */);
            *(0x3B0C117) = 1;
            L_217B62C:
            t1 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.GetCurrentSectorCountSetting(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_217B6F0;
            }
            if (MEM32((t1 + 0x24) - 0x4) != MEM32(t1 + 0x24)) {
                x19 = t1;
                x20 = (t1 + 0x24);
                x22 = &slot(" (" /* string literal */);
                x23 = &slot(")" /* string literal */);
                x8 = MEM32((t1 + 0x24) - 0x4);
                goto L_217B670;
            }
            t2 = System.Int32.ToString((t1 + 0x24));
            x0 = t2;
            x19 = t1;
            x22 = &slot(" (" /* string literal */);
            x23 = &slot(")" /* string literal */);
            goto L_217B6C0;
            L_217B670:
            local_c = x8;
            il2cpp_helper_0xB0EA88(typeof(int));
            local_8 = MEM32(x20);
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("{0}-{1}" /* string literal */, x0, x0);
            x0 = t3;
            L_217B6C0:
            t4 = System.String.Concat(MEM64(x19 + 0x18), MEM64(x22), x0, MEM64(x23));
            return t4;
            L_217B6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217A260 Offset: 0x217A260
        private SandboxSectorCount GetCurrentSectorCountSetting()
        {
            if ((*(0x3B0C118) & 1) != 0) {
                x19 = this;
                goto L_217A28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C118) = 1;
            L_217A28C:
            if (this.NumSectorsSlider == 0) {
                x0 = this.NumSectorsSlider;
                goto L_217A34C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NumSectorsSlider) + 0x418))(this.NumSectorsSlider, MEM64(MEM64(this.NumSectorsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_217A2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_217A2D4:
            if (*(0x3B07B16) != 0) goto L_217A2F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_217A2F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217A308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217A308:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217A34C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_217A34C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) == 0) goto L_217A34C;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x18) == 0) goto L_217A34C;
            if (x19 >= MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x18) + 0x18)) goto L_217A350;
            return MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x18) + x19) + 0x20);
            L_217A34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_217A350:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x217B6F4 Offset: 0x217B6F4
        private void Preview()
        {
            if ((*(0x3B0C119) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_217B734;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<WorldBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.ApplySettingsAndCreateWorldBlueprint()));
            *(0x3B0C119) = 1;
            L_217B734:
            if (this.worldBlueprint != 0) goto L_217B744;
            t1 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.ApplySettingsAndCreateWorldBlueprint(this);
            x0 = t1;
            L_217B744:
            if (*(0x3B067FC) != 0) goto L_217B764;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_217B764:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_217B7F0;
            if (this.seedSettings == 0) goto L_217B7F0;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<WorldBlueprint>));
            if (x0 == 0) goto L_217B7F0;
            System.Func<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.ApplySettingsAndCreateWorldBlueprint()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUniverseBlueprintScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.worldBlueprint, MEM64(this.seedSettings + 0x68), MEM64(this.seedSettings + 0x80), x0); // tail call
            return;
            L_217B7F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B7F4 Offset: 0x217B7F4
        private void CreateWorldBlueprintIfNull()
        {
            if (this.worldBlueprint == 0) goto L_217B800;
            return;
            L_217B800:
            return Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.ApplySettingsAndCreateWorldBlueprint(this); // tail call
        }

        // RVA: 0x217B804 Offset: 0x217B804
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.UpdateSeedButtonText(this); // tail call
            return;
        }

        // RVA: 0x217B820 Offset: 0x217B820
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) {
                x19 = this;
                goto L_217B84C;
            }
            return;
            L_217B84C:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x217B460 Offset: 0x217B460
        public WorldBlueprint ApplySettingsAndCreateWorldBlueprint()
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.PopulateSeedSettings(this, this.seedSettings);
            t1 = Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.CreateWorldBlueprint(this);
            this.worldBlueprint = t1;
            IL2CPP_WRITE_BARRIER((this + 0x1b0), t1);
            return this.worldBlueprint;
        }

        // RVA: 0x217B860 Offset: 0x217B860
        private WorldBlueprint CreateWorldBlueprint()
        {
            if ((*(0x3B0C11A) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator));
                goto L_217B8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator));
            *(0x3B0C11A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator));
            L_217B8A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_217B940;
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator.ctor(x0);
            if (this.seedSettings == 0) goto L_217B940;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = x0;
                x20 = MEM64(this.seedSettings + 0x68);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_217B8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = x0;
            x20 = MEM64(this.seedSettings + 0x68);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_217B8E0:
            if (*(0x3B07B16) != 0) goto L_217B900;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_217B900:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217B914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217B914:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217B940;
            return Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator.Generate(x19, x20, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x70)); // tail call
            L_217B940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217B944 Offset: 0x217B944
        public void .ctor()
        {
            this.MaxWormholesMinValue = *(0x2B45378);
            this.SectorSizeLowerValue = *(0x2B45380);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x217B960 Offset: 0x217B960
        private void <start>b__41_0(bool value)
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshFactionSeedingDependents(this); // tail call
            return;
        }

        // RVA: 0x217B964 Offset: 0x217B964
        private void <start>b__41_1(bool value)
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshFactionSeedingBanditPowerSliderVisible(this);
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshBanditSuperChargeToggleVisible(this); // tail call
            return;
        }

        // RVA: 0x217B97C Offset: 0x217B97C
        private void <start>b__41_2(bool value)
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshDiscoverSectorsToggleActive(this); // tail call
            return;
        }

        // RVA: 0x217B980 Offset: 0x217B980
        private void <start>b__41_3(bool value)
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshRespawnOnDeathToggleActive(this); // tail call
            return;
        }

        // RVA: 0x217B984 Offset: 0x217B984
        private void <start>b__41_4(bool value)
        {
            Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen.RefreshAsteroidRespawnTimeSliderActive(this); // tail call
            return;
        }

        // RVA: 0x217B988 Offset: 0x217B988
        private void <start>b__41_5(float value)
        {
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireExpansionSlider;
                x1 = value;
                goto L_217BA18;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x418))(this.FactionSeedingMaxEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMinEmpireExpansionSlider;
                goto L_217BA18;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x418))(this.FactionSeedingMinEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (f0 >= 0) goto L_217BA0C;
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMinEmpireExpansionSlider;
                goto L_217BA18;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x418))(this.FactionSeedingMinEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) {
                x0 = t3;
                goto L_217BA18;
            }
            goto MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x428); // indirect jump / switch
            L_217BA0C:
            return;
            L_217BA18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BA1C Offset: 0x217BA1C
        private void <start>b__41_6(float value)
        {
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMinEmpireExpansionSlider;
                x1 = value;
                goto L_217BAAC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x418))(this.FactionSeedingMinEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireExpansionSlider;
                goto L_217BAAC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x418))(this.FactionSeedingMaxEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (f0 <= f0) goto L_217BAA0;
            if (this.FactionSeedingMaxEmpireExpansionSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireExpansionSlider;
                goto L_217BAAC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x418))(this.FactionSeedingMaxEmpireExpansionSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireExpansionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMinEmpireExpansionSlider == 0) {
                x0 = t3;
                goto L_217BAAC;
            }
            goto MEM64(MEM64(this.FactionSeedingMinEmpireExpansionSlider) + 0x428); // indirect jump / switch
            L_217BAA0:
            return;
            L_217BAAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BAB0 Offset: 0x217BAB0
        private void <start>b__41_7(float value)
        {
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireFactionsSlider;
                x1 = value;
                goto L_217BB40;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x418))(this.FactionSeedingMaxEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMinEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMinEmpireFactionsSlider;
                goto L_217BB40;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x418))(this.FactionSeedingMinEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (f0 >= 0) goto L_217BB34;
            if (this.FactionSeedingMinEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMinEmpireFactionsSlider;
                goto L_217BB40;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x418))(this.FactionSeedingMinEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = t3;
                goto L_217BB40;
            }
            goto MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x428); // indirect jump / switch
            L_217BB34:
            return;
            L_217BB40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BB44 Offset: 0x217BB44
        private void <start>b__41_8(float value)
        {
            if (this.FactionSeedingMinEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMinEmpireFactionsSlider;
                x1 = value;
                goto L_217BBD4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x418))(this.FactionSeedingMinEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireFactionsSlider;
                goto L_217BBD4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x418))(this.FactionSeedingMaxEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (f0 <= f0) goto L_217BBC8;
            if (this.FactionSeedingMaxEmpireFactionsSlider == 0) {
                x0 = this.FactionSeedingMaxEmpireFactionsSlider;
                goto L_217BBD4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x418))(this.FactionSeedingMaxEmpireFactionsSlider, MEM64(MEM64(this.FactionSeedingMaxEmpireFactionsSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (this.FactionSeedingMinEmpireFactionsSlider == 0) {
                x0 = t3;
                goto L_217BBD4;
            }
            goto MEM64(MEM64(this.FactionSeedingMinEmpireFactionsSlider) + 0x428); // indirect jump / switch
            L_217BBC8:
            return;
            L_217BBD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
