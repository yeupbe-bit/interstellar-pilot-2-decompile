// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 430
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class ChangeSectorAppearanceScreen : EngineScreen
    {
        // ---- Fields ----
        public Slider LightIntensitySlider; // 0xB8
        public Slider LightRotationSlider; // 0xC0
        public Button SetSeedButton; // 0xC8
        public Button RandomizeButton; // 0xD0
        public Toggle CustomSettingsToggle; // 0xD8
        public Transform CustomSettingsTransform; // 0xE0
        public Transform NebulaColourTogglesRoot; // 0xE8
        public Toggle NebulaTogglePrefab; // 0xF0
        public TextMeshProUGUI CurrentSeedValueLabel; // 0xF8
        public Slider StarsIntensitySlider; // 0x100
        public Slider NebulaCountSlider; // 0x108
        private List<ChangeSectorAppearanceScreen.NebulaColourToggle> nebulaColourToggles; // 0x110

        // ---- Methods ----

        // RVA: 0x2193644 Offset: 0x2193644
        protected override void awake()
        {
            if ((*(0x3B0C20E) & 1) != 0) {
                x19 = this;
                goto L_2193708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.CustomSettingsToggleOnValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.NebulaCountSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.RandomizeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.SetSeedButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.StarsIntensitySliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c.<awake>b__13_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c.<awake>b__13_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C20E) = 1;
            L_2193708:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.RandomizeButton == 0) goto L_2193A54;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2193A54;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.RandomizeButtonClick()));
            if (MEM64(this.RandomizeButton + 0xF8) == 0) goto L_2193A54;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RandomizeButton + 0xF8), x0);
            if (this.SetSeedButton == 0) goto L_2193A54;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2193A54;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.SetSeedButtonClick()));
            if (MEM64(this.SetSeedButton + 0xF8) == 0) goto L_2193A54;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetSeedButton + 0xF8), x0);
            if (this.CustomSettingsToggle == 0) goto L_2193A54;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_2193A54;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.CustomSettingsToggleOnValueChanged()));
            if (MEM64(this.CustomSettingsToggle + 0x110) == 0) goto L_2193A54;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.CustomSettingsToggle + 0x110), x0);
            Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.CreateNebulaColourToggles(this);
            if (this.StarsIntensitySlider == 0) {
                x0 = this.StarsIntensitySlider;
                goto L_2193A54;
            }
            UnityEngine.UI.Slider.set_minValue(this.StarsIntensitySlider, 0);
            if (this.StarsIntensitySlider == 0) {
                x0 = this.StarsIntensitySlider;
                goto L_2193A54;
            }
            UnityEngine.UI.Slider.set_maxValue(this.StarsIntensitySlider, 0);
            if (this.StarsIntensitySlider == 0) goto L_2193A54;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_2193A54;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.StarsIntensitySliderValueChanged()));
            if (MEM64(this.StarsIntensitySlider + 0x120) == 0) goto L_2193A54;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.StarsIntensitySlider + 0x120), x0);
            if (this.NebulaCountSlider == 0) {
                x0 = this.NebulaCountSlider;
                goto L_2193A54;
            }
            UnityEngine.UI.Slider.set_wholeNumbers(this.NebulaCountSlider, 1);
            if (this.NebulaCountSlider == 0) {
                x0 = this.NebulaCountSlider;
                goto L_2193A54;
            }
            UnityEngine.UI.Slider.set_minValue(this.NebulaCountSlider, 0);
            if (this.NebulaCountSlider == 0) {
                x0 = this.NebulaCountSlider;
                goto L_2193A54;
            }
            UnityEngine.UI.Slider.set_maxValue(this.NebulaCountSlider, 0);
            if (this.NebulaCountSlider == 0) goto L_2193A54;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_2193A54;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.NebulaCountSliderValueChanged()));
            if (MEM64(this.NebulaCountSlider + 0x120) == 0) goto L_2193A54;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.NebulaCountSlider + 0x120), x0);
            if (this.LightIntensitySlider == 0) goto L_2193A54;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c);
                x20 = MEM64(this.LightIntensitySlider + 0x120);
                x23 = &slot(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
                x24 = &slot(typeof(UnityEngine.Events.UnityAction<float>));
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c));
                goto L_219393C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c);
            x20 = MEM64(this.LightIntensitySlider + 0x120);
            x23 = &slot(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            x24 = &slot(typeof(UnityEngine.Events.UnityAction<float>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c));
            L_219393C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_219399C;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2193958;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_2193958:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2193A54;
            UnityEngine.Events.UnityAction<float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c.<awake>b__13_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_219399C:
            if (x20 == 0) goto L_2193A54;
            UnityEngine.Events.UnityEvent<float>.AddListener(x20, x21);
            if (this.LightRotationSlider == 0) goto L_2193A54;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x19 = MEM64(this.LightRotationSlider + 0x120);
                goto L_21939D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x19 = MEM64(this.LightRotationSlider + 0x120);
            L_21939D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2193A30;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_21939EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_21939EC:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2193A54;
            UnityEngine.Events.UnityAction<float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c.<awake>b__13_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_2193A30:
            if (x19 == 0) goto L_2193A54;
            UnityEngine.Events.UnityEvent<float>.AddListener(x19, x20); // tail call
            return;
            L_2193A54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2194134 Offset: 0x2194134
        private void RandomizeButtonClick()
        {
            if ((*(0x3B0C20F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2194168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C20F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2194168:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2194178;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2194178:
            if (*(0x3B067FB) != 0) goto L_2194198;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2194198:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21941AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21941AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21941D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21941D8;
            }
            Pixelfactor.IP.Engine.Sector.GenerateSpaceBackgroundWithNewSeed(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.RefreshCurrentSeedText(this); // tail call
            return;
            L_21941D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21942A0 Offset: 0x21942A0
        private void SetSeedButtonClick()
        {
            if ((*(0x3B0C210) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2194300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.EnterSectorSeedValueConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Enter Sector Seed Value..." /* string literal */);
            *(0x3B0C210) = 1;
            L_2194300:
            if (*(0x3B067FC) != 0) goto L_2194320;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2194320:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219441C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2194354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2194354:
            if (*(0x3B067FB) != 0) goto L_2194374;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2194374:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2194388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2194388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219441C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_219441C;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x60));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            if (x0 == 0) goto L_219441C;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.EnterSectorSeedValueConfirm()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(x20, 0, x0, "Enter Sector Seed Value..." /* string literal */, 0);
            return;
            L_219441C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2194420 Offset: 0x2194420
        private void StarsIntensitySliderValueChanged(float value)
        {
            if ((*(0x3B0C211) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2194458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C211) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2194458:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2194468;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2194468:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_2194488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_2194488:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219449C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219449C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194574;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_2194574;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetOrCreateCustomAppearanceSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (t1 == 0) {
                x0 = t1;
                goto L_2194574;
            }
            if (MEM64(t1 + 0x18) == 0) {
                x0 = t1;
                goto L_2194574;
            }
            MEM32(MEM64(t1 + 0x18) + 0x28) = f8;
            if (MEM8(x20 + 0x7FB) != 0) goto L_21944E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_21944E4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21944F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21944F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194574;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) == 0) goto L_2194574;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) + 0x20) == 0) goto L_2194574;
            MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) + 0x20) + 0x30) = f8;
            if (MEM8(x20 + 0x7FB) != 0) goto L_2194534;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x20 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_2194534:
            if (MEM32(x0 + 0xE0) != 0) goto L_2194544;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_2194544:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194574;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) == 0) goto L_2194574;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) + 0x20);
                goto L_2194574;
            }
            Imphenzia.SpaceForUnity.StaticStars.UpdateMaterial(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) + 0x20)); // tail call
            return;
            L_2194574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2194578 Offset: 0x2194578
        private void NebulaCountSliderValueChanged(float value)
        {
            if ((*(0x3B0C212) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21945B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C212) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21945B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21945C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21945C0:
            if (*(0x3B067FB) != 0) goto L_21945E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21945E0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21945F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21945F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194648;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_2194648;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetOrCreateCustomAppearanceSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (t1 == 0) {
                x0 = t1;
                goto L_2194648;
            }
            if (MEM64(t1 + 0x18) == 0) {
                x0 = t1;
                goto L_2194648;
            }
            MEM32(MEM64(t1 + 0x18) + 0x20) = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
            return;
            L_2194648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219464C Offset: 0x219464C
        private void EnterSectorSeedValueConfirm(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue)
        {
            local_8 = newValue;
            if ((*(0x3B0C213) & 1) != 0) {
                x0 = this;
                x19 = this;
                x2 = enteredValue;
                x20 = enteredValue;
                x21 = newValue;
                x3 = newValue;
                goto L_21946A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0C213) = 1;
            L_21946A4:
            if ((newValue & 0xff) == 0) goto L_21947EC;
            if ((enteredValue & 1) == 0) goto L_21947EC;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(methodof(System.Nullable<int>.get_Value()));
                goto L_21946E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Nullable<int>.get_Value()));
            L_21946E4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2194704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2194704:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2194718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2194718:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194800;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_2194800;
            if (x20 == MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x60)) goto L_21947EC;
            if (MEM32(x0 + 0xE0) != 0) goto L_2194744;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2194744:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2194760;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2194760:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2194774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2194774:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194800;
            t2 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = t2;
                goto L_2194800;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x60) = t2;
            if (MEM8(x22 + 0x7FB) != 0) goto L_21947B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21947B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21947C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21947C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194800;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_2194800;
            }
            Pixelfactor.IP.Engine.Sector.GenerateSpaceBackground(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.RefreshCurrentSeedText(this);
            L_21947EC:
            return;
            L_2194800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2193A58 Offset: 0x2193A58
        private void CreateNebulaColourToggles()
        {
            if ((*(0x3B0C214) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0c000;
                x20 = this;
                goto L_2193B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Globalization.CultureInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.NebulaColourToggle));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.NebulaColour));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.NebulaColour));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c__DisplayClass19_0.<CreateNebulaColourToggles>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c__DisplayClass19_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C214) = 1;
            x19 = 0x3b0c000;
            L_2193B4C:
            if (this.nebulaColourToggles == 0) goto L_2193FF4;
            MEM32(this.nebulaColourToggles + 0x18) = 0;
            MEM32(this.nebulaColourToggles + 0x1C) = (MEM32(this.nebulaColourToggles + 0x1C) + 1);
            if (MEM32(this.nebulaColourToggles + 0x18) < 1) {
                x19 = &slot(typevar(Pixelfactor.IP.Common.NebulaColour));
                x2 = MEM32(this.nebulaColourToggles + 0x18);
                x21 = &slot(typeof(System.Type));
                goto L_2193B88;
            }
            System.Array.Clear(MEM64(this.nebulaColourToggles + 0x10), 0, MEM32(this.nebulaColourToggles + 0x18));
            x19 = &slot(typevar(Pixelfactor.IP.Common.NebulaColour));
            x21 = &slot(typeof(System.Type));
            L_2193B88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x19);
                x21 = &slot(typeof(System.Enum));
                goto L_2193BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x19);
            x21 = &slot(typeof(System.Enum));
            L_2193BA4:
            t1 = System.Type.GetTypeFromHandle(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_2193BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_2193BC8:
            t2 = System.Enum.GetValues(x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_2193FF4;
            }
            t3 = System.Array.GetEnumerator(t2);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_2193FF8;
            }
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x26 = &slot(typeof(Pixelfactor.IP.Common.NebulaColour));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c__DisplayClass19_0));
            L_2193C0C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_2193C3C;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2193C24:
            if (MEM64(x10 - 0x8) == x1) goto L_2193C4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2193C24;
            }
            L_2193C3C:
            il2cpp_helper_0xB00148(x19);
            goto L_2193C58;
            L_2193C4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2193C58:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_2193F24;
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_2193FC4;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                x22 = x0;
                goto L_2193CB4;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2193C9C:
            if (MEM64(x10 - 0x8) == x1) goto L_2193CC4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2193C9C;
            }
            L_2193CB4:
            il2cpp_helper_0xB00148(x19);
            goto L_2193CD4;
            L_2193CC4:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_2193CD4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_2193FC8;
            }
            if (MEM64(MEM64(t5) + 0x40) != MEM64(MEM64(x26) + 0x40)) {
                x0 = t5;
                x1 = MEM64(x26);
                goto L_2193FC0;
            }
            il2cpp_helper_0xB0EA8C(t5);
            MEM32(x22 + 0x10) = MEM32(x0);
            if (MEM32(x0) < 1) goto L_2193C0C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = this.NebulaTogglePrefab;
                goto L_2193D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = this.NebulaTogglePrefab;
            L_2193D2C:
            t6 = UnityEngine.Object.Instantiate<object>(x23);
            if (t6 == 0) {
                x0 = t6;
                goto L_2193FCC;
            }
            t7 = UnityEngine.Component.get_transform(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_2193FD0;
            }
            UnityEngine.Transform.SetParent(t7, this.NebulaColourTogglesRoot);
            t8 = UnityEngine.Component.get_transform(t6);
            if (local_bb17 != 0) {
                x0 = t8;
                x23 = t6;
                x24 = t8;
                goto L_2193D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_bb17 = 1;
            x23 = t6;
            x24 = t8;
            L_2193D8C:
            if (x24 == 0) goto L_2193FD4;
            UnityEngine.Transform.set_localScale(x24, 0);
            if (MEM32(typeof(System.Globalization.CultureInfo) + 0xE0) != 0) goto L_2193DC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Globalization.CultureInfo));
            L_2193DC4:
            t9 = System.Globalization.CultureInfo.get_CurrentCulture();
            if (t9 == 0) {
                x0 = t9;
                goto L_2193FD8;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(t9) + 0x1D8))(t9, MEM64(MEM64(t9) + 0x1E0), x2, x3, x4, x5, x6, x7);
            local_8 = MEM64(x26);
            local_10 = -1;
            local_18 = MEM32(x22 + 0x10);
            t11 = System.Enum.ToString((sp + 8));
            if (t10 == 0) {
                x0 = t11;
                x1 = t11;
                goto L_2193FDC;
            }
            t12 = System.Globalization.TextInfo.ToTitleCase(t10, t11);
            Pixelfactor.IP.UI.ToggleExtensions.SetText(x23, t12);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_2193FE0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, x22, methodof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c__DisplayClass19_0.<CreateNebulaColourToggles>b__0()));
            if (MEM64(x23 + 0x110) == 0) goto L_2193FE4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(x23 + 0x110), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.NebulaColourToggle));
            if (x0 == 0) goto L_2193FE8;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x23);
            MEM32(x0 + 0x18) = MEM32(x22 + 0x10);
            if (this.nebulaColourToggles == 0) goto L_2193FEC;
            MEM32(this.nebulaColourToggles + 0x1C) = (MEM32(this.nebulaColourToggles + 0x1C) + 1);
            if (MEM64(this.nebulaColourToggles + 0x10) == 0) goto L_2193FF0;
            if (MEM64(this.nebulaColourToggles + 0x18) >= MEM32(MEM64(this.nebulaColourToggles + 0x10) + 0x18)) {
                x24 = this.nebulaColourToggles;
                x25 = x0;
                x9 = methodof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>.Add());
                goto L_2193F08;
            }
            MEM32(this.nebulaColourToggles + 0x18) = (MEM64(this.nebulaColourToggles + 0x18) + 1);
            MEM64((MEM64(this.nebulaColourToggles + 0x10) + MEM64(this.nebulaColourToggles + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.nebulaColourToggles + 0x10) + MEM64(this.nebulaColourToggles + 0x18)) + 0x20), x0);
            goto L_2193C0C;
            L_2193F08:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_2193C0C;
            L_2193F24:
            x21 = 0;
            x22 = &slot(typeof(System.IDisposable));
            L_2193F30:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_2193F9C;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x19 = x0;
                goto L_2193F74;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_2193F5C:
            if (MEM64(x10 - 0x8) == x1) goto L_2193F84;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2193F5C;
            }
            L_2193F74:
            il2cpp_helper_0xB00148(x19);
            goto L_2193F90;
            L_2193F84:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2193F90:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2193F9C:
            if (x21 != 0) goto L_2193FFC;
            return;
            L_2193FC0:
            il2cpp_helper_0xB0EE7C(x0);
            L_2193FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2193FFC:
            il2cpp_helper_0xAF5570(x21);
            goto L_2194078;
            L_2194078:
            if (x1 != 1) {
                x20 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21940A4;
            }
            t14 = __cxa_begin_catch(x0);
            __cxa_end_catch(t14);
            x21 = MEM64(t14);
            x22 = &slot(typeof(System.IDisposable));
            goto L_2193F30;
            L_21940A4:
            x21 = 0;
            L_21940A8:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) {
                x19 = x0;
                goto L_2194114;
            }
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x19 = x0;
                goto L_21940EC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_21940D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21940FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21940D4;
            }
            L_21940EC:
            il2cpp_helper_0xB00148(x19);
            goto L_2194108;
            L_21940FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2194108:
            t15 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2194114:
            if (x21 != 0) goto L_2194120;
            _Unwind_Resume(x20);
            L_2194120:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            goto L_21940A8;
        }

        // RVA: 0x2194814 Offset: 0x2194814
        private void CustomSettingsToggleOnValueChanged(bool value)
        {
            if ((*(0x3B0C215) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2194850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C215) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2194850:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2194860;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2194860:
            if (*(0x3B067FB) != 0) goto L_2194880;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2194880:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2194894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2194894:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21948FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21948FC;
            }
            if ((value & 1) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x1 = 0;
                goto L_21948CC;
            }
            Pixelfactor.IP.Engine.Sector.GetOrCreateCustomAppearanceSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21948CC:
            Pixelfactor.IP.Engine.Sector.RemoveCustomSectorAppearanceSettings(x0);
            if (this.CustomSettingsTransform == 0) {
                x0 = this.CustomSettingsTransform;
                goto L_21948FC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.CustomSettingsTransform);
            if (t1 == 0) {
                x0 = t1;
                goto L_21948FC;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_21948FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2194900 Offset: 0x2194900
        private void RefreshCustomSettingsVisible()
        {
            if ((*(0x3B0C216) & 1) != 0) {
                x19 = this;
                goto L_219492C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C216) = 1;
            L_219492C:
            if (this.CustomSettingsTransform == 0) {
                x0 = this.CustomSettingsTransform;
                goto L_21949C8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.CustomSettingsTransform);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219495C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219495C:
            if (*(0x3B067FB) != 0) goto L_219497C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219497C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2194990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2194990:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21949C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21949C8;
            }
            t2 = Pixelfactor.IP.Engine.Sector.get_HasCustomAppearanceSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (x19 == 0) {
                x0 = t2;
                goto L_21949C8;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_21949C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21949CC Offset: 0x21949CC
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            if ((*(0x3B0C217) & 1) != 0) {
                x1 = navigatedForward;
                x19 = navigatedForward;
                x20 = this;
                goto L_2194A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C217) = 1;
            L_2194A08:
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) goto L_2194B0C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2194A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2194A34:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2194A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2194A54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2194A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2194A68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2194B18;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_2194A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_2194A9C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_2194B0C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2194AC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2194AC0:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2194ADC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2194ADC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2194AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2194AF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2194B18;
            }
            Pixelfactor.IP.Engine.EngineASX.CameraOrbitPlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_2194B0C:
            return;
            L_2194B18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2194B1C Offset: 0x2194B1C
        protected override void refresh()
        {
            if ((*(0x3B0C218) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2194B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C218) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2194B6C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2194B88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2194B88:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2194BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2194BA8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2194BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2194BBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194E24;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2194BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2194BE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2194E14;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2194C08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2194C08:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2194C24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2194C24:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2194C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2194C38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194E24;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_2194E24;
            }
            t2 = UnityEngine.Component.GetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.CustomSettingsToggle;
                goto L_2194C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x21 = this.CustomSettingsToggle;
            L_2194C78:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x21 == 0) {
                x0 = t3;
                goto L_2194E24;
            }
            UnityEngine.UI.Toggle.set_isOn(x21, (t3 & 1));
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2194D20;
            Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.RefreshNebulaColourToggles(this, x20);
            if (x20 == 0) goto L_2194E24;
            if (MEM64(x20 + 0x18) == 0) goto L_2194E24;
            if (this.StarsIntensitySlider == 0) {
                x0 = this.StarsIntensitySlider;
                goto L_2194E24;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.StarsIntensitySlider) + 0x428))(this.StarsIntensitySlider, MEM64(MEM64(this.StarsIntensitySlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0x18) == 0) {
                x0 = t5;
                goto L_2194E24;
            }
            if (this.NebulaCountSlider == 0) {
                x0 = this.NebulaCountSlider;
                goto L_2194E24;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.NebulaCountSlider) + 0x428))(this.NebulaCountSlider, MEM64(MEM64(this.NebulaCountSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            L_2194D20:
            Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.RefreshCustomSettingsVisible(this);
            Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.RefreshCurrentSeedText(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.LightIntensitySlider;
                goto L_2194D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.LightIntensitySlider;
            L_2194D44:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2194D60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2194D60:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2194D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2194D74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194E24;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_2194E24;
            if (x20 == 0) goto L_2194E24;
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x438))(x20, MEM64(MEM64(x20) + 0x440), x2, x3, x4, x5, x6, x7);
            if (MEM8(x23 + 0x7FB) != 0) {
                x19 = this.LightRotationSlider;
                goto L_2194DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x19 = this.LightRotationSlider;
            L_2194DC4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2194DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2194DD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2194E24;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_2194E24;
            if (x19 == 0) goto L_2194E24;
            goto MEM64(MEM64(x19) + 0x438); // indirect jump / switch
            L_2194E14:
            return;
            L_2194E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21941DC Offset: 0x21941DC
        private void RefreshCurrentSeedText()
        {
            if ((*(0x3B0C219) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2194210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C219) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2194210:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.CurrentSeedValueLabel;
                goto L_2194224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.CurrentSeedValueLabel;
            L_2194224:
            if (*(0x3B067FB) != 0) goto L_2194244;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2194244:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2194258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2194258:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219429C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_219429C;
            t1 = System.Int32.ToString((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x60));
            if (x19 == 0) {
                x0 = t1;
                goto L_219429C;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_219429C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2194E28 Offset: 0x2194E28
        private void RefreshNebulaColourToggles(CustomSectorAppearance customSector)
        {
            if ((*(0x3B0C21A) & 1) != 0) {
                x1 = customSector;
                x19 = customSector;
                x20 = this;
                goto L_2194E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ChangeSectorAppearanceScreen.NebulaColourToggle>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ChangeSectorAppearanceScreen.NebulaColourToggle>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ChangeSectorAppearanceScreen.NebulaColourToggle>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>.GetEnumerator()));
            *(0x3B0C21A) = 1;
            L_2194E80:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.nebulaColourToggles == 0) {
                x0 = this.nebulaColourToggles;
                goto L_2194F38;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.nebulaColourToggles);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ChangeSectorAppearanceScreen.NebulaColourToggle>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ChangeSectorAppearanceScreen.NebulaColourToggle>.MoveNext()));
            L_2194EC4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2194F0C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_2194F2C;
            }
            if (customSector == 0) {
                x0 = t2;
                goto L_2194F30;
            }
            if (MEM64(customSector + 0x18) == 0) {
                x0 = t2;
                goto L_2194F28;
            }
            if (MEM64(local_18 + 0x10) == 0) {
                x0 = MEM64(local_18 + 0x10);
                goto L_2194F34;
            }
            UnityEngine.UI.Toggle.set_isOn(MEM64(local_18 + 0x10), ((MEM32(MEM64(customSector + 0x18) + 0x14) & MEM32(local_18 + 0x18)) != 0 ? 1 : 0));
            goto L_2194EC4;
            L_2194F0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2194F18:
            return;
            L_2194F28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2194F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2194F30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2194F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2194F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2194F50;
            L_2194F50:
            if (x1 != 1) {
                x19 = x0;
                goto L_2194F8C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_2194F18;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_2194F8C:
            x20 = 0;
            goto L_2194F98;
            L_2194F98:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2194FB8;
            _Unwind_Resume(x19);
            L_2194FB8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2194FC4 Offset: 0x2194FC4
        public void .ctor()
        {
            if ((*(0x3B0C21B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>));
                goto L_2195004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>));
            *(0x3B0C21B) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ChangeSectorAppearanceScreen.NebulaColourToggle>));
            L_2195004:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2195048;
            System.Collections.Generic.List<object>.ctor(x0);
            this.nebulaColourToggles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x110), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_2195048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
