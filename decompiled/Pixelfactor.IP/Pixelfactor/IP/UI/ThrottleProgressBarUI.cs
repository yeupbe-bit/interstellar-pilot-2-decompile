// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 281
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ThrottleProgressBarUI : MonoBehaviour
    {
        // ---- Fields ----
        public bool AutoHide; // 0x18
        private float currentAlpha; // 0x1C
        public CanvasGroup FadeCanvasGroup; // 0x20
        public float FadeDuration; // 0x28
        private bool hasUpdated; // 0x2C
        public HudScreen Hud; // 0x30
        public float MaxAlpha; // 0x38
        public float MinProgressBarWidth; // 0x3C
        public Graphic ProgressBar; // 0x40
        public RectTransform SliderRect; // 0x48
        private ThrottleProgressBarUI.ThrottleState state; // 0x50
        private float stateChangeTime; // 0x54
        public Slider ThumbSlider; // 0x58
        public float VisibleDuration; // 0x60

        // ---- Methods ----

        // RVA: 0x20B04C0 Offset: 0x20B04C0
        public ThrottleProgressBarUI.ThrottleState get_State()
        {
            return this.state;
        }

        // RVA: 0x20B04C8 Offset: 0x20B04C8
        public void set_State(ThrottleProgressBarUI.ThrottleState value)
        {
            this.state = value;
            t1 = UnityEngine.Time.get_time();
            this.stateChangeTime = t1;
            if (this.state == 0) {
                x19 = this;
                goto L_20B0548;
            }
            if (this.state == 1) goto L_20B04F8;
            if (this.state != 2) goto L_20B0568;
            L_20B04F8:
            if (this.currentAlpha == ?) goto L_20B0520;
            this.currentAlpha = 0x3f800000;
            if (this.AutoHide == 0) goto L_20B0520;
            Pixelfactor.IP.UI.ThrottleProgressBarUI.SetObjectsAlpha(this);
            L_20B0520:
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_20B0570;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            Pixelfactor.IP.UI.ThrottleProgressBarUI.UpdateSliderValue(this); // tail call
            return;
            L_20B0548:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B0570;
            }
            UnityEngine.GameObject.SetActive(t3, 0); // tail call
            return;
            L_20B0568:
            return;
            L_20B0570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0834 Offset: 0x20B0834
        public float get_CurrentAlpha()
        {
            return this;
        }

        // RVA: 0x20B0574 Offset: 0x20B0574
        public void set_CurrentAlpha(float value)
        {
            if (this.currentAlpha == f0) goto L_20B0590;
            this.currentAlpha = f0;
            if (this.AutoHide == 0) goto L_20B0590;
            Pixelfactor.IP.UI.ThrottleProgressBarUI.SetObjectsAlpha(this); // tail call
            return;
            L_20B0590:
            return;
        }

        // RVA: 0x20B0860 Offset: 0x20B0860
        public void NotifyValueChanged()
        {
            if ((*(0x3B0B99C) & 1) != 0) {
                x19 = this;
                goto L_20B088C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B99C) = 1;
            L_20B088C:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B08F0;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_20B08BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_20B08BC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B08E4;
            Pixelfactor.IP.UI.ThrottleProgressBarUI.set_State(this, 1); // tail call
            return;
            L_20B08E4:
            return;
            L_20B08F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B08F4 Offset: 0x20B08F4
        private void Awake()
        {
            if ((*(0x3B0B99D) & 1) != 0) {
                x19 = this;
                goto L_20B0944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ThrottleProgressBarUI.ThumbSlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0B99D) = 1;
            L_20B0944:
            if (this.AutoHide == 0) goto L_20B0968;
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B0A20;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            L_20B0968:
            if (this.ThumbSlider == 0) {
                x0 = this.ThumbSlider;
                goto L_20B0A20;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ThumbSlider) + 0x428))(this.ThumbSlider, MEM64(MEM64(this.ThumbSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ThumbSlider;
                goto L_20B09A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ThumbSlider;
            L_20B09A0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20B0A14;
            if (this.ThumbSlider == 0) {
                x0 = t3;
                goto L_20B0A20;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_20B0A20;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.ThrottleProgressBarUI.ThumbSlider_ValueChanged()));
            if (MEM64(this.ThumbSlider + 0x120) == 0) goto L_20B0A20;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.ThumbSlider + 0x120), x0); // tail call
            return;
            L_20B0A14:
            return;
            L_20B0A20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0A24 Offset: 0x20B0A24
        private void ThumbSlider_ValueChanged(float delta)
        {
            if (this.hasUpdated == 0) goto L_20B0A54;
            if (this.Hud == 0) {
                x0 = this.Hud;
                x1 = delta;
                goto L_20B0AA4;
            }
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.Hud);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B0AA4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnitAutoPilotEnabled(t1);
            if ((t2 & 1) == 0) {
                x19 = this;
                goto L_20B0A5C;
            }
            L_20B0A54:
            return;
            L_20B0A5C:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0AA4;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B0AA4;
            }
            if (this.ThumbSlider == 0) {
                x0 = t3;
                goto L_20B0AA4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ThumbSlider) + 0x418))(this.ThumbSlider, MEM64(MEM64(this.ThumbSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (MEM64(t3 + 0x88) == 0) {
                x0 = t4;
                goto L_20B0AA4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(MEM64(t3 + 0x88), 0); // tail call
            return;
            L_20B0AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0AA8 Offset: 0x20B0AA8
        private void Update()
        {
            Pixelfactor.IP.UI.ThrottleProgressBarUI.UpdateSliderValue(this);
            if (this.AutoHide == 0) goto L_20B0B7C;
            if (this.state == 2) {
                x19 = this;
                goto L_20B0AFC;
            }
            if (this.state != 1) goto L_20B0B7C;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.stateChangeTime + this.VisibleDuration)) goto L_20B0B7C;
            goto L_20B0B20;
            L_20B0AFC:
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (this.stateChangeTime + this.FadeDuration)) goto L_20B0B2C;
            L_20B0B20:
            Pixelfactor.IP.UI.ThrottleProgressBarUI.set_State(this, 0); // tail call
            return;
            L_20B0B2C:
            t3 = UnityEngine.Time.get_time();
            if (this.currentAlpha == (this.MaxAlpha * (? - ((t3 - this.stateChangeTime) / this.FadeDuration)))) goto L_20B0B7C;
            this.currentAlpha = (this.MaxAlpha * (? - ((t3 - this.stateChangeTime) / this.FadeDuration)));
            if (this.AutoHide == 0) goto L_20B0B7C;
            Pixelfactor.IP.UI.ThrottleProgressBarUI.SetObjectsAlpha(this); // tail call
            return;
            L_20B0B7C:
            return;
        }

        // RVA: 0x20B083C Offset: 0x20B083C
        private void SetObjectsAlpha()
        {
            if (this.FadeCanvasGroup == 0) {
                x0 = this.FadeCanvasGroup;
                goto L_20B085C;
            }
            UnityEngine.CanvasGroup.set_alpha(this.FadeCanvasGroup, 0); // tail call
            return;
            L_20B085C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0594 Offset: 0x20B0594
        private void UpdateSliderValue()
        {
            if ((*(0x3B0B99E) & 1) != 0) {
                x19 = this;
                goto L_20B05C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B99E) = 1;
            L_20B05C8:
            this.hasUpdated = 1;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0830;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B0600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B0600:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B081C;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0830;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B0830;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x70);
                goto L_20B0640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t3 + 0x70);
            L_20B0640:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20B081C;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0830;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t5 == 0) {
                x0 = t5;
                goto L_20B0830;
            }
            if (MEM64(t5 + 0x70) == 0) {
                x0 = MEM64(t5 + 0x70);
                goto L_20B0830;
            }
            t6 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(t5 + 0x70));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_20B0690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_20B0690:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_20B081C;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0830;
            }
            t8 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t8 == 0) {
                x0 = t8;
                goto L_20B0830;
            }
            if (MEM64(t8 + 0x88) == 0) {
                x0 = t8;
                goto L_20B0830;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(t8 + 0x88) + 0x100);
                goto L_20B06D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(t8 + 0x88) + 0x100);
            L_20B06D4:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_20B081C;
            if (x20 == 0) {
                x0 = t9;
                goto L_20B0830;
            }
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.get_EngineThrottle(x20);
            if (this.ThumbSlider == 0) goto L_20B0830;
            t10 = INDIRECT_CALL(MEM64(MEM64(this.ThumbSlider) + 0x428))(this.ThumbSlider, MEM64(MEM64(this.ThumbSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0830;
            }
            t11 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t11 == 0) {
                x0 = t11;
                goto L_20B0830;
            }
            if (MEM64(t11 + 0x70) == 0) {
                x0 = MEM64(t11 + 0x70);
                goto L_20B0830;
            }
            t12 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(t11 + 0x70));
            if (t12 == 0) {
                x0 = t12;
                goto L_20B0830;
            }
            UnityEngine.Rigidbody.get_velocity(t12);
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_20B0770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_20B0770:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_20B0788;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_20B0788:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0830;
            }
            t13 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t13 == 0) {
                x0 = t13;
                goto L_20B0830;
            }
            if (MEM64(t13 + 0x88) == 0) {
                x0 = t13;
                goto L_20B0830;
            }
            if (MEM64(MEM64(t13 + 0x88) + 0x100) == 0) {
                x0 = t13;
                goto L_20B0830;
            }
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B0830;
            }
            t14 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (MEM64(MEM64(MEM64(t13 + 0x88) + 0x100) + 0x50) == 0) {
                x0 = t14;
                goto L_20B0830;
            }
            t15 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.GetCurrentMaxSpeed(MEM64(MEM64(MEM64(t13 + 0x88) + 0x100) + 0x50), t14);
            Pixelfactor.IP.UI.ThrottleProgressBarUI.UpdateSliderValue(this, x1); // tail call
            return;
            L_20B081C:
            return;
            L_20B0830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0B88 Offset: 0x20B0B88
        private void UpdateSliderValue(float val)
        {
            if (this.ProgressBar == 0) {
                x0 = this.ProgressBar;
                x1 = val;
                goto L_20B0CE4;
            }
            t1 = UnityEngine.Component.get_transform(this.ProgressBar);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B0CE4;
            }
            UnityEngine.Transform.get_localScale(t1);
            t2 = Pixelfactor.IP.UI.Extensions.RectTransformExtensions.GetWidth(this.SliderRect);
            if (this.ProgressBar == 0) {
                x0 = this.ProgressBar;
                goto L_20B0CE4;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ProgressBar);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B0CE4;
            }
            UnityEngine.GameObject.SetActive(t3, ((t2 * f0) >= this.MinProgressBarWidth ? 1 : 0));
            if (this.ProgressBar == 0) {
                x0 = this.ProgressBar;
                goto L_20B0CE4;
            }
            t4 = UnityEngine.UI.Graphic.get_rectTransform(this.ProgressBar);
            if (*(0x3B06C10) != 0) {
                f9 = (t2 * f0);
                x19 = t4;
                goto L_20B0C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f9 = (t2 * f0);
            x19 = t4;
            L_20B0C28:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_20B0C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_20B0C40:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_20B0C70;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_20B0C98;
            }
            f0 = local_18;
            f1 = ?;
            goto L_20B0C84;
            L_20B0C70:
            if (f0 != ?) {
                f1 = ?;
                goto L_20B0CA4;
            }
            f0 = local_18;
            f1 = ?;
            L_20B0C84:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_20B0CAC;
            L_20B0C98:
            f0 = ((int)((f8 + f1)));
            goto L_20B0CAC;
            L_20B0CA4:
            f0 = ((int)((f8 + f1)));
            L_20B0CAC:
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(x19, 0); // tail call
            return;
            L_20B0CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0CE8 Offset: 0x20B0CE8
        public void .ctor()
        {
            this.FadeDuration = 0x3f800000;
            this.MaxAlpha = *(0x2B42340);
            this.VisibleDuration = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
