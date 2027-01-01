// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Property
// TypeDefIndex: 549
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Property
{
    public class PropertyUnitPopupMenu : MonoBehaviour
    {
        // ---- Fields ----
        public UnitContextButton UnitContextButton; // 0x18
        public PropertyScreen PropertyScreen; // 0x20
        public Button EnterButton; // 0x28
        public Button AssignToFleetButton; // 0x30
        public Button RemoveFromFleetButton; // 0x38
        public Button NewOrderButton; // 0x40
        public Button OrdersButton; // 0x48
        public Button ClearOrdersButton; // 0x50
        public Button ToggleWaypointButton; // 0x58
        public Button InfoButton; // 0x60
        public Button ViewButton; // 0x68
        public Button ViewCargoButton; // 0x70
        private PopupMenu popupMenu; // 0x78

        // ---- Methods ----

        // RVA: 0x21C631C Offset: 0x21C631C
        public PlayerPropertyList get_PropertyList()
        {
            if (this.PropertyScreen == 0) {
                x0 = this;
                goto L_21C6334;
            }
            return MEM64(this.PropertyScreen + 0x130);
            L_21C6334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6338 Offset: 0x21C6338
        private void Awake()
        {
            if ((*(0x3B0C3FF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
                goto L_21C6414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.AssignToFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ClearOrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.EnterButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.InfoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.NewOrderButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.OrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.PopupMenu_Opening()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RemoveFromFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ToggleWaypointButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ViewButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ViewCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3FF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            L_21C6414:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.popupMenu = t1;
            IL2CPP_WRITE_BARRIER((this + 0x78), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21C6758;
            Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.PopupMenu_Opening()));
            if (MEM64((this + 0x78)) == 0) goto L_21C6758;
            Pixelfactor.IP.UI.Controls.PopupMenu.add_Opening(MEM64((this + 0x78)), x0);
            if (this.AssignToFleetButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.AssignToFleetButtonClick()));
            if (MEM64(this.AssignToFleetButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AssignToFleetButton + 0xF8), x0);
            if (this.RemoveFromFleetButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RemoveFromFleetButtonClick()));
            if (MEM64(this.RemoveFromFleetButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveFromFleetButton + 0xF8), x0);
            if (this.NewOrderButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.NewOrderButtonClick()));
            if (MEM64(this.NewOrderButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NewOrderButton + 0xF8), x0);
            if (this.ClearOrdersButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ClearOrdersButtonClick()));
            if (MEM64(this.ClearOrdersButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearOrdersButton + 0xF8), x0);
            if (this.EnterButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.EnterButtonClick()));
            if (MEM64(this.EnterButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EnterButton + 0xF8), x0);
            if (this.ToggleWaypointButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ToggleWaypointButtonClick()));
            if (MEM64(this.ToggleWaypointButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ToggleWaypointButton + 0xF8), x0);
            if (this.InfoButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.InfoButtonClick()));
            if (MEM64(this.InfoButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InfoButton + 0xF8), x0);
            if (this.ViewButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ViewButtonClick()));
            if (MEM64(this.ViewButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewButton + 0xF8), x0);
            if (this.ViewCargoButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ViewCargoButtonClick()));
            if (MEM64(this.ViewCargoButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewCargoButton + 0xF8), x0);
            if (this.OrdersButton == 0) goto L_21C6758;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C6758;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.OrdersButtonClick()));
            if (MEM64(this.OrdersButton + 0xF8) == 0) goto L_21C6758;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrdersButton + 0xF8), x0); // tail call
            return;
            L_21C6758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C675C Offset: 0x21C675C
        private bool PopupMenu_Opening(PopupMenu sender)
        {
            if ((*(0x3B0C400) & 1) != 0) {
                x1 = sender;
                x19 = this;
                goto L_21C6788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0C400) = 1;
            L_21C6788:
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshClearOrdersButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshNewOrderButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshAssignToFleetButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshRemoveFromFleetButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshEnterUnitButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshToggleWaypointButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshInfoButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshViewButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshViewCargoButtonEnabled(this);
            Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.RefreshOrdersButtonEnabled(this);
            if (this.PropertyScreen == 0) goto L_21C6820;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C6820;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (this.UnitContextButton == 0) {
                x0 = t1;
                goto L_21C6820;
            }
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(this.UnitContextButton, t1);
            return 1;
            L_21C6820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6AAC Offset: 0x21C6AAC
        private void RefreshOrdersButtonEnabled()
        {
            if (this.OrdersButton == 0) {
                x0 = this.OrdersButton;
                goto L_21C6AF0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrdersButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowOrdersButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6AF0;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C6AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C69D4 Offset: 0x21C69D4
        private void RefreshInfoButtonEnabled()
        {
            if (this.InfoButton == 0) {
                x0 = this.InfoButton;
                goto L_21C6A18;
            }
            t1 = UnityEngine.Component.get_gameObject(this.InfoButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowInfoButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6A18;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C6A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6A1C Offset: 0x21C6A1C
        private void RefreshViewButtonEnabled()
        {
            if (this.ViewButton == 0) {
                x0 = this.ViewButton;
                goto L_21C6A60;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowViewButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6A60;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C6A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6A64 Offset: 0x21C6A64
        private void RefreshViewCargoButtonEnabled()
        {
            if (this.ViewCargoButton == 0) {
                x0 = this.ViewCargoButton;
                goto L_21C6AA8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewCargoButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowViewCargoButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6AA8;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C6AA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C698C Offset: 0x21C698C
        private void RefreshToggleWaypointButtonEnabled()
        {
            if (this.ToggleWaypointButton == 0) {
                x0 = this.ToggleWaypointButton;
                goto L_21C69D0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ToggleWaypointButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowToggleWaypointButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C69D0;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C69D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6944 Offset: 0x21C6944
        private void RefreshEnterUnitButtonEnabled()
        {
            if (this.EnterButton == 0) {
                x0 = this.EnterButton;
                goto L_21C6988;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EnterButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowEnterButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6988;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C6988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C68B4 Offset: 0x21C68B4
        private void RefreshAssignToFleetButtonEnabled()
        {
            if (this.AssignToFleetButton == 0) {
                x0 = this.AssignToFleetButton;
                goto L_21C68F8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.AssignToFleetButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowAssignToFleetButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C68F8;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C68F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C68FC Offset: 0x21C68FC
        private void RefreshRemoveFromFleetButtonEnabled()
        {
            if (this.RemoveFromFleetButton == 0) {
                x0 = this.RemoveFromFleetButton;
                goto L_21C6940;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RemoveFromFleetButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowRemoveFromFleetButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6940;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C6940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6E28 Offset: 0x21C6E28
        private bool ShouldShowViewCargoButton()
        {
            if ((*(0x3B0C401) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C6E60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C401) = 1;
            L_21C6E60:
            if (this.PropertyScreen == 0) goto L_21C6EB4;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C6EB4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t1;
                goto L_21C6EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t1;
            L_21C6EA0:
            return Pixelfactor.IP.Engine.WorldHelper.CanPlayerViewCargo(x19); // tail call
            L_21C6EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C7040 Offset: 0x21C7040
        private bool ShouldShowAssignToFleetButton()
        {
            if ((*(0x3B0C402) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C70AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.All<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<ShouldShowAssignToFleetButton>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            *(0x3B0C402) = 1;
            L_21C70AC:
            if (this.PropertyScreen == 0) goto L_21C7188;
            if (MEM64(this.PropertyScreen + 0x130) == 0) goto L_21C7188;
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) goto L_21C7188;
            if (MEM32(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) + 0x18) == 0) goto L_21C7174;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
                x19 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
                goto L_21C70E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
            x19 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            L_21C70E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21C7150;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21C710C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_21C710C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21C7188;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<ShouldShowAssignToFleetButton>b__26_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_21C7150:
            return System.Linq.Enumerable.All<object>(x19, x20); // tail call
            L_21C7174:
            return 0;
            L_21C7188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6824 Offset: 0x21C6824
        private void RefreshClearOrdersButtonEnabled()
        {
            if (this.ClearOrdersButton == 0) {
                x0 = this.ClearOrdersButton;
                goto L_21C6868;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ClearOrdersButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowClearOrdersButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6868;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C6868:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C686C Offset: 0x21C686C
        private void RefreshNewOrderButtonEnabled()
        {
            if (this.NewOrderButton == 0) {
                x0 = this.NewOrderButton;
                goto L_21C68B0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.NewOrderButton);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowNewOrderButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C68B0;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
            return;
            L_21C68B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C7528 Offset: 0x21C7528
        private bool ShouldShowNewOrderButton()
        {
            if ((*(0x3B0C403) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C7560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            *(0x3B0C403) = 1;
            L_21C7560:
            if (this.PropertyScreen == 0) goto L_21C75A4;
            if (MEM64(this.PropertyScreen + 0x130) == 0) goto L_21C75A4;
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) goto L_21C75A4;
            if (MEM32(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) + 0x18) < 1) goto L_21C7594;
            return Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.AllSelectedItemsCanBeOrdered(this); // tail call
            L_21C7594:
            return 0;
            L_21C75A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C75A8 Offset: 0x21C75A8
        private bool AllSelectedItemsCanBeOrdered()
        {
            if ((*(0x3B0C404) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C7618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            *(0x3B0C404) = 1;
            L_21C7618:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.PropertyScreen == 0) goto L_21C76CC;
            if (MEM64(this.PropertyScreen + 0x130) == 0) goto L_21C76CC;
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) {
                x0 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                goto L_21C76CC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21C7664:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C76A0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21C7688;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21C7688:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(this);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_21C7664;
            }
            x0 = t3;
            x19 = 4;
            goto L_21C76A4;
            L_21C76A0:
            x19 = 5;
            L_21C76A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21C76B0:
            return (x19 != 4 ? 1 : 0);
            L_21C76CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21C76D8;
            L_21C76D8:
            if (x1 != 1) {
                x19 = x0;
                goto L_21C7714;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_21C771C;
            }
            x19 = 0;
            goto L_21C76B0;
            L_21C7714:
            x20 = 0;
            goto L_21C7728;
            L_21C771C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21C7728:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21C7748;
            _Unwind_Resume(x19);
            L_21C7748:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21C718C Offset: 0x21C718C
        private bool ShouldShowRemoveFromFleetButton()
        {
            if ((*(0x3B0C405) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C71F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<ShouldShowRemoveFromFleetButton>b__31_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            *(0x3B0C405) = 1;
            L_21C71F8:
            if (this.PropertyScreen == 0) goto L_21C72D4;
            if (MEM64(this.PropertyScreen + 0x130) == 0) goto L_21C72D4;
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) goto L_21C72D4;
            if (MEM32(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) + 0x18) == 0) goto L_21C72C0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
                x19 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
                goto L_21C7234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
            x19 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            L_21C7234:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21C729C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21C7258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_21C7258:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21C72D4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<ShouldShowRemoveFromFleetButton>b__31_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_21C729C:
            return System.Linq.Enumerable.Any<object>(x19, x20); // tail call
            L_21C72C0:
            return 0;
            L_21C72D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C72D8 Offset: 0x21C72D8
        private bool ShouldShowClearOrdersButton()
        {
            if ((*(0x3B0C406) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C7354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C406) = 1;
            L_21C7354:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.PropertyScreen == 0) goto L_21C7490;
            if (MEM64(this.PropertyScreen + 0x130) == 0) goto L_21C7490;
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) {
                x0 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                goto L_21C7490;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21C73B8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C7454;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21C73DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21C73DC:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21C73B8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21C7400;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21C7400:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_21C7420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_21C7420:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21C73B8;
            }
            if (x19 == 0) {
                x0 = t5;
                goto L_21C7488;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(x19);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21C73B8;
            }
            x0 = t6;
            x19 = 1;
            x21 = 4;
            goto L_21C745C;
            L_21C7454:
            x19 = 0;
            x21 = 5;
            L_21C745C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21C7468:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_21C7488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_21C7490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21C74B8;
            L_21C74B8:
            if (x1 != 1) {
                x19 = x0;
                goto L_21C74F0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_21C74F8;
            }
            x19 = 0;
            x21 = 0;
            goto L_21C7468;
            L_21C74F0:
            x20 = 0;
            goto L_21C7504;
            L_21C74F8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21C7504:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_21C751C;
            _Unwind_Resume(x19);
            L_21C751C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21C7754 Offset: 0x21C7754
        private void OrdersButtonClick()
        {
            if ((*(0x3B0C407) & 1) != 0) {
                x19 = this;
                goto L_21C7780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
            *(0x3B0C407) = 1;
            L_21C7780:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowOrdersButton(this);
            if ((t1 & 1) == 0) goto L_21C7800;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_21C77AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21C77AC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C780C;
            if (this.PropertyScreen == 0) goto L_21C780C;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C780C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(MEM64(this.PropertyScreen + 0x130));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_21C7800:
            return;
            L_21C780C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C7810 Offset: 0x21C7810
        private void ViewCargoButtonClick()
        {
            if ((*(0x3B0C408) & 1) != 0) {
                x19 = this;
                goto L_21C783C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0C408) = 1;
            L_21C783C:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowViewCargoButton(this);
            if ((t1 & 1) == 0) goto L_21C78BC;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_21C7868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21C7868:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C78C8;
            if (this.PropertyScreen == 0) goto L_21C78C8;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C78C8;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_21C78BC:
            return;
            L_21C78C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C78CC Offset: 0x21C78CC
        private void ViewButtonClick()
        {
            if ((*(0x3B0C409) & 1) != 0) {
                x19 = this;
                goto L_21C78F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0C409) = 1;
            L_21C78F8:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowViewButton(this);
            if ((t1 & 1) == 0) goto L_21C79B8;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_21C7924;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21C7924:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C79C4;
            if (this.PropertyScreen == 0) goto L_21C79C4;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C79C4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (*(0x3B0666F) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = t2;
                goto L_21C7984;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = t2;
            L_21C7984:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenForUnitRespectingIntel(x19, x20, 0, 0); // tail call
            return;
            L_21C79B8:
            return;
            L_21C79C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C79C8 Offset: 0x21C79C8
        private void InfoButtonClick()
        {
            if ((*(0x3B0C40A) & 1) != 0) {
                x19 = this;
                goto L_21C79F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0C40A) = 1;
            L_21C79F4:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowInfoButton(this);
            if ((t1 & 1) == 0) goto L_21C7A74;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_21C7A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21C7A20:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C7A80;
            if (this.PropertyScreen == 0) goto L_21C7A80;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C7A80;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_21C7A74:
            return;
            L_21C7A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C7A84 Offset: 0x21C7A84
        private void ToggleWaypointButtonClick()
        {
            if ((*(0x3B0C40B) & 1) != 0) {
                x19 = this;
                goto L_21C7ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0C40B) = 1;
            L_21C7ABC:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowToggleWaypointButton(this);
            if ((t1 & 1) == 0) goto L_21C7B60;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C7AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C7AE0:
            if (*(0x3B067FB) != 0) goto L_21C7B00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C7B00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C7B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C7B14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21C7B6C;
            if (this.PropertyScreen == 0) goto L_21C7B6C;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C7B6C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = t2;
                goto L_21C7B6C;
            }
            Pixelfactor.IP.Engine.GamePlayer.ToggleCustomWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), t2); // tail call
            return;
            L_21C7B60:
            return;
            L_21C7B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6AF4 Offset: 0x21C6AF4
        private bool ShouldShowOrdersButton()
        {
            if ((*(0x3B0C40C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C6B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            *(0x3B0C40C) = 1;
            L_21C6B64:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.PropertyScreen == 0) goto L_21C6C80;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C6C80;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.PropertyScreen + 0x130)) + 0x198))(MEM64(this.PropertyScreen + 0x130), MEM64(MEM64(MEM64(this.PropertyScreen + 0x130)) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C6C68;
            }
            if (this.PropertyScreen == 0) {
                x0 = t1;
                goto L_21C6C80;
            }
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = t1;
                goto L_21C6C80;
            }
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) {
                x0 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                goto L_21C6C80;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8));
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21C6BD0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21C6C18;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0c000;
                goto L_21C6BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0c000;
            L_21C6BF4:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x20);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_21C6BD0;
            }
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            x0 = 0;
            goto L_21C6C68;
            L_21C6C18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21C6C24:
            if (this.PropertyScreen == 0) goto L_21C6C80;
            if (MEM64(this.PropertyScreen + 0x130) == 0) goto L_21C6C80;
            t5 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromUnits(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8));
            if (t5 == 0) {
                x0 = t5;
                goto L_21C6C80;
            }
            t6 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsSingleFleet(t5);
            if ((t6 & 1) == 0) {
                x19 = t5;
                goto L_21C6C5C;
            }
            x0 = 1;
            goto L_21C6C68;
            L_21C6C5C:
            t7 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsSingleUnitWithoutFleet(x19);
            x0 = t7;
            L_21C6C68:
            return (x0 & 1);
            L_21C6C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21C6C8C;
            L_21C6C8C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21C6CC8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_21C6C24;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_21C6CC8:
            x21 = 0;
            goto L_21C6CD4;
            L_21C6CD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_21C6CF4;
            _Unwind_Resume(x20);
            L_21C6CF4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21C7B70 Offset: 0x21C7B70
        private void EnterButtonClick()
        {
            if ((*(0x3B0C40D) & 1) != 0) {
                x19 = this;
                goto L_21C7BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C40D) = 1;
            L_21C7BA8:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowEnterButton(this);
            if ((t1 & 1) == 0) goto L_21C7C08;
            if (this.PropertyScreen == 0) {
                x0 = t1;
                goto L_21C7C14;
            }
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C7C14;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t2;
                goto L_21C7BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t2;
            L_21C7BF4:
            Pixelfactor.IP.Engine.WorldHelper.EnterUnit(x19); // tail call
            return;
            L_21C7C08:
            return;
            L_21C7C14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6D94 Offset: 0x21C6D94
        private bool ShouldShowViewButton()
        {
            if ((*(0x3B0C40E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C6DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0C40E) = 1;
            L_21C6DCC:
            if (this.PropertyScreen == 0) goto L_21C6E24;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C6E24;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21C6E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21C6E0C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_21C6E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6D00 Offset: 0x21C6D00
        private bool ShouldShowInfoButton()
        {
            if ((*(0x3B0C40F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C6D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            *(0x3B0C40F) = 1;
            L_21C6D38:
            if (this.PropertyScreen == 0) goto L_21C6D90;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C6D90;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21C6D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21C6D78:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_21C6D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6EB8 Offset: 0x21C6EB8
        private bool ShouldShowToggleWaypointButton()
        {
            if ((*(0x3B0C410) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C6EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C410) = 1;
            L_21C6EF0:
            if (this.PropertyScreen == 0) goto L_21C6F44;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C6F44;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t1;
                goto L_21C6F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t1;
            L_21C6F30:
            return Pixelfactor.IP.Engine.WorldHelper.AllowSetWaypointToUnit(x19); // tail call
            L_21C6F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6F48 Offset: 0x21C6F48
        private bool ShouldShowEnterButton()
        {
            if ((*(0x3B0C411) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C6F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C411) = 1;
            L_21C6F8C:
            if (this.PropertyScreen == 0) goto L_21C703C;
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C703C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
                goto L_21C6FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SingleSelectedItem()));
            L_21C6FCC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21C702C;
            if (this.PropertyScreen == 0) {
                x0 = t2;
                goto L_21C703C;
            }
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = MEM64(this.PropertyScreen + 0x130);
                goto L_21C703C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(MEM64(this.PropertyScreen + 0x130));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t3;
                goto L_21C7018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t3;
            L_21C7018:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitFromCurrentUnit(x19); // tail call
            L_21C702C:
            return 0;
            L_21C703C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C7C18 Offset: 0x21C7C18
        private void ClearOrdersButtonClick()
        {
            if ((*(0x3B0C412) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21C7D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C412) = 1;
            x20 = 0x3b0c000;
            L_21C7D00:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowClearOrdersButton(this);
            if ((t1 & 1) == 0) goto L_21C7EEC;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Fleet>));
            if (x0 == 0) goto L_21C7F18;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.PropertyScreen == 0) {
                x20 = x0;
                goto L_21C7F18;
            }
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x20 = x0;
                goto L_21C7F18;
            }
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) {
                x0 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                x20 = x0;
                goto L_21C7F18;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8));
            local_30 = local_0;
            local_40 = local_10;
            x0 = t2;
            x20 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List<Fleet>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x28 = &slot(typeof(UnityEngine.Object));
            L_21C7DBC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21C7E88;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_21C7DE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_21C7DE0:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t4;
                goto L_21C7E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t4;
            L_21C7E00:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21C7DBC;
            }
            t6 = System.Collections.Generic.List<object>.Contains(x20, x21);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_21C7DBC;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t6;
                goto L_21C7F10;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_21C7E6C;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x21);
            goto L_21C7DBC;
            L_21C7E6C:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_21C7DBC;
            L_21C7E88:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_21C7E94:
            t7 = System.Collections.Generic.List<object>.GetEnumerator(x20);
            x0 = t7;
            L_21C7EA4:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21C7EC8;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_21C7F0C;
            }
            Pixelfactor.IP.Engine.Fleet.ClearOrders(0);
            goto L_21C7EA4;
            L_21C7EC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_21C7EDC:
            if (this.PropertyScreen == 0) {
                x0 = this.PropertyScreen;
                goto L_21C7F18;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this.PropertyScreen);
            L_21C7EEC:
            return;
            L_21C7F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C7F10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x23 = x22;
            L_21C7F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21C7F44;
            L_21C7F44:
            if (x1 != 1) {
                x21 = x0;
                goto L_21C7F78;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t9) == 0) {
                x22 = MEM64(t9);
                goto L_21C7E94;
            }
            il2cpp_helper_0xAF5570(MEM64(t9));
            x21 = x0;
            L_21C7F78:
            x22 = 0;
            goto L_21C7F84;
            L_21C7F84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 == 0) goto L_21C7FFC;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_21C7FD8;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t11) == 0) {
                x20 = MEM64(t11);
                goto L_21C7EDC;
            }
            il2cpp_helper_0xAF5570(MEM64(t11));
            x21 = x0;
            L_21C7FD8:
            x20 = 0;
            goto L_21C7FE4;
            L_21C7FE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x20 != 0) goto L_21C8004;
            L_21C7FFC:
            _Unwind_Resume(x21);
            L_21C8004:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21C8010 Offset: 0x21C8010
        public void NewOrderButtonClick()
        {
            if ((*(0x3B0C413) & 1) != 0) {
                x19 = this;
                goto L_21C8064;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<NewOrderButtonClick>b__45_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            *(0x3B0C413) = 1;
            L_21C8064:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowNewOrderButton(this);
            if ((t1 & 1) == 0) goto L_21C8130;
            if (this.PropertyScreen == 0) {
                x0 = t1;
                goto L_21C8140;
            }
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = t1;
                goto L_21C8140;
            }
            if (MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) == 0) {
                x0 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                goto L_21C8140;
            }
            if (MEM32(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8) + 0x18) < 1) goto L_21C8130;
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromUnits(MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8));
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x20 = t2;
                goto L_21C80C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t2;
            L_21C80C0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C8140;
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_21C8140;
            System.Action.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<NewOrderButtonClick>b__45_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowNewFleetOrderScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x20, x0, 1); // tail call
            return;
            L_21C8130:
            return;
            L_21C8140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C8144 Offset: 0x21C8144
        private void RemoveFromFleetButtonClick()
        {
            if ((*(0x3B0C414) & 1) != 0) {
                x19 = this;
                goto L_21C8214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<RemoveFromFleetButtonClick>b__46_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C414) = 1;
            L_21C8214:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowRemoveFromFleetButton(this);
            if ((t1 & 1) == 0) goto L_21C850C;
            if (this.PropertyScreen == 0) {
                x0 = t1;
                goto L_21C853C;
            }
            if (MEM64(this.PropertyScreen + 0x130) == 0) {
                x0 = t1;
                goto L_21C853C;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
                x20 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
                goto L_21C8258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
            x20 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            L_21C8258:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_21C82C0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21C827C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            L_21C827C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21C853C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<RemoveFromFleetButtonClick>b__46_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_21C82C0:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_21C853C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x28 = 0x3b06000;
            L_21C8340:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21C84F0;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_21C852C;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(local_18);
            if (t6 == 0) {
                x0 = t6;
                goto L_21C8530;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t6;
                x22 = MEM64(t6 + 0x98);
                goto L_21C837C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t6;
            x22 = MEM64(t6 + 0x98);
            L_21C837C:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21C8340;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21C83A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21C83A0:
            if (MEM8(x28 + 0x7FB) != 0) goto L_21C83B4;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0x7FB) = x29;
            L_21C83B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C83C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C83C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21C8534;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t8;
                goto L_21C83F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t8;
            L_21C83F0:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t9;
                x23 = MEM64(x21 + 0x98);
                goto L_21C8414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t9;
            x23 = MEM64(x21 + 0x98);
            L_21C8414:
            t10 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t10 & 1) == 0) goto L_21C84DC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21C8438;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21C8438:
            if (MEM8(x28 + 0x7FB) != 0) goto L_21C844C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0x7FB) = x29;
            L_21C844C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C8460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C8460:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21C8538;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnitAutoPilotEnabled(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t11 & 1) == 0) goto L_21C84DC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21C8488;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21C8488:
            if (MEM8(x28 + 0x7FB) != 0) goto L_21C849C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0x7FB) = x29;
            L_21C849C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C84B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C84B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21C8540;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t12 == 0) {
                x0 = t12;
                goto L_21C8544;
            }
            if (MEM64(t12 + 0x88) == 0) {
                x0 = MEM64(t12 + 0x88);
                goto L_21C8548;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(t12 + 0x88), 0);
            L_21C84DC:
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x21, 0);
            goto L_21C8340;
            L_21C84F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21C84FC:
            if (this.PropertyScreen == 0) {
                x0 = this.PropertyScreen;
                goto L_21C853C;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this.PropertyScreen);
            L_21C850C:
            return;
            L_21C852C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C8530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C8534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C8538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C853C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C8540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C8544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C8548:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21C85A4;
            L_21C85A4:
            if (x1 != 1) {
                x20 = x0;
                goto L_21C85D8;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_21C84FC;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x20 = x0;
            L_21C85D8:
            x21 = 0;
            goto L_21C85E4;
            L_21C85E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21C85FC;
            _Unwind_Resume(x20);
            L_21C85FC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21C8608 Offset: 0x21C8608
        private void AssignToFleetButtonClick()
        {
            if ((*(0x3B0C415) & 1) != 0) {
                x19 = this;
                goto L_21C8668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.AssignToFleetPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select fleet.." /* string literal */);
            *(0x3B0C415) = 1;
            L_21C8668:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.ShouldShowAssignToFleetButton(this);
            if ((t1 & 1) == 0) goto L_21C86A0;
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.GetUnitsToAssignToFleet(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21C8778;
            }
            if (MEM32(t2 + 0x18) < 9) {
                x0 = t2;
                goto L_21C86B0;
            }
            Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.TooManyShipsInFleetMessage(); // tail call
            return;
            L_21C86A0:
            return;
            L_21C86B0:
            if (*(0x3B067FC) != 0) goto L_21C86D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21C86D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C8778;
            t3 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.GetOrderedPlayerFleets(1);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            if (x0 == 0) goto L_21C8778;
            Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.AssignToFleetPicked()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetPicker(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t4, x0, 0, 1, "Select fleet.." /* string literal */, 0); // tail call
            return;
            L_21C8778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C877C Offset: 0x21C877C
        private List<Unit> GetUnitsToAssignToFleet()
        {
            if ((*(0x3B0C416) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C87E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<GetUnitsToAssignToFleet>b__48_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            *(0x3B0C416) = 1;
            L_21C87E8:
            if (this.PropertyScreen == 0) goto L_21C88B4;
            if (MEM64(this.PropertyScreen + 0x130) == 0) goto L_21C88B4;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
                x19 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
                goto L_21C8818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c);
            x19 = MEM64(MEM64(this.PropertyScreen + 0x130) + 0xB8);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            L_21C8818:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_21C8880;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21C883C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_21C883C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21C88B4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c.<GetUnitsToAssignToFleet>b__48_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_21C8880:
            System.Linq.Enumerable.Where<object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_21C88B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C88B8 Offset: 0x21C88B8
        private void AssignToFleetPicked(FleetPickerScreen sender, bool result, FleetPickerItem fleetToAssignTo)
        {
            if ((result & 1) == 0) goto L_21C8918;
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.GetUnitsToAssignToFleet(this);
            if (this.PropertyScreen == 0) {
                x0 = t1;
                goto L_21C8924;
            }
            Pixelfactor.IP.UI.Screens.PropertyScreen.AssignUnitsToFleet(this.PropertyScreen, t1, fleetToAssignTo);
            if (sender == 0) goto L_21C8924;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(sender);
            if (this.PropertyScreen == 0) {
                x0 = this.PropertyScreen;
                goto L_21C8924;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this.PropertyScreen); // tail call
            return;
            L_21C8918:
            return;
            L_21C8924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C8928 Offset: 0x21C8928
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21C8930 Offset: 0x21C8930
        private void <NewOrderButtonClick>b__45_0()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C895C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21C895C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C8990;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21C8990;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.PropertyScreen); // tail call
            return;
            L_21C8990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
