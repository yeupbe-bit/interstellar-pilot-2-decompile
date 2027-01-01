// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ShipScan
// TypeDefIndex: 517
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ShipScan
{
    public class ShipScanScreen : EngineScreen
    {
        // ---- Fields ----
        public FactionContextButton FactionContextButton; // 0xB8
        public Image UnitRenderImage; // 0xC0
        public DockingBayButtonController DockingBayButtonController; // 0xC8
        public Transform PanelsRoot; // 0xD0
        public GameObject DefaultPanel; // 0xD8
        public Transform TogglesRoot; // 0xE0
        public Toggle DockedShipsToggle; // 0xE8
        public Toggle FactoryToggle; // 0xF0
        public Toggle CargoToggle; // 0xF8
        public Toggle ComponentsToggle; // 0x100
        public Toggle AsteroidToggle; // 0x108
        public GameObject PilotRoot; // 0x110
        public TextMeshProUGUI PilotText; // 0x118
        public GameObject CurrentOrderRoot; // 0x120
        public Transform PassengersLabelRoot; // 0x128
        public TextMeshProUGUI PassengersLabel; // 0x130
        public Text ShipNameLabel; // 0x138
        public Unit Unit; // 0x140
        public ShipCargoItemList CargoItemList; // 0x148
        public ShipComponentsItemList ComponentsList; // 0x150
        public DockedShipItemList DockedShipsList; // 0x158
        public CargoFactoryItemListUI CargoFactoryList; // 0x160
        public UnitConditionControllerUI UnitConditionController; // 0x168
        public Transform HullSliderRoot; // 0x170
        public HullSlider HullSlider; // 0x178
        public Transform CargoSliderRoot; // 0x180
        public CargoUsageSlider CargoSlider; // 0x188
        public Transform CapacitorSliderRoot; // 0x190
        public CapacitorSlider CapacitorSlider; // 0x198
        public TextMeshProUGUI CurrentOrderText; // 0x1A0
        public TextMeshProUGUI AsteroidYieldLabel; // 0x1A8
        public TextMeshProUGUI AsteroidYieldTypesLabel; // 0x1B0

        // ---- Methods ----

        // RVA: 0x21B8FF8 Offset: 0x21B8FF8
        protected override void awake()
        {
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_21B9020;
            }
            UnityEngine.Behaviour.set_enabled(this.UnitConditionController, 0); // tail call
            return;
            L_21B9020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B9024 Offset: 0x21B9024
        protected override void refresh()
        {
            if ((*(0x3B0C36A) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21B90A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C36A) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21B90A8:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21B90C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Unit;
            L_21B90C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B9114;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21B9A00;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.Unit);
            if (t2 != 1) goto L_21B9128;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_21B9A00;
            }
            if (MEM64(this.Unit + 0xE0) == 0) {
                x0 = t2;
                goto L_21B9A00;
            }
            x20 = (MEM32(MEM64(this.Unit + 0xE0) + 0xA0) == 0 ? 1 : 0);
            goto L_21B912C;
            L_21B9114:
            return;
            L_21B9128:
            x20 = 0;
            L_21B912C:
            if (this.CurrentOrderRoot == 0) {
                x0 = this.CurrentOrderRoot;
                goto L_21B9A00;
            }
            t3 = UnityEngine.GameObject.get_gameObject(this.CurrentOrderRoot);
            if (t3 == 0) {
                x0 = t3;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t3, x20);
            if (this.PilotRoot == 0) {
                x0 = this.PilotRoot;
                goto L_21B9A00;
            }
            t4 = UnityEngine.GameObject.get_gameObject(this.PilotRoot);
            if (t4 == 0) {
                x0 = t4;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t4, x20);
            if (x20 == 0) goto L_21B924C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.CurrentOrderText;
                x21 = this.Unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21B9190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.CurrentOrderText;
            x21 = this.Unit;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21B9190:
            if (*(0x3B067FB) != 0) goto L_21B91B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21B91B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21B91C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21B91C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21B9A00;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t5;
                goto L_21B91F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t5;
            L_21B91F8:
            t6 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x21, x22);
            if (x20 == 0) {
                x0 = t6;
                goto L_21B9A00;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t6, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            t8 = Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.GetPilotText(t7, this.Unit);
            if (this.PilotText == 0) {
                x0 = t8;
                goto L_21B9A00;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.PilotText) + 0x558))(this.PilotText, t8, MEM64(MEM64(this.PilotText) + 0x560), x3, x4, x5, x6, x7);
            L_21B924C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.ShipNameLabel;
                x21 = this.Unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21B9268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.ShipNameLabel;
            x21 = this.Unit;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21B9268:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            if (x20 == 0) {
                x0 = t10;
                goto L_21B9A00;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t10, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.Unit == 0) {
                x0 = t11;
                goto L_21B9A00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x90);
                goto L_21B92B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.Unit + 0x90);
            L_21B92B0:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) goto L_21B92EC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21B92D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_21B92D8:
            t13 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x20);
            x20 = (t13 & 1);
            goto L_21B92F0;
            L_21B92EC:
            x20 = 0;
            L_21B92F0:
            if (this.HullSliderRoot == 0) {
                x0 = this.HullSliderRoot;
                goto L_21B9A00;
            }
            t14 = UnityEngine.Component.get_gameObject(this.HullSliderRoot);
            if (t14 == 0) {
                x0 = t14;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t14, x20);
            if (x20 == 0) goto L_21B9338;
            if (this.HullSlider == 0) {
                x0 = this.HullSlider;
                goto L_21B9A00;
            }
            MEM64(this.HullSlider + 0x18) = this.Unit;
            IL2CPP_WRITE_BARRIER((this.HullSlider + 0x18), this.Unit);
            if (this.HullSlider == 0) {
                x0 = this.HullSlider;
                goto L_21B9A00;
            }
            Pixelfactor.IP.UI.HullSlider.Refresh(this.HullSlider);
            L_21B9338:
            Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.RefreshPassengersText(this);
            if (this.ComponentsToggle == 0) {
                x0 = this.ComponentsToggle;
                goto L_21B9A00;
            }
            t15 = UnityEngine.Component.get_gameObject(this.ComponentsToggle);
            if (this.Unit == 0) {
                x0 = t15;
                goto L_21B9A00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t15;
                x21 = MEM64(this.Unit + 0x88);
                goto L_21B9370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t15;
            x21 = MEM64(this.Unit + 0x88);
            L_21B9370:
            t16 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t16;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(x20, (t16 & 1));
            if (this.CargoToggle == 0) {
                x0 = this.CargoToggle;
                goto L_21B9A00;
            }
            t17 = UnityEngine.Component.get_gameObject(this.CargoToggle);
            if (this.Unit == 0) {
                x0 = t17;
                goto L_21B9A00;
            }
            t18 = UnityEngine.Object.op_Inequality(MEM64(this.Unit + 0x88), 0);
            if (t17 == 0) {
                x0 = t18;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t17, (t18 & 1));
            if (this.Unit == 0) goto L_21B9A00;
            t19 = UnityEngine.Object.op_Inequality(MEM64(this.Unit + 0x88), 0);
            if ((t19 & 1) == 0) goto L_21B942C;
            if (this.Unit == 0) {
                x0 = t19;
                goto L_21B9A00;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t19;
                goto L_21B9A00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC8);
                goto L_21B9414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC8);
            L_21B9414:
            t20 = UnityEngine.Object.op_Inequality(x20, 0);
            x20 = (t20 & 1);
            goto L_21B9430;
            L_21B942C:
            x20 = 0;
            L_21B9430:
            if (this.CargoSliderRoot == 0) {
                x0 = this.CargoSliderRoot;
                goto L_21B9A00;
            }
            t21 = UnityEngine.Component.get_gameObject(this.CargoSliderRoot);
            if (t21 == 0) {
                x0 = t21;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t21, x20);
            if (x20 == 0) goto L_21B9554;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21B9A00;
            }
            t22 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.Unit);
            if (this.CargoSlider == 0) {
                x0 = t22;
                goto L_21B9A00;
            }
            Pixelfactor.IP.UI.CargoUsageSlider.RefreshFromCargoBayComponent(this.CargoSlider, t22);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.CargoToggle;
                x21 = this.Unit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21B949C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.CargoToggle;
            x21 = this.Unit;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21B949C:
            t23 = Pixelfactor.IP.Engine.UnitExtensions.HasAnyCargo(x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t23;
                x9 = MEM32(MEM64(x24) + 0xE0);
                goto L_21B94C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t23;
            L_21B94C0:
            if (*(0x3B07B16) != 0) goto L_21B94E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21B94E0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21B94F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21B94F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B9A00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21B9A00;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) == 0) goto L_21B9A00;
            if ((x21 & 1) == 0) {
                x11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0);
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_21B9528;
            }
            x10 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x98);
            x11 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x9c);
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x90);
            x9 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x94);
            goto L_21B9538;
            L_21B9528:
            x10 = (x11 + 0x88);
            x11 = (x11 + 0x8c);
            x8 = (x11 + 0x80);
            x9 = (x11 + 0x84);
            L_21B9538:
            Pixelfactor.IP.UI.SelectableExtensions.SetTextColor(x20, 0);
            L_21B9554:
            if (this.Unit == 0) goto L_21B9A00;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_21B9570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.Unit + 0x88);
            L_21B9570:
            t24 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t24 & 1) == 0) goto L_21B95C0;
            if (this.Unit == 0) {
                x0 = t24;
                goto L_21B9A00;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t24;
                goto L_21B9A00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC0);
                goto L_21B95A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC0);
            L_21B95A8:
            t25 = UnityEngine.Object.op_Inequality(x20, 0);
            x20 = t25;
            goto L_21B95C4;
            L_21B95C0:
            x20 = 0;
            L_21B95C4:
            if (this.CapacitorSliderRoot == 0) {
                x0 = this.CapacitorSliderRoot;
                goto L_21B9A00;
            }
            t26 = UnityEngine.Component.get_gameObject(this.CapacitorSliderRoot);
            if (t26 == 0) {
                x0 = t26;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t26, (x20 & 1));
            if ((x20 & 1) == 0) goto L_21B961C;
            if (this.Unit == 0) goto L_21B9A00;
            if (MEM64(this.Unit + 0x88) == 0) goto L_21B9A00;
            if (this.CapacitorSlider == 0) {
                x0 = this.CapacitorSlider;
                goto L_21B9A00;
            }
            MEM64(this.CapacitorSlider + 0x18) = MEM64(MEM64(this.Unit + 0x88) + 0xC0);
            IL2CPP_WRITE_BARRIER((this.CapacitorSlider + 0x18), MEM64(MEM64(this.Unit + 0x88) + 0xC0));
            if (this.CapacitorSlider == 0) {
                x0 = this.CapacitorSlider;
                goto L_21B9A00;
            }
            Pixelfactor.IP.UI.CapacitorSlider.Refresh(this.CapacitorSlider);
            L_21B961C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21B9630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_21B9630:
            t27 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x20);
            if (this.UnitConditionController == 0) {
                x0 = t27;
                goto L_21B9A00;
            }
            t28 = UnityEngine.Component.get_gameObject(this.UnitConditionController);
            if (t28 == 0) {
                x0 = t28;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t28, (t27 & 1));
            if ((t27 & 1) == 0) goto L_21B9690;
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_21B9A00;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.UnitConditionController, this.Unit);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_21B9A00;
            }
            t29 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            x0 = t29;
            L_21B9690:
            if (this.Unit == 0) goto L_21B9A00;
            if (MEM64(this.Unit + 0xE0) == 0) {
                x0 = MEM64(this.Unit + 0xE0);
                goto L_21B9A00;
            }
            t30 = Pixelfactor.IP.Engine.UnitClass.GetRenderSprite(MEM64(this.Unit + 0xE0));
            if (this.UnitRenderImage == 0) {
                x0 = t30;
                goto L_21B9A00;
            }
            UnityEngine.UI.Image.set_sprite(this.UnitRenderImage, t30);
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21B9A00;
            }
            t31 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.Unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t31;
                goto L_21B96E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t31;
            L_21B96E8:
            t32 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t32 & 1) == 0) {
                x0 = t32;
                goto L_21B9748;
            }
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21B9A00;
            }
            t33 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.Unit);
            t34 = Pixelfactor.IP.UI.Screens.UIHelper.GetCargoItems(t33);
            if (this.CargoItemList == 0) {
                x0 = t34;
                goto L_21B9A00;
            }
            t35 = INDIRECT_CALL(MEM64(MEM64(this.CargoItemList) + 0x1E8))(this.CargoItemList, t34, MEM64(MEM64(this.CargoItemList) + 0x1F0), x3, x4, x5, x6, x7);
            if (this.CargoItemList == 0) {
                x0 = this.CargoItemList;
                goto L_21B9A00;
            }
            t36 = INDIRECT_CALL(MEM64(MEM64(this.CargoItemList) + 0x208))(this.CargoItemList, MEM64(MEM64(this.CargoItemList) + 0x210), x2, x3, x4, x5, x6, x7);
            x0 = t36;
            L_21B9748:
            if (this.Unit == 0) goto L_21B9A00;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x78);
                goto L_21B9764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.Unit + 0x78);
            L_21B9764:
            t37 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t37 & 1) == 0) {
                x20 = t37;
                goto L_21B9804;
            }
            if (this.Unit == 0) {
                x0 = t37;
                goto L_21B9A00;
            }
            if (MEM64(this.Unit + 0x78) == 0) {
                x0 = t37;
                goto L_21B9A00;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = t37;
                x21 = this.AsteroidYieldLabel;
                x22 = MEM32(MEM64(this.Unit + 0x78) + 0x18);
                goto L_21B97AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = t37;
            x21 = this.AsteroidYieldLabel;
            x22 = MEM32(MEM64(this.Unit + 0x78) + 0x18);
            L_21B97AC:
            t38 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x22);
            if (x21 == 0) {
                x0 = t38;
                goto L_21B9A00;
            }
            t39 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x558))(x21, t38, MEM64(MEM64(x21) + 0x560), x3, x4, x5, x6, x7);
            if (this.Unit == 0) {
                x0 = t39;
                goto L_21B9A00;
            }
            t40 = Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.GetAsteroidYieldTypes(t39, MEM64(this.Unit + 0x78));
            if (this.AsteroidYieldTypesLabel == 0) {
                x0 = t40;
                goto L_21B9A00;
            }
            t41 = INDIRECT_CALL(MEM64(MEM64(this.AsteroidYieldTypesLabel) + 0x558))(this.AsteroidYieldTypesLabel, t40, MEM64(MEM64(this.AsteroidYieldTypesLabel) + 0x560), x3, x4, x5, x6, x7);
            L_21B9804:
            Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.RefreshComponentsList(this);
            Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.RefreshDockedShipsList(this);
            Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.RefreshCargoFactoryList(this);
            if (this.AsteroidToggle == 0) {
                x0 = this.AsteroidToggle;
                goto L_21B9A00;
            }
            t42 = UnityEngine.Component.get_gameObject(this.AsteroidToggle);
            if (t42 == 0) {
                x0 = t42;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t42, (x20 & 1));
            if (this.FactoryToggle == 0) {
                x0 = this.FactoryToggle;
                goto L_21B9A00;
            }
            t43 = UnityEngine.Component.get_gameObject(this.FactoryToggle);
            if (this.Unit == 0) {
                x0 = t43;
                goto L_21B9A00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t43;
                x21 = MEM64(this.Unit + 0x88);
                goto L_21B986C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t43;
            x21 = MEM64(this.Unit + 0x88);
            L_21B986C:
            t44 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t44 & 1) == 0) goto L_21B98BC;
            if (this.Unit == 0) {
                x0 = t44;
                goto L_21B9A00;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t44;
                goto L_21B9A00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.Unit + 0x88) + 0x108);
                goto L_21B98A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(this.Unit + 0x88) + 0x108);
            L_21B98A4:
            t45 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 != 0) {
                x0 = t45;
                goto L_21B98C4;
            }
            x0 = t45;
            goto L_21B9A00;
            L_21B98BC:
            if (x20 == 0) {
                x0 = 0;
                goto L_21B9A00;
            }
            x0 = 0;
            L_21B98C4:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (this.DockedShipsToggle == 0) {
                x0 = this.DockedShipsToggle;
                goto L_21B9A00;
            }
            t46 = UnityEngine.Component.get_gameObject(this.DockedShipsToggle);
            if (this.Unit == 0) {
                x0 = t46;
                goto L_21B9A00;
            }
            t47 = Pixelfactor.IP.Engine.Unit.get_IsDockable(this.Unit);
            if (t46 == 0) {
                x0 = t47;
                goto L_21B9A00;
            }
            UnityEngine.GameObject.SetActive(t46, (t47 & 1));
            t48 = Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.GetDefaultToggleOn(this);
            if (this.TogglesRoot == 0) {
                x0 = t48;
                goto L_21B9A00;
            }
            x20 = t48;
            x21 = 0;
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            x8 = this.TogglesRoot;
            L_21B9930:
            t49 = UnityEngine.Transform.get_childCount(x8);
            if (x21 >= t49) goto L_21B99B0;
            if (this.TogglesRoot == 0) {
                x0 = this.TogglesRoot;
                goto L_21B9A00;
            }
            t50 = UnityEngine.Transform.GetChild(this.TogglesRoot, x21);
            if (t50 == 0) {
                x0 = t50;
                goto L_21B9A00;
            }
            t51 = UnityEngine.Component.GetComponent<object>(t50);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t51;
                goto L_21B997C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t51;
            L_21B997C:
            t52 = UnityEngine.Object.op_Equality(x22, x20);
            if (x22 == 0) {
                x0 = t52;
                goto L_21B9A00;
            }
            UnityEngine.UI.Toggle.set_isOn(x22, (t52 & 1));
            if (this.TogglesRoot != 0) {
                x21 = (x21 + 1);
                x8 = this.TogglesRoot;
                goto L_21B9930;
            }
            goto L_21B9A00;
            L_21B99B0:
            if (this.DockingBayButtonController == 0) {
                x0 = this.DockingBayButtonController;
                goto L_21B9A00;
            }
            MEM64(this.DockingBayButtonController + 0x28) = this.Unit;
            IL2CPP_WRITE_BARRIER((this.DockingBayButtonController + 0x28), this.Unit);
            if (this.DockingBayButtonController == 0) {
                x0 = this.DockingBayButtonController;
                goto L_21B9A00;
            }
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.Refresh(this.DockingBayButtonController);
            if (this.Unit == 0) goto L_21B9A00;
            if (this.FactionContextButton == 0) {
                x0 = this.FactionContextButton;
                goto L_21B9A00;
            }
            Pixelfactor.IP.UI.FactionContextButton.SetFaction(this.FactionContextButton, MEM64(this.Unit + 0xA8)); // tail call
            return;
            L_21B9A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B9C04 Offset: 0x21B9C04
        private string GetAsteroidYieldTypes(Asteroid asteroid)
        {
            if ((*(0x3B0C36B) & 1) != 0) {
                x0 = this;
                x1 = asteroid;
                x19 = asteroid;
                goto L_21B9CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<AsteroidYieldItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<AsteroidYieldItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<AsteroidYieldItem, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AsteroidYieldItem, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AsteroidYieldItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidYieldItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidYieldItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c.<GetAsteroidYieldTypes>b__34_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c.<GetAsteroidYieldTypes>b__34_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c__DisplayClass34_0.<GetAsteroidYieldTypes>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c__DisplayClass34_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            *(0x3B0C36B) = 1;
            L_21B9CE0:
            if (asteroid == 0) goto L_21B9F74;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(asteroid + 0x20);
                goto L_21B9D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(asteroid + 0x20);
            L_21B9D00:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B9D98;
            if (MEM64(asteroid + 0x20) == 0) {
                x0 = t1;
                goto L_21B9F74;
            }
            if (MEM64(MEM64(asteroid + 0x20) + 0x48) == 0) {
                x0 = t1;
                goto L_21B9F74;
            }
            if (MEM32(MEM64(MEM64(asteroid + 0x20) + 0x48) + 0x18) < 1) goto L_21B9D98;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c__DisplayClass34_0));
            if (x0 == 0) goto L_21B9F74;
            System.Object.ctor(x0);
            if (MEM64(asteroid + 0x20) == 0) goto L_21B9F74;
            if (MEM64(MEM64(asteroid + 0x20) + 0x48) == 0) goto L_21B9F74;
            if (MEM32(MEM64(MEM64(asteroid + 0x20) + 0x48) + 0x18) != 1) {
                x20 = x0;
                x21 = MEM64(MEM64(asteroid + 0x20) + 0x48);
                goto L_21B9DB8;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(asteroid + 0x20) + 0x48), 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_21B9F74;
            }
            if (MEM64(t2 + 0x10) == 0) {
                x0 = t2;
                goto L_21B9F74;
            }
            x0 = MEM64(MEM64(t2 + 0x10) + 0x30);
            goto L_21B9DA4;
            L_21B9D98:
            x0 = "-" /* string literal */;
            L_21B9DA4:
            return x0;
            L_21B9DB8:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c));
                goto L_21B9DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c));
            L_21B9DD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x25 = &slot(typeof(System.Func<AsteroidYieldItem, float>));
                goto L_21B9E3C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x25 = &slot(typeof(System.Func<AsteroidYieldItem, float>));
                goto L_21B9DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x25 = &slot(typeof(System.Func<AsteroidYieldItem, float>));
            L_21B9DF8:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_21B9F74;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c.<GetAsteroidYieldTypes>b__34_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21B9E3C:
            t3 = System.Linq.Enumerable.Select<object, float>(x21, x22);
            t4 = System.Linq.Enumerable.Sum(t3);
            MEM32(x20 + 0x10) = t4;
            if (MEM64(asteroid + 0x20) == 0) goto L_21B9F74;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x19 = MEM64(MEM64(asteroid + 0x20) + 0x48);
                goto L_21B9E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x19 = MEM64(MEM64(asteroid + 0x20) + 0x48);
            L_21B9E80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21B9EE0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_21B9E9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_21B9E9C:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_21B9F74;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c.<GetAsteroidYieldTypes>b__34_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21B9EE0:
            t5 = System.Linq.Enumerable.OrderByDescending<object, float>(x19, x21);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<AsteroidYieldItem, string>));
            if (x0 == 0) goto L_21B9F74;
            System.Func<object, object>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c__DisplayClass34_0.<GetAsteroidYieldTypes>b__2()));
            t6 = System.Linq.Enumerable.Select<object, object>(t5, x0);
            return System.String.Join(", " /* string literal */, t6); // tail call
            L_21B9F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA248 Offset: 0x21BA248
        private Toggle GetDefaultToggleOn()
        {
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21BA27C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.Unit);
            return MEM64(this[(t1 == 0x10 ? 0x108 : 0xf8)]);
            L_21BA27C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA288 Offset: 0x21BA288
        private void FactionInfoButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BA2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21BA2B4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21BA2EC;
            if (this.Unit == 0) goto L_21BA2EC;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFactionsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.Unit + 0xA8)); // tail call
            return;
            L_21BA2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B9A04 Offset: 0x21B9A04
        private string GetPilotText(Unit unit)
        {
            if ((*(0x3B0C36C) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_21B9A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" ({0})" /* string literal */);
            *(0x3B0C36C) = 1;
            L_21B9A48:
            if (unit == 0) goto L_21B9B10;
            if (MEM64(unit + 0x88) == 0) goto L_21B9B10;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_21B9A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_21B9A70:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B9AF4;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_21B9B10;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x140) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_21B9B10;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(MEM64(MEM64(unit + 0x88) + 0x140));
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_21B9B10;
            }
            t3 = Pixelfactor.IP.Engine.PersonExtensions.GetPilotExtraInfoText(MEM64(MEM64(unit + 0x88) + 0x140));
            t4 = System.String.IsNullOrEmpty(t3);
            if ((t4 & 1) != 0) {
                x19 = t2;
                goto L_21B9B00;
            }
            t5 = System.String.Format(" ({0})" /* string literal */, t3);
            return System.String.Concat(t2, t5); // tail call
            L_21B9AF4:
            x19 = "-" /* string literal */;
            L_21B9B00:
            return x19;
            L_21B9B10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B9B14 Offset: 0x21B9B14
        private void RefreshPassengersText()
        {
            if ((*(0x3B0C36D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B9B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C36D) = 1;
            L_21B9B40:
            if (this.Unit == 0) goto L_21B9C00;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_21B9B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x88);
            L_21B9B64:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B9B9C;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_21B9C00;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_21B9C00;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(MEM64(this.Unit + 0x88));
            x20 = (t2 > 0 ? 1 : 0);
            goto L_21B9BA0;
            L_21B9B9C:
            x20 = 0;
            L_21B9BA0:
            if (this.PassengersLabelRoot == 0) {
                x0 = this.PassengersLabelRoot;
                goto L_21B9C00;
            }
            t3 = UnityEngine.Component.get_gameObject(this.PassengersLabelRoot);
            if (t3 == 0) {
                x0 = t3;
                goto L_21B9C00;
            }
            UnityEngine.GameObject.SetActive(t3, x20);
            if (x20 == 0) goto L_21B9BF4;
            t4 = Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.GetPassengersText(this);
            if (this.PassengersLabel == 0) {
                x0 = t4;
                goto L_21B9C00;
            }
            goto MEM64(MEM64(this.PassengersLabel) + 0x558); // indirect jump / switch
            L_21B9BF4:
            return;
            L_21B9C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA2F0 Offset: 0x21BA2F0
        private string GetPassengersText()
        {
            if ((*(0x3B0C36E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BA344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C36E) = 1;
            L_21BA344:
            if (this.Unit == 0) goto L_21BA420;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_21BA368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x88);
            L_21BA368:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BA404;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_21BA420;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_21BA420;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCount(MEM64(this.Unit + 0x88));
            local_c = t2;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.Unit == 0) goto L_21BA420;
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_21BA420;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(MEM64(this.Unit + 0x88));
            local_8 = t3;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("{0} / {1}" /* string literal */, x0, x0);
            x0 = t4;
            goto L_21BA410;
            L_21BA404:
            x0 = "-" /* string literal */;
            L_21BA410:
            return x0;
            L_21BA420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA130 Offset: 0x21BA130
        private void RefreshCargoFactoryList()
        {
            if ((*(0x3B0C36F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BA168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryItem>.ClearActiveItems()));
            *(0x3B0C36F) = 1;
            L_21BA168:
            if (this.Unit == 0) goto L_21BA244;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BA18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BA18C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BA20C;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_21BA244;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t1;
                goto L_21BA244;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Unit + 0x88) + 0x108);
                goto L_21BA1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.Unit + 0x88) + 0x108);
            L_21BA1C4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21BA20C;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_21BA244;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t2;
                goto L_21BA244;
            }
            if (MEM64(MEM64(this.Unit + 0x88) + 0x108) == 0) {
                x0 = t2;
                goto L_21BA244;
            }
            if (this.CargoFactoryList == 0) {
                x0 = this.CargoFactoryList;
                goto L_21BA244;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.CargoFactoryList) + 0x1E8))(this.CargoFactoryList, MEM64(MEM64(MEM64(this.Unit + 0x88) + 0x108) + 0x48), MEM64(MEM64(this.CargoFactoryList) + 0x1F0), x3, x4, x5, x6, x7);
            goto L_21BA224;
            L_21BA20C:
            if (this.CargoFactoryList == 0) {
                x0 = this.CargoFactoryList;
                goto L_21BA244;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(this.CargoFactoryList);
            L_21BA224:
            if (this.CargoFactoryList == 0) {
                x0 = this.CargoFactoryList;
                goto L_21BA244;
            }
            goto MEM64(MEM64(this.CargoFactoryList) + 0x208); // indirect jump / switch
            L_21BA244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B9F78 Offset: 0x21B9F78
        private void RefreshComponentsList()
        {
            if ((*(0x3B0C370) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B9FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.ClearActiveItems()));
            *(0x3B0C370) = 1;
            L_21B9FB0:
            if (this.Unit == 0) goto L_21BA044;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_21B9FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x88);
            L_21B9FD4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.ComponentsList;
                goto L_21BA00C;
            }
            if (this.Unit == 0) {
                x0 = t1;
                goto L_21BA044;
            }
            if (this.ComponentsList == 0) {
                x0 = t1;
                goto L_21BA044;
            }
            Pixelfactor.IP.UI.ShipComponentsItemList.SetItemsFromUnitComponents(this.ComponentsList, MEM64(this.Unit + 0x88));
            goto L_21BA024;
            L_21BA00C:
            if (x8 == 0) goto L_21BA044;
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(x8);
            L_21BA024:
            if (this.ComponentsList == 0) {
                x0 = this.ComponentsList;
                goto L_21BA044;
            }
            goto MEM64(MEM64(this.ComponentsList) + 0x208); // indirect jump / switch
            L_21BA044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA048 Offset: 0x21BA048
        private void RefreshDockedShipsList()
        {
            if ((*(0x3B0C371) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BA080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.Refresh()));
            *(0x3B0C371) = 1;
            L_21BA080:
            if (this.Unit == 0) goto L_21BA12C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_21BA0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x88);
            L_21BA0A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.DockedShipsList;
                goto L_21BA0E0;
            }
            if (this.Unit == 0) {
                x0 = t1;
                goto L_21BA12C;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t1;
                goto L_21BA12C;
            }
            if (this.DockedShipsList == 0) {
                x0 = t1;
                goto L_21BA12C;
            }
            MEM64(this.DockedShipsList + 0xF8) = MEM64(MEM64(this.Unit + 0x88) + 0x110);
            x0 = (this.DockedShipsList + 0xF8);
            x1 = MEM64(MEM64(this.Unit + 0x88) + 0x110);
            goto L_21BA0F0;
            L_21BA0E0:
            if (x8 == 0) goto L_21BA12C;
            MEM64(x8 + 0xF8) = 0;
            x0 = (x8 + 0xF8);
            x1 = 0;
            L_21BA0F0:
            IL2CPP_WRITE_BARRIER(x0, x1);
            if (this.DockedShipsList == 0) {
                x0 = this.DockedShipsList;
                goto L_21BA12C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.DockedShipsList);
            if (this.DockedShipsList == 0) {
                x0 = this.DockedShipsList;
                goto L_21BA12C;
            }
            goto MEM64(MEM64(this.DockedShipsList) + 0x208); // indirect jump / switch
            L_21BA12C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA424 Offset: 0x21BA424
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
