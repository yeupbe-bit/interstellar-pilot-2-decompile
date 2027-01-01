// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 705
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class PanCamera : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject OrbitScaleGesturePlatformSpecificView; // 0x18
        private PanGestureRecognizer <OrbitPanGesture>k__BackingField; // 0x20
        private float desiredCameraAngleY; // 0x28

        // ---- Methods ----

        // RVA: 0x21FD28C Offset: 0x21FD28C
        public PanGestureRecognizer get_OrbitPanGesture()
        {
            return this.<OrbitPanGesture>k__BackingField;
        }

        // RVA: 0x21FD294 Offset: 0x21FD294
        private void set_OrbitPanGesture(PanGestureRecognizer value)
        {
            this.<OrbitPanGesture>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x21FD29C Offset: 0x21FD29C
        private void OnEnable()
        {
            if ((*(0x3B0C651) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(DigitalRubyShared.PanGestureRecognizer));
                goto L_21FD2F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.PanCamera.PanGestureUpdated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.PanGestureRecognizer));
            *(0x3B0C651) = 1;
            x21 = &slot(typeof(DigitalRubyShared.PanGestureRecognizer));
            L_21FD2F8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21FD3BC;
            DigitalRubyShared.PanGestureRecognizer.ctor(x0);
            this.<OrbitPanGesture>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            if (x0 == 0) goto L_21FD3BC;
            DigitalRubyShared.GestureRecognizerStateUpdatedDelegate.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.PanCamera.PanGestureUpdated()));
            if (MEM64((this + 0x20)) == 0) goto L_21FD3BC;
            DigitalRubyShared.GestureRecognizer.add_StateUpdated(MEM64((this + 0x20)), x0);
            if (this.<OrbitPanGesture>k__BackingField == 0) {
                x0 = this.<OrbitPanGesture>k__BackingField;
                goto L_21FD3BC;
            }
            MEM64(this.<OrbitPanGesture>k__BackingField + 0xC0) = this.OrbitScaleGesturePlatformSpecificView;
            IL2CPP_WRITE_BARRIER((this.<OrbitPanGesture>k__BackingField + 0xC0), this.OrbitScaleGesturePlatformSpecificView);
            if (MEM32(typeof(DigitalRubyShared.FingersScript) + 0xE0) != 0) {
                x20 = (this + 0x20);
                goto L_21FD398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(DigitalRubyShared.FingersScript));
            x20 = (this + 0x20);
            L_21FD398:
            t1 = DigitalRubyShared.FingersScript.get_Instance();
            if (t1 == 0) {
                x0 = t1;
                goto L_21FD3BC;
            }
            return DigitalRubyShared.FingersScript.AddGesture(t1, MEM64(x20)); // tail call
            L_21FD3BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FD3C0 Offset: 0x21FD3C0
        private void PanGestureUpdated(GestureRecognizer r)
        {
            if ((*(0x3B0C652) & 1) != 0) {
                x1 = r;
                x19 = this;
                x21 = r;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FD41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C652) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FD41C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FD430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FD430:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD8C0;
            if (MEM32(x0 + 0xE0) != 0) goto L_21FD448;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21FD448:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21FD468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21FD468:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FD47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FD47C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FD8E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FD8E4;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t1 & 1) == 0) goto L_21FD8C0;
            if (r == 0) {
                x0 = t1;
                goto L_21FD8E4;
            }
            if (MEM32(r + 0x10) != 2) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                x8 = MEM32(r + 0x10);
                goto L_21FD590;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_21FD4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = 0x3b07000;
            L_21FD4C8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21FD4E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21FD4E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FD4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FD4F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FD8E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FD8E4;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) == 2) goto L_21FD520;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) = 2;
            L_21FD520:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FD530;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FD530:
            if (MEM8(x24 + 0xB16) != 0) goto L_21FD54C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21FD54C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FD560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FD560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD8E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_21FD8E4;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_21FD8E4;
            }
            UnityEngine.Transform.get_eulerAngles(t2);
            this.desiredCameraAngleY = f1;
            x8 = MEM32(r + 0x10);
            L_21FD590:
            if (x8 != 4) goto L_21FD8C0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21FD5A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21FD5A8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21FD5C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21FD5C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FD5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FD5D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FD8E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FD8E4;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) == 2) goto L_21FD600;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) = 2;
            L_21FD600:
            t3 = DigitalRubyShared.GestureRecognizer.get_VelocityX(r);
            t4 = DigitalRubyShared.GestureRecognizer.get_VelocityY(r);
            t5 = RealTime.get_deltaTime();
            t6 = RealTime.get_deltaTime();
            if (MEM8(x23 + 0x7FB) != 0) {
                f10 = t3;
                f11 = t5;
                f8 = t4;
                f9 = t6;
                goto L_21FD654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f10 = t3;
            f11 = t5;
            f8 = t4;
            f9 = t6;
            L_21FD654:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FD668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FD668:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FD8E4;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t7 == 0) {
                x0 = t7;
                goto L_21FD8E4;
            }
            if (MEM64(t7 + 0x140) == 0) {
                x0 = t7;
                goto L_21FD8E4;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f13 = MEM32(MEM64(t7 + 0x140) + 0x34);
                f14 = MEM32(MEM64(t7 + 0x140) + 0x38);
                x21 = MEM64(t7 + 0x140);
                goto L_21FD69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f13 = MEM32(MEM64(t7 + 0x140) + 0x34);
            f14 = MEM32(MEM64(t7 + 0x140) + 0x38);
            x21 = MEM64(t7 + 0x140);
            L_21FD69C:
            if (MEM8(x24 + 0xB16) != 0) goto L_21FD6B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21FD6B8:
            local_4c = f9;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FD6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FD6D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD8E4;
            if (MEM8(x24 + 0xB16) != 0) {
                f12 = ?;
                f15 = MEM32(x21 + 0x3C);
                f8 = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98) >= 0 ? min(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98), ?) : 0);
                f9 = f8;
                goto L_21FD718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = 1;
            f12 = ?;
            f15 = MEM32(x21 + 0x3C);
            f8 = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98) >= 0 ? min(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98), ?) : 0);
            f9 = f8;
            x0 = MEM64(x20);
            L_21FD718:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FD728;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_21FD728:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21FD8E4;
            }
            t8 = Pixelfactor.IP.Engine.GameController.GetCameraDragRotateSensitivityMultiplier(MEM64(MEM64(x0 + 0xB8) + 0x8));
            t9 = DigitalRubyShared.DeviceInfo.PixelsToUnits(0);
            this.desiredCameraAngleY = (this.desiredCameraAngleY + (((f15 * (f13 + ((f14 - f13) * f8))) * t8) * t9));
            if (MEM8(x24 + 0xB16) != 0) {
                f10 = MEM32(x21 + 0x40);
                f11 = MEM32(x21 + 0x44);
                goto L_21FD790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            f10 = MEM32(x21 + 0x40);
            f11 = MEM32(x21 + 0x44);
            L_21FD790:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FD7A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FD7A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FD8E4;
            if (MEM8(x23 + 0x7FB) != 0) {
                f12 = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98) >= 0 ? min(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98), f12) : 0);
                f13 = MEM32(x21 + 0x3C);
                goto L_21FD7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f12 = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98) >= 0 ? min(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98), f12) : 0);
            f13 = MEM32(x21 + 0x3C);
            L_21FD7E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FD7F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FD7F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FD8E4;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t10 == 0) {
                x0 = t10;
                goto L_21FD8E4;
            }
            t11 = DigitalRubyShared.DeviceInfo.PixelsToUnits(0);
            Pixelfactor.IP.Engine.HudCamera.set_CameraElevation(t10, 0);
            if (MEM8(x23 + 0x7FB) != 0) goto L_21FD868;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21FD868:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FD87C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FD87C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FD8E4;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t12 == 0) {
                x0 = t12;
                goto L_21FD8E4;
            }
            Pixelfactor.IP.Engine.HudCamera.SetCameraDesiredRotationY(t12, 0); // tail call
            return;
            L_21FD8C0:
            return;
            L_21FD8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FD8E8 Offset: 0x21FD8E8
        private void OnDisable()
        {
            if ((*(0x3B0C653) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(DigitalRubyShared.FingersScript));
                goto L_21FD91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            *(0x3B0C653) = 1;
            x20 = &slot(typeof(DigitalRubyShared.FingersScript));
            L_21FD91C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FD92C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FD92C:
            t1 = DigitalRubyShared.FingersScript.get_HasInstance();
            if ((t1 & 1) == 0) goto L_21FD968;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FD948;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FD948:
            t2 = DigitalRubyShared.FingersScript.get_Instance();
            if (t2 == 0) {
                x0 = t2;
                goto L_21FD974;
            }
            return DigitalRubyShared.FingersScript.RemoveGesture(t2, this.<OrbitPanGesture>k__BackingField); // tail call
            L_21FD968:
            return;
            L_21FD974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FD978 Offset: 0x21FD978
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
