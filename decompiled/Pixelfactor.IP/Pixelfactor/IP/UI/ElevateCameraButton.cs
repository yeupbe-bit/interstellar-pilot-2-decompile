// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 119
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ElevateCameraButton : MonoBehaviour
    {
        // ---- Fields ----
        public float Change; // 0x18
        private EngineASX engine; // 0x20
        private Button hudButton; // 0x28

        // ---- Methods ----

        // RVA: 0x1E6C590 Offset: 0x1E6C590
        private void Awake()
        {
            if ((*(0x3B0A44D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6C5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A44D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6C5C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E6C5D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E6C5D4:
            if (*(0x3B067FB) != 0) goto L_1E6C5F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6C5F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6C608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6C608:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x1E6C624 Offset: 0x1E6C624
        private void Start()
        {
            if ((*(0x3B0A44E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1E6C670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ElevateCameraButton.hudButton_Pressed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A44E) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1E6C670:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.hudButton = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1);
            if (MEM64((this + 0x28)) == 0) goto L_1E6C6E8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6C6E8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.ElevateCameraButton.hudButton_Pressed()));
            if (MEM64(MEM64((this + 0x28)) + 0xF8) == 0) goto L_1E6C6E8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x28)) + 0xF8), x0); // tail call
            return;
            L_1E6C6E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C6EC Offset: 0x1E6C6EC
        private void hudButton_Pressed()
        {
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1E6C744;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6C744;
            }
            t2 = UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.HudCamera.set_CameraElevation(t1, 0); // tail call
            return;
            L_1E6C744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C748 Offset: 0x1E6C748
        public void .ctor()
        {
            this.Change = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
