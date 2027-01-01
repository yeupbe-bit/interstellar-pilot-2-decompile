// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 706
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class PinchZoomCamera : MonoBehaviour
    {
        // ---- Fields ----
        private ScaleGestureRecognizer <ScaleGesture>k__BackingField; // 0x18
        public float ZoomSpeed; // 0x20
        public float ZoomThresholdUnits; // 0x24
        public GameObject PlatformSpecificView; // 0x28

        // ---- Methods ----

        // RVA: 0x21FD980 Offset: 0x21FD980
        public ScaleGestureRecognizer get_ScaleGesture()
        {
            return this.<ScaleGesture>k__BackingField;
        }

        // RVA: 0x21FD988 Offset: 0x21FD988
        private void set_ScaleGesture(ScaleGestureRecognizer value)
        {
            this.<ScaleGesture>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x21FD990 Offset: 0x21FD990
        private void OnEnable()
        {
            if ((*(0x3B0C654) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(DigitalRubyShared.ScaleGestureRecognizer));
                goto L_21FD9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.PinchZoomCamera.ScaleGesture_Updated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.ScaleGestureRecognizer));
            *(0x3B0C654) = 1;
            x21 = &slot(typeof(DigitalRubyShared.ScaleGestureRecognizer));
            L_21FD9EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21FDAC0;
            DigitalRubyShared.ScaleGestureRecognizer.ctor(x0);
            MEM32(x0 + 0x11C) = this.ZoomSpeed;
            this.<ScaleGesture>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            if (x0 == 0) goto L_21FDAC0;
            DigitalRubyShared.GestureRecognizerStateUpdatedDelegate.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.PinchZoomCamera.ScaleGesture_Updated()));
            if (MEM64((this + 0x18)) == 0) goto L_21FDAC0;
            DigitalRubyShared.GestureRecognizer.add_StateUpdated(MEM64((this + 0x18)), x0);
            if (MEM64((this + 0x18)) == 0) {
                x0 = MEM64((this + 0x18));
                goto L_21FDAC0;
            }
            MEM32(MEM64((this + 0x18)) + 0x120) = this.ZoomThresholdUnits;
            MEM64(MEM64((this + 0x18)) + 0xC0) = this.PlatformSpecificView;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x18)) + 0xC0), this.PlatformSpecificView);
            if (MEM32(typeof(DigitalRubyShared.FingersScript) + 0xE0) != 0) {
                x20 = (this + 0x18);
                goto L_21FDA9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(DigitalRubyShared.FingersScript));
            x20 = (this + 0x18);
            L_21FDA9C:
            t1 = DigitalRubyShared.FingersScript.get_Instance();
            if (t1 == 0) {
                x0 = t1;
                goto L_21FDAC0;
            }
            return DigitalRubyShared.FingersScript.AddGesture(t1, MEM64(x20)); // tail call
            L_21FDAC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FDAC4 Offset: 0x21FDAC4
        private void OnDisable()
        {
            if ((*(0x3B0C655) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(DigitalRubyShared.FingersScript));
                goto L_21FDAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            *(0x3B0C655) = 1;
            x20 = &slot(typeof(DigitalRubyShared.FingersScript));
            L_21FDAF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FDB08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FDB08:
            t1 = DigitalRubyShared.FingersScript.get_HasInstance();
            if ((t1 & 1) == 0) goto L_21FDB44;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FDB24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FDB24:
            t2 = DigitalRubyShared.FingersScript.get_Instance();
            if (t2 == 0) {
                x0 = t2;
                goto L_21FDB50;
            }
            return DigitalRubyShared.FingersScript.RemoveGesture(t2, this.<ScaleGesture>k__BackingField); // tail call
            L_21FDB44:
            return;
            L_21FDB50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FDB54 Offset: 0x21FDB54
        private void ScaleGesture_Updated(GestureRecognizer gesture)
        {
            if ((*(0x3B0C656) & 1) != 0) {
                x0 = this;
                x1 = gesture;
                x19 = this;
                x20 = gesture;
                goto L_21FDB8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C656) = 1;
            L_21FDB8C:
            if (gesture == 0) goto L_21FDD1C;
            if (MEM32(gesture + 0x10) != 4) goto L_21FDD08;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FDBB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FDBB4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21FDBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21FDBD4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FDBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FDBE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FDD1C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FDD1C;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t1 & 1) == 0) goto L_21FDD08;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21FDC18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21FDC18:
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FDC34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FDC34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FDC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FDC48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FDD1C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21FDD1C;
            }
            if (this.<ScaleGesture>k__BackingField == 0) {
                x0 = this.<ScaleGesture>k__BackingField;
                goto L_21FDD1C;
            }
            t3 = DigitalRubyShared.ScaleGestureRecognizer.get_ScaleDistanceDeltaY(this.<ScaleGesture>k__BackingField);
            Pixelfactor.IP.Engine.HudCamera.set_CamUnitDistance(t2, 0);
            if (MEM8(x22 + 0x7FB) != 0) goto L_21FDCA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21FDCA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FDCB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FDCB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FDD1C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_21FDD1C;
            }
            if (this.<ScaleGesture>k__BackingField == 0) {
                x0 = this.<ScaleGesture>k__BackingField;
                goto L_21FDD1C;
            }
            t5 = DigitalRubyShared.ScaleGestureRecognizer.get_ScaleDistanceDeltaY(this.<ScaleGesture>k__BackingField);
            Pixelfactor.IP.Engine.HudCamera.set_CameraElevation(t4, 0); // tail call
            return;
            L_21FDD08:
            return;
            L_21FDD1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FDD20 Offset: 0x21FDD20
        public void .ctor()
        {
            this.ZoomSpeed = *(0x2B455C0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
