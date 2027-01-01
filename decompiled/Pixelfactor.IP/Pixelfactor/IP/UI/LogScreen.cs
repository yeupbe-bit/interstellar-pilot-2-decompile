// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 168
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class LogScreen : EngineScreen
    {
        // ---- Fields ----
        private float lastTimeUpdatedStats; // 0xB4
        public Button FactionSettingsButton; // 0xB8
        public Button TopPilotsButton; // 0xC0
        public Button BountyBoardButton; // 0xC8
        public Button GodModeButton; // 0xD0
        public Button CargoPricesButton; // 0xD8
        public Button TransactionsButton; // 0xE0
        public PlayerStatGenerator PlayerStatGenerator; // 0xE8
        public Button FactionsButton; // 0xF0
        public Text LevelLabel; // 0xF8
        public Button MessagesButton; // 0x100
        public Button MissionsButton; // 0x108
        public Button PropertyButton; // 0x110
        public Button SectorMapButton; // 0x118
        public Button UniverseMapButton; // 0x120
        public Button FleetsButton; // 0x128
        public Text XpLabel; // 0x130

        // ---- Methods ----

        // RVA: 0x1F8781C Offset: 0x1F8781C
        public bool ShouldShowMissions()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8784C;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F8784C;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F8784C;
            }
            return MEM8(t2 + 0x21);
            L_1F8784C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87850 Offset: 0x1F87850
        public bool ShouldShowUniverseMap()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F87880;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F87880;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F87880;
            }
            return MEM8(t2 + 0x1F);
            L_1F87880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87884 Offset: 0x1F87884
        public bool ShouldShowSectorMap()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F878B4;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F878B4;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F878B4;
            }
            return MEM8(t2 + 0x1F);
            L_1F878B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F878B8 Offset: 0x1F878B8
        public bool ShouldShowFactionInfo()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F878E8;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F878E8;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F878E8;
            }
            return MEM8(t2 + 0x1E);
            L_1F878E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F878EC Offset: 0x1F878EC
        protected override void awake()
        {
            if ((*(0x3B0AFE4) & 1) != 0) {
                x19 = this;
                goto L_1F879B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.BountyButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.CargoPricesButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.FactionSettingsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.FactionsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.FleetsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.MessagesButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.MissionsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.OnGodModeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.PropertyButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.ShowSectorMapButtonActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.ShowUniverseMapButtonActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.TopPilotsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.TransactionsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0AFE4) = 1;
            L_1F879B8:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.PropertyButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.PropertyButton_Activated()));
            if (MEM64(this.PropertyButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PropertyButton + 0xF8), x0);
            if (this.SectorMapButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.ShowSectorMapButtonActivated()));
            if (MEM64(this.SectorMapButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SectorMapButton + 0xF8), x0);
            if (this.UniverseMapButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.ShowUniverseMapButtonActivated()));
            if (MEM64(this.UniverseMapButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UniverseMapButton + 0xF8), x0);
            if (this.MessagesButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.MessagesButtonClick()));
            if (MEM64(this.MessagesButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.MessagesButton + 0xF8), x0);
            if (this.FactionsButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.FactionsButtonClick()));
            if (MEM64(this.FactionsButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FactionsButton + 0xF8), x0);
            if (this.MissionsButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.MissionsButtonClick()));
            if (MEM64(this.MissionsButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.MissionsButton + 0xF8), x0);
            if (this.TransactionsButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.TransactionsButtonClick()));
            if (MEM64(this.TransactionsButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TransactionsButton + 0xF8), x0);
            if (this.CargoPricesButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.CargoPricesButtonClick()));
            if (MEM64(this.CargoPricesButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoPricesButton + 0xF8), x0);
            if (this.BountyBoardButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.BountyButtonClick()));
            if (MEM64(this.BountyBoardButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BountyBoardButton + 0xF8), x0);
            if (this.FleetsButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.FleetsButtonClick()));
            if (MEM64(this.FleetsButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetsButton + 0xF8), x0);
            if (this.TopPilotsButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.TopPilotsButtonClick()));
            if (MEM64(this.TopPilotsButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TopPilotsButton + 0xF8), x0);
            if (this.FactionSettingsButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LogScreen.FactionSettingsButtonClick()));
            if (MEM64(this.FactionSettingsButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FactionSettingsButton + 0xF8), x0);
            if (this.GodModeButton == 0) goto L_1F87D80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87D80;
            UnityEngine.Events.UnityAction.ctor(x0, 0, methodof(Pixelfactor.IP.UI.LogScreen.OnGodModeButtonClick()));
            if (MEM64(this.GodModeButton + 0xF8) == 0) goto L_1F87D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.GodModeButton + 0xF8), x0); // tail call
            return;
            L_1F87D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87D84 Offset: 0x1F87D84
        private void FleetsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F87DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F87DA8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F87DD0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_1F87DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87EB4 Offset: 0x1F87EB4
        private void BountyButtonClick()
        {
            if ((*(0x3B0AFE5) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F87EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFE5) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F87EF0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F87F00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F87F00:
            if (*(0x3B067FB) != 0) goto L_1F87F20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F87F20:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F87F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F87F3C:
            t1 = Pixelfactor.IP.Engine.EngineExtensions.GetNearestBountyBoardToPlayer(MEM64(MEM64(x0 + 0xB8) + 0x10), 4);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F87F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F87F68:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F87FC8;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1F87F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F87F9C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F87FD4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBountyScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x19); // tail call
            return;
            L_1F87FC8:
            return;
            L_1F87FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F880A4 Offset: 0x1F880A4
        private void FactionSettingsButtonClick()
        {
            if ((*(0x3B0AFE6) & 1) != 0) {
                x0 = this;
                goto L_1F880CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AFE6) = 1;
            L_1F880CC:
            if (*(0x3B067FC) != 0) goto L_1F880EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F880EC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8817C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F88120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F88120:
            if (*(0x3B067FB) != 0) goto L_1F88140;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F88140:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F88154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F88154:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F8817C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFactionSettingsScreen(x19, t1); // tail call
            return;
            L_1F8817C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8824C Offset: 0x1F8824C
        protected override void refresh()
        {
            if ((*(0x3B0AFE7) & 1) != 0) {
                x19 = this;
                goto L_1F882AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.Refresh()));
            *(0x3B0AFE7) = 1;
            L_1F882AC:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.UniverseMapButton == 0) {
                x0 = this.UniverseMapButton;
                goto L_1F88740;
            }
            t1 = UnityEngine.Component.get_gameObject(this.UniverseMapButton);
            t2 = Pixelfactor.IP.UI.LogScreen.ShouldShowUniverseMap(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (this.SectorMapButton == 0) {
                x0 = this.SectorMapButton;
                goto L_1F88740;
            }
            t3 = UnityEngine.Component.get_gameObject(this.SectorMapButton);
            t4 = Pixelfactor.IP.UI.LogScreen.ShouldShowSectorMap(this);
            if (t3 == 0) {
                x0 = t4;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            if (this.FactionsButton == 0) {
                x0 = this.FactionsButton;
                goto L_1F88740;
            }
            t5 = UnityEngine.Component.get_gameObject(this.FactionsButton);
            t6 = Pixelfactor.IP.UI.LogScreen.ShouldShowFactionInfo(this);
            if (t5 == 0) {
                x0 = t6;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t5, (t6 & 1));
            if (this.MissionsButton == 0) {
                x0 = this.MissionsButton;
                goto L_1F88740;
            }
            t7 = UnityEngine.Component.get_gameObject(this.MissionsButton);
            t8 = Pixelfactor.IP.UI.LogScreen.ShouldShowMissions(this);
            if (t7 == 0) {
                x0 = t8;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t7, (t8 & 1));
            if (this.MessagesButton == 0) {
                x0 = this.MessagesButton;
                goto L_1F88740;
            }
            t9 = UnityEngine.Component.get_gameObject(this.MessagesButton);
            t10 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F88740;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.AllowUiMessagesNavigation(t10);
            if (t9 == 0) {
                x0 = t11;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t9, (t11 & 1));
            if (this.PropertyButton == 0) {
                x0 = this.PropertyButton;
                goto L_1F88740;
            }
            t12 = UnityEngine.Component.get_gameObject(this.PropertyButton);
            t13 = Pixelfactor.IP.UI.LogScreen.ShouldShowPropertyButton(this);
            if (t12 == 0) {
                x0 = t13;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t12, (t13 & 1));
            if (this.FactionSettingsButton == 0) {
                x0 = this.FactionSettingsButton;
                goto L_1F88740;
            }
            t14 = UnityEngine.Component.get_gameObject(this.FactionSettingsButton);
            t15 = Pixelfactor.IP.UI.LogScreen.ShouldShowFactionSettingsButton(this);
            if (t14 == 0) {
                x0 = t15;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t14, (t15 & 1));
            Pixelfactor.IP.UI.LogScreen.RefreshXpLabel(this);
            Pixelfactor.IP.UI.LogScreen.RefreshLevelText(this);
            if (this.CargoPricesButton == 0) {
                x0 = this.CargoPricesButton;
                goto L_1F88740;
            }
            t16 = UnityEngine.Component.get_gameObject(this.CargoPricesButton);
            t17 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t17 == 0) {
                x0 = t17;
                goto L_1F88740;
            }
            if (MEM64(t17 + 0x678) == 0) {
                x0 = MEM64(t17 + 0x678);
                goto L_1F88740;
            }
            t18 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t17 + 0x678));
            if (t18 == 0) {
                x0 = t18;
                goto L_1F88740;
            }
            if (t16 == 0) {
                x0 = t18;
                goto L_1F88740;
            }
            UnityEngine.GameObject.SetActive(t16, MEM8(t18 + 0x18));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.PlayerStatGenerator;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F88490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.PlayerStatGenerator;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F88490:
            t19 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t19 & 1) == 0) goto L_1F884F0;
            t20 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t20 == 0) {
                x0 = t20;
                goto L_1F88740;
            }
            if (this.PlayerStatGenerator == 0) {
                x0 = t20;
                goto L_1F88740;
            }
            MEM64(this.PlayerStatGenerator + 0x20) = MEM64(t20 + 0x4B0);
            IL2CPP_WRITE_BARRIER((this.PlayerStatGenerator + 0x20), MEM64(t20 + 0x4B0));
            if (this.PlayerStatGenerator == 0) {
                x0 = this.PlayerStatGenerator;
                goto L_1F88740;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.Refresh(this.PlayerStatGenerator);
            t21 = RealTime.get_time();
            this.lastTimeUpdatedStats = t21;
            L_1F884F0:
            t22 = Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.GetTopPilots(1);
            t23 = System.Linq.Enumerable.Any<object>(t22);
            if (this.TopPilotsButton == 0) {
                x0 = t23;
                goto L_1F88740;
            }
            UnityEngine.UI.Selectable.set_interactable(this.TopPilotsButton, (t23 & 1));
            if (this.GodModeButton == 0) {
                x0 = this.GodModeButton;
                goto L_1F88740;
            }
            t24 = UnityEngine.Component.get_gameObject(this.GodModeButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t24;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F88554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t24;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F88554:
            if (*(0x3B07B16) != 0) goto L_1F88574;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F88574:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F88588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F88588:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F88740;
            }
            t25 = Pixelfactor.IP.Engine.GameController.get_ShouldShowGodModeButton(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t25 & 1) == 0) {
                x0 = t25;
                goto L_1F886A8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F885B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F885B8:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F885D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F885D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F885EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F885EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F88740;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1F88740;
            }
            t26 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t26 == 0) {
                x0 = t26;
                goto L_1F88740;
            }
            if (MEM8(t26 + 0x2F) == 0) {
                x0 = t26;
                goto L_1F886A8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F88624;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F88624:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F88640;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F88640:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F88654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F88654:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F88740;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1F88740;
            }
            t27 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t27;
                goto L_1F88688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t27;
            L_1F88688:
            t28 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t28 & 1) == 0) goto L_1F886D0;
            if (x20 != 0) {
                x1 = 1;
                goto L_1F886B0;
            }
            x0 = t28;
            x1 = 1;
            goto L_1F88740;
            L_1F886A8:
            if (x20 == 0) {
                x1 = 0;
                goto L_1F88740;
            }
            x1 = 0;
            L_1F886B0:
            UnityEngine.GameObject.SetActive(x20, x1);
            Pixelfactor.IP.UI.LogScreen.RefreshVolatile(this); // tail call
            return;
            L_1F886D0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F886E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F886E0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F886FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F886FC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F88710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F88710:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F88740;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1F88740;
            }
            t29 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t29 == 0) {
                x0 = t29;
                goto L_1F88740;
            }
            if (x20 != 0) {
                x1 = (MEM8(t29 + 0x29) != 0 ? 1 : 0);
                goto L_1F886B0;
            }
            x0 = t29;
            x1 = (MEM8(t29 + 0x29) != 0 ? 1 : 0);
            L_1F88740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88A84 Offset: 0x1F88A84
        public static void OnGodModeButtonClick()
        {
            if ((*(0x3B0AFE8) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F88AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AFE8) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F88AB4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F88AC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F88AC4:
            if (*(0x3B07B16) != 0) goto L_1F88AE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F88AE4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F88AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F88AF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F88B6C;
            }
            t1 = Pixelfactor.IP.Engine.GameController.get_IsGodModePurchased(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = t1;
                goto L_1F88B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t1;
            L_1F88B30:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F88B6C;
            if ((x19 & 1) == 0) goto L_1F88B5C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowGodModeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F88B5C:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowStoreScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_1F88B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88CC4 Offset: 0x1F88CC4
        protected override void update()
        {
            if ((*(0x3B0AFE9) & 1) != 0) {
                x19 = this;
                goto L_1F88CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.Refresh()));
            *(0x3B0AFE9) = 1;
            L_1F88CF0:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = RealTime.get_time();
            if (t1 <= (this.lastTimeUpdatedStats + ?)) goto L_1F88D4C;
            if (this.PlayerStatGenerator == 0) {
                x0 = this.PlayerStatGenerator;
                goto L_1F88D58;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.Refresh(this.PlayerStatGenerator);
            t2 = RealTime.get_time();
            this.lastTimeUpdatedStats = t2;
            Pixelfactor.IP.UI.LogScreen.RefreshVolatile(this); // tail call
            return;
            L_1F88D4C:
            return;
            L_1F88D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88934 Offset: 0x1F88934
        private void RefreshVolatile()
        {
            if ((*(0x3B0AFEA) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(System.Linq.Enumerable.Any<Person>()));
                goto L_1F88980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFEA) = 1;
            x21 = &slot(methodof(System.Linq.Enumerable.Any<Person>()));
            L_1F88980:
            t1 = Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.GetTopPilots(1);
            t2 = System.Linq.Enumerable.Any<object>(t1);
            if (this.TopPilotsButton == 0) {
                x0 = t2;
                goto L_1F88A80;
            }
            UnityEngine.UI.Selectable.set_interactable(this.TopPilotsButton, (t2 & 1));
            t3 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.PlayerHasAnyVisibleFleets(1);
            if (this.FleetsButton == 0) {
                x0 = t3;
                goto L_1F88A80;
            }
            UnityEngine.UI.Selectable.set_interactable(this.FleetsButton, (t3 & 1));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.BountyBoardButton;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F889EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.BountyBoardButton;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F889EC:
            if (*(0x3B067FB) != 0) goto L_1F88A0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F88A0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F88A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F88A28:
            t4 = Pixelfactor.IP.Engine.EngineExtensions.GetNearestBountyBoardToPlayer(MEM64(MEM64(x0 + 0xB8) + 0x10), 4);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F88A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t4;
            L_1F88A54:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t5;
                goto L_1F88A80;
            }
            UnityEngine.UI.Selectable.set_interactable(x19, (t5 & 1)); // tail call
            return;
            L_1F88A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88D5C Offset: 0x1F88D5C
        private void CargoPricesButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F88D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F88D80:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F88DA8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPricesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_1F88DA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88E78 Offset: 0x1F88E78
        private void TransactionsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F88EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F88EA4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F88EEC;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F88EEC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowTransactionsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1F88EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88FBC Offset: 0x1F88FBC
        private void MissionsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F88FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F88FE0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F89004;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowMissionsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F89004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89088 Offset: 0x1F89088
        private void FactionsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F890AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F890AC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F890D4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFactionsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_1F890D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89414 Offset: 0x1F89414
        private void PropertyButton_Activated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F89438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F89438:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F89460;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPropertyScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_1F89460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89544 Offset: 0x1F89544
        private void TopPilotsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F89568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F89568:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8958C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowTopPilotsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8958C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8963C Offset: 0x1F8963C
        private void MessagesButtonClick()
        {
        }

        // RVA: 0x1F89640 Offset: 0x1F89640
        private void ShowMessagesIfAny()
        {
            t1 = Pixelfactor.IP.UI.Screens.PlayerMessagesHelper.HasAnyMessages();
            if ((t1 & 1) == 0) goto L_1F89694;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1F89670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F89670:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8969C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowMessagesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F89694:
            Pixelfactor.IP.UI.LogScreen.ShowNoMessagesPopup(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8969C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89728 Offset: 0x1F89728
        private void ShowNoMessagesPopup()
        {
            if ((*(0x3B0AFEB) & 1) != 0) goto L_1F8974C;
            IL2CPP_RUNTIME_CLASS_INIT("You do not have any messages" /* string literal */);
            *(0x3B0AFEB) = 1;
            L_1F8974C:
            if (*(0x3B067FC) != 0) goto L_1F8976C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8976C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F897B0;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "You do not have any messages" /* string literal */, 1, 0, 5, 0, 0x202); // tail call
            return;
            L_1F897B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F896A0 Offset: 0x1F896A0
        private bool PlayerHasDisplaybleMessages()
        {
            return Pixelfactor.IP.UI.Screens.PlayerMessagesHelper.HasAnyMessages(); // tail call
        }

        // RVA: 0x1F897B4 Offset: 0x1F897B4
        private void ShowUniverseMapButtonActivated()
        {
            if ((*(0x3B0AFEC) & 1) != 0) {
                x0 = this;
                goto L_1F897F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LogScreen.<>c.<ShowUniverseMapButtonActivated>b__39_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LogScreen.<>c));
            *(0x3B0AFEC) = 1;
            L_1F897F8:
            if (*(0x3B067FC) != 0) goto L_1F89818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F89818:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F898D4;
            if (MEM32(typeof(Pixelfactor.IP.UI.LogScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.LogScreen.<>c);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x22 = &slot(typeof(Pixelfactor.IP.UI.LogScreen.<>c));
                goto L_1F89850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.LogScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.LogScreen.<>c);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x22 = &slot(typeof(Pixelfactor.IP.UI.LogScreen.<>c));
            L_1F89850:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F898B8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Action<UniverseMapScreen>));
                goto L_1F89874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Action<UniverseMapScreen>));
            L_1F89874:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F898D4;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.LogScreen.<>c.<ShowUniverseMapButtonActivated>b__39_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1F898B8:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(x19, x20, 0); // tail call
            return;
            L_1F898D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89BC8 Offset: 0x1F89BC8
        private void ShowSectorMapButtonActivated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1F89BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F89BEC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F89C10;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenWhenPilotting(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F89C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88848 Offset: 0x1F88848
        private void RefreshLevelText()
        {
            if ((*(0x3B0AFED) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F8888C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Lvl " /* string literal */);
            *(0x3B0AFED) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F8888C:
            local_c = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.LevelLabel;
                goto L_1F888A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.LevelLabel;
            L_1F888A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F88920;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F88930;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = t2;
                goto L_1F88930;
            }
            local_c = MEM32(MEM64(t2 + 0x4B0) + 0x5C);
            t3 = System.Int32.ToString((sp + 12));
            t4 = System.String.Concat("Lvl " /* string literal */, t3);
            if (this.LevelLabel == 0) {
                x0 = t4;
                goto L_1F88930;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.LevelLabel) + 0x5E8))(this.LevelLabel, t4, MEM64(MEM64(this.LevelLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_1F88920:
            return;
            L_1F88930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88778 Offset: 0x1F88778
        private bool ShouldShowFactionSettingsButton()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F887A8;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F887A8;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F887A8;
            }
            return MEM8(t2 + 0x2A);
            L_1F887A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88744 Offset: 0x1F88744
        private bool ShouldShowPropertyButton()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F88774;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1F88774;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F88774;
            }
            return MEM8(t2 + 0x29);
            L_1F88774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F887AC Offset: 0x1F887AC
        private void RefreshXpLabel()
        {
            if ((*(0x3B0AFEE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F887E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFEE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F887E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.XpLabel;
                goto L_1F887F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.XpLabel;
            L_1F887F4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F88838;
            t2 = Pixelfactor.IP.UI.LogScreen.CalculateXpLabelText(this);
            if (this.XpLabel == 0) {
                x0 = t2;
                goto L_1F88844;
            }
            goto MEM64(MEM64(this.XpLabel) + 0x5E8); // indirect jump / switch
            L_1F88838:
            return;
            L_1F88844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89D68 Offset: 0x1F89D68
        private string CalculateXpLabelText()
        {
            if ((*(0x3B0AFEF) & 1) != 0) {
                x20 = this;
                goto L_1F89DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("XP {0} / {1}" /* string literal */);
            *(0x3B0AFEF) = 1;
            L_1F89DBC:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F89EA4;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1F89EA4;
            }
            local_c = MEM32(MEM64(t1 + 0x4B0) + 0x58);
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F89EA4;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = MEM64(t2 + 0x4B0);
                goto L_1F89EA4;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.CanLevelUp(MEM64(t2 + 0x4B0));
            if ((t3 & 1) == 0) {
                x19 = x0;
                x21 = "XP {0} / {1}" /* string literal */;
                goto L_1F89E78;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F89EA4;
            }
            if (MEM64(t4 + 0x4B0) == 0) {
                x0 = MEM64(t4 + 0x4B0);
                goto L_1F89EA4;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.CalculateRemainingLevelUpXP(MEM64(t4 + 0x4B0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = x0;
                x20 = t5;
                x21 = "XP {0} / {1}" /* string literal */;
                goto L_1F89E64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = x0;
            x20 = t5;
            x21 = "XP {0} / {1}" /* string literal */;
            L_1F89E64:
            t6 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            x2 = t6;
            goto L_1F89E84;
            L_1F89E78:
            x2 = "-" /* string literal */;
            L_1F89E84:
            t7 = System.String.Format(x21, x19, x2);
            return t7;
            L_1F89EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89EA8 Offset: 0x1F89EA8
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) {
                x19 = this;
                goto L_1F89ED4;
            }
            return;
            L_1F89ED4:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1F89EE8 Offset: 0x1F89EE8
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
