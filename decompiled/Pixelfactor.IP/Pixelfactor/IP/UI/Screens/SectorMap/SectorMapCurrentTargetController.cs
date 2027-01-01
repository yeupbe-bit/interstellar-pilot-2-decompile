// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 521
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapCurrentTargetController : MonoBehaviour
    {
        // ---- Fields ----
        private SectorMapCurrentTargetController.SelectedObjectChangedHandler SelectedObjectChanged; // 0x18
        public Sprite SelectedImageUnitSprite; // 0x20
        public Sprite SelectedImagePositionSprite; // 0x28
        public FactionContextButton SelectedFactionContextButton; // 0x30
        public UnitNameAndIcon UnitDisplayButton; // 0x38
        public UnitConditionControllerUI SelectedUnitConditionControllerUI; // 0x40
        public SectorPositionContextButton SelectedSectorPositionContextButton; // 0x48
        public SectorPositionPopupMenu SectorPositionPopupMenu; // 0x50
        public FleetPopupMenu FleetPopupMenu; // 0x58
        public UnitPopupMenu UnitPopupMenu; // 0x60
        public Text SelectedUnitLabel; // 0x68
        public GameObject SelectedUnitFactionRoot; // 0x70
        public Text SelectedUnitFactionLabel; // 0x78
        public Image SelectionImage; // 0x80
        public SectorMap SectorMap; // 0x88
        public Sector Sector; // 0x90
        private const string NoTargetText = "[None]";
        public Func<SectorMapSelectionItem, bool> OnSelecting; // 0x98
        public bool EnabledSelectedUnitContextMenu; // 0xA0
        public bool SyncSelectionWithHud; // 0xA1
        private Nullable<SectorMapSelectionItem> <SelectedObject>k__BackingField; // 0xA8

        // ---- Methods ----

        // RVA: 0x21BCA50 Offset: 0x21BCA50
        public void add_SelectedObjectChanged(SectorMapCurrentTargetController.SelectedObjectChangedHandler value)
        {
            if ((*(0x3B0C38E) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21BCA84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedObjectChangedHandler));
            *(0x3B0C38E) = 1;
            L_21BCA84:
            x20 = (this + 0x18);
            x21 = this.SelectedObjectChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedObjectChangedHandler));
            L_21BCA90:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21BCAB8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21BCAE4;
            }
            x8 = t1;
            L_21BCAB8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21BCA90;
            }
            return;
            L_21BCAE4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21BCAEC Offset: 0x21BCAEC
        public void remove_SelectedObjectChanged(SectorMapCurrentTargetController.SelectedObjectChangedHandler value)
        {
            if ((*(0x3B0C38F) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21BCB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedObjectChangedHandler));
            *(0x3B0C38F) = 1;
            L_21BCB20:
            x20 = (this + 0x18);
            x21 = this.SelectedObjectChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedObjectChangedHandler));
            L_21BCB2C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21BCB54;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21BCB80;
            }
            x8 = t1;
            L_21BCB54:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21BCB2C;
            }
            return;
            L_21BCB80:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21BCB88 Offset: 0x21BCB88
        internal Fleet SelectedFleet()
        {
            if ((*(0x3B0C390) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BCBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C390) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BCBC8:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21BCBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21BCBE8:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21BCC28;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21BCC14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21BCC14:
            return Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x19); // tail call
            L_21BCC28:
            return 0;
        }

        // RVA: 0x21BCC38 Offset: 0x21BCC38
        public Nullable<SectorMapSelectionItem> get_SelectedObject()
        {
            MEM64(x8 + 0x20) = MEM64(this + 0xC8);
            MEM64(x8) = this.<SelectedObject>k__BackingField;
            MEM64(x8 + 0x8) = MEM64(this + 0xB8);
            return this;
        }

        // RVA: 0x21BCC50 Offset: 0x21BCC50
        public void set_SelectedObject(Nullable<SectorMapSelectionItem> value)
        {
            MEM64(this + 0xC8) = MEM64(value + 0x20);
            MEM64(this + 0xB8) = MEM64(value + 0x8);
            this.<SelectedObject>k__BackingField = MEM64(value);
            IL2CPP_WRITE_BARRIER((this + 0xb0), 0); // tail call
            return;
        }

        // RVA: 0x21BBBF8 Offset: 0x21BBBF8
        public bool TrySelect(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C391) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = this;
                x20 = item;
                goto L_21BBC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C391) = 1;
            L_21BBC44:
            if (this.OnSelecting == 0) goto L_21BBC70;
            local_50 = MEM64(item);
            local_58 = MEM64(item + 0x8);
            local_70 = MEM64(item);
            local_78 = MEM64(item + 0x8);
            t1 = INDIRECT_CALL(MEM64(this.OnSelecting + 0x18))(MEM64(this.OnSelecting + 0x40), (sp + 0x70), MEM64(this.OnSelecting + 0x28), x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_21BBDEC;
            x0 = t1;
            L_21BBC70:
            local_90 = 0;
            local_70 = f2;
            local_78 = f2;
            local_30 = MEM64(item);
            local_38 = MEM64(item + 0x8);
            local_50 = MEM64(item);
            local_58 = MEM64(item + 0x8);
            System.Nullable<SectorMapSelectionItem>.ctor((sp + 0x70), (sp + 0x50));
            MEM64(this + 0xC8) = 0;
            MEM64(this + 0xB8) = f2;
            this.<SelectedObject>k__BackingField = f2;
            IL2CPP_WRITE_BARRIER((this + 0xb0), 0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshContextButtons(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshSelectedConditionControllerUI(this);
            if (this.SyncSelectionWithHud == 0) goto L_21BBDA0;
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21BBD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21BBD00:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21BBDA0;
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_21BBE00;
            }
            t4 = Pixelfactor.IP.Engine.Sector.get_IsActive(this.Sector);
            if ((t4 & 1) == 0) goto L_21BBDA0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BBD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BBD40:
            if (*(0x3B067FB) != 0) goto L_21BBD60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BBD60:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BBD74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BBD74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21BBE00;
            t5 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = t5;
                goto L_21BBE00;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480), t5);
            L_21BBDA0:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Refresh(this);
            if (this.SelectedObjectChanged == 0) goto L_21BBDE4;
            local_20 = MEM64((this + 0xa8) + 0x20);
            local_0 = MEM64((this + 0xa8));
            local_8 = MEM64((this + 0xa8) + 0x8);
            local_70 = MEM64((this + 0xa8));
            local_78 = MEM64((this + 0xa8) + 0x8);
            local_90 = MEM64((this + 0xa8) + 0x20);
            t6 = INDIRECT_CALL(MEM64(this.SelectedObjectChanged + 0x18))(MEM64(this.SelectedObjectChanged + 0x40), this, (sp + 0x70), MEM64(this.SelectedObjectChanged + 0x28), x4, x5, x6, x7);
            L_21BBDE4:
            x0 = 1;
            goto L_21BBDF0;
            L_21BBDEC:
            x0 = 0;
            L_21BBDF0:
            return x0;
            L_21BBE00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BCC74 Offset: 0x21BCC74
        private void RefreshContextButtons()
        {
            if ((*(0x3B0C392) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21BCCB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C392) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21BCCB8:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FleetPopupMenu;
                x21 = t1;
                goto L_21BCCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FleetPopupMenu;
            x21 = t1;
            L_21BCCDC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x1 = 0;
                goto L_21BCD48;
            }
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21BCF2C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x1 = 0;
                goto L_21BCD48;
            }
            t5 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t5;
                goto L_21BCD38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t5;
            L_21BCD38:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            x0 = t6;
            x1 = t6;
            L_21BCD48:
            if (x20 == 0) goto L_21BCF2C;
            MEM64(x20 + 0x20) = x1;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if (this.FleetPopupMenu == 0) {
                x0 = this.FleetPopupMenu;
                goto L_21BCF2C;
            }
            t7 = UnityEngine.Component.get_gameObject(this.FleetPopupMenu);
            if (this.EnabledSelectedUnitContextMenu == 0) {
                x20 = t7;
                goto L_21BCDBC;
            }
            if (this.FleetPopupMenu == 0) {
                x0 = t7;
                goto L_21BCF2C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t7;
                x21 = MEM64(this.FleetPopupMenu + 0x20);
                goto L_21BCD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t7;
            x21 = MEM64(this.FleetPopupMenu + 0x20);
            L_21BCD90:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_21BCDBC;
            t9 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            t10 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ShouldShowFleetContextMenu(t9);
            if (x20 != 0) {
                x0 = t10;
                goto L_21BCDC4;
            }
            x0 = t10;
            goto L_21BCF2C;
            L_21BCDBC:
            if (x20 == 0) {
                x0 = 0;
                goto L_21BCF2C;
            }
            x0 = 0;
            L_21BCDC4:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (this.FleetPopupMenu == 0) {
                x0 = this.FleetPopupMenu;
                goto L_21BCF2C;
            }
            Pixelfactor.IP.UI.Controls.FleetPopupMenu.Refresh(this.FleetPopupMenu);
            t11 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (this.UnitPopupMenu == 0) {
                x0 = t11;
                goto L_21BCF2C;
            }
            MEM64(this.UnitPopupMenu + 0x70) = t11;
            IL2CPP_WRITE_BARRIER((this.UnitPopupMenu + 0x70), t11);
            if (this.EnabledSelectedUnitContextMenu == 0) {
                x20 = this.UnitDisplayButton;
                goto L_21BCE24;
            }
            t12 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (this.UnitDisplayButton == 0) {
                x0 = t12;
                goto L_21BCF2C;
            }
            x1 = t12;
            x20 = this.UnitDisplayButton;
            goto L_21BCE2C;
            L_21BCE24:
            if (x20 == 0) goto L_21BCF2C;
            x1 = 0;
            L_21BCE2C:
            Pixelfactor.IP.UI.Controls.UnitNameAndIcon.SetUnit(x20, x1);
            if (this.UnitPopupMenu == 0) {
                x0 = this.UnitPopupMenu;
                goto L_21BCF2C;
            }
            t13 = UnityEngine.Component.get_gameObject(this.UnitPopupMenu);
            if (this.EnabledSelectedUnitContextMenu == 0) {
                x20 = t13;
                goto L_21BCE8C;
            }
            t14 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t13;
                x21 = t14;
                goto L_21BCE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t13;
            x21 = t14;
            L_21BCE74:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 != 0) {
                x0 = t15;
                goto L_21BCE94;
            }
            x0 = t15;
            goto L_21BCF2C;
            L_21BCE8C:
            if (x20 == 0) {
                x0 = 0;
                goto L_21BCF2C;
            }
            x0 = 0;
            L_21BCE94:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            t16 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedFaction(this);
            if (this.EnabledSelectedUnitContextMenu == 0) {
                x0 = t16;
                x20 = this.SelectedFactionContextButton;
                goto L_21BCF04;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.SelectedFactionContextButton;
                x21 = t16;
                goto L_21BCECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.SelectedFactionContextButton;
            x21 = t16;
            L_21BCECC:
            t17 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                x1 = 0;
                goto L_21BCF08;
            }
            if (x21 == 0) {
                x0 = t17;
                x1 = 0;
                goto L_21BCF2C;
            }
            t18 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x21);
            if (x20 != 0) {
                x1 = ((t18 & 1) != 0 ? 0 : x21);
                goto L_21BCF0C;
            }
            x0 = t18;
            x1 = ((t18 & 1) != 0 ? 0 : x21);
            goto L_21BCF2C;
            L_21BCF04:
            x1 = 0;
            L_21BCF08:
            if (x20 == 0) goto L_21BCF2C;
            L_21BCF0C:
            Pixelfactor.IP.UI.FactionContextButton.SetFaction(x20, x1);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshSelectedSectorTargetButton(this); // tail call
            return;
            L_21BCF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BD100 Offset: 0x21BD100
        private void RefreshSelectedSectorTargetButton()
        {
            if ((*(0x3B0C393) & 1) != 0) {
                x19 = this;
                goto L_21BD134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_Value()));
            *(0x3B0C393) = 1;
            L_21BD134:
            local_40 = 0;
            local_20 = f0;
            local_28 = f0;
            if (this.EnabledSelectedUnitContextMenu == 0) goto L_21BD1F8;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_IsSelectedSectorPosition(this);
            if ((t1 & 1) == 0) goto L_21BD1F8;
            local_40 = MEM64(this + 0xC8);
            local_20 = this.<SelectedObject>k__BackingField;
            local_28 = MEM64(this + 0xB8);
            System.Nullable<SectorMapSelectionItem>.get_Value((sp + 0x20));
            t2 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(local_8, 0);
            if (this.SectorPositionPopupMenu == 0) {
                x0 = t2;
                goto L_21BD234;
            }
            MEM64(this.SectorPositionPopupMenu + 0x30) = t2;
            IL2CPP_WRITE_BARRIER((this.SectorPositionPopupMenu + 0x30), t2);
            local_40 = MEM64((this + 0xa8) + 0x20);
            local_20 = MEM64((this + 0xa8));
            local_28 = MEM64((this + 0xa8) + 0x8);
            System.Nullable<SectorMapSelectionItem>.get_Value((sp + 0x20));
            t3 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(local_8, 0);
            if (this.SelectedSectorPositionContextButton == 0) {
                x0 = t3;
                goto L_21BD234;
            }
            x0 = this.SelectedSectorPositionContextButton;
            x1 = t3;
            goto L_21BD218;
            L_21BD1F8:
            if (MEM64(x19 + 0x50) == 0) {
                x0 = MEM64(x19 + 0x50);
                goto L_21BD234;
            }
            MEM64(MEM64(x19 + 0x50) + 0x30) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(x19 + 0x50) + 0x30), 0);
            if (MEM64(x19 + 0x48) == 0) {
                x0 = MEM64(x19 + 0x48);
                goto L_21BD234;
            }
            x0 = MEM64(x19 + 0x48);
            x1 = 0;
            L_21BD218:
            Pixelfactor.IP.UI.SectorPositionContextButton.SetTarget(x0, x1);
            return;
            L_21BD234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB084 Offset: 0x21BB084
        public Unit get_SelectedUnit()
        {
            if ((*(0x3B0C394) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BB0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_Value()));
            *(0x3B0C394) = 1;
            L_21BB0C0:
            local_20 = this.<SelectedObject>k__BackingField;
            local_28 = MEM64(this + 0xB8);
            local_40 = MEM64(this + 0xC8);
            if (this.<SelectedObject>k__BackingField == 0) goto L_21BB110;
            local_40 = MEM64((this + 0xa8) + 0x20);
            local_20 = MEM64((this + 0xa8));
            local_28 = MEM64((this + 0xa8) + 0x8);
            System.Nullable<SectorMapSelectionItem>.get_Value((sp + 0x20));
            x0 = local_0;
            goto L_21BB114;
            L_21BB110:
            x0 = 0;
            L_21BB114:
            return x0;
        }

        // RVA: 0x21BB1C4 Offset: 0x21BB1C4
        public void set_SelectedUnit(Unit value)
        {
            if ((*(0x3B0C395) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21BB210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C395) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21BB210:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21BB220;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21BB220:
            t1 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21BB2A4;
            }
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.FromUnit(value);
            local_40 = 0;
            local_20 = f2;
            local_28 = f2;
            local_0 = local_20;
            local_8 = local_28;
            local_50 = local_20;
            local_58 = local_28;
            System.Nullable<SectorMapSelectionItem>.ctor((sp + 0x20), (sp + 0x50));
            MEM64(this + 0xC8) = 0;
            MEM64(this + 0xB8) = f2;
            this.<SelectedObject>k__BackingField = f2;
            IL2CPP_WRITE_BARRIER((this + 0xb0), 0);
            return;
            L_21BB2A4:
            MEM64(this + 0xC8) = 0;
            MEM64(this + 0xB8) = f0;
            this.<SelectedObject>k__BackingField = f0;
            IL2CPP_WRITE_BARRIER((this + 0xb0), 0); // tail call
            return;
        }

        // RVA: 0x21BD078 Offset: 0x21BD078
        public Faction get_SelectedFaction()
        {
            if ((*(0x3B0C396) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BD0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C396) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BD0AC:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21BD0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21BD0CC:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_21BD0F0;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_21BD0FC;
            }
            x0 = MEM64(x19 + 0xA8);
            L_21BD0F0:
            return x0;
            L_21BD0FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BD2E0 Offset: 0x21BD2E0
        public EngineASX get_Eng()
        {
            if ((*(0x3B0C397) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BD310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C397) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BD310:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21BD320;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21BD320:
            if (*(0x3B067FB) != 0) goto L_21BD340;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BD340:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21BD354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21BD354:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x21BAA5C Offset: 0x21BAA5C
        public void AutopickHudTarget()
        {
            if ((*(0x3B0C398) & 1) != 0) {
                x0 = this;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BAA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C398) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BAA90:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_Eng(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_21BAAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_21BAAAC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21BAB90;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Sector;
                goto L_21BAAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Sector;
            L_21BAAD4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21BAB90;
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_Eng(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_21BAB9C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t4 + 0x480);
                goto L_21BAB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t4 + 0x480);
            L_21BAB08:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21BAB80;
            t6 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_Eng(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21BAB9C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(t6);
            if ((t7 & 1) == 0) goto L_21BAB80;
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_21BAB9C;
            }
            t8 = Pixelfactor.IP.Engine.Sector.get_IsActive(this.Sector);
            if ((t8 & 1) == 0) goto L_21BAB80;
            t9 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_Eng(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_21BAB9C;
            }
            if (MEM64(t9 + 0x480) == 0) {
                x0 = t9;
                goto L_21BAB9C;
            }
            t10 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.IsUnitValidForSelection(this, MEM64(MEM64(t9 + 0x480) + 0x178));
            if ((t10 & 1) == 0) goto L_21BAB80;
            t11 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_Eng(t10);
            if (t11 == 0) {
                x0 = t11;
                goto L_21BAB9C;
            }
            if (MEM64(t11 + 0x480) == 0) {
                x0 = t11;
                goto L_21BAB9C;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.set_SelectedUnit(this, MEM64(MEM64(t11 + 0x480) + 0x178));
            L_21BAB80:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Refresh(this); // tail call
            return;
            L_21BAB90:
            return;
            L_21BAB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BD368 Offset: 0x21BD368
        private bool IsUnitValidForSelection(Unit unit)
        {
            if ((*(0x3B0C399) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BD3A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C399) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BD3A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21BD3B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21BD3B4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_21BD444;
            if (unit == 0) {
                x0 = t1;
                goto L_21BD458;
            }
            if (MEM8(unit + 0x30) == 0) goto L_21BD444;
            t2 = Pixelfactor.IP.Engine.Unit.IsRootUnit(unit);
            if ((t2 & 1) == 0) goto L_21BD444;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                x22 = this.Sector;
                goto L_21BD3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(unit + 0x20);
            x22 = this.Sector;
            L_21BD3FC:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_21BD444;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BD458;
            }
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShouldShowUnitOnMap(this.SectorMap, unit, this.Sector);
            if ((t4 & 1) == 0) goto L_21BD444;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BD458;
            }
            return Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CanSelectUnit(this.SectorMap, unit); // tail call
            L_21BD444:
            return 0;
            L_21BD458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BD45C Offset: 0x21BD45C
        public bool get_IsSelectedObjectValid()
        {
            if ((*(0x3B0C39A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BD498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_Value()));
            *(0x3B0C39A) = 1;
            L_21BD498:
            local_20 = this.<SelectedObject>k__BackingField;
            local_28 = MEM64(this + 0xB8);
            local_40 = MEM64(this + 0xC8);
            if (this.<SelectedObject>k__BackingField == 0) goto L_21BD508;
            local_40 = MEM64((this + 0xa8) + 0x20);
            local_20 = MEM64((this + 0xa8));
            local_28 = MEM64((this + 0xa8) + 0x8);
            System.Nullable<SectorMapSelectionItem>.get_Value((sp + 0x20));
            if ((local_1c & 1) == 0) goto L_21BD500;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.IsUnitValidForSelection(this, t1);
            if ((t2 & 1) == 0) goto L_21BD508;
            L_21BD500:
            x0 = 1;
            goto L_21BD50C;
            L_21BD508:
            x0 = 0;
            L_21BD50C:
            return x0;
        }

        // RVA: 0x21BD238 Offset: 0x21BD238
        public bool get_IsSelectedSectorPosition()
        {
            if ((*(0x3B0C39B) & 1) != 0) {
                x19 = this;
                goto L_21BD270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C39B) = 1;
            L_21BD270:
            if (this.<SelectedObject>k__BackingField == 0) goto L_21BD2B8;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21BD2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21BD2A0:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_21BD2B8:
            return 0;
        }

        // RVA: 0x21BD51C Offset: 0x21BD51C
        public void Tick()
        {
            if ((*(0x3B0C39C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BD550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C39C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BD550:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.AutoDeselectObject(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Sector;
                goto L_21BD56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Sector;
            L_21BD56C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BD598;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.UpdateSelectionImage(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshFactionRootEnabled(this); // tail call
            return;
            L_21BD598:
            return;
        }

        // RVA: 0x21BD78C Offset: 0x21BD78C
        private void RefreshFactionRootEnabled()
        {
            if ((*(0x3B0C39D) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BD7C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C39D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BD7C0:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.SelectedUnitFactionRoot;
                x21 = t1;
                goto L_21BD7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.SelectedUnitFactionRoot;
            x21 = t1;
            L_21BD7E4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21BD814;
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21BD834;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_ShowWithOwnershipColours(t3);
            if (x19 != 0) {
                x0 = t4;
                goto L_21BD81C;
            }
            x0 = t4;
            goto L_21BD834;
            L_21BD814:
            if (x19 == 0) {
                x0 = 0;
                goto L_21BD834;
            }
            x0 = 0;
            L_21BD81C:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_21BD834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BD5A4 Offset: 0x21BD5A4
        public void AutoDeselectObject()
        {
            if ((*(0x3B0C39E) & 1) != 0) {
                x19 = this;
                goto L_21BD5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            *(0x3B0C39E) = 1;
            L_21BD5D0:
            if (this.<SelectedObject>k__BackingField == 0) goto L_21BD5E4;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_IsSelectedObjectValid(this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21BD5F0;
            }
            L_21BD5E4:
            return;
            L_21BD5F0:
            this.<SelectedObject>k__BackingField = 0;
            MEM64((this + 0xa9) + 0x1F) = 0;
            MEM64((this + 0xa9)) = f0;
            MEM64((this + 0xa9) + 0x8) = f0;
            IL2CPP_WRITE_BARRIER((this + 0xb0), 0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21BD620 Offset: 0x21BD620
        private void UpdateSelectionImage()
        {
            if ((*(0x3B0C39F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BD660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C39F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BD660:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SelectionImage;
                goto L_21BD674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SelectionImage;
            L_21BD674:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_21BD77C;
            if (this.<SelectedObject>k__BackingField == 0) goto L_21BD6CC;
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21BD6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21BD6B0:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_21BD6D4;
            x20 = 1;
            goto L_21BD6F4;
            L_21BD6CC:
            x20 = 0;
            goto L_21BD6F4;
            L_21BD6D4:
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (this.SectorMap == 0) {
                x0 = t4;
                goto L_21BD788;
            }
            t5 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShowUnitAtCurrentZoomLevel(this.SectorMap, t4);
            x20 = t5;
            L_21BD6F4:
            if (this.SelectionImage == 0) {
                x0 = this.SelectionImage;
                goto L_21BD788;
            }
            UnityEngine.Behaviour.set_enabled(this.SelectionImage, (x20 & 1));
            if ((x20 & 1) == 0) goto L_21BD77C;
            t6 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SelectionImage;
                x21 = t6;
                goto L_21BD730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SelectionImage;
            x21 = t6;
            L_21BD730:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t7;
                goto L_21BD788;
            }
            UnityEngine.UI.Image.set_sprite(x20, MEM64(this[((t7 & 1) != 0 ? 0x20 : 0x28)]));
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.UpdateSelectedUnitSpritePosition(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.UpdateSelectedUnitSpriteScale(this); // tail call
            return;
            L_21BD77C:
            return;
            L_21BD788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BD904 Offset: 0x21BD904
        private void UpdateSelectedUnitSpriteScale()
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (this.SectorMap == 0) {
                x0 = t1;
                goto L_21BD95C;
            }
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetUnitBracketsDrawSize(this.SectorMap, t1);
            if (this.SelectionImage == 0) {
                x0 = this.SelectionImage;
                goto L_21BD95C;
            }
            UnityEngine.UI.Graphic.get_rectTransform(this.SelectionImage);
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetSize(x0, 0); // tail call
            return;
            L_21BD95C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BD838 Offset: 0x21BD838
        private void UpdateSelectedUnitSpritePosition()
        {
            if ((*(0x3B0C3A0) & 1) != 0) {
                x21 = this;
                goto L_21BD86C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_Value()));
            *(0x3B0C3A0) = 1;
            L_21BD86C:
            local_60 = 0;
            local_40 = f0;
            local_48 = f0;
            local_20 = f0;
            local_28 = f0;
            if (this.SelectionImage == 0) {
                x0 = this.SelectionImage;
                goto L_21BD900;
            }
            t1 = UnityEngine.Component.get_transform(this.SelectionImage);
            local_60 = MEM64(this + 0xC8);
            local_40 = this.<SelectedObject>k__BackingField;
            local_48 = MEM64(this + 0xB8);
            t2 = System.Nullable<SectorMapSelectionItem>.get_Value((sp + 0x40));
            local_20 = local_0;
            local_28 = local_8;
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.get_ActualWorldPosition((sp + 0x20));
            if (this.SectorMap == 0) {
                x0 = t3;
                goto L_21BD900;
            }
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ConvertWorldToScreen(this.SectorMap, x1);
            if (t1 == 0) {
                x0 = t4;
                goto L_21BD900;
            }
            UnityEngine.Transform.set_localPosition(t1, 0);
            return;
            L_21BD900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BAF30 Offset: 0x21BAF30
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.UpdateSelectionImage(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshFactionRootEnabled(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshSelectedUnitLabel(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshSelectedFactionLabel(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshContextButtons(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.RefreshSelectedConditionControllerUI(this); // tail call
            return;
        }

        // RVA: 0x21BCF30 Offset: 0x21BCF30
        private void RefreshSelectedConditionControllerUI()
        {
            if ((*(0x3B0C3A1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BCF64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3A1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BCF64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SelectedUnitConditionControllerUI;
                goto L_21BCF78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SelectedUnitConditionControllerUI;
            L_21BCF78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BD068;
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21BCFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21BCFAC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21BD018;
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21BD074;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t4 + 0x90);
                goto L_21BCFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t4 + 0x90);
            L_21BCFE4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21BD018;
            t6 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_21BD074;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_UnitType(t6);
            x20 = (t7 != 0x10 ? 1 : 0);
            goto L_21BD01C;
            L_21BD018:
            x20 = 0;
            L_21BD01C:
            if (this.SelectedUnitConditionControllerUI == 0) {
                x0 = this.SelectedUnitConditionControllerUI;
                goto L_21BD074;
            }
            t8 = UnityEngine.Component.get_gameObject(this.SelectedUnitConditionControllerUI);
            if (t8 == 0) {
                x0 = t8;
                goto L_21BD074;
            }
            UnityEngine.GameObject.SetActive(t8, x20);
            if (x20 == 0) goto L_21BD068;
            t9 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (this.SelectedUnitConditionControllerUI == 0) {
                x0 = t9;
                goto L_21BD074;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.SelectedUnitConditionControllerUI, t9); // tail call
            return;
            L_21BD068:
            return;
            L_21BD074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BDBBC Offset: 0x21BDBBC
        private void RefreshSelectedFactionLabel()
        {
            if ((*(0x3B0C3A2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BDC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0C3A2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BDC14:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_21BDC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_21BDC34:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21BDCD0;
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21BDD28;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0xA8);
                goto L_21BDC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t3 + 0xA8);
            L_21BDC6C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x20 = this.SelectedUnitFactionLabel;
                goto L_21BDCFC;
            }
            t5 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21BDD28;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x19 = MEM64(t5 + 0xA8);
                x20 = this.SelectedUnitFactionLabel;
                goto L_21BDCB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x19 = MEM64(t5 + 0xA8);
            x20 = this.SelectedUnitFactionLabel;
            L_21BDCB0:
            t6 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionNameIncludingPilotName(x19, 0);
            if (x20 == 0) {
                x0 = t6;
                goto L_21BDD28;
            }
            x8 = MEM64(x20);
            goto L_21BDD10;
            L_21BDCD0:
            if (MEM64(x19 + 0x78) == 0) {
                x0 = MEM64(x19 + 0x78);
                goto L_21BDD28;
            }
            goto L_21BDD1C;
            L_21BDCFC:
            if (x20 == 0) goto L_21BDD28;
            x8 = MEM64(x20);
            L_21BDD10:
            L_21BDD1C:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_21BDD28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BDA04 Offset: 0x21BDA04
        public void RefreshSelectedUnitLabel()
        {
            if ((*(0x3B0C3A3) & 1) != 0) {
                x19 = this;
                goto L_21BDA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C3A3) = 1;
            L_21BDA60:
            local_20 = this.<SelectedObject>k__BackingField;
            local_28 = MEM64(this + 0xB8);
            local_40 = MEM64(this + 0xC8);
            if (this.<SelectedObject>k__BackingField == 0) goto L_21BDB1C;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21BDAA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21BDAA4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21BDB28;
            }
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21BDBB8;
            }
            Pixelfactor.IP.Engine.Unit.get_UnitType(t3);
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t4;
                x20 = this.SelectedUnitLabel;
                goto L_21BDAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t4;
            x20 = this.SelectedUnitLabel;
            L_21BDAF8:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForLocalFaction(x19, 0);
            if (x20 == 0) {
                x0 = t5;
                goto L_21BDBB8;
            }
            x0 = x20;
            x1 = t5;
            x8 = MEM64(x20);
            goto L_21BDB94;
            L_21BDB1C:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.ShowNoTargetText(x19);
            goto L_21BDBA0;
            L_21BDB28:
            local_40 = MEM64((x19 + 0xa8) + 0x20);
            local_20 = MEM64((x19 + 0xa8));
            local_28 = MEM64((x19 + 0xa8) + 0x8);
            System.Nullable<SectorMapSelectionItem>.get_Value((sp + 0x20));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x68);
                goto L_21BDB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x19 + 0x68);
            L_21BDB70:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetSectorLocationText(0);
            if (x19 == 0) {
                x0 = t6;
                goto L_21BDBB8;
            }
            x0 = x19;
            x1 = t6;
            x8 = MEM64(x19);
            L_21BDB94:
            t7 = INDIRECT_CALL(MEM64(x8 + 0x5E8))(x0, x1, MEM64(x8 + 0x5F0), x3, x4, x5, x6, x7);
            L_21BDBA0:
            return;
            L_21BDBB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BDD2C Offset: 0x21BDD2C
        private void ShowNoTargetText()
        {
            if ((*(0x3B0C3A4) & 1) != 0) {
                x19 = this;
                goto L_21BDD58;
            }
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0C3A4) = 1;
            L_21BDD58:
            if (this.SelectedUnitLabel == 0) {
                x0 = this.SelectedUnitLabel;
                goto L_21BDD84;
            }
            goto MEM64(MEM64(this.SelectedUnitLabel) + 0x5E8); // indirect jump / switch
            L_21BDD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BDD88 Offset: 0x21BDD88
        public void ClearSelection()
        {
            MEM64(this + 0xC8) = 0;
            MEM64(this + 0xB8) = f0;
            this.<SelectedObject>k__BackingField = f0;
            IL2CPP_WRITE_BARRIER((this + 0xb0), 0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21BDDB8 Offset: 0x21BDDB8
        public void .ctor()
        {
            this.EnabledSelectedUnitContextMenu = 0x101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
