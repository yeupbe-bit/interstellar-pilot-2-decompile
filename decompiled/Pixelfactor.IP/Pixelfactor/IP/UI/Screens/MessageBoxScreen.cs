// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 334
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class MessageBoxScreen : ScreenBase
    {
        // ---- Fields ----
        public ScrollRect TextScrollRect; // 0xA8
        public RectTransform AutoSizeTarget; // 0xB0
        public float MinHeight; // 0xB8
        public float MaxHeight; // 0xBC
        public float MinWidth; // 0xC0
        public float MaxWidth; // 0xC4
        public int MinSizeCharacters; // 0xC8
        public int MaxSizeCharacters; // 0xCC
        public MessageBoxIconSettings IconSettings; // 0xD0
        public Image IconImage; // 0xD8
        public GameObject IconRoot; // 0xE0
        private MessageBoxIcon icon; // 0xE8
        private MessageBoxButtons buttons; // 0xEC
        public Button CancelButton; // 0xF0
        private MessageBoxResult currentResult; // 0xF8
        private MessageBoxScreen.PanelDeactivateArgs deactivateArgs; // 0x100
        public Button OkButton; // 0x108
        public TextMeshProUGUI TextLabel; // 0x110
        public Text TitleLabel; // 0x118
        private MessageBoxScreen.MessageBoxDismissedHandler Dismissed; // 0x120
        private bool cancelDismiss; // 0x128

        // ---- Methods ----

        // RVA: 0x2159928 Offset: 0x2159928
        public void add_Dismissed(MessageBoxScreen.MessageBoxDismissedHandler value)
        {
            if ((*(0x3B0BFE2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_215995C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            *(0x3B0BFE2) = 1;
            L_215995C:
            x20 = (this + 0x120);
            x21 = this.Dismissed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_215996C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2159994;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21599C0;
            }
            x8 = t1;
            L_2159994:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_215996C;
            }
            return;
            L_21599C0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21599C8 Offset: 0x21599C8
        public void remove_Dismissed(MessageBoxScreen.MessageBoxDismissedHandler value)
        {
            if ((*(0x3B0BFE3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21599FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            *(0x3B0BFE3) = 1;
            L_21599FC:
            x20 = (this + 0x120);
            x21 = this.Dismissed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_2159A0C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2159A34;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2159A60;
            }
            x8 = t1;
            L_2159A34:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2159A0C;
            }
            return;
            L_2159A60:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2159A68 Offset: 0x2159A68
        public string get_Text()
        {
            if (this.TextLabel == 0) {
                x0 = this.TextLabel;
                goto L_2159A88;
            }
            goto MEM64(MEM64(this.TextLabel) + 0x548); // indirect jump / switch
            L_2159A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2159A8C Offset: 0x2159A8C
        public void set_Text(string value)
        {
            if (this.TextLabel == 0) {
                x0 = this.TextLabel;
                x1 = value;
                goto L_2159AAC;
            }
            goto MEM64(MEM64(this.TextLabel) + 0x558); // indirect jump / switch
            L_2159AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2159AB0 Offset: 0x2159AB0
        public MessageBoxIcon get_Icon()
        {
            return this.icon;
        }

        // RVA: 0x2159AB8 Offset: 0x2159AB8
        public void set_Icon(MessageBoxIcon value)
        {
            if (this.icon != value) {
                x0 = this;
                x1 = value;
                goto L_2159AC8;
            }
            return;
            L_2159AC8:
            this.icon = value;
        }

        // RVA: 0x2159AD0 Offset: 0x2159AD0
        private void ApplyIcon()
        {
            if (this.IconRoot == 0) {
                x0 = this.IconRoot;
                goto L_2159BA8;
            }
            UnityEngine.GameObject.SetActive(this.IconRoot, (this.icon != 0 ? 1 : 0));
            if ((this.icon - 1) > 4) goto L_2159BA0;
            goto (0x2159b1c + MEM8(0x2b4533e[(this.icon - 1)])); // indirect jump / switch
            L_2159BA0:
            return;
            L_2159BA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2159BAC Offset: 0x2159BAC
        public MessageBoxButtons get_Buttons()
        {
            return this.buttons;
        }

        // RVA: 0x2159BB4 Offset: 0x2159BB4
        public void set_Buttons(MessageBoxButtons value)
        {
            if (this.buttons != value) {
                x0 = this;
                x1 = value;
                goto L_2159BC4;
            }
            return;
            L_2159BC4:
            this.buttons = value;
        }

        // RVA: 0x2159CCC Offset: 0x2159CCC
        public bool get_CancelDismiss()
        {
            return this.cancelDismiss;
        }

        // RVA: 0x2159CD4 Offset: 0x2159CD4
        public void set_CancelDismiss(bool value)
        {
            this.cancelDismiss = (value & 1);
            return;
        }

        // RVA: 0x2159CE0 Offset: 0x2159CE0
        public MessageBoxResult get_Result()
        {
            return this.currentResult;
        }

        // RVA: 0x2159CE8 Offset: 0x2159CE8
        public void Cancel()
        {
        }

        // RVA: 0x2159D48 Offset: 0x2159D48
        public void Ok()
        {
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.Finish(this, 1); // tail call
            return;
        }

        // RVA: 0x2159D50 Offset: 0x2159D50
        public void Show(MessageBoxScreen.ShowMessageArgs args, MessageBoxScreen.MessageBoxDismissedHandler callback)
        {
            if ((*(0x3B0BFE4) & 1) != 0) {
                x0 = this;
                x1 = args;
                x19 = this;
                x2 = callback;
                x20 = args;
                x21 = callback;
                goto L_2159DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Message box shown with no result" /* string literal */);
            *(0x3B0BFE4) = 1;
            L_2159DA0:
            this.cancelDismiss = 1;
            this.currentResult = 0;
            if (args == 0) goto L_2159F28;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.AutoSize(this, MEM64(args + 0x18));
            if (*(0x3B067FC) != 0) goto L_2159DDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2159DDC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2159F28;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_2159F28;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this, 1);
            this.Dismissed = callback;
            IL2CPP_WRITE_BARRIER((this + 0x120), callback);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.TextLabel;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2159E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.TextLabel;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2159E34:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2159E78;
            if (this.TextLabel == 0) {
                x0 = this.TextLabel;
                goto L_2159F28;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TextLabel) + 0x558))(this.TextLabel, MEM64(args + 0x18), MEM64(MEM64(this.TextLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.TextLabel == 0) {
                x0 = this.TextLabel;
                goto L_2159F28;
            }
            TMPro.TMP_Text.set_alignment(this.TextLabel, MEM32(args + 0x28));
            L_2159E78:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.TitleLabel;
                goto L_2159E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.TitleLabel;
            L_2159E8C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2159EF8;
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_2159F28;
            }
            t4 = UnityEngine.Component.get_gameObject(this.TitleLabel);
            t5 = System.String.IsNullOrEmpty(MEM64(args + 0x20));
            if (t4 == 0) {
                x0 = t5;
                goto L_2159F28;
            }
            UnityEngine.GameObject.SetActive(t4, ((-t5) & 1));
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_2159F28;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.TitleLabel) + 0x5E8))(this.TitleLabel, MEM64(args + 0x20), MEM64(MEM64(this.TitleLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_2159EF8:
            Pixelfactor.IP.UI.Extensions.ScrollRectExtensions.ResetScrollPosition(this.TextScrollRect);
            this.icon = MEM64(args + 0x10);
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.ApplyIcon(this);
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.ApplyButtons(this); // tail call
            return;
            L_2159F28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2159F2C Offset: 0x2159F2C
        private void AutoSize(string text)
        {
            if (this.AutoSizeTarget == 0) {
                x0 = this.AutoSizeTarget;
                x1 = text;
                goto L_2159FBC;
            }
            t1 = UnityEngine.RectTransform.get_sizeDelta(this.AutoSizeTarget);
            if (text == 0) {
                x0 = t1;
                goto L_2159FBC;
            }
            if (this.AutoSizeTarget == 0) {
                x0 = this.AutoSizeTarget;
                goto L_2159FBC;
            }
            UnityEngine.RectTransform.set_sizeDelta(this.AutoSizeTarget, 0); // tail call
            return;
            L_2159FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215A160 Offset: 0x215A160
        protected override void awake()
        {
            if ((*(0x3B0BFE5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_215A1A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.Cancel()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.Ok()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0BFE5) = 1;
            L_215A1A8:
            if (this.OkButton == 0) goto L_215A24C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215A24C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.Ok()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_215A24C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_215A24C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215A24C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.Cancel()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_215A24C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_215A24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215A254 Offset: 0x215A254
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            if ((*(0x3B0BFE6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_215A288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFE6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_215A288:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_215A2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_215A2B0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_215A2E4;
            t3 = Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs.Create(x20);
            this.deactivateArgs = t3;
            IL2CPP_WRITE_BARRIER((this + 0x100), t3); // tail call
            return;
            L_215A2E4:
            return;
        }

        // RVA: 0x215A378 Offset: 0x215A378
        protected override void onNotCurrentPanel()
        {
            if (this.deactivateArgs == 0) goto L_215A3A8;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs.SetCanvasGroupsInteractable(this.deactivateArgs, 1);
            MEM64((this + 0x100)) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x100), 0); // tail call
            return;
            L_215A3A8:
            return;
        }

        // RVA: 0x215A3BC Offset: 0x215A3BC
        public override bool AllowNavigateBack()
        {
            return (this.buttons == 1 ? 1 : 0);
        }

        // RVA: 0x2159CF0 Offset: 0x2159CF0
        private void Finish(MessageBoxResult result)
        {
            this.cancelDismiss = 0;
            this.currentResult = result;
            if (this.Dismissed == 0) {
                x1 = result;
                x19 = this;
                goto L_2159D28;
            }
            t1 = INDIRECT_CALL(MEM64(this.Dismissed + 0x18))(MEM64(this.Dismissed + 0x40), this, result, MEM64(this.Dismissed + 0x28), x4, x5, x6, x7);
            if (this.cancelDismiss != 0) goto L_2159D40;
            L_2159D28:
            t2 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t2 & 1) == 0) goto L_2159D40;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_2159D40:
            return;
        }

        // RVA: 0x2159BCC Offset: 0x2159BCC
        private void ApplyButtons()
        {
            if (this.buttons > 3) goto L_2159CC0;
            goto (0x2159bf8 + MEM8(0x2b45343[this.buttons])); // indirect jump / switch
            L_2159CC0:
            return;
        }

        // RVA: 0x215A61C Offset: 0x215A61C
        public void .ctor()
        {
            this.buttons = 1;
            this.MinHeight = *(0x2B45350);
            this.MinSizeCharacters = *(0x2B45370);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
