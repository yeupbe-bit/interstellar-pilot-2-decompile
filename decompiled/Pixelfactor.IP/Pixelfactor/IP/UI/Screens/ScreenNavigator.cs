// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 356
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class ScreenNavigator : MonoBehaviour
    {
        // ---- Fields ----
        private ScreenNavigatedHandler ScreenNavigated; // 0x18
        private NavigatedBackHandler NavigatedBack; // 0x20
        private ScreenRegisteredHandler ScreenRegistered; // 0x28
        private Dictionary<Type, ScreenBase> screenNameMapping; // 0x30
        public static ScreenNavigator Instance; // 0x0
        public Button BackButton; // 0x38
        private float lastScreenChangeRealTime; // 0x40
        private List<ScreenBase> loadedScreens; // 0x48
        private List<ScreenBase> navigationStack; // 0x50
        public float ScreenAlphaChangeRate; // 0x58

        // ---- Methods ----

        // RVA: 0x217116C Offset: 0x217116C
        public void add_ScreenNavigated(ScreenNavigatedHandler value)
        {
            if ((*(0x3B0C0B2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21711A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigatedHandler));
            *(0x3B0C0B2) = 1;
            L_21711A0:
            x20 = (this + 0x18);
            x21 = this.ScreenNavigated;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigatedHandler));
            L_21711AC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21711D4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2171200;
            }
            x8 = t1;
            L_21711D4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21711AC;
            }
            return;
            L_2171200:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2171208 Offset: 0x2171208
        public void remove_ScreenNavigated(ScreenNavigatedHandler value)
        {
            if ((*(0x3B0C0B3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_217123C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigatedHandler));
            *(0x3B0C0B3) = 1;
            L_217123C:
            x20 = (this + 0x18);
            x21 = this.ScreenNavigated;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigatedHandler));
            L_2171248:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2171270;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_217129C;
            }
            x8 = t1;
            L_2171270:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2171248;
            }
            return;
            L_217129C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21712A4 Offset: 0x21712A4
        public void add_NavigatedBack(NavigatedBackHandler value)
        {
            if ((*(0x3B0C0B4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21712D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NavigatedBackHandler));
            *(0x3B0C0B4) = 1;
            L_21712D8:
            x20 = (this + 0x20);
            x21 = this.NavigatedBack;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.NavigatedBackHandler));
            L_21712E4:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_217130C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2171338;
            }
            x8 = t1;
            L_217130C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21712E4;
            }
            return;
            L_2171338:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2171340 Offset: 0x2171340
        public void remove_NavigatedBack(NavigatedBackHandler value)
        {
            if ((*(0x3B0C0B5) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2171374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NavigatedBackHandler));
            *(0x3B0C0B5) = 1;
            L_2171374:
            x20 = (this + 0x20);
            x21 = this.NavigatedBack;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.NavigatedBackHandler));
            L_2171380:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21713A8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21713D4;
            }
            x8 = t1;
            L_21713A8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2171380;
            }
            return;
            L_21713D4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21713DC Offset: 0x21713DC
        public void add_ScreenRegistered(ScreenRegisteredHandler value)
        {
            if ((*(0x3B0C0B6) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2171410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
            *(0x3B0C0B6) = 1;
            L_2171410:
            x20 = (this + 0x28);
            x21 = this.ScreenRegistered;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
            L_217141C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2171444;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2171470;
            }
            x8 = t1;
            L_2171444:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_217141C;
            }
            return;
            L_2171470:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2171478 Offset: 0x2171478
        public void remove_ScreenRegistered(ScreenRegisteredHandler value)
        {
            if ((*(0x3B0C0B7) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21714AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
            *(0x3B0C0B7) = 1;
            L_21714AC:
            x20 = (this + 0x28);
            x21 = this.ScreenRegistered;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
            L_21714B8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21714E0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_217150C;
            }
            x8 = t1;
            L_21714E0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21714B8;
            }
            return;
            L_217150C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2171514 Offset: 0x2171514
        private void AddToNavigationStack(ScreenBase screen)
        {
            if ((*(0x3B0C0B8) & 1) != 0) {
                x1 = screen;
                x19 = this;
                x20 = screen;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2171580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0B8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2171580:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2171590;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2171590:
            t1 = UnityEngine.Object.op_Equality(screen, 0);
            if ((t1 & 1) != 0) goto L_21716F4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RegisterScreen(this, screen);
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (this.navigationStack == 0) {
                x0 = t2;
                goto L_21716F0;
            }
            MEM32(this.navigationStack + 0x1C) = (MEM32(this.navigationStack + 0x1C) + 1);
            if (MEM64(this.navigationStack + 0x10) == 0) {
                x0 = t2;
                goto L_21716F0;
            }
            if (MEM64(this.navigationStack + 0x18) >= MEM32(MEM64(this.navigationStack + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<ScreenBase>.Add());
                x21 = t2;
                x8 = this.navigationStack;
                goto L_2171610;
            }
            MEM32(this.navigationStack + 0x18) = (MEM64(this.navigationStack + 0x18) + 1);
            MEM64((MEM64(this.navigationStack + 0x10) + MEM64(this.navigationStack + 0x18)) + 0x20) = screen;
            IL2CPP_WRITE_BARRIER(((MEM64(this.navigationStack + 0x10) + MEM64(this.navigationStack + 0x18)) + 0x20), screen);
            x21 = t2;
            goto L_2171628;
            L_2171610:
            System.Collections.Generic.List<object>.AddWithResize(x8, screen);
            L_2171628:
            if (this.navigationStack == 0) goto L_21716F0;
            if (screen == 0) goto L_21716F0;
            MEM32(screen + 0x74) = (MEM32(this.navigationStack + 0x18) - 1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2171650;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2171650:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2171670;
            if (x21 == 0) {
                x0 = t3;
                goto L_21716F0;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.OnNotCurrentScreen(x21);
            L_2171670:
            if (MEM8(screen + 0x78) == 0) goto L_21716B4;
            if (MEM8(screen + 0x7C) != 0) goto L_21716B4;
            UnityEngine.Time.get_timeScale();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            MEM64(screen + 0x7C) = 0;
            UnityEngine.Time.set_timeScale(0);
            L_21716B4:
            t4 = UnityEngine.Time.get_timeScale();
            MEM32(screen + 0x84) = t4;
            Pixelfactor.IP.UI.Screens.ScreenBase.OnMadeCurrentScreen(screen, 1);
            t5 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastScreenChangeRealTime = t5;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RefreshBackButtonVisibility(this);
            return;
            L_21716F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21716F4:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("screen" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.AddToNavigationStack()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21718A4 Offset: 0x21718A4
        public void RemoveAllInStack(ScreenBase exclusion)
        {
            if ((*(0x3B0C0B9) & 1) != 0) {
                x1 = exclusion;
                x19 = exclusion;
                x20 = this;
                goto L_217193C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0B9) = 1;
            L_217193C:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2171CB4;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(this.navigationStack);
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = t2;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_2171980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = t2;
            x25 = &slot(typeof(UnityEngine.Object));
            L_2171980:
            t3 = UnityEngine.Object.op_Inequality(exclusion, 0);
            if ((t3 & 1) == 0) goto L_21719F4;
            if (exclusion == 0) {
                x0 = t3;
                goto L_2171CB4;
            }
            t4 = Pixelfactor.IP.UI.Screens.ScreenBase.NextInStack(exclusion);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t4;
                goto L_21719B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t4;
            L_21719B8:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_21719F4;
            if (x23 == 0) {
                x0 = t5;
                goto L_2171CB4;
            }
            if (MEM8(x23 + 0x7C) == 0) goto L_21719F4;
            System.Nullable<float>.get_Value((x23 + 0x7C));
            UnityEngine.Time.set_timeScale(0);
            L_21719F4:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2171CB4;
            }
            x0 = this.navigationStack;
            x23 = 0;
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            x27 = &slot(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            x28 = &slot(methodof(System.Collections.Generic.List<ScreenBase>.RemoveAt()));
            L_2171A1C:
            if (x23 >= MEM32(x0 + 0x18)) goto L_2171ABC;
            t6 = System.Collections.Generic.List<object>.get_Item(x0, x23);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t6;
                goto L_2171A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t6;
            L_2171A4C:
            t7 = UnityEngine.Object.op_Inequality(x24, exclusion);
            if ((t7 & 1) == 0) goto L_2171AAC;
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2171CB4;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.navigationStack, x23);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = (x23 - 1);
                goto L_2171A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = (x23 - 1);
            L_2171A88:
            t8 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t8 & 1) == 0) goto L_2171AAC;
            if (x24 == 0) {
                x0 = t8;
                goto L_2171CB4;
            }
            MEM32(x24 + 0x74) = x29;
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(x24);
            L_2171AAC:
            if (this.navigationStack != 0) {
                x0 = this.navigationStack;
                x23 = (x23 + 1);
                goto L_2171A1C;
            }
            x0 = this.navigationStack;
            goto L_2171CB4;
            L_2171ABC:
            Pixelfactor.IP.UI.Screens.ScreenNavigator.ReassignScreenNavigationStackIndices(this);
            t9 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t9;
                goto L_2171AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t9;
            L_2171AE4:
            t10 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2171BFC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2171B08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2171B08:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) goto L_2171B28;
            if (x22 == 0) {
                x0 = t11;
                goto L_2171CB4;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.OnNotCurrentScreen(x22);
            L_2171B28:
            t12 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t12;
                goto L_2171B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t12;
            L_2171B48:
            t13 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t13 & 1) == 0) goto L_2171BF0;
            t14 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_2171CB4;
            }
            if (MEM8(t14 + 0x78) == 0) goto L_2171BC0;
            t15 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t15 == 0) {
                x0 = t15;
                goto L_2171CB4;
            }
            if (MEM8(t15 + 0x7C) != 0) goto L_2171BB4;
            t16 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            UnityEngine.Time.get_timeScale();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x26));
            if (t16 == 0) goto L_2171CB4;
            MEM64(t16 + 0x7C) = 0;
            L_2171BB4:
            UnityEngine.Time.set_timeScale(0);
            L_2171BC0:
            t17 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            t18 = UnityEngine.Time.get_timeScale();
            if (t17 == 0) goto L_2171CB4;
            MEM32(t17 + 0x84) = t18;
            t19 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t19 == 0) {
                x0 = t19;
                goto L_2171CB4;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.OnMadeCurrentScreen(t19, 0);
            L_2171BF0:
            t20 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastScreenChangeRealTime = t20;
            L_2171BFC:
            if (x21 == 0) goto L_2171CB4;
            if (MEM64(x21 + 0x18) < 1) goto L_2171C8C;
            x23 = 0;
            x24 = (x21 + 0x20);
            x26 = 2;
            x8 = (MEM64(x21 + 0x18) & 0xffffffff);
            L_2171C1C:
            if (x23 >= x8) goto L_2171CB8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x24[x23]);
                goto L_2171C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x24[x23]);
            L_2171C38:
            t21 = UnityEngine.Object.op_Inequality(x22, exclusion);
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_2171C7C;
            }
            if (x22 == 0) {
                x0 = t21;
                goto L_2171CB4;
            }
            MEM64(x22 + 0x7C) = 0;
            if (MEM8(x22 + 0x3F) == 0) goto L_2171C74;
            if (MEM32(x22 + 0x54) == 2) {
                x0 = t21;
                goto L_2171C7C;
            }
            MEM32(x22 + 0x54) = x26;
            MEM64(x22 + 0x4C) = 0;
            x0 = t21;
            goto L_2171C7C;
            L_2171C74:
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(x22);
            L_2171C7C:
            if ((x23 + 1) < MEM32(x21 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_2171C1C;
            }
            L_2171C8C:
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RefreshBackButtonVisibility(this);
            return;
            L_2171CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2171CB8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2171CBC Offset: 0x2171CBC
        private void ReassignScreenNavigationStackIndices()
        {
            if ((*(0x3B0C0BA) & 1) != 0) {
                x19 = this;
                goto L_2171D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0BA) = 1;
            L_2171D04:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2171D8C;
            }
            x0 = this.navigationStack;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2171D20:
            if (x20 >= MEM32(x0 + 0x18)) goto L_2171D90;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_2171D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_2171D50:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2171D80;
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2171D8C;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.navigationStack, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_2171D8C;
            }
            MEM32(t3 + 0x74) = x20;
            L_2171D80:
            if (this.navigationStack != 0) {
                x0 = this.navigationStack;
                x20 = (x20 + 1);
                goto L_2171D20;
            }
            x0 = this.navigationStack;
            L_2171D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2171D90:
            return;
        }

        // RVA: 0x21702E4 Offset: 0x21702E4
        internal void RemoveFromNavigationStack(ScreenBase screen)
        {
            if ((*(0x3B0C0BB) & 1) != 0) {
                x1 = screen;
                x19 = this;
                x20 = screen;
                goto L_2170314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.IndexOf()));
            *(0x3B0C0BB) = 1;
            L_2170314:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2170344;
            }
            t1 = System.Collections.Generic.List<object>.IndexOf(this.navigationStack, screen);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveFromNavigationStack(this, t1); // tail call
            return;
            L_2170344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2171DA0 Offset: 0x2171DA0
        private void RemoveFromNavigationStack(int index)
        {
            if ((*(0x3B0C0BC) & 1) != 0) {
                x1 = index;
                x19 = this;
                x20 = index;
                goto L_2171E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("UIControllerMain - Removing screen {0}. Is current? {1}: " /* string literal */);
            *(0x3B0C0BC) = 1;
            L_2171E48:
            if (((index >> 31) & 1) != 0) goto L_2172118;
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2172114;
            }
            if ((MEM32(this.navigationStack + 0x18) - 1) < index) goto L_2172118;
            t1 = System.Collections.Generic.List<object>.get_Item(this.navigationStack, index);
            if (t1 == 0) {
                x0 = t1;
                goto L_2172114;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(t1);
            if (MEM8(t1 + 0x7C) == 0) {
                x0 = t2;
                x21 = t1;
                x22 = t2;
                x23 = (t1 + 0x7C);
                x8 = this.navigationStack;
                goto L_2171EE8;
            }
            if (this.navigationStack == 0) {
                x0 = t2;
                goto L_2172114;
            }
            if ((MEM32(this.navigationStack + 0x18) - 1) <= index) {
                x21 = t1;
                x22 = t2;
                x23 = (t1 + 0x7C);
                x25 = &slot(methodof(System.Nullable<float>.get_Value()));
                x8 = this.navigationStack;
                x9 = MEM8(t1 + 0x7C);
                goto L_2171EF0;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.navigationStack, (index + 1));
            if (t3 == 0) {
                x0 = t3;
                goto L_2172114;
            }
            MEM64(t3 + 0x7C) = MEM64((t1 + 0x7C));
            System.Nullable<float>.get_Value((t1 + 0x7C));
            UnityEngine.Time.set_timeScale(0);
            x21 = t1;
            x22 = t2;
            x23 = (t1 + 0x7C);
            goto L_2171F1C;
            L_2171EE8:
            if (x8 != 0) goto L_2171F1C;
            goto L_2172114;
            L_2171EF0:
            if ((MEM32(x8 + 0x18) - 1) != index) goto L_2171F1C;
            if (x9 == 0) goto L_2171F1C;
            System.Nullable<float>.get_Value(x23);
            UnityEngine.Time.set_timeScale(0);
            MEM64(x23) = 0;
            L_2171F1C:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x23 = (x22 & 1);
                x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2171F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x23 = (x22 & 1);
            x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2171F38:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_2171FA8;
            local_c = x23;
            il2cpp_helper_0xB0EA88(typeof(bool));
            t5 = System.String.Format("UIControllerMain - Removing screen {0}. Is current? {1}: " /* string literal */, x21, x0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                goto L_2171F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            L_2171F94:
            Pixelfactor.IP.LogWrapper.Log(x22, x21, 2);
            L_2171FA8:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2172114;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.navigationStack, index);
            MEM32(x21 + 0x74) = -1;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.ReassignScreenNavigationStackIndices(this);
            if (x23 == 0) goto L_2171FEC;
            Pixelfactor.IP.UI.Screens.ScreenBase.OnNotCurrentScreen(x21);
            t6 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastScreenChangeRealTime = t6;
            L_2171FEC:
            MEM64(x21 + 0x7C) = 0;
            if (MEM8(x21 + 0x3F) == 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217201C;
            }
            if (MEM32(x21 + 0x54) == 2) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2172024;
            }
            MEM32(x21 + 0x54) = 2;
            MEM64(x21 + 0x4C) = 0;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_2172024;
            L_217201C:
            Pixelfactor.IP.UI.Screens.ScreenBase.DestroyOrDeactivate(x21);
            L_2172024:
            t7 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t7;
                goto L_2172044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t7;
            L_2172044:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_21720F4;
            t9 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            t10 = UnityEngine.Time.get_timeScale();
            if (t9 == 0) goto L_2172114;
            MEM32(t9 + 0x84) = t10;
            t11 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_2172114;
            }
            if (MEM8(t11 + 0x78) == 0) goto L_21720E0;
            t12 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_2172114;
            }
            if (MEM8(t12 + 0x7C) != 0) goto L_21720D4;
            t13 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            UnityEngine.Time.get_timeScale();
            local_0 = 0;
            System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
            if (t13 == 0) goto L_2172114;
            MEM64(t13 + 0x7C) = 0;
            L_21720D4:
            UnityEngine.Time.set_timeScale(0);
            L_21720E0:
            t14 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_2172114;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.OnMadeCurrentScreen(t14, 0);
            L_21720F4:
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RefreshBackButtonVisibility(this);
            return;
            L_2172114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2172118:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("index" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveFromNavigationStack()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2172164 Offset: 0x2172164
        private void RemoveTopFromNavigationStack()
        {
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveFromNavigationStack(this, t1); // tail call
            return;
        }

        // RVA: 0x2171740 Offset: 0x2171740
        private void UpdateLastScreenChangeTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastScreenChangeRealTime = t1;
            return;
        }

        // RVA: 0x216EA98 Offset: 0x216EA98
        public ScreenBase get_CurrentScreen()
        {
            if ((*(0x3B0C0BD) & 1) != 0) {
                x19 = this;
                goto L_216EAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            *(0x3B0C0BD) = 1;
            L_216EAD0:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_216EB0C;
            }
            if (cond_LT) goto L_216EAFC;
            return System.Collections.Generic.List<object>.get_Item(this.navigationStack, (MEM32(this.navigationStack + 0x18) - 1)); // tail call
            L_216EAFC:
            return 0;
            L_216EB0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2172180 Offset: 0x2172180
        public List<ScreenBase> get_LoadedScreens()
        {
            return this.loadedScreens;
        }

        // RVA: 0x2172188 Offset: 0x2172188
        public List<ScreenBase> get_NavigationStack()
        {
            return this.navigationStack;
        }

        // RVA: 0x2172190 Offset: 0x2172190
        public float get_RealTimeSinceLastScreenChange()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            return x0;
        }

        // RVA: 0x2159FC0 Offset: 0x2159FC0
        public void NavigateToScreen(ScreenBase newScreen, bool navigateBackToIfInStack = True)
        {
            if ((*(0x3B0C0BE) & 1) != 0) {
                x1 = newScreen;
                x19 = this;
                x2 = navigateBackToIfInStack;
                x20 = newScreen;
                x21 = navigateBackToIfInStack;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_215A024;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Navigate called with null argument" /* string literal */);
            *(0x3B0C0BE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_215A024:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_215A034;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_215A034:
            t1 = UnityEngine.Object.op_Inequality(newScreen, 0);
            if ((t1 & 1) == 0) goto L_215A0D8;
            if (newScreen == 0) {
                x0 = t1;
                goto L_215A15C;
            }
            t2 = UnityEngine.Component.get_gameObject(newScreen);
            if (t2 == 0) {
                x0 = t2;
                goto L_215A15C;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t3;
                goto L_215A088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t3;
            L_215A088:
            t4 = UnityEngine.Object.op_Inequality(newScreen, x22);
            if ((t4 & 1) == 0) goto L_215A14C;
            if ((navigateBackToIfInStack & 1) == 0) goto L_215A114;
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_215A15C;
            }
            t5 = System.Collections.Generic.List<object>.Contains(this.navigationStack, newScreen);
            if ((t5 & 1) == 0) goto L_215A114;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(this, newScreen); // tail call
            return;
            L_215A0D8:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Navigate called with null argument" /* string literal */);
                goto L_215A0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Navigate called with null argument" /* string literal */);
            L_215A0F8:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_215A114:
            Pixelfactor.IP.UI.Screens.ScreenNavigator.AddToNavigationStack(this, x20);
            if (this.ScreenNavigated == 0) goto L_215A14C;
            goto MEM64(this.ScreenNavigated + 0x18); // indirect jump / switch
            L_215A14C:
            return;
            L_215A15C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C4F4 Offset: 0x215C4F4
        public void NavigateBackTo(ScreenBase screen)
        {
            if ((*(0x3B0C0BF) & 1) != 0) {
                x1 = screen;
                x19 = this;
                x20 = screen;
                x21 = 0x3b0c000;
                goto L_215C558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot navigate to screen {0}. Has not been navigated to" /* string literal */);
            *(0x3B0C0BF) = 1;
            x21 = 0x3b0c000;
            L_215C558:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_215C678;
            }
            t1 = System.Collections.Generic.List<object>.IndexOf(this.navigationStack, screen);
            if (((t1 >> 31) & 1) != 0) goto L_215C5DC;
            if (this.navigationStack == 0) {
                x0 = t1;
                goto L_215C678;
            }
            if ((MEM32(this.navigationStack + 0x18) + (-t1)) < 1) goto L_215C5B0;
            x21 = (MEM32(this.navigationStack + 0x18) + (-t1));
            L_215C594:
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveFromNavigationStack(this, t2);
            if ((MEM32(this.navigationStack + 0x18) + (-t1)) != 1) {
                x21 = (x21 - 1);
                goto L_215C594;
            }
            L_215C5B0:
            if (this.NavigatedBack == 0) goto L_215C668;
            goto MEM64(this.NavigatedBack + 0x18); // indirect jump / switch
            L_215C5DC:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_215C678;
            if (screen == 0) {
                x21 = x0;
                goto L_215C610;
            }
            il2cpp_helper_0xB0EA84(screen);
            if (x0 == 0) goto L_215C680;
            x21 = x0;
            L_215C610:
            if (MEM32(x21 + 0x18) == 0) goto L_215C67C;
            MEM64(x21 + 0x20) = screen;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), screen);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Cannot navigate to screen {0}. Has not been navigated to" /* string literal */);
                goto L_215C648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Cannot navigate to screen {0}. Has not been navigated to" /* string literal */);
            L_215C648:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x22), x21); // tail call
            return;
            L_215C668:
            return;
            L_215C678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215C67C:
            il2cpp_helper_0xB0EBC8(x0);
            L_215C680:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x216FB64 Offset: 0x216FB64
        public void NavigateToRootScreen(ScreenBase screen)
        {
            if ((*(0x3B0C0C0) & 1) != 0) {
                x19 = screen;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_216FBA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0C0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_216FBA0:
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveAllInStack(this, screen);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216FBBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216FBBC:
            t1 = UnityEngine.Object.op_Inequality(screen, 0);
            if ((t1 & 1) == 0) goto L_216FBEC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(this, screen, 1); // tail call
            return;
            L_216FBEC:
            return;
        }

        // RVA: 0x21721B0 Offset: 0x21721B0
        public void TryNavigateBackWithSounds()
        {
            Pixelfactor.IP.UI.Screens.ScreenNavigator.TryNavigateBack(this); // tail call
            return;
        }

        // RVA: 0x21579C8 Offset: 0x21579C8
        public void TryNavigateBack()
        {
            if ((*(0x3B0C0C1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21579FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0C1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21579FC:
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_2157A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_2157A1C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2157A88;
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2157A94;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x178))(t3, MEM64(MEM64(t3) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_2157A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_2157A60:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2157A88;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.TryNavigateBackTo(this, x20); // tail call
            return;
            L_2157A88:
            return;
            L_2157A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21721B4 Offset: 0x21721B4
        public void TryNavigateBackTo(ScreenBase backTarget)
        {
            if ((*(0x3B0C0C2) & 1) != 0) {
                x1 = backTarget;
                x19 = backTarget;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21721F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0C2) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21721F0:
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t1;
                goto L_2172210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t1;
            L_2172210:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2172280;
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2172290;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x218))(t3, MEM64(MEM64(t3) + 0x220), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_2172280;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2172254;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2172254:
            t5 = UnityEngine.Object.op_Inequality(backTarget, 0);
            if ((t5 & 1) == 0) goto L_2172280;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(this, backTarget); // tail call
            return;
            L_2172280:
            return;
            L_2172290:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216EBD8 Offset: 0x216EBD8
        public ScreenBase GetBackTargetScreen(ScreenBase screen)
        {
            if ((*(0x3B0C0C3) & 1) != 0) {
                x1 = screen;
                x19 = this;
                x20 = screen;
                goto L_216EC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            *(0x3B0C0C3) = 1;
            L_216EC14:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_216EC68;
            }
            t1 = System.Collections.Generic.List<object>.IndexOf(this.navigationStack, screen);
            if (cond_LT) goto L_216EC58;
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                x1 = (t1 - 1);
                goto L_216EC68;
            }
            return System.Collections.Generic.List<object>.get_Item(this.navigationStack, (t1 - 1)); // tail call
            L_216EC58:
            return 0;
            L_216EC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void NavigateToRootScene<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigator.NavigateToRootScene<object>
        // RVA: 0xDC7A74 Offset: 0xDC7A74
        public void NavigateToRootScene<T>()
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_DC7A98;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x20 = x1;
            x8 = MEM64(x1 + 0x38);
            L_DC7A98:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DC7AA8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DC7AA8:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_DC7AD8;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToRootScene(this, x0); // tail call
            return;
            L_DC7AD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2172294 Offset: 0x2172294
        public void NavigateToRootScene(IScreenNavigationRequest request)
        {
            if ((*(0x3B0C0C4) & 1) != 0) {
                x0 = this;
                x1 = request;
                x19 = this;
                x20 = request;
                goto L_21722D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0C4) = 1;
            L_21722D4:
            if (request == 0) goto L_2172418;
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest);
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
                goto L_2172318;
            }
            x1 = typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_2172300:
            if (MEM64(x10 - 0x8) == x1) goto L_2172328;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2172300;
            }
            L_2172318:
            il2cpp_helper_0xB00148(request);
            goto L_2172334;
            L_2172328:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2172334:
            t1 = INDIRECT_CALL(MEM64(x0))(request, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetLoadedScreen(this, t1, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_2172368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_2172368:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21723BC;
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21723AC;
            }
            x0 = t3;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_2172394:
            if (MEM64(x10 - 0x8) == x1) goto L_21723E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2172394;
            }
            L_21723AC:
            il2cpp_helper_0xB00148(request);
            goto L_21723F0;
            L_21723BC:
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveAllInStack(this, 0);
            return Pixelfactor.IP.UI.Screens.ScreenNavigator.LoadAndNavigateToScreen(this, request); // tail call
            L_21723E0:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_21723F0:
            t4 = INDIRECT_CALL(MEM64(x0))(request, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToRootScreen(this, x21); // tail call
            return;
            L_2172418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void NavigateToScreen<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigator.NavigateToScreen<object>
        // RVA: 0xDC7ADC Offset: 0xDC7ADC
        public void NavigateToScreen<T>()
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_DC7B00;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x20 = x1;
            x8 = MEM64(x1 + 0x38);
            L_DC7B00:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DC7B10;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DC7B10:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_DC7B40;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(this, x0); // tail call
            return;
            L_DC7B40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2172914 Offset: 0x2172914
        public void NavigateToScreen(IScreenNavigationRequest request)
        {
            if ((*(0x3B0C0C5) & 1) != 0) {
                x0 = this;
                x1 = request;
                x19 = this;
                x20 = request;
                goto L_2172954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0C5) = 1;
            L_2172954:
            if (request == 0) goto L_2172B64;
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
                goto L_2172990;
            }
            x1 = typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_2172978:
            if (MEM64(x10 - 0x8) == x1) goto L_21729A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2172978;
            }
            L_2172990:
            il2cpp_helper_0xB00148(request);
            goto L_21729B0;
            L_21729A0:
            x0 = ((x8 + (MEM32(x10) + 7)) + 0x138);
            L_21729B0:
            t1 = INDIRECT_CALL(MEM64(x0))(request, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 1) {
                x0 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2172A10;
            }
            if (t1 != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2172A50;
            }
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2172A00;
            }
            x0 = t1;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x23 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_21729E8:
            if (MEM64(x10 - 0x8) == x1) goto L_2172A58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21729E8;
            }
            L_2172A00:
            il2cpp_helper_0xB00148(request);
            goto L_2172A64;
            L_2172A10:
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2172A40;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_2172A28:
            if (MEM64(x10 - 0x8) == x1) goto L_2172A80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2172A28;
            }
            L_2172A40:
            il2cpp_helper_0xB00148(request);
            goto L_2172A8C;
            L_2172A50:
            x21 = 0;
            goto L_2172AAC;
            L_2172A58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2172A64:
            t2 = INDIRECT_CALL(MEM64(x0))(request, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = this;
            x1 = t2;
            x2 = 0;
            goto L_2172AA4;
            L_2172A80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2172A8C:
            t3 = INDIRECT_CALL(MEM64(x0))(request, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = this;
            x1 = t3;
            x2 = 1;
            L_2172AA4:
            t4 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetLoadedScreen(this, x1, x2);
            x21 = t4;
            L_2172AAC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2172ABC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2172ABC:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_2172B10;
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2172B00;
            }
            x0 = t5;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_2172AE8:
            if (MEM64(x10 - 0x8) == x1) goto L_2172B28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2172AE8;
            }
            L_2172B00:
            il2cpp_helper_0xB00148(request);
            goto L_2172B38;
            L_2172B10:
            return Pixelfactor.IP.UI.Screens.ScreenNavigator.LoadAndNavigateToScreen(this, request); // tail call
            L_2172B28:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_2172B38:
            t6 = INDIRECT_CALL(MEM64(x0))(request, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(this, x21, 1); // tail call
            return;
            L_2172B64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217263C Offset: 0x217263C
        public ScreenBase LoadAndNavigateToScreen(IScreenNavigationRequest request)
        {
            if ((*(0x3B0C0C6) & 1) != 0) {
                x0 = this;
                x1 = request;
                x19 = request;
                x20 = this;
                goto L_21726A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<ScreenBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Could not find screen prefab for type of " /* string literal */);
            *(0x3B0C0C6) = 1;
            L_21726A0:
            if (request == 0) goto L_2172910;
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21726E4;
            }
            x1 = typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.IScreenNavigationRequest));
            x23 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_21726CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21726F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21726CC;
            }
            L_21726E4:
            il2cpp_helper_0xB00148(request);
            goto L_2172700;
            L_21726F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2172700:
            t1 = INDIRECT_CALL(MEM64(x0))(request, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetScreenPrefab(this, t1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t2;
                goto L_2172730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t2;
            L_2172730:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_2172784;
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2172774;
            }
            x0 = t3;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_217275C:
            if (MEM64(x10 - 0x8) == x1) goto L_21727F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_217275C;
            }
            L_2172774:
            il2cpp_helper_0xB00148(request);
            goto L_2172800;
            L_2172784:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<ScreenBase>()));
                goto L_217279C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<ScreenBase>()));
            L_217279C:
            t4 = UnityEngine.Object.Instantiate<object>(x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_2172910;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Awake(t4);
            if (MEM16(MEM64(request) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x21 = t4;
                goto L_21727E4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(request) + 0xB0) + 8);
            x21 = t4;
            x8 = MEM64(request);
            x9 = MEM16(MEM64(request) + 0x12A);
            L_21727CC:
            if (MEM64(x10 - 0x8) == x1) goto L_217286C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21727CC;
            }
            L_21727E4:
            il2cpp_helper_0xB00148(request);
            goto L_217287C;
            L_21727F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2172800:
            t5 = INDIRECT_CALL(MEM64(x0))(request, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_2172910;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x1B8))(t5, MEM64(MEM64(t5) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t7 = System.String.Concat("Could not find screen prefab for type of " /* string literal */, t6);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t7;
                goto L_2172858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t7;
            L_2172858:
            UnityEngine.Debug.LogError(x19);
            x21 = 0;
            goto L_21728FC;
            L_217286C:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_217287C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21728BC;
            }
            x0 = t8;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21728A4:
            if (MEM64(x10 - 0x8) == x1) goto L_21728CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21728A4;
            }
            L_21728BC:
            il2cpp_helper_0xB00148(x19);
            goto L_21728DC;
            L_21728CC:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_21728DC:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) != 0) goto L_21728FC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(x20, x21, 1);
            L_21728FC:
            return x21;
            L_2172910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216F324 Offset: 0x216F324
        public void RegisterScreen(ScreenBase screen)
        {
            if ((*(0x3B0C0C7) & 1) != 0) {
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_216F37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Registering screen {0} \"{1}\"" /* string literal */);
            *(0x3B0C0C7) = 1;
            L_216F37C:
            if (this.loadedScreens == 0) {
                x0 = this.loadedScreens;
                goto L_216F4D0;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.loadedScreens, screen);
            if ((t1 & 1) != 0) goto L_216F4C0;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_216F3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_216F3B4:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_216F428;
            if (screen == 0) {
                x0 = t2;
                goto L_216F4D0;
            }
            t3 = UnityEngine.Component.get_gameObject(screen);
            if (t3 == 0) {
                x0 = t3;
                goto L_216F4D0;
            }
            t4 = UnityEngine.Object.get_name(t3);
            t5 = System.String.Format("Registering screen {0} \"{1}\"" /* string literal */, screen, t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t5;
                goto L_216F414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t5;
            L_216F414:
            Pixelfactor.IP.LogWrapper.Log(x21, screen, 3);
            L_216F428:
            if (this.loadedScreens == 0) {
                x0 = this.loadedScreens;
                goto L_216F4D0;
            }
            MEM32(this.loadedScreens + 0x1C) = (MEM32(this.loadedScreens + 0x1C) + 1);
            if (MEM64(this.loadedScreens + 0x10) == 0) {
                x0 = this.loadedScreens;
                goto L_216F4D0;
            }
            if (MEM64(this.loadedScreens + 0x18) >= MEM32(MEM64(this.loadedScreens + 0x10) + 0x18)) {
                x0 = this.loadedScreens;
                x9 = methodof(System.Collections.Generic.List<ScreenBase>.Add());
                goto L_216F480;
            }
            MEM32(this.loadedScreens + 0x18) = (MEM64(this.loadedScreens + 0x18) + 1);
            MEM64((MEM64(this.loadedScreens + 0x10) + MEM64(this.loadedScreens + 0x18)) + 0x20) = screen;
            IL2CPP_WRITE_BARRIER(((MEM64(this.loadedScreens + 0x10) + MEM64(this.loadedScreens + 0x18)) + 0x20), screen);
            goto L_216F494;
            L_216F480:
            System.Collections.Generic.List<object>.AddWithResize(x0, screen);
            L_216F494:
            if (this.ScreenRegistered == 0) goto L_216F4C0;
            goto MEM64(this.ScreenRegistered + 0x18); // indirect jump / switch
            L_216F4C0:
            return;
            L_216F4D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2170558 Offset: 0x2170558
        public void DeregisterScreen(ScreenBase screen)
        {
            if ((*(0x3B0C0C8) & 1) != 0) {
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_21705B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("UIControllerMain: Deregistering screen: " /* string literal */);
            *(0x3B0C0C8) = 1;
            L_21705B0:
            if (this.loadedScreens == 0) {
                x0 = this.loadedScreens;
                goto L_21706A4;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.loadedScreens, screen);
            if ((t1 & 1) == 0) goto L_2170694;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_21705E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_21705E8:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_2170658;
            if (screen == 0) {
                x21 = "UIControllerMain: Deregistering screen: " /* string literal */;
                goto L_217061C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(screen) + 0x168))(screen, MEM64(MEM64(screen) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t3;
            x21 = "UIControllerMain: Deregistering screen: " /* string literal */;
            goto L_2170620;
            L_217061C:
            x1 = 0;
            L_2170620:
            t4 = System.String.Concat(x21, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_2170644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_2170644:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 3);
            L_2170658:
            if (this.loadedScreens == 0) {
                x0 = this.loadedScreens;
                goto L_21706A4;
            }
            System.Collections.Generic.List<object>.Remove(this.loadedScreens, screen);
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_21706A4;
            }
            t5 = System.Collections.Generic.List<object>.Remove(this.navigationStack, screen);
            if (screen == 0) {
                x0 = t5;
                goto L_21706A4;
            }
            MEM32(screen + 0x74) = -1;
            L_2170694:
            return;
            L_21706A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public T GetLoadedScreen<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigator.GetLoadedScreen<object>
        // RVA: 0xDC7768 Offset: 0xDC7768
        public T GetLoadedScreen<T>()
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = this;
                x8 = MEM64(x1 + 0x38);
                goto L_DC77A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_DC77A0;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_DC77A0:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = MEM64(x8);
                goto L_DC77BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = MEM64(x8);
            L_DC77BC:
            t1 = System.Type.GetTypeFromHandle(x21);
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetLoadedScreen(this, t1, 0);
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x19 = MEM64(MEM64(x19 + 0x38) + 0x8);
                x20 = t2;
                goto L_DC77FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x8));
            x19 = x0;
            x20 = t2;
            L_DC77FC:
            if (x20 == 0) goto L_DC781C;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 != 0) goto L_DC7820;
            il2cpp_helper_0xB0EE7C(x20);
            L_DC781C:
            x0 = 0;
            L_DC7820:
            return x0;
        }

        // RVA: 0x217241C Offset: 0x217241C
        public ScreenBase GetLoadedScreen(Type t, bool excludeIfInNavigationStack = False)
        {
            if ((*(0x3B0C0C9) & 1) != 0) {
                x1 = t;
                x19 = excludeIfInNavigationStack;
                x2 = excludeIfInNavigationStack;
                x20 = t;
                x21 = this;
                goto L_217249C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            *(0x3B0C0C9) = 1;
            L_217249C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.loadedScreens == 0) {
                x0 = this.loadedScreens;
                goto L_21725B0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.loadedScreens);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(System.Type));
            L_21724F0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2172574;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2172514;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2172514:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21724F0;
            }
            if (this == 0) {
                x0 = t3;
                goto L_21725AC;
            }
            t4 = System.Object.GetType(this);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_217254C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_217254C:
            t5 = System.Type.op_Equality(x22, t);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21724F0;
            }
            if ((excludeIfInNavigationStack & 1) == 0) {
                x0 = t5;
                goto L_217256C;
            }
            if (((MEM32(this + 0x74) >> 31) & 1) == 0) {
                x0 = t5;
                goto L_21724F0;
            }
            x0 = t5;
            L_217256C:
            x19 = 5;
            goto L_217257C;
            L_2172574:
            x19 = 6;
            x21 = 0;
            L_217257C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2172588:
            return (x19 == 5 ? x21 : 0);
            L_21725AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21725B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21725CC;
            L_21725CC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2172604;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_217260C;
            }
            x19 = 0;
            x21 = 0;
            goto L_2172588;
            L_2172604:
            x20 = 0;
            goto L_2172618;
            L_217260C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2172618:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2172630;
            _Unwind_Resume(x19);
            L_2172630:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        public bool IsScreenOfTypeInNavigationStack<T>(out T screen) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigator.IsScreenOfTypeInNavigationStack<object>
        // RVA: 0xDC782C Offset: 0xDC782C
        public bool IsScreenOfTypeInNavigationStack<T>(out T screen)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x1 = screen;
                x19 = screen;
                x20 = x2;
                x21 = this;
                goto L_DC78A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x2 + 0x38) != 0) {
                x20 = x2;
                goto L_DC78A0;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x20 = x2;
            L_DC78A0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM64(screen) = 0;
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_DC79D4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.navigationStack);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_DC78E8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_DC7994;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_DC790C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_DC790C:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_DC78E8;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_DC793C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_DC793C:
            il2cpp_helper_0xB0EA84(this);
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x21 = x0;
                x22 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_DC7964;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x21 = x0;
            x22 = x0;
            L_DC7964:
            if (x21 == 0) goto L_DC78E8;
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) goto L_DC79D8;
            MEM64(screen) = x0;
            IL2CPP_WRITE_BARRIER(screen, x0);
            x19 = 1;
            x20 = 4;
            goto L_DC799C;
            L_DC7994:
            x19 = 0;
            x20 = 5;
            L_DC799C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_DC79B0:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_DC79D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_DC79D8:
            il2cpp_helper_0xB0EE7C(x21);
            goto L_DC79F8;
            L_DC79F8:
            if (x1 != 1) {
                x19 = x0;
                goto L_DC7A34;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_DC7A3C;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_DC79B0;
            L_DC7A34:
            x20 = 0;
            goto L_DC7A48;
            L_DC7A3C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_DC7A48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_DC7A68;
            _Unwind_Resume(x19);
            L_DC7A68:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2172BE0 Offset: 0x2172BE0
        private void Awake()
        {
            if ((*(0x3B0C0CA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_2172C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C0CA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_2172C14:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = this;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), this);
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RefreshBackButtonVisibility(this); // tail call
            return;
        }

        // RVA: 0x2172C40 Offset: 0x2172C40
        private void OnDestroy()
        {
            if ((*(0x3B0C0CB) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_2172C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C0CB) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_2172C70:
            MEM64(MEM64(MEM64(x19) + 0xB8)) = 0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x19) + 0xB8), 0); // tail call
            return;
        }

        // RVA: 0x2172C94 Offset: 0x2172C94
        private void Update()
        {
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RefreshBackButtonVisibility(this); // tail call
            return;
        }

        // RVA: 0x217175C Offset: 0x217175C
        private void RefreshBackButtonVisibility()
        {
            if ((*(0x3B0C0CC) & 1) != 0) {
                x20 = this;
                goto L_2171798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0CC) = 1;
            L_2171798:
            if (this.BackButton == 0) {
                x0 = this.BackButton;
                goto L_21718A0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.BackButton);
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21717D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21717D4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2171860;
            if (this.navigationStack == 0) {
                x0 = t3;
                goto L_21718A0;
            }
            if (MEM32(this.navigationStack + 0x18) < 2) goto L_2171860;
            t4 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21718A0;
            }
            if (MEM8(t4 + 0x3C) == 0) goto L_2171860;
            t5 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21718A0;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x178))(t5, MEM64(MEM64(t5) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t6;
                goto L_2171840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t6;
            L_2171840:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_2171884;
            if (x19 != 0) {
                x0 = 1;
                goto L_2171868;
            }
            x0 = 1;
            goto L_21718A0;
            L_2171860:
            if (x19 == 0) {
                x0 = 0;
                goto L_21718A0;
            }
            x0 = 0;
            L_2171868:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_2171884:
            t8 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_21718A0;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(t8) + 0x198))(t8, MEM64(MEM64(t8) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (x19 != 0) {
                x0 = t9;
                goto L_2171868;
            }
            x0 = t9;
            L_21718A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2172C98 Offset: 0x2172C98
        public Dictionary<Type, ScreenBase> get_ScreenNameMapping()
        {
            return this.screenNameMapping;
        }

        // RVA: 0x2172B68 Offset: 0x2172B68
        public ScreenBase GetScreenPrefab(Type t)
        {
            if ((*(0x3B0C0CD) & 1) != 0) {
                x1 = t;
                x19 = t;
                x20 = this;
                goto L_2172B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Type, ScreenBase>.TryGetValue()));
            *(0x3B0C0CD) = 1;
            L_2172B9C:
            local_8 = 0;
            if (this.screenNameMapping == 0) {
                x0 = this.screenNameMapping;
                goto L_2172BDC;
            }
            t1 = System.Collections.Generic.Dictionary<object, object>.TryGetValue(this.screenNameMapping, t, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_2172BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2172CA0 Offset: 0x2172CA0
        public ScreenBase get_RootScreen()
        {
            if ((*(0x3B0C0CE) & 1) != 0) {
                x19 = this;
                goto L_2172CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Item()));
            *(0x3B0C0CE) = 1;
            L_2172CD8:
            if (this.navigationStack == 0) {
                x0 = this.navigationStack;
                goto L_2172D18;
            }
            if (MEM32(this.navigationStack + 0x18) < 1) goto L_2172D08;
            return System.Collections.Generic.List<object>.get_Item(this.navigationStack, 0); // tail call
            L_2172D08:
            return 0;
            L_2172D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public bool GetCurrentScreenOfType<T>(out T screen) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigator.GetCurrentScreenOfType<object>
        // RVA: 0xDC7604 Offset: 0xDC7604
        public bool GetCurrentScreenOfType<T>(out T screen)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x19 = screen;
                x20 = x2;
                x21 = this;
                goto L_DC7640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x2 + 0x38) != 0) {
                x20 = x2;
                goto L_DC7640;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x20 = x2;
            L_DC7640:
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this);
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                x21 = t1;
                goto L_DC766C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            x21 = t1;
            L_DC766C:
            il2cpp_helper_0xB0EA84(x21);
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x22 = MEM64(MEM64(x20 + 0x38) + 0x8);
                x23 = x0;
                goto L_DC7694;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x22 = x0;
            x23 = x0;
            L_DC7694:
            if (x23 == 0) goto L_DC76B4;
            il2cpp_helper_0xB0EA84(x23);
            if (x0 != 0) goto L_DC76B8;
            il2cpp_helper_0xB0EE7C(x23);
            L_DC76B4:
            x0 = 0;
            L_DC76B8:
            MEM64(screen) = x0;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_DC76D8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_DC76D8:
            il2cpp_helper_0xB0EA84(x21);
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x20 = MEM64(MEM64(x20 + 0x38) + 0x8);
                x21 = x0;
                goto L_DC7700;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x20 = x0;
            x21 = x0;
            L_DC7700:
            if (x21 == 0) goto L_DC7724;
            il2cpp_helper_0xB0EA84(x21);
            if (x0 != 0) {
                x1 = x0;
                goto L_DC7728;
            }
            il2cpp_helper_0xB0EE7C(x21);
            L_DC7724:
            x1 = 0;
            L_DC7728:
            IL2CPP_WRITE_BARRIER(screen, x1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(screen);
                goto L_DC774C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(screen);
            L_DC774C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x2172D1C Offset: 0x2172D1C
        public void .ctor()
        {
            if ((*(0x3B0C0CF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<Type, ScreenBase>));
                goto L_2172D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Type, ScreenBase>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<Type, ScreenBase>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ScreenBase>));
            *(0x3B0C0CF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<Type, ScreenBase>));
            L_2172D78:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2172E28;
            System.Collections.Generic.Dictionary<object, object>.ctor(x0);
            this.screenNameMapping = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ScreenBase>));
            if (x0 == 0) goto L_2172E28;
            System.Collections.Generic.List<object>.ctor(x0);
            this.loadedScreens = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ScreenBase>));
            if (x0 == 0) goto L_2172E28;
            System.Collections.Generic.List<object>.ctor(x0);
            this.navigationStack = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            this.ScreenAlphaChangeRate = 0x40c00000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2172E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
