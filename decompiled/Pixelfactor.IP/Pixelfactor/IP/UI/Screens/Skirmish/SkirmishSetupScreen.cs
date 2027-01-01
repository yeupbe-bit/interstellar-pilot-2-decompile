// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 502
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public class SkirmishSetupScreen : ScreenBase
    {
        // ---- Fields ----
        public Button ManageVariantsButton; // 0xA8
        public Button RandomizeAllButton; // 0xB0
        public Button RandomizeSelectedTeamButton; // 0xB8
        public const int DefaultShipSelectionSetCount = 9;
        public Button CopyTeamButton; // 0xC0
        public Button PasteTeamButton; // 0xC8
        public Button PasteToAllButton; // 0xD0
        public Button ClearAllButton; // 0xD8
        public Button ClearSelectedTeamButton; // 0xE0
        public SkirmishTeam EditedTeam; // 0xE8
        public Button EditTeamButton; // 0xF0
        private int lastDefaultShipSelectionSet; // 0xF8
        public Button PlayButton; // 0x100
        public Text SelectedTeamLabel; // 0x108
        public SkirmishTeamShipLabelList SelectedTeamShipList; // 0x110
        public Button SetDefaultButton; // 0x118
        public Sector SpecificSceneToLoad; // 0x120
        public SkirmishTeamList TeamList; // 0x128
        public Toggle RandomShipComponentsToggle; // 0x130
        public Toggle TeamColoursToggle; // 0x138
        public Toggle IncludeCustomVariantsToggle; // 0x140
        private SkirmishTeam copiedTeam; // 0x148
        private List<CustomUnitVariant> loadedCustomVariants; // 0x150
        private bool variantsInvalidated; // 0x158
        public float MinRandomCombatRating; // 0x15C
        public float MaxRandomCombatRating; // 0x160
        public float RandomCombatRatingPower; // 0x164
        public float RandomTeamCountPower; // 0x168

        // ---- Methods ----

        // RVA: 0x21B2560 Offset: 0x21B2560
        public bool get_HasSelectedAnyShips()
        {
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CountFriendlyShips(this);
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CountHostileShips(this);
            return ((t2 + t1) > 0 ? 1 : 0);
        }

        // RVA: 0x21B28AC Offset: 0x21B28AC
        public static void PlayRandomSkirmish()
        {
            if ((*(0x3B0C317) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B28E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SkirmishScenarioParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C317) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B28E8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21B28F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21B28F8:
            if (*(0x3B07B16) != 0) goto L_21B2918;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21B2918:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21B292C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21B292C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21B296C;
            }
            t1 = Pixelfactor.IP.Engine.GameController.GetInstantActionsShipSets(MEM64(MEM64(x0 + 0xB8) + 0x8));
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B296C;
            }
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PlaySkirmish(MEM64(t2 + 0x18), 0, 0); // tail call
            return;
            L_21B296C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B2970 Offset: 0x21B2970
        public static void PlaySkirmish(IEnumerable<SkirmishTeamParams> teams, Sector scene, bool randomShipComponents = False)
        {
            if ((*(0x3B0C318) & 1) != 0) {
                x1 = scene;
                x19 = randomShipComponents;
                x2 = randomShipComponents;
                x21 = scene;
                x22 = teams;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData));
                goto L_21B29D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishTeamParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData));
            *(0x3B0C318) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData));
            L_21B29D8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21B2B38;
            Pixelfactor.IP.Engine.SkirmishScenarioData.ctor(x0);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            t1 = System.Linq.Enumerable.ToList<object>(teams);
            MEM64(x0 + 0x40) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B2A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B2A3C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_21B2A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_21B2A5C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21B2A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21B2A70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B2B38;
            MEM64(x20 + 0x18) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x388);
            IL2CPP_WRITE_BARRIER((x20 + 0x18), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x388));
            if (scene != 0) goto L_21B2AF4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21B2AA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21B2AA0:
            if (MEM8(x22 + 0xB16) != 0) goto L_21B2ABC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21B2ABC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21B2AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21B2AD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B2B38;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x220));
            x21 = t2;
            L_21B2AF4:
            MEM64(x20 + 0x38) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x21);
            MEM8(x20 + 0x48) = (randomShipComponents & 1);
            t3 = UnityEngine.Random.Range(0, 0x7fffffff);
            MEM32(x20 + 0x30) = t3;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PlaySkirmish(x20); // tail call
            return;
            L_21B2B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B2B3C Offset: 0x21B2B3C
        public static void PlaySkirmish(SkirmishScenarioData scenarioData)
        {
            if ((*(0x3B0C319) & 1) != 0) {
                x19 = scenarioData;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B2B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C319) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B2B70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21B2B80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21B2B80:
            if (*(0x3B07B16) != 0) goto L_21B2BA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21B2BA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B2BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B2BB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B2BDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                goto L_21B2BDC;
            }
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), scenarioData); // tail call
            L_21B2BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B2BE0 Offset: 0x21B2BE0
        public void SetDefaultShipSelection()
        {
        }

        // RVA: 0x21B2D8C Offset: 0x21B2D8C
        public SkirmishTeam GetTeamFromSkirmishParams(SkirmishTeamParams s, int teamIndex)
        {
            if ((*(0x3B0C31A) & 1) != 0) {
                x0 = this;
                x19 = teamIndex;
                x2 = teamIndex;
                x20 = s;
                goto L_21B2E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeamParamsItem, SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<GetTeamFromSkirmishParams>b__30_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<GetTeamFromSkirmishParams>b__30_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            *(0x3B0C31A) = 1;
            L_21B2E14:
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CreateSkirmishTeam(x0, teamIndex);
            if (s == 0) {
                x0 = t1;
                goto L_21B2F9C;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x19 = t1;
                x20 = MEM64(s + 0x10);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                goto L_21B2E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x19 = t1;
            x20 = MEM64(s + 0x10);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            L_21B2E44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21B2EAC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishTeamParamsItem, bool>));
                goto L_21B2E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            L_21B2E68:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B2F9C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<GetTeamFromSkirmishParams>b__30_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21B2EAC:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_21B2EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_21B2EE0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21B2F4C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
                goto L_21B2F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
            x8 = MEM64(x23);
            L_21B2F08:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B2F9C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<GetTeamFromSkirmishParams>b__30_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21B2F4C:
            t3 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            if (x19 == 0) {
                x0 = t4;
                goto L_21B2F9C;
            }
            MEM64(x19 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t4);
            return x19;
            L_21B2F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3058 Offset: 0x21B3058
        public void SetTeamShips(int teamIndex, IEnumerable<SkirmishShipItem> ships)
        {
            if ((*(0x3B0C31B) & 1) != 0) {
                x0 = this;
                x1 = teamIndex;
                x19 = this;
                x2 = ships;
                x20 = ships;
                x21 = teamIndex;
                goto L_21B30A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            *(0x3B0C31B) = 1;
            L_21B30A8:
            if (this.TeamList == 0) goto L_21B310C;
            if (MEM64(this.TeamList + 0x40) == 0) {
                x0 = MEM64(this.TeamList + 0x40);
                goto L_21B310C;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this.TeamList + 0x40), teamIndex);
            t2 = System.Linq.Enumerable.ToList<object>(ships);
            if (t1 == 0) {
                x0 = t2;
                goto L_21B310C;
            }
            MEM64(t1 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((t1 + 0x10), t2);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetPlayerShipToFirstShip(this); // tail call
            return;
            L_21B310C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B34A0 Offset: 0x21B34A0
        public List<SkirmishShipItem> GetTeamShips(int teamIndex)
        {
            if ((*(0x3B0C31C) & 1) != 0) {
                x0 = this;
                x1 = teamIndex;
                x19 = teamIndex;
                x20 = this;
                goto L_21B34DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            *(0x3B0C31C) = 1;
            L_21B34DC:
            if (this.TeamList == 0) goto L_21B3514;
            if (MEM64(this.TeamList + 0x40) == 0) {
                x0 = MEM64(this.TeamList + 0x40);
                goto L_21B3514;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this.TeamList + 0x40), teamIndex);
            if (t1 == 0) {
                x0 = t1;
                goto L_21B3514;
            }
            return MEM64(t1 + 0x10);
            L_21B3514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3518 Offset: 0x21B3518
        public void Play()
        {
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SaveShipSelectionToPrefs(this);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PlaySkirmish(this); // tail call
            return;
        }

        // RVA: 0x21B3794 Offset: 0x21B3794
        public void PlaySkirmish()
        {
            if ((*(0x3B0C31D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B3800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Color>.get_Item()));
            *(0x3B0C31D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B3800:
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetTeamParams(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = t1;
                goto L_21B3820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = t1;
            L_21B3820:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_21B3840;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_21B3840:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B3854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B3854:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B3990;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) = 6;
            if (x21 == 0) goto L_21B3990;
            if (MEM32(x21 + 0x18) < 1) goto L_21B395C;
            x22 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Item()));
            x26 = &slot(methodof(System.Collections.Generic.List<Color>.get_Item()));
            x27 = 1;
            L_21B3890:
            if (this.TeamColoursToggle == 0) goto L_21B3990;
            t2 = System.Collections.Generic.List<object>.get_Item(x21, x22);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x23 = t2;
                x28 = MEM8(this.TeamColoursToggle + 0x118);
                goto L_21B38C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x23 = t2;
            x28 = MEM8(this.TeamColoursToggle + 0x118);
            L_21B38C4:
            if (MEM8(x24 + 0xB16) != 0) goto L_21B38D8;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x27;
            L_21B38D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B38EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B38EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B3990;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B3990;
            if (x28 == 0) {
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_21B3930;
            }
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B3990;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x20);
                goto L_21B3990;
            }
            t3 = System.Collections.Generic.List<Color>.get_Item(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x20), x22);
            if (x23 == 0) {
                x0 = t3;
                goto L_21B3990;
            }
            MEM64(x23 + 0x18) = f0;
            MEM64(x23 + 0x20) = f1;
            MEM64(x23 + 0x20) = f2;
            MEM64(x23 + 0x28) = f3;
            x0 = t3;
            goto L_21B394C;
            L_21B3930:
            if (MEM64(x8 + 0x98) == 0) goto L_21B3990;
            local_0 = MEM64(MEM64(x8 + 0x98) + 0x18);
            if (x23 == 0) goto L_21B3990;
            MEM64(x23 + 0x18) = MEM64(MEM64(x8 + 0x98) + 0x18);
            L_21B394C:
            if ((x22 + 1) < MEM32(x21 + 0x18)) {
                x22 = (x22 + 1);
                goto L_21B3890;
            }
            L_21B395C:
            if (this.RandomShipComponentsToggle == 0) goto L_21B3990;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PlaySkirmish(x21, this.SpecificSceneToLoad, MEM8(this.RandomShipComponentsToggle + 0x118)); // tail call
            return;
            L_21B3990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3A68 Offset: 0x21B3A68
        public bool get_RandomShipComponents()
        {
            if (this.RandomShipComponentsToggle == 0) {
                x0 = this;
                goto L_21B3A80;
            }
            return MEM8(this.RandomShipComponentsToggle + 0x118);
            L_21B3A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3A84 Offset: 0x21B3A84
        public void set_RandomShipComponents(bool value)
        {
            if (this.RandomShipComponentsToggle == 0) {
                x0 = this.RandomShipComponentsToggle;
                x1 = value;
                goto L_21B3AA0;
            }
            UnityEngine.UI.Toggle.set_isOn(this.RandomShipComponentsToggle, (value & 1)); // tail call
            return;
            L_21B3AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3994 Offset: 0x21B3994
        public List<SkirmishTeamParams> GetTeamParams()
        {
            if ((*(0x3B0C31E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B39F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeam, SkirmishTeamParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishTeamParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeam, SkirmishTeamParams>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<GetTeamParams>b__38_0()));
            *(0x3B0C31E) = 1;
            L_21B39F4:
            if (this.TeamList == 0) goto L_21B3A64;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeam, SkirmishTeamParams>));
            if (x0 == 0) goto L_21B3A64;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<GetTeamParams>b__38_0()));
            System.Linq.Enumerable.Select<object, object>(MEM64(this.TeamList + 0x40), x0);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_21B3A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3AA4 Offset: 0x21B3AA4
        public SkirmishTeamParamsItem GetTeamsParamItem(SkirmishShipItem skirmishShipItem)
        {
            if ((*(0x3B0C31F) & 1) != 0) {
                x1 = skirmishShipItem;
                x19 = skirmishShipItem;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
                goto L_21B3AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            *(0x3B0C31F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParamsItem));
            L_21B3AD8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B3B24;
            Pixelfactor.IP.Engine.SkirmishTeamParamsItem.ctor(x0);
            if (skirmishShipItem == 0) goto L_21B3B24;
            MEM64(x0 + 0x18) = MEM64(skirmishShipItem + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(skirmishShipItem + 0x18));
            MEM64(x0 + 0x10) = MEM64(skirmishShipItem + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(skirmishShipItem + 0x10));
            return x0;
            L_21B3B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B2594 Offset: 0x21B2594
        public int CountFriendlyShips()
        {
            if ((*(0x3B0C320) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B2618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeam, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SkirmishTeam>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeam, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeam, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<CountFriendlyShips>b__40_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<CountFriendlyShips>b__40_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            *(0x3B0C320) = 1;
            L_21B2618:
            if (this.TeamList == 0) goto L_21B2774;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x19 = MEM64(this.TeamList + 0x40);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                goto L_21B2640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x19 = MEM64(this.TeamList + 0x40);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            L_21B2640:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_21B26A8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SkirmishTeam, bool>));
                goto L_21B2664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<SkirmishTeam, bool>));
            L_21B2664:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21B2774;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<CountFriendlyShips>b__40_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_21B26A8:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x22);
                goto L_21B26DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            x8 = MEM64(x22);
            L_21B26DC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_21B2748;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SkirmishTeam, int>));
                goto L_21B2704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<SkirmishTeam, int>));
            x8 = MEM64(x22);
            L_21B2704:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21B2774;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<CountFriendlyShips>b__40_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_21B2748:
            System.Linq.Enumerable.Select<object, int>(x19, x20);
            return System.Linq.Enumerable.Sum(x0); // tail call
            L_21B2774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B2778 Offset: 0x21B2778
        public int CountHostileShips()
        {
            if ((*(0x3B0C321) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B27D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeam, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeam, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<CountHostileShips>b__41_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            *(0x3B0C321) = 1;
            L_21B27D8:
            if (this.TeamList == 0) goto L_21B28A8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x20 = MEM64(this.TeamList + 0x40);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                goto L_21B2800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x20 = MEM64(this.TeamList + 0x40);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            L_21B2800:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_21B2868;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishTeam, int>));
                goto L_21B2824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SkirmishTeam, int>));
            L_21B2824:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B28A8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<CountHostileShips>b__41_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_21B2868:
            t1 = System.Linq.Enumerable.Select<object, int>(x20, x21);
            t2 = System.Linq.Enumerable.Sum(t1);
            t3 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CountFriendlyShips(this);
            return (t2 - t3);
            L_21B28A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3B28 Offset: 0x21B3B28
        public UnitClass GetShipUnitClass(int teamIndex, int shipIndex)
        {
            if ((*(0x3B0C322) & 1) != 0) {
                x0 = this;
                x1 = teamIndex;
                x19 = shipIndex;
                x2 = shipIndex;
                x20 = teamIndex;
                x21 = this;
                goto L_21B3B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            *(0x3B0C322) = 1;
            L_21B3B90:
            if (this.TeamList == 0) goto L_21B3C0C;
            if (MEM64(this.TeamList + 0x40) == 0) {
                x0 = MEM64(this.TeamList + 0x40);
                goto L_21B3C0C;
            }
            if (MEM32(MEM64(this.TeamList + 0x40) + 0x18) <= teamIndex) goto L_21B3BF8;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this.TeamList + 0x40), teamIndex);
            if (t1 == 0) {
                x0 = t1;
                goto L_21B3C0C;
            }
            if (MEM64(t1 + 0x10) == 0) {
                x0 = MEM64(t1 + 0x10);
                goto L_21B3C0C;
            }
            if (MEM32(MEM64(t1 + 0x10) + 0x18) <= shipIndex) goto L_21B3BF8;
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(t1 + 0x10), shipIndex);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B3C0C;
            }
            x0 = MEM64(t2 + 0x10);
            goto L_21B3BFC;
            L_21B3BF8:
            x0 = 0;
            L_21B3BFC:
            return x0;
            L_21B3C0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3C10 Offset: 0x21B3C10
        public string GetShipCustomVariantFullName(int teamIndex, int shipIndex)
        {
            if ((*(0x3B0C323) & 1) != 0) {
                x0 = this;
                x1 = teamIndex;
                x19 = shipIndex;
                x2 = shipIndex;
                x20 = teamIndex;
                x21 = this;
                goto L_21B3C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            *(0x3B0C323) = 1;
            L_21B3C78:
            if (this.TeamList == 0) goto L_21B3D2C;
            if (MEM64(this.TeamList + 0x40) == 0) {
                x0 = MEM64(this.TeamList + 0x40);
                goto L_21B3D2C;
            }
            if (MEM32(MEM64(this.TeamList + 0x40) + 0x18) <= teamIndex) goto L_21B3D18;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this.TeamList + 0x40), teamIndex);
            if (t1 == 0) {
                x0 = t1;
                goto L_21B3D2C;
            }
            if (MEM64(t1 + 0x10) == 0) {
                x0 = MEM64(t1 + 0x10);
                goto L_21B3D2C;
            }
            if (MEM32(MEM64(t1 + 0x10) + 0x18) <= shipIndex) goto L_21B3D18;
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(t1 + 0x10), shipIndex);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B3D2C;
            }
            if (MEM64(t2 + 0x18) == 0) goto L_21B3D18;
            if (MEM64(t1 + 0x10) == 0) {
                x0 = MEM64(t1 + 0x10);
                goto L_21B3D2C;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(t1 + 0x10), shipIndex);
            if (t3 == 0) {
                x0 = t3;
                goto L_21B3D2C;
            }
            if (MEM64(t3 + 0x18) == 0) {
                x0 = MEM64(t3 + 0x18);
                goto L_21B3D2C;
            }
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(MEM64(t3 + 0x18)); // tail call
            L_21B3D18:
            return 0;
            L_21B3D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3530 Offset: 0x21B3530
        public void SaveShipSelectionToPrefs()
        {
            if ((*(0x3B0C324) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B35A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("{0}_{1}" /* string literal */);
            *(0x3B0C324) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B35A8:
            x0 = MEM64(x20);
            x21 = 0;
            x26 = &slot(typeof(string));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0x3b07000;
            L_21B35CC:
            if (MEM32(x0 + 0xE0) != 0) goto L_21B35D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21B35D8:
            if (MEM8(x28 + 0xB16) != 0) goto L_21B35F0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0xB16) = 1;
            L_21B35F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B3604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B3604:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B3790;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B3790;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B3790;
            if (x21 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x18)) goto L_21B3768;
            x22 = 0;
            L_21B3630:
            if (MEM32(x0 + 0xE0) != 0) goto L_21B363C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21B363C:
            if (MEM8(x28 + 0xB16) != 0) goto L_21B3654;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0xB16) = 1;
            L_21B3654:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B3668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B3668:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B3790;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B3790;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B3790;
            if (x22 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x1C)) goto L_21B3760;
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetShipKey(x0, x21, x22);
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetShipUnitClass(this, x21, x22);
            t3 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetShipCustomVariantFullName(this, x21, x22);
            if (t3 != 0) {
                x23 = t1;
                x24 = t3;
                x25 = t2;
                goto L_21B36D8;
            }
            x23 = t1;
            x24 = MEM64(MEM64(MEM64(x26) + 0xB8));
            x25 = t2;
            L_21B36D8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_21B36E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_21B36E8:
            t4 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t4 & 1) == 0) goto L_21B373C;
            if (x25 == 0) {
                x0 = t4;
                goto L_21B3790;
            }
            local_c = MEM32(x25 + 0xC4);
            il2cpp_helper_0xB0EA88(typeof(int));
            t5 = System.String.Format(local_b0, x0, x24);
            x1 = t5;
            goto L_21B3748;
            L_21B373C:
            x1 = MEM64(MEM64(MEM64(x26) + 0xB8));
            L_21B3748:
            UnityEngine.PlayerPrefs.SetString(x23, x1);
            x0 = MEM64(x20);
            x22 = (x22 + 1);
            goto L_21B3630;
            L_21B3760:
            x21 = (x21 + 1);
            goto L_21B35CC;
            L_21B3768:
            UnityEngine.PlayerPrefs.Save();
            return;
            L_21B3790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3DD0 Offset: 0x21B3DD0
        public void LoadShipSelection()
        {
            local_10 = this;
            if ((*(0x3B0C325) & 1) != 0) goto L_21B3F00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariant, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.ClearActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_0.<LoadShipSelection>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_1.<LoadShipSelection>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_1));
            IL2CPP_RUNTIME_CLASS_INIT("_" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("PlayerPrefs references unit with id \"{0}\" which is unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C325) = 1;
            L_21B3F00:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B43F8;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(this.TeamList);
            x19 = &slot("_" /* string literal */);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = 0;
            x22 = 0x3b07000;
            x28 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_0));
            L_21B3F44:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21B3F54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21B3F54:
            if (MEM8(x22 + 0xB16) != 0) goto L_21B3F6C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            L_21B3F6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B3F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B3F80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B43F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B43F8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B43F8;
            if (x21 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x18)) goto L_21B43C4;
            if (this.TeamList == 0) goto L_21B43F8;
            if (MEM64(this.TeamList + 0x40) == 0) goto L_21B43F8;
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CreateSkirmishTeam(x0, MEM32(MEM64(this.TeamList + 0x40) + 0x18));
            local_8 = t1;
            x23 = 0;
            L_21B3FCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21B3FDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21B3FDC:
            if (MEM8(x22 + 0xB16) != 0) goto L_21B3FF4;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            L_21B3FF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B4008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B4008:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B43F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B43F8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B43F8;
            if (x23 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x1C)) goto L_21B439C;
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetShipKey(x0, x21, x23);
            t3 = UnityEngine.PlayerPrefs.GetString(t2, local_b0);
            t4 = System.String.IsNullOrWhiteSpace(t3);
            if ((t4 & 1) != 0) goto L_21B4394;
            if (t3 == 0) {
                x0 = t4;
                goto L_21B43F8;
            }
            t5 = System.String.Split(t3, MEM64(x19), 0);
            if (t5 == 0) {
                x0 = t5;
                goto L_21B43F8;
            }
            if (((MEM32(t5 + 0x18) >> 31) & 1) != 0) goto L_21B4394;
            if (MEM32(t5 + 0x18) == 0) {
                x0 = t5;
                goto L_21B43FC;
            }
            t6 = System.String.IsNullOrWhiteSpace(MEM64(t5 + 0x20));
            if ((t6 & 1) != 0) goto L_21B4394;
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_21B43F8;
            System.Object.ctor(x0);
            t7 = System.Int32.TryParse(MEM64(t5 + 0x20), (x0 + 0x10));
            if ((t7 & 1) == 0) {
                x25 = (x0 + 0x10);
                goto L_21B4394;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x24 = t5;
                x25 = (x0 + 0x10);
                x26 = x0;
                goto L_21B40D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x24 = t5;
            x25 = (x0 + 0x10);
            x26 = x0;
            L_21B40D8:
            if (MEM8(x22 + 0xB16) != 0) goto L_21B40F0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            L_21B40F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B4104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B4104:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B43F8;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_21B43F8;
            System.Func<object, bool>.ctor(x0, x26, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_0.<LoadShipSelection>b__0()));
            t8 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = x28;
                x26 = t8;
                goto L_21B4180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = x28;
            x26 = t8;
            L_21B4180:
            t9 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t9 & 1) == 0) {
                x28 = x19;
                goto L_21B42D4;
            }
            t10 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.FromUnitClass(x26, 0);
            if (MEM32(x24 + 0x18) < 2) {
                x0 = t10;
                x19 = &slot("_" /* string literal */);
                x25 = t10;
                x28 = x19;
                goto L_21B4274;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_1));
            if (x0 == 0) goto L_21B43F8;
            System.Object.ctor(x0);
            if (MEM32(x24 + 0x18) <= 1) goto L_21B43FC;
            MEM64(x0 + 0x10) = MEM64(x24 + 0x28);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(x24 + 0x28));
            t11 = System.String.IsNullOrWhiteSpace(MEM64((x0 + 0x10)));
            if ((t11 & 1) != 0) {
                x0 = t11;
                x19 = &slot("_" /* string literal */);
                x25 = t10;
                x28 = x19;
                goto L_21B4274;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CustomUnitVariant, bool>));
            if (x0 == 0) goto L_21B43F8;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass45_1.<LoadShipSelection>b__1()));
            t12 = System.Linq.Enumerable.FirstOrDefault<object>(this.loadedCustomVariants, x0);
            if (t12 == 0) {
                x0 = t12;
                x19 = &slot("_" /* string literal */);
                x25 = t10;
                x28 = x19;
                goto L_21B4274;
            }
            if (t10 == 0) {
                x0 = t12;
                goto L_21B43F8;
            }
            MEM64(t10 + 0x18) = t12;
            IL2CPP_WRITE_BARRIER((t10 + 0x18), t12);
            x19 = &slot("_" /* string literal */);
            x25 = t10;
            x28 = x19;
            L_21B4274:
            if (t1 == 0) goto L_21B43F8;
            if (MEM64(t1 + 0x10) == 0) {
                x0 = MEM64(t1 + 0x10);
                goto L_21B43F8;
            }
            MEM32(MEM64(t1 + 0x10) + 0x1C) = (MEM32(MEM64(t1 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(t1 + 0x10) + 0x10) == 0) {
                x0 = MEM64(t1 + 0x10);
                goto L_21B43F8;
            }
            if (MEM64(MEM64(t1 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(t1 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(t1 + 0x10);
                x9 = methodof(System.Collections.Generic.List<SkirmishShipItem>.Add());
                goto L_21B4380;
            }
            MEM32(MEM64(t1 + 0x10) + 0x18) = (MEM64(MEM64(t1 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(t1 + 0x10) + 0x10) + MEM64(MEM64(t1 + 0x10) + 0x18)) + 0x20) = x25;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(t1 + 0x10) + 0x10) + MEM64(MEM64(t1 + 0x10) + 0x18)) + 0x20), x25);
            goto L_21B4394;
            L_21B42D4:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            local_1c = MEM32(x25);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (x0 == 0) goto L_21B43F8;
            if (x0 == 0) {
                x19 = &slot("_" /* string literal */);
                x24 = x0;
                x25 = x0;
                goto L_21B4330;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_21B4400;
            x19 = &slot("_" /* string literal */);
            x24 = x0;
            x25 = x0;
            L_21B4330:
            if (MEM32(x24 + 0x18) == 0) goto L_21B43FC;
            MEM64(x24 + 0x20) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x20), x25);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_21B4360;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_21B4360:
            UnityEngine.Debug.LogWarningFormat(this, "PlayerPrefs references unit with id \"{0}\" which is unknown" /* string literal */, x24);
            goto L_21B4394;
            L_21B4380:
            System.Collections.Generic.List<object>.AddWithResize(x0, x25);
            L_21B4394:
            x23 = (x23 + 1);
            goto L_21B3FCC;
            L_21B439C:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B43F8;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(this.TeamList, t1);
            x21 = (x21 + 1);
            goto L_21B3F44;
            L_21B43C4:
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.FillTeamsToCapacity(x19);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetPlayerShipToFirstShip(x19);
            return;
            L_21B43F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B43FC:
            il2cpp_helper_0xB0EBC8(x0);
            L_21B4400:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21B44A0 Offset: 0x21B44A0
        private void FillTeamsToCapacity()
        {
            if ((*(0x3B0C326) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B44F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            *(0x3B0C326) = 1;
            L_21B44F8:
            if (this.TeamList == 0) goto L_21B45CC;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = 0;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.Add()));
            x23 = 0x3b07000;
            x24 = 1;
            x8 = this.TeamList;
            L_21B451C:
            if (MEM64(x8 + 0x40) == 0) goto L_21B45CC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x25 = MEM32(MEM64(x8 + 0x40) + 0x18);
                goto L_21B4538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x25 = MEM32(MEM64(x8 + 0x40) + 0x18);
            L_21B4538:
            if (MEM8(x23 + 0xB16) != 0) goto L_21B454C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0xB16) = x24;
            L_21B454C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B4560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B4560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B45CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B45CC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B45CC;
            if (x21 > 0x13) goto L_21B45D0;
            if (x25 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x18)) goto L_21B45D0;
            if (this.TeamList == 0) goto L_21B45CC;
            if (MEM64(this.TeamList + 0x40) == 0) goto L_21B45CC;
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CreateSkirmishTeam(x0, MEM32(MEM64(this.TeamList + 0x40) + 0x18));
            if (this.TeamList == 0) {
                x0 = t1;
                goto L_21B45CC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(this.TeamList, t1);
            if (this.TeamList != 0) {
                x21 = (x21 + 1);
                x8 = this.TeamList;
                goto L_21B451C;
            }
            L_21B45CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B45D0:
            return;
        }

        // RVA: 0x21B3110 Offset: 0x21B3110
        public void SetPlayerShipToFirstShip()
        {
            if ((*(0x3B0C327) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21B31F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishShipItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishShipItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishShipItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT("Setting player ship to true" /* string literal */);
            *(0x3B0C327) = 1;
            x20 = 0x3b0c000;
            L_21B31F8:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.TeamList == 0) goto L_21B341C;
            if (MEM64(this.TeamList + 0x40) == 0) {
                x0 = MEM64(this.TeamList + 0x40);
                goto L_21B341C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.TeamList + 0x40));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Item()));
            x22 = &slot(methodof(System.Collections.Generic.List<SkirmishTeam>.get_Item()));
            x23 = &slot("Setting player ship to true" /* string literal */);
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<SkirmishShipItem>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<SkirmishShipItem>.GetEnumerator()));
            L_21B3284:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21B331C;
            }
            if (local_28 == 0) {
                x0 = t2;
                goto L_21B340C;
            }
            if (MEM64(local_28 + 0x10) == 0) {
                x0 = MEM64(local_28 + 0x10);
                goto L_21B3410;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_28 + 0x10));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            L_21B32C0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21B32E0;
            }
            if (local_28 == 0) {
                x0 = t4;
                goto L_21B32F8;
            }
            MEM8(local_28 + 0x20) = 0;
            x0 = t4;
            goto L_21B32C0;
            L_21B32E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x20 = 0;
                goto L_21B3284;
            }
            x20 = 0;
            goto L_21B3414;
            L_21B32F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21B340C;
            L_21B331C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_21B3328:
            if (this.TeamList == 0) goto L_21B341C;
            if (MEM64(this.TeamList + 0x40) == 0) goto L_21B341C;
            if (MEM32(MEM64(this.TeamList + 0x40) + 0x18) <= 0) goto L_21B33C8;
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(this.TeamList + 0x40), 0);
            if (t5 == 0) {
                x0 = t5;
                goto L_21B341C;
            }
            if (MEM64(t5 + 0x10) == 0) {
                x0 = t5;
                goto L_21B341C;
            }
            if (MEM32(MEM64(t5 + 0x10) + 0x18) < 1) goto L_21B33C8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21B337C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21B337C:
            UnityEngine.Debug.Log(MEM64(x23));
            if (this.TeamList == 0) goto L_21B341C;
            if (MEM64(this.TeamList + 0x40) == 0) {
                x0 = MEM64(this.TeamList + 0x40);
                goto L_21B341C;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(this.TeamList + 0x40), 0);
            if (t6 == 0) {
                x0 = t6;
                goto L_21B341C;
            }
            if (MEM64(t6 + 0x10) == 0) {
                x0 = MEM64(t6 + 0x10);
                goto L_21B341C;
            }
            t7 = System.Collections.Generic.List<object>.get_Item(MEM64(t6 + 0x10), 0);
            if (t7 == 0) {
                x0 = t7;
                goto L_21B341C;
            }
            MEM8(t7 + 0x20) = 1;
            L_21B33C8:
            return;
            L_21B340C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B3410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B3414:
            il2cpp_helper_0xAF5570(x20);
            L_21B341C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21B343C;
            L_21B343C:
            local_10 = x0;
            if (x1 != 1) goto L_21B3470;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t8) == 0) goto L_21B3328;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_21B3470:
            x20 = 0;
            goto L_21B347C;
            L_21B347C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x20 != 0) goto L_21B3494;
            _Unwind_Resume(x0);
            L_21B3494:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21B45E4 Offset: 0x21B45E4
        public bool get_IncludeCustomVariants()
        {
            if (this.IncludeCustomVariantsToggle == 0) {
                x0 = this;
                goto L_21B45FC;
            }
            return MEM8(this.IncludeCustomVariantsToggle + 0x118);
            L_21B45FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B4600 Offset: 0x21B4600
        protected override void awake()
        {
            if ((*(0x3B0C328) & 1) != 0) {
                x19 = this;
                goto L_21B46A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ClearAllTeams()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ClearSelectedTeamClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CopyTeam()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.EditTeam()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PasteTeamToAll()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PasteTeam()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RandomizeAllButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RandomizeSelectedTeamButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetDefaults()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<awake>b__50_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C328) = 1;
            L_21B46A8:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.SetDefaultButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetDefaults()));
            if (MEM64(this.SetDefaultButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetDefaultButton + 0xF8), x0);
            if (this.EditTeamButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.EditTeam()));
            if (MEM64(this.EditTeamButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditTeamButton + 0xF8), x0);
            if (this.ClearAllButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ClearAllTeams()));
            if (MEM64(this.ClearAllButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearAllButton + 0xF8), x0);
            if (this.ClearSelectedTeamButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ClearSelectedTeamClick()));
            if (MEM64(this.ClearSelectedTeamButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearSelectedTeamButton + 0xF8), x0);
            if (this.RandomShipComponentsToggle == 0) {
                x0 = this.RandomShipComponentsToggle;
                goto L_21B49AC;
            }
            UnityEngine.UI.Toggle.set_isOn(this.RandomShipComponentsToggle, MEM8(this.RandomShipComponentsToggle + 0x118));
            if (this.CopyTeamButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CopyTeam()));
            if (MEM64(this.CopyTeamButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CopyTeamButton + 0xF8), x0);
            if (this.PasteTeamButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PasteTeam()));
            if (MEM64(this.PasteTeamButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PasteTeamButton + 0xF8), x0);
            if (this.PasteToAllButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PasteTeamToAll()));
            if (MEM64(this.PasteToAllButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PasteToAllButton + 0xF8), x0);
            if (this.RandomizeAllButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RandomizeAllButtonClick()));
            if (MEM64(this.RandomizeAllButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RandomizeAllButton + 0xF8), x0);
            if (this.RandomizeSelectedTeamButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RandomizeSelectedTeamButtonClick()));
            if (MEM64(this.RandomizeSelectedTeamButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RandomizeSelectedTeamButton + 0xF8), x0);
            if (this.ManageVariantsButton == 0) goto L_21B49AC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B49AC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<awake>b__50_0()));
            if (MEM64(this.ManageVariantsButton + 0xF8) == 0) goto L_21B49AC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ManageVariantsButton + 0xF8), x0); // tail call
            return;
            L_21B49AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B49B0 Offset: 0x21B49B0
        protected override void start()
        {
            if ((*(0x3B0C329) & 1) != 0) {
                x19 = this;
                goto L_21B4A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<SkirmishTeam>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.TeamList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.TryPlay()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C329) = 1;
            L_21B4A10:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.TryLoadCustomShipVariants(this);
            if (this.PlayButton == 0) goto L_21B4AE4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B4AE4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.TryPlay()));
            if (MEM64(this.PlayButton + 0xF8) == 0) goto L_21B4AE4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PlayButton + 0xF8), x0);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PopulateInitialTeams(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<SkirmishTeam>));
            if (x0 == 0) goto L_21B4AE4;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.TeamList_SelectedItemChanged()));
            if (this.TeamList == 0) goto L_21B4AE4;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.TeamList, x0); // tail call
            return;
            L_21B4AE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B4CFC Offset: 0x21B4CFC
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) != 0) goto L_21B4D34;
            if (this.variantsInvalidated == 0) goto L_21B4D34;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.TryLoadCustomShipVariants(this); // tail call
            return;
            L_21B4D34:
            return;
        }

        // RVA: 0x21B4AE8 Offset: 0x21B4AE8
        private void TryLoadCustomShipVariants()
        {
            if ((*(0x3B0C32A) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21B4B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>.Clear()));
            *(0x3B0C32A) = 1;
            L_21B4B2C:
            if (this.loadedCustomVariants == 0) goto L_21B4BA8;
            MEM32(this.loadedCustomVariants + 0x18) = 0;
            MEM32(this.loadedCustomVariants + 0x1C) = (MEM32(this.loadedCustomVariants + 0x1C) + 1);
            if (MEM32(this.loadedCustomVariants + 0x18) < 1) {
                x19 = this.loadedCustomVariants;
                x2 = MEM32(this.loadedCustomVariants + 0x18);
                goto L_21B4B5C;
            }
            System.Array.Clear(MEM64(this.loadedCustomVariants + 0x10), 0, MEM32(this.loadedCustomVariants + 0x18));
            x19 = this.loadedCustomVariants;
            L_21B4B5C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) goto L_21B4B74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_21B4B74:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantShips(1);
            if (x19 == 0) {
                x0 = t1;
                x1 = t1;
                goto L_21B4BAC;
            }
            System.Collections.Generic.List<object>.AddRange(x19, t1);
            return;
            L_21B4BA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B4BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21B4BB8;
            L_21B4BB8:
            if (x1 != 1) {
                x19 = x0;
                goto L_21B4C48;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t2;
                goto L_21B4C20;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t2);
                goto L_21B4C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t2);
            L_21B4C0C:
            UnityEngine.Debug.LogException(x19); // tail call
            return;
            L_21B4C20:
            t3 = __cxa_allocate_exception(8);
            MEM64(t3) = MEM64(x19);
            t4 = __cxa_throw(t3);
            __cxa_end_catch(t4);
            x19 = t4;
            L_21B4C48:
            t5 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t5);
        }

        // RVA: 0x21B4D40 Offset: 0x21B4D40
        protected override bool onNavigatingBack()
        {
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SaveShipSelectionToPrefs(this);
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
        }

        // RVA: 0x21B4D5C Offset: 0x21B4D5C
        protected override void update()
        {
            if ((*(0x3B0C32B) & 1) != 0) {
                x19 = this;
                goto L_21B4D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            *(0x3B0C32B) = 1;
            L_21B4D98:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ShouldNextButtonBeEnabled(this);
            if (this.PlayButton == 0) {
                x0 = t1;
                goto L_21B4EF4;
            }
            UnityEngine.UI.Selectable.set_interactable(this.PlayButton, (t1 & 1));
            if (this.CopyTeamButton == 0) {
                x0 = this.CopyTeamButton;
                goto L_21B4EF4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.CopyTeamButton);
            if (this.TeamList == 0) {
                x0 = t2;
                goto L_21B4EF4;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t3 == 0) {
                x0 = t3;
                x20 = t2;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
                goto L_21B4E28;
            }
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B4EF4;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t4 == 0) {
                x0 = t4;
                goto L_21B4EF4;
            }
            if (MEM64(t4 + 0x10) == 0) {
                x0 = t4;
                goto L_21B4EF4;
            }
            if (t2 != 0) {
                x1 = (MEM32(MEM64(t4 + 0x10) + 0x18) > 0 ? 1 : 0);
                x20 = t2;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
                goto L_21B4E30;
            }
            x0 = t4;
            x1 = (MEM32(MEM64(t4 + 0x10) + 0x18) > 0 ? 1 : 0);
            goto L_21B4EF4;
            L_21B4E28:
            if (x20 == 0) {
                x1 = 0;
                goto L_21B4EF4;
            }
            x1 = 0;
            L_21B4E30:
            UnityEngine.GameObject.SetActive(x20, x1);
            if (this.PasteTeamButton == 0) {
                x0 = this.PasteTeamButton;
                goto L_21B4EF4;
            }
            t5 = UnityEngine.Component.get_gameObject(this.PasteTeamButton);
            if (this.copiedTeam == 0) {
                x0 = t5;
                x20 = t5;
                goto L_21B4E94;
            }
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B4EF4;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (this.copiedTeam == t6) {
                x0 = t6;
                x20 = t5;
                goto L_21B4E94;
            }
            if (this.copiedTeam == 0) {
                x0 = t6;
                goto L_21B4EF4;
            }
            if (MEM64(this.copiedTeam + 0x10) == 0) {
                x0 = t6;
                goto L_21B4EF4;
            }
            if (t5 != 0) {
                x1 = (MEM32(MEM64(this.copiedTeam + 0x10) + 0x18) > 0 ? 1 : 0);
                x20 = t5;
                goto L_21B4E9C;
            }
            x0 = t6;
            x1 = (MEM32(MEM64(this.copiedTeam + 0x10) + 0x18) > 0 ? 1 : 0);
            goto L_21B4EF4;
            L_21B4E94:
            if (x20 == 0) {
                x1 = 0;
                goto L_21B4EF4;
            }
            x1 = 0;
            L_21B4E9C:
            UnityEngine.GameObject.SetActive(x20, x1);
            if (this.PasteToAllButton == 0) {
                x0 = this.PasteToAllButton;
                goto L_21B4EF4;
            }
            t7 = UnityEngine.Component.get_gameObject(this.PasteToAllButton);
            if (this.copiedTeam == 0) {
                x0 = t7;
                goto L_21B4EEC;
            }
            if (MEM64(this.copiedTeam + 0x10) == 0) {
                x0 = t7;
                goto L_21B4EF4;
            }
            if (t7 == 0) {
                x0 = t7;
                x1 = (MEM32(MEM64(this.copiedTeam + 0x10) + 0x18) > 0 ? 1 : 0);
                goto L_21B4EF4;
            }
            L_21B4ED8:
            UnityEngine.GameObject.SetActive(t7, (MEM32(MEM64(this.copiedTeam + 0x10) + 0x18) > 0 ? 1 : 0)); // tail call
            return;
            L_21B4EEC:
            if (x0 != 0) goto L_21B4ED8;
            x1 = 0;
            L_21B4EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B4F2C Offset: 0x21B4F2C
        protected override void onDestroy()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDestroy(this);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SaveShipSelectionToPrefs(this); // tail call
            return;
        }

        // RVA: 0x21B4F48 Offset: 0x21B4F48
        protected override void refresh()
        {
            if ((*(0x3B0C32C) & 1) != 0) {
                x19 = this;
                goto L_21B4F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.Refresh()));
            *(0x3B0C32C) = 1;
            L_21B4F80:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B4FCC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.TeamList);
            if (this.SelectedTeamShipList == 0) {
                x0 = this.SelectedTeamShipList;
                goto L_21B4FCC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.SelectedTeamShipList);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RefreshSelectedTeamShipItems(this); // tail call
            return;
            L_21B4FCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B51B8 Offset: 0x21B51B8
        private void ClearSelectedTeamClick()
        {
            if ((*(0x3B0C32D) & 1) != 0) {
                x19 = this;
                goto L_21B51F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            *(0x3B0C32D) = 1;
            L_21B51F0:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B526C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t1 == 0) goto L_21B5260;
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B526C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B526C;
            }
            if (MEM64(t2 + 0x10) == 0) {
                x0 = t2;
                goto L_21B526C;
            }
            MEM32(MEM64(t2 + 0x10) + 0x18) = 0;
            MEM32(MEM64(t2 + 0x10) + 0x1C) = (MEM32(MEM64(t2 + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(t2 + 0x10) + 0x18) < 1) goto L_21B524C;
            System.Array.Clear(MEM64(MEM64(t2 + 0x10) + 0x10), 0, MEM32(MEM64(t2 + 0x10) + 0x18));
            L_21B524C:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21B5260:
            return;
            L_21B526C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B5270 Offset: 0x21B5270
        private void ClearAllTeams()
        {
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ClearAllTeamsNoRefresh(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21B528C Offset: 0x21B528C
        private void ClearAllTeamsNoRefresh()
        {
            if ((*(0x3B0C32E) & 1) != 0) {
                x19 = this;
                goto L_21B52D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.ClearActiveItems()));
            *(0x3B0C32E) = 1;
            L_21B52D8:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B53AC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(this.TeamList);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = 0;
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.Add()));
            x24 = 0x3b07000;
            x25 = 1;
            L_21B530C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21B531C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21B531C:
            if (MEM8(x24 + 0xB16) != 0) goto L_21B5330;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x25;
            L_21B5330:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B5344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B5344:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B53AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B53AC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B53AC;
            if (x21 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x18)) goto L_21B5394;
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CreateSkirmishTeam(x0, x21);
            if (this.TeamList == 0) {
                x0 = t1;
                goto L_21B53AC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(this.TeamList, t1);
            x21 = (x21 + 1);
            goto L_21B530C;
            L_21B5394:
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetPlayerShipToFirstShip(this); // tail call
            return;
            L_21B53AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B53B0 Offset: 0x21B53B0
        private void TeamList_SelectedItemChanged(ScrollList<SkirmishTeam> sender, SkirmishTeam oldItem, SkirmishTeam newItem)
        {
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RefreshSelectedTeamShipItems(this); // tail call
            return;
        }

        // RVA: 0x21B4C54 Offset: 0x21B4C54
        private void PopulateInitialTeams()
        {
            if ((*(0x3B0C32F) & 1) != 0) {
                x19 = this;
                x20 = &slot("visited_skirmish_setup" /* string literal */);
                goto L_21B4C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT("visited_skirmish_setup" /* string literal */);
            *(0x3B0C32F) = 1;
            x20 = &slot("visited_skirmish_setup" /* string literal */);
            L_21B4C88:
            t1 = UnityEngine.PlayerPrefs.GetInt(MEM64(x20));
            if (t1 == 0) goto L_21B4CCC;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.LoadShipSelection(this);
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CountFriendlyShips(this);
            t3 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CountHostileShips(this);
            if ((t3 + t2) > 0) goto L_21B4CEC;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetDefaultShipSelection(this, x1);
            goto L_21B4CEC;
            L_21B4CCC:
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetDefaultShipSelection(this, x1);
            UnityEngine.PlayerPrefs.SetInt(MEM64(x20), 1);
            UnityEngine.PlayerPrefs.Save();
            L_21B4CEC:
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetPlayerShipToFirstShip(this); // tail call
            return;
        }

        // RVA: 0x21B53B4 Offset: 0x21B53B4
        private void EditTeam()
        {
            if ((*(0x3B0C330) & 1) != 0) {
                x19 = this;
                goto L_21B53FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SkirmishTeamSetupScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<EditTeam>b__63_0()));
            *(0x3B0C330) = 1;
            L_21B53FC:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B54B8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            this.EditedTeam = t1;
            IL2CPP_WRITE_BARRIER((this + 0xE8), t1);
            if (*(0x3B067FC) != 0) {
                x20 = (this + 0xE8);
                goto L_21B5448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = (this + 0xE8);
            L_21B5448:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21B54B8;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SkirmishTeamSetupScreen>));
            if (x0 == 0) goto L_21B54B8;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<EditTeam>b__63_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSkirmishTeamSetupScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(x20), x0); // tail call
            return;
            L_21B54B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B54BC Offset: 0x21B54BC
        private void CopyTeam()
        {
            if ((*(0x3B0C331) & 1) != 0) {
                x19 = this;
                goto L_21B54E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            *(0x3B0C331) = 1;
            L_21B54E8:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B5518;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            this.copiedTeam = t1;
            IL2CPP_WRITE_BARRIER((this + 0x148), t1); // tail call
            return;
            L_21B5518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B551C Offset: 0x21B551C
        private void PasteTeam()
        {
            if ((*(0x3B0C332) & 1) != 0) {
                x19 = this;
                goto L_21B5560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            *(0x3B0C332) = 1;
            L_21B5560:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B561C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t1 == 0) goto L_21B5610;
            if (this.copiedTeam == 0) goto L_21B5610;
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B561C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B561C;
            }
            if (MEM64(t2 + 0x10) == 0) {
                x0 = t2;
                goto L_21B561C;
            }
            MEM32(MEM64(t2 + 0x10) + 0x18) = 0;
            MEM32(MEM64(t2 + 0x10) + 0x1C) = (MEM32(MEM64(t2 + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(t2 + 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64(t2 + 0x10) + 0x18);
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
                goto L_21B55C4;
            }
            System.Array.Clear(MEM64(MEM64(t2 + 0x10) + 0x10), 0, MEM32(MEM64(t2 + 0x10) + 0x18));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            L_21B55C4:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B561C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t3 == 0) {
                x0 = t3;
                goto L_21B561C;
            }
            if (this.copiedTeam == 0) {
                x0 = t3;
                goto L_21B561C;
            }
            if (MEM64(t3 + 0x10) == 0) {
                x0 = MEM64(t3 + 0x10);
                goto L_21B561C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(t3 + 0x10), MEM64(this.copiedTeam + 0x10));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21B5610:
            return;
            L_21B561C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B5620 Offset: 0x21B5620
        private void PasteTeamToAll()
        {
            if ((*(0x3B0C333) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B569C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            *(0x3B0C333) = 1;
            L_21B569C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.TeamList == 0) goto L_21B579C;
            if (MEM64(this.TeamList + 0x40) == 0) {
                x0 = MEM64(this.TeamList + 0x40);
                goto L_21B579C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.TeamList + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeam>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List<SkirmishShipItem>.AddRange()));
            L_21B56F0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21B5760;
            }
            if (x23 == this.copiedTeam) {
                x0 = t2;
                goto L_21B56F0;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_21B5790;
            }
            if (MEM64(x23 + 0x10) == 0) {
                x0 = MEM64(x23 + 0x10);
                goto L_21B5794;
            }
            MEM32(MEM64(x23 + 0x10) + 0x18) = 0;
            MEM32(MEM64(x23 + 0x10) + 0x1C) = (MEM32(MEM64(x23 + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(x23 + 0x10) + 0x18) < 1) {
                x0 = MEM64(x23 + 0x10);
                x2 = MEM32(MEM64(x23 + 0x10) + 0x18);
                x8 = this.copiedTeam;
                goto L_21B5748;
            }
            System.Array.Clear(MEM64(MEM64(x23 + 0x10) + 0x10), 0, MEM32(MEM64(x23 + 0x10) + 0x18));
            x0 = MEM64(x23 + 0x10);
            x8 = this.copiedTeam;
            L_21B5748:
            if (x8 == 0) goto L_21B578C;
            if (x0 == 0) goto L_21B5798;
            System.Collections.Generic.List<object>.AddRange(x0, MEM64(x8 + 0x10));
            goto L_21B56F0;
            L_21B5760:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21B576C:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            return;
            L_21B578C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B5790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B5794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B5798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B579C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21B57B8;
            L_21B57B8:
            if (x1 != 1) {
                x20 = x0;
                goto L_21B57F4;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_21B576C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_21B57F4:
            x21 = 0;
            goto L_21B5800;
            L_21B5800:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21B5820;
            _Unwind_Resume(x20);
            L_21B5820:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21B582C Offset: 0x21B582C
        private void SetDefaults()
        {
            t1 = Pixelfactor.Maths.WrapValue((this.lastDefaultShipSelectionSet + 1), 0, 9);
            this.lastDefaultShipSelectionSet = t1;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetDefaultShipSelection(this, x1);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetPlayerShipToFirstShip(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21B2BE4 Offset: 0x21B2BE4
        private void SetDefaultShipSelection(int index)
        {
            if ((*(0x3B0C334) & 1) != 0) {
                x1 = index;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass68_0));
                goto L_21B2C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SkirmishScenarioParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeamParams, SkirmishTeam>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParams, SkirmishTeam>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass68_0.<SetDefaultShipSelection>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass68_0));
            *(0x3B0C334) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass68_0));
            L_21B2C58:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B2D88;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B2C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B2C98:
            if (*(0x3B07B16) != 0) goto L_21B2CB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21B2CB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21B2CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21B2CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21B2D88;
            }
            t1 = Pixelfactor.IP.Engine.GameController.GetInstantActionsShipSets(MEM64(MEM64(x0 + 0xB8) + 0x8));
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            MEM64(x20 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), t2);
            if (MEM64((x20 + 0x18)) == 0) goto L_21B2D88;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParams, SkirmishTeam>));
            if (x0 == 0) goto L_21B2D88;
            System.Func<object, object>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass68_0.<SetDefaultShipSelection>b__0()));
            t3 = System.Linq.Enumerable.Select<object, object>(MEM64(MEM64((x20 + 0x18)) + 0x18), x0);
            if (this.TeamList == 0) {
                x0 = t3;
                goto L_21B2D88;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.TeamList) + 0x1E8))(this.TeamList, t3, MEM64(MEM64(this.TeamList) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.FillTeamsToCapacity(this); // tail call
            return;
            L_21B2D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B5878 Offset: 0x21B5878
        private void TryPlay()
        {
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ShouldNextButtonBeEnabled(this);
            if ((t1 & 1) == 0) goto L_21B589C;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SaveShipSelectionToPrefs(this);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.PlaySkirmish(this); // tail call
            return;
            L_21B589C:
            return;
        }

        // RVA: 0x21B4FD0 Offset: 0x21B4FD0
        private void RefreshSelectedTeamShipItems()
        {
            if ((*(0x3B0C335) & 1) != 0) {
                x19 = this;
                goto L_21B5030;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishShipItem, SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishShipItem, SkirmishShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RefreshSelectedTeamShipItems>b__70_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            *(0x3B0C335) = 1;
            L_21B5030:
            if (this.SelectedTeamLabel == 0) {
                x0 = this.SelectedTeamLabel;
                goto L_21B51B4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SelectedTeamLabel);
            if (this.TeamList == 0) {
                x0 = t1;
                goto L_21B51B4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t1 == 0) {
                x0 = t2;
                goto L_21B51B4;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 != 0 ? 1 : 0));
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B51B4;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t3 == 0) goto L_21B5190;
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B51B4;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t4 == 0) {
                x0 = t4;
                goto L_21B51B4;
            }
            if (this.SelectedTeamLabel == 0) {
                x0 = t4;
                goto L_21B51B4;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.SelectedTeamLabel) + 0x5E8))(this.SelectedTeamLabel, MEM64(t4 + 0x18), MEM64(MEM64(this.SelectedTeamLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B51B4;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t6 == 0) {
                x0 = t6;
                goto L_21B51B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x19 = this.SelectedTeamShipList;
                x20 = MEM64(t6 + 0x10);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                goto L_21B50FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x19 = this.SelectedTeamShipList;
            x20 = MEM64(t6 + 0x10);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            L_21B50FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_21B5164;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishShipItem, SkirmishShipItem>));
                goto L_21B5120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SkirmishShipItem, SkirmishShipItem>));
            L_21B5120:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B51B4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RefreshSelectedTeamShipItems>b__70_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_21B5164:
            t7 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            if (x19 == 0) {
                x0 = t7;
                goto L_21B51B4;
            }
            x8 = MEM64(x19);
            goto L_21B51A0;
            L_21B5190:
            if (MEM64(x19 + 0x110) == 0) {
                x0 = MEM64(x19 + 0x110);
                goto L_21B51B4;
            }
            x8 = MEM64(MEM64(x19 + 0x110));
            L_21B51A0:
            goto MEM64(x8 + 0x1E8); // indirect jump / switch
            L_21B51B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B4EF8 Offset: 0x21B4EF8
        private bool ShouldNextButtonBeEnabled()
        {
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CountFriendlyShips(this);
            if (t1 < 1) goto L_21B4F20;
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.CountHostileShips(this);
            x0 = (t2 > 0 ? 1 : 0);
            goto L_21B4F24;
            L_21B4F20:
            x0 = 0;
            L_21B4F24:
            return x0;
        }

        // RVA: 0x21B2FA0 Offset: 0x21B2FA0
        private SkirmishTeam CreateSkirmishTeam(int teamIndex = 0)
        {
            if ((*(0x3B0C336) & 1) != 0) {
                x1 = teamIndex;
                x19 = teamIndex;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeam));
                goto L_21B2FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeam));
            IL2CPP_RUNTIME_CLASS_INIT("Team " /* string literal */);
            *(0x3B0C336) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeam));
            L_21B2FE4:
            local_c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21B3054;
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeam.ctor(x0);
            local_c = (teamIndex + 1);
            t1 = System.Int32.ToString((sp + 12));
            t2 = System.String.Concat("Team " /* string literal */, t1);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            MEM32(x0 + 0x20) = teamIndex;
            return x0;
            L_21B3054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B3D30 Offset: 0x21B3D30
        private string GetShipKey(int teamIndex, int shipIndex)
        {
            local_8 = shipIndex;
            local_c = teamIndex;
            if ((*(0x3B0C337) & 1) != 0) {
                x0 = this;
                x2 = shipIndex;
                goto L_21B3D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("skirmish_team{0}_{1}" /* string literal */);
            *(0x3B0C337) = 1;
            L_21B3D5C:
            t1 = System.Int32.ToString((sp + 12));
            if (t1 == 0) {
                x0 = t1;
                goto L_21B3DCC;
            }
            t2 = System.String.PadLeft(t1, 2, 0x30);
            t3 = System.Int32.ToString((sp + 8));
            if (t3 == 0) {
                x0 = t3;
                goto L_21B3DCC;
            }
            t4 = System.String.PadLeft(t3, 2, 0x30);
            t5 = System.String.Format("skirmish_team{0}_{1}" /* string literal */, t2, t4);
            return t5;
            L_21B3DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B592C Offset: 0x21B592C
        private void RandomizeAllButtonClick()
        {
            if ((*(0x3B0C338) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B5974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C338) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B5974:
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.ClearAllTeamsNoRefresh(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            t1 = UnityEngine.Random.Range(0, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_21B59AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_21B59AC:
            if (*(0x3B07B16) != 0) goto L_21B59CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21B59CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21B59E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21B59E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B5A94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B5A94;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B5A94;
            t2 = Pixelfactor.Maths.RandomIntWithPower(2, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x18), 0);
            if (this.IncludeCustomVariantsToggle == 0) {
                x0 = t2;
                goto L_21B5A94;
            }
            t3 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.GetAvailableShips(MEM8(this.IncludeCustomVariantsToggle + 0x118), this.loadedCustomVariants);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            if (t2 < 1) goto L_21B5A70;
            x20 = t2;
            x21 = t4;
            x22 = 0;
            L_21B5A48:
            t5 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetTeamShips(this, x22);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RandomizeTeam(t5, t5, x21, x3);
            if (x20 != (x22 + 1)) {
                x22 = (x22 + 1);
                goto L_21B5A48;
            }
            L_21B5A70:
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetPlayerShipToFirstShip(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21B5A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B5FEC Offset: 0x21B5FEC
        private int get_NumTeamsWithShips()
        {
            if ((*(0x3B0C339) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B604C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SkirmishTeam>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeam, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<get_NumTeamsWithShips>b__80_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            *(0x3B0C339) = 1;
            L_21B604C:
            if (this.TeamList == 0) goto L_21B6100;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x19 = MEM64(this.TeamList + 0x40);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                goto L_21B6074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x19 = MEM64(this.TeamList + 0x40);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            L_21B6074:
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_21B60DC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SkirmishTeam, bool>));
                goto L_21B6098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<SkirmishTeam, bool>));
            L_21B6098:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21B6100;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<get_NumTeamsWithShips>b__80_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x38), x0);
            x20 = x0;
            L_21B60DC:
            return System.Linq.Enumerable.Count<object>(x19, x20); // tail call
            L_21B6100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B6104 Offset: 0x21B6104
        private void RandomizeSelectedTeamButtonClick()
        {
            if ((*(0x3B0C33A) & 1) != 0) {
                x19 = this;
                goto L_21B61B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeam, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SkirmishTeam>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeam, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeam, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeSelectedTeamButtonClick>b__81_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeSelectedTeamButtonClick>b__81_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            *(0x3B0C33A) = 1;
            L_21B61B0:
            t1 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.get_NumTeamsWithShips(this);
            if (t2 < 2) {
                f8 = t1;
                goto L_21B632C;
            }
            if (this.TeamList == 0) {
                x0 = t2;
                goto L_21B63E8;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x20 = MEM64(this.TeamList + 0x40);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                goto L_21B6200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x20 = MEM64(this.TeamList + 0x40);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            L_21B6200:
            if (MEM64(MEM64(x0 + 0xB8) + 0x40) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x40);
                goto L_21B6268;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishTeam, bool>));
                goto L_21B6224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SkirmishTeam, bool>));
            L_21B6224:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B63E8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeSelectedTeamButtonClick>b__81_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x40), x0);
            x21 = x0;
            L_21B6268:
            t3 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x23);
                goto L_21B629C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            x8 = MEM64(x23);
            L_21B629C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x50) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x50);
                goto L_21B6308;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishTeam, float>));
                goto L_21B62C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<SkirmishTeam, float>));
            x8 = MEM64(x23);
            L_21B62C4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B63E8;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeSelectedTeamButtonClick>b__81_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x50), x0);
            x21 = x0;
            L_21B6308:
            t4 = System.Linq.Enumerable.Select<object, float>(x20, x21);
            t5 = System.Linq.Enumerable.Average(t4);
            f8 = t5;
            L_21B632C:
            if (this.TeamList == 0) {
                x0 = this.TeamList;
                goto L_21B63E8;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t6 == 0) {
                x0 = t6;
                goto L_21B63E8;
            }
            if (MEM64(t6 + 0x10) == 0) {
                x0 = t6;
                goto L_21B63E8;
            }
            MEM32(MEM64(t6 + 0x10) + 0x18) = 0;
            MEM32(MEM64(t6 + 0x10) + 0x1C) = (MEM32(MEM64(t6 + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(t6 + 0x10) + 0x18) < 1) {
                x0 = t6;
                x2 = MEM32(MEM64(t6 + 0x10) + 0x18);
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
                goto L_21B6374;
            }
            System.Array.Clear(MEM64(MEM64(t6 + 0x10) + 0x10), 0, MEM32(MEM64(t6 + 0x10) + 0x18));
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_FirstSelectedItem()));
            L_21B6374:
            if (this.IncludeCustomVariantsToggle == 0) goto L_21B63E8;
            t7 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.GetAvailableShips(MEM8(this.IncludeCustomVariantsToggle + 0x118), this.loadedCustomVariants);
            t8 = System.Linq.Enumerable.ToList<object>(t7);
            if (this.TeamList == 0) {
                x0 = t8;
                goto L_21B63E8;
            }
            t9 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TeamList);
            if (t9 == 0) {
                x0 = t9;
                goto L_21B63E8;
            }
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.RandomizeTeam(t9, MEM64(t9 + 0x10), t8, x3);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetPlayerShipToFirstShip(this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21B63E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B5A98 Offset: 0x21B5A98
        private void RandomizeTeam(List<SkirmishShipItem> skirmishShipItems, List<SkirmishTeamParamsItem> availableShips, float combatRating)
        {
            if ((*(0x3B0C33B) & 1) != 0) {
                f8 = f0;
                x1 = skirmishShipItems;
                x2 = availableShips;
                x20 = availableShips;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass82_0));
                x25 = skirmishShipItems;
                x3 = combatRating;
                goto L_21B5BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Min<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<SkirmishTeamParamsItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeamParamsItem, SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeTeam>b__82_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeTeam>b__82_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeTeam>b__82_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass82_0.<RandomizeTeam>b__3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass82_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            *(0x3B0C33B) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass82_0));
            L_21B5BDC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B5FE8;
            System.Object.ctor(x0);
            if (skirmishShipItems == 0) goto L_21B5FE8;
            MEM32(skirmishShipItems + 0x18) = 0;
            MEM32(skirmishShipItems + 0x1C) = (MEM32(skirmishShipItems + 0x1C) + 1);
            if (MEM32(skirmishShipItems + 0x18) < 1) {
                x19 = &slot(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
                x2 = MEM32(skirmishShipItems + 0x18);
                x22 = x0;
                goto L_21B5C24;
            }
            System.Array.Clear(MEM64(skirmishShipItems + 0x10), 0, MEM32(skirmishShipItems + 0x18));
            x19 = &slot(typeof(System.Collections.Generic.List<SkirmishTeamParamsItem>));
            x22 = x0;
            L_21B5C24:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_21B5FE8;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                x21 = x0;
                goto L_21B5C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x21 = x0;
            L_21B5C64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x58) != 0) {
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x58);
                goto L_21B5CCC;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_21B5C80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21B5C80:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParamsItem, float>));
            if (x0 == 0) goto L_21B5FE8;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeTeam>b__82_0()));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x58) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x58), x0);
            x24 = x0;
            L_21B5CCC:
            local_8 = skirmishShipItems;
            t1 = System.Linq.Enumerable.Min<object>(availableShips, x24);
            f9 = (t1 * *(0x2B43AB0));
            x19 = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = (x22 + 0x18);
            x26 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SkirmishTeamParamsItem>()));
            x27 = &slot(methodof(System.Linq.Enumerable.Where<SkirmishTeamParamsItem>()));
            x28 = &slot(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.Add()));
            L_21B5D20:
            MEM32(x22 + 0x10) = f8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x25 = MEM32(x21 + 0x18);
                goto L_21B5D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x25 = MEM32(x21 + 0x18);
            L_21B5D38:
            if (local_bb16 != 0) goto L_21B5D4C;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            local_bb16 = x19;
            L_21B5D4C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21B5D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21B5D60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B5FE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B5FE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B5FE8;
            if (x25 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x1C)) goto L_21B5E70;
            if (MEM32(x22 + 0x10) <= f9) goto L_21B5E70;
            if (MEM64(x24) != 0) {
                x25 = MEM64(x24);
                goto L_21B5DDC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            if (x0 == 0) goto L_21B5FE8;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c__DisplayClass82_0.<RandomizeTeam>b__3()));
            MEM64(x22 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER(x24, x0);
            x25 = x0;
            L_21B5DDC:
            t2 = System.Linq.Enumerable.Where<object>(availableShips, x25);
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t2);
            if (t3 == 0) goto L_21B5E70;
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t3;
                goto L_21B5FE8;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x25 = t3;
                x9 = MEM64(x28);
                goto L_21B5E40;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), t3);
            x25 = t3;
            goto L_21B5E58;
            L_21B5E40:
            System.Collections.Generic.List<object>.AddWithResize(x21, x25);
            L_21B5E58:
            t4 = Pixelfactor.IP.Engine.SkirmishTeamParamsItem.GetCombatRating(x25);
            f8 = (MEM32(x22 + 0x10) - t4);
            goto L_21B5D20;
            L_21B5E70:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
                goto L_21B5E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c));
            L_21B5E8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x60) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x60);
                goto L_21B5EF8;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_21B5EAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_21B5EAC:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParamsItem, float>));
            if (x0 == 0) goto L_21B5FE8;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeTeam>b__82_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x60), x0);
            x20 = x0;
            L_21B5EF8:
            t5 = System.Linq.Enumerable.OrderByDescending<object, float>(x21, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                x8 = MEM64(x23);
                goto L_21B5F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            x8 = MEM64(x23);
            L_21B5F2C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x68) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x68);
                goto L_21B5F98;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_21B5F4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_21B5F4C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
            if (x0 == 0) goto L_21B5FE8;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<>c.<RandomizeTeam>b__82_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x68) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x68), x0);
            x21 = x0;
            L_21B5F98:
            t6 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            System.Collections.Generic.List<object>.AddRange(x19, t6); // tail call
            return;
            L_21B5FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B63F4 Offset: 0x21B63F4
        public void .ctor()
        {
            if ((*(0x3B0C33C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
                goto L_21B6434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            *(0x3B0C33C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            L_21B6434:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B6488;
            System.Collections.Generic.List<object>.ctor(x0);
            this.loadedCustomVariants = x0;
            IL2CPP_WRITE_BARRIER((this + 0x150), x0);
            MEM64((this + 0x15c)) = *(0x2B454F0);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
            L_21B6488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B648C Offset: 0x21B648C
        private SkirmishTeamParams <GetTeamParams>b__38_0(SkirmishTeam e)
        {
            if ((*(0x3B0C33D) & 1) != 0) {
                x1 = e;
                x19 = this;
                x21 = e;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParams));
                goto L_21B64FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishShipItem, SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishShipItem, SkirmishTeamParamsItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<GetTeamParams>b__38_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkirmishTeamParams));
            *(0x3B0C33D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SkirmishTeamParams));
            L_21B64FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B659C;
            Pixelfactor.IP.Engine.SkirmishTeamParams.ctor(x0);
            if (e == 0) goto L_21B659C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishShipItem, SkirmishTeamParamsItem>));
            if (x0 == 0) goto L_21B659C;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.<GetTeamParams>b__38_1()));
            t1 = System.Linq.Enumerable.Select<object, object>(MEM64(e + 0x10), x0);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            return x0;
            L_21B659C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B65A0 Offset: 0x21B65A0
        private SkirmishTeamParamsItem <GetTeamParams>b__38_1(SkirmishShipItem f)
        {
            return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetTeamsParamItem(this, f); // tail call
        }

        // RVA: 0x21B65A4 Offset: 0x21B65A4
        private void <awake>b__50_0()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B65D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21B65D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21B660C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowManageCustomUnitVariantsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0);
            this.variantsInvalidated = 1;
            return;
            L_21B660C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B6610 Offset: 0x21B6610
        private void <EditTeam>b__63_0(SkirmishTeamSetupScreen screen)
        {
            if (screen == 0) {
                x0 = this;
                x1 = screen;
                goto L_21B665C;
            }
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.set_SkirmishSetupUI(screen, this);
            MEM64(screen + 0x108) = this.loadedCustomVariants;
            IL2CPP_WRITE_BARRIER((screen + 0x108), this.loadedCustomVariants);
            if (this.IncludeCustomVariantsToggle == 0) goto L_21B665C;
            MEM8(screen + 0x100) = MEM8(this.IncludeCustomVariantsToggle + 0x118);
            return;
            L_21B665C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
