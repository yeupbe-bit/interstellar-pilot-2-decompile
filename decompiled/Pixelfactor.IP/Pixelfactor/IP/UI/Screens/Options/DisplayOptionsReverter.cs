// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Options
// TypeDefIndex: 659
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Options
{
    public class DisplayOptionsReverter : MonoBehaviour
    {
        // ---- Fields ----
        public ModalWindow ModalWindow; // 0x18
        public double Duration; // 0x20
        private Nullable<double> requestTime; // 0x28
        private Nullable<double> startCountdownTime; // 0x38
        public TextMeshProUGUI RevertPrompt; // 0x48
        private Nullable<FullScreenMode> fullScreenMode; // 0x50
        private Nullable<int> screenWidth; // 0x58
        private Nullable<int> screenHeight; // 0x60
        private Nullable<int> screenRefreshRate; // 0x68
        public Button OkButton; // 0x70
        public Button CancelButton; // 0x78

        // ---- Methods ----

        // RVA: 0x21E4F80 Offset: 0x21E4F80
        private void Awake()
        {
            if ((*(0x3B0C55C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21E4FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ModalWindow>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.<Awake>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.<Awake>b__11_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C55C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21E4FE8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.ModalWindow;
                goto L_21E5000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.ModalWindow;
            L_21E5000:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21E5038;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.ModalWindow = t2;
            IL2CPP_WRITE_BARRIER(x20, t2);
            L_21E5038:
            if (this.OkButton == 0) goto L_21E50DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21E50DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.<Awake>b__11_0()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_21E50DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_21E50DC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21E50DC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.<Awake>b__11_1()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_21E50DC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_21E50DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E50E0 Offset: 0x21E50E0
        private void Dismiss()
        {
            if ((*(0x3B0C55D) & 1) != 0) {
                x19 = this;
                goto L_21E510C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C55D) = 1;
            L_21E510C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21E5190;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ModalWindow;
                goto L_21E5144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ModalWindow;
            L_21E5144:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21E5178;
            if (this.ModalWindow == 0) {
                x0 = this.ModalWindow;
                goto L_21E5190;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ModalWindow);
            if (t3 == 0) {
                x0 = t3;
                goto L_21E5190;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            L_21E5178:
            this.startCountdownTime = f0;
            this.requestTime = f0;
            return;
            L_21E5190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E5194 Offset: 0x21E5194
        public void StartRevertCountdown(int screenWidth, int screenHeight, FullScreenMode fullScreenMode, int screenRefreshRate)
        {
            if ((*(0x3B0C55E) & 1) != 0) {
                x1 = screenWidth;
                x19 = this;
                x2 = screenHeight;
                x20 = screenRefreshRate;
                x21 = screenHeight;
                x22 = screenWidth;
                x23 = fullScreenMode;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = fullScreenMode;
                x4 = screenRefreshRate;
                goto L_21E520C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FullScreenMode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C55E) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_21E520C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x24 = this.ModalWindow;
                goto L_21E5220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x24 = this.ModalWindow;
            L_21E5220:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t1 & 1) == 0) goto L_21E5248;
            if (this.ModalWindow == 0) {
                x0 = this.ModalWindow;
                goto L_21E5310;
            }
            Pixelfactor.IP.UI.Controls.ModalWindow.ToggleActive(this.ModalWindow, 1);
            L_21E5248:
            UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            local_20 = 0;
            local_28 = 0;
            System.Nullable<double>.ctor((sp + 0x20), methodof(System.Nullable<double>..ctor()));
            this.startCountdownTime = 0;
            MEM64(this + 0x40) = 0;
            this.requestTime = 0;
            local_38 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 0x38), fullScreenMode);
            this.fullScreenMode = 0;
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), screenWidth);
            this.screenWidth = 0;
            local_10 = 0;
            System.Nullable<int>.ctor((sp + 0x10), screenHeight);
            this.screenHeight = 0;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), screenRefreshRate);
            this.screenRefreshRate = 0;
            return;
            L_21E5310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E5314 Offset: 0x21E5314
        private void Update()
        {
            if ((*(0x3B0C55F) & 1) != 0) {
                x19 = this;
                goto L_21E538C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT("Reverting in {0} seconds..." /* string literal */);
            *(0x3B0C55F) = 1;
            L_21E538C:
            if (this.requestTime == 0) goto L_21E5538;
            if (this.startCountdownTime != 0) {
                x20 = (this + 0x38);
                x21 = &slot(typeof(System.Math));
                x22 = &slot(methodof(System.Nullable<double>.get_Value()));
                goto L_21E53D8;
            }
            UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            MEM64((this + 0x38)) = 0;
            x20 = (this + 0x38);
            x21 = &slot(typeof(System.Math));
            x22 = &slot(methodof(System.Nullable<double>.get_Value()));
            L_21E53D8:
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            t2 = System.Nullable<double>.get_Value(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = t2;
                f8 = this.Duration;
                f9 = t1;
                goto L_21E5408;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = t2;
            f8 = this.Duration;
            f9 = t1;
            L_21E5408:
            if (*(0x3B0C65E) != 0) {
                f9 = (f9 - f10);
                goto L_21E5438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Math.ThrowMinMaxException<double>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0C65E) = 1;
            f9 = (f9 - f10);
            L_21E5438:
            if (f8 >= 0) {
                f9 = (f8 - f9);
                goto L_21E546C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f9 = (f8 - f9);
                goto L_21E5454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f9 = (f8 - f9);
            L_21E5454:
            System.Math.ThrowMinMaxException<double>(methodof(System.Math.ThrowMinMaxException<double>()), x1);
            L_21E546C:
            if (*(0x3B0729D) != 0) {
                f8 = (f9 < 0 ? 0 : (f9 > f8 ? f8 : f9));
                goto L_21E54A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (f9 < 0 ? 0 : (f9 > f8 ? f8 : f9));
            L_21E54A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = ((int)(f8));
                x22 = &slot(typeof(int));
                x23 = &slot("Reverting in {0} seconds..." /* string literal */);
                goto L_21E54C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = ((int)(f8));
            x22 = &slot(typeof(int));
            x23 = &slot("Reverting in {0} seconds..." /* string literal */);
            L_21E54C4:
            local_0 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8);
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t3 = System.String.Format(MEM64(x23), x0);
            if (this.RevertPrompt == 0) {
                x0 = t3;
                goto L_21E5554;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.RevertPrompt) + 0x558))(this.RevertPrompt, t3, MEM64(MEM64(this.RevertPrompt) + 0x560), x3, x4, x5, x6, x7);
            if ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) > 0) goto L_21E5538;
            Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.Revert(this);
            MEM64(x20) = 0;
            MEM64(x20 + 0x8) = 0;
            L_21E5538:
            return;
            L_21E5554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E5558 Offset: 0x21E5558
        public void Revert()
        {
            if ((*(0x3B0C560) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E55A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FullScreenMode>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FullScreenMode>.get_Value()));
            *(0x3B0C560) = 1;
            L_21E55A0:
            if (this.fullScreenMode == 0) goto L_21E5610;
            t1 = System.Nullable<int>.get_Value((this + 0x58));
            t2 = System.Nullable<int>.get_Value((this + 0x60));
            t3 = System.Nullable<Int32Enum>.get_Value((this + 0x50));
            t4 = System.Nullable<int>.get_Value((this + 0x68));
            UnityEngine.Screen.SetResolution(t1, t2, t3, t4);
            L_21E5610:
            Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.Dismiss(this); // tail call
            return;
        }

        // RVA: 0x21E5624 Offset: 0x21E5624
        public void .ctor()
        {
            this.Duration = 0x4020000000000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21E5634 Offset: 0x21E5634
        private void <Awake>b__11_0()
        {
            Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.Dismiss(this); // tail call
            return;
        }

        // RVA: 0x21E5638 Offset: 0x21E5638
        private void <Awake>b__11_1()
        {
            Pixelfactor.IP.UI.Screens.Options.DisplayOptionsReverter.Revert(this); // tail call
            return;
        }
    }
}
