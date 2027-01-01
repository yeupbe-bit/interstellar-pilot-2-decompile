// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 911
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class FleetPopupMenu : MonoBehaviour
    {
        // ---- Fields ----
        private PopupMenu popupMenu; // 0x18
        private Fleet <Fleet>k__BackingField; // 0x20
        public Button FleetSettingsButton; // 0x28
        public Button ViewFleetButton; // 0x30
        public Button OrdersButton; // 0x38
        public Button RenameFleetButton; // 0x40
        public Button DisbandFleetButton; // 0x48
        public Button SplitFleetButton; // 0x50
        public Button NewOrderButton; // 0x58
        public Button ClearOrdersButton; // 0x60
        public Button EnterFleetButton; // 0x68
        public Button FleetCargoButton; // 0x70
        public TextMeshProUGUI FleetNameLabel; // 0x78
        private double lastSetNameTime; // 0x80

        // ---- Methods ----

        // RVA: 0x1EB7A28 Offset: 0x1EB7A28
        public Fleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x1EB7A30 Offset: 0x1EB7A30
        public void set_Fleet(Fleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1EB7A38 Offset: 0x1EB7A38
        private void Awake()
        {
            if ((*(0x3B0A7AE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
                goto L_1EB7B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.ClearOrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.DisbandFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.EnterFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.FleetCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.FleetSettingsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.NewOrderButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.OrdersButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.PopupMenu_Opening()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.RenameFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.SplitFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.ViewFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A7AE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            L_1EB7B20:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.popupMenu = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EB8004;
            Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.PopupMenu_Opening()));
            if (MEM64((this + 0x18)) == 0) goto L_1EB8004;
            Pixelfactor.IP.UI.Controls.PopupMenu.add_Opening(MEM64((this + 0x18)), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.DisbandFleetButton;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1EB7B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.DisbandFleetButton;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EB7B94:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_1EB7BF8;
            }
            if (this.DisbandFleetButton == 0) {
                x0 = t2;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.DisbandFleetButtonClick()));
            if (MEM64(this.DisbandFleetButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DisbandFleetButton + 0xF8), x0);
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_1EB7BF8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.RenameFleetButton;
                goto L_1EB7C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.RenameFleetButton;
            L_1EB7C0C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EB7C68;
            if (this.RenameFleetButton == 0) {
                x0 = t3;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.RenameFleetButtonClick()));
            if (MEM64(this.RenameFleetButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameFleetButton + 0xF8), x0);
            L_1EB7C68:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.NewOrderButton;
                goto L_1EB7C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.NewOrderButton;
            L_1EB7C7C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EB7CD8;
            if (this.NewOrderButton == 0) {
                x0 = t4;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.NewOrderButtonClick()));
            if (MEM64(this.NewOrderButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NewOrderButton + 0xF8), x0);
            L_1EB7CD8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ClearOrdersButton;
                goto L_1EB7CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ClearOrdersButton;
            L_1EB7CEC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1EB7D48;
            if (this.ClearOrdersButton == 0) {
                x0 = t5;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.ClearOrdersButtonClick()));
            if (MEM64(this.ClearOrdersButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearOrdersButton + 0xF8), x0);
            L_1EB7D48:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.SplitFleetButton;
                goto L_1EB7D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.SplitFleetButton;
            L_1EB7D5C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1EB7DB8;
            if (this.SplitFleetButton == 0) {
                x0 = t6;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.SplitFleetButtonClick()));
            if (MEM64(this.SplitFleetButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SplitFleetButton + 0xF8), x0);
            L_1EB7DB8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.FleetCargoButton;
                goto L_1EB7DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.FleetCargoButton;
            L_1EB7DCC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1EB7E28;
            if (this.FleetCargoButton == 0) {
                x0 = t7;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.FleetCargoButtonClick()));
            if (MEM64(this.FleetCargoButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetCargoButton + 0xF8), x0);
            L_1EB7E28:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ViewFleetButton;
                goto L_1EB7E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ViewFleetButton;
            L_1EB7E3C:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1EB7E98;
            if (this.ViewFleetButton == 0) {
                x0 = t8;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.ViewFleetButtonClick()));
            if (MEM64(this.ViewFleetButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewFleetButton + 0xF8), x0);
            L_1EB7E98:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.FleetSettingsButton;
                goto L_1EB7EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.FleetSettingsButton;
            L_1EB7EAC:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1EB7F08;
            if (this.FleetSettingsButton == 0) {
                x0 = t9;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.FleetSettingsButtonClick()));
            if (MEM64(this.FleetSettingsButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetSettingsButton + 0xF8), x0);
            L_1EB7F08:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.EnterFleetButton;
                goto L_1EB7F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.EnterFleetButton;
            L_1EB7F1C:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_1EB7F78;
            if (this.EnterFleetButton == 0) {
                x0 = t10;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.EnterFleetButtonClick()));
            if (MEM64(this.EnterFleetButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EnterFleetButton + 0xF8), x0);
            L_1EB7F78:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.OrdersButton;
                goto L_1EB7F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.OrdersButton;
            L_1EB7F8C:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_1EB7FF4;
            if (this.OrdersButton == 0) {
                x0 = t11;
                goto L_1EB8004;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB8004;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.OrdersButtonClick()));
            if (MEM64(this.OrdersButton + 0xF8) == 0) goto L_1EB8004;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrdersButton + 0xF8), x0); // tail call
            return;
            L_1EB7FF4:
            return;
            L_1EB8004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB81AC Offset: 0x1EB81AC
        private void OrdersButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowOrdersButton(this);
            if ((t1 & 1) == 0) goto L_1EB8210;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1EB81E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB81E0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB821C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Fleet>k__BackingField); // tail call
            return;
            L_1EB8210:
            return;
            L_1EB821C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB8280 Offset: 0x1EB8280
        private void EnterFleetButtonClick()
        {
            if ((*(0x3B0A7AF) & 1) != 0) {
                x19 = this;
                goto L_1EB82AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A7AF) = 1;
            L_1EB82AC:
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowEnterFleetButton(this);
            if ((t1 & 1) == 0) goto L_1EB833C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB82D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB82D0:
            if (*(0x3B067FB) != 0) goto L_1EB82F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB82F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB8304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB8304:
            if (this.<Fleet>k__BackingField == 0) goto L_1EB8348;
            t2 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.<Fleet>k__BackingField);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t2;
                goto L_1EB8348;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t2); // tail call
            return;
            L_1EB833C:
            return;
            L_1EB8348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB840C Offset: 0x1EB840C
        private void FleetSettingsButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowFleetSettingsButton(this);
            if ((t1 & 1) == 0) goto L_1EB8470;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1EB8440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB8440:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB847C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetSettingsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Fleet>k__BackingField); // tail call
            return;
            L_1EB8470:
            return;
            L_1EB847C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB84E0 Offset: 0x1EB84E0
        private void ViewFleetButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowViewFleetButton(this);
            if ((t1 & 1) == 0) goto L_1EB8500;
            Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ViewFleet(this.<Fleet>k__BackingField); // tail call
            return;
            L_1EB8500:
            return;
        }

        // RVA: 0x1EB8610 Offset: 0x1EB8610
        private void FleetCargoButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowFleetCargoButton(this);
            if ((t1 & 1) == 0) goto L_1EB8674;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x19 = this;
                goto L_1EB8644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB8644:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB8680;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<Fleet>k__BackingField); // tail call
            return;
            L_1EB8674:
            return;
            L_1EB8680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB86E4 Offset: 0x1EB86E4
        private void SplitFleetButtonClick()
        {
            if ((*(0x3B0A7B0) & 1) != 0) {
                x19 = this;
                goto L_1EB8710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A7B0) = 1;
            L_1EB8710:
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowSplitFleetButton(this);
            if ((t1 & 1) == 0) goto L_1EB8790;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB8738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.<Fleet>k__BackingField;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB8738:
            if (*(0x3B067FB) != 0) goto L_1EB8758;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB8758:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB876C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB876C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB879C;
            return Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.SplitFleet(x19, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668)); // tail call
            L_1EB8790:
            return;
            L_1EB879C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB8820 Offset: 0x1EB8820
        private void ClearOrdersButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowClearOrdersButton(this);
            if ((t1 & 1) == 0) goto L_1EB8844;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_1EB884C;
            }
            Pixelfactor.IP.Engine.Fleet.ClearOrders(this.<Fleet>k__BackingField); // tail call
            return;
            L_1EB8844:
            return;
            L_1EB884C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB88D8 Offset: 0x1EB88D8
        private void NewOrderButtonClick()
        {
            if ((*(0x3B0A7B1) & 1) != 0) {
                x20 = this;
                goto L_1EB8920;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.<>c__DisplayClass24_0.<NewOrderButtonClick>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.<>c__DisplayClass24_0));
            *(0x3B0A7B1) = 1;
            L_1EB8920:
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowNewOrderButton(this);
            if ((t1 & 1) == 0) goto L_1EB8A38;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.<>c__DisplayClass24_0));
            if (x0 == 0) goto L_1EB8A48;
            System.Object.ctor(x0);
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromFleets(this.<Fleet>k__BackingField);
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x19 = x0;
                x20 = t2;
                x21 = 0x3b06000;
                goto L_1EB897C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = x0;
            x20 = t2;
            x21 = 0x3b06000;
            L_1EB897C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB8A48;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1EB8A48;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            MEM64(x19 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t3);
            if (MEM8(x21 + 0x7FC) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1EB89D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x21 + 0x7FC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1EB89D0:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1EB8A48;
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_1EB8A48;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.<>c__DisplayClass24_0.<NewOrderButtonClick>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowNewFleetOrderScreen(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58), x20, x0, 1); // tail call
            return;
            L_1EB8A38:
            return;
            L_1EB8A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB8A4C Offset: 0x1EB8A4C
        private bool ShowNewOrderButton()
        {
            if ((*(0x3B0A7B2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB8A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7B2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB8A80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB8A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Fleet>k__BackingField;
            L_1EB8A94:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1EB8AB4 Offset: 0x1EB8AB4
        private void RenameFleetButtonClick()
        {
            if ((*(0x3B0A7B3) & 1) != 0) {
                x19 = this;
                goto L_1EB8B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.<RenameFleetButtonClick>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A7B3) = 1;
            L_1EB8B00:
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowRenameFleetButton(this);
            if ((t1 & 1) == 0) goto L_1EB8C70;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1EB8B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB8B2C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB8C84;
            if (this.<Fleet>k__BackingField == 0) goto L_1EB8C84;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = MEM64(this.<Fleet>k__BackingField + 0x88);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB8B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = MEM64(this.<Fleet>k__BackingField + 0x88);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB8B6C:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1EB8B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1EB8B8C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EB8BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EB8BA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB8C84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1EB8C84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) == 0) goto L_1EB8C84;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x18);
                goto L_1EB8BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x22);
            x23 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x18);
            L_1EB8BDC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EB8BEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1EB8BEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB8C84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1EB8C84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) == 0) goto L_1EB8C84;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1EB8C84;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.<RenameFleetButtonClick>b__26_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(x20, x21, x23, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x88) + 0x1C), x0, 0, 0); // tail call
            return;
            L_1EB8C70:
            return;
            L_1EB8C84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB8C88 Offset: 0x1EB8C88
        private bool ShowRenameFleetButton()
        {
            if ((*(0x3B0A7B4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB8CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7B4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB8CBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB8CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Fleet>k__BackingField;
            L_1EB8CD0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1EB8CE8 Offset: 0x1EB8CE8
        private void DisbandFleetButtonClick()
        {
            if ((*(0x3B0A7B5) & 1) != 0) {
                x19 = this;
                goto L_1EB8D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.DisbandFleetButtonClickConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Disband fleet" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure?" /* string literal */);
            *(0x3B0A7B5) = 1;
            L_1EB8D38:
            t1 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowDisbandFleetButton(this);
            if ((t1 & 1) == 0) goto L_1EB8DE8;
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1EB8D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1EB8D6C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EB8DF4;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.FleetPopupMenu.DisbandFleetButtonClickConfirm()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB8DF4;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Are you sure?" /* string literal */, 2, x0, 1, "Disband fleet" /* string literal */, 0x202); // tail call
            return;
            L_1EB8DE8:
            return;
            L_1EB8DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB8DF8 Offset: 0x1EB8DF8
        private bool ShowDisbandFleetButton()
        {
            if ((*(0x3B0A7B6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB8E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7B6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB8E2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB8E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Fleet>k__BackingField;
            L_1EB8E40:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1EB8E58 Offset: 0x1EB8E58
        private void DisbandFleetButtonClickConfirm(MessageBoxScreen sender, MessageBoxResult result)
        {
            if ((*(0x3B0A7B7) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                goto L_1EB8E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A7B7) = 1;
            L_1EB8E88:
            if (result != 1) goto L_1EB8EC0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB8EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = this.<Fleet>k__BackingField;
            L_1EB8EAC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.DisbandPlayerFleet(x19); // tail call
            return;
            L_1EB8EC0:
            return;
        }

        // RVA: 0x1EB8ECC Offset: 0x1EB8ECC
        private bool PopupMenu_Opening(PopupMenu sender)
        {
            Pixelfactor.IP.UI.Controls.FleetPopupMenu.RefreshButtons(this);
            return 1;
        }

        // RVA: 0x1EB8EE0 Offset: 0x1EB8EE0
        private void RefreshButtons()
        {
            if ((*(0x3B0A7B8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EB8F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7B8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EB8F14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.OrdersButton;
                goto L_1EB8F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.OrdersButton;
            L_1EB8F28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB8F6C;
            if (this.OrdersButton == 0) {
                x0 = this.OrdersButton;
                goto L_1EB90E0;
            }
            t2 = UnityEngine.Component.get_gameObject(this.OrdersButton);
            t3 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowOrdersButton(this);
            if (t2 == 0) {
                x0 = t3;
                goto L_1EB90E0;
            }
            UnityEngine.GameObject.SetActive(t2, (t3 & 1));
            L_1EB8F6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ViewFleetButton;
                goto L_1EB8F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ViewFleetButton;
            L_1EB8F80:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EB8FC4;
            if (this.ViewFleetButton == 0) {
                x0 = this.ViewFleetButton;
                goto L_1EB90E0;
            }
            t5 = UnityEngine.Component.get_gameObject(this.ViewFleetButton);
            t6 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowViewFleetButton(this);
            if (t5 == 0) {
                x0 = t6;
                goto L_1EB90E0;
            }
            UnityEngine.GameObject.SetActive(t5, (t6 & 1));
            L_1EB8FC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SplitFleetButton;
                goto L_1EB8FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SplitFleetButton;
            L_1EB8FD8:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1EB901C;
            if (this.SplitFleetButton == 0) {
                x0 = this.SplitFleetButton;
                goto L_1EB90E0;
            }
            t8 = UnityEngine.Component.get_gameObject(this.SplitFleetButton);
            t9 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowSplitFleetButton(this);
            if (t8 == 0) {
                x0 = t9;
                goto L_1EB90E0;
            }
            UnityEngine.GameObject.SetActive(t8, (t9 & 1));
            L_1EB901C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ClearOrdersButton;
                goto L_1EB9030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ClearOrdersButton;
            L_1EB9030:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_1EB9074;
            if (this.ClearOrdersButton == 0) {
                x0 = this.ClearOrdersButton;
                goto L_1EB90E0;
            }
            t11 = UnityEngine.Component.get_gameObject(this.ClearOrdersButton);
            t12 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowClearOrdersButton(this);
            if (t11 == 0) {
                x0 = t12;
                goto L_1EB90E0;
            }
            UnityEngine.GameObject.SetActive(t11, (t12 & 1));
            L_1EB9074:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.EnterFleetButton;
                goto L_1EB9088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.EnterFleetButton;
            L_1EB9088:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1EB90D4;
            if (this.EnterFleetButton == 0) {
                x0 = this.EnterFleetButton;
                goto L_1EB90E0;
            }
            t14 = UnityEngine.Component.get_gameObject(this.EnterFleetButton);
            t15 = Pixelfactor.IP.UI.Controls.FleetPopupMenu.ShowEnterFleetButton(this);
            if (t14 == 0) {
                x0 = t15;
                goto L_1EB90E0;
            }
            UnityEngine.GameObject.SetActive(t14, (t15 & 1)); // tail call
            return;
            L_1EB90D4:
            return;
            L_1EB90E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB8220 Offset: 0x1EB8220
        private bool ShowOrdersButton()
        {
            if ((*(0x3B0A7B9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB8254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7B9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB8254:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB8268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Fleet>k__BackingField;
            L_1EB8268:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1EB8508 Offset: 0x1EB8508
        private bool ShowViewFleetButton()
        {
            if ((*(0x3B0A7BA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB8548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen));
            *(0x3B0A7BA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB8548:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB855C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Fleet>k__BackingField;
            L_1EB855C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EB85E4;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1EB8590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB8590:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB860C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1EB860C;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (t2 == 0) goto L_1EB85DC;
            if (MEM8(MEM64(t2) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen) + 0x12C)) {
                x10 = MEM8(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen) + 0x12C);
                x8 = typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen);
                x9 = MEM64(t2);
                goto L_1EB85EC;
            }
            L_1EB85DC:
            x0 = 1;
            goto L_1EB8600;
            L_1EB85E4:
            x0 = 0;
            goto L_1EB8600;
            L_1EB85EC:
            x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) != x8 ? 1 : 0);
            L_1EB8600:
            return x0;
            L_1EB860C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB87A0 Offset: 0x1EB87A0
        private bool ShowSplitFleetButton()
        {
            if ((*(0x3B0A7BB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB87D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7BB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB87D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Fleet>k__BackingField;
                goto L_1EB87E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Fleet>k__BackingField;
            L_1EB87E8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB8810;
            return Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.CanSplitFleet(this.<Fleet>k__BackingField); // tail call
            L_1EB8810:
            return 0;
        }

        // RVA: 0x1EB8850 Offset: 0x1EB8850
        private bool ShowClearOrdersButton()
        {
            if ((*(0x3B0A7BC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB8884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7BC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB8884:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Fleet>k__BackingField;
                goto L_1EB8898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Fleet>k__BackingField;
            L_1EB8898:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB88C4;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_1EB88D4;
            }
            return Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(this.<Fleet>k__BackingField); // tail call
            L_1EB88C4:
            return 0;
            L_1EB88D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB834C Offset: 0x1EB834C
        private bool ShowEnterFleetButton()
        {
            if ((*(0x3B0A7BD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB838C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A7BD) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB838C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Fleet>k__BackingField;
                goto L_1EB83A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Fleet>k__BackingField;
            L_1EB83A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB83F8;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_1EB8408;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.<Fleet>k__BackingField);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t2;
                goto L_1EB83E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t2;
            L_1EB83E4:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitFromCurrentUnit(x19); // tail call
            L_1EB83F8:
            return 0;
            L_1EB8408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB8480 Offset: 0x1EB8480
        private bool ShowFleetSettingsButton()
        {
            if ((*(0x3B0A7BE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB84B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7BE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB84B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB84C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Fleet>k__BackingField;
            L_1EB84C8:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1EB8684 Offset: 0x1EB8684
        private bool ShowFleetCargoButton()
        {
            if ((*(0x3B0A7BF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB86B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7BF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB86B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<Fleet>k__BackingField;
                goto L_1EB86CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<Fleet>k__BackingField;
            L_1EB86CC:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1EB90E4 Offset: 0x1EB90E4
        private void Update()
        {
            if ((*(0x3B0A7C0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB9118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7C0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB9118:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Fleet>k__BackingField;
                goto L_1EB912C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Fleet>k__BackingField;
            L_1EB912C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB9170;
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t2 <= (this.lastSetNameTime + ?)) goto L_1EB9170;
            Pixelfactor.IP.UI.Controls.FleetPopupMenu.Refresh(this);
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.lastSetNameTime = t3;
            L_1EB9170:
            return;
        }

        // RVA: 0x1EB917C Offset: 0x1EB917C
        public void Refresh()
        {
            if ((*(0x3B0A7C1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB91B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7C1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB91B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Fleet>k__BackingField;
                goto L_1EB91C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Fleet>k__BackingField;
            L_1EB91C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB9214;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_1EB9220;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(this.<Fleet>k__BackingField, 1);
            if (this.FleetNameLabel == 0) {
                x0 = t2;
                goto L_1EB9220;
            }
            goto MEM64(MEM64(this.FleetNameLabel) + 0x558); // indirect jump / switch
            L_1EB9214:
            return;
            L_1EB9220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB9224 Offset: 0x1EB9224
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EB922C Offset: 0x1EB922C
        private void <RenameFleetButtonClick>b__26_0(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_1EB924C;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                x1 = handler;
                x2 = rename;
                x3 = newName;
                goto L_1EB9254;
            }
            MEM64(this.<Fleet>k__BackingField + 0x88) = newName;
            IL2CPP_WRITE_BARRIER((this.<Fleet>k__BackingField + 0x88), newName); // tail call
            return;
            L_1EB924C:
            return;
            L_1EB9254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
