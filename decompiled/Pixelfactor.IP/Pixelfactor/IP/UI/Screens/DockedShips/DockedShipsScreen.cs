// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.DockedShips
// TypeDefIndex: 780
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.DockedShips
{
    public class DockedShipsScreen : EngineScreen
    {
        // ---- Fields ----
        public UnitContextButton UnitContextButton; // 0xB8
        public Text TitleText; // 0xC0
        public bool NavigateBackWhenUnitInvaild; // 0xC8
        public Button CargoTransferButton; // 0xD0
        public Button EnterShipButton; // 0xD8
        private UnitHangar hangar; // 0xE0
        public DockedShipItemList ItemList; // 0xE8
        public Button OrdersButton; // 0xF0
        public Button UndockButton; // 0xF8
        private bool isInvalidated; // 0x100

        // ---- Methods ----

        // RVA: 0x1E8AAD0 Offset: 0x1E8AAD0
        public UnitHangar get_Hangar()
        {
            return this.hangar;
        }

        // RVA: 0x1E8AAD8 Offset: 0x1E8AAD8
        public void set_Hangar(UnitHangar value)
        {
            if ((*(0x3B0A5AE) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E8AB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.hangar_DockedUnitsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5AE) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E8AB30:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0xE0);
                x21 = this.hangar;
                goto L_1E8AB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0xE0);
            x21 = this.hangar;
            L_1E8AB48:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E8AC58;
            this.hangar = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8AC6C;
            }
            MEM64(this.ItemList + 0xF8) = this.hangar;
            IL2CPP_WRITE_BARRIER((this.ItemList + 0xF8), this.hangar);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.hangar;
                goto L_1E8AB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.hangar;
            L_1E8AB94:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.hangar_DockedUnitsChanged()));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
                goto L_1E8ABEC;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
            if (x0 == 0) goto L_1E8AC6C;
            Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.hangar_DockedUnitsChanged()));
            if (x21 == 0) goto L_1E8AC6C;
            Pixelfactor.IP.Engine.UnitHangar.remove_DockedUnitsChanged(x21, x0);
            x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.hangar_DockedUnitsChanged()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
            L_1E8ABEC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1E8AC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1E8AC00:
            t3 = UnityEngine.Object.op_Implicit(x21);
            if ((t3 & 1) == 0) goto L_1E8AC58;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E8AC6C;
            Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler.ctor(x0, this, MEM64(x24));
            if (MEM64(x20) == 0) goto L_1E8AC6C;
            Pixelfactor.IP.Engine.UnitHangar.add_DockedUnitsChanged(MEM64(x20), x0); // tail call
            return;
            L_1E8AC58:
            return;
            L_1E8AC6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8AC70 Offset: 0x1E8AC70
        protected override void awake()
        {
            if ((*(0x3B0A5AF) & 1) != 0) {
                x19 = this;
                goto L_1E8ACF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.CargoTransferButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.EnterShipButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.OrdersButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.UndockButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A5AF) = 1;
            L_1E8ACF4:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.UndockButton == 0) goto L_1E8AEA4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.UndockButton_Activated()));
            if (MEM64(this.UndockButton + 0xF8) == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UndockButton + 0xF8), x0);
            if (this.EnterShipButton == 0) goto L_1E8AEA4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.EnterShipButton_Activated()));
            if (MEM64(this.EnterShipButton + 0xF8) == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EnterShipButton + 0xF8), x0);
            if (this.OrdersButton == 0) goto L_1E8AEA4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.OrdersButton_Activated()));
            if (MEM64(this.OrdersButton + 0xF8) == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrdersButton + 0xF8), x0);
            if (this.CargoTransferButton == 0) goto L_1E8AEA4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.CargoTransferButtonClick()));
            if (MEM64(this.CargoTransferButton + 0xF8) == 0) goto L_1E8AEA4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoTransferButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<UnitComponentHolder>));
            if (x0 == 0) goto L_1E8AEA4;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_1E8AEA4;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0);
            if (this.OrdersButton == 0) {
                x0 = this.OrdersButton;
                goto L_1E8AEA4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrdersButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8AEA4;
            }
            UnityEngine.GameObject.SetActive(t1, 1); // tail call
            return;
            L_1E8AEA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8AEA8 Offset: 0x1E8AEA8
        public bool ShouldShowCommsButton(UnitComponentHolder unit, out ICommsHandler commsHandler)
        {
            if ((*(0x3B0A5B0) & 1) != 0) {
                x19 = commsHandler;
                x2 = commsHandler;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E8AEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5B0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E8AEF0:
            MEM64(commsHandler) = 0;
            IL2CPP_WRITE_BARRIER(commsHandler, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E8AF10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E8AF10:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1E8AF60;
            if (unit == 0) {
                x0 = t1;
                goto L_1E8AF74;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x188);
                goto L_1E8AF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x20 = MEM64(unit + 0x188);
            L_1E8AF44:
            return Pixelfactor.IP.Engine.Comms.CommsHelper.TryGetCommsHandlerFromUnit(x20, commsHandler); // tail call
            L_1E8AF60:
            return 0;
            L_1E8AF74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8AF78 Offset: 0x1E8AF78
        protected override void refresh()
        {
            if ((*(0x3B0A5B1) & 1) != 0) {
                x19 = this;
                goto L_1E8AFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Docked Ships - " /* string literal */);
            *(0x3B0A5B1) = 1;
            L_1E8AFC8:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8B0E0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            if (this.ItemList == 0) {
                x0 = t2;
                goto L_1E8B0E0;
            }
            MEM64(this.ItemList + 0x100) = t2;
            IL2CPP_WRITE_BARRIER((this.ItemList + 0x100), t2);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B0E0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList);
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.RefreshSelectedItemButtons(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.hangar;
                goto L_1E8B040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.hangar;
            L_1E8B040:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E8B0D4;
            if (this.hangar == 0) {
                x0 = t3;
                goto L_1E8B0E0;
            }
            if (MEM64(this.hangar + 0x18) == 0) {
                x0 = t3;
                goto L_1E8B0E0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.TitleText;
                x20 = MEM64(MEM64(this.hangar + 0x18) + 0x188);
                x21 = &slot("Docked Ships - " /* string literal */);
                goto L_1E8B08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.TitleText;
            x20 = MEM64(MEM64(this.hangar + 0x18) + 0x188);
            x21 = &slot("Docked Ships - " /* string literal */);
            L_1E8B08C:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            t5 = System.String.Concat(MEM64(x21), t4);
            if (x19 == 0) {
                x0 = t5;
                goto L_1E8B0E0;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E8B0D4:
            return;
            L_1E8B0E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B148 Offset: 0x1E8B148
        protected override void onDestroy()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDestroy(this);
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.set_Hangar(this, 0); // tail call
            return;
        }

        // RVA: 0x1E8B168 Offset: 0x1E8B168
        public bool IsHangarValid()
        {
            if ((*(0x3B0A5B2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E8B19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5B2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E8B19C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.hangar;
                goto L_1E8B1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.hangar;
            L_1E8B1B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8B21C;
            if (this.hangar == 0) {
                x0 = t1;
                goto L_1E8B22C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.hangar + 0x18);
                goto L_1E8B1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.hangar + 0x18);
            L_1E8B1E0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E8B21C;
            if (this.hangar == 0) {
                x0 = t2;
                goto L_1E8B22C;
            }
            if (MEM64(this.hangar + 0x18) == 0) {
                x0 = t2;
                goto L_1E8B22C;
            }
            if (MEM64(MEM64(this.hangar + 0x18) + 0x188) == 0) {
                x0 = t2;
                goto L_1E8B22C;
            }
            x0 = (MEM8(MEM64(MEM64(this.hangar + 0x18) + 0x188) + 0x30) != 0 ? 1 : 0);
            goto L_1E8B220;
            L_1E8B21C:
            x0 = 0;
            L_1E8B220:
            return x0;
            L_1E8B22C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B230 Offset: 0x1E8B230
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.NavigateBackWhenInvalid(this);
            if ((t1 & 1) != 0) goto L_1E8B264;
            if (this.isInvalidated == 0) {
                x19 = this;
                goto L_1E8B26C;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            this.isInvalidated = 0;
            L_1E8B264:
            return;
            L_1E8B26C:
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.RefreshSelectedItemButtons(this); // tail call
            return;
        }

        // RVA: 0x1E8B278 Offset: 0x1E8B278
        private bool NavigateBackWhenInvalid()
        {
            if ((*(0x3B0A5B3) & 1) != 0) {
                x19 = this;
                goto L_1E8B2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Lost contact with target" /* string literal */);
            *(0x3B0A5B3) = 1;
            L_1E8B2B0:
            if (this.NavigateBackWhenUnitInvaild == 0) goto L_1E8B330;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E8B2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E8B2E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E8B330;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.hangar;
                goto L_1E8B310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.hangar;
            L_1E8B310:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_1E8B338;
            t4 = Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.IsHangarValid(this);
            if ((t4 & 1) == 0) goto L_1E8B338;
            L_1E8B330:
            x0 = 0;
            goto L_1E8B40C;
            L_1E8B338:
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E8B418;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t5);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_1E8B368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_1E8B368:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1E8B3FC;
            t8 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E8B418;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E8B418;
            }
            if (MEM8(t9 + 0x30) == 0) goto L_1E8B3FC;
            if (*(0x3B067FC) != 0) {
                x0 = t9;
                goto L_1E8B3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8B3C0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E8B418;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E8B418;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Lost contact with target" /* string literal */, 0, 0);
            L_1E8B3FC:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this);
            x0 = 1;
            L_1E8B40C:
            return x0;
            L_1E8B418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B41C Offset: 0x1E8B41C
        private void RefreshCargoTransferButton()
        {
            t1 = Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.CanDoCargoTransfer(this);
            if (this.CargoTransferButton == 0) {
                x0 = t1;
                goto L_1E8B440;
            }
            UnityEngine.UI.Selectable.set_interactable(this.CargoTransferButton, (t1 & 1)); // tail call
            return;
            L_1E8B440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B5A0 Offset: 0x1E8B5A0
        public Unit get_SelectedUnit()
        {
            if ((*(0x3B0A5B4) & 1) != 0) {
                x19 = this;
                goto L_1E8B5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            *(0x3B0A5B4) = 1;
            L_1E8B5D8:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B650;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
                goto L_1E8B610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            L_1E8B610:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1E8B644;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B650;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8B650;
            }
            x0 = MEM64(t3 + 0x188);
            L_1E8B644:
            return x0;
            L_1E8B650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B444 Offset: 0x1E8B444
        private bool CanDoCargoTransfer()
        {
            if ((*(0x3B0A5B5) & 1) != 0) {
                x19 = this;
                goto L_1E8B48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A5B5) = 1;
            L_1E8B48C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B59C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E8B4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E8B4C4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E8B588;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B59C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8B59C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x188);
                goto L_1E8B504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t3 + 0x188);
            L_1E8B504:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E8B588;
            t5 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E8B59C;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t5);
            if (this.ItemList == 0) {
                x0 = t6;
                goto L_1E8B59C;
            }
            t7 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E8B59C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t6;
                x20 = MEM64(t7 + 0x188);
                goto L_1E8B56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t6;
            x20 = MEM64(t7 + 0x188);
            L_1E8B56C:
            return Pixelfactor.IP.Engine.WorldHelper.CanTransferCargoToUnit(x19, x20); // tail call
            L_1E8B588:
            return 0;
            L_1E8B59C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B654 Offset: 0x1E8B654
        private void CargoTransferButtonClick()
        {
            if ((*(0x3B0A5B6) & 1) != 0) {
                x19 = this;
                goto L_1E8B680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            *(0x3B0A5B6) = 1;
            L_1E8B680:
            t1 = Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.CanDoCargoTransfer(this);
            if ((t1 & 1) == 0) goto L_1E8B720;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E8B6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8B6AC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E8B72C;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E8B72C;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t2);
            if (this.ItemList == 0) {
                x0 = t3;
                goto L_1E8B72C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E8B72C;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoTransferScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t3, MEM64(t4 + 0x188)); // tail call
            return;
            L_1E8B720:
            return;
            L_1E8B72C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B730 Offset: 0x1E8B730
        private void OrdersButton_Activated()
        {
            if ((*(0x3B0A5B7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E8B75C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            *(0x3B0A5B7) = 1;
            L_1E8B75C:
            if (*(0x3B067FC) != 0) goto L_1E8B77C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8B77C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E8B7CC;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B7CC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8B7CC;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x188)); // tail call
            return;
            L_1E8B7CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B7D0 Offset: 0x1E8B7D0
        private void ItemList_SelectedItemChanged(ScrollList<UnitComponentHolder> sender, UnitComponentHolder oldItem, UnitComponentHolder newItem)
        {
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.RefreshSelectedItemButtons(this); // tail call
            return;
        }

        // RVA: 0x1E8B7D4 Offset: 0x1E8B7D4
        private void RefreshEnterShipButton()
        {
            if ((*(0x3B0A5B8) & 1) != 0) {
                x20 = this;
                goto L_1E8B81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A5B8) = 1;
            L_1E8B81C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B8D8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.EnterShipButton;
                x21 = t1;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
                goto L_1E8B858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.EnterShipButton;
            x21 = t1;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            L_1E8B858:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E8B8B4;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B8D8;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8B8D8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x188);
                goto L_1E8B8A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = MEM64(t3 + 0x188);
            L_1E8B8A0:
            t4 = Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitFromCurrentUnit(x20);
            if (x19 != 0) {
                x0 = t4;
                goto L_1E8B8BC;
            }
            x0 = t4;
            goto L_1E8B8D8;
            L_1E8B8B4:
            if (x19 == 0) {
                x0 = 0;
                goto L_1E8B8D8;
            }
            x0 = 0;
            L_1E8B8BC:
            UnityEngine.UI.Selectable.set_interactable(x19, (x0 & 1)); // tail call
            return;
            L_1E8B8D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B8DC Offset: 0x1E8B8DC
        private void RefreshUndockButton()
        {
            t1 = Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.ShouldShowUndockButton(this);
            if (this.UndockButton == 0) {
                x0 = t1;
                goto L_1E8B900;
            }
            UnityEngine.UI.Selectable.set_interactable(this.UndockButton, (t1 & 1)); // tail call
            return;
            L_1E8B900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B904 Offset: 0x1E8B904
        private bool ShouldShowUndockButton()
        {
            if ((*(0x3B0A5B9) & 1) != 0) {
                x19 = this;
                goto L_1E8B93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            *(0x3B0A5B9) = 1;
            L_1E8B93C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8B9D8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
                goto L_1E8B974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            L_1E8B974:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E8B9C8;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (this.ItemList == 0) {
                x0 = t3;
                goto L_1E8B9D8;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E8B9D8;
            }
            return Pixelfactor.IP.UI.DockUI.CanUndockShip(t3, t4); // tail call
            L_1E8B9C8:
            return 0;
            L_1E8B9D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B9DC Offset: 0x1E8B9DC
        private void RefreshOrdersButton()
        {
            if ((*(0x3B0A5BA) & 1) != 0) {
                x20 = this;
                goto L_1E8BA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            *(0x3B0A5BA) = 1;
            L_1E8BA24:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8BAE0;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.OrdersButton;
                x21 = t1;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
                goto L_1E8BA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.OrdersButton;
            x21 = t1;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            L_1E8BA60:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E8BABC;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8BAE0;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8BAE0;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x188);
                goto L_1E8BAA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x20 = MEM64(t3 + 0x188);
            L_1E8BAA8:
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanShowOrdersForUnit(x20);
            if (x19 != 0) {
                x0 = t4;
                goto L_1E8BAC4;
            }
            x0 = t4;
            goto L_1E8BAE0;
            L_1E8BABC:
            if (x19 == 0) {
                x0 = 0;
                goto L_1E8BAE0;
            }
            x0 = 0;
            L_1E8BAC4:
            UnityEngine.UI.Selectable.set_interactable(x19, (x0 & 1)); // tail call
            return;
            L_1E8BAE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8BAE4 Offset: 0x1E8BAE4
        private void EnterShipButton_Activated()
        {
            if ((*(0x3B0A5BB) & 1) != 0) {
                x19 = this;
                goto L_1E8BB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            *(0x3B0A5BB) = 1;
            L_1E8BB10:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8BB98;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E8BB98;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E8BB98;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E8BB98;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = t2;
                goto L_1E8BB98;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(MEM64(t1 + 0x4B0) + 0x48), MEM64(t2 + 0x188));
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8BB98;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayChangeShipAudio(t3);
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E8BB98;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(t4, 0); // tail call
            return;
            L_1E8BB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8BB9C Offset: 0x1E8BB9C
        private void UndockButton_Activated()
        {
            if ((*(0x3B0A5BC) & 1) != 0) {
                x19 = this;
                goto L_1E8BBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_FirstSelectedItem()));
            *(0x3B0A5BC) = 1;
            L_1E8BBC8:
            t1 = Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.ShouldShowUndockButton(this);
            if ((t1 & 1) == 0) goto L_1E8BC44;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E8BC50;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t2, 0);
            t3 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (this.ItemList == 0) {
                x0 = t3;
                goto L_1E8BC50;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E8BC50;
            }
            if (MEM64(t4 + 0x188) == 0) {
                x0 = t4;
                goto L_1E8BC50;
            }
            if (t3 == 0) {
                x0 = t4;
                goto L_1E8BC50;
            }
            Pixelfactor.IP.UI.DockUI.UndockShip(t3, MEM64(MEM64(t4 + 0x188) + 0x88)); // tail call
            return;
            L_1E8BC44:
            return;
            L_1E8BC50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8B0E4 Offset: 0x1E8B0E4
        private void RefreshSelectedItemButtons()
        {
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.RefreshOrdersButton(this);
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.RefreshUndockButton(this);
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.RefreshEnterShipButton(this);
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.RefreshCargoTransferButton(this);
            t1 = Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.get_SelectedUnit(this);
            if (this.UnitContextButton == 0) {
                x0 = t1;
                goto L_1E8B144;
            }
            MEM64(this.UnitContextButton + 0x40) = t1;
            IL2CPP_WRITE_BARRIER((this.UnitContextButton + 0x40), t1);
            if (this.UnitContextButton == 0) {
                x0 = this.UnitContextButton;
                goto L_1E8B144;
            }
            Pixelfactor.IP.UI.UnitContextButton.Refresh(this.UnitContextButton); // tail call
            return;
            L_1E8B144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8BC54 Offset: 0x1E8BC54
        private void hangar_DockedUnitsChanged(UnitHangar sender, UnitHangarBay bay, UnitComponentHolder oldUnit, UnitComponentHolder newUnit)
        {
            this.isInvalidated = 1;
            return;
        }

        // RVA: 0x1E8BC60 Offset: 0x1E8BC60
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
