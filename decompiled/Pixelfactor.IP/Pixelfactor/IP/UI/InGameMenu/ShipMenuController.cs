// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.InGameMenu
// TypeDefIndex: 887
// ============================================================================
namespace Pixelfactor.IP.UI.InGameMenu
{
    public class ShipMenuController : MonoBehaviour
    {
        // ---- Fields ----
        public UnitContextButton UnitContextMenuButton; // 0x18
        public DockingBayButtonController DockingBayButtonController; // 0x20
        public Button CargoButton; // 0x28
        public Button ComponentsButton; // 0x30
        public Button PassengersButton; // 0x38
        public Button ShipInfoButton; // 0x40
        public Button UnitOrdersButton; // 0x48
        public Button RenameShipButton; // 0x50

        // ---- Methods ----

        // RVA: 0x1EB2E78 Offset: 0x1EB2E78
        private void Awake()
        {
            if ((*(0x3B0A77A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB2EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.CargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.ComponentsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.PassengersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.RenameShipButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.ShipInfoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.UnitOrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A77A) = 1;
            L_1EB2EF0:
            if (this.PassengersButton == 0) goto L_1EB30B4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.PassengersButtonClick()));
            if (MEM64(this.PassengersButton + 0xF8) == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PassengersButton + 0xF8), x0);
            if (this.ShipInfoButton == 0) goto L_1EB30B4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.ShipInfoButtonClick()));
            if (MEM64(this.ShipInfoButton + 0xF8) == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShipInfoButton + 0xF8), x0);
            if (this.ComponentsButton == 0) goto L_1EB30B4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.ComponentsButtonClick()));
            if (MEM64(this.ComponentsButton + 0xF8) == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ComponentsButton + 0xF8), x0);
            if (this.UnitOrdersButton == 0) goto L_1EB30B4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.UnitOrdersButtonClick()));
            if (MEM64(this.UnitOrdersButton + 0xF8) == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UnitOrdersButton + 0xF8), x0);
            if (this.CargoButton == 0) goto L_1EB30B4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.CargoButtonClick()));
            if (MEM64(this.CargoButton + 0xF8) == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoButton + 0xF8), x0);
            if (this.RenameShipButton == 0) goto L_1EB30B4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.RenameShipButtonClick()));
            if (MEM64(this.RenameShipButton + 0xF8) == 0) goto L_1EB30B4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameShipButton + 0xF8), x0); // tail call
            return;
            L_1EB30B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB30B8 Offset: 0x1EB30B8
        public void Refresh()
        {
            if ((*(0x3B0A77B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB30F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A77B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB30F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitContextMenuButton;
                goto L_1EB3104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitContextMenuButton;
            L_1EB3104:
            if (*(0x3B067FB) != 0) goto L_1EB3124;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB3124:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB3138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB3138:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB317C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1EB317C;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (x20 == 0) {
                x0 = t1;
                goto L_1EB317C;
            }
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(x20, t1);
            Pixelfactor.IP.UI.InGameMenu.ShipMenuController.RefreshVolatile(this); // tail call
            return;
            L_1EB317C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3464 Offset: 0x1EB3464
        private void Update()
        {
            Pixelfactor.IP.UI.InGameMenu.ShipMenuController.RefreshVolatile(this); // tail call
            return;
        }

        // RVA: 0x1EB3180 Offset: 0x1EB3180
        private void RefreshVolatile()
        {
            if ((*(0x3B0A77C) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB31C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A77C) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB31C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EB31D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EB31D8:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1EB31F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1EB31F8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EB320C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EB320C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB3460;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.UnitContextMenuButton == 0) {
                x0 = t1;
                goto L_1EB3460;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.UnitContextMenuButton + 0x40);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1EB3248;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.UnitContextMenuButton + 0x40);
            x25 = &slot(typeof(UnityEngine.Object));
            L_1EB3248:
            t2 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t2 & 1) == 0) goto L_1EB3280;
            if (this.UnitContextMenuButton == 0) {
                x0 = this.UnitContextMenuButton;
                goto L_1EB3460;
            }
            MEM64(this.UnitContextMenuButton + 0x40) = x20;
            IL2CPP_WRITE_BARRIER((this.UnitContextMenuButton + 0x40), x20);
            if (this.UnitContextMenuButton == 0) {
                x0 = this.UnitContextMenuButton;
                goto L_1EB3460;
            }
            Pixelfactor.IP.UI.UnitContextButton.Refresh(this.UnitContextMenuButton);
            L_1EB3280:
            if (this.DockingBayButtonController == 0) {
                x0 = this.DockingBayButtonController;
                goto L_1EB3460;
            }
            MEM64(this.DockingBayButtonController + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((this.DockingBayButtonController + 0x28), x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1EB32A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1EB32A4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EB3338;
            if (x20 == 0) {
                x0 = t3;
                goto L_1EB3460;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.PassengersButton;
                x22 = MEM64(x20 + 0x88);
                goto L_1EB32D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.PassengersButton;
            x22 = MEM64(x20 + 0x88);
            L_1EB32D4:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EB334C;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t4;
                goto L_1EB3460;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x20 + 0x88) + 0x138);
                goto L_1EB3304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(x20 + 0x88) + 0x138);
            L_1EB3304:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EB334C;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_1EB3460;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCount(MEM64(x20 + 0x88));
            if (x21 != 0) {
                x1 = (t6 > 0 ? 1 : 0);
                goto L_1EB3354;
            }
            x0 = t6;
            x1 = (t6 > 0 ? 1 : 0);
            goto L_1EB3460;
            L_1EB3338:
            return;
            L_1EB334C:
            if (x21 == 0) {
                x1 = 0;
                goto L_1EB3460;
            }
            x1 = 0;
            L_1EB3354:
            UnityEngine.UI.Selectable.set_interactable(x21, x1);
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.CargoButton;
                x22 = t7;
                goto L_1EB3388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.CargoButton;
            x22 = t7;
            L_1EB3388:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1EB33C0;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x20);
            if (t9 == 0) {
                x0 = t9;
                goto L_1EB3460;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_IsEmpty(t9);
            if (x21 != 0) {
                x8 = (t10 ^ 1);
                goto L_1EB33C8;
            }
            x0 = t10;
            goto L_1EB3460;
            L_1EB33C0:
            if (x21 == 0) goto L_1EB3460;
            x8 = 0;
            L_1EB33C8:
            UnityEngine.UI.Selectable.set_interactable(x21, (x8 & 1));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.UnitOrdersButton;
                goto L_1EB33EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.UnitOrdersButton;
            L_1EB33EC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EB3408;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1EB3408:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EB341C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EB341C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB3460;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1EB3460;
            }
            t11 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t11 == 0) {
                x0 = t11;
                goto L_1EB3460;
            }
            if (x19 == 0) {
                x0 = t11;
                goto L_1EB3460;
            }
            UnityEngine.UI.Selectable.set_interactable(x19, MEM8(t11 + 0x2B)); // tail call
            return;
            L_1EB3460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3468 Offset: 0x1EB3468
        private void RenameShipButtonClick()
        {
            if ((*(0x3B0A77D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB34C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.RenameShipConfirmed()));
            *(0x3B0A77D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB34C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EB34D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EB34D4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EB34F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EB34F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB3508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB3508:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB364C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB364C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x88);
                goto L_1EB3540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x88);
            L_1EB3540:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EB363C;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1EB3574;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB3574:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB364C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1EB35A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_1EB35A0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EB35BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EB35BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB35D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB35D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB364C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1EB364C;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.ShipMenuController.RenameShipConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameUnitScreen(x20, t3, x0); // tail call
            return;
            L_1EB363C:
            return;
            L_1EB364C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3650 Offset: 0x1EB3650
        private void RenameShipConfirmed(RenameUnitScreen sender, bool rename, string name)
        {
            if ((*(0x3B0A77E) & 1) != 0) {
                x1 = sender;
                x19 = name;
                x2 = rename;
                x20 = rename;
                x3 = name;
                goto L_1EB3680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A77E) = 1;
            L_1EB3680:
            if ((rename & 1) == 0) goto L_1EB3704;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB369C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB369C:
            if (*(0x3B067FB) != 0) goto L_1EB36BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB36BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB36D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB36D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB3710;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB3710;
            }
            if (MEM64(t1 + 0x88) == 0) {
                x0 = MEM64(t1 + 0x88);
                goto L_1EB3710;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_ShipName(MEM64(t1 + 0x88), name); // tail call
            return;
            L_1EB3704:
            return;
            L_1EB3710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3714 Offset: 0x1EB3714
        private void CargoButtonClick()
        {
            if ((*(0x3B0A77F) & 1) != 0) {
                x0 = this;
                goto L_1EB373C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A77F) = 1;
            L_1EB373C:
            if (*(0x3B067FC) != 0) goto L_1EB375C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB375C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB37F0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB3790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB3790:
            if (*(0x3B067FB) != 0) goto L_1EB37B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB37B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB37C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB37C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB37F0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitCargoScreen(x19, t1); // tail call
            return;
            L_1EB37F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB37F4 Offset: 0x1EB37F4
        private void ComponentsButtonClick()
        {
            if ((*(0x3B0A780) & 1) != 0) {
                x0 = this;
                goto L_1EB381C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A780) = 1;
            L_1EB381C:
            if (*(0x3B067FC) != 0) goto L_1EB383C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB383C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB38D0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB3870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB3870:
            if (*(0x3B067FB) != 0) goto L_1EB3890;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB3890:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB38A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB38A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB38D0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitComponentsScreen(x19, t1); // tail call
            return;
            L_1EB38D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB38D4 Offset: 0x1EB38D4
        private void PassengersButtonClick()
        {
            if ((*(0x3B0A781) & 1) != 0) {
                x0 = this;
                goto L_1EB38FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A781) = 1;
            L_1EB38FC:
            if (*(0x3B067FC) != 0) goto L_1EB391C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB391C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB39B4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB3950;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB3950:
            if (*(0x3B067FB) != 0) goto L_1EB3970;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB3970:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB3984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB3984:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB39B4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPassengerInfoScreen(x19, t1, 0); // tail call
            return;
            L_1EB39B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB39B8 Offset: 0x1EB39B8
        private void ShipInfoButtonClick()
        {
            if ((*(0x3B0A782) & 1) != 0) {
                x0 = this;
                goto L_1EB39E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A782) = 1;
            L_1EB39E0:
            if (*(0x3B067FC) != 0) goto L_1EB3A00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB3A00:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB3A94;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB3A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB3A34:
            if (*(0x3B067FB) != 0) goto L_1EB3A54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB3A54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB3A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB3A68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB3A94;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(x19, t1); // tail call
            return;
            L_1EB3A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3A98 Offset: 0x1EB3A98
        private void UnitOrdersButtonClick()
        {
            if ((*(0x3B0A783) & 1) != 0) {
                x0 = this;
                goto L_1EB3AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A783) = 1;
            L_1EB3AC0:
            if (*(0x3B067FC) != 0) goto L_1EB3AE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB3AE0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB3B74;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB3B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB3B14:
            if (*(0x3B067FB) != 0) goto L_1EB3B34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB3B34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB3B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB3B48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB3B74;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(x19, t1); // tail call
            return;
            L_1EB3B74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3B78 Offset: 0x1EB3B78
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
