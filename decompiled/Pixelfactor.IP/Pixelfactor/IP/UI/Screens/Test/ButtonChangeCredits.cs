// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 418
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class ButtonChangeCredits : MonoBehaviour
    {
        // ---- Fields ----
        public int Change; // 0x18
        private Button button; // 0x20

        // ---- Methods ----

        // RVA: 0x2191CA8 Offset: 0x2191CA8
        private void Awake()
        {
            if ((*(0x3B0C1FB) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_2191CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ButtonChangeCredits.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C1FB) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_2191CF4:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM64((this + 0x20)) == 0) goto L_2191D6C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2191D6C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ButtonChangeCredits.OnClick()));
            if (MEM64(MEM64((this + 0x20)) + 0xF8) == 0) goto L_2191D6C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x20)) + 0xF8), x0); // tail call
            return;
            L_2191D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2191D70 Offset: 0x2191D70
        public void OnClick()
        {
            if ((*(0x3B0C1FC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2191DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1FC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2191DB0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2191DC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2191DC0:
            if (*(0x3B067FB) != 0) goto L_2191DE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2191DE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2191DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2191DFC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2191E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_2191E18:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2191E80;
            if (x20 == 0) {
                x0 = t1;
                goto L_2191E8C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x4B0);
                goto L_2191E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x4B0);
            L_2191E44:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2191E80;
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(x20, this.Change, 6, 0, 0, 0); // tail call
            return;
            L_2191E80:
            return;
            L_2191E8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2191E90 Offset: 0x2191E90
        public void .ctor()
        {
            this.Change = 0xf;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
