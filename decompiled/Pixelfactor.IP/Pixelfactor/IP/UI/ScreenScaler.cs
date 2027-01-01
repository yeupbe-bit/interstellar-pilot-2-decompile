// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 239
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScreenScaler : MonoBehaviour
    {
        // ---- Fields ----
        private ScreenNavigator screenNavigator; // 0x18

        // ---- Methods ----

        // RVA: 0x20A75C8 Offset: 0x20A75C8
        private void Awake()
        {
            if ((*(0x3B0B93B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20A75FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B93B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20A75FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.screenNavigator;
                goto L_20A7610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.screenNavigator;
            L_20A7610:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A7638;
            Pixelfactor.IP.UI.ScreenScaler.OnScreenNavigatorChanged(this, 0, x2); // tail call
            return;
            L_20A7638:
            return;
        }

        // RVA: 0x20A7794 Offset: 0x20A7794
        private void Start()
        {
            if ((*(0x3B0B93C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20A77D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0B93C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20A77D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.screenNavigator;
                goto L_20A77E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.screenNavigator;
            L_20A77E8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A7820;
            Pixelfactor.IP.UI.ScreenScaler.set_ScreenNavigator(this, MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8))); // tail call
            return;
            L_20A7820:
            return;
        }

        // RVA: 0x20A78D0 Offset: 0x20A78D0
        public void ScaleScreens()
        {
            if ((*(0x3B0B93D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20A7910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B93D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20A7910:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.screenNavigator;
                goto L_20A7924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.screenNavigator;
            L_20A7924:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) goto L_20A79A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20A794C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20A794C:
            if (*(0x3B07B16) != 0) goto L_20A796C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20A796C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A7980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A7980:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20A79B0;
            }
            Pixelfactor.IP.Engine.GameController.get_InterfaceReferenceHeight(MEM64(MEM64(x0 + 0xB8) + 0x8));
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreens(this, x1); // tail call
            return;
            L_20A79A4:
            return;
            L_20A79B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A79B4 Offset: 0x20A79B4
        public void ScaleScreens(float height)
        {
            if ((*(0x3B0B93E) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = height;
                x19 = this;
                goto L_20A7A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CanvasScaler>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasScaler>.get_Count()));
            *(0x3B0B93E) = 1;
            f8 = f0;
            L_20A7A28:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (*(0x3B067FC) != 0) goto L_20A7A50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20A7A50:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20A7B38;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x20);
                goto L_20A7B38;
            }
            t1 = UnityEngine.Component.GetComponent<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x20));
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(t1, t1, x2);
            if (this.screenNavigator == 0) goto L_20A7B38;
            if (MEM64(this.screenNavigator + 0x48) == 0) {
                x0 = MEM64(this.screenNavigator + 0x48);
                goto L_20A7B38;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.screenNavigator + 0x48));
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScreenBase>.MoveNext()));
            L_20A7AC0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A7B14;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_20A7B34;
            }
            if (*(0x90) == 0) {
                x8 = 0;
                goto L_20A7AF8;
            }
            if (MEM32(*(0x90) + 0x18) < 1) {
                x8 = 0;
                goto L_20A7AF8;
            }
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(t3, *(0x90), x2);
            goto L_20A7AC0;
            L_20A7AF8:
            t4 = UnityEngine.Component.get_gameObject(x8);
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(t4, t4, x2);
            goto L_20A7AC0;
            L_20A7B14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20A7B20:
            return;
            L_20A7B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A7B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A7B4C;
            L_20A7B4C:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A7B88;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_20A7B20;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_20A7B88:
            x20 = 0;
            goto L_20A7B94;
            L_20A7B94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20A7BB4;
            _Unwind_Resume(x19);
            L_20A7BB4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A7F30 Offset: 0x20A7F30
        public void ScaleScreen(GameObject gameObject)
        {
            if ((*(0x3B0B93F) & 1) != 0) {
                x1 = gameObject;
                x19 = gameObject;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20A7F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B93F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20A7F64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A7F74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A7F74:
            if (*(0x3B07B16) != 0) goto L_20A7F94;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20A7F94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A7FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A7FA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20A7FCC;
            }
            Pixelfactor.IP.Engine.GameController.get_InterfaceReferenceHeight(MEM64(MEM64(x0 + 0xB8) + 0x8));
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(x0, gameObject, x2); // tail call
            return;
            L_20A7FCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A7EC4 Offset: 0x20A7EC4
        public void ScaleScreen(GameObject gameObject, float height)
        {
            if ((*(0x3B0B940) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = gameObject;
                x19 = gameObject;
                x2 = height;
                goto L_20A7EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<CanvasScaler>()));
            *(0x3B0B940) = 1;
            f8 = f0;
            L_20A7EF8:
            if (gameObject == 0) goto L_20A7F2C;
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(gameObject, 1);
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(t1, t1, x2); // tail call
            return;
            L_20A7F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A7BE4 Offset: 0x20A7BE4
        public void ScaleScreen(IEnumerable<CanvasScaler> canvasScalers, float height)
        {
            if ((*(0x3B0B941) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = canvasScalers;
                x19 = canvasScalers;
                x2 = height;
                x20 = 0x3b0b000;
                goto L_20A7C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CanvasScaler>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CanvasScaler>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B941) = 1;
            f8 = f0;
            x20 = 0x3b0b000;
            L_20A7C44:
            if (canvasScalers == 0) goto L_20A7E08;
            if (MEM16(MEM64(canvasScalers) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CanvasScaler>);
                goto L_20A7C80;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<CanvasScaler>);
            x10 = (MEM64(MEM64(canvasScalers) + 0xB0) + 8);
            x8 = MEM64(canvasScalers);
            x9 = MEM16(MEM64(canvasScalers) + 0x12A);
            L_20A7C68:
            if (MEM64(x10 - 0x8) == x1) goto L_20A7C90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A7C68;
            }
            L_20A7C80:
            il2cpp_helper_0xB00148(canvasScalers);
            goto L_20A7C9C;
            L_20A7C90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A7C9C:
            t1 = INDIRECT_CALL(MEM64(x0))(canvasScalers, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x21 = &slot(typeof(System.IDisposable));
                goto L_20A7E0C;
            }
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<CanvasScaler>));
            L_20A7CC8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_20A7CF8;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20A7CE0:
            if (MEM64(x10 - 0x8) == x1) goto L_20A7D08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A7CE0;
            }
            L_20A7CF8:
            il2cpp_helper_0xB00148(x19);
            goto L_20A7D14;
            L_20A7D08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A7D14:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A7D8C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_20A7D54;
            }
            x0 = t2;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20A7D3C:
            if (MEM64(x10 - 0x8) == x1) goto L_20A7D64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A7D3C;
            }
            L_20A7D54:
            il2cpp_helper_0xB00148(x19);
            goto L_20A7D70;
            L_20A7D64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A7D70:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(t3, t3, x2);
            goto L_20A7CC8;
            L_20A7D8C:
            x20 = 0;
            L_20A7D90:
            if (x19 == 0) goto L_20A7DEC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_20A7DC4;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20A7DAC:
            if (MEM64(x10 - 0x8) == x1) goto L_20A7DD4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A7DAC;
            }
            L_20A7DC4:
            il2cpp_helper_0xB00148(x19);
            goto L_20A7DE0;
            L_20A7DD4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A7DE0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20A7DEC:
            if (x20 != 0) goto L_20A7E10;
            return;
            L_20A7E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A7E0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A7E10:
            il2cpp_helper_0xAF5570(x20);
            goto L_20A7E24;
            L_20A7E24:
            if (x1 != 1) goto L_20A7E3C;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x20 = MEM64(t5);
            goto L_20A7D90;
            L_20A7E3C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_20A7EA0;
            }
            x20 = 0;
            L_20A7E48:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_20A7E78;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20A7E60:
            if (MEM64(x10 - 0x8) == x1) goto L_20A7E88;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A7E60;
            }
            L_20A7E78:
            il2cpp_helper_0xB00148(x19);
            goto L_20A7E94;
            L_20A7E88:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A7E94:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20A7EA0:
            if (x20 != 0) goto L_20A7EAC;
            _Unwind_Resume(x0);
            L_20A7EAC:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_20A7E48;
            goto L_20A7EA0;
        }

        // RVA: 0x20A7BC0 Offset: 0x20A7BC0
        public void ScaleScreen(CanvasScaler canvasScaler, float height)
        {
            if (canvasScaler == 0) {
                x0 = this;
                x1 = canvasScaler;
                x2 = height;
                goto L_20A7BE0;
            }
            UnityEngine.UI.CanvasScaler.set_referenceResolution(canvasScaler, 0); // tail call
            return;
            L_20A7BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A7FD0 Offset: 0x20A7FD0
        public ScreenNavigator get_ScreenNavigator()
        {
            return this.screenNavigator;
        }

        // RVA: 0x20A782C Offset: 0x20A782C
        public void set_ScreenNavigator(ScreenNavigator value)
        {
            if ((*(0x3B0B942) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20A7868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B942) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20A7868:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x18);
                x22 = this.screenNavigator;
                goto L_20A7880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x18);
            x22 = this.screenNavigator;
            L_20A7880:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_20A78C0;
            this.screenNavigator = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.UI.ScreenScaler.OnScreenNavigatorChanged(this, this.screenNavigator, x2); // tail call
            return;
            L_20A78C0:
            return;
        }

        // RVA: 0x20A7644 Offset: 0x20A7644
        private void OnScreenNavigatorChanged(ScreenNavigator oldScreenNavigator, ScreenNavigator newScreenNavigator)
        {
            if ((*(0x3B0B943) & 1) != 0) {
                x1 = oldScreenNavigator;
                x19 = this;
                x2 = newScreenNavigator;
                x20 = oldScreenNavigator;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A769C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenScaler.ScreenNavigator_ScreenRegistered()));
            *(0x3B0B943) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A769C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20A76AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20A76AC:
            t1 = UnityEngine.Object.op_Inequality(oldScreenNavigator, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(methodof(Pixelfactor.IP.UI.ScreenScaler.ScreenNavigator_ScreenRegistered()));
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
                goto L_20A7704;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
            if (x0 == 0) goto L_20A7790;
            Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.ScreenScaler.ScreenNavigator_ScreenRegistered()));
            if (oldScreenNavigator == 0) goto L_20A7790;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.remove_ScreenRegistered(oldScreenNavigator, x0);
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScreenScaler.ScreenNavigator_ScreenRegistered()));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler));
            L_20A7704:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.screenNavigator;
                goto L_20A7718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.screenNavigator;
            L_20A7718:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20A777C;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_20A7790;
            Pixelfactor.IP.UI.Screens.ScreenRegisteredHandler.ctor(x0, this, MEM64(x23));
            if (this.screenNavigator == 0) goto L_20A7790;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.add_ScreenRegistered(this.screenNavigator, x0);
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreens(this); // tail call
            return;
            L_20A777C:
            return;
            L_20A7790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A7FD8 Offset: 0x20A7FD8
        private void ScreenNavigator_ScreenRegistered(ScreenNavigator sender, ScreenBase newScreen)
        {
            if ((*(0x3B0B944) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = newScreen;
                x2 = newScreen;
                goto L_20A8004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B944) = 1;
            L_20A8004:
            if (newScreen == 0) goto L_20A808C;
            t1 = UnityEngine.Component.get_gameObject(newScreen);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20A8034;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20A8034:
            if (*(0x3B07B16) != 0) goto L_20A8054;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20A8054:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A8068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A8068:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20A808C;
            }
            Pixelfactor.IP.Engine.GameController.get_InterfaceReferenceHeight(MEM64(MEM64(x0 + 0xB8) + 0x8));
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(x0, x19, x2); // tail call
            return;
            L_20A808C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A8090 Offset: 0x20A8090
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
