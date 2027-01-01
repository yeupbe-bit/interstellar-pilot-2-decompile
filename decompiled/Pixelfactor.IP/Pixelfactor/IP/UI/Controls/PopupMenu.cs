// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 923
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class PopupMenu : MonoBehaviour, IDeselectHandler, IEventSystemHandler
    {
        // ---- Fields ----
        private Button button; // 0x18
        public Transform ToggleTarget; // 0x20
        private PopupMenu.PopupMenuOpeningHandler Opening; // 0x28
        private ScreenBase ownerScreen; // 0x30

        // ---- Methods ----

        // RVA: 0x1EB8110 Offset: 0x1EB8110
        public void add_Opening(PopupMenu.PopupMenuOpeningHandler value)
        {
            if ((*(0x3B0A7D4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EB8144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            *(0x3B0A7D4) = 1;
            L_1EB8144:
            x20 = (this + 0x28);
            x21 = this.Opening;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            L_1EB8150:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EB8178;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EB81A4;
            }
            x8 = t1;
            L_1EB8178:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EB8150;
            }
            return;
            L_1EB81A4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBAD90 Offset: 0x1EBAD90
        public void remove_Opening(PopupMenu.PopupMenuOpeningHandler value)
        {
            if ((*(0x3B0A7D5) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBADC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            *(0x3B0A7D5) = 1;
            L_1EBADC4:
            x20 = (this + 0x28);
            x21 = this.Opening;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            L_1EBADD0:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBADF8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBAE24;
            }
            x8 = t1;
            L_1EBADF8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBADD0;
            }
            return;
            L_1EBAE24:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBAE2C Offset: 0x1EBAE2C
        private void Awake()
        {
            if ((*(0x3B0A7D6) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1EBAE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.PopupMenu.OnButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A7D6) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1EBAE78:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1EBAEFC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBAEFC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.PopupMenu.OnButtonClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_1EBAEFC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0);
            Pixelfactor.IP.UI.Controls.PopupMenu.ToggleMenu(this, 0); // tail call
            return;
            L_1EBAEFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBB008 Offset: 0x1EBB008
        private void OnDisable()
        {
            Pixelfactor.IP.UI.Controls.PopupMenu.ToggleMenu(this, 0); // tail call
            return;
        }

        // RVA: 0x1EBB010 Offset: 0x1EBB010
        private bool HasAnyActiveItems()
        {
            if ((*(0x3B0A7D7) & 1) != 0) {
                x19 = this;
                goto L_1EBB04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Selectable>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7D7) = 1;
            L_1EBB04C:
            if (this.ToggleTarget == 0) {
                x0 = this.ToggleTarget;
                goto L_1EBB108;
            }
            x0 = this.ToggleTarget;
            x20 = 0;
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Selectable>()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EBB068:
            t1 = UnityEngine.Component.get_transform(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EBB108;
            }
            t2 = UnityEngine.Transform.get_childCount(t1);
            if (x20 >= t2) goto L_1EBB10C;
            if (this.ToggleTarget == 0) {
                x0 = this.ToggleTarget;
                goto L_1EBB108;
            }
            t3 = UnityEngine.Component.get_transform(this.ToggleTarget);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EBB108;
            }
            t4 = UnityEngine.Transform.GetChild(t3, x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EBB108;
            }
            t5 = UnityEngine.Component.GetComponent<object>(t4);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t5;
                goto L_1EBB0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t5;
            L_1EBB0C8:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1EBB0FC;
            if (x21 == 0) {
                x0 = t6;
                goto L_1EBB108;
            }
            t7 = UnityEngine.Component.get_gameObject(x21);
            if (t7 == 0) {
                x0 = t7;
                goto L_1EBB108;
            }
            t8 = UnityEngine.GameObject.get_activeSelf(t7);
            if ((t8 & 1) != 0) goto L_1EBB114;
            L_1EBB0FC:
            if (this.ToggleTarget != 0) {
                x0 = this.ToggleTarget;
                x20 = (x20 + 1);
                goto L_1EBB068;
            }
            x0 = this.ToggleTarget;
            L_1EBB108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBB10C:
            x0 = 0;
            goto L_1EBB118;
            L_1EBB114:
            x0 = 1;
            L_1EBB118:
            return x0;
        }

        // RVA: 0x1EBB128 Offset: 0x1EBB128
        private void OnButtonClick()
        {
            if ((*(0x3B0A7D8) & 1) != 0) {
                x19 = this;
                goto L_1EBB160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.EventSystem));
            IL2CPP_RUNTIME_CLASS_INIT("No options are available" /* string literal */);
            *(0x3B0A7D8) = 1;
            L_1EBB160:
            t1 = Pixelfactor.IP.UI.Controls.PopupMenu.get_MenuActive(this);
            if ((t1 & 1) != 0) goto L_1EBB18C;
            if (this.Opening == 0) goto L_1EBB18C;
            t2 = INDIRECT_CALL(MEM64(this.Opening + 0x18))(MEM64(this.Opening + 0x40), this, MEM64(this.Opening + 0x28), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1EBB1BC;
            L_1EBB18C:
            t3 = Pixelfactor.IP.UI.Controls.PopupMenu.HasAnyActiveItems(this);
            if ((t3 & 1) == 0) goto L_1EBB1C8;
            t4 = Pixelfactor.IP.UI.Controls.PopupMenu.get_MenuActive(this);
            Pixelfactor.IP.UI.Controls.PopupMenu.ToggleMenu(this, ((-t4) & 1));
            t5 = Pixelfactor.IP.UI.Controls.PopupMenu.get_MenuActive(this);
            if ((t5 & 1) == 0) goto L_1EBB230;
            L_1EBB1BC:
            return;
            L_1EBB1C8:
            if (*(0x3B067FC) != 0) goto L_1EBB1E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBB1E8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EBB268;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "No options are available" /* string literal */, 1, 0, 5, 0, 0x202); // tail call
            return;
            L_1EBB230:
            if (MEM32(typeof(UnityEngine.EventSystems.EventSystem) + 0xE0) != 0) goto L_1EBB248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.EventSystems.EventSystem));
            L_1EBB248:
            t6 = UnityEngine.EventSystems.EventSystem.get_current();
            if (t6 == 0) {
                x0 = t6;
                goto L_1EBB268;
            }
            UnityEngine.EventSystems.EventSystem.SetSelectedGameObject(t6, 0); // tail call
            return;
            L_1EBB268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBB294 Offset: 0x1EBB294
        public void ToggleMenu()
        {
            t1 = Pixelfactor.IP.UI.Controls.PopupMenu.get_MenuActive(this);
            Pixelfactor.IP.UI.Controls.PopupMenu.ToggleMenu(this, ((-t1) & 1)); // tail call
            return;
        }

        // RVA: 0x1EBAF00 Offset: 0x1EBAF00
        public void ToggleMenu(bool active)
        {
            if ((*(0x3B0A7D9) & 1) != 0) {
                x1 = active;
                x19 = this;
                x20 = active;
                goto L_1EBAF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.EventSystem));
            *(0x3B0A7D9) = 1;
            L_1EBAF30:
            if (this.ToggleTarget == 0) {
                x0 = this.ToggleTarget;
                goto L_1EBB004;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ToggleTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EBB004;
            }
            UnityEngine.GameObject.SetActive(t1, (active & 1));
            if ((active & 1) == 0) goto L_1EBAFF8;
            if (*(0x3B067FC) != 0) goto L_1EBAF74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBAF74:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBB004;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1EBB004;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            this.ownerScreen = t2;
            IL2CPP_WRITE_BARRIER((this + 0x30), t2);
            if (MEM32(typeof(UnityEngine.EventSystems.EventSystem) + 0xE0) != 0) goto L_1EBAFC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.EventSystems.EventSystem));
            L_1EBAFC4:
            t3 = UnityEngine.EventSystems.EventSystem.get_current();
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t4;
                goto L_1EBB004;
            }
            UnityEngine.EventSystems.EventSystem.SetSelectedGameObject(t3, t4); // tail call
            return;
            L_1EBAFF8:
            return;
            L_1EBB004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBB2B4 Offset: 0x1EBB2B4
        private void Update()
        {
            if ((*(0x3B0A7DA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBB2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7DA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBB2F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBB308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBB308:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EBB3B4;
            t1 = Pixelfactor.IP.UI.Controls.PopupMenu.get_MenuActive(this);
            if ((t1 & 1) == 0) goto L_1EBB3B4;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1EBB340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBB340:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBB3C0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1EBB3C0;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ownerScreen;
                x21 = t2;
                goto L_1EBB38C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ownerScreen;
            x21 = t2;
            L_1EBB38C:
            t3 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t3 & 1) == 0) goto L_1EBB3B4;
            Pixelfactor.IP.UI.Controls.PopupMenu.ToggleMenu(this, 0); // tail call
            return;
            L_1EBB3B4:
            return;
            L_1EBB3C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBB26C Offset: 0x1EBB26C
        public bool get_MenuActive()
        {
            if (this.ToggleTarget == 0) {
                x0 = this.ToggleTarget;
                goto L_1EBB290;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ToggleTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EBB290;
            }
            return UnityEngine.GameObject.get_activeSelf(t1); // tail call
            L_1EBB290:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBB3C4 Offset: 0x1EBB3C4
        public void OnDeselect(BaseEventData eventData)
        {
            if ((*(0x3B0A7DB) & 1) != 0) {
                x1 = eventData;
                x19 = this;
                x20 = eventData;
                goto L_1EBB400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.PointerEventData));
            *(0x3B0A7DB) = 1;
            L_1EBB400:
            if (eventData == 0) goto L_1EBB4AC;
            if (MEM8(MEM64(eventData) + 0x12C) < MEM8(typeof(UnityEngine.EventSystems.PointerEventData) + 0x12C)) goto L_1EBB4AC;
            if (MEM64((MEM64(MEM64(eventData) + 0xC8) + MEM8(typeof(UnityEngine.EventSystems.PointerEventData) + 0x12C)) - 0x8) != typeof(UnityEngine.EventSystems.PointerEventData)) goto L_1EBB4AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(eventData + 0x50);
                goto L_1EBB454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(eventData + 0x50);
            L_1EBB454:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_1EBB4AC;
            if (MEM64(eventData + 0x50) == 0) {
                x0 = MEM64(eventData + 0x50);
                goto L_1EBB4C0;
            }
            t2 = UnityEngine.GameObject.get_transform(MEM64(eventData + 0x50));
            if (t2 == 0) {
                x0 = t2;
                goto L_1EBB4C0;
            }
            t3 = UnityEngine.Transform.IsChildOf(t2, this.ToggleTarget);
            if ((t3 & 1) == 0) goto L_1EBB4AC;
            t4 = Pixelfactor.IP.UI.Controls.PopupMenu.StartCloseCorourtine(this);
            return UnityEngine.MonoBehaviour.StartCoroutine(this, t4); // tail call
            L_1EBB4AC:
            Pixelfactor.IP.UI.Controls.PopupMenu.ToggleMenu(this, 0); // tail call
            return;
            L_1EBB4C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBB4C4 Offset: 0x1EBB4C4
        private IEnumerator StartCloseCorourtine()
        {
            if ((*(0x3B0A7DC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.<StartCloseCorourtine>d__17));
                goto L_1EBB4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.<StartCloseCorourtine>d__17));
            *(0x3B0A7DC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.<StartCloseCorourtine>d__17));
            L_1EBB4F8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EBB534;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            return x0;
            L_1EBB534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBB560 Offset: 0x1EBB560
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
