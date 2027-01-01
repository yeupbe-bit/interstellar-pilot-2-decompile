// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 326
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class DockingBayButtonController : MonoBehaviour
    {
        // ---- Fields ----
        public ScreenDeactivateType ButtonDeactivateType; // 0x18
        private int oldDockedShipsCount; // 0x1C
        public Button Button; // 0x20
        public Unit Unit; // 0x28
        public Text DockedShipsLabelObsolete; // 0x30
        public TextMeshProUGUI DockedShipsLabel; // 0x38

        // ---- Methods ----

        // RVA: 0x21585A8 Offset: 0x21585A8
        private void Awake()
        {
            if ((*(0x3B0BFD6) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21585EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFD6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21585EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.Button;
                goto L_2158604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x20);
            x21 = this.Button;
            L_2158604:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_2158648;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.Button = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_2158648:
            return;
        }

        // RVA: 0x2158658 Offset: 0x2158658
        private void Start()
        {
            if ((*(0x3B0BFD7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21586A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DockingBayButtonController.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0BFD7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21586A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Button;
                goto L_21586B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Button;
            L_21586B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2158724;
            if (this.Button == 0) {
                x0 = t1;
                goto L_2158730;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2158730;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DockingBayButtonController.ButtonClick()));
            if (MEM64(this.Button + 0xF8) == 0) goto L_2158730;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.Button + 0xF8), x0); // tail call
            return;
            L_2158724:
            return;
            L_2158730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158734 Offset: 0x2158734
        private void ButtonClick()
        {
            if ((*(0x3B0BFD8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2158774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BFD8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2158774:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.Unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2158790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.Unit;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2158790:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(x19);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21587B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21587B4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_2158818;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_21587E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21587E8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2158824;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowDockedShipsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x19); // tail call
            return;
            L_2158818:
            return;
            L_2158824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158828 Offset: 0x2158828
        private void Update()
        {
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.RefreshButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.RefreshCountLabel(this); // tail call
            return;
        }

        // RVA: 0x2158840 Offset: 0x2158840
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.RefreshButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.RefreshCountLabel(this); // tail call
            return;
        }

        // RVA: 0x215892C Offset: 0x215892C
        private void RefreshCountLabel()
        {
            if ((*(0x3B0BFD9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215898C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Hangar ({0})" /* string literal */);
            *(0x3B0BFD9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_215898C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21589A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_21589A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2158AA0;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_2158BDC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(this.Unit);
            if ((t2 & 1) == 0) goto L_2158AA0;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_2158BDC;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t2;
                goto L_2158BDC;
            }
            if (MEM64(MEM64(this.Unit + 0x88) + 0x110) == 0) {
                x0 = MEM64(MEM64(this.Unit + 0x88) + 0x110);
                goto L_2158BDC;
            }
            t3 = Pixelfactor.IP.Engine.UnitHangar.get_DockedUnitCount(MEM64(MEM64(this.Unit + 0x88) + 0x110));
            if (t3 == this.oldDockedShipsCount) goto L_2158AAC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                x21 = this.DockedShipsLabel;
                goto L_2158A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            x21 = this.DockedShipsLabel;
            L_2158A0C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 < 1) {
                x0 = t4;
                goto L_2158AC0;
            }
            if ((t4 & 1) == 0) {
                x22 = &slot("Hangar ({0})" /* string literal */);
                x23 = &slot(typeof(int));
                goto L_2158AD8;
            }
            if (this.DockedShipsLabel == 0) {
                x0 = this.DockedShipsLabel;
                goto L_2158BDC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.DockedShipsLabel) + 0x2A8))(this.DockedShipsLabel, MEM64(MEM64(this.DockedShipsLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            local_c = x20;
            il2cpp_helper_0xB0EA88(typeof(int));
            t6 = System.String.Format("Hangar ({0})" /* string literal */, x0);
            if (this.DockedShipsLabel == 0) {
                x0 = t6;
                goto L_2158BDC;
            }
            x1 = t6;
            x2 = MEM64(MEM64(this.DockedShipsLabel) + 0x560);
            x21 = this.DockedShipsLabel;
            x9 = MEM64(MEM64(this.DockedShipsLabel) + 0x558);
            goto L_2158B3C;
            L_2158AA0:
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.SetDefaultLabelText(this);
            this.oldDockedShipsCount = 0;
            L_2158AAC:
            return;
            L_2158AC0:
            if ((x0 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2158B48;
            }
            x0 = typeof(Pixelfactor.IP.Engine.GameController);
            x21 = this.DockedShipsLabel;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_2158B50;
            L_2158AD8:
            if (this.DockedShipsLabelObsolete == 0) {
                x0 = this.DockedShipsLabelObsolete;
                goto L_2158BDC;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.DockedShipsLabelObsolete) + 0x2A8))(this.DockedShipsLabelObsolete, MEM64(MEM64(this.DockedShipsLabelObsolete) + 0x2B0), x2, x3, x4, x5, x6, x7);
            local_8 = x20;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t8 = System.String.Format(MEM64(x22), x0);
            if (this.DockedShipsLabelObsolete == 0) {
                x0 = t8;
                goto L_2158BDC;
            }
            x1 = t8;
            x2 = MEM64(MEM64(this.DockedShipsLabelObsolete) + 0x5F0);
            x21 = this.DockedShipsLabelObsolete;
            x9 = MEM64(MEM64(this.DockedShipsLabelObsolete) + 0x5E8);
            L_2158B3C:
            t9 = INDIRECT_CALL(x9)(x21, x1, x2, x3, x4, x5, x6, x7);
            goto L_2158BD4;
            L_2158B48:
            x0 = MEM64(x22);
            x21 = this.DockedShipsLabelObsolete;
            L_2158B50:
            if (MEM32(x0 + 0xE0) != 0) goto L_2158B5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2158B5C:
            if (*(0x3B07B16) != 0) goto L_2158B7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2158B7C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2158B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2158B90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2158BDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2158BDC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) == 0) goto L_2158BDC;
            if (x21 == 0) goto L_2158BDC;
            t10 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2A8))(x21, MEM64(MEM64(x21) + 0x2B0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.SetDefaultLabelText(this);
            L_2158BD4:
            this.oldDockedShipsCount = x20;
            goto L_2158AAC;
            L_2158BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158C94 Offset: 0x2158C94
        private void Reset()
        {
            Pixelfactor.IP.UI.Screens.DockingBayButtonController.SetDefaultLabelText(this);
            this.oldDockedShipsCount = 0;
            return;
        }

        // RVA: 0x2158BE0 Offset: 0x2158BE0
        private void SetDefaultLabelText()
        {
            if ((*(0x3B0BFDA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2158C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Hangar" /* string literal */);
            *(0x3B0BFDA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2158C20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DockedShipsLabel;
                goto L_2158C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DockedShipsLabel;
            L_2158C34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot("Hangar" /* string literal */);
                goto L_2158C6C;
            }
            if (this.DockedShipsLabel == 0) {
                x0 = this.DockedShipsLabel;
                goto L_2158C90;
            }
            goto L_2158C84;
            L_2158C6C:
            if (this.DockedShipsLabelObsolete == 0) {
                x0 = this.DockedShipsLabelObsolete;
                goto L_2158C90;
            }
            L_2158C84:
            goto MEM64(MEM64(this.DockedShipsLabelObsolete) + 0x5E8); // indirect jump / switch
            L_2158C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158858 Offset: 0x2158858
        private void RefreshButtonInteractable()
        {
            if ((*(0x3B0BFDB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_215888C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFDB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_215888C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Button;
                goto L_21588A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Button;
            L_21588A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21588F8;
            if (this.ButtonDeactivateType == 0) {
                x20 = this.Button;
                goto L_2158904;
            }
            if (this.Button == 0) {
                x0 = t1;
                goto L_2158928;
            }
            t2 = UnityEngine.Component.get_gameObject(this.Button);
            t3 = Pixelfactor.IP.UI.Screens.DockingBayButtonController.ShouldButtonBeEnabled(this);
            if (t2 == 0) {
                x0 = t3;
                goto L_2158928;
            }
            UnityEngine.GameObject.SetActive(t2, (t3 & 1)); // tail call
            return;
            L_21588F8:
            return;
            L_2158904:
            t4 = Pixelfactor.IP.UI.Screens.DockingBayButtonController.ShouldButtonBeEnabled(this);
            if (x20 == 0) {
                x0 = t4;
                goto L_2158928;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t4 & 1)); // tail call
            return;
            L_2158928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158CAC Offset: 0x2158CAC
        public bool ShouldButtonBeEnabled()
        {
            if ((*(0x3B0BFDC) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2158D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BFDC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2158D00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2158D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_2158D14:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2158EAC;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_2158F44;
            }
            if (MEM8(this.Unit + 0x30) == 0) goto L_2158EAC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2158D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2158D50:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2158D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2158D70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2158D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2158D84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2158F44;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2158F44;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_2158F44;
            }
            if (MEM8(t2 + 0x1C) == 0) goto L_2158EAC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.Unit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2158DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.Unit;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2158DC8:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_2158DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_2158DEC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2158EAC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2158E10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2158E10:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2158E2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2158E2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2158E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2158E40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2158F44;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_2158E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_2158E6C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_2158EAC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2158E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.Unit;
            L_2158E94:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAsPlayer(x20);
            if ((t7 & 1) == 0) goto L_2158EC4;
            x0 = 1;
            goto L_2158EB0;
            L_2158EAC:
            x0 = 0;
            L_2158EB0:
            return x0;
            L_2158EC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2158ED4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2158ED4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2158EF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2158EF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2158F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2158F04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2158F44;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_2158F44;
            }
            if (MEM64(t8 + 0xA0) == 0) {
                x0 = MEM64(t8 + 0xA0);
                goto L_2158F44;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(t8 + 0xA0), this.Unit, 0); // tail call
            L_2158F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158F48 Offset: 0x2158F48
        public void .ctor()
        {
            this.oldDockedShipsCount = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
