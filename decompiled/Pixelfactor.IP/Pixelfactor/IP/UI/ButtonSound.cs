// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 79
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ButtonSound : MonoBehaviour
    {
        // ---- Fields ----
        public AudioClip AudioClip; // 0x18
        private Button button; // 0x20

        // ---- Methods ----

        // RVA: 0x1D76EF4 Offset: 0x1D76EF4
        private void Awake()
        {
            if ((*(0x3B09D55) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1D76F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ButtonSound.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B09D55) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1D76F40:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM64((this + 0x20)) == 0) goto L_1D76FB8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D76FB8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.ButtonSound.OnClick()));
            if (MEM64(MEM64((this + 0x20)) + 0xF8) == 0) goto L_1D76FB8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x20)) + 0xF8), x0); // tail call
            return;
            L_1D76FB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D76FBC Offset: 0x1D76FBC
        private void OnClick()
        {
            if ((*(0x3B09D56) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D76FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D56) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D76FFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D7700C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D7700C:
            if (*(0x3B07B16) != 0) goto L_1D7702C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D7702C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D77040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D77040:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D770A4;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340) == 0) goto L_1D77098;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.AudioClip;
                goto L_1D77070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.AudioClip;
            L_1D77070:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D77098;
            return Pixelfactor.IP.AudioHelper.PlaySound(this.AudioClip, x1); // tail call
            L_1D77098:
            return;
            L_1D770A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D770A8 Offset: 0x1D770A8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
