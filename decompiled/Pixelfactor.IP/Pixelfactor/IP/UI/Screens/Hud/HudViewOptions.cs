// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 704
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudViewOptions : MonoBehaviour
    {
        // ---- Fields ----
        public ModalWindow ModalWindow; // 0x18
        public Toggle ShowStatusBarToggle; // 0x20
        public Toggle ShowComponentsToggle; // 0x28
        public Toggle ShowTargetPanelToggle; // 0x30
        public Toggle ShowTargetsToggle; // 0x38
        public Toggle ShowControlsToggle; // 0x40
        public Toggle ShowDialogToggle; // 0x48
        public Toggle ShowIndicatorsToggle; // 0x50
        public Toggle ShowTargetIndicatorsToggle; // 0x58

        // ---- Methods ----

        // RVA: 0x21FB1D4 Offset: 0x21FB1D4
        private void Awake()
        {
            if ((*(0x3B0C63F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21FB288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ModalWindow_Opening()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowComponentsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowControlsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowDialogToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowIndicatorsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowStatusBarValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowTargetIndicatorsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowTargetPanelValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowTargetsToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ModalWindow.ModalWindowOpeningHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C63F) = 1;
            L_21FB288:
            if (this.ShowStatusBarToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowStatusBarValueChanged()));
            if (MEM64(this.ShowStatusBarToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowStatusBarToggle + 0x110), x0);
            if (this.ShowComponentsToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowComponentsToggleValueChanged()));
            if (MEM64(this.ShowComponentsToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowComponentsToggle + 0x110), x0);
            if (this.ShowTargetPanelToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowTargetPanelValueChanged()));
            if (MEM64(this.ShowTargetPanelToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowTargetPanelToggle + 0x110), x0);
            if (this.ShowTargetsToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowTargetsToggleValueChanged()));
            if (MEM64(this.ShowTargetsToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowTargetsToggle + 0x110), x0);
            if (this.ShowControlsToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowControlsToggleValueChanged()));
            if (MEM64(this.ShowControlsToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowControlsToggle + 0x110), x0);
            if (this.ShowDialogToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowDialogToggleValueChanged()));
            if (MEM64(this.ShowDialogToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowDialogToggle + 0x110), x0);
            if (this.ShowIndicatorsToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowIndicatorsToggleValueChanged()));
            if (MEM64(this.ShowIndicatorsToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowIndicatorsToggle + 0x110), x0);
            if (this.ShowTargetIndicatorsToggle == 0) goto L_21FB52C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21FB52C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ShowTargetIndicatorsToggleValueChanged()));
            if (MEM64(this.ShowTargetIndicatorsToggle + 0x110) == 0) goto L_21FB52C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowTargetIndicatorsToggle + 0x110), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ModalWindow.ModalWindowOpeningHandler));
            if (x0 == 0) goto L_21FB52C;
            Pixelfactor.IP.UI.Controls.ModalWindow.ModalWindowOpeningHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ModalWindow_Opening()));
            if (this.ModalWindow == 0) goto L_21FB52C;
            Pixelfactor.IP.UI.Controls.ModalWindow.add_Opening(this.ModalWindow, x0); // tail call
            return;
            L_21FB52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FB530 Offset: 0x21FB530
        private bool ModalWindow_Opening(ModalWindow sender)
        {
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.RefreshControls(this);
            return 1;
        }

        // RVA: 0x21FB544 Offset: 0x21FB544
        private void RefreshControls()
        {
            if ((*(0x3B0C640) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FB57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C640) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FB57C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ShowStatusBarToggle;
                goto L_21FB590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ShowStatusBarToggle;
            L_21FB590:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_21FB5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_21FB5B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB5C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x20 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x21));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.ShowComponentsToggle;
                goto L_21FB60C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.ShowComponentsToggle;
            L_21FB60C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB620:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x20 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x22));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.ShowTargetPanelToggle;
                goto L_21FB668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.ShowTargetPanelToggle;
            L_21FB668:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB67C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x20 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x23));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.ShowTargetsToggle;
                goto L_21FB6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.ShowTargetsToggle;
            L_21FB6C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB6D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x20 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x27));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.ShowControlsToggle;
                goto L_21FB720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.ShowControlsToggle;
            L_21FB720:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB734;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB734:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x20 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.ShowDialogToggle;
                goto L_21FB77C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.ShowDialogToggle;
            L_21FB77C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB790:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x20 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x29));
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.ShowIndicatorsToggle;
                goto L_21FB7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.ShowIndicatorsToggle;
            L_21FB7D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB7EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x20 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25));
            if (MEM8(x22 + 0xB16) != 0) {
                x19 = this.ShowTargetIndicatorsToggle;
                goto L_21FB834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x19 = this.ShowTargetIndicatorsToggle;
            L_21FB834:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FB848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FB848:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB87C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB87C;
            if (x19 == 0) goto L_21FB87C;
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x19, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2A)); // tail call
            return;
            L_21FB87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FB880 Offset: 0x21FB880
        private void ShowStatusBarValueChanged(bool value)
        {
            if ((*(0x3B0C641) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FB8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C641) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FB8C0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FB8D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FB8D0:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FB8F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FB8F0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FB904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FB904:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB9F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB9F8;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x21) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyShowHeaderSetting();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FB940;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FB940:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FB954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FB954:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB9F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FB9F8;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x30);
                goto L_21FB988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x30);
            L_21FB988:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FB998;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FB998:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB9F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FB9F8;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x21);
                goto L_21FB9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x21);
            L_21FB9C8:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FB9F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FBA94 Offset: 0x21FBA94
        private void ShowComponentsToggleValueChanged(bool value)
        {
            if ((*(0x3B0C642) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FBAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C642) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FBAD4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FBAE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FBAE4:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FBB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FBB04:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FBB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FBB18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBC0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FBC0C;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x22) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyHudComponentsSetting();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FBB54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FBB54:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FBB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FBB68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBC0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FBC0C;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x38);
                goto L_21FBB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x38);
            L_21FBB9C:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FBBAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FBBAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBC0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FBC0C;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x22);
                goto L_21FBBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x22);
            L_21FBBDC:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FBC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FBD28 Offset: 0x21FBD28
        private void ShowTargetPanelValueChanged(bool value)
        {
            if ((*(0x3B0C643) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FBD68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C643) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FBD68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FBD78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FBD78:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FBD98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FBD98:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FBDAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FBDAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBEA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FBEA0;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x23) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyTargetPanelSetting();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FBDE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FBDE8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FBDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FBDFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBEA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FBEA0;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x40);
                goto L_21FBE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x40);
            L_21FBE30:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FBE40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FBE40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBEA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FBEA0;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x23);
                goto L_21FBE70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x23);
            L_21FBE70:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FBEA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FBFBC Offset: 0x21FBFBC
        private void ShowTargetsToggleValueChanged(bool value)
        {
            if ((*(0x3B0C644) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FBFFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C644) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FBFFC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FC00C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FC00C:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FC02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FC02C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FC040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FC040:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC134;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC134;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x27) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyTargetsSetting();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FC07C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FC07C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FC090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FC090:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC134;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FC134;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x48);
                goto L_21FC0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x48);
            L_21FC0C4:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FC0D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FC0D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC134;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC134;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x27);
                goto L_21FC104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x27);
            L_21FC104:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FC134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FC250 Offset: 0x21FC250
        private void ShowControlsToggleValueChanged(bool value)
        {
            if ((*(0x3B0C645) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FC290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C645) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FC290:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FC2A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FC2A0:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FC2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FC2C0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FC2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FC2D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC3C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC3C8;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyControlsSetting();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FC310;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FC310:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FC324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FC324:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC3C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FC3C8;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x50);
                goto L_21FC358;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x50);
            L_21FC358:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FC368;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FC368:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC3C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC3C8;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24);
                goto L_21FC398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24);
            L_21FC398:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FC3C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FC814 Offset: 0x21FC814
        private void ShowDialogToggleValueChanged(bool value)
        {
            if ((*(0x3B0C646) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FC854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C646) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FC854:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FC864;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FC864:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FC884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FC884:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FC898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FC898:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC98C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC98C;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x29) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyDialogSetting();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FC8D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FC8D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FC8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FC8E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC98C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FC98C;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x58);
                goto L_21FC91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x58);
            L_21FC91C:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FC92C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FC92C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC98C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC98C;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x29);
                goto L_21FC95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x29);
            L_21FC95C:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FC98C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FCAA8 Offset: 0x21FCAA8
        private void ShowIndicatorsToggleValueChanged(bool value)
        {
            if ((*(0x3B0C647) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FCAE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C647) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FCAE8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FCAF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FCAF8:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FCB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FCB18:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FCB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FCB2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCC20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCC20;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyIndicatorsSetting();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FCB68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FCB68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FCB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FCB7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCC20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FCC20;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x60);
                goto L_21FCBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x60);
            L_21FCBB0:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FCBC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FCBC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCC20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCC20;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25);
                goto L_21FCBF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25);
            L_21FCBF0:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FCC20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FCFC4 Offset: 0x21FCFC4
        private void ShowTargetIndicatorsToggleValueChanged(bool value)
        {
            if ((*(0x3B0C648) & 1) != 0) {
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = value;
                goto L_21FD004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0C648) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FD004:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FD014;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FD014:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FD034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FD034:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FD048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FD048:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD13C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FD13C;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2A) = (value & 1);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyTargetIndicatorsSettings();
            if (MEM8(x21 + 0xB16) != 0) goto L_21FD084;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FD084:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FD098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FD098:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD13C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) == 0) goto L_21FD13C;
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x68);
                goto L_21FD0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x38) + 0x68);
            L_21FD0CC:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FD0DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FD0DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD13C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FD13C;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2A);
                goto L_21FD10C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2A);
            L_21FD10C:
            t1 = Pixelfactor.IP.Helper.BoolToInt((x19 != 0 ? 1 : 0));
            UnityEngine.PlayerPrefs.SetInt(x20, t1);
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
            L_21FD13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FD258 Offset: 0x21FD258
        public void ApplyPlayerPrefs()
        {
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.RefreshControls(this);
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyShowHeaderSetting();
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyTargetsSetting();
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyHudComponentsSetting();
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyTargetPanelSetting();
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyControlsSetting();
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyDialogSetting();
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyIndicatorsSetting();
            Pixelfactor.IP.UI.Screens.Hud.HudViewOptions.ApplyTargetIndicatorsSettings(); // tail call
            return;
        }

        // RVA: 0x21FB9FC Offset: 0x21FB9FC
        private static void ApplyShowHeaderSetting()
        {
            if ((*(0x3B0C649) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FBA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C649) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FBA2C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FBA3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FBA3C:
            if (*(0x3B067FB) != 0) goto L_21FBA5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FBA5C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FBA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FBA70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FBA90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FBA90;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshHudPadder(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480)); // tail call
            return;
            L_21FBA90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FBC10 Offset: 0x21FBC10
        private static void ApplyHudComponentsSetting()
        {
            if ((*(0x3B0C64A) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FBC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C64A) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FBC4C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FBC5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FBC5C:
            if (*(0x3B067FB) != 0) goto L_21FBC7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FBC7C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FBC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FBC90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FBD24;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FBD24;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FBCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FBCC0:
            if (*(0x3B07B16) != 0) goto L_21FBCE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FBCE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FBCF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FBCF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBD24;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FBD24;
            if (x19 == 0) goto L_21FBD24;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 6, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x22)); // tail call
            return;
            L_21FBD24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FBEA4 Offset: 0x21FBEA4
        private static void ApplyTargetPanelSetting()
        {
            if ((*(0x3B0C64B) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FBEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C64B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FBEE0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FBEF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FBEF0:
            if (*(0x3B067FB) != 0) goto L_21FBF10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FBF10:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FBF24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FBF24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FBFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FBFB8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FBF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FBF54:
            if (*(0x3B07B16) != 0) goto L_21FBF74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FBF74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FBF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FBF88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FBFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FBFB8;
            if (x19 == 0) goto L_21FBFB8;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 0, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x23)); // tail call
            return;
            L_21FBFB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FC138 Offset: 0x21FC138
        private static void ApplyTargetsSetting()
        {
            if ((*(0x3B0C64C) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FC174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C64C) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FC174:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FC184;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FC184:
            if (*(0x3B067FB) != 0) goto L_21FC1A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FC1A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FC1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FC1B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FC24C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FC24C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FC1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FC1E8:
            if (*(0x3B07B16) != 0) goto L_21FC208;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FC208:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FC21C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FC21C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC24C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC24C;
            if (x19 == 0) goto L_21FC24C;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 7, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x27)); // tail call
            return;
            L_21FC24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FC3CC Offset: 0x21FC3CC
        private static void ApplyControlsSetting()
        {
            if ((*(0x3B0C64D) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FC410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C64D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FC410:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FC420;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FC420:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21FC440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21FC440:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FC454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FC454:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FC810;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FC484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FC484:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_21FC4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_21FC4A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FC4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FC4B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC810;
            if (x19 == 0) goto L_21FC810;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 13, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FC4FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FC4FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FC510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FC510:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FC810;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FC544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FC544:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FC558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FC558:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC810;
            if (x19 == 0) goto L_21FC810;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 2, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FC59C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FC59C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FC5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FC5B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FC810;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FC5E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FC5E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FC5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FC5F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC810;
            if (x19 == 0) goto L_21FC810;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 11, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FC63C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FC63C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FC650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FC650:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FC810;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FC684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FC684:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FC698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FC698:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC810;
            if (x19 == 0) goto L_21FC810;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 1, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FC6DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FC6DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FC6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FC6F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FC810;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FC724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FC724:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FC738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FC738:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC810;
            if (x19 == 0) goto L_21FC810;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 12, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FC77C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FC77C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FC790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FC790:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FC810;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FC7C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FC7C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FC7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FC7D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FC810;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FC810;
            if (x19 == 0) goto L_21FC810;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 0x11, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x24)); // tail call
            return;
            L_21FC810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FC990 Offset: 0x21FC990
        private static void ApplyDialogSetting()
        {
            if ((*(0x3B0C64E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FC9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C64E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FC9CC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FC9DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FC9DC:
            if (*(0x3B067FB) != 0) goto L_21FC9FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FC9FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FCA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FCA10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FCAA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FCAA4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FCA40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FCA40:
            if (*(0x3B07B16) != 0) goto L_21FCA60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FCA60:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FCA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FCA74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCAA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCAA4;
            if (x19 == 0) goto L_21FCAA4;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 14, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x29)); // tail call
            return;
            L_21FCAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FCC24 Offset: 0x21FCC24
        private static void ApplyIndicatorsSetting()
        {
            if ((*(0x3B0C64F) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FCC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C64F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FCC64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FCC74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FCC74:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21FCC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21FCC94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FCCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FCCA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FCFC0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FCCD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FCCD8:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_21FCCF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_21FCCF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FCD0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FCD0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCFC0;
            if (x19 == 0) goto L_21FCFC0;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 5, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FCD50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FCD50:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FCD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FCD64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FCFC0;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FCD98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FCD98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FCDAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FCDAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCFC0;
            if (x19 == 0) goto L_21FCFC0;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 3, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FCDF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FCDF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FCE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FCE04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FCFC0;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FCE38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FCE38:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FCE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FCE4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCFC0;
            if (x19 == 0) goto L_21FCFC0;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 4, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FCE90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FCE90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FCEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FCEA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FCFC0;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FCED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FCED8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FCEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FCEEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCFC0;
            if (x19 == 0) goto L_21FCFC0;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 15, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25));
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FCF30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FCF30:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FCF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FCF44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FCFC0;
            if (MEM8(x23 + 0xB16) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                goto L_21FCF78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            L_21FCF78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FCF8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FCF8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FCFC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FCFC0;
            if (x19 == 0) goto L_21FCFC0;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 0x10, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x25)); // tail call
            return;
            L_21FCFC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FD140 Offset: 0x21FD140
        private static void ApplyTargetIndicatorsSettings()
        {
            if ((*(0x3B0C650) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FD17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C650) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FD17C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FD18C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FD18C:
            if (*(0x3B067FB) != 0) goto L_21FD1AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FD1AC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FD1C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FD1C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FD254;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FD254;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FD1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC8);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FD1F0:
            if (*(0x3B07B16) != 0) goto L_21FD210;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FD210:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FD224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FD224:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD254;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21FD254;
            if (x19 == 0) goto L_21FD254;
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentActive(x19, 8, MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2A)); // tail call
            return;
            L_21FD254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FD284 Offset: 0x21FD284
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
