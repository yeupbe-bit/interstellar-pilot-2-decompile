// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 312
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UseButtonColorSettings : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x21560CC Offset: 0x21560CC
        private void Awake()
        {
            if ((*(0x3B0BFBC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2156130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Selectable>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFBC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2156130:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2156140;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2156140:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_2156160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_2156160:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_215617C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x23 = &slot(typeof(UnityEngine.Object));
            L_215617C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2156198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_2156198:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2156344;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21561D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21561D8:
            if (MEM8(x22 + 0xB16) != 0) goto L_21561F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21561F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2156208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2156208:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_215635C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_215635C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) == 0) goto L_215635C;
            memcpy((sp + 0x58), (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x18), 0x58);
            if (x20 == 0) goto L_215635C;
            memcpy(sp, (sp + 0x58), 0x58);
            UnityEngine.UI.Selectable.set_colors(x20, sp);
            t3 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t3;
                goto L_2156284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t3;
            L_2156284:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_2156344;
            if (x19 == 0) {
                x0 = t4;
                goto L_215635C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x100);
                goto L_21562B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x19 + 0x100);
            L_21562B0:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2156344;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x100);
                goto L_21562D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x19 + 0x100);
            L_21562D8:
            if (MEM8(x22 + 0xB16) != 0) goto L_21562F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21562F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2156308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2156308:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_215635C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_215635C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) == 0) goto L_215635C;
            if (x19 == 0) goto L_215635C;
            t6 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x2A8))(x19, MEM64(MEM64(x19) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_2156344:
            return;
            L_215635C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2156360 Offset: 0x2156360
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
