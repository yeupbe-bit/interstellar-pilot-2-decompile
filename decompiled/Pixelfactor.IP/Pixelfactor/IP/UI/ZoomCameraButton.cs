// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 313
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ZoomCameraButton : MonoBehaviour
    {
        // ---- Fields ----
        public float Change; // 0x18
        private RepeatableButton repeatableButton; // 0x20

        // ---- Methods ----

        // RVA: 0x2156368 Offset: 0x2156368
        private void Awake()
        {
            if ((*(0x3B0BFBD) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<RepeatableButton>()));
                goto L_215639C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<RepeatableButton>()));
            *(0x3B0BFBD) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<RepeatableButton>()));
            L_215639C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.repeatableButton = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x21563C0 Offset: 0x21563C0
        private void Update()
        {
            if ((*(0x3B0BFBE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21563F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BFBE) = 1;
            L_21563F4:
            if (this.repeatableButton == 0) goto L_2156524;
            if (MEM8(this.repeatableButton + 0x18) == 0) goto L_2156510;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_215641C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_215641C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_215643C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_215643C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2156450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2156450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2156524;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2156524;
            }
            t2 = RealTime.get_deltaTime();
            Pixelfactor.IP.Engine.HudCamera.set_CamUnitDistance(t1, 0);
            if (MEM8(x22 + 0x7FB) != 0) goto L_21564AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21564AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21564C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21564C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2156524;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_2156524;
            }
            t4 = RealTime.get_deltaTime();
            Pixelfactor.IP.Engine.HudCamera.set_CameraElevation(t3, 0); // tail call
            return;
            L_2156510:
            return;
            L_2156524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2156528 Offset: 0x2156528
        public void .ctor()
        {
            this.Change = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
