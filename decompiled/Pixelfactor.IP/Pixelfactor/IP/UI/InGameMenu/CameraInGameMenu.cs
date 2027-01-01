// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.InGameMenu
// TypeDefIndex: 884
// ============================================================================
namespace Pixelfactor.IP.UI.InGameMenu
{
    public class CameraInGameMenu : MonoBehaviour
    {
        // ---- Fields ----
        public Button StartCinematicButton; // 0x18
        public Button ResetCameraButton; // 0x20

        // ---- Methods ----

        // RVA: 0x1EB2434 Offset: 0x1EB2434
        private void Awake()
        {
            if ((*(0x3B0A771) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB247C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.CameraInGameMenu.ResetCameraButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.CameraInGameMenu.StartCinematicButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A771) = 1;
            L_1EB247C:
            if (this.StartCinematicButton == 0) goto L_1EB2520;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB2520;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.CameraInGameMenu.StartCinematicButtonClick()));
            if (MEM64(this.StartCinematicButton + 0xF8) == 0) goto L_1EB2520;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.StartCinematicButton + 0xF8), x0);
            if (this.ResetCameraButton == 0) goto L_1EB2520;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB2520;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.CameraInGameMenu.ResetCameraButtonClick()));
            if (MEM64(this.ResetCameraButton + 0xF8) == 0) goto L_1EB2520;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ResetCameraButton + 0xF8), x0); // tail call
            return;
            L_1EB2520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2524 Offset: 0x1EB2524
        private void StartCinematicButtonClick()
        {
            if ((*(0x3B0A772) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB2560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A772) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB2560:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EB2570;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EB2570:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EB2590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EB2590:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB25A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB25A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB26B8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EB25D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1EB25D8:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EB26AC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EB25FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EB25FC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EB2618;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EB2618:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB262C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB262C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB26B8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1EB26B8;
            }
            if (MEM8(t3 + 0x30) == 0) goto L_1EB26AC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EB265C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EB265C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EB2678;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EB2678:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB268C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB268C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB26B8;
            }
            Pixelfactor.IP.Engine.EngineASX.StartCustomCinematic(MEM64(MEM64(x0 + 0xB8) + 0x10), 1); // tail call
            return;
            L_1EB26AC:
            return;
            L_1EB26B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB26BC Offset: 0x1EB26BC
        private void ResetCameraButtonClick()
        {
            if ((*(0x3B0A773) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB26EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A773) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB26EC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB26FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB26FC:
            if (*(0x3B067FB) != 0) goto L_1EB271C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB271C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB2730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB2730:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB2758;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB2758;
            }
            Pixelfactor.IP.Engine.HudCamera.ResetAll(t1); // tail call
            return;
            L_1EB2758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB275C Offset: 0x1EB275C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
