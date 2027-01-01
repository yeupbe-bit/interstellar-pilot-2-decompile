// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Bounty
// TypeDefIndex: 865
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Bounty
{
    public class BountyScreen : EngineScreen
    {
        // ---- Fields ----
        private float lastChangedTime; // 0xB4
        public BountyScreenItemList ItemList; // 0xB8
        public FactionBountyBoard BountyBoard; // 0xC0
        public Button SetWaypointButton; // 0xC8
        public Button ViewButton; // 0xD0
        private static List<FactionBountyItem> itemCache; // 0x0
        public bool AutoDiscoverLocations; // 0xD8
        public Button ViewAllBountiesButton; // 0xE0
        public TextMeshProUGUI CurrentBountyBoardLabel; // 0xE8

        // ---- Methods ----

        // RVA: 0x1EA8490 Offset: 0x1EA8490
        protected override void awake()
        {
            if ((*(0x3B0A71A) & 1) != 0) {
                x19 = this;
                goto L_1EA8508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.SetWaypointButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.ViewAllBountiesButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.ViewButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<FactionBountyItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A71A) = 1;
            L_1EA8508:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.SetWaypointButton == 0) goto L_1EA8650;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA8650;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.SetWaypointButtonClick()));
            if (MEM64(this.SetWaypointButton + 0xF8) == 0) goto L_1EA8650;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetWaypointButton + 0xF8), x0);
            if (this.ViewButton == 0) goto L_1EA8650;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA8650;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.ViewButtonClick()));
            if (MEM64(this.ViewButton + 0xF8) == 0) goto L_1EA8650;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<FactionBountyItem>));
            if (x0 == 0) goto L_1EA8650;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_1EA8650;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0);
            if (this.ViewAllBountiesButton == 0) goto L_1EA8650;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA8650;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.ViewAllBountiesButtonClick()));
            if (MEM64(this.ViewAllBountiesButton + 0xF8) == 0) goto L_1EA8650;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewAllBountiesButton + 0xF8), x0); // tail call
            return;
            L_1EA8650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA8654 Offset: 0x1EA8654
        private void ItemList_SelectedItemChanged(ScrollList<FactionBountyItem> sender, FactionBountyItem oldItem, FactionBountyItem newItem)
        {
            if (newItem == 0) goto L_1EA8670;
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.RefreshViewButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.RefreshWaypointButtonEnabled(this); // tail call
            return;
            L_1EA8670:
            return;
        }

        // RVA: 0x1EA86C4 Offset: 0x1EA86C4
        private void ViewAllBountiesButtonClick()
        {
            if (this.ViewAllBountiesButton == 0) {
                x0 = this.ViewAllBountiesButton;
                goto L_1EA870C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewAllBountiesButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA870C;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            this.BountyBoard = 0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1EA870C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA8710 Offset: 0x1EA8710
        private void SetWaypointButtonClick()
        {
            if ((*(0x3B0A71B) & 1) != 0) {
                x19 = this;
                goto L_1EA8758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>.get_FirstSelectedItem()));
            *(0x3B0A71B) = 1;
            L_1EA8758:
            local_0 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA8834;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                goto L_1EA878C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            L_1EA878C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EA8824;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA8834;
            }
            if (this.ItemList == 0) {
                x0 = t3;
                goto L_1EA8834;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EA8834;
            }
            if (this.ItemList == 0) {
                x0 = t4;
                goto L_1EA8834;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t5 == 0) {
                x0 = t5;
                goto L_1EA8834;
            }
            local_0 = MEM64(t5 + 0x30);
            t6 = System.Nullable<Vector3>.get_Value(sp);
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = t6;
                goto L_1EA8834;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToSectorPosition(MEM64(t3 + 0x4B0), MEM64(t4 + 0x28), 1, 0);
            L_1EA8824:
            return;
            L_1EA8834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA8838 Offset: 0x1EA8838
        private void ViewButtonClick()
        {
            if ((*(0x3B0A71C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA8874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>.get_FirstSelectedItem()));
            *(0x3B0A71C) = 1;
            L_1EA8874:
            local_0 = 0;
            local_8 = 0;
            if (*(0x3B067FC) != 0) goto L_1EA8898;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA8898:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EA8928;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1EA8928;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA8928;
            }
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_1EA8928;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA8928;
            }
            local_0 = MEM64(t2 + 0x30);
            System.Nullable<Vector3>.get_Value(sp);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenShowingSectorPosition(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x28), 0);
            return;
            L_1EA8928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA892C Offset: 0x1EA892C
        protected override void refresh()
        {
            if ((*(0x3B0A71D) & 1) != 0) {
                x20 = this;
                goto L_1EA89B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>.get_ActiveItems()));
            *(0x3B0A71D) = 1;
            L_1EA89B0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.RefreshItems(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.RefreshWaypointButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.RefreshViewButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.RefreshCurrentBountyBoardLabel(this);
            if (this.ViewAllBountiesButton == 0) {
                x0 = this.ViewAllBountiesButton;
                goto L_1EA8C6C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewAllBountiesButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.BountyBoard;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EA8A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.BountyBoard;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EA8A18:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x19 == 0) {
                x0 = t2;
                goto L_1EA8C6C;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1));
            if (this.AutoDiscoverLocations == 0) goto L_1EA8C50;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA8A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA8A5C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1EA8A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1EA8A7C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EA8A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EA8A90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA8C6C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_1EA8ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_1EA8ABC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1EA8C50;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EA8AE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EA8AE0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EA8AFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EA8AFC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EA8B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EA8B10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA8C6C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1EA8C6C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(t5 + 0xA0);
                goto L_1EA8B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(t5 + 0xA0);
            L_1EA8B40:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1EA8C50;
            if (this.ItemList == 0) {
                x0 = t6;
                goto L_1EA8C6C;
            }
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                goto L_1EA8C6C;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.ItemList + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x25 = 1;
            L_1EA8B9C:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1EA8C44;
            }
            if (x26 == 0) {
                x0 = t8;
                goto L_1EA8B9C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x26 + 0x28);
                goto L_1EA8BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x26 + 0x28);
            L_1EA8BC8:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1EA8B9C;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EA8BEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EA8BEC:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EA8C00;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x25;
            L_1EA8C00:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EA8C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EA8C14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA8C70;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t10 == 0) {
                x0 = t10;
                goto L_1EA8C74;
            }
            if (MEM64(t10 + 0xA0) == 0) {
                x0 = MEM64(t10 + 0xA0);
                goto L_1EA8C78;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(MEM64(t10 + 0xA0), MEM64(x26 + 0x28));
            x0 = t11;
            goto L_1EA8B9C;
            L_1EA8C44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EA8C50:
            return;
            L_1EA8C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA8C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA8C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA8C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EA8CA0;
            L_1EA8CA0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EA8CD4;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_1EA8C50;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x19 = x0;
            L_1EA8CD4:
            x20 = 0;
            goto L_1EA8CE0;
            L_1EA8CE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1EA8CF8;
            _Unwind_Resume(x19);
            L_1EA8CF8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EA8D30 Offset: 0x1EA8D30
        private void RefreshCurrentBountyBoardLabel()
        {
            if ((*(0x3B0A71E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA8D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("All" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0A71E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA8D7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BountyBoard;
                goto L_1EA8D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BountyBoard;
            L_1EA8D90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA8E04;
            if (this.BountyBoard == 0) {
                x0 = t1;
                goto L_1EA8E54;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.BountyBoard + 0x20);
                goto L_1EA8DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.BountyBoard + 0x20);
            L_1EA8DC0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = this.CurrentBountyBoardLabel;
                goto L_1EA8E28;
            }
            if (this.BountyBoard == 0) {
                x0 = t2;
                goto L_1EA8E54;
            }
            if (MEM64(this.BountyBoard + 0x20) == 0) {
                x0 = MEM64(this.BountyBoard + 0x20);
                goto L_1EA8E54;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(MEM64(this.BountyBoard + 0x20), 0);
            if (this.CurrentBountyBoardLabel == 0) {
                x0 = t3;
                goto L_1EA8E54;
            }
            x20 = this.CurrentBountyBoardLabel;
            x8 = MEM64(this.CurrentBountyBoardLabel);
            goto L_1EA8E3C;
            L_1EA8E04:
            if (this.CurrentBountyBoardLabel == 0) {
                x0 = this.CurrentBountyBoardLabel;
                goto L_1EA8E54;
            }
            goto L_1EA8E48;
            L_1EA8E28:
            if (x20 == 0) goto L_1EA8E54;
            x8 = MEM64(x20);
            L_1EA8E3C:
            L_1EA8E48:
            goto MEM64(x8 + 0x558); // indirect jump / switch
            L_1EA8E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA8E58 Offset: 0x1EA8E58
        private IEnumerable<FactionBountyItem> GetBountyItemsFromBountyBoard(FactionBountyBoard bountyBoard)
        {
            if ((*(0x3B0A71F) & 1) != 0) {
                x0 = this;
                x1 = bountyBoard;
                x19 = bountyBoard;
                goto L_1EA8EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionBountyItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c.<GetBountyItemsFromBountyBoard>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
            *(0x3B0A71F) = 1;
            L_1EA8EAC:
            if (bountyBoard == 0) goto L_1EA8F5C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c);
                x19 = MEM64(bountyBoard + 0x28);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
                goto L_1EA8ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c);
            x19 = MEM64(bountyBoard + 0x28);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
            L_1EA8ED0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EA8F38;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<FactionBountyItem, bool>));
                goto L_1EA8EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<FactionBountyItem, bool>));
            L_1EA8EF4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EA8F5C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c.<GetBountyItemsFromBountyBoard>b__16_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1EA8F38:
            return System.Linq.Enumerable.Where<object>(x19, x20); // tail call
            L_1EA8F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA8D04 Offset: 0x1EA8D04
        private void RefreshItems()
        {
            t1 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.GetItems(this);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_1EA8D2C;
            }
            goto MEM64(MEM64(this.ItemList) + 0x1E8); // indirect jump / switch
            L_1EA8D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA8F60 Offset: 0x1EA8F60
        private IEnumerable<FactionBountyItem> GetItems()
        {
            if ((*(0x3B0A720) & 1) != 0) {
                x19 = this;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1EA9044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<FactionBountyItem, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionBountyItem, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c.<GetItems>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c.<GetItems>b__18_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
            *(0x3B0A720) = 1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_1EA9044:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = this.BountyBoard;
                goto L_1EA9060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = this.BountyBoard;
            L_1EA9060:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
                x23 = &slot(methodof(System.Linq.Enumerable.OrderByDescending<FactionBountyItem, int>()));
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
                x25 = &slot(typeof(System.Func<FactionBountyItem, int>));
                goto L_1EA9118;
            }
            t2 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.GetBountyItemsFromBountyBoard(t1, this.BountyBoard);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c) + 0xE0) != 0) {
                x19 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
                x23 = &slot(methodof(System.Linq.Enumerable.OrderByDescending<FactionBountyItem, int>()));
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
                x25 = &slot(typeof(System.Func<FactionBountyItem, int>));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c);
                goto L_1EA90B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
            x19 = t2;
            x22 = &slot(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            x23 = &slot(methodof(System.Linq.Enumerable.OrderByDescending<FactionBountyItem, int>()));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c));
            x25 = &slot(typeof(System.Func<FactionBountyItem, int>));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c);
            L_1EA90B8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1EA938C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1EA90D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_1EA90D8:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1EA93CC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c.<GetItems>b__18_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            x0 = (MEM64(MEM64(x24) + 0xB8) + 0x10);
            x20 = x0;
            goto L_1EA9384;
            L_1EA9118:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen);
                x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen));
                goto L_1EA9134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen);
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen));
            L_1EA9134:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1EA93CC;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1EA9164;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1EA9164:
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(x19);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA93CC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t3);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x19 = t4;
                goto L_1EA9194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x19 = t4;
            L_1EA9194:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) goto L_1EA92F4;
            if (x19 == 0) {
                x0 = t5;
                goto L_1EA93CC;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(x19);
            if ((t6 & 1) == 0) goto L_1EA92F4;
            if (MEM64(x19 + 0x170) == 0) {
                x0 = MEM64(x19 + 0x170);
                goto L_1EA93CC;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x19 + 0x170));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            x28 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.AddRange()));
            L_1EA91F8:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1EA92E0;
            }
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = t8;
                goto L_1EA93C4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x28);
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_1EA9224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x28);
            x21 = MEM64(MEM64(x8 + 0xB8));
            L_1EA9224:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1EA91F8;
            }
            if (MEM64(x21 + 0x28) == 0) {
                x0 = MEM64(x21 + 0x28);
                goto L_1EA93C8;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(MEM64(x21 + 0x28));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1EA91F8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0x28);
                goto L_1EA9260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(x21 + 0x28);
            L_1EA9260:
            t11 = UnityEngine.Object.op_Inequality(x20, x19);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1EA91F8;
            }
            if (MEM64(x21 + 0x28) == 0) {
                x0 = t11;
                goto L_1EA93D0;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x21 + 0x28) + 0x108);
                goto L_1EA9290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(MEM64(x21 + 0x28) + 0x108);
            L_1EA9290:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1EA91F8;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1EA92B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1EA92B8:
            t13 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.GetBountyItemsFromBountyBoard(x0, x20);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t13;
                x1 = t13;
                goto L_1EA93D4;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(MEM64(x0 + 0xB8)), t13);
            goto L_1EA91F8;
            L_1EA92E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EA92F4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1EA9308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1EA9308:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8));
                x8 = MEM64(x24);
                goto L_1EA9328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(MEM64(x0 + 0xB8));
            x8 = MEM64(x24);
            L_1EA9328:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1EA938C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1EA9348;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_1EA9348:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1EA93CC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.<>c.<GetItems>b__18_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            x0 = (MEM64(MEM64(x24) + 0xB8) + 0x18);
            x20 = x0;
            L_1EA9384:
            IL2CPP_WRITE_BARRIER(x0, x20);
            L_1EA938C:
            t14 = System.Linq.Enumerable.OrderByDescending<object, int>(x19, x20);
            t15 = System.Linq.Enumerable.ToList<object>(t14);
            return t15;
            L_1EA93C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA93C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA93CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA93D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA93D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EA940C;
            L_1EA940C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EA9448;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t16) == 0) goto L_1EA92F4;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x19 = x0;
            L_1EA9448:
            x20 = 0;
            goto L_1EA9454;
            L_1EA9454:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1EA9474;
            _Unwind_Resume(x19);
            L_1EA9474:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EA869C Offset: 0x1EA869C
        private void RefreshWaypointButtonEnabled()
        {
            t1 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.HasItemWithValidPosition(this);
            if (this.SetWaypointButton == 0) {
                x0 = t1;
                goto L_1EA86C0;
            }
            UnityEngine.UI.Selectable.set_interactable(this.SetWaypointButton, (t1 & 1)); // tail call
            return;
            L_1EA86C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9480 Offset: 0x1EA9480
        private bool HasItemWithValidPosition()
        {
            if ((*(0x3B0A721) & 1) != 0) {
                x19 = this;
                goto L_1EA94C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>.get_FirstSelectedItem()));
            *(0x3B0A721) = 1;
            L_1EA94C4:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1EA955C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA9550;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1EA955C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA955C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t2 + 0x28);
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>.get_FirstSelectedItem()));
                goto L_1EA9514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t2 + 0x28);
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>.get_FirstSelectedItem()));
            L_1EA9514:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EA954C;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1EA955C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EA955C;
            }
            x0 = (MEM8(t4 + 0x30) != 0 ? 1 : 0);
            goto L_1EA9550;
            L_1EA954C:
            x0 = 0;
            L_1EA9550:
            return x0;
            L_1EA955C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA8674 Offset: 0x1EA8674
        private void RefreshViewButtonEnabled()
        {
            t1 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreen.HasItemWithValidPosition(this);
            if (this.ViewButton == 0) {
                x0 = t1;
                goto L_1EA8698;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ViewButton, (t1 & 1)); // tail call
            return;
            L_1EA8698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9560 Offset: 0x1EA9560
        protected override void update()
        {
            if ((*(0x3B0A722) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EA9594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A722) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EA9594:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.BountyBoard;
                goto L_1EA95B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.BountyBoard;
            L_1EA95B4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA9604;
            if (this.lastChangedTime == 0) goto L_1EA95E8;
            if (this.BountyBoard == 0) {
                x0 = t1;
                goto L_1EA9610;
            }
            if (MEM32(this.BountyBoard + 0x18) <= this.lastChangedTime) goto L_1EA9604;
            L_1EA95E8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.BountyBoard == 0) goto L_1EA9610;
            this.lastChangedTime = MEM32(this.BountyBoard + 0x18);
            L_1EA9604:
            return;
            L_1EA9610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9614 Offset: 0x1EA9614
        public void .ctor()
        {
            this.AutoDiscoverLocations = 1;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EA9624 Offset: 0x1EA9624
        private static void .cctor()
        {
            if ((*(0x3B0A723) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<FactionBountyItem>));
                goto L_1EA966C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionBountyItem>));
            *(0x3B0A723) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<FactionBountyItem>));
            L_1EA966C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EA96BC;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen) + 0xB8), x0); // tail call
            return;
            L_1EA96BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
