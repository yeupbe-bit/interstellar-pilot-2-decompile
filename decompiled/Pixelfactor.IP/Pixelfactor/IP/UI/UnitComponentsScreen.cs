// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 305
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UnitComponentsScreen : EngineScreen
    {
        // ---- Fields ----
        public Toggle AutoFireModeDisabledToggle; // 0xB8
        public Toggle AutoFireModeAnyTargetToggle; // 0xC0
        public Toggle AutoFireModeCurrentTargetOnlyToggle; // 0xC8
        private Unit unit; // 0xD0
        public Text InstalledComponentLabel; // 0xD8
        public Text ConditionLabel; // 0xE0
        public Button InfoButton; // 0xE8
        public ShipComponentsItemList ItemList; // 0xF0
        public TextMeshProUGUI PowerLabel; // 0xF8
        public Graphic PoweredGraphic; // 0x100
        public Toggle PowerToggle; // 0x108
        public Text SelectedItemLabel; // 0x110
        public GameObject BayRoot; // 0x118
        public GameObject InstalledComponentRoot; // 0x120
        public Text TurretAmmoLabel; // 0x128
        public GameObject TurretAmmoRoot; // 0x130
        public Button TurretChangeAmmoButton; // 0x138
        public GameObject TurretRoot; // 0x140
        public Toggle AutoFireToggle; // 0x148
        public TextMeshProUGUI Title; // 0x150

        // ---- Methods ----

        // RVA: 0x20B96BC Offset: 0x20B96BC
        public void OnPowerToggleChanged(bool state)
        {
            if ((*(0x3B0B9F6) & 1) != 0) {
                x1 = state;
                x19 = this;
                x20 = state;
                goto L_20B9708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            *(0x3B0B9F6) = 1;
            L_20B9708:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B97BC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B97BC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0x38);
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
                goto L_20B9744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t1 + 0x38);
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            L_20B9744:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20B97AC;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B97BC;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B97BC;
            }
            if (MEM64(t3 + 0x38) == 0) {
                x0 = MEM64(t3 + 0x38);
                goto L_20B97BC;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(MEM64(t3 + 0x38), (state & 1));
            Pixelfactor.IP.UI.UnitComponentsScreen.RefreshPowerButton(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B97BC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_20B97AC:
            return;
            L_20B97BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B9A60 Offset: 0x20B9A60
        public static string GetTurretAmmoLabel(ProjectileTurretComponent p)
        {
            if ((*(0x3B0B9F7) & 1) != 0) {
                x0 = p;
                x19 = p;
                goto L_20B9AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}x {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0B9F7) = 1;
            L_20B9AB0:
            if (p == 0) goto L_20B9B70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(p + 0x80);
                goto L_20B9AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(p + 0x80);
            L_20B9AD0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B9B58;
            if (MEM64(p + 0x80) == 0) {
                x0 = t1;
                goto L_20B9B70;
            }
            if (MEM64(p + 0x40) == 0) {
                x0 = MEM64(p + 0x40);
                goto L_20B9B70;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.GetCargoCountOf(MEM64(p + 0x40), MEM64(MEM64(p + 0x80) + 0x38));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = MEM64(MEM64(p + 0x80) + 0x38);
                x20 = t2;
                goto L_20B9B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = MEM64(MEM64(p + 0x80) + 0x38);
            x20 = t2;
            L_20B9B24:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            if (x19 == 0) {
                x0 = t3;
                goto L_20B9B70;
            }
            return System.String.Format("{0}x {1}" /* string literal */, t3, MEM64(x19 + 0x30)); // tail call
            L_20B9B58:
            return "[None]" /* string literal */;
            L_20B9B70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B9B74 Offset: 0x20B9B74
        protected override void awake()
        {
            if ((*(0x3B0B9F8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentBay>));
                goto L_20B9C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireModeAnyTargetValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireModeCurrentTargetOnlyValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireModeDisabledToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.ChangeTurretAmmo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.OnPowerToggleChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitComponentsScreen.ShowInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0B9F8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentBay>));
            L_20B9C4C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20B9F18;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_20B9F18;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.PowerToggle;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20B9CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.PowerToggle;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20B9CBC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
                x23 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
                goto L_20B9D28;
            }
            if (this.PowerToggle == 0) {
                x0 = t1;
                goto L_20B9F18;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_20B9F18;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.OnPowerToggleChanged()));
            if (MEM64(this.PowerToggle + 0x110) == 0) goto L_20B9F18;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.PowerToggle + 0x110), x0);
            x22 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            x23 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
            L_20B9D28:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.TurretChangeAmmoButton;
                goto L_20B9D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.TurretChangeAmmoButton;
            L_20B9D3C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x24 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_20B9DA0;
            }
            if (this.TurretChangeAmmoButton == 0) {
                x0 = t2;
                goto L_20B9F18;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20B9F18;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.ChangeTurretAmmo()));
            if (MEM64(this.TurretChangeAmmoButton + 0xF8) == 0) goto L_20B9F18;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TurretChangeAmmoButton + 0xF8), x0);
            x24 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_20B9DA0:
            if (this.InfoButton == 0) goto L_20B9F18;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_20B9F18;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.ShowInfo()));
            if (MEM64(this.InfoButton + 0xF8) == 0) goto L_20B9F18;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InfoButton + 0xF8), x0);
            if (this.AutoFireToggle == 0) goto L_20B9F18;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20B9F18;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireToggleValueChanged()));
            if (MEM64(this.AutoFireToggle + 0x110) == 0) goto L_20B9F18;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoFireToggle + 0x110), x0);
            if (this.AutoFireModeAnyTargetToggle == 0) goto L_20B9F18;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20B9F18;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireModeAnyTargetValueChanged()));
            if (MEM64(this.AutoFireModeAnyTargetToggle + 0x110) == 0) goto L_20B9F18;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoFireModeAnyTargetToggle + 0x110), x0);
            if (this.AutoFireModeCurrentTargetOnlyToggle == 0) goto L_20B9F18;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20B9F18;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireModeCurrentTargetOnlyValueChanged()));
            if (MEM64(this.AutoFireModeCurrentTargetOnlyToggle + 0x110) == 0) goto L_20B9F18;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoFireModeCurrentTargetOnlyToggle + 0x110), x0);
            if (this.AutoFireModeDisabledToggle == 0) goto L_20B9F18;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20B9F18;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitComponentsScreen.AutoFireModeDisabledToggleValueChanged()));
            if (MEM64(this.AutoFireModeDisabledToggle + 0x110) == 0) goto L_20B9F18;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AutoFireModeDisabledToggle + 0x110), x0); // tail call
            return;
            L_20B9F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B9F1C Offset: 0x20B9F1C
        private void AutoFireModeDisabledToggleValueChanged(bool value)
        {
            if ((*(0x3B0B9F9) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_20B9F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.Refresh()));
            *(0x3B0B9F9) = 1;
            L_20B9F58:
            if ((value & 1) == 0) goto L_20B9FE0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_20B9F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.unit;
            L_20B9F78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B9FE0;
            if (this.unit == 0) {
                x0 = t1;
                goto L_20B9FEC;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_20B9FEC;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(MEM64(this.unit + 0x88));
            if (this.unit == 0) goto L_20B9FEC;
            if (MEM64(this.unit + 0x88) == 0) goto L_20B9FEC;
            if (MEM64(MEM64(this.unit + 0x88) + 0x1A0) == 0) goto L_20B9FEC;
            MEM32(MEM64(MEM64(this.unit + 0x88) + 0x1A0) + 0x10) = 0;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B9FEC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_20B9FE0:
            return;
            L_20B9FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B9FF0 Offset: 0x20B9FF0
        private void AutoFireModeAnyTargetValueChanged(bool value)
        {
            if ((*(0x3B0B9FA) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_20BA02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.Refresh()));
            *(0x3B0B9FA) = 1;
            L_20BA02C:
            if ((value & 1) == 0) goto L_20BA0B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_20BA04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.unit;
            L_20BA04C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20BA0B8;
            if (this.unit == 0) {
                x0 = t1;
                goto L_20BA0C4;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_20BA0C4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(MEM64(this.unit + 0x88));
            if (this.unit == 0) goto L_20BA0C4;
            if (MEM64(this.unit + 0x88) == 0) goto L_20BA0C4;
            if (MEM64(MEM64(this.unit + 0x88) + 0x1A0) == 0) goto L_20BA0C4;
            MEM32(MEM64(MEM64(this.unit + 0x88) + 0x1A0) + 0x10) = 1;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA0C4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_20BA0B8:
            return;
            L_20BA0C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BA0C8 Offset: 0x20BA0C8
        private void AutoFireModeCurrentTargetOnlyValueChanged(bool value)
        {
            if ((*(0x3B0B9FB) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_20BA104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.Refresh()));
            *(0x3B0B9FB) = 1;
            L_20BA104:
            if ((value & 1) == 0) goto L_20BA190;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_20BA124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.unit;
            L_20BA124:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20BA190;
            if (this.unit == 0) {
                x0 = t1;
                goto L_20BA19C;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_20BA19C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(MEM64(this.unit + 0x88));
            if (this.unit == 0) goto L_20BA19C;
            if (MEM64(this.unit + 0x88) == 0) goto L_20BA19C;
            if (MEM64(MEM64(this.unit + 0x88) + 0x1A0) == 0) goto L_20BA19C;
            MEM32(MEM64(MEM64(this.unit + 0x88) + 0x1A0) + 0x10) = 2;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA19C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_20BA190:
            return;
            L_20BA19C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BA1A0 Offset: 0x20BA1A0
        protected override void refresh()
        {
            if ((*(0x3B0B9FC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20BA1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.ClearActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" Components" /* string literal */);
            *(0x3B0B9FC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20BA1FC:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_20BA21C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_20BA21C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.ItemList;
                goto L_20BA2B0;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_20BA2DC;
            }
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_20BA2DC;
            }
            Pixelfactor.IP.UI.ShipComponentsItemList.SetItemsFromUnitComponents(this.ItemList, MEM64(this.unit + 0x88));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.Title;
                x21 = this.unit;
                x22 = &slot(" Components" /* string literal */);
                goto L_20BA274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.Title;
            x21 = this.unit;
            x22 = &slot(" Components" /* string literal */);
            L_20BA274:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            t3 = System.String.Concat(t2, MEM64(x22));
            if (x20 == 0) {
                x0 = t3;
                goto L_20BA2DC;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t3, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            goto L_20BA2C8;
            L_20BA2B0:
            if (x8 == 0) goto L_20BA2DC;
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(x8);
            L_20BA2C8:
            Pixelfactor.IP.UI.UnitComponentsScreen.RefreshSelectedPanel(this); // tail call
            return;
            L_20BA2DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BA9EC Offset: 0x20BA9EC
        protected override void update()
        {
            if ((*(0x3B0B9FD) & 1) != 0) {
                x19 = this;
                goto L_20BAA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.TickVisibleItems()));
            *(0x3B0B9FD) = 1;
            L_20BAA18:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.UnitComponentsScreen.RefreshPowerButton(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BAA4C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.TickVisibleItems(this.ItemList); // tail call
            return;
            L_20BAA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BAA50 Offset: 0x20BAA50
        private void ShowInfo()
        {
            if ((*(0x3B0B9FE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20BAA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            *(0x3B0B9FE) = 1;
            L_20BAA7C:
            if (*(0x3B067FC) != 0) goto L_20BAA9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20BAA9C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20BAB00;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BAB00;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_20BAB00;
            }
            if (MEM64(t1 + 0x38) == 0) {
                x0 = MEM64(t1 + 0x38);
                goto L_20BAB00;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(t1 + 0x38)) + 0x178))(MEM64(t1 + 0x38), MEM64(MEM64(MEM64(t1 + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowComponentInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_20BAB00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BAB04 Offset: 0x20BAB04
        private void ChangeTurretAmmo()
        {
            if ((*(0x3B0B9FF) & 1) != 0) {
                x19 = this;
                goto L_20BAB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            *(0x3B0B9FF) = 1;
            L_20BAB48:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BABE8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_20BABE8;
            }
            if (MEM64(t1 + 0x38) == 0) {
                x0 = MEM64(t1 + 0x38);
                goto L_20BABE8;
            }
            if (MEM8(MEM64(MEM64(t1 + 0x38)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x0 = MEM64(t1 + 0x38);
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                goto L_20BABEC;
            }
            if (MEM64((MEM64(MEM64(MEM64(t1 + 0x38)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent)) {
                x0 = MEM64(t1 + 0x38);
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                goto L_20BABEC;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectNextProjectileClass(MEM64(t1 + 0x38), 1, 0);
            if ((t2 & 1) == 0) goto L_20BABDC;
            Pixelfactor.IP.UI.UnitComponentsScreen.RefreshSelectedPanel(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BABE8;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_20BABDC:
            return;
            L_20BABE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BABEC:
            il2cpp_helper_0xB0EE7C(x0);
        }

        // RVA: 0x20BABF0 Offset: 0x20BABF0
        private void ItemList_SelectedItemChanged(ScrollList<ComponentBay> sender, ComponentBay oldItem, ComponentBay newItem)
        {
            Pixelfactor.IP.UI.UnitComponentsScreen.RefreshSelectedPanel(this); // tail call
            return;
        }

        // RVA: 0x20BA2E0 Offset: 0x20BA2E0
        private void RefreshSelectedPanel()
        {
            if ((*(0x3B0BA00) & 1) != 0) {
                x19 = this;
                goto L_20BA36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0:P2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0BA00) = 1;
            L_20BA36C:
            if (this.BayRoot == 0) {
                x0 = this.BayRoot;
                goto L_20BA9E8;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.BayRoot);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_20BA9E8;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20BA3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t2;
            x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_20BA3BC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t3;
                goto L_20BA9E8;
            }
            UnityEngine.GameObject.SetActive(x20, (t3 & 1));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            t5 = UnityEngine.Object.op_Inequality(t4, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20BA8F4;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_20BA9E8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.InstalledComponentLabel;
                x21 = MEM64(t6 + 0x38);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20BA438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.InstalledComponentLabel;
            x21 = MEM64(t6 + 0x38);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20BA438:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20BA490;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t8 == 0) {
                x0 = t8;
                goto L_20BA9E8;
            }
            if (MEM64(t8 + 0x38) == 0) {
                x0 = MEM64(t8 + 0x38);
                goto L_20BA9E8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(t8 + 0x38)) + 0x178))(MEM64(t8 + 0x38), MEM64(MEM64(MEM64(t8 + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t9 == 0) {
                x0 = t9;
                goto L_20BA9E8;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(t9) + 0x178))(t9, MEM64(MEM64(t9) + 0x180), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) {
                x1 = t10;
                goto L_20BA4A0;
            }
            x0 = t10;
            x1 = t10;
            goto L_20BA9E8;
            L_20BA490:
            if (x20 == 0) {
                x1 = "[None]" /* string literal */;
                goto L_20BA9E8;
            }
            x1 = "[None]" /* string literal */;
            L_20BA4A0:
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t12 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t12 == 0) {
                x0 = t12;
                goto L_20BA9E8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.InstalledComponentRoot;
                x21 = MEM64(t12 + 0x38);
                goto L_20BA4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.InstalledComponentRoot;
            x21 = MEM64(t12 + 0x38);
            L_20BA4E4:
            t13 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t13;
                goto L_20BA9E8;
            }
            UnityEngine.GameObject.SetActive(x20, (t13 & 1));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t14 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t14 == 0) {
                x0 = t14;
                goto L_20BA9E8;
            }
            t15 = UnityEngine.Object.op_Inequality(MEM64(t14 + 0x38), 0);
            if ((t15 & 1) == 0) goto L_20BA8B8;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t16 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t16 == 0) {
                x0 = t16;
                goto L_20BA9E8;
            }
            if (MEM64(t16 + 0x38) == 0) {
                x0 = MEM64(t16 + 0x38);
                goto L_20BA9E8;
            }
            t17 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(MEM64(t16 + 0x38));
            local_c = t17;
            il2cpp_helper_0xB0EA88(typeof(float));
            t18 = System.String.Format("{0:P2}" /* string literal */, x0);
            if (this.ConditionLabel == 0) {
                x0 = t18;
                goto L_20BA9E8;
            }
            t19 = INDIRECT_CALL(MEM64(MEM64(this.ConditionLabel) + 0x5E8))(this.ConditionLabel, t18, MEM64(MEM64(this.ConditionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.UnitComponentsScreen.RefreshPowerButton(this);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t20 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t20 == 0) {
                x0 = t20;
                goto L_20BA9E8;
            }
            if (MEM64(t20 + 0x38) == 0) {
                x22 = &slot("{0:P2}" /* string literal */);
                goto L_20BA5EC;
            }
            if (MEM8(MEM64(MEM64(t20 + 0x38)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) {
                x10 = MEM64(MEM64(t20 + 0x38));
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C);
                x22 = &slot("{0:P2}" /* string literal */);
                x8 = MEM64(t20 + 0x38);
                x9 = typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent);
                goto L_20BA5F4;
            }
            x22 = &slot("{0:P2}" /* string literal */);
            L_20BA5EC:
            x20 = 0;
            goto L_20BA608;
            L_20BA5F4:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_20BA608:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20BA618;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20BA618:
            t21 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.TurretRoot == 0) {
                x0 = t21;
                goto L_20BA9E8;
            }
            t22 = UnityEngine.GameObject.get_gameObject(this.TurretRoot);
            if (t22 == 0) {
                x0 = t22;
                goto L_20BA9E8;
            }
            UnityEngine.GameObject.SetActive(t22, (t21 & 1));
            if ((t21 & 1) == 0) goto L_20BA8B8;
            if (x20 == 0) goto L_20BA678;
            if (MEM8(MEM64(x20) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x9 = MEM64(x20);
                goto L_20BA680;
            }
            L_20BA678:
            x21 = 0;
            goto L_20BA694;
            L_20BA680:
            x21 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x20 : 0);
            L_20BA694:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20BA6A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20BA6A4:
            t23 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t23 & 1) == 0) goto L_20BA6D8;
            if (x21 == 0) {
                x0 = t23;
                goto L_20BA9E8;
            }
            t24 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x288))(x21, MEM64(MEM64(x21) + 0x290), x2, x3, x4, x5, x6, x7);
            x22 = (t24 & 1);
            goto L_20BA6DC;
            L_20BA6D8:
            x22 = 0;
            L_20BA6DC:
            if (this.TurretAmmoRoot == 0) {
                x0 = this.TurretAmmoRoot;
                goto L_20BA9E8;
            }
            t25 = UnityEngine.GameObject.get_gameObject(this.TurretAmmoRoot);
            if (t25 == 0) {
                x0 = t25;
                goto L_20BA9E8;
            }
            UnityEngine.GameObject.SetActive(t25, x22);
            if (x22 == 0) goto L_20BA814;
            t26 = Pixelfactor.IP.UI.UnitComponentsScreen.GetTurretAmmoLabel(x21);
            if (this.TurretAmmoLabel == 0) {
                x0 = t26;
                goto L_20BA9E8;
            }
            t27 = INDIRECT_CALL(MEM64(MEM64(this.TurretAmmoLabel) + 0x5E8))(this.TurretAmmoLabel, t26, MEM64(MEM64(this.TurretAmmoLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20BA738;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20BA738:
            t28 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t28 & 1) == 0) {
                x22 = 0;
                goto L_20BA76C;
            }
            if (x21 == 0) {
                x0 = t28;
                goto L_20BA9E8;
            }
            t29 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.GetNextProjectileClass(x21, 0, 0);
            x22 = t29;
            L_20BA76C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20BA77C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20BA77C:
            t30 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t30 & 1) == 0) goto L_20BA7B8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20BA7A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20BA7A0:
            t31 = UnityEngine.Object.op_Inequality(x22, 0);
            x21 = t31;
            goto L_20BA7BC;
            L_20BA7B8:
            x21 = 0;
            L_20BA7BC:
            if (this.TurretChangeAmmoButton == 0) {
                x0 = this.TurretChangeAmmoButton;
                goto L_20BA9E8;
            }
            t32 = UnityEngine.Component.get_gameObject(this.TurretChangeAmmoButton);
            if (t32 == 0) {
                x0 = t32;
                goto L_20BA9E8;
            }
            UnityEngine.GameObject.SetActive(t32, (x21 & 1));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.TurretChangeAmmoButton;
                x22 = this.unit;
                goto L_20BA7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.TurretChangeAmmoButton;
            x22 = this.unit;
            L_20BA7F4:
            t33 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottedByPlayer(x22);
            if (x21 == 0) {
                x0 = t33;
                goto L_20BA9E8;
            }
            UnityEngine.UI.Selectable.set_interactable(x21, (t33 & 1));
            L_20BA814:
            if (x20 == 0) goto L_20BA9E8;
            t34 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CanAutoFire(x20);
            if (this.AutoFireToggle == 0) {
                x0 = t34;
                goto L_20BA9E8;
            }
            t35 = UnityEngine.Component.get_gameObject(this.AutoFireToggle);
            if (t35 == 0) {
                x0 = t35;
                goto L_20BA9E8;
            }
            UnityEngine.GameObject.SetActive(t35, (t34 & 1));
            if ((t34 & 1) == 0) goto L_20BA864;
            if (this.AutoFireToggle == 0) {
                x0 = this.AutoFireToggle;
                goto L_20BA9E8;
            }
            UnityEngine.UI.Toggle.set_isOn(this.AutoFireToggle, MEM8(x20 + 0x58));
            L_20BA864:
            t36 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsAlwaysAutoFire(x20);
            if ((t36 & 1) == 0) {
                x21 = this.AutoFireToggle;
                goto L_20BA884;
            }
            if (this.AutoFireToggle != 0) {
                x0 = 0;
                x21 = this.AutoFireToggle;
                goto L_20BA8A8;
            }
            x0 = 0;
            goto L_20BA9E8;
            L_20BA884:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_20BA898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.unit;
            L_20BA898:
            t37 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottedByPlayer(x20);
            if (x21 == 0) {
                x0 = t37;
                goto L_20BA9E8;
            }
            x0 = t37;
            L_20BA8A8:
            UnityEngine.UI.Selectable.set_interactable(x21, (x0 & 1));
            L_20BA8B8:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BA9E8;
            }
            t38 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t38 == 0) {
                x0 = t38;
                goto L_20BA9E8;
            }
            t39 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyNameAndIfModded(t38);
            if (this.SelectedItemLabel == 0) {
                x0 = t39;
                goto L_20BA9E8;
            }
            t40 = INDIRECT_CALL(MEM64(MEM64(this.SelectedItemLabel) + 0x5E8))(this.SelectedItemLabel, t39, MEM64(MEM64(this.SelectedItemLabel) + 0x5F0), x3, x4, x5, x6, x7);
            x0 = t40;
            L_20BA8F4:
            if (this.unit == 0) goto L_20BA9E8;
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_20BA9E8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(MEM64(this.unit + 0x88));
            if (this.unit == 0) goto L_20BA9E8;
            if (MEM64(this.unit + 0x88) == 0) goto L_20BA9E8;
            if (MEM64(MEM64(this.unit + 0x88) + 0x1A0) == 0) goto L_20BA9E8;
            if (MEM32(MEM64(MEM64(this.unit + 0x88) + 0x1A0) + 0x10) == 0) goto L_20BA948;
            if (MEM32(MEM64(MEM64(this.unit + 0x88) + 0x1A0) + 0x10) == 2) goto L_20BA954;
            if (MEM32(MEM64(MEM64(this.unit + 0x88) + 0x1A0) + 0x10) != 1) goto L_20BA968;
            if (this.AutoFireModeAnyTargetToggle != 0) {
                x0 = this.AutoFireModeAnyTargetToggle;
                goto L_20BA95C;
            }
            x0 = this.AutoFireModeAnyTargetToggle;
            goto L_20BA9E8;
            L_20BA948:
            if (this.AutoFireModeDisabledToggle != 0) {
                x0 = this.AutoFireModeDisabledToggle;
                goto L_20BA95C;
            }
            x0 = this.AutoFireModeDisabledToggle;
            goto L_20BA9E8;
            L_20BA954:
            if (this.AutoFireModeCurrentTargetOnlyToggle == 0) {
                x0 = this.AutoFireModeCurrentTargetOnlyToggle;
                goto L_20BA9E8;
            }
            x0 = this.AutoFireModeCurrentTargetOnlyToggle;
            L_20BA95C:
            UnityEngine.UI.Toggle.set_isOn(x0, 1);
            L_20BA968:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.unit;
                x20 = this.AutoFireModeAnyTargetToggle;
                x21 = this.AutoFireModeCurrentTargetOnlyToggle;
                x22 = this.AutoFireModeDisabledToggle;
                goto L_20BA980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.unit;
            x20 = this.AutoFireModeAnyTargetToggle;
            x21 = this.AutoFireModeCurrentTargetOnlyToggle;
            x22 = this.AutoFireModeDisabledToggle;
            L_20BA980:
            t41 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottedByPlayer(x19);
            if (x22 == 0) {
                x0 = t41;
                goto L_20BA9E8;
            }
            UnityEngine.UI.Selectable.set_interactable(x22, (t41 & 1));
            if (x21 == 0) goto L_20BA9E8;
            UnityEngine.UI.Selectable.set_interactable(x21, (t41 & 1));
            if (x20 == 0) goto L_20BA9E8;
            UnityEngine.UI.Selectable.set_interactable(x20, (t41 & 1));
            return;
            L_20BA9E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B97C0 Offset: 0x20B97C0
        private void RefreshPowerButton()
        {
            if ((*(0x3B0BA01) & 1) != 0) {
                x19 = this;
                goto L_20B9820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Offline" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Online" /* string literal */);
            *(0x3B0BA01) = 1;
            L_20B9820:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B9A5C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20B9858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_20B9858:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B98B0;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B9A5C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B9A5C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x38);
                goto L_20B9898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t3 + 0x38);
            L_20B9898:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            x20 = t4;
            goto L_20B98B4;
            L_20B98B0:
            x20 = 0;
            L_20B98B4:
            if (this.PowerToggle == 0) {
                x0 = this.PowerToggle;
                goto L_20B9A5C;
            }
            t5 = UnityEngine.Component.get_gameObject(this.PowerToggle);
            if (t5 == 0) {
                x0 = t5;
                goto L_20B9A5C;
            }
            UnityEngine.GameObject.SetActive(t5, (x20 & 1));
            if ((x20 & 1) == 0) goto L_20B9A4C;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B9A5C;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_20B9A5C;
            }
            if (MEM64(t6 + 0x38) == 0) {
                x0 = MEM64(t6 + 0x38);
                goto L_20B9A5C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(t6 + 0x38)) + 0x178))(MEM64(t6 + 0x38), MEM64(MEM64(MEM64(t6 + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_20B9A5C;
            }
            if (MEM64(t7 + 0x48) == 0) {
                x0 = t7;
                goto L_20B9A5C;
            }
            if (this.PowerToggle == 0) {
                x0 = this.PowerToggle;
                goto L_20B9A5C;
            }
            UnityEngine.UI.Selectable.set_interactable(this.PowerToggle, MEM8(MEM64(t7 + 0x48) + 0x1A));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B9A5C;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t8 == 0) {
                x0 = t8;
                goto L_20B9A5C;
            }
            if (MEM64(t8 + 0x38) == 0) {
                x0 = t8;
                goto L_20B9A5C;
            }
            if (this.PowerToggle == 0) {
                x0 = t8;
                goto L_20B9A5C;
            }
            UnityEngine.UI.Toggle.set_isOn(this.PowerToggle, MEM8(MEM64(t8 + 0x38) + 0x48));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B9A5C;
            }
            t9 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t9 == 0) {
                x0 = t9;
                goto L_20B9A5C;
            }
            if (MEM64(t9 + 0x38) == 0) {
                x0 = t9;
                goto L_20B9A5C;
            }
            if (this.PowerLabel == 0) {
                x0 = t9;
                goto L_20B9A5C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.PowerLabel) + 0x558))(this.PowerLabel, MEM64((MEM8(MEM64(t9 + 0x38) + 0x48) == 0 ? &slot("Offline" /* string literal */) : &slot("Online" /* string literal */))), MEM64(MEM64(this.PowerLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20B9A5C;
            }
            t11 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t11 == 0) {
                x0 = t11;
                goto L_20B9A5C;
            }
            if (MEM64(t11 + 0x38) == 0) {
                x0 = t11;
                goto L_20B9A5C;
            }
            if (this.PoweredGraphic == 0) {
                x0 = t11;
                goto L_20B9A5C;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.PoweredGraphic) + 0x2A8))(this.PoweredGraphic, MEM64(MEM64(this.PoweredGraphic) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.unit;
                x20 = this.PowerToggle;
                goto L_20B9A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.unit;
            x20 = this.PowerToggle;
            L_20B9A20:
            t13 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottedByPlayer(x19);
            if (x20 == 0) {
                x0 = t13;
                goto L_20B9A5C;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t13 & 1)); // tail call
            return;
            L_20B9A4C:
            return;
            L_20B9A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BABF4 Offset: 0x20BABF4
        private void AutoFireToggleValueChanged(bool value)
        {
            if ((*(0x3B0BA02) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = 0x3b0b000;
                goto L_20BAC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            *(0x3B0BA02) = 1;
            x21 = 0x3b0b000;
            L_20BAC3C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20BACE0;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_20BACE0;
            }
            if (MEM64(t1 + 0x38) == 0) {
                x0 = t1;
                x21 = MEM64(t1 + 0x38);
                goto L_20BACE0;
            }
            if (MEM8(MEM64(MEM64(t1 + 0x38)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent);
                x21 = MEM64(t1 + 0x38);
                goto L_20BACE4;
            }
            if (MEM64((MEM64(MEM64(MEM64(t1 + 0x38)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent);
                x21 = MEM64(t1 + 0x38);
                goto L_20BACE4;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CanAutoFire(MEM64(t1 + 0x38));
            if ((t2 & 1) == 0) goto L_20BACD4;
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_AutoFire(MEM64(t1 + 0x38), (value & 1));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                x21 = MEM64(t1 + 0x38);
                goto L_20BACE0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_20BACD4:
            return;
            L_20BACE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BACE4:
            il2cpp_helper_0xB0EE7C(x21);
        }

        // RVA: 0x20BACEC Offset: 0x20BACEC
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x20BACF4 Offset: 0x20BACF4
        public void set_Unit(Unit value)
        {
            this.unit = value;
            IL2CPP_WRITE_BARRIER((this + 0xD0), value); // tail call
            return;
        }

        // RVA: 0x20BACFC Offset: 0x20BACFC
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
