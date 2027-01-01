// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTransfer
// TypeDefIndex: 811
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTransfer
{
    public class CargoTransferScreen : EngineScreen
    {
        // ---- Fields ----
        public CargoTransferUnitController LeftTransferController; // 0xB8
        public CargoTransferUnitController RightTransferController; // 0xC0
        public CanvasGroup TransferRightButtonsRoot; // 0xC8
        public CanvasGroup TransferLeftButtonsRoot; // 0xD0
        public Button TransferButton; // 0xD8
        public Button ClearTransferButton; // 0xE0
        private CargoTransferData currentItem; // 0xE8
        private float leftSideLastCargoBayChangedTime; // 0xF0
        private float rightSideLastCargoBayChangedTime; // 0xF4
        public bool NavigateBackWhenUnitInvaild; // 0xF8

        // ---- Methods ----

        // RVA: 0x1E99618 Offset: 0x1E99618
        public void AddToTransfer(int count)
        {
            if (count == 0) goto L_1E9964C;
            if (this.currentItem == 0) goto L_1E9964C;
            MEM32(this.currentItem + 0x10) = (MEM32(this.currentItem + 0x10) + count);
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.ClampTransferQuantity(this);
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.RefreshTransferDisplay(this); // tail call
            return;
            L_1E9964C:
            return;
        }

        // RVA: 0x1E996BC Offset: 0x1E996BC
        private void ClampTransferQuantity()
        {
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E99758;
            }
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.LeftTransferController);
            if (this.currentItem == 0) {
                x0 = t1;
                goto L_1E99758;
            }
            if (MEM64(this.currentItem + 0x18) == 0) {
                x0 = t1;
                goto L_1E99758;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1E99758;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t1, MEM64(MEM64(this.currentItem + 0x18) + 0x10));
            if (this.RightTransferController == 0) {
                x0 = t2;
                goto L_1E99758;
            }
            t3 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.RightTransferController);
            if (this.currentItem == 0) {
                x0 = t3;
                goto L_1E99758;
            }
            if (MEM64(this.currentItem + 0x18) == 0) {
                x0 = t3;
                goto L_1E99758;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1E99758;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t3, MEM64(MEM64(this.currentItem + 0x18) + 0x10));
            if (this.currentItem == 0) {
                x0 = t4;
                goto L_1E99758;
            }
            MEM32(this.currentItem + 0x10) = (MEM32(this.currentItem + 0x10) >= (-t4) ? (MEM32(this.currentItem + 0x10) > t2 ? t2 : MEM32(this.currentItem + 0x10)) : -t4);
            return;
            L_1E99758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E99814 Offset: 0x1E99814
        protected override void awake()
        {
            if ((*(0x3B0A659) & 1) != 0) {
                x19 = this;
                goto L_1E9988C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.ClearTransferButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.LeftController_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.RightController_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.TransferButtonOnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A659) = 1;
            L_1E9988C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.LeftTransferController == 0) goto L_1E999DC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            if (x0 == 0) goto L_1E999DC;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.LeftController_SelectedItemChanged()));
            if (MEM64(this.LeftTransferController + 0x28) == 0) goto L_1E999DC;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(MEM64(this.LeftTransferController + 0x28), x0);
            if (this.RightTransferController == 0) goto L_1E999DC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            if (x0 == 0) goto L_1E999DC;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.RightController_SelectedItemChanged()));
            if (MEM64(this.RightTransferController + 0x28) == 0) goto L_1E999DC;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(MEM64(this.RightTransferController + 0x28), x0);
            if (this.TransferButton == 0) goto L_1E999DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E999DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.TransferButtonOnClick()));
            if (MEM64(this.TransferButton + 0xF8) == 0) goto L_1E999DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TransferButton + 0xF8), x0);
            if (this.ClearTransferButton == 0) goto L_1E999DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E999DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.ClearTransferButtonClick()));
            if (MEM64(this.ClearTransferButton + 0xF8) == 0) goto L_1E999DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearTransferButton + 0xF8), x0); // tail call
            return;
            L_1E999DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E999E0 Offset: 0x1E999E0
        protected override void refresh()
        {
            if ((*(0x3B0A65A) & 1) != 0) {
                x19 = this;
                goto L_1E99A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A65A) = 1;
            L_1E99A0C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E99AEC;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.Refresh(this.LeftTransferController, 0);
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E99AEC;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.Refresh(this.RightTransferController, 0);
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E99AEC;
            }
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.LeftTransferController);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E99A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E99A64:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E99A90;
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E99AEC;
            }
            t3 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.LeftTransferController);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E99AEC;
            }
            this.leftSideLastCargoBayChangedTime = MEM32(t3 + 0x18);
            L_1E99A90:
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E99AEC;
            }
            t4 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.RightTransferController);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_1E99AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_1E99AB4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1E99AE0;
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E99AEC;
            }
            t6 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.RightTransferController);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E99AEC;
            }
            this.rightSideLastCargoBayChangedTime = MEM32(t6 + 0x18);
            L_1E99AE0:
            return;
            L_1E99AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E99C64 Offset: 0x1E99C64
        protected override void update()
        {
            if ((*(0x3B0A65B) & 1) != 0) {
                x19 = this;
                goto L_1E99CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Too far from target" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo transfer target lost" /* string literal */);
            *(0x3B0A65B) = 1;
            L_1E99CA8:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t1 & 1) == 0) goto L_1E99FD0;
            t2 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.TooFarFromTarget(this);
            if ((t2 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E99D84;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E99D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E99D00:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E99D84;
            if (*(0x3B067FC) != 0) {
                x0 = t4;
                goto L_1E99D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E99D34:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E99FDC;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E99FDC;
            }
            x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
            x8 = &slot("Too far from target" /* string literal */);
            L_1E99D5C:
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(x0, MEM64(x8), 0, 0);
            L_1E99D70:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_1E99D84:
            if (this.NavigateBackWhenUnitInvaild == 0) goto L_1E99E88;
            t5 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.UnitsInvalid(this);
            if ((t5 & 1) == 0) goto L_1E99E88;
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_1E99DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_1E99DC0:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1E99E88;
            t8 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E99FDC;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t8);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t9;
                goto L_1E99E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t9;
            L_1E99E04:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_1E99D70;
            t11 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E99FDC;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t11);
            if (t12 == 0) {
                x0 = t12;
                goto L_1E99FDC;
            }
            if (MEM8(t12 + 0x30) == 0) goto L_1E99D70;
            if (*(0x3B067FC) != 0) {
                x0 = t12;
                goto L_1E99E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E99E5C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E99FDC;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E99FDC;
            }
            x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
            x8 = &slot("Cargo transfer target lost" /* string literal */);
            goto L_1E99D5C;
            L_1E99E88:
            if (this.currentItem == 0) {
                x0 = this.ClearTransferButton;
                goto L_1E99EA4;
            }
            if (this.ClearTransferButton != 0) {
                x0 = this.ClearTransferButton;
                x1 = (MEM32(this.currentItem + 0x10) != 0 ? 1 : 0);
                goto L_1E99EAC;
            }
            x0 = this.ClearTransferButton;
            x1 = (MEM32(this.currentItem + 0x10) != 0 ? 1 : 0);
            goto L_1E99FDC;
            L_1E99EA4:
            if (x0 == 0) {
                x1 = 0;
                goto L_1E99FDC;
            }
            x1 = 0;
            L_1E99EAC:
            UnityEngine.UI.Selectable.set_interactable(x0, x1);
            t13 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.CanDoTransfer(this);
            if (this.TransferButton == 0) {
                x0 = t13;
                goto L_1E99FDC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.TransferButton, (t13 & 1));
            if (this.TransferLeftButtonsRoot == 0) {
                x0 = this.TransferLeftButtonsRoot;
                goto L_1E99FDC;
            }
            UnityEngine.CanvasGroup.set_interactable(this.TransferLeftButtonsRoot, (this.currentItem != 0 ? 1 : 0));
            if (this.TransferRightButtonsRoot == 0) {
                x0 = this.TransferRightButtonsRoot;
                goto L_1E99FDC;
            }
            UnityEngine.CanvasGroup.set_interactable(this.TransferRightButtonsRoot, (this.currentItem != 0 ? 1 : 0));
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E99FDC;
            }
            t14 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.LeftTransferController);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t14;
                goto L_1E99F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t14;
            L_1E99F30:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) goto L_1E99FD0;
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E99FDC;
            }
            t16 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.RightTransferController);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t16;
                goto L_1E99F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t16;
            L_1E99F68:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) goto L_1E99FD0;
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E99FDC;
            }
            t18 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.LeftTransferController);
            if (t18 == 0) {
                x0 = t18;
                goto L_1E99FDC;
            }
            if (MEM32(t18 + 0x18) > this.leftSideLastCargoBayChangedTime) goto L_1E99FBC;
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E99FDC;
            }
            t19 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this.RightTransferController);
            if (t19 == 0) {
                x0 = t19;
                goto L_1E99FDC;
            }
            if (MEM32(t19 + 0x18) <= this.rightSideLastCargoBayChangedTime) goto L_1E99FD0;
            L_1E99FBC:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E99FD0:
            return;
            L_1E99FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A1AC Offset: 0x1E9A1AC
        private bool UnitsInvalid()
        {
            if ((*(0x3B0A65C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9A1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A65C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9A1E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.LeftTransferController;
                goto L_1E9A1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.LeftTransferController;
            L_1E9A1F4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1E9A248;
            if (this.LeftTransferController == 0) {
                x0 = t1;
                goto L_1E9A278;
            }
            if (MEM64(this.LeftTransferController + 0x18) == 0) {
                x0 = t1;
                goto L_1E9A278;
            }
            if (MEM8(MEM64(this.LeftTransferController + 0x18) + 0x30) == 0) goto L_1E9A248;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.RightTransferController;
                goto L_1E9A234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.RightTransferController;
            L_1E9A234:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E9A258;
            }
            L_1E9A248:
            x0 = 1;
            L_1E9A24C:
            return x0;
            L_1E9A258:
            if (this.RightTransferController == 0) goto L_1E9A278;
            if (MEM64(this.RightTransferController + 0x18) == 0) goto L_1E9A278;
            x0 = (MEM8(MEM64(this.RightTransferController + 0x18) + 0x30) == 0 ? 1 : 0);
            goto L_1E9A24C;
            L_1E9A278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E99FE0 Offset: 0x1E99FE0
        private bool TooFarFromTarget()
        {
            if ((*(0x3B0A65D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E9A018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A65D) = 1;
            L_1E9A018:
            if (this.LeftTransferController == 0) goto L_1E9A1A8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.LeftTransferController + 0x18);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9A03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.LeftTransferController + 0x18);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9A03C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9A0A4;
            if (this.RightTransferController == 0) {
                x0 = t1;
                goto L_1E9A1A8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.RightTransferController + 0x18);
                goto L_1E9A06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.RightTransferController + 0x18);
            L_1E9A06C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9A0A4;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E9A1A8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E9A1A8;
            }
            if (MEM8(t4 + 0x299) == 0) {
                x0 = t4;
                goto L_1E9A0C0;
            }
            L_1E9A0A4:
            x0 = 0;
            L_1E9A0A8:
            return x0;
            L_1E9A0C0:
            if (this.LeftTransferController == 0) goto L_1E9A1A8;
            if (MEM64(this.LeftTransferController + 0x18) == 0) {
                x0 = MEM64(this.LeftTransferController + 0x18);
                goto L_1E9A1A8;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(this.LeftTransferController + 0x18));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E9A1A8;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (this.RightTransferController == 0) {
                x0 = t6;
                goto L_1E9A1A8;
            }
            if (MEM64(this.RightTransferController + 0x18) == 0) {
                x0 = MEM64(this.RightTransferController + 0x18);
                goto L_1E9A1A8;
            }
            t7 = UnityEngine.Component.get_transform(MEM64(this.RightTransferController + 0x18));
            if (t7 == 0) {
                x0 = t7;
                goto L_1E9A1A8;
            }
            UnityEngine.Transform.get_position(t7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1E9A140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1E9A140:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1E9A158;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1E9A158:
            t8 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E9A1A8;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E9A1A8;
            }
            x0 = (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) > MEM32(t9 + 0x2A8) ? 1 : 0);
            goto L_1E9A0A8;
            L_1E9A1A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A27C Offset: 0x1E9A27C
        private bool CanDoTransfer()
        {
            if (this.currentItem == 0) goto L_1E9A2B8;
            if (MEM64(this.currentItem + 0x18) == 0) goto L_1E9A2B8;
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                x1 = this.currentItem;
                goto L_1E9A2C4;
            }
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.CanDoTransfer(this.LeftTransferController, this.currentItem);
            if ((t1 & 1) == 0) goto L_1E9A2B8;
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E9A2C4;
            }
            return Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.CanDoTransfer(this.RightTransferController, this.currentItem); // tail call
            L_1E9A2B8:
            return 0;
            L_1E9A2C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A39C Offset: 0x1E9A39C
        private void ClearTransferButtonClick()
        {
            if (this.currentItem == 0) {
                x19 = this;
                goto L_1E9A3B8;
            }
            MEM64((this + 0xE8)) = 0;
            IL2CPP_WRITE_BARRIER((this + 0xE8), 0);
            L_1E9A3B8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E9A3E0 Offset: 0x1E9A3E0
        private void TransferButtonOnClick()
        {
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.CanDoTransfer(this);
            if ((t1 & 1) == 0) goto L_1E9A3FC;
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.DoTransfer(this); // tail call
            return;
            L_1E9A3FC:
            return;
        }

        // RVA: 0x1E9A404 Offset: 0x1E9A404
        private void DoTransfer()
        {
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E9A43C;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.DoTransfer(this.LeftTransferController, this.currentItem);
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E9A43C;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.DoTransfer(this.RightTransferController, this.currentItem);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E9A43C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A500 Offset: 0x1E9A500
        private void RightController_SelectedItemChanged(ScrollList<CargoBayItem> sender, CargoBayItem oldItem, CargoBayItem newItem)
        {
            if ((*(0x3B0A65E) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = oldItem;
                x20 = sender;
                x3 = newItem;
                goto L_1E9A548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferData));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.set_FirstSelectedItem()));
            *(0x3B0A65E) = 1;
            L_1E9A548:
            if (sender == 0) goto L_1E9A648;
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(sender);
            if (t1 == 0) {
                x0 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_1E9A5F0;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(sender);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferData));
            if (x0 == 0) goto L_1E9A648;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            MEM32(x0 + 0x10) = 0;
            if (this.currentItem == x0) {
                x0 = (this + 0xE8);
                goto L_1E9A5C8;
            }
            MEM64((this + 0xE8)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0xE8), x0);
            L_1E9A5C8:
            if (this.LeftTransferController == 0) goto L_1E9A648;
            if (MEM64(this.LeftTransferController + 0x28) == 0) {
                x0 = MEM64(this.LeftTransferController + 0x28);
                goto L_1E9A648;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(MEM64(this.LeftTransferController + 0x28), 0);
            goto L_1E9A638;
            L_1E9A5F0:
            if (this.LeftTransferController == 0) goto L_1E9A648;
            if (MEM64(this.LeftTransferController + 0x28) == 0) {
                x0 = MEM64(this.LeftTransferController + 0x28);
                goto L_1E9A648;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(MEM64(this.LeftTransferController + 0x28));
            if (t3 != 0) goto L_1E9A638;
            if (this.RightTransferController == 0) {
                x0 = t3;
                goto L_1E9A648;
            }
            if (MEM64(this.RightTransferController + 0x28) == 0) {
                x0 = MEM64(this.RightTransferController + 0x28);
                goto L_1E9A648;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(MEM64(this.RightTransferController + 0x28));
            if (t4 != 0) goto L_1E9A638;
            this.currentItem = 0;
            IL2CPP_WRITE_BARRIER((this + 0xE8), 0);
            L_1E9A638:
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.RefreshTransferDisplay(this); // tail call
            return;
            L_1E9A648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A64C Offset: 0x1E9A64C
        private void LeftController_SelectedItemChanged(ScrollList<CargoBayItem> sender, CargoBayItem oldItem, CargoBayItem newItem)
        {
            if ((*(0x3B0A65F) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = oldItem;
                x20 = sender;
                x3 = newItem;
                goto L_1E9A694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferData));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.set_FirstSelectedItem()));
            *(0x3B0A65F) = 1;
            L_1E9A694:
            if (sender == 0) goto L_1E9A794;
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(sender);
            if (t1 == 0) {
                x0 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_1E9A73C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(sender);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferData));
            if (x0 == 0) goto L_1E9A794;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            MEM32(x0 + 0x10) = 0;
            if (this.currentItem == x0) {
                x0 = (this + 0xE8);
                goto L_1E9A714;
            }
            MEM64((this + 0xE8)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0xE8), x0);
            L_1E9A714:
            if (this.RightTransferController == 0) goto L_1E9A794;
            if (MEM64(this.RightTransferController + 0x28) == 0) {
                x0 = MEM64(this.RightTransferController + 0x28);
                goto L_1E9A794;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(MEM64(this.RightTransferController + 0x28), 0);
            goto L_1E9A784;
            L_1E9A73C:
            if (this.LeftTransferController == 0) goto L_1E9A794;
            if (MEM64(this.LeftTransferController + 0x28) == 0) {
                x0 = MEM64(this.LeftTransferController + 0x28);
                goto L_1E9A794;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(MEM64(this.LeftTransferController + 0x28));
            if (t3 != 0) goto L_1E9A784;
            if (this.RightTransferController == 0) {
                x0 = t3;
                goto L_1E9A794;
            }
            if (MEM64(this.RightTransferController + 0x28) == 0) {
                x0 = MEM64(this.RightTransferController + 0x28);
                goto L_1E9A794;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(MEM64(this.RightTransferController + 0x28));
            if (t4 != 0) goto L_1E9A784;
            this.currentItem = 0;
            IL2CPP_WRITE_BARRIER((this + 0xE8), 0);
            L_1E9A784:
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.RefreshTransferDisplay(this); // tail call
            return;
            L_1E9A794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9975C Offset: 0x1E9975C
        private void RefreshTransferDisplay()
        {
            if (this.LeftTransferController == 0) {
                x0 = this.LeftTransferController;
                goto L_1E99788;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.RefreshTransferDisplay(this.LeftTransferController, this.currentItem);
            if (this.RightTransferController == 0) {
                x0 = this.RightTransferController;
                goto L_1E99788;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.RefreshTransferDisplay(this.RightTransferController, this.currentItem); // tail call
            return;
            L_1E99788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A8AC Offset: 0x1E9A8AC
        public CargoTransferData get_CurrentItem()
        {
            return this.currentItem;
        }

        // RVA: 0x1E9A3C8 Offset: 0x1E9A3C8
        public void set_CurrentItem(CargoTransferData value)
        {
            if (this.currentItem == value) goto L_1E9A3DC;
            MEM64((this + 0xE8)) = value;
            IL2CPP_WRITE_BARRIER((this + 0xE8), value); // tail call
            return;
            L_1E9A3DC:
            return;
        }

        // RVA: 0x1E9A8B4 Offset: 0x1E9A8B4
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
