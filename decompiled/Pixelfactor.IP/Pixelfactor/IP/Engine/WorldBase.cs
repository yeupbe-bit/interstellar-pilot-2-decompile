// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1370
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class WorldBase : MonoBehaviour
    {
        // ---- Fields ----
        public bool FindInactiveUnits; // 0x18
        public const int Scenario_Sandbox = 9952;
        public const int Scenario_Unchartered = 4000;
        public string ScenarioTitle; // 0x20
        public string ScenarioAuthor; // 0x28
        public string ScenarioAuthoringTool; // 0x30
        public string ScenarioDescription; // 0x38
        public string ScenarioMissionLog; // 0x40
        public int ScenarioDateDay; // 0x48
        public int ScenarioDateMonth; // 0x4C
        public int ScenarioDateYear; // 0x50
        public int ScenarioDateMinute; // 0x54
        public int ScenarioDateHour; // 0x58
        public bool GivePlayerDefaultTitleOnNewGame; // 0x5C
        public bool GivePlayerDefaultFactionNameOnNewGame; // 0x5D
        private bool hasCheated; // 0x5E
        private Version createdVersion; // 0x60
        private float timeInitialized; // 0x68
        public bool ShowQuickTractorButtonForIncompatible; // 0x6C
        public bool AllowFactionStationBuild; // 0x6D
        public bool AllowFactionShipsBuild; // 0x6E
        public bool AllowFactionRetire; // 0x6F
        public WorldSeeder Seeder; // 0x70
        public GameObject FactionsRoot; // 0x78
        public double MinTimeBeforeFactionSpawn; // 0x80
        public double MinTimeBeforeFreelancerSpawn; // 0x88
        public GameObject NewGameRoot; // 0x90
        private int elapsedGameDays; // 0x98
        private int minCombatDifficultyIndex; // 0x9C
        public static ScenarioLoadData LoadData; // 0x0
        public bool AITradePurchaseRequiresCredits; // 0xA0
        public bool AIIgnoreTargettingRange; // 0xA1
        public float AIRequisitionPointMultiplier; // 0xA4
        private WorldPlayerPermissions permissions; // 0xA8
        public bool CanLoadLastSave; // 0xB0
        public float CheckObjectivesCompleteInterval; // 0xB4
        public bool CompleteWhenNoObjectivesLeft; // 0xB8
        public float CompletionInterval; // 0xBC
        private float completionTime; // 0xC0
        public bool DeathCinematicTimesout; // 0xC4
        private Dictionary<int, DialogBase> dialogsById; // 0xC8
        private Dictionary<int, DialogStage> dialogStagesById; // 0xD0
        private Dictionary<int, DialogOption> dialogOptionsById; // 0xD8
        private EngineASX engine; // 0xE0
        public float GateDistance; // 0xE8
        public bool GenerateUnitLoot; // 0xEC
        private bool hasInitialised; // 0xED
        public GamePlayer InitialPlayer; // 0xF0
        public Sector InitialSector; // 0xF8
        protected ScenarioLoadData lastLoadedData; // 0x100
        private Dictionary<int, MessageTemplate> messageTemplatesById; // 0x108
        private float nextCheckObjectives; // 0x110
        private WorldBase.ScenarioState objectiveState; // 0x114
        public Faction PlayerFaction; // 0x118
        public GamePlayer PlayerPrefab; // 0x120
        public int RespawnCredits; // 0x128
        public int SaveGameCount; // 0x12C
        public ScenarioInfo ScenarioInfo; // 0x130
        protected bool scenarioSuccess; // 0x138
        public bool ShowNetWorthInLog; // 0x139
        public bool StartAsPilotIfPossible; // 0x13A
        public bool UsePilotNamesAsDesignations; // 0x13B
        public bool UseScenarioMusic; // 0x13C
        private WorldBase.NewGameHandler NewGame; // 0x140
        private WorldBase.InitialisedHandler Initialised; // 0x148
        public HashSet<int> FleetsBeforeSeed; // 0x150
        private double <LastRealTimeStateChanged>k__BackingField; // 0x158
        public WorldFactionSpawnSettings FactionSpawnSettings; // 0x160
        private bool <LoadFailed>k__BackingField; // 0x168
        private Random <SeederRandom>k__BackingField; // 0x170
        private static List<Mission> missionCache; // 0x8

        // ---- Methods ----

        // RVA: 0x1FC31D0 Offset: 0x1FC31D0
        public void add_NewGame(WorldBase.NewGameHandler value)
        {
            if ((*(0x3B0B24B) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FC3204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            *(0x3B0B24B) = 1;
            L_1FC3204:
            x20 = (this + 0x140);
            x21 = this.NewGame;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            L_1FC3214:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FC323C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FC3268;
            }
            x8 = t1;
            L_1FC323C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FC3214;
            }
            return;
            L_1FC3268:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FC3270 Offset: 0x1FC3270
        public void remove_NewGame(WorldBase.NewGameHandler value)
        {
            if ((*(0x3B0B24C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FC32A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            *(0x3B0B24C) = 1;
            L_1FC32A4:
            x20 = (this + 0x140);
            x21 = this.NewGame;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            L_1FC32B4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FC32DC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FC3308;
            }
            x8 = t1;
            L_1FC32DC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FC32B4;
            }
            return;
            L_1FC3308:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FC3310 Offset: 0x1FC3310
        public void add_Initialised(WorldBase.InitialisedHandler value)
        {
            if ((*(0x3B0B24D) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FC3344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.InitialisedHandler));
            *(0x3B0B24D) = 1;
            L_1FC3344:
            x20 = (this + 0x148);
            x21 = this.Initialised;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.InitialisedHandler));
            L_1FC3354:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FC337C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FC33A8;
            }
            x8 = t1;
            L_1FC337C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FC3354;
            }
            return;
            L_1FC33A8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FC33B0 Offset: 0x1FC33B0
        public void remove_Initialised(WorldBase.InitialisedHandler value)
        {
            if ((*(0x3B0B24E) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FC33E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.InitialisedHandler));
            *(0x3B0B24E) = 1;
            L_1FC33E4:
            x20 = (this + 0x148);
            x21 = this.Initialised;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.InitialisedHandler));
            L_1FC33F4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FC341C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FC3448;
            }
            x8 = t1;
            L_1FC341C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FC33F4;
            }
            return;
            L_1FC3448:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FC3450 Offset: 0x1FC3450
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1FC3458 Offset: 0x1FC3458
        public bool get_HasInitialised()
        {
            return this.hasInitialised;
        }

        // RVA: 0x1FC3460 Offset: 0x1FC3460
        public WorldBase.ScenarioState get_ObjectiveState()
        {
            return this.objectiveState;
        }

        // RVA: 0x1FC3468 Offset: 0x1FC3468
        public void set_ObjectiveState(WorldBase.ScenarioState value)
        {
            if (this.objectiveState != value) {
                x0 = this;
                x1 = value;
                x19 = this.objectiveState;
                goto L_1FC3488;
            }
            return;
            L_1FC3488:
            this.objectiveState = value;
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.<LastRealTimeStateChanged>k__BackingField = t1;
            goto MEM64(this.LoadData + 0x2B8); // indirect jump / switch
        }

        // RVA: 0x1FC34BC Offset: 0x1FC34BC
        public double get_LastRealTimeStateChanged()
        {
            return this;
        }

        // RVA: 0x1FC34C4 Offset: 0x1FC34C4
        private void set_LastRealTimeStateChanged(double value)
        {
            this.<LastRealTimeStateChanged>k__BackingField = f0;
            return;
        }

        // RVA: 0x1FC34CC Offset: 0x1FC34CC
        public double get_RealTimeSinceLastStateChange()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            return x0;
        }

        // RVA: 0x1FC34EC Offset: 0x1FC34EC
        public int get_ActiveMissionCount()
        {
            if ((*(0x3B0B24F) & 1) != 0) {
                x19 = this;
                goto L_1FC3540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B24F) = 1;
            L_1FC3540:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC3734;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Missions(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC3734;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
                x19 = t1;
                goto L_1FC3590;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1FC3578:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC35A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC3578;
            }
            L_1FC3590:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC35AC;
            L_1FC35A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC35AC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1FC3738;
            }
            x0 = t2;
            x19 = t2;
            x20 = 0;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Mission>));
            L_1FC35DC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FC360C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC35F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC361C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC35F4;
            }
            L_1FC360C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC3628;
            L_1FC361C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC3628:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FC36B4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FC3668;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC3650:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC3678;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC3650;
            }
            L_1FC3668:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC3684;
            L_1FC3678:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC3684:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FC372C;
            }
            t5 = UnityEngine.Component.get_gameObject(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FC3730;
            }
            t6 = UnityEngine.GameObject.get_activeSelf(t5);
            x0 = t6;
            x20 = (x20 + (t6 & 1));
            goto L_1FC35DC;
            L_1FC36B4:
            x21 = 0;
            L_1FC36B8:
            if (x19 == 0) goto L_1FC3714;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FC36EC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC36D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC36FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC36D4;
            }
            L_1FC36EC:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC3708;
            L_1FC36FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC3708:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC3714:
            if (x21 != 0) goto L_1FC373C;
            return x20;
            L_1FC372C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC3730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC3734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC3738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC373C:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            goto L_1FC3760;
            L_1FC3760:
            if (x1 != 1) goto L_1FC3778;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x21 = MEM64(t8);
            goto L_1FC36B8;
            L_1FC3778:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_1FC37DC;
            }
            x20 = x0;
            x21 = 0;
            L_1FC3784:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FC37B4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC379C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC37C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC379C;
            }
            L_1FC37B4:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC37D0;
            L_1FC37C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC37D0:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC37DC:
            if (x21 != 0) goto L_1FC37E8;
            _Unwind_Resume(x20);
            L_1FC37E8:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1FC3784;
            }
            x20 = x0;
            goto L_1FC37DC;
        }

        // RVA: 0x1FC3800 Offset: 0x1FC3800
        public ScenarioLoadData get_LastLoadedData()
        {
            return this.lastLoadedData;
        }

        // RVA: 0x1FC3808 Offset: 0x1FC3808
        public void Awake()
        {
            if ((*(0x3B0B250) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC3860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ScreenNames));
            IL2CPP_RUNTIME_CLASS_INIT("World: Awake. Loading engine scene..." /* string literal */);
            *(0x3B0B250) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1FC3860:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.ScreenNames));
                x21 = &slot("World: Awake. Loading engine scene..." /* string literal */);
                goto L_1FC3880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.ScreenNames));
            x21 = &slot("World: Awake. Loading engine scene..." /* string literal */);
            L_1FC3880:
            UnityEngine.Debug.Log(MEM64(x21));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
                goto L_1FC38A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
            L_1FC38A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x218);
                goto L_1FC38C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x218);
            L_1FC38C4:
            UnityEngine.SceneManagement.SceneManager.LoadScene(x20, 1);
            goto MEM64(this.LoadData + 0x1F8); // indirect jump / switch
        }

        // RVA: 0x1FC38EC Offset: 0x1FC38EC
        public void Init()
        {
            if ((*(0x3B0B251) & 1) != 0) {
                x19 = this;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC3A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Array.Empty<object>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<WorldSeedSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.UnitDestroyedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WorldSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldBase.engine_UnitDestroyed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldBase.engine_UnitKilled()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            IL2CPP_RUNTIME_CLASS_INIT("WorldSeeder" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World does not have a scenario info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World loading savegame data from : \"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Initialising World..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World did not find any savegame data. Calling OnNewGAme" /* string literal */);
            *(0x3B0B251) = 1;
            x24 = &slot(typeof(UnityEngine.Debug));
            L_1FC3A08:
            UnityEngine.Time.set_timeScale(0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = &slot("Initialising World..." /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC3A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = &slot("Initialising World..." /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC3A34:
            UnityEngine.Debug.Log(MEM64(x20), this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FC3A54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FC3A54:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1FC3A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1FC3A74:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FC3A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FC3A88:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0xE0), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0xE0)) == 0) goto L_1FC4224;
            MEM64(MEM64((this + 0xE0)) + 0x678) = this;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0xE0)) + 0x678), this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler));
            if (x0 == 0) goto L_1FC4224;
            Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldBase.engine_UnitKilled()));
            if (this.engine == 0) goto L_1FC4224;
            Pixelfactor.IP.Engine.EngineASX.add_UnitKilled(this.engine, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.UnitDestroyedHandler));
            if (x0 == 0) goto L_1FC4224;
            Pixelfactor.IP.Engine.EngineASX.UnitDestroyedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldBase.engine_UnitDestroyed()));
            if (MEM64((this + 0xE0)) == 0) goto L_1FC4224;
            Pixelfactor.IP.Engine.EngineASX.add_UnitDestroyed(MEM64((this + 0xE0)), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0xE0);
                x21 = (this + 0x70);
                x22 = this.Seeder;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1FC3B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0xE0);
            x21 = (this + 0x70);
            x22 = this.Seeder;
            x27 = &slot(typeof(UnityEngine.Object));
            L_1FC3B68:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FC3BC4;
            }
            t2 = UnityEngine.Component.get_transform(this);
            t3 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t2);
            this.Seeder = t3;
            IL2CPP_WRITE_BARRIER(x21, t3);
            if (this.Seeder == 0) {
                x0 = this.Seeder;
                goto L_1FC4224;
            }
            UnityEngine.Object.set_name(this.Seeder, "WorldSeeder" /* string literal */);
            L_1FC3BC4:
            if (MEM64(x21) == 0) goto L_1FC4224;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21) + 0x18);
                goto L_1FC3BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(MEM64(x21) + 0x18);
            L_1FC3BE0:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) == 0) {
                x28 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC3CC8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = MEM64(x21);
                x28 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC3C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = MEM64(x21);
            x28 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC3C14:
            if (local_bb16 != 0) goto L_1FC3C30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            local_bb16 = 1;
            L_1FC3C30:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1FC3C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1FC3C44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC4224;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FC4224;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1FC4224;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(x21));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218);
                x23 = t5;
                x24 = &slot(methodof(UnityEngine.Object.Instantiate<WorldSeedSettings>()));
                x25 = x26;
                x26 = x24;
                goto L_1FC3C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218);
            x23 = t5;
            x24 = &slot(methodof(UnityEngine.Object.Instantiate<WorldSeedSettings>()));
            x25 = x26;
            x26 = x24;
            L_1FC3C94:
            t6 = UnityEngine.Object.Instantiate<object>(x21, x23);
            if (x22 == 0) {
                x0 = t6;
                goto L_1FC4224;
            }
            MEM64(x22 + 0x18) = t6;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), t6);
            x24 = x26;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = x25;
            L_1FC3CC8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = this.ScenarioInfo;
                goto L_1FC3CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = this.ScenarioInfo;
            L_1FC3CDC:
            t7 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t7 & 1) == 0) {
                x21 = (this + 0x130);
                goto L_1FC3D50;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = (this + 0x130);
                goto L_1FC3D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = (this + 0x130);
            L_1FC3D04:
            if (1 != 0) goto L_1FC3D20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            local_bb16 = 1;
            L_1FC3D20:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1FC3D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1FC3D34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC4224;
            MEM64(x21) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1B8);
            IL2CPP_WRITE_BARRIER(x21, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1B8));
            L_1FC3D50:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FC4224;
            }
            Pixelfactor.IP.Engine.EngineASX.SetAllScenesActive(MEM64(x20), 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldBase) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldBase);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1FC3D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldBase));
            x0 = typeof(Pixelfactor.IP.Engine.WorldBase);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FC3D80:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FC3E00;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FC3DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1FC4224;
            x8 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_1FC3DA8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(x8 + 0x18);
                goto L_1FC3DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(x8 + 0x18);
            L_1FC3DBC:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1FC3E00;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FC3DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FC3DE4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FC4224;
            MEM64(x21) = MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18);
            IL2CPP_WRITE_BARRIER(x21, MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1FC3E00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FC3E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FC3E14:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FC3E44;
            if (MEM32(x0 + 0xE0) != 0) {
                x1 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FC3E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x1 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_1FC3E38:
            this.lastLoadedData = x1;
            x0 = (this + 0x100);
            goto L_1FC3E98;
            L_1FC3E44:
            t9 = INDIRECT_CALL(MEM64(this.LoadData + 0x1D8))(this, MEM64(this.LoadData + 0x1E0), x2, x3, x4, x5, x6, x7);
            this.lastLoadedData = t9;
            IL2CPP_WRITE_BARRIER((this + 0x100), t9);
            if (this.lastLoadedData == 0) goto L_1FC3E9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO);
                x20 = this.lastLoadedData;
                goto L_1FC3E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO);
            x20 = this.lastLoadedData;
            L_1FC3E88:
            MEM64(x20 + 0x20) = MEM64(MEM64(x0 + 0xB8));
            x0 = (x20 + 0x20);
            x1 = MEM64(MEM64(x0 + 0xB8));
            L_1FC3E98:
            IL2CPP_WRITE_BARRIER(x0, x1);
            L_1FC3E9C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_1FC3EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(x21);
            L_1FC3EB0:
            t10 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FC3F58;
            }
            if (MEM64(methodof(System.Array.Empty<object>()) + 0x38) != 0) {
                x20 = methodof(System.Array.Empty<object>());
                x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
                goto L_1FC3EE4;
            }
            il2cpp_helper_0xAFFFA8(methodof(System.Array.Empty<object>()));
            x20 = methodof(System.Array.Empty<object>());
            x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
            L_1FC3EE4:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1FC3EF4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1FC3EF4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FC3F00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FC3F00:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x20 + 0x38) + 0x10);
                x20 = &slot("World does not have a scenario info" /* string literal */);
                goto L_1FC3F1C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x10));
            x20 = &slot("World does not have a scenario info" /* string literal */);
            L_1FC3F1C:
            t11 = System.String.Format(MEM64(x20), MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t11;
                goto L_1FC3F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t11;
            L_1FC3F48:
            UnityEngine.Debug.LogWarning(x20);
            goto L_1FC3F70;
            L_1FC3F58:
            if (MEM64(x21) == 0) goto L_1FC4224;
            this.ScenarioDateHour = MEM32(MEM64(x21) + 0x2C);
            this.ScenarioDateDay = MEM64(MEM64(x21) + 0x1C);
            L_1FC3F70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FC3F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FC3F84:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FC3FBC;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FC3FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1FC4224;
            x8 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_1FC3FAC:
            t12 = System.String.IsNullOrEmpty(MEM64(x8 + 0x10));
            if ((t12 & 1) == 0) goto L_1FC401C;
            L_1FC3FBC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FC3FCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FC3FCC:
            UnityEngine.Debug.Log("World did not find any savegame data. Calling OnNewGAme" /* string literal */, this);
            Pixelfactor.IP.Engine.WorldBase.OnNewGameStarting(this);
            this.<LoadFailed>k__BackingField = 0;
            Pixelfactor.IP.Engine.WorldBase.OnWorldInitSuccessful(this, 0);
            Pixelfactor.IP.Engine.WorldBase.AutoSaveGameIfRequired(this); // tail call
            return;
            L_1FC401C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FC402C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FC402C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FC4048;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1FC4048:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FC405C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FC405C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4228;
            il2cpp_helper_0xB0EBB0(typeof(System.Random));
            if (x0 == 0) goto L_1FC422C;
            System.Random.ctor(x0);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0) == 0) goto L_1FC4230;
            Pixelfactor.IP.Engine.ShipNames.ClearAndRandomize(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0), x0);
            if (MEM8(x26 + 0x7FB) != 0) {
                x23 = &slot(typeof(System.Random));
                goto L_1FC40C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            x23 = &slot(typeof(System.Random));
            L_1FC40C0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FC40D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FC40D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4234;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FC4238;
            System.Random.ctor(x0);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398) == 0) goto L_1FC423C;
            Pixelfactor.IP.Engine.Factions.FactionNames.ClearAndRandomize(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398), x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FC4128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FC4128:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FC4240;
            t13 = System.String.Format("World loading savegame data from : \"{0}\"" /* string literal */, MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t13;
                goto L_1FC4160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t13;
            L_1FC4160:
            UnityEngine.Debug.Log(x20, this);
            Pixelfactor.IP.Engine.WorldBase.DestroyNewGameUnits(this);
            t14 = INDIRECT_CALL(MEM64(this.LoadData + 0x298))(this, MEM64(this.LoadData + 0x2A0), x2, x3, x4, x5, x6, x7);
            t15 = UnityEngine.Debug.get_isDebugBuild();
            if ((t15 & 1) == 0) goto L_1FC41F4;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FC41A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FC41A8:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FC41C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1FC41C4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FC41D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FC41D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4244;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x208) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x208);
                goto L_1FC4248;
            }
            Pixelfactor.IP.Engine.StationBuildDistanceValidator.Validate(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x208));
            L_1FC41F4:
            Pixelfactor.IP.Engine.WorldBase.FixIncorrectScenarioInfo(this);
            this.<LoadFailed>k__BackingField = 0;
            Pixelfactor.IP.Engine.WorldBase.OnWorldInitSuccessful(this, 1); // tail call
            return;
            L_1FC4224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC4228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC422C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC4230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC4234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC4238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC423C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC4240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC4244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC4248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC4270;
            L_1FC4270:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FC42F8;
            }
            t16 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t16;
                goto L_1FC42D0;
            }
            __cxa_end_catch(x0);
            Pixelfactor.IP.Engine.WorldBase.OnUnhandledLoadException(this, MEM64(t16)); // tail call
            return;
            L_1FC42D0:
            t17 = __cxa_allocate_exception(8);
            MEM64(t17) = MEM64(x20);
            t18 = __cxa_throw(t17);
            __cxa_end_catch(t18);
            x20 = t18;
            L_1FC42F8:
            t19 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t19);
        }

        // RVA: 0x1FC5928 Offset: 0x1FC5928
        private void AutoSaveGameIfRequired()
        {
            if ((*(0x3B0B252) & 1) != 0) {
                x19 = this;
                goto L_1FC5960;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B252) = 1;
            L_1FC5960:
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC5A88;
            }
            if (MEM8(t1 + 0x27) == 0) goto L_1FC5A7C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC598C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC598C:
            if (*(0x3B07B16) != 0) goto L_1FC59AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FC59AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC59C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC59C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC5A88;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x264) == 0) goto L_1FC5A7C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC5A88;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FC5A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_1FC5A04:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FC5A7C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC5A88;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FC5A88;
            }
            if (MEM8(t4 + 0x228) == 0) goto L_1FC5A64;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC5A88;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FC5A88;
            }
            t6 = Pixelfactor.IP.Engine.Unit.GetRootUnit(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FC5A88;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x178))(t6, MEM64(MEM64(t6) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1FC5A7C;
            L_1FC5A64:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC5A88;
            }
            Pixelfactor.IP.Engine.EngineASX.AutoSaveIfPossible(this.engine); // tail call
            return;
            L_1FC5A7C:
            return;
            L_1FC5A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC4C1C Offset: 0x1FC4C1C
        private void OnUnhandledLoadException(Exception ex)
        {
            if ((*(0x3B0B253) & 1) != 0) {
                x1 = ex;
                x19 = ex;
                x20 = this;
                x21 = &slot("Failed to start game" /* string literal */);
                goto L_1FC4CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Versioning));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldBase.OnFailedToLoadSaveGame()));
            IL2CPP_RUNTIME_CLASS_INIT("\n" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(": " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Failed to start game" /* string literal */);
            *(0x3B0B253) = 1;
            x21 = &slot("Failed to start game" /* string literal */);
            L_1FC4CB0:
            this.<LoadFailed>k__BackingField = 1;
            if (ex == 0) {
                x21 = MEM64(x21);
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC4D28;
            }
            if (MEM8(MEM64(ex) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException) + 0x12C)) {
                x21 = MEM64(x21);
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC4D28;
            }
            if (MEM64((MEM64(MEM64(ex) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException)) {
                x21 = MEM64(x21);
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC4D28;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(ex) + 0x188))(ex, MEM64(MEM64(ex) + 0x190), x2, x3, x4, x5, x6, x7);
            t2 = System.String.Concat(MEM64(x21), ": " /* string literal */, t1);
            x21 = t2;
            x24 = &slot(typeof(UnityEngine.Debug));
            L_1FC4D28:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FC4D38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FC4D38:
            t3 = UnityEngine.Debug.get_isDebugBuild();
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1FC4D6C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Versioning) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Versioning);
                goto L_1FC4D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Versioning));
            x0 = typeof(Pixelfactor.IP.Versioning);
            L_1FC4D60:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC4DA0;
            L_1FC4D6C:
            if (ex == 0) goto L_1FC4E58;
            t4 = INDIRECT_CALL(MEM64(MEM64(ex) + 0x168))(ex, MEM64(MEM64(ex) + 0x170), x2, x3, x4, x5, x6, x7);
            t5 = System.String.Concat(x21, "\n" /* string literal */, t4);
            x21 = t5;
            L_1FC4DA0:
            if (*(0x3B067FC) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1FC4DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1FC4DC8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FC4E58;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldBase.OnFailedToLoadSaveGame()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FC4E58;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x21, 1, x0, 2, 0, 0x202);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FC4E3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FC4E3C:
            UnityEngine.Debug.LogException(ex); // tail call
            return;
            L_1FC4E58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC5B20 Offset: 0x1FC5B20
        public bool get_LoadFailed()
        {
            return this.<LoadFailed>k__BackingField;
        }

        // RVA: 0x1FC5B28 Offset: 0x1FC5B28
        private void set_LoadFailed(bool value)
        {
            this.<LoadFailed>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1FC5B34 Offset: 0x1FC5B34
        protected internal virtual bool OnAboutToKillPerson(Person person)
        {
            if ((*(0x3B0B254) & 1) != 0) {
                x0 = this;
                x1 = person;
                x19 = this;
                x20 = person;
                goto L_1FC5B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            *(0x3B0B254) = 1;
            L_1FC5B64:
            if (person == 0) goto L_1FC5BD0;
            t1 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(person);
            if ((t1 & 1) == 0) goto L_1FC5BB8;
            t2 = INDIRECT_CALL(MEM64(this.LoadData + 0x188))(this, person, MEM64(this.LoadData + 0x190), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1FC5BC0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x19 = this.engine;
                goto L_1FC5BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x19 = this.engine;
            L_1FC5BAC:
            Pixelfactor.IP.Engine.SaveGame.EngineIO.TryDeletePreviousSaveFileWhenPermadeath(x19);
            L_1FC5BB8:
            x0 = 1;
            goto L_1FC5BC4;
            L_1FC5BC0:
            x0 = 0;
            L_1FC5BC4:
            return x0;
            L_1FC5BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC5BD4 Offset: 0x1FC5BD4
        public bool get_RespawnOnDeath()
        {
            if ((*(0x3B0B255) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FC5C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B255) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FC5C14:
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FC5C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1FC5C34:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_1FC5C5C;
            t3 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC5CFC;
            }
            if (MEM8(t3 + 0x24) == 0) goto L_1FC5C6C;
            L_1FC5C5C:
            x0 = 0;
            L_1FC5C60:
            return x0;
            L_1FC5C6C:
            t4 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FC5CFC;
            }
            if (MEM32(t4 + 0x20) == 1) goto L_1FC5CF4;
            if (MEM32(t4 + 0x20) == 2) goto L_1FC5C5C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC5CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC5CA4:
            if (*(0x3B07B16) != 0) goto L_1FC5CC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FC5CC4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC5CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC5CD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC5CFC;
            x0 = (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x441) != 0 ? 1 : 0);
            goto L_1FC5C60;
            L_1FC5CF4:
            x0 = 1;
            goto L_1FC5C60;
            L_1FC5CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC5DC0 Offset: 0x1FC5DC0
        public bool TryRespawn(Person person)
        {
            if ((*(0x3B0B256) & 1) != 0) {
                x19 = person;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC5E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B256) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC5E08:
            t1 = Pixelfactor.IP.Engine.WorldBase.FindPlayerRespawnUnit(this, person);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_1FC5E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_1FC5E2C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1FC5EAC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC5E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC5E58:
            if (*(0x3B067FB) != 0) goto L_1FC5E78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC5E78:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC5E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC5E8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC5EC0;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), x19);
            x0 = 1;
            goto L_1FC5EB0;
            L_1FC5EAC:
            x0 = 0;
            L_1FC5EB0:
            return x0;
            L_1FC5EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC64D8 Offset: 0x1FC64D8
        protected internal virtual bool OnAboutToKillLocalPlayer(Person person)
        {
            if ((*(0x3B0B257) & 1) != 0) {
                x1 = person;
                x19 = this;
                x20 = person;
                goto L_1FC6520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("You were killed" /* string literal */);
            *(0x3B0B257) = 1;
            L_1FC6520:
            t1 = Pixelfactor.IP.Engine.WorldBase.get_RespawnOnDeath(this);
            if ((t1 & 1) == 0) goto L_1FC6680;
            t2 = Pixelfactor.IP.Engine.WorldBase.FindPlayerRespawnUnit(this, person);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1FC6558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1FC6558:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1FC6680;
            if (person == 0) {
                x0 = t3;
                goto L_1FC6690;
            }
            MEM32(person + 0x40) = (MEM32(person + 0x40) + 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC6594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC6594:
            if (*(0x3B067FB) != 0) goto L_1FC65B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC65B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC65C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC65C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC6690;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), x19);
            if (*(0x3B067FC) != 0) {
                x19 = 0x3b06000;
                goto L_1FC6600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = 0x3b06000;
            L_1FC6600:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FC6690;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FC6690;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60));
            if (MEM8(x19 + 0x7FC) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1FC6644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x19 + 0x7FC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1FC6644:
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_1FC6690;
            if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x60);
                goto L_1FC6690;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x60), "You were killed" /* string literal */, 0, 0);
            x0 = 0;
            goto L_1FC6684;
            L_1FC6680:
            x0 = 1;
            L_1FC6684:
            return x0;
            L_1FC6690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC6694 Offset: 0x1FC6694
        public void OnCombatDifficultyChanged()
        {
            if ((*(0x3B0B258) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC66CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B258) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC66CC:
            if (((this.minCombatDifficultyIndex >> 31) & 1) != 0) {
                x0 = MEM64(x20);
                x8 = MEM32(MEM64(x20) + 0xE0);
                goto L_1FC6738;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = this.minCombatDifficultyIndex;
                goto L_1FC66E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = this.minCombatDifficultyIndex;
            L_1FC66E4:
            if (*(0x3B07B16) != 0) goto L_1FC6704;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FC6704:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC6718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC6718:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FC679C;
            }
            t1 = Pixelfactor.IP.Engine.GameController.get_CombatDifficultyLevelIndex(MEM64(MEM64(x0 + 0xB8) + 0x8));
            x0 = (x21 < t1 ? x21 : t1);
            goto L_1FC6788;
            L_1FC6738:
            if (x8 != 0) goto L_1FC6740;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FC6740:
            if (*(0x3B07B16) != 0) goto L_1FC6760;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FC6760:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC6774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC6774:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FC679C;
            }
            t2 = Pixelfactor.IP.Engine.GameController.get_CombatDifficultyLevelIndex(MEM64(MEM64(x0 + 0xB8) + 0x8));
            x0 = t2;
            L_1FC6788:
            this.minCombatDifficultyIndex = x0;
            return;
            L_1FC679C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC5EC4 Offset: 0x1FC5EC4
        public Unit FindPlayerRespawnUnit(Person person)
        {
            if ((*(0x3B0B259) & 1) != 0) {
                x1 = person;
                x19 = person;
                x20 = 0x3b0b000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.<>c__DisplayClass105_0));
                goto L_1FC5FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Sector, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldBase.<>c__DisplayClass105_0.<FindPlayerRespawnUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldBase.<>c__DisplayClass105_0.<FindPlayerRespawnUnit>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.<>c__DisplayClass105_0));
            *(0x3B0B259) = 1;
            x20 = 0x3b0b000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.<>c__DisplayClass105_0));
            L_1FC5FA0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FC63F8;
            System.Object.ctor(x0);
            if (person == 0) {
                x20 = x0;
                goto L_1FC63F8;
            }
            t1 = Pixelfactor.IP.Engine.Person.get_Sector(person);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64((x0 + 0x10));
                x22 = (x0 + 0x10);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FC5FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64((x0 + 0x10));
            x22 = (x0 + 0x10);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FC5FF8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x21 = 0;
                goto L_1FC63DC;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.GetBestRespawnShipInSector(t2, MEM64(x22), person, x3);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                goto L_1FC6034;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            L_1FC6034:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) != 0) goto L_1FC63DC;
            t5 = Pixelfactor.IP.Engine.Person.get_Sector(person);
            t6 = Pixelfactor.IP.Engine.WorldBase.GetBestRespawnStationInSector(t5, t5, person, MEM64(person + 0x88));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t6;
                goto L_1FC607C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t6;
            L_1FC607C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) != 0) goto L_1FC63DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC60A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC60A8:
            if (*(0x3B067FB) != 0) goto L_1FC60C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC60C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC60DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC60DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC63F8;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, bool>));
            if (x0 == 0) goto L_1FC63F8;
            System.Func<object, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.WorldBase.<>c__DisplayClass105_0.<FindPlayerRespawnUnit>b__0()));
            t8 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), x0);
            t9 = System.Linq.Enumerable.ToList<object>(t8);
            if (MEM64(x20 + 0x18) != 0) {
                x21 = t9;
                x22 = MEM64(x20 + 0x18);
                x23 = (x20 + 0x18);
                goto L_1FC6194;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, int>));
            if (x0 == 0) {
                x23 = (x20 + 0x18);
                goto L_1FC63F8;
            }
            System.Func<object, int>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.WorldBase.<>c__DisplayClass105_0.<FindPlayerRespawnUnit>b__1()));
            MEM64(x20 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), x0);
            x21 = t9;
            x22 = x0;
            x23 = (x20 + 0x18);
            L_1FC6194:
            t10 = System.Linq.Enumerable.OrderBy<object, int>(x21, x22);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FC63F8;
            }
            if (MEM16(MEM64(t10) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
                x20 = t10;
                goto L_1FC61EC;
            }
            x0 = t10;
            x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
            x10 = (MEM64(MEM64(t10) + 0xB0) + 8);
            x20 = t10;
            x8 = MEM64(t10);
            x9 = MEM16(MEM64(t10) + 0x12A);
            L_1FC61D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC61FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC61D4;
            }
            L_1FC61EC:
            il2cpp_helper_0xB00148(x20);
            goto L_1FC6208;
            L_1FC61FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC6208:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t11 == 0) {
                x0 = t11;
                x20 = t11;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1FC63FC;
            }
            x0 = t11;
            x20 = t11;
            x23 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Sector>));
            L_1FC6234:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1FC6264;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FC624C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC6274;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC624C;
            }
            L_1FC6264:
            il2cpp_helper_0xB00148(x20);
            goto L_1FC6280;
            L_1FC6274:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC6280:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FC6368;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1FC62C0;
            }
            x0 = t12;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FC62A8:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC62D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC62A8;
            }
            L_1FC62C0:
            il2cpp_helper_0xB00148(x20);
            goto L_1FC62DC;
            L_1FC62D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC62DC:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t14 = Pixelfactor.IP.Engine.WorldBase.GetBestRespawnShipInSector(t13, t13, person, x3);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t14;
                x22 = t13;
                goto L_1FC630C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t14;
            x22 = t13;
            L_1FC630C:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) != 0) {
                x0 = t15;
                goto L_1FC6358;
            }
            t16 = Pixelfactor.IP.Engine.WorldBase.GetBestRespawnStationInSector(t15, x22, person, MEM64(person + 0x88));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t16;
                goto L_1FC6344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t16;
            L_1FC6344:
            t17 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_1FC6234;
            }
            x0 = t17;
            L_1FC6358:
            if (x20 != 0) {
                x19 = 0;
                x22 = 9;
                goto L_1FC6378;
            }
            x19 = 0;
            x22 = 9;
            goto L_1FC63D0;
            L_1FC6368:
            if (x20 == 0) {
                x19 = 0;
                x21 = 0;
                x22 = 10;
                goto L_1FC63D0;
            }
            x19 = 0;
            x21 = 0;
            x22 = 10;
            L_1FC6378:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FC63A8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FC6390:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC63B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC6390;
            }
            L_1FC63A8:
            il2cpp_helper_0xB00148(x20);
            goto L_1FC63C4;
            L_1FC63B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC63C4:
            t18 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC63D0:
            if (x19 != 0) goto L_1FC6400;
            x21 = (x22 == 9 ? x21 : 0);
            L_1FC63DC:
            return x21;
            L_1FC63F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC63FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6400:
            il2cpp_helper_0xAF5570(x19);
            goto L_1FC6428;
            L_1FC6428:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FC6454;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            if (x20 != 0) {
                x0 = t20;
                x19 = MEM64(t19);
                x21 = 0;
                x22 = 0;
                goto L_1FC6378;
            }
            x19 = MEM64(t19);
            x21 = 0;
            x22 = 0;
            goto L_1FC63D0;
            L_1FC6454:
            if (x20 == 0) {
                x19 = 0;
                goto L_1FC64B4;
            }
            x19 = 0;
            L_1FC645C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FC648C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FC6474:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC649C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC6474;
            }
            L_1FC648C:
            il2cpp_helper_0xB00148(x20);
            goto L_1FC64A8;
            L_1FC649C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC64A8:
            t21 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC64B4:
            if (x19 != 0) goto L_1FC64C0;
            _Unwind_Resume(x21);
            L_1FC64C0:
            il2cpp_helper_0xAF5570(x19);
            if (x20 != 0) {
                x21 = x0;
                goto L_1FC645C;
            }
            x21 = x0;
            goto L_1FC64B4;
        }

        // RVA: 0x1FC67A8 Offset: 0x1FC67A8
        public Unit GetBestRespawnShipInSector(Sector sector, Person person, Faction personFaction)
        {
            if ((*(0x3B0B25A) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = person;
                x20 = person;
                x3 = personFaction;
                goto L_1FC6838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B25A) = 1;
            L_1FC6838:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1FC6A48;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t1 == 0) goto L_1FC6A00;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            f14 = 0;
            f15 = 0;
            x0 = t2;
            x19 = 0;
            x21 = &slot(typeof(System.Math));
            x25 = 0x3b06000;
            x26 = 1;
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FC68B0:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FC69E8;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1FC68D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1FC68D4:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(x22);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FC68B0;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_1FC6A38;
            }
            if (person == 0) {
                x0 = t4;
                goto L_1FC6A3C;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                x24 = MEM64(person + 0x88);
                goto L_1FC6904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x22 + 0xA8);
            x24 = MEM64(person + 0x88);
            L_1FC6904:
            t5 = UnityEngine.Object.op_Equality(x23, x24);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC68B0;
            }
            t6 = UnityEngine.Component.get_transform(x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FC6A40;
            }
            UnityEngine.Transform.get_position(t6);
            t7 = UnityEngine.Component.get_transform(person);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FC6A44;
            }
            UnityEngine.Transform.get_position(t7);
            if (MEM8(x25 + 0x710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FC6974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x710) = x26;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1FC6974:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC6984;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC6984:
            if (MEM32(local_b0 + 0xE0) != 0) goto L_1FC6994;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_1FC6994:
            t8 = UnityEngine.Object.op_Equality(x19, 0);
            f15 = (((((f14 - sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))))) > f15 ? 1 : 0) | t8) & 1) != 0 ? (f14 - sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))))) : f15);
            x0 = t8;
            x19 = (((((f14 - sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))))) > f15 ? 1 : 0) | t8) & 1) != 0 ? x22 : x19);
            goto L_1FC68B0;
            L_1FC69E8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1FC6A04;
            L_1FC6A00:
            x19 = 0;
            L_1FC6A04:
            return x19;
            L_1FC6A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6A3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6A44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC6A90;
            L_1FC6A90:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FC6ACC;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1FC6A04;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1FC6ACC:
            x21 = 0;
            goto L_1FC6AD8;
            L_1FC6AD8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FC6AF8;
            _Unwind_Resume(x20);
            L_1FC6AF8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC6B04 Offset: 0x1FC6B04
        public Unit GetBestRespawnStationInSector(Sector sector, Person person, Faction personFaction)
        {
            if ((*(0x3B0B25B) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = person;
                x20 = personFaction;
                x21 = person;
                x3 = personFaction;
                goto L_1FC6B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B25B) = 1;
            L_1FC6B8C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1FC6E7C;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) goto L_1FC6E28;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_30 = local_18;
            local_20 = local_8;
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f13 = 0;
            f15 = ?;
            f9 = 0;
            x0 = t2;
            x19 = 0;
            x22 = &slot(typeof(System.Math));
            x25 = 0x467a0000;
            x26 = 2;
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FC6C10:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FC6E10;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_1FC6E60;
            }
            if (MEM8(x23 + 0x30) == 0) {
                x0 = t3;
                goto L_1FC6C10;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(x23, personFaction);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1FC6C10;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x23);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC6C10;
            }
            if (MEM64(x23 + 0xE0) == 0) {
                x0 = t5;
                goto L_1FC6E68;
            }
            t6 = UnityEngine.Random.get_value();
            if (person == 0) goto L_1FC6E64;
            if (MEM64(person + 0x88) == 0) goto L_1FC6E6C;
            if (MEM64(MEM64(person + 0x88) + 0xA0) == 0) {
                x0 = MEM64(MEM64(person + 0x88) + 0xA0);
                goto L_1FC6E70;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(MEM64(person + 0x88) + 0xA0), x23, 0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f8 = ((t7 & 1) != 0 ? ((MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 8 : x26) ? (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? f10 : f15) : (MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 0x1000 : 4) ? f11 : f9)) + (t6 * f10)) : (((MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 8 : x26) ? (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? f10 : f15) : (MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 0x1000 : 4) ? f11 : f9)) + (t6 * f10)) + -0x3db80000));
                x24 = MEM64(x23 + 0xA8);
                goto L_1FC6CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f8 = ((t7 & 1) != 0 ? ((MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 8 : x26) ? (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? f10 : f15) : (MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 0x1000 : 4) ? f11 : f9)) + (t6 * f10)) : (((MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 8 : x26) ? (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? f10 : f15) : (MEM32(MEM64(x23 + 0xE0) + 0x38) == (MEM32(MEM64(x23 + 0xE0) + 0x38) > 4 ? 0x1000 : 4) ? f11 : f9)) + (t6 * f10)) + -0x3db80000));
            x24 = MEM64(x23 + 0xA8);
            L_1FC6CF0:
            local_4 = f13;
            t8 = UnityEngine.Object.op_Equality(x24, personFaction);
            t9 = UnityEngine.Component.get_transform(x23);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FC6E74;
            }
            UnityEngine.Transform.get_position(t9);
            t10 = UnityEngine.Component.get_transform(person);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FC6E78;
            }
            UnityEngine.Transform.get_position(t10);
            if (local_b710 != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = ((t8 & 1) != 0 ? (f8 + f12) : f8);
                f8 = f0;
                f9 = f1;
                goto L_1FC6D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_b710 = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = ((t8 & 1) != 0 ? (f8 + f12) : f8);
            f8 = f0;
            f9 = f1;
            L_1FC6D70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FC6D80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FC6D80:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1FC6D90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1FC6D90:
            t11 = UnityEngine.Object.op_Equality(x19, 0);
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f13 = (((((f14 + (min((sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) / x25), ?) * ?)) > f13 ? 1 : 0) | t11) & 1) != 0 ? (f14 + (min((sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) / x25), ?) * ?)) : f13);
            f9 = 0;
            x0 = t11;
            x19 = (((((f14 + (min((sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) / x25), ?) * ?)) > f13 ? 1 : 0) | t11) & 1) != 0 ? x23 : x19);
            goto L_1FC6C10;
            L_1FC6E10:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1FC6E2C;
            L_1FC6E28:
            x19 = 0;
            L_1FC6E2C:
            return x19;
            L_1FC6E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6E68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6E6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC6E7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC6ED8;
            L_1FC6ED8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FC6F14;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_1FC6E2C;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x20 = x0;
            L_1FC6F14:
            x21 = 0;
            goto L_1FC6F20;
            L_1FC6F20:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FC6F40;
            _Unwind_Resume(x20);
            L_1FC6F40:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC4E5C Offset: 0x1FC4E5C
        private void OnWorldInitSuccessful(bool isLoadedGame)
        {
            if ((*(0x3B0B25C) & 1) != 0) {
                x1 = isLoadedGame;
                x19 = this;
                x20 = isLoadedGame;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC4F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            IL2CPP_RUNTIME_CLASS_INIT("Initialising World: Finished" /* string literal */);
            *(0x3B0B25C) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC4F54:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC4F74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC4F74:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1FC4F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1FC4F94:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC4FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC4FA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC56FC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FC4FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FC4FD0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FC5044;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC4FF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC4FF4:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC5010;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC5010:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5024:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC56FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Scenarios.FactionSpawner.CompileFactionTypeSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180), this);
            L_1FC5044:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC5054;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC5054:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC5070;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC5070:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5084:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC56FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FC56FC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_1FC50E4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FC5118;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FC5108;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FC5108:
            Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.FindGasCloudForUnitsInSector(x22);
            goto L_1FC50E4;
            L_1FC5118:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FC5124:
            Pixelfactor.IP.Engine.WorldBase.RemoveInvalidRotations(x0);
            Pixelfactor.IP.Engine.WorldBase.ApplyScenarioOptions(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1FC5148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FC5148:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC5164;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC5164:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5178:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Engine.EngineASX.AllFactionsDiscoverOwnUnits(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC51A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC51A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC51BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC51BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Engine.EngineASX.RefreshSectorContentType(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC51EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC51EC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5200:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Engine.EngineASX.RecalculateAllNetWorths(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.WorldBase.StartPlayerAsPilotIfPossible(this);
            Pixelfactor.IP.Engine.WorldBase.RefreshElapsedGameWorldDays(this);
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorSecurityLevels(x0);
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorStaticInfo(x0);
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorControl(this);
            Pixelfactor.IP.Engine.WorldBase.CacheAllTraderBoughtCargoTypes(this);
            if ((isLoadedGame & 1) == 0) goto L_1FC5248;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.TraderHeatmapSeed.TraderHeatmapSeeder.SeedHeatmap();
            L_1FC5248:
            Pixelfactor.IP.Engine.WorldBase.CreateAndInitFactions(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC5260;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC5260:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC527C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC527C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5290:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC56FC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_1FC52BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_1FC52BC:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1FC5330;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC52E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC52E0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC52FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC52FC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5310:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC56FC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateStatsIfNull(t6);
            L_1FC5330:
            t7 = INDIRECT_CALL(MEM64(this.LoadData + 0x1E8))(this, MEM64(this.LoadData + 0x1F0), x2, x3, x4, x5, x6, x7);
            if (this.Initialised == 0) goto L_1FC535C;
            t8 = INDIRECT_CALL(MEM64(this.Initialised + 0x18))(MEM64(this.Initialised + 0x40), this, MEM64(this.Initialised + 0x28), x3, x4, x5, x6, x7);
            L_1FC535C:
            if ((isLoadedGame & 1) != 0) goto L_1FC5368;
            Pixelfactor.IP.Engine.WorldBase.DiscoverStationsAndFactionsInRange(this);
            L_1FC5368:
            Pixelfactor.IP.Engine.WorldBase.CacheAllFactionValidTraders(this);
            if (this.engine == 0) goto L_1FC56FC;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(this.engine + 0x2C8);
                goto L_1FC538C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(this.engine + 0x2C8);
            L_1FC538C:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_1FC53B8;
            if (this.engine == 0) {
                x0 = t9;
                goto L_1FC56FC;
            }
            if (MEM64(this.engine + 0x2C8) == 0) {
                x0 = MEM64(this.engine + 0x2C8);
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Engine.Sector.UpdateAllUnitsVisibility(MEM64(this.engine + 0x2C8));
            L_1FC53B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC53C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC53C8:
            if (*(0x3B07B16) != 0) {
                x26 = 0x3b07000;
                goto L_1FC53E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x26 = 0x3b07000;
            L_1FC53E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC53FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC53FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FC56FC;
            }
            t10 = Pixelfactor.IP.Engine.GameController.get_CombatDifficultyLevelIndex(MEM64(MEM64(x0 + 0xB8) + 0x8));
            this.minCombatDifficultyIndex = t10;
            if ((isLoadedGame & 1) != 0) {
                x0 = t10;
                goto L_1FC5444;
            }
            if (this.GivePlayerDefaultTitleOnNewGame == 0) {
                x0 = t10;
                goto L_1FC5434;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_1FC5430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FC5430:
            Pixelfactor.IP.Engine.WorldBase.AutoAssignPlayerPersonTitle();
            L_1FC5434:
            if (this.GivePlayerDefaultFactionNameOnNewGame == 0) goto L_1FC5444;
            Pixelfactor.IP.Engine.WorldBase.ApplyDefaultPlayerFactionName(this);
            L_1FC5444:
            Pixelfactor.IP.Engine.WorldBase.AutoAssignShipNames(x0);
            Pixelfactor.IP.Engine.WorldBase.SetDockedAbandonedShipsToSameFactionAsDock(x0);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyWorldLoadedAndReady(this.engine);
            Pixelfactor.IP.Engine.WorldBase.RandomizeTradeSearchStartTimes(x0);
            Pixelfactor.IP.Engine.WorldBase.RandomizeFactionIntelScanStartTimes(x0);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_1FC5478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_1FC5478:
            MEM64(MEM64(x0 + 0xB8)) = 0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x27) + 0xB8), 0);
            this.hasInitialised = 1;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC54A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC54A8:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC54C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC54C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC54D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC54D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC56FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FC56FC;
            }
            t11 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t11;
            x22 = 1;
            L_1FC5514:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FC55AC;
            }
            t13 = UnityEngine.Time.get_time();
            t14 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t13;
                f9 = t14;
                goto L_1FC5550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t13;
            f9 = t14;
            L_1FC5550:
            if (MEM8(x26 + 0xB16) != 0) goto L_1FC5564;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0xB16) = x22;
            L_1FC5564:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC5578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC5578:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC56EC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FC56F0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_1FC56F4;
            if (x25 == 0) goto L_1FC56F8;
            MEM32(x25 + 0x1CC) = (f8 + (f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x6C)));
            goto L_1FC5514;
            L_1FC55AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FC55C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC55D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC55D0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC55EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC55EC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5600:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC56FC;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FC5620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
            L_1FC5620:
            Pixelfactor.IP.Engine.WorldBase.RecordFactionStartingStats(x21);
            if ((isLoadedGame & 1) == 0) goto L_1FC5634;
            Pixelfactor.IP.Engine.WorldBase.PerformImmediateScanFromAllUnits(x0, 0);
            L_1FC5634:
            Pixelfactor.IP.Engine.WorldBase.RandomizeNextBroadcastTimes(x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC5648;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC5648:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FC5664;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FC5664:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FC5678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FC5678:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC56FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18);
                goto L_1FC56FC;
            }
            Pixelfactor.IP.Engine.Factions.FactionSectorStats.CompileAll(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18));
            this.timeInitialized = 0;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_1FC56B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_1FC56B0:
            UnityEngine.Debug.Log("Initialising World: Finished" /* string literal */, this);
            return;
            L_1FC56EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC56F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC56F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC56F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC56FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC570C;
            L_1FC570C:
            x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            goto L_1FC5860;
            L_1FC5860:
            if (x1 != 1) goto L_1FC5894;
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t15) == 0) goto L_1FC55C0;
            il2cpp_helper_0xAF5570(MEM64(t15));
            L_1FC5894:
            local_0 = x0;
            x21 = 0;
            goto L_1FC58A4;
            L_1FC58A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 == 0) goto L_1FC5914;
            il2cpp_helper_0xAF5570(x21);
            local_0 = x0;
            if (x1 != 1) goto L_1FC58F8;
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t17) == 0) {
                x22 = MEM64(t17);
                goto L_1FC5124;
            }
            il2cpp_helper_0xAF5570(MEM64(t17));
            L_1FC58F8:
            x22 = 0;
            goto L_1FC5904;
            L_1FC5904:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_1FC591C;
            L_1FC5914:
            _Unwind_Resume(x0);
            L_1FC591C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC9DF8 Offset: 0x1FC9DF8
        private void RandomizeNextBroadcastTimes()
        {
            if ((*(0x3B0B25D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC9EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B25D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC9EA8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC9EC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC9EC8:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FC9EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FC9EE8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC9EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC9EFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCA12C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FCA12C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = 0x3b07000;
            x27 = 1;
            L_1FC9F6C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCA0C8;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FCA120;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC9F6C;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FC9FB0:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FCA050;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_1FCA080;
            }
            t6 = UnityEngine.Time.get_time();
            t7 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f8 = t6;
                f9 = t7;
                x20 = MEM64(local_18 + 0x88);
                goto L_1FC9FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f8 = t6;
            f9 = t7;
            x20 = MEM64(local_18 + 0x88);
            L_1FC9FF4:
            if (MEM8(x26 + 0xB16) != 0) goto L_1FCA008;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x26 + 0xB16) = x27;
            L_1FCA008:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FCA01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FCA01C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCA088;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FCA068;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1FCA070;
            if (x20 == 0) goto L_1FCA078;
            MEM32(x20 + 0x28) = (f8 + (f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xE0)));
            goto L_1FC9FB0;
            L_1FCA050:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_1FC9F6C;
            }
            x20 = 0;
            goto L_1FCA124;
            L_1FCA068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCA120;
            L_1FCA070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCA120;
            L_1FCA078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCA120;
            L_1FCA080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCA120;
            L_1FCA088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCA120;
            L_1FCA0C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FCA0D4:
            return;
            L_1FCA120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCA124:
            il2cpp_helper_0xAF5570(x20);
            L_1FCA12C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCA150;
            L_1FCA150:
            if (x1 != 1) goto L_1FCA17C;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_1FCA0D4;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_1FCA17C:
            x19 = 0;
            x20 = x0;
            goto L_1FCA18C;
            L_1FCA18C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FCA1A4;
            _Unwind_Resume(x20);
            L_1FCA1A4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC8B00 Offset: 0x1FC8B00
        private void SetDockedAbandonedShipsToSameFactionAsDock()
        {
            if ((*(0x3B0B25E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC8BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B25E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC8BAC:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC8BCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC8BCC:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FC8BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FC8BEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC8C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC8C00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC8E38;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FC8E38;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FC8C68:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC8DA4;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1FC8E24;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 2);
            if (t3 == 0) goto L_1FC8CF4;
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FC8CB0:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC8CE0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FC8CD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FC8CD4:
            Pixelfactor.IP.Engine.WorldBase.SetDockedAbandonedUnitToSameFactionAsDock(x20);
            goto L_1FC8CB0;
            L_1FC8CE0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_1FC8E28;
            }
            x20 = 0;
            L_1FC8CF4:
            t6 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 1);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FC8C68;
            }
            t7 = System.Collections.Generic.HashSet<object>.GetEnumerator(t6);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            L_1FC8D24:
            t8 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FC8D54;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FC8D48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FC8D48:
            Pixelfactor.IP.Engine.WorldBase.SetDockedAbandonedUnitToSameFactionAsDock(x19);
            goto L_1FC8D24;
            L_1FC8D54:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_1FC8C68;
            x19 = 0;
            goto L_1FC8E30;
            L_1FC8DA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FC8DB0:
            return;
            L_1FC8E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC8E28:
            il2cpp_helper_0xAF5570(x20);
            L_1FC8E30:
            il2cpp_helper_0xAF5570(x19);
            L_1FC8E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC8E78;
            L_1FC8E78:
            if (x1 != 1) goto L_1FC8EA4;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_1FC8DB0;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_1FC8EA4:
            x19 = 0;
            x20 = x0;
            goto L_1FC8EB4;
            L_1FC8EB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FC8ECC;
            _Unwind_Resume(x20);
            L_1FC8ECC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCA1B0 Offset: 0x1FCA1B0
        private static void SetDockedAbandonedUnitToSameFactionAsDock(Unit unit)
        {
            if ((*(0x3B0B25F) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1FCA1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B25F) = 1;
            L_1FCA1E8:
            if (unit == 0) goto L_1FCA2BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FCA208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FCA208:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FCA2B0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1FCA234;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FCA234:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FCA258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1FCA258:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FCA2B0;
            if (x20 == 0) {
                x0 = t3;
                goto L_1FCA2BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_1FCA284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0xA8);
            L_1FCA284:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FCA2B0;
            Pixelfactor.IP.Engine.Unit.set_Faction(unit, MEM64(x20 + 0xA8)); // tail call
            return;
            L_1FCA2B0:
            return;
            L_1FCA2BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC845C Offset: 0x1FC845C
        private void ApplyDefaultPlayerFactionName()
        {
            if ((*(0x3B0B260) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC84AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B260) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC84AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC84BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC84BC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1FC84DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1FC84DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC84F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC84F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC87C4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FC8524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FC8524:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FC8548;
            L_1FC8538:
            return;
            L_1FC8548:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ScenarioInfo;
                goto L_1FC855C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ScenarioInfo;
            L_1FC855C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FC8658;
            if (this.ScenarioInfo == 0) {
                x0 = t3;
                goto L_1FC87C4;
            }
            if (MEM32(this.ScenarioInfo + 0x90) != 0xfa0) goto L_1FC8658;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC8594;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC8594:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC85B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC85B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC85C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC85C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC87C4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_1FC87C4;
            }
            if (MEM32(t4 + 0x1F4) == 0x1f40) goto L_1FC8658;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC85FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC85FC:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC8618;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC8618:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC862C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC862C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC87C4;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1FC87C4;
            }
            if (MEM32(t5 + 0x1F4) < 0x1) goto L_1FC8538;
            L_1FC8658:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC8668;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC8668:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC8684;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC8684:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC8698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC8698:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC87C4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t6;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC86CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t6;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC86CC:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FC86EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FC86EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC8700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC8700:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC87C4;
            if (x19 == 0) goto L_1FC87C4;
            MEM64(x19 + 0x1C0) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x58);
            IL2CPP_WRITE_BARRIER((x19 + 0x1c0), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x58));
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC873C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC873C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC8750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC8750:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC87C4;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = t7;
                goto L_1FC8784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = t7;
            L_1FC8784:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC8798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC8798:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC87C4;
            if (x19 == 0) goto L_1FC87C4;
            MEM64(x19 + 0x1E8) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x60);
            IL2CPP_WRITE_BARRIER((x19 + 0x1e8), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x60)); // tail call
            return;
            L_1FC87C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC6F4C Offset: 0x1FC6F4C
        private void RemoveInvalidRotations()
        {
            if ((*(0x3B0B261) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC7008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B261) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC7008:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC7028;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC7028:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FC7048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FC7048:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC705C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC705C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC7384;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FC7384;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FC70CC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC72EC;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1FC7370;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 1);
            if (t3 == 0) goto L_1FC71F4;
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FC7114:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC71E0;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_1FC7270;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x70);
                goto L_1FC7140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(x20 + 0x70);
            L_1FC7140:
            t6 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t6 & 1) != 0) goto L_1FC71A0;
            if (MEM64(x20 + 0x70) == 0) {
                x0 = t6;
                goto L_1FC7278;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x70) + 0xC8);
                goto L_1FC7170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(MEM64(x20 + 0x70) + 0xC8);
            L_1FC7170:
            t7 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t7 & 1) != 0) goto L_1FC71A0;
            if (MEM64(x20 + 0x70) == 0) {
                x0 = t7;
                goto L_1FC7280;
            }
            if (MEM64(MEM64(x20 + 0x70) + 0xC8) == 0) {
                x0 = t7;
                goto L_1FC7288;
            }
            if (MEM32(MEM64(MEM64(x20 + 0x70) + 0xC8) + 0x18) != 0) goto L_1FC71C0;
            L_1FC71A0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FC71B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FC71B0:
            Pixelfactor.IP.Engine.UnitExtensions.ClearZAndXRotation(x20);
            goto L_1FC7114;
            L_1FC71C0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FC71D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FC71D0:
            Pixelfactor.IP.Engine.UnitExtensions.ClearXRotation(x20);
            goto L_1FC7114;
            L_1FC71E0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_1FC7374;
            }
            x20 = 0;
            L_1FC71F4:
            t8 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, 2);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FC70CC;
            }
            t9 = System.Collections.Generic.HashSet<object>.GetEnumerator(t8);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            L_1FC7224:
            t10 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FC7258;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FC7248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FC7248:
            Pixelfactor.IP.Engine.UnitExtensions.ClearZAndXRotation(x19);
            goto L_1FC7224;
            L_1FC7258:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_1FC70CC;
            x19 = 0;
            goto L_1FC737C;
            L_1FC7270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC7370;
            L_1FC7278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC7370;
            L_1FC7280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC7370;
            L_1FC7288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC7370;
            L_1FC72EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FC72F8:
            return;
            L_1FC7370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7374:
            il2cpp_helper_0xAF5570(x20);
            L_1FC737C:
            il2cpp_helper_0xAF5570(x19);
            L_1FC7384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC73C4;
            L_1FC73C4:
            if (x1 != 1) goto L_1FC73F0;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1FC72F8;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_1FC73F0:
            x19 = 0;
            x20 = x0;
            goto L_1FC7400;
            L_1FC7400:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FC7418;
            _Unwind_Resume(x20);
            L_1FC7418:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC87C8 Offset: 0x1FC87C8
        public void AutoAssignShipNames()
        {
            if ((*(0x3B0B262) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC8864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B262) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC8864:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC8884;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC8884:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FC88A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FC88A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC88B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC88B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC8A7C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FC8A7C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1FC8918:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC8A20;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FC8A70;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC8918;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FC895C:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC89B4;
            }
            if (x19 == 0) {
                x0 = t5;
                goto L_1FC89CC;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t5;
                goto L_1FC89D4;
            }
            t6 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(x19 + 0x88) + 0x168));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FC895C;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_1FC89DC;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.RequiresShipName(MEM64(x19 + 0x88));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FC895C;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_1FC89E4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AutoAssignShipName(MEM64(x19 + 0x88));
            goto L_1FC895C;
            L_1FC89B4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x19 = 0;
                goto L_1FC8918;
            }
            x19 = 0;
            goto L_1FC8A74;
            L_1FC89CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC8A70;
            L_1FC89D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC8A70;
            L_1FC89DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC8A70;
            L_1FC89E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC8A70;
            L_1FC8A20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FC8A2C:
            return;
            L_1FC8A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC8A74:
            il2cpp_helper_0xAF5570(x19);
            L_1FC8A7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC8AA0;
            L_1FC8AA0:
            if (x1 != 1) goto L_1FC8ACC;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_1FC8A2C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_1FC8ACC:
            local_68 = x0;
            x19 = 0;
            goto L_1FC8ADC;
            L_1FC8ADC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FC8AF4;
            _Unwind_Resume(x0);
            L_1FC8AF4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC824C Offset: 0x1FC824C
        private static void AutoAssignPlayerPersonTitle()
        {
            if ((*(0x3B0B263) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC8294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B263) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC8294:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FC82A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FC82A4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FC82C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FC82C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC82D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC82D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC8458;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1FC8300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1FC8300:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1FC844C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FC8324;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FC8324:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FC8340;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FC8340:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC8354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC8354:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC8458;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FC8458;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) goto L_1FC8458;
            t2 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x18));
            if ((t2 & 1) == 0) goto L_1FC844C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FC8390;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FC8390:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FC83AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FC83AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC83C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC83C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC8458;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FC8458;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC83F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC83F0:
            if (*(0x3B07B16) != 0) goto L_1FC8410;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FC8410:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC8424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC8424:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC8458;
            if (x19 == 0) goto L_1FC8458;
            MEM64(x19 + 0x18) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50);
            IL2CPP_WRITE_BARRIER((x19 + 0x18), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50)); // tail call
            return;
            L_1FC844C:
            return;
            L_1FC8458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC9A6C Offset: 0x1FC9A6C
        private void PerformImmediateScanFromAllUnits(bool silent)
        {
            if ((*(0x3B0B264) & 1) != 0) {
                x1 = silent;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC9B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B264) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC9B18:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC9B38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC9B38:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FC9B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FC9B58:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC9B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC9B6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC9D74;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FC9D74;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1FC9BD4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC9D10;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1FC9D64;
            }
            if (MEM64(local_18 + 0x1F8) == 0) {
                x0 = MEM64(local_18 + 0x1F8);
                goto L_1FC9D68;
            }
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(local_18 + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_1FC9C10:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FC9CA4;
            }
            if (x26 == 0) {
                x0 = t4;
                goto L_1FC9CBC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64(x26 + 0x20);
                goto L_1FC9C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64(x26 + 0x20);
            L_1FC9C3C:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC9C10;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64(x26 + 0x88);
                goto L_1FC9C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64(x26 + 0x88);
            L_1FC9C64:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FC9C10;
            }
            if (MEM64(x26 + 0x88) == 0) {
                x0 = MEM64(x26 + 0x88);
                goto L_1FC9CC4;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.ShouldPerformScan(MEM64(x26 + 0x88));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FC9C10;
            }
            if (MEM64(x26 + 0x88) == 0) {
                x0 = MEM64(x26 + 0x88);
                goto L_1FC9CCC;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.PerformImmediateScan(MEM64(x26 + 0x88), 0);
            goto L_1FC9C10;
            L_1FC9CA4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x19 = 0;
                goto L_1FC9BD4;
            }
            x19 = 0;
            goto L_1FC9D6C;
            L_1FC9CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC9D64;
            L_1FC9CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC9D64;
            L_1FC9CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC9D64;
            L_1FC9D10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FC9D1C:
            return;
            L_1FC9D64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC9D68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC9D6C:
            il2cpp_helper_0xAF5570(x19);
            L_1FC9D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC9D98;
            L_1FC9D98:
            if (x1 != 1) goto L_1FC9DC4;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_1FC9D1C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_1FC9DC4:
            local_68 = x0;
            x19 = 0;
            goto L_1FC9DD4;
            L_1FC9DD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FC9DEC;
            _Unwind_Resume(x0);
            L_1FC9DEC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCA2C0 Offset: 0x1FCA2C0
        public virtual void OnPlayerFleetCreated(Fleet fleet)
        {
            return;
        }

        // RVA: 0x1FC7424 Offset: 0x1FC7424
        private void ApplyScenarioOptions()
        {
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC7444;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ScenarioOptions.ScenarioOptions.ApplyOptions(t1, this); // tail call
            return;
            L_1FC7444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC8ED8 Offset: 0x1FC8ED8
        private void RandomizeTradeSearchStartTimes()
        {
            if ((*(0x3B0B265) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC8F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0B265) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC8F84:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC8FA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC8FA4:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FC8FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FC8FC4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC8FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC8FD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC9190;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FC9190;
            }
            il2cpp_helper_0x1FD54F0(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458)); // tail call
            return;
            L_1FC9140:
            return;
            L_1FC9190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC91B0;
            L_1FC91B0:
            if (x1 != 1) goto L_1FC91DC;
            t1 = __cxa_begin_catch(x0);
            t2 = __cxa_end_catch(t1);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t1) == 0) goto L_1FC9140;
            il2cpp_helper_0xAF5570(MEM64(t1));
            L_1FC91DC:
            local_10 = x0;
            x19 = 0;
            goto L_1FC91EC;
            L_1FC91EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_1FC9204;
            _Unwind_Resume(x0);
            L_1FC9204:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC7764 Offset: 0x1FC7764
        private void CalculateSectorStaticInfo()
        {
            if ((*(0x3B0B266) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC7794;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B266) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC7794:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC77A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC77A4:
            if (*(0x3B067FB) != 0) goto L_1FC77C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC77C4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC77D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC77D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC77F4;
            }
            Pixelfactor.IP.Engine.EngineASX.RefreshSectorDistancesFromUniverseCenter(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1FC77F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC9210 Offset: 0x1FC9210
        private void RandomizeFactionIntelScanStartTimes()
        {
            if ((*(0x3B0B267) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC92D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B267) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC92D0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC92F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC92F0:
            if (*(0x3B067FB) != 0) goto L_1FC9314;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC9314:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC9328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC9328:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC96DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FC96DC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = 1;
            x25 = 0x3b07000;
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FC9398:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC9660;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1FC96BC;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x90);
                goto L_1FC93C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(x23 + 0x90);
            L_1FC93C4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FC9468;
            t4 = UnityEngine.Time.get_time();
            t5 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f8 = t4;
                f9 = t5;
                x21 = MEM64(x23 + 0x90);
                goto L_1FC9404;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f8 = t4;
            f9 = t5;
            x21 = MEM64(x23 + 0x90);
            L_1FC9404:
            if (*(0x3B067FB) != 0) goto L_1FC9420;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            *(0x3B067FB) = x24;
            L_1FC9420:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC9434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC9434:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC96CC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_1FC96D0;
            }
            if (MEM64(t6 + 0x200) == 0) {
                x0 = t6;
                goto L_1FC96D8;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_1FC96D4;
            }
            MEM32(x21 + 0x20) = (f8 + (f9 * MEM32(MEM64(t6 + 0x200) + 0x74)));
            x8 = MEM64(t6 + 0x200);
            L_1FC9468:
            if (MEM64(x23 + 0x1F8) == 0) {
                x0 = MEM64(x23 + 0x1F8);
                goto L_1FC96C0;
            }
            t7 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(x23 + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            L_1FC948C:
            t8 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FC95B0;
            }
            if (x23 == 0) {
                x0 = t8;
                goto L_1FC95C8;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x88);
                goto L_1FC94B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(x23 + 0x88);
            L_1FC94B8:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FC948C;
            }
            if (MEM8(x23 + 0x18) == 0) {
                x0 = MEM64(x20);
                x8 = MEM32(MEM64(x20) + 0xE0);
                goto L_1FC9530;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FC94E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FC94E4:
            if (MEM8(x25 + 0xB16) != 0) goto L_1FC94F8;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0xB16) = x24;
            L_1FC94F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC950C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC950C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC95E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FC95E0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1FC95D8;
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x28);
            goto L_1FC9580;
            L_1FC9530:
            if (x8 != 0) goto L_1FC9538;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FC9538:
            if (MEM8(x25 + 0xB16) != 0) goto L_1FC954C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0xB16) = x24;
            L_1FC954C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC9560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC9560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC95F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FC95F8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1FC9600;
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x2c);
            L_1FC9580:
            t10 = UnityEngine.Time.get_time();
            t11 = UnityEngine.Random.get_value();
            if (MEM64(x23 + 0x88) == 0) goto L_1FC95D0;
            MEM32(MEM64(x23 + 0x88) + 0x68) = (t10 + (MEM32(x8) * t11));
            goto L_1FC948C;
            L_1FC95B0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_1FC9398;
            x23 = 0;
            goto L_1FC96C4;
            L_1FC95C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC95D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC95D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC95E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC95E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC95F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC95F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC9600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC96BC;
            L_1FC9660:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FC9674:
            return;
            L_1FC96BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC96C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC96C4:
            il2cpp_helper_0xAF5570(x23);
            L_1FC96CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC96D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC96D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC96D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC96DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC9728;
            L_1FC9728:
            if (x1 != 1) goto L_1FC9760;
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_1FC9674;
            il2cpp_helper_0xAF5570(MEM64(t12));
            L_1FC9760:
            x19 = 0;
            x20 = x0;
            goto L_1FC9770;
            L_1FC9770:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FC9790;
            _Unwind_Resume(x20);
            L_1FC9790:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC75B8 Offset: 0x1FC75B8
        public void CalculateSectorSecurityLevels()
        {
            if ((*(0x3B0B268) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC761C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B268) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC761C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC7634;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC7634:
            if (*(0x3B067FB) != 0) goto L_1FC7654;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC7654:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC7668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC7668:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC76E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FC76E4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_1FC76A0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC76C4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FC76E0;
            }
            Pixelfactor.IP.Engine.Sector.RefreshSecurityLevel(0);
            goto L_1FC76A0;
            L_1FC76C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FC76D0:
            return;
            L_1FC76E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC76E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC76F0;
            L_1FC76F0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FC772C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FC76D0;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FC772C:
            x20 = 0;
            goto L_1FC7738;
            L_1FC7738:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FC7758;
            _Unwind_Resume(x19);
            L_1FC7758:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC77F8 Offset: 0x1FC77F8
        public void CalculateSectorControl()
        {
            if ((*(0x3B0B269) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC7860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B269) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC7860:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FC7878;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FC7878:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FC7898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FC7898:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC78AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC78AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC7920;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FC7920;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_1FC78E4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC7904;
            }
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorControl(this, 0);
            goto L_1FC78E4;
            L_1FC7904:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FC7910:
            return;
            L_1FC7920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7928:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FC795C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FC7910;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1FC795C:
            x19 = 0;
            goto L_1FC7968;
            L_1FC7968:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1FC7980;
            _Unwind_Resume(x20);
            L_1FC7980:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCA2C4 Offset: 0x1FCA2C4
        public void CalculateSectorControl(Sector sector)
        {
            t1 = Pixelfactor.IP.Engine.WorldBase.GetSectorControllingFaction(this, sector);
            if (sector == 0) {
                x0 = t1;
                goto L_1FCA2EC;
            }
            Pixelfactor.IP.Engine.Sector.ChangeControllingFaction(sector, t1, 0); // tail call
            return;
            L_1FCA2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCA2F0 Offset: 0x1FCA2F0
        public Faction GetSectorControllingFaction(Sector sector)
        {
            if ((*(0x3B0B26A) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                goto L_1FCA354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B26A) = 1;
            L_1FCA354:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1FCA448;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCA42C;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FCA3B0:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FCA410;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_1FCA440;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0xA8);
                goto L_1FCA3DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0xA8);
            L_1FCA3DC:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FCA3B0;
            }
            if (MEM64(x23 + 0xE0) == 0) {
                x0 = t4;
                goto L_1FCA444;
            }
            if (MEM32(MEM64(x23 + 0xE0) + 0x38) != 0x400) {
                x0 = t4;
                goto L_1FCA3B0;
            }
            x0 = t4;
            x19 = MEM64(x23 + 0xA8);
            x21 = 5;
            goto L_1FCA418;
            L_1FCA410:
            x19 = 0;
            x21 = 2;
            L_1FCA418:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1FCA424:
            x0 = (x21 == 5 ? x19 : 0);
            L_1FCA42C:
            return x0;
            L_1FCA440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCA444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCA448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCA45C;
            L_1FCA45C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FCA49C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1FCA4A4;
            }
            x19 = 0;
            x21 = 0;
            goto L_1FCA424;
            L_1FCA49C:
            x20 = 0;
            goto L_1FCA4B0;
            L_1FCA4A4:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1FCA4B0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FCA4D0;
            _Unwind_Resume(x19);
            L_1FCA4D0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC7448 Offset: 0x1FC7448
        private void StartPlayerAsPilotIfPossible()
        {
            if ((*(0x3B0B26B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC7480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0B26B) = 1;
            L_1FC7480:
            if (this.StartAsPilotIfPossible == 0) goto L_1FC7550;
            if (this.engine == 0) goto L_1FC7584;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.engine + 0x4B0);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FC74AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.engine + 0x4B0);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FC74AC:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1FC7550;
            if (x19 == 0) {
                x0 = t1;
                goto L_1FC7584;
            }
            if (MEM64(x19 + 0x48) == 0) {
                x0 = MEM64(x19 + 0x48);
                goto L_1FC7584;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsPilot(MEM64(x19 + 0x48));
            if ((t2 & 1) != 0) goto L_1FC7550;
            if (MEM64(x19 + 0x48) == 0) {
                x0 = t2;
                goto L_1FC7584;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x48) + 0x68);
                goto L_1FC74F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x19 + 0x48) + 0x68);
            L_1FC74F4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FC7550;
            if (MEM64(x19 + 0x48) == 0) {
                x0 = t3;
                goto L_1FC7584;
            }
            if (MEM64(MEM64(x19 + 0x48) + 0x68) == 0) {
                x0 = t3;
                goto L_1FC7584;
            }
            if (MEM64(MEM64(MEM64(x19 + 0x48) + 0x68) + 0xE0) == 0) {
                x0 = t3;
                goto L_1FC7584;
            }
            if (MEM8(MEM64(MEM64(MEM64(x19 + 0x48) + 0x68) + 0xE0) + 0xA7) == 0) goto L_1FC7550;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x48) + 0x68);
                goto L_1FC7540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(MEM64(x19 + 0x48) + 0x68);
            L_1FC7540:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FC755C;
            }
            L_1FC7550:
            return;
            L_1FC755C:
            if (MEM64(x19 + 0x48) == 0) {
                x1 = MEM64(x19 + 0x48);
                goto L_1FC7584;
            }
            if (MEM64(MEM64(x19 + 0x48) + 0x68) == 0) {
                x1 = MEM64(x19 + 0x48);
                goto L_1FC7584;
            }
            if (MEM64(MEM64(MEM64(x19 + 0x48) + 0x68) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x48) + 0x68) + 0x88);
                x1 = MEM64(x19 + 0x48);
                goto L_1FC7584;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(MEM64(MEM64(x19 + 0x48) + 0x68) + 0x88), MEM64(x19 + 0x48)); // tail call
            return;
            L_1FC7584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC7AE0 Offset: 0x1FC7AE0
        private void CreateAndInitFactions()
        {
            if ((*(0x3B0B26C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC7B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B26C) = 1;
            L_1FC7B64:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_1FC7D90;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_1FC7D90;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            x26 = 0x3b06000;
            x27 = 1;
            L_1FC7BD0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC7D54;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_1FC7D7C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(0x3b0b000);
            if ((t3 & 1) == 0) {
                x20 = 0x3b0b000;
                goto L_1FC7CE8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                x21 = *(0x3B0B088);
                goto L_1FC7C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0b000;
            x21 = *(0x3B0B088);
            L_1FC7C0C:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FC7CE8;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC7C30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC7C30:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FC7C44;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x26 + 0x7FB) = x27;
            L_1FC7C44:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC7C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC7C58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC7D84;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1FC7C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1FC7C78:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1FC7CE8;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC7C9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC7C9C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FC7CB0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x26 + 0x7FB) = x27;
            L_1FC7CB0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC7CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC7CC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC7D8C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FC7D88;
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48));
            L_1FC7CE8:
            Pixelfactor.IP.Engine.Factions.Faction.CreateOrInitFactionAIIfNeeded(x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FC7D04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FC7D04:
            Pixelfactor.IP.Engine.WorldBase.NameFactionIfNeeded(x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x1A0);
                goto L_1FC7D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x1A0);
            L_1FC7D20:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1FC7D44;
            if (MEM64(x20 + 0x1A0) == 0) {
                x0 = MEM64(x20 + 0x1A0);
                goto L_1FC7D80;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnWorldInit(MEM64(x20 + 0x1A0));
            L_1FC7D44:
            Pixelfactor.IP.Engine.Factions.Faction.CreateTradeNetworkIfRequired(x20);
            goto L_1FC7BD0;
            L_1FC7D54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FC7D60:
            return;
            L_1FC7D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC7DE8;
            L_1FC7DE8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FC7E1C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1FC7D60;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1FC7E1C:
            x20 = 0;
            goto L_1FC7E28;
            L_1FC7E28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FC7E40;
            _Unwind_Resume(x19);
            L_1FC7E40:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC798C Offset: 0x1FC798C
        private void CacheAllTraderBoughtCargoTypes()
        {
            if ((*(0x3B0B26D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC79E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            *(0x3B0B26D) = 1;
            L_1FC79E0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) goto L_1FC7A60;
            if (MEM64(this.engine + 0x608) == 0) {
                x0 = MEM64(this.engine + 0x608);
                goto L_1FC7A60;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x608));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            L_1FC7A1C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC7A40;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FC7A5C;
            }
            Pixelfactor.IP.Engine.CargoTrader.CacheCargoTypesIfNeeded(0);
            goto L_1FC7A1C;
            L_1FC7A40:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FC7A4C:
            return;
            L_1FC7A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC7A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC7A6C;
            L_1FC7A6C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FC7AA8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FC7A4C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FC7AA8:
            x20 = 0;
            goto L_1FC7AB4;
            L_1FC7AB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FC7AD4;
            _Unwind_Resume(x19);
            L_1FC7AD4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC4394 Offset: 0x1FC4394
        private void FixIncorrectScenarioInfo()
        {
            if ((*(0x3B0B26E) & 1) != 0) {
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FC4430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ScenarioInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScenarioInfo, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldBase.<>c.<FixIncorrectScenarioInfo>b__129_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldBase.<>c.<FixIncorrectScenarioInfo>b__129_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.<>c));
            *(0x3B0B26E) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FC4430:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.ScenarioInfo;
                goto L_1FC4444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.ScenarioInfo;
            L_1FC4444:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1FC4668;
            if (MEM64((this + 0x130)) == 0) {
                x0 = t1;
                goto L_1FC467C;
            }
            if (MEM32(MEM64((this + 0x130)) + 0x90) != 0xfa0) goto L_1FC4668;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FC467C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldBase.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldBase.<>c);
                x19 = (this + 0x130);
                x20 = MEM64(this.engine + 0x5A8);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.<>c));
                goto L_1FC4498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldBase.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldBase.<>c);
            x19 = (this + 0x130);
            x20 = MEM64(this.engine + 0x5A8);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.<>c));
            L_1FC4498:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FC4500;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1FC44BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<Sector, bool>));
            L_1FC44BC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FC467C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldBase.<>c.<FixIncorrectScenarioInfo>b__129_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1FC4500:
            t2 = System.Linq.Enumerable.Any<object>(x20, x21);
            if ((t2 & 1) == 0) goto L_1FC4668;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC4534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC4534:
            if (*(0x3B07B16) != 0) goto L_1FC4554;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FC4554:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC4568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC4568:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FC467C;
            }
            t3 = Pixelfactor.IP.Engine.GameController.get_LoadedScenarioInfos(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x24);
                goto L_1FC4598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            x8 = MEM64(x24);
            L_1FC4598:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1FC4604;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ScenarioInfo, bool>));
                goto L_1FC45C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ScenarioInfo, bool>));
            x8 = MEM64(x24);
            L_1FC45C0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FC467C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldBase.<>c.<FixIncorrectScenarioInfo>b__129_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1FC4604:
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_1FC4634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_1FC4634:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FC4668;
            MEM64(x19) = x20;
            IL2CPP_WRITE_BARRIER(x19, x20); // tail call
            return;
            L_1FC4668:
            return;
            L_1FC467C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC7588 Offset: 0x1FC7588
        private void RefreshElapsedGameWorldDays()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1FC75B4;
            }
            if (MEM64(this.engine + 0x718) == 0) {
                x0 = MEM64(this.engine + 0x718);
                goto L_1FC75B4;
            }
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldElapsedDays(MEM64(this.engine + 0x718));
            this.elapsedGameDays = t1;
            return;
            L_1FC75B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCA524 Offset: 0x1FCA524
        private void OnFailedToLoadSaveGame(MessageBoxScreen sender, MessageBoxResult result)
        {
            Pixelfactor.IP.UI.UI.QuitToMainMenu(); // tail call
            return;
        }

        // RVA: 0x1FCA52C Offset: 0x1FCA52C
        public void NotifyPlayerRequireRetry()
        {
            if ((*(0x3B0B26F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1FCA56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B26F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FCA56C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCA584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCA584:
            Pixelfactor.IP.Engine.WorldBase.ReactiveQuickMsgr();
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FCA598;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FCA598:
            if (*(0x3B07B16) != 0) goto L_1FCA5B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FCA5B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCA5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCA5CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCA5F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                goto L_1FCA5F4;
            }
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), this.lastLoadedData); // tail call
            L_1FCA5F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC7E4C Offset: 0x1FC7E4C
        public void DiscoverStationsAndFactionsInRange()
        {
            if ((*(0x3B0B270) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC7E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B270) = 1;
            L_1FC7E84:
            if (this.engine == 0) goto L_1FC80A8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x480);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC7EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x480);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC7EA8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FC8090;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FC7EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1FC7EE4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FC8090;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(this.engine);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_1FC7F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_1FC7F20:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FC8090;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FC80A8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t6 + 0x20);
                goto L_1FC7F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t6 + 0x20);
            L_1FC7F60:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1FC8090;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(this.engine);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FC80A8;
            }
            if (this.engine == 0) {
                x0 = t8;
                goto L_1FC80A8;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FC80A8;
            }
            if (this.engine == 0) {
                x0 = t9;
                goto L_1FC80A8;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FC80A8;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(t10) + 0x1B8))(t10, MEM64(MEM64(t10) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (t12 == 0) {
                x0 = t12;
                goto L_1FC80A8;
            }
            if (MEM64(t12 + 0x88) == 0) {
                x0 = t12;
                goto L_1FC80A8;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FC80A8;
            }
            if (MEM64(t13 + 0xE0) == 0) {
                x0 = MEM64(t13 + 0xE0);
                goto L_1FC80A8;
            }
            t14 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t13 + 0xE0));
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t15 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (MEM64(t8 + 0xA0) == 0) {
                x0 = t15;
                goto L_1FC80A8;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.PerformScan(MEM64(t8 + 0xA0), MEM64(t9 + 0x20), t15, 0, x4);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC80A8;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(this.engine);
            if (t16 == 0) {
                x0 = t16;
                goto L_1FC80A8;
            }
            if (MEM64(t16 + 0x30) == 0) {
                x0 = MEM64(t16 + 0x30);
                goto L_1FC80A8;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.ProcessAll(MEM64(t16 + 0x30)); // tail call
            return;
            L_1FC8090:
            return;
            L_1FC80A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC2640 Offset: 0x1FC2640
        public void DiscoverStationUnitsInScene()
        {
            if ((*(0x3B0B271) & 1) != 0) {
                x19 = this;
                goto L_1FC266C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B271) = 1;
            L_1FC266C:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC270C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FC269C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1FC269C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FC2700;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1FC270C;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FC270C;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC270C;
            }
            if (this.engine == 0) {
                x0 = t3;
                goto L_1FC270C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(this.engine);
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = t4;
                goto L_1FC270C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverStationsInSector(MEM64(t3 + 0xA0), t4); // tail call
            return;
            L_1FC2700:
            return;
            L_1FC270C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC2570 Offset: 0x1FC2570
        public void DiscoverStaticUnitsInCurrentScene()
        {
            if ((*(0x3B0B272) & 1) != 0) {
                x19 = this;
                goto L_1FC259C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B272) = 1;
            L_1FC259C:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC263C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FC25CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1FC25CC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FC2630;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1FC263C;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FC263C;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC263C;
            }
            if (this.engine == 0) {
                x0 = t3;
                goto L_1FC263C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(this.engine);
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = t4;
                goto L_1FC263C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnitsInSector(MEM64(t3 + 0xA0), t4); // tail call
            return;
            L_1FC2630:
            return;
            L_1FC263C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC2710 Offset: 0x1FC2710
        public void DiscoverNormalJumpGatesInScene()
        {
            if ((*(0x3B0B273) & 1) != 0) {
                x19 = this;
                goto L_1FC2774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B273) = 1;
            L_1FC2774:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC28A4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FC27AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1FC27AC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FC287C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC28A4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC28A4;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t3, 8);
            if (t4 == 0) goto L_1FC287C;
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1FC2818:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FC2870;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_1FC2890;
            }
            if (MEM64(x20 + 0xB8) == 0) {
                x0 = t6;
                goto L_1FC2894;
            }
            if (MEM8(MEM64(x20 + 0xB8) + 0x30) != 0) {
                x0 = t6;
                goto L_1FC2818;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC289C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(this.engine);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FC28A0;
            }
            if (MEM64(t7 + 0xA0) == 0) {
                x0 = MEM64(t7 + 0xA0);
                goto L_1FC2898;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t7 + 0xA0), x20, 0);
            x0 = t8;
            goto L_1FC2818;
            L_1FC2870:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1FC287C:
            return;
            L_1FC2890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC2894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC2898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC289C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC28A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC28A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC28C4;
            L_1FC28C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FC28F8;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1FC287C;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_1FC28F8:
            x20 = 0;
            goto L_1FC2904;
            L_1FC2904:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FC291C;
            _Unwind_Resume(x19);
            L_1FC291C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCA6A0 Offset: 0x1FCA6A0
        public virtual bool CanCompleteMission(Mission mission)
        {
            if ((*(0x3B0B274) & 1) != 0) {
                x0 = this;
                x1 = mission;
                x19 = this;
                goto L_1FCA6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B274) = 1;
            L_1FCA6CC:
            if (this.objectiveState != 1) goto L_1FCA740;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCA754;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FCA708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1FCA708:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCA740;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCA754;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FCA754;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(t3);
            x0 = t4;
            x8 = (t4 ^ 1);
            goto L_1FCA744;
            L_1FCA740:
            x8 = 0;
            L_1FCA744:
            return (x8 & 1);
            L_1FCA754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCA758 Offset: 0x1FCA758
        public void ForceWin()
        {
        }

        // RVA: 0x1FCA7A0 Offset: 0x1FCA7A0
        public void ForceFail()
        {
            Pixelfactor.IP.Engine.WorldBase.OnScenarioCompleting(this, 0); // tail call
            return;
        }

        // RVA: 0x1FCA7A8 Offset: 0x1FCA7A8
        public void DestroyPlayerEnemies()
        {
            if ((*(0x3B0B275) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FCA820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B275) = 1;
            L_1FCA820:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_1FCAA50;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x4B0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FCA84C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x4B0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FCA84C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FCAA04;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FCAA50;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FCAA50;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FCA890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            L_1FCA890:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FCAA04;
            if (this.engine == 0) {
                x0 = t3;
                goto L_1FCAA50;
            }
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_1FCAA50;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(methodof(System.Linq.Enumerable.ToArray<Unit>()));
            L_1FCA8F0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FCA9F8;
            }
            if (this.engine == 0) {
                x0 = t5;
                goto L_1FCAA40;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FCAA44;
            }
            t6 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            if (x20 == 0) {
                x0 = t6;
                x1 = t6;
                goto L_1FCAA48;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(x20, t6);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FCA8F0;
            }
            t8 = System.Linq.Enumerable.ToArray<object>(MEM64(x20 + 0x1F8));
            if (t8 == 0) {
                x0 = t8;
                goto L_1FCAA4C;
            }
            if (MEM32(t8 + 0x18) < 1) {
                x0 = t8;
                goto L_1FCA8F0;
            }
            x0 = t8;
            x20 = t8;
            x26 = 0;
            x8 = MEM32(t8 + 0x18);
            L_1FCA958:
            if (x26 >= x8) goto L_1FCAA20;
            if (MEM64((x20 + x26) + 0x20) == 0) {
                x0 = MEM64((x20 + x26) + 0x20);
                goto L_1FCAA24;
            }
            t9 = UnityEngine.Component.get_gameObject(MEM64((x20 + x26) + 0x20));
            if (t9 == 0) {
                x0 = t9;
                goto L_1FCAA28;
            }
            t10 = UnityEngine.GameObject.get_activeInHierarchy(t9);
            if ((t10 & 1) == 0) {
                x0 = t10;
                x27 = ((x20 + x26) + 0x20);
                goto L_1FCA9E4;
            }
            if (x26 >= MEM32(x20 + 0x18)) {
                x0 = t10;
                goto L_1FCAA2C;
            }
            if (MEM64(((x20 + x26) + 0x20)) == 0) {
                x0 = t10;
                goto L_1FCAA30;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(((x20 + x26) + 0x20)) + 0x90);
                x27 = ((x20 + x26) + 0x20);
                goto L_1FCA9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(((x20 + x26) + 0x20)) + 0x90);
            x27 = ((x20 + x26) + 0x20);
            L_1FCA9AC:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1FCA9E4;
            }
            if (x26 >= MEM32(x20 + 0x18)) {
                x0 = t11;
                goto L_1FCAA3C;
            }
            if (MEM64(x27) == 0) {
                x0 = t11;
                goto L_1FCAA38;
            }
            if (MEM64(MEM64(x27) + 0x90) == 0) {
                x0 = MEM64(MEM64(x27) + 0x90);
                goto L_1FCAA34;
            }
            t12 = Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(MEM64(MEM64(x27) + 0x90));
            x0 = t12;
            L_1FCA9E4:
            if ((x26 + 1) < MEM32(x20 + 0x18)) {
                x26 = (x26 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1FCA958;
            }
            goto L_1FCA8F0;
            L_1FCA9F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FCAA04:
            return;
            L_1FCAA20:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCAA24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA2C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCAA30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA3C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCAA40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCAA50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCAA98;
            L_1FCAA98:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FCAACC;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_1FCAA04;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_1FCAACC:
            x20 = 0;
            goto L_1FCAAD8;
            L_1FCAAD8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FCAAF0;
            _Unwind_Resume(x19);
            L_1FCAAF0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCAAFC Offset: 0x1FCAAFC
        public virtual void OnMissionObjectiveComplete(Mission mission, MissionObjective mo, bool success)
        {
            if ((*(0x3B0B276) & 1) != 0) {
                x1 = mission;
                x19 = mo;
                x2 = mo;
                x20 = success;
                x21 = mission;
                x22 = this;
                x3 = success;
                goto L_1FCAB5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Objective Complete" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Objective Failed  \"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Objective Failed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Objective Complete \"{0}\"" /* string literal */);
            *(0x3B0B276) = 1;
            L_1FCAB5C:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCAC64;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCAC64;
            }
            if (MEM8(t1 + 0x4E1) == 0) goto L_1FCABBC;
            if (mission == 0) {
                x0 = t1;
                goto L_1FCAC64;
            }
            if (MEM8(mission + 0x18) == 0) goto L_1FCABBC;
            if (mo == 0) {
                x0 = t1;
                goto L_1FCAC64;
            }
            if (MEM8(mo + 0x5C) == 0) goto L_1FCABBC;
            if ((success & 1) == 0) goto L_1FCABCC;
            t2 = System.String.IsNullOrEmpty(MEM64(mo + 0x30));
            if ((t2 & 1) != 0) {
                x0 = t2;
                x20 = "Objective Complete" /* string literal */;
                goto L_1FCAC04;
            }
            x8 = &slot("Objective Complete \"{0}\"" /* string literal */);
            goto L_1FCABF0;
            L_1FCABBC:
            return;
            L_1FCABCC:
            t3 = System.String.IsNullOrEmpty(MEM64(mo + 0x30));
            if ((t3 & 1) != 0) {
                x0 = t3;
                x20 = "Objective Failed" /* string literal */;
                goto L_1FCAC04;
            }
            x8 = &slot("Objective Failed  \"{0}\"" /* string literal */);
            L_1FCABF0:
            t4 = System.String.Format(MEM64(x8), MEM64(mo + 0x30));
            x0 = t4;
            x20 = t4;
            L_1FCAC04:
            if (*(0x3B067FC) != 0) goto L_1FCAC24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1FCAC24:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FCAC64;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FCAC64;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x20, 0, 0); // tail call
            return;
            L_1FCAC64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCAC68 Offset: 0x1FCAC68
        public virtual void OnMissionComplete(Mission mission, bool success)
        {
            if ((*(0x3B0B277) & 1) != 0) {
                x0 = this;
                x1 = mission;
                x19 = mission;
                x2 = success;
                x20 = this;
                x21 = success;
                goto L_1FCACC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Mission Complete \"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mission Complete" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mission Failed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mission Failed \"{0}\"" /* string literal */);
            *(0x3B0B277) = 1;
            L_1FCACC4:
            if (mission == 0) goto L_1FCAED0;
            if ((success & 1) == 0) goto L_1FCADDC;
            if (MEM8(mission + 0x18) == 0) goto L_1FCADBC;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCAED0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCAED0;
            }
            if (MEM8(t1 + 0x4E0) == 0) goto L_1FCADBC;
            t2 = INDIRECT_CALL(MEM64(MEM64(mission) + 0x208))(mission, MEM64(MEM64(mission) + 0x210), x2, x3, x4, x5, x6, x7);
            t3 = System.String.IsNullOrEmpty(t2);
            if ((t3 & 1) != 0) {
                x0 = t3;
                x21 = "Mission Complete" /* string literal */;
                goto L_1FCAD3C;
            }
            t4 = System.String.Format("Mission Complete \"{0}\"" /* string literal */, t2);
            x0 = t4;
            x21 = t4;
            L_1FCAD3C:
            if (*(0x3B067FC) != 0) goto L_1FCAD5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1FCAD5C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FCAED0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FCAED0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x21, 0, 0);
            if (MEM32(mission + 0x58) < 1) goto L_1FCADBC;
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(mission + 0x58);
                goto L_1FCAED0;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(this.engine, MEM32(mission + 0x58), 8, MEM64(mission + 0x40), 0, 0);
            L_1FCADBC:
            if (MEM8(mission + 0x19) == 0) goto L_1FCAEC0;
            Pixelfactor.IP.Engine.WorldBase.OnScenarioCompleting(this, 1); // tail call
            return;
            L_1FCADDC:
            if (MEM8(mission + 0x19) == 0) goto L_1FCADF0;
            Pixelfactor.IP.Engine.WorldBase.OnScenarioCompleting(this, 0);
            L_1FCADF0:
            if (MEM8(mission + 0x18) == 0) goto L_1FCAEC0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCAED0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FCAED0;
            }
            if (MEM8(t5 + 0x4E0) == 0) goto L_1FCAEC0;
            t6 = INDIRECT_CALL(MEM64(MEM64(mission) + 0x208))(mission, MEM64(MEM64(mission) + 0x210), x2, x3, x4, x5, x6, x7);
            t7 = System.String.IsNullOrEmpty(t6);
            if ((t7 & 1) != 0) {
                x0 = t7;
                x19 = "Mission Failed" /* string literal */;
                goto L_1FCAE60;
            }
            t8 = System.String.Format("Mission Failed \"{0}\"" /* string literal */, t6);
            x0 = t8;
            x19 = t8;
            L_1FCAE60:
            if (*(0x3B067FC) != 0) goto L_1FCAE80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1FCAE80:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FCAED0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FCAED0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x19, 0, 0); // tail call
            return;
            L_1FCAEC0:
            return;
            L_1FCAED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCAED4 Offset: 0x1FCAED4
        public void NotifyLocalPlayerKilled()
        {
            goto MEM64(this.LoadData + 0x258); // indirect jump / switch
        }

        // RVA: 0x1FC1FCC Offset: 0x1FC1FCC
        public GamePlayer SpawnNewPlayer()
        {
            if ((*(0x3B0B278) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC200C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("World is spawning player..." /* string literal */);
            *(0x3B0B278) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1FC200C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("World is spawning player..." /* string literal */);
                goto L_1FC2024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("World is spawning player..." /* string literal */);
            L_1FC2024:
            UnityEngine.Debug.Log(MEM64(x20));
            goto MEM64(this.LoadData + 0x2A8); // indirect jump / switch
        }

        // RVA: 0x1FC5A8C Offset: 0x1FC5A8C
        public WorldPlayerPermissions get_Permissions()
        {
            if ((*(0x3B0B279) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FC5AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B279) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FC5AC4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.permissions;
                x21 = (this + 0xA8);
                goto L_1FC5ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.permissions;
            x21 = (this + 0xA8);
            L_1FC5ADC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_1FC5B08;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC5B1C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FC5B1C;
            }
            x21 = (t2 + 0x2e8);
            L_1FC5B08:
            return MEM64(x21);
            L_1FC5B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCAEE4 Offset: 0x1FCAEE4
        public void InitMissions(Transform transform)
        {
            if ((*(0x3B0B27A) & 1) != 0) {
                x0 = this;
                x1 = transform;
                x19 = transform;
                goto L_1FCAF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Mission>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B27A) = 1;
            L_1FCAF34:
            if (transform == 0) goto L_1FCB084;
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(transform, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCB084;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1FCB06C;
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0;
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0x3b06000;
            x27 = 1;
            x8 = MEM32(t1 + 0x18);
            L_1FCAF80:
            if (x24 >= x8) goto L_1FCB088;
            if (MEM64((x19 + x24) + 0x20) == 0) goto L_1FCB084;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64((x19 + x24) + 0x20);
                x22 = (MEM64((x19 + x24) + 0x20) + 0x48);
                x23 = MEM64(MEM64((x19 + x24) + 0x20) + 0x48);
                goto L_1FCAFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64((x19 + x24) + 0x20);
            x22 = (MEM64((x19 + x24) + 0x20) + 0x48);
            x23 = MEM64(MEM64((x19 + x24) + 0x20) + 0x48);
            L_1FCAFAC:
            t2 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t2 & 1) == 0) goto L_1FCB01C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FCAFD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FCAFD0:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FCAFE4;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x27;
            L_1FCAFE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCAFF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCAFF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FCB084;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            MEM64(x22) = t3;
            IL2CPP_WRITE_BARRIER(x22, t3);
            L_1FCB01C:
            Pixelfactor.IP.Engine.Mission.Init(x21);
            Pixelfactor.IP.Engine.Mission.InitObjectives(x21);
            t4 = UnityEngine.Component.get_gameObject(x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FCB084;
            }
            t5 = UnityEngine.GameObject.get_activeSelf(t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FCB05C;
            }
            Pixelfactor.IP.Engine.Mission.RecordStartTime(x21);
            L_1FCB05C:
            if ((x24 + 1) < MEM32(x19 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1FCAF80;
            }
            L_1FCB06C:
            return;
            L_1FCB084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCB088:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FCB08C Offset: 0x1FCB08C
        public void InitNewGameObjects()
        {
            if ((*(0x3B0B27B) & 1) != 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                x26 = this;
                goto L_1FCB28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<AIPatrolPath>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<FleetSpawner>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<MissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            IL2CPP_RUNTIME_CLASS_INIT("World: InitObjects complete" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World found {0} trigger groups" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot init objects. NewGameRoot not found" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World: InitObjects" /* string literal */);
            *(0x3B0B27B) = 1;
            x21 = &slot(typeof(UnityEngine.Debug));
            L_1FCB28C:
            local_98 = 0;
            local_a0 = 0;
            local_90 = 0;
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = &slot("World: InitObjects" /* string literal */);
                goto L_1FCB2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = &slot("World: InitObjects" /* string literal */);
            L_1FCB2CC:
            UnityEngine.Debug.Log(MEM64(x19), this);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x20 = this.NewGameRoot;
                goto L_1FCB2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x20 = this.NewGameRoot;
            L_1FCB2F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FCB624;
            if (this.NewGameRoot == 0) {
                x0 = this.NewGameRoot;
                goto L_1FCC404;
            }
            t2 = UnityEngine.GameObject.GetComponentsInChildren<object>(this.NewGameRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FCC404;
            }
            if (MEM32(t2 + 0x18) < 1) {
                x21 = t2;
                goto L_1FCB360;
            }
            x0 = t2;
            x19 = 0;
            x21 = t2;
            x8 = MEM32(t2 + 0x18);
            L_1FCB334:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x21 + x19) + 0x20) == 0) {
                x0 = MEM64((x21 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.Sector.Init(MEM64((x21 + x19) + 0x20));
            if ((x19 + 1) < MEM32(x21 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_1FCB334;
            }
            L_1FCB360:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCB378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCB378:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1FCB398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1FCB398:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FCB3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FCB3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCC404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FCC404;
            Pixelfactor.IP.Engine.SectorPositioner.PositionSectors(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8));
            if (this.NewGameRoot == 0) {
                x0 = this.NewGameRoot;
                goto L_1FCC404;
            }
            t3 = UnityEngine.GameObject.GetComponentsInChildren<object>(this.NewGameRoot);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FCC404;
            }
            if (MEM32(t3 + 0x18) < 1) {
                x20 = t3;
                goto L_1FCB448;
            }
            x0 = t3;
            x19 = 0;
            x20 = t3;
            x8 = MEM32(t3 + 0x18);
            L_1FCB400:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x20 + x19) + 0x20) == 0) {
                x0 = MEM64((x20 + x19) + 0x20);
                x22 = ((x20 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.Factions.Faction.Init(MEM64((x20 + x19) + 0x20));
            if (x19 >= MEM32(x20 + 0x18)) {
                x22 = ((x20 + x19) + 0x20);
                goto L_1FCC408;
            }
            if (MEM64(((x20 + x19) + 0x20)) == 0) {
                x0 = MEM64(((x20 + x19) + 0x20));
                x22 = ((x20 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateOrInitFactionAIIfNeeded(MEM64(((x20 + x19) + 0x20)));
            if ((x19 + 1) < MEM32(x20 + 0x18)) {
                x19 = (x19 + 1);
                x22 = ((x20 + x19) + 0x20);
                x8 = MEM32(x20 + 0x18);
                goto L_1FCB400;
            }
            x22 = ((x20 + x19) + 0x20);
            L_1FCB448:
            t4 = UnityEngine.Component.get_transform(this);
            Pixelfactor.IP.Engine.WorldBase.InitMissions(t4, t4);
            if (this.NewGameRoot == 0) {
                x0 = this.NewGameRoot;
                goto L_1FCC404;
            }
            t5 = UnityEngine.GameObject.get_transform(this.NewGameRoot);
            Pixelfactor.IP.Engine.WorldBase.InitMissions(t5, t5);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldBase) + 0xE0) != 0) {
                x19 = this.FindInactiveUnits;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FCB498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldBase));
            x19 = this.FindInactiveUnits;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FCB498:
            Pixelfactor.IP.Engine.WorldBase.InitNewGameUnits((x19 != 0 ? 1 : 0));
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FCB4B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FCB4B4:
            if (*(0x3B067FB) != 0) goto L_1FCB4D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FCB4D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCB4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCB4E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCC404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FCC404;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t6;
            x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1FCB540:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FCB69C;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1FCC414;
            }
            t8 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_28, 8);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FCB540;
            }
            t9 = System.Collections.Generic.HashSet<object>.GetEnumerator(t8);
            local_70 = local_18;
            local_80 = local_28;
            x0 = t9;
            L_1FCB584:
            t10 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FCB5B0;
            }
            if (local_28 == 0) {
                x0 = t10;
                goto L_1FCB5E0;
            }
            if (MEM64(local_28 + 0xB8) == 0) {
                x0 = MEM64(local_28 + 0xB8);
                goto L_1FCB5E8;
            }
            Pixelfactor.IP.Engine.Wormhole.InitGateTargets(MEM64(local_28 + 0xB8));
            goto L_1FCB584;
            L_1FCB5B0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x70));
            if (0 != 0) {
                x24 = 0;
                goto L_1FCC41C;
            }
            if (7 == 7) {
                x24 = 0;
                goto L_1FCB540;
            }
            if (7 == 0) {
                x24 = 0;
                goto L_1FCB540;
            }
            goto L_1FCC10C;
            L_1FCB5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC404;
            L_1FCB5E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC404;
            L_1FCB624:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1FCB63C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1FCB63C:
            t11 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t11 & 1) == 0) goto L_1FCB670;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = &slot("Cannot init objects. NewGameRoot not found" /* string literal */);
                goto L_1FCB660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = &slot("Cannot init objects. NewGameRoot not found" /* string literal */);
            L_1FCB660:
            UnityEngine.Debug.LogError(MEM64(x19), this);
            L_1FCB670:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = &slot("World: InitObjects complete" /* string literal */);
                goto L_1FCB688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = &slot("World: InitObjects complete" /* string literal */);
            L_1FCB688:
            UnityEngine.Debug.Log(MEM64(x19), this);
            goto L_1FCC120;
            L_1FCB69C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_1FCB6B0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) goto L_1FCB6C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FCB6C8:
            if (*(0x3B067FB) != 0) goto L_1FCB6EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FCB6EC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_1FCB708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1FCB708:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCC404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FCC404;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t12;
            L_1FCB740:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1FCB860;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1FCC418;
            }
            t14 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_28, 8);
            if (t14 == 0) {
                x0 = t14;
                goto L_1FCB740;
            }
            t15 = System.Collections.Generic.HashSet<object>.GetEnumerator(t14);
            local_70 = local_18;
            local_80 = local_28;
            x0 = t15;
            L_1FCB784:
            t16 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_1FCB7DC;
            }
            if (&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) == 0) {
                x0 = t16;
                goto L_1FCB80C;
            }
            if (MEM64(&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) + 0xB8) == 0) {
                x0 = t16;
                goto L_1FCB814;
            }
            if (MEM8(MEM64(&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) + 0xB8) + 0x30) == 0) {
                x0 = t16;
                goto L_1FCB784;
            }
            if (MEM64(MEM64(&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) + 0xB8) + 0x58) > 0) {
                x8 = MEM64(&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) + 0xB8);
                goto L_1FCB7CC;
            }
            Pixelfactor.IP.Engine.Wormhole.RandomizeTargetAndSetNextChangeTime(MEM64(&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) + 0xB8));
            if (MEM64(&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) + 0xB8) == 0) goto L_1FCB81C;
            x8 = MEM64(&slot(typeof(Pixelfactor.IP.Engine.EngineASX)) + 0xB8);
            L_1FCB7CC:
            Pixelfactor.IP.Engine.Wormhole.InitGateTargets(x8);
            goto L_1FCB784;
            L_1FCB7DC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x70));
            if (0 != 0) {
                x24 = 0;
                goto L_1FCC424;
            }
            if (12 == 12) {
                x24 = 0;
                goto L_1FCB740;
            }
            if (12 == 0) {
                x24 = 0;
                goto L_1FCB740;
            }
            goto L_1FCC10C;
            L_1FCB80C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC404;
            L_1FCB814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC404;
            L_1FCB81C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC414;
            L_1FCB860:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_1FCB874:
            if (MEM32(x21 + 0x18) < 1) goto L_1FCBEB0;
            local_b8 = this;
            f8 = *(0x2B4290C);
            x19 = 0;
            x24 = 0x3b06000;
            x8 = MEM32(x21 + 0x18);
            L_1FCB894:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x21 + x19) + 0x20) == 0) {
                x23 = MEM64((x21 + x19) + 0x20);
                goto L_1FCC404;
            }
            if (MEM8(x24 + 0x670) != 0) {
                f10 = MEM64(MEM64((x21 + x19) + 0x20) + 0x74);
                f9 = MEM64(MEM64((x21 + x19) + 0x20) + 0x7C);
                x23 = MEM64((x21 + x19) + 0x20);
                goto L_1FCB8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            MEM8(x24 + 0x670) = 1;
            f10 = MEM64(MEM64((x21 + x19) + 0x20) + 0x74);
            f9 = MEM64(MEM64((x21 + x19) + 0x20) + 0x7C);
            x23 = MEM64((x21 + x19) + 0x20);
            L_1FCB8CC:
            local_14 = x19;
            if (((f9 * MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8)) + ((f9 * MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8)) + (f10 * MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8))))) <= f8) goto L_1FCB918;
            Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.SetSectorLightDirectionFromSeed(x23);
            MEM64(x23 + 0x74) = f0;
            MEM64(x23 + 0x7C) = f1;
            MEM64(x23 + 0x7C) = f2;
            MEM64(x23 + 0x84) = f3;
            L_1FCB918:
            t17 = UnityEngine.Component.GetComponentsInChildren<object>(x23, 1);
            if (t17 == 0) {
                x0 = t17;
                goto L_1FCC404;
            }
            if (MEM32(t17 + 0x18) < 1) {
                x24 = t17;
                goto L_1FCB974;
            }
            x0 = t17;
            x19 = 0;
            x24 = t17;
            x8 = MEM32(t17 + 0x18);
            L_1FCB948:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x24 + x19) + 0x20) == 0) {
                x0 = MEM64((x24 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.AIPatrolPath.Init(MEM64((x24 + x19) + 0x20));
            if ((x19 + 1) < MEM32(x24 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x24 + 0x18);
                goto L_1FCB948;
            }
            L_1FCB974:
            t18 = UnityEngine.Component.GetComponentsInChildren<object>(x23, 1);
            if (t18 == 0) {
                x0 = t18;
                goto L_1FCC404;
            }
            if (MEM32(t18 + 0x18) < 1) {
                x24 = t18;
                goto L_1FCBA04;
            }
            x0 = t18;
            x19 = 0;
            x24 = t18;
            x8 = MEM32(t18 + 0x18);
            L_1FCB9A4:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x24 + x19) + 0x20) == 0) {
                x25 = MEM64((x24 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64((x24 + x19) + 0x20), x23);
            Pixelfactor.IP.Engine.Fleet.Init(MEM64((x24 + x19) + 0x20));
            t19 = INDIRECT_CALL(MEM64(MEM64(MEM64((x24 + x19) + 0x20)) + 0x1D8))(MEM64((x24 + x19) + 0x20), MEM64(MEM64(MEM64((x24 + x19) + 0x20)) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if ((t19 & 1) == 0) {
                x0 = t19;
                x25 = MEM64((x24 + x19) + 0x20);
                goto L_1FCB9F4;
            }
            Pixelfactor.IP.Engine.SectorObject.ZeroPositionY(MEM64((x24 + x19) + 0x20));
            x25 = MEM64((x24 + x19) + 0x20);
            L_1FCB9F4:
            if ((x19 + 1) < MEM32(x24 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x24 + 0x18);
                goto L_1FCB9A4;
            }
            L_1FCBA04:
            t20 = UnityEngine.Component.GetComponentsInChildren<object>(x23, 1);
            if (t20 == 0) {
                x0 = t20;
                goto L_1FCC404;
            }
            if (MEM32(t20 + 0x18) < 1) {
                x24 = t20;
                goto L_1FCBA90;
            }
            x0 = t20;
            x19 = 0;
            x24 = t20;
            x8 = MEM32(t20 + 0x18);
            L_1FCBA34:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x24 + x19) + 0x20) == 0) {
                x25 = MEM64((x24 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.Person.Init(MEM64((x24 + x19) + 0x20));
            Pixelfactor.IP.Engine.Person.RefreshName(MEM64((x24 + x19) + 0x20));
            Pixelfactor.IP.Engine.Person.FindRankingSystemRank(MEM64((x24 + x19) + 0x20));
            Pixelfactor.IP.Engine.Person.FindCurrentUnit(MEM64((x24 + x19) + 0x20));
            Pixelfactor.IP.Engine.WorldBase.OnInitNewGamePerson(x0, MEM64((x24 + x19) + 0x20));
            if ((x19 + 1) < MEM32(x24 + 0x18)) {
                x19 = (x19 + 1);
                x25 = MEM64((x24 + x19) + 0x20);
                x8 = MEM32(x24 + 0x18);
                goto L_1FCBA34;
            }
            x25 = MEM64((x24 + x19) + 0x20);
            L_1FCBA90:
            t21 = UnityEngine.Component.GetComponentsInChildren<object>(x23, this.FindInactiveUnits);
            if (t21 == 0) {
                x0 = t21;
                goto L_1FCC404;
            }
            if (MEM32(t21 + 0x18) < 1) {
                x24 = t21;
                goto L_1FCBB50;
            }
            x0 = t21;
            x19 = 0;
            x24 = t21;
            x8 = MEM32(t21 + 0x18);
            L_1FCBAC0:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x24 + x19) + 0x20) == 0) {
                x26 = MEM64((x24 + x19) + 0x20);
                goto L_1FCC404;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x25 = MEM64(MEM64((x24 + x19) + 0x20) + 0x88);
                x26 = MEM64((x24 + x19) + 0x20);
                goto L_1FCBAE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x25 = MEM64(MEM64((x24 + x19) + 0x20) + 0x88);
            x26 = MEM64((x24 + x19) + 0x20);
            L_1FCBAE8:
            t22 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t22 & 1) == 0) {
                x0 = t22;
                goto L_1FCBB40;
            }
            if (MEM64(x26 + 0x88) == 0) {
                x0 = t22;
                goto L_1FCC404;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x25 = MEM64(MEM64(x26 + 0x88) + 0x140);
                goto L_1FCBB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x25 = MEM64(MEM64(x26 + 0x88) + 0x140);
            L_1FCBB18:
            t23 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t23 & 1) == 0) {
                x0 = t23;
                goto L_1FCBB40;
            }
            if (MEM64(x26 + 0x88) == 0) {
                x0 = MEM64(x26 + 0x88);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnPilotChanged(MEM64(x26 + 0x88), 0);
            L_1FCBB40:
            if ((x19 + 1) < MEM32(x24 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x24 + 0x18);
                goto L_1FCBAC0;
            }
            L_1FCBB50:
            t24 = UnityEngine.Component.GetComponentsInChildren<object>(x23, 1);
            if (t24 == 0) {
                x0 = t24;
                goto L_1FCC404;
            }
            if (MEM32(t24 + 0x18) < 1) {
                x24 = t24;
                goto L_1FCBBB0;
            }
            x0 = t24;
            x19 = 0;
            x24 = t24;
            x8 = MEM32(t24 + 0x18);
            L_1FCBB84:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x24 + x19) + 0x20) == 0) {
                x0 = MEM64((x24 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.FleetSpawner.Init(MEM64((x24 + x19) + 0x20));
            if ((x19 + 1) < MEM32(x24 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x24 + 0x18);
                goto L_1FCBB84;
            }
            L_1FCBBB0:
            t25 = UnityEngine.Component.GetComponentsInChildren<object>(x23, 1);
            if (t25 == 0) {
                x0 = t25;
                goto L_1FCC404;
            }
            if (MEM32(t25 + 0x18) < 1) {
                x24 = t25;
                goto L_1FCBC0C;
            }
            x0 = t25;
            x19 = 0;
            x24 = t25;
            x8 = MEM32(t25 + 0x18);
            L_1FCBBE0:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x24 + x19) + 0x20) == 0) {
                x0 = MEM64((x24 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(MEM64((x24 + x19) + 0x20));
            if ((x19 + 1) < MEM32(x24 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x24 + 0x18);
                goto L_1FCBBE0;
            }
            L_1FCBC0C:
            t26 = UnityEngine.Component.GetComponentsInChildren<object>(x23, 1);
            if (t26 == 0) {
                x0 = t26;
                goto L_1FCC404;
            }
            if (MEM32(t26 + 0x18) < 1) {
                x23 = t26;
                goto L_1FCBC68;
            }
            x0 = t26;
            x19 = 0;
            x23 = t26;
            x8 = MEM32(t26 + 0x18);
            L_1FCBC3C:
            if (x19 >= x8) goto L_1FCC408;
            if (MEM64((x23 + x19) + 0x20) == 0) {
                x0 = MEM64((x23 + x19) + 0x20);
                goto L_1FCC404;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.Init(MEM64((x23 + x19) + 0x20));
            if ((x19 + 1) < MEM32(x23 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_1FCBC3C;
            }
            L_1FCBC68:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) goto L_1FCBC80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FCBC80:
            if (*(0x3B067FB) != 0) goto L_1FCBCA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FCBCA4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_1FCBCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1FCBCC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCC404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FCC404;
            }
            t27 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t27;
            L_1FCBCF8:
            t28 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t28 & 1) == 0) {
                x0 = t28;
                goto L_1FCBDD0;
            }
            if (local_28 == 0) {
                x0 = t28;
                goto L_1FCBE30;
            }
            if (MEM64(local_28 + 0x1A8) == 0) {
                x0 = MEM64(local_28 + 0x1A8);
                goto L_1FCBE38;
            }
            t29 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_28 + 0x1A8));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t29;
            L_1FCBD44:
            t30 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t30 & 1) == 0) {
                x0 = t30;
                goto L_1FCBD68;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1FCBD98;
            }
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(local_28);
            goto L_1FCBD44;
            L_1FCBD68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 != 0) {
                x25 = 0;
                goto L_1FCBE24;
            }
            if (0x25 == 0x25) {
                x25 = 0;
                goto L_1FCBCF8;
            }
            if (0x25 == 0) {
                x25 = 0;
                goto L_1FCBCF8;
            }
            goto L_1FCBEA0;
            L_1FCBD98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC404;
            L_1FCBDD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (0x26 < MEM32(x21 + 0x18)) {
                x19 = 0x26;
                x24 = 0x3b06000;
                x8 = MEM32(x21 + 0x18);
                goto L_1FCB894;
            }
            x24 = 0x3b06000;
            goto L_1FCBEB0;
            L_1FCBE24:
            il2cpp_helper_0xAF5570(x25);
            goto L_1FCC424;
            L_1FCBE30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC424;
            L_1FCBE38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC424;
            L_1FCBEA0:
            x0 = (sp + 0x50);
            x8 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            goto L_1FCC118;
            L_1FCBEB0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) goto L_1FCBEC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FCBEC8:
            if (*(0x3B067FB) != 0) goto L_1FCBEEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FCBEEC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_1FCBF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1FCBF08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCC404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FCC404;
            }
            t31 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t31;
            L_1FCBF40:
            t32 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t32 & 1) == 0) {
                x0 = t32;
                goto L_1FCC148;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1FCC42C;
            }
            t33 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_28, 1);
            if (t33 == 0) {
                x0 = t33;
                goto L_1FCBF40;
            }
            t34 = System.Collections.Generic.HashSet<object>.GetEnumerator(t33);
            local_70 = local_18;
            local_80 = local_28;
            x0 = t34;
            L_1FCBF84:
            t35 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t35 & 1) == 0) {
                x0 = t35;
                goto L_1FCC050;
            }
            if (x21 == 0) {
                x0 = t35;
                goto L_1FCC080;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = t35;
                goto L_1FCC088;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21 + 0x88) + 0x140);
                goto L_1FCBFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(MEM64(x21 + 0x88) + 0x140);
            L_1FCBFB8:
            t36 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t36 & 1) == 0) {
                x0 = t36;
                goto L_1FCBF84;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = t36;
                goto L_1FCC090;
            }
            if (MEM64(MEM64(x21 + 0x88) + 0x140) == 0) {
                x0 = t36;
                goto L_1FCC098;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x21 + 0x88) + 0x140) + 0x88);
                goto L_1FCBFF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(MEM64(MEM64(x21 + 0x88) + 0x140) + 0x88);
            L_1FCBFF0:
            t37 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t37 & 1) == 0) {
                x0 = t37;
                goto L_1FCBF84;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                goto L_1FCC018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(x21 + 0xA8);
            L_1FCC018:
            t38 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t38 & 1) == 0) {
                x0 = t38;
                goto L_1FCBF84;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = t38;
                goto L_1FCC0A0;
            }
            if (MEM64(MEM64(x21 + 0x88) + 0x140) == 0) {
                x0 = t38;
                goto L_1FCC0A8;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x21, MEM64(MEM64(MEM64(x21 + 0x88) + 0x140) + 0x88));
            goto L_1FCBF84;
            L_1FCC050:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x70));
            if (0 != 0) {
                x22 = 0;
                goto L_1FCC438;
            }
            if (0x2a == 0x2a) {
                x22 = 0;
                goto L_1FCBF40;
            }
            if (0x2a == 0) {
                x22 = 0;
                goto L_1FCBF40;
            }
            goto L_1FCC10C;
            L_1FCC080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC414;
            L_1FCC088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC414;
            L_1FCC090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC414;
            L_1FCC098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC414;
            L_1FCC0A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC424;
            L_1FCC0A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC424;
            L_1FCC10C:
            x0 = (sp + 0x90);
            x8 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_1FCC118:
            System.Collections.Generic.List.Enumerator<object>.Dispose(x0);
            L_1FCC120:
            return;
            L_1FCC148:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_1FCC15C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<MissionSpec>()));
                goto L_1FCC180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<MissionSpec>()));
            L_1FCC180:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FCC19C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FCC19C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCC1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCC1B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCC404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FCC404;
            }
            t39 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t39;
            L_1FCC1E8:
            t40 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t40 & 1) == 0) {
                x0 = t40;
                goto L_1FCC25C;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1FCC430;
            }
            t41 = UnityEngine.Component.GetComponentsInChildren<object>(local_28, 1);
            if (t41 == 0) {
                x0 = t41;
                x21 = t41;
                goto L_1FCC434;
            }
            if (MEM32(t41 + 0x18) < 1) {
                x0 = t41;
                x21 = t41;
                goto L_1FCC1E8;
            }
            x0 = t41;
            x19 = 0;
            x21 = t41;
            x8 = MEM32(t41 + 0x18);
            L_1FCC22C:
            if (x19 >= x8) goto L_1FCC410;
            if (MEM64((x21 + x19) + 0x20) == 0) {
                x0 = MEM64((x21 + x19) + 0x20);
                goto L_1FCC40C;
            }
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.Init(MEM64((x21 + x19) + 0x20));
            if ((x19 + 1) < MEM32(x21 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_1FCC22C;
            }
            goto L_1FCC1E8;
            L_1FCC25C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_1FCC270:
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorControl(x26);
            if (MEM64(x26 + 0x90) == 0) {
                x0 = MEM64(x26 + 0x90);
                goto L_1FCC404;
            }
            t42 = UnityEngine.GameObject.get_transform(MEM64(x26 + 0x90));
            Pixelfactor.IP.Engine.WorldBase.FindMessages(x26, t42);
            if (MEM64(x26 + 0x90) == 0) {
                x0 = MEM64(x26 + 0x90);
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCC404;
            }
            t43 = UnityEngine.GameObject.get_transform(MEM64(x26 + 0x90));
            Pixelfactor.IP.Engine.WorldBase.FindDialogs(t43, t43);
            t44 = UnityEngine.Component.get_transform(x26);
            Pixelfactor.IP.Engine.WorldBase.FindTriggerGroups(t44, t44);
            if (MEM64(x26 + 0x90) == 0) {
                x0 = MEM64(x26 + 0x90);
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCC404;
            }
            t45 = UnityEngine.GameObject.get_transform(MEM64(x26 + 0x90));
            Pixelfactor.IP.Engine.WorldBase.FindTriggerGroups(t45, t45);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCC2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot(typeof(UnityEngine.Debug));
            L_1FCC2F0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FCC30C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FCC30C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCC320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCC320:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FCC404;
            }
            t46 = Pixelfactor.IP.Engine.EngineASX.get_TriggerGroupCount(MEM64(MEM64(x0 + 0xB8) + 0x10));
            local_18 = t46;
            il2cpp_helper_0xB0EA88(typeof(int));
            t47 = System.String.Format("World found {0} trigger groups" /* string literal */, x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t47;
                goto L_1FCC384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t47;
            L_1FCC384:
            UnityEngine.Debug.Log(x20, x26);
            goto L_1FCB670;
            L_1FCC3C0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x70));
            if (x24 == 0) goto L_1FCC560;
            il2cpp_helper_0xAF5570(x24);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x70));
            if (0 == 0) {
                x22 = 0;
                goto L_1FCC4E4;
            }
            il2cpp_helper_0xAF5570(0);
            x22 = 0;
            L_1FCC404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC408:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCC40C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC410:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCC414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC41C:
            il2cpp_helper_0xAF5570(x24);
            L_1FCC424:
            il2cpp_helper_0xAF5570(x24);
            L_1FCC42C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC438:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0xAF5570(x25);
            x24 = 0;
            goto L_1FCC484;
            L_1FCC484:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x24 != 0) goto L_1FCC4A4;
            L_1FCC49C:
            _Unwind_Resume(x23);
            L_1FCC4A4:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
            x23 = x0;
            x25 = x1;
            goto L_1FCC3C0;
            L_1FCC4E4:
            if (x21 != 1) goto L_1FCC518;
            t48 = __cxa_begin_catch(x23);
            t49 = __cxa_end_catch(t48);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t48) == 0) {
                x21 = MEM64(t48);
                goto L_1FCC15C;
            }
            x21 = MEM64(t48);
            goto L_1FCC670;
            L_1FCC518:
            x21 = 0;
            goto L_1FCC524;
            L_1FCC524:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x21 == 0) goto L_1FCC49C;
            il2cpp_helper_0xAF5570(x21);
            goto L_1FCC558;
            L_1FCC558:
            x23 = x0;
            x25 = x1;
            L_1FCC560:
            if (x25 != 1) goto L_1FCC594;
            t50 = __cxa_begin_catch(x23);
            t51 = __cxa_end_catch(t50);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t50) == 0) {
                x24 = MEM64(t50);
                goto L_1FCB874;
            }
            x24 = MEM64(t50);
            goto L_1FCC5FC;
            L_1FCC594:
            x24 = 0;
            goto L_1FCC5A0;
            L_1FCC5A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x24 == 0) goto L_1FCC49C;
            il2cpp_helper_0xAF5570(x24);
            L_1FCC5C4:
            if (x1 != 1) {
                x23 = x0;
                x25 = x1;
                goto L_1FCC604;
            }
            t52 = __cxa_begin_catch(x0);
            t53 = __cxa_end_catch(t52);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t52) == 0) {
                x23 = x0;
                x24 = MEM64(t52);
                x25 = x1;
                goto L_1FCB6B0;
            }
            x23 = x0;
            x24 = MEM64(t52);
            x25 = x1;
            L_1FCC5FC:
            il2cpp_helper_0xAF5570(x24);
            L_1FCC604:
            x24 = 0;
            goto L_1FCC610;
            L_1FCC610:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x24 == 0) goto L_1FCC49C;
            il2cpp_helper_0xAF5570(x24);
            if (x1 != 1) {
                x23 = x0;
                goto L_1FCC678;
            }
            t54 = __cxa_begin_catch(x0);
            t55 = __cxa_end_catch(t54);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t54) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = MEM64(t54);
                x22 = 0x3b06000;
                x23 = x0;
                goto L_1FCC270;
            }
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(t54);
            x22 = 0x3b06000;
            x23 = x0;
            L_1FCC670:
            il2cpp_helper_0xAF5570(x21);
            L_1FCC678:
            x21 = 0;
            goto L_1FCC684;
            L_1FCC684:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x21 == 0) goto L_1FCC49C;
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCC908 Offset: 0x1FCC908
        public void OnInitNewGamePerson(Person person)
        {
            if ((*(0x3B0B27C) & 1) != 0) {
                x0 = this;
                x1 = person;
                x19 = person;
                goto L_1FCC9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<PersonBountySeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PersonBountySeedItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PersonBountySeedItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PersonBountySeedItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PersonBountySeedItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B27C) = 1;
            L_1FCC9A0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (person == 0) goto L_1FCCD14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(person + 0x88);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FCC9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(person + 0x88);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FCC9C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FCCCEC;
            t2 = UnityEngine.Component.GetComponent<object>(person);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FCCA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t2;
            L_1FCCA08:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FCCCEC;
            if (x20 == 0) {
                x0 = t3;
                goto L_1FCCD14;
            }
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1FCCD14;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            x0 = t4;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 1;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<PersonBountySeedItem>.MoveNext()));
            x28 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1FCCA70:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FCCCD8;
            }
            if (x23 == 0) {
                x0 = t5;
                goto L_1FCCD10;
            }
            if (((MEM32(x23 + 0x18) >> 31) & 1) != 0) {
                x0 = t5;
                goto L_1FCCA70;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x10);
                goto L_1FCCAA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x23 + 0x10);
            L_1FCCAA4:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FCCA70;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x20);
                goto L_1FCCACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x23 + 0x20);
            L_1FCCACC:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1FCCB4C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x20);
                x22 = MEM64(person + 0x88);
                goto L_1FCCAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x23 + 0x20);
            x22 = MEM64(person + 0x88);
            L_1FCCAF8:
            t8 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t8 & 1) == 0) goto L_1FCCB4C;
            if (MEM64(x23 + 0x20) == 0) {
                x0 = t8;
                goto L_1FCCD1C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x23 + 0x20) + 0x108);
                goto L_1FCCB28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(MEM64(x23 + 0x20) + 0x108);
            L_1FCCB28:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1FCCB4C;
            if (MEM64(x23 + 0x20) == 0) {
                x0 = t9;
                goto L_1FCCD20;
            }
            x21 = MEM64(MEM64(x23 + 0x20) + 0x108);
            goto L_1FCCB50;
            L_1FCCB4C:
            x21 = 0;
            L_1FCCB50:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FCCB60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FCCB60:
            t10 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t10 & 1) == 0) goto L_1FCCC08;
            t11 = Pixelfactor.IP.Engine.Person.get_Sector(person);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t11;
                goto L_1FCCB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t11;
            L_1FCCB94:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) goto L_1FCCC08;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FCCBB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FCCBB8:
            if (local_b7fb != 0) goto L_1FCCBCC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            local_b7fb = x25;
            L_1FCCBCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCCBE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCCBE0:
            t13 = Pixelfactor.IP.Engine.Person.get_Sector(person);
            t14 = Pixelfactor.IP.Engine.EngineExtensions.GetNearestBountyBoardToSector(MEM64(MEM64(x0 + 0xB8) + 0x10), t13);
            x21 = t14;
            L_1FCCC08:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FCCC18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FCCC18:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1FCCA70;
            }
            if (MEM32(x23 + 0x28) >= f8) goto L_1FCCC50;
            t16 = UnityEngine.Random.get_value();
            x22 = (t16 < 0 ? 1 : 0);
            goto L_1FCCC54;
            L_1FCCC50:
            x22 = 1;
            L_1FCCC54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x23 = MEM32(x23 + 0x18);
                x24 = MEM64(x23 + 0x10);
                goto L_1FCCC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x23 = MEM32(x23 + 0x18);
            x24 = MEM64(x23 + 0x10);
            L_1FCCC6C:
            if (x25 != 0) goto L_1FCCC80;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            local_b7fb = x25;
            L_1FCCC80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCCC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCCC94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCCD18;
            local_8 = 0;
            local_10 = 0;
            System.Nullable<double>.ctor((sp + 8), MEM64(x28));
            t17 = Pixelfactor.IP.Engine.BountyHelper.AddBounty(x24, x21, person, x23, 0, 0);
            x0 = t17;
            goto L_1FCCA70;
            L_1FCCCD8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FCCCEC:
            return;
            L_1FCCD10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCCD14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCCD18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCCD1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCCD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCCD90;
            L_1FCCD90:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FCCDD0;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t18) == 0) goto L_1FCCCEC;
            il2cpp_helper_0xAF5570(MEM64(t18));
            x19 = x0;
            L_1FCCDD0:
            x20 = 0;
            goto L_1FCCDDC;
            L_1FCCDDC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FCCDFC;
            _Unwind_Resume(x19);
            L_1FCCDFC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCC6A8 Offset: 0x1FCC6A8
        private static void InitNewGameUnits(bool includeInactive)
        {
            if ((*(0x3B0B27D) & 1) != 0) {
                x19 = includeInactive;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FCC734;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B27D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FCC734:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FCC74C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FCC74C:
            if (*(0x3B067FB) != 0) goto L_1FCC76C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FCC76C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCC780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCC780:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCC88C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FCC88C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = (includeInactive & 1);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<Unit>()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FCC7DC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCC858;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FCC884;
            }
            t3 = UnityEngine.Component.GetComponentsInChildren<object>(local_18, x19);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FCC888;
            }
            if (MEM64(t3 + 0x18) < 1) {
                x0 = t3;
                goto L_1FCC7DC;
            }
            x0 = t3;
            x20 = t3;
            x26 = 0;
            x27 = (t3 + 0x20);
            x8 = (MEM64(t3 + 0x18) & 0xffffffff);
            L_1FCC820:
            if (x26 >= x8) goto L_1FCC880;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x27[x26]);
                goto L_1FCC83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x27[x26]);
            L_1FCC83C:
            Pixelfactor.IP.Engine.WorldBase.InitNewGameUnit(x21);
            if ((x26 + 1) < MEM32(x20 + 0x18)) {
                x26 = (x26 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1FCC820;
            }
            goto L_1FCC7DC;
            L_1FCC858:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FCC864:
            return;
            L_1FCC880:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCC884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCC88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCC8A4;
            L_1FCC8A4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FCC8D8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1FCC864;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FCC8D8:
            x20 = 0;
            goto L_1FCC8E4;
            L_1FCC8E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FCC8FC;
            _Unwind_Resume(x19);
            L_1FCC8FC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCD54C Offset: 0x1FCD54C
        private static void ValidateNewGameUnit(Unit unit)
        {
            if ((*(0x3B0B27E) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FCD5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0} is missing a power generator" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} is missing a capacitor" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} is missing an engine" /* string literal */);
            *(0x3B0B27E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FCD5C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FCD5D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FCD5D0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsNormalShip(unit);
            if ((t1 & 1) == 0) goto L_1FCD750;
            if (unit == 0) {
                x0 = t1;
                goto L_1FCD760;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1FCD760;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x148);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FCD608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x88) + 0x148);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FCD608:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCD664;
            }
            t3 = System.String.Format("{0} is missing a power generator" /* string literal */, unit);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCD654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            x21 = &slot(typeof(UnityEngine.Debug));
            L_1FCD654:
            UnityEngine.Debug.LogWarning(x20, unit);
            L_1FCD664:
            if (MEM64(unit + 0x88) == 0) goto L_1FCD760;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0xC0);
                goto L_1FCD680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(unit + 0x88) + 0xC0);
            L_1FCD680:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FCD6D4;
            }
            t5 = System.String.Format("{0} is missing a capacitor" /* string literal */, unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FCD6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1FCD6C4:
            UnityEngine.Debug.LogWarning(x20, unit);
            L_1FCD6D4:
            if (MEM64(unit + 0x88) == 0) goto L_1FCD760;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x100);
                goto L_1FCD6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(unit + 0x88) + 0x100);
            L_1FCD6F0:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FCD750;
            t7 = System.String.Format("{0} is missing an engine" /* string literal */, unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t7;
                goto L_1FCD734;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t7;
            L_1FCD734:
            UnityEngine.Debug.LogWarning(x20, unit); // tail call
            return;
            L_1FCD750:
            return;
            L_1FCD760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCD0DC Offset: 0x1FCD0DC
        public static void InitNewGameUnit(Unit unit)
        {
            if ((*(0x3B0B27F) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                x20 = 0x3b0b000;
                goto L_1FCD170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<RemoveAllUnitTurrets>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCustomMass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitGasCloud>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitSpawnInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B27F) = 1;
            x20 = 0x3b0b000;
            L_1FCD170:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1FCD508;
            Pixelfactor.IP.Engine.Unit.Init(unit, 1);
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1D8))(unit, MEM64(MEM64(unit) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FCD1B4;
            }
            Pixelfactor.IP.Engine.SectorObject.ZeroPositionY(unit);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FCD1B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1FCD1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(unit + 0x88);
            L_1FCD1C8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FCD378;
            t3 = UnityEngine.Component.GetComponent<object>(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_1FCD208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_1FCD208:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FCD308;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t4;
                goto L_1FCD508;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xB8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xB8);
                goto L_1FCD508;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xB8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            L_1FCD260:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FCD2A8;
            }
            if (local_18 == 0) {
                x0 = t6;
                goto L_1FCD2B8;
            }
            if (MEM64(local_18 + 0x18) == 0) {
                x0 = t6;
                goto L_1FCD2BC;
            }
            if (MEM32(MEM64(local_18 + 0x18) + 0x20) == 6) {
                x0 = t6;
                goto L_1FCD260;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCD2C0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallBayDefaultComponent(MEM64(unit + 0x88), local_18, 1);
            goto L_1FCD260;
            L_1FCD2A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1FCD31C;
            L_1FCD2B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCD2BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCD2C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCD2D4;
            L_1FCD2D4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FCD50C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) != 0) {
                x21 = MEM64(t7);
                goto L_1FCD514;
            }
            x20 = x0;
            L_1FCD308:
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(unit + 0x88), 1);
            L_1FCD31C:
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RefreshIsModded(MEM64(unit + 0x88));
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(unit + 0x88));
            if (MEM64(unit + 0x88) == 0) goto L_1FCD508;
            t9 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(unit + 0x88) + 0x168));
            if ((t9 & 1) == 0) goto L_1FCD378;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCD508;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponentHolder.RequiresShipName(MEM64(unit + 0x88));
            if ((t10 & 1) == 0) goto L_1FCD378;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AutoAssignShipName(MEM64(unit + 0x88));
            L_1FCD378:
            t11 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstruction(unit);
            if ((t11 & 1) == 0) goto L_1FCD398;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetHealthForConstructionProgress(MEM64(unit + 0x88));
            L_1FCD398:
            t12 = UnityEngine.Component.GetComponent<object>(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t12;
                goto L_1FCD3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t12;
            L_1FCD3C4:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1FCD3E8;
            if (x20 == 0) {
                x0 = t13;
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitGasCloud.ApplyRadius(x20);
            L_1FCD3E8:
            t14 = UnityEngine.Component.GetComponent<object>(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t14;
                goto L_1FCD414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t14;
            L_1FCD414:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) goto L_1FCD438;
            if (x20 == 0) {
                x0 = t15;
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.UnitSpawnInfo.Apply(x20);
            L_1FCD438:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x80);
                goto L_1FCD44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(unit + 0x80);
            L_1FCD44C:
            t16 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t16 & 1) == 0) goto L_1FCD4A0;
            if (MEM64(unit + 0x80) == 0) {
                x0 = t16;
                goto L_1FCD508;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x80) + 0x18);
                goto L_1FCD47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(unit + 0x80) + 0x18);
            L_1FCD47C:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) goto L_1FCD4A0;
            if (MEM64(unit + 0x80) == 0) {
                x0 = MEM64(unit + 0x80);
                goto L_1FCD508;
            }
            Pixelfactor.IP.Engine.Cargo.SetSpawnTime(MEM64(unit + 0x80));
            L_1FCD4A0:
            t18 = UnityEngine.Component.GetComponent<object>(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t18;
                goto L_1FCD4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t18;
            L_1FCD4CC:
            t19 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t19 & 1) == 0) goto L_1FCD4F4;
            if (x20 == 0) {
                x0 = t19;
                goto L_1FCD508;
            }
            MEM32(unit + 0x38) = (MEM32(unit + 0x38) * MEM32(x20 + 0x18));
            L_1FCD4F4:
            return;
            L_1FCD508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCD50C:
            x21 = 0;
            goto L_1FCD520;
            L_1FCD514:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_1FCD520:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FCD540;
            _Unwind_Resume(x20);
            L_1FCD540:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC979C Offset: 0x1FC979C
        private static void RecordFactionStartingStats(IEnumerable<Faction> factions)
        {
            if ((*(0x3B0B280) & 1) != 0) {
                x0 = factions;
                x19 = factions;
                x20 = 0x3b0b000;
                goto L_1FC97F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B280) = 1;
            x20 = 0x3b0b000;
            L_1FC97F0:
            if (factions == 0) goto L_1FC99B0;
            if (MEM16(MEM64(factions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                goto L_1FC982C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(factions) + 0xB0) + 8);
            x8 = MEM64(factions);
            x9 = MEM16(MEM64(factions) + 0x12A);
            L_1FC9814:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC983C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC9814;
            }
            L_1FC982C:
            il2cpp_helper_0xB00148(factions);
            goto L_1FC9848;
            L_1FC983C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC9848:
            t1 = INDIRECT_CALL(MEM64(x0))(factions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1FC99B4;
            }
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            L_1FC9874:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_1FC98A4;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC988C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC98B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC988C;
            }
            L_1FC98A4:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC98C0;
            L_1FC98B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC98C0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC9938;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FC9900;
            }
            x0 = t2;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC98E8:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC9910;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC98E8;
            }
            L_1FC9900:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC991C;
            L_1FC9910:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC991C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC99AC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RecordStartingStats(t3);
            goto L_1FC9874;
            L_1FC9938:
            x20 = 0;
            L_1FC993C:
            if (x19 == 0) goto L_1FC9998;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FC9970;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC9958:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC9980;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC9958;
            }
            L_1FC9970:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC998C;
            L_1FC9980:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC998C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC9998:
            if (x20 != 0) goto L_1FC99B8;
            return;
            L_1FC99AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC99B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC99B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC99B8:
            il2cpp_helper_0xAF5570(x20);
            goto L_1FC99CC;
            L_1FC99CC:
            if (x1 != 1) goto L_1FC99E4;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x20 = MEM64(t5);
            goto L_1FC993C;
            L_1FC99E4:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1FC9A48;
            }
            x20 = 0;
            L_1FC99F0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FC9A20;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC9A08:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC9A30;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC9A08;
            }
            L_1FC9A20:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC9A3C;
            L_1FC9A30:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC9A3C:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC9A48:
            if (x20 != 0) goto L_1FC9A54;
            _Unwind_Resume(x0);
            L_1FC9A54:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1FC99F0;
            goto L_1FC9A48;
        }

        // RVA: 0x1FCA4DC Offset: 0x1FCA4DC
        private static void NameFactionIfNeeded(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_1FCA520;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t1 & 1) != 0) goto L_1FCA518;
            t2 = System.String.IsNullOrEmpty(MEM64(faction + 0x1C0));
            if ((t2 & 1) == 0) goto L_1FCA518;
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignFactionName(faction, MEM32(faction + 0x1B4)); // tail call
            return;
            L_1FCA518:
            return;
            L_1FCA520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCD764 Offset: 0x1FCD764
        public bool HasIncompleteMissions()
        {
            if ((*(0x3B0B281) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_1FCD7B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B281) = 1;
            x20 = 0x3b0b000;
            L_1FCD7B8:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCD9B0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Missions(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCD9B0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
                x19 = t1;
                goto L_1FCD808;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1FCD7F0:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCD818;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCD7F0;
            }
            L_1FCD808:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCD824;
            L_1FCD818:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCD824:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1FCD9B4;
            }
            x0 = t2;
            x19 = t2;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(typeof(System.Collections.Generic.IEnumerator<Mission>));
            x22 = &slot(typeof(System.IDisposable));
            L_1FCD850:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_1FCD880;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCD868:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCD890;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCD868;
            }
            L_1FCD880:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCD89C;
            L_1FCD890:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCD89C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FCD924;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FCD8DC;
            }
            x0 = t3;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCD8C4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCD8EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCD8C4;
            }
            L_1FCD8DC:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCD8F8;
            L_1FCD8EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCD8F8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FCD9AC;
            }
            if (MEM8(t4 + 0x54) != 0) {
                x0 = t4;
                goto L_1FCD850;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_1FCD934;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_1FCD98C;
            L_1FCD924:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_1FCD98C;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_1FCD934:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FCD964;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCD94C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCD974;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCD94C;
            }
            L_1FCD964:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCD980;
            L_1FCD974:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCD980:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_1FCD98C:
            if (x20 != 0) goto L_1FCD9B8;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_1FCD9AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCD9B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCD9B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCD9B8:
            il2cpp_helper_0xAF5570(x20);
            goto L_1FCD9CC;
            L_1FCD9CC:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FCD9F8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_1FCD934;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_1FCD98C;
            L_1FCD9F8:
            if (x19 == 0) {
                x20 = 0;
                goto L_1FCDA58;
            }
            x20 = 0;
            L_1FCDA00:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FCDA30;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCDA18:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCDA40;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCDA18;
            }
            L_1FCDA30:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCDA4C;
            L_1FCDA40:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCDA4C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FCDA58:
            if (x20 != 0) goto L_1FCDA64;
            _Unwind_Resume(x21);
            L_1FCDA64:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1FCDA00;
            }
            x21 = x0;
            goto L_1FCDA58;
        }

        // RVA: 0x1FCDA7C Offset: 0x1FCDA7C
        public bool get_ScenarioSuccess()
        {
            return this.scenarioSuccess;
        }

        // RVA: 0x1FCDA84 Offset: 0x1FCDA84
        public void NotifyPlayerRequireExit(bool continueScenario)
        {
            local_c = (continueScenario & 1);
            if ((*(0x3B0B282) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(methodof(System.Array.Empty<object>()));
                x21 = &slot("World: Player requires exit scenario. Continue: " /* string literal */);
                goto L_1FCDB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Array.Empty<object>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            IL2CPP_RUNTIME_CLASS_INIT("World: Player requires exit scenario. Continue: " /* string literal */);
            *(0x3B0B282) = 1;
            x20 = &slot(methodof(System.Array.Empty<object>()));
            x21 = &slot("World: Player requires exit scenario. Continue: " /* string literal */);
            L_1FCDB08:
            t1 = System.Boolean.ToString((sp + 12));
            t2 = System.String.Concat(MEM64(x21), t1);
            if (MEM64(MEM64(x20) + 0x38) != 0) {
                x20 = t2;
                x21 = MEM64(x20);
                x8 = MEM64(MEM64(x20) + 0x38);
                goto L_1FCDB44;
            }
            il2cpp_helper_0xAFFFA8(MEM64(x20));
            x20 = t2;
            x21 = MEM64(x20);
            x8 = MEM64(MEM64(x20) + 0x38);
            L_1FCDB44:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1FCDB54;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1FCDB54:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FCDB60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FCDB60:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x10);
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCDB7C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x10));
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1FCDB7C:
            t3 = System.String.Format(x20, MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1FCDBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FCDBB0:
            UnityEngine.Debug.Log(x20, this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FCDBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FCDBD0:
            Pixelfactor.IP.Engine.WorldBase.ReactiveQuickMsgr();
            if ((continueScenario & 1) == 0) goto L_1FCDCF4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCDBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCDBF4:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FCDC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FCDC14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FCDC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FCDC28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCDD18;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
                goto L_1FCDC50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
            L_1FCDC50:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FCDCC4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FCDC74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FCDC74:
            if (MEM8(x22 + 0xB16) != 0) goto L_1FCDC90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1FCDC90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FCDCA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FCDCA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCDD18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
                goto L_1FCDD18;
            }
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.ClearAllTracksWithFadeOut(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0), 0);
            L_1FCDCC4:
            Pixelfactor.IP.Engine.WorldBase.set_ObjectiveState(this, 1);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCDD18;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(this.engine, 0);
            Pixelfactor.IP.Engine.WorldBase.SetPlayingScenario(this, 1);
            goto L_1FCDD08;
            L_1FCDCF4:
            t5 = INDIRECT_CALL(MEM64(this.LoadData + 0x2C8))(this, MEM64(this.LoadData + 0x2D0), x2, x3, x4, x5, x6, x7);
            L_1FCDD08:
            return;
            L_1FCDD18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCDE10 Offset: 0x1FCDE10
        public DialogStage GetDialogStageById(int id)
        {
            if ((*(0x3B0B283) & 1) != 0) {
                x19 = id;
                x20 = this;
                x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogStage>()));
                goto L_1FCDE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogStage>()));
            *(0x3B0B283) = 1;
            x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogStage>()));
            L_1FCDE4C:
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.dialogStagesById, id); // tail call
        }

        // RVA: 0x1FCDE68 Offset: 0x1FCDE68
        public DialogBase GetDialogById(int id)
        {
            if ((*(0x3B0B284) & 1) != 0) {
                x19 = id;
                x20 = this;
                x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogBase>()));
                goto L_1FCDEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogBase>()));
            *(0x3B0B284) = 1;
            x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogBase>()));
            L_1FCDEA4:
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.dialogsById, id); // tail call
        }

        // RVA: 0x1FCDEC0 Offset: 0x1FCDEC0
        public DialogOption GetDialogOptionById(int id)
        {
            if ((*(0x3B0B285) & 1) != 0) {
                x19 = id;
                x20 = this;
                x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogOption>()));
                goto L_1FCDEFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogOption>()));
            *(0x3B0B285) = 1;
            x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, DialogOption>()));
            L_1FCDEFC:
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.dialogOptionsById, id); // tail call
        }

        // RVA: 0x1FCDF18 Offset: 0x1FCDF18
        public MessageTemplate GetMessageDataById(int id)
        {
            if ((*(0x3B0B286) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_1FCDF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, MessageTemplate>.TryGetValue()));
            *(0x3B0B286) = 1;
            L_1FCDF4C:
            local_8 = 0;
            if (this.messageTemplatesById == 0) {
                x0 = this.messageTemplatesById;
                goto L_1FCDF8C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.messageTemplatesById, id, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1FCDF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCDF90 Offset: 0x1FCDF90
        protected virtual ScenarioLoadData CreateDefaultLoadData()
        {
            if ((*(0x3B0B287) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
                goto L_1FCDFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            *(0x3B0B287) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            L_1FCDFC4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FCE00C;
            Pixelfactor.IP.Engine.ScenarioLoadData.ctor(x0);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            MEM64(x0 + 0x18) = this.ScenarioInfo;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.ScenarioInfo);
            return x0;
            L_1FCE00C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC2050 Offset: 0x1FC2050
        protected virtual void OnInit()
        {
            if ((*(0x3B0B288) & 1) != 0) {
                x19 = this;
                goto L_1FC207C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B288) = 1;
            L_1FC207C:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC20F0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FC20AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1FC20AC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FC20E4;
            Pixelfactor.IP.Engine.WorldBase.set_ObjectiveState(this, 0);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FC20F0;
            }
            Pixelfactor.IP.Engine.EngineASX.StartIntroCinematic(this.engine); // tail call
            return;
            L_1FC20E4:
            return;
            L_1FC20F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCE010 Offset: 0x1FCE010
        protected virtual void OnAwake()
        {
            return;
        }

        // RVA: 0x1FCE014 Offset: 0x1FCE014
        protected virtual void OnUnitDestroyed(Unit unit)
        {
            if ((*(0x3B0B289) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_1FCE05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B289) = 1;
            L_1FCE05C:
            if (unit == 0) goto L_1FCE220;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FCE07C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FCE07C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FCE210;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1FCE0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0x88);
            L_1FCE0A4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x20 = 0x3b07000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCE15C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 == 2) {
                x20 = 0x3b07000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCE15C;
            }
            t4 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t4;
                x20 = 0x3b07000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCE0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t4;
            x20 = 0x3b07000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCE0F4:
            if (MEM8(x20 + 0xB16) != 0) goto L_1FCE110;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1FCE110:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FCE124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FCE124:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCE220;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FCE220;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x50) == 0) goto L_1FCE220;
            if (f8 >= 0) goto L_1FCE15C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FCE220;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.DropCargoOnDestroyed(MEM64(unit + 0x88));
            L_1FCE15C:
            t5 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t5;
                goto L_1FCE178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t5;
            L_1FCE178:
            if (MEM8(x20 + 0xB16) != 0) goto L_1FCE194;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1FCE194:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FCE1A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FCE1A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCE220;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FCE220;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x50) == 0) goto L_1FCE220;
            if (f8 >= 0) goto L_1FCE210;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1FCE1E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FCE1E8:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t6 & 1) == 0) goto L_1FCE210;
            Pixelfactor.IP.Engine.Unit.GenerateLoot(unit); // tail call
            return;
            L_1FCE210:
            return;
            L_1FCE220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCE224 Offset: 0x1FCE224
        protected virtual void OnUnitKilled(Unit unit, Faction attackerFaction)
        {
            return;
        }

        // RVA: 0x1FCE228 Offset: 0x1FCE228
        public Random get_SeederRandom()
        {
            return this.<SeederRandom>k__BackingField;
        }

        // RVA: 0x1FCE230 Offset: 0x1FCE230
        private void set_SeederRandom(Random value)
        {
            this.<SeederRandom>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x170), value); // tail call
            return;
        }

        // RVA: 0x1FC4680 Offset: 0x1FC4680
        public void OnNewGameStarting()
        {
            if ((*(0x3B0B28A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC4718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Versioning));
            IL2CPP_RUNTIME_CLASS_INIT("World has no NewGame root object" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Populating economy: Found {0} traders" /* string literal */);
            *(0x3B0B28A) = 1;
            L_1FC4718:
            if (this.lastLoadedData == 0) goto L_1FC4C18;
            if (((MEM32(this.lastLoadedData + 0x30) >> 31) & 1) == 0) {
                x20 = this.lastLoadedData;
                goto L_1FC4744;
            }
            t1 = UnityEngine.Random.Range(0, 0x7fffffff);
            MEM32(this.lastLoadedData + 0x30) = t1;
            if (this.lastLoadedData == 0) {
                x0 = t1;
                goto L_1FC4C18;
            }
            x20 = this.lastLoadedData;
            L_1FC4744:
            UnityEngine.Random.InitState(MEM32(x20 + 0x30));
            if (this.lastLoadedData == 0) goto L_1FC4C18;
            il2cpp_helper_0xB0EBB0(typeof(System.Random));
            if (x0 == 0) goto L_1FC4C18;
            System.Random.ctor(x0, MEM32(this.lastLoadedData + 0x30));
            this.<SeederRandom>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x170), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = (this + 0x170);
                goto L_1FC47AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = (this + 0x170);
            L_1FC47AC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1FC47CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1FC47CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC47E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC47E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0);
                goto L_1FC4C18;
            }
            Pixelfactor.IP.Engine.ShipNames.ClearAndRandomize(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0), MEM64(x21));
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC481C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC481C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC4830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC4830:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398);
                goto L_1FC4C18;
            }
            Pixelfactor.IP.Engine.Factions.FactionNames.ClearAndRandomize(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398), MEM64(x21));
            if (MEM32(typeof(Pixelfactor.IP.Versioning) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Versioning);
                goto L_1FC486C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Versioning));
            x0 = typeof(Pixelfactor.IP.Versioning);
            L_1FC486C:
            this.createdVersion = MEM64(MEM64(x0 + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0x60), MEM64(MEM64(x0 + 0xB8)));
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC489C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC489C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC48B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC48B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (MEM8(x22 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                goto L_1FC48DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
            L_1FC48DC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FC48EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FC48EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (x21 == 0) goto L_1FC4C18;
            MEM64(x21 + 0x20) = (this.MinTimeBeforeFactionSpawn + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600));
            if (MEM32(x0 + 0xE0) != 0) {
                f8 = this.MinTimeBeforeFreelancerSpawn;
                goto L_1FC491C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            f8 = this.MinTimeBeforeFreelancerSpawn;
            L_1FC491C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC4938;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC4938:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC494C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC494C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (MEM8(x22 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                goto L_1FC4978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
            L_1FC4978:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FC4988;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FC4988:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (f8 >= 0) {
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_1FC4A0C;
            }
            t2 = UnityEngine.Random.get_value();
            if (MEM8(x22 + 0x7FB) != 0) {
                f8 = t2;
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_1FC49C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f8 = t2;
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_1FC49C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC49DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC49DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_1FC4C18;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) == 0) goto L_1FC4C18;
            if (x21 == 0) goto L_1FC4C18;
            f0 = ((int)((f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x24))));
            goto L_1FC4A14;
            L_1FC4A0C:
            if (x21 == 0) goto L_1FC4C18;
            f0 = this.MinTimeBeforeFreelancerSpawn;
            L_1FC4A14:
            MEM64(x21 + 0x28) = (f9 + f0);
            Pixelfactor.IP.Engine.WorldBase.InitNewGameObjects(this);
            t3 = INDIRECT_CALL(MEM64(this.LoadData + 0x288))(this, MEM64(this.LoadData + 0x290), x2, x3, x4, x5, x6, x7);
            if (this.engine == 0) {
                x0 = t3;
                goto L_1FC4C18;
            }
            if (MEM64(this.engine + 0x608) == 0) {
                x0 = t3;
                goto L_1FC4C18;
            }
            local_1c = MEM32(MEM64(this.engine + 0x608) + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("Populating economy: Found {0} traders" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t4;
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC4AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t4;
            x23 = &slot(typeof(UnityEngine.Debug));
            L_1FC4AA0:
            UnityEngine.Debug.Log(x21, this);
            t5 = INDIRECT_CALL(MEM64(this.LoadData + 0x228))(this, MEM64(this.LoadData + 0x230), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.WorldBase.SetInitialScene(this);
            Pixelfactor.IP.Engine.WorldBase.PowerupFactionStations(this);
            Pixelfactor.IP.Engine.WorldBase.RandomizeEmptyPilotNames(this);
            Pixelfactor.IP.Engine.WorldBase.CallFactionAIOnNewGame(x0);
            t6 = INDIRECT_CALL(MEM64(this.LoadData + 0x238))(this, MEM64(this.LoadData + 0x240), x2, x3, x4, x5, x6, x7);
            if (this.NewGame == 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FC4B18;
            }
            t7 = INDIRECT_CALL(MEM64(this.NewGame + 0x18))(MEM64(this.NewGame + 0x40), this, MEM64(this.NewGame + 0x28), x3, x4, x5, x6, x7);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FC4B18:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.NewGameRoot;
                goto L_1FC4B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.NewGameRoot;
            L_1FC4B2C:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_1FC4B60;
            if (this.NewGameRoot == 0) {
                x0 = this.NewGameRoot;
                goto L_1FC4C18;
            }
            t9 = UnityEngine.GameObject.get_transform(this.NewGameRoot);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FC4C18;
            }
            UnityEngine.Transform.DetachChildren(t9);
            goto L_1FC4B88;
            L_1FC4B60:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = &slot("World has no NewGame root object" /* string literal */);
                goto L_1FC4B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = &slot("World has no NewGame root object" /* string literal */);
            L_1FC4B78:
            UnityEngine.Debug.LogError(MEM64(x21), this);
            L_1FC4B88:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC4B98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC4B98:
            t10 = UnityEngine.Debug.get_isDebugBuild();
            if ((t10 & 1) == 0) goto L_1FC4C00;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FC4BB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FC4BB4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FC4BD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FC4BD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC4BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC4BE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC4C18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x208) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x208);
                goto L_1FC4C18;
            }
            Pixelfactor.IP.Engine.StationBuildDistanceValidator.Validate(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x208));
            L_1FC4C00:
            return;
            L_1FC4C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCEB98 Offset: 0x1FCEB98
        private void CallFactionAIOnNewGame()
        {
            if ((*(0x3B0B28B) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FCEC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B28B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FCEC0C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FCEC24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FCEC24:
            if (*(0x3B067FB) != 0) goto L_1FCEC44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FCEC44:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FCEC58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FCEC58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCED24;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FCED24;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FCECA8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCECFC;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1FCED1C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x1A0);
                goto L_1FCECD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x1A0);
            L_1FCECD4:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FCECA8;
            }
            if (MEM64(x23 + 0x1A0) == 0) {
                x0 = MEM64(x23 + 0x1A0);
                goto L_1FCED20;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnNewGame(MEM64(x23 + 0x1A0));
            goto L_1FCECA8;
            L_1FCECFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FCED08:
            return;
            L_1FCED1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCED20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCED24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCED3C;
            L_1FCED3C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FCED78;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1FCED08;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FCED78:
            x20 = 0;
            goto L_1FCED84;
            L_1FCED84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FCEDA4;
            _Unwind_Resume(x19);
            L_1FCEDA4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCE240 Offset: 0x1FCE240
        private void SetInitialScene()
        {
            if ((*(0x3B0B28C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FCE2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("World: Ignoring initial scene value because InitialPlayer is set: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World: Setting initial scene to player: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World: Setting initial player: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World has been supplied with player that has no scene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World: Activating initial scene: " /* string literal */);
            *(0x3B0B28C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FCE2C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.InitialPlayer;
                goto L_1FCE2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.InitialPlayer;
            L_1FCE2D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCE318;
            }
            if (this.InitialSector == 0) {
                x20 = "World: Setting initial player: " /* string literal */;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCE378;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.InitialSector) + 0x168))(this.InitialSector, MEM64(MEM64(this.InitialSector) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t2;
            x20 = "World: Setting initial player: " /* string literal */;
            x21 = &slot(typeof(UnityEngine.Debug));
            goto L_1FCE37C;
            L_1FCE318:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.InitialSector;
                goto L_1FCE32C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.InitialSector;
            L_1FCE32C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FCE368;
            if (this.InitialSector == 0) {
                x20 = "World: Activating initial scene: " /* string literal */;
                goto L_1FCE410;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.InitialSector) + 0x168))(this.InitialSector, MEM64(MEM64(this.InitialSector) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t4;
            x20 = "World: Activating initial scene: " /* string literal */;
            goto L_1FCE414;
            L_1FCE368:
            return;
            L_1FCE378:
            x1 = 0;
            L_1FCE37C:
            t5 = System.String.Concat(x20, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FCE3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1FCE3A0:
            UnityEngine.Debug.Log(x20);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCE588;
            }
            Pixelfactor.IP.Engine.EngineASX.set_LocalPlayer(this.engine, this.InitialPlayer);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.InitialSector;
                goto L_1FCE3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.InitialSector;
            L_1FCE3D4:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FCE488;
            if (this.InitialSector == 0) {
                x20 = "World: Ignoring initial scene value because InitialPlayer is set: " /* string literal */;
                goto L_1FCE454;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.InitialSector) + 0x168))(this.InitialSector, MEM64(MEM64(this.InitialSector) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t7;
            x20 = "World: Ignoring initial scene value because InitialPlayer is set: " /* string literal */;
            goto L_1FCE458;
            L_1FCE410:
            x1 = 0;
            L_1FCE414:
            t8 = System.String.Concat(x20, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t8;
                goto L_1FCE438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t8;
            L_1FCE438:
            UnityEngine.Debug.Log(x20);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCE588;
            }
            goto L_1FCE574;
            L_1FCE454:
            x1 = 0;
            L_1FCE458:
            t9 = System.String.Concat(x20, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t9;
                goto L_1FCE47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t9;
            L_1FCE47C:
            UnityEngine.Debug.LogWarning(x20);
            L_1FCE488:
            if (this.InitialPlayer == 0) {
                x0 = this.InitialPlayer;
                goto L_1FCE588;
            }
            t10 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(this.InitialPlayer);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t10;
                goto L_1FCE4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t10;
            L_1FCE4B0:
            t11 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t11 & 1) == 0) {
                x22 = &slot("World: Setting initial scene to player: " /* string literal */);
                goto L_1FCE4F8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.InitialPlayer;
                x22 = &slot("World: Setting initial scene to player: " /* string literal */);
                x23 = &slot("World has been supplied with player that has no scene" /* string literal */);
                goto L_1FCE4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.InitialPlayer;
            x22 = &slot("World: Setting initial scene to player: " /* string literal */);
            x23 = &slot("World has been supplied with player that has no scene" /* string literal */);
            L_1FCE4E8:
            UnityEngine.Debug.LogError(MEM64(x23), x20);
            L_1FCE4F8:
            if (this.InitialSector == 0) {
                x20 = MEM64(x22);
                goto L_1FCE518;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.InitialSector) + 0x168))(this.InitialSector, MEM64(MEM64(this.InitialSector) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t12;
            x20 = MEM64(x22);
            goto L_1FCE51C;
            L_1FCE518:
            x1 = 0;
            L_1FCE51C:
            t13 = System.String.Concat(x20, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t13;
                goto L_1FCE540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t13;
            L_1FCE540:
            UnityEngine.Debug.Log(x20);
            if (this.engine == 0) goto L_1FCE588;
            if (MEM64(this.engine + 0x4B0) == 0) goto L_1FCE588;
            if (MEM64(MEM64(this.engine + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x4B0) + 0x48);
                goto L_1FCE588;
            }
            t14 = Pixelfactor.IP.Engine.Person.get_Sector(MEM64(MEM64(this.engine + 0x4B0) + 0x48));
            L_1FCE574:
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(this.engine, t14); // tail call
            return;
            L_1FCE588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCEDB0 Offset: 0x1FCEDB0
        private void ValidateTraderPrices()
        {
            if ((*(0x3B0B28D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.CargoTraderPriceValidator));
                x20 = this;
                x21 = 0x3b0b000;
                goto L_1FCEE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoTraderPriceValidator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            *(0x3B0B28D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.CargoTraderPriceValidator));
            x21 = 0x3b0b000;
            L_1FCEE18:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1FCEEAC;
            Pixelfactor.IP.Engine.CargoTraderPriceValidator.ctor(x0);
            if (this.engine == 0) goto L_1FCEEAC;
            if (MEM64(this.engine + 0x608) == 0) {
                x0 = MEM64(this.engine + 0x608);
                goto L_1FCEEAC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x608));
            x0 = t1;
            x19 = x0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            L_1FCEE6C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCEE90;
            }
            Pixelfactor.IP.Engine.CargoTraderPriceValidator.Validate(x19, 0);
            goto L_1FCEE6C;
            L_1FCEE90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FCEE9C:
            return;
            L_1FCEEAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEEB4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FCEEE8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FCEE9C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1FCEEE8:
            x19 = 0;
            goto L_1FCEEF4;
            L_1FCEEF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1FCEF0C;
            _Unwind_Resume(x20);
            L_1FCEF0C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCEF18 Offset: 0x1FCEF18
        protected virtual void SeedWorldOnNewGame()
        {
            if ((*(0x3B0B28E) & 1) != 0) {
                x19 = this;
                goto L_1FCEF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B28E) = 1;
            L_1FCEF54:
            if (this.lastLoadedData == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FCF050;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.lastLoadedData + 0x28);
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = this.lastLoadedData;
                goto L_1FCEF78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.lastLoadedData + 0x28);
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = this.lastLoadedData;
            L_1FCEF78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FCF050;
            if (this.Seeder == 0) {
                x0 = t1;
                goto L_1FCF1A0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Seeder + 0x18);
                goto L_1FCEFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Seeder + 0x18);
            L_1FCEFA8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FCEFF8;
            if (this.Seeder == 0) {
                x0 = t2;
                goto L_1FCF1A0;
            }
            if (MEM64(this.Seeder + 0x18) == 0) {
                x0 = MEM64(this.Seeder + 0x18);
                goto L_1FCF1A0;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(this.Seeder + 0x18));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1FCEFEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1FCEFEC:
            UnityEngine.Object.DestroyImmediate(x20);
            L_1FCEFF8:
            if (this.Seeder == 0) {
                x0 = this.Seeder;
                goto L_1FCF1A0;
            }
            MEM64(this.Seeder + 0x18) = MEM64(x22 + 0x28);
            IL2CPP_WRITE_BARRIER((this.Seeder + 0x18), MEM64(x22 + 0x28));
            if (this.Seeder == 0) goto L_1FCF1A0;
            if (MEM64(this.Seeder + 0x18) == 0) {
                x0 = MEM64(this.Seeder + 0x18);
                goto L_1FCF1A0;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(this.Seeder + 0x18));
            if (this.Seeder == 0) {
                x0 = t4;
                goto L_1FCF1A0;
            }
            t5 = UnityEngine.Component.get_transform(this.Seeder);
            if (t4 == 0) {
                x0 = t5;
                goto L_1FCF1A0;
            }
            UnityEngine.Transform.SetParent(t4, t5);
            L_1FCF050:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Seeder;
                goto L_1FCF064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Seeder;
            L_1FCF064:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FCF190;
            if (this.Seeder == 0) {
                x0 = t6;
                goto L_1FCF1A0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Seeder + 0x18);
                goto L_1FCF094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Seeder + 0x18);
            L_1FCF094:
            t7 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FCF120;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.Seeder;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCF0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.Seeder;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCF0C4:
            if (*(0x3B07B16) != 0) goto L_1FCF0E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FCF0E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FCF0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FCF0F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCF1A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FCF1A0;
            if (x20 == 0) goto L_1FCF1A0;
            MEM64(x20 + 0x18) = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218);
            IL2CPP_WRITE_BARRIER((x20 + 0x18), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218));
            L_1FCF120:
            if (this.Seeder == 0) goto L_1FCF1A0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Seeder + 0x18);
                goto L_1FCF13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Seeder + 0x18);
            L_1FCF13C:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1FCF190;
            t9 = Pixelfactor.IP.Engine.WorldBase.GetWorldFleets(t8, this);
            this.FleetsBeforeSeed = t9;
            IL2CPP_WRITE_BARRIER((this + 0x150), t9);
            if (this.engine == 0) goto L_1FCF1A0;
            if (this.Seeder == 0) {
                x0 = this.Seeder;
                goto L_1FCF1A0;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.SeedWorld(this.Seeder, MEM64(this.engine + 0x678)); // tail call
            return;
            L_1FCF190:
            return;
            L_1FCF1A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCF1A4 Offset: 0x1FCF1A4
        private HashSet<int> GetWorldFleets(WorldBase world)
        {
            if ((*(0x3B0B28F) & 1) != 0) {
                x1 = world;
                x19 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                x20 = world;
                x21 = 0x3b0b000;
                goto L_1FCF238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B28F) = 1;
            x19 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            x21 = 0x3b0b000;
            L_1FCF238:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1FCF364;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            if (world == 0) {
                x19 = x0;
                goto L_1FCF364;
            }
            if (MEM64(world + 0xE0) == 0) {
                x19 = x0;
                goto L_1FCF364;
            }
            if (MEM64(MEM64(world + 0xE0) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x5A8);
                x19 = x0;
                goto L_1FCF364;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = x0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<Fleet>()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_1FCF2B8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCF32C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FCF35C;
            }
            t3 = UnityEngine.Component.GetComponentsInChildren<object>(local_18, 1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FCF360;
            }
            if (MEM32(t3 + 0x18) < 1) {
                x0 = t3;
                goto L_1FCF2B8;
            }
            x0 = t3;
            x20 = t3;
            x25 = 0;
            x8 = MEM32(t3 + 0x18);
            L_1FCF2F4:
            if (x25 >= x8) goto L_1FCF358;
            if (MEM64((x20 + x25) + 0x20) == 0) goto L_1FCF354;
            t4 = System.Collections.Generic.HashSet<int>.Add(x19, MEM32(MEM64((x20 + x25) + 0x20) + 0x198));
            if ((x25 + 1) < MEM32(x20 + 0x18)) {
                x0 = t4;
                x25 = (x25 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1FCF2F4;
            }
            x0 = t4;
            goto L_1FCF2B8;
            L_1FCF32C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FCF338:
            return x19;
            L_1FCF354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCF358:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCF35C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCF360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCF364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCF380;
            L_1FCF380:
            if (x1 != 1) goto L_1FCF3AC;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1FCF338;
            il2cpp_helper_0xAF5570(MEM64(t5));
            L_1FCF3AC:
            x19 = x0;
            x20 = 0;
            goto L_1FCF3BC;
            L_1FCF3BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FCF3D4;
            _Unwind_Resume(x19);
            L_1FCF3D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FC80AC Offset: 0x1FC80AC
        public void CacheAllFactionValidTraders()
        {
            if ((*(0x3B0B290) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC8110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B290) = 1;
            L_1FC8110:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) goto L_1FC81C4;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_1FC81C4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FC8154:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC81A0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FC8178;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FC8178:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FC8154;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1FC81C0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RecacheValidTraderTargets(this);
            goto L_1FC8154;
            L_1FC81A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FC81AC:
            return;
            L_1FC81C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC81C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FC81D8;
            L_1FC81D8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FC8214;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FC81AC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FC8214:
            x20 = 0;
            goto L_1FC8220;
            L_1FC8220:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FC8240;
            _Unwind_Resume(x19);
            L_1FC8240:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCE58C Offset: 0x1FCE58C
        private void PowerupFactionStations()
        {
            if ((*(0x3B0B291) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FCE5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            *(0x3B0B291) = 1;
            L_1FCE5E0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) goto L_1FCE660;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_1FCE660;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_1FCE61C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCE640;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FCE65C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.PowerUpStations(0);
            goto L_1FCE61C;
            L_1FCE640:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FCE64C:
            return;
            L_1FCE65C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCE660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCE66C;
            L_1FCE66C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FCE6A8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FCE64C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FCE6A8:
            x20 = 0;
            goto L_1FCE6B4;
            L_1FCE6B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FCE6D4;
            _Unwind_Resume(x19);
            L_1FCE6D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCE6E0 Offset: 0x1FCE6E0
        private void RandomizeEmptyPilotNames()
        {
            if ((*(0x3B0B292) & 1) != 0) {
                x19 = this;
                goto L_1FCE774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<GamePlayer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B292) = 1;
            L_1FCE774:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCEA8C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_People(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCEA8C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Person>);
                x19 = t1;
                goto L_1FCE7C4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Person>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1FCE7AC:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCE7D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCE7AC;
            }
            L_1FCE7C4:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCE7E0;
            L_1FCE7D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCE7E0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_1FCEAA0;
            }
            x0 = t2;
            x19 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0x3b06000;
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Person>));
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<GamePlayer>()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FCE82C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1FCE85C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCE844:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCE86C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCE844;
            }
            L_1FCE85C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCE878;
            L_1FCE86C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCE878:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FCE9FC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1FCE8B8;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCE8A0:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCE8C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCE8A0;
            }
            L_1FCE8B8:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCE8D4;
            L_1FCE8C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCE8D4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FCEA88;
            }
            t5 = UnityEngine.Component.GetComponent<object>(t4);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t4;
                x23 = t5;
                goto L_1FCE908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t4;
            x23 = t5;
            L_1FCE908:
            t6 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FCE82C;
            }
            t7 = System.String.IsNullOrEmpty(MEM64(x22 + 0xA0));
            if ((t7 & 1) == 0) goto L_1FCE9EC;
            if (MEM8(x22 + 0xB0) != 0) goto L_1FCE9EC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FCE944;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FCE944:
            if (local_bb16 != 0) goto L_1FCE95C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            local_bb16 = 1;
            L_1FCE95C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCE970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCE970:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCEA90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FCEA94;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1FCEA98;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xBC);
                goto L_1FCE9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xBC);
            L_1FCE9A0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FCE9B8;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = 1;
            L_1FCE9B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FCE9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FCE9CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FCEA9C;
            Pixelfactor.IP.Engine.Person.RandomizeGenderAndName(x22, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x390), 0);
            L_1FCE9EC:
            Pixelfactor.IP.Engine.Person.AutoAssignAvatarProfileFromFactionIfNone(x22);
            goto L_1FCE82C;
            L_1FCE9FC:
            x21 = 0;
            L_1FCEA00:
            if (x19 == 0) goto L_1FCEA64;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FCEA3C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCEA24:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCEA4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCEA24;
            }
            L_1FCEA3C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCEA58;
            L_1FCEA4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCEA58:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FCEA64:
            if (x21 != 0) goto L_1FCEAA4;
            return;
            L_1FCEA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEA90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEA9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCEAA4:
            il2cpp_helper_0xAF5570(x21);
            goto L_1FCEAEC;
            L_1FCEAEC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FCEB0C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x21 = MEM64(t9);
            goto L_1FCEA00;
            L_1FCEB0C:
            if (x19 == 0) {
                x21 = 0;
                goto L_1FCEB74;
            }
            x21 = 0;
            L_1FCEB14:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FCEB4C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FCEB34:
            if (MEM64(x10 - 0x8) == x1) goto L_1FCEB5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FCEB34;
            }
            L_1FCEB4C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FCEB68;
            L_1FCEB5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FCEB68:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FCEB74:
            if (x21 != 0) goto L_1FCEB80;
            _Unwind_Resume(x20);
            L_1FCEB80:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1FCEB14;
            }
            x20 = x0;
            goto L_1FCEB74;
        }

        // RVA: 0x1FC4304 Offset: 0x1FC4304
        private void DestroyNewGameUnits()
        {
            if ((*(0x3B0B293) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC4338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B293) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC4338:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.NewGameRoot;
                goto L_1FC434C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.NewGameRoot;
            L_1FC434C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FC4388;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.NewGameRoot;
                goto L_1FC4374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.NewGameRoot;
            L_1FC4374:
            UnityEngine.Object.DestroyImmediate(x19); // tail call
            return;
            L_1FC4388:
            return;
        }

        // RVA: 0x1FC256C Offset: 0x1FC256C
        protected virtual void OnNewGame()
        {
            return;
        }

        // RVA: 0x1FCF3E0 Offset: 0x1FCF3E0
        protected virtual bool requestRespawn(Unit playerUnit)
        {
            if ((*(0x3B0B294) & 1) != 0) {
                x1 = playerUnit;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCF444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT("Engine requested respawn but I'm quitting to main menu" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Request respawn..." /* string literal */);
            *(0x3B0B294) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1FCF444:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot("Request respawn..." /* string literal */);
                goto L_1FCF45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot("Request respawn..." /* string literal */);
            L_1FCF45C:
            UnityEngine.Debug.Log(MEM64(x21));
            if (this.CanLoadLastSave == 0) goto L_1FCF4FC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCF488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCF488:
            if (*(0x3B07B16) != 0) goto L_1FCF4A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FCF4A8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FCF4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FCF4BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCF530;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                goto L_1FCF4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
            L_1FCF4E4:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.TryLoadLastSavedGame(x19);
            if ((t1 & 1) == 0) goto L_1FCF4FC;
            x0 = 1;
            goto L_1FCF524;
            L_1FCF4FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = &slot("Engine requested respawn but I'm quitting to main menu" /* string literal */);
                goto L_1FCF514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = &slot("Engine requested respawn but I'm quitting to main menu" /* string literal */);
            L_1FCF514:
            UnityEngine.Debug.Log(MEM64(x19));
            x0 = 0;
            L_1FCF524:
            return x0;
            L_1FCF530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCF534 Offset: 0x1FCF534
        protected virtual void OnLocalPlayerKilled()
        {
            if (this.objectiveState > 1) goto L_1FCF554;
            this.scenarioSuccess = 0;
            goto MEM64(this.LoadData + 0x268); // indirect jump / switch
            L_1FCF554:
            return;
        }

        // RVA: 0x1FCF558 Offset: 0x1FCF558
        protected virtual void OnScenarioCompleted()
        {
            if ((*(0x3B0B295) & 1) != 0) {
                x19 = this;
                goto L_1FCF59C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B295) = 1;
            L_1FCF59C:
            Pixelfactor.IP.Engine.WorldBase.set_ObjectiveState(this, 3);
            if (*(0x3B067FC) != 0) {
                x22 = 0x3b06000;
                goto L_1FCF5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = 0x3b06000;
            L_1FCF5C8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FCF8B0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FCF8B0;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCF8B0;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (MEM8(x22 + 0x7FC) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1FCF61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x22 + 0x7FC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1FCF61C:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) goto L_1FCF8B0;
            if (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x60);
                goto L_1FCF8B0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x60));
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCF8B0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FCF8B0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t2 + 0x90);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FCF670;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t2 + 0x90);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FCF670:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FCF6A4;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCF8B0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FCF8B0;
            }
            if (MEM64(t4 + 0x90) == 0) {
                x0 = t4;
                goto L_1FCF8B0;
            }
            MEM8(MEM64(t4 + 0x90) + 0x18) = 0;
            L_1FCF6A4:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCF8B0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FCF8B0;
            }
            if (MEM64(t5 + 0x88) == 0) {
                x0 = MEM64(t5 + 0x88);
                goto L_1FCF8B0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RemovePilotControl(MEM64(t5 + 0x88));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.ScenarioInfo;
                goto L_1FCF6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.ScenarioInfo;
            L_1FCF6DC:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FCF7C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCF708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCF708:
            if (*(0x3B07B16) != 0) {
                x26 = 0x3b07000;
                goto L_1FCF728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x26 = 0x3b07000;
            L_1FCF728:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FCF73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FCF73C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCF8B0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280);
                x21 = this.ScenarioInfo;
                goto L_1FCF760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x280);
            x21 = this.ScenarioInfo;
            L_1FCF760:
            t7 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t7 & 1) == 0) goto L_1FCF7C8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FCF784;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FCF784:
            if (MEM8(x26 + 0xB16) != 0) goto L_1FCF7A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_1FCF7A0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FCF7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FCF7B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCF8B0;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x288) = this.scenarioSuccess;
            L_1FCF7C8:
            if (this.scenarioSuccess == 0) {
                x0 = this.engine;
                goto L_1FCF82C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCF8B0;
            }
            Pixelfactor.IP.Engine.EngineASX.StartCustomMessageCinematic(this.engine, 0, 0, 0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.ScenarioInfo;
                goto L_1FCF800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.ScenarioInfo;
            L_1FCF800:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1FCF854;
            if (this.ScenarioInfo == 0) {
                x0 = this.ScenarioInfo;
                goto L_1FCF8B0;
            }
            Pixelfactor.IP.Engine.ScenarioInfo.SetCompleted(this.ScenarioInfo, this.minCombatDifficultyIndex);
            goto L_1FCF854;
            L_1FCF82C:
            if (x0 == 0) goto L_1FCF8B0;
            Pixelfactor.IP.Engine.EngineASX.PlayLoseAudio(x0);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCF8B0;
            }
            Pixelfactor.IP.Engine.EngineASX.StartCustomMessageCinematic(this.engine, 0, 0, 0);
            L_1FCF854:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCF8B0;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayWinAudio(this.engine);
            if (MEM8(x22 + 0x7FC) != 0) goto L_1FCF880;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x22 + 0x7FC) = 1;
            L_1FCF880:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) goto L_1FCF8B0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEndGameScreen(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x58)); // tail call
            return;
            L_1FCF8B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCF8B4 Offset: 0x1FCF8B4
        protected virtual void update()
        {
            return;
        }

        // RVA: 0x1FCF8B8 Offset: 0x1FCF8B8
        protected virtual void ApplyFactionSetupOnNewGame()
        {
            if ((*(0x3B0B296) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FCF928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<FactionSetup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B296) = 1;
            L_1FCF928:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_1FCFA08;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_1FCFA08;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<FactionSetup>()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FCF984:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FCF9E0;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FCFA00;
            }
            t3 = UnityEngine.Component.GetComponent<object>(local_18);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t3;
                goto L_1FCF9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t3;
            L_1FCF9B8:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FCF984;
            }
            if (x19 == 0) {
                x0 = t4;
                goto L_1FCFA04;
            }
            Pixelfactor.IP.Engine.Factions.FactionSetup.ApplyAttitudes(x19);
            goto L_1FCF984;
            L_1FCF9E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FCF9EC:
            return;
            L_1FCFA00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCFA04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCFA08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FCFA24;
            L_1FCFA24:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FCFA60;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1FCF9EC;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1FCFA60:
            x20 = 0;
            goto L_1FCFA6C;
            L_1FCFA6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FCFA8C;
            _Unwind_Resume(x19);
            L_1FCFA8C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FCFA98 Offset: 0x1FCFA98
        protected virtual void OnLoadGame()
        {
            if ((*(0x3B0B297) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1FCFAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B297) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FCFAE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FCFAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FCFAF8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FCFBA8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10);
                x21 = this.engine;
                goto L_1FCFB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10);
            x21 = this.engine;
            L_1FCFB24:
            Pixelfactor.IP.Engine.SaveGame.EngineIO.LoadAndImport(x20, x21);
            if (this.engine == 0) goto L_1FCFBA8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x4B0);
                goto L_1FCFB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x4B0);
            L_1FCFB58:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FCFB94;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FCFBA8;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FCFBA8;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            this.PlayerFaction = t2;
            IL2CPP_WRITE_BARRIER((this + 0x118), t2);
            L_1FCFB94:
            this.CanLoadLastSave = 1;
            return;
            L_1FCFBA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCFBAC Offset: 0x1FCFBAC
        protected virtual GamePlayer SpawnNewPlayerInternal()
        {
            if ((*(0x3B0B298) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FCFC2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<GamePlayer>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot spawn player. No player prefab set" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot spawn player. No faction set" /* string literal */);
            *(0x3B0B298) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FCFC2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PlayerPrefab;
                goto L_1FCFC40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PlayerPrefab;
            L_1FCFC40:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCFDA4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PlayerFaction;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FCFC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PlayerFaction;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1FCFC70:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FCFDE4;
            if (this.PlayerPrefab == 0) {
                x0 = this.PlayerPrefab;
                goto L_1FCFDFC;
            }
            t3 = UnityEngine.Component.get_gameObject(this.PlayerPrefab);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1FCFCB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1FCFCB4:
            t4 = UnityEngine.Object.Instantiate<object>(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FCFDFC;
            }
            t5 = UnityEngine.GameObject.GetComponent<object>(t4);
            t6 = UnityEngine.Object.op_Inequality(t5, 0);
            if ((t6 & 1) == 0) {
                x20 = t5;
                goto L_1FCFDD0;
            }
            if (t5 == 0) {
                x0 = t6;
                goto L_1FCFDFC;
            }
            Pixelfactor.IP.Engine.GamePlayer.Awake(t5);
            if (MEM64(t5 + 0x48) == 0) {
                x0 = MEM64(t5 + 0x48);
                goto L_1FCFDFC;
            }
            Pixelfactor.IP.Engine.Person.Init(MEM64(t5 + 0x48));
            if (MEM64(t5 + 0x48) == 0) {
                x0 = MEM64(t5 + 0x48);
                goto L_1FCFDFC;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(t5 + 0x48), this.PlayerFaction);
            if (((this.RespawnCredits >> 31) & 1) != 0) {
                x1 = this.RespawnCredits;
                x20 = t5;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FCFD38;
            }
            Pixelfactor.IP.Engine.GamePlayer.set_Credits(t5, this.RespawnCredits);
            x20 = t5;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FCFD38:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x48);
                goto L_1FCFD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x20 + 0x48);
            L_1FCFD4C:
            if (*(0x3B07B16) != 0) goto L_1FCFD6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FCFD6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FCFD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FCFD80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FCFDFC;
            if (x19 == 0) goto L_1FCFDFC;
            MEM64(x19 + 0x18) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50);
            IL2CPP_WRITE_BARRIER((x19 + 0x18), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50));
            goto L_1FCFDD0;
            L_1FCFDA4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Cannot spawn player. No player prefab set" /* string literal */);
                goto L_1FCFDBC;
            }
            x0 = MEM64(x22);
            x20 = &slot("Cannot spawn player. No player prefab set" /* string literal */);
            L_1FCFDB8:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FCFDBC:
            UnityEngine.Debug.LogError(MEM64(x20), x19);
            x20 = 0;
            L_1FCFDD0:
            return x20;
            L_1FCFDE4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Cannot spawn player. No faction set" /* string literal */);
                goto L_1FCFDBC;
            }
            x0 = MEM64(x22);
            x20 = &slot("Cannot spawn player. No faction set" /* string literal */);
            goto L_1FCFDB8;
            L_1FCFDFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCFE00 Offset: 0x1FCFE00
        protected virtual void OnStateChanged(WorldBase.ScenarioState oldState)
        {
            return;
        }

        // RVA: 0x1FCFE04 Offset: 0x1FCFE04
        protected virtual void ExitScenario()
        {
            Pixelfactor.IP.UI.UI.QuitToMainMenu(); // tail call
            return;
        }

        // RVA: 0x1FCA5F8 Offset: 0x1FCA5F8
        private static void ReactiveQuickMsgr()
        {
            if (*(0x3B067FC) != 0) {
                x19 = 0x3b06000;
                goto L_1FCA620;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = 0x3b06000;
            L_1FCA620:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FCA69C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FCA69C;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60));
            if (MEM8(x19 + 0x7FC) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1FCA664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x19 + 0x7FC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1FCA664:
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_1FCA69C;
            if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x60);
                goto L_1FCA69C;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCA69C;
            }
            UnityEngine.GameObject.SetActive(t1, 1); // tail call
            return;
            L_1FCA69C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCFE0C Offset: 0x1FCFE0C
        private void engine_UnitKilled(EngineASX engine, Unit unit, Sector sector, Unit attackingUnit, Faction attackerFaction)
        {
            goto MEM64(this.LoadData + 0x218); // indirect jump / switch
        }

        // RVA: 0x1FCFE24 Offset: 0x1FCFE24
        private void engine_UnitDestroyed(EngineASX engine, Unit unit)
        {
            goto MEM64(this.LoadData + 0x208); // indirect jump / switch
        }

        // RVA: 0x1FCCE08 Offset: 0x1FCCE08
        private void FindMessages(Transform transform)
        {
            if ((*(0x3B0B299) & 1) != 0) {
                x0 = this;
                x1 = transform;
                x19 = this;
                x20 = transform;
                goto L_1FCCE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<MessageTemplate>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, MessageTemplate>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, MessageTemplate>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT("Found duplicate message template id: " /* string literal */);
            *(0x3B0B299) = 1;
            L_1FCCE74:
            if (transform == 0) goto L_1FCCF84;
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(transform, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCCF84;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1FCCF6C;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, MessageTemplate>.ContainsKey()));
            x25 = &slot("Found duplicate message template id: " /* string literal */);
            x26 = &slot(typeof(UnityEngine.Debug));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, MessageTemplate>.Add()));
            x8 = MEM32(t1 + 0x18);
            L_1FCCEC8:
            if (x23 >= x8) goto L_1FCCF88;
            if (MEM64((x20 + x23) + 0x20) == 0) goto L_1FCCF84;
            if (this.messageTemplatesById == 0) {
                x0 = this.messageTemplatesById;
                goto L_1FCCF84;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.messageTemplatesById, MEM32((MEM64((x20 + x23) + 0x20) + 0x38)));
            if ((t2 & 1) == 0) {
                x21 = MEM64((x20 + x23) + 0x20);
                x22 = (MEM64((x20 + x23) + 0x20) + 0x38);
                goto L_1FCCF44;
            }
            t3 = System.Int32.ToString((MEM64((x20 + x23) + 0x20) + 0x38));
            t4 = System.String.Concat(MEM64(x25), t3);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64((x20 + x23) + 0x20);
                x22 = t4;
                goto L_1FCCF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64((x20 + x23) + 0x20);
            x22 = t4;
            L_1FCCF30:
            UnityEngine.Debug.LogError(x22, x21);
            goto L_1FCCF5C;
            L_1FCCF44:
            if (this.messageTemplatesById == 0) {
                x0 = this.messageTemplatesById;
                goto L_1FCCF84;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.messageTemplatesById, MEM32(x21 + 0x38), x21);
            L_1FCCF5C:
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1FCCEC8;
            }
            L_1FCCF6C:
            return;
            L_1FCCF84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FCCF88:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FCD02C Offset: 0x1FCD02C
        private void FindTriggerGroups(Transform transform)
        {
            if ((*(0x3B0B29A) & 1) != 0) {
                x0 = this;
                x1 = transform;
                x19 = transform;
                goto L_1FCD058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<TriggerGroup>()));
            *(0x3B0B29A) = 1;
            L_1FCD058:
            if (transform == 0) goto L_1FCD0D8;
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(transform, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCD0D8;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1FCD0C8;
            x0 = t1;
            x19 = t1;
            x21 = 0;
            x8 = MEM32(t1 + 0x18);
            L_1FCD08C:
            if (x21 >= x8) goto L_1FCD0D4;
            if (MEM64((x19 + x21) + 0x20) == 0) goto L_1FCD0D8;
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.FindAndInitTriggers(MEM64((x19 + x21) + 0x20));
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.Init(MEM64((x19 + x21) + 0x20));
            if ((x21 + 1) < MEM32(x19 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1FCD08C;
            }
            L_1FCD0C8:
            return;
            L_1FCD0D4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCD0D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCCF8C Offset: 0x1FCCF8C
        private void FindDialogs(Transform transform)
        {
            if ((*(0x3B0B29B) & 1) != 0) {
                x0 = this;
                x1 = transform;
                x19 = transform;
                goto L_1FCCFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogBase>()));
            *(0x3B0B29B) = 1;
            L_1FCCFB8:
            if (transform == 0) goto L_1FCD028;
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(transform, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FCD028;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1FCD018;
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x8 = MEM32(t1 + 0x18);
            L_1FCCFEC:
            if (x20 >= x8) goto L_1FCD024;
            if (MEM64((x19 + x20) + 0x20) == 0) {
                x0 = MEM64((x19 + x20) + 0x20);
                goto L_1FCD028;
            }
            Pixelfactor.IP.Engine.Comms.DialogBase.Init(MEM64((x19 + x20) + 0x20));
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1FCCFEC;
            }
            L_1FCD018:
            return;
            L_1FCD024:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FCD028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCFE3C Offset: 0x1FCFE3C
        public void RegisterDialogStage(DialogStage dialogStage)
        {
            if ((*(0x3B0B29C) & 1) != 0) {
                x0 = this;
                x1 = dialogStage;
                x19 = dialogStage;
                x20 = this;
                goto L_1FCFEA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogStage>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("World contains dialog stage with duplicate id \"{0}\"" /* string literal */);
            *(0x3B0B29C) = 1;
            L_1FCFEA0:
            if (dialogStage == 0) goto L_1FCFF68;
            if (this.dialogStagesById == 0) {
                x0 = this.dialogStagesById;
                goto L_1FCFF68;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.dialogStagesById, MEM32(dialogStage + 0x3C));
            if ((t1 & 1) == 0) goto L_1FCFF3C;
            local_c = MEM32(dialogStage + 0x3C);
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = System.String.Format("World contains dialog stage with duplicate id \"{0}\"" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FCFF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t2;
            L_1FCFF1C:
            UnityEngine.Debug.LogError(x20, dialogStage);
            return;
            L_1FCFF3C:
            if (MEM64(x20 + 0xD0) == 0) {
                x0 = MEM64(x20 + 0xD0);
                goto L_1FCFF68;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(MEM64(x20 + 0xD0), MEM32(dialogStage + 0x3C), dialogStage); // tail call
            return;
            L_1FCFF68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FCFF6C Offset: 0x1FCFF6C
        public void RegisterDialogOption(DialogOption dialogOption)
        {
            if ((*(0x3B0B29D) & 1) != 0) {
                x0 = this;
                x1 = dialogOption;
                x19 = dialogOption;
                x20 = this;
                goto L_1FCFFD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogOption>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("World contains dialog option with duplicate id \"{0}\"" /* string literal */);
            *(0x3B0B29D) = 1;
            L_1FCFFD0:
            if (dialogOption == 0) goto L_1FD0098;
            if (this.dialogOptionsById == 0) {
                x0 = this.dialogOptionsById;
                goto L_1FD0098;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.dialogOptionsById, MEM32(dialogOption + 0x3C));
            if ((t1 & 1) == 0) goto L_1FD006C;
            local_c = MEM32(dialogOption + 0x3C);
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = System.String.Format("World contains dialog option with duplicate id \"{0}\"" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FD004C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t2;
            L_1FD004C:
            UnityEngine.Debug.LogError(x20, dialogOption);
            return;
            L_1FD006C:
            if (MEM64(x20 + 0xD8) == 0) {
                x0 = MEM64(x20 + 0xD8);
                goto L_1FD0098;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(MEM64(x20 + 0xD8), MEM32(dialogOption + 0x3C), dialogOption); // tail call
            return;
            L_1FD0098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD009C Offset: 0x1FD009C
        public void RegisterDialog(DialogBase dialog)
        {
            if ((*(0x3B0B29E) & 1) != 0) {
                x0 = this;
                x1 = dialog;
                x19 = dialog;
                x20 = this;
                goto L_1FD00CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogBase>.Add()));
            *(0x3B0B29E) = 1;
            L_1FD00CC:
            if (dialog == 0) goto L_1FD0104;
            if (this.dialogsById == 0) {
                x0 = this.dialogsById;
                goto L_1FD0104;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.dialogsById, MEM32(dialog + 0x38), dialog);
            Pixelfactor.IP.Engine.Comms.DialogBase.Awake(dialog); // tail call
            return;
            L_1FD0104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD0108 Offset: 0x1FD0108
        private void Update()
        {
            if ((*(0x3B0B29F) & 1) != 0) {
                x19 = this;
                goto L_1FD0150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B29F) = 1;
            L_1FD0150:
            if (this.hasInitialised == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FD0200;
            }
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FD0160:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1FD0174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.engine;
            L_1FD0174:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FD033C;
            if (this.objectiveState == 2) goto L_1FD034C;
            if (this.objectiveState != 1) goto L_1FD0374;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FD0394;
            }
            if (MEM64(this.engine + 0x718) == 0) {
                x0 = MEM64(this.engine + 0x718);
                goto L_1FD0394;
            }
            t2 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldElapsedDays(MEM64(this.engine + 0x718));
            if (t2 <= this.elapsedGameDays) goto L_1FD01CC;
            this.elapsedGameDays = t2;
            Pixelfactor.IP.Engine.WorldBase.GrantFactionIncome(this);
            L_1FD01CC:
            t3 = UnityEngine.Time.get_time();
            if (t3 <= this.nextCheckObjectives) goto L_1FD0374;
            Pixelfactor.IP.Engine.WorldBase.UpdateActiveMissions(this);
            t4 = UnityEngine.Time.get_time();
            this.nextCheckObjectives = (t4 + this.CheckObjectivesCompleteInterval);
            goto L_1FD0374;
            L_1FD0200:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD0218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD0218:
            if (*(0x3B067FB) != 0) goto L_1FD0238;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD0238:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD024C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD024C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD0268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1FD0268:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FD033C;
            if (x20 == 0) {
                x0 = t5;
                goto L_1FD0394;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x480);
                goto L_1FD0294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x480);
            L_1FD0294:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1FD033C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FD02C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FD02C0:
            if (*(0x3B07B16) != 0) goto L_1FD02E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FD02E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD02F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD02F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FD0310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1FD0310:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1FD033C;
            if (MEM8(x20 + 0x708) == 0) goto L_1FD033C;
            Pixelfactor.IP.Engine.WorldBase.Init(this);
            this.hasInitialised = 1;
            L_1FD033C:
            return;
            L_1FD034C:
            t8 = UnityEngine.Time.get_time();
            if (t8 <= this.completionTime) goto L_1FD0374;
            t9 = INDIRECT_CALL(MEM64(this.LoadData + 0x268))(this, MEM64(this.LoadData + 0x270), x2, x3, x4, x5, x6, x7);
            L_1FD0374:
            goto MEM64(this.LoadData + 0x278); // indirect jump / switch
            L_1FD0394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) goto L_1FD03C0;
            t10 = __cxa_begin_catch(x0);
            __cxa_end_catch(t10);
            this.hasInitialised = 1;
            if (MEM64(t10) == 0) goto L_1FD0160;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = MEM64(t10);
            L_1FD03C0:
            this.hasInitialised = 1;
            t11 = _Unwind_Resume(x0);
            this.hasInitialised = 1;
            if (x20 != 0) goto L_1FD03DC;
            _Unwind_Resume(t11);
            L_1FD03DC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD03E8 Offset: 0x1FD03E8
        private void GrantFactionIncome()
        {
            if ((*(0x3B0B2A0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FD0450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2A0) = 1;
            L_1FD0450:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.engine == 0) goto L_1FD0564;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_1FD0564;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = 0x4c;
            L_1FD04AC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD0538;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1FD055C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x1A0);
                goto L_1FD04D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x1A0);
            L_1FD04D8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FD04AC;
            }
            if (this.nextCheckObjectives == 0) {
                x0 = t3;
                goto L_1FD0560;
            }
            if (MEM32(this.nextCheckObjectives + 0x48) < 1) {
                x0 = t3;
                goto L_1FD04AC;
            }
            if (this.FactionSpawnSettings > x24) {
                x0 = t3;
                goto L_1FD04AC;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(this, MEM32(this.nextCheckObjectives + 0x48), 6, 0, 0, 0, 0, 0);
            goto L_1FD04AC;
            L_1FD0538:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1FD0544:
            return;
            L_1FD055C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD057C;
            L_1FD057C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FD05B0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t4) == 0) goto L_1FD0544;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FD05B0:
            x20 = 0;
            goto L_1FD05BC;
            L_1FD05BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1FD05D4;
            _Unwind_Resume(x19);
            L_1FD05D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD05E0 Offset: 0x1FD05E0
        private void UpdateActiveMissions()
        {
            if ((*(0x3B0B2A1) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1FD06A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Mission>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Mission>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Mission>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Mission>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Mission>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Mission>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B2A1) = 1;
            x20 = 0x3b0b000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FD06A8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FD06C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FD06C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD0A60;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
                goto L_1FD06F4;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18));
            L_1FD06F4:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FD0A60;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Missions(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD0A60;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
                x20 = t1;
                goto L_1FD0744;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1FD072C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FD0754;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FD072C;
            }
            L_1FD0744:
            il2cpp_helper_0xB00148(x20);
            goto L_1FD0760;
            L_1FD0754:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FD0760:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1FD0A64;
            }
            x0 = t2;
            x20 = t2;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Mission>));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<Mission>.Add()));
            L_1FD079C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1FD07CC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FD07B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FD07DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FD07B4;
            }
            L_1FD07CC:
            il2cpp_helper_0xB00148(x20);
            goto L_1FD07E8;
            L_1FD07DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FD07E8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FD08F8;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1FD0828;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FD0810:
            if (MEM64(x10 - 0x8) == x1) goto L_1FD0838;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FD0810;
            }
            L_1FD0828:
            il2cpp_helper_0xB00148(x20);
            goto L_1FD0844;
            L_1FD0838:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FD0844:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t4;
                goto L_1FD0864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t4;
            L_1FD0864:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FD079C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FD088C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FD088C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FD0A58;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FD0A5C;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x9 = MEM64(x27);
                goto L_1FD08E0;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18)) + 0x20), x21);
            goto L_1FD079C;
            L_1FD08E0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_1FD079C;
            L_1FD08F8:
            x21 = 0;
            L_1FD08FC:
            if (x20 == 0) goto L_1FD0958;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FD0930;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FD0918:
            if (MEM64(x10 - 0x8) == x1) goto L_1FD0940;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FD0918;
            }
            L_1FD0930:
            il2cpp_helper_0xB00148(x20);
            goto L_1FD094C;
            L_1FD0940:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FD094C:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FD0958:
            if (x21 != 0) goto L_1FD0A68;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FD0970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FD0970:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FD0A60;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8) + 0x8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Mission>.Dispose()));
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Mission>.MoveNext()));
            L_1FD09B4:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FD0A04;
            }
            if (x20 == 0) {
                x0 = t8;
                goto L_1FD0A50;
            }
            t9 = UnityEngine.Component.get_gameObject(x20);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FD0A54;
            }
            t10 = UnityEngine.GameObject.get_activeSelf(t9);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FD09B4;
            }
            Pixelfactor.IP.Engine.Mission.UpdateObjectiveState(x20);
            x22 = (x22 + (MEM8(x20 + 0x54) ^ 1));
            goto L_1FD09B4;
            L_1FD0A04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1FD0A34;
            if (this.objectiveState != 1) goto L_1FD0A34;
            if (this.CompleteWhenNoObjectivesLeft == 0) goto L_1FD0A34;
            Pixelfactor.IP.Engine.WorldBase.OnScenarioCompleting(this, 1);
            L_1FD0A34:
            return;
            L_1FD0A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0A54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0A58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD0A68:
            il2cpp_helper_0xAF5570(x21);
            goto L_1FD0AF8;
            L_1FD0AF8:
            if (x1 != 1) goto L_1FD0B10;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x21 = MEM64(t11);
            goto L_1FD08FC;
            L_1FD0B10:
            local_0 = x0;
            if (x20 == 0) {
                x21 = 0;
                goto L_1FD0B74;
            }
            x21 = 0;
            L_1FD0B1C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FD0B4C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FD0B34:
            if (MEM64(x10 - 0x8) == x1) goto L_1FD0B5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FD0B34;
            }
            L_1FD0B4C:
            il2cpp_helper_0xB00148(x20);
            goto L_1FD0B68;
            L_1FD0B5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FD0B68:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FD0B74:
            if (x21 != 0) goto L_1FD0B80;
            _Unwind_Resume(x0);
            L_1FD0B80:
            il2cpp_helper_0xAF5570(x21);
            local_0 = x0;
            if (x20 != 0) goto L_1FD0B1C;
            goto L_1FD0B74;
        }

        // RVA: 0x1FCA760 Offset: 0x1FCA760
        private void OnScenarioCompleting(bool success)
        {
            this.scenarioSuccess = (success & 1);
            Pixelfactor.IP.Engine.WorldBase.set_ObjectiveState(this, 2);
            Pixelfactor.IP.Engine.WorldBase.SetPlayingScenario(this, 0);
            t1 = UnityEngine.Time.get_time();
            this.completionTime = (t1 + this.CompletionInterval);
            return;
        }

        // RVA: 0x1FCDD1C Offset: 0x1FCDD1C
        private void SetPlayingScenario(bool playing)
        {
            if ((*(0x3B0B2A2) & 1) != 0) {
                x1 = playing;
                x19 = this;
                x20 = playing;
                x21 = 0x3b0b000;
                goto L_1FCDD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2A2) = 1;
            x21 = 0x3b0b000;
            L_1FCDD50:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCDE0C;
            }
            MEM8(this.engine + 0x2F8) = (playing & 1);
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = (playing & 1);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FCDD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = (playing & 1);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FCDD88:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FCDDFC;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCDE0C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FCDE0C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x90);
                goto L_1FCDDC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t3 + 0x90);
            L_1FCDDC8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FCDDFC;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FCDE0C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FCDE0C;
            }
            if (MEM64(t5 + 0x90) == 0) {
                x0 = t5;
                goto L_1FCDE0C;
            }
            MEM8(MEM64(t5 + 0x90) + 0x18) = x21;
            L_1FCDDFC:
            return;
            L_1FCDE0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD0B98 Offset: 0x1FD0B98
        public Dictionary<int, DialogBase> get_DialogsById()
        {
            return this.dialogsById;
        }

        // RVA: 0x1FD0BA0 Offset: 0x1FD0BA0
        public virtual void OnPlayerUnitChanged(EngineASX engineASX, Unit oldUnit)
        {
            return;
        }

        // RVA: 0x1FD0BA4 Offset: 0x1FD0BA4
        public float get_TimeInitialized()
        {
            return this;
        }

        // RVA: 0x1FD0BAC Offset: 0x1FD0BAC
        public void set_TimeInitialized(float value)
        {
            this.timeInitialized = f0;
            return;
        }

        // RVA: 0x1FD0BB4 Offset: 0x1FD0BB4
        public float get_TimeSinceInitialization()
        {
            t1 = UnityEngine.Time.get_time();
            return x0;
        }

        // RVA: 0x1FC5D00 Offset: 0x1FC5D00
        public ScenarioOptions get_ScenarioOptions()
        {
            if ((*(0x3B0B2A3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC5D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2A3) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC5D34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Seeder;
                goto L_1FC5D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Seeder;
            L_1FC5D48:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1FC5DB0;
            }
            if (this.Seeder == 0) {
                x0 = 0;
                goto L_1FC5DBC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Seeder + 0x18);
                goto L_1FC5D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Seeder + 0x18);
            L_1FC5D80:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1FC5DB0;
            }
            if (this.Seeder == 0) {
                x0 = 0;
                goto L_1FC5DBC;
            }
            if (MEM64(this.Seeder + 0x18) == 0) {
                x0 = 0;
                goto L_1FC5DBC;
            }
            x0 = MEM64(MEM64(this.Seeder + 0x18) + 0x108);
            L_1FC5DB0:
            return x0;
            L_1FC5DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD0BD4 Offset: 0x1FD0BD4
        public Version get_CreatedVersion()
        {
            return this.createdVersion;
        }

        // RVA: 0x1FD0BDC Offset: 0x1FD0BDC
        public void set_CreatedVersion(Version value)
        {
            this.createdVersion = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x1FD0BE4 Offset: 0x1FD0BE4
        public bool get_CanEnterShipFromAnyDistance()
        {
            if ((*(0x3B0B2A4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FD0C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B2A4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FD0C18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD0C28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD0C28:
            if (*(0x3B07B16) != 0) goto L_1FD0C48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FD0C48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD0C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD0C5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD0CA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FD0CA4;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x298) == 0) goto L_1FD0C94;
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD0CA4;
            }
            x0 = (MEM8(t1 + 0x25) != 0 ? 1 : 0);
            goto L_1FD0C98;
            L_1FD0C94:
            x0 = 0;
            L_1FD0C98:
            return x0;
            L_1FD0CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD0CA8 Offset: 0x1FD0CA8
        public bool get_HasCheated()
        {
            return this.hasCheated;
        }

        // RVA: 0x1FD0CB0 Offset: 0x1FD0CB0
        public void set_HasCheated(bool value)
        {
            this.hasCheated = (value & 1);
            return;
        }

        // RVA: 0x1FD0CBC Offset: 0x1FD0CBC
        public DateTime GetScenarioStartDateTime()
        {
            local_8 = 0;
            System.DateTime.ctor((sp + 8), this.ScenarioDateYear, this.ScenarioDateMonth, this.ScenarioDateDay, this.ScenarioDateHour, this.ScenarioDateMinute, 0);
            return 0;
        }

        // RVA: 0x1FC2E30 Offset: 0x1FC2E30
        public void .ctor()
        {
            if ((*(0x3B0B2A5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.Dictionary<int, DialogBase>));
                goto L_1FC2EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, MessageTemplate>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogBase>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, MessageTemplate>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, DialogStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, DialogOption>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, DialogBase>));
            *(0x3B0B2A5) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<int, DialogBase>));
            L_1FC2EBC:
            this.ScenarioDateYear = 0x8bc;
            this.ShowQuickTractorButtonForIncompatible = 0x1010101;
            this.ScenarioDateDay = f0;
            this.minCombatDifficultyIndex = -1;
            this.FindInactiveUnits = 1;
            this.AITradePurchaseRequiresCredits = 1;
            this.AIRequisitionPointMultiplier = 0x3f800000;
            this.CheckObjectivesCompleteInterval = 0x40000000;
            this.MinTimeBeforeFactionSpawn = *(0x2B42EA0);
            this.CompletionInterval = 0x40a00000;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FC3030;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.dialogsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, DialogStage>));
            if (x0 == 0) goto L_1FC3030;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.dialogStagesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0xD0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, DialogOption>));
            if (x0 == 0) goto L_1FC3030;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.dialogOptionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0xD8), x0);
            MEM32((this + 0xD8) + 0x10) = 0x453b;
            MEM8((this + 0xD8) + 0x14) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, MessageTemplate>));
            if (x0 == 0) goto L_1FC3030;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.messageTemplatesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x108), x0);
            this.UseScenarioMusic = 1;
            this.RespawnCredits = 0x2710;
            this.StartAsPilotIfPossible = 0x101;
            this.<LastRealTimeStateChanged>k__BackingField = -0x10000000000001;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FC3030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD0CEC Offset: 0x1FD0CEC
        private static void .cctor()
        {
            if ((*(0x3B0B2A6) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Mission>));
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1FD0D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Mission>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B2A6) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Mission>));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FD0D3C:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = 0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), 0);
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1FD0D98;
            System.Collections.Generic.List<object>.ctor(x0, 3);
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x8), x0); // tail call
            return;
            L_1FD0D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
