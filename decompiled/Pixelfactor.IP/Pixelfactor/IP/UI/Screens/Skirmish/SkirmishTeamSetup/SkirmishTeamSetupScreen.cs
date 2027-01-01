// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup
// TypeDefIndex: 511
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup
{
    public class SkirmishTeamSetupScreen : ScreenBase
    {
        // ---- Fields ----
        public Text MaxShipsText; // 0xA8
        public Button SetAsPlayerButton; // 0xB0
        public Button AddShipButton; // 0xB8
        public SkirmishTeamSetupShipList AvailableShipList; // 0xC0
        public Button ClearButton; // 0xC8
        private int editedTeamIndex; // 0xD0
        public Button RemoveShipButton; // 0xD8
        public SkirmishTeamSetupShipList SelectedShipList; // 0xE0
        public Button ShipInfoButton; // 0xE8
        private SkirmishSetupScreen skirmishSetupUI; // 0xF0
        public Text TeamLabel; // 0xF8
        private bool <IncludeCustomVariants>k__BackingField; // 0x100
        private List<CustomUnitVariant> <LoadedCustomUnitVariants>k__BackingField; // 0x108

        // ---- Methods ----

        // RVA: 0x21B7530 Offset: 0x21B7530
        public bool get_IncludeCustomVariants()
        {
            return this.<IncludeCustomVariants>k__BackingField;
        }

        // RVA: 0x21B7538 Offset: 0x21B7538
        public void set_IncludeCustomVariants(bool value)
        {
            this.<IncludeCustomVariants>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x21B7544 Offset: 0x21B7544
        public List<CustomUnitVariant> get_LoadedCustomUnitVariants()
        {
            return this.<LoadedCustomUnitVariants>k__BackingField;
        }

        // RVA: 0x21B754C Offset: 0x21B754C
        public void set_LoadedCustomUnitVariants(List<CustomUnitVariant> value)
        {
            this.<LoadedCustomUnitVariants>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x108), value); // tail call
            return;
        }

        // RVA: 0x21B755C Offset: 0x21B755C
        public SkirmishShipItem get_CurrentShipType()
        {
            if ((*(0x3B0C352) & 1) != 0) {
                x19 = this;
                goto L_21B7588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            *(0x3B0C352) = 1;
            L_21B7588:
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B75C4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.SelectedShipList);
            if (t1 == 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
                goto L_21B75BC;
            }
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B75C4;
            }
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            L_21B75AC:
            return Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.SelectedShipList); // tail call
            L_21B75BC:
            if (this.AvailableShipList != 0) goto L_21B75AC;
            x0 = this.AvailableShipList;
            L_21B75C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B75C8 Offset: 0x21B75C8
        public void LoadAvailableShipData()
        {
            if ((*(0x3B0C353) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
                goto L_21B7670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<SkirmishTeamParamsItem, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishTeamParamsItem, SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<SkirmishTeamParamsItem, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<LoadAvailableShipData>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<LoadAvailableShipData>b__21_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<LoadAvailableShipData>b__21_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
            *(0x3B0C353) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
            L_21B7670:
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.GetAvailableShips(this.<IncludeCustomVariants>k__BackingField, this.<LoadedCustomUnitVariants>k__BackingField);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_21B7698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_21B7698:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                x24 = &slot(typeof(System.Func<SkirmishTeamParamsItem, int>));
                goto L_21B7704;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<SkirmishTeamParamsItem, int>));
                goto L_21B76C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x24 = &slot(typeof(System.Func<SkirmishTeamParamsItem, int>));
            x8 = MEM64(x23);
            L_21B76C0:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21B78A8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<LoadAvailableShipData>b__21_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21B7704:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_21B7738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_21B7738:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21B779C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_21B7758;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_21B7758:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21B78A8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<LoadAvailableShipData>b__21_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21B779C:
            t3 = System.Linq.Enumerable.ThenBy<object, int>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x23);
                goto L_21B77D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            x8 = MEM64(x23);
            L_21B77D0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_21B783C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
                goto L_21B77F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<SkirmishTeamParamsItem, SkirmishShipItem>));
            x8 = MEM64(x23);
            L_21B77F8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B78A8;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<LoadAvailableShipData>b__21_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_21B783C:
            t4 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t5 = System.Linq.Enumerable.ToList<object>(t4);
            if (this.AvailableShipList == 0) {
                x0 = t5;
                goto L_21B78A8;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.AvailableShipList) + 0x1E8))(this.AvailableShipList, t5, MEM64(MEM64(this.AvailableShipList) + 0x1F0), x3, x4, x5, x6, x7);
            if (this.AvailableShipList == 0) {
                x0 = this.AvailableShipList;
                goto L_21B78A8;
            }
            goto MEM64(MEM64(this.AvailableShipList) + 0x208); // indirect jump / switch
            L_21B78A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B78AC Offset: 0x21B78AC
        public void ClearShipSelection()
        {
            if ((*(0x3B0C354) & 1) != 0) {
                x19 = this;
                goto L_21B78D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.ClearActiveItems()));
            *(0x3B0C354) = 1;
            L_21B78D8:
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B78F8;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(this.SelectedShipList); // tail call
            return;
            L_21B78F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B78FC Offset: 0x21B78FC
        protected override void awake()
        {
            if ((*(0x3B0C355) & 1) != 0) {
                x19 = this;
                goto L_21B7934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.SetAsPlayerButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C355) = 1;
            L_21B7934:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.SetAsPlayerButton == 0) goto L_21B7998;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B7998;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.SetAsPlayerButtonClick()));
            if (MEM64(this.SetAsPlayerButton + 0xF8) == 0) goto L_21B7998;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetAsPlayerButton + 0xF8), x0); // tail call
            return;
            L_21B7998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B799C Offset: 0x21B799C
        protected override void onEnable()
        {
            if ((*(0x3B0C356) & 1) != 0) {
                x19 = this;
                goto L_21B79EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.SelectFirstItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            *(0x3B0C356) = 1;
            L_21B79EC:
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            if (this.AvailableShipList == 0) {
                x0 = this.AvailableShipList;
                goto L_21B7A54;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableShipList);
            if (t1 == 0) goto L_21B7A20;
            L_21B7A14:
            return;
            L_21B7A20:
            if (this.AvailableShipList == 0) {
                x0 = this.AvailableShipList;
                goto L_21B7A54;
            }
            if (MEM64(this.AvailableShipList + 0x40) == 0) {
                x0 = this.AvailableShipList;
                goto L_21B7A54;
            }
            if (MEM32(MEM64(this.AvailableShipList + 0x40) + 0x18) < 1) goto L_21B7A14;
            Pixelfactor.IP.UI.ScrollList<object>.SelectFirstItem(this.AvailableShipList); // tail call
            return;
            L_21B7A54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B7A58 Offset: 0x21B7A58
        protected override void start()
        {
            if ((*(0x3B0C357) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21B7B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<SkirmishShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.AddShip()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.AvailableShipList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.ClearShipSelection()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.RemoveShip()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.SelectedShipList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.ShowShipInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("(Max {0} ships)" /* string literal */);
            *(0x3B0C357) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21B7B24:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ClearButton;
                goto L_21B7B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ClearButton;
            L_21B7B44:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_21B7BA8;
            }
            if (this.ClearButton == 0) {
                x0 = t1;
                goto L_21B7E14;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21B7E14;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.ClearShipSelection()));
            if (MEM64(this.ClearButton + 0xF8) == 0) goto L_21B7E14;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearButton + 0xF8), x0);
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_21B7BA8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ShipInfoButton;
                goto L_21B7BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ShipInfoButton;
            L_21B7BBC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21B7C18;
            if (this.ShipInfoButton == 0) {
                x0 = t2;
                goto L_21B7E14;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B7E14;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.ShowShipInfo()));
            if (MEM64(this.ShipInfoButton + 0xF8) == 0) goto L_21B7E14;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShipInfoButton + 0xF8), x0);
            L_21B7C18:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<SkirmishShipItem>));
            if (x0 == 0) goto L_21B7E14;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.AvailableShipList_SelectedItemChanged()));
            if (this.AvailableShipList == 0) goto L_21B7E14;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.AvailableShipList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<SkirmishShipItem>));
            if (x0 == 0) goto L_21B7E14;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.SelectedShipList_SelectedItemChanged()));
            if (this.SelectedShipList == 0) goto L_21B7E14;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.SelectedShipList, x0);
            if (this.AddShipButton == 0) goto L_21B7E14;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B7E14;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.AddShip()));
            if (MEM64(this.AddShipButton + 0xF8) == 0) goto L_21B7E14;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AddShipButton + 0xF8), x0);
            if (this.RemoveShipButton == 0) goto L_21B7E14;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B7E14;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.RemoveShip()));
            if (MEM64(this.RemoveShipButton + 0xF8) == 0) goto L_21B7E14;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveShipButton + 0xF8), x0);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.LoadAvailableShipData(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = this.MaxShipsText;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B7D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = this.MaxShipsText;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B7D5C:
            if (*(0x3B07B16) != 0) goto L_21B7D7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21B7D7C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21B7D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21B7D90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B7E14;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B7E14;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B7E14;
            local_c = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x1C);
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("(Max {0} ships)" /* string literal */, x0);
            if (x19 == 0) {
                x0 = t3;
                goto L_21B7E14;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x5E8))(x19, t3, MEM64(MEM64(x19) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_21B7E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B7E18 Offset: 0x21B7E18
        public SkirmishSetupScreen get_SkirmishSetupUI()
        {
            return this.skirmishSetupUI;
        }

        // RVA: 0x21B6660 Offset: 0x21B6660
        public void set_SkirmishSetupUI(SkirmishSetupScreen value)
        {
            if ((*(0x3B0C358) & 1) != 0) {
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21B66E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishShipItem, SkirmishShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishShipItem, SkirmishShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeam>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishTeam>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<set_SkirmishSetupUI>b__28_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
            *(0x3B0C358) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21B66E8:
            this.skirmishSetupUI = value;
            IL2CPP_WRITE_BARRIER((this + 0xF0), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0xF0));
                x21 = (this + 0xF0);
                goto L_21B6710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0xF0));
            x21 = (this + 0xF0);
            L_21B6710:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B6864;
            if (MEM64(x21) == 0) {
                x0 = t1;
                goto L_21B6878;
            }
            if (MEM64(MEM64(x21) + 0x128) == 0) {
                x0 = t1;
                goto L_21B6878;
            }
            if (MEM64(MEM64(MEM64(x21) + 0x128) + 0x40) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0x128) + 0x40);
                goto L_21B6878;
            }
            t2 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(MEM64(x21) + 0x128) + 0x40), MEM64(MEM64(x21) + 0xE8));
            this.editedTeamIndex = t2;
            if (this.skirmishSetupUI == 0) {
                x0 = t2;
                goto L_21B6878;
            }
            if (MEM64(this.skirmishSetupUI + 0xE8) == 0) {
                x0 = t2;
                goto L_21B6878;
            }
            if (this.TeamLabel == 0) {
                x0 = this.TeamLabel;
                goto L_21B6878;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.TeamLabel) + 0x5E8))(this.TeamLabel, MEM64(MEM64(this.skirmishSetupUI + 0xE8) + 0x18), MEM64(MEM64(this.TeamLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.skirmishSetupUI == 0) {
                x0 = this.skirmishSetupUI;
                goto L_21B6878;
            }
            t4 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.GetTeamShips(this.skirmishSetupUI, this.editedTeamIndex);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c) + 0xE0) != 0) {
                x20 = this.SelectedShipList;
                x21 = t4;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c);
                goto L_21B67B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
            x20 = this.SelectedShipList;
            x21 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c);
            L_21B67B8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_21B6824;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SkirmishShipItem, SkirmishShipItem>));
                goto L_21B67E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<SkirmishShipItem, SkirmishShipItem>));
            x8 = MEM64(x24);
            L_21B67E0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B6878;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.<>c.<set_SkirmishSetupUI>b__28_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x20), x0);
            x22 = x0;
            L_21B6824:
            t5 = System.Linq.Enumerable.Select<object, object>(x21, x22);
            if (x20 == 0) {
                x0 = t5;
                goto L_21B6878;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1E8))(x20, t5, MEM64(MEM64(x20) + 0x1F0), x3, x4, x5, x6, x7);
            if (this.SelectedShipList == 0) {
                x0 = t6;
                goto L_21B6878;
            }
            MEM32(this.SelectedShipList + 0xF8) = this.editedTeamIndex;
            L_21B6864:
            return;
            L_21B6878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B7E20 Offset: 0x21B7E20
        protected override void update()
        {
            if ((*(0x3B0C359) & 1) != 0) {
                x19 = this;
                goto L_21B7E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_SelectedIndex()));
            *(0x3B0C359) = 1;
            L_21B7E4C:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B7E94;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SelectedIndex(this.SelectedShipList);
            if (this.SetAsPlayerButton == 0) {
                x0 = t1;
                goto L_21B7E94;
            }
            UnityEngine.UI.Selectable.set_interactable(this.SetAsPlayerButton, (t1 > 0 ? 1 : 0)); // tail call
            return;
            L_21B7E94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B7E98 Offset: 0x21B7E98
        protected override void refresh()
        {
            if ((*(0x3B0C35A) & 1) != 0) {
                x19 = this;
                goto L_21B7EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.Refresh()));
            *(0x3B0C35A) = 1;
            L_21B7EC4:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.AvailableShipList == 0) {
                x0 = this.AvailableShipList;
                goto L_21B7F08;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.AvailableShipList);
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B7F08;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.SelectedShipList);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.RefreshButtons(this); // tail call
            return;
            L_21B7F08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B80EC Offset: 0x21B80EC
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0C35B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21B812C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_ActiveItems()));
            *(0x3B0C35B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21B812C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.skirmishSetupUI;
                goto L_21B8140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.skirmishSetupUI;
            L_21B8140:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B8174;
            if (((this.editedTeamIndex >> 31) & 1) != 0) goto L_21B8174;
            if (this.SelectedShipList == 0) {
                x0 = t1;
                x1 = this.editedTeamIndex;
                goto L_21B8188;
            }
            if (this.skirmishSetupUI == 0) {
                x0 = this.skirmishSetupUI;
                x1 = this.editedTeamIndex;
                goto L_21B8188;
            }
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.SetTeamShips(this.skirmishSetupUI, this.editedTeamIndex, MEM64(this.SelectedShipList + 0x40));
            L_21B8174:
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
            L_21B8188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B818C Offset: 0x21B818C
        private void RefreshShipInfoButton()
        {
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.get_CurrentShipType(this);
            if (this.ShipInfoButton == 0) {
                x0 = t1;
                goto L_21B81B4;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ShipInfoButton, (t1 != 0 ? 1 : 0)); // tail call
            return;
            L_21B81B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B81B8 Offset: 0x21B81B8
        private void RemoveShip()
        {
            if ((*(0x3B0C35C) & 1) != 0) {
                x19 = this;
                goto L_21B823C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.SelectFirstItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.set_FirstSelectedItem()));
            *(0x3B0C35C) = 1;
            L_21B823C:
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B8328;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.SelectedShipList);
            if (MEM64(this.SelectedShipList + 0x40) == 0) {
                x0 = t1;
                goto L_21B8328;
            }
            t2 = System.Collections.Generic.List<object>.IndexOf(MEM64(this.SelectedShipList + 0x40), t1);
            if (this.SelectedShipList == 0) {
                x0 = t2;
                goto L_21B8328;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.SelectedShipList);
            Pixelfactor.IP.UI.ScrollList<object>.Remove(this.SelectedShipList, t3);
            if (this.SelectedShipList == 0) goto L_21B8328;
            if (MEM64(this.SelectedShipList + 0x40) == 0) {
                x0 = MEM64(this.SelectedShipList + 0x40);
                goto L_21B8328;
            }
            if ((((t2 > (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) : t2) >> 31) & 1) != 0) {
                x1 = (t2 > (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) : t2);
                goto L_21B8304;
            }
            if ((t2 > (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) : t2) >= MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18)) {
                x1 = (t2 > (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) : t2);
                goto L_21B8304;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(MEM64(this.SelectedShipList + 0x40), (t2 > (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) ? (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) - 1) : t2));
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.SelectedShipList, t4); // tail call
            return;
            L_21B8304:
            if (MEM64(x19 + 0xC0) == 0) {
                x0 = MEM64(x19 + 0xC0);
                goto L_21B8328;
            }
            Pixelfactor.IP.UI.ScrollList<object>.SelectFirstItem(MEM64(x19 + 0xC0)); // tail call
            return;
            L_21B8328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B832C Offset: 0x21B832C
        private void AddShip()
        {
            if ((*(0x3B0C35D) & 1) != 0) {
                x19 = this;
                goto L_21B837C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.set_FirstSelectedItem()));
            *(0x3B0C35D) = 1;
            L_21B837C:
            if (this.AvailableShipList == 0) {
                x0 = this.AvailableShipList;
                goto L_21B8404;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableShipList);
            if (t1 == 0) {
                x0 = t1;
                goto L_21B8404;
            }
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.Clone(t1);
            if (this.SelectedShipList == 0) {
                x0 = t2;
                goto L_21B8404;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(this.SelectedShipList, t2);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.RefreshButtons(this);
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B8404;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.SelectedShipList);
            if (this.AvailableShipList == 0) {
                x0 = this.AvailableShipList;
                goto L_21B8404;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.AvailableShipList, t1); // tail call
            return;
            L_21B8404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8408 Offset: 0x21B8408
        private void SelectedShipList_SelectedItemChanged(ScrollList<SkirmishShipItem> sender, SkirmishShipItem oldItem, SkirmishShipItem newItem)
        {
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.RefreshButtons(this); // tail call
            return;
        }

        // RVA: 0x21B840C Offset: 0x21B840C
        private void AvailableShipList_SelectedItemChanged(ScrollList<SkirmishShipItem> sender, SkirmishShipItem oldItem, SkirmishShipItem newItem)
        {
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.RefreshButtons(this); // tail call
            return;
        }

        // RVA: 0x21B7F0C Offset: 0x21B7F0C
        private void RefreshButtons()
        {
            if ((*(0x3B0C35E) & 1) != 0) {
                x19 = this;
                goto L_21B7F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            *(0x3B0C35E) = 1;
            L_21B7F70:
            if (this.AvailableShipList == 0) {
                x0 = this.AvailableShipList;
                goto L_21B80E8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableShipList);
            if (t1 == 0) {
                x0 = t1;
                x20 = this.AddShipButton;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
                goto L_21B8020;
            }
            if (this.SelectedShipList == 0) {
                x0 = t1;
                goto L_21B80E8;
            }
            if (MEM64(this.SelectedShipList + 0x40) == 0) {
                x0 = t1;
                goto L_21B80E8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.AddShipButton;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
                x22 = MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B7FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.AddShipButton;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            x22 = MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B7FBC:
            if (*(0x3B07B16) != 0) goto L_21B7FDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21B7FDC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21B7FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21B7FF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B80E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B80E8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_21B80E8;
            if (x20 != 0) {
                x1 = (x22 < MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x1C) ? 1 : 0);
                goto L_21B8028;
            }
            x1 = (x22 < MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x1C) ? 1 : 0);
            goto L_21B80E8;
            L_21B8020:
            if (x20 == 0) {
                x1 = 0;
                goto L_21B80E8;
            }
            x1 = 0;
            L_21B8028:
            UnityEngine.UI.Selectable.set_interactable(x20, x1);
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B80E8;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.SelectedShipList);
            if (this.RemoveShipButton == 0) {
                x0 = t2;
                goto L_21B80E8;
            }
            UnityEngine.UI.Selectable.set_interactable(this.RemoveShipButton, (t2 != 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.RefreshShipInfoButton(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ClearButton;
                goto L_21B8084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ClearButton;
            L_21B8084:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21B80D4;
            if (this.SelectedShipList == 0) {
                x0 = t3;
                goto L_21B80E8;
            }
            if (MEM64(this.SelectedShipList + 0x40) == 0) {
                x0 = t3;
                goto L_21B80E8;
            }
            if (this.ClearButton == 0) {
                x0 = this.ClearButton;
                goto L_21B80E8;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ClearButton, (MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18) > 0 ? 1 : 0)); // tail call
            return;
            L_21B80D4:
            return;
            L_21B80E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8410 Offset: 0x21B8410
        private void ShowShipInfo()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B843C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21B843C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21B8484;
            t1 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen.get_CurrentShipType(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21B8484;
            }
            if (MEM64(t1 + 0x10) == 0) {
                x0 = t1;
                goto L_21B8484;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(MEM64(t1 + 0x10) + 0xC8)); // tail call
            return;
            L_21B8484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8488 Offset: 0x21B8488
        private void SetAsPlayerButtonClick()
        {
            if ((*(0x3B0C35F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B84F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_SelectedIndex()));
            *(0x3B0C35F) = 1;
            L_21B84F8:
            if (this.SelectedShipList == 0) goto L_21B862C;
            if (MEM64(this.SelectedShipList + 0x40) == 0) {
                x0 = MEM64(this.SelectedShipList + 0x40);
                goto L_21B862C;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(MEM64(this.SelectedShipList + 0x40));
            if (this.SelectedShipList == 0) {
                x0 = t1;
                goto L_21B862C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SelectedIndex(this.SelectedShipList);
            if (t2 < 1) goto L_21B8604;
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B862C;
            }
            if (MEM64(this.SelectedShipList + 0x40) == 0) {
                x0 = this.SelectedShipList;
                goto L_21B862C;
            }
            if (t2 >= MEM32(MEM64(this.SelectedShipList + 0x40) + 0x18)) goto L_21B8604;
            if (t1 == 0) {
                x0 = this.SelectedShipList;
                goto L_21B862C;
            }
            if (MEM32(t1 + 0x18) == 0) {
                x0 = this.SelectedShipList;
                goto L_21B8630;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.SelectedShipList);
            if (t3 == 0) {
                x0 = t3;
                x20 = t1;
                x21 = t2;
                x22 = MEM64(t1 + 0x20);
                x23 = (t1 + 0x20);
                x24 = t3;
                goto L_21B85A0;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_21B8634;
            x20 = t1;
            x21 = t2;
            x22 = MEM64(t1 + 0x20);
            x23 = (t1 + 0x20);
            x24 = t3;
            L_21B85A0:
            if (MEM32(x20 + 0x18) == 0) goto L_21B8630;
            MEM64(x23) = x24;
            IL2CPP_WRITE_BARRIER(x23, x24);
            if (x22 == 0) goto L_21B85D0;
            il2cpp_helper_0xB0EA84(x22);
            if (x0 == 0) goto L_21B8634;
            L_21B85D0:
            if (x21 >= MEM32(x20 + 0x18)) goto L_21B8630;
            MEM64((x20 + x21) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((x20 + x21) + 0x20), x22);
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B862C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.SelectedShipList) + 0x1E8))(this.SelectedShipList, x20, MEM64(MEM64(this.SelectedShipList) + 0x1F0), x3, x4, x5, x6, x7);
            L_21B8604:
            if (this.SelectedShipList == 0) {
                x0 = this.SelectedShipList;
                goto L_21B862C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.SelectedShipList); // tail call
            return;
            L_21B862C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B8630:
            il2cpp_helper_0xB0EBC8(x0);
            L_21B8634:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21B8640 Offset: 0x21B8640
        public void .ctor()
        {
            if ((*(0x3B0C360) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
                goto L_21B8680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            *(0x3B0C360) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            L_21B8680:
            this.editedTeamIndex = -1;
            this.<IncludeCustomVariants>k__BackingField = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21B86D4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<LoadedCustomUnitVariants>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x108), x0);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
            L_21B86D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
