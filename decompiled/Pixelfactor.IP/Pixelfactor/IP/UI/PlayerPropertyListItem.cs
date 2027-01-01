// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 238
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PlayerPropertyListItem : ScrollListItem<Unit>
    {
        // ---- Fields ----
        private bool <ShowLocationText>k__BackingField; // 0x38
        public bool AlwaysShowConditionController; // 0x39
        public Graphic CustomPathIcon; // 0x40
        public Graphic IdleGraphic; // 0x48
        public Image UnitIcon; // 0x50
        public Image UnitCargoIcon; // 0x58
        public UnitConstructionControllerUI UnitConstructionController; // 0x60
        public CloakImageComponent CloakImageComponent; // 0x68
        public int OffsetPerDockLevel; // 0x70
        public CargoUsageSlider CargoUsageSlider; // 0x78
        public UnitConditionControllerUI UnitConditionController; // 0x80
        public TextMeshProUGUI LocationLabel; // 0x88
        public TextMeshProUGUI NameLabel; // 0x90
        public TextMeshProUGUI FleetLabel; // 0x98
        public TextMeshProUGUI OrderLabel; // 0xA0
        public Graphic CurrentShipGraphic; // 0xA8
        public Graphic UnderAttackGraphic; // 0xB0
        private int oldDockLevel; // 0xB8
        public RectTransform ContentRoot; // 0xC0
        private static StringBuilder locationStringBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x20A65AC Offset: 0x20A65AC
        public PropertyScreen get_PropertyScreen()
        {
            if ((*(0x3B0B92F) & 1) != 0) {
                x19 = this;
                goto L_20A65E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.PlayerPropertyList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.get_ParentList()));
            *(0x3B0B92F) = 1;
            L_20A65E4:
            if (MEM64(this + 0x20) == 0) goto L_20A660C;
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.UI.PlayerPropertyList) + 0x12C)) {
                x10 = MEM64(MEM64(this + 0x20));
                x11 = MEM8(typeof(Pixelfactor.IP.UI.PlayerPropertyList) + 0x12C);
                x8 = MEM64(this + 0x20);
                x9 = typeof(Pixelfactor.IP.UI.PlayerPropertyList);
                goto L_20A6614;
            }
            L_20A660C:
            x0 = 0;
            goto L_20A6638;
            L_20A6614:
            if (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) != x9) {
                x0 = 0;
                goto L_20A6638;
            }
            if ((MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0) == 0) {
                x0 = 0;
                goto L_20A6644;
            }
            x0 = MEM64((MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0) + 0xF8);
            L_20A6638:
            return x0;
            L_20A6644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A6648 Offset: 0x20A6648
        public bool get_ShowLocationText()
        {
            return this.<ShowLocationText>k__BackingField;
        }

        // RVA: 0x20A6650 Offset: 0x20A6650
        public void set_ShowLocationText(bool value)
        {
            this.<ShowLocationText>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x20A665C Offset: 0x20A665C
        protected override void awake()
        {
            if ((*(0x3B0B930) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.awake()));
                goto L_20A6690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.awake()));
            *(0x3B0B930) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.awake()));
            L_20A6690:
            Pixelfactor.IP.UI.ScrollListItem<object>.awake(this);
            if (this.UnderAttackGraphic == 0) {
                x0 = this.UnderAttackGraphic;
                goto L_20A673C;
            }
            UnityEngine.Behaviour.set_enabled(this.UnderAttackGraphic, 0);
            if (this.CurrentShipGraphic == 0) {
                x0 = this.CurrentShipGraphic;
                goto L_20A673C;
            }
            UnityEngine.Behaviour.set_enabled(this.CurrentShipGraphic, 0);
            if (this.OrderLabel == 0) {
                x0 = this.OrderLabel;
                goto L_20A673C;
            }
            UnityEngine.Behaviour.set_enabled(this.OrderLabel, 0);
            if (this.IdleGraphic == 0) {
                x0 = this.IdleGraphic;
                goto L_20A673C;
            }
            UnityEngine.Behaviour.set_enabled(this.IdleGraphic, 0);
            if (this.UnitCargoIcon == 0) {
                x0 = this.UnitCargoIcon;
                goto L_20A673C;
            }
            UnityEngine.Behaviour.set_enabled(this.UnitCargoIcon, 0);
            if (this.CloakImageComponent == 0) {
                x0 = this.CloakImageComponent;
                goto L_20A673C;
            }
            UnityEngine.Behaviour.set_enabled(this.CloakImageComponent, 0);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A673C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.UnitConditionController);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A673C;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_20A673C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A6740 Offset: 0x20A6740
        public override void Refresh()
        {
            if ((*(0x3B0B931) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
                goto L_20A6790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B931) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            L_20A6790:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_20A6AAC;
            if (MEM64(MEM64(this + 0x18) + 0xE0) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0xE0);
                goto L_20A6AAC;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.GetIconSprite(MEM64(MEM64(this + 0x18) + 0xE0));
            if (this.UnitIcon == 0) {
                x0 = t1;
                goto L_20A6AAC;
            }
            UnityEngine.UI.Image.set_sprite(this.UnitIcon, t1);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A6AAC;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.UnitConditionController, MEM64(this + 0x18));
            if (MEM64(this + 0x18) == 0) goto L_20A6AAC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.UnitCargoIcon;
                x21 = MEM64(MEM64(this + 0x18) + 0x80);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A6808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.UnitCargoIcon;
            x21 = MEM64(MEM64(this + 0x18) + 0x80);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A6808:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20A6858;
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20A6AAC;
            }
            if (MEM64(MEM64(this + 0x18) + 0x80) == 0) {
                x0 = t2;
                goto L_20A6AAC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x80) + 0x18);
                goto L_20A6840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x80) + 0x18);
            L_20A6840:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 != 0) {
                x0 = t3;
                goto L_20A6860;
            }
            x0 = t3;
            goto L_20A6AAC;
            L_20A6858:
            if (x20 == 0) {
                x0 = 0;
                goto L_20A6AAC;
            }
            x0 = 0;
            L_20A6860:
            UnityEngine.Behaviour.set_enabled(x20, (x0 & 1));
            if (this.UnitCargoIcon == 0) {
                x0 = this.UnitCargoIcon;
                goto L_20A6AAC;
            }
            t4 = UnityEngine.Behaviour.get_enabled(this.UnitCargoIcon);
            if ((t4 & 1) == 0) goto L_20A68BC;
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_20A6AAC;
            }
            if (MEM64(MEM64(this + 0x18) + 0x80) == 0) {
                x0 = t4;
                goto L_20A6AAC;
            }
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x80) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x18) + 0x80) + 0x18);
                goto L_20A6AAC;
            }
            t5 = Pixelfactor.IP.Engine.CargoClass.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(this + 0x18) + 0x80) + 0x18));
            if (this.UnitCargoIcon == 0) {
                x0 = t5;
                goto L_20A6AAC;
            }
            UnityEngine.UI.Image.set_sprite(this.UnitCargoIcon, t5);
            L_20A68BC:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A6AAC;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(this + 0x18));
            if (this.CargoUsageSlider == 0) {
                x0 = t6;
                goto L_20A6AAC;
            }
            Pixelfactor.IP.UI.CargoUsageSlider.RefreshFromCargoBayComponent(this.CargoUsageSlider, t6);
            Pixelfactor.IP.UI.PlayerPropertyListItem.RefreshNameLabel(this);
            Pixelfactor.IP.UI.PlayerPropertyListItem.RefreshLocationLabel(this);
            Pixelfactor.IP.UI.PlayerPropertyListItem.RefreshOrderLabel(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A6AAC;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(this + 0x18));
            if (this.CurrentShipGraphic == 0) {
                x0 = t7;
                goto L_20A6AAC;
            }
            UnityEngine.Behaviour.set_enabled(this.CurrentShipGraphic, (t7 & 1));
            Pixelfactor.IP.UI.PlayerPropertyListItem.RefreshDockLevel(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A6AAC;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_CloakComponent(MEM64(this + 0x18));
            if (this.CloakImageComponent == 0) {
                x0 = t8;
                goto L_20A6AAC;
            }
            MEM64(this.CloakImageComponent + 0x18) = t8;
            IL2CPP_WRITE_BARRIER((this.CloakImageComponent + 0x18), t8);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A6AAC;
            }
            t9 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(MEM64(this + 0x18), 0);
            if (this.UnderAttackGraphic == 0) {
                x0 = t9;
                goto L_20A6AAC;
            }
            UnityEngine.Behaviour.set_enabled(this.UnderAttackGraphic, (t9 & 1));
            if (this.AlwaysShowConditionController == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20A6998;
            }
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20A6990:
            x20 = 1;
            goto L_20A6A0C;
            L_20A6998:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20A69AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_20A69AC:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x20);
            if ((t10 & 1) == 0) goto L_20A6A08;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20A69D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_20A69D0:
            t11 = Pixelfactor.IP.Engine.UnitExtensions.IsShieldDamaged(x20);
            if ((t11 & 1) != 0) goto L_20A6990;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20A69F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_20A69F4:
            t12 = Pixelfactor.IP.Engine.UnitExtensions.IsHullDamaged(x20);
            x20 = t12;
            goto L_20A6A0C;
            L_20A6A08:
            x20 = 0;
            L_20A6A0C:
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A6AAC;
            }
            t13 = UnityEngine.Component.get_gameObject(this.UnitConditionController);
            if (t13 == 0) {
                x0 = t13;
                goto L_20A6AAC;
            }
            UnityEngine.GameObject.SetActive(t13, (x20 & 1));
            if ((x20 & 1) == 0) goto L_20A6A44;
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A6AAC;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            L_20A6A44:
            if (this.UnitConstructionController == 0) {
                x0 = this.UnitConstructionController;
                goto L_20A6AAC;
            }
            MEM64(this.UnitConstructionController + 0x28) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER((this.UnitConstructionController + 0x28), MEM64(this + 0x18));
            if (this.UnitConstructionController == 0) {
                x0 = this.UnitConstructionController;
                goto L_20A6AAC;
            }
            Pixelfactor.IP.UI.UnitConstructionControllerUI.Refresh(this.UnitConstructionController);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this + 0x18);
                x20 = this.CustomPathIcon;
                goto L_20A6A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this + 0x18);
            x20 = this.CustomPathIcon;
            L_20A6A80:
            t15 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTarget(x19);
            if (x20 == 0) {
                x0 = t15;
                goto L_20A6AAC;
            }
            UnityEngine.Behaviour.set_enabled(x20, (t15 & 1)); // tail call
            return;
            L_20A6AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A7004 Offset: 0x20A7004
        public override void Tick()
        {
            if ((*(0x3B0B932) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Tick()));
                goto L_20A7038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Tick()));
            *(0x3B0B932) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Tick()));
            L_20A7038:
            Pixelfactor.IP.UI.ScrollListItem<object>.Tick(this);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A70A0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.UnitConditionController);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A70A0;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_20A7078;
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A70A0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            L_20A7078:
            if (this.UnitConstructionController == 0) {
                x0 = this.UnitConstructionController;
                goto L_20A70A0;
            }
            Pixelfactor.IP.UI.UnitConstructionControllerUI.Refresh(this.UnitConstructionController);
            if (this.CloakImageComponent == 0) {
                x0 = this.CloakImageComponent;
                goto L_20A70A0;
            }
            Pixelfactor.IP.UI.Components.CloakImageComponent.Tick(this.CloakImageComponent); // tail call
            return;
            L_20A70A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A6F78 Offset: 0x20A6F78
        private void RefreshDockLevel()
        {
            if ((*(0x3B0B933) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20A6FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B933) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20A6FAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20A6FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_20A6FC0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetDockLevelOwnFaction(x20);
            if (t1 == this.oldDockLevel) goto L_20A6FF8;
            Pixelfactor.IP.UI.RectTransformExtensiosn.SetLeft(this.ContentRoot, 0);
            this.oldDockLevel = t1;
            L_20A6FF8:
            return;
        }

        // RVA: 0x20A70A4 Offset: 0x20A70A4
        public static string GetPropertyDisplayName(Unit unit)
        {
            return Pixelfactor.IP.UI.Screens.ShipListHelper.GetShipNameClassAndFleetWithEmbeddedFleetSprite(unit, 1, 0, 1); // tail call
        }

        // RVA: 0x20A6AB0 Offset: 0x20A6AB0
        private void RefreshNameLabel()
        {
            if ((*(0x3B0B934) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
                goto L_20A6B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0B934) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            L_20A6B18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20A6B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_20A6B2C:
            t1 = Pixelfactor.IP.UI.Screens.ShipListHelper.GetShipNameClassAndFleetWithEmbeddedFleetSprite(x20, 1, 0, 1);
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_20A6CEC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x558))(this.NameLabel, t1, MEM64(MEM64(this.NameLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.NameLabel;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A6B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.NameLabel;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A6B80:
            if (*(0x3B067FB) != 0) goto L_20A6BA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A6BA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20A6BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20A6BB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A6CEC;
            if (x20 == 0) goto L_20A6CEC;
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.FleetLabel;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A6C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.FleetLabel;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A6C04:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20A6CAC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.FleetLabel;
                x21 = MEM64(this + 0x18);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20A6C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.FleetLabel;
            x21 = MEM64(this + 0x18);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20A6C38:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t5;
                goto L_20A6C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t5;
            L_20A6C5C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20A6CBC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(this + 0x18);
                goto L_20A6C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(this + 0x18);
            L_20A6C84:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x19);
            if (t7 == 0) {
                x0 = t7;
                goto L_20A6CEC;
            }
            t8 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(t7, 1);
            if (x20 != 0) goto L_20A6CCC;
            x0 = t8;
            x1 = t8;
            goto L_20A6CEC;
            L_20A6CAC:
            return;
            L_20A6CBC:
            if (x20 == 0) {
                x1 = "" /* string literal */;
                goto L_20A6CEC;
            }
            L_20A6CCC:
            goto MEM64(MEM64(x20) + 0x558); // indirect jump / switch
            L_20A6CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A6DC0 Offset: 0x20A6DC0
        private void RefreshOrderLabel()
        {
            if ((*(0x3B0B935) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_20A6E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0B935) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_20A6E14:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20A6E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x18);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20A6E30:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.HasFleetGotStatusToDisplay(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.OrderLabel;
                goto L_20A6E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            x21 = this.OrderLabel;
            L_20A6E58:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20A6F30;
            if (this.OrderLabel == 0) {
                x0 = this.OrderLabel;
                goto L_20A6F74;
            }
            UnityEngine.Behaviour.set_enabled(this.OrderLabel, (x20 & 1));
            if ((x20 & 1) == 0) goto L_20A6F30;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = this.OrderLabel;
                x22 = MEM64(this + 0x18);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A6EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = this.OrderLabel;
            x22 = MEM64(this + 0x18);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A6EA4:
            if (*(0x3B067FB) != 0) goto L_20A6EC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A6EC4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20A6ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20A6ED8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A6F74;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = t3;
                goto L_20A6F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = t3;
            L_20A6F04:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x22, x23);
            if (x21 == 0) {
                x0 = t4;
                goto L_20A6F74;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x558))(x21, t4, MEM64(MEM64(x21) + 0x560), x3, x4, x5, x6, x7);
            L_20A6F30:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A6F74;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(this + 0x18));
            if (this.IdleGraphic == 0) {
                x0 = t6;
                goto L_20A6F74;
            }
            UnityEngine.Behaviour.set_enabled(this.IdleGraphic, ((t6 == 1 ? 1 : 0) & (x20 ^ 1))); // tail call
            return;
            L_20A6F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A6CF0 Offset: 0x20A6CF0
        private void RefreshLocationLabel()
        {
            if ((*(0x3B0B936) & 1) != 0) {
                x19 = this;
                goto L_20A6D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            *(0x3B0B936) = 1;
            L_20A6D1C:
            t1 = Pixelfactor.IP.UI.PlayerPropertyListItem.ShouldShowLocationLabel(this);
            if (this.LocationLabel == 0) {
                x0 = t1;
                goto L_20A6DBC;
            }
            UnityEngine.Behaviour.set_enabled(this.LocationLabel, (t1 & 1));
            if ((t1 & 1) == 0) goto L_20A6DB0;
            if (MEM32(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.PlayerPropertyListItem);
                x20 = &slot(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
                goto L_20A6D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            x0 = typeof(Pixelfactor.IP.UI.PlayerPropertyListItem);
            x20 = &slot(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            L_20A6D60:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20A6DBC;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            Pixelfactor.IP.UI.PlayerPropertyListItem.GetSectorAndLocationTextOrDockNameNonAlloc(MEM64(this + 0x18), MEM64(MEM64(MEM64(x20) + 0xB8)));
            if (this.LocationLabel == 0) {
                x0 = this.LocationLabel;
                goto L_20A6DBC;
            }
            TMPro.TMP_Text.SetText(this.LocationLabel, MEM64(MEM64(MEM64(x20) + 0xB8))); // tail call
            return;
            L_20A6DB0:
            return;
            L_20A6DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A720C Offset: 0x20A720C
        public static void GetSectorAndLocationTextOrDockNameNonAlloc(Unit unit, StringBuilder stringBuilder)
        {
            if ((*(0x3B0B937) & 1) != 0) {
                x0 = unit;
                x1 = stringBuilder;
                x19 = stringBuilder;
                x21 = unit;
                goto L_20A7268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" - " /* string literal */);
            *(0x3B0B937) = 1;
            L_20A7268:
            if (unit == 0) goto L_20A74D4;
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x178))(unit, MEM64(MEM64(unit) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_20A73DC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            if ((t2 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_20A73DC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_20A72B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_20A72B8:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(unit);
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(t3, 0);
            if (stringBuilder == 0) {
                x0 = t4;
                goto L_20A74D4;
            }
            System.Text.StringBuilder.Append(stringBuilder, t4);
            t5 = System.Text.StringBuilder.Append(stringBuilder, " - " /* string literal */);
            if (MEM64(unit + 0x20) == 0) {
                x0 = t5;
                goto L_20A74D4;
            }
            System.Text.StringBuilder.Append(stringBuilder, MEM64(MEM64(unit + 0x20) + 0xB0));
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A7324;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A7324:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20A7344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20A7344:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A7358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A7358:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A74D4;
            if (MEM8(x24 + 0x7FB) != 0) {
                x21 = MEM64(unit + 0x20);
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_20A7388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(unit + 0x20);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_20A7388:
            if (MEM32(x0 + 0xE0) != 0) goto L_20A7398;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_20A7398:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A74D4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t6;
                goto L_20A73C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t6;
            L_20A73C4:
            t7 = Pixelfactor.IP.UnitNamer.AppendJumpDistanceIfMoreThanZero(x22, x21, x20);
            x0 = t7;
            goto L_20A74B4;
            L_20A73DC:
            Pixelfactor.IP.Engine.Core.Units.SectorObjectExtensions.GetSectorAndLocationTextNonAlloc(x21, stringBuilder);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A73FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A73FC:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20A741C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20A741C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A7430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A7430:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A74D4;
            if (MEM8(x24 + 0x7FB) != 0) {
                x21 = MEM64(x21 + 0x20);
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_20A7460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(x21 + 0x20);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_20A7460:
            if (MEM32(x0 + 0xE0) != 0) goto L_20A7470;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_20A7470:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A74D4;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t8;
                goto L_20A749C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t8;
            L_20A749C:
            t9 = Pixelfactor.IP.UnitNamer.AppendJumpDistanceIfMoreThanZero(x22, x21, x20);
            if (stringBuilder == 0) {
                x0 = t9;
                goto L_20A74D4;
            }
            x0 = t9;
            L_20A74B4:
            return System.Text.StringBuilder.Append(stringBuilder, x0); // tail call
            L_20A74D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A70B8 Offset: 0x20A70B8
        private bool ShouldShowLocationLabel()
        {
            if ((*(0x3B0B938) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20A70FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B938) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20A70FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20A7118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20A7118:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                goto L_20A713C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            L_20A713C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20A7188;
            if (x20 == 0) {
                x0 = t2;
                goto L_20A7208;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20A7208;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                x22 = MEM64(MEM64(this + 0x18) + 0xA8);
                goto L_20A7174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20 + 0xA8);
            x22 = MEM64(MEM64(this + 0x18) + 0xA8);
            L_20A7174:
            t3 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t3 & 1) == 0) goto L_20A719C;
            L_20A7188:
            x0 = 1;
            L_20A718C:
            return x0;
            L_20A719C:
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(x20);
            if (t4 != 2) goto L_20A7200;
            t5 = Pixelfactor.IP.UI.PlayerPropertyListItem.get_PropertyScreen(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t5;
                goto L_20A71D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t5;
            L_20A71D0:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_20A7200;
            if (x19 == 0) {
                x0 = t6;
                goto L_20A7208;
            }
            if (MEM64(x19 + 0x100) == 0) {
                x0 = t6;
                goto L_20A7208;
            }
            x0 = (MEM8(MEM64(x19 + 0x100) + 0x118) != 0 ? 1 : 0);
            goto L_20A718C;
            L_20A7200:
            x0 = 0;
            goto L_20A718C;
            L_20A7208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A74D8 Offset: 0x20A74D8
        public override void CleanupOnDisable()
        {
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A74F0;
            }
            Pixelfactor.IP.UnitConditionControllerUI.CleanupOnDisable(this.UnitConditionController); // tail call
            return;
            L_20A74F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A74F4 Offset: 0x20A74F4
        public void .ctor()
        {
            if ((*(0x3B0B939) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
                goto L_20A7528;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            *(0x3B0B939) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            L_20A7528:
            this.AlwaysShowConditionController = 1;
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }

        // RVA: 0x20A7544 Offset: 0x20A7544
        private static void .cctor()
        {
            if ((*(0x3B0B93A) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_20A7580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0B93A) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_20A7580:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20A75C4;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem) + 0xB8), x0); // tail call
            return;
            L_20A75C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
