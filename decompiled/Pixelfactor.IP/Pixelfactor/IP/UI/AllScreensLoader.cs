// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 77
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class AllScreensLoader : MonoBehaviour
    {
        // ---- Fields ----
        public ScreenNavigator ScreenNavigator; // 0x18

        // ---- Methods ----

        // RVA: 0x1D769B8 Offset: 0x1D769B8
        private void Start()
        {
            if ((*(0x3B09D51) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D76A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Type, ScreenBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<Type, ScreenBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<Type, ScreenBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<Type, ScreenBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<Type, ScreenBase>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequestSimple));
            *(0x3B09D51) = 1;
            L_1D76A3C:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            if (this.ScreenNavigator == 0) goto L_1D76B78;
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = MEM64(this.ScreenNavigator + 0x30);
                goto L_1D76B78;
            }
            t1 = System.Collections.Generic.Dictionary<object, object>.GetEnumerator(MEM64(this.ScreenNavigator + 0x30));
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<Type, ScreenBase>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<Type, ScreenBase>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequestSimple));
            x26 = 0x101;
            L_1D76AA4:
            t2 = System.Collections.Generic.Dictionary.Enumerator<object, object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D76B48;
            }
            if (this.ScreenNavigator == 0) {
                x0 = this.ScreenNavigator;
                goto L_1D76B70;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetLoadedScreen(this.ScreenNavigator, 0x3b09000, 0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b09000;
                x21 = t3;
                goto L_1D76AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b09000;
            x21 = t3;
            L_1D76AE4:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D76AA4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1D76B74;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequestSimple.ctor(x0);
            MEM64(x0 + 0x20) = x20;
            MEM16((x0 + 0x20) - 0x10) = x26;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x20);
            t5 = Pixelfactor.IP.UI.AllScreensLoader.LoadAndNavigateToScreenCoroutine(this, x0);
            t6 = UnityEngine.MonoBehaviour.StartCoroutine(this, t5);
            x0 = t6;
            goto L_1D76AA4;
            L_1D76B48:
            System.Collections.Generic.Dictionary.Enumerator<object, object>.Dispose((sp + 0x30));
            L_1D76B54:
            return;
            L_1D76B70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D76B74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D76B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D76B9C;
            L_1D76B9C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D76BD0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.Dictionary.Enumerator<object, object>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) goto L_1D76B54;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D76BD0:
            x20 = 0;
            goto L_1D76BDC;
            L_1D76BDC:
            System.Collections.Generic.Dictionary.Enumerator<object, object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1D76BF4;
            _Unwind_Resume(x19);
            L_1D76BF4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D76C00 Offset: 0x1D76C00
        private IEnumerator LoadAndNavigateToScreenCoroutine(ScreenNavigationRequestSimple request)
        {
            if ((*(0x3B09D52) & 1) != 0) {
                x1 = request;
                x19 = request;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.AllScreensLoader.<LoadAndNavigateToScreenCoroutine>d__2));
                goto L_1D76C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.AllScreensLoader.<LoadAndNavigateToScreenCoroutine>d__2));
            *(0x3B09D52) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.AllScreensLoader.<LoadAndNavigateToScreenCoroutine>d__2));
            L_1D76C3C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D76C8C;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            MEM64(x0 + 0x28) = request;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), request);
            return x0;
            L_1D76C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D76CB8 Offset: 0x1D76CB8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
