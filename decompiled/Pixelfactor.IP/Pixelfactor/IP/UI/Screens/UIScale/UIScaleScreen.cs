// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UIScale
// TypeDefIndex: 413
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UIScale
{
    public class UIScaleScreen : ScreenBase
    {
        // ---- Fields ----
        public SineTargetScaler AdjustmentSliderAnimationScaler; // 0xA8
        public Slider AdjustmentSlider; // 0xB0
        public Button ConfirmButton; // 0xB8
        private bool hasInitialised; // 0xC0
        public GameObject AdjustmentObjectsRoot; // 0xC8
        private bool isConfirming; // 0xD0
        private float confirmExpireTime; // 0xD4
        public float ConfirmTimeoutTime; // 0xD8

        // ---- Methods ----

        // RVA: 0x21908EC Offset: 0x21908EC
        protected override void awake()
        {
            if ((*(0x3B0C1ED) & 1) != 0) {
                x19 = this;
                goto L_2190924;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.ConfirmButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C1ED) = 1;
            L_2190924:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.Reset(this);
            if (this.ConfirmButton == 0) goto L_2190990;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2190990;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.ConfirmButtonClick()));
            if (MEM64(this.ConfirmButton + 0xF8) == 0) goto L_2190990;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmButton + 0xF8), x0); // tail call
            return;
            L_2190990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190994 Offset: 0x2190994
        private void Reset()
        {
            if (this.ConfirmButton == 0) {
                x0 = this.ConfirmButton;
                goto L_21909D4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ConfirmButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_21909D4;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.AdjustmentSliderAnimationScaler == 0) {
                x0 = this.AdjustmentSliderAnimationScaler;
                goto L_21909D4;
            }
            UnityEngine.Behaviour.set_enabled(this.AdjustmentSliderAnimationScaler, 1); // tail call
            return;
            L_21909D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21909D8 Offset: 0x21909D8
        protected override void update()
        {
            if ((*(0x3B0C1EE) & 1) != 0) {
                x19 = this;
                goto L_2190A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1EE) = 1;
            L_2190A10:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.hasInitialised == 0) goto L_2190A3C;
            if (this.isConfirming == 0) goto L_2190AD0;
            Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.TimeoutConfirmationAfterTime(this); // tail call
            return;
            L_2190A3C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2190A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2190A54:
            if (*(0x3B07B16) != 0) goto L_2190A74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2190A74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2190A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2190A90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2190AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_2190AAC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2190AD0;
            Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.Initialise(this); // tail call
            return;
            L_2190AD0:
            return;
        }

        // RVA: 0x2190ADC Offset: 0x2190ADC
        private void Initialise()
        {
            if ((*(0x3B0C1EF) & 1) != 0) {
                x19 = this;
                goto L_2190B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.AdjustmentSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0C1EF) = 1;
            L_2190B30:
            this.hasInitialised = 1;
            if (this.AdjustmentObjectsRoot == 0) {
                x0 = this.AdjustmentObjectsRoot;
                goto L_2190C7C;
            }
            UnityEngine.GameObject.SetActive(this.AdjustmentObjectsRoot, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2190B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2190B64:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_2190B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_2190B84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2190B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2190B98:
            if (this.AdjustmentSlider == 0) goto L_2190C7C;
            t1 = INDIRECT_CALL(MEM64(MEM64(this.AdjustmentSlider) + 0x418))(this.AdjustmentSlider, MEM64(MEM64(this.AdjustmentSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t1;
                goto L_2190C7C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x274) = (? - f0);
            if (MEM8(x21 + 0xB16) != 0) goto L_2190BE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_2190BE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2190BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2190BFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2190C7C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158);
                goto L_2190C7C;
            }
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreens(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158));
            if (this.AdjustmentSlider == 0) goto L_2190C7C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_2190C7C;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.AdjustmentSliderValueChanged()));
            if (MEM64(this.AdjustmentSlider + 0x120) == 0) goto L_2190C7C;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.AdjustmentSlider + 0x120), x0); // tail call
            return;
            L_2190C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190C80 Offset: 0x2190C80
        private void TimeoutConfirmationAfterTime()
        {
            t1 = RealTime.get_time();
            if (t1 <= this.confirmExpireTime) goto L_2190CFC;
            if (*(0x3B067FC) != 0) {
                x19 = this;
                goto L_2190CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2190CC0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2190D08;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x50);
                goto L_2190D08;
            }
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.Cancel(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x50));
            this.isConfirming = 0;
            Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.Reset(this); // tail call
            return;
            L_2190CFC:
            return;
            L_2190D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190D0C Offset: 0x2190D0C
        private void ConfirmButtonClick()
        {
            if ((*(0x3B0C1F0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2190D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.ConfirmDismiss()));
            IL2CPP_RUNTIME_CLASS_INIT("Keep this setting? Button sizes can be adjusted again from the Options screen" /* string literal */);
            *(0x3B0C1F0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2190D68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2190D78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2190D78:
            if (*(0x3B07B16) != 0) goto L_2190D98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2190D98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2190DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2190DAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2190E78;
            }
            Pixelfactor.IP.Engine.GameController.SaveCanvasHeight(MEM64(MEM64(x0 + 0xB8) + 0x8));
            this.isConfirming = 1;
            t1 = RealTime.get_time();
            this.confirmExpireTime = (t1 + this.ConfirmTimeoutTime);
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_2190E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_2190E00:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2190E78;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.ConfirmDismiss()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2190E78;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Keep this setting? Button sizes can be adjusted again from the Options screen" /* string literal */, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_2190E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190E7C Offset: 0x2190E7C
        private void ConfirmDismiss(MessageBoxScreen sender, MessageBoxResult result)
        {
            this.isConfirming = 0;
            if (result != 1) goto L_2190E90;
            Pixelfactor.IP.UI.UI.QuitToMainMenu(); // tail call
            return;
            L_2190E90:
            Pixelfactor.IP.UI.Screens.UIScale.UIScaleScreen.Reset(0); // tail call
            return;
        }

        // RVA: 0x2190E94 Offset: 0x2190E94
        private void AdjustmentSliderValueChanged(float arg0)
        {
            if ((*(0x3B0C1F1) & 1) != 0) {
                x1 = arg0;
                x19 = this;
                goto L_2190ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1F1) = 1;
            L_2190ED0:
            if (this.AdjustmentSliderAnimationScaler == 0) {
                x0 = this.AdjustmentSliderAnimationScaler;
                goto L_2191064;
            }
            UnityEngine.Behaviour.set_enabled(this.AdjustmentSliderAnimationScaler, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2190EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2190EFC:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_2190F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_2190F1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2190F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_2190F38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2190F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_2190F54:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2191054;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2190F78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2190F78:
            if (MEM8(x22 + 0xB16) != 0) goto L_2190F94;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_2190F94:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2190FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2190FA8:
            if (this.AdjustmentSlider == 0) goto L_2191064;
            t2 = INDIRECT_CALL(MEM64(MEM64(this.AdjustmentSlider) + 0x418))(this.AdjustmentSlider, MEM64(MEM64(this.AdjustmentSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t2;
                goto L_2191064;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x274) = (? - f0);
            if (MEM8(x22 + 0xB16) != 0) goto L_2190FF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_2190FF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219100C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219100C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2191064;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158);
                goto L_2191064;
            }
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreens(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158));
            if (this.ConfirmButton == 0) {
                x0 = this.ConfirmButton;
                goto L_2191064;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ConfirmButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_2191064;
            }
            UnityEngine.GameObject.SetActive(t3, 1); // tail call
            return;
            L_2191054:
            return;
            L_2191064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2191068 Offset: 0x2191068
        public void .ctor()
        {
            this.ConfirmTimeoutTime = 0x41000000;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
