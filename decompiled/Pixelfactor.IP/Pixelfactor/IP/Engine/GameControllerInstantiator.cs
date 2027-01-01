// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1109
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class GameControllerInstantiator : MonoBehaviour
    {
        // ---- Fields ----
        public GameController GameContollerPrefab; // 0x18

        // ---- Methods ----

        // RVA: 0x1F1B408 Offset: 0x1F1B408
        public void Awake()
        {
            if ((*(0x3B0AB55) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F1B458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB55) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F1B458:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F1B468;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F1B468:
            if (*(0x3B07B16) != 0) goto L_1F1B488;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F1B488:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F1B4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F1B4A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F1B4C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F1B4C0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F1B510;
            if (this.GameContollerPrefab == 0) {
                x0 = this.GameContollerPrefab;
                goto L_1F1B54C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.GameContollerPrefab);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1F1B504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1F1B504:
            UnityEngine.Object.Instantiate<object>(x20);
            L_1F1B510:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_1F1B534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1F1B534:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1F1B54C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1B550 Offset: 0x1F1B550
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
