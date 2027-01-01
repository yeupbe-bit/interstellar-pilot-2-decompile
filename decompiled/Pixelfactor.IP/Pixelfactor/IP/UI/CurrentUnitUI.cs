// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 104
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CurrentUnitUI : MonoBehaviour
    {
        // ---- Fields ----
        public DockingBayButtonController DockingBayButtonController; // 0x18
        public UnitConditionControllerUI ShipConditionController; // 0x20
        public Text ShipNameText; // 0x28
        public Text UnitNameText; // 0x30
        public DynamicCargoTransferButtonController CargoTransferButtonController; // 0x38
        public Button RenameShipButton; // 0x40
        public Button ClearWaypointButton; // 0x48
        public Button EquipmentButton; // 0x50
        public Button ExitShipButton; // 0x58
        public Text JobBoardLabel; // 0x60
        public Button OrdersButton; // 0x68
        public Button PassengersButton; // 0x70
        public Button PilotShipButton; // 0x78
        public Button RepairButton; // 0x80
        public Button SellShipButton; // 0x88
        public Button ShipCargoButton; // 0x90
        public Button ShipComponentsButton; // 0x98
        public Button ShipInfoButton; // 0xA0
        public Button TradeButton; // 0xA8
        public Button UndockButton; // 0xB0

        // ---- Methods ----

        // RVA: 0x1E645BC Offset: 0x1E645BC
        public bool ShouldShowPassengerInfo()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E64610;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E64610;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_IsPlayerUnitOwnedByPlayer(MEM64(t1 + 0x438));
            if ((t2 & 1) == 0) goto L_1E64604;
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E64610;
            }
            if (MEM64(t3 + 0x678) == 0) {
                x0 = MEM64(t3 + 0x678);
                goto L_1E64610;
            }
            t4 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t3 + 0x678));
            if (t4 == 0) {
                x0 = t4;
                goto L_1E64610;
            }
            x0 = (MEM8(t4 + 0x1B) != 0 ? 1 : 0);
            goto L_1E64608;
            L_1E64604:
            x0 = 0;
            L_1E64608:
            return x0;
            L_1E64610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E64750 Offset: 0x1E64750
        public bool ShouldShowEquipment()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E647D4;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1E647D4;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E647D4;
            }
            if (MEM8(t2 + 0x1D) == 0) goto L_1E647C8;
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E647D4;
            }
            if (MEM64(t3 + 0x438) == 0) {
                x0 = MEM64(t3 + 0x438);
                goto L_1E647D4;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t3 + 0x438));
            t5 = Pixelfactor.IP.UI.DockUI.IsUnitDockedAndOwnedByPlayer(t4, t4);
            if ((t5 & 1) == 0) goto L_1E647C8;
            t6 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E647D4;
            }
            if (MEM64(t6 + 0x438) == 0) {
                x0 = MEM64(t6 + 0x438);
                goto L_1E647D4;
            }
            t7 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t6 + 0x438));
            if (t7 == 0) {
                x0 = t7;
                goto L_1E647D4;
            }
            t8 = Pixelfactor.IP.Engine.Unit.GetRootUnit(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E647D4;
            }
            return Pixelfactor.IP.Engine.Unit.get_HasComponentTrader(t8); // tail call
            L_1E647C8:
            return 0;
            L_1E647D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6487C Offset: 0x1E6487C
        public bool ShouldShowShipCargo()
        {
            if ((*(0x3B0A3FA) & 1) != 0) {
                x0 = this;
                goto L_1E648A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3FA) = 1;
            L_1E648A0:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E64944;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1E64944;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E64944;
            }
            if (MEM8(t2 + 0x23) == 0) goto L_1E64938;
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E64944;
            }
            if (MEM64(t3 + 0x438) == 0) {
                x0 = MEM64(t3 + 0x438);
                goto L_1E64944;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t3 + 0x438));
            if (t4 == 0) {
                x0 = t4;
                goto L_1E64944;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t4);
            if ((t5 & 1) == 0) goto L_1E64938;
            t6 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E64944;
            }
            if (MEM64(t6 + 0x438) == 0) {
                x0 = MEM64(t6 + 0x438);
                goto L_1E64944;
            }
            t7 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t6 + 0x438));
            if (t7 == 0) {
                x0 = t7;
                goto L_1E64944;
            }
            if (MEM64(t7 + 0x88) == 0) {
                x0 = t7;
                goto L_1E64944;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(t7 + 0x88) + 0xC8);
                goto L_1E64924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(t7 + 0x88) + 0xC8);
            L_1E64924:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1E64938:
            return 0;
            L_1E64944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E64948 Offset: 0x1E64948
        public bool ShouldShowTrader()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E64994;
            }
            if (MEM64(t1 + 0x678) == 0) {
                x0 = MEM64(t1 + 0x678);
                goto L_1E64994;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t1 + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E64994;
            }
            if (MEM8(t2 + 0x26) == 0) goto L_1E64988;
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E64994;
            }
            if (MEM64(t3 + 0x438) == 0) {
                x0 = MEM64(t3 + 0x438);
                goto L_1E64994;
            }
            return Pixelfactor.IP.UI.DockUI.get_CanDockedShipTradeCargo(MEM64(t3 + 0x438)); // tail call
            L_1E64988:
            return 0;
            L_1E64994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E64A64 Offset: 0x1E64A64
        public bool ShouldShowSellShipButton()
        {
            if ((*(0x3B0A3FB) & 1) != 0) {
                x0 = this;
                goto L_1E64A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3FB) = 1;
            L_1E64A8C:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E64BD0;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E64BD0;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            t3 = Pixelfactor.IP.UI.DockUI.IsUnitDockedAndOwnedByPlayer(t2, t2);
            if ((t3 & 1) == 0) goto L_1E64BC0;
            t4 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E64BD0;
            }
            if (MEM64(t4 + 0x438) == 0) {
                x0 = MEM64(t4 + 0x438);
                goto L_1E64BD0;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t4 + 0x438));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t5;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E64AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t5;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E64AE0:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1E64BC0;
            if (x19 == 0) {
                x0 = t6;
                goto L_1E64BD0;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_1E64BD0;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(x19 + 0x88));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t7;
                goto L_1E64B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t7;
            L_1E64B20:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) goto L_1E64BC0;
            t9 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E64BD0;
            }
            if (MEM64(t9 + 0x438) == 0) {
                x0 = MEM64(t9 + 0x438);
                goto L_1E64BD0;
            }
            t10 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t9 + 0x438));
            if (t10 == 0) {
                x0 = t10;
                goto L_1E64BD0;
            }
            if (MEM64(t10 + 0x88) == 0) {
                x0 = MEM64(t10 + 0x88);
                goto L_1E64BD0;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(t10 + 0x88));
            if (t11 == 0) {
                x0 = t11;
                goto L_1E64BD0;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(t11);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t12;
                goto L_1E64B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t12;
            L_1E64B80:
            t13 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t13 & 1) == 0) goto L_1E64BC0;
            t14 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t13);
            if (t14 == 0) {
                x0 = t14;
                goto L_1E64BD0;
            }
            if (MEM64(t14 + 0x678) == 0) {
                x0 = MEM64(t14 + 0x678);
                goto L_1E64BD0;
            }
            t15 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t14 + 0x678));
            if (t15 == 0) {
                x0 = t15;
                goto L_1E64BD0;
            }
            x0 = (MEM8(t15 + 0x24) != 0 ? 1 : 0);
            goto L_1E64BC4;
            L_1E64BC0:
            x0 = 0;
            L_1E64BC4:
            return x0;
            L_1E64BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E64BD4 Offset: 0x1E64BD4
        public bool ShouldShowRepair()
        {
            if ((*(0x3B0A3FC) & 1) != 0) {
                x0 = this;
                goto L_1E64C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A3FC) = 1;
            L_1E64C04:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E64CFC;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E64CFC;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            t3 = Pixelfactor.IP.UI.DockUI.IsUnitDockedAndOwnedByPlayer(t2, t2);
            if ((t3 & 1) == 0) goto L_1E64CF0;
            t4 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E64CFC;
            }
            if (MEM64(t4 + 0x438) == 0) {
                x0 = MEM64(t4 + 0x438);
                goto L_1E64CFC;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t4 + 0x438));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t5;
                goto L_1E64C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t5;
            L_1E64C58:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1E64CF0;
            if (x19 == 0) {
                x0 = t6;
                goto L_1E64CFC;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x19);
            if ((t7 & 1) == 0) goto L_1E64CF0;
            t8 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x19);
            if ((t8 & 1) == 0) goto L_1E64CF0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1E64CA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E64CA8:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x19);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E64CFC;
            }
            if (MEM64(t9 + 0xE0) == 0) {
                x0 = t9;
                goto L_1E64CFC;
            }
            t10 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E64CFC;
            }
            if (MEM64(t10 + 0x678) == 0) {
                x0 = MEM64(t10 + 0x678);
                goto L_1E64CFC;
            }
            t11 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t10 + 0x678));
            if (t11 == 0) {
                x0 = t11;
                goto L_1E64CFC;
            }
            x0 = ((MEM8(t11 + 0x22) & MEM8(MEM64(t9 + 0xE0) + 0x96)) != 0 ? 1 : 0);
            goto L_1E64CF4;
            L_1E64CF0:
            x0 = 0;
            L_1E64CF4:
            return x0;
            L_1E64CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E64D00 Offset: 0x1E64D00
        private void Awake()
        {
            if ((*(0x3B0A3FD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E64DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.ClearWaypointButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.EquipmentButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.ExitShipButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.OrdersButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.PassengersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.PilotShipButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.RenameShipButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.RepairButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.SellShipButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.ShipCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.ShipComponentsButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.ShipInfoButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.TradeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.UndockShipButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A3FD) = 1;
            L_1E64DE4:
            if (this.ShipComponentsButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.ShipComponentsButton_Activated()));
            if (MEM64(this.ShipComponentsButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShipComponentsButton + 0xF8), x0);
            if (this.UndockButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.UndockShipButton_Activated()));
            if (MEM64(this.UndockButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UndockButton + 0xF8), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.PilotShipButton;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_1E64E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.PilotShipButton;
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_1E64E98:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E64EF4;
            }
            if (this.PilotShipButton == 0) {
                x0 = t1;
                goto L_1E65218;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.PilotShipButton_Activated()));
            if (MEM64(this.PilotShipButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PilotShipButton + 0xF8), x0);
            L_1E64EF4:
            if (this.ShipInfoButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.ShipInfoButton_Activated()));
            if (MEM64(this.ShipInfoButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShipInfoButton + 0xF8), x0);
            if (this.ExitShipButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.ExitShipButton_Activated()));
            if (MEM64(this.ExitShipButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ExitShipButton + 0xF8), x0);
            if (this.ClearWaypointButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.ClearWaypointButton_Activated()));
            if (MEM64(this.ClearWaypointButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearWaypointButton + 0xF8), x0);
            if (this.OrdersButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.OrdersButton_Activated()));
            if (MEM64(this.OrdersButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrdersButton + 0xF8), x0);
            if (this.RenameShipButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.RenameShipButtonClick()));
            if (MEM64(this.RenameShipButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameShipButton + 0xF8), x0);
            if (this.PassengersButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.PassengersButtonClick()));
            if (MEM64(this.PassengersButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PassengersButton + 0xF8), x0);
            if (this.ShipCargoButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.ShipCargoButtonClick()));
            if (MEM64(this.ShipCargoButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShipCargoButton + 0xF8), x0);
            if (this.SellShipButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.SellShipButtonClick()));
            if (MEM64(this.SellShipButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SellShipButton + 0xF8), x0);
            if (this.EquipmentButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.EquipmentButtonClick()));
            if (MEM64(this.EquipmentButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EquipmentButton + 0xF8), x0);
            if (this.TradeButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.TradeButtonClick()));
            if (MEM64(this.TradeButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TradeButton + 0xF8), x0);
            if (this.RepairButton == 0) goto L_1E65218;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E65218;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.RepairButtonClick()));
            if (MEM64(this.RepairButton + 0xF8) == 0) goto L_1E65218;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RepairButton + 0xF8), x0); // tail call
            return;
            L_1E65218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6521C Offset: 0x1E6521C
        public void Refresh()
        {
            if ((*(0x3B0A3FE) & 1) != 0) {
                x0 = this;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E65250;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3FE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E65250:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6526C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1E6526C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E65544;
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E65550;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x4B0);
                goto L_1E652A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t3 + 0x4B0);
            L_1E652A0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E65544;
            t5 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E65550;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(t5);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_1E652DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_1E652DC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1E65544;
            t8 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E65550;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E65550;
            }
            if (MEM8(t9 + 0x30) == 0) goto L_1E65544;
            t10 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E65550;
            }
            if (MEM64(t10 + 0x438) == 0) {
                x0 = MEM64(t10 + 0x438);
                goto L_1E65550;
            }
            t11 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t10 + 0x438));
            if (this.CargoTransferButtonController == 0) {
                x0 = t11;
                goto L_1E65550;
            }
            MEM64(this.CargoTransferButtonController + 0x20) = t11;
            IL2CPP_WRITE_BARRIER((this.CargoTransferButtonController + 0x20), t11);
            if (this.CargoTransferButtonController == 0) {
                x0 = this.CargoTransferButtonController;
                goto L_1E65550;
            }
            Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.Refresh(this.CargoTransferButtonController);
            t12 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowSellShipButton(this);
            if (this.SellShipButton == 0) {
                x0 = t12;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.SellShipButton, (t12 & 1));
            t13 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowTrader(this);
            if (this.TradeButton == 0) {
                x0 = t13;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.TradeButton, (t13 & 1));
            t14 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowEquipment(this);
            if (this.EquipmentButton == 0) {
                x0 = t14;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.EquipmentButton, (t14 & 1));
            t15 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowRepair(this);
            if (this.RepairButton == 0) {
                x0 = t15;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.RepairButton, (t15 & 1));
            t16 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowShipCargo(this);
            if (this.ShipCargoButton == 0) {
                x0 = t16;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ShipCargoButton, (t16 & 1));
            t17 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowPassengerInfo(this);
            if (this.PassengersButton == 0) {
                x0 = t17;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.PassengersButton, (t17 & 1));
            t18 = Pixelfactor.IP.UI.CurrentUnitUI.CanExitCurrentShip(x0);
            if (this.ExitShipButton == 0) {
                x0 = t18;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ExitShipButton, (t18 & 1));
            t19 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowShipInfo(this);
            if (this.ShipInfoButton == 0) {
                x0 = t19;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ShipInfoButton, (t19 & 1));
            t20 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t20 == 0) {
                x0 = t20;
                goto L_1E65550;
            }
            if (MEM64(t20 + 0x4B0) == 0) {
                x0 = MEM64(t20 + 0x4B0);
                goto L_1E65550;
            }
            t21 = Pixelfactor.IP.Engine.GamePlayer.get_HasCustomWaypoint(MEM64(t20 + 0x4B0));
            if (this.ClearWaypointButton == 0) {
                x0 = t21;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ClearWaypointButton, (t21 & 1));
            t22 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t22 == 0) {
                x0 = t22;
                goto L_1E65550;
            }
            if (MEM64(t22 + 0x438) == 0) {
                x0 = MEM64(t22 + 0x438);
                goto L_1E65550;
            }
            t23 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t22 + 0x438));
            if (this.ShipConditionController == 0) {
                x0 = t23;
                goto L_1E65550;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.ShipConditionController, t23);
            t24 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowOrdersButton(this);
            if (this.OrdersButton == 0) {
                x0 = t24;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.OrdersButton, (t24 & 1));
            t25 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowUnitComponentsButton(this);
            if (this.ShipComponentsButton == 0) {
                x0 = t25;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ShipComponentsButton, (t25 & 1));
            t26 = Pixelfactor.IP.UI.CurrentUnitUI.ShouldShowRenameUnitButton(this);
            if (this.RenameShipButton == 0) {
                x0 = t26;
                goto L_1E65550;
            }
            UnityEngine.UI.Selectable.set_interactable(this.RenameShipButton, (t26 & 1));
            t27 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t27 == 0) {
                x0 = t27;
                goto L_1E65550;
            }
            if (MEM64(t27 + 0x438) == 0) {
                x0 = MEM64(t27 + 0x438);
                goto L_1E65550;
            }
            t28 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t27 + 0x438));
            if (this.DockingBayButtonController == 0) {
                x0 = t28;
                goto L_1E65550;
            }
            MEM64(this.DockingBayButtonController + 0x28) = t28;
            IL2CPP_WRITE_BARRIER((this.DockingBayButtonController + 0x28), t28);
            Pixelfactor.IP.UI.CurrentUnitUI.RefreshShipNameText(this);
            Pixelfactor.IP.UI.CurrentUnitUI.RefreshShipButtons(this); // tail call
            return;
            L_1E65544:
            return;
            L_1E65550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6562C Offset: 0x1E6562C
        private bool ShouldShowUnitComponentsButton()
        {
            if ((*(0x3B0A3FF) & 1) != 0) {
                x0 = this;
                goto L_1E65650;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3FF) = 1;
            L_1E65650:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E656C8;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E656C8;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E65684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1E65684:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E656BC;
            t4 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E656C8;
            }
            if (MEM64(t4 + 0x438) == 0) {
                x0 = MEM64(t4 + 0x438);
                goto L_1E656C8;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t4 + 0x438));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E656C8;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t5); // tail call
            L_1E656BC:
            return 0;
            L_1E656C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E656CC Offset: 0x1E656CC
        private bool ShouldShowRenameUnitButton()
        {
            if ((*(0x3B0A400) & 1) != 0) {
                x0 = this;
                goto L_1E656F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A400) = 1;
            L_1E656F0:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65768;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E65768;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E65724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1E65724:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E6575C;
            t4 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E65768;
            }
            if (MEM64(t4 + 0x438) == 0) {
                x0 = MEM64(t4 + 0x438);
                goto L_1E65768;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t4 + 0x438));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E65768;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t5); // tail call
            L_1E6575C:
            return 0;
            L_1E65768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E655C0 Offset: 0x1E655C0
        private bool ShouldShowOrdersButton()
        {
            if ((*(0x3B0A401) & 1) != 0) {
                x0 = this;
                goto L_1E655E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A401) = 1;
            L_1E655E4:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65628;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E65628;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E65618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t2;
            L_1E65618:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x19); // tail call
            L_1E65628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6576C Offset: 0x1E6576C
        private void RefreshShipNameText()
        {
            if ((*(0x3B0A402) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E657AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("\"{0}\"" /* string literal */);
            *(0x3B0A402) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E657AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitNameText;
                goto L_1E657C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitNameText;
            L_1E657C0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E65858;
            }
            t2 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E65988;
            }
            if (MEM64(t2 + 0x438) == 0) {
                x0 = MEM64(t2 + 0x438);
                goto L_1E65988;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t2 + 0x438));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1E65800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1E65800:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E65858;
            }
            t5 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E65988;
            }
            if (MEM64(t5 + 0x438) == 0) {
                x0 = MEM64(t5 + 0x438);
                goto L_1E65988;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t5 + 0x438));
            if (t6 == 0) {
                x0 = t6;
                goto L_1E65988;
            }
            t7 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(t6, 0);
            if (this.UnitNameText == 0) {
                x0 = t7;
                goto L_1E65988;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.UnitNameText) + 0x5E8))(this.UnitNameText, t7, MEM64(MEM64(this.UnitNameText) + 0x5F0), x3, x4, x5, x6, x7);
            x0 = t8;
            L_1E65858:
            t9 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E65988;
            }
            if (MEM64(t9 + 0x438) == 0) {
                x0 = MEM64(t9 + 0x438);
                goto L_1E65988;
            }
            t10 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t9 + 0x438));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t10;
                goto L_1E65884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t10;
            L_1E65884:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_1E6597C;
            t12 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t11);
            if (t12 == 0) {
                x0 = t12;
                goto L_1E65988;
            }
            if (MEM64(t12 + 0x438) == 0) {
                x0 = MEM64(t12 + 0x438);
                goto L_1E65988;
            }
            t13 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t12 + 0x438));
            if (t13 == 0) {
                x0 = t13;
                goto L_1E65988;
            }
            t14 = Pixelfactor.IP.Engine.Unit.get_UnitType(t13);
            if (t14 != 1) goto L_1E658F4;
            t15 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t14);
            if (t15 == 0) {
                x0 = t15;
                goto L_1E65988;
            }
            if (MEM64(t15 + 0x438) == 0) {
                x0 = MEM64(t15 + 0x438);
                goto L_1E65988;
            }
            t16 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t15 + 0x438));
            if (t16 == 0) {
                x0 = t16;
                goto L_1E65988;
            }
            if (MEM64(t16 + 0x88) == 0) {
                x0 = t16;
                goto L_1E65988;
            }
            t17 = System.String.IsNullOrEmpty(MEM64(MEM64(t16 + 0x88) + 0x168));
            x20 = (t17 ^ 1);
            goto L_1E658F8;
            L_1E658F4:
            x20 = 0;
            L_1E658F8:
            if (this.ShipNameText == 0) {
                x0 = this.ShipNameText;
                goto L_1E65988;
            }
            t18 = UnityEngine.Component.get_gameObject(this.ShipNameText);
            if (t18 == 0) {
                x0 = t18;
                goto L_1E65988;
            }
            UnityEngine.GameObject.SetActive(t18, (x20 & 1));
            if ((x20 & 1) == 0) goto L_1E6597C;
            t19 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t19 == 0) {
                x0 = t19;
                goto L_1E65988;
            }
            if (MEM64(t19 + 0x438) == 0) {
                x0 = MEM64(t19 + 0x438);
                goto L_1E65988;
            }
            t20 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t19 + 0x438));
            if (t20 == 0) {
                x0 = t20;
                goto L_1E65988;
            }
            if (MEM64(t20 + 0x88) == 0) {
                x0 = t20;
                goto L_1E65988;
            }
            t21 = System.String.Format("\"{0}\"" /* string literal */, MEM64(MEM64(t20 + 0x88) + 0x168));
            if (this.ShipNameText == 0) {
                x0 = t21;
                goto L_1E65988;
            }
            goto MEM64(MEM64(this.ShipNameText) + 0x5E8); // indirect jump / switch
            L_1E6597C:
            return;
            L_1E65988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65A5C Offset: 0x1E65A5C
        private void RepairButtonClick()
        {
            if ((*(0x3B0A403) & 1) != 0) {
                x0 = this;
                goto L_1E65A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("No repairs are needed." /* string literal */);
            *(0x3B0A403) = 1;
            L_1E65A90:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65B60;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E65B60;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E65AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t2;
            L_1E65AC4:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.RequiresRepair(x19, 0, x2, x3);
            if (*(0x3B067FC) != 0) {
                x19 = t3;
                goto L_1E65B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t3;
            L_1E65B00:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1E65B60;
            }
            if ((x19 & 1) == 0) goto L_1E65B30;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRepairScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E65B30:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), "No repairs are needed." /* string literal */, 1, 0, 5, 0, 0x202); // tail call
            return;
            L_1E65B60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65B64 Offset: 0x1E65B64
        private void TradeButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E65B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E65B8C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E65BF0;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65BF0;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E65BF0;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E65BF0;
            }
            if (MEM64(t3 + 0x438) == 0) {
                x0 = MEM64(t3 + 0x438);
                goto L_1E65BF0;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t3 + 0x438));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoTradeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2, t4); // tail call
            return;
            L_1E65BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65CD0 Offset: 0x1E65CD0
        private void EquipmentButtonClick()
        {
            if ((*(0x3B0A404) & 1) != 0) {
                x0 = this;
                goto L_1E65CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A404) = 1;
            L_1E65CF8:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65DE4;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E65DE4;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E65DE4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetComponentTrader(t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t3;
                goto L_1E65D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t3;
            L_1E65D38:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1E65DD8;
            if (*(0x3B067FC) != 0) {
                x0 = t4;
                goto L_1E65D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E65D6C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E65DE4;
            t5 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E65DE4;
            }
            if (MEM64(t5 + 0x438) == 0) {
                x0 = MEM64(t5 + 0x438);
                goto L_1E65DE4;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t5 + 0x438));
            t7 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E65DE4;
            }
            if (MEM64(t7 + 0x438) == 0) {
                x0 = MEM64(t7 + 0x438);
                goto L_1E65DE4;
            }
            t8 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t7 + 0x438));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEquipmentTradeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t6, t8, x19, 0); // tail call
            return;
            L_1E65DD8:
            return;
            L_1E65DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65DE8 Offset: 0x1E65DE8
        private void SellShipButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E65E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E65E0C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E65E34;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSellShipScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E65E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65E38 Offset: 0x1E65E38
        private void ShipCargoButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E65E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E65E5C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E65E9C;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65E9C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E65E9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65EA0 Offset: 0x1E65EA0
        private void PassengersButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E65EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E65EC8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E65F24;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65F24;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E65F24;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(t3);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPassengerInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2, t4); // tail call
            return;
            L_1E65F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65F28 Offset: 0x1E65F28
        private void RenameShipButtonClick()
        {
            if ((*(0x3B0A405) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E65F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CurrentUnitUI.RenameShipConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A405) = 1;
            L_1E65F64:
            if (*(0x3B067FC) != 0) goto L_1E65F84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E65F84:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E66008;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E66008;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E66008;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.CurrentUnitUI.RenameShipConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameUnitScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2, x0); // tail call
            return;
            L_1E66008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6600C Offset: 0x1E6600C
        private void RenameShipConfirmed(RenameUnitScreen sender, bool rename, string name)
        {
            if ((rename & 1) == 0) goto L_1E66044;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6604C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6604C;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = MEM64(t2 + 0x88);
                goto L_1E6604C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_ShipName(MEM64(t2 + 0x88), name); // tail call
            return;
            L_1E66044:
            return;
            L_1E6604C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66050 Offset: 0x1E66050
        private void OrdersButton_Activated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E66074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E66074:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E660B4;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E660B4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E660B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E660B8 Offset: 0x1E660B8
        private void ShipComponentsButton_Activated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E660DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E660DC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6611C;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6611C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitComponentsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E6611C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66120 Offset: 0x1E66120
        private void ClearWaypointButton_Activated()
        {
            if ((*(0x3B0A406) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6614C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Waypoint Removed" /* string literal */);
            *(0x3B0A406) = 1;
            L_1E6614C:
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E661CC;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1E661CC;
            }
            Pixelfactor.IP.Engine.GamePlayer.ClearCustomWaypoint(MEM64(t1 + 0x4B0));
            if (*(0x3B067FC) != 0) goto L_1E66184;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E66184:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E661CC;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E661CC;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Waypoint Removed" /* string literal */, 0, x3);
            Pixelfactor.IP.UI.CurrentUnitUI.Refresh(this); // tail call
            return;
            L_1E661CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E663B0 Offset: 0x1E663B0
        private void ExitShipButton_Activated()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            t2 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E66414;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = t2;
                goto L_1E66414;
            }
            if (MEM64(MEM64(t2 + 0x4B0) + 0x48) == 0) {
                x0 = t2;
                goto L_1E66414;
            }
            if (MEM64(MEM64(MEM64(t2 + 0x4B0) + 0x48) + 0x68) == 0) {
                x0 = t2;
                goto L_1E66414;
            }
            if (MEM64(MEM64(MEM64(MEM64(t2 + 0x4B0) + 0x48) + 0x68) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(t2 + 0x4B0) + 0x48) + 0x68) + 0x88);
                goto L_1E66414;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(MEM64(MEM64(t2 + 0x4B0) + 0x48) + 0x68) + 0x88));
            if (t1 == 0) {
                x0 = t3;
                goto L_1E66414;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(t1, t3);
            t4 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E66414;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayChangeShipAudio(t4); // tail call
            return;
            L_1E66414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66418 Offset: 0x1E66418
        private void ShipInfoButton_Activated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6643C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6643C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E66480;
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E66480;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E66480;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E66480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66484 Offset: 0x1E66484
        private void UndockShipButton_Activated()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E664B4;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t1, 0);
            t2 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E664B4;
            }
            if (MEM64(t2 + 0x438) == 0) {
                x0 = MEM64(t2 + 0x438);
                goto L_1E664B4;
            }
            Pixelfactor.IP.UI.DockUI.UndockCurrentShip(MEM64(t2 + 0x438)); // tail call
            return;
            L_1E664B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66604 Offset: 0x1E66604
        private void PilotShipButton_Activated()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E66634;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t1, 0);
            t2 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E66634;
            }
            if (MEM64(t2 + 0x438) == 0) {
                x0 = MEM64(t2 + 0x438);
                goto L_1E66634;
            }
            Pixelfactor.IP.UI.DockUI.PilotCurrentShip(MEM64(t2 + 0x438)); // tail call
            return;
            L_1E66634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65554 Offset: 0x1E65554
        private bool CanExitCurrentShip()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E65584;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E65584;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = t1;
                goto L_1E65584;
            }
            if (MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0x68) == 0) {
                x0 = MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0x68);
                goto L_1E65584;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsDocked(MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x48) + 0x68)); // tail call
            L_1E65584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E65588 Offset: 0x1E65588
        private bool ShouldShowShipInfo()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E655BC;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E655BC;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E655BC;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(t2);
            return (t3 != 2 ? 1 : 0);
            L_1E655BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6598C Offset: 0x1E6598C
        private void RefreshShipButtons()
        {
            if ((*(0x3B0A407) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E659C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A407) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E659C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.PilotShipButton;
                goto L_1E659D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.PilotShipButton;
            L_1E659D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E65A24;
            }
            if (this.PilotShipButton == 0) {
                x0 = this.PilotShipButton;
                goto L_1E65A58;
            }
            t2 = UnityEngine.Component.get_gameObject(this.PilotShipButton);
            t3 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E65A58;
            }
            if (MEM64(t3 + 0x438) == 0) {
                x0 = MEM64(t3 + 0x438);
                goto L_1E65A58;
            }
            t4 = Pixelfactor.IP.UI.DockUI.CanPilotCurrentShip(MEM64(t3 + 0x438));
            if (t2 == 0) {
                x0 = t4;
                goto L_1E65A58;
            }
            UnityEngine.GameObject.SetActive(t2, (t4 & 1));
            L_1E65A24:
            t5 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(x0);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E65A58;
            }
            if (MEM64(t5 + 0x438) == 0) {
                x0 = MEM64(t5 + 0x438);
                goto L_1E65A58;
            }
            t6 = Pixelfactor.IP.UI.DockUI.CanUndockCurrentShip(MEM64(t5 + 0x438));
            if (this.UndockButton == 0) {
                x0 = t6;
                goto L_1E65A58;
            }
            UnityEngine.UI.Selectable.set_interactable(this.UndockButton, (t6 & 1)); // tail call
            return;
            L_1E65A58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E646C8 Offset: 0x1E646C8
        public EngineASX get_Eng()
        {
            if ((*(0x3B0A408) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E646F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A408) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E646F8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E64708;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E64708:
            if (*(0x3B067FB) != 0) goto L_1E64728;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E64728:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E6473C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E6473C:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1E64614 Offset: 0x1E64614
        public DockUI get_DockUI()
        {
            t1 = Pixelfactor.IP.UI.CurrentUnitUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6462C;
            }
            return MEM64(t1 + 0x438);
            L_1E6462C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66808 Offset: 0x1E66808
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
