// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 193
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PauseButtonUI : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1F96BA4 Offset: 0x1F96BA4
        private void Awake()
        {
            if ((*(0x3B0B075) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1F96BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PauseButtonUI.button_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B075) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1F96BF0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F96C50;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F96C50;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PauseButtonUI.button_Activated()));
            if (MEM64(t1 + 0xF8) == 0) goto L_1F96C50;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(t1 + 0xF8), x0); // tail call
            return;
            L_1F96C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96C54 Offset: 0x1F96C54
        private void button_Activated()
        {
            if ((*(0x3B0B076) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F96C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B076) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F96C84:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F96C94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F96C94:
            if (*(0x3B067FB) != 0) goto L_1F96CB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F96CB4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F96CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F96CC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F96CFC;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(MEM64(MEM64(x0 + 0xB8) + 0x10), ((-t1) & 1)); // tail call
            return;
            L_1F96CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F96D00 Offset: 0x1F96D00
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
