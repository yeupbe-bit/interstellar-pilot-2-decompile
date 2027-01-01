// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitContextMenu
// TypeDefIndex: 404
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitContextMenu
{
    public class UnitContextMenuScreen : EngineScreen
    {
        // ---- Fields ----
        public TextMeshProUGUI PassengersLabel; // 0xB8
        public Transform PassengersLabelRoot; // 0xC0
        public Transform HullSliderRoot; // 0xC8
        public HullSlider HullSlider; // 0xD0
        public Transform CapacitorSliderRoot; // 0xD8
        public CapacitorSlider CapacitorSlider; // 0xE0
        public Transform CargoSliderRoot; // 0xE8
        public CargoUsageSlider CargoSlider; // 0xF0
        public Button PayBountyButton; // 0xF8
        public Image UnitRenderImage; // 0x100
        public UnitConditionControllerUI UnitConditionController; // 0x108
        public Transform DestructableRoot; // 0x110
        public Transform OwnedUnitRoot; // 0x118
        public Button ScanUnitButton; // 0x120
        public Transform PilotRoot; // 0x128
        public TextMeshProUGUI PilotNameLabel; // 0x130
        public Button RenamePilotButton; // 0x138
        public UnitPathIconsDisplay UnitPathIconsDisplay; // 0x140
        public FactionContextButton FactionContextButton; // 0x148
        public Button PassengersButton; // 0x150
        public Button UpgradeButton; // 0x158
        public TextMeshProUGUI UnitNameLabel; // 0x160
        public Button RenameButton; // 0x168
        public Button OrdersButton; // 0x170
        public Button SetWaypointButton; // 0x178
        public Button EnterUnitButton; // 0x180
        public Button ViewUnitButton; // 0x188
        public Button ShowCargoButton; // 0x190
        public Button InfoButton; // 0x198
        public Button SelfDestructButton; // 0x1A0
        public Button DismantleButton; // 0x1A8
        public Button CargoTransferButton; // 0x1B0
        public Button BuyShipButton; // 0x1B8
        public Unit Unit; // 0x1C0
        public Transform FactionRoot; // 0x1C8
        public DockingBayButtonController DockingBayButtonController; // 0x1D0
        public Button ComponentsButton; // 0x1D8
        public Button CommsButton; // 0x1E0

        // ---- Methods ----

        // RVA: 0x2189698 Offset: 0x2189698
        protected override void awake()
        {
            if ((*(0x3B0C1AB) & 1) != 0) {
                x19 = this;
                goto L_21897A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.BuyShipButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.CargoTransferButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.CommsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ComponentsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.DismantleButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.EnterUnitButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.PassengersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.PayBountyButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RenameButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RenamePilotButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ScanUnitButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.SelfDestructButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShowCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShowOrders()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShowShipInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ToggleWaypoint()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.UpgradeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ViewUnitButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C1AB) = 1;
            L_21897A0:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.SetWaypointButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ToggleWaypoint()));
            if (MEM64(this.SetWaypointButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetWaypointButton + 0xF8), x0);
            if (this.InfoButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShowShipInfo()));
            if (MEM64(this.InfoButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InfoButton + 0xF8), x0);
            if (this.OrdersButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShowOrders()));
            if (MEM64(this.OrdersButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrdersButton + 0xF8), x0);
            if (this.EnterUnitButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.EnterUnitButtonClick()));
            if (MEM64(this.EnterUnitButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EnterUnitButton + 0xF8), x0);
            if (this.ViewUnitButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ViewUnitButtonClick()));
            if (MEM64(this.ViewUnitButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewUnitButton + 0xF8), x0);
            if (this.ShowCargoButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShowCargoButtonClick()));
            if (MEM64(this.ShowCargoButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShowCargoButton + 0xF8), x0);
            if (this.RenameButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RenameButtonClick()));
            if (MEM64(this.RenameButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameButton + 0xF8), x0);
            if (this.SelfDestructButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.SelfDestructButtonClick()));
            if (MEM64(this.SelfDestructButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SelfDestructButton + 0xF8), x0);
            if (this.ComponentsButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ComponentsButtonClick()));
            if (MEM64(this.ComponentsButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ComponentsButton + 0xF8), x0);
            if (this.CargoTransferButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.CargoTransferButtonClick()));
            if (MEM64(this.CargoTransferButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoTransferButton + 0xF8), x0);
            if (this.CommsButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.CommsButtonClick()));
            if (MEM64(this.CommsButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CommsButton + 0xF8), x0);
            if (this.UpgradeButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.UpgradeButtonClick()));
            if (MEM64(this.UpgradeButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UpgradeButton + 0xF8), x0);
            if (this.PassengersButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.PassengersButtonClick()));
            if (MEM64(this.PassengersButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PassengersButton + 0xF8), x0);
            if (this.DismantleButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.DismantleButtonClick()));
            if (MEM64(this.DismantleButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DismantleButton + 0xF8), x0);
            if (this.BuyShipButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.BuyShipButtonClick()));
            if (MEM64(this.BuyShipButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyShipButton + 0xF8), x0);
            if (this.RenamePilotButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RenamePilotButtonClick()));
            if (MEM64(this.RenamePilotButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenamePilotButton + 0xF8), x0);
            if (this.ScanUnitButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ScanUnitButtonClick()));
            if (MEM64(this.ScanUnitButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScanUnitButton + 0xF8), x0);
            if (this.PayBountyButton == 0) goto L_2189D10;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2189D10;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.PayBountyButtonClick()));
            if (MEM64(this.PayBountyButton + 0xF8) == 0) goto L_2189D10;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PayBountyButton + 0xF8), x0);
            if (this.FactionRoot == 0) {
                x0 = this.FactionRoot;
                goto L_2189D10;
            }
            t1 = UnityEngine.Component.get_gameObject(this.FactionRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_2189D10;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.PilotRoot == 0) {
                x0 = this.PilotRoot;
                goto L_2189D10;
            }
            t2 = UnityEngine.Component.get_gameObject(this.PilotRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_2189D10;
            }
            UnityEngine.GameObject.SetActive(t2, 0); // tail call
            return;
            L_2189D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2189D14 Offset: 0x2189D14
        protected override void refresh()
        {
            if ((*(0x3B0C1AC) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2189D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1AC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2189D58:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshFaction(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshPilot(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2189D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_2189D88:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218A134;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.UnitNameLabel;
                x21 = this.Unit;
                goto L_2189DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.UnitNameLabel;
            x21 = this.Unit;
            L_2189DBC:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForLocalFaction(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_218A154;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t2, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshCommonButtons(this);
            if (this.OwnedUnitRoot == 0) {
                x0 = this.OwnedUnitRoot;
                goto L_218A154;
            }
            t4 = UnityEngine.Component.get_gameObject(this.OwnedUnitRoot);
            if (this.Unit == 0) {
                x0 = t4;
                goto L_218A154;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this.Unit);
            if (t4 == 0) {
                x0 = t5;
                goto L_218A154;
            }
            UnityEngine.GameObject.SetActive(t4, (t5 & 1));
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218A154;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this.Unit);
            if ((t6 & 1) == 0) goto L_2189E48;
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshOwnedUnitButtons(this);
            L_2189E48:
            if (this.DestructableRoot == 0) {
                x0 = this.DestructableRoot;
                goto L_218A154;
            }
            t7 = UnityEngine.Component.get_gameObject(this.DestructableRoot);
            if (this.Unit == 0) {
                x0 = t7;
                goto L_218A154;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t7;
                x21 = MEM64(this.Unit + 0x90);
                goto L_2189E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t7;
            x21 = MEM64(this.Unit + 0x90);
            L_2189E78:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2189EAC;
            }
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218A154;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.Unit);
            if (x20 != 0) {
                x1 = (t9 != 0x10 ? 1 : 0);
                goto L_2189EB4;
            }
            x0 = t9;
            x1 = (t9 != 0x10 ? 1 : 0);
            goto L_218A154;
            L_2189EAC:
            if (x20 == 0) {
                x1 = 0;
                goto L_218A154;
            }
            x1 = 0;
            L_2189EB4:
            UnityEngine.GameObject.SetActive(x20, x1);
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218A154;
            }
            t10 = Pixelfactor.IP.Engine.Unit.GetRenderSprite(this.Unit);
            if (this.UnitRenderImage == 0) {
                x0 = t10;
                goto L_218A154;
            }
            UnityEngine.UI.Image.set_sprite(this.UnitRenderImage, t10);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_218A154;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.UnitConditionController, this.Unit);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_218A154;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.Unit == 0) {
                x0 = t11;
                goto L_218A154;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_2189F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.Unit + 0x88);
            L_2189F2C:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) goto L_2189F7C;
            if (this.Unit == 0) {
                x0 = t12;
                goto L_218A154;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t12;
                goto L_218A154;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC8);
                goto L_2189F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC8);
            L_2189F64:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            x20 = t13;
            goto L_2189F80;
            L_2189F7C:
            x20 = 0;
            L_2189F80:
            if (this.CargoSliderRoot == 0) {
                x0 = this.CargoSliderRoot;
                goto L_218A154;
            }
            t14 = UnityEngine.Component.get_gameObject(this.CargoSliderRoot);
            if (t14 == 0) {
                x0 = t14;
                goto L_218A154;
            }
            UnityEngine.GameObject.SetActive(t14, (x20 & 1));
            if ((x20 & 1) == 0) goto L_2189FCC;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218A154;
            }
            t15 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.Unit);
            if (this.CargoSlider == 0) {
                x0 = t15;
                goto L_218A154;
            }
            Pixelfactor.IP.UI.CargoUsageSlider.RefreshFromCargoBayComponent(this.CargoSlider, t15);
            L_2189FCC:
            if (this.Unit == 0) goto L_218A154;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_2189FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.Unit + 0x88);
            L_2189FE8:
            t16 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t16 & 1) == 0) goto L_218A038;
            if (this.Unit == 0) {
                x0 = t16;
                goto L_218A154;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t16;
                goto L_218A154;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC0);
                goto L_218A020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(this.Unit + 0x88) + 0xC0);
            L_218A020:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            x20 = t17;
            goto L_218A03C;
            L_218A038:
            x20 = 0;
            L_218A03C:
            if (this.CapacitorSliderRoot == 0) {
                x0 = this.CapacitorSliderRoot;
                goto L_218A154;
            }
            t18 = UnityEngine.Component.get_gameObject(this.CapacitorSliderRoot);
            if (t18 == 0) {
                x0 = t18;
                goto L_218A154;
            }
            UnityEngine.GameObject.SetActive(t18, (x20 & 1));
            if ((x20 & 1) == 0) goto L_218A094;
            if (this.Unit == 0) goto L_218A154;
            if (MEM64(this.Unit + 0x88) == 0) goto L_218A154;
            if (this.CapacitorSlider == 0) {
                x0 = this.CapacitorSlider;
                goto L_218A154;
            }
            MEM64(this.CapacitorSlider + 0x18) = MEM64(MEM64(this.Unit + 0x88) + 0xC0);
            IL2CPP_WRITE_BARRIER((this.CapacitorSlider + 0x18), MEM64(MEM64(this.Unit + 0x88) + 0xC0));
            if (this.CapacitorSlider == 0) {
                x0 = this.CapacitorSlider;
                goto L_218A154;
            }
            Pixelfactor.IP.UI.CapacitorSlider.Refresh(this.CapacitorSlider);
            L_218A094:
            if (this.Unit == 0) goto L_218A154;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x90);
                goto L_218A0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.Unit + 0x90);
            L_218A0B0:
            t19 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t19 & 1) == 0) goto L_218A0E0;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218A154;
            }
            t20 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.Unit);
            x20 = (t20 != 0x10 ? 1 : 0);
            goto L_218A0E4;
            L_218A0E0:
            x20 = 0;
            L_218A0E4:
            if (this.HullSliderRoot == 0) {
                x0 = this.HullSliderRoot;
                goto L_218A154;
            }
            t21 = UnityEngine.Component.get_gameObject(this.HullSliderRoot);
            if (t21 == 0) {
                x0 = t21;
                goto L_218A154;
            }
            UnityEngine.GameObject.SetActive(t21, x20);
            if (x20 == 0) goto L_218A12C;
            if (this.HullSlider == 0) {
                x0 = this.HullSlider;
                goto L_218A154;
            }
            MEM64(this.HullSlider + 0x18) = this.Unit;
            IL2CPP_WRITE_BARRIER((this.HullSlider + 0x18), this.Unit);
            if (this.HullSlider == 0) {
                x0 = this.HullSlider;
                goto L_218A154;
            }
            Pixelfactor.IP.UI.HullSlider.Refresh(this.HullSlider);
            L_218A12C:
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshPassengersText(this);
            L_218A134:
            if (this.UnitPathIconsDisplay == 0) {
                x0 = this.UnitPathIconsDisplay;
                goto L_218A154;
            }
            Pixelfactor.IP.UI.UnitPathIconsDisplay.set_Unit(this.UnitPathIconsDisplay, this.Unit); // tail call
            return;
            L_218A154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A410 Offset: 0x218A410
        private void RefreshCommonButtons()
        {
            local_8 = 0;
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshBuyShipButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshScanUnitButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshWaypointButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshInfoButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshViewButtonInteractable(this);
            if (this.DockingBayButtonController == 0) {
                x0 = this.DockingBayButtonController;
                goto L_218A498;
            }
            MEM64(this.DockingBayButtonController + 0x28) = this.Unit;
            IL2CPP_WRITE_BARRIER((this.DockingBayButtonController + 0x28), this.Unit);
            if (this.CommsButton == 0) {
                x0 = this.CommsButton;
                goto L_218A498;
            }
            t1 = UnityEngine.Component.get_gameObject(this.CommsButton);
            t2 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShouldShowCommsButton(t1, this.Unit, (sp + 8));
            if (t1 == 0) {
                x0 = t2;
                goto L_218A498;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            return;
            L_218A498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A49C Offset: 0x218A49C
        private void RefreshOwnedUnitButtons()
        {
            if ((*(0x3B0C1AD) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_218A4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1AD) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_218A4EC:
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshPayBountyButton(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshSelfDestructButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshRenameButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshRenamePilotButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshShipComponentsButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshOrdersButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshCargoButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshEnterUnitButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshUpgradeButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.RefreshPassengersButtonInteractable(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ShowCargoButton;
                x21 = this.Unit;
                goto L_218A554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ShowCargoButton;
            x21 = this.Unit;
            L_218A554:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_218A594;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = this.Unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_218A584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = this.Unit;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_218A584:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.HasAnyCargo(x21);
            x0 = t2;
            goto L_218A598;
            L_218A594:
            x0 = 0;
            L_218A598:
            Pixelfactor.IP.UI.SelectableExtensions.SetTextColorFromActiveState(x20, (x0 & 1));
            if (this.CargoTransferButton == 0) {
                x0 = this.CargoTransferButton;
                goto L_218A7D0;
            }
            t3 = UnityEngine.Component.get_gameObject(this.CargoTransferButton);
            t4 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.CanDoCargoTransfer(this);
            if (t3 == 0) {
                x0 = t4;
                goto L_218A7D0;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            if (this.SelfDestructButton == 0) {
                x0 = this.SelfDestructButton;
                goto L_218A7D0;
            }
            t5 = UnityEngine.Component.get_gameObject(this.SelfDestructButton);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                x21 = this.Unit;
                goto L_218A604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            x21 = this.Unit;
            L_218A604:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_218A640;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.Unit;
                goto L_218A62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.Unit;
            L_218A62C:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.CouldBeSelfDestructed(x21);
            if (x20 != 0) {
                x0 = t7;
                goto L_218A648;
            }
            x0 = t7;
            goto L_218A7D0;
            L_218A640:
            if (x20 == 0) {
                x0 = 0;
                goto L_218A7D0;
            }
            x0 = 0;
            L_218A648:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (this.DismantleButton == 0) {
                x0 = this.DismantleButton;
                goto L_218A7D0;
            }
            t8 = UnityEngine.Component.get_gameObject(this.DismantleButton);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t8;
                x21 = this.Unit;
                goto L_218A684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t8;
            x21 = this.Unit;
            L_218A684:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_218A6C0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.Unit;
                goto L_218A6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.Unit;
            L_218A6AC:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.CouldBeDismantled(x21);
            if (x20 != 0) {
                x0 = t10;
                goto L_218A6C8;
            }
            x0 = t10;
            goto L_218A7D0;
            L_218A6C0:
            if (x20 == 0) {
                x0 = 0;
                goto L_218A7D0;
            }
            x0 = 0;
            L_218A6C8:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218A6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_218A6EC:
            t11 = Pixelfactor.IP.Engine.UnitExtensions.CouldBeDismantled(x20);
            if ((t11 & 1) == 0) goto L_218A7C0;
            if (this.DismantleButton == 0) {
                x0 = this.DismantleButton;
                goto L_218A7D0;
            }
            t12 = UnityEngine.Component.get_gameObject(this.DismantleButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t12;
                x20 = this.Unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218A730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t12;
            x20 = this.Unit;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218A730:
            if (*(0x3B067FB) != 0) goto L_218A750;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218A750:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218A764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218A764:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218A7D0;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t13;
                goto L_218A790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t13;
            L_218A790:
            t14 = Pixelfactor.IP.Engine.UnitExtensions.CanDismantleNow(x20, x21);
            if (x19 == 0) {
                x0 = t14;
                goto L_218A7D0;
            }
            UnityEngine.GameObject.SetActive(x19, (t14 & 1)); // tail call
            return;
            L_218A7C0:
            return;
            L_218A7D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A7D4 Offset: 0x218A7D4
        private void RefreshPassengersText()
        {
            if ((*(0x3B0C1AE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_218A800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1AE) = 1;
            L_218A800:
            if (this.Unit == 0) goto L_218A8C0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_218A824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x88);
            L_218A824:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218A85C;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_218A8C0;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_218A8C0;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(MEM64(this.Unit + 0x88));
            x20 = (t2 > 0 ? 1 : 0);
            goto L_218A860;
            L_218A85C:
            x20 = 0;
            L_218A860:
            if (this.PassengersLabelRoot == 0) {
                x0 = this.PassengersLabelRoot;
                goto L_218A8C0;
            }
            t3 = UnityEngine.Component.get_gameObject(this.PassengersLabelRoot);
            if (t3 == 0) {
                x0 = t3;
                goto L_218A8C0;
            }
            UnityEngine.GameObject.SetActive(t3, x20);
            if (x20 == 0) goto L_218A8B4;
            t4 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.GetPassengersText(this);
            if (this.PassengersLabel == 0) {
                x0 = t4;
                goto L_218A8C0;
            }
            goto MEM64(MEM64(this.PassengersLabel) + 0x558); // indirect jump / switch
            L_218A8B4:
            return;
            L_218A8C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B61C Offset: 0x218B61C
        private string GetPassengersText()
        {
            if ((*(0x3B0C1AF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_218B670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C1AF) = 1;
            L_218B670:
            if (this.Unit == 0) goto L_218B74C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_218B694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Unit + 0x88);
            L_218B694:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218B730;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_218B74C;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_218B74C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCount(MEM64(this.Unit + 0x88));
            local_c = t2;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.Unit == 0) goto L_218B74C;
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_218B74C;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(MEM64(this.Unit + 0x88));
            local_8 = t3;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("{0} / {1}" /* string literal */, x0, x0);
            x0 = t4;
            goto L_218B73C;
            L_218B730:
            x0 = "-" /* string literal */;
            L_218B73C:
            return x0;
            L_218B74C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218AD64 Offset: 0x218AD64
        private void RefreshPayBountyButton()
        {
            if ((*(0x3B0C1B0) & 1) != 0) {
                x19 = this;
                goto L_218AD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1B0) = 1;
            L_218AD90:
            if (this.PayBountyButton == 0) {
                x0 = this.PayBountyButton;
                goto L_218ADEC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PayBountyButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.Unit;
                goto L_218ADC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t1;
            x20 = this.Unit;
            L_218ADC4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.UnitPilotHasBounty(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_218ADEC;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_218ADEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B750 Offset: 0x218B750
        private void PayBountyButtonClick()
        {
            if ((*(0x3B0C1B1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.<>c__DisplayClass45_0));
                x21 = 0x3b0c000;
                goto L_218B81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.<>c__DisplayClass45_0.<PayBountyButtonClick>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.<>c__DisplayClass45_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to pay {0:N0} credits to remove the bounty?" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Pay off bounty" /* string literal */);
            *(0x3B0C1B1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.<>c__DisplayClass45_0));
            x21 = 0x3b0c000;
            L_218B81C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_218BB38;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218B864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218B864:
            if (*(0x3B067FB) != 0) {
                x28 = 0x3b06000;
                goto L_218B884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x28 = 0x3b06000;
            L_218B884:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_218B8A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_218B8A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x22 = this.Unit;
                goto L_218B8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x22 = this.Unit;
            L_218B8BC:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x22);
            if (x21 == 0) {
                x0 = t1;
                goto L_218BB38;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(x21, t1);
            MEM64(x20 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), t2);
            if (MEM64((x20 + 0x18)) == 0) goto L_218BB14;
            MEM32(x20 + 0x20) = 0;
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64((x20 + 0x18)));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x21 = (x20 + 0x18);
            x23 = &slot(typeof(int));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_218B948:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_218B984;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_218BB34;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(x22);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_218B948;
            }
            MEM32(x20 + 0x20) = (MEM32(x22 + 0x20) + MEM32(x20 + 0x20));
            x0 = t5;
            goto L_218B948;
            L_218B984:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_218B990:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_218B9A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_218B9A0:
            if (MEM8(x28 + 0x7FB) != 0) goto L_218B9BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x28 + 0x7FB) = 1;
            L_218B9BC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_218B9D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_218B9D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218BB38;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_218BB38;
            }
            if (MEM32(t6 + 0x160) >= MEM32(x20 + 0x20)) {
                x2 = MEM32(x20 + 0x20);
                goto L_218BA3C;
            }
            if (*(0x3B067FC) != 0) {
                x19 = 0x3b06000;
                x2 = MEM32(x20 + 0x20);
                goto L_218BA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = 0x3b06000;
            L_218BA18:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_218BB38;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)));
            goto L_218BB14;
            L_218BA3C:
            if (x2 <= 0x1388) goto L_218BB08;
            if (*(0x3B067FC) != 0) goto L_218BA6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x2 = MEM32(x20 + 0x20);
            L_218BA6C:
            local_8 = x2;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t7 = System.String.Format(local_b0, x0);
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x21 = t7;
                goto L_218BB38;
            }
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.<>c__DisplayClass45_0.<PayBountyButtonClick>b__0()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x21 = t7;
                goto L_218BB38;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t7, 2, x0, 4, "Pay off bounty" /* string literal */, 0x202);
            goto L_218BB14;
            L_218BB08:
            Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.OnPayOffBountyItems(x19, MEM64(x21), x2);
            L_218BB14:
            return;
            L_218BB34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_218BB38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_218BB44;
            L_218BB44:
            if (x1 != 1) {
                x26 = x0;
                goto L_218BB78;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_218B990;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x26 = x0;
            L_218BB78:
            x22 = 0;
            goto L_218BB84;
            L_218BB84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_218BB9C;
            _Unwind_Resume(x26);
            L_218BB9C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x218BBB0 Offset: 0x218BBB0
        private void OnPayOffBountyItems(List<FactionBountyItem> bounties, int totalCost)
        {
            if ((*(0x3B0C1B2) & 1) != 0) {
                x1 = bounties;
                x19 = this;
                x2 = totalCost;
                x20 = totalCost;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = bounties;
                goto L_218BC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.ToArray()));
            *(0x3B0C1B2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218BC08:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_218BC18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_218BC18:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_218BC38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_218BC38:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218BC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218BC4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_218BE04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) == 0) goto L_218BE04;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) + 0x18) = 1;
            if (bounties == 0) goto L_218BE04;
            t1 = System.Collections.Generic.List<object>.ToArray(bounties);
            if (t1 == 0) {
                x0 = t1;
                goto L_218BE04;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_218BD5C;
            x0 = t1;
            x22 = t1;
            x26 = 0;
            x27 = (t1 + 0x20);
            x28 = 1;
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_218BCA4:
            if (x26 >= x8) goto L_218BE08;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(x27[x26]);
                goto L_218BCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(x27[x26]);
            L_218BCC0:
            if (MEM8(x25 + 0x7FB) != 0) goto L_218BCD4;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x7FB) = x28;
            L_218BCD4:
            if (MEM32(MEM64(x21) + 0xE0) == 0) {
                x0 = MEM64(x21);
                goto L_218BCEC;
            }
            x0 = MEM64(x21);
            x24 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            goto L_218BD14;
            L_218BCEC:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x25 + 0x7FB) != 0) {
                x0 = MEM64(x21);
                x24 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
                goto L_218BD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x7FB) = x28;
            x0 = MEM64(x21);
            x24 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            L_218BD14:
            if (MEM32(x0 + 0xE0) != 0) goto L_218BD24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_218BD24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218BE04;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.BountyHelper.PayOffBountyItem(x24, x23, t2);
            if ((x26 + 1) < MEM32(x22 + 0x18)) {
                x26 = (x26 + 1);
                x8 = MEM32(x22 + 0x18);
                goto L_218BCA4;
            }
            L_218BD5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_218BD6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_218BD6C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_218BD88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_218BD88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218BD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218BD9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218BE04;
            }
            Pixelfactor.IP.Engine.EngineASX.RaiseExchangedCreditsMessage(MEM64(MEM64(x0 + 0xB8) + 0x10), (-totalCost));
            t3 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t3 & 1) == 0) goto L_218BDE8;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_218BDE8:
            return;
            L_218BE04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_218BE08:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x218A904 Offset: 0x218A904
        private void RefreshScanUnitButtonInteractable()
        {
            local_8 = 0;
            if (this.ScanUnitButton == 0) {
                x0 = this.ScanUnitButton;
                goto L_218A954;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ScanUnitButton);
            t2 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShouldScanUnitButtonBeInteractable(this, (sp + 8));
            if (t1 == 0) {
                x0 = t2;
                goto L_218A954;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            return;
            L_218A954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218BE0C Offset: 0x218BE0C
        private bool ShouldScanUnitButtonBeInteractable(out Unit scanner)
        {
            if ((*(0x3B0C1B3) & 1) != 0) {
                x1 = scanner;
                x19 = scanner;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_218BE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C1B3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_218BE48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218BE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_218BE5C:
            return Pixelfactor.IP.Engine.WorldHelper.CanPlayerScanUnit(x20, scanner); // tail call
        }

        // RVA: 0x218BE78 Offset: 0x218BE78
        private void ScanUnitButtonClick()
        {
            if ((*(0x3B0C1B4) & 1) != 0) {
                x19 = this;
                goto L_218BEA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C1B4) = 1;
            L_218BEA8:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShouldScanUnitButtonBeInteractable(this, (sp + 8));
            if ((t1 & 1) == 0) goto L_218BF6C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218BED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218BED4:
            if (*(0x3B067FB) != 0) goto L_218BEF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218BEF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_218BF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_218BF08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218BF7C;
            }
            Pixelfactor.IP.Engine.EngineASX.OnUnitScanned(MEM64(MEM64(x0 + 0xB8) + 0x10), this.Unit, 0);
            if (*(0x3B067FC) != 0) goto L_218BF44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218BF44:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218BF7C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowShipScanScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit);
            L_218BF6C:
            return;
            L_218BF7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A8C4 Offset: 0x218A8C4
        private void RefreshBuyShipButtonInteractable()
        {
            if (this.BuyShipButton == 0) {
                x0 = this.BuyShipButton;
                goto L_218A900;
            }
            t1 = UnityEngine.Component.get_gameObject(this.BuyShipButton);
            t2 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.CanBuyShipFrom(t1, this.Unit);
            if (t1 == 0) {
                x0 = t2;
                goto L_218A900;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_218A900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218BF80 Offset: 0x218BF80
        private bool CanBuyShipFrom(Unit unit)
        {
            if ((*(0x3B0C1B5) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218BFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1B5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_218BFC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_218BFD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_218BFD4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_218C0BC;
            if (unit == 0) {
                x0 = t1;
                goto L_218C0D0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_218C000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(unit + 0xA8);
            L_218C000:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_218C0BC;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(unit);
            if ((t3 & 1) == 0) goto L_218C0BC;
            t4 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowBuyShipButton(unit);
            if ((t4 & 1) == 0) goto L_218C0BC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218C050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(unit + 0xA8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218C050:
            if (*(0x3B067FB) != 0) goto L_218C070;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218C070:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218C084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218C084:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218C0D0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t5;
                goto L_218C0D0;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.RequestDock(x20, unit, t5); // tail call
            L_218C0BC:
            return 0;
            L_218C0D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C0D4 Offset: 0x218C0D4
        private void BuyShipButtonClick()
        {
            if ((*(0x3B0C1B6) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218C134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("The ship dealer has refused to trade with you" /* string literal */);
            *(0x3B0C1B6) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218C134:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_218C144;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_218C144:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_218C164;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_218C164:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_218C178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_218C178:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218C478;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_218C1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_218C1B4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Unit;
                x21 = t2;
                goto L_218C1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Unit;
            x21 = t2;
            L_218C1DC:
            t3 = UnityEngine.Object.op_Equality(x21, x20);
            if ((t3 & 1) != 0) goto L_218C35C;
            if (this.Unit == 0) {
                x0 = t3;
                goto L_218C478;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0xA8);
                goto L_218C20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.Unit + 0xA8);
            L_218C20C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_218C228;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_218C228:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_218C23C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_218C23C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218C478;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t4;
                goto L_218C478;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x20, t4);
            if (this.Unit == 0) {
                x0 = t5;
                goto L_218C478;
            }
            if (MEM8(x24 + 0x7FB) != 0) {
                x20 = MEM64(this.Unit + 0xA8);
                goto L_218C28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x20 = MEM64(this.Unit + 0xA8);
            L_218C28C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_218C2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_218C2A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218C478;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t6;
                goto L_218C2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t6;
            L_218C2CC:
            t7 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t7 & 1) == 0) goto L_218C35C;
            if (this.Unit == 0) {
                x0 = t7;
                goto L_218C478;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                x21 = MEM64(this.Unit + 0xA8);
                goto L_218C2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            x21 = MEM64(this.Unit + 0xA8);
            L_218C2FC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_218C318;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_218C318:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_218C32C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_218C32C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218C478;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t8;
                goto L_218C478;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(x21, x20, t8);
            if ((t9 & 1) == 0) goto L_218C408;
            L_218C35C:
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218C478;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(this.Unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t10;
                goto L_218C384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t10;
            L_218C384:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_218C3F4;
            if (*(0x3B067FC) != 0) {
                x0 = t11;
                goto L_218C3B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218C3B8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218C478;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowShipTradeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit, 0); // tail call
            return;
            L_218C3F4:
            return;
            L_218C408:
            if (*(0x3B067FC) != 0) goto L_218C428;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218C428:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_218C478;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "The ship dealer has refused to trade with you" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_218C478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B3E0 Offset: 0x218B3E0
        private void RefreshPassengersButtonInteractable()
        {
            if ((*(0x3B0C1B7) & 1) != 0) {
                x20 = this;
                goto L_218B418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1B7) = 1;
            L_218B418:
            if (this.PassengersButton == 0) {
                x0 = this.PassengersButton;
                goto L_218B4F4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PassengersButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.Unit;
                goto L_218B44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.Unit;
            L_218B44C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_218B4B4;
            }
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218B4F4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this.Unit);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_218B4B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = this.Unit;
                goto L_218B490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = this.Unit;
            L_218B490:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_218B4B4;
            }
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218B4F4;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this.Unit);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_218B4D0;
            }
            x0 = t5;
            L_218B4B4:
            if (x19 == 0) {
                x1 = 0;
                goto L_218B4F4;
            }
            L_218B4BC:
            UnityEngine.GameObject.SetActive(x19, 0); // tail call
            return;
            L_218B4D0:
            if (this.Unit == 0) goto L_218B4F4;
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_218B4F4;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCount(MEM64(this.Unit + 0x88));
            if (x19 != 0) goto L_218B4BC;
            x0 = t6;
            x1 = (t6 > 0 ? 1 : 0);
            L_218B4F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B398 Offset: 0x218B398
        private void RefreshUpgradeButtonInteractable()
        {
            if (this.UpgradeButton == 0) {
                x0 = this.UpgradeButton;
                goto L_218B3DC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.UpgradeButton);
            t2 = Pixelfactor.IP.Engine.ComponentUpgrades.ComponentUpgradeHelper.CanUpgradeUnit(this.Unit);
            if (t1 == 0) {
                x0 = t2;
                goto L_218B3DC;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_218B3DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B4F8 Offset: 0x218B4F8
        private bool CanDoCargoTransfer()
        {
            if ((*(0x3B0C1B8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218B544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C1B8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_218B544:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218B558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_218B558:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218B608;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218B584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218B584:
            if (*(0x3B067FB) != 0) goto L_218B5A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218B5A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_218B5B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_218B5B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218B618;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = this.Unit;
                x20 = t2;
                goto L_218B5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = this.Unit;
            x20 = t2;
            L_218B5F0:
            return Pixelfactor.IP.Engine.WorldHelper.CanTransferCargoToUnit(x20, x19); // tail call
            L_218B608:
            return 0;
            L_218B618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C47C Offset: 0x218C47C
        private void CargoTransferButtonClick()
        {
            if ((*(0x3B0C1B9) & 1) != 0) {
                x19 = this;
                goto L_218C4AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C1B9) = 1;
            L_218C4AC:
            t1 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.CanDoCargoTransfer(this);
            if ((t1 & 1) == 0) goto L_218C574;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_218C4D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218C4D8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218C584;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218C50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218C50C:
            if (*(0x3B067FB) != 0) goto L_218C52C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218C52C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218C540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218C540:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218C584;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoTransferScreen(x20, t2, this.Unit); // tail call
            return;
            L_218C574:
            return;
            L_218C584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C588 Offset: 0x218C588
        private void PassengersButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_218C5B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218C5B4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218C5E8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPassengerInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit, 0); // tail call
            return;
            L_218C5E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B060 Offset: 0x218B060
        private void RefreshShipComponentsButtonInteractable()
        {
            if ((*(0x3B0C1BA) & 1) != 0) {
                x20 = this;
                goto L_218B09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1BA) = 1;
            L_218B09C:
            if (this.ComponentsButton == 0) {
                x0 = this.ComponentsButton;
                goto L_218B1A8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ComponentsButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.Unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_218B0D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.Unit;
            x22 = &slot(typeof(UnityEngine.Object));
            L_218B0D0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_218B168;
            }
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218B1A8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this.Unit);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_218B168;
            }
            if (this.Unit == 0) {
                x0 = t3;
                goto L_218B1A8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.Unit + 0x88);
                goto L_218B114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.Unit + 0x88);
            L_218B114:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_218B168;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = this.Unit;
                goto L_218B144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = this.Unit;
            L_218B144:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_218B168;
            }
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218B1A8;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this.Unit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_218B188;
            }
            x0 = t6;
            L_218B168:
            if (x19 == 0) {
                x1 = 0;
                goto L_218B1A8;
            }
            L_218B170:
            UnityEngine.GameObject.SetActive(x19, 0); // tail call
            return;
            L_218B188:
            if (this.Unit == 0) goto L_218B1A8;
            if (MEM64(this.Unit + 0xE0) == 0) goto L_218B1A8;
            if (x19 != 0) goto L_218B170;
            x1 = (MEM32(MEM64(this.Unit + 0xE0) + 0xA0) != 1 ? 1 : 0);
            L_218B1A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C5EC Offset: 0x218C5EC
        private void SelfDestructButtonClick()
        {
            if ((*(0x3B0C1BB) & 1) != 0) {
                x19 = this;
                goto L_218C63C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.SelfDestructButtonClickConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT("Self-Destruct" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure?" /* string literal */);
            *(0x3B0C1BB) = 1;
            L_218C63C:
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_218C664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_218C664:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_218C6E0;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.SelfDestructButtonClickConfirm()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218C6E0;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Are you sure?" /* string literal */, 2, x0, 4, "Self-Destruct" /* string literal */, 0x202); // tail call
            return;
            L_218C6E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C6E4 Offset: 0x218C6E4
        private void SelfDestructButtonClickConfirm(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_218C72C;
            if (this.Unit == 0) {
                x0 = this;
                x1 = sender;
                x2 = result;
                goto L_218C734;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = MEM64(this.Unit + 0x90);
                goto L_218C734;
            }
            Pixelfactor.IP.Engine.DestructableUnit.KillUnitAsPlayer(MEM64(this.Unit + 0x90));
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t1 & 1) == 0) goto L_218C72C;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_218C72C:
            return;
            L_218C734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C738 Offset: 0x218C738
        private void DismantleButtonClick()
        {
            if ((*(0x3B0C1BC) & 1) != 0) {
                x19 = this;
                goto L_218C788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.DismantleButtonClickConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT("Dismantle" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure?" /* string literal */);
            *(0x3B0C1BC) = 1;
            L_218C788:
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_218C7B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_218C7B0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_218C82C;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.DismantleButtonClickConfirm()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218C82C;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Are you sure?" /* string literal */, 2, x0, 4, "Dismantle" /* string literal */, 0x202); // tail call
            return;
            L_218C82C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C830 Offset: 0x218C830
        private void DismantleButtonClickConfirm(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_218C878;
            if (this.Unit == 0) {
                x0 = this;
                x1 = sender;
                x2 = result;
                goto L_218C880;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = MEM64(this.Unit + 0x88);
                goto L_218C880;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.StartDismantle(MEM64(this.Unit + 0x88));
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t1 & 1) == 0) goto L_218C878;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_218C878:
            return;
            L_218C880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218C884 Offset: 0x218C884
        private void CommsButtonClick()
        {
            if ((*(0x3B0C1BD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218C8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1BD) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_218C8D4:
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218C8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_218C8EC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_218C9A4;
            t2 = Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.ShouldShowCommsButton(t1, this.Unit, (sp + 8));
            if ((t2 & 1) == 0) goto L_218C9A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218C92C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218C92C:
            if (*(0x3B067FB) != 0) goto L_218C94C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218C94C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_218C960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_218C960:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218C9B4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x20 = t3;
                goto L_218C994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x20 = t3;
            L_218C994:
            Pixelfactor.IP.Engine.Comms.CommsHelper.OpenCommsWithHandler(this, x20);
            L_218C9A4:
            return;
            L_218C9B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218ACFC Offset: 0x218ACFC
        public bool ShouldShowCommsButton(Unit unit, out ICommsHandler commsHandler)
        {
            if ((*(0x3B0C1BE) & 1) != 0) {
                x1 = unit;
                x19 = commsHandler;
                x2 = commsHandler;
                x20 = unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_218AD38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C1BE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_218AD38:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_218AD48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_218AD48:
            return Pixelfactor.IP.Engine.WorldHelper.ShouldShowCommsButton(unit, commsHandler); // tail call
        }

        // RVA: 0x218C9B8 Offset: 0x218C9B8
        private void ComponentsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_218C9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218C9E4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218CA14;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitComponentsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit); // tail call
            return;
            L_218CA14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218ADF0 Offset: 0x218ADF0
        private void RefreshSelfDestructButtonInteractable()
        {
            if ((*(0x3B0C1BF) & 1) != 0) {
                x19 = this;
                goto L_218AE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C1BF) = 1;
            L_218AE20:
            if (this.SelfDestructButton == 0) {
                x0 = this.SelfDestructButton;
                goto L_218AEBC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SelfDestructButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218AE50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218AE50:
            if (*(0x3B067FB) != 0) goto L_218AE70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218AE70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218AE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218AE84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218AEBC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.CanPlayerSelfDestructUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), this.Unit);
            if (x20 == 0) {
                x0 = t2;
                goto L_218AEBC;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1)); // tail call
            return;
            L_218AEBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A158 Offset: 0x218A158
        private void RefreshFaction()
        {
            if ((*(0x3B0C1C0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218A18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1C0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_218A18C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218A1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_218A1A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218A1FC;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_218A228;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CanHaveFaction(this.Unit);
            if ((t2 & 1) == 0) goto L_218A1FC;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_218A228;
            }
            if (this.FactionContextButton == 0) {
                x0 = this.FactionContextButton;
                goto L_218A228;
            }
            MEM64(this.FactionContextButton + 0x28) = MEM64(this.Unit + 0xA8);
            IL2CPP_WRITE_BARRIER((this.FactionContextButton + 0x28), MEM64(this.Unit + 0xA8));
            if (this.FactionContextButton == 0) {
                x0 = this.FactionContextButton;
                goto L_218A228;
            }
            Pixelfactor.IP.UI.FactionContextButton.Refresh(this.FactionContextButton);
            x20 = 1;
            goto L_218A200;
            L_218A1FC:
            x20 = 0;
            L_218A200:
            if (this.FactionRoot == 0) {
                x0 = this.FactionRoot;
                goto L_218A228;
            }
            t3 = UnityEngine.Component.get_gameObject(this.FactionRoot);
            if (t3 == 0) {
                x0 = t3;
                goto L_218A228;
            }
            UnityEngine.GameObject.SetActive(t3, x20); // tail call
            return;
            L_218A228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A22C Offset: 0x218A22C
        private void RefreshPilot()
        {
            if ((*(0x3B0C1C1) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_218A294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0C1C1) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_218A294:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218A2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_218A2A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218A340;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_218A40C;
            }
            if (MEM64(this.Unit + 0xE0) == 0) {
                x0 = t1;
                goto L_218A40C;
            }
            if (MEM8(MEM64(this.Unit + 0xE0) + 0xA7) == 0) goto L_218A340;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218A2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.Unit;
            L_218A2EC:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_218A310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_218A310:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_218A348;
            if (x21 == 0) {
                x0 = t3;
                goto L_218A40C;
            }
            t4 = Pixelfactor.IP.Engine.Person.GetNameAndTitleOrFullRank(x21, 0);
            x20 = t4;
            goto L_218A354;
            L_218A340:
            x20 = 0;
            goto L_218A3E0;
            L_218A348:
            x20 = "-" /* string literal */;
            L_218A354:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_218A364;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_218A364:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_218A3C0;
            t6 = Pixelfactor.IP.Engine.PersonExtensions.GetPilotExtraInfoText(x21);
            t7 = System.String.IsNullOrEmpty(t6);
            if ((t7 & 1) != 0) goto L_218A3C0;
            t8 = System.String.Concat(x20, " (" /* string literal */, t6, ")" /* string literal */);
            x20 = t8;
            L_218A3C0:
            if (this.PilotNameLabel == 0) {
                x0 = this.PilotNameLabel;
                goto L_218A40C;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.PilotNameLabel) + 0x558))(this.PilotNameLabel, x20, MEM64(MEM64(this.PilotNameLabel) + 0x560), x3, x4, x5, x6, x7);
            x20 = 1;
            L_218A3E0:
            if (this.PilotRoot == 0) {
                x0 = this.PilotRoot;
                goto L_218A40C;
            }
            t10 = UnityEngine.Component.get_gameObject(this.PilotRoot);
            if (t10 == 0) {
                x0 = t10;
                goto L_218A40C;
            }
            UnityEngine.GameObject.SetActive(t10, x20); // tail call
            return;
            L_218A40C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218AEC0 Offset: 0x218AEC0
        private void RefreshRenameButtonEnabled()
        {
            if ((*(0x3B0C1C2) & 1) != 0) {
                x19 = this;
                goto L_218AEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C1C2) = 1;
            L_218AEF0:
            if (this.RenameButton == 0) {
                x0 = this.RenameButton;
                goto L_218AF8C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RenameButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218AF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218AF20:
            if (*(0x3B067FB) != 0) goto L_218AF40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218AF40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218AF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218AF54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218AF8C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.CanPlayerRenameUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), this.Unit);
            if (x20 == 0) {
                x0 = t2;
                goto L_218AF8C;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1)); // tail call
            return;
            L_218AF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218AF90 Offset: 0x218AF90
        private void RefreshRenamePilotButtonEnabled()
        {
            if ((*(0x3B0C1C3) & 1) != 0) {
                x19 = this;
                goto L_218AFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C1C3) = 1;
            L_218AFC0:
            if (this.RenamePilotButton == 0) {
                x0 = this.RenamePilotButton;
                goto L_218B05C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RenamePilotButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218AFF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218AFF0:
            if (*(0x3B067FB) != 0) goto L_218B010;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218B010:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218B024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218B024:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218B05C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.CanPlayerRenameUnitNpcPilot(MEM64(MEM64(x0 + 0xB8) + 0x10), this.Unit);
            if (x20 == 0) {
                x0 = t2;
                goto L_218B05C;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1)); // tail call
            return;
            L_218B05C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218AAB8 Offset: 0x218AAB8
        private void RefreshViewButtonInteractable()
        {
            if ((*(0x3B0C1C4) & 1) != 0) {
                x20 = this;
                goto L_218AB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<SectorMapScreen>()));
            *(0x3B0C1C4) = 1;
            L_218AB10:
            local_18 = 0;
            if (this.ViewUnitButton == 0) {
                x0 = this.ViewUnitButton;
                goto L_218ACF8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewUnitButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.Unit;
                goto L_218AB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.Unit;
            L_218AB48:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_218ACCC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218AB74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218AB74:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_218AB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_218AB94:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218ABA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218ABA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_218ACF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_218ACF8;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t3 == 0) {
                x0 = t3;
                goto L_218ACF8;
            }
            if (MEM8(t3 + 0x1F) == 0) {
                x0 = t3;
                x8 = MEM8(t3 + 0x1F);
                goto L_218ACD0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_218ABE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_218ABE0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_218ABFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_218ABFC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218AC10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218AC10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218ACF8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_218ACF8;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (MEM64(t4 + 0xA0) == 0) goto L_218ACF8;
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(t4 + 0xA0), this.Unit, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_218ACCC;
            }
            if (*(0x3B067FC) != 0) {
                x0 = t5;
                goto L_218AC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218AC8C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218ACF8;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_218ACF8;
            }
            t6 = Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 0x18));
            if (x19 != 0) {
                x8 = (t6 ^ 1);
                goto L_218ACD4;
            }
            x0 = t6;
            goto L_218ACF8;
            L_218ACCC:
            x8 = 0;
            L_218ACD0:
            if (x19 == 0) goto L_218ACF8;
            L_218ACD4:
            UnityEngine.GameObject.SetActive(x19, (x8 & 1));
            return;
            L_218ACF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B238 Offset: 0x218B238
        private void RefreshCargoButtonInteractable()
        {
            if ((*(0x3B0C1C5) & 1) != 0) {
                x19 = this;
                goto L_218B264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C1C5) = 1;
            L_218B264:
            if (this.ShowCargoButton == 0) {
                x0 = this.ShowCargoButton;
                goto L_218B2C0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ShowCargoButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.Unit;
                goto L_218B298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t1;
            x20 = this.Unit;
            L_218B298:
            t2 = Pixelfactor.IP.Engine.WorldHelper.CanPlayerViewCargo(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_218B2C0;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_218B2C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B2C4 Offset: 0x218B2C4
        private void RefreshEnterUnitButtonInteractable()
        {
            if ((*(0x3B0C1C6) & 1) != 0) {
                x19 = this;
                goto L_218B2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C1C6) = 1;
            L_218B2FC:
            if (this.EnterUnitButton == 0) {
                x0 = this.EnterUnitButton;
                goto L_218B394;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EnterUnitButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.Unit;
                goto L_218B330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.Unit;
            L_218B330:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_218B374;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = this.Unit;
                goto L_218B360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = this.Unit;
            L_218B360:
            t3 = Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitFromCurrentUnit(x19);
            if (x20 != 0) {
                x0 = t3;
                goto L_218B37C;
            }
            x0 = t3;
            goto L_218B394;
            L_218B374:
            if (x20 == 0) {
                x0 = 0;
                goto L_218B394;
            }
            x0 = 0;
            L_218B37C:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_218B394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A9E4 Offset: 0x218A9E4
        private void RefreshInfoButtonEnabled()
        {
            if ((*(0x3B0C1C7) & 1) != 0) {
                x19 = this;
                goto L_218AA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1C7) = 1;
            L_218AA1C:
            if (this.InfoButton == 0) {
                x0 = this.InfoButton;
                goto L_218AAB4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.InfoButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.Unit;
                goto L_218AA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.Unit;
            L_218AA50:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_218AA94;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.Unit;
                goto L_218AA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.Unit;
            L_218AA80:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.CanShowUnitInfo(x19);
            if (x20 != 0) {
                x0 = t3;
                goto L_218AA9C;
            }
            x0 = t3;
            goto L_218AAB4;
            L_218AA94:
            if (x20 == 0) {
                x0 = 0;
                goto L_218AAB4;
            }
            x0 = 0;
            L_218AA9C:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_218AAB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218A958 Offset: 0x218A958
        private void RefreshWaypointButtonEnabled()
        {
            if ((*(0x3B0C1C8) & 1) != 0) {
                x19 = this;
                goto L_218A984;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C1C8) = 1;
            L_218A984:
            if (this.SetWaypointButton == 0) {
                x0 = this.SetWaypointButton;
                goto L_218A9E0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SetWaypointButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.Unit;
                goto L_218A9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t1;
            x20 = this.Unit;
            L_218A9B8:
            t2 = Pixelfactor.IP.Engine.WorldHelper.AllowToggleWaypoint(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_218A9E0;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_218A9E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218B1AC Offset: 0x218B1AC
        private void RefreshOrdersButtonEnabled()
        {
            if ((*(0x3B0C1C9) & 1) != 0) {
                x19 = this;
                goto L_218B1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C1C9) = 1;
            L_218B1D8:
            if (this.OrdersButton == 0) {
                x0 = this.OrdersButton;
                goto L_218B234;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrdersButton);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.Unit;
                goto L_218B20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t1;
            x20 = this.Unit;
            L_218B20C:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_218B234;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_218B234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CA18 Offset: 0x218CA18
        private void ShowCargoButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_218CA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218CA44:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218CA74;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit); // tail call
            return;
            L_218CA74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CA78 Offset: 0x218CA78
        private void EnterUnitButtonClick()
        {
            if ((*(0x3B0C1CA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_218CAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C1CA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_218CAAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.Unit;
                goto L_218CAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.Unit;
            L_218CAC0:
            Pixelfactor.IP.Engine.WorldHelper.EnterUnit(x19); // tail call
            return;
        }

        // RVA: 0x218CAD4 Offset: 0x218CAD4
        private void ViewUnitButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_218CB00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218CB00:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218CB74;
            if (*(0x3B0666F) != 0) {
                x19 = this.Unit;
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_218CB40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = this.Unit;
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_218CB40:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenForUnitRespectingIntel(x20, x19, 0, 0); // tail call
            return;
            L_218CB74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CB78 Offset: 0x218CB78
        public void ToggleWaypoint()
        {
            if ((*(0x3B0C1CB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218CBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1CB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_218CBAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218CBC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_218CBC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218CC00;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_218CC0C;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = MEM64(t2 + 0x4B0);
                goto L_218CC0C;
            }
            Pixelfactor.IP.Engine.GamePlayer.ToggleCustomWaypoint(MEM64(t2 + 0x4B0), this.Unit); // tail call
            return;
            L_218CC00:
            return;
            L_218CC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CC10 Offset: 0x218CC10
        public void ShowOrders()
        {
            if ((*(0x3B0C1CC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218CC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1CC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_218CC44:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218CC58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_218CC58:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218CCBC;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_218CC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218CC8C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218CCC8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit); // tail call
            return;
            L_218CCBC:
            return;
            L_218CCC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CCCC Offset: 0x218CCCC
        public void ShowShipInfo()
        {
            if ((*(0x3B0C1CD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218CD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1CD) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_218CD00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218CD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_218CD14:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218CD78;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_218CD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218CD48:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218CD84;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit); // tail call
            return;
            L_218CD78:
            return;
            L_218CD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CD88 Offset: 0x218CD88
        private void RenameButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_218CDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218CDB4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218CDE8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameUnitScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit, 0); // tail call
            return;
            L_218CDE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CDEC Offset: 0x218CDEC
        private void RenamePilotButtonClick()
        {
            if ((*(0x3B0C1CE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_218CE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.OnRenamePilot()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1CE) = 1;
            L_218CE44:
            if (*(0x3B067FC) != 0) goto L_218CE64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218CE64:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218CFC0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = this.Unit;
                goto L_218CE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = this.Unit;
            L_218CE9C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_218CFC0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0xC8);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_218CECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = MEM64(t1 + 0xC8);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_218CECC:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_218CEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_218CEEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_218CF00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_218CF00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_218CFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_218CFC0;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x570);
                goto L_218CF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x22);
            x23 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x570);
            L_218CF34:
            if (MEM32(x0 + 0xE0) != 0) goto L_218CF44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_218CF44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_218CFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_218CFC0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_218CFC0;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.OnRenamePilot()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x21, x23, MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x574), x0, 0, 0); // tail call
            return;
            L_218CFC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218CFC4 Offset: 0x218CFC4
        private void OnRenamePilot(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0C1CF) & 1) != 0) {
                x1 = handler;
                x19 = newName;
                x2 = rename;
                x20 = this;
                x21 = rename;
                x3 = newName;
                goto L_218CFFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1CF) = 1;
            L_218CFFC:
            if ((rename & 1) == 0) goto L_218D060;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_218D01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.Unit;
            L_218D01C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_218D070;
            }
            Pixelfactor.IP.Engine.Person.ClearGeneratedName(t1);
            MEM64(t1 + 0xA0) = newName;
            IL2CPP_WRITE_BARRIER((t1 + 0xA0), newName);
            Pixelfactor.IP.Engine.Person.RefreshName(t1); // tail call
            return;
            L_218D060:
            return;
            L_218D070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D074 Offset: 0x218D074
        private void UpgradeButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_218D0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218D0A0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218D0DC;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEquipmentTradeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit, 0, 0, 0); // tail call
            return;
            L_218D0DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D0E0 Offset: 0x218D0E0
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
