// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Misc
// TypeDefIndex: 1023
// ============================================================================
namespace Pixelfactor.IP.Misc
{
    public class FaceCamera : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1F02524 Offset: 0x1F02524
        private void Update()
        {
            if ((*(0x3B0AA9F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F02570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AA9F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F02570:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F02580;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F02580:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F025A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F025A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F025BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F025BC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F025D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F025D8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F0273C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F025FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F025FC:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F02618;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F02618:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0262C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0262C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F02754;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F0264C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_1F0264C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F0273C;
            t3 = UnityEngine.Component.get_transform(this);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F02754;
            }
            UnityEngine.Transform.get_position(t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = t3;
                goto L_1F026A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = t3;
            L_1F026A4:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F026C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F026C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F026D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F026D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F02754;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F02754;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t5 == 0) {
                x0 = t5;
                goto L_1F02754;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            t7 = Pixelfactor.IP.Misc.FaceCamera.GetRotation(t6, x1);
            if (x20 == 0) {
                x0 = t7;
                goto L_1F02754;
            }
            UnityEngine.Transform.set_rotation(x20, 0); // tail call
            return;
            L_1F0273C:
            return;
            L_1F02754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F02758 Offset: 0x1F02758
        public static Quaternion GetRotation(Vector3 ourPosition, Vector3 cameraPosition)
        {
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x1 = cameraPosition;
                goto L_1F027A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f11 = f3;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            L_1F027A0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f13 - f11);
                f8 = (f10 - f8);
                f9 = (f12 - f9);
                goto L_1F027C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f13 - f11);
            f8 = (f10 - f8);
            f9 = (f12 - f9);
            L_1F027C4:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_1F027FC;
            goto L_1F02834;
            L_1F027FC:
            if (*(0x3B0666F) != 0) goto L_1F0281C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F0281C:
            L_1F02834:
            return UnityEngine.Quaternion.LookRotation(0); // tail call
        }

        // RVA: 0x1F0284C Offset: 0x1F0284C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
