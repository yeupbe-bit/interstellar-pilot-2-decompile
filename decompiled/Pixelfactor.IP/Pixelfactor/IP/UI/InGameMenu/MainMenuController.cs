// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.InGameMenu
// TypeDefIndex: 885
// ============================================================================
namespace Pixelfactor.IP.UI.InGameMenu
{
    public class MainMenuController : MonoBehaviour
    {
        // ---- Fields ----
        public Button HypersleepButton; // 0x18
        public Button ScannerButton; // 0x20
        public Button ViewOptionsButton; // 0x28

        // ---- Methods ----

        // RVA: 0x1EB2764 Offset: 0x1EB2764
        private void Awake()
        {
            if ((*(0x3B0A774) & 1) != 0) {
                x19 = this;
                goto L_1EB27AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.MainMenuController.ScannerButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.MainMenuController.ViewOptionsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A774) = 1;
            L_1EB27AC:
            if (this.HypersleepButton == 0) {
                x0 = this.HypersleepButton;
                goto L_1EB2880;
            }
            t1 = UnityEngine.Component.get_gameObject(this.HypersleepButton);
            t2 = Pixelfactor.IP.Engine.Hypersleep.HypersleepHelper.ShouldShowHypersleepOption();
            if (t1 == 0) {
                x0 = t2;
                goto L_1EB2880;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (this.ScannerButton == 0) goto L_1EB2880;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB2880;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.MainMenuController.ScannerButtonClick()));
            if (MEM64(this.ScannerButton + 0xF8) == 0) goto L_1EB2880;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScannerButton + 0xF8), x0);
            if (this.ViewOptionsButton == 0) goto L_1EB2880;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB2880;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.MainMenuController.ViewOptionsButtonClick()));
            if (MEM64(this.ViewOptionsButton + 0xF8) == 0) goto L_1EB2880;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewOptionsButton + 0xF8), x0); // tail call
            return;
            L_1EB2880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2884 Offset: 0x1EB2884
        private void Refresh()
        {
            if ((*(0x3B0A775) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB28B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A775) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB28B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.ViewOptionsButton;
                goto L_1EB28CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.ViewOptionsButton;
            L_1EB28CC:
            if (*(0x3B067FB) != 0) goto L_1EB28EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB28EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB2900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB2900:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB293C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1EB293C;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB293C;
            }
            if (x19 == 0) {
                x0 = t1;
                goto L_1EB293C;
            }
            UnityEngine.UI.Selectable.set_interactable(x19, MEM8(t1 + 0x30)); // tail call
            return;
            L_1EB293C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2940 Offset: 0x1EB2940
        private void ScannerButtonClick()
        {
            if ((*(0x3B0A776) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB2970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A776) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB2970:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB2980;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB2980:
            if (*(0x3B067FB) != 0) goto L_1EB29A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB29A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB29B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB29B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB29DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1EB29DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118);
                goto L_1EB29DC;
            }
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.Show(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118)); // tail call
            return;
            L_1EB29DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2B24 Offset: 0x1EB2B24
        private void ViewOptionsButtonClick()
        {
            if ((*(0x3B0A777) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB2B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A777) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB2B54:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB2B64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB2B64:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1EB2B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1EB2B84:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB2B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB2B98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB2C78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1EB2C78;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB2C78;
            }
            if (MEM8(t1 + 0x30) == 0) goto L_1EB2C30;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB2BD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB2BD0:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1EB2BEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_1EB2BEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB2C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB2C00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB2C78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1EB2C78;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xD8) == 0) goto L_1EB2C78;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xD8) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xD8) + 0x18);
                goto L_1EB2C78;
            }
            Pixelfactor.IP.UI.Controls.ModalWindow.ToggleActive(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xD8) + 0x18)); // tail call
            return;
            L_1EB2C30:
            if (*(0x3B067FC) != 0) goto L_1EB2C50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB2C50:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EB2C78;
            }
            Pixelfactor.IP.UI.UIController.OnDeniedUIOption(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8))); // tail call
            return;
            L_1EB2C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2CB0 Offset: 0x1EB2CB0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
