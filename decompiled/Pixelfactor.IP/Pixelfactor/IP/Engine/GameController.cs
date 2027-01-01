// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1108
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class GameController : MonoBehaviour
    {
        // ---- Fields ----
        public InputActionAsset InputActionAsset; // 0x18
        public EventSystem EventSystem; // 0x20
        public bool AutoTurnEnabled; // 0x28
        public string SupportEmail; // 0x30
        public PlayerOptionConstants PlayerOptionConstants; // 0x38
        public PlayerOptions PlayerOptions; // 0x40
        public IPProduct GodModeRequiredProduct; // 0x48
        public string DefaultPilotTitle; // 0x50
        public string DefaultFactionName; // 0x58
        public string DefaultFactionShortName; // 0x60
        public TextAsset CustomSectorNamesTextAsset; // 0x68
        private List<string> <CustomSectorNames>k__BackingField; // 0x70
        public bool AllowScreenFade; // 0x78
        public string DialogEventsPath; // 0x80
        public AvatarController AvatarController; // 0x88
        public Sprite ContextOptionsSprite; // 0x90
        public float CameraDragRotateSensitivity; // 0x98
        public float CameraDragRotateSensitityMultiplierStandalone; // 0x9C
        public float MinUIScaleValue; // 0xA0
        public float MaxUIScaleValue; // 0xA4
        public float UISafeAreaTop; // 0xA8
        public float UISafeAreaBottom; // 0xAC
        public float UISafeAreaLeft; // 0xB0
        public float UISafeAreaRight; // 0xB4
        public GameData GameData; // 0xB8
        private double <RealDeltaTime>k__BackingField; // 0xC0
        private double <LastRealTime>k__BackingField; // 0xC8
        public Faction GenericFactionPrefab; // 0xD0
        public Faction PlayerFactionPrefab; // 0xD8
        public AudioSource EjectPassengerAudioSource; // 0xE0
        public int CurrentQualityLevel; // 0xE8
        public TextAsset NatoAlphabetFile; // 0xF0
        public TextAsset GreekAlphabetFile; // 0xF8
        public string[] GreekAlphabet; // 0x100
        public string[] GreekAlphabetTitleCase; // 0x108
        public string[] NatoAlphabet; // 0x110
        public string[] NatoAlphabetTitleCase; // 0x118
        public string[] CountNames; // 0x120
        public string[] CountNamesTitleCase; // 0x128
        public SectorNamer SectorNamer; // 0x130
        public WorldBlueprint WorldBlueprintToGenerate; // 0x138
        private AutoSaveSettings autoSaveSettings; // 0x140
        private SandboxPlayerSettings sandboxPlayerSettings; // 0x148
        public string DefaultUnitModelName; // 0x150
        public ScreenScaler ScreenScaler; // 0x158
        private UIController uiController; // 0x160
        public UnitClasses UnitClasses; // 0x168
        public CargoClasses CargoClasses; // 0x170
        public LoadedActiveUnitPrefabCache ActiveUnitPrefabCache; // 0x178
        public const string AutoSaveNumKey = "autosave_num";
        private bool isFirstRun; // 0x180
        private const string firstRunKey = "first_run";
        public PurchaserBridge PurchaseBridge; // 0x188
        public Color StoreDefaultColor; // 0x190
        public Color StorePurchasedColor; // 0x1A0
        public ScenarioInfo MainMenuScenario; // 0x1B0
        public ScenarioInfo CustomScenarioInfo; // 0x1B8
        public ScenarioInfo SandboxScenarioInfo; // 0x1C0
        public bool AllScenariosUnlocked; // 0x1C8
        private Camera mainCamera; // 0x1D0
        private HudCamera hudCamera; // 0x1D8
        private AudioSource mainCameraAudioSource; // 0x1E0
        public IAPTestReponse IAPTestResponse; // 0x1E8
        private Vector3 lastMainCameraPosition; // 0x1F0
        public Vector3 MainCameraVelocity; // 0x1FC
        public SkyboxCamera SkyboxCamera; // 0x208
        public Camera PlanetCamera; // 0x210
        public float MinCanvasRefHeight; // 0x218
        public float MaxCanvasRefHeight; // 0x21C
        public const bool DefaultTiltControlEnabled = False;
        public const float DefaultTiltSensitivity = 18;
        public const float DefaultTouchTurnRadius = 100;
        public const float DefaultCanvasHeight01 = 0;
        public const float MaxTouchTurnRadius = 200;
        public const float MinTouchTurnRadius = 30;
        public const float MinTiltSensitivity = 4;
        public const float MaxTiltSensitivity = 24;
        public const float TiltResponsiveness = 2;
        public static float TargetScreenHeightInches; // 0x0
        private static GameController instance; // 0x8
        private Sector[] allSectors; // 0x220
        private UnitClass[] loadedUnitClasses; // 0x228
        public Color[] CompletionColors; // 0x230
        public GameCombatDifficultyLevel DefaultCombatDifficultyLevel; // 0x238
        public float DefaultMusicVolume; // 0x240
        public GameCombatDifficultyLevel CombatDifficultyLevel; // 0x248
        public string CombatDifficultyLevelKey; // 0x250
        public GameCombatDifficultyLevel[] CombatDifficultyLevels; // 0x258
        public float FadedScreenAlpha; // 0x260
        public bool GameSaveEnabled; // 0x264
        public GameSettings GameSettings; // 0x268
        public bool IgnoreScenarioPrereqs; // 0x270
        public float CanvasHeight01; // 0x274
        public string CanvasHeight01Key; // 0x278
        public ScenarioInfo LastAttemptedScenario; // 0x280
        public bool LastAttemptedScenarionCompleted; // 0x288
        public GameController.EngineLaunchSource LaunchOrigin; // 0x28C
        public Camera MainCameraPrefab; // 0x290
        public string MasterVolumeKey; // 0x298
        public string RespawnOnDeathKey; // 0x2A0
        public LayerMask AsteroidMask; // 0x2A8
        public LayerMask ShipsMask; // 0x2AC
        public LayerMask MissileLayer; // 0x2B0
        public LayerMask SelectableMask; // 0x2B4
        public LayerMask DamageableMask; // 0x2B8
        public LayerMask ShipsAndStationsMask; // 0x2BC
        public LayerMask ShipsStationsAndMissilesMask; // 0x2C0
        public LayerMask StaticNonOverlappingMask; // 0x2C4
        public LayerMask AIScanMask; // 0x2C8
        public LayerMask StationsMask; // 0x2CC
        public LayerMask CargoLayer; // 0x2D0
        public LayerMask NonOVerlappingUnitsMask; // 0x2D4
        public LayerMask AsteroidClusterMask; // 0x2D8
        public LayerMask StationsAndWormholesMask; // 0x2DC
        public LayerMask MineMask; // 0x2E0
        public LayerMask AsteroidClusterPlacementCheckMask; // 0x2E4
        public LayerMask UnitGasCloudMask; // 0x2E8
        public LayerMask DamageObjectMask; // 0x2EC
        public SimpleMusicPlayer MusicPlayer; // 0x2F0
        public string MusicVolumeKey; // 0x2F8
        public bool AutoCloseInGameMenu; // 0x300
        public string DefaultPilotName; // 0x308
        public const string DefaultPilotNameValue = "Player";
        public string KeyBindingOverridesKey; // 0x310
        public string DefaultPilotNameKey; // 0x318
        public string DefaultPilotTitleKey; // 0x320
        public string DefaultFactionNameKey; // 0x328
        public string DefaultFactionShortNameKey; // 0x330
        public string AutoCloseInGameMenuKey; // 0x338
        public bool PlayButtonSounds; // 0x340
        public string PlayButtonSoundsKey; // 0x348
        public bool PreferCameraLock; // 0x350
        public string PreferCameraLockKey; // 0x358
        public bool AutoTargetHostiles; // 0x360
        public string AutoTargetHostilesKey; // 0x368
        public const bool DefaultAutoTargetHostiles = True;
        private Dictionary<int, ScenarioInfo> scenarioInfoMap; // 0x370
        public ScenarioLoaderUI ScenarioLoader; // 0x378
        public bool ShipTrails; // 0x380
        public ScenarioInfo SkirmishScenarioInfo; // 0x388
        public bool SpaceFogEnabled; // 0x390
        public bool LightingFXEnabled; // 0x391
        public const bool DefaultLightingFXEnabled = True;
        public const bool DefaultSpaceFogEnabled = True;
        public const bool DefaultRenderCloakedShipOutlinesEnabled = True;
        public float HypersleepTimeMultiplier; // 0x394
        public string HypersleepTimeMultiplierKey; // 0x398
        public string UISafeAreaTopKey; // 0x3A0
        public string UISafeAreaBottomKey; // 0x3A8
        public string UISafeAreaLeftKey; // 0x3B0
        public string UISafeAreaRightKey; // 0x3B8
        public string GraphicsQualityLevelKey; // 0x3C0
        public int DefaultQualityLevel; // 0x3C8
        public bool RenderCloakedShipOutlinesEnabled; // 0x3CC
        public string RenderCloakedShipOutlinesKey; // 0x3D0
        public string SpaceFogEnabledKey; // 0x3D8
        public string LightingFXEnabledKey; // 0x3E0
        public float TiltControlDefaultAccelerationX; // 0x3E8
        public string TiltControlDefaultAccelerationXKey; // 0x3F0
        public string CameraDragRotateSensitivityKey; // 0x3F8
        public bool TiltControlEnabled; // 0x400
        public const bool DefaultForceTouchInputEnabled = False;
        public bool ForceTouchInputEnabled; // 0x401
        public string TiltControlEnabledKey; // 0x408
        public string ForceTouchInputEnabledKey; // 0x410
        public float TiltPower; // 0x418
        public float TiltSensitivity; // 0x41C
        public string TiltSensitivityKey; // 0x420
        public float TouchTurnPower; // 0x428
        public float TouchTurnRadius; // 0x42C
        public string TouchTurnRadiusKey; // 0x430
        public LayerMask WormholeMask; // 0x438
        public int DetectableLayer; // 0x43C
        public bool ForceLeftClickTargetting; // 0x440
        public bool RespawnOnDeath; // 0x441
        private Nullable<double> <DebounceEventSystemTime>k__BackingField; // 0x448

        // ---- Methods ----

        // RVA: 0x1F16104 Offset: 0x1F16104
        public List<string> get_CustomSectorNames()
        {
            return this.<CustomSectorNames>k__BackingField;
        }

        // RVA: 0x1F1610C Offset: 0x1F1610C
        private void set_CustomSectorNames(List<string> value)
        {
            this.<CustomSectorNames>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1F16114 Offset: 0x1F16114
        public float GetCameraDragRotateSensitivityMultiplier()
        {
            return this;
        }

        // RVA: 0x1F1611C Offset: 0x1F1611C
        public double get_RealDeltaTime()
        {
            return this;
        }

        // RVA: 0x1F16124 Offset: 0x1F16124
        private void set_RealDeltaTime(double value)
        {
            this.<RealDeltaTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1F1612C Offset: 0x1F1612C
        public double get_RealDeltaTimeFloat()
        {
            return this;
        }

        // RVA: 0x1F1613C Offset: 0x1F1613C
        public double get_LastRealTime()
        {
            return this;
        }

        // RVA: 0x1F16144 Offset: 0x1F16144
        private void set_LastRealTime(double value)
        {
            this.<LastRealTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1F1614C Offset: 0x1F1614C
        public Camera get_MainCamera()
        {
            return this.mainCamera;
        }

        // RVA: 0x1F16154 Offset: 0x1F16154
        public HudCamera get_HudCamera()
        {
            return this.hudCamera;
        }

        // RVA: 0x1F1615C Offset: 0x1F1615C
        public AudioSource get_MainCameraAudioSource()
        {
            return this.mainCameraAudioSource;
        }

        // RVA: 0x1F16164 Offset: 0x1F16164
        public float get_InterfaceSize()
        {
            return this;
        }

        // RVA: 0x1F1616C Offset: 0x1F1616C
        public static GameController get_Instance()
        {
            if ((*(0x3B0AB2C) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F1619C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB2C) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F1619C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F161B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F161B0:
            return MEM64(MEM64(x0 + 0xB8) + 0x8);
        }

        // RVA: 0x1F161C4 Offset: 0x1F161C4
        public int get_CombatDifficultyLevelIndex()
        {
            if ((*(0x3B0AB2D) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<GameCombatDifficultyLevel>()));
                goto L_1F161F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<GameCombatDifficultyLevel>()));
            *(0x3B0AB2D) = 1;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<GameCombatDifficultyLevel>()));
            L_1F161F8:
            return Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(this.CombatDifficultyLevels, this.CombatDifficultyLevel); // tail call
        }

        // RVA: 0x1F16210 Offset: 0x1F16210
        public void set_CombatDifficultyLevelIndex(int value)
        {
            if ((*(0x3B0AB2E) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_1F1624C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB2E) = 1;
            L_1F1624C:
            if (this.CombatDifficultyLevels == 0) goto L_1F16338;
            if (MEM32(this.CombatDifficultyLevels + 0x18) <= value) goto L_1F1633C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64((this.CombatDifficultyLevels + value) + 0x20);
                x21 = this.CombatDifficultyLevel;
                goto L_1F16284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64((this.CombatDifficultyLevels + value) + 0x20);
            x21 = this.CombatDifficultyLevel;
            L_1F16284:
            t1 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t1 & 1) == 0) goto L_1F1632C;
            MEM64((this + 0x248)) = x20;
            IL2CPP_WRITE_BARRIER((this + 0x248), x20);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F162C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F162C4:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F1632C;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F162DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F162DC:
            if (*(0x3B067FB) != 0) goto L_1F162FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F162FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F16310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F16310:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F16338;
            }
            Pixelfactor.IP.Engine.EngineASX.OnCombatDifficultyChanged(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1F1632C:
            return;
            L_1F16338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1633C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F16340 Offset: 0x1F16340
        public void RestoreToDefaultDifficultyLevel()
        {
            this.CombatDifficultyLevel = this.DefaultCombatDifficultyLevel;
            IL2CPP_WRITE_BARRIER((this + 0x248), this.DefaultCombatDifficultyLevel); // tail call
            return;
        }

        // RVA: 0x1F16354 Offset: 0x1F16354
        public bool get_IsTiltControlEnabled()
        {
            t1 = Pixelfactor.IP.UI.UI.get_IsMobileDevice();
            if ((t1 & 1) == 0) goto L_1F16378;
            x0 = (this.TiltControlEnabled != 0 ? 1 : 0);
            goto L_1F1637C;
            L_1F16378:
            x0 = 0;
            L_1F1637C:
            return x0;
        }

        // RVA: 0x1F16384 Offset: 0x1F16384
        public IEnumerable<ScenarioInfo> get_LoadedScenarioInfos()
        {
            if ((*(0x3B0AB2F) & 1) != 0) {
                x19 = this;
                goto L_1F163B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ScenarioInfo>.get_Values()));
            *(0x3B0AB2F) = 1;
            L_1F163B0:
            if (this.scenarioInfoMap == 0) {
                x0 = this.scenarioInfoMap;
                goto L_1F163D0;
            }
            return System.Collections.Generic.Dictionary<int, object>.get_Values(this.scenarioInfoMap); // tail call
            L_1F163D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F163D4 Offset: 0x1F163D4
        public UnitClass[] get_LoadedUnitClasses()
        {
            return this.loadedUnitClasses;
        }

        // RVA: 0x1F163DC Offset: 0x1F163DC
        public float get_TiltSensitivityNorm()
        {
            if ((*(0x3B0AB30) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F16414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB30) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F16414:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = this.TiltSensitivity;
                x0 = MEM64(x20);
                goto L_1F16428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = this.TiltSensitivity;
            L_1F16428:
            return x0;
        }

        // RVA: 0x1F1645C Offset: 0x1F1645C
        public void set_TiltSensitivityNorm(float value)
        {
            if ((*(0x3B0AB31) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F16498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB31) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F16498:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F164A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F164A8:
            this.TiltSensitivity = (f8 >= 0 ? ((min(f8, ?) * ?) + ?) : ?);
            return;
        }

        // RVA: 0x1F16500 Offset: 0x1F16500
        public float get_TouchTurnRadiusNorm()
        {
            if ((*(0x3B0AB32) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F16538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB32) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F16538:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = this.TouchTurnRadius;
                x0 = MEM64(x20);
                goto L_1F1654C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = this.TouchTurnRadius;
            L_1F1654C:
            return x0;
        }

        // RVA: 0x1F16588 Offset: 0x1F16588
        public void set_TouchTurnRadiusNorm(float value)
        {
            if ((*(0x3B0AB33) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F165C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB33) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F165C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F165D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F165D4:
            this.TouchTurnRadius = (f8 >= 0 ? ((min(f8, ?) * 0x432a0000) + ?) : ?);
            return;
        }

        // RVA: 0x1F16634 Offset: 0x1F16634
        public Sector[] get_AllSectors()
        {
            return this.allSectors;
        }

        // RVA: 0x1F16448 Offset: 0x1F16448
        public static float GetTiltSensitivityNorm(float value)
        {
            return value;
        }

        // RVA: 0x1F164DC Offset: 0x1F164DC
        public static float GetTiltSensitivityFromNorm(float normalizedValue)
        {
            return normalizedValue;
        }

        // RVA: 0x1F16570 Offset: 0x1F16570
        public static float GetTouchTurnRadiusNorm(float value)
        {
            return value;
        }

        // RVA: 0x1F1660C Offset: 0x1F1660C
        public static float GetTouchTurnRadiusFromNorm(float normalizedValue)
        {
            return normalizedValue;
        }

        // RVA: 0x1F1663C Offset: 0x1F1663C
        public void QuitToMainMenu()
        {
            if ((*(0x3B0AB34) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1F16694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Moving to main menu" /* string literal */);
            *(0x3B0AB34) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1F16694:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot("Moving to main menu" /* string literal */);
                goto L_1F166B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot("Moving to main menu" /* string literal */);
            L_1F166B4:
            UnityEngine.Debug.Log(MEM64(x21));
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F166D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F166D0:
            if (*(0x3B067FB) != 0) goto L_1F166F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F166F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F1670C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F1670C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F16728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F16728:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F16760;
            }
            if (x20 == 0) {
                x0 = t1;
                goto L_1F167C4;
            }
            Pixelfactor.IP.Engine.EngineASX.SetCameraParticleSystemsActive(x20, 0);
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(x20, 0);
            L_1F16760:
            if (*(0x3B067FC) != 0) goto L_1F16780;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F16780:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F167C4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1F167C4;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60));
            if (this.ScenarioLoader == 0) {
                x0 = this.ScenarioLoader;
                goto L_1F167C4;
            }
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(this.ScenarioLoader, this.MainMenuScenario); // tail call
            L_1F167C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F167C8 Offset: 0x1F167C8
        public float get_InterfaceReferenceHeight()
        {
            if ((*(0x3B0AB35) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F167FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB35) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F167FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F16810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F16810:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F16858;
            return x0;
            L_1F16858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1685C Offset: 0x1F1685C
        public void SavePlayerPrefs()
        {
            if ((*(0x3B0AB36) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F1689C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB36) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F1689C:
            UnityEngine.AudioListener.get_volume();
            UnityEngine.PlayerPrefs.SetFloat(this.MasterVolumeKey, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MusicVolumeKey;
                x21 = this.MusicPlayer;
                goto L_1F168CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MusicVolumeKey;
            x21 = this.MusicPlayer;
            L_1F168CC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F168F0;
            if (this.MusicPlayer == 0) {
                x0 = t1;
                goto L_1F16D74;
            }
            x8 = (this.MusicPlayer + 0x28);
            goto L_1F168F4;
            L_1F168F0:
            x8 = (this + 0x240);
            L_1F168F4:
            UnityEngine.PlayerPrefs.SetFloat(x20, 0);
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = this.PlayButtonSoundsKey;
                x21 = this.PlayButtonSounds;
                goto L_1F16924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = this.PlayButtonSoundsKey;
            x21 = this.PlayButtonSounds;
            L_1F16924:
            t2 = Pixelfactor.IP.Helper.BoolTo01((x21 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t2);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t3 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x2B));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0xE0), t3);
            t4 = Pixelfactor.IP.Helper.BoolTo01(this.SpaceFogEnabled);
            UnityEngine.PlayerPrefs.SetInt(this.SpaceFogEnabledKey, t4);
            t5 = Pixelfactor.IP.Helper.BoolTo01(this.RenderCloakedShipOutlinesEnabled);
            UnityEngine.PlayerPrefs.SetInt(this.RenderCloakedShipOutlinesKey, t5);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t6 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x1D));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0xC8), t6);
            t7 = Pixelfactor.IP.Helper.BoolTo01(this.LightingFXEnabled);
            UnityEngine.PlayerPrefs.SetInt(this.LightingFXEnabledKey, t7);
            t8 = Pixelfactor.IP.Helper.BoolTo01(this.PreferCameraLock);
            UnityEngine.PlayerPrefs.SetInt(this.PreferCameraLockKey, t8);
            t9 = Pixelfactor.IP.Helper.BoolTo01(this.AutoTargetHostiles);
            UnityEngine.PlayerPrefs.SetInt(this.AutoTargetHostilesKey, t9);
            t10 = Pixelfactor.IP.Helper.BoolTo01(this.TiltControlEnabled);
            UnityEngine.PlayerPrefs.SetInt(this.TiltControlEnabledKey, t10);
            t11 = Pixelfactor.IP.Helper.BoolTo01(this.ForceTouchInputEnabled);
            UnityEngine.PlayerPrefs.SetInt(this.ForceTouchInputEnabledKey, t11);
            UnityEngine.PlayerPrefs.SetFloat(this.TiltSensitivityKey, 0);
            UnityEngine.PlayerPrefs.SetFloat(this.TiltControlDefaultAccelerationXKey, 0);
            UnityEngine.PlayerPrefs.SetFloat(this.TouchTurnRadiusKey, 0);
            t12 = Pixelfactor.IP.Helper.BoolTo01(this.AutoCloseInGameMenu);
            UnityEngine.PlayerPrefs.SetInt(this.AutoCloseInGameMenuKey, t12);
            t13 = UnityEngine.QualitySettings.GetQualityLevel();
            UnityEngine.PlayerPrefs.SetInt(this.GraphicsQualityLevelKey, t13);
            t14 = Pixelfactor.IP.Helper.BoolTo01(this.RespawnOnDeath);
            UnityEngine.PlayerPrefs.SetInt(this.RespawnOnDeathKey, t14);
            UnityEngine.PlayerPrefs.SetFloat(this.UISafeAreaTopKey, 0);
            UnityEngine.PlayerPrefs.SetFloat(this.UISafeAreaBottomKey, 0);
            UnityEngine.PlayerPrefs.SetFloat(this.UISafeAreaLeftKey, 0);
            UnityEngine.PlayerPrefs.SetFloat(this.UISafeAreaRightKey, 0);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t15 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x18));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x18), t15);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t16 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x19));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x20), t16);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t17 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x1A));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x28), t17);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t18 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x1C));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x78), t18);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t19 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x1B));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x70), t19);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t20 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x20));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x98), t20);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t21 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x1F));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x88), t21);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            if (this.PlayerOptions == 0) goto L_1F16D74;
            t22 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptions + 0x1E));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0x80), t22);
            UnityEngine.PlayerPrefs.SetFloat(this.CameraDragRotateSensitivityKey, 0);
            if (this.PlayerOptionConstants == 0) goto L_1F16D74;
            t23 = UnityEngine.Application.get_targetFrameRate();
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0xC0), t23);
            Pixelfactor.IP.Engine.GameController.SaveAutoSaveSettings(this);
            UnityEngine.PlayerPrefs.SetString(this.DefaultPilotNameKey, this.DefaultPilotName);
            UnityEngine.PlayerPrefs.SetString(this.DefaultPilotTitleKey, this.DefaultPilotTitle);
            UnityEngine.PlayerPrefs.SetString(this.DefaultFactionNameKey, this.DefaultFactionName);
            UnityEngine.PlayerPrefs.SetString(this.DefaultFactionShortNameKey, this.DefaultFactionShortName);
            UnityEngine.PlayerPrefs.SetFloat(this.CanvasHeight01Key, 0);
            Pixelfactor.IP.Engine.GameController.SaveCombatDifficultyPreference(this);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_1F16D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F16F20 Offset: 0x1F16F20
        private void SaveFullScreenPlayerPref()
        {
            if (this.PlayerOptionConstants == 0) {
                x0 = this;
                goto L_1F16F4C;
            }
            t1 = UnityEngine.Screen.get_fullScreenMode();
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.PlayerOptionConstants + 0xB0), t1); // tail call
            return;
            L_1F16F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F16E74 Offset: 0x1F16E74
        public void SaveCombatDifficultyPreference()
        {
            if ((*(0x3B0AB37) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F16EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB37) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F16EA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F16EB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F16EB8:
            if (*(0x3B07B16) != 0) goto L_1F16ED8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F16ED8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F16EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F16EEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F16F1C;
            t1 = Pixelfactor.IP.Engine.GameController.get_CombatDifficultyLevelIndex(this);
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x250), t1); // tail call
            return;
            L_1F16F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F16F50 Offset: 0x1F16F50
        public void SaveSandboxPlayerSettings()
        {
            if ((*(0x3B0AB38) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F16F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0AB38) = 1;
            x20 = 0x3b0a000;
            L_1F16F7C:
            if (this.sandboxPlayerSettings == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.sandboxPlayerSettings + 0x18), MEM32(this.sandboxPlayerSettings + 0xEC));
            if (MEM64((this + 0x148)) == 0) goto L_1F172D8;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM64(MEM64((this + 0x148)) + 0x20);
                x20 = (this + 0x148);
                x21 = MEM8(MEM64((this + 0x148)) + 0xF4);
                goto L_1F16FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM64(MEM64((this + 0x148)) + 0x20);
            x20 = (this + 0x148);
            x21 = MEM8(MEM64((this + 0x148)) + 0xF4);
            L_1F16FC0:
            t1 = Pixelfactor.IP.Helper.BoolTo01((x21 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x19, t1);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t2 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0xF5));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x28), t2);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t3 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x104));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x58), t3);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t4 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x105));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x60), t4);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t5 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x106));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x68), t5);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0x70), 0);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0x78), 0);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x80), MEM32(MEM64(x20) + 0x114));
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x88), MEM32(MEM64(x20) + 0x110));
            if (MEM64(x20) == 0) goto L_1F172D8;
            t6 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x120));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0xA0), t6);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0xA8), 0);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x90), MEM32(MEM64(x20) + 0x118));
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x98), MEM32(MEM64(x20) + 0x11C));
            if (MEM64(x20) == 0) goto L_1F172D8;
            t7 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x128));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0xD8), t7);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t8 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x129));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0xE0), t8);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t9 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x12B));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0xB8), t9);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t10 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x12A));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0xB0), t10);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t11 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x12C));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0xC0), t11);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0xC8), 0);
            if (MEM64(x20) == 0) goto L_1F172D8;
            t12 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(x20) + 0x134));
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0xD0), t12);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetInt(MEM64(MEM64(x20) + 0x30), MEM32(MEM64(x20) + 0xF0));
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0x38), 0);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0x40), 0);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0x48), 0);
            if (MEM64(x20) == 0) goto L_1F172D8;
            UnityEngine.PlayerPrefs.SetFloat(MEM64(MEM64(x20) + 0x50), 0); // tail call
            return;
            L_1F172D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F16D78 Offset: 0x1F16D78
        public void SaveAutoSaveSettings()
        {
            if ((*(0x3B0AB39) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F16DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0AB39) = 1;
            L_1F16DA4:
            if (this.autoSaveSettings == 0) goto L_1F16E5C;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM64(this.autoSaveSettings + 0x40);
                x21 = MEM8(this.autoSaveSettings + 0x38);
                goto L_1F16DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM64(this.autoSaveSettings + 0x40);
            x21 = MEM8(this.autoSaveSettings + 0x38);
            L_1F16DCC:
            t1 = Pixelfactor.IP.Helper.BoolTo01((x21 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            if (this.autoSaveSettings == 0) goto L_1F16E5C;
            t2 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.autoSaveSettings + 0x48));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.autoSaveSettings + 0x50), t2);
            if (this.autoSaveSettings == 0) goto L_1F16E5C;
            t3 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.autoSaveSettings + 0x18));
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.autoSaveSettings + 0x20), t3);
            if (this.autoSaveSettings == 0) goto L_1F16E5C;
            UnityEngine.PlayerPrefs.SetInt(MEM64(this.autoSaveSettings + 0x30), MEM32(this.autoSaveSettings + 0x28)); // tail call
            return;
            L_1F16E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F16E60 Offset: 0x1F16E60
        public void SaveCanvasHeight()
        {
            UnityEngine.PlayerPrefs.SetFloat(this.CanvasHeight01Key, 0); // tail call
            return;
        }

        // RVA: 0x1F172DC Offset: 0x1F172DC
        public void ApplyResolution(FullScreenMode fullScreenMode)
        {
            t1 = UnityEngine.Screen.get_width();
            t2 = UnityEngine.Screen.get_height();
            t3 = UnityEngine.Screen.get_currentResolution();
            local_0 = t3;
            local_8 = x1;
            t4 = UnityEngine.Resolution.get_refreshRate(sp);
            UnityEngine.Screen.SetResolution(t1, t2, fullScreenMode, t4);
            return;
        }

        // RVA: 0x1F17348 Offset: 0x1F17348
        public void ApplyResolution(bool fullScreen)
        {
            t1 = Pixelfactor.IP.Engine.GameController.GetFullScreenMode(this, (fullScreen & 1));
            Pixelfactor.IP.Engine.GameController.ApplyResolution(t1, t1); // tail call
            return;
        }

        // RVA: 0x1F17360 Offset: 0x1F17360
        public FullScreenMode GetFullScreenMode(bool fullScreen)
        {
            if ((fullScreen & 1) == 0) goto L_1F17380;
            if (this.GameSettings == 0) {
                x0 = this;
                x1 = fullScreen;
                goto L_1F1738C;
            }
            if (MEM64(this.GameSettings + 0xA8) == 0) goto L_1F1738C;
            x0 = MEM32(MEM64(this.GameSettings + 0xA8) + 0x18);
            goto L_1F17384;
            L_1F17380:
            x0 = 3;
            L_1F17384:
            return x0;
            L_1F1738C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F17390 Offset: 0x1F17390
        public void ApplyAllPlayerPrefs()
        {
            if ((*(0x3B0AB3A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1F17404;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<GameCombatDifficultyLevel>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("GameController: Applying player preferences..." /* string literal */);
            *(0x3B0AB3A) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1F17404:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("GameController: Applying player preferences..." /* string literal */);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F17424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("GameController: Applying player preferences..." /* string literal */);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F17424:
            UnityEngine.Debug.Log(MEM64(x20), this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MusicPlayer;
                goto L_1F17448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MusicPlayer;
            L_1F17448:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F17480;
            }
            t2 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.MusicVolumeKey, 0);
            if (this.MusicPlayer == 0) goto L_1F17CD4;
            MEM32(this.MusicPlayer + 0x28) = t2;
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.SetTrackVolumeToMax(this.MusicPlayer);
            L_1F17480:
            if (this.PlayerOptionConstants == 0) goto L_1F17CD4;
            if (this.GameSettings == 0) goto L_1F17CD4;
            if (MEM64(this.GameSettings + 0xA8) == 0) goto L_1F17CD4;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM64(this.PlayerOptionConstants + 0xB8);
                x22 = &slot(typeof(Pixelfactor.IP.Helper));
                x23 = MEM8(MEM64(this.GameSettings + 0xA8) + 0x55);
                goto L_1F174B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM64(this.PlayerOptionConstants + 0xB8);
            x22 = &slot(typeof(Pixelfactor.IP.Helper));
            x23 = MEM8(MEM64(this.GameSettings + 0xA8) + 0x55);
            L_1F174B8:
            t3 = Pixelfactor.IP.Helper.BoolTo01((x23 != 0 ? 1 : 0));
            t4 = UnityEngine.PlayerPrefs.GetInt(x20, t3);
            UnityEngine.Application.set_runInBackground((t4 > 0 ? 1 : 0));
            Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.MasterVolumeKey, 0);
            UnityEngine.AudioListener.set_volume(0);
            t5 = UnityEngine.PlayerPrefs.GetInt(this.PlayButtonSoundsKey, 1);
            this.PlayButtonSounds = (t5 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t5;
                goto L_1F17CD4;
            }
            t6 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0xE0), 1);
            if (this.PlayerOptions == 0) {
                x0 = t6;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x2B) = (t6 > 0 ? 1 : 0);
            t7 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(this.CombatDifficultyLevels, this.DefaultCombatDifficultyLevel);
            t8 = UnityEngine.PlayerPrefs.GetInt(this.CombatDifficultyLevelKey, t7);
            if (this.CombatDifficultyLevels == 0) {
                x0 = t8;
                goto L_1F17CD4;
            }
            Pixelfactor.IP.Engine.GameController.set_CombatDifficultyLevelIndex(this, (t8 < 0 ? 0 : (t8 > MEM32(this.CombatDifficultyLevels + 0x18) ? MEM32(this.CombatDifficultyLevels + 0x18) : t8)));
            t9 = Pixelfactor.IP.Helper.BoolToInt(1);
            t10 = UnityEngine.PlayerPrefs.GetInt(this.SpaceFogEnabledKey, t9);
            this.SpaceFogEnabled = (t10 > 0 ? 1 : 0);
            t11 = Pixelfactor.IP.Helper.BoolToInt(1);
            t12 = UnityEngine.PlayerPrefs.GetInt(this.RenderCloakedShipOutlinesKey, t11);
            this.RenderCloakedShipOutlinesEnabled = (t12 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t12;
                goto L_1F17CD4;
            }
            t13 = Pixelfactor.IP.Helper.BoolToInt(MEM8(this.PlayerOptionConstants + 0xD4));
            t14 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0xC8), t13);
            if (this.PlayerOptions == 0) {
                x0 = t14;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x1D) = (t14 > 0 ? 1 : 0);
            t15 = Pixelfactor.IP.Helper.BoolToInt(1);
            t16 = UnityEngine.PlayerPrefs.GetInt(this.LightingFXEnabledKey, t15);
            this.LightingFXEnabled = (t16 > 0 ? 1 : 0);
            t17 = UnityEngine.PlayerPrefs.GetInt(this.PreferCameraLockKey, 0);
            this.PreferCameraLock = (t17 > 0 ? 1 : 0);
            t18 = Pixelfactor.IP.Helper.BoolToInt(1);
            t19 = UnityEngine.PlayerPrefs.GetInt(this.AutoTargetHostilesKey, t18);
            this.AutoTargetHostiles = (t19 > 0 ? 1 : 0);
            t20 = UnityEngine.PlayerPrefs.GetInt(this.AutoCloseInGameMenuKey, 1);
            this.AutoCloseInGameMenu = (t20 > 0 ? 1 : 0);
            t21 = UnityEngine.PlayerPrefs.GetInt(this.RespawnOnDeathKey, 1);
            this.RespawnOnDeath = (t21 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t21;
                goto L_1F17CD4;
            }
            t22 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0xC0), MEM32(this.PlayerOptionConstants + 0xD0));
            if (this.PlayerOptionConstants == 0) {
                x0 = t22;
                goto L_1F17CD4;
            }
            t23 = System.Linq.Enumerable.Min(MEM64(this.PlayerOptionConstants + 0xD8));
            if (t22 < t23) {
                x0 = t23;
                goto L_1F17738;
            }
            if (this.PlayerOptionConstants == 0) {
                x0 = t23;
                goto L_1F17CD4;
            }
            t24 = System.Linq.Enumerable.Max(MEM64(this.PlayerOptionConstants + 0xD8));
            if (t22 <= t24) {
                x20 = t22;
                goto L_1F17744;
            }
            x0 = t24;
            L_1F17738:
            if (this.PlayerOptionConstants == 0) goto L_1F17CD4;
            x20 = MEM32(this.PlayerOptionConstants + 0xD0);
            L_1F17744:
            UnityEngine.Application.set_targetFrameRate(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ForceTouchInputEnabledKey;
                goto L_1F17764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ForceTouchInputEnabledKey;
            L_1F17764:
            t25 = Pixelfactor.IP.Helper.BoolToInt(0);
            t26 = UnityEngine.PlayerPrefs.GetInt(x20, t25);
            this.ForceTouchInputEnabled = (t26 > 0 ? 1 : 0);
            t27 = Pixelfactor.IP.Helper.BoolToInt(0);
            t28 = UnityEngine.PlayerPrefs.GetInt(this.TiltControlEnabledKey, t27);
            this.TiltControlEnabled = (t28 > 0 ? 1 : 0);
            t29 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.TiltSensitivityKey, 0);
            this.TiltSensitivity = t29;
            t30 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.TouchTurnRadiusKey, 0);
            this.TouchTurnRadius = t30;
            t31 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.CanvasHeight01Key, 0);
            this.CanvasHeight01 = t31;
            t32 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.UISafeAreaTopKey, 0);
            this.UISafeAreaTop = t32;
            t33 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.UISafeAreaBottomKey, 0);
            this.UISafeAreaBottom = t33;
            t34 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.UISafeAreaLeftKey, 0);
            this.UISafeAreaLeft = t34;
            t35 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.UISafeAreaRightKey, 0);
            this.UISafeAreaRight = t35;
            if (this.PlayerOptionConstants == 0) goto L_1F17CD4;
            t36 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x18), 1);
            if (this.PlayerOptions == 0) {
                x0 = t36;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x18) = (t36 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t36;
                goto L_1F17CD4;
            }
            t37 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x20), 1);
            if (this.PlayerOptions == 0) {
                x0 = t37;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x19) = (t37 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t37;
                goto L_1F17CD4;
            }
            t38 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x28), 0);
            if (this.PlayerOptions == 0) {
                x0 = t38;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x1A) = (t38 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t38;
                goto L_1F17CD4;
            }
            t39 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x30), 1);
            if (this.PlayerOptions == 0) {
                x0 = t39;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x21) = (t39 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t39;
                goto L_1F17CD4;
            }
            t40 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x38), 1);
            if (this.PlayerOptions == 0) {
                x0 = t40;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x22) = (t40 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t40;
                goto L_1F17CD4;
            }
            t41 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x40), 1);
            if (this.PlayerOptions == 0) {
                x0 = t41;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x23) = (t41 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t41;
                goto L_1F17CD4;
            }
            t42 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x48), 1);
            if (this.PlayerOptions == 0) {
                x0 = t42;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x27) = (t42 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t42;
                goto L_1F17CD4;
            }
            t43 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x50), 1);
            if (this.PlayerOptions == 0) {
                x0 = t43;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x24) = (t43 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t43;
                goto L_1F17CD4;
            }
            t44 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x58), 1);
            if (this.PlayerOptions == 0) {
                x0 = t44;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x29) = (t44 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t44;
                goto L_1F17CD4;
            }
            t45 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x60), 1);
            if (this.PlayerOptions == 0) {
                x0 = t45;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x25) = (t45 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t45;
                goto L_1F17CD4;
            }
            t46 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x68), 1);
            if (this.PlayerOptions == 0) {
                x0 = t46;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x2A) = (t46 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t46;
                goto L_1F17CD4;
            }
            t47 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x78), 0);
            if (this.PlayerOptions == 0) {
                x0 = t47;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x1C) = (t47 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t47;
                goto L_1F17CD4;
            }
            t48 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x70), 1);
            if (this.PlayerOptions == 0) {
                x0 = t48;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x1B) = (t48 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t48;
                goto L_1F17CD4;
            }
            t49 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptionConstants + 0xA0));
            t50 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x98), t49);
            if (this.PlayerOptions == 0) {
                x0 = t50;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x20) = (t50 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t50;
                goto L_1F17CD4;
            }
            t51 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptionConstants + 0x90));
            t52 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x88), t51);
            if (this.PlayerOptions == 0) {
                x0 = t52;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x1F) = (t52 > 0 ? 1 : 0);
            if (this.PlayerOptionConstants == 0) {
                x0 = t52;
                goto L_1F17CD4;
            }
            t53 = Pixelfactor.IP.Helper.BoolTo01(MEM8(this.PlayerOptionConstants + 0x90));
            t54 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.PlayerOptionConstants + 0x80), t53);
            if (this.PlayerOptions == 0) {
                x0 = t54;
                goto L_1F17CD4;
            }
            MEM8(this.PlayerOptions + 0x1E) = (t54 > 0 ? 1 : 0);
            if (this.GameSettings == 0) {
                x0 = t54;
                goto L_1F17CD4;
            }
            if (MEM64(this.GameSettings + 0x60) == 0) {
                x0 = t54;
                goto L_1F17CD4;
            }
            t55 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.HypersleepTimeMultiplierKey, 0);
            this.HypersleepTimeMultiplier = t55;
            t56 = Pixelfactor.IP.PlayerPrefsHelper.SafeGetFloat(this.CameraDragRotateSensitivityKey, 0);
            this.CameraDragRotateSensitivity = t56;
            Pixelfactor.IP.Engine.GameController.ApplyUISafeArea(x0);
            Pixelfactor.IP.Engine.GameController.ApplyAutoSaveSettings(this);
            Pixelfactor.IP.Engine.GameController.ApplySandboxSettings(this);
            Pixelfactor.IP.Engine.GameController.ApplyQualityLevel(this);
            if (this.ScreenScaler == 0) {
                x0 = this.ScreenScaler;
                goto L_1F17CD4;
            }
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreens(this.ScreenScaler);
            t57 = UnityEngine.PlayerPrefs.GetString(this.DefaultPilotNameKey, this.DefaultPilotName);
            this.DefaultPilotName = t57;
            IL2CPP_WRITE_BARRIER((this + 0x308), t57);
            t58 = UnityEngine.PlayerPrefs.GetString(this.DefaultPilotTitleKey, this.DefaultPilotTitle);
            MEM64((this + 0x50)) = t58;
            IL2CPP_WRITE_BARRIER((this + 0x50), t58);
            t59 = UnityEngine.PlayerPrefs.GetString(this.DefaultFactionNameKey, this.DefaultFactionName);
            MEM64((this + 0x58)) = t59;
            IL2CPP_WRITE_BARRIER((this + 0x58), t59);
            t60 = UnityEngine.PlayerPrefs.GetString(MEM64((this + 0x60) + 0x2D0), this.DefaultFactionShortName);
            MEM64((this + 0x60)) = t60;
            IL2CPP_WRITE_BARRIER((this + 0x60), t60);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F17C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F17C44:
            if (*(0x3B067FB) != 0) goto L_1F17C64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F17C64:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F17C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F17C78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F17C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F17C94:
            t61 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t61 & 1) == 0) goto L_1F17CC4;
            if (x19 == 0) {
                x0 = t61;
                goto L_1F17CD4;
            }
            Pixelfactor.IP.Engine.EngineASX.ApplyAllPlayerPrefs(x19); // tail call
            return;
            L_1F17CC4:
            return;
            L_1F17CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F18210 Offset: 0x1F18210
        private void ApplySandboxSettings()
        {
            if ((*(0x3B0AB3B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F18250;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<SandboxSectorCount>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0AB3B) = 1;
            L_1F18250:
            if (this.sandboxPlayerSettings == 0) goto L_1F18890;
            if (this.GameSettings == 0) goto L_1F18890;
            if (MEM64(this.GameSettings + 0x210) == 0) goto L_1F18890;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(MEM64(MEM64(this.GameSettings + 0x210) + 0x18), MEM64(MEM64(this.GameSettings + 0x210) + 0x20));
            t2 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.sandboxPlayerSettings + 0x18), t1);
            if (MEM64((this + 0x268)) == 0) {
                x0 = t2;
                goto L_1F18890;
            }
            if (MEM64(MEM64((this + 0x268)) + 0x210) == 0) {
                x0 = t2;
                goto L_1F18890;
            }
            if (MEM64(MEM64(MEM64((this + 0x268)) + 0x210) + 0x18) == 0) {
                x0 = t2;
                goto L_1F18890;
            }
            if (MEM64((this + 0x148)) == 0) {
                x0 = t2;
                goto L_1F18890;
            }
            MEM32(MEM64((this + 0x148)) + 0xEC) = (t2 < 0 ? 0 : (t2 > (MEM32(MEM64(MEM64(MEM64((this + 0x268)) + 0x210) + 0x18) + 0x18) - 1) ? (MEM32(MEM64(MEM64(MEM64((this + 0x268)) + 0x210) + 0x18) + 0x18) - 1) : t2));
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM64(MEM64((this + 0x148)) + 0x20);
                x20 = (this + 0x148);
                x21 = (this + 0x268);
                x22 = MEM64((this + 0x148));
                x23 = MEM8(MEM64(MEM64((this + 0x268)) + 0x210) + 0x2C);
                goto L_1F182F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM64(MEM64((this + 0x148)) + 0x20);
            x20 = (this + 0x148);
            x21 = (this + 0x268);
            x22 = MEM64((this + 0x148));
            x23 = MEM8(MEM64(MEM64((this + 0x268)) + 0x210) + 0x2C);
            L_1F182F4:
            t3 = Pixelfactor.IP.Helper.BoolTo01((x23 != 0 ? 1 : 0));
            t4 = UnityEngine.PlayerPrefs.GetInt(x19, t3);
            MEM8(x22 + 0xF4) = (t4 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t4;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t4;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t4;
                goto L_1F18890;
            }
            t5 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x2D));
            t6 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x28), t5);
            MEM8(MEM64(x20) + 0xF5) = (t6 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t6;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t6;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t6;
                goto L_1F18890;
            }
            t7 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x50));
            t8 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0xD8), t7);
            MEM8(MEM64(x20) + 0x128) = (t8 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t8;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t8;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t8;
                goto L_1F18890;
            }
            t9 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x51));
            t10 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0xE0), t9);
            MEM8(MEM64(x20) + 0x129) = (t10 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t10;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t10;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t10;
                goto L_1F18890;
            }
            t11 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x52));
            t12 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0xB8), t11);
            MEM8(MEM64(x20) + 0x12B) = (t12 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t12;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t12;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t12;
                goto L_1F18890;
            }
            t13 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x53));
            t14 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0xB0), t13);
            MEM8(MEM64(x20) + 0x12A) = (t14 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t14;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t14;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t14;
                goto L_1F18890;
            }
            t15 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x54));
            t16 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0xC0), t15);
            MEM8(MEM64(x20) + 0x12C) = (t16 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t16;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t16;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t16;
                goto L_1F18890;
            }
            t17 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0xC8), 0);
            MEM32(MEM64(x20) + 0x130) = (t17 >= 0 ? min(t17, ?) : 0);
            if (MEM64(x20) == 0) goto L_1F18890;
            if (MEM64(x21) == 0) goto L_1F18890;
            if (MEM64(MEM64(x21) + 0x210) == 0) goto L_1F18890;
            t18 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x5C));
            t19 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0xD0), t18);
            MEM8(MEM64(x20) + 0x134) = (t19 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t19;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t19;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t19;
                goto L_1F18890;
            }
            t20 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x40));
            t21 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x58), t20);
            MEM8(MEM64(x20) + 0x104) = (t21 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t21;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t21;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t21;
                goto L_1F18890;
            }
            t22 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x41));
            t23 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x60), t22);
            MEM8(MEM64(x20) + 0x105) = (t23 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t23;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t23;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t23;
                goto L_1F18890;
            }
            t24 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x42));
            t25 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x68), t24);
            MEM8(MEM64(x20) + 0x106) = (t25 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t25;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t25;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t25;
                goto L_1F18890;
            }
            t26 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0x70), 0);
            MEM32(MEM64(x20) + 0x108) = (t26 >= 0 ? min(t26, ?) : 0);
            if (MEM64(x20) == 0) goto L_1F18890;
            if (MEM64(x21) == 0) goto L_1F18890;
            if (MEM64(MEM64(x21) + 0x210) == 0) goto L_1F18890;
            t27 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0x78), 0);
            MEM32(MEM64(x20) + 0x10C) = (t27 >= 0 ? min(t27, ?) : 0);
            if (MEM64(x20) == 0) goto L_1F18890;
            if (MEM64(x21) == 0) goto L_1F18890;
            if (MEM64(MEM64(x21) + 0x210) == 0) goto L_1F18890;
            t28 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x90), MEM32(MEM64(MEM64(x21) + 0x210) + 0x60));
            MEM32(MEM64(x20) + 0x118) = t28;
            if (MEM64(x20) == 0) {
                x0 = t28;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t28;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t28;
                goto L_1F18890;
            }
            t29 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x98), MEM32(MEM64(MEM64(x21) + 0x210) + 0x64));
            MEM32(MEM64(x20) + 0x11C) = t29;
            if (MEM64(x20) == 0) {
                x0 = t29;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t29;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t29;
                goto L_1F18890;
            }
            t30 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(MEM64(x21) + 0x210) + 0x70));
            t31 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0xA0), t30);
            MEM8(MEM64(x20) + 0x120) = (t31 > 0 ? 1 : 0);
            if (MEM64(x20) == 0) {
                x0 = t31;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t31;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t31;
                goto L_1F18890;
            }
            t32 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x80), MEM32(MEM64(MEM64(x21) + 0x210) + 0x68));
            MEM32(MEM64(x20) + 0x114) = t32;
            if (MEM64(x20) == 0) {
                x0 = t32;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t32;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t32;
                goto L_1F18890;
            }
            t33 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x88), MEM32(MEM64(MEM64(x21) + 0x210) + 0x6C));
            MEM32(MEM64(x20) + 0x110) = t33;
            if (MEM64(x20) == 0) {
                x0 = t33;
                goto L_1F18890;
            }
            if (MEM64(x21) == 0) {
                x0 = t33;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t33;
                goto L_1F18890;
            }
            t34 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0xA8), 0);
            MEM32(MEM64(x20) + 0x124) = t34;
            if (MEM64(x20) == 0) goto L_1F18890;
            if (MEM64(x21) == 0) goto L_1F18890;
            if (MEM64(MEM64(x21) + 0x210) == 0) goto L_1F18890;
            t35 = UnityEngine.PlayerPrefs.GetInt(MEM64(MEM64(x20) + 0x30), MEM32(MEM64(MEM64(x21) + 0x210) + 0x28));
            if (MEM64(x20) == 0) {
                x0 = t35;
                goto L_1F18890;
            }
            MEM32(MEM64(x20) + 0xF0) = t35;
            if (MEM64(x21) == 0) {
                x0 = t35;
                goto L_1F18890;
            }
            if (MEM64(MEM64(x21) + 0x210) == 0) {
                x0 = t35;
                goto L_1F18890;
            }
            t36 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0x38), 0);
            MEM32(MEM64(x20) + 0xF8) = t36;
            if (MEM64(x20) == 0) goto L_1F18890;
            if (MEM64(x21) == 0) goto L_1F18890;
            if (MEM64(MEM64(x21) + 0x210) == 0) goto L_1F18890;
            t37 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0x40), 0);
            MEM32(MEM64(x20) + 0xFC) = t37;
            if (MEM64(x20) == 0) goto L_1F18890;
            if (MEM64(x21) == 0) goto L_1F18890;
            if (MEM64(MEM64(x21) + 0x210) == 0) goto L_1F18890;
            t38 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0x48), 0);
            MEM32(MEM64(x20) + 0x100) = t38;
            if (MEM64(x20) == 0) goto L_1F18890;
            if (MEM64(x21) == 0) goto L_1F18890;
            if (MEM64(MEM64(x21) + 0x210) == 0) goto L_1F18890;
            t39 = UnityEngine.PlayerPrefs.GetFloat(MEM64(MEM64(x20) + 0x50), 0);
            MEM32(MEM64(x20) + 0xE8) = t39;
            return;
            L_1F18890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F18954 Offset: 0x1F18954
        public void ResetSandboxPlayerSettings()
        {
            if ((*(0x3B0AB3C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F18994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<SandboxSectorCount>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB3C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F18994:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F189A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F189A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F18AA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F18AA4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) == 0) goto L_1F18AA4;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x18), MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x20));
            if (this.sandboxPlayerSettings == 0) {
                x0 = t1;
                goto L_1F18AA4;
            }
            MEM32(this.sandboxPlayerSettings + 0xEC) = t1;
            if (this.sandboxPlayerSettings == 0) {
                x0 = t1;
                goto L_1F18AA4;
            }
            MEM32(this.sandboxPlayerSettings + 0xF0) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x28);
            MEM8(this.sandboxPlayerSettings + 0xF4) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x2C);
            MEM8(this.sandboxPlayerSettings + 0xF5) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x2C);
            MEM64(this.sandboxPlayerSettings + 0xF8) = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x30);
            MEM32(this.sandboxPlayerSettings + 0x100) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x38);
            MEM32(this.sandboxPlayerSettings + 0xE8) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x3C);
            MEM8(this.sandboxPlayerSettings + 0x104) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x40);
            MEM8(this.sandboxPlayerSettings + 0x105) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x41);
            MEM8(this.sandboxPlayerSettings + 0x106) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x42);
            MEM64(this.sandboxPlayerSettings + 0x110) = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x60);
            MEM8(this.sandboxPlayerSettings + 0x120) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x70);
            MEM32(this.sandboxPlayerSettings + 0x108) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x44);
            MEM32(this.sandboxPlayerSettings + 0x10C) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x48);
            MEM32(this.sandboxPlayerSettings + 0x124) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x4C);
            MEM8(this.sandboxPlayerSettings + 0x128) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x50);
            MEM8(this.sandboxPlayerSettings + 0x129) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x51);
            MEM8(this.sandboxPlayerSettings + 0x12A) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x53);
            MEM8(this.sandboxPlayerSettings + 0x12B) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x52);
            MEM8(this.sandboxPlayerSettings + 0x12C) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x54);
            MEM32(this.sandboxPlayerSettings + 0x130) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x58);
            MEM8(this.sandboxPlayerSettings + 0x134) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x210) + 0x5C);
            return;
            L_1F18AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F180B4 Offset: 0x1F180B4
        private void ApplyAutoSaveSettings()
        {
            if ((*(0x3B0AB3D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F180E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0AB3D) = 1;
            L_1F180E4:
            if (this.autoSaveSettings == 0) goto L_1F1820C;
            if (this.GameSettings == 0) goto L_1F1820C;
            if (MEM64(this.GameSettings + 0x170) == 0) goto L_1F1820C;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM64(this.autoSaveSettings + 0x40);
                x21 = this.autoSaveSettings;
                x22 = MEM8(MEM64(this.GameSettings + 0x170) + 0x38);
                goto L_1F1811C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM64(this.autoSaveSettings + 0x40);
            x21 = this.autoSaveSettings;
            x22 = MEM8(MEM64(this.GameSettings + 0x170) + 0x38);
            L_1F1811C:
            t1 = Pixelfactor.IP.Helper.BoolTo01((x22 != 0 ? 1 : 0));
            t2 = UnityEngine.PlayerPrefs.GetInt(x20, t1);
            MEM8(x21 + 0x38) = (t2 > 0 ? 1 : 0);
            if (this.autoSaveSettings == 0) {
                x0 = t2;
                goto L_1F1820C;
            }
            if (this.GameSettings == 0) {
                x0 = t2;
                goto L_1F1820C;
            }
            if (MEM64(this.GameSettings + 0x170) == 0) {
                x0 = t2;
                goto L_1F1820C;
            }
            t3 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(this.GameSettings + 0x170) + 0x48));
            t4 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.autoSaveSettings + 0x50), t3);
            MEM8(this.autoSaveSettings + 0x48) = (t4 > 0 ? 1 : 0);
            if (this.autoSaveSettings == 0) {
                x0 = t4;
                goto L_1F1820C;
            }
            if (this.GameSettings == 0) {
                x0 = t4;
                goto L_1F1820C;
            }
            if (MEM64(this.GameSettings + 0x170) == 0) {
                x0 = t4;
                goto L_1F1820C;
            }
            t5 = Pixelfactor.IP.Helper.BoolTo01(MEM8(MEM64(this.GameSettings + 0x170) + 0x18));
            t6 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.autoSaveSettings + 0x20), t5);
            MEM8(this.autoSaveSettings + 0x18) = (t6 > 0 ? 1 : 0);
            if (this.autoSaveSettings == 0) {
                x0 = t6;
                goto L_1F1820C;
            }
            if (this.GameSettings == 0) {
                x0 = t6;
                goto L_1F1820C;
            }
            if (MEM64(this.GameSettings + 0x170) == 0) {
                x0 = t6;
                goto L_1F1820C;
            }
            t7 = UnityEngine.PlayerPrefs.GetInt(MEM64(this.autoSaveSettings + 0x30), MEM32(MEM64(this.GameSettings + 0x170) + 0x28));
            MEM32(this.autoSaveSettings + 0x28) = t7;
            return;
            L_1F1820C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F18894 Offset: 0x1F18894
        private void ApplyQualityLevel()
        {
            if ((*(0x3B0AB3E) & 1) != 0) {
                x19 = this;
                goto L_1F188C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB3E) = 1;
            L_1F188C0:
            t1 = UnityEngine.PlayerPrefs.GetInt(this.GraphicsQualityLevelKey, this.DefaultQualityLevel);
            t2 = UnityEngine.QualitySettings.GetQualityLevel();
            if (t1 == t2) goto L_1F18944;
            t3 = UnityEngine.QualitySettings.get_names();
            if (t3 == 0) {
                x0 = t3;
                goto L_1F18950;
            }
            UnityEngine.QualitySettings.SetQualityLevel((t1 < 0 ? 0 : (t1 > (MEM32(t3 + 0x18) - 1) ? (MEM32(t3 + 0x18) - 1) : t1)), 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.GameController);
                x19 = (t1 < 0 ? 0 : (t1 > (MEM32(t3 + 0x18) - 1) ? (MEM32(t3 + 0x18) - 1) : t1));
                goto L_1F18934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x0 = typeof(Pixelfactor.IP.Engine.GameController);
            x19 = (t1 < 0 ? 0 : (t1 > (MEM32(t3 + 0x18) - 1) ? (MEM32(t3 + 0x18) - 1) : t1));
            L_1F18934:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F18950;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xE8) = x19;
            L_1F18944:
            return;
            L_1F18950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F18AA8 Offset: 0x1F18AA8
        public ScenarioInfo GetScenarioInfoById(int id)
        {
            if ((*(0x3B0AB3F) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_1F18ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ScenarioInfo>.TryGetValue()));
            *(0x3B0AB3F) = 1;
            L_1F18ADC:
            local_8 = 0;
            if (this.scenarioInfoMap == 0) {
                x0 = this.scenarioInfoMap;
                goto L_1F18B1C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.scenarioInfoMap, id, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1F18B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F18B20 Offset: 0x1F18B20
        public SkirmishScenarioParams[] GetInstantActionsShipSets()
        {
            if ((*(0x3B0AB40) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SkirmishScenarioParams>()));
                goto L_1F18B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<SkirmishScenarioParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB40) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SkirmishScenarioParams>()));
            L_1F18B6C:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F18B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F18B90:
            return x19;
        }

        // RVA: 0x1F18BA4 Offset: 0x1F18BA4
        private static void LogOutSkirmishDifficulty(SkirmishScenarioParams[] skirmishParams)
        {
            return;
        }

        // RVA: 0x1F18BA8 Offset: 0x1F18BA8
        private void Awake()
        {
            if ((*(0x3B0AB41) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0));
                goto L_1F18CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Globalization.CultureInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<AutoSaveSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<SandboxPlayerSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0.<Awake>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0.<Awake>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0));
            IL2CPP_RUNTIME_CLASS_INIT("en-US" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("AutoSaveSettings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SandboxPlayerSettings" /* string literal */);
            *(0x3B0AB41) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0));
            L_1F18CA4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F19144;
            Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0.ctor(x0);
            t1 = UnityEngine.QualitySettings.GetQualityLevel();
            this.CurrentQualityLevel = t1;
            if (this.GameSettings == 0) {
                x0 = t1;
                goto L_1F19144;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(this.GameSettings + 0x170);
                x22 = &slot(typeof(UnityEngine.Object));
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<AutoSaveSettings>()));
                goto L_1F18CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64(this.GameSettings + 0x170);
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<AutoSaveSettings>()));
            L_1F18CF4:
            t2 = UnityEngine.Object.Instantiate<object>(x21);
            this.autoSaveSettings = t2;
            IL2CPP_WRITE_BARRIER((this + 0x140), t2);
            if (this.autoSaveSettings == 0) {
                x0 = this.autoSaveSettings;
                goto L_1F19144;
            }
            UnityEngine.Object.set_name(this.autoSaveSettings, "AutoSaveSettings" /* string literal */);
            if (MEM64((this + 0x140)) == 0) {
                x0 = MEM64((this + 0x140));
                goto L_1F19144;
            }
            t3 = UnityEngine.Component.get_transform(MEM64((this + 0x140)));
            t4 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t4;
                goto L_1F19144;
            }
            UnityEngine.Transform.SetParent(t3, t4);
            if (this.GameSettings == 0) goto L_1F19144;
            t5 = UnityEngine.Object.Instantiate<object>(MEM64(this.GameSettings + 0x168));
            this.sandboxPlayerSettings = t5;
            IL2CPP_WRITE_BARRIER((this + 0x148), t5);
            if (this.sandboxPlayerSettings == 0) {
                x0 = this.sandboxPlayerSettings;
                goto L_1F19144;
            }
            UnityEngine.Object.set_name(this.sandboxPlayerSettings, "SandboxPlayerSettings" /* string literal */);
            if (MEM64((this + 0x148)) == 0) {
                x0 = MEM64((this + 0x148));
                goto L_1F19144;
            }
            t6 = UnityEngine.Component.get_transform(MEM64((this + 0x148)));
            t7 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t7;
                goto L_1F19144;
            }
            UnityEngine.Transform.SetParent(t6, t7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.GameController);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F18DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F18DFC:
            Pixelfactor.IP.Engine.GameController.InitialiseZPrefs();
            if (this.PurchaseBridge == 0) {
                x0 = this.PurchaseBridge;
                goto L_1F19144;
            }
            if (MEM64(this.PurchaseBridge + 0x18) != 0) {
                x0 = this.PurchaseBridge;
                goto L_1F18E18;
            }
            Pixelfactor.IP.billing.PurchaserBridge.InitialisePurchaser(this.PurchaseBridge);
            L_1F18E18:
            Pixelfactor.IP.Engine.GameController.LoadUIController(x0);
            t8 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t8;
                goto L_1F18E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t8;
            L_1F18E40:
            UnityEngine.Object.DontDestroyOnLoad(x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x22 = &slot(typeof(System.Globalization.CultureInfo));
                goto L_1F18E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x22 = &slot(typeof(System.Globalization.CultureInfo));
            L_1F18E68:
            MEM64(MEM64(x0 + 0xB8) + 0x8) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x0 + 0xB8) + 0x8), this);
            Pixelfactor.IP.Engine.GameController.RefreshIsFirstRun(this);
            Pixelfactor.IP.Engine.GameController.DetermineDefaultCanvasHeight(this);
            Pixelfactor.IP.Engine.GameController.ApplyAllPlayerPrefs(this);
            Pixelfactor.IP.Engine.GameController.LoadUnitClasses(this);
            Pixelfactor.IP.Engine.GameController.LoadUniverseSectors(this);
            Pixelfactor.IP.Engine.GameController.LoadScenarios(this);
            Pixelfactor.IP.Engine.GameController.CreateCamera(this);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F19144;
            System.Globalization.CultureInfo.ctor(x0, "en-US" /* string literal */, 0);
            t9 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1D8))(x0, MEM64(MEM64(x0) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x10) = t9;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t9);
            t10 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(this.GreekAlphabetFile);
            this.GreekAlphabet = t10;
            IL2CPP_WRITE_BARRIER((this + 0x100), t10);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, string>));
            if (x0 == 0) goto L_1F19144;
            System.Func<object, object>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0.<Awake>b__0()));
            t11 = System.Linq.Enumerable.Select<object, object>(this.GreekAlphabet, x0);
            t12 = System.Linq.Enumerable.ToArray<object>(t11);
            this.GreekAlphabetTitleCase = t12;
            IL2CPP_WRITE_BARRIER((this + 0x108), t12);
            t13 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(this.NatoAlphabetFile);
            this.NatoAlphabet = t13;
            IL2CPP_WRITE_BARRIER((this + 0x110), t13);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, string>));
            if (x0 == 0) goto L_1F19144;
            System.Func<object, object>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.GameController.<>c__DisplayClass236_0.<Awake>b__1()));
            t14 = System.Linq.Enumerable.Select<object, object>(this.NatoAlphabet, x0);
            t15 = System.Linq.Enumerable.ToArray<object>(t14);
            this.NatoAlphabetTitleCase = t15;
            IL2CPP_WRITE_BARRIER((this + 0x118), t15);
            if (this.GameData == 0) {
                x0 = this.GameData;
                goto L_1F19144;
            }
            Pixelfactor.IP.Engine.Core.GameData.Init(this.GameData);
            if (this.AvatarController == 0) {
                x0 = this.AvatarController;
                goto L_1F19144;
            }
            Pixelfactor.IP.Engine.Core.AvatarController.Init(this.AvatarController);
            t16 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(this.CustomSectorNamesTextAsset);
            t17 = System.Linq.Enumerable.ToList<object>(t16);
            this.<CustomSectorNames>k__BackingField = t17;
            IL2CPP_WRITE_BARRIER((this + 0x70), t17);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_1F19050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_1F19050:
            Pixelfactor.IP.Engine.SaveGame.EngineIO.TryCreateSaveDirectoryIfRequired();
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F19068;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F19068:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.TryCreateSaveDirectoryIfRequired(0);
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.TryCreateSaveDirectoryIfRequired(1);
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsIO.LoadBindings();
            return;
            L_1F19144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t18 = __cxa_allocate_exception(8);
            MEM64(t18) = MEM64(x19);
            t19 = __cxa_throw(t18);
            __cxa_end_catch(t19);
            t20 = _Unwind_Resume(t19);
            il2cpp_helper_0x8B290C(t20);
        }

        // RVA: 0x1F19AF0 Offset: 0x1F19AF0
        public SandboxPlayerSettings get_SandboxPlayerSettings()
        {
            return this.sandboxPlayerSettings;
        }

        // RVA: 0x1F19AF8 Offset: 0x1F19AF8
        public AutoSaveSettings get_AutoSaveSettings()
        {
            return this.autoSaveSettings;
        }

        // RVA: 0x1F192DC Offset: 0x1F192DC
        private void DetermineDefaultCanvasHeight()
        {
            if ((*(0x3B0AB42) & 1) != 0) {
                x19 = this;
                goto L_1F19330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("isFirstRun: Applying default canvas height" /* string literal */);
            *(0x3B0AB42) = 1;
            L_1F19330:
            Pixelfactor.IP.Android.AndroidDisplayMetrics.GetMetrics();
            if (this.isFirstRun == 0) goto L_1F19400;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1F19358;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1F19358:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F1939C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = &slot("isFirstRun: Applying default canvas height" /* string literal */);
                goto L_1F1938C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot("isFirstRun: Applying default canvas height" /* string literal */);
            L_1F1938C:
            UnityEngine.Debug.Log(MEM64(x21), this);
            L_1F1939C:
            t2 = Pixelfactor.IP.Android.AndroidDisplayMetrics.get_PhysicalHeight();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t2;
                x0 = MEM64(x20);
                goto L_1F193BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t2;
            x0 = MEM64(x20);
            L_1F193BC:
            this.CanvasHeight01 = (((f8 / MEM32(MEM64(x0 + 0xB8))) + ?) >= 0 ? min(((f8 / MEM32(MEM64(x0 + 0xB8))) + ?), ?) : 0);
            UnityEngine.PlayerPrefs.SetFloat(this.CanvasHeight01Key, 0); // tail call
            return;
            L_1F19400:
            return;
        }

        // RVA: 0x1F19284 Offset: 0x1F19284
        private void RefreshIsFirstRun()
        {
            if ((*(0x3B0AB43) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot("first_run" /* string literal */);
                goto L_1F192B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("first_run" /* string literal */);
            *(0x3B0AB43) = 1;
            x20 = &slot("first_run" /* string literal */);
            L_1F192B8:
            t1 = Pixelfactor.IP.Engine.GameController.DetermineIsFirstRun(x0);
            this.isFirstRun = (t1 & 1);
            UnityEngine.PlayerPrefs.SetInt(MEM64(x20), 0); // tail call
            return;
        }

        // RVA: 0x1F19B00 Offset: 0x1F19B00
        public bool DetermineIsFirstRun()
        {
            if ((*(0x3B0AB44) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_1F19B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT("first_run" /* string literal */);
            *(0x3B0AB44) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_1F19B3C:
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F19B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F19B50:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.CanFindHeaders((sp + 8));
            if ((t1 & 1) == 0) goto L_1F19BCC;
            x0 = t1;
            x8 = 0;
            goto L_1F19BE4;
            L_1F19BCC:
            t2 = UnityEngine.PlayerPrefs.HasKey("first_run" /* string literal */);
            x0 = t2;
            x8 = (t2 ^ 1);
            L_1F19BE4:
            return (x8 & 1);
        }

        // RVA: 0x1F191F8 Offset: 0x1F191F8
        private void LoadUIController()
        {
            if ((*(0x3B0AB45) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.ScreenNames));
                goto L_1F19234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ScreenNames));
            *(0x3B0AB45) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.ScreenNames));
            L_1F19234:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
                goto L_1F19250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
            L_1F19250:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x240);
                goto L_1F1926C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x240);
            L_1F1926C:
            UnityEngine.SceneManagement.SceneManager.LoadScene(x19, 1); // tail call
            return;
        }

        // RVA: 0x1F1917C Offset: 0x1F1917C
        private static void InitialiseZPrefs()
        {
            if ((*(0x3B0AB46) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1F191B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            IL2CPP_RUNTIME_CLASS_INIT("absji8u2wrpjfsd8f" /* string literal */);
            *(0x3B0AB46) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1F191B8:
            t1 = UnityEngine.SystemInfo.get_deviceUniqueIdentifier();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot("absji8u2wrpjfsd8f" /* string literal */);
                goto L_1F191E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            x20 = &slot("absji8u2wrpjfsd8f" /* string literal */);
            L_1F191E0:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.Initialize(MEM64(x20), x19); // tail call
            return;
        }

        // RVA: 0x1F19490 Offset: 0x1F19490
        private void LoadUniverseSectors()
        {
            if ((*(0x3B0AB47) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F194D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<Sector>()));
            *(0x3B0AB47) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F194D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(System.Linq.Enumerable.ToArray<Sector>()));
                goto L_1F194E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(System.Linq.Enumerable.ToArray<Sector>()));
            L_1F194E8:
            t1 = Pixelfactor.IP.Engine.EngineASX.LoadSectorPrefabs();
            t2 = System.Linq.Enumerable.ToArray<object>(t1);
            this.allSectors = t2;
            IL2CPP_WRITE_BARRIER((this + 0x220), t2); // tail call
            return;
        }

        // RVA: 0x1F19410 Offset: 0x1F19410
        private void LoadUnitClasses()
        {
            if ((*(0x3B0AB48) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F19450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<UnitClass>()));
            *(0x3B0AB48) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F19450:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(System.Linq.Enumerable.ToArray<UnitClass>()));
                goto L_1F19468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(System.Linq.Enumerable.ToArray<UnitClass>()));
            L_1F19468:
            t1 = Pixelfactor.IP.Engine.EngineASX.LoadUnitClasses();
            t2 = System.Linq.Enumerable.ToArray<object>(t1);
            this.loadedUnitClasses = t2;
            IL2CPP_WRITE_BARRIER((this + 0x228), t2); // tail call
            return;
        }

        // RVA: 0x1F19C28 Offset: 0x1F19C28
        private void ValidateLoadedShips()
        {
            if (this.loadedUnitClasses == 0) {
                x0 = this;
                goto L_1F19C84;
            }
            if (MEM32(this.loadedUnitClasses + 0x18) < 1) goto L_1F19C74;
            x19 = this.loadedUnitClasses;
            x20 = 0;
            x8 = MEM32(this.loadedUnitClasses + 0x18);
            L_1F19C48:
            if (x20 >= x8) goto L_1F19C80;
            if (MEM64((x19 + x20) + 0x20) == 0) {
                x0 = MEM64((x19 + x20) + 0x20);
                goto L_1F19C84;
            }
            Pixelfactor.IP.Engine.UnitClass.Validate(MEM64((x19 + x20) + 0x20));
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F19C48;
            }
            L_1F19C74:
            return;
            L_1F19C80:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F19C84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F19510 Offset: 0x1F19510
        private void LoadScenarios()
        {
            if ((*(0x3B0AB49) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = this;
                x21 = &slot("Prefabs/WorldData/ScenarioInfos" /* string literal */);
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<ScenarioInfo>()));
                goto L_1F195C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ScenarioInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ScenarioInfo>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<ScenarioInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT("Found duplicated scenario id: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Prefabs/WorldData/ScenarioInfos" /* string literal */);
            *(0x3B0AB49) = 1;
            x19 = 0x3b0a000;
            x21 = &slot("Prefabs/WorldData/ScenarioInfos" /* string literal */);
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<ScenarioInfo>()));
            L_1F195C8:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x21));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F19840;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ScenarioInfo>);
                x19 = t1;
                goto L_1F19614;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ScenarioInfo>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F195FC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F19624;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F195FC;
            }
            L_1F19614:
            il2cpp_helper_0xB00148(x19);
            goto L_1F19630;
            L_1F19624:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F19630:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1F19844;
            }
            x0 = t2;
            x19 = t2;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<ScenarioInfo>));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, ScenarioInfo>.ContainsKey()));
            x27 = &slot("Found duplicated scenario id: " /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_1F1967C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F196AC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F19694:
            if (MEM64(x10 - 0x8) == x1) goto L_1F196BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F19694;
            }
            L_1F196AC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F196C8;
            L_1F196BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F196C8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F197B4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F19708;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F196F0:
            if (MEM64(x10 - 0x8) == x1) goto L_1F19718;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F196F0;
            }
            L_1F19708:
            il2cpp_helper_0xB00148(x19);
            goto L_1F19724;
            L_1F19718:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F19724:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F19834;
            }
            if (this.scenarioInfoMap == 0) {
                x0 = this.scenarioInfoMap;
                goto L_1F19838;
            }
            t5 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.scenarioInfoMap, MEM32((t4 + 0x90)));
            if ((t5 & 1) == 0) {
                x21 = t4;
                x22 = (t4 + 0x90);
                goto L_1F19798;
            }
            t6 = System.Int32.ToString((t4 + 0x90));
            t7 = System.String.Concat(MEM64(x27), t6);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t4;
                x22 = t7;
                goto L_1F19784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t4;
            x22 = t7;
            L_1F19784:
            UnityEngine.Debug.LogError(x22, x21);
            goto L_1F1967C;
            L_1F19798:
            if (this.scenarioInfoMap == 0) {
                x0 = this.scenarioInfoMap;
                goto L_1F1983C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.scenarioInfoMap, MEM32(x21 + 0x90), x21);
            goto L_1F1967C;
            L_1F197B4:
            x20 = 0;
            L_1F197B8:
            if (x19 == 0) goto L_1F19814;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F197EC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F197D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F197FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F197D4;
            }
            L_1F197EC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F19808;
            L_1F197FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F19808:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F19814:
            if (x20 != 0) goto L_1F19848;
            return;
            L_1F19834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F19838:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1983C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F19840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F19844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F19848:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F19878;
            L_1F19878:
            if (x1 != 1) goto L_1F19890;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1F197B8;
            L_1F19890:
            if (x19 == 0) {
                x20 = 0;
                x21 = x0;
                goto L_1F198F4;
            }
            x20 = 0;
            x21 = x0;
            L_1F1989C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F198CC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F198B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F198DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F198B4;
            }
            L_1F198CC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F198E8;
            L_1F198DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F198E8:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F198F4:
            if (x20 != 0) goto L_1F19900;
            _Unwind_Resume(x21);
            L_1F19900:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1F1989C;
            }
            x21 = x0;
            goto L_1F198F4;
        }

        // RVA: 0x1F19918 Offset: 0x1F19918
        private void CreateCamera()
        {
            if ((*(0x3B0AB4A) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Camera>()));
                x21 = 0x3b0a000;
                goto L_1F19998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<HudCamera>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Camera>()));
            IL2CPP_RUNTIME_CLASS_INIT("Missing HudCamera" /* string literal */);
            *(0x3B0AB4A) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Camera>()));
            x21 = 0x3b0a000;
            L_1F19998:
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.MainCameraPrefab, 0);
            this.mainCamera = t1;
            IL2CPP_WRITE_BARRIER((this + 0x1d0), t1);
            if (this.mainCamera == 0) {
                x0 = this.mainCamera;
                goto L_1F19AEC;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this.mainCamera);
            this.mainCameraAudioSource = t2;
            IL2CPP_WRITE_BARRIER((this + 0x1e0), t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x1d0);
                x21 = (this + 0x1e0);
                x22 = this.mainCameraAudioSource;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F19A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x1d0);
            x21 = (this + 0x1e0);
            x22 = this.mainCameraAudioSource;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F19A04:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F19A4C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F19AEC;
            }
            t4 = UnityEngine.Component.get_gameObject(MEM64(x20));
            if (t4 == 0) {
                x0 = t4;
                goto L_1F19AEC;
            }
            t5 = UnityEngine.GameObject.AddComponent<object>(t4);
            MEM64(x21) = t5;
            IL2CPP_WRITE_BARRIER(x21, t5);
            L_1F19A4C:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F19AEC;
            }
            t6 = UnityEngine.Component.GetComponent<object>(MEM64(x20));
            this.hudCamera = t6;
            IL2CPP_WRITE_BARRIER((this + 0x1d8), t6);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.hudCamera;
                goto L_1F19A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.hudCamera;
            L_1F19A88:
            t7 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t7 & 1) == 0) goto L_1F19ADC;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = MEM64(x20);
                x20 = &slot("Missing HudCamera" /* string literal */);
                goto L_1F19AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = MEM64(x20);
            x20 = &slot("Missing HudCamera" /* string literal */);
            L_1F19AC0:
            UnityEngine.Debug.LogError(MEM64(x20), x19); // tail call
            return;
            L_1F19ADC:
            return;
            L_1F19AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F19C88 Offset: 0x1F19C88
        private void Update()
        {
            if ((*(0x3B0AB4B) & 1) != 0) {
                x19 = this;
                goto L_1F19CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<Touch>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.InputSystem.EnhancedTouch.Touch));
            *(0x3B0AB4B) = 1;
            L_1F19CD8:
            if (this.<DebounceEventSystemTime>k__BackingField == 0) goto L_1F19D44;
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t1 <= MEM64(this + 0x450)) goto L_1F19D44;
            if ((this.<DebounceEventSystemTime>k__BackingField & 0xff) == 0) goto L_1F19D44;
            if (MEM32(typeof(UnityEngine.InputSystem.EnhancedTouch.Touch) + 0xE0) != 0) goto L_1F19D18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.InputSystem.EnhancedTouch.Touch));
            L_1F19D18:
            UnityEngine.InputSystem.EnhancedTouch.Touch.get_activeTouches();
            if ((x1 >> 32) != 0) goto L_1F19D44;
            if (this.EventSystem == 0) {
                x0 = this.EventSystem;
                goto L_1F19D50;
            }
            UnityEngine.Behaviour.set_enabled(this.EventSystem, 1);
            MEM64((this + 0x448)) = 0;
            MEM64((this + 0x448) + 0x8) = 0;
            L_1F19D44:
            return;
            L_1F19D50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F19D54 Offset: 0x1F19D54
        private void LateUpdate()
        {
            if ((*(0x3B0AB4C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F19DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB4C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F19DA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.mainCamera;
                goto L_1F19DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.mainCamera;
            L_1F19DB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F19E98;
            t2 = UnityEngine.Time.get_deltaTime();
            if (t2 != 0) goto L_1F19E20;
            if (*(0x3B0666F) != 0) goto L_1F19DF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F19DF8:
            MEM64((this + 0x1fc)) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32((this + 0x1fc) + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            goto L_1F19E70;
            L_1F19E20:
            if (this.mainCamera == 0) {
                x0 = this.mainCamera;
                goto L_1F1A1D0;
            }
            t3 = UnityEngine.Component.get_transform(this.mainCamera);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F1A1D0;
            }
            UnityEngine.Transform.get_position(t3);
            t4 = UnityEngine.Time.get_deltaTime();
            MEM64((this + 0x1fc)) = ((f1 - this.lastMainCameraPosition) / f1);
            MEM32((this + 0x1fc) + 0x8) = ((f2 - MEM32(this + 0x1F8)) / t4);
            L_1F19E70:
            if (this.mainCamera == 0) {
                x0 = this.mainCamera;
                goto L_1F1A1D0;
            }
            t5 = UnityEngine.Component.get_transform(this.mainCamera);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F1A1D0;
            }
            UnityEngine.Transform.get_position(t5);
            this.lastMainCameraPosition = f0;
            MEM32(this + 0x1F4) = f1;
            MEM32(this + 0x1F8) = f2;
            L_1F19E98:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F19EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F19EB4:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F1A198;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F19ECC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F19ECC:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F19EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F19EEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F19F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F19F00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F1A1D0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1F19F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1F19F20:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F1A198;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SkyboxCamera;
                goto L_1F19F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SkyboxCamera;
            L_1F19F48:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F1A0E8;
            if (this.SkyboxCamera == 0) {
                x0 = this.SkyboxCamera;
                goto L_1F1A1D0;
            }
            t8 = UnityEngine.Component.get_transform(this.SkyboxCamera);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t8;
                goto L_1F19F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t8;
            L_1F19F84:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F19FA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F19FA0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F19FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F19FB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F1A1D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1F1A1D0;
            }
            t9 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (t9 == 0) {
                x0 = t9;
                goto L_1F1A1D0;
            }
            t10 = UnityEngine.Transform.get_position(t9);
            if (x20 == 0) {
                x0 = t10;
                goto L_1F1A1D0;
            }
            UnityEngine.Transform.set_position(x20, 0);
            if (this.SkyboxCamera == 0) {
                x0 = this.SkyboxCamera;
                goto L_1F1A1D0;
            }
            t11 = UnityEngine.Component.get_transform(this.SkyboxCamera);
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t11;
                goto L_1F1A01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t11;
            L_1F1A01C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F1A030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F1A030:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F1A1D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_1F1A1D0;
            if (this.mainCamera == 0) {
                x0 = this.mainCamera;
                goto L_1F1A1D0;
            }
            t12 = UnityEngine.Component.get_transform(this.mainCamera);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F1A1D0;
            }
            t13 = UnityEngine.Transform.get_rotation(t12);
            if (x20 == 0) {
                x0 = t13;
                goto L_1F1A1D0;
            }
            UnityEngine.Transform.set_rotation(x20, 0);
            L_1F1A0E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PlanetCamera;
                goto L_1F1A0FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PlanetCamera;
            L_1F1A0FC:
            t14 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t14 & 1) == 0) goto L_1F1A198;
            if (this.PlanetCamera == 0) {
                x0 = this.PlanetCamera;
                goto L_1F1A1D0;
            }
            t15 = UnityEngine.Component.get_transform(this.PlanetCamera);
            if (this.mainCamera == 0) {
                x0 = t15;
                goto L_1F1A1D0;
            }
            t16 = UnityEngine.Component.get_transform(this.mainCamera);
            if (t16 == 0) {
                x0 = t16;
                goto L_1F1A1D0;
            }
            t17 = UnityEngine.Transform.get_position(t16);
            if (t15 == 0) {
                x0 = t17;
                goto L_1F1A1D0;
            }
            UnityEngine.Transform.set_position(t15, 0);
            if (this.PlanetCamera == 0) {
                x0 = this.PlanetCamera;
                goto L_1F1A1D0;
            }
            t18 = UnityEngine.Component.get_transform(this.PlanetCamera);
            if (this.mainCamera == 0) {
                x0 = t18;
                goto L_1F1A1D0;
            }
            t19 = UnityEngine.Component.get_transform(this.mainCamera);
            if (t19 == 0) {
                x0 = t19;
                goto L_1F1A1D0;
            }
            t20 = UnityEngine.Transform.get_rotation(t19);
            if (t18 == 0) {
                x0 = t20;
                goto L_1F1A1D0;
            }
            UnityEngine.Transform.set_rotation(t18, 0);
            L_1F1A198:
            t21 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.<RealDeltaTime>k__BackingField = (t21 - this.<LastRealTime>k__BackingField);
            t22 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.<LastRealTime>k__BackingField = t22;
            return;
            L_1F1A1D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1A1D4 Offset: 0x1F1A1D4
        public bool get_IsFirstRun()
        {
            return this.isFirstRun;
        }

        // RVA: 0x1F1A1DC Offset: 0x1F1A1DC
        public UIController get_UIController()
        {
            return this.uiController;
        }

        // RVA: 0x1F1A1E4 Offset: 0x1F1A1E4
        public void set_UIController(UIController value)
        {
            this.uiController = value;
            IL2CPP_WRITE_BARRIER((this + 0x160), value); // tail call
            return;
        }

        // RVA: 0x1F1A1F4 Offset: 0x1F1A1F4
        public bool get_ShouldShowGodModeButton()
        {
            return 1;
        }

        // RVA: 0x1F1A1FC Offset: 0x1F1A1FC
        public bool get_IsGodModePurchased()
        {
            if ((*(0x3B0AB4D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F1A230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB4D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F1A230:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.GodModeRequiredProduct;
                goto L_1F1A244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.GodModeRequiredProduct;
            L_1F1A244:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F1A278;
            t2 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t2 & 1) == 0) goto L_1F1A278;
            return Pixelfactor.IP.billing.Products.HasProduct(this.GodModeRequiredProduct); // tail call
            L_1F1A278:
            return 1;
        }

        // RVA: 0x1F1A288 Offset: 0x1F1A288
        public bool get_RightClickTargetting()
        {
            t1 = Pixelfactor.IP.UI.UI.get_IsMobileDevice();
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1F1A2A4;
            }
            x0 = 0;
            goto L_1F1A2B0;
            L_1F1A2A4:
            x0 = (this.ForceLeftClickTargetting == 0 ? 1 : 0);
            L_1F1A2B0:
            return x0;
        }

        // RVA: 0x1F1A2B8 Offset: 0x1F1A2B8
        public bool get_IsEmpireSeedingInSandboxEnabled()
        {
            if (this.sandboxPlayerSettings == 0) {
                x0 = this;
                goto L_1F1A2E8;
            }
            if (MEM8(this.sandboxPlayerSettings + 0x105) == 0) goto L_1F1A2DC;
            x0 = (MEM32(this.sandboxPlayerSettings + 0x114) > 0 ? 1 : 0);
            goto L_1F1A2E0;
            L_1F1A2DC:
            x0 = 0;
            L_1F1A2E0:
            return x0;
            L_1F1A2E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F17CD8 Offset: 0x1F17CD8
        public void ApplyUISafeArea()
        {
            if ((*(0x3B0AB4E) & 1) != 0) goto L_1F17D7C;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<CustomSafeArea>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB4E) = 1;
            L_1F17D7C:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (*(0x3B067FC) != 0) {
                x20 = 0x3b06000;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F17DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = 0x3b06000;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F17DB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1F17DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1F17DD8:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1F17FE0;
            if (MEM8(x20 + 0x7FC) != 0) {
                x0 = t1;
                goto L_1F17E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x20 + 0x7FC) = 1;
            L_1F17E08:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1F1802C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58);
                goto L_1F17E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58);
            L_1F17E2C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F17FE0;
            if (MEM8(x20 + 0x7FC) != 0) {
                x0 = t2;
                goto L_1F17E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x20 + 0x7FC) = 1;
            L_1F17E5C:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1F1802C;
            if (MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58) == 0) goto L_1F1802C;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58) + 0x48);
                goto L_1F1802C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58) + 0x48));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<CanvasGroup>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
            x26 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<CustomSafeArea>()));
            L_1F17ED0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F17FD4;
            }
            if (local_28 == 0) {
                x0 = t4;
                goto L_1F1801C;
            }
            if (MEM64(local_28 + 0x40) == 0) {
                x0 = MEM64(local_28 + 0x40);
                goto L_1F18020;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_28 + 0x40));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t5;
            L_1F17F0C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F17F68;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1F17F90;
            }
            t7 = UnityEngine.Component.GetComponentInChildren<object>(local_28);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t7;
                goto L_1F17F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t7;
            L_1F17F40:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F17F0C;
            }
            if (x19 == 0) {
                x0 = t8;
                goto L_1F17F98;
            }
            Pixelfactor.IP.UI.CustomSafeArea.Refresh(x19);
            goto L_1F17F0C;
            L_1F17F68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 != 0) {
                x19 = 0;
                goto L_1F18024;
            }
            if (3 == 3) {
                x19 = 0;
                goto L_1F17ED0;
            }
            if (3 == 0) {
                x19 = 0;
                goto L_1F17ED0;
            }
            goto L_1F17FD4;
            L_1F17F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1801C;
            L_1F17F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1801C;
            L_1F17FD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_1F17FE0:
            return;
            L_1F1801C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F18020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F18024:
            il2cpp_helper_0xAF5570(x19);
            L_1F1802C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1804C;
            L_1F1804C:
            local_8 = x1;
            local_10 = x0;
            if (x1 != 1) goto L_1F18084;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t9) == 0) goto L_1F17FE0;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_1F18084:
            x19 = 0;
            goto L_1F18090;
            L_1F18090:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_1F180A8;
            _Unwind_Resume(x0);
            L_1F180A8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F1A2EC Offset: 0x1F1A2EC
        public void SetUISafeAreaTopFrom01(float value)
        {
            this.UISafeAreaTop = (this.MinUIScaleValue + ((f0 >= 0 ? min(f0, ?) : 0) * (this.MaxUIScaleValue - this.MinUIScaleValue)));
            return;
        }

        // RVA: 0x1F1A318 Offset: 0x1F1A318
        public void SetUISafeAreaBottomFrom01(float value)
        {
            this.UISafeAreaBottom = (this.MinUIScaleValue + ((f0 >= 0 ? min(f0, ?) : 0) * (this.MaxUIScaleValue - this.MinUIScaleValue)));
            return;
        }

        // RVA: 0x1F1A344 Offset: 0x1F1A344
        public void SetUISafeAreaLeftFrom01(float value)
        {
            this.UISafeAreaLeft = (this.MinUIScaleValue + ((f0 >= 0 ? min(f0, ?) : 0) * (this.MaxUIScaleValue - this.MinUIScaleValue)));
            return;
        }

        // RVA: 0x1F1A370 Offset: 0x1F1A370
        public void SetUISafeAreaRightFrom01(float value)
        {
            this.UISafeAreaRight = (this.MinUIScaleValue + ((f0 >= 0 ? min(f0, ?) : 0) * (this.MaxUIScaleValue - this.MinUIScaleValue)));
            return;
        }

        // RVA: 0x1F1A39C Offset: 0x1F1A39C
        public void SaveHypersleepTimeMultiplier()
        {
            UnityEngine.PlayerPrefs.SetFloat(this.HypersleepTimeMultiplierKey, 0); // tail call
            return;
        }

        // RVA: 0x1F1A3B0 Offset: 0x1F1A3B0
        public void DebouceEventSystem(float delay)
        {
            if ((*(0x3B0AB4F) & 1) != 0) {
                f8 = f0;
                x1 = delay;
                x19 = this;
                x20 = &slot(methodof(System.Nullable<double>..ctor()));
                goto L_1F1A3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0AB4F) = 1;
            f8 = f0;
            x20 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1F1A3F0:
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x20));
            MEM64((this + 0x448)) = 0;
            if (this.EventSystem == 0) {
                x0 = this.EventSystem;
                goto L_1F1A444;
            }
            UnityEngine.Behaviour.set_enabled(this.EventSystem, 0);
            return;
            L_1F1A444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1A448 Offset: 0x1F1A448
        public Nullable<double> get_DebounceEventSystemTime()
        {
            return this.<DebounceEventSystemTime>k__BackingField;
        }

        // RVA: 0x1F1A458 Offset: 0x1F1A458
        public void set_DebounceEventSystemTime(Nullable<double> value)
        {
            this.<DebounceEventSystemTime>k__BackingField = value;
            MEM64(this + 0x450) = x2;
            return;
        }

        // RVA: 0x1F1A464 Offset: 0x1F1A464
        public void .ctor()
        {
            if ((*(0x3B0AB50) & 1) != 0) {
                x19 = this;
                x20 = &slot("WorldData/DialogEvents" /* string literal */);
                x21 = &slot(typeof(string[]));
                x22 = &slot("Frontier" /* string literal */);
                x23 = &slot("Frontier Corporation" /* string literal */);
                x24 = &slot("Commander" /* string literal */);
                x26 = &slot("support@pixelfactor.com" /* string literal */);
                goto L_1F1A7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ScenarioInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT("zero" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("auto_close_ingame_menu" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("three" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ten" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("auto_target_hostiles" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("WorldData/DialogEvents" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("six" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Frontier Corporation" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("button_sounds" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_safe_area_top" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Eight" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("key_bindings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Three" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("force_touch_input_enabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Two" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("one" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Five" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("nine" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("support@pixelfactor.com" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("touch_turn_sensitivity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("respawn_on_death" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("tilt_control_enabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("lighting_fx_enabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_safe_area_bottom" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Frontier" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Four" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("seven" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("music_volume" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Seven" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("tilt_default_pos_x" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_safe_area_left" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("default_pilot_name" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_safe_area_right" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("default_faction_name" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("default_pilot_title" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("hypersleep_time_multiplier" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("One" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ten" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("master_volume" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("two" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("five" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("cloaked_outline_enabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Commander" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("interface_scale" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Nine" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("eight" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("camera_drag_rotate_sensitivity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("prefer_camera_lock" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Player" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("four" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("graphics_quality_level" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("combat_difficulty" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Six" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Zero" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("A" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("space_fog_enabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("tilt_sensitivity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("default_faction_short_name" /* string literal */);
            *(0x3B0AB50) = 1;
            x20 = &slot("WorldData/DialogEvents" /* string literal */);
            x21 = &slot(typeof(string[]));
            x22 = &slot("Frontier" /* string literal */);
            x23 = &slot("Frontier Corporation" /* string literal */);
            x24 = &slot("Commander" /* string literal */);
            x26 = &slot("support@pixelfactor.com" /* string literal */);
            L_1F1A7A0:
            this.SupportEmail = MEM64(x26);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(x26));
            this.DefaultPilotTitle = MEM64(x24);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(x24));
            this.DefaultFactionName = MEM64(x23);
            IL2CPP_WRITE_BARRIER((this + 0x58), MEM64(x23));
            this.DefaultFactionShortName = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x60), MEM64(x22));
            this.AllowScreenFade = 1;
            this.DialogEventsPath = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x80), MEM64(x20));
            MEM32((this + 0x80) + 0x24) = 0x3e4c;
            MEM64((this + 0x80) + 0x18) = *(0x2B41760);
            MEM32((this + 0x80) + 0x68) = -1;
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            if (x0 == 0) goto L_1F1B36C;
            if ("zero" /* string literal */ == 0) {
                x1 = "zero" /* string literal */;
                x20 = x0;
                goto L_1F1A864;
            }
            il2cpp_helper_0xB0EA84("zero" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "zero" /* string literal */;
            x20 = x0;
            x8 = "zero" /* string literal */;
            goto L_1F1A868;
            L_1F1A864:
            x8 = 0;
            L_1F1A868:
            if (MEM32(x20 + 0x18) == 0) goto L_1F1B35C;
            MEM64(x20 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if ("one" /* string literal */ == 0) {
                x1 = "one" /* string literal */;
                goto L_1F1A8B0;
            }
            il2cpp_helper_0xB0EA84("one" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "one" /* string literal */;
            x8 = "one" /* string literal */;
            goto L_1F1A8B4;
            L_1F1A8B0:
            x8 = 0;
            L_1F1A8B4:
            if (MEM32(x20 + 0x18) <= 1) goto L_1F1B35C;
            MEM64(x20 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x1);
            if ("two" /* string literal */ == 0) {
                x1 = "two" /* string literal */;
                goto L_1F1A900;
            }
            il2cpp_helper_0xB0EA84("two" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "two" /* string literal */;
            x8 = "two" /* string literal */;
            goto L_1F1A904;
            L_1F1A900:
            x8 = 0;
            L_1F1A904:
            if (MEM32(x20 + 0x18) <= 2) goto L_1F1B35C;
            MEM64(x20 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x1);
            if ("three" /* string literal */ == 0) {
                x1 = "three" /* string literal */;
                goto L_1F1A950;
            }
            il2cpp_helper_0xB0EA84("three" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "three" /* string literal */;
            x8 = "three" /* string literal */;
            goto L_1F1A954;
            L_1F1A950:
            x8 = 0;
            L_1F1A954:
            if (MEM32(x20 + 0x18) <= 3) goto L_1F1B35C;
            MEM64(x20 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x1);
            if ("four" /* string literal */ == 0) {
                x1 = "four" /* string literal */;
                goto L_1F1A9A0;
            }
            il2cpp_helper_0xB0EA84("four" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "four" /* string literal */;
            x8 = "four" /* string literal */;
            goto L_1F1A9A4;
            L_1F1A9A0:
            x8 = 0;
            L_1F1A9A4:
            if (MEM32(x20 + 0x18) <= 4) goto L_1F1B35C;
            MEM64(x20 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x1);
            if ("five" /* string literal */ == 0) {
                x1 = "five" /* string literal */;
                goto L_1F1A9F0;
            }
            il2cpp_helper_0xB0EA84("five" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "five" /* string literal */;
            x8 = "five" /* string literal */;
            goto L_1F1A9F4;
            L_1F1A9F0:
            x8 = 0;
            L_1F1A9F4:
            if (MEM32(x20 + 0x18) <= 5) goto L_1F1B35C;
            MEM64(x20 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), x1);
            if ("six" /* string literal */ == 0) {
                x1 = "six" /* string literal */;
                goto L_1F1AA40;
            }
            il2cpp_helper_0xB0EA84("six" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "six" /* string literal */;
            x8 = "six" /* string literal */;
            goto L_1F1AA44;
            L_1F1AA40:
            x8 = 0;
            L_1F1AA44:
            if (MEM32(x20 + 0x18) <= 6) goto L_1F1B35C;
            MEM64(x20 + 0x50) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), x1);
            if ("seven" /* string literal */ == 0) {
                x1 = "seven" /* string literal */;
                goto L_1F1AA90;
            }
            il2cpp_helper_0xB0EA84("seven" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "seven" /* string literal */;
            x8 = "seven" /* string literal */;
            goto L_1F1AA94;
            L_1F1AA90:
            x8 = 0;
            L_1F1AA94:
            if (MEM32(x20 + 0x18) <= 7) goto L_1F1B35C;
            MEM64(x20 + 0x58) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x58), x1);
            if ("eight" /* string literal */ == 0) {
                x1 = "eight" /* string literal */;
                goto L_1F1AAE0;
            }
            il2cpp_helper_0xB0EA84("eight" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "eight" /* string literal */;
            x8 = "eight" /* string literal */;
            goto L_1F1AAE4;
            L_1F1AAE0:
            x8 = 0;
            L_1F1AAE4:
            if (MEM32(x20 + 0x18) <= 8) goto L_1F1B35C;
            MEM64(x20 + 0x60) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), x1);
            if ("nine" /* string literal */ == 0) {
                x1 = "nine" /* string literal */;
                goto L_1F1AB30;
            }
            il2cpp_helper_0xB0EA84("nine" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "nine" /* string literal */;
            x8 = "nine" /* string literal */;
            goto L_1F1AB34;
            L_1F1AB30:
            x8 = 0;
            L_1F1AB34:
            if (MEM32(x20 + 0x18) <= 9) goto L_1F1B35C;
            MEM64(x20 + 0x68) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x68), x1);
            if ("ten" /* string literal */ == 0) {
                x1 = "ten" /* string literal */;
                goto L_1F1AB80;
            }
            il2cpp_helper_0xB0EA84("ten" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "ten" /* string literal */;
            x8 = "ten" /* string literal */;
            goto L_1F1AB84;
            L_1F1AB80:
            x8 = 0;
            L_1F1AB84:
            if (MEM32(x20 + 0x18) <= 10) goto L_1F1B35C;
            MEM64(x20 + 0x70) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x70), x1);
            this.CountNames = x20;
            IL2CPP_WRITE_BARRIER((this + 0x120), x20);
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            if (x0 == 0) goto L_1F1B36C;
            if ("Zero" /* string literal */ == 0) {
                x1 = "Zero" /* string literal */;
                x20 = x0;
                goto L_1F1ABF4;
            }
            il2cpp_helper_0xB0EA84("Zero" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Zero" /* string literal */;
            x20 = x0;
            x8 = "Zero" /* string literal */;
            goto L_1F1ABF8;
            L_1F1ABF4:
            x8 = 0;
            L_1F1ABF8:
            if (MEM32(x20 + 0x18) == 0) goto L_1F1B35C;
            MEM64(x20 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if ("One" /* string literal */ == 0) {
                x1 = "One" /* string literal */;
                goto L_1F1AC40;
            }
            il2cpp_helper_0xB0EA84("One" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "One" /* string literal */;
            x8 = "One" /* string literal */;
            goto L_1F1AC44;
            L_1F1AC40:
            x8 = 0;
            L_1F1AC44:
            if (MEM32(x20 + 0x18) <= 1) goto L_1F1B35C;
            MEM64(x20 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x1);
            if ("Two" /* string literal */ == 0) {
                x1 = "Two" /* string literal */;
                goto L_1F1AC90;
            }
            il2cpp_helper_0xB0EA84("Two" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Two" /* string literal */;
            x8 = "Two" /* string literal */;
            goto L_1F1AC94;
            L_1F1AC90:
            x8 = 0;
            L_1F1AC94:
            if (MEM32(x20 + 0x18) <= 2) goto L_1F1B35C;
            MEM64(x20 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x1);
            if ("Three" /* string literal */ == 0) {
                x1 = "Three" /* string literal */;
                goto L_1F1ACE0;
            }
            il2cpp_helper_0xB0EA84("Three" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Three" /* string literal */;
            x8 = "Three" /* string literal */;
            goto L_1F1ACE4;
            L_1F1ACE0:
            x8 = 0;
            L_1F1ACE4:
            if (MEM32(x20 + 0x18) <= 3) goto L_1F1B35C;
            MEM64(x20 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x1);
            if ("Four" /* string literal */ == 0) {
                x1 = "Four" /* string literal */;
                goto L_1F1AD30;
            }
            il2cpp_helper_0xB0EA84("Four" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Four" /* string literal */;
            x8 = "Four" /* string literal */;
            goto L_1F1AD34;
            L_1F1AD30:
            x8 = 0;
            L_1F1AD34:
            if (MEM32(x20 + 0x18) <= 4) goto L_1F1B35C;
            MEM64(x20 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x1);
            if ("Five" /* string literal */ == 0) {
                x1 = "Five" /* string literal */;
                goto L_1F1AD80;
            }
            il2cpp_helper_0xB0EA84("Five" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Five" /* string literal */;
            x8 = "Five" /* string literal */;
            goto L_1F1AD84;
            L_1F1AD80:
            x8 = 0;
            L_1F1AD84:
            if (MEM32(x20 + 0x18) <= 5) goto L_1F1B35C;
            MEM64(x20 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), x1);
            if ("Six" /* string literal */ == 0) {
                x1 = "Six" /* string literal */;
                goto L_1F1ADD0;
            }
            il2cpp_helper_0xB0EA84("Six" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Six" /* string literal */;
            x8 = "Six" /* string literal */;
            goto L_1F1ADD4;
            L_1F1ADD0:
            x8 = 0;
            L_1F1ADD4:
            if (MEM32(x20 + 0x18) <= 6) goto L_1F1B35C;
            MEM64(x20 + 0x50) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), x1);
            if ("Seven" /* string literal */ == 0) {
                x1 = "Seven" /* string literal */;
                goto L_1F1AE20;
            }
            il2cpp_helper_0xB0EA84("Seven" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Seven" /* string literal */;
            x8 = "Seven" /* string literal */;
            goto L_1F1AE24;
            L_1F1AE20:
            x8 = 0;
            L_1F1AE24:
            if (MEM32(x20 + 0x18) <= 7) goto L_1F1B35C;
            MEM64(x20 + 0x58) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x58), x1);
            if ("Eight" /* string literal */ == 0) {
                x1 = "Eight" /* string literal */;
                goto L_1F1AE70;
            }
            il2cpp_helper_0xB0EA84("Eight" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Eight" /* string literal */;
            x8 = "Eight" /* string literal */;
            goto L_1F1AE74;
            L_1F1AE70:
            x8 = 0;
            L_1F1AE74:
            if (MEM32(x20 + 0x18) <= 8) goto L_1F1B35C;
            MEM64(x20 + 0x60) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), x1);
            if ("Nine" /* string literal */ == 0) {
                x1 = "Nine" /* string literal */;
                goto L_1F1AEC0;
            }
            il2cpp_helper_0xB0EA84("Nine" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Nine" /* string literal */;
            x8 = "Nine" /* string literal */;
            goto L_1F1AEC4;
            L_1F1AEC0:
            x8 = 0;
            L_1F1AEC4:
            if (MEM32(x20 + 0x18) <= 9) goto L_1F1B35C;
            MEM64(x20 + 0x68) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x68), x1);
            if ("Ten" /* string literal */ == 0) {
                x1 = "Ten" /* string literal */;
                goto L_1F1AF10;
            }
            il2cpp_helper_0xB0EA84("Ten" /* string literal */);
            if (x0 == 0) goto L_1F1B360;
            x1 = "Ten" /* string literal */;
            x8 = "Ten" /* string literal */;
            goto L_1F1AF14;
            L_1F1AF10:
            x8 = 0;
            L_1F1AF14:
            if (MEM32(x20 + 0x18) <= 10) goto L_1F1B35C;
            MEM64(x20 + 0x70) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x70), x1);
            this.CountNamesTitleCase = x20;
            IL2CPP_WRITE_BARRIER((this + 0x128), x20);
            this.DefaultUnitModelName = local_b0;
            IL2CPP_WRITE_BARRIER((this + 0x150), local_b0);
            this.StoreDefaultColor = *(0x2B41820);
            MEM64(this + 0x198) = *(0x2B421B0);
            if (*(0x3B0666F) != 0) {
                x21 = &slot("combat_difficulty" /* string literal */);
                x22 = &slot("default_pilot_name" /* string literal */);
                x23 = &slot("key_bindings" /* string literal */);
                x24 = &slot("Player" /* string literal */);
                x25 = &slot("music_volume" /* string literal */);
                x26 = &slot("respawn_on_death" /* string literal */);
                x27 = &slot("master_volume" /* string literal */);
                x28 = &slot("interface_scale" /* string literal */);
                goto L_1F1AFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = &slot("combat_difficulty" /* string literal */);
            x22 = &slot("default_pilot_name" /* string literal */);
            x23 = &slot("key_bindings" /* string literal */);
            x24 = &slot("Player" /* string literal */);
            x25 = &slot("music_volume" /* string literal */);
            x26 = &slot("respawn_on_death" /* string literal */);
            x27 = &slot("master_volume" /* string literal */);
            x28 = &slot("interface_scale" /* string literal */);
            L_1F1AFC8:
            this.lastMainCameraPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x1F8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM64((this + 0x1fc)) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32((this + 0x1fc) + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.MinCanvasRefHeight = *(0x2B424C8);
            this.DefaultMusicVolume = 0x3f000000;
            this.CombatDifficultyLevelKey = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x250), MEM64(x21));
            this.FadedScreenAlpha = 0x3f000000;
            this.GameSaveEnabled = 1;
            this.CanvasHeight01Key = MEM64(x28);
            IL2CPP_WRITE_BARRIER((this + 0x278), MEM64(x28));
            this.MasterVolumeKey = MEM64(x27);
            IL2CPP_WRITE_BARRIER((this + 0x298), MEM64(x27));
            this.RespawnOnDeathKey = MEM64(x26);
            IL2CPP_WRITE_BARRIER((this + 0x2a0), MEM64(x26));
            this.MusicVolumeKey = MEM64(x25);
            IL2CPP_WRITE_BARRIER((this + 0x2f8), MEM64(x25));
            this.AutoCloseInGameMenu = 1;
            this.DefaultPilotName = MEM64(x24);
            IL2CPP_WRITE_BARRIER((this + 0x308), MEM64(x24));
            this.KeyBindingOverridesKey = MEM64(x23);
            IL2CPP_WRITE_BARRIER((this + 0x310), MEM64(x23));
            this.DefaultPilotNameKey = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x318), MEM64(x22));
            this.DefaultPilotTitleKey = "default_pilot_title" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x320), "default_pilot_title" /* string literal */);
            this.DefaultFactionNameKey = "default_faction_name" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x328), "default_faction_name" /* string literal */);
            this.DefaultFactionShortNameKey = "default_faction_short_name" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x330), "default_faction_short_name" /* string literal */);
            this.AutoCloseInGameMenuKey = "auto_close_ingame_menu" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x338), "auto_close_ingame_menu" /* string literal */);
            this.PlayButtonSounds = 1;
            this.PlayButtonSoundsKey = "button_sounds" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x348), "button_sounds" /* string literal */);
            this.PreferCameraLockKey = "prefer_camera_lock" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x358), "prefer_camera_lock" /* string literal */);
            this.AutoTargetHostiles = 1;
            this.AutoTargetHostilesKey = "auto_target_hostiles" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x368), "auto_target_hostiles" /* string literal */);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ScenarioInfo>));
            if (x0 == 0) goto L_1F1B36C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.scenarioInfoMap = x0;
            IL2CPP_WRITE_BARRIER((this + 0x370), x0);
            this.ShipTrails = 1;
            this.SpaceFogEnabled = 0x101;
            this.HypersleepTimeMultiplier = 0x41000000;
            this.HypersleepTimeMultiplierKey = "hypersleep_time_multiplier" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x398), "hypersleep_time_multiplier" /* string literal */);
            this.UISafeAreaTopKey = "ui_safe_area_top" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3a0), "ui_safe_area_top" /* string literal */);
            this.UISafeAreaBottomKey = "ui_safe_area_bottom" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3a8), "ui_safe_area_bottom" /* string literal */);
            this.UISafeAreaLeftKey = "ui_safe_area_left" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3b0), "ui_safe_area_left" /* string literal */);
            this.UISafeAreaRightKey = "ui_safe_area_right" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3b8), "ui_safe_area_right" /* string literal */);
            this.GraphicsQualityLevelKey = "graphics_quality_level" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3c0), "graphics_quality_level" /* string literal */);
            this.DefaultQualityLevel = 2;
            this.RenderCloakedShipOutlinesEnabled = 1;
            this.RenderCloakedShipOutlinesKey = "cloaked_outline_enabled" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3d0), "cloaked_outline_enabled" /* string literal */);
            this.SpaceFogEnabledKey = local_b0;
            IL2CPP_WRITE_BARRIER((this + 0x3d8), local_b0);
            this.LightingFXEnabledKey = "lighting_fx_enabled" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3e0), "lighting_fx_enabled" /* string literal */);
            this.TiltControlDefaultAccelerationXKey = "tilt_default_pos_x" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3f0), "tilt_default_pos_x" /* string literal */);
            this.CameraDragRotateSensitivityKey = "camera_drag_rotate_sensitivity" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x3f8), "camera_drag_rotate_sensitivity" /* string literal */);
            this.TiltControlEnabledKey = "tilt_control_enabled" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x408), "tilt_control_enabled" /* string literal */);
            this.ForceTouchInputEnabledKey = "force_touch_input_enabled" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x410), "force_touch_input_enabled" /* string literal */);
            this.TiltPower = *(0x2B424D0);
            this.TiltSensitivityKey = "tilt_sensitivity" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x420), "tilt_sensitivity" /* string literal */);
            this.TouchTurnPower = *(0x2B424D8);
            this.TouchTurnRadiusKey = "touch_turn_sensitivity" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x430), "touch_turn_sensitivity" /* string literal */);
            this.DetectableLayer = 0x1c;
            this.RespawnOnDeath = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F1B35C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F1B360:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F1B36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1B370 Offset: 0x1F1B370
        private static void .cctor()
        {
            if ((*(0x3B0AB51) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F1B3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AB51) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F1B3A0:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = 0x4016;
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x8), 0); // tail call
            return;
        }
    }
}
