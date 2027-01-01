// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1176
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class HudCamera : MonoBehaviour
    {
        // ---- Fields ----
        private WaitForFixedUpdate _waitForFixedUpdate; // 0x18
        private Vector3 camDesiredPosition; // 0x20
        private Vector3 camDesiredRotation; // 0x2C
        private float cameraElevation; // 0x38
        private float camUnitDistance; // 0x3C
        public Unit SpectateTarget; // 0x40
        private Nullable<HudTarget> currentHudTarget; // 0x48
        private Vector3 lastKnownUnitWorldPosition; // 0x70
        private HudCamera.LostTargetHandler LostTarget; // 0x80
        public float LastTimeChangedTarget; // 0x88

        // ---- Methods ----

        // RVA: 0x1F3B634 Offset: 0x1F3B634
        private EngineASX get_Engine()
        {
            if ((*(0x3B0ACB3) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3B664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACB3) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3B664:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F3B674;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F3B674:
            if (*(0x3B067FB) != 0) goto L_1F3B694;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3B694:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F3B6A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F3B6A8:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1F3B6BC Offset: 0x1F3B6BC
        public void add_LostTarget(HudCamera.LostTargetHandler value)
        {
            if ((*(0x3B0ACB4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F3B6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.HudCamera.LostTargetHandler));
            *(0x3B0ACB4) = 1;
            L_1F3B6F0:
            x20 = (this + 0x80);
            x21 = this.LostTarget;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.HudCamera.LostTargetHandler));
            L_1F3B6FC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F3B724;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F3B750;
            }
            x8 = t1;
            L_1F3B724:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F3B6FC;
            }
            return;
            L_1F3B750:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F3B758 Offset: 0x1F3B758
        public void remove_LostTarget(HudCamera.LostTargetHandler value)
        {
            if ((*(0x3B0ACB5) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F3B78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.HudCamera.LostTargetHandler));
            *(0x3B0ACB5) = 1;
            L_1F3B78C:
            x20 = (this + 0x80);
            x21 = this.LostTarget;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.HudCamera.LostTargetHandler));
            L_1F3B798:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F3B7C0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F3B7EC;
            }
            x8 = t1;
            L_1F3B7C0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F3B798;
            }
            return;
            L_1F3B7EC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F3B7F4 Offset: 0x1F3B7F4
        public float get_CamUnitDistance()
        {
            return this;
        }

        // RVA: 0x1F3B7FC Offset: 0x1F3B7FC
        public void set_CamUnitDistance(float value)
        {
            this.camUnitDistance = (f0 >= 0 ? min(f0, ?) : 0);
            return;
        }

        // RVA: 0x1F3B818 Offset: 0x1F3B818
        public bool get_HasChangeTargetCooldownExpired()
        {
            if ((*(0x3B0ACB6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3B850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACB6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3B850:
            t1 = RealTime.get_time();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                f9 = this.LastTimeChangedTarget;
                goto L_1F3B870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            f9 = this.LastTimeChangedTarget;
            L_1F3B870:
            if (*(0x3B067FB) != 0) goto L_1F3B890;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3B890:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3B8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3B8A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3B8E4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3B8E4;
            }
            if (MEM64(t2 + 0x140) == 0) {
                x0 = t2;
                goto L_1F3B8E4;
            }
            return (f8 > (f9 + MEM32(MEM64(t2 + 0x140) + 0x30)) ? 1 : 0);
            L_1F3B8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3B8F0 Offset: 0x1F3B8F0
        public Nullable<HudTarget> get_CurrentHudTarget()
        {
            MEM64(x8 + 0x20) = MEM64(this + 0x68);
            MEM64(x8) = this.currentHudTarget;
            MEM64(x8 + 0x8) = MEM64(this + 0x58);
            return this;
        }

        // RVA: 0x1F3B908 Offset: 0x1F3B908
        public bool get_HasTarget()
        {
            if ((*(0x3B0ACB7) & 1) != 0) {
                x19 = this;
                goto L_1F3B934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_HasValue()));
            *(0x3B0ACB7) = 1;
            L_1F3B934:
            return this.currentHudTarget;
        }

        // RVA: 0x1F3B944 Offset: 0x1F3B944
        public float get_CameraElevation()
        {
            return this;
        }

        // RVA: 0x1F3B94C Offset: 0x1F3B94C
        public void set_CameraElevation(float value)
        {
            this.cameraElevation = (f0 >= 0 ? min(f0, ?) : 0);
            return;
        }

        // RVA: 0x1F3B968 Offset: 0x1F3B968
        public void StartTargetTimeout(float duration)
        {
            if ((*(0x3B0ACB8) & 1) != 0) {
                f8 = f0;
                x1 = duration;
                x19 = this;
                x20 = &slot(methodof(System.Nullable<HudTarget>..ctor()));
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1F3B9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0ACB8) = 1;
            f8 = f0;
            x20 = &slot(methodof(System.Nullable<HudTarget>..ctor()));
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1F3B9C4:
            t1 = RealTime.get_time();
            local_98 = 0;
            System.Nullable<float>.ctor((sp + 0x98), MEM64(x21));
            t2 = Pixelfactor.IP.UI.Engine.HudTarget.Position(0, 0);
            local_40 = 0;
            local_20 = f2;
            local_28 = f2;
            local_0 = local_20;
            local_8 = local_28;
            local_50 = local_20;
            local_58 = local_28;
            System.Nullable<HudTarget>.ctor((sp + 0x20), (sp + 0x50));
            MEM64(this + 0x68) = 0;
            MEM64(this + 0x58) = f2;
            this.currentHudTarget = f2;
            IL2CPP_WRITE_BARRIER((this + 0x50), 0);
            return;
        }

        // RVA: 0x1F3BA68 Offset: 0x1F3BA68
        public void MoveCameraToDesired(bool instant, float deltaTime)
        {
            if ((*(0x3B0ACB9) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = instant;
                x19 = this;
                x2 = deltaTime;
                x20 = instant;
                goto L_1F3BAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACB9) = 1;
            f8 = f0;
            L_1F3BAC0:
            if ((instant & 1) == 0) goto L_1F3BB64;
            t1 = Pixelfactor.IP.Engine.HudCamera.get_Engine(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3BDCC;
            }
            if (MEM64(t1 + 0x358) == 0) {
                x0 = MEM64(t1 + 0x358);
                goto L_1F3BDCC;
            }
            Pixelfactor.IP.MainCamera.SetWorldPosition(MEM64(t1 + 0x358), 0);
            t2 = Pixelfactor.IP.Engine.HudCamera.get_Engine(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3BDCC;
            }
            if (MEM64(t2 + 0x358) == 0) {
                x0 = MEM64(t2 + 0x358);
                goto L_1F3BDCC;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(t2 + 0x358));
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t3 == 0) {
                x0 = t4;
                goto L_1F3BDCC;
            }
            UnityEngine.Transform.set_localRotation(t3, 0);
            t5 = Pixelfactor.IP.Engine.HudCamera.get_Engine(x0);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F3BDCC;
            }
            Pixelfactor.IP.Engine.EngineASX.OnCameraMoved(t5); // tail call
            return;
            L_1F3BB64:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.SpectateTarget;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3BB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.SpectateTarget;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3BB80:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F3BDA8;
            if (this.SpectateTarget == 0) {
                x0 = t6;
                goto L_1F3BDCC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.SpectateTarget + 0x70);
                goto L_1F3BBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.SpectateTarget + 0x70);
            L_1F3BBB0:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F3BDA8;
            t8 = Pixelfactor.IP.Engine.HudCamera.get_Engine(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F3BDCC;
            }
            if (MEM64(t8 + 0x358) == 0) {
                x0 = MEM64(t8 + 0x358);
                goto L_1F3BDCC;
            }
            t9 = UnityEngine.Component.get_transform(MEM64(t8 + 0x358));
            t10 = Pixelfactor.IP.Engine.HudCamera.get_Engine(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F3BDCC;
            }
            if (MEM64(t10 + 0x358) == 0) {
                x0 = MEM64(t10 + 0x358);
                goto L_1F3BDCC;
            }
            t11 = UnityEngine.Component.get_transform(MEM64(t10 + 0x358));
            if (t11 == 0) {
                x0 = t11;
                goto L_1F3BDCC;
            }
            UnityEngine.Transform.get_localRotation(t11);
            local_5c = f0;
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f3;
                f13 = f0;
                f14 = f1;
                f15 = f2;
                f9 = f3;
                x20 = t9;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3BC60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f1;
            f11 = f2;
            f12 = f3;
            f13 = f0;
            f14 = f1;
            f15 = f2;
            f9 = f3;
            x20 = t9;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3BC60:
            if (*(0x3B067FB) != 0) goto L_1F3BC80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3BC80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3BC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3BC94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3BDCC;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t12 == 0) {
                x0 = t12;
                goto L_1F3BDCC;
            }
            if (MEM64(t12 + 0x140) == 0) {
                x0 = t12;
                goto L_1F3BDCC;
            }
            local_0 = (MEM32(MEM64(t12 + 0x140) + 0x20) * f8);
            t13 = UnityEngine.Quaternion.Slerp(0, x1, x2);
            if (x20 == 0) {
                x0 = t13;
                goto L_1F3BDCC;
            }
            UnityEngine.Transform.set_rotation(x20, 0);
            t14 = Pixelfactor.IP.Engine.HudCamera.get_Engine(x0);
            if (t14 == 0) {
                x0 = t14;
                goto L_1F3BDCC;
            }
            if (MEM64(t14 + 0x358) == 0) {
                x0 = MEM64(t14 + 0x358);
                goto L_1F3BDCC;
            }
            t15 = UnityEngine.Component.get_transform(MEM64(t14 + 0x358));
            if (this.SpectateTarget == 0) {
                x0 = t15;
                goto L_1F3BDCC;
            }
            t16 = Pixelfactor.IP.Engine.HudCamera.get_Engine(t15);
            if (t16 == 0) {
                x0 = t16;
                goto L_1F3BDCC;
            }
            if (MEM64(t16 + 0x358) == 0) {
                x0 = MEM64(t16 + 0x358);
                goto L_1F3BDCC;
            }
            t17 = UnityEngine.Component.get_transform(MEM64(t16 + 0x358));
            if (t17 == 0) {
                x0 = t17;
                goto L_1F3BDCC;
            }
            UnityEngine.Transform.get_rotation(t17);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t18 = Pixelfactor.IP.Engine.HudCamera.GetDesiredWorldPosition(this, MEM64(this.SpectateTarget + 0x70), x2);
            if (t15 == 0) {
                x0 = t18;
                goto L_1F3BDCC;
            }
            UnityEngine.Transform.set_position(t15, 0); // tail call
            return;
            L_1F3BDA8:
            return;
            L_1F3BDCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3BF68 Offset: 0x1F3BF68
        public void UpdateDesiredCameraOrientation()
        {
            if ((*(0x3B0ACBA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3BF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACBA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3BF9C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SpectateTarget;
                goto L_1F3BFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SpectateTarget;
            L_1F3BFB0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F3C01C;
            if (this.SpectateTarget == 0) {
                x0 = t1;
                goto L_1F3C08C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.SpectateTarget + 0x70);
                goto L_1F3BFE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.SpectateTarget + 0x70);
            L_1F3BFE0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F3C01C;
            t3 = Pixelfactor.IP.Engine.HudCamera.get_Engine(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F3C08C;
            }
            if (MEM64(t3 + 0x480) == 0) {
                x0 = t3;
                goto L_1F3C08C;
            }
            if (MEM32(MEM64(t3 + 0x480) + 0x1EC) == 2) {
                x0 = t3;
                goto L_1F3C028;
            }
            if (MEM32(MEM64(t3 + 0x480) + 0x1EC) == 1) goto L_1F3C044;
            if (MEM32(MEM64(t3 + 0x480) + 0x1EC) == 0) goto L_1F3C07C;
            L_1F3C01C:
            return;
            L_1F3C028:
            if (this.SpectateTarget == 0) goto L_1F3C08C;
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraPosition(this, MEM64(this.SpectateTarget + 0x70)); // tail call
            return;
            L_1F3C044:
            if ((*(0x3B0ACB7) & 1) != 0) goto L_1F3C064;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_HasValue()));
            *(0x3B0ACB7) = 1;
            L_1F3C064:
            if (this.currentHudTarget == 0) goto L_1F3C07C;
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraOrientation_LockTarget(this); // tail call
            return;
            L_1F3C07C:
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraOrientation_FixedForward(this); // tail call
            return;
            L_1F3C08C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C174 Offset: 0x1F3C174
        private void UpdateDesiredCameraOrientation_LockTarget()
        {
            if ((*(0x3B0ACBB) & 1) != 0) {
                x19 = this;
                goto L_1F3C1A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_Value()));
            *(0x3B0ACBB) = 1;
            L_1F3C1A8:
            local_20 = f0;
            local_28 = f0;
            if (this.SpectateTarget == 0) {
                x0 = this.SpectateTarget;
                goto L_1F3C240;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.SpectateTarget) + 0x1B8))(this.SpectateTarget, MEM64(MEM64(this.SpectateTarget) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t2 = System.Nullable<HudTarget>.get_Value((this + 0x48));
            local_20 = local_0;
            local_28 = local_8;
            t3 = Pixelfactor.IP.UI.Engine.HudTarget.GetSectorPosition((sp + 0x20));
            t4 = atan2f((f0 - f0), (f2 - f2));
            Pixelfactor.IP.Engine.HudCamera.SetCameraDesiredRotationY(this, x1);
            if (this.SpectateTarget == 0) goto L_1F3C240;
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraPosition(this, MEM64(this.SpectateTarget + 0x70));
            return;
            L_1F3C240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C090 Offset: 0x1F3C090
        private void UpdateDesiredCameraOrientation_FixedForward()
        {
            if (this.SpectateTarget == 0) {
                x0 = this.SpectateTarget;
                goto L_1F3C0E8;
            }
            t1 = UnityEngine.Component.get_transform(this.SpectateTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3C0E8;
            }
            t2 = UnityEngine.Transform.get_forward(t1);
            t3 = atan2f(f0, f2);
            Pixelfactor.IP.Engine.HudCamera.SetCameraDesiredRotationY(this, x1);
            if (this.SpectateTarget == 0) goto L_1F3C0E8;
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraPosition(this, MEM64(this.SpectateTarget + 0x70)); // tail call
            return;
            L_1F3C0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C34C Offset: 0x1F3C34C
        public void UpdateDesiredCameraOrientation(float desiredYAngle)
        {
            Pixelfactor.IP.Engine.HudCamera.SetCameraDesiredRotationY(this, desiredYAngle);
            if (this.SpectateTarget == 0) goto L_1F3C370;
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraPosition(this, MEM64(this.SpectateTarget + 0x70)); // tail call
            return;
            L_1F3C370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C0EC Offset: 0x1F3C0EC
        public void UpdateDesiredCameraPosition(ActiveUnit activeUnit)
        {
            if ((*(0x3B0ACBC) & 1) != 0) {
                x1 = activeUnit;
                x19 = this;
                x20 = activeUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F3C128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACBC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F3C128:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F3C138;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F3C138:
            t1 = UnityEngine.Object.op_Equality(activeUnit, 0);
            if ((t1 & 1) != 0) goto L_1F3C164;
            Pixelfactor.IP.Engine.HudCamera.GetDesiredWorldPosition(this, activeUnit, x2);
            this.camDesiredPosition = f0;
            MEM64(this + 0x28) = f1;
            MEM32(this + 0x28) = f2;
            L_1F3C164:
            return;
        }

        // RVA: 0x1F3BDD0 Offset: 0x1F3BDD0
        public Vector3 GetDesiredWorldPosition(ActiveUnit activeUnit, float desiredRotationY)
        {
            if (activeUnit == 0) {
                x0 = this;
                x1 = activeUnit;
                x2 = desiredRotationY;
                goto L_1F3BF64;
            }
            if (MEM64(activeUnit + 0x30) == 0) goto L_1F3BF64;
            local_0 = (MEM32(MEM64(activeUnit + 0x30) + 0x78) + ((MEM32(MEM64(activeUnit + 0x30) + 0x70) - MEM32(MEM64(activeUnit + 0x30) + 0x78)) * (this.camUnitDistance >= 0 ? min(this.camUnitDistance, ?) : 0)));
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = MEM32(MEM64(activeUnit + 0x30) + 0x7C);
                f13 = ((MEM32(MEM64(activeUnit + 0x30) + 0x74) - MEM32(MEM64(activeUnit + 0x30) + 0x7C)) * (this.cameraElevation >= 0 ? min(this.cameraElevation, ?) : 0));
                f8 = f0;
                f9 = f1;
                x19 = activeUnit;
                goto L_1F3BE8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f11 = f3;
            f12 = MEM32(MEM64(activeUnit + 0x30) + 0x7C);
            f13 = ((MEM32(MEM64(activeUnit + 0x30) + 0x74) - MEM32(MEM64(activeUnit + 0x30) + 0x7C)) * (this.cameraElevation >= 0 ? min(this.cameraElevation, ?) : 0));
            f8 = f0;
            f9 = f1;
            L_1F3BE8C:
            if (*(0x3B06671) != 0) {
                f12 = ((MEM32(MEM64(activeUnit + 0x30) + 0x78) + ((MEM32(MEM64(activeUnit + 0x30) + 0x70) - MEM32(MEM64(activeUnit + 0x30) + 0x78)) * (this.camUnitDistance >= 0 ? min(this.camUnitDistance, ?) : 0))) * MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x5C));
                f13 = (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x54) * (MEM32(MEM64(activeUnit + 0x30) + 0x78) + ((MEM32(MEM64(activeUnit + 0x30) + 0x70) - MEM32(MEM64(activeUnit + 0x30) + 0x78)) * (this.camUnitDistance >= 0 ? min(this.camUnitDistance, ?) : 0))));
                f3 = (f12 + f13);
                x8 = MEM64(typeof(UnityEngine.Vector3) + 0xB8);
                goto L_1F3BEE0;
            }
            local_0 = (f12 + f13);
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f12 = ((MEM32(MEM64(activeUnit + 0x30) + 0x78) + ((MEM32(MEM64(activeUnit + 0x30) + 0x70) - MEM32(MEM64(activeUnit + 0x30) + 0x78)) * (this.camUnitDistance >= 0 ? min(this.camUnitDistance, ?) : 0))) * MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x5C));
            f13 = (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x54) * (MEM32(MEM64(activeUnit + 0x30) + 0x78) + ((MEM32(MEM64(activeUnit + 0x30) + 0x70) - MEM32(MEM64(activeUnit + 0x30) + 0x78)) * (this.camUnitDistance >= 0 ? min(this.camUnitDistance, ?) : 0))));
            f3 = (f12 + f13);
            x8 = MEM64(typeof(UnityEngine.Vector3) + 0xB8);
            L_1F3BEE0:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            if (MEM64(activeUnit + 0x70) == 0) {
                x0 = MEM64(activeUnit + 0x70);
                goto L_1F3BF64;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(activeUnit + 0x70));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3BF64;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            return t2;
            L_1F3BF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C268 Offset: 0x1F3C268
        public void SetCameraDesiredRotationY(float desiredYAngle)
        {
            if ((*(0x3B0ACBD) & 1) != 0) {
                f8 = f0;
                x1 = desiredYAngle;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3C2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACBD) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3C2A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F3C2B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F3C2B4:
            if (*(0x3B067FB) != 0) goto L_1F3C2D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3C2D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3C2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3C2E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3C328;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3C328;
            }
            if (MEM64(t1 + 0x140) == 0) {
                x0 = t1;
                goto L_1F3C328;
            }
            MEM32(this + 0x30) = f8;
            MEM32(this + 0x34) = 0;
            this.camDesiredRotation = MEM32(MEM64(t1 + 0x140) + 0x1C);
            return;
            L_1F3C328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C374 Offset: 0x1F3C374
        public bool HasHudTargetExpired()
        {
            if ((*(0x3B0ACBE) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Nullable<HudTarget>.get_Value()));
                goto L_1F3C3C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_Value()));
            *(0x3B0ACBE) = 1;
            x20 = &slot(methodof(System.Nullable<HudTarget>.get_Value()));
            L_1F3C3C8:
            t1 = RealTime.get_time();
            t2 = System.Nullable<HudTarget>.get_Value((this + 0x48));
            return (((local_18 & 0xff) != 0 ? 1 : 0) & (t1 > local_1c ? 1 : 0));
        }

        // RVA: 0x1F3C414 Offset: 0x1F3C414
        public void SetHudTarget(HudTarget target)
        {
            if ((*(0x3B0ACBF) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                x21 = &slot(methodof(System.Nullable<HudTarget>..ctor()));
                goto L_1F3C454;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>..ctor()));
            *(0x3B0ACBF) = 1;
            x21 = &slot(methodof(System.Nullable<HudTarget>..ctor()));
            L_1F3C454:
            this.LastTimeChangedTarget = -0x40800000;
            local_40 = 0;
            local_20 = f0;
            local_28 = f0;
            local_0 = MEM64(target);
            local_8 = MEM64(target + 0x8);
            local_50 = MEM64(target);
            local_58 = MEM64(target + 0x8);
            System.Nullable<HudTarget>.ctor((sp + 0x20), (sp + 0x50));
            MEM64(this + 0x68) = 0;
            MEM64(this + 0x58) = f0;
            this.currentHudTarget = f0;
            IL2CPP_WRITE_BARRIER((this + 0x50), 0);
            return;
        }

        // RVA: 0x1F3C4B8 Offset: 0x1F3C4B8
        public void RemoveTarget()
        {
            if ((*(0x3B0ACB7) & 1) != 0) {
                x19 = this;
                goto L_1F3C4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_HasValue()));
            *(0x3B0ACB7) = 1;
            L_1F3C4E4:
            if (this.currentHudTarget == 0) goto L_1F3C508;
            MEM64((this + 0x48) + 0x20) = 0;
            MEM64((this + 0x48)) = f0;
            MEM64((this + 0x48) + 0x8) = f0;
            t1 = RealTime.get_time();
            this.LastTimeChangedTarget = t1;
            L_1F3C508:
            return;
        }

        // RVA: 0x1F3C514 Offset: 0x1F3C514
        public void RemoveTargetWithcooldown()
        {
            if ((*(0x3B0ACC0) & 1) != 0) {
                x19 = this;
                goto L_1F3C568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0ACC0) = 1;
            L_1F3C568:
            if ((*(0x3B0ACB7) & 1) != 0) goto L_1F3C588;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_HasValue()));
            *(0x3B0ACB7) = 1;
            L_1F3C588:
            if (this.currentHudTarget == 0) goto L_1F3C6A8;
            t1 = RealTime.get_time();
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = MEM32(this + 0x78);
                f11 = t1;
                f8 = this.lastKnownUnitWorldPosition;
                f9 = MEM32(this + 0x74);
                x20 = (this + 0x48);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3C5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = MEM32(this + 0x78);
            f11 = t1;
            f8 = this.lastKnownUnitWorldPosition;
            f9 = MEM32(this + 0x74);
            x20 = (this + 0x48);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3C5C0:
            if (*(0x3B067FB) != 0) goto L_1F3C5E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3C5E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3C5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3C5F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3C6C4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3C6C4;
            }
            if (MEM64(t2 + 0x140) == 0) {
                x0 = t2;
                goto L_1F3C6C4;
            }
            local_98 = 0;
            System.Nullable<float>.ctor((sp + 0x98), methodof(System.Nullable<float>..ctor()));
            t3 = Pixelfactor.IP.UI.Engine.HudTarget.Position(0, 0);
            local_40 = 0;
            local_20 = f2;
            local_28 = f2;
            local_0 = local_20;
            local_8 = local_28;
            local_50 = local_20;
            local_58 = local_28;
            System.Nullable<HudTarget>.ctor((sp + 0x20), (sp + 0x50));
            MEM64(x20 + 0x20) = 0;
            MEM64(x20) = f2;
            MEM64(x20 + 0x8) = f2;
            IL2CPP_WRITE_BARRIER((this + 0x50), 0);
            t4 = RealTime.get_time();
            this.LastTimeChangedTarget = t4;
            L_1F3C6A8:
            return;
            L_1F3C6C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C6C8 Offset: 0x1F3C6C8
        private float GetDeltaTime()
        {
            return RealTime.get_deltaTime(); // tail call
        }

        // RVA: 0x1F3B8E8 Offset: 0x1F3B8E8
        private float GetTime()
        {
            return RealTime.get_time(); // tail call
        }

        // RVA: 0x1F3C6D0 Offset: 0x1F3C6D0
        private void Awake()
        {
            return;
        }

        // RVA: 0x1F3C6D4 Offset: 0x1F3C6D4
        private void Start()
        {
            if ((*(0x3B0ACC1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3C708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0ACC1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3C708:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F3C718;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F3C718:
            if (*(0x3B07B16) != 0) goto L_1F3C738;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F3C738:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3C74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3C74C:
            t1 = Pixelfactor.IP.Engine.HudCamera.CameraUpdateRoutine(this);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t1;
                goto L_1F3C778;
            }
            return UnityEngine.MonoBehaviour.StartCoroutine(MEM64(MEM64(x0 + 0xB8) + 0x8), t1); // tail call
            L_1F3C778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C77C Offset: 0x1F3C77C
        private IEnumerator CameraUpdateRoutine()
        {
            if ((*(0x3B0ACC2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.HudCamera.<CameraUpdateRoutine>d__44));
                goto L_1F3C7B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.HudCamera.<CameraUpdateRoutine>d__44));
            *(0x3B0ACC2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.HudCamera.<CameraUpdateRoutine>d__44));
            L_1F3C7B0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F3C7EC;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            return x0;
            L_1F3C7EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C818 Offset: 0x1F3C818
        public void Init()
        {
        }

        // RVA: 0x1F3C81C Offset: 0x1F3C81C
        private void ResetZoomAndElevation()
        {
            if ((*(0x3B0ACC3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3C854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0ACC3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3C854:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F3C864;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F3C864:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F3C884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F3C884:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3C898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3C898:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F3C940;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F3C940;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) == 0) goto L_1F3C940;
            this.cameraElevation = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) + 0x4C) >= 0 ? min(MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) + 0x4C), ?) : 0);
            if (MEM8(x21 + 0xB16) != 0) {
                f8 = ?;
                goto L_1F3C8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f8 = ?;
            x0 = MEM64(x20);
            L_1F3C8EC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F3C8FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F3C8FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F3C940;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F3C940;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) == 0) goto L_1F3C940;
            this.camUnitDistance = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) + 0x50) >= 0 ? min(MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) + 0x50), f8) : 0);
            return;
            L_1F3C940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3C944 Offset: 0x1F3C944
        private void Update()
        {
            if ((*(0x3B0ACC4) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3C99C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACC4) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3C99C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F3C9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F3C9B0:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F3CCBC;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F3C9C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F3C9C8:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1F3C9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1F3C9E8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F3C9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F3C9FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3CCF8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3CA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3CA24:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F3CCBC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F3CA48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F3CA48:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F3CA64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F3CA64:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F3CA78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F3CA78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3CCF8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_CameraSpectator(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3CCF8;
            }
            t3 = UnityEngine.Behaviour.get_enabled(t2);
            if ((t3 & 1) != 0) goto L_1F3CCBC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F3CAAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F3CAAC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F3CAC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F3CAC8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F3CADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F3CADC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3CCF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1F3CCF8;
            }
            t4 = Pixelfactor.IP.UI.Screens.ScreenBase.IsInNavigationStack(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t4 & 1) == 0) goto L_1F3CCBC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SpectateTarget;
                goto L_1F3CB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SpectateTarget;
            L_1F3CB10:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F3CCBC;
            Pixelfactor.IP.Engine.HudCamera.MouseWheelScale(this);
            if ((*(0x3B0ACB7) & 1) != 0) {
                x25 = 0x3b0a000;
                goto L_1F3CB4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_HasValue()));
            *(0x3B0ACB7) = 1;
            x25 = 0x3b0a000;
            L_1F3CB4C:
            if (this.currentHudTarget == 0) goto L_1F3CC54;
            System.Nullable<HudTarget>.get_Value((this + 0x48));
            if (local_14 == 0) goto L_1F3CBFC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F3CB88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F3CB88:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) != 0) goto L_1F3CBF4;
            if (x20 == 0) {
                x0 = t6;
                goto L_1F3CCF8;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1C8))(x20, MEM64(MEM64(x20) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1F3CBF4;
            t8 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(x20);
            if ((t8 & 1) != 0) goto L_1F3CBF4;
            if (this.SpectateTarget == 0) {
                x0 = t8;
                goto L_1F3CCF8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                x22 = MEM64(this.SpectateTarget + 0x20);
                goto L_1F3CBE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x20);
            x22 = MEM64(this.SpectateTarget + 0x20);
            L_1F3CBE0:
            t9 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t9 & 1) == 0) goto L_1F3CCD4;
            L_1F3CBF4:
            Pixelfactor.IP.Engine.HudCamera.RemoveTargetWithcooldown(this);
            L_1F3CBFC:
            if ((MEM8(x25 + 0xCB7) & 1) != 0) goto L_1F3CC18;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_HasValue()));
            MEM8(x25 + 0xCB7) = 1;
            L_1F3CC18:
            if (this.currentHudTarget == 0) goto L_1F3CC54;
            t10 = Pixelfactor.IP.Engine.HudCamera.HasHudTargetExpired(this);
            if ((t10 & 1) == 0) goto L_1F3CC54;
            Pixelfactor.IP.Engine.HudCamera.RemoveTarget(this);
            if (this.LostTarget == 0) goto L_1F3CC54;
            t11 = INDIRECT_CALL(MEM64(this.LostTarget + 0x18))(MEM64(this.LostTarget + 0x40), this, x20, MEM64(this.LostTarget + 0x28), x4, x5, x6, x7);
            L_1F3CC54:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F3CC64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F3CC64:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F3CC80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F3CC80:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F3CC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F3CC94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3CCF8;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t12 & 1) == 0) goto L_1F3CCBC;
            RealTime.get_deltaTime();
            Pixelfactor.IP.Engine.HudCamera.Reposition(this, x1);
            L_1F3CCBC:
            return;
            L_1F3CCD4:
            t13 = UnityEngine.Component.get_transform(x20);
            if (t13 == 0) {
                x0 = t13;
                goto L_1F3CCF8;
            }
            UnityEngine.Transform.get_position(t13);
            this.lastKnownUnitWorldPosition = f0;
            MEM64(this + 0x78) = f1;
            MEM32(this + 0x78) = f2;
            goto L_1F3CBFC;
            L_1F3CCF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3CDF4 Offset: 0x1F3CDF4
        private void Reposition(float deltaTime)
        {
            if ((*(0x3B0ACC5) & 1) != 0) {
                f8 = f0;
                x1 = deltaTime;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3CE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACC5) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3CE3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3CE50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3CE50:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F3CF84;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F3CE68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F3CE68:
            if (*(0x3B067FB) != 0) goto L_1F3CE88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3CE88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3CE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3CE9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3CF94;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3CEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3CEC4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F3CF84;
            t2 = Pixelfactor.IP.Engine.HudCamera.get_Engine(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3CF94;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t2 + 0x358);
                goto L_1F3CEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t2 + 0x358);
            L_1F3CEF8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F3CF84;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SpectateTarget;
                goto L_1F3CF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SpectateTarget;
            L_1F3CF20:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F3CF6C;
            if (this.SpectateTarget == 0) {
                x0 = t4;
                goto L_1F3CF94;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.SpectateTarget + 0x70);
                goto L_1F3CF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.SpectateTarget + 0x70);
            L_1F3CF50:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F3CF6C;
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraOrientation(this);
            L_1F3CF6C:
            Pixelfactor.IP.Engine.HudCamera.MoveCameraToDesired(this, x1); // tail call
            return;
            L_1F3CF84:
            return;
            L_1F3CF94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3CF98 Offset: 0x1F3CF98
        private void MoveCameraToDesired(float deltaTime)
        {
            if ((*(0x3B0ACC6) & 1) != 0) {
                f8 = f0;
                x1 = deltaTime;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3CFD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACC6) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3CFD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F3CFE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F3CFE4:
            if (*(0x3B067FB) != 0) goto L_1F3D004;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3D004:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3D018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3D018:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3D05C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3D05C;
            }
            if (MEM64(t1 + 0x140) == 0) {
                x0 = t1;
                goto L_1F3D05C;
            }
            Pixelfactor.IP.Engine.HudCamera.MoveCameraToDesired(this, (MEM8(MEM64(t1 + 0x140) + 0x2C) == 0 ? 1 : 0), x2); // tail call
            return;
            L_1F3D05C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3D060 Offset: 0x1F3D060
        public Vector3 get_DesiredRotation()
        {
            return this;
        }

        // RVA: 0x1F3D06C Offset: 0x1F3D06C
        public void set_DesiredRotation(Vector3 value)
        {
            this.camDesiredRotation = f0;
            MEM64(this + 0x34) = f1;
            MEM32(this + 0x34) = f2;
            return;
        }

        // RVA: 0x1F3D078 Offset: 0x1F3D078
        public void ResetOrientation()
        {
            if ((*(0x3B0ACC7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3D0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACC7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3D0C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F3D0D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F3D0D8:
            if (*(0x3B07B16) != 0) goto L_1F3D0F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F3D0F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3D10C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3D10C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F3D224;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x350);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3D134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x350);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3D134:
            if (*(0x3B067FB) != 0) goto L_1F3D154;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3D154:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3D168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3D168:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3D224;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1F3D224;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CameraMode(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480), x20);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.SpectateTarget;
                goto L_1F3D1A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.SpectateTarget;
            L_1F3D1A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F3D214;
            if (this.SpectateTarget == 0) {
                x0 = this.SpectateTarget;
                goto L_1F3D224;
            }
            t2 = UnityEngine.Component.get_transform(this.SpectateTarget);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3D224;
            }
            t3 = UnityEngine.Transform.get_forward(t2);
            t4 = atan2f(f0, f2);
            Pixelfactor.IP.Engine.HudCamera.SetCameraDesiredRotationY(this, x1);
            Pixelfactor.IP.Engine.HudCamera.UpdateDesiredCameraOrientation(this);
            Pixelfactor.IP.Engine.HudCamera.MoveCameraToDesired(this, 1, x2); // tail call
            return;
            L_1F3D214:
            return;
            L_1F3D224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3D228 Offset: 0x1F3D228
        public void ResetAll()
        {
            Pixelfactor.IP.Engine.HudCamera.ResetZoomAndElevation(this);
            Pixelfactor.IP.Engine.HudCamera.ResetOrientation(this); // tail call
            return;
        }

        // RVA: 0x1F3CCFC Offset: 0x1F3CCFC
        private void MouseWheelScale()
        {
            if ((*(0x3B0ACC8) & 1) != 0) {
                x19 = this;
                goto L_1F3CD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0ACC8) = 1;
            L_1F3CD2C:
            t1 = UnityEngine.Input.get_mouseScrollDelta();
            if (f1 == 0) goto L_1F3CDE0;
            t2 = Pixelfactor.IP.Engine.HudCamera.IsMouseOverTouchTarget(t1);
            if ((t2 & 1) == 0) goto L_1F3CDE0;
            UnityEngine.Input.get_mouseScrollDelta();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = f1;
                f9 = this.camUnitDistance;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3CD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = f1;
            f9 = this.camUnitDistance;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3CD6C:
            if (*(0x3B07B16) != 0) goto L_1F3CD8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F3CD8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3CDA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3CDA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F3CDF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F3CDF0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) == 0) goto L_1F3CDF0;
            this.camUnitDistance = ((f9 - (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) + 0x54))) >= 0 ? min((f9 - (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x140) + 0x54))), ?) : 0);
            L_1F3CDE0:
            return;
            L_1F3CDF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3D240 Offset: 0x1F3D240
        public bool IsMouseOverTouchTarget()
        {
            if ((*(0x3B0ACC9) & 1) != 0) {
                x20 = &slot(typeof(UnityEngine.EventSystems.EventSystem));
                goto L_1F3D2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.EventSystem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RaycastResult>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RaycastResult>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RaycastResult>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<RaycastResult>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.PointerEventData));
            *(0x3B0ACC9) = 1;
            x20 = &slot(typeof(UnityEngine.EventSystems.EventSystem));
            L_1F3D2CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3D2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3D2E4:
            t1 = UnityEngine.EventSystems.EventSystem.get_current();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F3D304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_1F3D304:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) != 0) goto L_1F3D468;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = &slot(typeof(UnityEngine.EventSystems.PointerEventData));
                goto L_1F3D330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = &slot(typeof(UnityEngine.EventSystems.PointerEventData));
            L_1F3D330:
            t3 = UnityEngine.EventSystems.EventSystem.get_current();
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1F3D484;
            UnityEngine.EventSystems.PointerEventData.ctor(x0, t3);
            MEM32(x0 + 0xEC) = -1;
            UnityEngine.Input.get_mousePosition();
            MEM64(x0 + 0xF0) = f0;
            MEM64(x0 + 0xF8) = f1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<RaycastResult>));
            if (x0 == 0) goto L_1F3D484;
            System.Collections.Generic.List<RaycastResult>.ctor(x0);
            t4 = UnityEngine.EventSystems.EventSystem.get_current();
            if (t4 == 0) {
                x0 = t4;
                goto L_1F3D484;
            }
            UnityEngine.EventSystems.EventSystem.RaycastAll(t4, x0, x0);
            if (MEM32(x0 + 0x18) < 1) goto L_1F3D468;
            System.Collections.Generic.List<RaycastResult>.get_Item(x0, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3D3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3D3F8:
            if (*(0x3B067FB) != 0) goto L_1F3D418;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3D418:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F3D42C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F3D42C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3D484;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1F3D484;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC0);
                goto L_1F3D454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xC0);
            L_1F3D454:
            t5 = UnityEngine.Object.op_Equality(x19, x20);
            x0 = t5;
            goto L_1F3D46C;
            L_1F3D468:
            x0 = 0;
            L_1F3D46C:
            return (x0 & 1);
            L_1F3D484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3D488 Offset: 0x1F3D488
        public void .ctor()
        {
            if ((*(0x3B0ACCA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.WaitForFixedUpdate));
                goto L_1F3D4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.WaitForFixedUpdate));
            *(0x3B0ACCA) = 1;
            x21 = &slot(typeof(UnityEngine.WaitForFixedUpdate));
            L_1F3D4BC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F3D560;
            UnityEngine.WaitForFixedUpdate.ctor(x0);
            this._waitForFixedUpdate = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            if (*(0x3B0666F) != 0) goto L_1F3D504;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F3D504:
            this.camDesiredPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x28) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.camDesiredRotation = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x34) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.lastKnownUnitWorldPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x78) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F3D560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
