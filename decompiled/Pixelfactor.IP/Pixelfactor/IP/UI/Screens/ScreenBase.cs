// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 348
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class ScreenBase : MonoBehaviour
    {
        // ---- Fields ----
        private bool restrictNavigationAway; // 0x18
        public Button HelpButton; // 0x20
        public Transform CustomHelpTransform; // 0x28
        public ScreenDeactivateType DeactivateType; // 0x30
        public bool IgnoreCanvasGroupAlpha; // 0x34
        public float FadeRateMultiplier; // 0x38
        public bool ShowDefaultBackButton; // 0x3C
        public bool KeepInNavigationStack; // 0x3D
        public bool FadeIn; // 0x3E
        public bool FadeOut; // 0x3F
        public List<CanvasGroup> CanvasGroups; // 0x40
        private float canvasGroupAlpha; // 0x48
        private Nullable<float> fadeStartTime; // 0x4C
        private ScreenFadeState fadingState; // 0x54
        public bool KeepInMemory; // 0x58
        private bool keepOtherScreensActive; // 0x59
        public bool RefreshOnEnable; // 0x5A
        public bool RefreshOnStart; // 0x5B
        private float timeLastEnabled; // 0x5C
        private ScreenBase.NavigatingBackHandler NavigatingBack; // 0x60
        public List<Canvas> Canvases; // 0x68
        private bool isActive; // 0x70
        public bool UpdateWhenNotCurrentScreen; // 0x71
        private int navigationStackIndex; // 0x74
        public bool PauseWhenShown; // 0x78
        internal Nullable<float> previousTimeScale; // 0x7C
        internal float timeScaleWhenMadeCurrent; // 0x84
        public bool AllowTogglePause; // 0x88
        private List<CanvasScaler> canvasScalers; // 0x90
        private bool hasInit; // 0x98
        public Button AcceptButton; // 0xA0

        // ---- Methods ----

        // RVA: 0x216E708 Offset: 0x216E708
        public void add_NavigatingBack(ScreenBase.NavigatingBackHandler value)
        {
            if ((*(0x3B0C09B) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_216E73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenBase.NavigatingBackHandler));
            *(0x3B0C09B) = 1;
            L_216E73C:
            x20 = (this + 0x60);
            x21 = this.NavigatingBack;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenBase.NavigatingBackHandler));
            L_216E748:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_216E770;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_216E79C;
            }
            x8 = t1;
            L_216E770:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_216E748;
            }
            return;
            L_216E79C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x216E7A4 Offset: 0x216E7A4
        public void remove_NavigatingBack(ScreenBase.NavigatingBackHandler value)
        {
            if ((*(0x3B0C09C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_216E7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenBase.NavigatingBackHandler));
            *(0x3B0C09C) = 1;
            L_216E7D8:
            x20 = (this + 0x60);
            x21 = this.NavigatingBack;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenBase.NavigatingBackHandler));
            L_216E7E4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_216E80C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_216E838;
            }
            x8 = t1;
            L_216E80C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_216E7E4;
            }
            return;
            L_216E838:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x216E840 Offset: 0x216E840
        public int get_NavigationStackIndex()
        {
            return this.navigationStackIndex;
        }

        // RVA: 0x216E848 Offset: 0x216E848
        internal void set_NavigationStackIndex(int value)
        {
            this.navigationStackIndex = value;
            return;
        }

        // RVA: 0x216E850 Offset: 0x216E850
        public bool get_RestrictNavigationAwayEnabled()
        {
            return this.restrictNavigationAway;
        }

        // RVA: 0x216E858 Offset: 0x216E858
        public void set_RestrictNavigationAwayEnabled(bool value)
        {
            this.restrictNavigationAway = (value & 1);
            return;
        }

        // RVA: 0x216E864 Offset: 0x216E864
        public ScreenBase NextInStack()
        {
            if ((*(0x3B0C09D) & 1) != 0) {
                x0 = this;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_216E8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C09D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_216E8B0:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_216E908;
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x50);
                goto L_216E908;
            }
            if (this.navigationStackIndex >= (MEM32(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x50) + 0x18) - 1)) goto L_216E8F8;
            return System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x50), (this.navigationStackIndex + 1)); // tail call
            L_216E8F8:
            return 0;
            L_216E908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216E90C Offset: 0x216E90C
        public float get_CanvasGroupAlpha()
        {
            return this;
        }

        // RVA: 0x215AAA8 Offset: 0x215AAA8
        public void set_CanvasGroupAlpha(float value)
        {
            if ((f0 >= 0 ? min(f0, ?) : 0) == this.canvasGroupAlpha) goto L_215AAD0;
            this.canvasGroupAlpha = (f0 >= 0 ? min(f0, ?) : 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, value); // tail call
            return;
            L_215AAD0:
            return;
        }

        // RVA: 0x216EA78 Offset: 0x216EA78
        public float get_TimeSinceLastEnabled()
        {
            t1 = UnityEngine.Time.get_time();
            return x0;
        }

        // RVA: 0x215A3CC Offset: 0x215A3CC
        public bool get_IsCurrentScreen()
        {
            if ((*(0x3B0C09E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_215A418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C09E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_215A418:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_215A434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_215A434:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_215A490;
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_215A4A4;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(x22) + 0xB8)));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_215A474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_215A474:
            return UnityEngine.Object.op_Equality(x20, this); // tail call
            L_215A490:
            return 0;
            L_215A4A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216EB10 Offset: 0x216EB10
        public ScreenFadeState get_FadingState()
        {
            return this.fadingState;
        }

        // RVA: 0x216EB18 Offset: 0x216EB18
        private void set_FadingState(ScreenFadeState value)
        {
            if (this.fadingState == value) goto L_216EB3C;
            this.fadingState = value;
            if (value == 2) {
                x0 = this;
                goto L_216EB38;
            }
            if (value != 1) goto L_216EB3C;
            L_216EB38:
            this.fadeStartTime = 0;
            L_216EB3C:
            return;
        }

        // RVA: 0x216EB48 Offset: 0x216EB48
        private void RestoreAlpha()
        {
            if (this.canvasGroupAlpha == ?) goto L_216EB68;
            this.canvasGroupAlpha = 0x3f800000;
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, x1); // tail call
            return;
            L_216EB68:
            return;
        }

        // RVA: 0x216EB40 Offset: 0x216EB40
        private void ResetFadeStartTime()
        {
            this.fadeStartTime = 0;
            return;
        }

        // RVA: 0x216EB6C Offset: 0x216EB6C
        public bool get_KeepOtherScreensActive()
        {
            return this.keepOtherScreensActive;
        }

        // RVA: 0x216EB74 Offset: 0x216EB74
        public void set_KeepOtherScreensActive(bool value)
        {
            this.keepOtherScreensActive = (value & 1);
            return;
        }

        // RVA: 0x216EB80 Offset: 0x216EB80
        public virtual ScreenBase GetBackTarget()
        {
            if ((*(0x3B0C09F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_216EBB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C09F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_216EBB4:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_216EBD4;
            }
            return Pixelfactor.IP.UI.Screens.ScreenNavigator.GetBackTargetScreen(MEM64(MEM64(MEM64(x21) + 0xB8)), this); // tail call
            L_216EBD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216EC6C Offset: 0x216EC6C
        public List<CanvasScaler> get_CanvasScalers()
        {
            return this.canvasScalers;
        }

        // RVA: 0x216EC74 Offset: 0x216EC74
        public void Awake()
        {
            if ((*(0x3B0C0A0) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                goto L_216ED58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CanvasScaler>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasScaler>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Canvas>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasScaler>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Canvas>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CanvasScaler>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenBase.HelpButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(": For performance it is recommended to assign the Canvases collection to avoid having to scan for these" /* string literal */);
            *(0x3B0C0A0) = 1;
            x20 = 0x3b0c000;
            L_216ED58:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.hasInit != 0) goto L_216F074;
            this.hasInit = 1;
            if (this.Canvases == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_216EF28;
            }
            if (MEM32(this.Canvases + 0x18) < 1) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_216EF28;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CanvasScaler>));
            if (x0 == 0) goto L_216F090;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.canvasScalers = x0;
            IL2CPP_WRITE_BARRIER((this + 0x90), x0);
            if (MEM64((this + 0x90) - 0x28) == 0) {
                x0 = MEM64((this + 0x90) - 0x28);
                x20 = (this + 0x90);
                goto L_216F090;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64((this + 0x90) - 0x28));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = (this + 0x90);
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Canvas>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Canvas>.MoveNext()));
            x25 = &slot(methodof(UnityEngine.Component.GetComponent<CanvasScaler>()));
            x26 = &slot(methodof(System.Collections.Generic.List<CanvasScaler>.Add()));
            L_216EE18:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_216EEC8;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_216EED8;
            }
            t3 = UnityEngine.Component.GetComponent<object>(local_18);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_216EE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_216EE4C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_216EE18;
            }
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_216EEDC;
            }
            MEM32(MEM64(x20) + 0x1C) = (MEM32(MEM64(x20) + 0x1C) + 1);
            if (MEM64(MEM64(x20) + 0x10) == 0) {
                x0 = MEM64(x20);
                goto L_216EEE0;
            }
            if (MEM64(MEM64(x20) + 0x18) >= MEM32(MEM64(MEM64(x20) + 0x10) + 0x18)) {
                x0 = MEM64(x20);
                x9 = MEM64(x26);
                goto L_216EEB0;
            }
            MEM32(MEM64(x20) + 0x18) = (MEM64(MEM64(x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20) + 0x10) + MEM64(MEM64(x20) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20) + 0x10) + MEM64(MEM64(x20) + 0x18)) + 0x20), x21);
            goto L_216EE18;
            L_216EEB0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_216EE18;
            L_216EEC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_216EF84;
            L_216EED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216EEDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216EEE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_216EEFC;
            L_216EEFC:
            if (x1 != 1) {
                x20 = x0;
                goto L_216F094;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x21 = MEM64(t5);
                goto L_216F09C;
            }
            x20 = x0;
            L_216EF28:
            t7 = UnityEngine.Component.get_gameObject(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_216F090;
            }
            t8 = UnityEngine.Object.get_name(t7);
            t9 = System.String.Concat(t8, ": For performance it is recommended to assign the Canvases collection to avoid having to scan for these" /* string literal */);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t9;
                goto L_216EF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t9;
            L_216EF74:
            UnityEngine.Debug.LogWarning(x20, this);
            L_216EF84:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.HelpButton;
                goto L_216EF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.HelpButton;
            L_216EF98:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_216EFFC;
            if (this.HelpButton == 0) {
                x0 = t10;
                goto L_216F090;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) {
                x20 = MEM64(this.HelpButton + 0xF8);
                goto L_216F090;
            }
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ScreenBase.HelpButtonClick()));
            if (MEM64(this.HelpButton + 0xF8) == 0) {
                x20 = MEM64(this.HelpButton + 0xF8);
                goto L_216F090;
            }
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.HelpButton + 0xF8), x0);
            L_216EFFC:
            Pixelfactor.IP.UI.Screens.ScreenBase.GetCanvasGroups(this);
            this.canvasGroupAlpha = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, x1);
            t11 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, MEM64(MEM64(this) + 0x1F0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8));
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_216F048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8));
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_216F048:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) goto L_216F074;
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_216F090;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RegisterScreen(MEM64(MEM64(MEM64(x21) + 0xB8)), this);
            L_216F074:
            return;
            L_216F090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216F094:
            x21 = 0;
            goto L_216F0A8;
            L_216F09C:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_216F0A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_216F0C0;
            _Unwind_Resume(x20);
            L_216F0C0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x216F4D4 Offset: 0x216F4D4
        private void HelpButtonClick()
        {
        }

        // RVA: 0x216F4E0 Offset: 0x216F4E0
        public void ShowHelp(Transform targetTransform, bool showScreenPrimaryHelp = True)
        {
            if ((*(0x3B0C0A1) & 1) != 0) {
                x1 = targetTransform;
                x2 = showScreenPrimaryHelp;
                x20 = this;
                x21 = targetTransform;
                x22 = showScreenPrimaryHelp;
                x23 = &slot(typeof(System.Text.StringBuilder));
                goto L_216F554;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<HelpResourceItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HelpResourceItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HelpResourceItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0C0A1) = 1;
            x23 = &slot(typeof(System.Text.StringBuilder));
            L_216F554:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_216F768;
            System.Text.StringBuilder.ctor(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = x0;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_216F584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = x0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_216F584:
            t1 = UnityEngine.Object.op_Equality(targetTransform, 0);
            if ((t1 & 1) == 0) goto L_216F5A8;
            t2 = UnityEngine.Component.get_transform(this);
            x21 = t2;
            L_216F5A8:
            if ((showScreenPrimaryHelp & 1) == 0) goto L_216F640;
            t3 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t3;
                goto L_216F5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t3;
            L_216F5D8:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_216F644;
            if (x22 == 0) {
                x0 = t4;
                goto L_216F768;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x18);
                goto L_216F604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x22 + 0x18);
            L_216F604:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_216F644;
            if (MEM64(x22 + 0x18) == 0) {
                x0 = t5;
                goto L_216F768;
            }
            System.Text.StringBuilder.AppendLine(x19, MEM64(MEM64(x22 + 0x18) + 0x20));
            System.Text.StringBuilder.AppendLine(x19);
            x23 = MEM64(MEM64(x22 + 0x18) + 0x18);
            goto L_216F648;
            L_216F640:
            x22 = 0;
            L_216F644:
            x23 = 0;
            L_216F648:
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<HelpResourceItem>));
            if (x0 == 0) goto L_216F768;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            Pixelfactor.IP.UI.Screens.ScreenBase.CompileHelpResources(x21, x19, x22, x0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.CustomHelpTransform;
                x24 = x0;
                goto L_216F69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.CustomHelpTransform;
            x24 = x0;
            L_216F69C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_216F6C4;
            Pixelfactor.IP.UI.Screens.ScreenBase.CompileHelpResources(this.CustomHelpTransform, x19, x22, x24);
            L_216F6C4:
            t7 = System.Text.StringBuilder.get_Length(x19);
            if (t7 < 1) goto L_216F754;
            if (*(0x3B067FC) != 0) goto L_216F6F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_216F6F8:
            t8 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x168))(x19, MEM64(MEM64(x19) + 0x170), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t8;
                goto L_216F768;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t8, 1, 0, 5, x23, 0x201); // tail call
            return;
            L_216F754:
            return;
            L_216F768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216F76C Offset: 0x216F76C
        private static void CompileHelpResources(Transform targetTransform, StringBuilder stringBuilder, HelpResourceItem primaryHelpResourceItem, List<HelpResourceItem> items)
        {
            if ((*(0x3B0C0A2) & 1) != 0) {
                x0 = targetTransform;
                x1 = stringBuilder;
                x19 = items;
                x2 = primaryHelpResourceItem;
                x20 = primaryHelpResourceItem;
                x21 = stringBuilder;
                x22 = targetTransform;
                x3 = items;
                goto L_216F7F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<HelpResourceItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HelpResourceItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HelpResourceItem>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("<b>" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("</b>" /* string literal */);
            *(0x3B0C0A2) = 1;
            L_216F7F0:
            if (targetTransform == 0) goto L_216F9D8;
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(targetTransform, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_216F9D8;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_216F9BC;
            x0 = t1;
            x22 = t1;
            x25 = 0;
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<HelpResourceItem>.Contains()));
            x28 = &slot(methodof(System.Collections.Generic.List<HelpResourceItem>.Add()));
            x8 = MEM32(t1 + 0x18);
            L_216F844:
            if (x25 >= x8) goto L_216F9DC;
            if (MEM64((x22 + x25) + 0x20) == 0) goto L_216F9D8;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(MEM64((x22 + x25) + 0x20) + 0x18);
                x24 = MEM64((x22 + x25) + 0x20);
                goto L_216F86C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(MEM64((x22 + x25) + 0x20) + 0x18);
            x24 = MEM64((x22 + x25) + 0x20);
            L_216F86C:
            t2 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_216F9AC;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_216F890;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_216F890:
            t3 = UnityEngine.Object.op_Equality(x24, primaryHelpResourceItem);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_216F9AC;
            }
            if (items == 0) {
                x0 = t3;
                goto L_216F9D8;
            }
            t4 = System.Collections.Generic.List<object>.Contains(items, x24);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_216F9AC;
            }
            MEM32(items + 0x1C) = (MEM32(items + 0x1C) + 1);
            if (MEM64(items + 0x10) == 0) {
                x0 = t4;
                goto L_216F9D8;
            }
            if (MEM64(items + 0x18) >= MEM32(MEM64(items + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_216F904;
            }
            MEM32(items + 0x18) = (MEM64(items + 0x18) + 1);
            MEM64((MEM64(items + 0x10) + MEM64(items + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(items + 0x10) + MEM64(items + 0x18)) + 0x20), x24);
            if (x23 != 0) goto L_216F920;
            goto L_216F9D8;
            L_216F904:
            System.Collections.Generic.List<object>.AddWithResize(items, x24);
            if (x23 == 0) goto L_216F9D8;
            L_216F920:
            t5 = System.String.IsNullOrWhiteSpace(MEM64(x23 + 0x20));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_216F9AC;
            }
            t6 = System.String.IsNullOrWhiteSpace(MEM64(x23 + 0x18));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_216F948;
            }
            if (stringBuilder != 0) goto L_216F984;
            x0 = t6;
            goto L_216F9D8;
            L_216F948:
            if (stringBuilder == 0) goto L_216F9D8;
            System.Text.StringBuilder.Append(stringBuilder, "<b>" /* string literal */);
            System.Text.StringBuilder.Append(stringBuilder, MEM64(x23 + 0x18));
            System.Text.StringBuilder.Append(stringBuilder, local_b0);
            L_216F984:
            System.Text.StringBuilder.AppendLine(stringBuilder);
            System.Text.StringBuilder.AppendLine(stringBuilder, MEM64(x23 + 0x20));
            t7 = System.Text.StringBuilder.AppendLine(stringBuilder);
            x0 = t7;
            L_216F9AC:
            if ((x25 + 1) < MEM32(x22 + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(x22 + 0x18);
                goto L_216F844;
            }
            L_216F9BC:
            return;
            L_216F9D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216F9DC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x216F9E0 Offset: 0x216F9E0
        public void Start()
        {
            if ((*(0x3B0C0A3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_216FA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            IL2CPP_RUNTIME_CLASS_INIT("Missing UIControllerMain instance" /* string literal */);
            *(0x3B0C0A3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            x22 = &slot(typeof(UnityEngine.Object));
            L_216FA44:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1F8))(this, MEM64(MEM64(this) + 0x200), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_216FA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
            L_216FA70:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_216FAF8;
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_216FB60;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RegisterScreen(MEM64(MEM64(MEM64(x21) + 0xB8)), this);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_216FB60;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(x21) + 0xB8)));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_216FAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_216FAC8:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_216FB28;
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_216FB60;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToRootScreen(MEM64(MEM64(MEM64(x21) + 0xB8)), this);
            goto L_216FB28;
            L_216FAF8:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing UIControllerMain instance" /* string literal */);
                goto L_216FB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing UIControllerMain instance" /* string literal */);
            L_216FB18:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            L_216FB28:
            if (this.RefreshOnStart == 0) goto L_216FB50;
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
            L_216FB50:
            return;
            L_216FB60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216FBFC Offset: 0x216FBFC
        public void Update()
        {
            if ((*(0x3B0C0A4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_216FC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C0A4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_216FC48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_216FC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_216FC64:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216FCD8;
            if (((this.navigationStackIndex >> 31) & 1) != 0) goto L_216FCB0;
            t2 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t2 & 1) != 0) goto L_216FC94;
            if (this.UpdateWhenNotCurrentScreen == 0) goto L_216FCB0;
            L_216FC94:
            if (this.fadingState == 2) goto L_216FCB0;
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            L_216FCB0:
            if (this.fadingState == 0) goto L_216FCD8;
            goto MEM64(MEM64(this) + 0x268); // indirect jump / switch
            L_216FCD8:
            return;
        }

        // RVA: 0x216FD14 Offset: 0x216FD14
        public void LateUpdate()
        {
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.ShouldUpdate(this);
            if ((t1 & 1) == 0) goto L_216FD38;
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
            L_216FD38:
            return;
        }

        // RVA: 0x216FD40 Offset: 0x216FD40
        public bool ShouldUpdate()
        {
            if ((*(0x3B0C0A5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_216FD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C0A5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_216FD8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_216FDA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_216FDA8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216FDE4;
            if (((this.navigationStackIndex >> 31) & 1) != 0) goto L_216FDE4;
            t2 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t2 & 1) != 0) goto L_216FDD8;
            if (this.UpdateWhenNotCurrentScreen == 0) goto L_216FDE4;
            L_216FDD8:
            if (this.fadingState != 2) goto L_216FDF8;
            L_216FDE4:
            x0 = 0;
            L_216FDE8:
            return x0;
            L_216FDF8:
            x0 = 1;
            goto L_216FDE8;
        }

        // RVA: 0x216FE00 Offset: 0x216FE00
        protected virtual void lateUpdate()
        {
            return;
        }

        // RVA: 0x2157B50 Offset: 0x2157B50
        public void Refresh()
        {
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
        }

        // RVA: 0x215A4A8 Offset: 0x215A4A8
        public void NavigateBack()
        {
            if ((*(0x3B0C0A6) & 1) != 0) {
                x19 = this;
                goto L_215A4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Only current panel {1} can navigate back" /* string literal */);
            *(0x3B0C0A6) = 1;
            L_215A4FC:
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_215A530;
            }
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8));
                goto L_215A608;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.TryNavigateBack(MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8))); // tail call
            return;
            L_215A530:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_215A608;
            if (this == 0) {
                x20 = x0;
                goto L_215A564;
            }
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_215A610;
            x20 = x0;
            L_215A564:
            if (MEM32(x20 + 0x18) == 0) goto L_215A60C;
            MEM64(x20 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), this);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_215A608;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(x21) + 0xB8)));
            if (t2 == 0) {
                x0 = t2;
                x21 = t2;
                goto L_215A5AC;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_215A610;
            x21 = t2;
            L_215A5AC:
            if (MEM32(x20 + 0x18) <= 1) goto L_215A60C;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("{0}: Only current panel {1} can navigate back" /* string literal */);
                goto L_215A5E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("{0}: Only current panel {1} can navigate back" /* string literal */);
            L_215A5E8:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x22), x20); // tail call
            return;
            L_215A608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215A60C:
            il2cpp_helper_0xB0EBC8(x0);
            L_215A610:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x216FE04 Offset: 0x216FE04
        public bool OnNavigatingBack()
        {
            goto MEM64(MEM64(this) + 0x218); // indirect jump / switch
        }

        // RVA: 0x216FE14 Offset: 0x216FE14
        public void OnMadeCurrentScreen(bool navigatedForward)
        {
            if (this.FadeIn == 0) {
                x1 = navigatedForward;
                x19 = this;
                x20 = navigatedForward;
                goto L_216FE48;
            }
            if (this.fadingState == 1) goto L_216FE6C;
            this.fadingState = 1;
            this.fadeStartTime = 0;
            goto L_216FE6C;
            L_216FE48:
            if (this.canvasGroupAlpha == ?) goto L_216FE6C;
            this.canvasGroupAlpha = 0x3f800000;
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, navigatedForward);
            L_216FE6C:
            Pixelfactor.IP.UI.Screens.ScreenBase.SetActive(this, 1);
            goto MEM64(MEM64(this) + 0x238); // indirect jump / switch
        }

        // RVA: 0x216FE98 Offset: 0x216FE98
        public void SetActive(bool enabled)
        {
            if ((*(0x3B0C0A7) & 1) != 0) {
                x1 = enabled;
                x19 = enabled;
                x20 = this;
                x21 = (enabled & 1);
                goto L_216FF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Canvas>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Canvas>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Canvas>.get_Count()));
            *(0x3B0C0A7) = 1;
            x21 = (enabled & 1);
            L_216FF10:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.isActive == x21) goto L_216FF48;
            this.isActive = x21;
            if ((enabled & 1) == 0) goto L_216FF38;
            Pixelfactor.IP.UI.Screens.ScreenBase.OnScreenEnabled(this);
            goto L_216FF48;
            L_216FF38:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            L_216FF48:
            if (this.DeactivateType == 1) goto L_216FFC8;
            if (this.DeactivateType != 0) goto L_2170094;
            if (this.Canvases == 0) {
                x0 = this.Canvases;
                goto L_21700A8;
            }
            if (MEM32(this.Canvases + 0x18) < 1) goto L_2170038;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.Canvases);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Canvas>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Canvas>.MoveNext()));
            L_216FFA0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_216FFE8;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_216FFF8;
            }
            UnityEngine.Behaviour.set_enabled(local_18, (enabled & 1));
            goto L_216FFA0;
            L_216FFC8:
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21700A8;
            }
            UnityEngine.GameObject.SetActive(t4, (enabled & 1));
            goto L_2170094;
            L_216FFE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2170094;
            L_216FFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2170004;
            L_2170004:
            if (x1 != 1) {
                x21 = x0;
                goto L_21700B0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x22 = MEM64(t5);
                goto L_21700B8;
            }
            x21 = x0;
            L_2170038:
            t7 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_21700A8;
            }
            if (MEM32(t7 + 0x18) < 1) goto L_2170094;
            x0 = t7;
            x20 = t7;
            x21 = 0;
            x8 = MEM32(t7 + 0x18);
            L_2170064:
            if (x21 >= x8) goto L_21700AC;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_21700A8;
            }
            UnityEngine.Behaviour.set_enabled(MEM64((x20 + x21) + 0x20), (enabled & 1));
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_2170064;
            }
            L_2170094:
            return;
            L_21700A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21700AC:
            il2cpp_helper_0xB0EBC8(x0);
            L_21700B0:
            x22 = 0;
            goto L_21700C4;
            L_21700B8:
            il2cpp_helper_0xAF5570(x22);
            x21 = x0;
            L_21700C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_21700E4;
            _Unwind_Resume(x21);
            L_21700E4:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2170168 Offset: 0x2170168
        public void OnRemovedFromNavigationStack()
        {
            if (this.FadeOut == 0) goto L_217018C;
            if (this.fadingState == 2) goto L_2170188;
            this.fadingState = 2;
            this.fadeStartTime = 0;
            L_2170188:
            return;
            L_217018C:
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(this); // tail call
            return;
        }

        // RVA: 0x2170190 Offset: 0x2170190
        private void TryStartFadeOut()
        {
            if (this.FadeOut == 0) goto L_21701B4;
            if (this.fadingState == 2) goto L_21701B0;
            this.fadingState = 2;
            this.fadeStartTime = 0;
            L_21701B0:
            return;
            L_21701B4:
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(this); // tail call
            return;
        }

        // RVA: 0x21701BC Offset: 0x21701BC
        public void OnNotCurrentScreen()
        {
            if ((*(0x3B0C0A8) & 1) != 0) {
                x19 = this;
                goto L_21701F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C0A8) = 1;
            L_21701F4:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x228))(this, MEM64(MEM64(this) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((this.navigationStackIndex >> 31) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_2170238;
            }
            if (this.KeepInNavigationStack != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_2170238;
            }
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8));
                goto L_21702E0;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveFromNavigationStack(MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8)), this);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_2170238:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_21702E0;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(x21) + 0xB8)));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_217026C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_217026C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21702A0;
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_21702E0;
            }
            t4 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(x21) + 0xB8)));
            if (t4 == 0) {
                x0 = t4;
                goto L_21702E0;
            }
            if (MEM8(t4 + 0x59) == 0) goto L_21702AC;
            L_21702A0:
            return;
            L_21702AC:
            if (this.FadeOut == 0) goto L_21702D0;
            if (this.fadingState == 2) goto L_21702A0;
            this.fadingState = 2;
            this.fadeStartTime = 0;
            goto L_21702A0;
            L_21702D0:
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(this); // tail call
            return;
            L_21702E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21701B8 Offset: 0x21701B8
        private void OnFadedOut()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(this); // tail call
            return;
        }

        // RVA: 0x2170348 Offset: 0x2170348
        internal void DestroyOrDeactivate()
        {
            if (((this.navigationStackIndex >> 31) & 1) == 0) {
                x19 = this;
                goto L_2170360;
            }
            if (this.KeepInMemory == 0) goto L_2170384;
            L_2170360:
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t1 & 1) == 0) goto L_2170374;
            return;
            L_2170374:
            Pixelfactor.IP.UI.Screens.ScreenBase.SetActive(this, 0); // tail call
            return;
            L_2170384:
            Pixelfactor.IP.UI.Screens.ScreenBase.SetActive(this, 0);
        }

        // RVA: 0x21704F8 Offset: 0x21704F8
        public virtual bool ForceShowBackButton()
        {
            return 0;
        }

        // RVA: 0x216FCE8 Offset: 0x216FCE8
        public bool IsInNavigationStack()
        {
            return ((-this.navigationStackIndex) >> 31);
        }

        // RVA: 0x216E43C Offset: 0x216E43C
        protected virtual void onDestroy()
        {
            return;
        }

        // RVA: 0x215C058 Offset: 0x215C058
        protected virtual void update()
        {
            return;
        }

        // RVA: 0x215C148 Offset: 0x215C148
        protected virtual void onDisable()
        {
            if (this.FadeIn == 0) goto L_215C168;
            if (this.canvasGroupAlpha == 0) goto L_215C168;
            this.canvasGroupAlpha = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, x1); // tail call
            return;
            L_215C168:
            return;
        }

        // RVA: 0x2170500 Offset: 0x2170500
        protected virtual void onEnable()
        {
            return;
        }

        // RVA: 0x215A250 Offset: 0x215A250
        protected virtual void awake()
        {
            return;
        }

        // RVA: 0x216D6F8 Offset: 0x216D6F8
        protected virtual void start()
        {
            return;
        }

        // RVA: 0x2156928 Offset: 0x2156928
        protected virtual void refresh()
        {
            return;
        }

        // RVA: 0x2170504 Offset: 0x2170504
        protected virtual bool onNavigatingBack()
        {
            local_c = 0;
            if (this.NavigatingBack == 0) goto L_217053C;
            t1 = INDIRECT_CALL(MEM64(this.NavigatingBack + 0x18))(MEM64(this.NavigatingBack + 0x40), this, (sp + 12), MEM64(this.NavigatingBack + 0x28), x4, x5, x6, x7);
            x0 = (0 == 0 ? 1 : 0);
            goto L_2170540;
            L_217053C:
            x0 = 1;
            L_2170540:
            return x0;
        }

        // RVA: 0x215A3B0 Offset: 0x215A3B0
        protected virtual void onNotCurrentPanel()
        {
            return;
        }

        // RVA: 0x215A2F0 Offset: 0x215A2F0
        protected virtual void onMadeCurrentPanel(bool navigatedForward)
        {
            return;
        }

        // RVA: 0x2170548 Offset: 0x2170548
        public virtual bool AllowNavigateBack()
        {
            return 1;
        }

        // RVA: 0x2170550 Offset: 0x2170550
        protected virtual bool ShouldFadeIn()
        {
            return 1;
        }

        // RVA: 0x216F0CC Offset: 0x216F0CC
        private void GetCanvasGroups()
        {
            if ((*(0x3B0C0A9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_216F158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CanvasGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Canvas>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Canvas>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0A9) = 1;
            L_216F158:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.CanvasGroups == 0) goto L_216F2A4;
            if (MEM32(this.CanvasGroups + 0x18) != 0) goto L_216F280;
            if (this.Canvases == 0) {
                x0 = this.Canvases;
                goto L_216F2A4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Canvases);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Canvas>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Canvas>.MoveNext()));
            x23 = &slot(methodof(UnityEngine.Component.GetComponent<CanvasGroup>()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<CanvasGroup>.Add()));
            L_216F1C4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_216F274;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_216F298;
            }
            t3 = UnityEngine.Component.GetComponent<object>(local_18);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_216F1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_216F1F8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_216F1C4;
            }
            if (this.CanvasGroups == 0) {
                x0 = this.CanvasGroups;
                goto L_216F2A0;
            }
            MEM32(this.CanvasGroups + 0x1C) = (MEM32(this.CanvasGroups + 0x1C) + 1);
            if (MEM64(this.CanvasGroups + 0x10) == 0) {
                x0 = this.CanvasGroups;
                goto L_216F29C;
            }
            if (MEM64(this.CanvasGroups + 0x18) >= MEM32(MEM64(this.CanvasGroups + 0x10) + 0x18)) {
                x0 = this.CanvasGroups;
                x9 = MEM64(x25);
                goto L_216F25C;
            }
            MEM32(this.CanvasGroups + 0x18) = (MEM64(this.CanvasGroups + 0x18) + 1);
            MEM64((MEM64(this.CanvasGroups + 0x10) + MEM64(this.CanvasGroups + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.CanvasGroups + 0x10) + MEM64(this.CanvasGroups + 0x18)) + 0x20), x20);
            goto L_216F1C4;
            L_216F25C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            goto L_216F1C4;
            L_216F274:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_216F280:
            return;
            L_216F298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216F29C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216F2A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216F2A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_216F2C0;
            L_216F2C0:
            if (x1 != 1) {
                x19 = x0;
                goto L_216F2F4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_216F280;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_216F2F4:
            x20 = 0;
            goto L_216F300;
            L_216F300:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_216F318;
            _Unwind_Resume(x19);
            L_216F318:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21700F0 Offset: 0x21700F0
        private void OnScreenEnabled()
        {
            if (this.FadeIn == 0) {
                x19 = this;
                x8 = this.fadingState;
                goto L_217011C;
            }
            if (this.fadingState == 1) goto L_2170124;
            this.fadingState = 1;
            this.fadeStartTime = 0;
            goto L_2170124;
            L_217011C:
            if (x8 == 0) goto L_2170124;
            this.fadingState = 0;
            L_2170124:
            t1 = UnityEngine.Time.get_time();
            this.timeLastEnabled = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (this.RefreshOnEnable == 0) goto L_2170160;
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
            L_2170160:
            return;
        }

        // RVA: 0x217039C Offset: 0x217039C
        public void SafeDestroy()
        {
            if ((*(0x3B0C0AA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_21703F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            IL2CPP_RUNTIME_CLASS_INIT("Screen {0} SafeDestroy" /* string literal */);
            *(0x3B0C0AA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_21703F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2170408;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2170408:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_2170468;
            }
            t2 = System.String.Format("Screen {0} SafeDestroy" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_2170454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_2170454:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3);
            L_2170468:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_2170484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_2170484:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21704B0;
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_21704F4;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.DeregisterScreen(MEM64(MEM64(MEM64(x22) + 0xB8)), this);
            L_21704B0:
            this.navigationStackIndex = -1;
            t4 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t4;
                goto L_21704DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t4;
            L_21704DC:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_21704F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21706A8 Offset: 0x21706A8
        private void OnDestroy()
        {
            if ((*(0x3B0C0AB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2170704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            IL2CPP_RUNTIME_CLASS_INIT("Screen {0} OnDestroy" /* string literal */);
            *(0x3B0C0AB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2170704:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2170714;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2170714:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2170774;
            }
            t2 = System.String.Format("Screen {0} OnDestroy" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2170760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            x22 = &slot(typeof(UnityEngine.Object));
            L_2170760:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3);
            L_2170774:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_2170790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
            L_2170790:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21707BC;
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_21707E0;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.DeregisterScreen(MEM64(MEM64(MEM64(x21) + 0xB8)), this);
            L_21707BC:
            this.navigationStackIndex = -1;
            goto MEM64(MEM64(this) + 0x1A8); // indirect jump / switch
            L_21707E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216E914 Offset: 0x216E914
        private void SetCanvasGroupsAlpha(float alpha)
        {
            if ((*(0x3B0C0AC) & 1) != 0) {
                f8 = f0;
                x1 = alpha;
                x19 = this;
                goto L_216E970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.GetEnumerator()));
            *(0x3B0C0AC) = 1;
            f8 = f0;
            L_216E970:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.IgnoreCanvasGroupAlpha != 0) goto L_216E9E0;
            if (this.CanvasGroups == 0) {
                x0 = this.CanvasGroups;
                goto L_216E9F8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.CanvasGroups);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
            L_216E9AC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_216E9D4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_216E9F4;
            }
            UnityEngine.CanvasGroup.set_alpha(0, 0);
            goto L_216E9AC;
            L_216E9D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_216E9E0:
            return;
            L_216E9F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216E9F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_216EA04;
            L_216EA04:
            if (x1 != 1) {
                x19 = x0;
                goto L_216EA40;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_216E9E0;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_216EA40:
            x20 = 0;
            goto L_216EA4C;
            L_216EA4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_216EA6C;
            _Unwind_Resume(x19);
            L_216EA6C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x216FCF8 Offset: 0x216FCF8
        private void UpdateFading()
        {
            if (this.fadingState == 0) goto L_216FD10;
            goto MEM64(MEM64(this) + 0x268); // indirect jump / switch
            L_216FD10:
            return;
        }

        // RVA: 0x21707E4 Offset: 0x21707E4
        protected virtual void ApplyFadingState()
        {
            if ((*(0x3B0C0AD) & 1) != 0) {
                x19 = this;
                goto L_217082C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0C0AD) = 1;
            L_217082C:
            t1 = RealTime.get_time();
            if (this.fadeStartTime == 0) {
                f8 = t1;
                x20 = (this + 0x4C);
                goto L_21708CC;
            }
            t2 = System.Nullable<float>.get_Value((this + 0x4C));
            if (t1 <= t2) goto L_21708F0;
            if (this.fadingState == 2) goto L_2170900;
            if (this.fadingState != 1) goto L_21708F0;
            t3 = Pixelfactor.IP.UI.Screens.ScreenBase.GetFadeChangeValue(this);
            if (((this.canvasGroupAlpha + t3) >= 0 ? min((this.canvasGroupAlpha + t3), ?) : 0) == this.canvasGroupAlpha) {
                f1 = this.canvasGroupAlpha;
                f8 = ?;
                goto L_21708B4;
            }
            this.canvasGroupAlpha = ((this.canvasGroupAlpha + t3) >= 0 ? min((this.canvasGroupAlpha + t3), ?) : 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, x1);
            f1 = this.canvasGroupAlpha;
            f8 = ?;
            L_21708B4:
            if (f1 < f8) goto L_21708F0;
            if (this.fadingState == 0) goto L_21708F0;
            this.fadingState = 0;
            goto L_21708F0;
            L_21708CC:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            MEM64(x20) = 0;
            L_21708F0:
            return;
            L_2170900:
            t4 = Pixelfactor.IP.UI.Screens.ScreenBase.GetFadeChangeValue(this);
            if (((this.canvasGroupAlpha - t4) >= 0 ? min((this.canvasGroupAlpha - t4), ?) : 0) == this.canvasGroupAlpha) {
                f1 = this.canvasGroupAlpha;
                goto L_2170940;
            }
            this.canvasGroupAlpha = ((this.canvasGroupAlpha - t4) >= 0 ? min((this.canvasGroupAlpha - t4), ?) : 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this, x1);
            f1 = this.canvasGroupAlpha;
            L_2170940:
            if (f1 > 0) goto L_21708F0;
            if (this.fadingState == 0) goto L_2170954;
            this.fadingState = 0;
            L_2170954:
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(this); // tail call
            return;
        }

        // RVA: 0x2170968 Offset: 0x2170968
        private float GetFadeChangeValue()
        {
            if ((*(0x3B0C0AE) & 1) != 0) {
                x0 = this;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_21709A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C0AE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_21709A0:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_21709D8;
            t1 = RealTime.get_deltaTime();
            return x0;
            L_21709D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21709DC Offset: 0x21709DC
        public virtual void OnNavigateBackFromEscapeKey()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x21709E0 Offset: 0x21709E0
        public void SetCanvasGroupsInteractable(bool interactable)
        {
            if ((*(0x3B0C0AF) & 1) != 0) {
                x1 = interactable;
                x19 = interactable;
                x20 = this;
                goto L_2170A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.GetEnumerator()));
            *(0x3B0C0AF) = 1;
            L_2170A38:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.CanvasGroups == 0) {
                x0 = this.CanvasGroups;
                goto L_2170AB8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.CanvasGroups);
            x0 = t1;
            x19 = (interactable & 1);
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
            L_2170A70:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2170A98;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2170AB4;
            }
            UnityEngine.CanvasGroup.set_interactable(0, x19);
            goto L_2170A70;
            L_2170A98:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2170AA4:
            return;
            L_2170AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2170AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2170AC4;
            L_2170AC4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2170B00;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_2170AA4;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_2170B00:
            x20 = 0;
            goto L_2170B0C;
            L_2170B0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2170B2C;
            _Unwind_Resume(x19);
            L_2170B2C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        public virtual bool RequestNavigationAwayTo<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenBase.RequestNavigationAwayTo<object>
        // RVA: 0xDC75F4 Offset: 0xDC75F4
        public virtual bool RequestNavigationAwayTo<T>()
        {
            return (this.restrictNavigationAway == 0 ? 1 : 0);
        }

        // RVA: 0x2170B38 Offset: 0x2170B38
        public bool ShouldAllowTogglePause()
        {
            return this.AllowTogglePause;
        }

        // RVA: 0x2157D54 Offset: 0x2157D54
        public void .ctor()
        {
            if ((*(0x3B0C0B0) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Canvas>));
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_2157DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Canvas>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Canvas>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0C0B0) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Canvas>));
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_2157DAC:
            this.FadeRateMultiplier = 0x3f800101;
            this.canvasGroupAlpha = 0x3f800000;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x21));
            this.RefreshOnEnable = 0x101;
            this.fadeStartTime = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2157E44;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Canvases = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            this.navigationStackIndex = -1;
            this.timeScaleWhenMadeCurrent = -0x40800000;
            UnityEngine.MonoBehaviour.ctor(this);
            return;
            L_2157E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
