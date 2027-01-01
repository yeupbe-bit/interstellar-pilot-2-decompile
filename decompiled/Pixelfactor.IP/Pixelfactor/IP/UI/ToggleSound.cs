// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 284
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ToggleSound : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
    {
        // ---- Fields ----
        public AudioClip AudioClip; // 0x18
        private Toggle toggle; // 0x20
        public bool PlayWhenOnOnly; // 0x28

        // ---- Methods ----

        // RVA: 0x20B0F64 Offset: 0x20B0F64
        private void Awake()
        {
            if ((*(0x3B0B9A2) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Toggle>()));
                goto L_20B0F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            *(0x3B0B9A2) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            L_20B0F98:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.toggle = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x20B0FBC Offset: 0x20B0FBC
        public void OnPointerClick(PointerEventData pointerEventData)
        {
            if ((*(0x3B0B9A3) & 1) != 0) {
                x1 = pointerEventData;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B1000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9A3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B1000:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B1010;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B1010:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_20B1030;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_20B1030:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20B104C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20B104C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20B1068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_20B1068:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_20B112C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B108C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B108C:
            if (MEM8(x23 + 0xB16) != 0) goto L_20B10A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_20B10A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B10BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B10BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B113C;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340) == 0) goto L_20B112C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.AudioClip;
                goto L_20B10E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.AudioClip;
            L_20B10E4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B112C;
            if (this.toggle == 0) {
                x0 = t2;
                goto L_20B113C;
            }
            if (MEM8(this.toggle + 0x118) == 0) goto L_20B1124;
            L_20B1108:
            return Pixelfactor.IP.AudioHelper.PlaySound(this.AudioClip, 0); // tail call
            L_20B1124:
            if (this.PlayWhenOnOnly == 0) goto L_20B1108;
            L_20B112C:
            return;
            L_20B113C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B1140 Offset: 0x20B1140
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
