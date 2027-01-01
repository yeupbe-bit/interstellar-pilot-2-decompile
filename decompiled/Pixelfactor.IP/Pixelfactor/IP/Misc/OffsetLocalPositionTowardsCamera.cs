// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Misc
// TypeDefIndex: 1024
// ============================================================================
namespace Pixelfactor.IP.Misc
{
    public class OffsetLocalPositionTowardsCamera : MonoBehaviour
    {
        // ---- Fields ----
        public float Distance; // 0x18
        public float MinDistanceFromCamera; // 0x1C

        // ---- Methods ----

        // RVA: 0x1F02854 Offset: 0x1F02854
        private void Awake()
        {
            if ((*(0x3B0AAA0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F028A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Misc.OffsetLocalPositionTowardsCamera.Instance_CameraMoved()));
            *(0x3B0AAA0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F028A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F028B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F028B0:
            if (*(0x3B067FB) != 0) goto L_1F028D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F028D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
                goto L_1F028EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            L_1F028EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F02934;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Misc.OffsetLocalPositionTowardsCamera.Instance_CameraMoved()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F02934;
            Pixelfactor.IP.Engine.EngineASX.add_CameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_1F02934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F02A40 Offset: 0x1F02A40
        private void Instance_CameraMoved(EngineASX sender)
        {
        }

        // RVA: 0x1F02E1C Offset: 0x1F02E1C
        private void OnDestroy()
        {
            if ((*(0x3B0AAA1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F02E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Misc.OffsetLocalPositionTowardsCamera.Instance_CameraMoved()));
            *(0x3B0AAA1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F02E68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F02E78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F02E78:
            if (*(0x3B067FB) != 0) goto L_1F02E98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F02E98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
                goto L_1F02EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            L_1F02EB4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F02EFC;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Misc.OffsetLocalPositionTowardsCamera.Instance_CameraMoved()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F02EFC;
            Pixelfactor.IP.Engine.EngineASX.remove_CameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_1F02EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F02F00 Offset: 0x1F02F00
        private void FixedUpdate()
        {
            Pixelfactor.IP.Misc.OffsetLocalPositionTowardsCamera.Reposition(this); // tail call
            return;
        }

        // RVA: 0x1F02A44 Offset: 0x1F02A44
        private void Reposition()
        {
            if ((*(0x3B0AAA2) & 1) != 0) {
                x19 = this;
                goto L_1F02A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAA2) = 1;
            L_1F02A8C:
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F02E18;
            }
            t2 = UnityEngine.Transform.get_parent(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F02AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F02AC4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F02D9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F02AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F02AF0:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1F02B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1F02B10:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F02B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F02B24:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F02B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F02B40:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F02D9C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F02B64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F02B64:
            if (MEM8(x23 + 0xB16) != 0) goto L_1F02B80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1F02B80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F02B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F02B94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F02E18;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F02BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_1F02BB4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F02D9C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F02BD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F02BD8:
            if (MEM8(x23 + 0xB16) != 0) goto L_1F02BF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1F02BF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F02C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F02C08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F02E18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F02E18;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F02E18;
            }
            UnityEngine.Transform.get_position(t6);
            t7 = UnityEngine.Component.get_transform(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F02E18;
            }
            t8 = UnityEngine.Transform.get_parent(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F02E18;
            }
            UnityEngine.Transform.get_position(t8);
            if (*(0x3B0666F) != 0) {
                f11 = (f0 - f0);
                f8 = (f2 - f2);
                f9 = (f1 - f1);
                x20 = 0x3b06000;
                goto L_1F02C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f11 = (f0 - f0);
            f8 = (f2 - f2);
            f9 = (f1 - f1);
            x20 = 0x3b06000;
            L_1F02C8C:
            if ((((f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8)) * (f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8))) + (((f11 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8))) * (f11 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8)))) + ((f9 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4)) * (f9 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4))))) < 0) goto L_1F02D9C;
            if (*(0x3B067B8) != 0) {
                f10 = this.Distance;
                x21 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F02CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = this.Distance;
            x21 = &slot(typeof(UnityEngine.Vector3));
            L_1F02CF8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x22 = &slot(typeof(System.Math));
                goto L_1F02D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x22 = &slot(typeof(System.Math));
            L_1F02D10:
            t9 = UnityEngine.Component.get_transform(this);
            if (*(0x3B0670F) != 0) {
                f10 = (f10 < 0 ? f10 : (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) - this.MinDistanceFromCamera));
                f12 = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
                x19 = t9;
                goto L_1F02D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = (f10 < 0 ? f10 : (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) - this.MinDistanceFromCamera));
            f12 = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            x19 = t9;
            L_1F02D68:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F02D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F02D78:
            if (f12 <= *(0x2ADDC54)) goto L_1F02DB8;
            if (x19 != 0) {
                f0 = (f11 / f12);
                f1 = (f9 / f12);
                f2 = (f8 / f12);
                goto L_1F02DE8;
            }
            goto L_1F02E18;
            L_1F02D9C:
            return;
            L_1F02DB8:
            if (MEM8(x20 + 0x66F) != 0) goto L_1F02DD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x20 + 0x66F) = 1;
            L_1F02DD4:
            if (x19 == 0) goto L_1F02E18;
            f0 = MEM32(MEM64(MEM64(x21) + 0xB8));
            f1 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            L_1F02DE8:
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_1F02E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F02F04 Offset: 0x1F02F04
        public void .ctor()
        {
            this.Distance = *(0x2B424A0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
