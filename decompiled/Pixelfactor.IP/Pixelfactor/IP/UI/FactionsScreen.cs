// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 128
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class FactionsScreen : EngineScreen
    {
        // ---- Fields ----
        public int MaxFactionsInFriendsList; // 0xB4
        public Button CommsButton; // 0xB8
        public GameObject BountyPlacedOnPlayerRoot; // 0xC0
        public Text BountyPlacedOnPlayerLabel; // 0xC8
        public Text BountyPlacedOnFactionLabel; // 0xD0
        public FactionsScreenSorter Sorter; // 0xD8
        public Toggle ShowMinorFactionsToggle; // 0xE0
        public Toggle ShowBanditsToggle; // 0xE8
        public Toggle ShowFreelancersToggle; // 0xF0
        public TextMeshProUGUI FriendsLabel; // 0xF8
        public TextMeshProUGUI EnemiesLabel; // 0x100
        public Text FactionInfoDescriptionLabel; // 0x108
        public Text FactionWealthLabel; // 0x110
        public Text FactionPowerLabel; // 0x118
        public Text FactionReputationLabel; // 0x120
        public Text FactionInfoNameLabel; // 0x128
        public Text FactionTypeLabel; // 0x130
        public Text FactionHomeSectorLabel; // 0x138
        public Text FactionLeaderLabel; // 0x140
        public GameObject FactionReputationRoot; // 0x148
        public GameObject FactionTypeRoot; // 0x150
        public GameObject FactionInfoRoot; // 0x158
        public GameObject FactionHomeSectorRoot; // 0x160
        public FactionList ItemList; // 0x168
        public float MinOpinionBarScale; // 0x170
        public float EnemiesOpinionTheshold; // 0x174
        public float FriendsOpinionTheshold; // 0x178
        public string FactionsTextListWarText; // 0x180
        public string FactionsTextListAlliedText; // 0x188

        // ---- Methods ----

        // RVA: 0x1E6DDCC Offset: 0x1E6DDCC
        public bool get_ShowBandits()
        {
            if (this.ShowBanditsToggle == 0) {
                x0 = this;
                goto L_1E6DDE4;
            }
            return MEM8(this.ShowBanditsToggle + 0x118);
            L_1E6DDE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DDE8 Offset: 0x1E6DDE8
        public void set_ShowBandits(bool value)
        {
            if (this.ShowBanditsToggle == 0) {
                x0 = this.ShowBanditsToggle;
                x1 = value;
                goto L_1E6DE04;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ShowBanditsToggle, (value & 1)); // tail call
            return;
            L_1E6DE04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DE08 Offset: 0x1E6DE08
        public bool get_ShowFreelancers()
        {
            if (this.ShowFreelancersToggle == 0) {
                x0 = this;
                goto L_1E6DE20;
            }
            return MEM8(this.ShowFreelancersToggle + 0x118);
            L_1E6DE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DE24 Offset: 0x1E6DE24
        public void set_ShowFreelancers(bool value)
        {
            if (this.ShowFreelancersToggle == 0) {
                x0 = this.ShowFreelancersToggle;
                x1 = value;
                goto L_1E6DE40;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ShowFreelancersToggle, (value & 1)); // tail call
            return;
            L_1E6DE40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DE44 Offset: 0x1E6DE44
        public bool get_ShowMinorFactions()
        {
            if (this.ShowMinorFactionsToggle == 0) {
                x0 = this;
                goto L_1E6DE5C;
            }
            return MEM8(this.ShowMinorFactionsToggle + 0x118);
            L_1E6DE5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DE60 Offset: 0x1E6DE60
        public void set_ShowMinorFactions(bool value)
        {
            if (this.ShowMinorFactionsToggle == 0) {
                x0 = this.ShowMinorFactionsToggle;
                x1 = value;
                goto L_1E6DE7C;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ShowMinorFactionsToggle, (value & 1)); // tail call
            return;
            L_1E6DE7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DE80 Offset: 0x1E6DE80
        public Faction get_CurrentItem()
        {
            if ((*(0x3B0A462) & 1) != 0) {
                x19 = this;
                goto L_1E6DEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>.get_FirstSelectedItem()));
            *(0x3B0A462) = 1;
            L_1E6DEAC:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E6DECC;
            }
            return Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList); // tail call
            L_1E6DECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DED0 Offset: 0x1E6DED0
        protected override void awake()
        {
            if ((*(0x3B0A463) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Faction>));
                goto L_1E6DF38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.Sorter_Applying()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Faction>));
            *(0x3B0A463) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Faction>));
            L_1E6DF38:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E6DFDC;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_1E6DFDC;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler));
            if (x0 == 0) goto L_1E6DFDC;
            Pixelfactor.IP.UI.Controls.ListSorter.ListSorterApplyingHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.Sorter_Applying()));
            if (this.Sorter == 0) goto L_1E6DFDC;
            Pixelfactor.IP.UI.Controls.ListSorter.add_Applying(this.Sorter, x0); // tail call
            return;
            L_1E6DFDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DFE0 Offset: 0x1E6DFE0
        private void Sorter_Applying(ListSorter sender)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E6DFE8 Offset: 0x1E6DFE8
        protected override void start()
        {
            if ((*(0x3B0A464) & 1) != 0) {
                x19 = this;
                goto L_1E6E020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.CommsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A464) = 1;
            L_1E6E020:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            if (this.CommsButton == 0) goto L_1E6E084;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6E084;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.CommsButtonClick()));
            if (MEM64(this.CommsButton + 0xF8) == 0) goto L_1E6E084;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CommsButton + 0xF8), x0); // tail call
            return;
            L_1E6E084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6E088 Offset: 0x1E6E088
        private void CommsButtonClick()
        {
            if ((*(0x3B0A465) & 1) != 0) {
                x19 = this;
                goto L_1E6E0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A465) = 1;
            L_1E6E0C4:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t2 = Pixelfactor.IP.UI.FactionsScreen.CanOpenCommsWithFaction(t1, t1, (sp + 8));
            if ((t2 & 1) == 0) goto L_1E6E174;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6E0FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6E0FC:
            if (*(0x3B067FB) != 0) goto L_1E6E11C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6E11C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6E130;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6E130:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6E184;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x20 = t3;
                goto L_1E6E164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x20 = t3;
            L_1E6E164:
            Pixelfactor.IP.Engine.Comms.CommsHelper.OpenCommsWithHandler(this, x20);
            L_1E6E174:
            return;
            L_1E6E184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6E260 Offset: 0x1E6E260
        public void Init()
        {
            if ((*(0x3B0A466) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6E2AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.OnFilterChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A466) = 1;
            L_1E6E2AC:
            if (this.ShowMinorFactionsToggle == 0) goto L_1E6E394;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E6E394;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.OnFilterChanged()));
            if (MEM64(this.ShowMinorFactionsToggle + 0x110) == 0) goto L_1E6E394;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowMinorFactionsToggle + 0x110), x0);
            if (this.ShowFreelancersToggle == 0) goto L_1E6E394;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E6E394;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.OnFilterChanged()));
            if (MEM64(this.ShowFreelancersToggle + 0x110) == 0) goto L_1E6E394;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowFreelancersToggle + 0x110), x0);
            if (this.ShowBanditsToggle == 0) goto L_1E6E394;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E6E394;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.OnFilterChanged()));
            if (MEM64(this.ShowBanditsToggle + 0x110) == 0) goto L_1E6E394;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowBanditsToggle + 0x110), x0); // tail call
            return;
            L_1E6E394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6E398 Offset: 0x1E6E398
        private void OnFilterChanged(bool value)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E6E3C4;
            }
            goto MEM64(MEM64(this.ItemList) + 0x208); // indirect jump / switch
            L_1E6E3C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6E3C8 Offset: 0x1E6E3C8
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshItemList(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshCurrentItemData(this); // tail call
            return;
        }

        // RVA: 0x1E6E864 Offset: 0x1E6E864
        private void RefreshTotalFactionBounty()
        {
            if ((*(0x3B0A467) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1E6E898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A467) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1E6E898:
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t2 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnFaction(t1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.BountyPlacedOnFactionLabel;
                x20 = t2;
                goto L_1E6E8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.BountyPlacedOnFactionLabel;
            x20 = t2;
            L_1E6E8C4:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCreditsWithDashForZero(x20, 1);
            if (x19 == 0) {
                x0 = t3;
                goto L_1E6E8F8;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E6E8F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6E8FC Offset: 0x1E6E8FC
        private void RefreshBountyPlacedOnPlayer()
        {
            if ((*(0x3B0A468) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6E93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A468) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6E93C:
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6E95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E6E95C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E6E98C;
            t3 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t4 = Pixelfactor.IP.UI.FactionsScreen.ShouldShowBountyPlacedOnPlayerFaction(this, t3);
            x20 = t4;
            goto L_1E6E990;
            L_1E6E98C:
            x20 = 0;
            L_1E6E990:
            if (this.BountyPlacedOnPlayerRoot == 0) {
                x0 = this.BountyPlacedOnPlayerRoot;
                goto L_1E6EA48;
            }
            t5 = UnityEngine.GameObject.get_gameObject(this.BountyPlacedOnPlayerRoot);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6EA48;
            }
            UnityEngine.GameObject.SetActive(t5, (x20 & 1));
            if ((x20 & 1) == 0) goto L_1E6EA3C;
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E6EA48;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t6);
            t8 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t9 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnFactionByFaction(t7, t8);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.BountyPlacedOnPlayerLabel;
                x20 = t9;
                goto L_1E6EA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.BountyPlacedOnPlayerLabel;
            x20 = t9;
            L_1E6EA08:
            t10 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t10;
                goto L_1E6EA48;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E6EA3C:
            return;
            L_1E6EA48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6E3EC Offset: 0x1E6E3EC
        private void RefreshItemList()
        {
            if ((*(0x3B0A469) & 1) != 0) {
                x19 = this;
                goto L_1E6E44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshItemList>b__47_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Sort()));
            *(0x3B0A469) = 1;
            L_1E6E44C:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6E4F4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) goto L_1E6E4F4;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshItemList>b__47_0()));
            t2 = System.Linq.Enumerable.Where<object>(MEM64(t1 + 0x458), x0);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6E4F4;
            }
            System.Collections.Generic.List<object>.Sort(t3, this.Sorter);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E6E4F4;
            }
            goto MEM64(MEM64(this.ItemList) + 0x1E8); // indirect jump / switch
            L_1E6E4F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6EB70 Offset: 0x1E6EB70
        private bool ShouldShowFactionInList(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_1E6EC18;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t1 & 1) == 0) {
                x19 = this;
                x20 = faction;
                goto L_1E6EB9C;
            }
            L_1E6EB94:
            x0 = 1;
            goto L_1E6EBF8;
            L_1E6EB9C:
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6EC18;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = MEM64(t2 + 0x4B0);
                goto L_1E6EC18;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t2 + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6EC18;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(t3, faction);
            if ((t4 & 1) == 0) goto L_1E6EBF4;
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E6EC04;
            }
            if (this.ShowFreelancersToggle == 0) {
                x0 = t5;
                goto L_1E6EC18;
            }
            x8 = this.ShowFreelancersToggle;
            L_1E6EBE4:
            x0 = (MEM8(x8 + 0x118) != 0 ? 1 : 0);
            goto L_1E6EBF8;
            L_1E6EBF4:
            x0 = 0;
            L_1E6EBF8:
            return x0;
            L_1E6EC04:
            if (MEM32(faction + 0x1B4) != 0x40) goto L_1E6EC1C;
            if (this.ShowBanditsToggle != 0) {
                x8 = this.ShowBanditsToggle;
                goto L_1E6EBE4;
            }
            L_1E6EC18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E6EC1C:
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(faction);
            if ((t6 & 1) == 0) goto L_1E6EB94;
            if (this.ShowMinorFactionsToggle != 0) {
                x8 = this.ShowMinorFactionsToggle;
                goto L_1E6EBE4;
            }
            x0 = t6;
            goto L_1E6EC18;
        }

        // RVA: 0x1E6EC38 Offset: 0x1E6EC38
        private bool ShouldShowFactionInEnemiesOrAlliesList(Faction faction, Faction otherFaction, bool includeLocalFaction)
        {
            if ((*(0x3B0A46A) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = otherFaction;
                x2 = otherFaction;
                x20 = includeLocalFaction;
                x21 = faction;
                x3 = includeLocalFaction;
                goto L_1E6EC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Bandits" /* string literal */);
            *(0x3B0A46A) = 1;
            L_1E6EC70:
            if (otherFaction == 0) goto L_1E6ED00;
            t1 = System.String.op_Equality(MEM64(otherFaction + 0x1E8), "Bandits" /* string literal */);
            if ((t1 & 1) == 0) goto L_1E6EC98;
            x0 = t1;
            L_1E6EC90:
            x8 = 0;
            goto L_1E6ECEC;
            L_1E6EC98:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(otherFaction, faction);
            if (t2 == 1) {
                x0 = t2;
                goto L_1E6ECE8;
            }
            if ((includeLocalFaction & 1) != 0) goto L_1E6ECC4;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(otherFaction);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1E6EC90;
            }
            L_1E6ECC4:
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(otherFaction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E6ECE8;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(otherFaction);
            x0 = t5;
            x8 = (t5 ^ 1);
            goto L_1E6ECEC;
            L_1E6ECE8:
            x8 = 1;
            L_1E6ECEC:
            return (x8 & 1);
            L_1E6ED00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6ED04 Offset: 0x1E6ED04
        private void ItemList_SelectedItemChanged(ScrollList<Faction> sender, Faction oldItem, Faction newItem)
        {
            Pixelfactor.IP.UI.FactionsScreen.RefreshCurrentItemData(this); // tail call
            return;
        }

        // RVA: 0x1E6E4F8 Offset: 0x1E6E4F8
        private void RefreshCurrentItemData()
        {
            if ((*(0x3B0A46B) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E6E548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A46B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E6E548:
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FactionInfoRoot;
                x21 = t1;
                goto L_1E6E56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FactionInfoRoot;
            x21 = t1;
            L_1E6E56C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_1E6E860;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1));
            t3 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t4 = UnityEngine.Object.op_Inequality(t3, 0);
            if ((t4 & 1) == 0) goto L_1E6E7EC;
            Pixelfactor.IP.UI.FactionsScreen.RefreshTotalFactionBounty(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshBountyPlacedOnPlayer(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshCommsButtonEnabled(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshFriendsLabel(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshEnemiesLabel(this);
            if (this.FactionReputationRoot == 0) {
                x0 = this.FactionReputationRoot;
                goto L_1E6E860;
            }
            UnityEngine.GameObject.SetActive(this.FactionReputationRoot, 1);
            t5 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6E860;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(t5);
            if (this.FactionTypeRoot == 0) {
                x0 = t6;
                goto L_1E6E860;
            }
            UnityEngine.GameObject.SetActive(this.FactionTypeRoot, ((-t6) & 1));
            t7 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E6E860;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(t7);
            if (this.FactionHomeSectorRoot == 0) {
                x0 = t8;
                goto L_1E6E860;
            }
            UnityEngine.GameObject.SetActive(this.FactionHomeSectorRoot, ((-t8) & 1));
            t9 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E6E860;
            }
            if (this.FactionInfoNameLabel == 0) {
                x0 = t9;
                goto L_1E6E860;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.FactionInfoNameLabel) + 0x5E8))(this.FactionInfoNameLabel, MEM64(t9 + 0x1C0), MEM64(MEM64(this.FactionInfoNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t11 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E6E860;
            }
            if (this.FactionInfoDescriptionLabel == 0) {
                x0 = t11;
                goto L_1E6E860;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.FactionInfoDescriptionLabel) + 0x5E8))(this.FactionInfoDescriptionLabel, MEM64(t11 + 0x188), MEM64(MEM64(this.FactionInfoDescriptionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t13 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x20 = this.FactionWealthLabel;
                x21 = t13;
                goto L_1E6E6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x20 = this.FactionWealthLabel;
            x21 = t13;
            L_1E6E6C8:
            t14 = Pixelfactor.IP.Engine.FactionExtensions.GetWealthLevelDescription(x21);
            if (x20 == 0) {
                x0 = t14;
                goto L_1E6E860;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t14, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t16 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t17 = Pixelfactor.IP.Engine.FactionExtensions.GetPowerLevelDescription(t16);
            if (this.FactionPowerLabel == 0) {
                x0 = t17;
                goto L_1E6E860;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(this.FactionPowerLabel) + 0x5E8))(this.FactionPowerLabel, t17, MEM64(MEM64(this.FactionPowerLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t19 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t19 == 0) {
                x0 = t19;
                goto L_1E6E860;
            }
            t20 = Pixelfactor.IP.Engine.Factions.Faction.GetReputationDescription(t19);
            if (this.FactionReputationLabel == 0) {
                x0 = t20;
                goto L_1E6E860;
            }
            t21 = INDIRECT_CALL(MEM64(MEM64(this.FactionReputationLabel) + 0x5E8))(this.FactionReputationLabel, t20, MEM64(MEM64(this.FactionReputationLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t22 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t23 = Pixelfactor.IP.Engine.FactionExtensions.GetHomeSectorNameForPlayer(t22);
            if (this.FactionHomeSectorLabel == 0) {
                x0 = t23;
                goto L_1E6E860;
            }
            t24 = INDIRECT_CALL(MEM64(MEM64(this.FactionHomeSectorLabel) + 0x5E8))(this.FactionHomeSectorLabel, t23, MEM64(MEM64(this.FactionHomeSectorLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t25 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t25 == 0) {
                x0 = t25;
                goto L_1E6E860;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FactionLeaderLabel;
                x21 = MEM64(t25 + 0x88);
                goto L_1E6E7AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FactionLeaderLabel;
            x21 = MEM64(t25 + 0x88);
            L_1E6E7AC:
            t26 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t26 & 1) == 0) {
                x0 = t26;
                goto L_1E6E7FC;
            }
            t27 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t27 == 0) {
                x0 = t27;
                goto L_1E6E860;
            }
            if (MEM64(t27 + 0x88) == 0) {
                x0 = MEM64(t27 + 0x88);
                goto L_1E6E860;
            }
            t28 = Pixelfactor.IP.Engine.Person.GetNameAndTitleOrFullRank(MEM64(t27 + 0x88), 0);
            if (x20 != 0) {
                x1 = t28;
                goto L_1E6E80C;
            }
            x0 = t28;
            x1 = t28;
            goto L_1E6E860;
            L_1E6E7EC:
            return;
            L_1E6E7FC:
            if (x20 == 0) {
                x1 = "-" /* string literal */;
                goto L_1E6E860;
            }
            x1 = "-" /* string literal */;
            L_1E6E80C:
            t29 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t30 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t30 == 0) {
                x0 = t30;
                goto L_1E6E860;
            }
            t31 = Pixelfactor.IP.Engine.Factions.Faction.GetFactionTypeDescription(t30);
            if (this.FactionTypeLabel == 0) {
                x0 = t31;
                goto L_1E6E860;
            }
            goto MEM64(MEM64(this.FactionTypeLabel) + 0x5E8); // indirect jump / switch
            L_1E6E860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F354 Offset: 0x1E6F354
        private string GetFactionList(List<Faction> factions)
        {
            if ((*(0x3B0A46C) & 1) != 0) {
                x19 = factions;
                x20 = this;
                x23 = &slot(methodof(System.Linq.Enumerable.Count<Faction>()));
                goto L_1E6F410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Faction, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<GetFactionList>b__52_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" + {0} others" /* string literal */);
            *(0x3B0A46C) = 1;
            x23 = &slot(methodof(System.Linq.Enumerable.Count<Faction>()));
            L_1E6F410:
            t1 = System.Linq.Enumerable.Count<object>(factions);
            if (t1 == 0) goto L_1E6F534;
            t2 = System.Linq.Enumerable.Take<object>(factions, this.MaxFactionsInFriendsList);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, string>));
            if (x0 == 0) goto L_1E6F55C;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.<GetFactionList>b__52_0()));
            t3 = System.Linq.Enumerable.Select<object, object>(t2, x0);
            t4 = System.Linq.Enumerable.ToArray<object>(t3);
            t5 = System.String.Join(", " /* string literal */, t4);
            t6 = System.Linq.Enumerable.Count<object>(t2);
            if (factions == 0) {
                x0 = t6;
                goto L_1E6F55C;
            }
            if (t6 >= MEM32(factions + 0x18)) {
                x20 = t5;
                goto L_1E6F540;
            }
            t7 = System.Linq.Enumerable.Count<object>(t2);
            local_c = (MEM32(factions + 0x18) - t7);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format(" + {0} others" /* string literal */, x0);
            t9 = System.String.Concat(t5, t8);
            x20 = t9;
            goto L_1E6F540;
            L_1E6F534:
            x20 = "None" /* string literal */;
            L_1E6F540:
            return x20;
            L_1E6F55C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F560 Offset: 0x1E6F560
        private string GetColoredFactionListItemName(Faction currentFaction, Faction otherFaction)
        {
            if ((*(0x3B0A46D) & 1) != 0) {
                x19 = otherFaction;
                x20 = currentFaction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = this;
                goto L_1E6F5A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A46D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6F5A0:
            t1 = Pixelfactor.IP.UI.FactionsScreen.GetFactionListItemName(this, currentFaction, otherFaction);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6F5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1E6F5C8:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1E6F5E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1E6F5E8:
            if (MEM32(MEM64(x21) + 0xE0) == 0) {
                x0 = MEM64(x21);
                goto L_1E6F600;
            }
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            goto L_1E6F62C;
            L_1E6F600:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x0 = MEM64(x21);
                x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
                goto L_1E6F62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            L_1E6F62C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1E6F63C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1E6F63C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6F680;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t2;
                goto L_1E6F680;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x22, otherFaction, t2);
            return Pixelfactor.IP.UnityRichTextHelper.Color(x20, 0); // tail call
            L_1E6F680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F684 Offset: 0x1E6F684
        private string GetFactionListItemName(Faction currentFaction, Faction otherFaction)
        {
            if ((*(0x3B0A46E) & 1) != 0) {
                x0 = this;
                x1 = currentFaction;
                x19 = this;
                x2 = otherFaction;
                x20 = otherFaction;
                x21 = currentFaction;
                goto L_1E6F6BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B0A46E) = 1;
            L_1E6F6BC:
            if (currentFaction == 0) goto L_1E6F74C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(currentFaction, otherFaction);
            if ((t1 & 1) == 0) goto L_1E6F6EC;
            if (otherFaction == 0) {
                x0 = t1;
                goto L_1E6F74C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(otherFaction);
            x8 = (this + 0x180);
            goto L_1E6F718;
            L_1E6F6EC:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(currentFaction, otherFaction);
            if (otherFaction == 0) {
                x0 = t2;
                goto L_1E6F74C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(otherFaction);
            if ((t2 & 1) == 0) {
                x0 = t3;
                goto L_1E6F73C;
            }
            x8 = (this + 0x188);
            L_1E6F718:
            return System.String.Concat(t3, " " /* string literal */, MEM64(x8)); // tail call
            L_1E6F73C:
            return x0;
            L_1E6F74C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F750 Offset: 0x1E6F750
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshBountyPlacedOnPlayer(this);
            Pixelfactor.IP.UI.FactionsScreen.RefreshCommsButtonEnabled(this); // tail call
            return;
        }

        // RVA: 0x1E6ED08 Offset: 0x1E6ED08
        private void RefreshCommsButtonEnabled()
        {
            if ((*(0x3B0A46F) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6ED40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A46F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E6ED40:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.CommsButton;
                x21 = t1;
                goto L_1E6ED68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.CommsButton;
            x21 = t1;
            L_1E6ED68:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E6ED98;
            t3 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            t4 = Pixelfactor.IP.UI.FactionsScreen.CanOpenCommsWithFaction(t3, t3, (sp + 8));
            if (x19 != 0) {
                x0 = t4;
                goto L_1E6EDA0;
            }
            x0 = t4;
            goto L_1E6EDC0;
            L_1E6ED98:
            if (x19 == 0) {
                x0 = 0;
                goto L_1E6EDC0;
            }
            x0 = 0;
            L_1E6EDA0:
            UnityEngine.UI.Selectable.set_interactable(x19, (x0 & 1));
            return;
            L_1E6EDC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6E188 Offset: 0x1E6E188
        private bool CanOpenCommsWithFaction(Faction currentItem, out ICommsHandler handler)
        {
            if ((*(0x3B0A470) & 1) != 0) {
                x19 = handler;
                x2 = handler;
                x20 = currentItem;
                goto L_1E6E1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A470) = 1;
            L_1E6E1C4:
            MEM64(handler) = 0;
            IL2CPP_WRITE_BARRIER(handler, 0);
            if (currentItem == 0) goto L_1E6E25C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(currentItem);
            if ((t1 & 1) != 0) goto L_1E6E24C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(currentItem + 0x88);
                goto L_1E6E204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(currentItem + 0x88);
            L_1E6E204:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E6E24C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x20 = MEM64(currentItem + 0x88);
                goto L_1E6E234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x20 = MEM64(currentItem + 0x88);
            L_1E6E234:
            return Pixelfactor.IP.Engine.Comms.CommsHelper.TryGetCommsHandlerFromPerson(x20, handler); // tail call
            L_1E6E24C:
            return 0;
            L_1E6E25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6EA4C Offset: 0x1E6EA4C
        private bool ShouldShowBountyPlacedOnPlayerFaction(Faction selectedFaction)
        {
            if ((*(0x3B0A471) & 1) != 0) {
                x1 = selectedFaction;
                x19 = selectedFaction;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E6EA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A471) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E6EA88:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E6EA98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E6EA98:
            t1 = UnityEngine.Object.op_Inequality(selectedFaction, 0);
            if ((t1 & 1) == 0) goto L_1E6EB58;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6EB6C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_1E6EAD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_1E6EAD8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E6EB58;
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6EB6C;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t5);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t6;
                goto L_1E6EB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t6;
            L_1E6EB18:
            t7 = UnityEngine.Object.op_Inequality(selectedFaction, x21);
            if ((t7 & 1) == 0) goto L_1E6EB58;
            t8 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E6EB6C;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t8);
            t10 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnFactionByFaction(t9, selectedFaction);
            x0 = (t10 > 0 ? 1 : 0);
            goto L_1E6EB5C;
            L_1E6EB58:
            x0 = 0;
            L_1E6EB5C:
            return x0;
            L_1E6EB6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F08C Offset: 0x1E6F08C
        private void RefreshEnemiesLabel()
        {
            if ((*(0x3B0A472) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6F158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Faction, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<Faction, long>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshEnemiesLabel>b__61_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshEnemiesLabel>b__61_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, long>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<>c.<RefreshEnemiesLabel>b__61_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A472) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E6F158:
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.EnemiesLabel;
                x21 = t1;
                goto L_1E6F17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.EnemiesLabel;
            x21 = t1;
            L_1E6F17C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E6F31C;
            }
            t3 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6F350;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetKnownFactionsWithOpinionLessThan(t3, 0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) goto L_1E6F350;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshEnemiesLabel>b__61_0()));
            t5 = System.Linq.Enumerable.Where<object>(t4, x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, int>));
            if (x0 == 0) goto L_1E6F350;
            System.Func<object, int>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshEnemiesLabel>b__61_1()));
            t6 = System.Linq.Enumerable.OrderByDescending<object, int>(t5, x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c) + 0xE0) != 0) {
                x21 = t6;
                x24 = &slot(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.FactionsScreen.<>c);
                goto L_1E6F26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
            x21 = t6;
            x24 = &slot(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.FactionsScreen.<>c);
            L_1E6F26C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E6F2D8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Faction, long>));
                goto L_1E6F294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<Faction, long>));
            x8 = MEM64(x24);
            L_1E6F294:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6F350;
            System.Func<object, long>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.FactionsScreen.<>c.<RefreshEnemiesLabel>b__61_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1E6F2D8:
            t7 = System.Linq.Enumerable.ThenBy<object, long>(x21, x22);
            t8 = System.Linq.Enumerable.ToList<object>(t7);
            t9 = Pixelfactor.IP.UI.FactionsScreen.GetFactionList(this, t8);
            if (x20 == 0) {
                x0 = t9;
                goto L_1E6F350;
            }
            x8 = MEM64(x20);
            goto L_1E6F330;
            L_1E6F31C:
            if (x20 == 0) goto L_1E6F350;
            x8 = MEM64(x20);
            L_1E6F330:
            goto MEM64(x8 + 0x558); // indirect jump / switch
            L_1E6F350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6EDC4 Offset: 0x1E6EDC4
        private void RefreshFriendsLabel()
        {
            if ((*(0x3B0A473) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6EE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Faction, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<Faction, long>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshFriendsLabel>b__62_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshFriendsLabel>b__62_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, long>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionsScreen.<>c.<RefreshFriendsLabel>b__62_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A473) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E6EE90:
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FriendsLabel;
                x21 = t1;
                goto L_1E6EEB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FriendsLabel;
            x21 = t1;
            L_1E6EEB4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E6F054;
            }
            t3 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6F088;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetKnownFactionsWithOpinionGreaterThan(t3, 0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) goto L_1E6F088;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshFriendsLabel>b__62_0()));
            t5 = System.Linq.Enumerable.Where<object>(t4, x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, int>));
            if (x0 == 0) goto L_1E6F088;
            System.Func<object, int>.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionsScreen.<RefreshFriendsLabel>b__62_1()));
            t6 = System.Linq.Enumerable.OrderByDescending<object, int>(t5, x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c) + 0xE0) != 0) {
                x21 = t6;
                x24 = &slot(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.FactionsScreen.<>c);
                goto L_1E6EFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
            x21 = t6;
            x24 = &slot(typeof(Pixelfactor.IP.UI.FactionsScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.FactionsScreen.<>c);
            L_1E6EFA4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E6F010;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Faction, long>));
                goto L_1E6EFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<Faction, long>));
            x8 = MEM64(x24);
            L_1E6EFCC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6F088;
            System.Func<object, long>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.FactionsScreen.<>c.<RefreshFriendsLabel>b__62_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_1E6F010:
            t7 = System.Linq.Enumerable.ThenBy<object, long>(x21, x22);
            t8 = System.Linq.Enumerable.ToList<object>(t7);
            t9 = Pixelfactor.IP.UI.FactionsScreen.GetFactionList(this, t8);
            if (x20 == 0) {
                x0 = t9;
                goto L_1E6F088;
            }
            x8 = MEM64(x20);
            goto L_1E6F068;
            L_1E6F054:
            if (x20 == 0) goto L_1E6F088;
            x8 = MEM64(x20);
            L_1E6F068:
            goto MEM64(x8 + 0x558); // indirect jump / switch
            L_1E6F088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F774 Offset: 0x1E6F774
        public FactionsSortMode get_SortMode()
        {
            if (this.Sorter == 0) {
                x0 = this;
                goto L_1E6F78C;
            }
            return MEM32(this.Sorter + 0x24);
            L_1E6F78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F790 Offset: 0x1E6F790
        public void set_SortMode(FactionsSortMode value)
        {
            if (this.Sorter == 0) {
                x0 = this.Sorter;
                x1 = value;
                goto L_1E6F7AC;
            }
            goto MEM64(MEM64(this.Sorter) + 0x188); // indirect jump / switch
            L_1E6F7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F7B0 Offset: 0x1E6F7B0
        public void .ctor()
        {
            if ((*(0x3B0A474) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot("(Allied)" /* string literal */);
                x21 = &slot("<sprite index= 0>" /* string literal */);
                goto L_1E6F7FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("<sprite index= 0>" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("(Allied)" /* string literal */);
            *(0x3B0A474) = 1;
            x20 = &slot("(Allied)" /* string literal */);
            x21 = &slot("<sprite index= 0>" /* string literal */);
            L_1E6F7FC:
            this.MaxFactionsInFriendsList = 15;
            this.MinOpinionBarScale = *(0x2B42050);
            this.FriendsOpinionTheshold = 0x3e800000;
            this.FactionsTextListWarText = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x180), MEM64(x21));
            this.FactionsTextListAlliedText = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x188), MEM64(x20));
            MEM8(this + 0xB1) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E6F858 Offset: 0x1E6F858
        private bool <RefreshItemList>b__47_0(Faction e)
        {
            return Pixelfactor.IP.UI.FactionsScreen.ShouldShowFactionInList(this, e); // tail call
        }

        // RVA: 0x1E6F85C Offset: 0x1E6F85C
        private string <GetFactionList>b__52_0(Faction e)
        {
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            return Pixelfactor.IP.UI.FactionsScreen.GetColoredFactionListItemName(this, t1, e); // tail call
        }

        // RVA: 0x1E6F888 Offset: 0x1E6F888
        private bool <RefreshEnemiesLabel>b__61_0(Faction e)
        {
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            return Pixelfactor.IP.UI.FactionsScreen.ShouldShowFactionInEnemiesOrAlliesList(t1, t1, e, 1); // tail call
        }

        // RVA: 0x1E6F8A8 Offset: 0x1E6F8A8
        private int <RefreshEnemiesLabel>b__61_1(Faction e)
        {
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6F8D0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(t1, e);
            return (t2 & 1);
            L_1E6F8D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6F8D4 Offset: 0x1E6F8D4
        private bool <RefreshFriendsLabel>b__62_0(Faction e)
        {
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            return Pixelfactor.IP.UI.FactionsScreen.ShouldShowFactionInEnemiesOrAlliesList(t1, t1, e, 1); // tail call
        }

        // RVA: 0x1E6F8F4 Offset: 0x1E6F8F4
        private int <RefreshFriendsLabel>b__62_1(Faction e)
        {
            t1 = Pixelfactor.IP.UI.FactionsScreen.get_CurrentItem(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6F91C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(t1, e);
            return (t2 & 1);
            L_1E6F91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
