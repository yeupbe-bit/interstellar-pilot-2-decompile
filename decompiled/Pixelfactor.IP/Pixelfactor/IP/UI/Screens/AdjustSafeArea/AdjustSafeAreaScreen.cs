// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.AdjustSafeArea
// TypeDefIndex: 871
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.AdjustSafeArea
{
    public class AdjustSafeAreaScreen : ScreenBase
    {
        // ---- Fields ----
        public Action AdjustedCallback; // 0xA8
        public Slider TopSllider; // 0xB0
        public Slider BottomSlider; // 0xB8
        public Slider LeftSlider; // 0xC0
        public Slider RightSlider; // 0xC8
        public Button ConfirmButton; // 0xD0

        // ---- Methods ----

        // RVA: 0x1EAC124 Offset: 0x1EAC124
        protected override void awake()
        {
            if ((*(0x3B0A738) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EAC1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.BottomSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.ConfirmButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.LeftSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.RightSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.TopSliderValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0A738) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EAC1C4:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = this.TopSllider;
                goto L_1EAC1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = this.TopSllider;
            L_1EAC1E4:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1EAC204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1EAC204:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EAC218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EAC218:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA8);
                goto L_1EAC244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA8);
            x0 = MEM64(x20);
            L_1EAC244:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC254;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC254:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
                goto L_1EAC280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
            x0 = MEM64(x20);
            L_1EAC280:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC290;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC290:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
                goto L_1EAC2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
            x0 = MEM64(x20);
            L_1EAC2BC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC2CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC2CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (x21 == 0) goto L_1EAC7E8;
            t1 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x21 = this.BottomSlider;
                goto L_1EAC320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x21 = this.BottomSlider;
            L_1EAC320:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EAC334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EAC334:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xAC);
                goto L_1EAC360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xAC);
            x0 = MEM64(x20);
            L_1EAC360:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC370;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC370:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
                goto L_1EAC39C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
            x0 = MEM64(x20);
            L_1EAC39C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC3AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
                goto L_1EAC3D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
            x0 = MEM64(x20);
            L_1EAC3D8:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC3E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC3E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (x21 == 0) goto L_1EAC7E8;
            t2 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x21 = this.LeftSlider;
                goto L_1EAC43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x21 = this.LeftSlider;
            L_1EAC43C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EAC450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EAC450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB0);
                goto L_1EAC47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB0);
            x0 = MEM64(x20);
            L_1EAC47C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC48C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC48C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
                goto L_1EAC4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
            x0 = MEM64(x20);
            L_1EAC4B8:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC4C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC4C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
                goto L_1EAC4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
            x0 = MEM64(x20);
            L_1EAC4F4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC504;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC504:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (x21 == 0) goto L_1EAC7E8;
            t3 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0xB16) != 0) {
                x21 = this.RightSlider;
                goto L_1EAC558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x21 = this.RightSlider;
            L_1EAC558:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EAC56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EAC56C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB4);
                goto L_1EAC598;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB4);
            x0 = MEM64(x20);
            L_1EAC598:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC5A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC5A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
                goto L_1EAC5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA0);
            x0 = MEM64(x20);
            L_1EAC5D4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC5E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC5E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (MEM8(x22 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
                goto L_1EAC610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA4);
            x0 = MEM64(x20);
            L_1EAC610:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EAC620;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1EAC620:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAC7E8;
            if (x21 == 0) goto L_1EAC7E8;
            t4 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x428))(x21, MEM64(MEM64(x21) + 0x430), x2, x3, x4, x5, x6, x7);
            if (this.TopSllider == 0) {
                x0 = t4;
                goto L_1EAC7E8;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.TopSliderValueChanged()));
            if (MEM64(this.TopSllider + 0x120) == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.TopSllider + 0x120), x0);
            if (this.BottomSlider == 0) goto L_1EAC7E8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.BottomSliderValueChanged()));
            if (MEM64(this.BottomSlider + 0x120) == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.BottomSlider + 0x120), x0);
            if (this.LeftSlider == 0) goto L_1EAC7E8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.LeftSliderValueChanged()));
            if (MEM64(this.LeftSlider + 0x120) == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.LeftSlider + 0x120), x0);
            if (this.RightSlider == 0) goto L_1EAC7E8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.RightSliderValueChanged()));
            if (MEM64(this.RightSlider + 0x120) == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.RightSlider + 0x120), x0);
            if (this.ConfirmButton == 0) goto L_1EAC7E8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen.ConfirmButtonClick()));
            if (MEM64(this.ConfirmButton + 0xF8) == 0) goto L_1EAC7E8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmButton + 0xF8), x0); // tail call
            return;
            L_1EAC7E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAC7EC Offset: 0x1EAC7EC
        private void TopSliderValueChanged(float value)
        {
            if ((*(0x3B0A739) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EAC824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A739) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EAC824:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EAC834;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EAC834:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1EAC854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1EAC854:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EAC868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EAC868:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EAC8D0;
            }
            Pixelfactor.IP.Engine.GameController.SetUISafeAreaTopFrom01(MEM64(MEM64(x0 + 0xB8) + 0x8), 0);
            if (MEM8(x20 + 0xB16) != 0) goto L_1EAC89C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1EAC89C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EAC8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EAC8B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EAC8D0;
            }
            Pixelfactor.IP.Engine.GameController.ApplyUISafeArea(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            return;
            L_1EAC8D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAC8D4 Offset: 0x1EAC8D4
        private void BottomSliderValueChanged(float value)
        {
            if ((*(0x3B0A73A) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EAC90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A73A) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EAC90C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EAC91C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EAC91C:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1EAC93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1EAC93C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EAC950;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EAC950:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EAC9B8;
            }
            Pixelfactor.IP.Engine.GameController.SetUISafeAreaBottomFrom01(MEM64(MEM64(x0 + 0xB8) + 0x8), 0);
            if (MEM8(x20 + 0xB16) != 0) goto L_1EAC984;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1EAC984:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EAC998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EAC998:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EAC9B8;
            }
            Pixelfactor.IP.Engine.GameController.ApplyUISafeArea(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            return;
            L_1EAC9B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAC9BC Offset: 0x1EAC9BC
        private void LeftSliderValueChanged(float value)
        {
            if ((*(0x3B0A73B) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EAC9F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A73B) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EAC9F4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EACA04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EACA04:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1EACA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1EACA24:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EACA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EACA38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EACAA0;
            }
            Pixelfactor.IP.Engine.GameController.SetUISafeAreaLeftFrom01(MEM64(MEM64(x0 + 0xB8) + 0x8), 0);
            if (MEM8(x20 + 0xB16) != 0) goto L_1EACA6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1EACA6C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EACA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EACA80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EACAA0;
            }
            Pixelfactor.IP.Engine.GameController.ApplyUISafeArea(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            return;
            L_1EACAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EACAA4 Offset: 0x1EACAA4
        private void RightSliderValueChanged(float value)
        {
            if ((*(0x3B0A73C) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EACADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A73C) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EACADC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EACAEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EACAEC:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1EACB0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1EACB0C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EACB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EACB20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EACB88;
            }
            Pixelfactor.IP.Engine.GameController.SetUISafeAreaRightFrom01(MEM64(MEM64(x0 + 0xB8) + 0x8), 0);
            if (MEM8(x20 + 0xB16) != 0) goto L_1EACB54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1EACB54:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EACB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EACB68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EACB88;
            }
            Pixelfactor.IP.Engine.GameController.ApplyUISafeArea(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            return;
            L_1EACB88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EACB8C Offset: 0x1EACB8C
        private void ConfirmButtonClick()
        {
            if (this.AdjustedCallback == 0) goto L_1EACBA4;
            goto MEM64(this.AdjustedCallback + 0x18); // indirect jump / switch
            L_1EACBA4:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(MEM64(this.AdjustedCallback + 0x40)); // tail call
            return;
        }

        // RVA: 0x1EACBAC Offset: 0x1EACBAC
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
