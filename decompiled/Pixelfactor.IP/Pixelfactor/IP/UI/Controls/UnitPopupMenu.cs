// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 937
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class UnitPopupMenu : MonoBehaviour
    {
        // ---- Fields ----
        public Button MoreButton; // 0x18
        public Button EnterButton; // 0x20
        public Button OrdersButton; // 0x28
        public Button ToggleWaypointButton; // 0x30
        public Button InfoButton; // 0x38
        public Button ViewCargoButton; // 0x40
        public Button CommsButton; // 0x48
        public Button ScanButton; // 0x50
        public Button OrderDockAtButton; // 0x58
        public Button OrderMoveToButton; // 0x60
        private PopupMenu popupMenu; // 0x68
        private Unit <Unit>k__BackingField; // 0x70

        // ---- Methods ----

        // RVA: 0x1EBD0A0 Offset: 0x1EBD0A0
        public Unit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1EBD0A8 Offset: 0x1EBD0A8
        public void set_Unit(Unit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1EBD0B0 Offset: 0x1EBD0B0
        private void Awake()
        {
            if ((*(0x3B0A7F8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
                goto L_1EBD18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.CommsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.EnterButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.InfoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.MoreButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.OrderDockAtButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.OrderFlyToButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.OrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.PopupMenu_Opening()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.ScanButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.ToggleWaypointButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.ViewCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A7F8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            L_1EBD18C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.popupMenu = t1;
            IL2CPP_WRITE_BARRIER((this + 0x68), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EBD4C8;
            Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.PopupMenu_Opening()));
            if (MEM64((this + 0x68)) == 0) goto L_1EBD4C8;
            Pixelfactor.IP.UI.Controls.PopupMenu.add_Opening(MEM64((this + 0x68)), x0);
            if (this.EnterButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.EnterButtonClick()));
            if (MEM64(this.EnterButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EnterButton + 0xF8), x0);
            if (this.ToggleWaypointButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.ToggleWaypointButtonClick()));
            if (MEM64(this.ToggleWaypointButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ToggleWaypointButton + 0xF8), x0);
            if (this.InfoButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.InfoButtonClick()));
            if (MEM64(this.InfoButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InfoButton + 0xF8), x0);
            if (this.ViewCargoButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.ViewCargoButtonClick()));
            if (MEM64(this.ViewCargoButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewCargoButton + 0xF8), x0);
            if (this.OrdersButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.OrdersButtonClick()));
            if (MEM64(this.OrdersButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrdersButton + 0xF8), x0);
            if (this.MoreButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.MoreButtonClick()));
            if (MEM64(this.MoreButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.MoreButton + 0xF8), x0);
            if (this.ScanButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.ScanButtonClick()));
            if (MEM64(this.ScanButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScanButton + 0xF8), x0);
            if (this.CommsButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.CommsButtonClick()));
            if (MEM64(this.CommsButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CommsButton + 0xF8), x0);
            if (this.OrderDockAtButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.OrderDockAtButtonClick()));
            if (MEM64(this.OrderDockAtButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrderDockAtButton + 0xF8), x0);
            if (this.OrderMoveToButton == 0) goto L_1EBD4C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.UnitPopupMenu.OrderFlyToButtonClick()));
            if (MEM64(this.OrderMoveToButton + 0xF8) == 0) goto L_1EBD4C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrderMoveToButton + 0xF8), x0); // tail call
            return;
            L_1EBD4C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD4CC Offset: 0x1EBD4CC
        private bool PopupMenu_Opening(PopupMenu sender)
        {
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshEnterUnitButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshToggleWaypointButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshInfoButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshViewCargoButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshOrdersButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshMoreButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshCommsButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshScanButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshOrderDockAtButtonEnabled(this);
            Pixelfactor.IP.UI.Controls.UnitPopupMenu.RefreshOrderMoveToButtonEnabled(this);
            return 1;
        }

        // RVA: 0x1EBD7CC Offset: 0x1EBD7CC
        private void RefreshOrderMoveToButtonEnabled()
        {
            if (this.OrderMoveToButton == 0) {
                x0 = this.OrderMoveToButton;
                goto L_1EBD810;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrderMoveToButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowOrderMoveToButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD810;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD694 Offset: 0x1EBD694
        private void RefreshMoreButtonEnabled()
        {
            if (this.MoreButton == 0) {
                x0 = this.MoreButton;
                goto L_1EBD6D8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.MoreButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowMoreButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD6D8;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD6D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD64C Offset: 0x1EBD64C
        private void RefreshOrdersButtonEnabled()
        {
            if (this.OrdersButton == 0) {
                x0 = this.OrdersButton;
                goto L_1EBD690;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrdersButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowOrdersButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD690;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD5BC Offset: 0x1EBD5BC
        private void RefreshInfoButtonEnabled()
        {
            if (this.InfoButton == 0) {
                x0 = this.InfoButton;
                goto L_1EBD600;
            }
            t1 = UnityEngine.Component.get_gameObject(this.InfoButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowInfoButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD600;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD604 Offset: 0x1EBD604
        private void RefreshViewCargoButtonEnabled()
        {
            if (this.ViewCargoButton == 0) {
                x0 = this.ViewCargoButton;
                goto L_1EBD648;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewCargoButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowViewCargoButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD648;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD574 Offset: 0x1EBD574
        private void RefreshToggleWaypointButtonEnabled()
        {
            if (this.ToggleWaypointButton == 0) {
                x0 = this.ToggleWaypointButton;
                goto L_1EBD5B8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ToggleWaypointButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowToggleWaypointButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD5B8;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD5B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD52C Offset: 0x1EBD52C
        private void RefreshEnterUnitButtonEnabled()
        {
            if (this.EnterButton == 0) {
                x0 = this.EnterButton;
                goto L_1EBD570;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EnterButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowEnterButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD570;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD6DC Offset: 0x1EBD6DC
        private void RefreshCommsButtonEnabled()
        {
            local_8 = 0;
            if (this.CommsButton == 0) {
                x0 = this.CommsButton;
                goto L_1EBD72C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.CommsButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowCommsButton(this, (sp + 8));
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD72C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            return;
            L_1EBD72C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD730 Offset: 0x1EBD730
        private void RefreshScanButtonEnabled()
        {
            local_8 = 0;
            if (this.ScanButton == 0) {
                x0 = this.ScanButton;
                goto L_1EBD780;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ScanButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowScanButton(this, (sp + 8));
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD780;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            return;
            L_1EBD780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD784 Offset: 0x1EBD784
        private void RefreshOrderDockAtButtonEnabled()
        {
            if (this.OrderDockAtButton == 0) {
                x0 = this.OrderDockAtButton;
                goto L_1EBD7C8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrderDockAtButton);
            t2 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowOrderDockAtButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EBD7C8;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_1EBD7C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBDAE0 Offset: 0x1EBDAE0
        private bool ShouldShowViewCargoButton()
        {
            if ((*(0x3B0A7F9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1EBDB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A7F9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EBDB14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBDB28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Unit>k__BackingField;
            L_1EBDB28:
            return Pixelfactor.IP.Engine.WorldHelper.CanPlayerViewCargo(x19); // tail call
        }

        // RVA: 0x1EBDDF0 Offset: 0x1EBDDF0
        private void OrdersButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowOrdersButton(this);
            if ((t1 & 1) == 0) goto L_1EBDE54;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1EBDE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBDE24:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBDE60;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Unit>k__BackingField); // tail call
            return;
            L_1EBDE54:
            return;
            L_1EBDE60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBDE64 Offset: 0x1EBDE64
        private void ViewCargoButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowViewCargoButton(this);
            if ((t1 & 1) == 0) goto L_1EBDEC8;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1EBDE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBDE98:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBDED4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Unit>k__BackingField); // tail call
            return;
            L_1EBDEC8:
            return;
            L_1EBDED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBDED8 Offset: 0x1EBDED8
        private void InfoButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowInfoButton(this);
            if ((t1 & 1) == 0) goto L_1EBDF3C;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1EBDF0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBDF0C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBDF48;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Unit>k__BackingField); // tail call
            return;
            L_1EBDF3C:
            return;
            L_1EBDF48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBDF4C Offset: 0x1EBDF4C
        private void ToggleWaypointButtonClick()
        {
            if ((*(0x3B0A7FA) & 1) != 0) {
                x19 = this;
                goto L_1EBDF78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A7FA) = 1;
            L_1EBDF78:
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowToggleWaypointButton(this);
            if ((t1 & 1) == 0) goto L_1EBDFF8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBDF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBDF9C:
            if (*(0x3B067FB) != 0) goto L_1EBDFBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBDFBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBDFD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBDFD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EBE004;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EBE004;
            }
            Pixelfactor.IP.Engine.GamePlayer.ToggleCustomWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), this.<Unit>k__BackingField); // tail call
            return;
            L_1EBDFF8:
            return;
            L_1EBE004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBDA28 Offset: 0x1EBDA28
        private bool ShouldShowOrdersButton()
        {
            if ((*(0x3B0A7FB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_1EBDA5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A7FB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_1EBDA5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBDA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Unit>k__BackingField;
            L_1EBDA70:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x19); // tail call
        }

        // RVA: 0x1EBE008 Offset: 0x1EBE008
        private void EnterButtonClick()
        {
            if ((*(0x3B0A7FC) & 1) != 0) {
                x19 = this;
                goto L_1EBE034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A7FC) = 1;
            L_1EBE034:
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowEnterButton(this);
            if ((t1 & 1) == 0) goto L_1EBE070;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBE05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = this.<Unit>k__BackingField;
            L_1EBE05C:
            Pixelfactor.IP.Engine.WorldHelper.EnterUnit(x19); // tail call
            return;
            L_1EBE070:
            return;
        }

        // RVA: 0x1EBDA84 Offset: 0x1EBDA84
        private bool ShouldShowInfoButton()
        {
            if ((*(0x3B0A7FD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1EBDAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A7FD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EBDAB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBDACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Unit>k__BackingField;
            L_1EBDACC:
            return Pixelfactor.IP.Engine.WorldHelper.CanShowUnitInfo(x19); // tail call
        }

        // RVA: 0x1EBDB3C Offset: 0x1EBDB3C
        private bool ShouldShowToggleWaypointButton()
        {
            if ((*(0x3B0A7FE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1EBDB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A7FE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EBDB70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBDB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Unit>k__BackingField;
            L_1EBDB84:
            return Pixelfactor.IP.Engine.WorldHelper.AllowToggleWaypoint(x19); // tail call
        }

        // RVA: 0x1EBDB98 Offset: 0x1EBDB98
        private bool ShouldShowEnterButton()
        {
            if ((*(0x3B0A7FF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBDBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A7FF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBDBD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Unit>k__BackingField;
                goto L_1EBDBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Unit>k__BackingField;
            L_1EBDBEC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBDC30;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBDC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = this.<Unit>k__BackingField;
            L_1EBDC1C:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitFromCurrentUnit(x19); // tail call
            L_1EBDC30:
            return 0;
        }

        // RVA: 0x1EBD9CC Offset: 0x1EBD9CC
        private bool ShouldShowMoreButton()
        {
            if ((*(0x3B0A800) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1EBDA00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A800) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EBDA00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBDA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Unit>k__BackingField;
            L_1EBDA14:
            return Pixelfactor.IP.Engine.WorldHelper.CanShowUnitContext(x19); // tail call
        }

        // RVA: 0x1EBDC40 Offset: 0x1EBDC40
        public bool ShouldShowCommsButton(out ICommsHandler commsHandler)
        {
            if ((*(0x3B0A801) & 1) != 0) {
                x1 = commsHandler;
                x19 = commsHandler;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1EBDC7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A801) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EBDC7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<Unit>k__BackingField;
                goto L_1EBDC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<Unit>k__BackingField;
            L_1EBDC90:
            return Pixelfactor.IP.Engine.WorldHelper.ShouldShowCommsButton(x20, commsHandler); // tail call
        }

        // RVA: 0x1EBDCAC Offset: 0x1EBDCAC
        public bool ShouldShowScanButton(out Unit scanner)
        {
            if ((*(0x3B0A802) & 1) != 0) {
                x1 = scanner;
                x19 = scanner;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1EBDCE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A802) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EBDCE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<Unit>k__BackingField;
                goto L_1EBDCFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<Unit>k__BackingField;
            L_1EBDCFC:
            return Pixelfactor.IP.Engine.WorldHelper.CanPlayerScanUnit(x20, scanner); // tail call
        }

        // RVA: 0x1EBDD18 Offset: 0x1EBDD18
        private bool ShouldShowOrderDockAtButton()
        {
            if ((*(0x3B0A803) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBDD58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A803) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBDD58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EBDD68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EBDD68:
            if (*(0x3B067FB) != 0) goto L_1EBDD88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBDD88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBDD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBDD9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBDDEC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                x20 = t1;
                goto L_1EBDDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = this.<Unit>k__BackingField;
            x20 = t1;
            L_1EBDDD4:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x20, x19); // tail call
            L_1EBDDEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD814 Offset: 0x1EBD814
        private bool ShouldShowOrderMoveToButton()
        {
            if ((*(0x3B0A804) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBD864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A804) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBD864:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EBD874;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EBD874:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EBD894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EBD894:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EBD8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EBD8A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBD9C8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_1EBD8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_1EBD8DC:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x20);
            if ((t2 & 1) == 0) goto L_1EBD9B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.<Unit>k__BackingField;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1EBD908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.<Unit>k__BackingField;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EBD908:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EBD9B4;
            if (this.<Unit>k__BackingField == 0) {
                x0 = t3;
                goto L_1EBD9C8;
            }
            if (MEM8(this.<Unit>k__BackingField + 0x30) == 0) goto L_1EBD9B4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                goto L_1EBD93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.<Unit>k__BackingField;
            L_1EBD93C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EBD958;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EBD958:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EBD96C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EBD96C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBD9C8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_1EBD998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_1EBD998:
            return UnityEngine.Object.op_Inequality(x19, x20); // tail call
            L_1EBD9B4:
            return 0;
            L_1EBD9C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBE07C Offset: 0x1EBE07C
        private void MoreButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowMoreButton(this);
            if ((t1 & 1) == 0) goto L_1EBE0E0;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1EBE0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBE0B0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBE0EC;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitContextMenuScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Unit>k__BackingField); // tail call
            return;
            L_1EBE0E0:
            return;
            L_1EBE0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBE0F0 Offset: 0x1EBE0F0
        private void ScanButtonClick()
        {
            if ((*(0x3B0A805) & 1) != 0) {
                x19 = this;
                goto L_1EBE120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A805) = 1;
            L_1EBE120:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowScanButton(this, (sp + 8));
            if ((t1 & 1) == 0) goto L_1EBE1E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBE14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBE14C:
            if (*(0x3B067FB) != 0) goto L_1EBE16C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBE16C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBE180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBE180:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBE1F4;
            }
            Pixelfactor.IP.Engine.EngineASX.OnUnitScanned(MEM64(MEM64(x0 + 0xB8) + 0x10), this.<Unit>k__BackingField, 0);
            if (*(0x3B067FC) != 0) goto L_1EBE1BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBE1BC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBE1F4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowShipScanScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Unit>k__BackingField);
            L_1EBE1E4:
            return;
            L_1EBE1F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBE1F8 Offset: 0x1EBE1F8
        private void CommsButtonClick()
        {
            if ((*(0x3B0A806) & 1) != 0) {
                x19 = this;
                goto L_1EBE234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A806) = 1;
            L_1EBE234:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowCommsButton(this, (sp + 8));
            if ((t1 & 1) == 0) goto L_1EBE2DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBE264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBE264:
            if (*(0x3B067FB) != 0) goto L_1EBE284;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBE284:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBE298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBE298:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBE2EC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x20 = t2;
                goto L_1EBE2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x20 = t2;
            L_1EBE2CC:
            Pixelfactor.IP.Engine.Comms.CommsHelper.OpenCommsWithHandler(this, x20);
            L_1EBE2DC:
            return;
            L_1EBE2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBE2F0 Offset: 0x1EBE2F0
        private void OrderDockAtButtonClick()
        {
            if ((*(0x3B0A807) & 1) != 0) {
                x19 = this;
                goto L_1EBE350;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            IL2CPP_RUNTIME_CLASS_INIT("Docking permission denied" /* string literal */);
            *(0x3B0A807) = 1;
            L_1EBE350:
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowOrderDockAtButton(this);
            if ((t1 & 1) == 0) goto L_1EBE570;
            if (this.<Unit>k__BackingField == 0) {
                x0 = t1;
                goto L_1EBE5EC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(this.<Unit>k__BackingField + 0xA8);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBE380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(this.<Unit>k__BackingField + 0xA8);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBE380:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1EBE3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1EBE3A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EBE3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EBE3B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBE5EC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                goto L_1EBE3E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            L_1EBE3E8:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1EBE478;
            if (this.<Unit>k__BackingField == 0) {
                x0 = t3;
                goto L_1EBE5EC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.<Unit>k__BackingField;
                x21 = MEM64(this.<Unit>k__BackingField + 0xA8);
                goto L_1EBE418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.<Unit>k__BackingField;
            x21 = MEM64(this.<Unit>k__BackingField + 0xA8);
            L_1EBE418:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EBE434;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EBE434:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EBE448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EBE448:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBE5EC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t4;
                goto L_1EBE5EC;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(x21, x20, t4);
            if ((t5 & 1) == 0) goto L_1EBE580;
            L_1EBE478:
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.Unit[]));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_1EBE4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            L_1EBE4A4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EBE4C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EBE4C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EBE4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EBE4D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBE5EC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t6;
                goto L_1EBE5EC;
            }
            if (t6 == 0) {
                x0 = t6;
                x21 = t6;
                goto L_1EBE508;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1EBE5F4;
            x21 = t6;
            L_1EBE508:
            if (MEM32(x20 + 0x18) == 0) goto L_1EBE5F0;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            t7 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromUnits(x20);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = this.<Unit>k__BackingField;
                x20 = t7;
                goto L_1EBE550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = this.<Unit>k__BackingField;
            x20 = t7;
            L_1EBE550:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderDockAtTarget(x20, x19, 0); // tail call
            return;
            L_1EBE570:
            return;
            L_1EBE580:
            if (*(0x3B067FC) != 0) goto L_1EBE5A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBE5A0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EBE5EC;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Docking permission denied" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_1EBE5EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBE5F0:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EBE5F4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EBE600 Offset: 0x1EBE600
        private void OrderFlyToButtonClick()
        {
            if ((*(0x3B0A808) & 1) != 0) {
                x19 = this;
                goto L_1EBE648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            *(0x3B0A808) = 1;
            L_1EBE648:
            t1 = Pixelfactor.IP.UI.Controls.UnitPopupMenu.ShouldShowOrderMoveToButton(this);
            if ((t1 & 1) == 0) goto L_1EBE768;
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.Unit[]));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBE688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBE688:
            if (*(0x3B067FB) != 0) goto L_1EBE6A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBE6A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EBE6BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EBE6BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBE778;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t2;
                goto L_1EBE778;
            }
            if (t2 == 0) {
                x0 = t2;
                x21 = t2;
                goto L_1EBE6F0;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_1EBE780;
            x21 = t2;
            L_1EBE6F0:
            if (MEM32(x20 + 0x18) == 0) goto L_1EBE77C;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            t3 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromUnits(x20);
            t4 = Pixelfactor.IP.Engine.SectorTarget.FromUnit(this.<Unit>k__BackingField);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t3;
                x20 = t4;
                goto L_1EBE748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t3;
            x20 = t4;
            L_1EBE748:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(x19, x20, 0); // tail call
            return;
            L_1EBE768:
            return;
            L_1EBE778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBE77C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EBE780:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EBE78C Offset: 0x1EBE78C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
