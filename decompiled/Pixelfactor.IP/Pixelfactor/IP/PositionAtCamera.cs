// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 34
// ============================================================================
namespace Pixelfactor.IP
{
    public class PositionAtCamera : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1D6B918 Offset: 0x1D6B918
        public void Update()
        {
            if ((*(0x3B09CD6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D6B95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CD6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D6B95C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D6B96C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D6B96C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1D6B98C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1D6B98C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D6B9A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D6B9A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1D6B9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1D6B9C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6BAE4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D6B9E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D6B9E8:
            if (MEM8(x22 + 0xB16) != 0) goto L_1D6BA04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1D6BA04:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6BA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6BA18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D6BAF4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1D6BA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_1D6BA38:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D6BAE4;
            t3 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_1D6BA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1D6BA70:
            if (MEM8(x22 + 0xB16) != 0) goto L_1D6BA8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1D6BA8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6BAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6BAA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D6BAF4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1D6BAF4;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t4 == 0) {
                x0 = t4;
                goto L_1D6BAF4;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (x19 == 0) {
                x0 = t5;
                goto L_1D6BAF4;
            }
            UnityEngine.Transform.set_position(x19, 0); // tail call
            return;
            L_1D6BAE4:
            return;
            L_1D6BAF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6BAF8 Offset: 0x1D6BAF8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
