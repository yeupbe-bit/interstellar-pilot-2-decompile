// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 290
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TurretGridItemUI : ScrollListItem<TurretComponent>
    {
        // ---- Fields ----
        public TextMeshProUGUI ComponentShortIconName; // 0x38
        public Graphic PoweredDownIcon; // 0x40
        public TurretComponentUI ShipComponentUI; // 0x48
        public Slider ChargeSlider; // 0x50
        public WeaponsReadyIndicatorItem WeaponsReadyIndicatorItem; // 0x58
        public Image ReadyToFireIndicatorImage; // 0x60
        private const float checkAmmoStuffInterval = 0.05;
        public Image ActivatedSprite; // 0x68
        public TextMeshProUGUI AmmoLabel; // 0x70
        public Color ChargedColor; // 0x78
        public Color ChargingColor; // 0x88
        public Toggle FireToggle; // 0x98
        public Image FiringArcSprite; // 0xA0
        private int lastAmmoCount; // 0xA8
        private float nextCheckAmmoStuff; // 0xAC
        public Image NextProjectileSprite; // 0xB0
        public Button SwitchProjectileButton; // 0xB8
        public Graphic ChargeGraphic; // 0xC0
        public Image TurretIconSprite; // 0xC8

        // ---- Methods ----

        // RVA: 0x20B3414 Offset: 0x20B3414
        public TurretGridUI get_TurretGrid()
        {
            if ((*(0x3B0B9B4) & 1) != 0) {
                x19 = this;
                goto L_20B344C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<TurretComponent>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretGridUI));
            *(0x3B0B9B4) = 1;
            L_20B344C:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20B3488;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.TurretGridUI) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.TurretGridUI);
                goto L_20B3494;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.TurretGridUI) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.TurretGridUI)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.TurretGridUI);
                goto L_20B3494;
            }
            x0 = MEM64(this + 0x20);
            L_20B3488:
            return x0;
            L_20B3494:
            il2cpp_helper_0xB0EE7C(x0);
        }

        // RVA: 0x20B3498 Offset: 0x20B3498
        private void Awake()
        {
            if ((*(0x3B0B9B5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20B34DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TurretGridItemUI.TryToggleActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0B9B5) = 1;
            L_20B34DC:
            if (this.FireToggle == 0) goto L_20B353C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_20B353C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.TurretGridItemUI.TryToggleActivated()));
            if (MEM64(this.FireToggle + 0x110) == 0) goto L_20B353C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.FireToggle + 0x110), x0); // tail call
            return;
            L_20B353C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B3540 Offset: 0x20B3540
        public override void Refresh()
        {
            if ((*(0x3B0B9B6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<TurretComponent>.Refresh()));
                goto L_20B358C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<TurretComponent>.Refresh()));
            *(0x3B0B9B6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<TurretComponent>.Refresh()));
            L_20B358C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20B35AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_20B35AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B3600;
            Pixelfactor.IP.UI.TurretGridItemUI.RefreshAmmoLabel(this);
            Pixelfactor.IP.UI.TurretGridItemUI.TryAutoLoadTurret(this);
            Pixelfactor.IP.UI.TurretGridItemUI.RefreshSprite(this);
            Pixelfactor.IP.UI.TurretGridItemUI.RefreshFiringArcSprite(this);
            if (this.ShipComponentUI == 0) {
                x0 = this.ShipComponentUI;
                goto L_20B3610;
            }
            MEM64(this.ShipComponentUI + 0x20) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER((this.ShipComponentUI + 0x20), MEM64(this + 0x18)); // tail call
            return;
            L_20B3600:
            return;
            L_20B3610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B3AD8 Offset: 0x20B3AD8
        public void ToggleTurretActivated()
        {
            if ((*(0x3B0B9B7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B3B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B9B7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B3B0C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(this + 0x18);
                goto L_20B3B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(this + 0x18);
            L_20B3B20:
            if (*(0x3B067FB) != 0) goto L_20B3B40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20B3B40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B3B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B3B54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B3B7C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B3B7C;
            Pixelfactor.IP.UI.TurretGridUI.ToggleTurretActivated(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178)); // tail call
            return;
            L_20B3B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B3C34 Offset: 0x20B3C34
        public void RefreshVolatile()
        {
            if ((*(0x3B0B9B8) & 1) != 0) {
                x19 = this;
                goto L_20B3C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9B8) = 1;
            L_20B3C74:
            if (this.WeaponsReadyIndicatorItem == 0) {
                x0 = this.WeaponsReadyIndicatorItem;
                goto L_20B404C;
            }
            Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorItem.Refresh(this.WeaponsReadyIndicatorItem, MEM64(this + 0x18));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ActivatedSprite;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20B3CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ActivatedSprite;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20B3CA4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B3CFC;
            if (this.ActivatedSprite == 0) {
                x0 = this.ActivatedSprite;
                goto L_20B404C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ActivatedSprite);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20B404C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x2B8))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                goto L_20B404C;
            }
            UnityEngine.GameObject.SetActive(t2, (t3 & 1));
            L_20B3CFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FireToggle;
                goto L_20B3D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FireToggle;
            L_20B3D10:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                goto L_20B3DAC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.FireToggle;
                x21 = MEM64(this + 0x18);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                goto L_20B3D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.FireToggle;
            x21 = MEM64(this + 0x18);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0x3b06000;
            L_20B3D48:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20B3D64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20B3D64:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20B3D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20B3D78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B404C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B404C;
            t5 = Pixelfactor.IP.UI.TurretGridUI.CanToggleTurretActivated(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if (x20 == 0) {
                x0 = t5;
                goto L_20B404C;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t5 & 1));
            L_20B3DAC:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B404C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x2C8))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x2D0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t6;
                goto L_20B404C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsPoweredAndEnergySupplied(MEM64(this + 0x18));
            if (((t6 & t7) & 1) == 0) goto L_20B3DFC;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B404C;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_HasFullEnergyCharge(MEM64(this + 0x18));
            x20 = (t8 ^ 1);
            goto L_20B3E00;
            L_20B3DFC:
            x20 = 0;
            L_20B3E00:
            if (this.ChargeSlider == 0) {
                x0 = this.ChargeSlider;
                goto L_20B404C;
            }
            t9 = UnityEngine.Component.get_gameObject(this.ChargeSlider);
            if (t9 == 0) {
                x0 = t9;
                goto L_20B404C;
            }
            UnityEngine.GameObject.SetActive(t9, (x20 & 1));
            if ((x20 & 1) == 0) goto L_20B3EB0;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B404C;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_ChargedEnergyNormalized(MEM64(this + 0x18));
            if (this.ChargeSlider == 0) goto L_20B404C;
            t10 = INDIRECT_CALL(MEM64(MEM64(this.ChargeSlider) + 0x428))(this.ChargeSlider, MEM64(MEM64(this.ChargeSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t10;
                goto L_20B404C;
            }
            if (MEM8(MEM64(this + 0x18) + 0x70) == 0) {
                x0 = this.ChargeGraphic;
                x8 = MEM8(MEM64(this + 0x18) + 0x70);
                goto L_20B3E7C;
            }
            if (this.ChargeGraphic != 0) {
                x0 = this.ChargeGraphic;
                x10 = (this + 0x80);
                x11 = (this + 0x84);
                x8 = (this + 0x78);
                x9 = (this + 0x7c);
                goto L_20B3E90;
            }
            x0 = this.ChargeGraphic;
            goto L_20B404C;
            L_20B3E7C:
            if (x0 == 0) goto L_20B404C;
            x10 = (this + 0x90);
            x11 = (this + 0x94);
            x8 = (this + 0x88);
            x9 = (this + 0x8c);
            L_20B3E90:
            t11 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x2A8))(x0, MEM64(MEM64(x0) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_20B3EB0:
            Pixelfactor.IP.UI.TurretGridItemUI.RefreshAmmoLabel(this);
            t12 = UnityEngine.Time.get_time();
            if (t12 <= this.nextCheckAmmoStuff) goto L_20B4020;
            t13 = UnityEngine.Time.get_time();
            this.nextCheckAmmoStuff = (t13 + *(0x2ADDD88));
            t14 = Pixelfactor.IP.UI.TurretGridItemUI.GetNextProjectileClass(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t14;
                goto L_20B3F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t14;
            L_20B3F04:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) goto L_20B3FBC;
            if (x20 == 0) {
                x0 = t15;
                goto L_20B404C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x38);
                goto L_20B3F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x38);
            L_20B3F30:
            t16 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t16 & 1) == 0) goto L_20B3FBC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.NextProjectileSprite;
                goto L_20B3F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.NextProjectileSprite;
            L_20B3F58:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20B3F74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20B3F74:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20B3F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20B3F88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B404C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_20B404C;
            }
            t17 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(x20 + 0x38));
            if (x21 == 0) {
                x0 = t17;
                goto L_20B404C;
            }
            UnityEngine.UI.Image.set_sprite(x21, t17);
            L_20B3FBC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20B3FCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20B3FCC:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.SwitchProjectileButton == 0) {
                x0 = t18;
                goto L_20B404C;
            }
            t19 = UnityEngine.Component.get_gameObject(this.SwitchProjectileButton);
            if (t19 == 0) {
                x0 = t19;
                goto L_20B404C;
            }
            UnityEngine.GameObject.SetActive(t19, (t18 & 1));
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B404C;
            }
            t20 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x2B8))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t20 & 1) == 0) goto L_20B4034;
            L_20B4020:
            return;
            L_20B4034:
            Pixelfactor.IP.UI.TurretGridItemUI.TryAutoLoadTurret(this); // tail call
            return;
            L_20B404C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B40CC Offset: 0x20B40CC
        private ProjectileClass GetNextProjectileClass()
        {
            if ((*(0x3B0B9B9) & 1) != 0) {
                x19 = this;
                goto L_20B4104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B9B9) = 1;
            L_20B4104:
            if (MEM64(this + 0x18) == 0) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_20B4134;
            }
            if (MEM8(MEM64(MEM64(this + 0x18)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x11 = MEM64(MEM64(this + 0x18));
                x12 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = &slot(typeof(UnityEngine.Object));
                x9 = MEM64(this + 0x18);
                goto L_20B413C;
            }
            x8 = &slot(typeof(UnityEngine.Object));
            L_20B4134:
            x19 = 0;
            goto L_20B4150;
            L_20B413C:
            x19 = (MEM64((MEM64(x11 + 0xC8) + x12) - 0x8) == x10 ? x9 : 0);
            L_20B4150:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_20B4160;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_20B4160:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_20B4194;
            if (x19 == 0) {
                x0 = t1;
                goto L_20B41A4;
            }
            return Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.GetNextProjectileClass(x19, 0, 0); // tail call
            L_20B4194:
            return 0;
            L_20B41A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B41A8 Offset: 0x20B41A8
        private void Start()
        {
            if ((*(0x3B0B9BA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20B41E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TurretGridItemUI.SwitchAmmo()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B9BA) = 1;
            L_20B41E0:
            if (this.SwitchProjectileButton == 0) goto L_20B4238;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20B4238;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.TurretGridItemUI.SwitchAmmo()));
            if (MEM64(this.SwitchProjectileButton + 0xF8) == 0) goto L_20B4238;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SwitchProjectileButton + 0xF8), x0); // tail call
            return;
            L_20B4238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B423C Offset: 0x20B423C
        private void TryToggleActivated(bool value)
        {
            if ((*(0x3B0B9BB) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B4274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B9BB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B4274:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20B4288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_20B4288:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20B42A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20B42A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B42BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B42BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B4360;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B4360;
            t1 = Pixelfactor.IP.UI.TurretGridUI.CanToggleTurretActivated(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t1 & 1) == 0) goto L_20B4350;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this + 0x18);
                goto L_20B42F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this + 0x18);
            L_20B42F4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20B4310;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20B4310:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B4324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B4324:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B4360;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B4360;
            Pixelfactor.IP.UI.TurretGridUI.ToggleTurretActivated(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178)); // tail call
            return;
            L_20B4350:
            return;
            L_20B4360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B4364 Offset: 0x20B4364
        private void SwitchAmmo()
        {
            if ((*(0x3B0B9BC) & 1) != 0) {
                x19 = this;
                goto L_20B439C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B9BC) = 1;
            L_20B439C:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B445C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x2B8))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_20B4450;
            if (MEM64(this + 0x18) == 0) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_20B43E8;
            }
            if (MEM8(MEM64(MEM64(this + 0x18)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x11 = MEM64(MEM64(this + 0x18));
                x12 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = &slot(typeof(UnityEngine.Object));
                x9 = MEM64(this + 0x18);
                goto L_20B43F0;
            }
            x8 = &slot(typeof(UnityEngine.Object));
            L_20B43E8:
            x20 = 0;
            goto L_20B4404;
            L_20B43F0:
            x20 = (MEM64((MEM64(x11 + 0xC8) + x12) - 0x8) == x10 ? x9 : 0);
            L_20B4404:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_20B4414;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_20B4414:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B4450;
            if (x20 == 0) {
                x0 = t2;
                goto L_20B445C;
            }
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectNextProjectileClass(x20, 0, 0);
            Pixelfactor.IP.UI.TurretGridItemUI.RefreshSprite(this); // tail call
            return;
            L_20B4450:
            return;
            L_20B445C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B3718 Offset: 0x20B3718
        private void TryAutoLoadTurret()
        {
            if ((*(0x3B0B9BD) & 1) != 0) {
                x19 = this;
                goto L_20B3750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B9BD) = 1;
            L_20B3750:
            if (MEM64(this + 0x18) == 0) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_20B3780;
            }
            if (MEM8(MEM64(MEM64(this + 0x18)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x11 = MEM64(MEM64(this + 0x18));
                x12 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = &slot(typeof(UnityEngine.Object));
                x9 = MEM64(this + 0x18);
                goto L_20B3788;
            }
            x8 = &slot(typeof(UnityEngine.Object));
            L_20B3780:
            x20 = 0;
            goto L_20B379C;
            L_20B3788:
            x20 = (MEM64((MEM64(x11 + 0xC8) + x12) - 0x8) == x10 ? x9 : 0);
            L_20B379C:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_20B37AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_20B37AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B37D4;
            Pixelfactor.IP.UI.TurretGridItemUI.AutoLoadTurret(this, x20); // tail call
            return;
            L_20B37D4:
            return;
        }

        // RVA: 0x20B39C4 Offset: 0x20B39C4
        private void RefreshFiringArcSprite()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B3AD4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x268))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x270), x2, x3, x4, x5, x6, x7);
            if (this.FiringArcSprite == 0) {
                x0 = t1;
                goto L_20B3AD4;
            }
            UnityEngine.Behaviour.set_enabled(this.FiringArcSprite, (t1 & 1));
            if ((t1 & 1) == 0) goto L_20B3AC8;
            if (this.FiringArcSprite == 0) {
                x0 = this.FiringArcSprite;
                goto L_20B3AD4;
            }
            t2 = UnityEngine.Component.get_transform(this.FiringArcSprite);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20B3AD4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_20B3AD4;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(MEM64(this + 0x18) + 0x28));
            if (t3 == 0) {
                x0 = t3;
                goto L_20B3AD4;
            }
            UnityEngine.Transform.get_localRotation(t3);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t2 == 0) {
                x0 = t4;
                goto L_20B3AD4;
            }
            UnityEngine.Transform.set_localRotation(t2, 0);
            if (MEM64(this + 0x18) == 0) goto L_20B3AD4;
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_20B3AD4;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFiringArcSprite(MEM64(MEM64(this + 0x18) + 0x28));
            if (this.FiringArcSprite == 0) {
                x0 = t5;
                goto L_20B3AD4;
            }
            UnityEngine.UI.Image.set_sprite(this.FiringArcSprite, t5); // tail call
            return;
            L_20B3AC8:
            return;
            L_20B3AD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B37E0 Offset: 0x20B37E0
        private void RefreshSprite()
        {
            if ((*(0x3B0B9BE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B3828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass));
            *(0x3B0B9BE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B3828:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TurretIconSprite;
                goto L_20B383C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TurretIconSprite;
            L_20B383C:
            if (*(0x3B067FB) != 0) goto L_20B385C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20B385C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B3870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B3870:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B39C0;
            if (MEM64(this + 0x18) == 0) goto L_20B39C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_20B39C0;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetBayComponentOrAmmoSprite(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x28));
            if (x20 == 0) {
                x0 = t1;
                goto L_20B39C0;
            }
            UnityEngine.UI.Image.set_sprite(x20, t1);
            if (MEM64(this + 0x18) == 0) goto L_20B39C0;
            if (MEM64(MEM64(this + 0x18) + 0x78) == 0) goto L_20B39C0;
            t2 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(MEM64(this + 0x18) + 0x78) + 0x20));
            if (this.ComponentShortIconName == 0) {
                x0 = t2;
                goto L_20B39C0;
            }
            UnityEngine.Behaviour.set_enabled(this.ComponentShortIconName, ((-t2) & 1));
            if (this.ComponentShortIconName == 0) {
                x0 = this.ComponentShortIconName;
                goto L_20B39C0;
            }
            t3 = UnityEngine.Behaviour.get_enabled(this.ComponentShortIconName);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20B3918;
            }
            if (this.ComponentShortIconName == 0) {
                x0 = this.ComponentShortIconName;
                goto L_20B39C0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ComponentShortIconName) + 0x558))(this.ComponentShortIconName, MEM64(MEM64(MEM64(this + 0x18) + 0x78) + 0x20), MEM64(MEM64(this.ComponentShortIconName) + 0x560), x3, x4, x5, x6, x7);
            x0 = t4;
            L_20B3918:
            if (MEM64(this + 0x18) == 0) goto L_20B39C0;
            if (MEM64(MEM64(this + 0x18) + 0x78) == 0) goto L_20B3948;
            if (MEM8(MEM64(MEM64(MEM64(this + 0x18) + 0x78)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C)) {
                x10 = MEM64(MEM64(MEM64(this + 0x18) + 0x78));
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C);
                x8 = MEM64(MEM64(this + 0x18) + 0x78);
                x9 = typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass);
                goto L_20B3950;
            }
            L_20B3948:
            x20 = 0;
            goto L_20B3964;
            L_20B3950:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_20B3964:
            if (this.TurretIconSprite == 0) {
                x0 = this.TurretIconSprite;
                goto L_20B39C0;
            }
            t5 = UnityEngine.UI.Graphic.get_rectTransform(this.TurretIconSprite);
            if (x20 == 0) {
                x0 = t5;
                goto L_20B3984;
            }
            f8 = 0;
            x0 = t5;
            goto L_20B398C;
            L_20B3984:
            f8 = ?;
            L_20B398C:
            Pixelfactor.IP.UI.RectTransformExtensiosn.SetRight(x0, 0);
            if (this.TurretIconSprite == 0) {
                x0 = this.TurretIconSprite;
                goto L_20B39C0;
            }
            UnityEngine.UI.Graphic.get_rectTransform(this.TurretIconSprite);
            Pixelfactor.IP.UI.RectTransformExtensiosn.SetBottom(x0, 0); // tail call
            return;
            L_20B39C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B3614 Offset: 0x20B3614
        private void RefreshAmmoLabel()
        {
            if ((*(0x3B0B9BF) & 1) != 0) {
                x19 = this;
                goto L_20B3640;
            }
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0B9BF) = 1;
            L_20B3640:
            local_c = 0;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B3714;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x288))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x290), x2, x3, x4, x5, x6, x7);
            if (this.AmmoLabel == 0) {
                x0 = t1;
                goto L_20B3714;
            }
            UnityEngine.Behaviour.set_enabled(this.AmmoLabel, (t1 & 1));
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B3714;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x288))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20B3708;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B3714;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x298))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x2A0), x2, x3, x4, x5, x6, x7);
            local_c = t3;
            if (t3 == this.lastAmmoCount) goto L_20B3708;
            this.lastAmmoCount = t3;
            if (t3 < 1) {
                x0 = t3;
                x20 = this.AmmoLabel;
                goto L_20B36E4;
            }
            t4 = System.Int32.ToString((sp + 12));
            if (this.AmmoLabel == 0) {
                x0 = t4;
                goto L_20B3714;
            }
            x1 = t4;
            x20 = this.AmmoLabel;
            x8 = MEM64(this.AmmoLabel);
            goto L_20B36F8;
            L_20B36E4:
            if (x20 == 0) goto L_20B3714;
            x1 = "-" /* string literal */;
            x8 = MEM64(x20);
            L_20B36F8:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x558))(x20, x1, MEM64(x8 + 0x560), x3, x4, x5, x6, x7);
            L_20B3708:
            return;
            L_20B3714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B4574 Offset: 0x20B4574
        private void Update()
        {
            if ((*(0x3B0B9C0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B45A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9C0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B45A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20B45BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_20B45BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B4610;
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_20B461C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x40);
                goto L_20B45EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this + 0x18) + 0x40);
            L_20B45EC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B4610;
            Pixelfactor.IP.UI.TurretGridItemUI.RefreshVolatile(this); // tail call
            return;
            L_20B4610:
            return;
            L_20B461C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B4460 Offset: 0x20B4460
        private void AutoLoadTurret(ProjectileTurretComponent p)
        {
            if ((*(0x3B0B9C1) & 1) != 0) {
                x0 = this;
                x1 = p;
                x19 = this;
                x20 = p;
                goto L_20B4494;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9C1) = 1;
            L_20B4494:
            if (p == 0) goto L_20B4570;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(p + 0x80);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20B44B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(p + 0x80);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20B44B4:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_20B44F4;
            L_20B44C8:
            t2 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectNextProjectileClass(p, 0, 0);
            if ((t2 & 1) != 0) goto L_20B4524;
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.SelectFirstProjectileClass(p, 0);
            goto L_20B4524;
            L_20B44F4:
            t3 = INDIRECT_CALL(MEM64(MEM64(p) + 0x288))(p, MEM64(MEM64(p) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_20B4524;
            t4 = INDIRECT_CALL(MEM64(MEM64(p) + 0x2A8))(p, MEM64(MEM64(p) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_20B44C8;
            L_20B4524:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(p + 0x80);
                goto L_20B4538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(p + 0x80);
            L_20B4538:
            t5 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t5 & 1) == 0) goto L_20B4560;
            Pixelfactor.IP.UI.TurretGridItemUI.RefreshSprite(this); // tail call
            return;
            L_20B4560:
            return;
            L_20B4570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B4620 Offset: 0x20B4620
        public void OnPlayerUnitChanged()
        {
            if (this.ShipComponentUI == 0) {
                x0 = this.ShipComponentUI;
                goto L_20B4638;
            }
            Pixelfactor.IP.UI.Screens.Hud.Components.TurretComponentUI.ClearFlashState(this.ShipComponentUI); // tail call
            return;
            L_20B4638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B463C Offset: 0x20B463C
        public override void CleanupOnDisable()
        {
            if (this.ShipComponentUI == 0) {
                x0 = this.ShipComponentUI;
                goto L_20B4654;
            }
            Pixelfactor.IP.UI.Screens.Hud.Components.TurretComponentUI.ClearFlashState(this.ShipComponentUI); // tail call
            return;
            L_20B4654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B4658 Offset: 0x20B4658
        public void .ctor()
        {
            if ((*(0x3B0B9C2) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<TurretComponent>..ctor()));
                goto L_20B468C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<TurretComponent>..ctor()));
            *(0x3B0B9C2) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<TurretComponent>..ctor()));
            L_20B468C:
            this.lastAmmoCount = -1;
            this.ChargedColor = *(0x2B421B0);
            this.ChargingColor = *(0x2B41820);
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
