// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Hud
// TypeDefIndex: 316
// ============================================================================
namespace Pixelfactor.IP.UI.Hud
{
    public class HudTapInputController : MonoBehaviour
    {
        // ---- Fields ----
        public HudScreen Hud; // 0x18
        private TapGestureRecognizer tapGesture; // 0x20

        // ---- Methods ----

        // RVA: 0x2156ADC Offset: 0x2156ADC
        private void OnEnable()
        {
            if ((*(0x3B0BFC3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(DigitalRubyShared.TapGestureRecognizer));
                goto L_2156B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Hud.HudTapInputController.TapGesture_StateUpdated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.TapGestureRecognizer));
            *(0x3B0BFC3) = 1;
            x21 = &slot(typeof(DigitalRubyShared.TapGestureRecognizer));
            L_2156B38:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2156C1C;
            DigitalRubyShared.TapGestureRecognizer.ctor(x0);
            DigitalRubyShared.GestureRecognizer.set_MaximumNumberOfTouchesToTrack(x0, 1);
            this.tapGesture = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            if (x0 == 0) goto L_2156C1C;
            DigitalRubyShared.GestureRecognizerStateUpdatedDelegate.ctor(x0, this, methodof(Pixelfactor.IP.UI.Hud.HudTapInputController.TapGesture_StateUpdated()));
            if (MEM64((this + 0x20)) == 0) goto L_2156C1C;
            DigitalRubyShared.GestureRecognizer.add_StateUpdated(MEM64((this + 0x20)), x0);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (this.tapGesture == 0) {
                x0 = t1;
                goto L_2156C1C;
            }
            MEM64(this.tapGesture + 0xC0) = t1;
            IL2CPP_WRITE_BARRIER((this.tapGesture + 0xC0), t1);
            if (MEM32(typeof(DigitalRubyShared.FingersScript) + 0xE0) != 0) {
                x20 = (this + 0x20);
                goto L_2156BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(DigitalRubyShared.FingersScript));
            x20 = (this + 0x20);
            L_2156BF8:
            t2 = DigitalRubyShared.FingersScript.get_Instance();
            if (t2 == 0) {
                x0 = t2;
                goto L_2156C1C;
            }
            return DigitalRubyShared.FingersScript.AddGesture(t2, MEM64(x20)); // tail call
            L_2156C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2156C20 Offset: 0x2156C20
        private void TapGesture_StateUpdated(GestureRecognizer gesture)
        {
            if (this.Hud == 0) {
                x0 = this;
                x1 = gesture;
                goto L_2156CBC;
            }
            if (MEM64(this.Hud + 0xC8) == 0) {
                x0 = MEM64(this.Hud + 0xC8);
                goto L_2156CBC;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.GetHudComponentActive(MEM64(this.Hud + 0xC8), 7);
            if ((t1 & 1) == 0) goto L_2156C94;
            if (gesture == 0) {
                x0 = t1;
                goto L_2156CBC;
            }
            if (MEM32(gesture + 0x10) != 8) goto L_2156C94;
            t2 = Pixelfactor.IP.UI.UI.get_IsMobileDevice();
            if ((t2 & 1) != 0) {
                x19 = gesture;
                x20 = this;
                goto L_2156CA0;
            }
            t3 = Pixelfactor.IP.UI.GestureRecognizerExtensions.IsRightMouseButton(gesture);
            if ((t3 & 1) == 0) goto L_2156CA0;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_2156CBC;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.TargetSelectRightButton(this.Hud); // tail call
            return;
            L_2156C94:
            return;
            L_2156CA0:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_2156CBC;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.TargetSelectLeftButton(this.Hud, 0); // tail call
            return;
            L_2156CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2156CC0 Offset: 0x2156CC0
        private void OnDisable()
        {
            if ((*(0x3B0BFC4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(DigitalRubyShared.FingersScript));
                goto L_2156CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            *(0x3B0BFC4) = 1;
            x21 = &slot(typeof(DigitalRubyShared.FingersScript));
            L_2156CF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2156D04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2156D04:
            t1 = DigitalRubyShared.FingersScript.get_Instance();
            if (t1 == 0) {
                x0 = t1;
                goto L_2156D24;
            }
            return DigitalRubyShared.FingersScript.RemoveGesture(t1, this.tapGesture); // tail call
            L_2156D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2156D28 Offset: 0x2156D28
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
